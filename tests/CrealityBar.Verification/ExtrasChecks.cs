using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using BambuBar.Models;
using BambuBar.Protocol;
using BambuBar.Services;

/// <summary>Ignored faults, the activity log and the network search.</summary>
internal static class ExtrasChecks
{
    private sealed class Notes : INotifier
    {
        public readonly List<string> Posted = [];
        public void RequestAuthorization() { }
        public void Post(string title, string body, string id) => Posted.Add($"{title}|{body}");
    }

    public static async Task Run(Action<bool, string> check)
    {
        Faults(check);
        Log(check);
        await Network(check);
    }

    private static PrinterStatus Status(params PrinterIssue[] issues) =>
        new() { State = JobState.Printing, JobName = "part", TaskId = "1", Issues = issues.ToValueList() };

    private static void Faults(Action<bool, string> check)
    {
        var fault = new PrinterIssue("creality-1", IssueSeverity.Serious, "Fault", null) { DisplayCode = "FR0001", GermanMessage = "Fehler" };
        var other = fault with { Id = "creality-2", DisplayCode = "FR0002" };
        var settings = new SettingsStore(null);
        settings.Set("language", "de");
        ActivityLog.Shared = new ActivityLog();
        var notes = new Notes();
        var store = new PrinterStore(settings, new MemoryCredentialStore(), notes, new HistoryStore(null));
        using var session = store.Add(new PrinterConfig { Host = "192.0.2.31", Name = "K2", Serial = "K2A", ModelCode = "F021" });
        session.ShowDemoStatus(Status());
        for (var i = 0; i < 5; i++) { session.ShowDemoStatus(Status(fault)); session.ShowDemoStatus(Status()); }
        check(notes.Posted.Count(p => p.Contains("FR0001")) == 1, "A flickering fault is announced once");
        session.ShowDemoStatus(Status(fault, other));
        check(notes.Posted.Count(p => p.Contains("FR0002")) == 1, "Another fault is still announced");
        check(ActivityLog.Shared.Entries.Count(e => e.Category == ActivityLog.Category.Fault && e.Detail!.Contains("FR0001")) == 1, "A flickering fault is logged once");

        store.IgnoreIssue("K2A", fault);
        check(session.Status!.Issues.Single().DisplayCode == "FR0002", "An ignored fault disappears at once");
        session.ShowDemoStatus(Status(fault));
        check(session.Status!.MostSevereIssue is null && store.Issues.All.Single() is { Code: "FR0001", Text: "Fehler" }, "An ignored fault stays hidden and is listed in the interface language");
        check(!new PrinterStore(settings, new MemoryCredentialStore(), notes, new HistoryStore(null)).Issues.IsIgnored("OTHER", fault) &&
            new IssueRules(settings).IsIgnored("K2A", fault), "Ignoring is per printer and survives a restart");
        store.ShowIssueAgain(store.Issues.All.Single());
        session.ShowDemoStatus(Status(fault));
        check(session.Status!.Issues.Count == 1 && store.Issues.All.Count == 0, "A fault can be shown again");

        var rules = new IssueRules(new SettingsStore(null));
        var start = new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        check(rules.Announce("A", fault, start) && !rules.Announce("A", fault, start.AddHours(5)) && rules.Announce("B", fault, start) &&
            rules.Announce("A", fault, start.AddHours(7)), "A fault is announced again after six hours, per printer");
        rules.PrintStarted("A");
        check(rules.Announce("A", fault, start.AddHours(8)) && !rules.Announce("B", fault, start.AddHours(1)), "A new print makes its faults news again");

        check(store.PanelShows(PrinterStore.PanelPart.Filament) && store.ShowPrintControls, "Panel parts and controls show by default");
        store.SetPanelShows(PrinterStore.PanelPart.Filament, false);
        check(!store.PanelShows(PrinterStore.PanelPart.Filament) && store.PanelShows(PrinterStore.PanelPart.Temperatures), "One panel part can be hidden");
        store.SetPanelShows(PrinterStore.PanelPart.Filament, true);
        check(store.PanelShows(PrinterStore.PanelPart.Filament), "A panel part can be shown again");
    }

