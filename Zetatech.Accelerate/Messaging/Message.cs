namespace Zetatech.Accelerate.Messaging;

/// <summary>
/// A message of a queue.
/// </summary>
/// <remarks>
/// Its serialized form follows the <c>message.v1.schema.json</c> contract, embedded in this assembly,
/// which also declares the type and schema version of the content.
/// The content must serialize to a JSON object, so strings, numbers and collections are not valid content.
/// Validation must enforce the <c>format</c> keywords of the contract, which JSON Schema Draft 2020-12 does not
/// assert by default.
/// The content must not carry secrets or unnecessary personal data.
/// </remarks>
/// <typeparam name="TContent">
/// The type of the content.
/// </typeparam>
public sealed class Message<TContent> where TContent : class
{
    /// <summary>
    /// Gets the content.
    /// </summary>
    public required TContent Content { get; init; }
    /// <summary>
    /// Gets the unique identifier, a UUIDv7. It does not change when the message is delivered again.
    /// </summary>
    public required Guid Id { get; init; }
    /// <summary>
    /// Gets the publication date, in UTC.
    /// </summary>
    public required DateTimeOffset PublishedAt { get; init; }
    /// <summary>
    /// Gets the span identifier of the operation that published the message, as lowercase hexadecimal,
    /// or an empty string when there was no trace.
    /// </summary>
    public string SpanId { get; init; } = string.Empty;
    /// <summary>
    /// Gets the trace identifier of the operation that published the message, as lowercase hexadecimal,
    /// or an empty string when there was no trace.
    /// </summary>
    public string TraceId { get; init; } = string.Empty;
}
