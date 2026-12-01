using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;

// The legacy scheme path is kept for compatibility only; its own members are marked obsolete and
// are still referenced by the wiring that installs the constructor callback.
#pragma warning disable CS0618

namespace Photino.NET;

public partial class PhotinoWindow
{
    public delegate bool NetClosingDelegate(object sender, EventArgs e);


    // Schemes are answered through one process-wide handler. The constructor callback is kept for
    // the C++ library, which has no richer export.

    /// <summary>
    ///     The original custom-scheme handler: it answers with a stream and a content type only.
    /// </summary>
    /// <remarks>
    ///     Superseded by <see cref="NetResourceHandler" />, which also carries the status, the
    ///     headers and the method, and can stream a file or answer later.
    /// </remarks>
    [Obsolete("Use RegisterResourceHandler: a resource handler answers with a status, headers and a body, and can stream a file.")]
    public delegate Stream NetCustomSchemeDelegate(object sender, string scheme, string url, out string contentType);

    /// <summary>
    ///     Answers one request for one of the app's own schemes with everything an HTTP response has:
    ///     the method and body of the request, and the status, headers and body of the answer. One
    ///     handler can serve a whole interface — pages, scripts and API calls — without a local server.
    /// </summary>
    /// <remarks>
    ///     Returning null leaves the request open; <see cref="PhotinoWindow.ReplyResource" /> answers it
    ///     later, from any thread. That is what keeps a slow call from holding the browser's thread.
    /// </remarks>
    public delegate PhotinoResourceResponse? NetResourceHandler(
        object sender, ulong requestId, string method, string url, string requestHeaders,
        ReadOnlyMemory<byte> body);

    /// <summary>The delegate the native side calls; it must outlive every window, and each window has
    /// its own, so a request is answered by the window whose page made it.</summary>
    private CppResourceRequestedDelegate? _resourceRequested;

    private bool _resourceHandlerInstalled;
    internal Dictionary<string, NetCustomSchemeDelegate?> CustomSchemes = new();

    internal Dictionary<string, NetResourceHandler> ResourceHandlers = new();

    //FLUENT EVENT HANDLER REGISTRATION
    public event EventHandler<Point>? WindowLocationChanged;

    /// <summary>
    ///     Registers user-defined handler methods to receive callbacks from the native window when its location changes.
    /// </summary>
    /// <returns>
    ///     Returns the current <see cref="PhotinoWindow" /> instance.
    /// </returns>
    /// <param name="handler">
    ///     <see cref="EventHandler" />
    /// </param>
    public PhotinoWindow RegisterLocationChangedHandler(EventHandler<Point> handler)
    {
        WindowLocationChanged += handler;
        return this;
    }

    /// <summary>
    ///     Invokes registered user-defined handler methods when the native window's location changes.
    /// </summary>
    /// <param name="left">Position from left in pixels</param>
    /// <param name="top">Position from top in pixels</param>
    internal void OnLocationChanged(int left, int top, IntPtr state)
    {
        var location = new Point(left, top);
        WindowLocationChanged?.Invoke(this, location);
    }

    public event EventHandler<Size>? WindowSizeChanged;

    /// <summary>
    ///     Registers user-defined handler methods to receive callbacks from the native window when its size changes.
    /// </summary>
    /// <returns>
    ///     Returns the current <see cref="PhotinoWindow" /> instance.
    /// </returns>
    /// <param name="handler">
    ///     <see cref="EventHandler" />
    /// </param>
    public PhotinoWindow RegisterSizeChangedHandler(EventHandler<Size> handler)
    {
        WindowSizeChanged += handler;
        return this;
    }

    /// <summary>
    ///     Invokes registered user-defined handler methods when the native window's size changes.
    /// </summary>
    internal void OnSizeChanged(int width, int height, IntPtr state)
    {
        var size = new Size(width, height);
        WindowSizeChanged?.Invoke(this, size);
    }

    public event EventHandler? WindowFocusIn;

    /// <summary>
    ///     Registers registered user-defined handler methods to receive callbacks from the native window when it is focused
    ///     in.
    /// </summary>
    /// <returns>
    ///     Returns the current <see cref="PhotinoWindow" /> instance.
    /// </returns>
    /// <param name="handler">
    ///     <see cref="EventHandler" />
    /// </param>
    public PhotinoWindow RegisterFocusInHandler(EventHandler handler)
    {
        WindowFocusIn += handler;
        return this;
    }

