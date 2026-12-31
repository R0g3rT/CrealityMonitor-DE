using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Net.WebSockets;

namespace BambuBar.Protocol;

/// <summary>Finds Creality printers on the PC's own network, only when asked to. It looks for the two ports Creality Print
/// uses and lets <see cref="PrinterDiscovery.Inspect"/> confirm that a printer answers. Read-only.</summary>
public static class NetworkScan
{
    /// <param name="Expired">Addresses of genuine Creality printers whose certificate has run out and isn't accepted yet.</param>
    public sealed record Result(IReadOnlyList<DiscoveredPrinter> Printers, IReadOnlyList<string> Expired);

    private const int NativePort = 9999, SecurePort = 443;
    private static readonly TimeSpan ConnectTimeout = TimeSpan.FromMilliseconds(600);

    /// <summary>The other addresses in the /24 around an address, or in its network if that is smaller. Private ranges only.</summary>
    public static IReadOnlyList<string> Neighbours(IPAddress address, int prefixLength)
    {
        var bytes = address.GetAddressBytes();
        var isPrivate = bytes.Length == 4 && (bytes[0] == 10 || bytes[0] == 172 && bytes[1] is >= 16 and <= 31 || bytes[0] == 192 && bytes[1] == 168);
        if (!isPrivate || prefixLength is < 8 or > 30) return [];
        var own = (uint)(bytes[0] << 24 | bytes[1] << 16 | bytes[2] << 8 | bytes[3]);
        var mask = uint.MaxValue << 32 - Math.Max(prefixLength, 24);
        var first = own & mask;
        var hosts = new List<string>();
        for (var ip = first + 1; ip < (first | ~mask); ip++)
            if (ip != own) hosts.Add($"{ip >> 24}.{ip >> 16 & 255}.{ip >> 8 & 255}.{ip & 255}");
        return hosts;
    }

    /// <summary>Networks with a gateway: the home network, not virtual adapters without one.</summary>
    public static IReadOnlyList<string> LocalHosts() => NetworkInterface.GetAllNetworkInterfaces()
        .Where(n => n.OperationalStatus == OperationalStatus.Up &&
            n.NetworkInterfaceType is NetworkInterfaceType.Ethernet or NetworkInterfaceType.GigabitEthernet or NetworkInterfaceType.Wireless80211 &&
            n.GetIPProperties().GatewayAddresses.Any(g => g.Address.AddressFamily == AddressFamily.InterNetwork && !g.Address.Equals(IPAddress.Any)))
        .SelectMany(n => n.GetIPProperties().UnicastAddresses)
        .Where(a => a.Address.AddressFamily == AddressFamily.InterNetwork)
        .SelectMany(a => Neighbours(a.Address, a.PrefixLength)).Distinct().ToList();

    public static async Task<Result> Run(IEnumerable<string>? hosts = null, Action<int>? progress = null, CancellationToken token = default)
    {
        var all = (hosts ?? await Task.Run(LocalHosts, token).ConfigureAwait(false)).ToList();
        var printers = new List<DiscoveredPrinter>();
        var expired = new List<string>();
        var done = 0;
        await Parallel.ForEachAsync(all, new ParallelOptions { MaxDegreeOfParallelism = 48, CancellationToken = token }, async (host, cancel) =>
        {
            var native = IsOpen(host, NativePort, cancel);
            var secure = IsOpen(host, SecurePort, cancel);
            if (await native.ConfigureAwait(false) | await secure.ConfigureAwait(false))
            {
                try
                {
                    var found = await Identify(host, native.Result, cancel).ConfigureAwait(false);
                    if (found is not null) lock (printers) printers.Add(found);
                }
                catch (PrinterCertificateException) { lock (expired) expired.Add(host); }
            }
            progress?.Invoke(Interlocked.Increment(ref done) * 100 / Math.Max(1, all.Count));
        }).ConfigureAwait(false);
        return new Result(printers.OrderBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase).ToList(), expired.Order().ToList());
    }

    /// <summary>Null when it's something else. Throws <see cref="PrinterCertificateException"/> only for a genuine Creality
    /// certificate that has expired: that printer must not be offered over the unencrypted connection instead.</summary>
    private static async Task<DiscoveredPrinter?> Identify(string host, bool native, CancellationToken token)
    {
        if (native)
        {
            try { return Real(await PrinterDiscovery.Inspect(host, token: token).ConfigureAwait(false)); }
            catch (Exception e) when (IsMiss(e, token))
            {
                if ((e as PrinterCertificateException ?? e.InnerException as PrinterCertificateException) is not { } certificate) return null;
                if (certificate.Expired) throw certificate;
            }
            // Something else answers on 443 (a web interface); the printer itself speaks plain WS.
            try { return Real(await PrinterDiscovery.Inspect($"ws://{host}:{NativePort}", token: token).ConfigureAwait(false)); }
            catch (Exception e) when (IsMiss(e, token)) { return null; }
        }
        try { return Real(await PrinterDiscovery.Inspect(host, token: token, secureConnection: true).ConfigureAwait(false)); }
        catch (PrinterCertificateException e) when (e.Expired) { throw; }
        catch (Exception e) when (IsMiss(e, token)) { return null; }

        static DiscoveredPrinter? Real(DiscoveredPrinter printer) => printer.ModelCode.Length > 0 ? printer : null;
    }

    private static bool IsMiss(Exception e, CancellationToken token) => !token.IsCancellationRequested &&
        e is IOException or HttpRequestException or WebSocketException or OperationCanceledException or ArgumentException or InvalidOperationException
            or System.Text.Json.JsonException;

    private static async Task<bool> IsOpen(string host, int port, CancellationToken token)
    {
        using var client = new TcpClient(AddressFamily.InterNetwork);
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(ConnectTimeout);
        try { await client.ConnectAsync(host, port, timeout.Token).ConfigureAwait(false); return true; }
        catch (Exception e) when (e is SocketException || e is OperationCanceledException && !token.IsCancellationRequested) { return false; }
    }
}
