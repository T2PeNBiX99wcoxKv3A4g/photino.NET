using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Photino.NET;

// The newer surface: explicit initialization, a unified window state, navigation events and the
// browser settings that are not part of the constructor.
public partial class PhotinoWindow
{
    private GCHandle _stateHandle;
    private bool _closed;

    /// <summary>
    ///     Creates the native window and its page without showing the window, so the page can load
    ///     while a splash screen or the application shell is still being prepared. Call
    ///     <see cref="Show" /> when it is ready.
    /// </summary>
    public PhotinoWindow Initialize()
    {
        _startupParameters.ShowOnInitialize = false;
        EnsureNativeWindow();
        return this;
    }

    /// <summary>
    ///     Shows the window, creating it first when <see cref="Initialize" /> was not called, and
    ///     applies the state the constructor asked for.
    /// </summary>
    public PhotinoWindow Show()
    {
        EnsureNativeWindow();

        if (_nativeInstance != IntPtr.Zero)
            Invoke(() => Photino_Show(_nativeInstance));

        return this;
    }

    /// <summary>
    ///     Hides the window without closing it or destroying its browser. <see cref="Show" /> brings
    ///     it back; a closed window cannot be shown again.
    /// </summary>
    public PhotinoWindow Hide()
    {
        if (_nativeInstance != IntPtr.Zero)
            Invoke(() => Photino_Hide(_nativeInstance));

        return this;
    }

    /// <summary>Whether the window is on screen.</summary>
    public bool IsVisible
    {
        get
        {
            if (_nativeInstance == IntPtr.Zero)
                return false;

            var visible = false;
            Invoke(() => Photino_GetVisible(_nativeInstance, out visible));
            return visible;
        }
    }

    /// <summary>Whether the window was closed.</summary>
    public bool IsClosed => _closed;

    /// <summary>Whether the native window has been created.</summary>
    public bool IsInitialized => _nativeInstance != IntPtr.Zero;

    /// <summary>The handle the native side knows this window by, for calls that name a window.</summary>
    internal IntPtr NativeInstance => _nativeInstance;

    /// <summary>
    ///     The window state, native-driven: a transition the platform really made is what it reports.
    /// </summary>
    public PhotinoWindowState WindowState
    {
        get
        {
            if (_nativeInstance == IntPtr.Zero)
                return PhotinoWindowState.Normal;

            byte state = 0;
            Invoke(() => Photino_GetWindowState(_nativeInstance, out state));
            return (PhotinoWindowState)state;
        }
        set
        {
            if (_nativeInstance == IntPtr.Zero)
                throw new ApplicationException(
                    "WindowState cannot be set until after the Photino window is initialized.");

            Invoke(() => Photino_SetWindowState(_nativeInstance, (byte)value));
        }
    }

    /// <summary>Maximizes the window.</summary>
    public PhotinoWindow Maximize()
    {
        if (_nativeInstance != IntPtr.Zero)
            Invoke(() => Photino_Maximize(_nativeInstance));

        return this;
    }

    /// <summary>Minimizes the window.</summary>
    public PhotinoWindow Minimize()
    {
        if (_nativeInstance != IntPtr.Zero)
            Invoke(() => Photino_Minimize(_nativeInstance));

        return this;
    }

    /// <summary>Brings the window back to its normal state.</summary>
    public PhotinoWindow RestoreWindow()
    {
        if (_nativeInstance != IntPtr.Zero)
            Invoke(() => Photino_SetWindowState(_nativeInstance, (byte)PhotinoWindowState.Normal));

        return this;
    }

    /// <summary>Brings the window to the front and gives it the keyboard focus.</summary>
    public PhotinoWindow Activate()
    {
        if (_nativeInstance != IntPtr.Zero)
            Invoke(() => Photino_Activate(_nativeInstance));

        return this;
    }

    /// <summary>
    ///     Starts the platform's own move loop, for a window whose title bar the page draws itself.
    ///     On Linux the window manager needs the original pointer event, so use the native drag
    ///     regions instead.
    /// </summary>
    public PhotinoWindow BeginWindowDrag()
    {
        if (_nativeInstance != IntPtr.Zero)
            Invoke(() => Photino_BeginWindowDrag(_nativeInstance));

        return this;
    }

