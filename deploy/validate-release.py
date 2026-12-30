"""Validate archive metadata and manifest before any release extraction. No data is executed."""
import pathlib
import re
import sys
import tarfile


def safe_name(name):
    path = pathlib.PurePosixPath(name)
    if path.is_absolute() or '..' in path.parts or '\\' in name or ':' in name:
        raise ValueError('Unsafe archive path')
    return path.as_posix()


def validate(archive, revision):
    if not re.fullmatch('[a-f0-9]{40}', revision):
        raise ValueError('Invalid revision')
    with tarfile.open(archive, 'r:gz') as bundle:
        names, files, total, members = set(), set(), 0, {}
        for index, member in enumerate(bundle):
            name = safe_name(member.name)
            if index >= 20000 or name in names or not (member.isfile() or member.isdir()):
                raise ValueError('Duplicate, special or excessive archive entries')
            names.add(name)
            members[name] = member
            total += member.size
            if total > 512 * 1024 * 1024 or member.size > 128 * 1024 * 1024:
                raise ValueError('Release size limit exceeded')
            if member.isfile():
                files.add(name)
        if not {'REVISION', 'SHA256SUMS'} <= files:
            raise ValueError('Release metadata missing')
        if bundle.extractfile(members['REVISION']).read(128).decode().strip() != revision:
            raise ValueError('Revision mismatch')
        manifest = bundle.extractfile(members['SHA256SUMS']).read(1024 * 1024 + 1)
        if len(manifest) > 1024 * 1024:
            raise ValueError('Manifest too large')
        listed = set()
        for line in manifest.decode('utf-8').splitlines():
            match = re.fullmatch(r'[a-f0-9]{64} [ *](.+)', line)
            if not match:
                raise ValueError('Invalid digest manifest')
            name = safe_name(match[1])
            if name in listed:
                raise ValueError('Duplicate manifest path')
            listed.add(name)
        if listed != files - {'SHA256SUMS'}:
            raise ValueError('Manifest does not cover exactly the release files')


if __name__ == '__main__':
    try:
        validate(sys.argv[1], sys.argv[2])
    except (ValueError, OSError, tarfile.TarError, UnicodeError, IndexError):
        print('Release archive validation failed.', file=sys.stderr)
        sys.exit(1)
