"""Redacted inventory of accessible local material. Never emits matched values or digests.

This complements Gitleaks; it is not a binary/database content clearance or a live credential check.
Reports belong outside publication candidates and under ignored .artifacts only.
"""
import argparse
import json
import os
import pathlib
import re
from collections import Counter

parser = argparse.ArgumentParser()
parser.add_argument('--output', required=True)
args = parser.parse_args()
root = pathlib.Path(__file__).resolve().parent.parent
output = pathlib.Path(args.output).resolve()
if root / '.artifacts' not in output.parents:
    raise SystemExit('Private reports must stay in ignored .artifacts.')
text_types = {'.json', '.config', '.env', '.log', '.txt', '.yml', '.yaml', '.ps1', '.cmd', '.bat', '.sql', '.csv', '.http', '.md', '.cs', '.js', '.ts', '.mjs', '.vue'}
patterns = {
    'private-key': re.compile(r'-----BEGIN (?:RSA |EC |OPENSSH |ENCRYPTED )?PRIVATE KEY-----'),
    'telegram-token': re.compile(r'\b\d{7,12}:[A-Za-z0-9_-]{32,48}\b'),
    'access-token': re.compile(r'\b(?:gh[pousr]_[A-Za-z0-9_]{25,}|github_pat_[A-Za-z0-9_]{40,}|AKIA[A-Z0-9]{16})\b'),
    'contact-review': re.compile(r'[\w.+-]+@(?:gmail\.com|outlook\.com|hotmail\.com|yahoo\.com)\b', re.I),
}
findings = []
counts = Counter()
for directory, children, files in os.walk(root):
    for name in children:
        if name == 'pg' and (pathlib.Path(directory, name) / 'PG_VERSION').exists():
            findings.append({'path': pathlib.Path(directory, name).relative_to(root).as_posix(), 'category': 'private-database-storage-not-cleared'})
    children[:] = [name for name in children if name not in {'.git', 'node_modules'} and
                   not (name == 'pg' and (pathlib.Path(directory, name) / 'PG_VERSION').exists()) and
                   not pathlib.Path(directory, name).is_symlink()]
    for name in files:
        path = pathlib.Path(directory, name)
        relative = path.relative_to(root).as_posix()
        if path == output or relative.startswith('.artifacts/phase-5/tools/') or path.is_symlink():
            continue
        if path.suffix in {'.db', '.sqlite', '.sqlite3', '.wal', '.shm', '.pfx', '.pem', '.zip'} or name.endswith(('-wal', '-shm')):
            findings.append({'path': relative, 'category': 'private-binary-or-archive-review'})
        if path.suffix.lower() not in text_types and not name.startswith('.env'):
            counts['non-text-not-cleared'] += 1
            continue
        try:
            if path.stat().st_size > 8 * 1024 * 1024:
                counts['oversize-text-not-cleared'] += 1
                continue
            # Stream logs/configs; do not load large dumps or print their contents.
            with path.open(encoding='utf-8', errors='replace') as handle:
                for number, line in enumerate(handle, 1):
                    for category, pattern in patterns.items():
                        if pattern.search(line):
                            findings.append({'path': relative, 'line': number, 'category': category})
            counts['text-files-scanned'] += 1
            if path.suffix.lower() == '.json':
                try:
                    data = json.loads(path.read_text(encoding='utf-8-sig'))
                    def inspect(value, keys=()):
                        if isinstance(value, dict):
                            for key, child in value.items(): inspect(child, (*keys, key))
                        elif isinstance(value, str) and value.strip() and not value.strip().startswith('<'):
                            key = ':'.join(keys).lower()
                            if (key.endswith(('jwt:key', 'passwordhash', 'dbpassword', 'bottoken', 'adminauth:password')) or
                                    'connectionstrings' in key and re.search(r'password\s*=', value, re.I)):
                                findings.append({'path': relative, 'category': 'populated-private-configuration'})
                    inspect(data)
                except (ValueError, UnicodeError): counts['json-not-parsed'] += 1
        except (OSError, UnicodeError): counts['inaccessible'] += 1
summary = {'scope': 'accessible local worktree including ignored text; excludes git objects, vendor packages and binary clearance',
           'counts': dict(counts), 'categories': dict(Counter(item['category'] for item in findings)), 'findings': findings}
output.parent.mkdir(parents=True, exist_ok=True)
output.write_text(json.dumps(summary, indent=2), encoding='utf-8')
print(json.dumps({'counts': summary['counts'], 'categories': summary['categories']}))
