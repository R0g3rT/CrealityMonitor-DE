using System.Windows;
using System.Windows.Controls;
using BambuBar.Services;
using static BambuBar.UI.Pages.PageKit;
using static BambuBar.UI.Ui;

namespace BambuBar.UI.Pages;

/// <summary>What Windows announces, and the faults that were told to stay quiet.</summary>
public sealed class NotificationsPage : ContentControl
{
    private static PrinterStore Store => PrinterStore.Shared;

    public NotificationsPage()
    {
        Focusable = false;
        Content = new Live(() => (Store.NotifyFinished, Store.NotifyFailed, Store.NotifyPaused, Store.NotifyStarted, Store.Issues.All, Store.Sessions.Count), Build);
    }

    private static UIElement Build() => Column(22,
        PageHeader("Notifications", "What Windows tells you about your prints."),
        Section("Announce", Panel(Column(12,
            Toggle("Print finished", Store.NotifyFinished, v => Store.NotifyFinished = v),
            Toggle("Print failed, canceled or an error", Store.NotifyFailed, v => Store.NotifyFailed = v),
            Toggle("Print paused (filament runout, user)", Store.NotifyPaused, v => Store.NotifyPaused = v),
            Toggle("Print started", Store.NotifyStarted, v => Store.NotifyStarted = v),
            Note("Notifications appear in Windows' notification center; click one to show that printer. Focus assist and Do Not Disturb can hold them back."),
            Note("The same fault is announced at most once in six hours, or again with the next print.")), 16, 16)),
        Section("Ignored faults", Panel(Ignored(), 16, 16)));

    private static UIElement Ignored()
    {
        if (Store.Issues.All.Count == 0)
            return Note("None. Choose Ignore on a fault to hide it for that printer: in the window, the panel, the widgets and the notifications.");
        return Column(12, [.. Store.Issues.All.Select(item => (UIElement)Row(12,
            Grow(Column(2, Text(item.Text, 12.5, Medium, wrap: true, raw: true),
                Text($"{item.Code} · {Store.Session(item.Serial)?.Config.Name ?? "—"}", 11.5, color: Theme.Secondary, raw: true))),
            Push("Show Again", () => Store.ShowIssueAgain(item), small: true)))]);
    }

    private static FrameworkElement Toggle(string title, bool on, Action<bool> changed) => Row(12, Grow(Text(title, 12.5)), new Switch(on, changed));

    private static TextBlock Note(string text) => Text(text, 11.5, color: Theme.Secondary, wrap: true);
}
