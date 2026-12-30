# C# development guide

## Scope and supported versions

C# is an approved language for backend application development. Source code must be written in English. Identifiers, comments, messages and exceptions must not mix languages.

All content, including this guide, documentation, source code and comments, must be written in English.

Versions of .NET and C# that are part of a Long-Term Support (LTS) release with active support must always be used. Before creating a project or updating dependencies, check that the selected SDK and runtime are still within their support period.

Products developed with C# must be versioned using Semantic Versioning (SemVer) in accordance with the SemVer 2.0.0 specification. Publishable artifacts and releases must use the `MAJOR.MINOR.PATCH` format, with prerelease and build labels only when necessary and following the SemVer rules. The version of NuGet packages is defined in the "NuGet package version" section of [branching.md](branching.md).

## Architecture

Applications must follow a hexagonal architecture and the SOLID principles. Dependencies must point inward: the domain and the application must not depend on infrastructure or delivery frameworks.

| Layer | Responsibilities |
|---|---|
| Domain | Domain entities, value objects, rules and contracts; no dependencies on frameworks or infrastructure. |
| Application | Use cases and orchestration; depends on the domain and declares ports for persistence, messaging and external services. |
| Infrastructure | Adapters that implement the application/domain ports, including persistence, messaging, HTTP clients and external SDKs. |
| Entry points | ASP.NET Core controllers, message consumers, scheduled tasks and workers; they translate external inputs into use case calls. |

Controllers and consumers must not contain domain rules or access Entity Framework directly.

## Technology selection

| Status | Technology | Use |
|---|---|---|
| Recommended | C# on .NET LTS | Backend applications |
| Recommended | ASP.NET Core MVC controllers | HTTP APIs |
| Recommended | PostgreSQL and Entity Framework Core | Relational persistence |
| Recommended | EF Core Fluent API | Data model configuration |
| Recommended | Npgsql EF Core provider | PostgreSQL connectivity |
| Recommended | `HttpClient` with `IHttpClientFactory` | Outgoing HTTP requests |
| Recommended | `ILogger` | Structured activity logging |
| Recommended | `System.Diagnostics.Activity` | W3C distributed tracing |
| Recommended | RabbitMQ | Local or containerized messaging |
| Recommended | Azure Event Grid | Event distribution in Azure |
| Recommended | Azure Service Bus | Queues and reliable messaging in Azure |
| Recommended | Polly v8 `ResiliencePipeline` | Retry and circuit breaker policies |
| Recommended | Inbox and Outbox with EF Core | Idempotency and reliable message publishing |
| Recommended | JSON Schema Draft 2020-12 | Message contract validation |
| Recommended | xUnit | Unit and integration tests |
| Recommended | Docker and Docker Compose | Reproducible dependencies for local tests and CI |
| Accepted | SQLite and SQL Server with Entity Framework Core | Relational persistence |
| Accepted | Managed PostgreSQL in Azure | Managed PostgreSQL hosting |
| Accepted | Managed or hosted RabbitMQ | RabbitMQ hosting for local or containerized applications |
| Recommended | OpenAPI/Swagger | HTTP API documentation |
| Accepted | OpenTelemetry | One of the options to instrument and export traces and metrics |
| Rejected | Other relational databases for new applications | Only PostgreSQL, SQLite and SQL Server are supported |
| Rejected | Direct database access from controllers or use cases | Persistence must use infrastructure ports and adapters |
| Rejected | `HttpClient` instances created manually per request | `IHttpClientFactory` must be used |
| Rejected | Unapproved messaging systems | The messaging options listed above must be used |

Accepted options require validating compatibility, operation and cost during design.

## Persistence

If an application needs a database, it must use Entity Framework Core with PostgreSQL, which is recommended, SQLite or SQL Server. The column types below are those of PostgreSQL; the other engines use their closest type for identifiers and UTC dates. The infrastructure layer must provide:

- A generic base class for repositories.
- A generic base class for units of work.
- Concrete repositories derived from a generic repository that receives the EF Core context.
- Model configuration through Fluent API; domain entities must not use EF attributes.

A repository base class may instead create and own its context. The context is internal, receives the settings and the repository, and delegates the data model to the repository, which configures it with Fluent API. Each operation of such a repository saves its own changes.

