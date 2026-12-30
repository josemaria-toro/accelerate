# caching Specification

## Purpose

Lets platform libraries and projects store items temporarily under unique keys without depending on a particular cache technology.

## Requirements

### Requirement: Items are stored under unique case-sensitive keys
An implementation SHALL make an added item retrievable by its exact key. Keys that differ only in case MUST identify different items.

#### Scenario: Retrieve an added item
- **WHEN** a consumer adds an item and gets it by the same key before it expires
- **THEN** the cache returns the stored item

#### Scenario: Keys differ in case
- **WHEN** a consumer adds different items under `Order` and `order`
- **THEN** each key returns its own item

### Requirement: Items have a limited lifetime
An item SHALL be available only during its lifetime. When no lifetime is given, the implementation MUST apply its default lifetime, which it MUST document.

#### Scenario: Item expires
- **WHEN** a consumer gets an item after its lifetime has elapsed
- **THEN** the cache does not return the expired item

#### Scenario: Default lifetime
- **WHEN** a consumer adds an item without a lifetime
- **THEN** the item is available for the default lifetime of the implementation

### Requirement: Items cannot be updated
Adding a key that holds an available item MUST NOT change that item. Each implementation SHALL define and document whether the call fails or is ignored.

#### Scenario: Add an existing key
- **WHEN** a consumer adds a different item under the key of an available item
- **THEN** the original item is unchanged and the call has the documented outcome

### Requirement: Outcome of getting an unavailable item
Each implementation SHALL define and document the outcome of getting a key that was never added, was removed or has expired.

#### Scenario: Get an unavailable key
- **WHEN** a consumer gets a key with no available item
- **THEN** the call has the documented outcome and returns no previously stored item

### Requirement: Items can be removed
Removing an available item SHALL make it unavailable and MUST NOT affect other items.

#### Scenario: Remove an available item
- **WHEN** a consumer removes an available item
- **THEN** the item is no longer available and its key can be added again

### Requirement: Outcome of removing an unavailable item
Each implementation SHALL define and document the outcome of removing a key with no available item. The call MUST NOT affect other items.

#### Scenario: Remove an unavailable key
- **WHEN** a consumer removes a key with no available item
- **THEN** the call has the documented outcome and other items are unchanged

### Requirement: All items can be cleared
Clearing the cache SHALL make all its items unavailable. Clearing an empty cache MUST succeed.

#### Scenario: Clear a cache with items
- **WHEN** a consumer clears a cache that holds items
- **THEN** none of those items is available and their keys can be added again

#### Scenario: Clear an empty cache
- **WHEN** a consumer clears a cache with no items
- **THEN** the call succeeds

### Requirement: Operations are asynchronous and cancelable
Every operation SHALL be asynchronous and MUST accept an optional cancellation token.

#### Scenario: Token already canceled
- **WHEN** a consumer calls an operation with a canceled token
- **THEN** the operation ends as canceled and the cache is unchanged
