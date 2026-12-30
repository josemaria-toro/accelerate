"""Run the static analysis and secret detection of .harness/semgrep.md.

Fails on MEDIUM or higher findings and on rules that cannot be loaded. LOW
findings are only recorded. The matched code is removed from the report, so that
secrets are never stored.

Usage: python3 run_semgrep.py <report.json>
"""

import json
import subprocess
import sys
from pathlib import Path

# Approved registry rule sets. Changes must be reviewed.
REGISTRY_RULES = ("p/csharp", "p/secrets", "p/security-audit", "p/github-actions")
LOCAL_RULES = Path(".semgrep/rules")
LOW_SEVERITIES = ("INFO", "LOW")


def main() -> None:
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    report = Path(sys.argv[1])
    report.parent.mkdir(parents=True, exist_ok=True)

    configs = list(REGISTRY_RULES)
    if any(LOCAL_RULES.rglob("*.yml")):
        subprocess.run(["semgrep", "test", str(LOCAL_RULES)], check=True)
        configs.append(str(LOCAL_RULES))

    command = ["semgrep", "scan", "--metrics=off", "--json", "--output", str(report)]
    for config in configs:
        command += ["--config", config]
    status = subprocess.run([*command, "."]).returncode

    data = json.loads(report.read_text(encoding="utf-8"))
    for finding in data["results"]:
        finding["extra"].pop("lines", None)
        finding["extra"].pop("metavars", None)
    report.write_text(json.dumps(data, indent=2), encoding="utf-8")

    blocking = 0
    for finding in data["results"]:
        severity = finding["extra"]["severity"]
        level = "notice" if severity in LOW_SEVERITIES else "error"
        blocking += level == "error"
        print(f"::{level} file={finding['path']},line={finding['start']['line']}::{severity} {finding['check_id']}")

    failures = [error for error in data["errors"] if error.get("level") == "error"]
    if status or failures:
        sys.exit("The scan is incomplete: check the errors in the report.")
    if blocking:
        sys.exit(f"Blocking findings: {blocking}.")
    print("No blocking findings.")


if __name__ == "__main__":
    main()