### Conventions for persisted entities

All tables must include:

| Column | Type | Requirement |
|---|---|---|
| `id` | UUID | Mandatory primary key; UUIDv7 generated by the application |
| `created_at` | `timestamptz` | Mandatory creation date in UTC |
| `created_by` | UUID | Mandatory if the application manages users |
| `updated_at` | `timestamptz` | Mandatory last update date in UTC |
| `updated_by` | UUID | Mandatory if the application manages users |

`DateTimeOffset` is preferred in .NET. Values persisted or communicated externally must be normalized to UTC (zero offset). Conversions to local time must only be performed in the input and output adapters.

The UUIDv7 must be generated in the application, not in PostgreSQL. `Guid.CreateVersion7()` must be used when it is available in the selected LTS framework. If the LTS target does not provide it, use an approved UUIDv7 generator. Centralize generation in a single application service or abstraction and configure EF keys as `ValueGeneratedNever()`.

### EF Core context

**File: `ApplicationDbContext.cs`**

```csharp
public sealed class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }
}
```

### Generic repository

Each type must be in its own file.

**File: `IRepository.cs`**

```csharp
public interface IRepository<TEntity>
    where TEntity : class
{
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(TEntity entity, CancellationToken cancellationToken);
    void Update(TEntity entity);
    void Remove(TEntity entity);
}
```

**File: `Repository.cs`**

```csharp
public abstract class Repository<TContext, TEntity> : IRepository<TEntity>
    where TContext : DbContext
    where TEntity : class
{
    protected readonly TContext _context;
    protected readonly DbSet<TEntity> _entities;

    protected Repository(TContext context)
    {
        _context = context;
        _entities = context.Set<TEntity>();
    }

    public virtual async Task<TEntity?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _entities.FindAsync([id], cancellationToken);
    }

    public virtual Task AddAsync(
        TEntity entity,
        CancellationToken cancellationToken)
    {
        return _entities.AddAsync(entity, cancellationToken).AsTask();
    }

    public virtual void Update(TEntity entity) => _entities.Update(entity);

    public virtual void Remove(TEntity entity) => _entities.Remove(entity);
}
```

Concrete repositories may add domain-specific queries.

### Generic unit of work

**File: `IUnitOfWork.cs`**

```csharp
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
```

**File: `UnitOfWork.cs`**

```csharp
public abstract class UnitOfWork<TContext> : IUnitOfWork
    where TContext : DbContext
{
    protected readonly TContext _context;

    protected UnitOfWork(TContext context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
```

Concrete units of work may expose application-specific repositories and control transactions.

### Fluent configuration

Tables, columns, keys, relationships, indexes and constraints must be configured explicitly through `IEntityTypeConfiguration<TEntity>`.

**File: `CustomerConfiguration.cs`**

```csharp
public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public CustomerConfiguration()
    {
    }

    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("customers");
        builder.HasKey(customer => customer.Id);
        builder.Property(customer => customer.Id).ValueGeneratedNever();
        builder.Property(customer => customer.CreatedAt).IsRequired();
        builder.Property(customer => customer.UpdatedAt).IsRequired();
    }
}
```

## Messaging

The messaging technology must be chosen according to the deployment environment:

- RabbitMQ for local or containerized applications.
- Azure Event Grid or Azure Service Bus for applications deployed in Azure, both containerized and non-containerized.

Messaging adapters belong to infrastructure. Use cases must depend on ports defined by the application.

Each message must have a unique identifier, a type, a schema version and a contract defined in JSON Schema. It must be validated against the approved schema before it is published and before a consumed message is processed. Invalid messages must be rejected or sent to dead-letter. Define and document the compatibility rules for schema changes. Messages must not contain secrets or unnecessary personal data.

Exponential backoff with jitter must be used for transient failures. Do not retry permanent failures. Send messages that exhaust their retries to a dead-letter queue or equivalent.

### Message schema example

Use JSON Schema Draft 2020-12. Assign each message type a stable schema identifier and an explicit version. Incompatible changes require a new major version of the schema. Consumers must validate the declared version and must not silently process unknown versions.

