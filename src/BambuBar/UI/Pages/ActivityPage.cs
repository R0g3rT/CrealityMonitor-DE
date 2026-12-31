using System.IO;
using System.Windows;
using System.Windows.Controls;
using BambuBar.Services;
using static BambuBar.UI.Pages.PageKit;
using static BambuBar.UI.Ui;

namespace BambuBar.UI.Pages;

/// <summary>What happened since the app started, newest first, to filter and export.</summary>
public sealed class ActivityPage : ContentControl
{
    private const int Shown = 200;
    private static ActivityLog Log => ActivityLog.Shared;
    private ActivityLog.Category? _filter;

    public ActivityPage()
    {
        Focusable = false;
        Content = new Live(() => (Log.Version, _filter, DateTime.Today), Build, deferWhileCaptured: true);
    }

    private UIElement Build()
    {
        var entries = Log.Entries.Where(e => _filter is null || e.Category == _filter).Reverse().ToList();
        var export = Push("Export…", Export, small: true);
        var clear = Push("Clear", () => { Log.Clear(); Live.Invalidate(); }, small: true);
        export.IsEnabled = clear.IsEnabled = Log.Entries.Count > 0;
        var filters = new WrapPanel();
        foreach (var chip in new[] { Filter("Everything", null) }.Concat(Enum.GetValues<ActivityLog.Category>().Select(c => Filter(Title(c), c))))
            filters.Children.Add(chip.WithMargin(0, 0, 8, 8));
        return Column(16,
            PageHeader("Activity", "Connections, prints, faults and commands since Creality Monitor started.", Row(8, export, clear)),
            filters,
            entries.Count == 0
                ? Empty(Icon.Clock, "Nothing recorded yet", "Events appear here as they happen.")
                : Panel(Column(0, [.. entries.Take(Shown).SelectMany(Line).Skip(1)]), 16, 14),
            entries.Count > Shown ? Text($"Showing the latest {Shown} entries. The export contains all of them.", 11.5, color: Theme.Secondary) : null);
    }

    private FrameworkElement Filter(string title, ActivityLog.Category? category) =>
        Push(title, () => { _filter = category; Live.Invalidate(); }, accent: _filter == category, small: true);

    private static string Title(ActivityLog.Category category) => category switch
    {
        ActivityLog.Category.Connection => "Connection", ActivityLog.Category.Print => "Prints", ActivityLog.Category.Fault => "Faults",
        ActivityLog.Category.Camera => "Camera", _ => "Commands",
    };

    private static IEnumerable<UIElement> Line(ActivityLog.Entry entry)
    {
        yield return Divider().WithMargin(0, 8, 0, 8);
        var icon = entry.Category switch
        {
            ActivityLog.Category.Connection => entry.Failed ? Icon.WifiOff : Icon.Wifi, ActivityLog.Category.Print => Icon.Printer,
            ActivityLog.Category.Fault => Icon.Warning, ActivityLog.Category.Camera => Icon.Video, _ => Icon.Sliders,
        };
        var time = entry.Time.ToLocalTime();
        var culture = System.Globalization.CultureInfo.CurrentCulture;
        var stamp = time.Date == DateTime.Today ? time.ToString("T", culture) : time.ToString("g", culture);
        // A job's name is the person's own text and stays as it is.
        var detail = entry.Detail is not { } text ? null : Text(text, 11.5, color: Theme.Secondary, wrap: true, raw: entry.Category == ActivityLog.Category.Print);
        yield return Row(12,
            Icons.Make(icon, 13, entry.Failed ? Theme.Brush(Palette.Failed) : Theme.Secondary).Sized(18).Aligned(vertical: VerticalAlignment.Top).WithMargin(0, 2, 0, 0),
            Grow(Column(2, Text(entry.Text, 12.5, Medium), detail)),
            Column(2, Text(stamp, 11.5, color: Theme.Secondary, digits: true, raw: true).Aligned(HorizontalAlignment.Right),
                PrinterStore.Shared.HasMultiplePrinters ? Text(entry.Printer, 11.5, color: Theme.Tertiary, raw: true).Aligned(HorizontalAlignment.Right) : null));
    }

    private void Export()
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Title = L10n.T("Export the activity log"), FileName = $"CrealityMonitor-{DateTime.Now:yyyy-MM-dd-HHmm}.json",
            Filter = $"{L10n.T("JSON files")}|*.json",
        };
        if (dialog.ShowDialog(Window.GetWindow(this)) != true) return;
        try { File.WriteAllText(dialog.FileName, Log.Export(L10n.T)); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(e.Message, L10n.T("Export the activity log"), MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
