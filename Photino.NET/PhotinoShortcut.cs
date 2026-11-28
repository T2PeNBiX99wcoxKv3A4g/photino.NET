using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Photino.NET;

/// <summary>
///     Windows shell links (the <c>.lnk</c> files the Start Menu and the Startup folder hold), written
///     and read by the native layer through the same shell objects Explorer uses.
/// </summary>
/// <remarks>
///     Only Windows has this format; the other platforms return <c>false</c> and <c>null</c>.
/// </remarks>
public static partial class PhotinoShortcut
{
    private const string DLL_NAME = "Photino.Native";

    /// <summary>
    ///     Writes a shortcut at <paramref name="linkPath" /> pointing at <paramref name="targetPath" />.
    ///     An empty <paramref name="appUserModelId" /> leaves the id off; an empty icon file uses the
    ///     target's own icon.
    /// </summary>
    public static bool Create(
        string linkPath,
        string targetPath,
        string arguments = "",
        string workingDirectory = "",
        string description = "",
        string appUserModelId = "",
        string iconFile = "",
        int iconIndex = 0) =>
        Photino_CreateShortcut(
            IntPtr.Zero,
            linkPath,
            targetPath,
            arguments,
            workingDirectory,
            description,
            appUserModelId,
            iconFile,
            iconIndex) != 0;

    /// <summary>The executable a shortcut starts, or null when it cannot be read.</summary>
    public static string? ReadTarget(string linkPath) =>
        PointerToString(Photino_GetShortcutTarget(IntPtr.Zero, linkPath));

    /// <summary>The AppUserModelID a shortcut carries, or null when it carries none.</summary>
    public static string? ReadAppUserModelId(string linkPath) =>
        PointerToString(Photino_GetShortcutAppId(IntPtr.Zero, linkPath));

    private static string? PointerToString(IntPtr pointer) =>
        pointer == IntPtr.Zero ? null : Marshal.PtrToStringAuto(pointer);

    [LibraryImport(DLL_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial byte Photino_CreateShortcut(
        IntPtr instance,
        string linkPath,
        string targetPath,
        string arguments,
        string workingDirectory,
        string description,
        string appUserModelId,
        string iconFile,
        int iconIndex);

    [LibraryImport(DLL_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial IntPtr Photino_GetShortcutTarget(IntPtr instance, string linkPath);

    [LibraryImport(DLL_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    [UnmanagedCallConv(CallConvs = new[]
    {
        typeof(CallConvCdecl)
    })]
    private static partial IntPtr Photino_GetShortcutAppId(IntPtr instance, string linkPath);
}