**File: `order-created.v1.schema.json`**

```json
{
  "$schema": "https://json-schema.org/draft/2020-12/schema",
  "$id": "https://schemas.example.com/orders/order-created/v1.0.0",
  "title": "OrderCreated",
  "type": "object",
  "additionalProperties": false,
  "required": ["messageId", "schemaVersion", "orderId", "occurredAt"],
  "properties": {
    "messageId": { "type": "string", "format": "uuid" },
    "schemaVersion": { "const": "1.0.0" },
    "orderId": { "type": "string", "format": "uuid" },
    "occurredAt": { "type": "string", "format": "date-time" }
  }
}
```

Publishers must validate the serialized message against this schema before sending it. Consumers must validate it before deserializing it to application types or processing it. Invalid messages must be rejected or sent to dead-letter; never silently discarded.

### Inbox and Outbox

Persist business changes and the corresponding Outbox record in the same database transaction. A background dispatcher publishes pending Outbox records and marks them as published only after receiving confirmation from the broker. Because delivery may be repeated if the confirmation is lost, consumers must be idempotent.

Consumers must insert the message ID into Inbox and apply the business change in the same database transaction. A uniqueness constraint must be enforced on the message ID. A duplicate ID means that the message has already been processed; do not apply the change again.

**PostgreSQL schema example** (these tables must also include the required audit fields; the other engines use their closest column types):

```sql
CREATE TABLE outbox_messages (
    id uuid PRIMARY KEY,
    message_id uuid NOT NULL UNIQUE,
    message_type text NOT NULL,
    schema_version text NOT NULL,
    payload jsonb NOT NULL,
    occurred_at timestamptz NOT NULL,
    created_at timestamptz NOT NULL,
    updated_at timestamptz NOT NULL,
    published_at timestamptz NULL,
    attempt_count integer NOT NULL DEFAULT 0
);

CREATE TABLE inbox_messages (
    id uuid PRIMARY KEY,
    message_id uuid NOT NULL UNIQUE,
    message_type text NOT NULL,
    schema_version text NOT NULL,
    received_at timestamptz NOT NULL,
    created_at timestamptz NOT NULL,
    updated_at timestamptz NOT NULL,
    processed_at timestamptz NULL
);
```

If the application manages users, include `created_by` and `updated_by` in these tables. Generate each `id` in the application as a UUIDv7.

HTTP operations that support idempotency must accept and validate `Idempotency-Key`, persist the result and prevent duplicate executions for the same key.

## HTTP clients and resilience

Use `HttpClient` through `IHttpClientFactory`; do not create a new instance for each request. Explicitly configure the base address, timeout, headers and cancellation behavior.

Implement retries and circuit breakers using Polly v8 `ResiliencePipeline`. Use exponential backoff with jitter, retry only transient failures and handle cancellations and permanent responses appropriately. Set a bounded timeout for each external operation.

## Logging and observability

Use `ILogger` structured logging with the appropriate severity level:

| Level | Use |
|---|---|
| `Trace` | Detailed diagnostic data |
| `Debug` | Details for development and investigation |
| `Information` | Expected progress and completion of an operation |
| `Warning` | Recoverable or unexpected conditions |
| `Error` | Failure of an operation |
| `Critical` | Severe failure that affects the process or service availability |

Do not log secrets, credentials, tokens, connection strings or personal data. Do not log complete request, response or message bodies without reviewing them and applying secure redaction. Apply centralized redaction or filtering before sending data to logging providers. Sanitize exception messages and properties that may contain sensitive information; do not log unfiltered exceptions if they may expose it.

Correlate logs with the active W3C `traceId` and `spanId`. Use structured properties instead of interpolated strings and prefer non-sensitive technical identifiers.

**File: `OrderService.cs`**

```csharp
public sealed class OrderService
{
    private readonly ILogger<OrderService> _logger;

    public OrderService(ILogger<OrderService> logger)
    {
        _logger = logger;
    }

    public async Task ExecuteAsync(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting order processing");

        try
        {
            await ProcessAsync(orderId, cancellationToken);
            _logger.LogInformation("Order processing completed");
        }
        catch (Exception exception)
        {
            _logger.LogError(
                "Order processing failed with exception type {ExceptionType}",
                exception.GetType().Name);
            throw;
        }
    }

    private Task ProcessAsync(Guid orderId, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
```

