using static Photino.NET.PhotinoWindow;
using System.Runtime.InteropServices;

namespace Photino.NET;

/// <summary>
///     The application: the object that owns the native message loop, the windows that are open and
///     the notifications that outlive any one of them.
/// </summary>
/// <remarks>
///     <see cref="Current" /> is the application every window belongs to. <see cref="Run" /> creates
///     the main window, starts the loop and returns the exit code; a window that calls
///     <see cref="PhotinoWindow.WaitForClose" /> goes through the same path.
/// </remarks>
public sealed class PhotinoApplication
{
    private static PhotinoApplication _current;

    private static readonly CppAppStateDelegate StartupCallback = state => Instance(state).RaiseStartup();
    private static readonly CppShutdownRequestedDelegate ShutdownRequestedCallback = OnShutdownRequested;
    private static readonly CppExitDelegate ExitCallback = OnExit;
    private static readonly CppAppStateDelegate WindowsChangedCallback = state => Instance(state).RaiseWindowsChanged();

    private static readonly CppNotificationIdDelegate NotificationActivatedCallback = (id, state) =>
        Instance(state).RaiseNotificationActivated(id);

    private static readonly CppNotificationActionDelegate NotificationActionCallback = (id, index, state) =>
        Instance(state).RaiseNotificationAction(id, index);

    private static readonly CppNotificationInputDelegate NotificationInputCallback = (id, response, state) =>
        Instance(state).RaiseNotificationInput(id, response);

    private static readonly CppNotificationDismissedDelegate NotificationDismissedCallback = (id, reason, state) =>
        Instance(state).RaiseNotificationDismissed(id, reason);

    private static readonly CppNotificationIdDelegate NotificationFailedCallback = (id, state) =>
        Instance(state).RaiseNotificationFailed(id);

    private readonly object _gate = new();
    private readonly List<PhotinoWindow> _windows = [];
    private readonly Dictionary<int, object> _notificationStates = [];
    private GCHandle _state;
    private bool _started;
    private int _notificationsConfigured;

    private PhotinoApplication()
    {
        Dispatcher = new PhotinoDispatcher();
    }

    /// <summary>The application the current process belongs to.</summary>
    public static PhotinoApplication Current => _current ??= new PhotinoApplication();

    /// <summary>The dispatcher that runs work on the loop thread.</summary>
    public PhotinoDispatcher Dispatcher { get; }

    /// <summary>The first window that was registered, which is the one the loop usually owns.</summary>
    public PhotinoWindow MainWindow
    {
        get
        {
            lock (_gate)
                return _windows.Count > 0 ? _windows[0] : null;
        }
    }

    /// <summary>The windows that are currently open.</summary>
    public IReadOnlyList<PhotinoWindow> Windows
    {
        get
        {
            lock (_gate)
                return _windows.ToArray();
        }
    }

    /// <summary>Whether the message loop is running.</summary>
    public bool IsRunning => Photino_App_IsRunning() != 0;

    /// <summary>The code the loop ended with, after it has ended.</summary>
    public int ExitCode => Photino_App_ExitCode();

    /// <summary>How the application decides to end. Default is <see cref="PhotinoShutdownMode.OnLastWindowClose" />.</summary>
    public PhotinoShutdownMode ShutdownMode { get; set; } = PhotinoShutdownMode.OnLastWindowClose;

    /// <summary>Raised once, before the message loop starts.</summary>
    public event EventHandler Startup;

    /// <summary>Raised when something asks the application to quit; cancel it to stay open.</summary>
    public event EventHandler<PhotinoShutdownRequestedEventArgs>? ShutdownRequested;

    /// <summary>Raised after the loop has ended, with the code it ended with.</summary>
    public event EventHandler<PhotinoExitEventArgs>? Exit;

    /// <summary>Raised when a callback a window handler let through reaches the dispatcher.</summary>
    public event EventHandler<PhotinoDispatcherUnhandledExceptionEventArgs>? DispatcherUnhandledException;

    /// <summary>Raised when a notification is clicked.</summary>
    public event EventHandler<PhotinoNotificationEventArgs>? NotificationActivated;

    /// <summary>Raised when a button on a notification is pressed.</summary>
    public event EventHandler<PhotinoNotificationActionEventArgs>? NotificationActionActivated;

    /// <summary>Raised when text is entered into a notification.</summary>
    public event EventHandler<PhotinoNotificationInputEventArgs>? NotificationInputActivated;

    /// <summary>Raised when a notification goes away without being clicked.</summary>
    public event EventHandler<PhotinoNotificationDismissedEventArgs>? NotificationDismissed;

    /// <summary>Raised when the platform could not show a notification.</summary>
    public event EventHandler<PhotinoNotificationEventArgs>? NotificationFailed;

    /// <summary>
    ///     Creates the window, starts the message loop and returns its exit code. This is what
    ///     <see cref="PhotinoWindow.WaitForClose" /> calls.
    /// </summary>
    public int Run(PhotinoWindow window)
    {
        ArgumentNullException.ThrowIfNull(window);

        return window.WaitForCloseCore();
    }

