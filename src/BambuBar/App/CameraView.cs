using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using BambuBar.Services;
using BambuBar.Models;
using BambuBar.UI;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using static BambuBar.UI.Ui;

namespace BambuBar.App;

/// <summary>The live picture of one printer, in the camera window, on the Printer page or in the tray panel. It streams only while it
/// can be seen, and only once per printer: the camera window comes first, then the tray panel, then the page. Never changes
/// printer camera settings.</summary>
public sealed class CameraView : ContentControl, IDisposable
{
    public enum Place { Page, Panel, Window }

    private static readonly List<CameraView> All=[];
    private readonly PrinterSession _session;
    private readonly PrinterConfig _config;
    private readonly Place _place;
    private readonly CancellationTokenSource _cancel=new();
    private readonly CameraBridge _bridge=new();
    private readonly WebView2 _browser=new();
    private readonly TextBlock _note=Text("",12,color:Theme.Secondary,wrap:true);
    private Window? _window;
    private bool _initializing,_ready,_running,_closed;
    private int _requestGeneration;
    private int _automaticRetries;
    private CancellationTokenSource? _mediaCancel;

    public int StreamGeneration => _requestGeneration;
    public int Frames { get; private set; }
    public int FrameWidth { get; private set; }
    public int FrameHeight { get; private set; }
    public string ConnectionState { get; private set; }="connecting";
    public string Diagnostic { get; private set; }="created";
    /// <summary>Connecting, live, failed or paused changed.</summary>
    public event Action? StateChanged;

    public CameraView(PrinterSession session,Place place)
    {
        _session=session;_config=session.Config with {};_place=place;
        Focusable=false;HorizontalContentAlignment=HorizontalAlignment.Stretch;VerticalContentAlignment=VerticalAlignment.Stretch;
        _note.TextAlignment=TextAlignment.Center;_note.Margin=new Thickness(16);
        _note.HorizontalAlignment=HorizontalAlignment.Center;_note.VerticalAlignment=VerticalAlignment.Center;
        var grid=new Grid();grid.Children.Add(_note);grid.Children.Add(_browser);Content=grid;
        All.Add(this);
        Loaded+=(_,_)=>
        {
            Watch(Window.GetWindow(this));
            EvaluateAll();
        };
        Unloaded+=(_,_)=>{Watch(null);EvaluateAll();};
        IsVisibleChanged+=(_,_)=>EvaluateAll();
    }

    /// <summary>The address or transport this view was made for no longer applies.</summary>
    public bool IsOutdated => _session.Config.UsesWss != _config.UsesWss || _session.Config.Host != _config.Host;

    private bool CanBeSeen => !_closed && IsLoaded && IsVisible && _window is not null && _window.WindowState!=WindowState.Minimized;

    private void Watch(Window? window)
    {
        if(_window is not null)_window.StateChanged-=OnWindowState;
        _window=window;
        if(_window is not null)_window.StateChanged+=OnWindowState;
    }
    private void OnWindowState(object? sender,EventArgs e)=>EvaluateAll();

    private static void EvaluateAll(){foreach(var view in All.OrderBy(v=>v._place).ToArray())view.Evaluate();}

    private void Evaluate()
    {
        var elsewhere=All.Any(v=>v!=this&&v._session.Id==_session.Id&&v._place>_place&&v.CanBeSeen);
        var run=CanBeSeen&&!elsewhere;
        if(run==_running){if(!run)ShowNote(elsewhere);return;}
        _running=run;
        if(run)
        {
            _note.Text="";
            _browser.Visibility=Visibility.Visible;
            if(_ready)_=Restart();
            else if(!_initializing)_=Initialize();
        }
        else _=Suspend(elsewhere);
    }

    private void ShowNote(bool elsewhere)=>_note.Text=L10n.T(elsewhere?"The camera is shown in another place right now.":"Camera paused");

    private async Task Suspend(bool elsewhere)
    {
        _requestGeneration++;_mediaCancel?.Cancel();SetState("paused");ShowNote(elsewhere);
        if(_ready)
        {
            // Hidden only once it exists: WebView2 can't start in a collapsed control.
            _browser.Visibility=Visibility.Hidden;
            try{await _browser.ExecuteScriptAsync("stop()");}catch(Exception e) when(e is InvalidOperationException or System.Runtime.InteropServices.COMException or ObjectDisposedException){}
        }
        if(!_running)_bridge.Dispose();
    }