### W3C distributed tracing

Use `System.Diagnostics.Activity` and W3C Trace Context. Configure the chosen tracing provider to listen to the application's `ActivitySource` instances and instrument `HttpClient`. With an active `Activity`, .NET HTTP instrumentation propagates `traceparent` and `tracestate`; do not manually build or overwrite these headers.

Also propagate the W3C context across asynchronous operations and messaging. Before publishing a message, the adapter must include `traceparent` and, when present, `tracestate` as message properties or metadata. When consuming it, the adapter must open a server or consumer `Activity` associated with the received context, without manually fabricating the `traceId` and `spanId` identifiers.

The application must produce traces and metrics. This guide does not prescribe a telemetry library or provider: OpenTelemetry is one option among others, and the selection is made according to the needs of the project.

- Instrument ASP.NET Core, `HttpClient`, Entity Framework Core and, when approved support exists, the messaging client.
- Create custom `Meter` instances for relevant business or technical operations.
- Record RED metrics: request rate, errors and duration.
- Add metrics for queue depth, retries, dead-letter and persistence failures when relevant.
- Export traces and metrics to the telemetry backend of each environment.
- Use adaptive sampling or a documented policy; do not sample indiscriminately without knowing the operational requirements.

W3C identifiers must be kept in the technical dimension of logs and telemetry. Do not add personal information, secrets, complete bodies or sensitive results to tags, metadata, attributes or baggage.

**File: `ExternalClient.cs`**

```csharp
public sealed class ExternalClient
{
    private static readonly ActivitySource _activitySource =
        new("Contoso.OrderManagement.ExternalClient");

    private readonly HttpClient _httpClient;

    public ExternalClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task SendAsync(CancellationToken cancellationToken)
    {
        using Activity? activity = _activitySource.StartActivity(
            "external.send",
            ActivityKind.Client);

        activity?.SetTag("peer.service", "external-api");

        using HttpResponseMessage response = await _httpClient.GetAsync(
            "/resource",
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }
}
```

Include `traceId` and `spanId` in logs and telemetry when available. Record the operation name and result when useful, without adding personal or sensitive data to tags or baggage.

## Code and project conventions

### Constructors and entry point

Classes must use explicit classic constructors with a body; do not use primary constructors in ordinary classes. Inject dependencies through constructors and assign them to private fields.

Applications must expose a `Program` class with a classic `Main` method. Do not use top-level statements. ASP.NET Core applications must also use this explicit entry point.

**File: `Program.cs`**

```csharp
public sealed class Program
{
    private Program()
    {
    }

    public static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers();

        WebApplication app = builder.Build();
        app.MapControllers();
        app.Run();
    }
}
```

### ASP.NET Core controllers and routes

ASP.NET Core APIs must use controllers derived from `ControllerBase`; do not use Minimal APIs as the main interface. Controllers are input adapters: they define HTTP routes and attributes, validate and translate requests, invoke use cases and convert results into HTTP responses. They must not contain domain logic or access EF Core directly.

All API endpoints, including health checks, must follow the format:

```text
api/v<version>/<path>
```

The version must be an integer and routes must use English names, in lowercase and in REST style.

```csharp
[ApiController]
[Route("api/v1/orders")]
public sealed class OrdersController : ControllerBase
{
    public OrdersController()
    {
    }
}
```

Health checks must use the same prefix; for example, `/api/v1/health/live` and `/api/v1/health/ready`.

### JSON contracts

The names of properties exposed through JSON must use `camelCase`. Configure the serializer to apply `JsonNamingPolicy.CamelCase` and keep C# identifiers in `PascalCase`.

When converting external objects to JSON contracts, only the properties that explicitly match the contract must be mapped. Additional properties must not be included or inferred.

### Solution and project names

Projects must follow the format `<Manufacturer>.<Product>.<Layer>` and the solution `<Manufacturer>.<Product>.sln`. Test projects must add the `.Tests` suffix: `<Manufacturer>.<Product>.<Layer>.Tests`. Use English names in PascalCase.

