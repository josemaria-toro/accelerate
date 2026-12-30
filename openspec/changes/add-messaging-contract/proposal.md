# Proposal

## Why

The platform libraries and projects need a shared contract to publish messages to a queue and to process them, so that they do not depend on a particular messaging technology.

## What Changes

- Add a generic message type to the `Zetatech.Accelerate.Messaging` namespace with a unique identifier, publication date, trace identifier, span identifier and content.
- Add an interface to publish messages to a queue.
- Add an interface to subscribe to a queue and process its messages.

## Capabilities

### New Capabilities
- `messaging`: publication of messages to queues and their processing by subscribers.

### Modified Capabilities

None.

## Out of Scope

- Implementations and their configuration, connection, serialization and queue management.
- Topics or publish/subscribe fan-out.
- Delayed or scheduled messages, batches, priorities and transactions.

## Acceptance Criteria

1. The package exposes the generic message type, the publisher interface and the subscriber interface.
2. The message exposes its identifier, publication date, trace identifier, span identifier and typed content.
3. Publishing and subscribing are asynchronous and accept an optional `CancellationToken`.
4. The XML documentation states the common guarantees and which outcomes each implementation defines.
5. The build has no warnings, the tests pass and `core` references no other platform library.

## Assumptions, Risks and Pending Decisions

Assumptions:

- Each implementation defines and documents its exceptions, invalid arguments, ordering and concurrency, as in the other contracts.

Pending decisions, each with the assumption used in the spec:

1. Who fills in the message: the publisher assigns everything except the content.
2. Acknowledgement: a handler that completes acknowledges the message; one that fails does not.
3. Trace values: they identify the publishing operation and are empty when there is none.
4. Queue selection: the queue name is given in each publication and subscription.

To resolve in Design: how the message contract is identified and versioned (JSON Schema Draft 2020-12).

Risks:

- A message can be delivered more than once: handlers must tolerate duplicates.
- Content can hold sensitive data: it must not reach logs, traces or metrics.

## Impact

- Code: new files in `Zetatech.Accelerate/Messaging/`.
- Documentation: `docs/architecture.md` if needed.
- Consumers: the platform messaging library and projects that publish or process messages. The contract is new, so nothing breaks.
- Dependencies: none added.