    /// <summary>
    ///     Starts the message loop for the windows that already exist, without creating another one.
    /// </summary>
    public int Run()
    {
        return EnterLoop(null);
    }

    /// <summary>Asks the application to quit.</summary>
    /// <param name="exitCode">The code the loop reports when it ends.</param>
    /// <param name="force">Skip the <see cref="ShutdownRequested" /> handlers.</param>
    /// <returns>False when a handler cancelled the request.</returns>
    public bool Shutdown(int exitCode = 0, bool force = false) =>
        Photino_App_Shutdown(exitCode, (byte)(force ? 1 : 0)) != 0;

    /// <summary>
    ///     Shows a notification and returns its identifier. A positive value is the identifier,
    ///     <c>0</c> means notifications are disabled, and a negative value is one of the reasons below.
    /// </summary>
    /// <remarks>
    ///     <c>-1</c> is an invalid request, <c>-2</c> means the platform backend could not start, and
    ///     <c>-3</c> means the platform refused to show it.
    /// </remarks>
    public int ShowNotification(string title, string body, string iconPath = null, object state = null)
    {
        var id = Photino_App_ShowNotification(title ?? "", body ?? "", iconPath ?? "");

        if (id > 0 && state is not null)
            lock (_gate)
                _notificationStates[id] = state;

        return id;
    }

    /// <summary>Whether the WebView2 runtime is installed. Always false on the other platforms.</summary>
    public static bool IsWebView2RuntimeAvailable() => Photino_IsWebView2RuntimeAvailable() != 0;

    /// <summary>
    ///     Makes sure a WebView2 runtime is available, installing the one shipped beside the
    ///     application when <paramref name="allowInstall" /> was enabled.
    /// </summary>
    public static bool EnsureWebView2RuntimeAvailable() => Photino_EnsureWebView2RuntimeAvailable() != 0;

    /// <summary>
    ///     Allows the runtime to be installed when it is missing. Off by default; call it before the
    ///     first window is created.
    /// </summary>
    public static void SetWebView2RuntimeAutoInstallEnabled(bool enabled) =>
        Photino_SetWebView2RuntimeInstallAllowed(enabled);

    /// <summary>
    ///     Points the WebView2 runtime at a fixed-version deployment. Call it before the first window
    ///     is created.
    /// </summary>
    public static void SetWebView2RuntimePath(string path) =>
        Photino_SetWebView2RuntimePath(path ?? "");

    /// <summary>
    ///     Reports what this build and the runtime under it are: the OS, the .NET version, the native
    ///     version, the WebView engine and its version.
    /// </summary>
    public PhotinoRuntimeInfo GetRuntimeInfo()
    {
        var size = Marshal.SizeOf<PhotinoRuntimeParameters>();
        var memory = Marshal.AllocHGlobal(size);

        try
        {
            Marshal.StructureToPtr(new PhotinoRuntimeParameters
            {
                Size = (uint)size,
                AbiVersion = PhotinoNativeParameters.AbiVersionValue
            }, memory, false);

            if (Photino_GetRuntimeInfo(memory) == 0)
                return PhotinoRuntimeInfo.Unknown;

            var parameters = Marshal.PtrToStructure<PhotinoRuntimeParameters>(memory);

            string Take(IntPtr value)
            {
                if (value == IntPtr.Zero)
                    return string.Empty;

                try
                {
                    return Marshal.PtrToStringUTF8(value) ?? string.Empty;
                }
                finally
                {
                    Photino_FreeString(value);
                }
            }

            return new PhotinoRuntimeInfo(
                (PhotinoPlatform)parameters.Platform,
                Take(parameters.OsName),
                Take(parameters.OsVersion),
                Take(parameters.OsArch),
                Take(parameters.NativeVersion),
                Take(parameters.WebViewEngine),
                Take(parameters.WebViewVersion),
                Take(parameters.Detail));
        }
        finally
        {
            Marshal.FreeHGlobal(memory);
        }
    }

    internal void Register(PhotinoWindow window)
    {
        lock (_gate)
        {
            if (!_windows.Contains(window))
                _windows.Add(window);
        }
    }

    internal void Unregister(PhotinoWindow window)
    {
        lock (_gate)
            _windows.Remove(window);
    }

    /// <summary>
    ///     Starts the loop once. Every later caller waits for the one that started it, which is what a
    ///     second window calling <c>WaitForClose</c> does.
    /// </summary>
    internal int EnterLoop(PhotinoWindow window)
    {
        if (window is not null)
            Register(window);

        if (_started)
            return Photino_App_Run();

        _started = true;
        EnsureInitialized();

        var code = Photino_App_Run();

        lock (_gate)
        {
            foreach (var open in _windows.ToArray())
                open.MarkClosed();
        }

        Exit?.Invoke(this, new PhotinoExitEventArgs(code));

        return code;
    }

    internal void ConfigureNotifications(string appId, string iconFile, bool enabled)
    {
        if (Interlocked.Exchange(ref _notificationsConfigured, 1) == 0)
        {
            Photino_ConfigureNotifications(IntPtr.Zero, appId ?? "", iconFile ?? "", enabled);
        }
    }

