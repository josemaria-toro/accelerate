# Validation

Date: 2026-12-30. Verified on `feature/add-data-contract`.

## Acceptance criteria

| # | Criterion | Result | Evidence |
|---|---|---|---|
| 1 | `BaseEntity` with five properties and `IRepository<TEntity>` with nine asynchronous operations | Met | The members are declared and calls to the three `SelectAsync` overloads compile |
| 2 | Every operation accepts an optional `CancellationToken` | Met | The nine signatures declare `CancellationToken cancellationToken = default` |
| 3 | Documentation states the guarantees and implementation-defined outcomes, without exception types | Met | Review of the XML documentation; no warnings with `GenerateDocumentationFile=true` |
| 4 | No warnings, tests pass, coverage of at least 80%, no platform library referenced | Met | 0 warnings, 0 errors; 10 tests passed; line coverage 100% (28/28) |

## Specification requirements

| Requirement | Covered by |
|---|---|
| Identifier and audit data | `BaseEntity` |
| Each operation saves its changes | `IRepository` summary |
| Insertion assigns identifier and dates | `InsertAsync`, `BulkInsertAsync` and `BaseEntity.Id` |
| Updates write only the values given | `UpdateAsync` and `BulkUpdateAsync` |
| All or nothing | Summaries of the bulk operations and `DeleteAsync` by expression |
| Select | The `SelectAsync` overloads |
| Paging | Paged `SelectAsync` |
| Delete | `DeleteAsync` overloads |
| Implementation-defined outcomes | `IRepository` remarks |
| Asynchronous and cancelable | Signatures and `cancellationToken` parameters |

## Resolved during validation

A default value for `page` made `SelectAsync(expression)` ambiguous (CS0121). The user removed it.

## Not verified here

The behavioral scenarios need an implementation and are verified by each implementing library.
