using System.Runtime.InteropServices;

namespace Photino.NET;

/// <summary>
/// One answer to a scheme request: the status, the headers, and either a body in memory or a file
/// the native layer streams from disk.
/// </summary>
/// <remarks>
///     A <see cref="FilePath" /> is handed to the browser as a stream, so a large file never passes
///     through this process's heap. <see cref="Body" /> is read once and copied; use it for small
///     answers such as an API call.
/// </remarks>
public sealed class PhotinoResourceResponse
{
    /// <summary>The HTTP status to answer with.</summary>
    public int StatusCode { get; init; } = 200;

    /// <summary>The header block, one "Name: value" per line.</summary>
    public string? Headers { get; init; }

    /// <summary>The body, read once. Ignored when <see cref="FilePath" /> is set.</summary>
    public Stream? Body { get; init; }

    /// <summary>A file to stream to the browser instead of <see cref="Body" />.</summary>
    public string? FilePath { get; init; }

    /// <summary>Answers with a block of text.</summary>
    public static PhotinoResourceResponse FromText(
        string text,
        string contentType = "text/plain; charset=utf-8",
        int statusCode = 200) =>
        new()
        {
            StatusCode = statusCode,
            Headers = $"Content-Type: {contentType}\r\nCache-Control: no-store",
            Body = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(text))
        };

    /// <summary>Answers with bytes and an explicit content type.</summary>
    public static PhotinoResourceResponse FromBytes(
        byte[] bytes,
        string contentType,
        int statusCode = 200) =>
        new()
        {
            StatusCode = statusCode,
            Headers = $"Content-Type: {contentType}",
            Body = new MemoryStream(bytes)
        };
}
