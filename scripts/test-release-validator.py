import hashlib
import importlib.util
import io
import pathlib
import tarfile
import tempfile
import unittest

root = pathlib.Path(__file__).resolve().parent.parent
spec = importlib.util.spec_from_file_location('release_validation', root / 'deploy/validate-release.py')
module = importlib.util.module_from_spec(spec)
spec.loader.exec_module(module)
revision = 'a' * 40


class ReleaseValidationTests(unittest.TestCase):
    def bundle(self, directory, extra=None, manifest=None):
        output = pathlib.Path(directory) / 'fixture.tgz'
        files = {'REVISION': revision.encode(), 'api/app.dll': b'synthetic, never executed'}
        digests = '\n'.join(hashlib.sha256(value).hexdigest() + '  ./' + key for key, value in files.items())
        files['SHA256SUMS'] = (manifest if manifest is not None else digests).encode()
        with tarfile.open(output, 'w:gz') as archive:
            for name, value in files.items():
                member = tarfile.TarInfo('./' + name)
                member.size = len(value)
                archive.addfile(member, io.BytesIO(value))
            if extra:
                archive.addfile(extra, io.BytesIO(b'x') if extra.isfile() else None)
        return output

    def test_valid_complete_release(self):
        with tempfile.TemporaryDirectory() as folder:
            module.validate(self.bundle(folder), revision)

    def test_parent_traversal_rejected(self):
        with tempfile.TemporaryDirectory() as folder:
            member = tarfile.TarInfo('../escape')
            member.size = 1
            with self.assertRaises(ValueError): module.validate(self.bundle(folder, member), revision)

    def test_absolute_path_rejected(self):
        with tempfile.TemporaryDirectory() as folder:
            member = tarfile.TarInfo('/escape')
            member.size = 1
            with self.assertRaises(ValueError): module.validate(self.bundle(folder, member), revision)

    def test_symlink_and_special_files_rejected(self):
        for kind in [tarfile.SYMTYPE, tarfile.LNKTYPE, tarfile.CHRTYPE]:
            with self.subTest(kind=kind), tempfile.TemporaryDirectory() as folder:
                member = tarfile.TarInfo('api/link')
                member.type, member.linkname = kind, '../../outside'
                with self.assertRaises(ValueError): module.validate(self.bundle(folder, member), revision)

    def test_manifest_cannot_read_outside_release(self):
        with tempfile.TemporaryDirectory() as folder:
            manifest = '0' * 64 + '  ../../outside'
            with self.assertRaises(ValueError): module.validate(self.bundle(folder, manifest=manifest), revision)

    def test_revision_mismatch_rejected(self):
        with tempfile.TemporaryDirectory() as folder:
            with self.assertRaises(ValueError): module.validate(self.bundle(folder), 'b' * 40)


if __name__ == '__main__': unittest.main()
