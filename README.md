# core

`core` is the foundation of all the engineering platform libraries. It holds all the contracts and interfaces on which the rest of the libraries and projects are built.

## Solution

`Zetatech.Accelerate.sln` contains a single library, `Zetatech.Accelerate`. See [docs/architecture.md](docs/architecture.md).

## NuGet package

Merges into `develop` publish a pre-release package and merges into `main` a release package to GitHub Packages. See [docs/versioning.md](docs/versioning.md) and [docs/ci.md](docs/ci.md).

## Build and test

Requires the .NET 10 SDK (see `global.json`):

```bash
dotnet build Zetatech.Accelerate.sln
dotnet test Zetatech.Accelerate.sln
```

Local builds use public signing and need `Zetatech.Accelerate.snk`, containing only the public key, at the repository root. CI builds must pass the private key through the `StrongNameKeyFile` property.
