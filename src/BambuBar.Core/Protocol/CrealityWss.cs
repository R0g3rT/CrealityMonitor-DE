using System.Net;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using BambuBar.Models;

namespace BambuBar.Protocol;

public sealed class PrinterCertificateException(string? problem = null, bool expired = false)
    : IOException("The printer certificate could not be verified." + (problem is null ? "" : " " + problem))
{
    /// <summary>Expiry is the only thing wrong with it: it was issued by Creality and is otherwise in order.</summary>
    public bool Expired { get; } = expired;
}

/// <summary>Creality issued the K2's device certificate for one year, so WSS stops working after that. Accepting an
/// expired one is up to the person and off by default. Origin, purpose, printer identity and the match between
/// HTTPS and WSS are checked either way.</summary>
public static class ExpiredCertificates
{
    private const string Key = "acceptExpiredCertificates";

    public static bool Accepted
    {
        get => Services.SettingsStore.Shared.GetBool(Key) ?? false;
        set => Services.SettingsStore.Shared.Set(Key, value);
    }
}

/// <summary>One verified /info response. Only the current connection may use its leaf fingerprint.</summary>
internal sealed record CrealityWss(string Host, string Mac, string Model, int WssPort, int VideoPort, string Fingerprint)
{
    private static readonly Lazy<X509Certificate2> Root = new(() =>
    {
        using var reader = new StreamReader(EmbeddedResources.Open("creality-lan-ca.crt")!);
        return X509Certificate2.CreateFromPem(reader.ReadToEnd());
    });

    internal PrinterConfig ApplyTo(PrinterConfig config) => config with
    {
        Host = Host, SecureConnection = true, DeviceMac = Mac,
        WssPort = WssPort, VideoPort = VideoPort, ModelCode = Model
    };

    internal static int Port(JsonNode? value) =>
        int.TryParse(CrealityReportParser.Text(value), out int port) && port is > 0 and <= 65535 ? port : 0;

