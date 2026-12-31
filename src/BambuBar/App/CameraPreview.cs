using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using BambuBar.Services;
using BambuBar.UI;
using static BambuBar.UI.Ui;

namespace BambuBar.App;

/// <summary>The camera of the current printer inside the Printer page or the tray panel. Off until it is switched on there. It is
/// placed beside the parts that rebuild with every report, so the picture is never torn down by one.</summary>
public sealed class CameraPreview : ContentControl
{
    private static PrinterStore Store => PrinterStore.Shared;
    /// <summary>How long the browser component is kept for the next look before its memory is given back.</summary>
    private static readonly TimeSpan KeepFor=TimeSpan.FromSeconds(60);

    private readonly CameraView.Place _place;
    private readonly Border _frame;
    private readonly DispatcherTimer _release=new(){Interval=KeepFor};
    private CameraView? _view;
    private string? _serial;
    private readonly Func<bool>? _allowed;

    public CameraPreview(CameraView.Place place,Func<bool>? allowed=null)
    {
        _place=place;_allowed=allowed;Focusable=false;
        _frame=new Border{Background=System.Windows.Media.Brushes.Black,Height=place==CameraView.Place.Panel?200:360};
        Content=Column(8,new Live(()=>_view?.ConnectionState,Heading),_frame);
        _release.Tick+=(_,_)=>{_release.Stop();if(!IsVisible)Release();};
        IsVisibleChanged+=(_,_)=>{if(IsVisible){_release.Stop();Update();}else if(_view is not null)_release.Start();};
        Store.Changed+=Update;
        SettingChanged+=Update;
        Update();
    }

    private static string Key(CameraView.Place place)=>place==CameraView.Place.Panel?"cameraInPanel":"cameraOnPage";
    public static bool IsOn(CameraView.Place place)=>SettingsStore.Shared.GetBool(Key(place))??false;
    public static event Action? SettingChanged;
    public static void Set(CameraView.Place place,bool on)
    {
        SettingsStore.Shared.Set(Key(place),on);
        SettingChanged?.Invoke();
        Live.Invalidate();
    }

    public static string StateText(string state)=>state switch
    {
        "live"=>"Live camera","failed"=>"Camera unavailable","paused"=>"Camera paused","reconnecting"=>"Reconnecting camera…",
        "runtime-unavailable"=>"Camera component unavailable",_=>"Connecting…",
    };

    /// <summary>Shows or hides itself for the setting and the current printer.</summary>
    public void Update()
    {
        var session=Store.Current;
        var show=IsOn(_place)&&session is not null&&Store.IsOnline&&!Store.IsDemo&&_allowed?.Invoke()!=false;
        if(_view is not null&&(!show||_serial!=session!.Id||_view.IsOutdated))Release();
        Visibility=show?Visibility.Visible:Visibility.Collapsed;
        if(!show||!IsVisible||_view is not null)return;
        _serial=session!.Id;
        _view=new CameraView(session,_place);
        _view.StateChanged+=Live.Invalidate;
        _frame.Child=_view;
        Live.Invalidate();
    }

    public void FollowLayout()=>_view?.FollowLayout();

    private UIElement Heading()
    {
        var panel=_place==CameraView.Place.Panel;
        return Row(8,Icons.Make(UI.Icon.Video,12,Theme.Secondary),Text("Camera",12.5,Semibold),
            Grow(Text(StateText(_view?.ConnectionState??"connecting"),11,color:Theme.Secondary)),
            HeaderIcon(UI.Icon.Refresh,()=>_=_view?.Restart(),"Reconnect camera"),
            HeaderIcon(UI.Icon.Window,()=>{Shell.HideFlyout();CameraWindow.Open(_serial);},"Open in a window"),
            HeaderIcon(UI.Icon.Close,()=>Set(_place,false),panel?"Hide the camera in the tray panel":"Hide the camera on this page"));
    }

    private void Release()
    {
        if(_view is null)return;
        _view.StateChanged-=Live.Invalidate;
        _frame.Child=null;
        _view.Dispose();
        _view=null;_serial=null;
    }
}
