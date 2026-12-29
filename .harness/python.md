# Python development guide

## Scope and supported versions

Python is approved for backend application development. All content, including this guide, documentation, source code, identifiers, comments, messages and exceptions, must be written in English without mixing languages.

Use a stable version of Python that has active security support. Before creating a project or updating dependencies, check the interpreter's support lifecycle and the compatibility of the selected dependencies. Pin and review the versions of the tools and dependencies used in development, CI and production.

Products developed with Python must be versioned using Semantic Versioning (SemVer) in accordance with the SemVer 2.0.0 specification. Publishable artifacts and releases must use the `MAJOR.MINOR.PATCH` format, with prerelease and build labels only when they are necessary and following the SemVer rules.

## Architecture

Applications must follow a hexagonal architecture and the SOLID principles. Dependencies must point inward: the domain and the application must not depend on infrastructure or on delivery frameworks.

| Layer | Responsibilities |
|---|---|
| Domain | Entities, value objects, rules and invariants; no dependencies on frameworks or infrastructure. |
| Application | Use cases and orchestration; declares ports for persistence, messaging and external services. |
| Infrastructure | Adapters that implement the application ports, including persistence, messaging, HTTP clients and external SDKs. |
| Entry points | FastAPI routes, message consumers, scheduled tasks and workers; they translate external inputs into use case calls. |

Routes must not contain domain rules or access SQLAlchemy directly. Use cases must depend on contracts defined in the application layer, not on concrete adapters.

## Technology selection

| Status | Technology | Use |
|---|---|---|
| Recommended | Python with active security support | Backend applications |
| Recommended | FastAPI | HTTP APIs |
| Recommended | Pydantic | Data validation and input and output schemas |
| Recommended | PostgreSQL with `asyncpg` | Asynchronous relational persistence |
| Accepted | SQL Server with `aioodbc` | Asynchronous relational persistence |
| Accepted | SQLite with `aiosqlite` | Asynchronous relational persistence |
| Recommended | SQLAlchemy 2.x with `AsyncSession` | ORM and asynchronous access to the database; mandatory when a relational database is needed |
| Recommended | Alembic | Schema migrations; mandatory when a relational database is needed |
| Recommended | `httpx` | Asynchronous HTTP clients in services; synchronous clients only in scripts and command-line tools |
| Recommended | Standard `logging` | Structured activity logging |
| Recommended | RabbitMQ with `aio-pika` | Local or containerized asynchronous messaging |
| Recommended | Asynchronous Azure Event Grid SDK | Asynchronous event distribution in Azure |
| Recommended | Asynchronous Azure Service Bus SDK | Queues and reliable asynchronous messaging in Azure |
| Recommended | `pytest` | Unit and integration tests |
| Recommended | Testcontainers | Ephemeral dependencies for tests |
| Recommended | Ruff | Formatting, linting and compatible static checks |
| Recommended | Pyright or mypy | Static type analysis; choose one for CI |
| Recommended | `uv` | Management of environments, dependencies and the lockfile |
| Recommended | Docker and Docker Compose | Reproducible dependencies in development and CI |
| Accepted | `structlog` | Structured logs if the requirements justify an additional dependency |
| Accepted | Docker Compose for tests | When Testcontainers is not available or Compose makes local execution easier |
| Rejected | Other web frameworks as the default option for new services | FastAPI is the approved framework; exceptions require justification |
| Rejected | Other relational databases for new applications | Only PostgreSQL, SQLite and SQL Server are supported |
| Rejected | Direct database access from routes or use cases | Persistence through ports and infrastructure adapters |
| Rejected | `requests` for new asynchronous clients | Use `httpx` when asynchronous I/O is required |
| Rejected | Dependencies or versions without security support | Keep supported versions and scan dependencies in CI |

Accepted alternatives require validating compatibility, operation and cost during design. Exceptions are governed by the "Exceptions to the guide" section.

## Persistence

If an application needs a database, it must use SQLAlchemy and Alembic with PostgreSQL, which is recommended, SQL Server or SQLite. The infrastructure layer must provide:

- Concrete repositories and, when they add value, generic base classes that do not hide queries, relationship loading or transactional behavior.
- A unit of work that defines the transactional boundary of the use case.
- Repositories and units of work that receive the SQLAlchemy session in the constructor.
- Explicit configuration of the mapping between entities and tables.
- Alembic migrations versioned and reviewed together with the code.

