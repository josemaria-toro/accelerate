# Proposal

## Why

The platform libraries and projects need a shared contract to persist entities without depending on a particular database or data access technology.

## What Changes

- Add `BaseEntity` and `IRepository<TEntity>` to the `Zetatech.Accelerate.Data` namespace.
- Define asynchronous, cancelable operations to insert, select, update and delete entities, one by one or in bulk.
- Leave to each implementation the exceptions it throws and the outcome when no entity has a given identifier.
- State that updates never change the identifier, creation date or creator.

## Capabilities

### New Capabilities
- `data`: persistence of entities through repositories.

### Modified Capabilities

None.

## Out of Scope

- Repository implementations, database providers, mapping and migrations.
- Units of work and transactions across operations or repositories.
- Exception types.

## Acceptance Criteria

1. The package exposes `BaseEntity` with its five properties and `IRepository<TEntity>` with its nine asynchronous operations.
2. Every operation accepts an optional `CancellationToken`.
3. The XML documentation states the common guarantees and what each implementation defines, and names no exception types.
4. The build has no warnings, the tests pass, line coverage is at least 80% and `core` references no other platform library.

## Assumptions, Risks and Pending Decisions

- Assumption: each implementation also defines the outcome of invalid arguments, such as an unsupported page size.
- Assumption: a call with an already canceled token is canceled and changes nothing.
- Risk: consumers that handle exceptions depend on a particular implementation.
- Pending decisions: none.

## Impact

- Code: `Zetatech.Accelerate/Data` and `Zetatech.Accelerate.Tests`.
- Consumers: the platform data library and projects that persist entities. No released package contains the contract.
- Dependencies: none added.
