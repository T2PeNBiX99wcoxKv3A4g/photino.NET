namespace Photino.NET;

/// <summary>
///     The browser settings a prewarm call needs. They must match the window that will be created;
///     a different profile, browser arguments or scheme set starts a separate environment.
/// </summary>
public sealed class PhotinoPrewarmOptions
{
    /// <summary>
    ///     The browser profile folder. Empty means the default profile; on Windows this is also the
    ///     WebView2 user data folder.
    /// </summary>
    public string? TemporaryFilesPath { get; init; }

    /// <summary>
    ///     The fixed-version WebView2 runtime folder, on Windows. Ignored on the other platforms.
    /// </summary>
    public string? WebView2RuntimePath { get; init; }

    /// <summary>WebView2 browser arguments, on Windows.</summary>
    public IReadOnlyList<string> BrowserArguments { get; init; } = Array.Empty<string>();

    /// <summary>The custom schemes the later window will register, at most 16.</summary>
    public IReadOnlyList<string> CustomSchemes { get; init; } = Array.Empty<string>();
}
