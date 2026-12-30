# Proposal

## Why

The platform libraries and projects need a shared contract to cache items, so that consumers do not depend on a particular cache technology. `ICache` has been drafted in `core` with synchronous methods, which do not suit caches that require I/O.

## What Changes

- Add the `ICache` contract to the `Zetatech.Accelerate.Caching` namespace.
- Define it as asynchronous: `AddAsync`, `GetAsync<TItem>`, `RemoveAsync` and `ClearAsync`, each accepting a `CancellationToken`. They replace the synchronous methods of the draft, which was never published, so this is not a breaking change.
- Define the guarantees common to every implementation: unique case-sensitive keys, limited lifetime and no updates.
- Leave to each implementation the outcome of adding an existing key, getting an unavailable item and removing an unavailable item.

## Capabilities

### New Capabilities
- `caching`: temporary storage of items under unique keys.

### Modified Capabilities

None.

## Out of Scope

- Cache implementations and their configuration, eviction policy, capacity and serialization.
- Updating or listing items.

## Acceptance Criteria

1. The package exposes `ICache` with exactly the four asynchronous operations and no synchronous ones.
2. Every operation accepts an optional `CancellationToken`.
3. The XML documentation of the contract states the common guarantees and which outcomes each implementation defines.
4. The build has no warnings, the tests pass and `core` references no other platform library.

## Assumptions, Risks and Pending Decisions

- Assumption: type mismatches, invalid arguments and concurrent calls are also defined by each implementation.
- Assumption: a call with an already canceled token is canceled without changing the cache.
- Risk: consumers cannot switch implementations safely if they rely on an implementation-defined outcome.
- Pending decisions: none.

## Impact

- Code: `Zetatech.Accelerate/Caching/ICache.cs`.
- Documentation: `docs/architecture.md`.
- Consumers: the platform caching library and projects that cache items. No released package contains the contract.
- Dependencies: none added.
