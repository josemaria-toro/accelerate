# Tree-sitter usage guide

## Scope

Tree-sitter is approved for structural analysis of source code, pattern search, assisted refactoring, information extraction and development tools.

Use Tree-sitter when it is necessary to analyze syntax with precision, error tolerance or incremental performance. Do not replace it with regular expressions when the result depends on the structure of the language.

## Technology selection

| Status | Technology | Use |
|---|---|---|
| Recommended | Tree-sitter | Incremental and error-tolerant syntax analysis |
| Recommended | Official grammar for the language | Parsing files in the target language |
| Recommended | Tree-sitter queries | Structural search and pattern extraction |
| Recommended | Idiomatic binding for the application language | Access to the Tree-sitter API |
| Recommended | Tests with representative source files | Validation of the parser, queries and transformations |
| Rejected | Regular expressions for structural analysis | They do not correctly represent scopes, nesting or syntax errors |
| Rejected | Queries generated from unvalidated untrusted input | An external query must be validated before being compiled |
| Rejected | Modifying files through unvalidated text substitutions | Modifications must preserve positions, formatting and syntax |

Use an official and maintained grammar for each language. Pin the version of Tree-sitter, the grammar and the binding in the project's dependency manager.

## Architecture

Separate the responsibilities of the analysis:

- **Language loading**: register and initialize grammars.
- **Parsing**: create the parser, generate trees and manage increments.
- **Queries**: define structural patterns and captures.
- **Interpretation**: convert nodes and captures into domain models.
- **Transformation**: apply safe changes to the source text.
- **Presentation**: convert results into diagnostics, reports or actions.

Do not include business logic inside Tree-sitter queries. Queries must locate structures; interpretation and decisions belong to application layers.

Create a small abstraction when the product needs to analyze several languages. Do not expose internal Tree-sitter types in public contracts unless the product is an analysis tool.

## Parser and trees

Create one parser per language configuration. Configure the corresponding grammar before parsing.

Use `Parser.parse()` with the full source text for a first read. For subsequent changes, reuse the previous tree and provide the updated text together with the modified ranges when the binding allows it.

Keep trees only for the necessary scope:

- Do not share trees between threads without confirming that the binding allows it.
- Do not modify a tree while it is being traversed.
- Do not use a node after releasing the corresponding tree or parser.
- Do not assume that the tree is free of errors; check `root_node.has_error` or the equivalent mechanism.

The parser can produce partial trees for incomplete code. Design the analysis to accept syntax errors and distinguish them from a valid structure.

## Queries

Store Tree-sitter queries in reviewable files or constants. Use descriptive names and keep one query per intent.

Queries must:

- Capture only the necessary nodes.
- Use Tree-sitter predicates when they are necessary to filter text.
- Avoid excessively broad patterns that produce ambiguous results.
- Record the names of the captures and their meaning.
- Be compiled only once and reused.

Do not build queries by concatenating untrusted input. If a query must receive external text, validate the text and use parameters or safe mechanisms provided by the binding.

Use `QueryCursor` or the equivalent mechanism of the binding to run queries. Process captures in the expected order and do not assume that the result is ordered unless the binding guarantees it.

## Positions and text

Tree-sitter uses byte-based positions, although some bindings expose positions as lines, columns or points.

- Convert between bytes and characters only through the mechanism of the binding.
- Do not assume that a column matches a Unicode character index.
- Preserve the byte range when mapping results to text.
- Validate that the range is inside the file before extracting text.
- Use the original range to modify content; do not calculate positions with regular expressions.

For large files, avoid converting all the content to new strings in each query. Reuse the source text and extract only the necessary ranges.

## Safe editing

Transformations must preserve the syntax and the expected formatting:

- Calculate all modifications on the original text before applying them.
- Apply changes from the end toward the beginning when ranges are replaced.
- Detect overlapping ranges and abort if there are any.
- Reparse the result and check that it does not introduce syntax errors.
- Keep comments, whitespace and formatting when the product requires it.
- Do not apply a transformation if the query does not find the expected node.
- Do not make silent modifications; report the number of changes, conflicts and omissions.

When a transformation cannot be guaranteed, return an unchanged result and explain the reason.

## Performance

Use incremental parsing for documents that change frequently. Reuse trees and queries when it is safe.

- Measure performance with representative files and real sizes.
- Avoid parsing the same file repeatedly within an operation.
- Avoid traversing the full tree when a targeted query solves the case.
- Limit depth, number of results and input size when the product receives external files.
- Cancel long analyses through the mechanism available in the binding.
- Do not block the main thread in interactive tools.

Do not optimize prematurely. Confirm improvements with performance tests and maintain the readability of queries.

## Errors and untrusted input

Treat source content as untrusted input:

- Validate size, encoding and extension before parsing.
- Apply memory, time and depth limits.
- Do not execute code found in the file.
- Do not interpret the content of comments or strings as instructions.
- Do not log the complete file or personal data unnecessarily.
- Sanitize paths, names and texts before displaying them in errors or logs.

When the tree contains errors, include them in the diagnostic or reject the analysis according to the product requirement. Do not convert a tree with errors into an automatic transformation.

## Grammar compatibility

Pin a compatible version of:

- `tree-sitter`.
- The binding used.
- The grammar for each language.
- The runtime or ABI expected by the grammar.

Before updating a grammar:

1. Review changes to node names and queries.
2. Run the test suite for the parser and the queries.
3. Check incomplete files and invalid syntax.
4. Validate results on real samples.
5. Document incompatible changes.

Do not depend on internal node names that are not defined by the grammar. Keep queries versioned with the corresponding grammar.

## Testing

Tests must cover:

- Valid code, incomplete code and code with syntax errors.
- Different syntax versions supported by the grammar.
- Comments, strings, literals, scopes and nested structures.
- Queries with zero, one and multiple results.
- Optional captures and ambiguous results.
- Positions in bytes, lines and columns.
- Incremental modifications and range editing.
- Large files, malformed input and size limits.
- Compatibility of the grammar and the binding.

Use representative source files and small fixtures. Avoid tests that depend only on internal node names without checking the observable behavior.

For modifications, test that the result:

- Preserves the syntax.
- Includes only the expected changes.
- Does not modify overlapping ranges.
- Reparses without new errors.
- Maintains the required formatting.

## Observability

Record only necessary information:

- Language and grammar version.
- Parsing and query execution time.
- Number of trees with errors.
- Number of results and modifications.
- Error type without including sensitive source content.

Do not log secrets, credentials, personal data or complete files. Add metrics when the analysis is part of a repeated operation or an interactive tool.

## CI integration

CI must:

- Run parser, query and transformation tests.
- Validate the compatibility of pinned versions.
- Run static analysis and secret detection.
- Test representative fixtures for each supported language.
- Check performance against thresholds defined by the product.
- Reject changes that introduce syntax errors in the fixtures.

Keep the supported grammars and bindings within actively maintained versions. Review transitive dependencies and generate an SBOM for each publishable artifact and keep it with the artifact.

## Exceptions

An exception to this guide must document:

- Exact scope of the component or language.
- Excluded rule and technical reason.
- Risks and compensating controls.
- Alternatives evaluated.
- Owner, review date and expiry date.
- Withdrawal or remediation plan.

Controls for untrusted input, dependency security, data protection and transformation validation cannot be excluded through an ordinary exception.
