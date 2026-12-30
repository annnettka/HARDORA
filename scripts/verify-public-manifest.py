"""Validate a frozen, source-only candidate without initializing Git or writing into it."""
import argparse
import hashlib
import json
import pathlib
import re
from urllib.parse import unquote, urlsplit

parser = argparse.ArgumentParser()
parser.add_argument('candidate')
parser.add_argument('--source', help='Optional original reviewed source root for provenance verification')
args = parser.parse_args()
root = pathlib.Path(args.candidate).resolve()
source = pathlib.Path(args.source).resolve() if args.source else None
manifest = json.loads((root / 'PUBLICATION_MANIFEST.json').read_text(encoding='utf-8'))
files = manifest['files']
digest = lambda path: hashlib.sha256(path.read_bytes()).hexdigest()
fingerprint = hashlib.sha256(json.dumps(files, sort_keys=True, separators=(',', ':')).encode()).hexdigest()
if fingerprint != manifest['snapshot']:
    raise SystemExit('Manifest fingerprint mismatch.')
names = set()
for item in files:
    name = pathlib.PurePosixPath(item['path'])
    path = root.joinpath(*name.parts)
    if name.is_absolute() or '..' in name.parts or '\\' in item['path'] or item['path'] in names:
        raise SystemExit('Unsafe or duplicate manifest path.')
    if root not in path.resolve().parents or path.is_symlink() or not path.is_file():
        raise SystemExit('Non-regular or missing manifest file: ' + item['path'])
    if digest(path) != item['sha256'] or path.stat().st_size != item['bytes']:
        raise SystemExit('Candidate content mismatch: ' + item['path'])
    if source and digest(source / item['path']) != item.get('sourceSha256', item['sha256']):
        raise SystemExit('Original source changed after export: ' + item['path'])
    names.add(item['path'])
actual = set()
for path in root.rglob('*'):
    relative = path.relative_to(root)
    if path.is_symlink() or set(relative.parts) & {'.git', 'node_modules', '.artifacts', 'bin', 'obj', 'dist', 'uploads', '__pycache__', '.vs', '.idea', '.vscode'}:
        raise SystemExit('Private/generated/symlink path in source candidate.')
    if path.is_file():
        actual.add(relative.as_posix())
if actual != names | {'PUBLICATION_MANIFEST.json', 'PUBLICATION_STATUS.md'}:
    raise SystemExit('Unmanifested or missing source file.')
for name in names:
    if not name.endswith('.md'):
        continue
    path = root / name
    for link in re.findall(r'!?\[[^\]]*\]\(([^)]+)\)', path.read_text(encoding='utf-8')):
        target = urlsplit(link.strip('<>'))
        if target.scheme or target.netloc or not target.path:
            continue
        if not (path.parent / unquote(target.path)).resolve().exists():
            raise SystemExit('Broken Markdown file link: ' + name)
print(json.dumps({'snapshot': fingerprint, 'sourceFiles': len(files), 'totalFiles': len(actual),
                  'excluded': len(manifest['excluded']), 'sourceProvenanceChecked': bool(source),
                  'publicReleaseApproved': manifest['publicReleaseApproved'], 'markdownFileLinks': 'verified', 'status': 'verified'}))