Repositories must not open, close or commit transactions. The session must have a lifecycle limited to the use case or the request, and the unit of work must control the commit or rollback. Do not share sessions between requests, threads or concurrent tasks.

### Synchronous and asynchronous operations

The design may combine synchronous and asynchronous code depending on the operation, but access to the database and to messaging systems must always use asynchronous drivers and clients. Use `AsyncSession` with `asyncpg` for PostgreSQL, `aioodbc` for SQL Server or `aiosqlite` for SQLite, and asynchronous clients for RabbitMQ, Event Grid or Service Bus.

- Do not use `Session` or synchronous database drivers in the application.
- Do not call synchronous messaging clients.
- Routes and use cases that access the database or messaging must use asynchronous operations and correctly propagate task cancellation through `asyncio.CancelledError`.
- Synchronous code may be used for operations that do not block I/O, such as bounded CPU computations or in-memory transformations.
- Do not block the event loop. Run synchronous operations that may block, or intensive computations, in an appropriate executor or worker.
- Ensure that asynchronous sessions and clients are closed even in the event of errors or cancellation.

### Conventions for persisted entities

All tables must include the following columns. The column types are those of PostgreSQL; the other engines use their closest type for identifiers and UTC dates.

| Column | PostgreSQL type | Requirement |
|---|---|---|
| `id` | `uuid` | Mandatory primary key; UUIDv7 generated by the application |
| `created_at` | `timestamptz` | Mandatory creation date in UTC |
| `created_by` | `uuid` | Mandatory if the application manages users |
| `updated_at` | `timestamptz` | Mandatory last update date in UTC |
| `updated_by` | `uuid` | Mandatory if the application manages users |

In Python, represent persisted dates with time-zone-aware `datetime` objects normalized to UTC. Reject naive datetimes at application boundaries. In SQLAlchemy, configure temporal columns with a time zone.

Generate UUIDv7 in the application. Use `uuid.uuid7()` if it is available in the supported version of Python; otherwise, use an approved dependency that implements UUIDv7. Centralize generation in an abstraction and do not depend on implicit generation by the database.

### Sessions, repositories and units of work

The session factory is responsible for creating sessions and for closing them at the end of their scope. Repositories and the unit of work receive an already created session through the constructor. The repository never commits the transaction.

**Example**

```python
from typing import Generic, TypeVar
from uuid import UUID

from sqlalchemy import select
from sqlalchemy.ext.asyncio import AsyncSession

TEntity = TypeVar("TEntity")


class AsyncRepository(Generic[TEntity]):
    def __init__(
        self,
        session: AsyncSession,
        entity_type: type[TEntity],
    ) -> None:
        self._session = session
        self._entity_type = entity_type

    async def get_by_id(self, entity_id: UUID) -> TEntity | None:
        statement = select(self._entity_type).filter_by(id=entity_id)
        return await self._session.scalar(statement)


class AsyncUnitOfWork:
    def __init__(self, session: AsyncSession) -> None:
        self._session = session

    async def commit(self) -> None:
        await self._session.commit()

    async def rollback(self) -> None:
        await self._session.rollback()
```

The example shows the injection of `AsyncSession` and the commit boundary. In production code, use specific models. Concrete repositories may expose domain-oriented queries. Avoid generic CRUD repositories that hide queries, relationship loading or transactional behavior.

The concrete unit of work may expose repositories that share exactly the same session. The commit must be performed only once when the use case completes successfully; in the event of an error, execute a rollback and propagate the exception. The lifecycle and closing of the session belong to the adapter or the session factory.

### Mapping and migrations

Configure tables, columns, keys, relationships, indexes and constraints explicitly with SQLAlchemy. Keep the domain independent of SQLAlchemy when this is feasible; mappings and persistence models belong to infrastructure.

Migrations must be generated with Alembic, reviewed manually and tested in CI. Do not modify a migration that has been applied to a shared database; create a new migration. Separate the runtime credentials from the credentials used to apply migrations.

## Messaging

The messaging technology must be chosen according to the deployment environment:

