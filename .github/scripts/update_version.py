"""Raise the product version in the tracked version files, never lowering it.

Usage: python3 update_version.py <MAJOR.MINOR.PATCH>
"""

import json
import re
import subprocess
import sys
from pathlib import Path

SEMVER = re.compile(r"(\d+)\.(\d+)\.(\d+)(?:[-+][0-9A-Za-z.+-]+)?")


def is_older(current: str, target: str) -> bool:
    match = SEMVER.fullmatch(current)
    if not match:
        return False
    return tuple(map(int, match.groups())) < tuple(map(int, target.split(".")))


def update_props(text: str, target: str) -> str:
    def replace(match: re.Match) -> str:
        if not is_older(match["version"], target):
            return match[0]
        return f"<{match['tag']}>{target}</{match['tag']}>"

    pattern = r"<(?P<tag>Version|VersionPrefix)>(?P<version>[^<]*)</(?P=tag)>"
    return re.sub(pattern, replace, text)


def update_package_json(text: str, target: str) -> str:
    data = json.loads(text)
    current = data.get("version")
    if not isinstance(current, str) or not is_older(current, target):
        return text
    expected = {**data, "version": target}
    # Nested objects may have their own "version": keep the replacement that changes the top one.
    for match in re.finditer(r'("version"\s*:\s*)"[^"]*"', text):
        candidate = f'{text[:match.start()]}{match[1]}"{target}"{text[match.end():]}'
        if json.loads(candidate) == expected:
            return candidate
    raise ValueError("Cannot locate the version in package.json")


def update_pyproject(text: str, target: str) -> str:
    section = ""
    lines = text.splitlines(keepends=True)
    for index, line in enumerate(lines):
        header = re.match(r"\s*\[+([^\]]+)\]+", line)
        if header:
            section = header[1].strip()
            continue
        match = re.match(r"""(\s*version\s*=\s*)(["'])([^"']*)\2""", line)
        if match and section in ("project", "tool.poetry") and is_older(match[3], target):
            lines[index] = f"{match[1]}{match[2]}{target}{match[2]}{line[match.end():]}"
    return "".join(lines)


UPDATERS = {
    "Directory.Build.props": update_props,
    "package.json": update_package_json,
    "pyproject.toml": update_pyproject,
}


def main() -> None:
    if len(sys.argv) != 2 or not re.fullmatch(r"\d+\.\d+\.\d+", sys.argv[1]):
        sys.exit(__doc__)
    target = sys.argv[1]

    tracked = subprocess.run(
        ["git", "ls-files", "-z"], check=True, capture_output=True, text=True
    ).stdout.split("\0")

    for name in filter(None, tracked):
        path = Path(name)
        updater = UPDATERS.get(path.name)
        if updater is None:
            continue
        # Bytes keep the original line endings and byte order mark.
        text = path.read_bytes().decode("utf-8")
        bom = "\ufeff" if text.startswith("\ufeff") else ""
        updated = bom + updater(text.removeprefix("\ufeff"), target)
        if updated != text:
            path.write_bytes(updated.encode("utf-8"))
            print(f"Updated {name} to {target}")


if __name__ == "__main__":
    main()
