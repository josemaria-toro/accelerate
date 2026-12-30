# Spec Delta

## Purpose

Lets platform libraries and projects publish messages to queues and process them without depending on a particular messaging technology.

## ADDED Requirements

### Requirement: Messages carry their identity, origin and content
A message SHALL have a unique identifier, a publication date, a trace identifier, a span identifier and a content of the type chosen by the consumer.

#### Scenario: Process a published message
- **WHEN** a subscriber receives a published message
- **THEN** it has the identifier, publication date, trace identifier, span identifier and content it was published with

### Requirement: Publishing assigns the message values
Publishing content to a queue SHALL create a message with a new identifier and the current date.

#### Scenario: Publish the same content twice
- **WHEN** a publisher publishes the same content twice
- **THEN** two messages with different identifiers are added to the queue

#### Scenario: Publication fails
- **WHEN** a message cannot be added to the queue
- **THEN** the publication fails and is not reported as successful

### Requirement: Messages keep the trace of their publication
The trace and span identifiers SHALL identify the operation that published the message. They MUST be empty when there is no trace.

#### Scenario: Publish within a trace
- **WHEN** content is published during a traced operation
- **THEN** the message holds the trace and span identifiers of that operation

#### Scenario: Publish without a trace
- **WHEN** content is published with no traced operation
- **THEN** the message has empty trace and span identifiers

### Requirement: Subscribers process the messages of a queue
A subscription SHALL pass each message of its queue to the handler of the subscriber until the subscription ends.

#### Scenario: Message available
- **WHEN** a queue with an active subscription receives a message
- **THEN** the handler receives the message

#### Scenario: Subscription ended
- **WHEN** a message is published after the subscription has ended
- **THEN** the handler does not receive it and the message is not lost

### Requirement: The handler outcome acknowledges the message
A message MUST be removed from the queue only after its handler completes. Each implementation SHALL define and document what happens to a message whose handler fails.

#### Scenario: Handler completes
- **WHEN** the handler completes successfully
- **THEN** the message is removed from the queue

#### Scenario: Handler fails
- **WHEN** the handler fails
- **THEN** the message is not discarded silently and follows the documented outcome

### Requirement: Messages can be delivered more than once
An implementation SHALL deliver each message at least once. A redelivered message MUST keep its identifier so that handlers can detect duplicates.

#### Scenario: Redelivery
- **WHEN** a message is delivered again
- **THEN** it has the same identifier as in the first delivery

### Requirement: Publishing and subscribing are asynchronous and cancelable
Publishing and subscribing SHALL be asynchronous and MUST accept an optional cancellation token.

#### Scenario: Token already canceled
- **WHEN** a consumer publishes or subscribes with a canceled token
- **THEN** the operation ends as canceled and no message is added or processed

### Requirement: Message content is not exposed
Implementations MUST NOT write the content of messages to logs, traces or metrics.

#### Scenario: Processing fails
- **WHEN** an implementation records a processing failure
- **THEN** the record does not include the content of the message
