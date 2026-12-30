# Design

## Context

`Zetatech.Accelerate/Caching/ICache.cs` holds a synchronous draft that no released package contains. `core` only defines contracts; implementations live in other libraries. See proposal.md for motivation and specs/caching/spec.md for behavior.

## Goals / Non-Goals

**Goals:** a small asynchronous contract that in-memory and distributed caches can implement.

**Non-Goals:** base classes, implementations, options types or package dependencies.

## Decisions

### Public interface

```csharp
namespace Zetatech.Accelerate.Caching;

public interface ICache
{
    Task AddAsync(string key, object item, TimeSpan? lifetime = null, CancellationToken cancellationToken = default);

    Task<TItem> GetAsync<TItem>(string key, CancellationToken cancellationToken = default);

    Task RemoveAsync(string key, CancellationToken cancellationToken = default);

    Task ClearAsync(CancellationToken cancellationToken = default);
}
```

It belongs in `core` because libraries and projects share it, and it depends only on the base class library.

- **Asynchronous only.** Keeping synchronous methods too would force every implementation to provide both and invite blocking over I/O.
- **`Task` over `ValueTask`.** It is simpler to consume and follows the platform guide. `ValueTask` would save allocations on in-memory hits.
- **Implementation-defined outcomes** for an existing or unavailable key, instead of fixing exceptions or default values in the contract. This is a product decision.
- **Own contract** over `IDistributedCache` or `HybridCache`: it avoids a package dependency and keeps typed retrieval and the no-update rule.

### Compatibility

The draft was never published, so nothing is marked `[Obsolete]`. Once `10.0.0` is released, adding or changing members waits for the next major version.

### Security, errors and observability

Keys and items may be sensitive: the documentation asks implementers not to write them to logs, traces or metrics. Error outcomes are documented by each implementation. `core` emits no telemetry. No message contracts are involved.

### Testing

`core` only holds the contract, so there is no implementation work and no new test. The build and the existing architecture test verify it. Behavioral scenarios are verified by each implementation.

## Risks / Trade-offs

- [`ClearAsync` on a store shared with other applications or caches could remove their items] → the contract covers only the items of the cache; implementations must limit the removal to them.
- [Implementations behave differently] → each one documents its outcomes; consumers must not assume them.
- [`Task<TItem>` is non-nullable, but an implementation may answer a miss with a default value] → state in the XML documentation that the implementation documents it.
- [The package does not include XML documentation files, so IDEs of consumers do not show these rules] → out of scope; enable it in a separate change if wanted.
