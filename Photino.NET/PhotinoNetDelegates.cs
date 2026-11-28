using System.Drawing;
using System.Runtime.InteropServices;

namespace Photino.NET;

public partial class PhotinoWindow
{
    //FLUENT EVENT HANDLER REGISTRATION
    public event EventHandler<Point> WindowLocationChanged;

    /// <summary>
    /// Registers user-defined handler methods to receive callbacks from the native window when its location changes.
    /// </summary>
    /// <returns>
    /// Returns the current <see cref="PhotinoWindow"/> instance.
    /// </returns>
    /// <param name="handler"><see cref="EventHandler"/></param>
    public PhotinoWindow RegisterLocationChangedHandler(EventHandler<Point> handler)
    {
        WindowLocationChanged += handler;
        return this;
    }

    /// <summary>
    /// Invokes registered user-defined handler methods when the native window's location changes.
    /// </summary>
    /// <param name="left">Position from left in pixels</param>
    /// <param name="top">Position from top in pixels</param>
    internal void OnLocationChanged(int left, int top)
    {
        var location = new Point(left, top);
        WindowLocationChanged?.Invoke(this, location);
    }

    public event EventHandler<Size> WindowSizeChanged;
    /// <summary>
    /// Registers user-defined handler methods to receive callbacks from the native window when its size changes.
    /// </summary>
    /// <returns>
    /// Returns the current <see cref="PhotinoWindow"/> instance.
    /// </returns>
    /// <param name="handler"><see cref="EventHandler"/></param>
    public PhotinoWindow RegisterSizeChangedHandler(EventHandler<Size> handler)
    {
        WindowSizeChanged += handler;
        return this;
    }

    /// <summary>
    /// Invokes registered user-defined handler methods when the native window's size changes.
    /// </summary>
    internal void OnSizeChanged(int width, int height)
    {
        var size = new Size(width, height);
        WindowSizeChanged?.Invoke(this, size);
    }

    public event EventHandler WindowFocusIn;

    /// <summary>
    /// Registers registered user-defined handler methods to receive callbacks from the native window when it is focused in.
    /// </summary>
    /// <returns>
    /// Returns the current <see cref="PhotinoWindow"/> instance.
    /// </returns>
    /// <param name="handler"><see cref="EventHandler"/></param>
    public PhotinoWindow RegisterFocusInHandler(EventHandler handler)
    {
        WindowFocusIn += handler;
        return this;
    }

