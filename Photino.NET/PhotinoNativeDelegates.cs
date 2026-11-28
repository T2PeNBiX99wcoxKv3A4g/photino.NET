using System.Runtime.InteropServices;

namespace Photino.NET;

//These are for the callbacks from C++ to C#.

//These are wired up automatically in the PhotinoWindow (.NET) constructor.
[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Auto)]
public delegate byte CppClosingDelegate(); //C++ uses 1 byte for bool, C# uses 4 bytes

[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Auto)]
public delegate void CppFocusInDelegate();

[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Auto)]
public delegate void CppFocusOutDelegate();

[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Auto)]
public delegate void CppResizedDelegate(int width, int height);

[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Auto)]
public delegate void CppMaximizedDelegate();

[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Auto)]
public delegate void CppRestoredDelegate();

[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Auto)]
public delegate void CppMinimizedDelegate();

[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Auto)]
public delegate void CppMovedDelegate(int x, int y);

[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Auto)]
public delegate void CppWebMessageReceivedDelegate(string message);

[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Auto)]
public delegate void CppNotificationActivatedDelegate(string action);

[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Auto)]
public delegate void CppTrayDelegate(string id);

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void CppHotkeyDelegate();

[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Auto)]
public delegate byte CppPopupRequestedDelegate(string url, string name, int x, int y, int width, int height);

[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Auto)]
public delegate IntPtr CppWebResourceRequestedDelegate(string url, string requestHeaders);

/// <summary>A scheme request with its method, headers and body, so a page can be served like an API.</summary>
[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Auto)]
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
[UnmanagedFunctionPointer(CallingConvention.Cdecl, CharSet = CharSet.Auto)]
public delegate int CppGetAllMonitorsDelegate(in NativeMonitor monitor);

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal delegate void InvokeCallback();