    private void SetState(string state){ConnectionState=state;StateChanged?.Invoke();}

    /// <summary>Moves the video to where the layout has it now; it is a window of its own and misses render transforms.</summary>
    public void FollowLayout(){if(_ready&&IsVisible)_browser.UpdateWindowPos();}

    public void Dispose()
    {
        if(_closed)return;
        _closed=true;_running=false;_requestGeneration++;All.Remove(this);Watch(null);
        _cancel.Cancel();_bridge.Dispose();_browser.Dispose();_cancel.Dispose();
        EvaluateAll();
    }

    private async Task Initialize()
    {
        _initializing=true;SetState("connecting");
        try
        {
            Diagnostic="runtime: "+CoreWebView2Environment.GetAvailableBrowserVersionString();
            var environment=await CoreWebView2Environment.CreateAsync(null,Path.Combine(AppPaths.DataDirectory,"CameraWebView"),new CoreWebView2EnvironmentOptions("--autoplay-policy=no-user-gesture-required")).WaitAsync(TimeSpan.FromSeconds(15));
            Diagnostic="environment-ready";
            if(_closed)return;
            await _browser.EnsureCoreWebView2Async(environment).WaitAsync(TimeSpan.FromSeconds(15));
            Diagnostic="controller-ready";
            if(_closed)return;
            var core=_browser.CoreWebView2;
            core.Settings.AreDefaultContextMenusEnabled=false;core.Settings.AreDevToolsEnabled=false;
            core.Settings.IsStatusBarEnabled=false;
            core.PermissionRequested+=(_,e)=>e.State=CoreWebView2PermissionState.Deny;
            core.NewWindowRequested+=(_,e)=>e.Handled=true;
            core.NavigationStarting+=(_,e)=>{Diagnostic="navigation: "+e.Uri.Split(':')[0];if(_ready || !(e.Uri.StartsWith("about:blank",StringComparison.OrdinalIgnoreCase) || e.Uri.StartsWith("data:text/html",StringComparison.OrdinalIgnoreCase)))e.Cancel=true;};
            core.WebMessageReceived+=async (_,e)=>await Message(e.WebMessageAsJson);
            core.NavigationCompleted+=async (_,e)=>{Diagnostic+=" | completed: "+e.IsSuccess+" "+e.WebErrorStatus;if(!_closed&&e.IsSuccess){_ready=true;if(_running)await Restart();else await Suspend(false);}};
            using var stream=typeof(CameraView).Assembly.GetManifestResourceStream("Camera.html")!;
            using var reader=new StreamReader(stream);
            _browser.NavigateToString(await reader.ReadToEndAsync());
        }
        catch(Exception e) when(e is WebView2RuntimeNotFoundException or System.Runtime.InteropServices.COMException or InvalidOperationException or IOException or TimeoutException or OperationCanceledException or DllNotFoundException or BadImageFormatException)
        {
            if(_closed)return;
            Diagnostic+=" | "+e.GetType().Name+": "+e.Message;
            Content=Column(12,Text("Camera component unavailable",_place==Place.Window?22:14,Bold,wrap:true),
                Text("Install Microsoft Edge WebView2 Runtime, then reopen the camera.",12,wrap:true),
                Push("Get WebView2 Runtime",()=>OpenWeb("https://developer.microsoft.com/microsoft-edge/webview2/#download"),small:true)).WithMargin(_place==Place.Window?28:12);
            SetState("runtime-unavailable");
        }
        finally{_initializing=false;}
    }
    private static void OpenWeb(string uri)=>System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(uri){UseShellExecute=true});
    public async Task Restart(bool manual=true)
    {
        if(!_ready||_closed||!_running)return;
        _mediaCancel?.Cancel();
        if(manual)_automaticRetries=0;
        _requestGeneration++;Frames=0;SetState("connecting");
        var secure = _session.Config.UsesWss;
        try { await _browser.ExecuteScriptAsync($"start({JsonSerializer.Serialize(L10n.Language)},{JsonSerializer.Serialize(secure)})"); }
        catch(Exception e) when(e is InvalidOperationException or System.Runtime.InteropServices.COMException or ObjectDisposedException){}
    }
    private async Task Message(string json)
    {
        if(_closed||!_running)return;
        try
        {
            using var doc=JsonDocument.Parse(json);var data=doc.RootElement;
            var type=data.GetProperty("type").GetString();
            if(type=="stats"){Frames=data.GetProperty("frames").GetInt32();FrameWidth=data.GetProperty("width").GetInt32();FrameHeight=data.GetProperty("height").GetInt32();if(Frames>0&&ConnectionState!="live"){SetState("live");ActivityLog.Shared.Add(ActivityLog.Category.Camera,_config.Name,"Camera live");}return;}
            if(type=="state"){if(data.TryGetProperty("detail",out var detail))Diagnostic=detail.GetString()??"";SetState(data.GetProperty("state").GetString()??"unknown");if(ConnectionState=="failed")
                {
                    _mediaCancel?.Cancel();var pending=_requestGeneration;
                    if(_automaticRetries++<2){ConnectionState="reconnecting";StateChanged?.Invoke();await Task.Delay(2000);if(!_closed&&pending==_requestGeneration&&_running)await Restart(false);}
                    else ActivityLog.Shared.Add(ActivityLog.Category.Camera,_config.Name,"Camera unavailable",Diagnostic,true);
                }return;}
            if(type is not ("mse-ready" or "offer") || !_running) return;
            var generation=data.GetProperty("generation").GetInt32();
            _mediaCancel?.Cancel();
            using var cancel=CancellationTokenSource.CreateLinkedTokenSource(_cancel.Token);
            _mediaCancel=cancel;
            var requestGeneration=_requestGeneration;
            void Send(string type,string value)
            {
                if(!_closed && requestGeneration==_requestGeneration && !cancel.IsCancellationRequested)
                    _browser.CoreWebView2.PostWebMessageAsJson(JsonSerializer.Serialize(new{type,generation,value}));
            }
            try
            {
                if (type == "offer")
                {
                    var sdp = data.GetProperty("sdp").GetString() ?? "";
                    var answer = await _session.CameraAnswer(sdp, cancel.Token);
                    Send("answer", answer);
                    return;
                }
                if (_session.Config.UsesWss) throw new IOException("Secure camera requires WebRTC");
                var codecs = data.GetProperty("codecs").GetString() ?? "";
                if (codecs.Length > 512) return;
                await _bridge.Start(_session.Config,cancel.Token);
                using var socket=new System.Net.WebSockets.ClientWebSocket();
                socket.Options.SetRequestHeader("Authorization",_bridge.Authorization);
                await socket.ConnectAsync(_bridge.StreamUri,cancel.Token);
                var request=Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new{type="mse",value=codecs}));
                await socket.SendAsync(request,System.Net.WebSockets.WebSocketMessageType.Text,true,cancel.Token);
                var buffer=new byte[64*1024];
                while(!cancel.IsCancellationRequested)
                {
                    using var message=new MemoryStream();
                    System.Net.WebSockets.WebSocketReceiveResult result;
                    do
                    {
                        result=await socket.ReceiveAsync(new ArraySegment<byte>(buffer),cancel.Token);
                        if(result.MessageType==System.Net.WebSockets.WebSocketMessageType.Close)throw new IOException("Camera stream closed");
                        message.Write(buffer,0,result.Count);
                        if(message.Length>4*1024*1024)throw new IOException("Oversized video fragment");
                    }while(!result.EndOfMessage);
                    if(result.MessageType==System.Net.WebSockets.WebSocketMessageType.Binary)Send("fragment",Convert.ToBase64String(message.ToArray()));
                    else
                    {
                        using var reply=JsonDocument.Parse(message.ToArray());
                        var kind=reply.RootElement.GetProperty("type").GetString();
                        var value=reply.RootElement.GetProperty("value").GetString()??"";
                        if(kind is "mse" or "error")Send(kind,value);
                    }
                }
            }
            catch(Exception e) when(e is HttpRequestException or IOException or OperationCanceledException or System.Net.WebSockets.WebSocketException or System.ComponentModel.Win32Exception or System.Net.Sockets.SocketException)
            {
                if(!cancel.IsCancellationRequested){Diagnostic=e.GetType().Name+": "+e.Message;Send("error",type == "offer" ? (e is IOException ? e.Message : e.GetType().Name) : "Video connection unavailable");}
            }
            finally{if(ReferenceEquals(_mediaCancel,cancel))_mediaCancel=null;}
        }
        catch(Exception e) when(e is JsonException or InvalidOperationException or System.Runtime.InteropServices.COMException) { }
    }
    internal async Task Capture(string file)
    {
        if(!_ready||_closed)return;
        using var stream=File.Create(file);
        await _browser.CoreWebView2.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,stream);
    }
}
