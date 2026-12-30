# unit-of-work Specification

## Purpose

Lets consumers read and write entities of several types and save all their changes together or discard them.

## Requirements

### Requirement: Changes are pending until committed
Inserting, updating and deleting MUST NOT store changes before a commit. An instance MUST NOT be used concurrently.

#### Scenario: Changes are not committed
- **WHEN** a consumer writes entities and never commits
- **THEN** nothing is stored

### Requirement: Commit is all or nothing
Committing SHALL store all the pending changes or none of them.

#### Scenario: Successful commit
- **WHEN** a consumer changes entities of two types and commits
- **THEN** all the changes are stored

#### Scenario: One change fails
- **WHEN** one pending change cannot be saved
- **THEN** none of them is stored

#### Scenario: Use after commit
- **WHEN** a consumer writes and commits again after a commit
- **THEN** the new changes are stored

### Requirement: Rollback discards pending changes
Rolling back SHALL discard all the pending changes without affecting committed ones.

#### Scenario: Rollback
- **WHEN** a consumer writes entities, rolls back and commits
- **THEN** nothing is stored

### Requirement: Disposal discards pending changes
A unit of work SHALL be asynchronously disposable. Disposing it MUST NOT store the pending changes.

#### Scenario: Disposed without commit
- **WHEN** a consumer writes entities and disposes the unit of work without committing
- **THEN** nothing is stored

### Requirement: Entity operations follow the repository rules
Operations SHALL apply to any entity type and follow the repository rules for identifiers, dates, updated values, selection, paging and deletion.

#### Scenario: Insert an entity
- **WHEN** a consumer inserts an entity
- **THEN** the returned entity has a new UUIDv7 identifier and current dates

#### Scenario: Update an entity
- **WHEN** a consumer updates an entity with some values null and commits
- **THEN** those values, the creation date and the creator are unchanged

#### Scenario: Select a page
- **WHEN** a consumer selects a page
- **THEN** it is numbered from 1, holds 10, 25, 50 or 100 entities and is ordered by creation date and identifier

### Requirement: Implementation-defined outcomes
Each implementation SHALL define and document its exceptions, the outcome for an unknown identifier, the visibility of pending changes and what remains pending after a failed commit.

#### Scenario: Select a pending entity
- **WHEN** a consumer selects an entity that has a pending change
- **THEN** the result is the documented one

### Requirement: Operations are asynchronous and cancelable
Every operation SHALL be asynchronous and MUST accept an optional cancellation token.

#### Scenario: Token already canceled
- **WHEN** a consumer calls an operation with a canceled token
- **THEN** the operation ends as canceled and nothing changes
