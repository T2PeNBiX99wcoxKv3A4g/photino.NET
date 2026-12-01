using System.Runtime.InteropServices;

namespace Photino.NET;

/// <summary>Horizontal placement of a chromeless region inside the client area.</summary>
public enum PhotinoHorizontalAlignment : byte
{
    Left = 0,
    Center = 1,
    Right = 2,
    Stretch = 3
}

/// <summary>Vertical placement of a chromeless region inside the client area.</summary>
public enum PhotinoVerticalAlignment : byte
{
    Top = 0,
    Center = 1,
    Bottom = 2,
    Stretch = 3
}

/// <summary>
///     One area of a chromeless window that starts a move (or, in the no-drag list, one that does
///     not). The area follows the window size, so the page can describe its title bar once.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct PhotinoLayoutRegion
{
    /// <summary>Width of the region; zero with <see cref="PhotinoHorizontalAlignment.Stretch" />.</summary>
    public int Width;

    /// <summary>Height of the region; zero with <see cref="PhotinoVerticalAlignment.Stretch" />.</summary>
    public int Height;

    public int MarginLeft;
    public int MarginTop;
    public int MarginRight;
    public int MarginBottom;

    public PhotinoHorizontalAlignment HorizontalAlignment;
    public PhotinoVerticalAlignment VerticalAlignment;
}
