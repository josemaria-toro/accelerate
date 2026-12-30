# Design

## Context

`Zetatech.Accelerate/Telemetry` holds a draft with a synchronous `ITelemetry` and its data types, which no released package contains. See proposal.md for motivation and specs/telemetry/spec.md for behavior.

## Goals / Non-Goals

**Goals:** an asynchronous contract that any telemetry provider can implement.

**Non-Goals:** implementations, options types, package dependencies or changes to the data types.

## Decisions

### Public interface

```csharp
namespace Zetatech.Accelerate.Telemetry;

public interface ITelemetry
{
    Task TrackAsync(Dependency dependencyData, CancellationToken cancellationToken = default);

    Task TrackAsync(Event eventData, CancellationToken cancellationToken = default);

    Task TrackAsync(Metric metricData, CancellationToken cancellationToken = default);

    Task TrackAsync(PageView pageViewData, CancellationToken cancellationToken = default);

    Task TrackAsync(Request requestData, CancellationToken cancellationToken = default);
}
```

It belongs in `core` with its data types because libraries and projects share them, and they depend only on the base class library.

- **Asynchronous only**, as in the caching contract.
- **Completion means accepted, not stored.** Recording must not delay the operation being observed.
- **Overloads by data type** over a single method taking `BaseTelemetry`: unsupported types are rejected at compile time.

### Compatibility

The draft was never published, so nothing is marked `[Obsolete]`. Once `10.0.0` is released, adding a kind of telemetry to `ITelemetry` waits for the next major version.

### Security and observability

Client addresses, URLs, paths and additional values can contain secrets or personal data. URLs are stored complete, including their query string, by product decision; the contract removes only their credentials and forbids inferring the client address. Consumers must not record URLs whose query string carries secrets or personal data. Consumers must not add secrets or personal data to the additional values. No message contracts are involved.

### Testing

Unit tests cover the default values and properties of the data types. Behavioral scenarios are verified by each implementation.

## Risks / Trade-offs

- [A client IP address is personal data] → it is stored only when the consumer sets it; each application decides retention.
- [Query strings can carry tokens or personal data into telemetry] → consumers remove them from the URL before recording it.
- [Paths can contain personal identifiers] → not removed by the contract; consumers review what they record.
- [A consumer does not learn that storing failed] → each implementation documents how failures are reported.
