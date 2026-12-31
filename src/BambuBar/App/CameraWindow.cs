using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using BambuBar.Services;
using BambuBar.UI;
using static BambuBar.UI.Ui;

namespace BambuBar.App;

/// <summary>One on-demand camera window per printer, around a <see cref="CameraView"/>.</summary>
public sealed class CameraWindow : Window
{
    private static readonly Dictionary<string,CameraWindow> OpenWindows=[];
    private readonly CameraView _view;
    private readonly TextBlock _state=Text("",12,color:Theme.Secondary);
    private readonly ContentControl _pinHost = new();
    private readonly ContentControl _reconnectHost = new();
    public int StreamGeneration => _view.StreamGeneration;
    public int Frames => _view.Frames;
    public int FrameWidth => _view.FrameWidth;
    public int FrameHeight => _view.FrameHeight;
    public string ConnectionState => _view.ConnectionState;
    public string Diagnostic => _view.Diagnostic;

    public static CameraWindow? Open(string? serial)
    {
        var session=serial is null?PrinterStore.Shared.Current:PrinterStore.Shared.Session(serial);
        if(session is null)return null;
        if(OpenWindows.TryGetValue(session.Id,out var existing)){existing.WindowState=WindowState.Normal;existing.Activate();return existing;}
        var window=new CameraWindow(session);OpenWindows[session.Id]=window;window.Show();return window;
    }
    public static void CloseAll(){foreach(var window in OpenWindows.Values.ToArray())window.Close();}
    private CameraWindow(PrinterSession session)
    {
        var config=session.Config;
        _view=new CameraView(session,CameraView.Place.Window);
        Title=$"{L10n.T("Camera")} · {config.Name} — Creality Monitor";
        Icon=BitmapFrame.Create(new Uri("pack://application:,,,/Resources/CrealityMonitor.ico"));
        Width=860;Height=590;MinWidth=500;MinHeight=360;Background=Theme.Brush(Theme.WindowColor);
        UpdatePin();
        UpdateConnectionControls();
        var heading=Row(12,Grow(Column(4,Text(config.Name,20,Bold,raw:true),Text(config.ModelName+" · "+config.Host,12,color:Theme.Secondary))),
            _pinHost,_reconnectHost).WithMargin(20,16,20,16);
        var footer=Row(8,Grow(Text("Camera pauses when minimized and disconnects when closed.",12,color:Theme.Secondary,wrap:true)),_state).WithMargin(20,10,20,12);
        var dock=new DockPanel();DockPanel.SetDock(heading,Dock.Top);dock.Children.Add(heading);DockPanel.SetDock(footer,Dock.Bottom);dock.Children.Add(footer);dock.Children.Add(_view);Content=dock;
        _view.StateChanged+=UpdateConnectionControls;
        // Do not leave a legacy stream alive after an address or transport change.
        void CheckEndpoint(){if(_view.IsOutdated)Close();}
        session.Changed += CheckEndpoint;
        Closed+=(_,_)=>{session.Changed -= CheckEndpoint;_view.StateChanged-=UpdateConnectionControls;_view.Dispose();OpenWindows.Remove(session.Id);};
    }
    private void UpdatePin()
    {
        _pinHost.Content=ControlButton(Topmost?"Unpin window":"Keep on top",Topmost?BambuBar.UI.Icon.Check:null,()=>{Topmost=!Topmost;UpdatePin();},Topmost?Palette.Accent:null);
        System.Windows.Automation.AutomationProperties.SetName(_pinHost,L10n.T(Topmost?"Pinned above other windows":"Keep on top"));
    }
    private void UpdateConnectionControls()
    {
        _state.Text=L10n.T(CameraPreview.StateText(ConnectionState));
        _reconnectHost.Content=Push("Reconnect camera",()=>_ = _view.Restart(),accent:ConnectionState=="failed");
    }
    internal Task Capture(string file)=>_view.Capture(file);
}
