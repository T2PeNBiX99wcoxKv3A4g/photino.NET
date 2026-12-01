using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Photino.NET;

/// <summary>One entry of a tray icon's menu.</summary>
public sealed class PhotinoTrayMenuItem
{
    /// <summary>What the native layer reports back when this entry is chosen.</summary>
    public required string Id { get; init; }

    /// <summary>What the menu shows.</summary>
    public required string Label { get; init; }

    /// <summary>Runs when the entry is chosen.</summary>
    public Action? Clicked { get; init; }

    /// <summary>Puts a separator above this entry, keeping the declaration order the display order.</summary>
    public bool SeparatorBefore { get; init; }
}

/// <summary>
///     The notification-area icon and its menu: Shell_NotifyIcon on Windows, GTK's status icon on Linux.
/// </summary>
/// <remarks>
///     There is one icon per process. <see cref="Show" /> creates it, or updates the one already
///     there; <see cref="Hide" /> removes it. Call both on the thread that owns the window: the
///     icon reports through its message queue, and the Linux one is a GTK object.
/// </remarks>
public static partial class PhotinoTray
{
    private static readonly Dictionary<string, Action> Clicked = new(StringComparer.Ordinal);

    /// <summary>The delegate the native layer calls; it must outlive the icon.</summary>
    private static CppTrayDelegate? _callback;

    /// <summary>Whether the icon is currently shown.</summary>
    public static bool Visible { get; private set; }

    /// <summary>
    ///     Shows the icon, or replaces the tooltip, icon and menu of the one already shown.
    ///     <paramref name="clicked" /> runs when the icon itself is clicked (the menu is for the other
    ///     button).
    /// </summary>
    /// <returns>True when the platform created the icon.</returns>
    public static bool Show(
        string tooltip,
        string? iconFile,
        IEnumerable<PhotinoTrayMenuItem> menu,
        Action? clicked = null)
    {
        ArgumentNullException.ThrowIfNull(menu);

        var items = menu.ToList();

        lock (Clicked)
        {
            Clicked.Clear();

            if (clicked is not null)
                Clicked["default"] = clicked;

            foreach (var item in items)
                if (item.Clicked is { } action)
                    Clicked[item.Id] = action;
        }

        _callback ??= OnTray;

        var visible = Photino_SetTrayIcon(
            IntPtr.Zero,
            tooltip,
            iconFile ?? "",
            MenuText(items),
            Marshal.GetFunctionPointerForDelegate(_callback!)) != 0;

        Visible = visible;
        return visible;
    }

    /// <summary>Removes the icon; nothing happens when it is not shown.</summary>
    public static void Hide()
    {
        Photino_RemoveTrayIcon(IntPtr.Zero);
        Visible = false;
    }

    /// <summary>The menu the native side parses: "id=label" per line, "-" for a separator.</summary>
    private static string MenuText(IEnumerable<PhotinoTrayMenuItem> items)
    {
        var text = new StringBuilder();

        foreach (var item in items)
        {
            if (item.SeparatorBefore)
                text.Append("-\n");

            text.Append(item.Id).Append('=').Append(item.Label).Append('\n');
        }

        return text.ToString().TrimEnd();
    }

    private static void OnTray(IntPtr idPtr)
    {
        var id = OperatingSystem.IsWindows()
            ? Marshal.PtrToStringUni(idPtr) ?? string.Empty
            : Marshal.PtrToStringUTF8(idPtr) ?? string.Empty;

        Action? action;

        lock (Clicked)
            Clicked.TryGetValue(id, out action);

        try
        {
            action?.Invoke();
        }
        catch
        {
            // A tray action must never take the process down.
        }
    }

    [LibraryImport("Photino.Native", StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial byte Photino_SetTrayIcon(
        IntPtr instance,
        string tooltip,
        string iconFile,
        string menu,
        IntPtr callback);

    [LibraryImport("Photino.Native", StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_RemoveTrayIcon(IntPtr instance);
}