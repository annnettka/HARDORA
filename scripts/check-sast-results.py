"""Fail closed on scanner errors, missing source coverage, or broken positive/negative controls."""
import json
import pathlib
import re
import sys

root = pathlib.Path(__file__).resolve().parent.parent
report = json.loads(pathlib.Path(sys.argv[1]).read_text())
if report.get('errors'):
    raise SystemExit('Semgrep parser/configuration/timeout errors are not accepted.')
results = report.get('results', [])
scanned = {pathlib.PurePosixPath(name).as_posix().removeprefix('/src/') for name in report['paths']['scanned']}
if '--controls' in sys.argv:
    expected = set()
    for path in (root / 'security/semgrep/tests').glob('cases.*'):
        for index, line in enumerate(path.read_text().splitlines(), 1):
            match = re.search(r'expect: ([\w.-]+)', line)
            if match:
                expected.add((path.relative_to(root).as_posix(), index + 1, match[1]))
    actual = {(item['path'].removeprefix('/src/'), item['start']['line'], item['check_id']) for item in results}
    if actual != expected or len({item[2] for item in actual}) != 7:
        print(json.dumps({'missing': sorted(expected - actual), 'unexpected': sorted(actual - expected)}))
        raise SystemExit('SAST rule regression controls failed.')
    print(json.dumps({'positiveControls': len(expected), 'rulesCovered': 7, 'negativeControls': 'verified', 'status': 'passed'}))
else:
    expected = {path.relative_to(root).as_posix() for folder in ['frontend/src', 'frontend/admin', 'frontend/shared', 'scripts']
                for path in (root / folder).rglob('*') if path.is_file() and path.suffix in {'.js', '.mjs', '.ts', '.vue'}
                and not set(path.relative_to(root).parts) & {'node_modules', 'dist'}}
    if results or expected - scanned:
        print(json.dumps({'findings': len(results), 'unscannedSource': sorted(expected - scanned)}))
        raise SystemExit('Application SAST findings or source coverage gap.')
    print(json.dumps({'sourceFiles': len(expected), 'vueComponents': sum(name.endswith('.vue') for name in expected),
                      'rules': 7, 'findings': 0, 'parserErrors': 0, 'engine': 'Semgrep CE', 'network': 'disabled', 'status': 'passed'}))
