"""Offline diagnostic controls for #520. Prepared by OpenAI Codex."""

from pathlib import Path
import runpy
import sqlite3
import tempfile
import unittest
from unittest.mock import patch


diagnostic = runpy.run_path(str(Path(__file__).with_name("linux-520.py")))
rehearse = diagnostic["rehearse"]


class RehearsalTests(unittest.TestCase):
    def setUp(self):
        tmp = tempfile.TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.root = Path(tmp.name)
        (self.root/"keys").mkdir()
        (self.root/"pub").mkdir()
        (self.root/"pub/RCDS.Web.dll").write_bytes(b"fixture")
        db = sqlite3.connect(self.root/"state.db")
        db.execute("CREATE TABLE __EFMigrationsHistory (id TEXT)")
        db.close()
        self.folders = []
        self.lines = []

    def run_fixture(self, mutate=None):
        def launch(folder, env, log):
            self.assertEqual(b"fixture", (folder/"RCDS.Web.dll").read_bytes())
            self.assertEqual("None", env["RCDS__DataAccess__Provider"])
            self.assertNotIn("ConnectionStrings__ApplicationDatabase", env)
            self.folders.append(folder.name)
            if len(self.folders) == 1:
                (self.root/"keys/key-test.xml").write_text("<EncryptedData/>")
            elif mutate:
                mutate()
            return (5000 if len(self.folders) == 2 else 1000, 3, 0.1, 100)

        with patch.dict(rehearse.__globals__, launch=launch), patch("os.getloadavg", return_value=(1,), create=True):
            rehearse(self.root, {"ConnectionStrings__ApplicationDatabase": "fixture"}, None,
                     lambda *args: self.lines.append(args))

    def test_balanced_pair_order_and_outlier(self):
        self.run_fixture()
        self.assertEqual(["pub", "pub", "restored-0", "restored-1", "pub", "pub",
                          "restored-2", "restored-3", "pub", "pub", "restored-4"], self.folders)
        self.assertIn(("normal", "cold samples above twice median (1-based)", [1]), self.lines)

    def test_changed_key_stops_rehearsal(self):
        with self.assertRaisesRegex(RuntimeError, "state changed"):
            self.run_fixture(lambda: (self.root/"keys/key-test.xml").unlink())

    def test_damaged_archive_stops_before_restore(self):
        with self.assertRaisesRegex(RuntimeError, "archive changed"):
            self.run_fixture(lambda: (self.root/"release.zip").write_bytes(b"broken"))

    def test_watcher_comparison_preserves_first_failure_and_scopes_polling(self):
        compare = diagnostic["tests"]
        modes = []

        class Runner:
            pid = 123

            def __init__(self, args, *, env, stdout, **kwargs):
                modes.append(env.get("DOTNET_USE_POLLING_FILE_WATCHER"))
                self.returncode = 2 if len(modes) == 1 else 0
                stdout.write(b"inotify failure" if self.returncode else
                             b"total: 1\nfailed: 0\nsucceeded: 1\nskipped: 0\n")

            def poll(self):
                return self.returncode

        settings = {}
        with patch.dict(compare.__globals__, snapshot=lambda *args: (0, 0, 0), sleep=lambda _: None), \
                patch("subprocess.Popen", Runner):
            failures = compare(self.root, settings, self.root, lambda *args: self.lines.append(args))
        self.assertEqual(1, failures)
        self.assertEqual([None, "1", "1", None], modes)
        self.assertEqual({}, settings)
        self.assertEqual(b"inotify failure", (self.root/"tests-1.log").read_bytes())
