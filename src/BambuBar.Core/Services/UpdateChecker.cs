using System.Net.Http.Headers;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BambuBar.Services;

public static class AppInfo
{
    public static string Version { get; } =
        typeof(AppInfo).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0]
        ?? typeof(AppInfo).Assembly.GetName().Version?.ToString(3) ?? "dev";

    /// <summary>The Windows port Creality's edition is based on.</summary>
    public const string Repository = "Precog29/bambu-bar-windows";
    /// <summary>This German edition: its releases are what the update check offers.</summary>
    public const string Mod = "R0g3rT/CrealityMonitor-DE";
    /// <summary>Creality's edition, the base of this one.</summary>
    public const string Original = "CrealityOfficial/creality-bar";
    /// <summary>The macOS original this port follows.</summary>
    public const string Upstream = "rolottr/bambu-bar";

    public static string ModUrl => $"https://github.com/{Mod}";
    public static string OriginalUrl => $"https://github.com/{Original}";
    public static string ProjectUrl => $"https://github.com/{Repository}";
    public static string UpstreamUrl => $"https://github.com/{Upstream}";
}

/// <summary>
/// Looks for a newer published release on GitHub. It only reads the public "latest release" endpoint (no account,
/// no identifiers); <see cref="UpdateDownload"/> fetches the installer when the user asks for it.
/// Lives on the main thread.
/// </summary>
public sealed class UpdateChecker
{
    /// <param name="Setup">Its installer, if the release has one GitHub lists a checksum for.</param>
    public sealed record Release(string Version, string PageUrl, Setup? Setup = null);
    public sealed record Setup(string Url, long Size, string Sha256);

    public abstract record CheckState
    {
        public sealed record Idle : CheckState;
        public sealed record Checking : CheckState;
        public sealed record UpToDate : CheckState;
        public sealed record Available(Release Release) : CheckState;
        public sealed record Failed(string Message) : CheckState;
    }

    private static readonly TimeSpan Interval = TimeSpan.FromHours(24);
    private const string AutomaticKey = "updateChecksAutomatically", LastCheckedKey = "updateLastChecked", SkippedKey = "updateSkippedVersion";

    private readonly SettingsStore _settings;
    private readonly HttpClient _http;
    private MainTimer? _schedule;
    private bool _firstCheckDone;

    public static UpdateChecker Shared { get; set; } = new(SettingsStore.Shared);

    public UpdateChecker(SettingsStore settings, HttpMessageHandler? handler = null)
    {
        _settings = settings;
        _http = handler is null ? new HttpClient() : new HttpClient(handler);
        _http.Timeout = TimeSpan.FromSeconds(20);
        LastChecked = settings.GetDate(LastCheckedKey);
        SkippedVersion = settings.GetString(SkippedKey);
    }

    public event Action? Changed;

    public string CurrentVersion { get; init; } = AppArguments.Current.Value("--as-version") ?? AppInfo.Version; // For testing the update itself.
    public CheckState State { get; private set; } = new CheckState.Idle();
    public DateTime? LastChecked { get; private set; }
    /// <summary>Hidden from the unprompted offer for this run only ("Later").</summary>
    public bool OfferDismissed { get; private set; }
    public string? SkippedVersion { get; private set; }

    public bool ChecksAutomatically
    {
        get => _settings.GetBool(AutomaticKey) ?? false;
        set { _settings.Set(AutomaticKey, value); Changed?.Invoke(); }
    }

    public Release? Available => State is CheckState.Available a ? a.Release : null;

    /// <summary>The release to offer unprompted: not skipped and not put off for later.</summary>
    public Release? Offered => Available is { } r && !OfferDismissed && r.Version != SkippedVersion ? r : null;

    /// <summary>Checks shortly after launch, then hourly whether a day has passed, since the app can run for weeks in the tray.</summary>
    public void StartAutomaticChecks()
    {
        if (_schedule is not null || AppArguments.Current.IsDeveloperRun) return;
        _schedule = MainTimer.Every(TimeSpan.FromMinutes(60), () => _ = CheckIfDue());
        MainTimer.After(TimeSpan.FromSeconds(10), () =>
        {
            if (_firstCheckDone) return;
            _firstCheckDone = true;
            _ = CheckIfDue();
        });
    }

    private async Task CheckIfDue()
    {
        if (!ChecksAutomatically || State is CheckState.Checking) return;
        if (LastChecked is DateTime last && DateTime.UtcNow - last < Interval) return;
        await Check();
    }

