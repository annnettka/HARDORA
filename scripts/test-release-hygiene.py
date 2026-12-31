"""Exercise the real packaged-file checker with isolated synthetic inputs."""
import json
import pathlib
import shutil
import subprocess
import tempfile
import unittest

CHECKER = pathlib.Path(__file__).resolve().parent / 'check-release.mjs'


class ReleaseHygieneTests(unittest.TestCase):
    def check(self, extra=None, config=None):
        with tempfile.TemporaryDirectory(prefix='hardora-package-control-') as folder:
            root = pathlib.Path(folder)
            (root / 'api').mkdir()
            (root / 'api/fixture.dll').write_bytes(b'synthetic, never executed')
            if extra:
                (root / 'api' / extra).write_text('synthetic debug/source fixture')
            if config is not None:
                (root / 'api/appsettings.json').write_text(json.dumps(config))
            return subprocess.run([shutil.which('node'), str(CHECKER), str(root)], capture_output=True).returncode

    def test_clean_package_passes(self):
        self.assertEqual(self.check(config={'Jwt': {'Key': ''}, 'ConnectionStrings': {'DefaultConnection': ''}}), 0)

    def test_debug_and_source_files_fail(self):
        for name in ['fixture.pdb', 'fixture.PDB', 'app.js.map', 'source.cs', 'component.vue', 'types.ts']:
            with self.subTest(name=name):
                self.assertNotEqual(self.check(extra=name), 0)

    def test_support_bot_secret_fails(self):
        self.assertNotEqual(self.check(config={'TelegramChat': {'BotToken': 'synthetic-not-a-token'}}), 0)

    def test_plaintext_admin_secret_fails(self):
        self.assertNotEqual(self.check(config={'AdminAuth': {'Password': 'synthetic-not-a-credential'}}), 0)

    def test_nondefault_connection_secret_fails(self):
        self.assertNotEqual(self.check(config={'ConnectionStrings': {'Secondary': 'synthetic-not-a-connection'}}), 0)


if __name__ == '__main__':
    unittest.main()
