#!/usr/bin/env bash
set -euo pipefail

mapfile -t files < <(find TestResults -name 'coverage.cobertura.xml' -type f -print)
if [ "${#files[@]}" -eq 0 ]; then
    echo "No coverage.cobertura.xml found under TestResults." >&2
    exit 1
fi

python3 - "${files[@]}" <<'PY'
import sys
import xml.etree.ElementTree as ET

packages = {"Business": [0, 0], "DataAccess": [0, 0]}
excluded = ("Migrations", "ModelSnapshot", "DesignTimeDbContextFactory")

for path in sys.argv[1:]:
    root = ET.parse(path).getroot()
    for package in root.findall(".//package"):
        name = package.get("name", "")
        if name not in packages:
            continue
        for cls in package.findall(".//class"):
            class_name = cls.get("name", "")
            if any(fragment in class_name for fragment in excluded):
                continue
            for line in cls.findall(".//line"):
                packages[name][0] += 1
                if int(line.get("hits", "0")) > 0:
                    packages[name][1] += 1

failed = False
for name, (total, covered) in packages.items():
    rate = covered / total if total else 0.0
    print(f"{name}: {rate:.1%} ({covered}/{total} lines)")
    if rate < 0.80:
        failed = True

if failed:
    print("Coverage is below the 80% line threshold.", file=sys.stderr)
    sys.exit(1)
PY
