# Validation

Date: 2026-12-30. Verified on `feature/add-messaging-contract`.

## Acceptance criteria

| # | Criterion | Result | Evidence |
|---|---|---|---|
| 1 | The package exposes the message type, the publisher and the subscriber | Met | `dotnet pack` builds the package; its assembly exports `Message<TContent>`, `IMessagePublisher` and `IMessageSubscriber` |
| 2 | The message exposes identifier, publication date, trace and span identifiers and typed content | Met | Reflection over the assembly and `MessageTests` |
| 3 | Publishing and subscribing are asynchronous with an optional `CancellationToken` | Met | A project outside the repository implements both interfaces and calls every method without a token |
| 4 | Documentation states the guarantees and implementation-defined outcomes | Met | Review of the XML documentation against the spec; no warnings with `GenerateDocumentationFile=true` |
| 5 | No warnings, tests pass, no platform library referenced | Met | 0 warnings, 0 errors; 13 tests passed, including the architecture test; line coverage 100% (33/33) |

Dependencies have no outdated or vulnerable packages and Semgrep reports no findings.

## Message contract

Checked with a Draft 2020-12 validator: messages with and without trace are accepted; a missing `type` or `schemaVersion`, an unknown property, an uppercase `traceId` and a content that is not an object are rejected. A malformed `id` is accepted unless `format` assertion is enabled.

## Discrepancies corrected

The documentation did not say that the content must serialize to a JSON object, nor that `format` must be enforced. Both are now stated; signatures and schema did not change.

## Not verified here

The behavioral scenarios (publication, processing, acknowledgement, redelivery, cancellation, validation and content not being logged) need an implementation and are verified by each implementing library.
