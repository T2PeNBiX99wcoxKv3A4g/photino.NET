using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace Photino.NET;

/// <summary>
/// What a notification can carry beyond its title and body: the action a click reports, the button
/// that reports it, an image, and a small attribution line.
/// </summary>
/// <remarks>
///     Image and attribution are shown on Windows; the button and the attribution are ignored by the
///     other platforms, which have no equivalent in their notification API.
/// </remarks>
public sealed class PhotinoNotificationOptions
{
    /// <summary>Handed back through <see cref="PhotinoNotifications.Activated" /> when clicked.</summary>
    public string? Action { get; init; }

    /// <summary>Absolute path of an image; Windows shows it as a round app logo, Linux as the icon.</summary>
    public string? ImagePath { get; init; }

    /// <summary>Small text under the message, usually the app name. Windows only.</summary>
    public string? Attribution { get; init; }

    /// <summary>Label for a button that activates the same action. Windows only.</summary>
    public string? ButtonText { get; init; }
}
