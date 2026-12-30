# Package versioning

The product generates the NuGet package `Zetatech.Accelerate`. Its version follows the "NuGet package version" section of [branching.md](../.harness/branching.md).

The package is published to GitHub Packages. See [ci.md](ci.md).

Merges made with the workflow token, such as the automatic version update on `develop`, do not publish a new package.

The initial product version is `10.0.0`: its major number matches the .NET version that the product supports, .NET 10.

Public contracts are not broken within the same major version. See "Version number and compatibility" in [branching.md](../.harness/branching.md).