    /// <summary>Starts the platform's own resize loop for one edge or corner.</summary>
    public PhotinoWindow BeginWindowResize(string edge)
    {
        var name = (edge ?? "").Replace(" ", "").Replace("-", "").Replace("_", "");

        if (!Enum.TryParse<PhotinoWindowHitTestCode>(name, true, out var hitTest))
            throw new ArgumentException($"Unknown window edge '{edge}'.", nameof(edge));

        return BeginWindowResize(hitTest);
    }

    /// <summary>Starts the platform's own resize loop for one edge or corner.</summary>
    public PhotinoWindow BeginWindowResize(PhotinoWindowHitTestCode edge)
    {
        if (_nativeInstance != IntPtr.Zero)
            Invoke(() => Photino_BeginWindowResize(_nativeInstance, (int)edge));

        return this;
    }

    /// <summary>Loads a page from an HTML string. The older name is <see cref="LoadRawString" />.</summary>
    public PhotinoWindow LoadString(string content) => LoadRawString(content);

    /// <summary>
    ///     The folder the browser keeps its profile in: cookies, cache, local storage. On Windows this
    ///     is the WebView2 user data folder.
    /// </summary>
    public string? UserDataFolder
    {
        get => TemporaryFilesPath;
        set => TemporaryFilesPath = value;
    }

    /// <summary>Sets the user data folder. The older name is <see cref="SetTemporaryFilesPath" />.</summary>
    public PhotinoWindow SetUserDataFolder(string path) => SetTemporaryFilesPath(path);

    /// <summary>Whether the page may zoom (Ctrl + wheel). Windows only.</summary>
    public bool ZoomEnabled
    {
        get
        {
            if (_nativeInstance == IntPtr.Zero)
                return _startupParameters.ZoomEnabled;

            var enabled = false;
            Invoke(() => Photino_GetZoomEnabled(_nativeInstance, out enabled));
            return enabled;
        }
        set => SetZoomEnabled(value);
    }

    public PhotinoWindow SetZoomEnabled(bool enabled)
    {
        _startupParameters.ZoomEnabled = enabled;
        _zoomEnabled = enabled;

        if (_nativeInstance != IntPtr.Zero)
            Invoke(() => Photino_SetZoomEnabled(_nativeInstance, enabled));

        return this;
    }

    /// <summary>Whether the browser's status bar (the link URL on hover) is shown. Windows only.</summary>
    public bool StatusBarEnabled
    {
        get
        {
            if (_nativeInstance == IntPtr.Zero)
                return _startupParameters.StatusBarEnabled;

            var enabled = false;
            Invoke(() => Photino_GetStatusBarEnabled(_nativeInstance, out enabled));
            return enabled;
        }
        set => SetStatusBarEnabled(value);
    }

    public PhotinoWindow SetStatusBarEnabled(bool enabled)
    {
        _startupParameters.StatusBarEnabled = enabled;
        _statusBarEnabled = enabled;

        if (_nativeInstance != IntPtr.Zero)
            Invoke(() => Photino_SetStatusBarEnabled(_nativeInstance, enabled));

        return this;
    }

    /// <summary>Whether the browser fills in forms by itself. Windows only.</summary>
    public bool GeneralAutofillEnabled
    {
        get
        {
            if (_nativeInstance == IntPtr.Zero)
                return _startupParameters.GeneralAutofillEnabled;

            var enabled = false;
            Invoke(() => Photino_GetGeneralAutofillEnabled(_nativeInstance, out enabled));
            return enabled;
        }
        set => SetGeneralAutofillEnabled(value);
    }

    public PhotinoWindow SetGeneralAutofillEnabled(bool enabled)
    {
        _startupParameters.GeneralAutofillEnabled = enabled;
        _generalAutofillEnabled = enabled;

        if (_nativeInstance != IntPtr.Zero)
            Invoke(() => Photino_SetGeneralAutofillEnabled(_nativeInstance, enabled));

        return this;
    }