- RabbitMQ for local or containerized applications.
- Azure Event Grid or Azure Service Bus for applications deployed in Azure, both containerized and non-containerized.

Messaging adapters belong to infrastructure and must use the asynchronous APIs of the corresponding client. Producers and consumers must integrate with the event loop without blocking it. Use cases must depend on ports defined by the application.

Each message must have a unique identifier, a type, a schema version and a contract defined in JSON Schema Draft 2020-12. Validate the message before publishing it and before processing it. Invalid messages must be rejected or sent to dead-letter. Define compatibility rules for schema changes. Do not include secrets or unnecessary personal data.

For transient failures, use exponential backoff with jitter and retry limits. Do not retry permanent failures. Send messages that exhaust their retries to dead-letter.

### Inbox and Outbox

Persist the business changes and the Outbox record in the same database transaction. A background dispatcher publishes the pending records and marks them as published only after receiving confirmation from the broker. Delivery may be repeated if a confirmation is lost, so consumers must be idempotent.

Consumers must insert the message ID into Inbox and apply the business change in the same transaction. Enforce a uniqueness constraint on the message ID; a duplicate ID must not apply the change again.

The Inbox and Outbox tables must also comply with the auditing and UUIDv7 conventions. Define a retention and cleanup policy for processed and published messages.

## HTTP clients and resilience

Use `httpx` for outgoing HTTP requests. Create and reuse clients within a scope managed by the application; do not create one client per request. Explicitly configure the base address, a bounded timeout, headers and client closing during shutdown.

Use asynchronous clients (`httpx.AsyncClient`) for the HTTP operations of services. Do not make HTTP requests with synchronous clients in services or block the event loop. The synchronous `httpx` client is allowed only in scripts and command-line tools that do not run inside a service or an event loop.

Apply retries and circuit breakers only when they are appropriate for the operation. Use exponential backoff with jitter, retry only transient errors and handle cancellations and permanent responses correctly. Avoid automatic retries of non-idempotent operations if the external system does not support idempotency keys.

## Logging and observability

Use the standard `logging` module with structured logs and appropriate levels:

| Level | Use |
|---|---|
| `DEBUG` | Development and investigation details |
| `INFO` | Expected progress and completion of an operation |
| `WARNING` | Recoverable or unexpected conditions |
| `ERROR` | Failure of an operation |
| `CRITICAL` | Serious failure that affects the process or service availability |

Do not log secrets, credentials, tokens, connection strings or personal data. Do not log complete request, response or message bodies without reviewing them and applying secure redaction. Prefer structured properties to interpolated strings. Sanitize exceptions and input data before sending them to log providers.

### W3C distributed tracing

Propagate the W3C context through `traceparent` and `tracestate` in HTTP and in message metadata. When consuming messages, associate the operation with the received context. Do not build trace identifiers manually. Instrumentation must cover HTTP requests, database access and messaging.

Include `trace_id` and `span_id` in logs when they are available. Collect request rate, error and duration (RED) metrics, as well as relevant operational metrics, such as persistence failures, retries and queue depth. The guide does not prescribe an instrumentation library or a trace or metrics provider; the selection is made according to the needs of the project. Do not include secrets or personal data in attributes, labels or baggage.

## Code and project conventions

- Follow PEP 8; use `snake_case` for modules, functions and variables, and `PascalCase` for classes.
- The names of properties exposed through JSON must use `camelCase`. Keep `snake_case` in Python identifiers and configure Pydantic to generate the corresponding JSON aliases.
- When converting external objects to JSON contracts, only the properties that explicitly match the contract must be mapped. Additional properties must not be included or inferred.
- Private instance attributes must start with `_`.
- Keep a clear responsibility per module; avoid excessively large modules.
- Use type annotations in interfaces, public functions and boundaries between layers.
- Use explicit constructor dependency injection for services and adapters.
- Propagate cancellation and timeouts in asynchronous I/O operations.
- Validate inputs at the corresponding boundary and do not trust external types without validation.
- Keep code, comments and documentation in English.
- Avoid mutable global state, implicit singletons and hidden dependencies.

Organize the project by layers and use names in English:

```text
contoso_order_management/
    domain/
    application/
    infrastructure/
    api/
tests/
pyproject.toml
```