```text
Contoso.OrderManagement.sln
Contoso.OrderManagement.Domain
Contoso.OrderManagement.Application
Contoso.OrderManagement.Infrastructure
Contoso.OrderManagement.Api
Contoso.OrderManagement.Worker
Contoso.OrderManagement.Domain.Tests
```

Avoid generic or ambiguous names for manufacturer/product, such as `Project`, `Core` or `Backend`.

### Solution documentation

Each solution must include documentation in English, maintained alongside the code and updated with changes in architecture or behavior. At a minimum, it must include a `README.md` and architecture documentation in `docs/`.

The documentation must describe:

- The solution architecture and its main components, preferably with a Mermaid diagram.
- The distribution of projects and layers, their responsibilities and the allowed dependencies between them.
- The main use cases and how they relate to the domain and the adapters.
- Relevant usage examples, including requests and responses where applicable.
- The available endpoints: HTTP method, versioned route, purpose, parameters, body and relevant responses. Every HTTP API must keep its OpenAPI contract up to date.
- How to configure, run and test the solution locally.

Changes that add or modify layers, use cases or endpoints must update the corresponding documentation in the same change.

### Strong name signing

All projects must produce strong-named assemblies. Centralize the signing configuration in `Directory.Build.props` at the solution root and do not disable it without an approved architecture exception.

```xml
<Project>
  <PropertyGroup>
    <SignAssembly>true</SignAssembly>
    <ContinuousIntegrationBuild Condition="'$(CI)' == 'true' or '$(TF_BUILD)' == 'True'">true</ContinuousIntegrationBuild>
  </PropertyGroup>

  <PropertyGroup Condition="'$(StrongNameKeyFile)' != ''">
    <AssemblyOriginatorKeyFile>$(StrongNameKeyFile)</AssemblyOriginatorKeyFile>
  </PropertyGroup>

  <PropertyGroup Condition="'$(StrongNameKeyFile)' == ''">
    <AssemblyOriginatorKeyFile>$(MSBuildThisFileDirectory)&lt;SolutionName&gt;.snk</AssemblyOriginatorKeyFile>
    <PublicSign>true</PublicSign>
  </PropertyGroup>

  <Target Name="ValidateStrongNameKey"
          BeforeTargets="CoreCompile"
          Condition="'$(ContinuousIntegrationBuild)' == 'true' and !Exists('$(StrongNameKeyFile)')">
    <Error Text="CI builds require StrongNameKeyFile to point to an existing private signing key." />
  </Target>
</Project>
```

The signing configuration must meet these rules:

- CI must supply the private key path through the `StrongNameKeyFile` property. CI builds must fail when the property is not defined or points to a file that does not exist.
- `CI` is defined by GitHub Actions and GitLab CI, and `TF_BUILD` by Azure Pipelines. Any other CI system must pass `-p:ContinuousIntegrationBuild=true`.
- Local builds must use public signing (`PublicSign`) with `<SolutionName>.snk`, a key file with the same name as the solution, stored in the repository. This file must contain only the public key.
- Publicly signed assemblies must not be published or deployed. Only assemblies signed with the private key in CI can be distributed.
- The private key must be retrieved from approved secure storage during the CI run, written outside the repository directory and deleted when the run finishes.
- The key must not be printed in logs or retained in artifacts or caches.

Strong name signing does not replace artifact integrity or code signing. Do not store private signing keys in any repository, public or private; manage them through approved secure storage for CI. Distribute only the public key when necessary.

### Fields, files and migrations

Class fields must start with `_`; local variables do not need this prefix.

Each source code file must contain a single type. The file name must match the type, for example `OrderService.cs`. Partial declarations of the same type in several files are allowed when generation tools require it.

Name EF Core migrations using the format `<UTC timestamp>_<PascalCaseDescription>`, for example `20261220201500_AddOrderStatus`. Keep the generated migration, designer and model snapshot files under version control. Never rename or rewrite a migration applied to a shared database; create another migration.

### General style

- Use constructor dependency injection; avoid mutable global state and static service dependencies.
- Use `async`/`await` and propagate `CancellationToken` in operations that wait for or access external resources.
- Validate inputs at the corresponding boundary.
- Maintain a consistent convention for `var` and explicit types.
- Limit comments to explaining non-obvious aspects.

