using System.Net;
using System.Security.Cryptography;
using System.Text;
using BambuBar.Services;

internal static class UpdateChecks
{
    private sealed class Answer(byte[] body) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancel) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(body) });
    }

    public static async Task Run(Action<bool, string> check)
    {
        var setup = RandomNumberGenerator.GetBytes(300_000);
        var hash = Convert.ToHexString(SHA256.HashData(setup)).ToLowerInvariant();
        static UpdateChecker.Release? Parse(string version, string name, string url, long size, string digest) =>
            UpdateChecker.ParseNewest(Encoding.UTF8.GetBytes($$"""
                [{"tag_name":"v{{version}}","html_url":"https://github.com/a/b/1","assets":[
                  {"name":"{{name}}","size":{{size}},"digest":{{digest}},"browser_download_url":"{{url}}"}]}]
                """));
        const string good = "https://github.com/R0g3rT/CrealityMonitor-DE/releases/download/v9.0.0-de.1/CrealityMonitor_9.0.0-de.1_Setup.exe";
        const string file = "CrealityMonitor_9.0.0-de.1_Setup.exe";
        var release = Parse("9.0.0-de.1", file, good, setup.Length, $"\"sha256:{hash}\"");
        check(release?.Setup is { } s && s.Url == good && s.Sha256 == hash, "Update finds the installer of the release");
        check(Parse("9.0.0-de.1", file, good.Replace("R0g3rT", "someone"), 5, $"\"sha256:{hash}\"") is { Setup: null }, "Update ignores installers from other repositories");
        check(Parse("9.0.0-de.1", file, good, 5, "null") is { Setup: null }, "Update needs a checksum");
        check(Parse("9.0.0-de.1", "other.exe", good, 5, $"\"sha256:{hash}\"") is { Setup: null }, "Update needs the exact installer name");
        check(Parse("9/../x", "CrealityMonitor_9/../x_Setup.exe", good, 5, $"\"sha256:{hash}\"") is { Setup: null }, "Update rejects paths in the version");

        var folder = Path.Combine(Path.GetTempPath(), "cm-update-" + Guid.NewGuid().ToString("N"));
        try
        {
            var download = new UpdateDownload(folder, new Answer(setup));
            var highest = 0;
            download.Changed += () => { if (download.Current is UpdateDownload.Step.Downloading d) highest = Math.Max(highest, d.Percent); };
            check(await download.Download(release!) && download.IsReady(release!) && highest == 100 &&
                File.ReadAllBytes(Path.Combine(folder, file)).SequenceEqual(setup), "Update downloads and verifies the installer");

            async Task<bool> Rejected(byte[] body)
            {
                var broken = new UpdateDownload(folder, new Answer(body));
                try { await broken.Download(release!); return false; }
                catch (IOException) { return broken.Current is UpdateDownload.Step.Idle && Directory.GetFiles(folder).Length == 0; }
            }
            var changed = (byte[])setup.Clone();
            changed[1000] ^= 1;
            check(await Rejected(changed), "Update rejects and removes a changed installer");
            check(await Rejected(setup[..^10]) && await Rejected([.. setup, 0]), "Update rejects a cut or extended installer");
        }
        finally { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
    }
}
