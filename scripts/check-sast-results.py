"""Fail closed on scanner errors, missing source coverage, or broken positive/negative controls."""
import json
import pathlib
import re
import sys

root = pathlib.Path(__file__).resolve().parent.parent
report = json.loads(pathlib.Path(sys.argv[1]).read_text())
inventory = json.loads((pathlib.Path(sys.argv[1]).parent / 'inventory.json').read_text())
if report.get('errors'):
    raise SystemExit('Semgrep parser/configuration/timeout errors are not accepted.')
results = report.get('results', [])
kind = 'controls' if '--controls' in sys.argv else 'application'
def normalize(name):
    name = pathlib.PurePosixPath(name).as_posix().removeprefix('/targets/').removeprefix(kind + '/')
    return name
mapping = {target: item['source'] for item in inventory[kind] for target in item['targets']}
scanned = {normalize(name) for name in report['paths']['scanned']}
if set(mapping) - scanned:
    print(json.dumps({'missingScanTargets': sorted(set(mapping) - scanned)}))
    raise SystemExit('Semgrep silently skipped expected source targets.')
if '--controls' in sys.argv:
    expected = set()
    for path in (root / 'security/semgrep/tests').glob('cases.*'):
        for index, line in enumerate(path.read_text().splitlines(), 1):
            match = re.search(r'expect: ([\w.-]+)', line)
            if match:
                expected.add((path.relative_to(root).as_posix(), index + 1, match[1]))
    actual = {(mapping[normalize(item['path'])], item['start']['line'], item['check_id']) for item in results}
    if actual != expected or len({item[2] for item in actual}) != 7:
        print(json.dumps({'missing': sorted(expected - actual), 'unexpected': sorted(actual - expected)}))
        raise SystemExit('SAST rule regression controls failed.')
    print(json.dumps({'positiveControls': len(expected), 'rulesCovered': 7, 'negativeControls': 'verified', 'status': 'passed'}))
else:
    expected = {path.relative_to(root).as_posix() for folder in ['frontend/src', 'frontend/admin', 'frontend/shared', 'scripts']
                for path in (root / folder).rglob('*') if path.is_file() and path.suffix in {'.js', '.mjs', '.ts', '.vue'}
                and not set(path.relative_to(root).parts) & {'node_modules', 'dist'}}
    declarations = {item['source'] for item in inventory['declarations']}
    expected_declarations = {name for name in expected if name.endswith('.d.ts')}
    if declarations != expected_declarations:
        raise SystemExit('Type declaration inventory changed or is incomplete.')
    expected -= declarations
    prepared = {item['source'] for item in inventory[kind]}
    if results or expected != prepared:
        print(json.dumps({'findings': [{'rule': item['check_id'], 'path': mapping.get(normalize(item['path'])), 'line': item['start']['line']} for item in results], 'unscannedSource': sorted(expected - prepared)}))
        raise SystemExit('Application SAST findings or source coverage gap.')
    print(json.dumps({'sourceFiles': len(expected), 'vueComponents': sum(name.endswith('.vue') for name in expected),
                      'scanTargets': len(mapping), 'typeDeclarationsValidatedSeparately': len(declarations), 'rules': 7,
                      'findings': 0, 'parserErrors': 0, 'engine': 'Semgrep CE', 'network': 'disabled', 'status': 'passed'}))
