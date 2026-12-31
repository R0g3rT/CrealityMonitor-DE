using System.ComponentModel;
using System.Diagnostics;
using System.Security.Cryptography;

namespace BambuBar.Services;

/// <summary>
/// Downloads the installer of a newer release and starts it once the user agreed. Only the setup from this edition's own
/// releases is accepted, and only if size and SHA-256 match what GitHub lists for it. A portable copy has nothing to
/// update in place, so it keeps using the release page. Lives on the main thread.
/// </summary>
public sealed class UpdateDownload
{
    public abstract record Step
    {
        public sealed record Idle : Step;
        public sealed record Downloading(int Percent) : Step;
        public sealed record Ready(string Version, string Path) : Step;
    }

    private static readonly TimeSpan Stall = TimeSpan.FromSeconds(30);

    private readonly string _folder;
    private readonly HttpClient _http;
    private CancellationTokenSource? _cancel;

    public static UpdateDownload Shared { get; set; } = new();

    public UpdateDownload(string? folder = null, HttpMessageHandler? handler = null)
    {
        _folder = folder ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Creality Monitor", "Updates");
        _http = handler is null ? new HttpClient() : new HttpClient(handler);
        _http.Timeout = TimeSpan.FromSeconds(30); // Up to the response headers; the body has its own stall limit.
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("CrealityMonitor/" + AppInfo.Version);
    }

    public event Action? Changed;

    public Step Current { get; private set; } = new Step.Idle();

    /// <summary>Installed by this edition's setup, which leaves its uninstaller next to the app.</summary>
    public static bool IsInstalledCopy { get; } =
        Path.GetDirectoryName(Environment.ProcessPath) is { } folder && File.Exists(Path.Combine(folder, "Uninstall.exe"));

    public static bool CanInstall(UpdateChecker.Release release) =>
        release.Setup is not null && IsInstalledCopy && !AppArguments.Current.IsDeveloperRun;

    public bool IsReady(UpdateChecker.Release release) => Current is Step.Ready r && r.Version == release.Version;

    /// <summary>True when the verified installer is on disk, false when the user canceled.</summary>
    /// <exception cref="IOException">Any failure: network, disk, or a file that doesn't match.</exception>
    public async Task<bool> Download(UpdateChecker.Release release)
    {
        if (release.Setup is not { } setup) throw new IOException("This release has no installer.");
        if (Current is Step.Downloading) return false;
        if (IsReady(release)) return true;
        using var cancel = _cancel = new CancellationTokenSource();
        Set(new Step.Downloading(0));
        Step end = new Step.Idle();
        try
        {
            Clean();
            Directory.CreateDirectory(_folder);
            var path = Path.Combine(_folder, $"CrealityMonitor_{release.Version}_Setup.exe");
            using (var response = await _http.GetAsync(setup.Url, HttpCompletionOption.ResponseHeadersRead, cancel.Token))
            {
                response.EnsureSuccessStatusCode();
                await using var source = await response.Content.ReadAsStreamAsync(cancel.Token);
                await using var target = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
                var buffer = new byte[128 * 1024];
                long done = 0;
                while (true)
                {
                    using var stall = CancellationTokenSource.CreateLinkedTokenSource(cancel.Token);
                    stall.CancelAfter(Stall);
                    var read = await source.ReadAsync(buffer, stall.Token);
                    if (read == 0) break;
                    done += read;
                    if (done > setup.Size) throw new IOException("The file is larger than listed.");
                    await target.WriteAsync(buffer.AsMemory(0, read), cancel.Token);
                    var percent = (int)(done * 20 / setup.Size) * 5; // Few steps: each one rebuilds the button next to it.
                    if (Current is Step.Downloading d && d.Percent != percent) Set(new Step.Downloading(percent));
                }
            }
            await using (var file = File.OpenRead(path))
                if (!Matches(await SHA256.HashDataAsync(file, cancel.Token), setup)) throw new IOException("The checksum does not match.");
            end = new Step.Ready(release.Version, path);
            return true;
        }
        catch (OperationCanceledException) when (cancel.IsCancellationRequested) { return false; }
        catch (Exception e) when (e is HttpRequestException or OperationCanceledException or UnauthorizedAccessException)
        {
            throw new IOException(e.Message, e);
        }
        finally
        {
            _cancel = null;
            if (end is Step.Idle) Clean();
            Set(end);
        }
    }

    public void Cancel() => _cancel?.Cancel();

    /// <summary>Starts the downloaded installer; Windows asks for administrator rights. The installer closes the app and
    /// starts the new version. False when the user declined.</summary>
    public bool Launch(UpdateChecker.Release release)
    {
        if (release.Setup is not { } setup || Current is not Step.Ready ready || ready.Version != release.Version) return false;
        // The open handle keeps the file from being replaced between this last check and the start.
        using var file = new FileStream(ready.Path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (!Matches(SHA256.HashData(file), setup))
        {
            Set(new Step.Idle());
            throw new IOException("The checksum does not match.");
        }
        try
        {
            using var process = Process.Start(new ProcessStartInfo(ready.Path, "/UPDATE") { UseShellExecute = true });
            return true;
        }
        catch (Win32Exception e) when (e.NativeErrorCode == 1223) { return false; } // Declined at the administrator prompt.
        catch (Win32Exception e) { throw new IOException(e.Message, e); }
    }

    /// <summary>Removes installers of earlier updates, as far as they aren't in use.</summary>
    public void Clean()
    {
        try
        {
            if (!Directory.Exists(_folder)) return;
            foreach (var file in Directory.EnumerateFiles(_folder, "CrealityMonitor_*_Setup.exe")) File.Delete(file);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
    }

    /// <summary>Shows a step without downloading anything (snapshots).</summary>
    public void ShowDemo(Step step) => Set(step);

    private static bool Matches(byte[] hash, UpdateChecker.Setup setup) =>
        Convert.ToHexString(hash).Equals(setup.Sha256, StringComparison.OrdinalIgnoreCase);

    private void Set(Step step) { Current = step; Changed?.Invoke(); }
}