## Configuration

Use JSON files, environment variables and, for Azure deployments, Azure Key Vault. Non-Azure environments may additionally use a database as a configuration provider:

1. `appsettings.json` and `appsettings.<Environment>.json` contain non-sensitive default values.
2. Environment variables take precedence over JSON values.
3. In Azure, Azure Key Vault provides secrets and sensitive values and takes precedence over JSON and environment variables.
4. Outside Azure, an optional database configuration provider takes precedence over JSON and environment variables.

Use Azure Managed Identity to access Key Vault. Never store credentials or secrets in source code or in JSON configuration. Validate the required options at startup and stop the startup if any critical configuration is missing. Never log configuration values that may be sensitive.

In `Main`, add the configuration providers to the `WebApplicationBuilder` in the required priority order, leaving the highest-priority provider last:

```csharp
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false)
    .AddJsonFile(
        $"appsettings.{builder.Environment.EnvironmentName}.json",
        optional: true)
    .AddEnvironmentVariables();

string? keyVaultUri = builder.Configuration["KeyVault:Uri"];

if (!string.IsNullOrWhiteSpace(keyVaultUri))
{
    builder.Configuration.AddAzureKeyVault(
        new Uri(keyVaultUri),
        new DefaultAzureCredential());
}
```

Every Azure deployment, regardless of its environment, must configure `KeyVault:Uri`.

### Database configuration provider

The database provider is optional and only allowed in non-Azure environments. It must:

- Be implemented as a `Microsoft.Extensions.Configuration` provider in the infrastructure layer.
- Use one of the supported database engines.
- Obtain its connection settings from JSON files or environment variables, with credentials supplied only through environment variables or approved secure storage.
- Encrypt any secret or sensitive value stored in the database, and keep the encryption key outside that database.
- Use a least-privilege account with read-only access for the application.
- Stop the startup if the provider is enabled and cannot load the configuration.

## Security

### API protection

- Protect all external communications with TLS; do not allow unencrypted HTTP traffic in production.
- Use an approved identity provider. Fully validate access tokens, including signature, issuer, audience and expiration.
- Apply explicit authorization through policies and the principle of least privilege. Authentication alone does not grant access to resources.
- Validate inputs on the server and set limits for request size, concurrency and call frequency.
- Configure CORS with an explicit list of allowed origins. Apply CSRF protection when authentication cookies are used.
- Return generic errors to clients; do not expose traces, internal details or configuration.

### Data and secret protection

- Encrypt data in transit and at rest, in accordance with the classification and requirements of the application.
- Apply data minimization and define retention and deletion periods, especially for personal data.
- Store secrets in Azure Key Vault for Azure deployments and access them through Managed Identity. Do not store secrets in code, repositories, container images or JSON files.
- Rotate secrets and credentials, limit their scope and grant access only to the identities that need them.
- Apply least privilege to database accounts. Separate runtime credentials from those used for migrations or administration.
- Protect backups with access controls and encryption. Do not log secrets or personal data.

### Secure development

- Validate and normalize inputs on the server; encode outputs according to the context to reduce injection risks.
- Use parameterized queries and EF Core APIs; do not build SQL by concatenating inputs.
- Avoid deserialization of arbitrary types and validate external data schemas before processing them.
- Handle errors without revealing internal information and also apply authorization controls at the resource level.
- Review threats and security requirements when introducing new endpoints, data flows or integrations.
- Include authentication, authorization, input validation and error handling tests in the automated tests.

### Supply chain security

- Keep dependencies and SDKs on supported LTS versions and apply security updates promptly.
- Centralize package versions through `Directory.Packages.props` and analyze direct and transitive dependencies in CI.
- Run static analysis, secret detection and vulnerability analysis of dependencies and container images in CI.
- Generate an SBOM for each publishable artifact and keep it together with the artifact and the analysis results.
- Block publication when there are critical or high vulnerabilities, unless there is a documented and approved exception with a resolution date.
- Do not use packages or images from untrusted sources; pin versions and review dependency changes before incorporating them.

## Testing

