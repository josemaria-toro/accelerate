# Tasks

## 1. Message

- [x] 1.1 Add `Message<TContent>` in `Zetatech.Accelerate/Messaging/` with the members and XML documentation of design.md, and verify with xUnit tests its values and empty trace defaults
- [x] 1.2 Add `message.v1.schema.json` as an embedded resource and verify with a contract test that it declares the message properties plus `type` and `schemaVersion`

## 2. Interfaces

- [x] 2.1 Add `IMessagePublisher` with XML documentation that covers the publication requirements, and verify the solution builds with no warnings
- [x] 2.2 Add `IMessageSubscriber` with XML documentation that covers the processing, acknowledgement and delivery requirements, and verify the solution builds with no warnings
- [x] 2.3 Document the messaging contract in `docs/architecture.md` and verify it matches the code

## 3. Verification

- [x] 3.1 Run `dotnet build` and `dotnet test` with `CI` behavior for warnings and verify there are no warnings or failures, including the architecture test
- [x] 3.2 Measure line coverage and verify it is at least 80%
