"""Verify separately reviewed canonical image bytes and preserve every historical expectation."""
import hashlib
import json
import pathlib

root = pathlib.Path(__file__).resolve().parent.parent
prefix = 'frontend/tests/browser/visual.spec.js-snapshots/'
historical_prefix = prefix + 'hardora-publication/'
canonical_prefix = prefix + 'hardora-canonical-v1/'
initial = json.loads((root / 'PUBLICATION_MANIFEST.json').read_text())
historical = {item['path']: item['sha256'] for item in initial['files'] if item['path'].startswith(historical_prefix)}
ledger = json.loads((root / 'frontend/tests/visual/expectations.json').read_text())
canonical = {item['path']: item['sha256'] for item in ledger['images']}
if len(historical) != 44 or len(canonical) != 44 or len(ledger['images']) != 44:
    raise SystemExit('Phase 5.3 requires all 44 historical and canonical expectations.')
expected = {name.replace(historical_prefix, canonical_prefix).replace('-win32.png', '-linux.png') for name in historical}
actual = {path.relative_to(root).as_posix() for path in (root / canonical_prefix).rglob('*.png')}
if set(canonical) != expected or actual != expected:
    raise SystemExit('Canonical expectation inventory differs from the complete scenario set.')
for name, digest in (historical | canonical).items():
    path = root / name
    if path.is_symlink() or not path.is_file() or hashlib.sha256(path.read_bytes()).hexdigest() != digest:
        raise SystemExit('Historical or canonical image hash mismatch: ' + name)
print(json.dumps({'historicalExpectationsUnchanged': 44, 'canonicalExpectationsVerified': 44,
                  'captureCommit': ledger['captureCommit'], 'captureRun': ledger['captureRun'], 'status': 'verified'}))