    /// <summary>Whether the browser may save passwords. Windows only.</summary>
    public bool PasswordAutosaveEnabled
    {
        get
        {
            if (_nativeInstance == IntPtr.Zero)
                return _startupParameters.PasswordAutosaveEnabled;

            var enabled = false;
            Invoke(() => Photino_GetPasswordAutosaveEnabled(_nativeInstance, out enabled));
            return enabled;
        }
        set => SetPasswordAutosaveEnabled(value);
    }

    public PhotinoWindow SetPasswordAutosaveEnabled(bool enabled)
    {
        _startupParameters.PasswordAutosaveEnabled = enabled;
        _passwordAutosaveEnabled = enabled;

        if (_nativeInstance != IntPtr.Zero)
            Invoke(() => Photino_SetPasswordAutosaveEnabled(_nativeInstance, enabled));

        return this;
    }

    /// <summary>Whether the browser checks the reputation of the pages it loads. Windows only.</summary>
    public bool ReputationCheckingRequired
    {
        get
        {
            if (_nativeInstance == IntPtr.Zero)
                return _startupParameters.ReputationCheckingRequired;

            var required = false;
            Invoke(() => Photino_GetReputationCheckingRequired(_nativeInstance, out required));
            return required;
        }
        set => SetReputationCheckingRequired(value);
    }

    public PhotinoWindow SetReputationCheckingRequired(bool required)
    {
        _startupParameters.ReputationCheckingRequired = required;
        _reputationCheckingRequired = required;

        if (_nativeInstance != IntPtr.Zero)
            Invoke(() => Photino_SetReputationCheckingRequired(_nativeInstance, required));

        return this;
    }

    /// <summary>
    ///     Chromeless, but keeping the platform frame: the shell and tiling window managers still see
    ///     an ordinary window, and only the title bar goes away. Windows only for now.
    /// </summary>
    public bool ChromelessKeepFrame
    {
        get => _startupParameters.ChromelessKeepFrame;
        set => _startupParameters.ChromelessKeepFrame = value;
    }

    /// <summary>Removes the native title bar, optionally keeping the frame.</summary>
    public PhotinoWindow SetChromeless(bool chromeless, bool keepFrame)
    {
        Chromeless = chromeless;
        ChromelessKeepFrame = keepFrame;
        return this;
    }

    /// <summary>
    ///     Opens the browser's own developer tools. Returns false when they could not be opened: no
    ///     page yet, or a platform that only allows inspection (macOS).
    /// </summary>
    public bool OpenDevTools()
    {
        if (_nativeInstance == IntPtr.Zero)
            return false;

        byte opened = 0;
        Invoke(() => opened = Photino_OpenDevTools(_nativeInstance));

        return opened != 0;
    }

    /// <summary>Raised when the page asks for a permission; set <see cref="PhotinoPermissionRequestEventArgs.State" /> to decide.</summary>
    public event EventHandler<PhotinoPermissionRequestEventArgs>? PermissionRequested;

    /// <summary>Raised when a browser process fails, so the application can reload or report it.</summary>
    public event EventHandler<PhotinoProcessFailedEventArgs>? ProcessFailed;

    /// <summary>Opens a URL in the user's default browser.</summary>
    public bool OpenExternal(string url)
    {
        if (_nativeInstance == IntPtr.Zero)
            return false;

        byte opened = 0;
        Invoke(() => opened = Photino_OpenExternal(_nativeInstance, url));

        return opened != 0;
    }

    /// <summary>
    ///     Runs a script and completes with its result: JSON where the engine can produce it, and
    ///     null when the script could not run.
    /// </summary>
    public Task<string?> ExecuteScriptAsync(string script)
    {
        if (_nativeInstance == IntPtr.Zero)
            return Task.FromResult<string?>(null);

        var completion = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var handle = GCHandle.Alloc(completion);
        var pointer = GCHandle.ToIntPtr(handle);

        var callback = new CppScriptResultDelegate((success, resultPtr, state) =>
        {
            if (ScriptCallbacks.TryRemove(state, out var entry))
                entry.Handle.Free();

            completion.TrySetResult(success != 0 ? ReadNativeString(resultPtr) : null);
        });

        ScriptCallbacks[pointer] = (callback, handle);

        Invoke(() => Photino_ExecuteScriptAsync(_nativeInstance, script,
            Marshal.GetFunctionPointerForDelegate(callback), pointer));

        return completion.Task;
    }