Unit and integration tests are mandatory. Unit tests must reach at least 80% line coverage, unless there is an approved, justified exception. Enforce this threshold in CI and fail the pipeline if the tests fail or coverage falls below the minimum.

Use xUnit. Unit tests must cover normal cases, boundaries and errors, especially domain rules and use cases. Keep them isolated, deterministic and fast. Use test doubles for external dependencies, not to simulate the behavior being verified.

Integration tests must verify contracts between components and adapters, EF Core mappings and migrations, serialization and HTTP endpoints. Use the chosen database engine for persistence tests and the chosen broker or service for messaging tests.

Organize tests by their objective and risk level:

- Unit tests for isolated domain rules and use cases.
- Integration tests for persistence, messaging, HTTP clients and the real configuration of adapters.
- Contract tests to verify the schema and compatibility between publishers and consumers.
- Architecture tests to check the allowed dependencies between projects and layers.
- Load or endurance tests only for capabilities whose performance or availability is an explicit requirement.

The coverage threshold must not be used as a substitute for a technical review of relevant cases. By default, require at least 80% line coverage and, in addition, measure branch coverage in critical rules. Allow exceptions only with an approved justification. Prioritize coverage of domain rules, authorization, validation, idempotency, cancellation and transient failure handling.

Integration tests must include, where applicable:

- EF Core migrations from a clean database and from the previous state.
- Idempotent operations and concurrency rules.
- Operation cancellation and `CancellationToken` propagation.
- Retries, circuit breakers, timeouts and permanent responses.
- Publishing and consumption of duplicate or out-of-order messages.
- Validation of schemas, unknown messages and dead-letter paths.
- Propagation of `traceparent`, `tracestate`, `traceId` and `spanId`.
- Sanitization of secrets and personal data in fixtures, logs and artifacts.

Whenever possible, run the tests in Docker. Use Docker Compose or an equivalent CI-compatible tool to isolate dependencies. Remove the containers at the end of each run and avoid developer-specific paths or shared data. Document any exception when a dependency does not have a valid container or emulator, or when CI does not support containers.

For integration tests, prefer Testcontainers when it is available and the CI infrastructure allows it. Maintain a Docker Compose composition only if it facilitates reproducible local execution or manual tests.

**Example of `compose.test.yml`** (credentials for local use only; do not reuse these values outside isolated tests):

```yaml
services:
  postgres:
    image: postgres:16
    environment:
      POSTGRES_DB: app_test
      POSTGRES_USER: app_test
      POSTGRES_PASSWORD: local_test_only
    ports:
      - "5432:5432"
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U app_test -d app_test"]
      interval: 5s
      timeout: 3s
      retries: 10

  rabbitmq:
    image: rabbitmq:4-management
    ports:
      - "5672:5672"
      - "15672:15672"
    healthcheck:
      test: ["CMD", "rabbitmq-diagnostics", "-q", "ping"]
      interval: 5s
      timeout: 5s
      retries: 10
```

CI must retain test results and coverage reports as build artifacts.

## Static analysis and build configuration

All solutions must include:

- `Directory.Build.props` for shared build properties.
- `Directory.Packages.props` to centralize package versions.
- `.editorconfig` for formatting and code conventions.
- Static analysis during the build.
- Nullable reference types enabled.
- Warnings treated as errors in CI (`TreatWarningsAsErrors`).
- Security and quality analysis compatible with the selected LTS SDK.

## Exceptions to the guide

The rules in this guide may be breached only through an explicit exception. An exception must not be approved through an informal decision or applied indefinitely.

Each exception must include:

- Exact scope: affected project, component, environment or operation.
- Rule being excluded and technical or operational reason.
- Risks introduced and compensating controls.
- Alternatives evaluated.
- Decision owner.
- Review date and expiry date.
- Withdrawal or remediation plan.

Exceptions must be reviewed through the approved design or architecture process before being incorporated into the code. They must be documented alongside the repository and maintain traceability from the change that introduces them to their approval and expiry.

An ordinary exception cannot disable controls related to secrets, encryption, authentication, authorization, input validation, dependency security or personal data protection. An exception to these controls can only be approved through the formal security process and with an immediate review date.
