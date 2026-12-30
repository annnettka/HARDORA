"""Verify the immutable initial sanitized export; current source has separate hygiene/media gates."""
import json
import os
import pathlib
import subprocess
import sys
import tempfile

ROOT_COMMIT = 'b4682ebd7cd173dfa7d7978052c1fdd49ae2c334'
repo = pathlib.Path(__file__).resolve().parent.parent

def git(*args, input=None):
    return subprocess.check_output(['git', *args], cwd=repo, input=input)

roots = git('rev-list', '--max-parents=0', 'HEAD').decode().splitlines()
if roots != [ROOT_COMMIT]:
    raise SystemExit('Unexpected ancestry: the clean HARDORA initial commit is required.')
records = []
for line in git('ls-tree', '-r', '-z', ROOT_COMMIT).split(b'\0'):
    if not line:
        continue
    metadata, raw_path = line.split(b'\t', 1)
    mode, kind, oid = metadata.decode().split()
    name = raw_path.decode('utf-8')
    path = pathlib.PurePosixPath(name)
    if mode not in {'100644', '100755'} or kind != 'blob' or path.is_absolute() or '..' in path.parts or '\\' in name:
        raise SystemExit('Unsafe initial source tree entry.')
    records.append((name, oid))
content = git('cat-file', '--batch', input=''.join(oid + '\n' for _, oid in records).encode())
offset = 0
with tempfile.TemporaryDirectory(prefix='hardora-provenance-', dir=os.environ.get('RUNNER_TEMP')) as directory:
    snapshot = pathlib.Path(directory)
    for name, oid in records:
        end = content.index(b'\n', offset)
        actual_oid, kind, size = content[offset:end].decode().split()
        if actual_oid != oid or kind != 'blob':
            raise SystemExit('Unexpected initial source object.')
        start = end + 1
        payload = content[start:start + int(size)]
        offset = start + int(size) + 1
        target = snapshot / name
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_bytes(payload)
    initial_manifest = (snapshot / 'PUBLICATION_MANIFEST.json').read_bytes()
    if (repo / 'PUBLICATION_MANIFEST.json').read_bytes() != initial_manifest:
        raise SystemExit('Frozen publication provenance was changed; review a new publication snapshot explicitly.')
    # Execute the verifier from the immutable root rather than allowing a PR to weaken that check.
    subprocess.run([sys.executable, str(snapshot / 'scripts/verify-public-manifest.py'), str(snapshot)], check=True)
    manifest = json.loads(initial_manifest)
    print(json.dumps({'initialCommit': ROOT_COMMIT, 'initialSourceFiles': len(manifest['files']),
                      'snapshot': manifest['snapshot'], 'provenance': 'verified',
                      'currentSource': 'checked independently by source hygiene, approved media and secret scans'}))
