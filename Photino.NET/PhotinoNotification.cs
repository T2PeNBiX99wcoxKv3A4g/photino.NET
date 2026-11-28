namespace Photino.NET;

/// <summary>
///     A native notification: a title and a body, plus the optional action a click reports back.
/// </summary>
/// <remarks>
///     The action is a string the app defines, usually the page it belongs to. It is handed back to
///     <see cref="Activated" /> when the body or the button is clicked, which is what
///     <see cref="PhotinoWindow.SendNotification(string, string)" /> cannot do.
/// </remarks>
public sealed class PhotinoNotification
{
    /// <summary>The first line of the notification.</summary>
    public required string Title { get; init; }

    /// <summary>The text under the title.</summary>
    public required string Body { get; init; }

    /// <summary>The value a click reports; empty when the notification is not clickable.</summary>
    public string? Action { get; init; }

    /// <summary>The label of the button that reports the action; empty for a body click only.</summary>
    public string? ButtonText { get; init; }

    /// <summary>An image shown next to the text (Windows) or as the icon (Linux).</summary>
    public string? ImagePath { get; init; }

    /// <summary>A small line under the text, such as where the notification came from.</summary>
    public string? Attribution { get; init; }

    /// <summary>Called with the action when the notification is clicked.</summary>
    public Action<string>? Activated { get; init; }
}