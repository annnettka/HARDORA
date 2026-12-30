"""Structured, redacted complement to Gitleaks for historical configuration values."""
import json
import pathlib
import re
import subprocess

root = pathlib.Path(__file__).resolve().parent.parent
items = subprocess.check_output(['git', 'rev-list', '--objects', '--all'], cwd=root).decode().splitlines()
findings = []
def populated(value):
    return bool(value.strip()) and not value.strip().startswith('<')


def connection_password(value):
    match = re.search(r'(?:^|;)\s*password\s*=\s*([^;]*)', value, re.I)
    return bool(match and populated(match[1].strip(' "\'')))
for item in items:
    oid, _, name = item.partition(' ')
    if not re.search(r'(^|/)(appsettings[^/]*\.json|\.env(?:\.[^/]*)?)$', name, re.I):
        continue
    if subprocess.check_output(['git', 'cat-file', '-t', oid], cwd=root).strip() != b'blob':
        continue
    data = subprocess.check_output(['git', 'cat-file', '-p', oid], cwd=root).decode('utf-8-sig', errors='replace')
    categories = set()
    try:
        value = json.loads(data)
        def inspect(node, prefix=''):
            if isinstance(node, dict):
                for key, child in node.items(): inspect(child, prefix + ':' + key.lower())
            elif isinstance(node, str) and node.strip() and not node.strip().startswith('<'):
                if 'connectionstrings' in prefix and connection_password(node): categories.add('database-credential')
                if prefix.endswith(('jwt:key', 'adminauth:password', 'adminauth:passwordhash', 'telegram:bottoken', 'telegramchat:bottoken')): categories.add(prefix.split(':')[-2] + '-credential')
        inspect(value)
    except ValueError:
        for line in data.splitlines():
            key, separator, value = line.partition('=')
            if separator and key.strip() == 'ConnectionStrings__DefaultConnection' and connection_password(value): categories.add('database-credential')
            elif separator and key.strip() in {'Jwt__Key', 'AdminAuth__Password', 'Telegram__BotToken'} and populated(value): categories.add('environment-credential')
    if categories: findings.append({'object': oid, 'path': name, 'categories': sorted(categories)})
out = root / '.artifacts/phase-5/config-history.json'
out.parent.mkdir(parents=True, exist_ok=True)
out.write_text(json.dumps({'findings': findings}, indent=2), encoding='utf-8')
print(json.dumps({'credentialBearingConfigurationVersions': len(findings), 'categories': sorted({c for f in findings for c in f['categories']})}))
