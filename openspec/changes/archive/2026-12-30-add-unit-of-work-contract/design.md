# Design

## Context

`IRepository<TEntity>` saves each operation on its own. See proposal.md for motivation and specs/unit-of-work/spec.md for behavior.

## Goals / Non-Goals

**Goals:** save changes to several entity types together.

**Non-Goals:** implementations, transaction options and bulk operations.

## Decisions

### Public interface

```csharp
public interface IUnitOfWork : IAsyncDisposable
{
    Task CommitAsync(CancellationToken cancellationToken = default);

    Task DeleteAsync<TEntity>(Guid id, CancellationToken cancellationToken = default) where TEntity : BaseEntity;

    Task<int> DeleteAsync<TEntity>(Expression<Func<TEntity, bool>> expression, CancellationToken cancellationToken = default) where TEntity : BaseEntity;

    Task<TEntity> InsertAsync<TEntity>(TEntity entity, CancellationToken cancellationToken = default) where TEntity : BaseEntity;

    Task RollbackAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TEntity>> SelectAsync<TEntity>(Expression<Func<TEntity, bool>> expression, CancellationToken cancellationToken = default) where TEntity : BaseEntity;

    Task<TEntity> SelectAsync<TEntity>(Guid id, CancellationToken cancellationToken = default) where TEntity : BaseEntity;

    Task<IReadOnlyList<TEntity>> SelectAsync<TEntity>(Expression<Func<TEntity, bool>> expression, int page, int pageSize = 10, CancellationToken cancellationToken = default) where TEntity : BaseEntity;

    Task<TEntity> UpdateAsync<TEntity>(TEntity entity, CancellationToken cancellationToken = default) where TEntity : BaseEntity;
}
```

- **Generic methods, not a generic interface**, so one instance covers several entity types.
- **Explicit `CommitAsync` and `RollbackAsync`.** A single save method would leave no way to discard pending changes without dropping the instance; saving in each operation would not group changes.
- **Inherits `IAsyncDisposable`**, so consumers can use `await using`. Adding it after `10.0.0` would break implementers.
- **`page` has no default value**, which would make `SelectAsync<TEntity>(expression)` ambiguous.

### Compatibility

A new interface; nothing is marked `[Obsolete]`. Once `10.0.0` is released, adding operations waits for the next major version.

### Security, errors and observability

As in the repository contract. Implementations define their exceptions. `core` emits no telemetry and there are no message contracts.

### Testing

The interface has no executable code. Behavioral scenarios are verified by each implementation.

## Risks / Trade-offs

- [Changes are lost when the consumer does not commit] → the documentation states that changes are pending until committed.
- [Selections may or may not include pending changes] → each implementation documents it.
- [Non-nullable values of derived entities are always written by an update] → consumers send their current values.
