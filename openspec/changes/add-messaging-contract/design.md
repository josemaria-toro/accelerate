# Design

## Context

`core` has no messaging contract. The messaging rules of `.harness/csharp.md` require every message to have an identifier, a type, a schema version and a JSON Schema contract that is validated before publishing and before processing. See proposal.md and specs/messaging/spec.md.

## Goals / Non-Goals

**Goals:** contracts that a RabbitMQ or Azure Service Bus adapter can implement without adding dependencies to `core`.

**Non-Goals:** implementations, retry or dead-letter settings, content schemas and Inbox or Outbox support.

## Decisions

### Public types

```csharp
namespace Zetatech.Accelerate.Messaging;

public sealed class Message<TContent> where TContent : class
{
    public required TContent Content { get; init; }
    public required Guid Id { get; init; }
    public required DateTimeOffset PublishedAt { get; init; }
    public string SpanId { get; init; } = string.Empty;
    public string TraceId { get; init; } = string.Empty;
}

public interface IMessagePublisher
{
    Task<Message<TContent>> PublishAsync<TContent>(string queue, TContent content, CancellationToken cancellationToken = default) where TContent : class;
}

public interface IMessageSubscriber
{
    Task SubscribeAsync(CancellationToken cancellationToken = default);

    Task UnsubscribeAsync(CancellationToken cancellationToken = default);
}
```

They belong in `core` because publishing and processing libraries and projects share them. They depend only on the base class library.

- **Read-only message:** `init` over `set`, so a received message cannot be altered.
- **Publishing returns the message**, so the caller learns its identifier.
- **Values assigned by the publisher:** `Id` is a UUIDv7, `PublishedAt` is in UTC, and `TraceId` and `SpanId` are the lowercase hexadecimal W3C values of the current activity, or empty without one.
- **No handler, processing method or generic subscriber**, by user decision. The compiler therefore does not tie a subscriber to a content type: each implementation documents its queue and content type.
- **Tokens** cancel the call, not an established subscription; `UnsubscribeAsync` ends it.
- Each implementation defines repeated calls to subscribe or unsubscribe and what happens to messages in process when unsubscribing.

### Message contract

`Zetatech.Accelerate/Messaging/message.v1.schema.json`, embedded in the assembly so that implementations validate against the same file.

```json
{
  "$schema": "https://json-schema.org/draft/2020-12/schema",
  "$id": "urn:zetatech:accelerate:messaging:message:1.0.0",
  "title": "Message",
  "type": "object",
  "additionalProperties": false,
  "required": ["id", "type", "schemaVersion", "publishedAt", "traceId", "spanId", "content"],
  "properties": {
    "id": { "type": "string", "format": "uuid" },
    "type": { "type": "string", "minLength": 1 },
    "schemaVersion": { "type": "string", "pattern": "^\\d+\\.\\d+\\.\\d+$" },
    "publishedAt": { "type": "string", "format": "date-time" },
    "traceId": { "type": "string", "pattern": "^([0-9a-f]{32})?$" },
    "spanId": { "type": "string", "pattern": "^([0-9a-f]{16})?$" },
    "content": { "type": "object" }
  }
}
```

- `type` and `schemaVersion` identify the contract of the content. They exist only in the serialized message: implementations write and check them, and `Message<TContent>` keeps the values requested by the user. Adding them as properties was rejected for that reason.
- The owner of each content type defines its schema, stable identifier and version. Implementations validate the envelope and the content.
- The version of the envelope is in `$id`. Since the envelope rejects unknown properties, any change to it is incompatible and needs a new major version of the schema and of the package.
- A content schema change that is incompatible needs a new major `schemaVersion`; unknown versions are not processed.

### Compatibility

The types are new, so nothing is marked `[Obsolete]` and no consumer is affected. After release, adding members to the interfaces waits for the next major version.

### Errors, security and observability

Each implementation defines its exceptions and failure handling; the retry and dead-letter rules of `.harness/csharp.md` apply to it. Content must not carry secrets or unnecessary personal data, and is never written to logs, traces or metrics. Subscribers can use the trace values to link their processing to the publication.

### Testing

xUnit tests cover the values and defaults of `Message<TContent>`, and that the embedded schema declares exactly its properties plus `type` and `schemaVersion`. No schema validation package is added: behavior is verified by each implementation.

## Risks / Trade-offs

- [A subscriber contract without a content type allows mismatches] → each implementation documents it and validates the content.
- [The schema and the class can diverge] → a test compares their properties.
- [Duplicate deliveries] → subscribers use `Id` to process each message once.
