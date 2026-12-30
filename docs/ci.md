# Continuous integration

| Workflow | Runs on | Does |
|---|---|---|
| [Build on Pull Request](../.github/workflows/build.yml) | Pull requests opened or updated | Verification |
| [Publish pre-release packages](../.github/workflows/develop.yml) | Merges into `develop` | Verification, pre-release package and publication |
| [Publish release packages](../.github/workflows/main.yml) | Merges of `release` and `hotfix` pull requests into `main` | Verification, release package and publication |

## Verification

The [build action](../.github/actions/build/action.yml), shared by the three workflows, works on a clean workspace and:

1. Runs Semgrep for static analysis and secret detection.
2. Restores the dependencies.
3. Builds the solution.
4. Runs the unit tests.
5. Requires at least 80% line coverage.
6. Fails if a package is outdated or deprecated. Packages that follow the .NET versioning must be at the latest version of the .NET LTS release in use.
7. Fails if a direct or transitive package has a known vulnerability.
8. Generates the CycloneDX SBOM of the library.

The package, the SBOM, the Semgrep report and the test results are kept in the artifact of the run, for the retention period configured in GitHub.

## Semgrep

Approved registry rule sets: `p/csharp`, `p/secrets`, `p/security-audit` and `p/github-actions`. They are not versioned, so their results can change without changes in the repository. Local rules in `.semgrep/rules` are tested and applied when they exist.

`MEDIUM` or higher findings block; `LOW` findings are recorded. Only the current files are scanned, not the Git history.

A new version of any dependency makes the verification fail until it is updated.

## Configuration

- Repository secret `STRONG_NAME_KEY`: the private strong name key file encoded in Base64. Pull requests from forks and from Dependabot do not receive it, so their verification fails.
