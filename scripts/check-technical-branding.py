"""Reject active legacy branding; preserve reviewed compatibility/provenance occurrences."""
import json
import pathlib
import re
import subprocess

root = pathlib.Path(__file__).resolve().parent.parent
pattern = re.compile(r"comp[ ]?zona", re.I)
paths = sorted(set(subprocess.check_output(["git", "ls-files", "-z"], cwd=root).decode().split("\0")) - {""})
expected = json.loads((root / "docs/refactoring/LEGACY_REFERENCE_INVENTORY.json").read_text(encoding="utf-8"))
if any(row.get("reason") not in expected["justifications"] for row in expected["occurrences"]):
    raise SystemExit("Every preserved occurrence must have a reviewed technical justification.")
actual = []
for name in paths:
    path = root / name
    if not path.is_file():
        continue
    if pattern.search(name):
        raise SystemExit("Legacy tracked file/directory name: " + name)
    try:
        text = path.read_bytes().decode("utf-8")
    except UnicodeDecodeError:
        continue
    for number, line in enumerate(text.splitlines(), 1):
        count = len(pattern.findall(line))
        if count:
            actual.append({"path": name, "line": number, "count": count})
reviewed = [{key: row[key] for key in ["path", "line", "count"]} for row in expected["occurrences"]]
if actual != reviewed:
    raise SystemExit("Legacy naming inventory changed; review every new or removed occurrence before updating evidence.")
for name in ["Hardora.sln", "backend/Hardora.Api/Hardora.Api.csproj", "backend/Hardora.Api.Tests/Hardora.Api.Tests.csproj"]:
    if name not in paths:
        raise SystemExit("Required public project path missing: " + name)
print(json.dumps({"trackedPaths": len(paths), "reviewedLegacyOccurrences": sum(row["count"] for row in actual), "legacyPathNames": 0, "unreviewedOccurrences": 0}))
