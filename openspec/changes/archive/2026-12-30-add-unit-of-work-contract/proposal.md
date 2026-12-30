# Proposal

## Why

Repositories save each operation on its own, so consumers cannot save changes to several entities together. A shared unit of work contract covers that need.

## What Changes

- Add `IUnitOfWork` to the `Zetatech.Accelerate.Data` namespace.
- Offer the operations of `IRepository<TEntity>`, except the bulk ones, as generic methods.
- Add `CommitAsync` and `RollbackAsync` to save or discard the pending changes.
- Inherit `IAsyncDisposable`; disposing discards the pending changes.

## Capabilities

### New Capabilities
- `unit-of-work`: saving changes to entities of several types together.

### Modified Capabilities

None.

## Out of Scope

- Implementations, isolation levels, nested or distributed transactions.
- Bulk operations and changes to `IRepository<TEntity>`.

## Acceptance Criteria

1. `IUnitOfWork` exposes seven generic entity operations, `CommitAsync` and `RollbackAsync`, and no bulk operations, and inherits `IAsyncDisposable`.
2. Every operation accepts an optional `CancellationToken`.
3. Calls to every overload compile.
4. The XML documentation states the common guarantees and what each implementation defines.
5. The build has no warnings, the tests pass, line coverage is at least 80% and `core` references no other platform library.

## Assumptions, Risks and Pending Decisions

- Assumption: the unit of work can be used again after a commit or a rollback.
- Assumption: changes that are never committed are not stored.
- Assumption: each implementation defines the visibility of pending changes and what remains pending after a failed commit.
- Risk: consumers can forget to commit and lose changes.
- Pending decisions: none.

## Impact

- Code: `Zetatech.Accelerate/Data/IUnitOfWork.cs`.
- Consumers: the platform data library and projects that persist entities.
- Dependencies: none added.