    public async Task Check()
    {
        if (State is CheckState.Checking) return;
        State = new CheckState.Checking();
        Changed?.Invoke();
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"https://api.github.com/repos/{AppInfo.Mod}/releases?per_page=20");
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
            request.Headers.UserAgent.ParseAdd($"CrealityMonitor/{CurrentVersion}");
            using var response = await _http.SendAsync(request);
            if (!response.IsSuccessStatusCode) throw new HttpRequestException($"HTTP {(int)response.StatusCode}");
            var release = ParseNewest(await response.Content.ReadAsByteArrayAsync());
            State = release is not null && IsVersion(release.Version, CurrentVersion) ? new CheckState.Available(release) : new CheckState.UpToDate();
            LastChecked = DateTime.UtcNow;
            _settings.Set(LastCheckedKey, LastChecked.Value);
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or JsonException or FormatException)
        {
            State = new CheckState.Failed("Couldn’t reach GitHub. Check your connection and try again.");
        }
        Changed?.Invoke();
    }

    public void DismissOffer() { OfferDismissed = true; Changed?.Invoke(); }

    public void Skip(Release release)
    {
        SkippedVersion = release.Version;
        _settings.Set(SkippedKey, release.Version);
        Changed?.Invoke();
    }

    // MARK: - Parsing

    private sealed class GitHubRelease
    {
        [JsonPropertyName("tag_name")] public string TagName { get; set; } = "";
        [JsonPropertyName("html_url")] public string HtmlUrl { get; set; } = "";
        [JsonPropertyName("draft")] public bool Draft { get; set; }
        [JsonPropertyName("prerelease")] public bool Prerelease { get; set; }
        [JsonPropertyName("assets")] public GitHubAsset[]? Assets { get; set; }
    }

    private sealed class GitHubAsset
    {
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("size")] public long Size { get; set; }
        [JsonPropertyName("digest")] public string? Digest { get; set; }
        [JsonPropertyName("browser_download_url")] public string Url { get; set; } = "";
    }

    /// <summary>The installer among a release's files: exact name, from this edition's repository, with a SHA-256.</summary>
    private static Setup? FindSetup(GitHubRelease release, string version)
    {
        if (!version.All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '-')) return null;
        var asset = release.Assets?.FirstOrDefault(a => a.Name == $"CrealityMonitor_{version}_Setup.exe");
        if (asset?.Digest is not { Length: 71 } digest || !digest.StartsWith("sha256:", StringComparison.Ordinal) || asset.Size <= 0) return null;
        return asset.Url.StartsWith($"{AppInfo.ModUrl}/releases/download/", StringComparison.OrdinalIgnoreCase)
            ? new Setup(asset.Url, asset.Size, digest[7..]) : null;
    }

    /// <summary>The highest published version in a release list, or null when there is none yet. Pre-releases count:
    /// GitHub's "latest release" endpoint leaves them out.</summary>
    public static Release? ParseNewest(byte[] data)
    {
        Release? newest = null;
        foreach (var release in JsonSerializer.Deserialize<GitHubRelease[]>(data) ?? [])
        {
            if (release.Draft || release.TagName.Length == 0 || !release.HtmlUrl.StartsWith("https://github.com/", StringComparison.Ordinal)) continue;
            var version = release.TagName.TrimStart('v', 'V');
            var found = new Release(version, release.HtmlUrl, FindSetup(release, version));
            if (newest is null || IsVersion(found.Version, newest.Version)) newest = found;
        }
        return newest;
    }

    public static Release ParseRelease(byte[] data)
    {
        var release = JsonSerializer.Deserialize<GitHubRelease>(data) ?? throw new FormatException();
        if (release.Draft || release.Prerelease || release.TagName.Length == 0 || release.HtmlUrl.Length == 0) throw new FormatException();
        var version = release.TagName.StartsWith('v') ? release.TagName[1..] : release.TagName;
        return new Release(version, release.HtmlUrl);
    }

    /// <summary>Numeric, component-wise: 1.10.0 &gt; 1.9.2, and 1.2 == 1.2.0.</summary>
    public static bool IsVersion(string candidate, string current)
    {
        static int[] Parts(string version) => version.Split('.')
            .Select(p => int.TryParse(new string(p.TakeWhile(char.IsDigit).ToArray()), out var n) ? n : 0).ToArray();
        var a = Parts(candidate);
        var b = Parts(current);
        for (var i = 0; i < Math.Max(a.Length, b.Length); i++)
        {
            int x = i < a.Length ? a[i] : 0, y = i < b.Length ? b[i] : 0;
            if (x != y) return x > y;
        }
        return false;
    }
}
