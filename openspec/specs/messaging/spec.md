# messaging Specification

## Purpose

Lets platform libraries and projects publish messages to queues and process them without depending on a particular messaging technology.

## Requirements

### Requirement: Messages carry their identity, origin and content
A message SHALL have a unique identifier, a publication date, a trace identifier, a span identifier and a content of the type chosen by the consumer.

#### Scenario: Process a published message
- **WHEN** a subscriber receives a published message
- **THEN** it has the identifier, publication date, trace identifier, span identifier and content it was published with

### Requirement: Publishing assigns the message values
Publishing content SHALL add to the queue named in the publication a message with a new identifier and the current date.

#### Scenario: Publish to a queue
- **WHEN** a publisher publishes content naming a queue
- **THEN** the message is added to that queue only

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
Each subscriber SHALL be specific to one queue and MUST let the consumer start and end its subscription. While subscribed, it MUST receive and process the messages of that queue, and no others.

#### Scenario: Message available
- **WHEN** a queue with an active subscription receives a message
- **THEN** the subscriber receives and processes the message

#### Scenario: Message in another queue
- **WHEN** a message is added to a different queue
- **THEN** the subscriber does not receive it

#### Scenario: Subscription ended
- **WHEN** a message is published after the subscription has ended
- **THEN** the subscriber does not receive it and the message is not lost

### Requirement: The processing outcome acknowledges the message
A message MUST be removed from the queue only after its processing completes. Each implementation SHALL define and document what happens to a message whose processing fails.

#### Scenario: Processing completes
- **WHEN** the processing of a message completes successfully
- **THEN** the message is removed from the queue

#### Scenario: Processing fails to complete
- **WHEN** the processing of a message fails
- **THEN** the message is not discarded silently and follows the documented outcome

### Requirement: Messages can be delivered more than once
An implementation SHALL deliver each message at least once. A redelivered message MUST keep its identifier so that subscribers can detect duplicates.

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

### Requirement: Messages follow a versioned contract
An implementation SHALL validate each message against its JSON Schema contract before publishing and before processing it. A message MUST declare the type and schema version of its content.

#### Scenario: Invalid publication
- **WHEN** a consumer publishes content that does not satisfy its contract
- **THEN** the publication fails and no message is added

#### Scenario: Invalid or unknown message received
- **WHEN** a subscriber receives an invalid message or an unknown schema version
- **THEN** it does not process it, and rejects it or sends it to dead-letter without discarding it silently
