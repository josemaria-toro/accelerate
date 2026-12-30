"""Fail on outdated, deprecated or vulnerable NuGet packages.

Packages that follow the .NET versioning must be at the latest version of the
.NET LTS release in use. Any other package must be at its latest stable version.

Usage: python3 check_dependencies.py <solution>
"""

import json
import subprocess
import sys

DOTNET_LTS_MAJOR = 10
DOTNET_PREFIXES = ("Microsoft.AspNetCore.", "Microsoft.EntityFrameworkCore", "Microsoft.Extensions.", "System.")


def list_packages(solution: str, *options: str) -> list[tuple[str, dict]]:
    output = subprocess.run(
        ["dotnet", "list", solution, "package", *options, "--format", "json"],
        check=True, capture_output=True, text=True,
    ).stdout
    report = json.loads(output)
    errors = [p["text"] for p in report.get("problems", []) if p.get("level") == "error"]
    if errors:
        sys.exit("\n".join(errors))
    return [
        (kind, package)
        for project in report["projects"]
        for framework in project.get("frameworks", [])
        for kind in ("topLevelPackages", "transitivePackages")
        for package in framework.get(kind, [])
    ]


def major(version: str) -> int:
    return int(version.split(".")[0])


def outdated(solution: str) -> set[str]:
    minor = {p["id"]: p["latestVersion"] for _, p in list_packages(solution, "--outdated", "--highest-minor")}
    latest = {p["id"]: p for _, p in list_packages(solution, "--outdated")}
    findings = set()
    for name, package in latest.items():
        current, newest = package["resolvedVersion"], package["latestVersion"]
        if name.startswith(DOTNET_PREFIXES) and major(newest) > DOTNET_LTS_MAJOR:
            # The newest version belongs to a later .NET release: stay on the LTS one.
            if major(current) >= DOTNET_LTS_MAJOR and minor.get(name, current) == current:
                continue
            newest = f"the latest {DOTNET_LTS_MAJOR}.x"
        findings.add(f"Outdated: {name} {current}, expected {newest}")
    return findings


def deprecated(solution: str) -> set[str]:
    return {
        f"Deprecated: {p['id']} {p['resolvedVersion']} ({', '.join(p.get('deprecationReasons', []))})"
        for _, p in list_packages(solution, "--deprecated")
    }


def vulnerable(solution: str) -> set[str]:
    return {
        f"Vulnerable ({v['severity']}): {p['id']} {p['resolvedVersion']} {v['advisoryurl']}"
        for _, p in list_packages(solution, "--vulnerable", "--include-transitive")
        for v in p.get("vulnerabilities", [])
    }


def main() -> None:
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    solution = sys.argv[1]
    findings = sorted(outdated(solution) | deprecated(solution) | vulnerable(solution))
    for finding in findings:
        print(f"::error::{finding}")
    if findings:
        sys.exit(1)
    print("All the packages are up to date and have no known vulnerabilities.")


if __name__ == "__main__":
    main()
