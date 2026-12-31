using BambuBar.Models;

namespace BambuBar.Services;

/// <summary>Which printer faults are shown and announced: a fault can be ignored per printer, and one that comes and goes is
/// announced at most once in six hours (sooner when a new print starts).</summary>
public sealed class IssueRules(SettingsStore settings)
{
    public static readonly TimeSpan Cooldown = TimeSpan.FromHours(6);
    private const string Key = "ignoredIssues";

    public sealed record Ignored(string Serial, string Code, string Text);

    private readonly Dictionary<(string Serial, string Code), DateTime> _announced = [];
    private List<Ignored>? _ignored;

    /// <summary>The code Creality Print shows, else the printer's own key.</summary>
    public static string CodeOf(PrinterIssue issue) => issue.DisplayCode is { Length: > 0 } code ? code : issue.Id;

    public IReadOnlyList<Ignored> All => _ignored ??= settings.Get<List<Ignored>>(Key) ?? [];

    public bool IsIgnored(string serial, PrinterIssue issue) => All.Any(i => i.Serial == serial && i.Code == CodeOf(issue));

    public void Ignore(string serial, PrinterIssue issue, string text)
    {
        if (IsIgnored(serial, issue)) return;
        Save([.. All, new Ignored(serial, CodeOf(issue), text)]);
    }

    public void ShowAgain(Ignored item) => Save(All.Where(i => i != item).ToList());

    public void Forget(string serial)
    {
        if (All.Any(i => i.Serial == serial)) Save(All.Where(i => i.Serial != serial).ToList());
    }

    /// <summary>True when this fault should be announced now; remembers that it was.</summary>
    public bool Announce(string serial, PrinterIssue issue, DateTime now)
    {
        var key = (serial, CodeOf(issue));
        if (_announced.TryGetValue(key, out var last) && now - last < Cooldown) return false;
        _announced[key] = now;
        return true;
    }

    /// <summary>A new print: its faults are news again.</summary>
    public void PrintStarted(string serial)
    {
        foreach (var key in _announced.Keys.Where(k => k.Serial == serial).ToList()) _announced.Remove(key);
    }

    private void Save(List<Ignored> items) { _ignored = items; settings.SetObject(Key, items); }
}
