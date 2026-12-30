#!/usr/bin/env bash
# Prints the NuGet package version of a merge. See docs/versioning.md.
#
# Usage:
#   package_version.sh develop <commit>
#   package_version.sh main <commit> <source-branch>
set -euo pipefail

target="${1:?target branch is required}"
commit="${2:?commit is required}"
semver='^v(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)$'

case "$target" in
  develop)
    # Pre-release: product version of the files plus the UTC date of the merge commit.
    base="$(dotnet msbuild Zetatech.Accelerate/Zetatech.Accelerate.csproj -getProperty:Version)"
    stamp="$(TZ=UTC git log -1 --format=%cd --date=format-local:%y%m%d%H%M%S "$commit")"
    version="$base-$stamp"
    ;;
  main)
    source_branch="${3:?source branch is required}"
    case "$source_branch" in
      release/*)
        released="${source_branch#release/}"
        [[ "$released" =~ $semver ]] || { echo "Invalid release branch name: $source_branch" >&2; exit 1; }
        version="${released#v}"
        ;;
      hotfix/*)
        # The tag of the hotfix may not have been created yet.
        tag="$(git tag --points-at "$commit" | grep -E "$semver" | sort -V | tail -n 1 || true)"
        if [[ -n "$tag" ]]; then
          version="${tag#v}"
        else
          latest="$(git tag --list | grep -E "$semver" | sort -V | tail -n 1 || true)"
          [[ -n "$latest" ]] || { echo "There is no version tag to calculate the hotfix version from." >&2; exit 1; }
          IFS=. read -r major minor patch <<<"${latest#v}"
          version="$major.$minor.$((10#$patch + 1))"
        fi
        ;;
      *)
        echo "Only release and hotfix branches can be merged into main: $source_branch" >&2
        exit 1
        ;;
    esac
    ;;
  *)
    echo "Unknown target branch: $target" >&2
    exit 1
    ;;
esac

echo "$version"
