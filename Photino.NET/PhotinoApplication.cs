using static Photino.NET.PhotinoWindow;
using System.Runtime.ExceptionServices;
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
    private static PhotinoApplication? _current;

    private static readonly CppAppStateDelegate StartupCallback = state => Instance(state).RaiseStartup();
    private static readonly CppShutdownRequestedDelegate ShutdownRequestedCallback = OnShutdownRequested;
    private static readonly CppExitDelegate ExitCallback = OnExit;
    private static readonly CppAppStateDelegate WindowsChangedCallback = state => Instance(state).RaiseWindowsChanged();

    private static readonly CppNotificationIdDelegate NotificationActivatedCallback = (id, state) =>
        Instance(state).RaiseNotificationActivated(id);

    private static readonly CppNotificationActionDelegate NotificationActionCallback = (id, index, state) =>
        Instance(state).RaiseNotificationAction(id, index);

    private static readonly CppNotificationInputDelegate NotificationInputCallback = (id, response, state) =>
        Instance(state).RaiseNotificationInput(id, PhotinoWindow.ReadNativeString(response));

    private static readonly CppNotificationDismissedDelegate NotificationDismissedCallback = (id, reason, state) =>
        Instance(state).RaiseNotificationDismissed(id, reason);

    private static readonly CppNotificationIdDelegate NotificationFailedCallback = (id, state) =>
        Instance(state).RaiseNotificationFailed(id);

    private readonly object _gate = new();
    private readonly List<PhotinoWindow> _windows = [];
    private readonly Dictionary<int, object?> _notificationStates = [];
    private GCHandle _state;
    private bool _started;
    private int _loopThreadId;
    private int _notificationsConfigured;

    private PhotinoApplication()
    {
        Dispatcher = new PhotinoDispatcher();
    }

    /// <summary>The application the current process belongs to.</summary>
    public static PhotinoApplication Current => _current ??= new PhotinoApplication();

    /// <summary>The dispatcher that runs work on the loop thread.</summary>
    public PhotinoDispatcher Dispatcher { get; }

    /// <summary>The ABI version the loaded native library speaks.</summary>
    public static uint NativeAbiVersion => Photino_AbiVersion();

    /// <summary>The size of the window record the native library reads.</summary>
    public static nuint NativeRecordSize => Photino_AbiSize();

    /// <summary>The size of the application record the native library reads.</summary>
    public static nuint NativeApplicationRecordSize => Photino_AbiAppSize();

    /// <summary>The size of the diagnostics record the native library fills in.</summary>
    public static nuint NativeRuntimeInfoRecordSize => Photino_AbiRuntimeInfoSize();

    /// <summary>The first window that was registered, which is the one the loop usually owns.</summary>
    public PhotinoWindow? MainWindow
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
    public event EventHandler? Startup;

    /// <summary>Raised when something asks the application to quit; cancel it to stay open.</summary>
    public event EventHandler<PhotinoShutdownRequestedEventArgs>? ShutdownRequested;

    /// <summary>Raised after the loop has ended, with the code it ended with.</summary>
    public event EventHandler<PhotinoExitEventArgs>? Exit;

    /// <summary>Raised when a callback a window handler let through reaches the dispatcher.</summary>
    public event EventHandler<PhotinoDispatcherUnhandledExceptionEventArgs>? DispatcherUnhandledException;

    /// <summary>
    ///     The exception that ended the loop, when a dispatched callback failed and nothing handled
    ///     it.
    /// </summary>
    public Exception? LastUnhandledException { get; private set; }

    /// <summary>Reports a failed dispatched callback and stops the application unless handled.</summary>
    internal void ReportDispatcherException(Exception exception)
    {
        var args = new PhotinoDispatcherUnhandledExceptionEventArgs(exception);

        DispatcherUnhandledException?.Invoke(this, args);

        if (args.Handled)
            return;

        LastUnhandledException = exception;
        Shutdown();
    }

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
    ///     Creates the window on the thread that owns the message loop and runs until the application
    ///     ends. On Windows, a caller that is not in a single-threaded apartment gets a dedicated STA
    ///     thread for the window and the loop, so a console or top-level program needs no
    ///     <c>[STAThread]</c>.
    /// </summary>
    public int Run(Func<PhotinoWindow> create)
    {
        ArgumentNullException.ThrowIfNull(create);

        if (!OperatingSystem.IsWindows() || Thread.CurrentThread.GetApartmentState() == ApartmentState.STA)
            return Run(create());

        return RunOnStaThread(create);
    }

    /// <summary>
    ///     The asynchronous form of <see cref="Run(Func{PhotinoWindow})" />: the loop runs on its own
    ///     thread and the task completes with the exit code when it ends.
    /// </summary>
    public Task<int> RunAsync(Func<PhotinoWindow> create)
    {
        ArgumentNullException.ThrowIfNull(create);

        var completion = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);

        var thread = new Thread(() =>
        {
            try
            {
                completion.TrySetResult(Run(create));
            }
            catch (Exception exception)
            {
                completion.TrySetException(exception);
            }
        })
        {
            IsBackground = false,
            Name = "Photino application"
        };

        // The loop needs a single-threaded apartment on Windows; the other platforms have no
        // apartment model, and setting it there throws.
        if (OperatingSystem.IsWindows())
            thread.SetApartmentState(ApartmentState.STA);

        thread.Start();

        return completion.Task;
    }

    /// <summary>
    ///     Runs the whole application on a thread of its own. The window is created there too: an
    ///     HWND belongs to the thread that created it, so creating it on the caller and pumping the
    ///     loop elsewhere would not work.
    /// </summary>
    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    private int RunOnStaThread(Func<PhotinoWindow> create)
    {
        var exitCode = 0;
        ExceptionDispatchInfo? failure = null;

        var thread = new Thread(() =>
        {
            try
            {
                exitCode = Run(create());
            }
            catch (Exception exception)
            {
                failure = ExceptionDispatchInfo.Capture(exception);
            }
        })
        {
            IsBackground = false,
            Name = "Photino STA"
        };

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        failure?.Throw();

        return exitCode;
    }

    /// <summary>
    ///     Starts the message loop for the windows that already exist, without creating another one.
    /// </summary>
    public int Run()
    {
        if (Windows.Count == 0)
            throw new InvalidOperationException(
                "There is no window to run. Create one first, or call Run(Func<PhotinoWindow>).");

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
    public int ShowNotification(string title, string body, string? iconPath = null, object? state = null)
    {
        var id = Photino_App_ShowNotification(title ?? "", body ?? "", iconPath ?? "");

        if (id > 0 && state is not null)
            lock (_gate)
                _notificationStates[id] = state;

        return id;
    }

    /// <summary>
    ///     Shows a notification with one button, and returns its identifier like
    ///     <see cref="ShowNotification(string, string, string, object)" />. The button is supported on
    ///     Windows and Linux; on macOS the plain notification is shown instead.
    /// </summary>
    public int ShowNotification(string title, string body, string? iconPath, object? state, string? buttonLabel,
        string? inputPlaceholder = null, string? inputButtonLabel = null)
    {
        if (string.IsNullOrEmpty(buttonLabel) && string.IsNullOrEmpty(inputPlaceholder))
            return ShowNotification(title, body, iconPath, state);

        var parameters = new PhotinoNotificationShowParameters
        {
            Size = (uint)Marshal.SizeOf<PhotinoNotificationShowParameters>(),
            AbiVersion = PhotinoNativeParameters.AbiVersionValue,
            Title = title ?? "",
            Body = body ?? "",
            Icon = iconPath ?? "",
            ButtonLabel = buttonLabel ?? "",
            InputPlaceholder = inputPlaceholder ?? "",
            InputButtonLabel = inputButtonLabel ?? ""
        };

        var size = Marshal.SizeOf<PhotinoNotificationShowParameters>();
        var memory = Marshal.AllocHGlobal(size);
        int id;

        try
        {
            Marshal.StructureToPtr(parameters, memory, false);
            id = Photino_App_ShowNotificationEx(memory);
        }
        finally
        {
            Marshal.DestroyStructure<PhotinoNotificationShowParameters>(memory);
            Marshal.FreeHGlobal(memory);
        }

        if (id > 0 && state is not null)
            lock (_gate)
                _notificationStates[id] = state;

        return id;
    }

    /// <summary>Opens a URL in the user's default browser, without needing a window.</summary>
    public static bool OpenExternal(string url) => Photino_OpenExternal(IntPtr.Zero, url) != 0;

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

    internal void NotifyWindowClosed(PhotinoWindow window)
    {
        var wasMainWindow = ReferenceEquals(MainWindow, window);

        Unregister(window);

        var shouldQuit = ShutdownMode switch
        {
            PhotinoShutdownMode.OnMainWindowClose => wasMainWindow,
            PhotinoShutdownMode.OnLastWindowClose => Windows.Count == 0,
            _ => false
        };

        if (shouldQuit)
            Shutdown();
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
    internal int EnterLoop(PhotinoWindow? window)
    {
        if (window is not null)
            Register(window);

        // The window that starts the loop owns it: the native side ends the process when that window
        // is destroyed, and closing any other one only closes that window. Only the mode that names
        // that window asks for this; the other modes are managed policy, so the loop has to outlive
        // the first window there.
        var owner = ShutdownMode == PhotinoShutdownMode.OnMainWindowClose
            ? window?.NativeInstance ?? IntPtr.Zero
            : IntPtr.Zero;

        if (_started)
        {
            // A second window is constructed and then asks to run. When the caller is the loop
            // thread itself (a popup opened from a page message), waiting for the loop to end
            // would sleep on the thread that pumps it, so the window is simply left open.
            if (Environment.CurrentManagedThreadId == _loopThreadId)
                return 0;

            return Photino_App_Run(owner);
        }

        _started = true;
        _loopThreadId = Environment.CurrentManagedThreadId;
        EnsureInitialized();

        var code = Photino_App_Run(owner);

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

    private object? TakeNotificationState(int id)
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

    internal string? AppIcon { get; set; }

    internal string? NotificationRegistrationId { get; set; }
}
