# Proposal

## Why

The platform libraries and projects need a shared contract to record telemetry without depending on a particular telemetry provider. `ITelemetry` and its data types have been drafted in `core` with synchronous methods, which do not suit providers that require I/O.

## What Changes

- Add the `ITelemetry` contract and its data types (`BaseTelemetry`, `Dependency`, `Event`, `Metric`, `PageView`, `Request` and `RequestMethods`) to the `Zetatech.Accelerate.Telemetry` namespace.
- Replace the synchronous `Track` overloads of the draft with `TrackAsync` overloads that accept a `CancellationToken`. The draft was never published, so this is not a breaking change.
- Define the guarantees common to every implementation: recording does not wait for storage, URLs are stored complete without credentials and missing timestamps are filled in.

## Capabilities

### New Capabilities
- `telemetry`: recording of dependencies, events, metrics, page views and requests.

### Modified Capabilities

None.

## Out of Scope

- Telemetry implementations, providers, export, sampling and configuration.
- Changes to the properties of the data types.

## Acceptance Criteria

1. `ITelemetry` exposes exactly five `TrackAsync` overloads, one per data type, and no synchronous ones.
2. Every overload accepts an optional `CancellationToken`.
3. The XML documentation states the common guarantees and what each implementation defines.
4. The build has no warnings, the tests pass, line coverage is at least 80% and `core` references no other platform library.

## Assumptions, Risks and Pending Decisions

- Assumption: the returned task completes when the data has been accepted, not when it has been stored.
- Assumption: each implementation defines the outcome of invalid data and of failures while storing it.
- Assumption: a call with an already canceled token is canceled and records nothing.
- Risk: client addresses, URLs and paths can contain personal data, and query strings can contain tokens or other secrets.
- Pending decisions: none.

## Impact

- Code: `Zetatech.Accelerate/Telemetry` and `Zetatech.Accelerate.Tests`.
- Consumers: the platform telemetry library and projects that record telemetry. No released package contains the contract.
- Dependencies: none added.
