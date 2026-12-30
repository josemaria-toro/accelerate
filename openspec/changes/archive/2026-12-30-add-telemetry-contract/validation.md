# Validation

Date: 2026-12-30. Verified on `feature/add-telemetry-contract`, including the user's renaming of the `TrackAsync` parameters and the decision to store URLs complete.

## Acceptance criteria

| # | Criterion | Result | Evidence |
|---|---|---|---|
| 1 | Exactly five `TrackAsync` overloads and no synchronous ones | Met | `ITelemetry.cs` declares only the five overloads for `Dependency`, `Event`, `Metric`, `PageView` and `Request` |
| 2 | Every overload accepts an optional `CancellationToken` | Met | The five signatures declare `CancellationToken cancellationToken = default` |
| 3 | Documentation states the common guarantees and what implementations define | Met | Review of the XML documentation against the table below; building with `GenerateDocumentationFile=true` reports no warnings |
| 4 | No warnings, tests pass, coverage of at least 80%, no platform library referenced | Met | `dotnet build`: 0 warnings, 0 errors; `dotnet test`: 8 passed, including the architecture test; line coverage 100% (23/23) |

## Specification requirements

| Requirement | Covered by |
|---|---|
| Kinds of telemetry | The five overloads and data types |
| Mandatory data | Property documentation and `ITelemetry` remarks |
| Recording does not wait for storage | `ITelemetry` summary, remarks and return values |
| Recording is cancelable | Signatures and `cancellationToken` parameters |
| Missing timestamps are filled in | `ITelemetry` remarks and `Timestamp` |
| URLs are stored complete | `ITelemetry` summary, `Url` and `Referrer` |
| Request paths contain only the path | `Request.Path` |
| Only the given client address is stored | `ITelemetry` remarks and `ClientAddress` |

## Not verified here

The behavioral scenarios need an implementation and are verified by each implementing library.
