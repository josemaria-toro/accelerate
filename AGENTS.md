# Instructions for AI agents

## Project

`core` is the foundation of all the engineering platform libraries. It holds all the contracts and interfaces on which the rest of the libraries and projects are built.

- Define here every contract and interface shared by the platform libraries and projects.
- Do not add dependencies on other platform libraries: they depend on `core`, never the other way around.
- Treat every public contract as a dependency of other libraries and projects: assess the impact of a change on them. Do not break them within the same major version: mark what has to be replaced as `[Obsolete]`.
- The solution is `Zetatech.Accelerate.sln` (manufacturer `Zetatech`, product `Accelerate`). It contains a single library, `Zetatech.Accelerate`, without projects per layer (see [docs/exceptions.md](docs/exceptions.md)).
- The product generates the NuGet package `Zetatech.Accelerate`. Its versions are defined in [docs/versioning.md](docs/versioning.md).

## Mandatory rules

Read and follow the AI agent guide before doing any work:

@.harness/agents.md

In summary: never attribute Git changes to an agent, and never read files containing secrets, certificates or credentials.

## Guides

Read the applicable guide before working on the matching task. The guides are in `.harness/`.

| Guide | Read it when |
|---|---|
| [agents.md](.harness/agents.md) | Always |
| [versions.md](.harness/versions.md) | Installing or updating tools |
| [branching.md](.harness/branching.md) | Creating branches, commits, pull requests, tags or releases |
| [openspec.md](.harness/openspec.md) | Writing or changing functional specifications |
| [csharp.md](.harness/csharp.md) | Working with C# or .NET |
| [python.md](.harness/python.md) | Working with Python |
| [react.md](.harness/react.md) | Working with React or the frontend |
| [codegraph.md](.harness/codegraph.md) | Exploring code or estimating the impact of a change |
| [semgrep.md](.harness/semgrep.md) | Running security analysis or writing Semgrep rules |
| [ast-grep.md](.harness/ast-grep.md) | Searching or rewriting structural patterns |
| [tree-sitter.md](.harness/tree-sitter.md) | Analyzing syntax from custom code |
| [scip.md](.harness/scip.md) | Generating or consuming semantic indexes |