    private static void Log(Action<bool, string> check)
    {
        var log = new ActivityLog();
        var start = new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        for (var i = 0; i < ActivityLog.Capacity + 20; i++) log.Add(ActivityLog.Category.Action, "K2", $"Event {i}", now: start.AddSeconds(i));
        check(log.Entries.Count == ActivityLog.Capacity && log.Entries[^1].Text == $"Event {ActivityLog.Capacity + 19}", "The activity log keeps the newest entries");
        log.Clear();
        log.Add(ActivityLog.Category.Connection, "K2", "No connection", "192.168.0.5:9999 refused, 00:11:22:AA:BB:CC", true, start);
        log.Add(ActivityLog.Category.Connection, "K2", "No connection", "192.168.0.5:9999 refused, 00:11:22:AA:BB:CC", true, start.AddMinutes(1));
        check(log.Entries.Count == 1, "Repeated connection failures are logged once");
        var json = log.Export(t => t);
        using var parsed = JsonDocument.Parse(json);
        check(!json.Contains("192.168.0.5") && !json.Contains("AA:BB:CC") && parsed.RootElement.GetProperty("entries").GetArrayLength() == 1, "The exported log has no network addresses");
    }

    private static async Task Network(Action<bool, string> check)
    {
        var home = NetworkScan.Neighbours(IPAddress.Parse("192.168.5.20"), 24);
        check(home.Count == 253 && !home.Contains("192.168.5.20") && home[0] == "192.168.5.1" && home[^1] == "192.168.5.254", "The search covers the own network without this PC");
        check(NetworkScan.Neighbours(IPAddress.Parse("10.1.2.3"), 8).All(h => h.StartsWith("10.1.2.")) && NetworkScan.Neighbours(IPAddress.Parse("192.168.5.20"), 28).Count == 13,
            "The search never leaves the nearest 254 addresses");
        check(NetworkScan.Neighbours(IPAddress.Parse("8.8.8.8"), 24).Count == 0 && NetworkScan.Neighbours(IPAddress.Parse("172.32.0.1"), 24).Count == 0, "The search never asks public addresses");

        // A printer that speaks plain WS on this machine, next to addresses where nothing answers.
        using var server = new TcpListener(IPAddress.Loopback, 9999);
        try { server.Start(); }
        catch (SocketException) { return; }  // Something on this PC uses the port already.
        _ = Serve(server);
        var last = 0;
        var result = await NetworkScan.Run(["127.0.0.1", "127.0.0.2", "127.0.0.3"], p => last = Math.Max(last, p));
        check(result.Printers.SingleOrDefault() is { Host: "127.0.0.1", ModelCode: "F021", SecureConnection: false } && result.Expired.Count == 0 && last == 100,
            "The search finds a printer and skips silent addresses");
        server.Stop();
    }

    private static async Task Serve(TcpListener server)
    {
        var open = new List<TcpClient>();
        try
        {
            while (true)
            {
                var client = await server.AcceptTcpClientAsync();
                open.Add(client);
                _ = Answer(client);
            }
        }
        catch (Exception e) when (e is SocketException or ObjectDisposedException) { foreach (var client in open) client.Dispose(); }
    }

    private static async Task Answer(TcpClient client)
    {
        try
        {
            var stream = client.GetStream();
            var buffer = new byte[4096];
            var request = "";
            while (!request.Contains("\r\n\r\n"))
            {
                var read = await stream.ReadAsync(buffer);
                if (read == 0) return;  // Only the port check.
                request += Encoding.ASCII.GetString(buffer, 0, read);
            }
            var key = request.Split("\r\n").First(l => l.StartsWith("Sec-WebSocket-Key:", StringComparison.OrdinalIgnoreCase)).Split(':', 2)[1].Trim();
            var accept = Convert.ToBase64String(System.Security.Cryptography.SHA1.HashData(Encoding.ASCII.GetBytes(key + "258EAFA5-E914-47DA-95CA-C5AB0DC85B11")));
            await stream.WriteAsync(Encoding.ASCII.GetBytes($"HTTP/1.1 101 Switching Protocols\r\nUpgrade: websocket\r\nConnection: Upgrade\r\nSec-WebSocket-Accept: {accept}\r\n\r\n"));
            using var socket = WebSocket.CreateFromStream(stream, true, null, TimeSpan.FromSeconds(30));
            await socket.SendAsync(Encoding.UTF8.GetBytes("""{"model":"F021","hostname":"Test","state":0,"deviceSn":"SN1"}"""), WebSocketMessageType.Text, true, default);
            await Task.Delay(3000);
        }
        catch (Exception e) when (e is IOException or SocketException or ObjectDisposedException or WebSocketException) { }
    }
}
