namespace Photino.NET;

/// <summary>
///     Represents the edges/corners that can be used to resize a window
/// </summary>
public enum PhotinoWindowHitTestCode
{
    Left,
    Right,
    Top,
    Bottom,
    TopLeft,
    TopRight,
    BottomLeft,
    BottomRight
}

/// <summary>
///     What <see cref="PhotinoWindow.SetPageSuspended" /> did with the page.
/// </summary>
public enum PhotinoPageState : byte
{
    /// <summary>The platform has no way to suspend or drop the page.</summary>
    Unsupported = 0,

    /// <summary>
    ///     A suspend dropped or froze the page, or a resume found it still loaded. Either way the page
    ///     is not loading: a frozen page is ready at once.
    /// </summary>
    Done = 1,

    /// <summary>A resume is loading the page again; it reports ready once it is mounted.</summary>
    Reloading = 2
}