using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Photino.NET;

/// <summary>
///     Global key combinations: RegisterHotKey on Windows, where the window's message queue delivers
///     them; a passive X11 grab or the desktop's GlobalShortcuts portal on Linux; an AppKit event
///     monitor on macOS, which needs the Accessibility permission.
/// </summary>
/// <remarks>
///     Windows registers on the thread that owns the window, and a registration made before the window
///     exists is queued and applied when it is created; the Linux and macOS backends need no window. A
///     combination is written "ctrl+alt+space", with the modifiers first and one key at the end; every
///     part is case-insensitive.
/// </remarks>
public static partial class PhotinoHotkey
{
    private static readonly Dictionary<int, Action> Pressed = new();
    private static readonly Dictionary<int, CppHotkeyDelegate> Callbacks = new();
    private static readonly object Gate = new();

    /// <summary>
    ///     Registers <paramref name="combination" /> under <paramref name="id" />, replacing whatever that
    ///     id held before. Returns false when the platform refuses it or another process already owns it.
    /// </summary>
    public static bool Register(int id, string combination, Action pressed)
    {
        ArgumentNullException.ThrowIfNull(pressed);

        Unregister(id);

        CppHotkeyDelegate callback = () => Fire(id);

        var registered = Photino_RegisterHotkey(
            IntPtr.Zero,
            id,
            combination,
            Marshal.GetFunctionPointerForDelegate(callback)) != 0;

        if (!registered)
            return false;

        lock (Gate)
        {
            Pressed[id] = pressed;
            Callbacks[id] = callback;
        }

        return true;
    }

    /// <summary>Unregisters <paramref name="id" />; nothing happens when it was never registered.</summary>
    public static void Unregister(int id)
    {
        Photino_UnregisterHotkey(IntPtr.Zero, id);

        lock (Gate)
        {
            Pressed.Remove(id);
            Callbacks.Remove(id);
        }
    }

    /// <summary>Unregisters everything this process registered.</summary>
    public static void UnregisterAll()
    {
        int[] ids;

        lock (Gate)
            ids = [.. Callbacks.Keys];

        foreach (var id in ids)
            Unregister(id);
    }

    private static void Fire(int id)
    {
        Action? action;

        lock (Gate)
            Pressed.TryGetValue(id, out action);

        try
        {
            action?.Invoke();
        }
        catch
        {
            // A hot key handler must never take the process down.
        }
    }

    [LibraryImport("Photino.Native", StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial byte Photino_RegisterHotkey(
        IntPtr instance,
        int id,
        string combination,
        IntPtr callback);

    [LibraryImport("Photino.Native")]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial void Photino_UnregisterHotkey(IntPtr instance, int id);
}