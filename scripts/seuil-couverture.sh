#!/usr/bin/env bash
set -euo pipefail

if [[ "$#" -ne 1 ]]; then
  echo "Usage: bash scripts/seuil-couverture.sh <Cobertura.xml>" >&2
  exit 2
fi

python3 - "$1" <<'PY'
import sys
import xml.etree.ElementTree as ET
from decimal import Decimal, InvalidOperation
from pathlib import Path

report_path = Path(sys.argv[1])

try:
    root = ET.parse(report_path).getroot()
except (OSError, ET.ParseError) as error:
    print(f"Unable to read Cobertura report '{report_path}': {error}", file=sys.stderr)
    sys.exit(1)

package = next(
    (item for item in root.findall("./packages/package")
     if item.get("name") == "MiniBank.Transfers"),
    None,
)
if package is None:
    print("Cobertura report does not contain package 'MiniBank.Transfers'.", file=sys.stderr)
    sys.exit(1)

try:
    line_rate = Decimal(package.attrib["line-rate"])
except (KeyError, InvalidOperation) as error:
    print(f"Package 'MiniBank.Transfers' has an invalid line-rate: {error}", file=sys.stderr)
    sys.exit(1)

if not line_rate.is_finite() or line_rate < 0:
    print("Package 'MiniBank.Transfers' has an invalid line-rate.", file=sys.stderr)
    sys.exit(1)

percentage = line_rate * 100
print(f"MiniBank.Transfers line coverage: {percentage:.2f}% (required: 70.00%)")

if line_rate < Decimal("0.70"):
    print("Coverage is below the required 70.00%.", file=sys.stderr)
    sys.exit(1)
PY
