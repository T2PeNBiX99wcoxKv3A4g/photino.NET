using System.Runtime.InteropServices;

namespace Photino.NET;

/// <summary>
///     The window record the native side reads. The layout is the one in the native layer's
///     <c>abi.rs</c>: the size and the ABI version come first, so a native build that was compiled
///     for another layout refuses the record instead of reading it through the wrong fields.
/// </summary>
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
internal struct PhotinoNativeParameters
{
    /// <summary>The size of this record, filled in by <see cref="GetParamErrors" />.</summary>
    internal uint Size;

    /// <summary>The ABI version this build was compiled against.</summary>
    internal uint AbiVersion;

    /// <summary>Handed back to every callback, so a handler does not have to look the window up.</summary>
    internal IntPtr State;

    [MarshalAs(UnmanagedType.LPUTF8Str)] internal string? StartString;

    [MarshalAs(UnmanagedType.LPUTF8Str)] internal string? StartUrl;

    [MarshalAs(UnmanagedType.LPUTF8Str)] internal string? Title;

    [MarshalAs(UnmanagedType.LPUTF8Str)] internal string? WindowIconFile;

    [MarshalAs(UnmanagedType.LPUTF8Str)] internal string? TemporaryFilesPath;

    [MarshalAs(UnmanagedType.LPUTF8Str)] internal string? UserAgent;

    [MarshalAs(UnmanagedType.LPUTF8Str)] internal string? BrowserControlInitParameters;

    [MarshalAs(UnmanagedType.LPUTF8Str)] internal string? NotificationRegistrationId;

    internal IntPtr NativeParent;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppClosingDelegate ClosingHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppStateDelegate FocusInHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppStateDelegate FocusOutHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppSizeDelegate ResizedHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppSizeDelegate MovedHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppStateDelegate MaximizedHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppStateDelegate RestoredHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppStateDelegate MinimizedHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppStateDelegate ClosedHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppStateChangedDelegate StateChangedHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppFlagDelegate FullScreenChangedHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppMessageDelegate WebMessageReceivedHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppDecisionDelegate PopupRequestedHandler;

    [MarshalAs(UnmanagedType.ByValArray, ArraySubType = UnmanagedType.LPStr, SizeConst = 16)]
    internal string[] CustomSchemeNames;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppWebResourceRequestedDelegate CustomSchemeHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppDecisionDelegate NavigationStartingHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppDecisionDelegate NewWindowRequestedHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppTextDelegate ContentLoadingHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppTextDelegate ContentLoadedHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppTextDelegate InitialContentLoadedHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppPermissionDelegate PermissionRequestedHandler;

    [MarshalAs(UnmanagedType.FunctionPtr)] internal CppProcessFailedDelegate ProcessFailedHandler;

    [MarshalAs(UnmanagedType.I4)] internal int Left;

    [MarshalAs(UnmanagedType.I4)] internal int Top;

    [MarshalAs(UnmanagedType.I4)] internal int Width;

    [MarshalAs(UnmanagedType.I4)] internal int Height;

    [MarshalAs(UnmanagedType.I4)] internal int Zoom;

    [MarshalAs(UnmanagedType.I4)] internal int MinWidth;

    [MarshalAs(UnmanagedType.I4)] internal int MinHeight;

    [MarshalAs(UnmanagedType.I4)] internal int MaxWidth;

    [MarshalAs(UnmanagedType.I4)] internal int MaxHeight;

    [MarshalAs(UnmanagedType.I1)] internal bool CenterOnInitialize;

    [MarshalAs(UnmanagedType.I1)] internal bool Chromeless;

    [MarshalAs(UnmanagedType.I1)] internal bool Transparent;

    [MarshalAs(UnmanagedType.I1)] internal bool ContextMenuEnabled;

    [MarshalAs(UnmanagedType.I1)] internal bool DevToolsEnabled;

    [MarshalAs(UnmanagedType.I1)] internal bool FullScreen;

