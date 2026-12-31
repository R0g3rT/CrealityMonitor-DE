using System.Windows;
using System.Windows.Controls;
using BambuBar.App;
using BambuBar.Models;
using BambuBar.Platform;
using BambuBar.Protocol;
using BambuBar.Services;
using BambuBar.UI;
using static BambuBar.UI.Pages.PageKit;
using static BambuBar.UI.Ui;
namespace BambuBar.UI.Pages;
public sealed class SetupPage : ContentControl
{
    private static PrinterStore Store => PrinterStore.Shared;
    private readonly TextBox _host = new() { MinWidth = 220, Padding = new Thickness(8), ToolTip = "Printer IP, ws://host:port or wss://IP" };
    private readonly TextBox _name = new() { MinWidth = 220, Padding = new Thickness(8) };
    private readonly CheckBox _login = new() { Content = "Open Creality Monitor at sign-in", IsChecked = false };
    private bool _busy;
    private bool _suggestedName;
    private bool _expired;
    private int? _scanPercent;
    private NetworkScan.Result? _scan;
    private CancellationTokenSource? _pending;
    private bool UsesWss => Store.SlicerPrinterAt(_host.Text)?.SecureConnection == true ||
        _host.Text.Trim().StartsWith("wss://", StringComparison.OrdinalIgnoreCase);
    private string _message = "Enter the printer IP, or pick a device saved in Creality Print. No cloud account is required.";
    public SetupPage()
    {
        Content = new Live(() => (_busy, _expired, _message, _scanPercent, _scan, Store.SlicerPrinters, Store.Discovered.Count, Store.IsConfigured, UsesWss), Build);
        _host.TextChanged += (_, _) => Live.Invalidate();
        _name.TextChanged += (_, _) => _suggestedName = false;
        _host.KeyDown += (_,e) => { if(e.Key == System.Windows.Input.Key.Enter) Connect(); };
        Unloaded += (_, _) => _pending?.Cancel();
        IsVisibleChanged += (_,_) => { if(IsVisible) { Store.ReloadSlicerPrinters(); if(Navigation.Shared.SetupCandidate is {} d) { Pick(d.Host,d.Name); Navigation.Shared.SetupCandidate=null; } } };
    }
    private UIElement Build()
    {
        _host.IsEnabled = _name.IsEnabled = !_busy;
        _login.Content = L10n.T("Open Creality Monitor at sign-in");
        _host.ToolTip = L10n.T("Printer IP, ws://host:port or wss://IP");
        var rows = new List<UIElement?>
        {
            PageHeader("Add a Creality printer", "Print status, filament and desktop widgets — connected to Creality Print compatible printers."),
            Panel(Text(_message, 13, color: Theme.Secondary, wrap: true),16,14),
            _expired ? Panel(Column(10, Text(PanelViews.ExpiredNote, 12.5, color: Theme.Secondary, wrap: true),
                Row(8, Push("Accept and connect", () => { ExpiredCertificates.Accepted = true; Connect(); }, accent: true), Spacer())), 16, 14) : null,
            SectionLabel("1  Choose a printer"),
            Row(10,Push("Refresh list",Store.ReloadSlicerPrinters),Push("Import Creality settings…",Import)),
            Row(10, Push(_scanPercent is { } percent ? $"Searching… {percent}%" : "Search the network", Scan), Grow(Text("The search asks the addresses in your own network for Creality printers. It takes a few seconds.", 11.5, color: Theme.Secondary, wrap: true))),
        };
        var devices = new StackPanel();
        foreach(var p in Store.SlicerPrinters.Where(p=>Store.Session(p.Serial) is null))
        {
            var modelName = p.ModelName;
            var subtitle = p.DisplayName == modelName ? p.Host! : $"{p.Host} · {modelName}";
            var details = Column(3, Text(p.DisplayName, 12.5, Semibold, raw: true), Text(subtitle, 11.5, color: Theme.Secondary));
            var cover = new CrealityCoverView(modelName, 52, 48);
            var notice = p.SecureConnection ? Text("WSS · Encrypted", 12, Semibold, Theme.Secondary) : null;
            var row = Panel(Row(10, cover, Grow(details), notice), 12, 8);
            devices.Children.Add(Button(row, () => Pick(p.Host!, p.DisplayName, p.Name is null)).WithMargin(0,0,0,6));
        }
        foreach (var d in Store.Discovered.Where(d => Store.Session(d.Serial) is null && Store.SlicerPrinter(d.Serial) is null && Store.SlicerPrinterAt(d.Host) is null))
            devices.Children.Add(FoundRow(d.Name, d.ModelName, d.Host, d.SecureConnection ? "WSS · Encrypted" : null));
        foreach (var host in (_scan?.Expired ?? []).Where(h => Store.SlicerPrinterAt(h) is null))
            devices.Children.Add(FoundRow(L10n.T("Creality printer"), null, host, "Certificate expired"));
        if (_scan is { } scan && _scanPercent is null && scan.Printers.Count + scan.Expired.Count == 0)
            rows.Add(Text("No printer answered in your network. Is it switched on and in the same network as this PC?", 12, color: Theme.Secondary, wrap: true));
        if (devices.Children.Count > 0) rows.Add(new ScrollViewer { Content=devices, MaxHeight=190, VerticalScrollBarVisibility=ScrollBarVisibility.Auto, HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled });
        if (Store.ReadySlicerPrinters.Count > 1)
        {
            var all = Push($"Add all {Store.ReadySlicerPrinters.Count} saved printers", () => Connect(true));
            all.IsEnabled = !_busy;
            rows.Add(all);
        }
        rows.Add(SectionLabel("2  Connection"));
        rows.Add(Row(10,Text("Printer IP",12).Sized(120),Reuse.Place(_host)));
        rows.Add(Row(10,Text("Display name",12).Sized(120),Reuse.Place(_name)));
        rows.Add(Text(UsesWss
            ? "WSS verifies the printer certificate and device identity before connecting."
            : "Enter the printer IP on the same network. Save after the connection check succeeds.", 12, color: Theme.Secondary, wrap: true));
        rows.Add(new Expander { Header=L10n.T("Advanced connection details"), Foreground=Theme.Secondary, FontSize=12, Content=Text("Enter an IP for automatic detection. WSS uses HTTPS device information and a verified certificate. Standard WS uses port 9999 and optional Moonraker on port 7125.",12,color:Theme.Secondary,wrap:true).WithMargin(0,8,0,0) });
        rows.Add(Reuse.Place(_login));
        var button=ControlButton(_busy?"Connecting…":"Connect",null,() => Connect(),Palette.AccentDeep,prominent:true);button.IsEnabled = !_busy;
        rows.Add(Row(12,button,Store.IsConfigured?Push("Cancel",()=>Navigation.Shared.AddingPrinter=false):null));
        AllowDrop=true;
        Drop -= OnDrop; Drop += OnDrop;
        return Column(16,[..rows]);
    }
    private FrameworkElement FoundRow(string name, string? model, string host, string? notice)
    {
        var details = Column(3, Text(name, 12.5, Semibold, raw: true), Text(model is null || model == name ? host : $"{host} · {model}", 11.5, color: Theme.Secondary));
        var row = Panel(Row(10, new CrealityCoverView(model, 52, 48), Grow(details), notice is null ? null : Text(notice, 12, Semibold, Theme.Secondary)), 12, 8);
        return Button(row, () => Pick(host, model is null ? "" : name)).WithMargin(0, 0, 0, 6);
    }
    private async void Scan()
    {
        if (_scanPercent is not null || _busy) return;
        _scanPercent = 0;
        _scan = null;
        Live.Invalidate();
        try
        {
            _scan = await Store.ScanNetwork(p =>
            {
                // Few steps: each one rebuilds the page.
                if (_scanPercent is { } shown && p / 10 != shown / 10) { _scanPercent = p / 10 * 10; Live.Invalidate(); }
            });
        }
        catch (Exception e) when (e is System.Net.NetworkInformation.NetworkInformationException or OperationCanceledException) { _message = $"Connection failed: {e.Message}"; }
        finally { _scanPercent = null; Live.Invalidate(); }
    }
    private void Pick(string host, string name, bool suggested = true)
    {
        if (_busy) return;
        _host.Text = host;
        _name.Text = name;
        // Leave the suggested model visible but let the printer supply its name on connection.
        _suggestedName = suggested;
    }
    private void Import()
    {
        var dialog=new Microsoft.Win32.OpenFileDialog{Title=L10n.T("Choose Creality Print deviceInfo.json"),Filter=$"{L10n.T("Creality device settings")}|deviceInfo.json|{L10n.T("JSON files")}|*.json",InitialDirectory=SlicerImport.SuggestedFolder};
        if (dialog.ShowDialog() == true) ImportDevices(dialog.FileName);
    }
    private void OnDrop(object sender, DragEventArgs e)
    {
        if (e.Data.GetData(DataFormats.FileDrop) is string[] { Length: > 0 } paths) ImportDevices(paths[0]);
    }
    private void ImportDevices(string path)
    {
        var count = Store.ImportSlicerSettings(path);
        _message = $"Imported {count} device entries.";
        Live.Invalidate();
    }
    private async void Connect(bool all = false)
    {
        if (_busy) return;
        var host = _host.Text.Trim();
        if (!all && host.Length == 0)
        {
            _message = "Enter a printer IP to connect";
            Live.Invalidate();
            _host.Focus();
            return;
        }
        using var pending = new CancellationTokenSource();
        _pending = pending;
        _busy = true;
        _expired = false;
        _message = "Checking the printer…";
        Live.Invalidate();
        try
        {
            if (all)
            {
                // Keep the page loaded while a later WSS check awaits network I/O.
                // The first WS printer can make the store configured immediately.
                Navigation.Shared.AddingPrinter = true;
                int failed = await Store.AddAllAsync(Store.ReadySlicerPrinters, pending.Token);
                if (failed > 0)
                {
                    _message = "Some printers could not be verified. Select a printer to retry.";
                    return;
                }
            }
            else
            {
                var device = await Store.InspectPrinter(host, token: pending.Token);
                pending.Token.ThrowIfCancellationRequested();
                Store.Connect(device.ToConfig(_suggestedName ? null : _name.Text));
            }
            if (_login.IsChecked == true && !LoginItem.Shared.IsEnabled) LoginItem.Shared.SetEnabled(true);
            _host.Text = _name.Text = "";
            _message = "Connected. You can add another printer here.";
            Navigation.Shared.AddingPrinter = false;
        }
        catch (OperationCanceledException) when (pending.IsCancellationRequested) { }
        catch (Exception e)
        {
            _expired = (e as PrinterCertificateException ?? e.InnerException as PrinterCertificateException)?.Expired == true;
            _message = $"Connection failed: {(_expired && e.InnerException is PrinterCertificateException inner ? inner.Message : e.Message)}";
        }
        finally
        {
            _pending = null;
            _busy = false;
            Live.Invalidate();
        }
    }
}
