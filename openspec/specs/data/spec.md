# data Specification

## Purpose

Lets platform libraries and projects persist entities through repositories without depending on a particular database or data access technology.

## Requirements

### Requirement: Entities have an identifier and audit data
Every entity SHALL have a unique identifier, creation and update dates in UTC, and the identifiers of who created and last updated it, empty when not known.

#### Scenario: User is not known
- **WHEN** an entity is stored without a known user
- **THEN** its user identifiers are empty

### Requirement: Each operation saves its changes
Every operation that writes SHALL save its own changes before it completes. A repository instance MUST NOT be used concurrently.

#### Scenario: Successful write
- **WHEN** a write operation completes
- **THEN** its changes are stored

### Requirement: Insertion assigns identifier and dates
Inserting SHALL give the entity a new UUIDv7 identifier and the current dates, and MUST NOT insert related entities.

#### Scenario: Insert an entity
- **WHEN** a consumer inserts an entity
- **THEN** the returned entity has a new identifier and current creation and update dates

#### Scenario: Insert several entities
- **WHEN** a consumer inserts several entities
- **THEN** each has a new identifier and current dates and they are returned in the given order

### Requirement: Updates write only the values given
Updating SHALL write the values that are not null and set the update date. It MUST NOT change the identifier, creation date, creator or related entities.

#### Scenario: Update some values
- **WHEN** a consumer updates an entity leaving some values null
- **THEN** those stored values are unchanged and the update date is current

#### Scenario: Creator is not given
- **WHEN** a consumer updates an entity with an empty creator identifier
- **THEN** the stored creator is unchanged

#### Scenario: Update several entities
- **WHEN** a consumer updates several entities
- **THEN** each follows these rules and they are returned in the given order

### Requirement: Operations on several entities are all or nothing
Inserting, updating or deleting several entities MUST apply to all of them or to none.

#### Scenario: One entity fails
- **WHEN** one of the entities cannot be inserted, updated or deleted
- **THEN** no entity changes

### Requirement: Entities can be selected
A repository SHALL select an entity by identifier and all the entities that satisfy a condition.

#### Scenario: Select by identifier
- **WHEN** a consumer selects the identifier of a stored entity
- **THEN** that entity is returned

#### Scenario: Select by condition
- **WHEN** a consumer selects with a condition
- **THEN** only the entities that satisfy it are returned

### Requirement: Results can be paged
A page SHALL be numbered from 1, hold 10, 25, 50 or 100 entities (10 by default) and be ordered by creation date and identifier.

#### Scenario: Second page
- **WHEN** 15 entities satisfy the condition and a consumer selects page 2 with the default size
- **THEN** the last 5 entities in order are returned

### Requirement: Entities can be deleted
A repository SHALL delete an entity by identifier and all the entities that satisfy a condition, returning how many the condition deleted.

#### Scenario: Delete by condition
- **WHEN** a consumer deletes with a condition that three entities satisfy
- **THEN** those three are deleted and the result is three

### Requirement: Implementation-defined outcomes
Each implementation SHALL define and document the exceptions it throws and the outcome when no entity has a given identifier.

#### Scenario: Unknown identifier
- **WHEN** a consumer selects, updates or deletes an identifier that no entity has
- **THEN** the call has the documented outcome

### Requirement: Operations are asynchronous and cancelable
Every operation SHALL be asynchronous and MUST accept an optional cancellation token.

#### Scenario: Token already canceled
- **WHEN** a consumer calls an operation with a canceled token
- **THEN** the operation ends as canceled and nothing changes
