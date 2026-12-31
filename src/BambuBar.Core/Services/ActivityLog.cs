using System.Text.Json;
using System.Text.RegularExpressions;

namespace BambuBar.Services;

/// <summary>What happened since the app started: connections, prints, faults, the camera and commands. Newest last, bounded,
/// in memory only. <see cref="Entry.Text"/> is the English original the interface translates. Lives on the main thread.</summary>
public sealed partial class ActivityLog
{
    public enum Category { Connection, Print, Fault, Camera, Action }

    /// <param name="Detail">Job name, fault text or reason; not translated further unless the interface knows it.</param>
    public sealed record Entry(DateTime Time, Category Category, string Printer, string Text, string? Detail = null, bool Failed = false);

    public const int Capacity = 500;
    private static readonly TimeSpan RepeatAfter = TimeSpan.FromMinutes(10);

    private readonly List<Entry> _entries = [];

    public static ActivityLog Shared { get; set; } = new();

    public IReadOnlyList<Entry> Entries => _entries;
    /// <summary>Moves with every change, for views that redraw on a new key.</summary>
    public int Version { get; private set; }

    /// <summary>Records an event, unless the same one was the printer's last of its kind a short while ago: a flaky network or a
    /// flickering fault would otherwise push everything else out.</summary>
    public void Add(Category category, string printer, string text, string? detail = null, bool failed = false, DateTime? now = null)
    {
        var time = now ?? DateTime.UtcNow;
        var entry = new Entry(time, category, printer, text, string.IsNullOrWhiteSpace(detail) ? null : detail, failed);
        if (category != Category.Action && _entries.FindLast(e => e.Category == category && e.Printer == printer) is { } last &&
            last with { Time = time } == entry && time - last.Time < RepeatAfter) return;
        if (category == Category.Fault && _entries.Any(e => time - e.Time < RepeatAfter && e with { Time = time } == entry)) return;
        _entries.Add(entry);
        if (_entries.Count > Capacity) _entries.RemoveRange(0, _entries.Count - Capacity);
        Version++;
    }

    public void Clear() { _entries.Clear(); Version++; }

    /// <summary>The log for a bug report. Network addresses are left out.</summary>
    public string Export(Func<string, string> translate) => JsonSerializer.Serialize(new
    {
        app = AppInfo.Version,
        exported = DateTime.UtcNow,
        entries = _entries.Select(e => new
        {
            time = e.Time, category = e.Category.ToString(), printer = Redact(e.Printer), text = translate(e.Text),
            detail = e.Detail is null ? null : Redact(translate(e.Detail)), failed = e.Failed,
        }),
    }, new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });

    private static string Redact(string text) => Mac().Replace(Address().Replace(text, "[IP]"), "[MAC]");

    [GeneratedRegex(@"\b\d{1,3}(\.\d{1,3}){3}\b")] private static partial Regex Address();
    [GeneratedRegex(@"\b([0-9A-Fa-f]{2}[:-]?){5}[0-9A-Fa-f]{2}\b")] private static partial Regex Mac();
}
