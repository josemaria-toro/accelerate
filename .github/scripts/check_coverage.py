"""Fail when the line coverage of the lcov reports is below the minimum.

Usage: python3 check_coverage.py <results-directory> <minimum-percentage>
"""

import sys
from pathlib import Path


def main() -> None:
    if len(sys.argv) != 3:
        sys.exit(__doc__)
    results, minimum = Path(sys.argv[1]), float(sys.argv[2])

    reports = list(results.rglob("coverage.info"))
    if not reports:
        sys.exit("No coverage report was found.")

    # LF is the number of executable lines of a file and LH the number of covered ones.
    totals = {"LF": 0, "LH": 0}
    for report in reports:
        for line in report.read_text(encoding="utf-8-sig").splitlines():
            key, _, value = line.partition(":")
            if key in totals:
                totals[key] += int(value)

    if totals["LF"] == 0:
        print("There are no executable lines to cover.")
        return

    percentage = 100 * totals["LH"] / totals["LF"]
    print(f"Line coverage: {percentage:.2f}% ({totals['LH']}/{totals['LF']}). Minimum: {minimum:g}%.")
    if percentage < minimum:
        sys.exit("Line coverage is below the minimum.")


if __name__ == "__main__":
    main()