    /// <summary>
    /// Invokes registered user-defined handler methods when the native window focuses in.
    /// </summary>
    internal void OnFocusIn()
    {
        WindowFocusIn?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler WindowMaximized;

    /// <summary>
    /// Registers user-defined handler methods to receive callbacks from the native window when it is maximized.
    /// </summary>
    /// <returns>
    /// Returns the current <see cref="PhotinoWindow"/> instance.
    /// </returns>
    /// <param name="handler"><see cref="EventHandler"/></param>
    public PhotinoWindow RegisterMaximizedHandler(EventHandler handler)
    {
        WindowMaximized += handler;
        return this;
    }

    /// <summary>
    /// Invokes registered user-defined handler methods when the native window is maximized.
    /// </summary>
    internal void OnMaximized()
    {
        WindowMaximized?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler WindowRestored;
    /// <summary>
    /// Registers user-defined handler methods to receive callbacks from the native window when it is restored.
    /// </summary>
    /// <returns>
    /// Returns the current <see cref="PhotinoWindow"/> instance.
    /// </returns>
    /// <param name="handler"><see cref="EventHandler"/></param>
    public PhotinoWindow RegisterRestoredHandler(EventHandler handler)
    {
        WindowRestored += handler;
        return this;
    }

    /// <summary>
    /// Invokes registered user-defined handler methods when the native window is restored.
    /// </summary>
    internal void OnRestored()
    {
        WindowRestored?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler WindowFocusOut;

    /// <summary>
    /// Registers registered user-defined handler methods to receive callbacks from the native window when it is focused out.
    /// </summary>
    /// <returns>
    /// Returns the current <see cref="PhotinoWindow"/> instance.
    /// </returns>
    /// <param name="handler"><see cref="EventHandler"/></param>
    public PhotinoWindow RegisterFocusOutHandler(EventHandler handler)
    {
        WindowFocusOut += handler;
        return this;
    }

    /// <summary>
    /// Invokes registered user-defined handler methods when the native window focuses out.
    /// </summary>
    internal void OnFocusOut()
    {
        WindowFocusOut?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler WindowMinimized;

    /// <summary>
    /// Registers user-defined handler methods to receive callbacks from the native window when it is minimized.
    /// </summary>
    /// <returns>
    /// Returns the current <see cref="PhotinoWindow"/> instance.
    /// </returns>
    /// <param name="handler"><see cref="EventHandler"/></param>
    public PhotinoWindow RegisterMinimizedHandler(EventHandler handler)
    {
        WindowMinimized += handler;
        return this;
    }

    /// <summary>
    /// Invokes registered user-defined handler methods when the native window is minimized.
    /// </summary>
    internal void OnMinimized()
    {
        WindowMinimized?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler<string> WebMessageReceived;

    /// <summary>
    /// Registers user-defined handler methods to receive callbacks from the native window when it sends a message.
    /// </summary>
    /// <returns>
    /// Returns the current <see cref="PhotinoWindow"/> instance.
    /// </returns>
    /// <remarks>
    /// Messages can be sent from JavaScript via <code>window.external.sendMessage(message)</code>
    /// </remarks>
    /// <param name="handler"><see cref="EventHandler"/></param>
    public PhotinoWindow RegisterWebMessageReceivedHandler(EventHandler<string> handler)
    {
        WebMessageReceived += handler;
        return this;
    }

    /// <summary>
    /// Invokes registered user-defined handler methods when the native window sends a message.
    /// </summary>
    internal void OnWebMessageReceived(string message)
    {
        if (TryHandleScriptExecutionCallback(message))
            return;

        WebMessageReceived?.Invoke(this, message);
    }

    public event EventHandler<PopupRequestedEventArgs> PopupRequested;

    /// <summary>
    /// Registers user-defined handler methods to receive callbacks when the browser requests a popup or new window.
    /// </summary>
    /// <returns>
    /// Returns the current <see cref="PhotinoWindow"/> instance.
    /// </returns>
    /// <param name="handler"><see cref="EventHandler{PopupRequestedEventArgs}"/></param>
    public PhotinoWindow RegisterPopupRequestedHandler(EventHandler<PopupRequestedEventArgs> handler)
    {
        PopupRequested += handler;
        return this;
    }

    /// <summary>
    /// Invokes registered user-defined handler methods when the browser requests a popup or new window.
    /// </summary>
    internal byte OnPopupRequested(string url, string name, int x, int y, int width, int height)
    {
        var args = new PopupRequestedEventArgs(this, url, name, x, y, width, height);
        PopupRequested?.Invoke(this, args);
        return (byte)(args.Handled ? 1 : 0);
    }

    public delegate bool NetClosingDelegate(object sender, EventArgs e);

    public event NetClosingDelegate WindowClosing;

    /// <summary>
    /// Registers user-defined handler methods to receive callbacks from the native window when the window is about to close.
    /// Handler can return true to prevent the window from closing.
    /// </summary>
    /// <returns>
    /// Returns the current <see cref="PhotinoWindow"/> instance.
    /// </returns>
    /// <param name="handler"><see cref="NetClosingDelegate"/></param>
    public PhotinoWindow RegisterWindowClosingHandler(NetClosingDelegate handler)
    {
        WindowClosing += handler;
        return this;
    }

    /// <summary>
    /// Invokes registered user-defined handler methods when the native window is about to close.
    /// </summary>
    internal byte OnWindowClosing()
    {
        //C++ handles bool values as a single byte, C# uses 4 bytes
        byte noClose = 0;
        var doNotClose = WindowClosing?.Invoke(this, null);
        if (doNotClose ?? false)
            noClose = 1;

        return noClose;
    }

    public event EventHandler WindowCreating;

    /// <summary>
    /// Registers user-defined handler methods to receive callbacks before the native window is created.
    /// </summary>
    /// <returns>
    /// Returns the current <see cref="PhotinoWindow"/> instance.
    /// </returns>
    /// <param name="handler"><see cref="EventHandler"/></param>
    public PhotinoWindow RegisterWindowCreatingHandler(EventHandler handler)
    {
        WindowCreating += handler;
        return this;
    }

    /// <summary>
    /// Invokes registered user-defined handler methods before the native window is created.
    /// </summary>
    internal void OnWindowCreating()
    {
        WindowCreating?.Invoke(this, null);
    }

    public event EventHandler WindowCreated;

    /// <summary>
    /// Registers user-defined handler methods to receive callbacks after the native window is created.
    /// </summary>
    /// <returns>
    /// Returns the current <see cref="PhotinoWindow"/> instance.
    /// </returns>
    /// <param name="handler"><see cref="EventHandler"/></param>
    public PhotinoWindow RegisterWindowCreatedHandler(EventHandler handler)
    {
        WindowCreated += handler;
        return this;
    }

    /// <summary>
    /// Invokes registered user-defined handler methods after the native window is created.
    /// </summary>
    internal void OnWindowCreated()
    {
        WindowCreated?.Invoke(this, null);
    }


    // Schemes are answered through one process-wide handler. The constructor callback is kept for
    // the C++ library, which has no richer export.

    public delegate Stream NetCustomSchemeDelegate(object sender, string scheme, string url, out string contentType);
    internal Dictionary<string, NetCustomSchemeDelegate> CustomSchemes = new();

    /// <summary>
    /// Answers one request for one of the app's own schemes with everything an HTTP response has:
    /// the method and body of the request, and the status, headers and body of the answer. One
    /// handler can serve a whole interface — pages, scripts and API calls — without a local server.
    /// </summary>
    public delegate Stream NetResourceHandler(
        object sender, string method, string url, string requestHeaders, ReadOnlyMemory<byte> body,
        out int statusCode, out string responseHeaders);

    internal Dictionary<string, NetResourceHandler> ResourceHandlers = new();

    /// <summary>The delegate the native side calls; it must outlive every window.</summary>
    private static CppResourceRequestedDelegate? _resourceRequested;
    private static bool _resourceHandlerInstalled;

    /// <summary>
    /// Registers a handler for one of the app's own schemes that answers like an HTTP route.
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
            throw new ArgumentException("A handler (method) with a signature matching NetCustomSchemeDelegate must be supplied.");

        if (_nativeInstance == IntPtr.Zero)
        {
            if (!CustomSchemes.ContainsKey(scheme) && CustomSchemes.Count > 15)
                throw new ApplicationException("No more than 16 custom schemes can be set prior to initialization. Additional handlers can be added after initialization.");

            CustomSchemes.TryAdd(scheme, null);
        }
        else
        {
            Photino_AddCustomSchemeName(_nativeInstance, scheme);
        }

        if (resourceHandler != null)
            ResourceHandlers[scheme] = resourceHandler;
        else
            CustomSchemes[scheme] += handler;

        return this;
    }

    /// <summary>
    /// Installs the native handler once. Called before the window exists, because a page served from
    /// one of these schemes asks for it during the first navigation.
    /// </summary>
    private void EnsureResourceHandler()
    {
        if (_resourceHandlerInstalled || ResourceHandlers.Count == 0)
            return;

        _resourceHandlerInstalled = true;
        _resourceRequested = OnResourceRequest;

        try
        {
            Photino_SetResourceHandler(Marshal.GetFunctionPointerForDelegate(_resourceRequested));
        }
        catch (EntryPointNotFoundException)
        {
            // The C++ library has no such export; its constructor callback is used instead.
            _resourceRequested = null;
        }
    }

    /// <summary>Answers one scheme request, richer than the constructor's callback allows.</summary>
    private IntPtr OnResourceRequest(string url, string method, string requestHeaders, IntPtr body, nuint bodyLength)
    {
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

        Stream? response;

        if (ResourceHandlers.TryGetValue(scheme, out var resource))
        {
            response = resource(this, method, url, requestHeaders ?? "", requestBody, out var status, out var headers);
            return response is null ? IntPtr.Zero : Respond(response, status, headers);
        }

        if (!CustomSchemes.TryGetValue(scheme, out var legacy) || legacy is null)
            return IntPtr.Zero;

        response = legacy(this, scheme, url, out var contentType);
        return response is null ? IntPtr.Zero : Respond(response, 200, $"Content-Type: {contentType}");
    }

    /// <summary>Reads a handler's stream into the record the native side frees.</summary>
    private static IntPtr Respond(Stream stream, int statusCode, string? headers)
    {
        using (stream)
        using (var memory = new MemoryStream())
        {
            stream.CopyTo(memory);

            var body = memory.ToArray();
            var answer = new CppWebResourceResponse
            {
                StatusCode = statusCode,
                ContentType = Marshal.StringToCoTaskMemAuto(ContentTypeOf(headers)),
                Headers = Marshal.StringToCoTaskMemAuto(headers ?? ""),
                Body = Marshal.AllocCoTaskMem(Math.Max(body.Length, 1)),
                BodyLength = body.Length,
            };

            Marshal.Copy(body, 0, answer.Body, body.Length);

            var pointer = Marshal.AllocCoTaskMem(Marshal.SizeOf<CppWebResourceResponse>());
            Marshal.StructureToPtr(answer, pointer, false);
            return pointer;
        }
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
    /// Registers user-defined custom schemes (other than 'http', 'https' and 'file') and handler methods to receive callbacks
    /// when the native browser control encounters them.
    /// </summary>
    /// <remarks>
    /// Only 16 custom schemes can be registered before initialization. Additional handlers can be added after initialization.
    /// </remarks>
    /// <returns>
    /// Returns the current <see cref="PhotinoWindow"/> instance.
    /// </returns>
    /// <param name="scheme">The custom scheme</param>
    /// <param name="handler"><see cref="EventHandler"/></param>
    /// <exception cref="ArgumentException">Thrown if no scheme or handler was provided</exception>
    /// <exception cref="ApplicationException">Thrown if more than 16 custom schemes were set</exception>
    public PhotinoWindow RegisterCustomSchemeHandler(string scheme, NetCustomSchemeDelegate handler)
    {
        if (string.IsNullOrWhiteSpace(scheme))
            throw new ArgumentException("A scheme must be provided. (for example 'app' or 'custom'");

        if (handler == null)
            throw new ArgumentException("A handler (method) with a signature matching NetCustomSchemeDelegate must be supplied.");

        scheme = scheme.ToLower();

        if (_nativeInstance == IntPtr.Zero)
        {
            if (CustomSchemes.Count > 15 && !CustomSchemes.ContainsKey(scheme))
                throw new ApplicationException($"No more than 16 custom schemes can be set prior to initialization. Additional handlers can be added after initialization.");
            else
            {
                if (!CustomSchemes.ContainsKey(scheme))
                    CustomSchemes.Add(scheme, null);
            }
        }
        else
        {
            Photino_AddCustomSchemeName(_nativeInstance, scheme);
        }

        CustomSchemes[scheme] += handler;

        return this;
    }

    /// <summary>
    /// Invokes registered user-defined handler methods for user-defined custom schemes (other than 'http','https', and 'file')
    /// when the native browser control encounters them.
    /// </summary>
    /// <param name="url">URL of the Scheme</param>
    /// <param name="numBytes">Number of bytes of the response</param>
    /// <param name="contentType">Content type of the response</param>
    /// <returns><see cref="IntPtr"/></returns>
    /// <exception cref="ApplicationException">
    /// Thrown when the URL does not contain a colon.
    /// </exception>
    /// <exception cref="ApplicationException">
    /// Thrown when no handler is registered.
    /// </exception>
    public IntPtr OnCustomScheme(string url, string requestHeaders)
    {
        var colonPos = url.IndexOf(':');

        if (colonPos < 0)
            throw new ApplicationException($"URL: '{url}' does not contain a colon.");

        var scheme = url.Substring(0, colonPos).ToLower();

        if (!CustomSchemes.ContainsKey(scheme))
            throw new ApplicationException($"A handler for the custom scheme '{scheme}' has not been registered.");

        var statusCode = 200;
        string headers;
        Stream? responseStream;

        if (ResourceHandlers.TryGetValue(scheme, out var resource))
            responseStream = resource.Invoke(this, "GET", url, requestHeaders ?? "", ReadOnlyMemory<byte>.Empty,
                out statusCode, out headers);
        else if (CustomSchemes[scheme] is { } legacy)
        {
            responseStream = legacy(this, scheme, url, out var contentType);
            headers = $"Content-Type: {contentType}";
        }
        else
            return IntPtr.Zero;

        if (responseStream == null)
        {
            // Webview should pass through request to normal handlers (e.g., network)
            // or handle as 404 otherwise
            return IntPtr.Zero;
        }

        // Read the stream into memory and serve the bytes
        // In the future, it would be possible to pass the stream through into C++
        using (responseStream)
        using (var memory = new MemoryStream())
        {
            responseStream.CopyTo(memory);

            var body = memory.ToArray();
            var answer = new CppWebResourceResponse
            {
                StatusCode = statusCode,
                ContentType = Marshal.StringToCoTaskMemAuto(ContentTypeOf(headers)),
                Headers = Marshal.StringToCoTaskMemAuto(headers ?? ""),
                Body = Marshal.AllocCoTaskMem(Math.Max(body.Length, 1)),
                BodyLength = body.Length,
            };

            Marshal.Copy(body, 0, answer.Body, body.Length);

            var pointer = Marshal.AllocCoTaskMem(Marshal.SizeOf<CppWebResourceResponse>());
            Marshal.StructureToPtr(answer, pointer, false);
            return pointer;
        }
    }
}
