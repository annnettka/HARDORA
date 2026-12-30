"""Exercise the real image verifier against isolated, deliberately damaged copies."""
import json
import os
import pathlib
import shutil
import subprocess
import sys
import tempfile
import unittest

SOURCE = pathlib.Path(__file__).resolve().parent.parent


class CanonicalAssetsTests(unittest.TestCase):
    def setUp(self):
        temporary_parent = str(pathlib.Path(tempfile.gettempdir()).resolve())
        if os.name == 'nt':
            temporary_parent = '\\\\?\\' + temporary_parent
        self.directory = tempfile.TemporaryDirectory(prefix='hardora-image-controls-', dir=temporary_parent)
        self.addCleanup(self.directory.cleanup)
        self.root = pathlib.Path(self.directory.name)
        for name in ['scripts/check-canonical-assets.py', 'PUBLICATION_MANIFEST.json',
                     'frontend/tests/visual/expectations.json']:
            target = self.root / name
            target.parent.mkdir(parents=True, exist_ok=True)
            shutil.copyfile(SOURCE / name, target)
        self.ledger_path = self.root / 'frontend/tests/visual/expectations.json'
        self.ledger = json.loads(self.ledger_path.read_text())
        self.canonical = self.root / self.ledger['images'][0]['path']
        self.historical = pathlib.Path(str(self.canonical).replace('hardora-canonical-v1', 'hardora-publication').replace('-linux.png', '-win32.png'))
        for row in self.ledger['images']:
            for name in [row['path'], row['path'].replace('hardora-canonical-v1', 'hardora-publication').replace('-linux.png', '-win32.png')]:
                target = self.root / name
                target.parent.mkdir(parents=True, exist_ok=True)
                shutil.copyfile(SOURCE / name, target)

    def verify(self, valid):
        result = subprocess.run([sys.executable, str(self.root / 'scripts/check-canonical-assets.py')], capture_output=True, text=True)
        self.assertEqual(result.returncode == 0, valid, result.stdout + result.stderr)

    def test_intact_set_passes(self):
        self.verify(True)

    def test_changed_canonical_fails(self):
        self.canonical.write_bytes(b'changed')
        self.verify(False)

    def test_missing_canonical_fails(self):
        self.canonical.unlink()
        self.verify(False)

    def test_extra_canonical_fails(self):
        self.canonical.with_name('unexpected-linux.png').write_bytes(b'extra')
        self.verify(False)

    def test_changed_historical_fails(self):
        self.historical.write_bytes(b'changed')
        self.verify(False)

    def test_missing_historical_fails(self):
        self.historical.unlink()
        self.verify(False)

    def test_duplicate_ledger_entry_fails(self):
        self.ledger['images'][-1] = self.ledger['images'][0]
        self.ledger_path.write_text(json.dumps(self.ledger))
        self.verify(False)


if __name__ == '__main__':
    unittest.main()
