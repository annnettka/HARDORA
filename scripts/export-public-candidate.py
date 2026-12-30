"""Export a reviewable current-source snapshot without Git ancestry or unknown media rights."""
import argparse
import hashlib
import json
import pathlib
import posixpath
import re
import shutil
import subprocess
from urllib.parse import unquote

parser = argparse.ArgumentParser()
parser.add_argument('--output', required=True)
args = parser.parse_args()
root = pathlib.Path(__file__).resolve().parent.parent
target = pathlib.Path(args.output).resolve()
if target == root or root in target.parents or (target.exists() and (not target.is_dir() or any(target.iterdir()))):
    raise SystemExit('Use a new empty directory outside the original repository. Nothing was overwritten.')
paths = subprocess.check_output(['git', 'ls-files', '--cached', '--others', '--exclude-standard', '-z'], cwd=root).decode().split('\0')
media_provenance = json.loads((root / 'docs/publication/MEDIA_PROVENANCE.json').read_text(encoding='utf-8'))
allowed_media = {item['path']: item['sha256'] for item in media_provenance['assets']}
included, excluded = [], []
for name in sorted(set(filter(None, paths))):
    path = root / name
    if name in {'PUBLICATION_MANIFEST.json', 'PUBLICATION_STATUS.md'}:
        excluded.append({'path': name, 'reason': 'previous generated export metadata is regenerated, never nested'})
        continue
    if not path.is_file() or path.is_symlink():
        excluded.append({'path': name, 'reason': 'not a regular reviewed file'})
        continue
    if any(part in {'.vscode', '.idea', '.vs'} for part in pathlib.PurePosixPath(name).parts):
        excluded.append({'path': name, 'reason': 'IDE-specific state/configuration excluded'})
        continue
    if 'uploads' in pathlib.PurePosixPath(name).parts:
        excluded.append({'path': name, 'reason': 'runtime upload data excluded regardless of extension or tracking state'})
        continue
    # Old audits are private evidence, not documentation for the fresh public source history.
    if name.startswith('docs/refactoring/') and name != 'docs/refactoring/PHASE_5_1_PUBLICATION_REMEDIATION.md':
        excluded.append({'path': name, 'reason': 'private remediation history'})
        continue
    media = path.suffix.lower() in {'.svg', '.png', '.jpg', '.jpeg', '.webp', '.gif', '.ico', '.heic', '.avif', '.woff', '.woff2', '.ttf', '.mp4', '.pdf', '.zip', '.tgz', '.tar', '.gz', '.7z'}
    if media and name not in allowed_media:
        excluded.append({'path': name, 'reason': 'media rights not independently established; owner review required'})
        continue
    if name not in allowed_media:
        try:
            source_text = path.read_bytes().decode('utf-8-sig')
            if '\x00' in source_text:
                raise UnicodeError('binary content')
        except UnicodeError:
            excluded.append({'path': name, 'reason': 'non-text content not explicitly approved for publication'})
            continue
    if path.suffix.lower() in {'.bin', '.exe', '.dll', '.so', '.dylib', '.pdb'}:
        excluded.append({'path': name, 'reason': 'opaque binary/executable data is not publication source'})
        continue
    if name.startswith('docs/security/') and pathlib.Path(name).name in {'PUBLIC_REPOSITORY_AUDIT.md', 'REMEDIATION_AND_PUBLICATION.md'}:
        excluded.append({'path': name, 'reason': 'private historic exposure evidence'})
        continue
    if any(part in {'.git', '.artifacts', 'node_modules', 'bin', 'obj', 'dist', '.vs', '__pycache__', 'release', 'publish', 'publish-prod'} for part in pathlib.PurePosixPath(name).parts) or path.suffix in {'.db', '.pfx', '.pem', '.key', '.pyc', '.dump', '.backup'}:
        raise SystemExit('Unexpected private/generated candidate path; export refused.')
    destination = target / name
    destination.parent.mkdir(parents=True, exist_ok=True)
    original_digest = hashlib.sha256(path.read_bytes()).hexdigest()
    if name in allowed_media and original_digest != allowed_media[name]:
        raise SystemExit('Media changed since provenance review; update and review that record before exporting: ' + name)
    if name == 'frontend/shared/publicationMode.js':
        destination.write_text('export const publicationDemo = true\n', encoding='utf-8')
        included.append({'path': name, 'sha256': hashlib.sha256(destination.read_bytes()).hexdigest(),
                         'sourceSha256': original_digest, 'bytes': destination.stat().st_size,
                         'transformation': 'Enable explicit portfolio/demo notice in both candidate SPAs; private runtime unchanged'})
    elif name == 'frontend/src/features/products/reviewContent.js':
        reviews = [{'id': index, 'name': 'Демо-покупець', 'city': 'Демо', 'date': '01.01.2026',
                    'product': 'HARDORA Demo', 'rating': 5 if index % 3 else 4,
                    'text': 'Синтетичний відгук для демонстрації інтерфейсу портфоліо. Це не відгук про реальну покупку.', 'photos': []}
                   for index in range(1, 11)]
        destination.write_text('export const productReviews = ' + json.dumps(reviews, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
        included.append({'path': name, 'sha256': hashlib.sha256(destination.read_bytes()).hexdigest(),
                         'sourceSha256': original_digest, 'bytes': destination.stat().st_size,
                         'transformation': 'Replace unverified historical review text/photos with explicitly synthetic demo records; private application unchanged'})
    else:
        shutil.copyfile(path, destination)
        included.append({'path': name, 'sha256': original_digest, 'bytes': path.stat().st_size})
copied = {item['path'] for item in included}
for item in included:
    if not item['path'].endswith('.md'):
        continue
    destination = target / item['path']
    text = destination.read_text(encoding='utf-8')
    def reviewed_link(match):
        label, link = match.group(1), match.group(2)
        relative = unquote(link.split('#', 1)[0].strip('<>'))
        if not relative or re.match(r'^[a-zA-Z]+:', relative):
            return match[0]
        resolved = posixpath.normpath(posixpath.join(posixpath.dirname(item['path']), relative))
        if resolved not in copied:
            return label + ' (private historical reference omitted from this source export)'
        return match[0]
    revised = re.sub(r'(?<!!)\[([^\]]+)\]\(([^)]+)\)', reviewed_link, text)
    if revised != text:
        item['sourceSha256'] = item['sha256']
        item['transformation'] = 'Replace references to excluded private historical files with explicit notes; no application source changed'
        destination.write_text(revised, encoding='utf-8')
        item['sha256'] = hashlib.sha256(destination.read_bytes()).hexdigest()
        item['bytes'] = destination.stat().st_size
snapshot = hashlib.sha256(json.dumps(included, sort_keys=True, separators=(',', ':')).encode()).hexdigest()
manifest = {'snapshot': snapshot, 'source': 'reviewed current working tree; original Git ancestry excluded', 'files': included, 'excluded': excluded,
            'publicReleaseApproved': False, 'blockers': ['Owner approval of source ownership/license and recorded original media provenance', 'Historical operational credential rotation confirmation', 'Hosted CI and deployment environment approval are not verified']}
target.mkdir(parents=True, exist_ok=True)
(target / 'PUBLICATION_MANIFEST.json').write_text(json.dumps(manifest, indent=2) + '\n', encoding='utf-8')
(target / 'PUBLICATION_STATUS.md').write_text('# Portfolio candidate — owner approval required\n\nNo original .git directory, refs, history, ignored files, runtime uploads, databases or credentials were copied. Only hash-reviewed original media and synthetic documentation/visual fixtures are included. Both SPAs identify this as a demonstration; reviews are explicitly synthetic. Local results and remaining owner/hosted gates are recorded in docs/refactoring/PHASE_5_1_PUBLICATION_REMEDIATION.md. Source ownership/license, exposure rotation and hosted/infrastructure approval are not inferred from passing local tests. No repository was initialized or published.\n', encoding='utf-8')
print(json.dumps({'snapshot': snapshot, 'included': len(included), 'excluded': len(excluded), 'gitInitialized': False}))
