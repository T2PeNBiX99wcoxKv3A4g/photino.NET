using System.Runtime.InteropServices;

namespace Photino.NET;

// These are for the callbacks from the native layer to C#.
//
// Every window and application callback carries the state the managed side stored with it, so a
// handler never has to work out which window is being talked about.

[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
public delegate byte CppClosingDelegate(IntPtr state); //native uses 1 byte for bool, C# uses 4 bytes

[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
public delegate void CppStateDelegate(IntPtr state);

[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
public delegate void CppSizeDelegate(int width, int height, IntPtr state);

[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
public delegate void CppMessageDelegate(string message, string uri, IntPtr state);

/// <summary>Returns 1 to cancel the navigation, or to say the request was handled.</summary>
[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
public delegate byte CppDecisionDelegate(string uri, IntPtr state);

[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
public delegate void CppTextDelegate(string uri, IntPtr state);

/// <summary>Returns 0 for the default decision, 1 to allow, 2 to deny.</summary>
[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
public delegate byte CppPermissionDelegate(byte kind, string origin, IntPtr state);

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void CppProcessFailedDelegate(byte kind, IntPtr state);

/// <summary>1 when the script ran; the result is JSON when the engine can produce it.</summary>
[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
public delegate void CppScriptResultDelegate(byte success, string result, IntPtr state);

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void CppStateChangedDelegate(byte oldState, byte newState, IntPtr state);

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void CppFlagDelegate(byte value, IntPtr state);

[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
public delegate void CppNotificationActivatedDelegate(string action);

[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
public delegate void CppTrayDelegate(string id);

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void CppHotkeyDelegate();

[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
public delegate IntPtr CppWebResourceRequestedDelegate(string url, string requestHeaders);

/// <summary>A scheme request with its method, headers and body, so a page can be served like an API.</summary>
[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
public delegate IntPtr CppResourceRequestedDelegate(ulong requestId, string url, string method, string requestHeaders,
    IntPtr body, nuint bodyLength);

/// <summary>
///     The answer to a custom scheme request, as the native side reads it: a status, the type, the other
///     headers and the body in memory. Every pointer is allocated by this side and freed natively.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
internal struct CppWebResourceResponse
{
    public int StatusCode;
    public IntPtr ContentType;
    public IntPtr Headers;
    public IntPtr Body;
    public int BodyLength;
    public IntPtr FilePath;
}

//These are sent in during the request
[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
public delegate int CppGetAllMonitorsDelegate(in NativeMonitor monitor);

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal delegate void InvokeCallback();

// Application lifetime.

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal delegate void CppAppStateDelegate(IntPtr state);

/// <summary>Returns 1 to cancel the shutdown.</summary>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal delegate byte CppShutdownRequestedDelegate(byte reason, IntPtr state);

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal delegate int CppExitDelegate(int exitCode, IntPtr state);

// Notifications.

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal delegate void CppNotificationIdDelegate(int id, IntPtr state);

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal delegate void CppNotificationActionDelegate(int id, int actionIndex, IntPtr state);

[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
internal delegate void CppNotificationInputDelegate(int id, string response, IntPtr state);

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal delegate void CppNotificationDismissedDelegate(int id, byte reason, IntPtr state);

// Dispatching.

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal delegate void CppDispatchDelegate(IntPtr state);

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal delegate void CppReleaseDelegate(IntPtr state);

/// <summary>The application record the native side reads, version-first like the window record.</summary>
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
internal struct PhotinoAppParameters
{
    internal uint Size;
    internal uint AbiVersion;

    [MarshalAs(UnmanagedType.LPUTF8Str)] internal string AppName;

    [MarshalAs(UnmanagedType.LPUTF8Str)] internal string AppIcon;

    [MarshalAs(UnmanagedType.LPUTF8Str)] internal string NotificationRegistrationId;

    [MarshalAs(UnmanagedType.I1)] internal bool NotificationsEnabled;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppAppStateDelegate StartupHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppShutdownRequestedDelegate ShutdownRequestedHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppExitDelegate ExitHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppAppStateDelegate WindowsChangedHandler;

    internal IntPtr State;
}

/// <summary>The notification callbacks record.</summary>
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
internal struct PhotinoNotificationParameters
{
    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppNotificationIdDelegate ActivatedHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppNotificationActionDelegate ActionHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppNotificationInputDelegate InputHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppNotificationDismissedDelegate DismissedHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppNotificationIdDelegate FailedHandler;

    internal IntPtr State;
}

/// <summary>What the application asks for when it shows a notification.</summary>
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
internal struct PhotinoNotificationShowParameters
{
    internal uint Size;
    internal uint AbiVersion;

    [MarshalAs(UnmanagedType.LPUTF8Str)] internal string Title;

    [MarshalAs(UnmanagedType.LPUTF8Str)] internal string Body;

    [MarshalAs(UnmanagedType.LPUTF8Str)] internal string Icon;

    [MarshalAs(UnmanagedType.LPUTF8Str)] internal string ButtonLabel;

    [MarshalAs(UnmanagedType.LPUTF8Str)] internal string InputPlaceholder;

    [MarshalAs(UnmanagedType.LPUTF8Str)] internal string InputButtonLabel;
}

/// <summary>The runtime diagnostics record the native side fills in.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct PhotinoRuntimeParameters
{
    internal uint Size;
    internal uint AbiVersion;
    internal int Platform;
    internal IntPtr OsName;
    internal IntPtr OsVersion;
    internal IntPtr OsArch;
    internal IntPtr NativeVersion;
    internal IntPtr WebViewEngine;
    internal IntPtr WebViewVersion;
    internal IntPtr Detail;
}

/// <summary>What the dispatcher has queued and how often scheduling failed.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct PhotinoDispatchStatistics
{
    internal uint Size;
    internal uint AbiVersion;
    internal uint Pending;
    internal ulong Pickups;
    internal ulong InvokeFailures;
    internal ulong BeginInvokeFailures;
}
