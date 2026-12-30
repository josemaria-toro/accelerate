# Architecture

`core` is the foundation of the Zetatech Accelerate engineering platform libraries. It holds the contracts and interfaces on which the other libraries and projects are built.

```mermaid
flowchart TD
    libraries["aspnet, caching, data, logging, messaging, telemetry"] --> core
    projects["Platform projects"] --> core
```

## Dependencies

`core` does not depend on other platform libraries.

## Projects

The solution `Zetatech.Accelerate.sln` contains a single library, `Zetatech.Accelerate`. It is not split into the layer projects of a complete product (see [exceptions](exceptions.md)). Its tests are in `Zetatech.Accelerate.Tests`, built with xUnit.

## Messaging

`Zetatech.Accelerate.Messaging` holds the contracts to exchange messages through queues:

| Type | Purpose |
|---|---|
| `IMessagePublisher` | Publishes content to the queue named in each call and returns the message identifier. |
| `IMessageSubscriber` | Starts and stops a subscriber. Each implementation receives and processes the messages of one queue. |
| `Message<TContent>` | A message with its identifier, publication date, trace and span identifiers and content. |

Implementations validate every message against [message.v1.schema.json](../Zetatech.Accelerate/Messaging/message.v1.schema.json), embedded in the assembly, and against the schema of its content, before publishing and before processing. The serialized message also declares the `type` and `schemaVersion` of its content.

Delivery is at least once, so processing must tolerate duplicates.
