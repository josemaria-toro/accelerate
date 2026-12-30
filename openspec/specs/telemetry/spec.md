# telemetry Specification

## Purpose

Lets platform libraries and projects record telemetry about what an application does without depending on a particular telemetry provider.

## Requirements

### Requirement: Kinds of telemetry
An implementation SHALL record dependencies, events, metrics, page views and requests, each with its name, timestamp, client address, additional values and the data of its kind.

#### Scenario: Record each kind
- **WHEN** a consumer records valid data of any of the five kinds
- **THEN** the implementation accepts it with the values given

### Requirement: Mandatory data
Every item MUST have a name. A dependency MUST have a kind and a target; a page view a URL; a request a method, a path and a URL. A metric value MUST be a finite number. Each implementation SHALL define and document the outcome of invalid data.

#### Scenario: Mandatory value is missing
- **WHEN** a consumer records data without a mandatory value or with a metric value that is not finite
- **THEN** the call has the documented outcome

### Requirement: Recording does not wait for storage
Recording SHALL be asynchronous and MUST NOT wait for the data to be stored. Each implementation SHALL define and document what happens when storing fails.

#### Scenario: Data is accepted
- **WHEN** a consumer records data
- **THEN** the call completes once the data is accepted, even if it is not stored yet

### Requirement: Recording is cancelable
Every recording operation MUST accept an optional cancellation token.

#### Scenario: Token already canceled
- **WHEN** a consumer records data with a canceled token
- **THEN** the operation ends as canceled and nothing is recorded

### Requirement: Missing timestamps are filled in
When no timestamp is given, the implementation SHALL use the current time, minus the duration for requests and dependencies.

#### Scenario: Event without timestamp
- **WHEN** a consumer records an event without a timestamp
- **THEN** it is stored with the current time

#### Scenario: Request without timestamp
- **WHEN** a consumer records a request that lasted two seconds without a timestamp
- **THEN** it is stored with the current time minus two seconds

### Requirement: URLs are stored complete
An implementation MUST store URLs complete, including their path and query string, but without credentials.

#### Scenario: URL with query string
- **WHEN** a consumer records a URL with a path and a query string
- **THEN** the stored URL keeps both

#### Scenario: URL with credentials
- **WHEN** a consumer records a URL with credentials
- **THEN** the stored URL does not contain them

### Requirement: Request paths contain only the path
The path of a request MUST NOT include the scheme, the domain or the query string.

#### Scenario: Record a request
- **WHEN** a consumer records a request for `https://example.com/orders?page=2`
- **THEN** its URL is that complete address and its path is `/orders`

### Requirement: Only the given client address is stored
An implementation MUST NOT store a client address other than the one given in the data.

#### Scenario: No client address
- **WHEN** a consumer records data without a client address
- **THEN** no client address is stored
