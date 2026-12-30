# Proposal

## Why

The platform libraries and projects need a shared contract to publish messages to a queue and to process them, so that they do not depend on a particular messaging technology.

## What Changes

- Add a generic message type to the `Zetatech.Accelerate.Messaging` namespace with a unique identifier, publication date, trace identifier, span identifier and content.
- Add an interface to publish messages to the queue named in each publication.
- Add an interface for subscribers, each specific to one queue, that receive and process its messages themselves, with no handler.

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

Decisions taken by the user:

1. The publisher assigns every message value except the content.
2. A message is acknowledged when its processing completes, and is not when it fails.
3. The trace values identify the publishing operation and are empty when there is none.
4. Each publication names its queue; each subscriber is specific to one existing queue.
5. Subscribers take no handler: receiving and processing are part of each implementation.
6. The subscriber interface is not generic and has no processing method: it only starts and ends the subscription.

Pending decisions: none.

To resolve in Design: how the message contract is identified and versioned (JSON Schema Draft 2020-12).

Risks:

- A message can be delivered more than once: subscribers must tolerate duplicates.
- Content can hold sensitive data: it must not reach logs, traces or metrics.

## Impact

- Code: new files in `Zetatech.Accelerate/Messaging/`.
- Documentation: `docs/architecture.md` if needed.
- Consumers: the platform messaging library and projects that publish or process messages. The contract is new, so nothing breaks.
- Dependencies: none added.
