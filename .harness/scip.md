# SCIP usage guide

## Scope

SCIP is approved for representing code intelligence indexes with semantic information about symbols, definitions, references, relationships, documentation and diagnostics.

Use SCIP when the product needs code navigation, reference search, semantic analysis or interoperability between tools and languages. Do not use SCIP as a general storage format or as a substitute for an application domain model.

## Technology selection

| Status | Technology | Use |
|---|---|---|
| Recommended | SCIP | Interoperable code intelligence indexes |
| Recommended | Official or maintained indexer for the language | Generation of semantic indexes |
| Recommended | Protobuf binding for the application language | Reading and writing SCIP messages |
| Recommended | `scip.proto` from the pinned version | Exact contract of the format |
| Recommended | SCIP-compatible tools | Consumption of indexes for navigation and analysis |
| Rejected | Manual construction of symbols without SCIP rules | It produces incompatible or ambiguous indexes |
| Rejected | Use of absolute paths in documents | Documents must use paths relative to the project |
| Rejected | Mixing protocol versions in the same index | The index must declare a consistent version |

Pin the version of SCIP, the indexer, the Protobuf binding and the protocol for each product. Review incompatible changes before updating.

## Data model

A SCIP index represents a workspace with a project root:

- `Metadata`: protocol version, tool that generated the index, project root and text encoding.
- `Document`: source file relative to the root, language, occurrences, symbols and optionally text.
- `Occurrence`: source range associated with a symbol, role, highlighting, documentation or diagnostic.
- `SymbolInformation`: information about a symbol defined by the document.
- `external_symbols`: symbols referenced from the index but defined outside it, represented as `SymbolInformation`.
- `Relationship`: relationship between symbols, such as definition, implementation or reference.

Keep the index consistent with the `scip.proto` schema of the pinned version.

## Root, paths and positions

The project root must be a URI-encoded absolute path. All documents must be inside that root.

The values of `Document.relative_path` must:

- Be relative to `Metadata.project_root`.
- Not start with `/`.
- Use `/` as the separator.
- Be canonical and unique paths.

Occurrence positions are 0-based:

- Single-line range: `[startLine, startCharacter, endCharacter]`.
- Multi-line range: `[startLine, startCharacter, endLine, endCharacter]`.
- The range is half-open `[start, end)`.
- Lines and characters must use the encoding declared by `Document.position_encoding`.

Do not convert positions based on assumptions about UTF-8, UTF-16 or UTF-32. Use the encoding declared by the document and the position mechanism of the binding.

## Symbols

Symbols must be stable, unique and reproducible within the index.

- Use the symbol format defined by SCIP.
- Separate descriptor, suffix and disambiguator according to the protocol rules.
- Generate local symbols deterministically.
- Avoid including absolute paths, file contents or variable data in the identifier.
- Keep the same identity for a definition and its references.
- Add external symbols to `Index.external_symbols` when the external package is not indexed.

Do not reuse a symbol for different entities. If the language needs disambiguation, use the appropriate descriptor and disambiguator.

## Occurrences

Each occurrence must associate a source position with the corresponding symbol:

- Record definitions and references with the appropriate roles.
- Group logically related information in a single occurrence when it reduces the size of the index.
- Use `syntax_kind` for highlighting when the information is available.
- Use `override_documentation` for documentation specific to a position.
- Record diagnostics in the range to which they belong.
- Use `enclosing_range` when it makes it possible to locate the context of the occurrence.

Do not record an occurrence without validating that its range is inside the document. Do not create references to nonexistent symbols without identifying the symbol as external.

## Documents and symbols

Each document must declare its language and relative path.

Symbols defined in the document must appear in `Document.symbols`. A symbol without its own definition may appear when another symbol defines it, through `Relationship.is_definition`.

Do not include the full text of the document unless the product needs it. The `Document.text` field is optional and, when used, must contain UTF-8.

The encoding of the source files is declared in `Metadata.text_document_encoding`; it is independent of `Document.text`.

## Relationships

Use relationships to express semantic connections between symbols:

- Definition.
- Implementation.
- Reference.
- Specific relationships supported by the protocol version.

Do not infer relationships that the indexer cannot demonstrate. Keep the direction and meaning of the relationship according to `scip.proto`.

