# Branch management guide

## Branch model

### Persistent branches

#### `main`

Contains the stable changes ready for production.

- Only accepts changes through a **merge commit**.
- Can only receive changes from `release` and `hotfix`.
- Each integration of a `release` or `hotfix` branch is marked with a version tag.

#### `develop`

Contains the stable changes intended for the next development.

- Only accepts changes through a **merge commit**.
- Can only receive changes from `chore`, `feature`, `bug` and `hotfix`.

### Temporary branches

- **`chore`**: created from `develop` and contains non-functional changes.
- **`feature`**: created from `develop` and develops new functionality.
- **`bug`**: created from `develop` and fixes errors in existing functionality.
- **`hotfix`**: created from `main` and fixes critical production errors.
- **`release`**: created from `develop` and prepares a product version. It does not receive fixes.

Temporary branches must be deleted after their changes are integrated.

`hotfix` branches are temporary and must be deleted only after being integrated by merge commit into both `main` and `develop`.

`release` branches are integrated into `main` through a pull request and deleted once integrated. New branches cannot be created from a `release` branch. Their name must follow SemVer with the `v` prefix, for example `release/v1.0.0`.

## Branch flow

```mermaid
flowchart LR
    main["main<br/>Stable production"]
    develop["develop<br/>Stable development"]
    chore["chore<br/>Temporary"]
    feature["feature<br/>Temporary"]
    bug["bug<br/>Temporary"]
    hotfix["hotfix<br/>Temporary"]
    release["release/vX.Y.Z<br/>Temporary"]
    tag["Tag vX.Y.Z"]

    release -->|PR with merge commit| main
    hotfix -->|merge commit into main| main
    hotfix -->|merge commit into develop| develop
    chore -->|merge commit| develop
    feature -->|merge commit| develop
    bug -->|merge commit| develop
    develop -->|creates from develop| release
    main -->|tags after integrating release or hotfix| tag
    main -->|creates and fixes production| hotfix
    develop -->|creates from develop| chore
    develop -->|creates from develop| feature
    develop -->|creates from develop| bug

    subgraph persistent["Persistent branches"]
        main
        develop
    end

    subgraph temporary["Temporary branches"]
        chore
        feature
        bug
        hotfix
        release
    end
```

## Naming conventions

Use short, descriptive names. Branch names, including the description after the prefix, must be in English and follow the `kebab-case` format:

```text
chore/<description>
feature/<description>
bug/<description>
hotfix/<description>
release/<version>
```

Examples:

- `chore/update-eslint`
- `feature/export-reports`
- `bug/fix-order-total`
- `hotfix/fix-login-failure`
- `release/v1.0.0`

`release` branch names must follow the format `release/v<MAJOR>.<MINOR>.<PATCH>`.

## Creating temporary branches

Before creating a branch, check whether a remote exists:

```bash
git remote -v
```

If at least one remote exists, update the base branch first:

```bash
git switch develop
git pull --ff-only
git switch -c feature/export-reports
```

For a `chore`, `feature`, `bug` or `release` branch, use `develop` as the base.

For `hotfix`, use `main`:

```bash
git switch main
git pull --ff-only  # only if a remote exists
git switch -c hotfix/fix-login-failure
```

## Integrating changes

Temporary branches must be integrated into their target branch through a **merge commit**. Do not use rebase or squash for these integrations.

### Without a configured remote

Select the target branch and merge with the option that guarantees the creation of the merge commit:

```bash
git switch develop
git merge --no-ff feature/export-reports
```

Examples by type:

```bash
# chore, feature or bug
git merge --no-ff chore/update-eslint
git merge --no-ff feature/export-reports
git merge --no-ff bug/fix-order-total

# Hotfix: integrate into main first
git switch main
git merge --no-ff hotfix/fix-login-failure

# Hotfix: then integrate into develop
git switch develop
git merge --no-ff hotfix/fix-login-failure
```

The changes of a `hotfix` must be completed in both branches without exception. Do not delete the temporary branch until both merges have been confirmed and the version tag has been created (see "Tagging a hotfix").

`release` branches are integrated into `main` in the same way:

```bash
git switch main
git merge --no-ff release/v1.0.0
```

## Commit format

All commits must be written in English and follow the Conventional Commits specification:

```text
<type>[optional scope]: <description>

[optional body]

[optional footer]
```

Common types:

- `feat`: new functionality.
- `fix`: error correction.
- `chore`: non-functional changes.
- `docs`: documentation.
- `refactor`: internal change without modifying behavior.
- `test`: tests.

Examples:

```text
feat(reports): add CSV export
fix(orders): correct total calculation
chore(ci): update workflow dependencies
```

Merge commits generated by Git must keep a subject in English that clearly describes the integration and, preferably, follows the same specification. For example:

```text
merge: integrate feature/export-reports into develop
```

### With a configured remote

Confirm the existence and configuration of the remote before publishing branches:

```bash
git remote -v
git branch --show-current
```

Changes must be combined through a **pull request**:

1. Create the temporary branch from its corresponding base.
2. Push the branch to the remote.
3. Open a pull request to the permitted target branch.
4. Set the merge strategy to **merge commit**.
5. Review and approve the changes.
6. Complete the pull request.
7. Delete the temporary branch.

For a `hotfix`, open two pull requests or configure the equivalent flow:

1. Create a pull request from `hotfix/fix-login-failure` to `main` and complete it.
2. Create a pull request from `hotfix/fix-login-failure` to `develop` and complete it.
3. Confirm that both targets contain the changes.
4. Create the version tag on `main` (see "Tagging a hotfix").
5. Delete `hotfix/fix-login-failure`.

The permitted combinations are:

