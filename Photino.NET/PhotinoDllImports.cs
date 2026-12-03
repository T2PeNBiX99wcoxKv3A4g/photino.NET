using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Photino.NET;

/// <summary>
///     The PhotinoWindow class represents a window in a Photino-based desktop application.
/// </summary>
public partial class PhotinoWindow
{
    private const string DLL_NAME = "Photino.Native";

    //REGISTER
    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial IntPtr Photino_register_win32(IntPtr hInstance);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial IntPtr Photino_register_mac();


    //CTOR-DTOR
    //The parameter struct carries strings and delegates, so it is marshalled to native memory by the
    //caller and passed as a pointer; source-generated interop only accepts blittable arguments.
    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial IntPtr Photino_ctor(IntPtr parameters);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial byte Photino_Prewarm(IntPtr parameters);


    [LibraryImport(DLL_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_AddCustomSchemeName(IntPtr instance, string scheme);

    /// <summary>Installs the process-wide scheme handler; not present in the C++ native library.</summary>
    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_SetResourceHandler(IntPtr instance, IntPtr handler);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_Close(IntPtr instance);


    //GET
    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial IntPtr Photino_getHwnd_win32(IntPtr instance);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial IntPtr Photino_getGtkWindow_linux(IntPtr instance);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_GetAllMonitors(IntPtr instance, CppGetAllMonitorsDelegate callback);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_GetTransparentEnabled(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] out bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_GetContextMenuEnabled(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] out bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_GetDevToolsEnabled(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] out bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_GetBrowserAcceleratorKeysEnabled(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] out bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_GetFullScreen(IntPtr instance, [MarshalAs(UnmanagedType.I1)] out bool fullScreen);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_GetGrantBrowserPermissions(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] out bool grant);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial IntPtr Photino_GetUserAgent(IntPtr instance);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_GetMediaAutoplayEnabled(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] out bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_GetFileSystemAccessEnabled(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] out bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_GetWebSecurityEnabled(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] out bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_GetJavascriptClipboardAccessEnabled(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] out bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_GetMediaStreamEnabled(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] out bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_GetSmoothScrollingEnabled(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] out bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_GetIgnoreCertificateErrorsEnabled(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] out bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_GetNotificationsEnabled(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] out bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_GetPosition(IntPtr instance, out int x, out int y);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_GetResizable(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] out bool resizable);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial uint Photino_GetScreenDpi(IntPtr instance);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_GetSize(IntPtr instance, out int width, out int height);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial IntPtr Photino_GetTitle(IntPtr instance);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_GetTopmost(IntPtr instance, [MarshalAs(UnmanagedType.I1)] out bool topmost);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_GetZoom(IntPtr instance, out int zoom);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_GetMaximized(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] out bool maximized);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_GetMinimized(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] out bool minimized);


    //MARSHAL CALLS FROM Non-UI Thread to UI Thread
    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_Invoke(IntPtr instance, InvokeCallback callback);


    //NAVIGATE
    [LibraryImport(DLL_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_NavigateToString(IntPtr instance, string content);

    /// <summary>Drops (or restores) the renderer of the page. Returns 1 when the platform did it.</summary>
    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial byte Photino_SetPageSuspended(IntPtr instance, byte suspended);

    /// <summary>Lets the browser behind a window go. Returns 1 when something was released.</summary>
    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial byte Photino_ReleaseBrowser(IntPtr instance);

    /// <summary>Builds the browser again for a window that released it. Returns 1 when it was attached.</summary>
    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial byte Photino_AttachBrowser(IntPtr instance);

    [LibraryImport(DLL_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_NavigateToUrl(IntPtr instance, string url);

    [LibraryImport(DLL_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    [return: MarshalAs(UnmanagedType.I1)]
    private static partial bool Photino_ExecuteScript(IntPtr instance, string script);


    //SET
    [LibraryImport(DLL_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_setWebView2RuntimePath_win32(IntPtr instance, string webView2RuntimePath);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_SetTransparentEnabled(IntPtr instance, [MarshalAs(UnmanagedType.I1)] bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_SetContextMenuEnabled(IntPtr instance, [MarshalAs(UnmanagedType.I1)] bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_SetDevToolsEnabled(IntPtr instance, [MarshalAs(UnmanagedType.I1)] bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_SetBrowserAcceleratorKeysEnabled(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_SetFullScreen(IntPtr instance, [MarshalAs(UnmanagedType.I1)] bool fullScreen);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_SetGrantBrowserPermissions(IntPtr instance, [MarshalAs(UnmanagedType.I1)] bool grant);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_SetMaximized(IntPtr instance, [MarshalAs(UnmanagedType.I1)] bool maximized);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_SetMaxSize(IntPtr instance, int maxWidth, int maxHeight);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_SetMinimized(IntPtr instance, [MarshalAs(UnmanagedType.I1)] bool minimized);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_SetMinSize(IntPtr instance, int minWidth, int minHeight);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_SetResizable(IntPtr instance, [MarshalAs(UnmanagedType.I1)] bool resizable);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_SetPosition(IntPtr instance, int x, int y);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_SetSize(IntPtr instance, int width, int height);

    [LibraryImport(DLL_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_SetTitle(IntPtr instance, string title);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_SetTopmost(IntPtr instance, [MarshalAs(UnmanagedType.I1)] bool topmost);

    [LibraryImport(DLL_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_SetIconFile(IntPtr instance, string filename);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_SetZoom(IntPtr instance, int zoom);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_StartDragging(IntPtr instance);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_StartResizing(IntPtr instance, PhotinoWindowHitTestCode hitTestCode);


    //MISC
    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_Center(IntPtr instance);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_ClearBrowserAutoFill(IntPtr instance);

    [LibraryImport(DLL_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_SendWebMessage(IntPtr instance, string message);

    [LibraryImport(DLL_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_ShowNotification(IntPtr instance, string title, string body);

    [LibraryImport(DLL_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    internal static partial void Photino_ConfigureNotifications(
        IntPtr instance,
        string appId,
        string iconFile,
        [MarshalAs(UnmanagedType.I1)] bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_ReplyResource(IntPtr instance, ulong requestId, IntPtr response);

    [LibraryImport(DLL_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial byte Photino_ShowNotificationEx(
        IntPtr instance,
        string title,
        string body,
        string action,
        string button,
        string image,
        string attribution,
        IntPtr callback);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    static partial void Photino_WaitForExit(IntPtr instance);


    //DIALOG
    [LibraryImport(DLL_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    public static partial IntPtr Photino_ShowOpenFile(IntPtr inst, string title, string defaultPath,
        [MarshalAs(UnmanagedType.I1)] bool multiSelect, string[] filters, int filtersCount, out int resultCount);

    [LibraryImport(DLL_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    public static partial IntPtr Photino_ShowOpenFolder(IntPtr inst, string title, string defaultPath,
        [MarshalAs(UnmanagedType.I1)] bool multiSelect, out int resultCount);

    [LibraryImport(DLL_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    public static partial IntPtr Photino_ShowSaveFile(IntPtr inst, string title, string defaultPath, string[] filters,
        int filtersCount);

    [LibraryImport(DLL_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    public static partial PhotinoDialogResult Photino_ShowMessage(IntPtr inst, string title, string text,
        PhotinoDialogButtons buttons, PhotinoDialogIcon icon);
    //ABI AND DIAGNOSTICS

    /// <summary>The ABI version the native library speaks.</summary>
    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial uint Photino_AbiVersion();

    /// <summary>The size of the window record the native library reads.</summary>
    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial nuint Photino_AbiSize();

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial nuint Photino_AbiAppSize();

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial nuint Photino_AbiRuntimeInfoSize();

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial IntPtr Photino_GetNativeVersion();

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_FreeString(IntPtr value);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial byte Photino_GetRuntimeInfo(IntPtr record);

    //APPLICATION

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial byte Photino_App_Initialize(IntPtr parameters);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial byte Photino_App_SetNotificationCallbacks(IntPtr parameters);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial int Photino_App_Run(IntPtr instance);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial byte Photino_App_Shutdown(int exitCode, byte force);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial byte Photino_App_IsRunning();

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial int Photino_App_ExitCode();

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial byte Photino_App_Invoke(IntPtr callback, IntPtr state);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial byte Photino_App_BeginInvoke(IntPtr callback, IntPtr release, IntPtr state);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial byte Photino_App_CheckAccess();

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial byte Photino_App_GetDispatchStats(IntPtr statistics);

    [LibraryImport(DLL_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial int Photino_App_ShowNotification(string title, string body, string icon);

    //WINDOW STATE AND VISIBILITY

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_Show(IntPtr instance);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_Hide(IntPtr instance);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_GetVisible(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] out bool visible);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_Activate(IntPtr instance);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_GetWindowState(IntPtr instance, out byte state);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_SetWindowState(IntPtr instance, byte state);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_Maximize(IntPtr instance);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_Minimize(IntPtr instance);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial IntPtr Photino_GetWindowHandle(IntPtr instance);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_BeginWindowDrag(IntPtr instance);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_BeginWindowResize(IntPtr instance, int edge);

    //WEBVIEW2 RUNTIME AND SETTINGS

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial byte Photino_IsWebView2RuntimeAvailable();

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial byte Photino_EnsureWebView2RuntimeAvailable();

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_SetWebView2RuntimeInstallAllowed(
        [MarshalAs(UnmanagedType.I1)] bool allowed);

    [LibraryImport(DLL_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_SetWebView2RuntimePath(string path);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_SetZoomEnabled(IntPtr instance, [MarshalAs(UnmanagedType.I1)] bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_GetZoomEnabled(IntPtr instance, [MarshalAs(UnmanagedType.I1)] out bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_SetStatusBarEnabled(IntPtr instance, [MarshalAs(UnmanagedType.I1)] bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_GetStatusBarEnabled(IntPtr instance, [MarshalAs(UnmanagedType.I1)] out bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_SetGeneralAutofillEnabled(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_GetGeneralAutofillEnabled(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] out bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_SetPasswordAutosaveEnabled(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_GetPasswordAutosaveEnabled(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] out bool enabled);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_SetReputationCheckingRequired(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] bool required);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_GetReputationCheckingRequired(IntPtr instance,
        [MarshalAs(UnmanagedType.I1)] out bool required);

    //WINDOW CALLBACKS THAT CAN STILL BE REPLACED

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_SetClosedCallback(IntPtr instance, IntPtr callback);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_SetStateChangedCallback(IntPtr instance, IntPtr callback);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_SetFullScreenChangedCallback(IntPtr instance, IntPtr callback);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_SetNavigationStartingCallback(IntPtr instance, IntPtr callback);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_SetNewWindowRequestedCallback(IntPtr instance, IntPtr callback);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_SetContentLoadingCallback(IntPtr instance, IntPtr callback);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_SetContentLoadedCallback(IntPtr instance, IntPtr callback);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_SetInitialContentLoadedCallback(IntPtr instance, IntPtr callback);

    //CHROMELESS REGIONS (Linux)

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_SetLinuxChromelessDragRegion(IntPtr instance, int height, int left,
        int top, int right);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_SetLinuxChromelessDragRegions(IntPtr instance,
        [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] PhotinoLayoutRegion[] drag, int dragCount,
        [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 4)] PhotinoLayoutRegion[] noDrag, int noDragCount);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_SetLinuxChromelessResizeBorderThickness(IntPtr instance, int thickness);

    /// <summary>Opens the browser's own developer tools. Returns 1 when they were opened.</summary>
    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial byte Photino_OpenDevTools(IntPtr instance);

    //EXTERNAL LINKS, SCRIPTS, PERMISSIONS AND PROCESS FAILURES

    [LibraryImport(DLL_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial byte Photino_OpenExternal(IntPtr instance, string url);

    [LibraryImport(DLL_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_ExecuteScriptAsync(IntPtr instance, string script, IntPtr callback,
        IntPtr state);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_SetPermissionRequestedCallback(IntPtr instance, IntPtr callback);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial void Photino_SetProcessFailedCallback(IntPtr instance, IntPtr callback);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial int Photino_App_ShowNotificationEx(IntPtr parameters);

    [LibraryImport(DLL_NAME, SetLastError = true)]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial nuint Photino_AbiNotificationSize();
}