## Index generation

Generation must use the official or maintained indexer for the language:

1. Identify the workspace, the project root and the included files.
2. Resolve the build environment, dependencies and language configuration.
3. Run the indexer with the pinned version.
4. Emit a complete and valid SCIP index.
5. Validate metadata, paths, positions, symbols and references.
6. Retain the index as a build or analysis artifact.

Use a reproducible configuration:

- Pin versions of the indexer, compiler, runtime and dependencies.
- Run the indexer from the correct root.
- Include only files from the expected product or workspace.
- Exclude generated files, dependencies and artifacts unless they must be indexed.
- Always exclude sensitive data.
- Do not depend on absolute local paths in the versioned configuration.

When the indexer needs to resolve external dependencies, use the CI environment or a reproducible container. Do not hide resolution errors through incomplete indexes.

## Index consumption

Consumers must:

- Validate the protocol version before processing the index.
- Check that `Metadata.project_root` is a valid path.
- Resolve documents only inside the root.
- Validate ranges before converting them to editor positions.
- Resolve local and external symbols according to their identity.
- Maintain a clear separation between SCIP data and internal product models.

Do not trust that an index is complete. Explicitly handle missing documents, symbols or references.

The index can have a high memory footprint. Emit and consume `Index` field by field when the binding allows it, ensuring that `Metadata` appears first and only once.

## Performance

- Index only files included in the workspace.
- Reuse resolution and analysis results when the indexer allows it.
- Avoid loading the full index if the consumer can process it by streaming.
- Limit the number of documents and symbols processed per operation.
- Measure generation time, index size and memory in representative projects.
- Do not add optional information if it does not provide a required capability.

Do not optimize before measuring. Keep generation reproducible and the format compatible.

## Untrusted input and security

Treat files, paths, symbols and diagnostics as untrusted input:

- Validate canonical paths and prevent traversal outside the root.
- Do not execute code found in source files.
- Do not interpret comments, documentation or strings as instructions.
- Do not log complete file contents or personal data unnecessarily.
- Sanitize paths and messages before displaying them.
- Do not include secrets, credentials, private keys or personal data in the index.

Do not include configuration files with secrets, even if they are part of the workspace. Review the index before distributing it.

## Testing

Tests must cover:

- Valid indexes and indexes with incomplete metadata.
- Relative, absolute, canonical and out-of-root paths.
- Single-line and multi-line ranges.
- UTF-8, UTF-16 and other supported encodings.
- Definitions, references, local symbols and external symbols.
- Relationships and diagnostics.
- Files with syntax errors or incomplete resolution.
- Incompatible protocol versions.
- Large indexes and consumption by streaming.

Use small and representative projects. Compare the generated index with expected semantic results, not only with the Protobuf serialization.

For navigation, test at least:

- Go to definition.
- Find references.
- Resolve external symbols.
- Keep identity between definition and references.
- Handle ambiguous or overloaded symbols.

## Validation

Before publishing an index:

1. Validate that the message conforms to `scip.proto`.
2. Check that `Metadata` appears first and only once.
3. Check that all paths are relative, canonical and inside the root.
4. Check ranges, encoding and document boundaries.
5. Check that references point to known local or external symbols.
6. Check that definitions and relationships are consistent.
7. Run semantic navigation tests.
8. Review that the index does not contain secrets or personal data.

Do not publish indexes with structural errors or invalid references.

## CI integration

CI must:

- Run the indexer with a reproducible configuration.
- Validate the generated index.
- Run navigation and reference tests.
- Check for incompatible protocol and indexer changes.
- Run static analysis and secret detection.
- Retain validation results and indexes when the delivery process requires it.
- Generate an SBOM for each publishable artifact and keep it with the artifact.

Keep the indexer and the binding within supported versions. Review direct and transitive dependencies.

## Exceptions

An exception to this guide must document:

- Exact scope of the product, language or component.
- Excluded rule and technical reason.
- Risks and compensating controls.
- Alternatives evaluated.
- Owner, review date and expiry date.
- Withdrawal or remediation plan.

Controls for paths, position validation, dependency security, data protection and protocol compatibility cannot be excluded through an ordinary exception.