| Source | Target |
|---|---|
| `chore` | `develop` |
| `feature` | `develop` |
| `bug` | `develop` |
| `hotfix` | `main` |
| `hotfix` | `develop` |
| `release` | `main` |

If the Git service allows the default strategy to be configured, rebase and squash must be disabled for the integrations described above.

Persistent branches must be protected on the remote:

- `main`: reject direct pushes and allow only merge commits from `release` and `hotfix`.
- `develop`: reject direct pushes and allow only merge commits from `chore`, `feature`, `bug` and `hotfix`.
- The rules must also prevent the creation of temporary branches from `release/*`.

## Product version

The product version is recalculated **only** when changes are merged into `main`, through a `release` or `hotfix` branch.

While work is being done on `develop`, the product version does not change. This also applies to `chore`, `feature` and `bug` branches, to their merges into `develop` and to the merge of a `hotfix` into `develop`. Do not update the version in artifacts, configuration or documentation as part of that work.

The version in the name of a `release` branch is the target version. It takes effect when the branch is merged into `main`.

### Updating the version on `develop`

The version on `develop` is increased only by the [update-product-version](../.github/workflows/update-product-version.yml) workflow, never by hand (except for the major change described in "Version number and compatibility"). It runs after a pull request from a `release` or `hotfix` branch is merged into `main`, and calculates the version as follows:

| Merged into `main` | Version on `develop` |
|---|---|
| `release/vX.Y.Z` | `X.(Y+1).0` |
| `hotfix` | The version of the hotfix |

The version is never lowered: a file with the same or a higher version is not changed. The workflow updates `Directory.Build.props`, `package.json` and `pyproject.toml` files. It does this as follows:

1. Creates a `chore` branch from `develop`.
2. Updates the files that hold the product version.
3. Opens a pull request against `develop`.
4. Completes the pull request with a merge commit and deletes the branch.

Once the pull request is completed, work on `develop` continues with the new version.

## Version number and compatibility

In products that support a .NET LTS version, the major number of the product version is the major number of that .NET version. For example, a product that supports .NET 10 starts at `10.0.0`.

- Public contracts must not be broken within the same major version. This includes removing or renaming public members, changing their signatures or behavior, and adding members that existing implementers are forced to implement.
- What has to be replaced is marked with `[Obsolete]`, stating its alternative, and keeps working.
- Obsolete members can be removed, and breaking changes introduced, only when the product moves to the next .NET LTS version and its new major version.
- That move is the only case in which the major number is changed by hand, on `develop`, as part of the migration.

## NuGet package version

Products that generate NuGet packages must generate them after each merge into `develop` or `main`, with the following version:

| Merge into | Package version | Example |
|---|---|---|
| `develop` | Pre-release `<major>.<minor>.<revision>-<yymmddhhmmss>` | `1.0.0-261230143005` |
| `main` | Release `<major>.<minor>.<revision>` | `1.0.0` |

- **Pre-release:** the number is the product version held in the files on `develop`; the suffix is the date of the merge commit in UTC.
- **Release from `release/vX.Y.Z`:** the version is `X.Y.Z`, taken from the branch name.
- **Release from `hotfix`:** the version tag of the merge commit or, if it does not exist yet, the latest version tag with the revision (`PATCH`) incremented.

The package version is passed to the build. Calculating it does not modify any file, so it does not change the product version described in "Product version".

## Creating a release

Create the `release` branch from `develop`, using a valid SemVer version:

```bash
git switch develop
git pull --ff-only  # only if a remote exists
git switch -c release/v<MAJOR>.<MINOR>.<PATCH>
```

The `release` branch does not receive fixes: it is created from `develop` and integrated into `main`. It cannot be used as a base for creating other branches.

If a remote exists, publish the branch:

```bash
git push -u origin release/v<MAJOR>.<MINOR>.<PATCH>
```

## Completing a release

1. Open a pull request from `release/v<MAJOR>.<MINOR>.<PATCH>` to `main`, using the **merge commit** strategy.
2. Review, approve and complete the pull request. Without a configured remote, merge with `git merge --no-ff`.
3. Create a tag with the release version on the resulting merge commit in `main`:

   ```bash
   git switch main
   git pull --ff-only  # only if a remote exists
   git tag -a v<MAJOR>.<MINOR>.<PATCH> -m "release: v<MAJOR>.<MINOR>.<PATCH>"
   git push origin v<MAJOR>.<MINOR>.<PATCH>  # only if a remote exists
   ```

4. Delete the `release` branch, locally and on the remote:

   ```bash
   git branch -d release/v<MAJOR>.<MINOR>.<PATCH>
   git push origin --delete release/v<MAJOR>.<MINOR>.<PATCH>  # only if a remote exists
   ```

## Tagging a hotfix

Every `hotfix` integrated into `main` generates a version tag. The version is the latest version tag with the `PATCH` number incremented, for example `v1.0.0` becomes `v1.0.1`.

Create the tag on the merge commit that integrated the `hotfix` into `main`:

```bash
git switch main
git pull --ff-only  # only if a remote exists
git tag -a v<MAJOR>.<MINOR>.<PATCH> -m "hotfix: v<MAJOR>.<MINOR>.<PATCH>"
git push origin v<MAJOR>.<MINOR>.<PATCH>  # only if a remote exists
```

## Git identity

The identity must be configured exclusively at repository level. The global identity must not be used or set.

Before performing any operation that requires commits, check the local configuration:

```bash
git config --local user.name
git config --local user.email
```

If either value is not set, ask the user for their name and email address before configuring the repository:

```bash
git config --local user.name "<name>"
git config --local user.email "<email>"
```

Commits and other operations that depend on the identity cannot proceed until both values are set.
