namespace Photino.NET;

/// <summary>The window state, in the values both sides agree on.</summary>
public enum PhotinoWindowState : byte
{
    /// <summary>Neither maximized, minimized nor full screen.</summary>
    Normal = 0,

    /// <summary>Minimized to the task bar or the dock.</summary>
    Minimized = 1,

    /// <summary>Maximized to the work area.</summary>
    Maximized = 2,

    /// <summary>Covering the whole monitor.</summary>
    FullScreen = 3
}

/// <summary>What the application does when windows close.</summary>
public enum PhotinoShutdownMode
{
    /// <summary>Ends when the main window closes.</summary>
    OnMainWindowClose,

    /// <summary>Ends when the last window closes. The default.</summary>
    OnLastWindowClose,

    /// <summary>Ends only through <see cref="PhotinoApplication.Shutdown" />.</summary>
    OnExplicitShutdown
}

/// <summary>Why the application was asked to quit.</summary>
public enum PhotinoShutdownReason : byte
{
    Application = 0,
    Logoff = 1,
    SystemShutdown = 2,
    Unknown = 3
}

/// <summary>Why a notification was dismissed.</summary>
public enum PhotinoNotificationDismissalReason : byte
{
    User = 0,
    Application = 1,
    Timeout = 2,
    Unknown = 3
}

/// <summary>The platform the native layer is running on.</summary>
public enum PhotinoPlatform
{
    Unknown = 0,
    Windows = 1,
    Linux = 2,
    MacOS = 3
}

/// <summary>
///     What the native build and the runtime under it are. The strings come from the native layer;
///     the .NET side adds its own version and architecture.
/// </summary>
public sealed record PhotinoRuntimeInfo(
    PhotinoPlatform Platform,
    string OsName,
    string OsVersion,
    string OsArch,
    string NativeVersion,
    string WebViewEngine,
    string WebViewVersion,
    string Detail)
{
    /// <summary>What is known when the native side could not answer.</summary>
    public static PhotinoRuntimeInfo Unknown { get; } = new(
        PhotinoPlatform.Unknown, "", "", "", "", "", "", "");

    /// <summary>The .NET runtime the application is running on.</summary>
    public string FrameworkDescription => System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription;

    /// <summary>The OS description reported by .NET.</summary>
    public string OsDescription => System.Runtime.InteropServices.RuntimeInformation.OSDescription;

    /// <summary>The process architecture reported by .NET.</summary>
    public string ProcessArchitecture => System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString();

    public override string ToString()
    {
        var engine = string.IsNullOrEmpty(WebViewVersion)
            ? WebViewEngine
            : $"{WebViewEngine} {WebViewVersion}";

        return $"{OsName} {OsVersion} ({OsArch}), .NET {FrameworkDescription}, native {NativeVersion}, {engine}";
    }
}

/// <summary>A shutdown request, which a handler can cancel.</summary>
public sealed class PhotinoShutdownRequestedEventArgs(PhotinoShutdownReason reason) : EventArgs
{
    public PhotinoShutdownReason Reason { get; } = reason;

    /// <summary>Set to true to keep the application running.</summary>
    public bool Cancel { get; set; }
}

/// <summary>The code the application ended with.</summary>
public sealed class PhotinoExitEventArgs(int exitCode) : EventArgs
{
    public int ExitCode { get; } = exitCode;
}

/// <summary>An exception that escaped a dispatched callback.</summary>
public sealed class PhotinoDispatcherUnhandledExceptionEventArgs(Exception exception) : EventArgs
{
    public Exception Exception { get; } = exception;

    public bool Handled { get; set; }
}

/// <summary>One notification event.</summary>
public class PhotinoNotificationEventArgs(int notificationId, object? state) : EventArgs
{
    public int NotificationId { get; } = notificationId;

    /// <summary>Whatever the application stored with the notification.</summary>
    public object? State { get; } = state;
}