    private void EnsureInitialized()
    {
        if (_state.IsAllocated)
            return;

        _state = GCHandle.Alloc(this);

        var parameters = new PhotinoAppParameters
        {
            Size = (uint)Marshal.SizeOf<PhotinoAppParameters>(),
            AbiVersion = PhotinoNativeParameters.AbiVersionValue,
            AppName = AppName,
            AppIcon = AppIcon ?? "",
            NotificationRegistrationId = NotificationRegistrationId ?? "",
            NotificationsEnabled = true,
            StartupHandler = StartupCallback,
            ShutdownRequestedHandler = ShutdownRequestedCallback,
            ExitHandler = ExitCallback,
            WindowsChangedHandler = WindowsChangedCallback,
            State = GCHandle.ToIntPtr(_state)
        };

        var size = Marshal.SizeOf<PhotinoAppParameters>();
        var memory = Marshal.AllocHGlobal(size);

        try
        {
            Marshal.StructureToPtr(parameters, memory, false);

            if (Photino_App_Initialize(memory) == 0)
                throw new ApplicationException(
                    "The native library refused the application record. The managed and native builds disagree about the ABI.");

            InstallNotificationCallbacks();
        }
        finally
        {
            Marshal.DestroyStructure<PhotinoAppParameters>(memory);
            Marshal.FreeHGlobal(memory);
        }
    }

    private void InstallNotificationCallbacks()
    {
        var parameters = new PhotinoNotificationParameters
        {
            ActivatedHandler = NotificationActivatedCallback,
            ActionHandler = NotificationActionCallback,
            InputHandler = NotificationInputCallback,
            DismissedHandler = NotificationDismissedCallback,
            FailedHandler = NotificationFailedCallback,
            State = GCHandle.ToIntPtr(_state)
        };

        var size = Marshal.SizeOf<PhotinoNotificationParameters>();
        var memory = Marshal.AllocHGlobal(size);

        try
        {
            Marshal.StructureToPtr(parameters, memory, false);
            Photino_App_SetNotificationCallbacks(memory);
        }
        finally
        {
            Marshal.DestroyStructure<PhotinoNotificationParameters>(memory);
            Marshal.FreeHGlobal(memory);
        }
    }

    private static PhotinoApplication Instance(IntPtr state) =>
        GCHandle.FromIntPtr(state).Target as PhotinoApplication ?? Current;

    private void RaiseStartup()
    {
        EnsureNotificationCallbacksOnce();
        Startup?.Invoke(this, EventArgs.Empty);
    }

    private void EnsureNotificationCallbacksOnce()
    {
        // The native side keeps the callback pointers for the process; installing them once the loop
        // runs is enough.
        if (Volatile.Read(ref _notificationsConfigured) == 0)
            Interlocked.Exchange(ref _notificationsConfigured, 1);
    }

    private void RaiseWindowsChanged()
    {
        // The managed list is authoritative; nothing to do beyond letting a subscriber look again.
    }

    private static byte OnShutdownRequested(byte reason, IntPtr state)
    {
        var application = Instance(state);
        var args = new PhotinoShutdownRequestedEventArgs((PhotinoShutdownReason)reason);

        application.ShutdownRequested?.Invoke(application, args);

        return (byte)(args.Cancel ? 1 : 0);
    }

    private static int OnExit(int exitCode, IntPtr state) => exitCode;

    private void RaiseNotificationActivated(int id)
    {
        var state = TakeNotificationState(id);
        NotificationActivated?.Invoke(this, new PhotinoNotificationEventArgs(id, state));
    }

    private void RaiseNotificationAction(int id, int index)
    {
        var state = TakeNotificationState(id);
        NotificationActionActivated?.Invoke(this, new PhotinoNotificationActionEventArgs(id, index, state));
    }

    private void RaiseNotificationInput(int id, string response)
    {
        var state = TakeNotificationState(id);
        NotificationInputActivated?.Invoke(this, new PhotinoNotificationInputEventArgs(id, response, state));
    }

    private void RaiseNotificationDismissed(int id, byte reason)
    {
        var state = TakeNotificationState(id);
        NotificationDismissed?.Invoke(this,
            new PhotinoNotificationDismissedEventArgs(id, (PhotinoNotificationDismissalReason)reason, state));
    }

    private void RaiseNotificationFailed(int id)
    {
        var state = TakeNotificationState(id);
        NotificationFailed?.Invoke(this, new PhotinoNotificationEventArgs(id, state));
    }

    private object TakeNotificationState(int id)
    {
        lock (_gate)
        {
            if (!_notificationStates.Remove(id, out var state))
                return null;

            return state;
        }
    }

    /// <summary>What notifications are attributed to; set by <see cref="PhotinoNotifications" />.</summary>
    internal string AppName { get; set; } = "Photino";

    internal string AppIcon { get; set; }

    internal string NotificationRegistrationId { get; set; }
}