    [MarshalAs(UnmanagedType.I1)] internal bool Maximized;

    [MarshalAs(UnmanagedType.I1)] internal bool Minimized;

    [MarshalAs(UnmanagedType.I1)] internal bool Resizable;

    [MarshalAs(UnmanagedType.I1)] internal bool Topmost;

    [MarshalAs(UnmanagedType.I1)] internal bool UseOsDefaultLocation;

    [MarshalAs(UnmanagedType.I1)] internal bool UseOsDefaultSize;

    [MarshalAs(UnmanagedType.I1)] internal bool GrantBrowserPermissions;

    [MarshalAs(UnmanagedType.I1)] internal bool MediaAutoplayEnabled;

    [MarshalAs(UnmanagedType.I1)] internal bool FileSystemAccessEnabled;

    [MarshalAs(UnmanagedType.I1)] internal bool WebSecurityEnabled;

    [MarshalAs(UnmanagedType.I1)] internal bool JavascriptClipboardAccessEnabled;

    [MarshalAs(UnmanagedType.I1)] internal bool MediaStreamEnabled;

    [MarshalAs(UnmanagedType.I1)] internal bool SmoothScrollingEnabled;

    [MarshalAs(UnmanagedType.I1)] internal bool IgnoreCertificateErrorsEnabled;

    [MarshalAs(UnmanagedType.I1)] internal bool NotificationsEnabled;

    [MarshalAs(UnmanagedType.I1)] internal bool BrowserAcceleratorKeysEnabled;

    /// <summary>Create the window and its browser without showing it; <c>Show()</c> shows it.</summary>
    [MarshalAs(UnmanagedType.I1)] internal bool ShowOnInitialize;

    [MarshalAs(UnmanagedType.I1)] internal bool ZoomEnabled;

    [MarshalAs(UnmanagedType.I1)] internal bool StatusBarEnabled;

    [MarshalAs(UnmanagedType.I1)] internal bool GeneralAutofillEnabled;

    [MarshalAs(UnmanagedType.I1)] internal bool PasswordAutosaveEnabled;

    [MarshalAs(UnmanagedType.I1)] internal bool ReputationCheckingRequired;

    /// <summary>Chromeless but keeping the platform frame, so the shell and tiling managers still
    /// see a normal window. Windows only for now.</summary>
    [MarshalAs(UnmanagedType.I1)] internal bool ChromelessKeepFrame;

    /// <summary>
    ///     The native ABI version this build knows. The native layer refuses a record it was not
    ///     compiled against.
    /// </summary>
    internal const uint AbiVersionValue = 2;

    /// <summary>
    ///     Checks the parameters before the window is created, and fills in the size the native side
    ///     compares against its own.
    /// </summary>
    /// <returns>The problems that would make the native window unusable.</returns>
    internal List<string> GetParamErrors()
    {
        var response = new List<string>();
        var isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
        var startUrl = StartUrl;
        var startString = StartString;
        var windowIconFile = WindowIconFile;

        AbiVersion = AbiVersionValue;
        Size = (uint)Marshal.SizeOf<PhotinoNativeParameters>();

        if (string.IsNullOrWhiteSpace(startUrl) && string.IsNullOrWhiteSpace(startString))
            response.Add(
                "An initial URL or HTML string must be supplied in StartUrl or StartString for the browser control to naviage to.");

        if (Maximized && Minimized)
            response.Add("Window cannot be both maximized and minimized on startup.");

        if (FullScreen && (Maximized || Minimized))
            response.Add("FullScreen cannot be combined with Maximized or Minimized");

        if (!string.IsNullOrWhiteSpace(windowIconFile) && !File.Exists(windowIconFile))
            response.Add($"WindowIconFile: {windowIconFile} cannot be found");

        if (isWindows && Chromeless && !ChromelessKeepFrame && (UseOsDefaultLocation || UseOsDefaultSize))
            response.Add(
                "Chromeless cannot be used with UseOsDefaultLocation or UseOsDefaultSize on Windows. Size and location must be specified.");

        return response;
    }
}