    private static byte OnPermissionRequested(byte kind, IntPtr originPtr, IntPtr state)
    {
        var window = FromState(state);
        var args = new PhotinoPermissionRequestEventArgs((PhotinoPermissionKind)kind, ReadNativeString(originPtr));

        window?.PermissionRequested?.Invoke(window, args);

        return (byte)(args?.State ?? PhotinoPermissionState.Default);
    }

    private static void OnProcessFailed(byte kind, IntPtr state)
    {
        var window = FromState(state);

        window?.ProcessFailed?.Invoke(window, new PhotinoProcessFailedEventArgs((PhotinoProcessFailureKind)kind));
    }

    private static PhotinoWindow? FromState(IntPtr state) =>
        state == IntPtr.Zero ? null : GCHandle.FromIntPtr(state).Target as PhotinoWindow;

    // Kept until the engine answers, so the delegate and the completion it carries stay alive.
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<IntPtr, (CppScriptResultDelegate Callback, GCHandle Handle)>
        ScriptCallbacks = new();

    internal static readonly CppPermissionDelegate PermissionCallback = OnPermissionRequested;
    internal static readonly CppProcessFailedDelegate ProcessFailedCallback = OnProcessFailed;

    //CHROMELESS REGIONS (Linux)
    /// <summary>
    ///     Sets one band across the top of a chromeless window as its title bar, which is what makes
    ///     the window draggable on Wayland. The band follows the window size.
    /// </summary>
    public PhotinoWindow SetLinuxChromelessDragRegion(int height, int leftInset = 0, int topInset = 0,
        int rightInset = 0)
    {
        EnsureLinuxSupport();

        if (_nativeInstance != IntPtr.Zero)
            Invoke(() => Photino_SetLinuxChromelessDragRegion(_nativeInstance, height, leftInset, topInset,
                rightInset));

        return this;
    }

    /// <summary>
    ///     Replaces every drag and no-drag region of a chromeless window. No-drag wins, which is how a
    ///     title bar keeps its buttons clickable.
    /// </summary>
    public PhotinoWindow SetLinuxChromelessDragRegions(PhotinoLayoutRegion[] drag,
        PhotinoLayoutRegion[]? noDrag = null)
    {
        EnsureLinuxSupport();

        drag ??= [];
        noDrag ??= [];

        if (_nativeInstance != IntPtr.Zero)
            Invoke(() => Photino_SetLinuxChromelessDragRegions(_nativeInstance, drag, drag.Length, noDrag,
                noDrag.Length));

        return this;
    }

    /// <summary>
    ///     Sets how many pixels at each edge start a resize. The web view leaves that border out of its
    ///     input region, so the window underneath receives the pointer there.
    /// </summary>
    public PhotinoWindow SetLinuxChromelessResizeBorderThickness(int thickness)
    {
        EnsureLinuxSupport();

        if (_nativeInstance != IntPtr.Zero)
            Invoke(() => Photino_SetLinuxChromelessResizeBorderThickness(_nativeInstance, thickness));

        return this;
    }

    private static void EnsureLinuxSupport()
    {
        if (!IsLinuxPlatform)
            throw new PlatformNotSupportedException(
                "Chromeless regions are a Linux mechanism. On Windows and macOS use BeginWindowDrag and BeginWindowResize.");
    }

    //EVENTS

    /// <summary>Raised when the native window has been closed.</summary>
    public event EventHandler? Closed;

    /// <summary>Raised when the window state really changed.</summary>
    public event EventHandler<PhotinoStateChangedEventArgs>? StateChanged;

    /// <summary>Raised when the window enters or leaves full screen.</summary>
    public event EventHandler<bool>? FullScreenChanged;

    /// <summary>Raised before a top-level navigation starts; cancel it to stay on the page.</summary>
    public event EventHandler<PhotinoNavigationStartingEventArgs>? NavigationStarting;

    /// <summary>Raised when the page asks for a window of its own.</summary>
    public event EventHandler<PhotinoNewWindowRequestedEventArgs>? NewWindowRequested;