/// <summary>A notification button was pressed.</summary>
public sealed class PhotinoNotificationActionEventArgs(int notificationId, int actionIndex, object? state)
    : PhotinoNotificationEventArgs(notificationId, state)
{
    public int ActionIndex { get; } = actionIndex;
}

/// <summary>Text was entered into a notification.</summary>
public sealed class PhotinoNotificationInputEventArgs(int notificationId, string response, object? state)
    : PhotinoNotificationEventArgs(notificationId, state)
{
    public string Response { get; } = response;
}

/// <summary>A notification went away without being clicked.</summary>
public sealed class PhotinoNotificationDismissedEventArgs(
    int notificationId,
    PhotinoNotificationDismissalReason reason,
    object? state) : PhotinoNotificationEventArgs(notificationId, state)
{
    public PhotinoNotificationDismissalReason Reason { get; } = reason;
}

/// <summary>A navigation the application may refuse.</summary>
public sealed class PhotinoNavigationStartingEventArgs(string uri) : EventArgs
{
    public string Uri { get; } = uri;

    /// <summary>Set to true to stop this navigation.</summary>
    public bool Cancel { get; set; }
}

/// <summary>The page asked for a window of its own.</summary>
public sealed class PhotinoNewWindowRequestedEventArgs(string uri) : EventArgs
{
    public string Uri { get; } = uri;

    /// <summary>Set to true when the application took care of the request.</summary>
    public bool Handled { get; set; }
}

/// <summary>The size of the window's client area changed.</summary>
public sealed class PhotinoSizeChangedEventArgs(int width, int height) : EventArgs
{
    public int Width { get; } = width;
    public int Height { get; } = height;
}

/// <summary>The window moved.</summary>
public sealed class PhotinoLocationChangedEventArgs(int left, int top) : EventArgs
{
    public int Left { get; } = left;
    public int Top { get; } = top;
}

/// <summary>The window state changed.</summary>
public sealed class PhotinoStateChangedEventArgs(PhotinoWindowState oldState, PhotinoWindowState newState) : EventArgs
{
    public PhotinoWindowState OldState { get; } = oldState;
    public PhotinoWindowState NewState { get; } = newState;
}

/// <summary>A message from the page, and the address it came from.</summary>
public sealed class PhotinoWebMessageReceivedEventArgs(string message, string uri) : EventArgs
{
    public string Message { get; } = message;
    public string Uri { get; } = uri;
}

/// <summary>What a page asked permission for.</summary>
public enum PhotinoPermissionKind : byte
{
    Unknown = 0,
    Media = 1,
    Geolocation = 2,
    Notifications = 3,
    Clipboard = 4,
    Other = 5
}

/// <summary>What the application decided about a permission request.</summary>
public enum PhotinoPermissionState : byte
{
    /// <summary>Let the constructor's flag decide, or the engine prompt.</summary>
    Default = 0,

    Allow = 1,
    Deny = 2
}

/// <summary>Which browser process failed.</summary>
public enum PhotinoProcessFailureKind : byte
{
    Unknown = 0,
    Renderer = 1,
    Gpu = 2,
    Utility = 3
}

/// <summary>A permission the page asked for, which the application can allow or deny.</summary>
public sealed class PhotinoPermissionRequestEventArgs(PhotinoPermissionKind kind, string origin) : EventArgs
{
    public PhotinoPermissionKind Kind { get; } = kind;

    /// <summary>The page that asked, as far as the engine can tell.</summary>
    public string Origin { get; } = origin;

    /// <summary>What the application decided; <see cref="PhotinoPermissionState.Default" /> leaves it to the engine.</summary>
    public PhotinoPermissionState State { get; set; }
}

/// <summary>A browser process that failed.</summary>
public sealed class PhotinoProcessFailedEventArgs(PhotinoProcessFailureKind kind) : EventArgs
{
    public PhotinoProcessFailureKind Kind { get; } = kind;
}