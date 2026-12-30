# Design

## Context

`Zetatech.Accelerate/Data` holds `BaseEntity` and `IRepository<TEntity>`, which no released package contains. See proposal.md for motivation and specs/data/spec.md for behavior.

## Goals / Non-Goals

**Goals:** a repository contract that any data access technology can implement.

**Non-Goals:** implementations, units of work, exception types and package dependencies.

## Decisions

### Public interface

```csharp
public interface IRepository<TEntity> where TEntity : BaseEntity
{
    Task<IReadOnlyList<TEntity>> BulkInsertAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TEntity>> BulkUpdateAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<int> DeleteAsync(Expression<Func<TEntity, bool>> expression, CancellationToken cancellationToken = default);

    Task<TEntity> InsertAsync(TEntity entity, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TEntity>> SelectAsync(Expression<Func<TEntity, bool>> expression, CancellationToken cancellationToken = default);

    Task<TEntity> SelectAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TEntity>> SelectAsync(Expression<Func<TEntity, bool>> expression, int page, int pageSize = 10, CancellationToken cancellationToken = default);

    Task<TEntity> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);
}
```

It belongs in `core` with `BaseEntity` because libraries and projects share them, and they depend only on the base class library.

- **Each operation saves its own changes**, so the contract has no save method.
- **Conditions are expression trees**, so implementations can translate them into queries.
- **Page sizes are limited** to 10, 25, 50 and 100 to bound results.
- **No exception types in the contract.** Implementations define them; this is a product decision.

### Compatibility

Nothing was published, so nothing is marked `[Obsolete]`. Once `10.0.0` is released, adding operations waits for the next major version.

### Security and observability

User identifiers are personal data references and must not be written to logs or telemetry. Implementations must not build queries by concatenating inputs. `core` emits no telemetry. No message contracts are involved.

### Testing

Unit tests cover `BaseEntity`. Behavioral scenarios are verified by each implementation.

## Risks / Trade-offs

- [Non-nullable values of derived entities are never null, so an update always writes them] → consumers send their current values; implementers keep the creator unchanged.
- [Consumers cannot handle errors the same way for every implementation] → each one documents its exceptions.
- [Selecting or deleting by condition can affect many rows] → consumers use paging for large selections.
