"""Record exact committed source bytes, independently of checkout line-ending conversion."""
import argparse
import hashlib
import json
import pathlib
import subprocess
import xml.etree.ElementTree as ET

ROOT = pathlib.Path(__file__).resolve().parent.parent


def git(*args, payload=None):
    return subprocess.check_output(['git', *args], cwd=ROOT, input=payload)


def manifest():
    version = ET.fromstring(git('show', 'HEAD:backend/CompZona.Api/CompZona.Api.csproj')).findtext('./PropertyGroup/Version')
    if version != '1.0.0':
        raise ValueError('API release version must be reviewed as 1.0.0.')
    for folder in ['frontend', 'frontend/admin']:
        package = json.loads(git('show', 'HEAD:' + folder + '/package.json'))
        lock = json.loads(git('show', 'HEAD:' + folder + '/package-lock.json'))
        if not package.get('private') or not package.get('version') == lock.get('version') == lock['packages']['']['version'] == version:
            raise ValueError('Application and lockfile release versions disagree.')
    records = []
    for item in git('ls-tree', '-r', '-z', 'HEAD').split(b'\0'):
        if not item:
            continue
        metadata, raw_name = item.split(b'\t', 1)
        mode, kind, oid = metadata.decode().split()
        name = raw_name.decode('utf-8')
        path = pathlib.PurePosixPath(name)
        if mode not in {'100644', '100755'} or kind != 'blob' or path.is_absolute() or '..' in path.parts or '\\' in name:
            raise ValueError('Unsupported source tree entry.')
        records.append((name, oid))
    payload = git('cat-file', '--batch', payload=''.join(oid + '\n' for _, oid in records).encode())
    offset, files = 0, []
    for name, oid in records:
        end = payload.index(b'\n', offset)
        actual_oid, kind, size = payload[offset:end].decode().split()
        if actual_oid != oid or kind != 'blob':
            raise ValueError('Unexpected source blob.')
        start = end + 1
        content = payload[start:start + int(size)]
        offset = start + int(size) + 1
        files.append({'path': name, 'bytes': len(content), 'sha256': hashlib.sha256(content).hexdigest()})
    fingerprint = hashlib.sha256(''.join(row['path'] + '\0' + row['sha256'] + '\n' for row in files).encode()).hexdigest()
    return {'schema': 1, 'version': version, 'sourceCommit': git('rev-parse', 'HEAD').decode().strip(),
            'snapshot': fingerprint, 'sourceFiles': len(files), 'files': files,
            'publicReleaseApproved': False, 'purpose': 'Committed release candidate source; not owner licensing or rotation approval.'}


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('--output', required=True)
    parser.add_argument('--verify', action='store_true')
    args = parser.parse_args()
    actual = manifest()
    destination = pathlib.Path(args.output)
    if args.verify:
        if json.loads(destination.read_text()) != actual:
            raise SystemExit('Current release source manifest mismatch.')
    else:
        destination.write_text(json.dumps(actual, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({key: actual[key] for key in ['version', 'sourceCommit', 'snapshot', 'sourceFiles', 'publicReleaseApproved']}))