    internal static string? NormalizeMac(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || (value.Contains('.') && IPAddress.TryParse(value, out _))) return null;
        var compact = Regex.Replace(value, @"[\s:.\-]", "").ToUpperInvariant();
        return Regex.IsMatch(compact, "^[0-9A-F]{12}$") ? compact : null;
    }

    internal static string Address(string host)
    {
        host = host.Trim();
        if (Uri.TryCreate(host.Contains("://") ? host : "wss://" + host, UriKind.Absolute, out var uri)
            && uri.Scheme is "ws" or "wss" && uri.HostNameType == UriHostNameType.IPv4
            && uri.UserInfo.Length == 0 && uri.PathAndQuery == "/" && uri.Fragment.Length == 0)
            return uri.Host;
        throw new IOException("Enter the printer's IPv4 address for WSS.");
    }

    internal static CrealityWss Parse(string host, JsonObject info, string? expectedMac, string? expectedModel, string fingerprint)
    {
        var mac = NormalizeMac(CrealityReportParser.Text(info["mac"]));
        var model = CrealityReportParser.Text(info["model"])?.Trim();
        int wss = Port(info["wssPort"]), video = Port(info["videoPort"]);
        if (mac == null || string.IsNullOrEmpty(model) || wss == 0 || video == 0)
            throw new IOException("Invalid secure printer information.");
        if ((expectedMac != null && NormalizeMac(expectedMac) != mac) ||
            (!string.IsNullOrWhiteSpace(expectedModel) &&
             !string.Equals(expectedModel, model, StringComparison.OrdinalIgnoreCase) &&
             !string.Equals(expectedModel, PrinterModel.NameFor(model), StringComparison.OrdinalIgnoreCase)))
            throw new IOException("The printer identity does not match the saved device.");
        return new(host, mac, model, wss, video, fingerprint);
    }

    // Device certificates do not contain the DHCP address. Trust only the bundled Creality
    // CA for these two LAN requests, check the saved identity and bind WSS to the HTTPS leaf.
    internal static bool Trusted(X509Certificate2 leaf, X509Chain? supplied) =>
        Problem(leaf, supplied, out var expired) is null || expired && ExpiredCertificates.Accepted;

    /// <summary>What is wrong with the certificate, or null. <paramref name="expired"/>: a genuine Creality
    /// certificate whose only fault is that it has run out.</summary>
    internal static string? Problem(X509Certificate2 leaf, X509Chain? supplied, out bool expired, X509Certificate2? root = null)
    {
        expired = false;
        using var chain = new X509Chain();
        var policy = chain.ChainPolicy;
        policy.TrustMode = X509ChainTrustMode.CustomRootTrust;
        policy.CustomTrustStore.Add(root ?? Root.Value);  // another root only in tests
        policy.DisableCertificateDownloads = true;
        policy.RevocationMode = X509RevocationMode.NoCheck;
        policy.ApplicationPolicy.Add(new Oid("1.3.6.1.5.5.7.3.1")); // TLS server
        if (supplied != null)
            foreach (var item in supplied.ChainElements.Cast<X509ChainElement>().Skip(1))
                policy.ExtraStore.Add(item.Certificate);
        if (chain.Build(leaf) && chain.ChainElements.Count >= 2) return null;
        var flags = chain.ChainStatus.Aggregate(X509ChainStatusFlags.NoError, (all, s) => all | s.Status);
        if ((flags & (X509ChainStatusFlags.PartialChain | X509ChainStatusFlags.UntrustedRoot)) != 0)
            return $"It was not issued by Creality (issuer: {leaf.GetNameInfo(X509NameType.SimpleName, true)}).";
        expired = flags == X509ChainStatusFlags.NotTimeValid && chain.ChainElements.Count >= 2 && DateTime.Now > leaf.NotAfter &&
            chain.ChainElements.Cast<X509ChainElement>().Skip(1).All(e => e.ChainElementStatus.Length == 0);
        if ((flags & X509ChainStatusFlags.NotTimeValid) != 0)
            return $"It is valid from {leaf.NotBefore:yyyy-MM-dd} to {leaf.NotAfter:yyyy-MM-dd}. Check the date on the PC and the printer.";
        return $"Reason: {flags}.";
    }

    public static async Task<CrealityWss> Probe(string host, string? expectedMac, string? expectedModel, CancellationToken token, bool autoDetect = false)
    {
        var address = Address(host);
        var endpoint = new Uri($"https://{address}:443/info");
        string? fingerprint = null, problem = null;
        bool rejected = false, expired = false;
        using var handler = new HttpClientHandler { AllowAutoRedirect = false, UseProxy = false, UseCookies = false };
        handler.ServerCertificateCustomValidationCallback = (request, cert, chain, _) =>
        {
            problem = cert == null ? null : Problem(cert, chain, out expired);
            if (request.RequestUri != endpoint || cert == null || problem != null && !(expired && ExpiredCertificates.Accepted))
            {
                rejected = true;
                return false;
            }
            fingerprint = cert.GetCertHashString(HashAlgorithmName.SHA256);
            return true;
        };
        using var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(autoDetect ? 6 : 15), MaxResponseContentBufferSize = 262144 };
        try
        {
            using var response = await client.GetAsync(endpoint, token).ConfigureAwait(false);
            if (response.StatusCode != HttpStatusCode.OK || fingerprint == null)
                throw new IOException("Secure printer information unavailable.");
            var bytes = await response.Content.ReadAsByteArrayAsync(token).ConfigureAwait(false);
            return Parse(address, JsonNode.Parse(bytes) as JsonObject ?? throw new JsonException(), expectedMac, expectedModel, fingerprint);
        }
        catch (HttpRequestException) when (rejected) { throw new PrinterCertificateException(problem, expired); }
        // A verified HTTPS listener that stalls or drops /info is not a legacy WS printer.
        catch (Exception e) when (fingerprint != null && !token.IsCancellationRequested &&
                                  e is HttpRequestException or TaskCanceledException)
        {
            throw new IOException("Secure printer information unavailable.", e);
        }
        catch (JsonException) { throw new IOException("Invalid secure printer information."); }
    }

    internal bool MatchesCertificate(X509Certificate2 leaf, X509Chain? chain) =>
        leaf.GetCertHashString(HashAlgorithmName.SHA256) == Fingerprint && Trusted(leaf, chain);

    public async Task Connect(ClientWebSocket socket, CancellationToken token)
    {
        bool rejected = false;
        socket.Options.Proxy = null;
        socket.Options.RemoteCertificateValidationCallback = (_, cert, chain, _) =>
        {
            bool valid = cert is X509Certificate2 leaf && MatchesCertificate(leaf, chain);
            rejected = !valid;
            return valid;
        };
        try
        {
            await socket.ConnectAsync(new Uri($"wss://{Host}:{WssPort}/"), token).ConfigureAwait(false);
        }
        catch (WebSocketException) when (rejected) { throw new PrinterCertificateException(); }
    }
}