Each solution must include a `README.md` and architecture documentation that describes the layers, the use cases, the endpoints, the configuration, how to run and test the project locally, and the relevant behavior changes.

## Configuration

Declare validated configuration through environment variables and typed configuration models, for example with Pydantic Settings. Non-sensitive values may have documented default values; critical options must be validated at startup and stop the startup if they are missing.

In Azure, access Azure Key Vault through Managed Identity. Do not store secrets in source code, in versioned configuration files, container images or logs. Maintain explicit configuration precedence and do not log sensitive values.

### Database configuration provider

Non-Azure environments may additionally use a database as a configuration provider. It is optional and not allowed in Azure. Its values take precedence over default values, configuration files and environment variables.

The provider must:

- Be implemented as a custom settings source (for example, with Pydantic Settings) in the infrastructure layer.
- Use one of the supported database engines with asynchronous access, loading the configuration without blocking the event loop.
- Obtain its connection settings from environment variables or configuration files, with credentials supplied only through environment variables or approved secure storage.
- Encrypt any secret or sensitive value stored in the database, and keep the encryption key outside that database.
- Use a least-privilege account with read-only access for the application.
- Stop the startup if the provider is enabled and cannot load the configuration.

## Security

### API protection

- Protect external communications with TLS and do not allow unencrypted HTTP in production.
- Validate the signature, issuer, audience and expiration of access tokens.
- Apply explicit policy-based authorization and least privilege; authentication is not equivalent to authorization.
- Validate inputs and set limits on request size, concurrency and rate.
- Configure CORS with explicit allowed origins. Apply CSRF protection when cookies are used.
- Return generic errors to the client; do not expose traces, internal details or configuration.

### Data protection and supply chain

- Minimize personal data and define retention and deletion periods.
- Encrypt data in transit and at rest according to its classification.
- Apply least privilege to database accounts and protect backups.
- Keep dependencies supported, pin versions and scan direct and transitive dependencies in CI.
- Run static analysis, secret detection and vulnerability scanning of dependencies and images.
- Generate an SBOM for each publishable artifact and keep it with the artifact.
- Review dependencies and sources before incorporating them; do not use untrusted packages.

## Testing

Unit and integration tests are mandatory. Use `pytest`. Unit tests must cover domain rules and use cases, including normal cases, boundaries and errors. They must be deterministic and must not depend on external services.

Organize tests by objective:

- Unit tests for domain and application.
- Integration tests for the database, SQLAlchemy, Alembic, messaging, HTTP clients and routes.
- Contract tests for message schemas and APIs.
- Architecture tests to check the allowed dependencies between layers.
- Load or endurance tests when there are explicit performance or availability requirements.

By default, require at least 80% line coverage in CI and measure branch coverage for critical rules. Coverage does not replace the review of relevant cases; prioritize domain, authorization, validation, idempotency, cancellation and transient failures. Exceptions must be justified and approved.

Integration tests must use the chosen database engine and the chosen broker or service. Prefer Testcontainers when the CI infrastructure allows it; use Docker Compose as a documented alternative. Test migrations from an empty database, idempotency, rollback, W3C propagation and the handling of duplicate, invalid or out-of-order messages.

Do not include secrets or real personal data in fixtures, logs or test artifacts. CI must keep the test results and coverage reports.

## Static analysis and build

All solutions must include:

- `pyproject.toml` as the central project and tool configuration.
- Versioned lockfile for application and development dependencies.
- Ruff for formatting and linting.
- Pyright or mypy configured for CI.
- Strict typing at the domain and application boundaries when feasible.
- Tests and security analysis in CI.
- Reproducible build of packages or images.

## Exceptions to the guide

The rules in this guide may be breached only through an explicit, approved exception with a review date. Each exception must document:

- Exact scope: affected project, component, environment or operation.
- Rule being excluded and technical or operational reason.
- Risks and compensating controls.
- Alternatives evaluated.
- Owner of the decision.
- Review date, expiry date and withdrawal or remediation plan.

Record the exception alongside the repository and maintain traceability from the change that introduces it to its approval and expiry.

Controls for secrets, encryption, authentication, authorization, input validation, dependency security and personal data protection cannot be disabled through an ordinary exception. Any exception related to those controls requires formal security approval and immediate review.