    /// <summary>
    ///     Invokes registered user-defined handler methods when the native window focuses in.
    /// </summary>
    internal void OnFocusIn(IntPtr state)
    {
        WindowFocusIn?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler? WindowMaximized;

    /// <summary>
    ///     Registers user-defined handler methods to receive callbacks from the native window when it is maximized.
    /// </summary>
    /// <returns>
    ///     Returns the current <see cref="PhotinoWindow" /> instance.
    /// </returns>
    /// <param name="handler">
    ///     <see cref="EventHandler" />
    /// </param>
    public PhotinoWindow RegisterMaximizedHandler(EventHandler handler)
    {
        WindowMaximized += handler;
        return this;
    }

    /// <summary>
    ///     Invokes registered user-defined handler methods when the native window is maximized.
    /// </summary>
    internal void OnMaximized(IntPtr state)
    {
        WindowMaximized?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler? WindowRestored;

    /// <summary>
    ///     Registers user-defined handler methods to receive callbacks from the native window when it is restored.
    /// </summary>
    /// <returns>
    ///     Returns the current <see cref="PhotinoWindow" /> instance.
    /// </returns>
    /// <param name="handler">
    ///     <see cref="EventHandler" />
    /// </param>
    public PhotinoWindow RegisterRestoredHandler(EventHandler handler)
    {
        WindowRestored += handler;
        return this;
    }

    /// <summary>
    ///     Invokes registered user-defined handler methods when the native window is restored.
    /// </summary>
    internal void OnRestored(IntPtr state)
    {
        WindowRestored?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler? WindowFocusOut;

    /// <summary>
    ///     Registers registered user-defined handler methods to receive callbacks from the native window when it is focused
    ///     out.
    /// </summary>
    /// <returns>
    ///     Returns the current <see cref="PhotinoWindow" /> instance.
    /// </returns>
    /// <param name="handler">
    ///     <see cref="EventHandler" />
    /// </param>
    public PhotinoWindow RegisterFocusOutHandler(EventHandler handler)
    {
        WindowFocusOut += handler;
        return this;
    }

    /// <summary>
    ///     Invokes registered user-defined handler methods when the native window focuses out.
    /// </summary>
    internal void OnFocusOut(IntPtr state)
    {
        WindowFocusOut?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler? WindowMinimized;

    /// <summary>
    ///     Registers user-defined handler methods to receive callbacks from the native window when it is minimized.
    /// </summary>
    /// <returns>
    ///     Returns the current <see cref="PhotinoWindow" /> instance.
    /// </returns>
    /// <param name="handler">
    ///     <see cref="EventHandler" />
    /// </param>
    public PhotinoWindow RegisterMinimizedHandler(EventHandler handler)
    {
        WindowMinimized += handler;
        return this;
    }

    /// <summary>
    ///     Invokes registered user-defined handler methods when the native window is minimized.
    /// </summary>
    internal void OnMinimized(IntPtr state)
    {
        WindowMinimized?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler<string>? WebMessageReceived;

    /// <summary>
    ///     Registers user-defined handler methods to receive callbacks from the native window when it sends a message.
    /// </summary>
    /// <returns>
    ///     Returns the current <see cref="PhotinoWindow" /> instance.
    /// </returns>
    /// <remarks>
    ///     Messages can be sent from JavaScript via <code>window.external.sendMessage(message)</code>
    /// </remarks>
    /// <param name="handler">
    ///     <see cref="EventHandler" />
    /// </param>
    public PhotinoWindow RegisterWebMessageReceivedHandler(EventHandler<string> handler)
    {
        WebMessageReceived += handler;
        return this;
    }

    /// <summary>
    ///     Invokes registered user-defined handler methods when the native window sends a message.
    /// </summary>
    internal void OnWebMessageReceived(IntPtr message, IntPtr uri, IntPtr state)
    {
        var text = ReadNativeString(message);

        if (TryHandleScriptExecutionCallback(text))
            return;

        WebMessageReceived?.Invoke(this, text);
    }

    public event EventHandler<PopupRequestedEventArgs>? PopupRequested;

    /// <summary>
    ///     Registers user-defined handler methods to receive callbacks when the browser requests a popup or new window.
    /// </summary>
    /// <returns>
    ///     Returns the current <see cref="PhotinoWindow" /> instance.
    /// </returns>
    /// <param name="handler">
    ///     <see cref="EventHandler{PopupRequestedEventArgs}" />
    /// </param>
    public PhotinoWindow RegisterPopupRequestedHandler(EventHandler<PopupRequestedEventArgs> handler)
    {
        PopupRequested += handler;
        return this;
    }

    /// <summary>
    ///     Invokes registered user-defined handler methods when the browser requests a popup or new window.
    /// </summary>
    internal byte OnPopupRequested(IntPtr uriPtr, IntPtr state)
    {
        var args = new PopupRequestedEventArgs(this, ReadNativeString(uriPtr), "", 0, 0, 0, 0);
        PopupRequested?.Invoke(this, args);
        return (byte)(args.Handled ? 1 : 0);
    }

    public event NetClosingDelegate? WindowClosing;

    /// <summary>
    ///     Registers user-defined handler methods to receive callbacks from the native window when the window is about to
    ///     close.
    ///     Handler can return true to prevent the window from closing.
    /// </summary>
    /// <returns>
    ///     Returns the current <see cref="PhotinoWindow" /> instance.
    /// </returns>
    /// <param name="handler">
    ///     <see cref="NetClosingDelegate" />
    /// </param>
    public PhotinoWindow RegisterWindowClosingHandler(NetClosingDelegate handler)
    {
        WindowClosing += handler;
        return this;
    }

    /// <summary>
    ///     Invokes registered user-defined handler methods when the native window is about to close.
    /// </summary>
    internal byte OnWindowClosing(IntPtr state)
    {
        //native handles bool values as a single byte, C# uses 4 bytes
        byte noClose = 0;

        var args = new CancelEventArgs();

        if (Closing is not null)
            Closing.Invoke(this, args);

        var doNotClose = WindowClosing?.Invoke(this, EventArgs.Empty);

        if (doNotClose ?? false || args.Cancel)
            noClose = 1;

        return noClose;
    }

    /// <summary>The newer, cancellable form of <see cref="WindowClosing" />.</summary>
    public event EventHandler<CancelEventArgs>? Closing;

    public event EventHandler? WindowCreating;

    /// <summary>
    ///     Registers user-defined handler methods to receive callbacks before the native window is created.
    /// </summary>
    /// <returns>
    ///     Returns the current <see cref="PhotinoWindow" /> instance.
    /// </returns>
    /// <param name="handler">
    ///     <see cref="EventHandler" />
    /// </param>
    public PhotinoWindow RegisterWindowCreatingHandler(EventHandler handler)
    {
        WindowCreating += handler;
        return this;
    }

    /// <summary>
    ///     Invokes registered user-defined handler methods before the native window is created.
    /// </summary>
    internal void OnWindowCreating()
    {
        WindowCreating?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler? WindowCreated;

    /// <summary>
    ///     Registers user-defined handler methods to receive callbacks after the native window is created.
    /// </summary>
    /// <returns>
    ///     Returns the current <see cref="PhotinoWindow" /> instance.
    /// </returns>
    /// <param name="handler">
    ///     <see cref="EventHandler" />
    /// </param>
    public PhotinoWindow RegisterWindowCreatedHandler(EventHandler handler)
    {
        WindowCreated += handler;
        return this;
    }

    /// <summary>
    ///     Invokes registered user-defined handler methods after the native window is created.
    /// </summary>
    internal void OnWindowCreated()
    {
        WindowCreated?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    ///     Registers a handler for one of the app's own schemes that answers like an HTTP route.
    /// </summary>
    /// <param name="scheme">The scheme, for example <c>yafm</c>.</param>
    /// <param name="handler">The handler that answers a request.</param>
    public PhotinoWindow RegisterResourceHandler(string scheme, NetResourceHandler handler)
    {
        ArgumentNullException.ThrowIfNull(handler);
        return RegisterCustomScheme(scheme.ToLowerInvariant(), null, handler);
    }

    private PhotinoWindow RegisterCustomScheme(string scheme, NetCustomSchemeDelegate? handler,
        NetResourceHandler? resourceHandler)
    {
        if (string.IsNullOrWhiteSpace(scheme))
            throw new ArgumentException("A scheme must be provided. (for example 'app' or 'custom'");

        if (handler == null && resourceHandler == null)
            throw new ArgumentException(
                "A handler (method) with a signature matching NetCustomSchemeDelegate must be supplied.");

        if (_nativeInstance == IntPtr.Zero)
        {
            if (!CustomSchemes.ContainsKey(scheme) && CustomSchemes.Count > 15)
                throw new ApplicationException(
                    "No more than 16 custom schemes can be set prior to initialization. Additional handlers can be added after initialization.");

            CustomSchemes.TryAdd(scheme, null);
        }
        else
            Photino_AddCustomSchemeName(_nativeInstance, scheme);

        if (resourceHandler != null)
            ResourceHandlers[scheme] = resourceHandler;
        else
            CustomSchemes[scheme] += handler;

        // A handler added after the window exists still needs the native delegate installed; the
        // scheme itself can only work if it was already in the constructor's list.
        if (resourceHandler != null && _nativeInstance != IntPtr.Zero)
            Invoke(EnsureResourceHandler);

        return this;
    }

    /// <summary>
    ///     Installs this window's native handler. Called once the window exists and before its first
    ///     navigation, because a page served from one of these schemes asks for it right away.
    /// </summary>
    private void EnsureResourceHandler()
    {
        if (_resourceHandlerInstalled || ResourceHandlers.Count == 0)
            return;

        _resourceHandlerInstalled = true;
        _resourceRequested = OnResourceRequest;

        try
        {
            Photino_SetResourceHandler(_nativeInstance, Marshal.GetFunctionPointerForDelegate(_resourceRequested));
        }
        catch (EntryPointNotFoundException)
        {
            // The C++ library has no such export; its constructor callback is used instead.
            _resourceRequested = null;
        }
    }

    /// <summary>Reads a callback string: wide on Windows, UTF-8 on the other platforms.</summary>
    internal static string ReadNativeString(IntPtr value) =>
        value == IntPtr.Zero
            ? string.Empty
            : OperatingSystem.IsWindows()
                ? Marshal.PtrToStringUni(value) ?? string.Empty
                : Marshal.PtrToStringUTF8(value) ?? string.Empty;

    /// <summary>Answers one scheme request, richer than the constructor's callback allows.</summary>
    private IntPtr OnResourceRequest(ulong requestId, IntPtr urlPtr, IntPtr methodPtr, IntPtr requestHeadersPtr,
        IntPtr body, nuint bodyLength)
    {
        var url = ReadNativeString(urlPtr);
        var method = ReadNativeString(methodPtr);
        var requestHeaders = ReadNativeString(requestHeadersPtr);
        var colon = url.IndexOf(':');

        if (colon < 0)
            return IntPtr.Zero;

        var scheme = url[..colon].ToLowerInvariant();
        var requestBody = ReadOnlyMemory<byte>.Empty;

        if (body != IntPtr.Zero && bodyLength > 0)
        {
            var buffer = new byte[(int)bodyLength];
            Marshal.Copy(body, buffer, 0, buffer.Length);
            requestBody = buffer;
        }

        if (ResourceHandlers.TryGetValue(scheme, out var resource))
        {
            var response = resource(this, requestId, method, url, requestHeaders ?? "", requestBody);
            return response is null ? IntPtr.Zero : Respond(response);
        }

        if (!CustomSchemes.TryGetValue(scheme, out var legacy) || legacy is null)
            return IntPtr.Zero;

        var stream = legacy(this, scheme, url, out var contentType);
        return stream is null
            ? IntPtr.Zero
            : Respond(new()
            {
                Headers = $"Content-Type: {contentType}",
                Body = stream
            });
    }

    /// <summary>
    ///     Copies one response into the record the native side reads and frees: the body from memory, or
    ///     the path of a file the native side streams.
    /// </summary>
    private static IntPtr Respond(PhotinoResourceResponse response)
    {
        var body = response.Body is { } stream
            ? ReadAll(stream)
            : [];

        var answer = new CppWebResourceResponse
        {
            StatusCode = response.StatusCode,
            ContentType = Marshal.StringToCoTaskMemAuto(ContentTypeOf(response.Headers)),
            Headers = Marshal.StringToCoTaskMemAuto(response.Headers ?? ""),
            Body = Marshal.AllocCoTaskMem(Math.Max(body.Length, 1)),
            BodyLength = body.Length,
            FilePath = string.IsNullOrEmpty(response.FilePath)
                ? IntPtr.Zero
                : Marshal.StringToCoTaskMemAuto(response.FilePath)
        };

        Marshal.Copy(body, 0, answer.Body, body.Length);

        var pointer = Marshal.AllocCoTaskMem(Marshal.SizeOf<CppWebResourceResponse>());
        Marshal.StructureToPtr(answer, pointer, false);
        return pointer;
    }

    private static byte[] ReadAll(Stream stream)
    {
        using (stream)
        using (var memory = new MemoryStream())
        {
            stream.CopyTo(memory);
            return memory.ToArray();
        }
    }

    /// <summary>
    ///     Answers a scheme request that the handler left open. Call it from any thread with the id the
    ///     handler was given.
    /// </summary>
    public static void ReplyResource(ulong requestId, PhotinoResourceResponse response)
    {
        ArgumentNullException.ThrowIfNull(response);

        Photino_ReplyResource(IntPtr.Zero, requestId, Respond(response));
    }

    /// <summary>The Content-Type a header block carries, which platforms without headers still need.</summary>
    private static string ContentTypeOf(string? headers)
    {
        foreach (var line in (headers ?? "").Split('\n'))
        {
            var colon = line.IndexOf(':');
            if (colon > 0 && line[..colon].Trim().Equals("Content-Type", StringComparison.OrdinalIgnoreCase))
                return line[(colon + 1)..].Trim();
        }

        return "application/octet-stream";
    }

    /// <summary>
    ///     Registers user-defined custom schemes (other than 'http', 'https' and 'file') and handler methods to receive
    ///     callbacks
    ///     when the native browser control encounters them.
    /// </summary>
    /// <remarks>
    ///     Only 16 custom schemes can be registered before initialization. Additional handlers can be added after
    ///     initialization.
    /// </remarks>
    /// <returns>
    ///     Returns the current <see cref="PhotinoWindow" /> instance.
    /// </returns>
    /// <param name="scheme">The custom scheme</param>
    /// <param name="handler">
    ///     <see cref="EventHandler" />
    /// </param>
    /// <exception cref="ArgumentException">Thrown if no scheme or handler was provided</exception>
    /// <exception cref="ApplicationException">Thrown if more than 16 custom schemes were set</exception>
    [Obsolete("Use RegisterResourceHandler, which answers with a status and headers and can stream a file or reply later.")]
    public PhotinoWindow RegisterCustomSchemeHandler(string scheme, NetCustomSchemeDelegate handler)
    {
        if (string.IsNullOrWhiteSpace(scheme))
            throw new ArgumentException("A scheme must be provided. (for example 'app' or 'custom'");

        if (handler == null)
            throw new ArgumentException(
                "A handler (method) with a signature matching NetCustomSchemeDelegate must be supplied.");

        scheme = scheme.ToLower();

        if (_nativeInstance == IntPtr.Zero)
        {
            if (CustomSchemes.Count > 15 && !CustomSchemes.ContainsKey(scheme))
                throw new ApplicationException(
                    "No more than 16 custom schemes can be set prior to initialization. Additional handlers can be added after initialization.");
            if (!CustomSchemes.ContainsKey(scheme))
                CustomSchemes.Add(scheme, null);
        }
        else
            Photino_AddCustomSchemeName(_nativeInstance, scheme);

        CustomSchemes[scheme] += handler;

        return this;
    }

    /// <summary>The native form of <see cref="OnCustomScheme" />: the strings arrive in the platform's encoding.</summary>
    private IntPtr OnCustomSchemeNative(IntPtr url, IntPtr requestHeaders) =>
        OnCustomScheme(ReadNativeString(url), ReadNativeString(requestHeaders));

    /// <summary>
    ///     Invokes registered user-defined handler methods for user-defined custom schemes (other than 'http','https', and
    ///     'file')
    ///     when the native browser control encounters them.
    /// </summary>
    /// <param name="url">URL of the Scheme</param>
    /// <param name="numBytes">Number of bytes of the response</param>
    /// <param name="contentType">Content type of the response</param>
    /// <returns>
    ///     <see cref="IntPtr" />
    /// </returns>
    /// <exception cref="ApplicationException">
    ///     Thrown when the URL does not contain a colon.
    /// </exception>
    /// <exception cref="ApplicationException">
    ///     Thrown when no handler is registered.
    /// </exception>
    public IntPtr OnCustomScheme(string url, string requestHeaders)
    {
        var colonPos = url.IndexOf(':');

        if (colonPos < 0)
            throw new ApplicationException($"URL: '{url}' does not contain a colon.");

        var scheme = url.Substring(0, colonPos).ToLower();

        if (!CustomSchemes.ContainsKey(scheme))
            throw new ApplicationException($"A handler for the custom scheme '{scheme}' has not been registered.");

        PhotinoResourceResponse? response;

        if (ResourceHandlers.TryGetValue(scheme, out var resource))
            // This path has no request id to answer later with, so only an immediate answer is used.
            response = resource.Invoke(this, 0, "GET", url, requestHeaders ?? "", ReadOnlyMemory<byte>.Empty);
        else if (CustomSchemes[scheme] is { } legacy)
        {
            var stream = legacy(this, scheme, url, out var contentType);

            response = stream is null
                ? null
                : new PhotinoResourceResponse
                {
                    Headers = $"Content-Type: {contentType}",
                    Body = stream
                };
        }
        else
            return IntPtr.Zero;

        // A null response means the handler answers later (or lets the request pass through), which
        // this older path cannot carry.
        return response is null ? IntPtr.Zero : Respond(response);
    }
}

#pragma warning restore CS0618