    /// <summary>Raised when a top-level page starts loading.</summary>
    public event EventHandler<string>? ContentLoading;

    /// <summary>Raised after each completed top-level load.</summary>
    public event EventHandler<string>? ContentLoaded;

    /// <summary>Raised once, after the first top-level load finished.</summary>
    public event EventHandler<string>? InitialContentLoaded;

    public PhotinoWindow RegisterClosedHandler(EventHandler handler)
    {
        Closed += handler;
        return this;
    }

    public PhotinoWindow RegisterStateChangedHandler(EventHandler<PhotinoStateChangedEventArgs> handler)
    {
        StateChanged += handler;
        return this;
    }

    public PhotinoWindow RegisterFullScreenChangedHandler(EventHandler<bool> handler)
    {
        FullScreenChanged += handler;
        return this;
    }

    public PhotinoWindow RegisterNavigationStartingHandler(EventHandler<PhotinoNavigationStartingEventArgs> handler)
    {
        NavigationStarting += handler;
        return this;
    }

    public PhotinoWindow RegisterNewWindowRequestedHandler(EventHandler<PhotinoNewWindowRequestedEventArgs> handler)
    {
        NewWindowRequested += handler;
        return this;
    }

    public PhotinoWindow RegisterContentLoadingHandler(EventHandler<string> handler)
    {
        ContentLoading += handler;
        return this;
    }

    public PhotinoWindow RegisterContentLoadedHandler(EventHandler<string> handler)
    {
        ContentLoaded += handler;
        return this;
    }

    public PhotinoWindow RegisterInitialContentLoadedHandler(EventHandler<string> handler)
    {
        InitialContentLoaded += handler;
        return this;
    }

    //CALLBACKS FROM THE NATIVE LAYER

    internal void OnClosed(IntPtr state)
    {
        _closed = true;

        Closed?.Invoke(this, EventArgs.Empty);

        PhotinoApplication.Current.NotifyWindowClosed(this);

        if (_stateHandle.IsAllocated)
            _stateHandle.Free();
    }

    internal void OnStateChanged(byte oldState, byte newState, IntPtr state)
    {
        StateChanged?.Invoke(this,
            new PhotinoStateChangedEventArgs((PhotinoWindowState)oldState, (PhotinoWindowState)newState));
    }

    internal void OnFullScreenChanged(byte fullScreen, IntPtr state)
    {
        FullScreenChanged?.Invoke(this, fullScreen != 0);
    }

    internal byte OnNavigationStarting(IntPtr uriPtr, IntPtr state)
    {
        var uri = ReadNativeString(uriPtr);
        var args = new PhotinoNavigationStartingEventArgs(uri);
        NavigationStarting?.Invoke(this, args);
        return (byte)(args.Cancel ? 1 : 0);
    }

    internal byte OnNewWindowRequested(IntPtr uriPtr, IntPtr state)
    {
        var uri = ReadNativeString(uriPtr);
        var args = new PhotinoNewWindowRequestedEventArgs(uri);
        NewWindowRequested?.Invoke(this, args);
        return (byte)(args.Handled ? 1 : 0);
    }

    internal void OnContentLoading(IntPtr uriPtr, IntPtr state) => ContentLoading?.Invoke(this, ReadNativeString(uriPtr));

    internal void OnContentLoaded(IntPtr uriPtr, IntPtr state) => ContentLoaded?.Invoke(this, ReadNativeString(uriPtr));

    internal void OnInitialContentLoaded(IntPtr uriPtr, IntPtr state) => InitialContentLoaded?.Invoke(this, ReadNativeString(uriPtr));

    /// <summary>Marks the window closed when the application loop ends with it still open.</summary>
    internal void MarkClosed()
    {
        if (_closed)
            return;

        _closed = true;

        if (_stateHandle.IsAllocated)
            _stateHandle.Free();
    }

    private bool _zoomEnabled = true;
    private bool _statusBarEnabled = true;
    private bool _generalAutofillEnabled = true;
    private bool _passwordAutosaveEnabled = true;
    private bool _reputationCheckingRequired = true;
}
