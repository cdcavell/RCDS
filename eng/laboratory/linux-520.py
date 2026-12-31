"""Local Linux diagnostics for #520. Prepared by OpenAI Codex. No deployment."""

import hashlib
from contextlib import closing
import http.client
import os
from pathlib import Path
import platform
import re
import secrets
import socket
import sqlite3
from statistics import median
import subprocess as sp
import sys
import tempfile
from time import monotonic, sleep
import zipfile


def require(ok, message):
    if not ok:
        raise RuntimeError(message)


def digest(path):
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest()


def tree(directory):
    return {str(p.relative_to(directory)): digest(p)
            for p in sorted(directory.rglob("*")) if p.is_file()}


def descriptors(pid):
    # Count visible descriptor references, not distinct underlying kernel objects.
    entries = list(Path(f"/proc/{pid}/fd").iterdir())
    watchers = 0
    for entry in entries:
        try:
            watchers += "inotify" in os.readlink(entry)
        except FileNotFoundError:
            pass
    return len(entries), watchers


def snapshot(group=None):
    fds = watchers = hosts = 0
    for proc in Path("/proc").glob("[0-9]*"):
        try:
            if proc.stat().st_uid != os.getuid():
                continue
            if group is not None and os.getpgid(int(proc.name)) != group:
                continue
            count, instances = descriptors(proc.name)
            fds += count
            watchers += instances
            hosts += b"RCDS.Web.Tests" in (proc / "cmdline").read_bytes()
        except (ProcessLookupError, FileNotFoundError, PermissionError):
            continue
    return fds, watchers, hosts


def tests(repo, env, out, say):
    failures = 0
    for index, mode in enumerate(("default", "polling", "polling", "default"), 1):
        settings = env.copy()
        if mode == "polling":
            settings["DOTNET_USE_POLLING_FILE_WATCHER"] = "1"
        before = snapshot()
        peak = (0, 0, 0)
        path = out / f"tests-{index}.log"
        with path.open("wb") as log:
            process = sp.Popen(["dotnet", "test", "--solution", "RCDS.slnx", "-c", "Release",
                                "--no-build"], cwd=repo, env=settings, start_new_session=True,
                               stdout=log, stderr=sp.STDOUT)
            while process.poll() is None:
                peak = tuple(map(max, peak, snapshot(process.pid)))
                sleep(.25)
        sleep(1)
        remaining = snapshot(process.pid)
        raw = path.read_text(errors="replace")
        counts = dict(re.findall(r"(?m)^\s*(total|failed|succeeded|skipped):\s*(\d+)", raw))
        watcher_error = "inotify" in raw.lower() or "file descriptors" in raw.lower()
        say(index, mode, "exit", process.returncode, counts, "watcher diagnostic", watcher_error,
            "user before/after", before, snapshot(), "group peak/after", peak, remaining)
        failures += bool(process.returncode or remaining[2] or counts.get("failed") != "0"
                         or counts.get("skipped") != "0" or not int(counts.get("succeeded", 0)))
    return failures


def request(port, path):
    connection = http.client.HTTPConnection("127.0.0.1", port, timeout=15)
    try:
        connection.request("GET", path, headers={"Host": "lab.example",
                           "X-Forwarded-For": "192.0.2.8", "X-Forwarded-Proto": "https"})
        response = connection.getresponse()
        data = response.read()
        require(response.status == 200, f"HTTP {response.status}")
        return data
    finally:
        connection.close()


def launch(folder, env, log):
    with socket.socket() as sock:
        sock.bind(("127.0.0.1", 0))
        port = sock.getsockname()[1]
    route = "/Laboratory/Rcds007?reading=1&zero=0&compare=5&clock=1"
    start = monotonic()
    worker = sp.Popen(["dotnet", "RCDS.Web.dll", "--urls", f"http://127.0.0.1:{port}"],
                      env=env, cwd=folder, stdout=log, stderr=sp.STDOUT)
    try:
        while True:
            require(worker.poll() is None and monotonic()-start < 40, "startup failed")
            with socket.socket() as probe:
                if probe.connect_ex(("127.0.0.1", port)) == 0:
                    break
            sleep(.025)
        page = request(port, route)
        cold = 1000*(monotonic()-start)
        require(b"1/2 (O2/O5)" in page, "unexpected fixture")
        warm = []
        for _ in range(10):
            t = monotonic()
            body = request(port, route)
            warm.append(1000*(monotonic()-t))
            require(body == page, "replay mismatch")
        for endpoint in ("live", "ready"):
            require(request(port, "/health/"+endpoint) == b"Healthy", "unhealthy")
        proc = Path(f"/proc/{worker.pid}")
        ticks = (proc / "stat").read_text().split()
        cpu = (int(ticks[13])+int(ticks[14])) / os.sysconf("SC_CLK_TCK")
        rss = int(re.search(r"VmHWM:\s+(\d+)", (proc / "status").read_text())[1])
        return cold, median(warm), cpu, rss
    finally:
        if worker.poll() is None:
            worker.terminate()
        try:
            worker.wait(timeout=15)
        except sp.TimeoutExpired:
            worker.kill()
            worker.wait()
            raise
        require(worker.returncode in (0, 143), "worker shutdown failed")


def rehearse(root, env, log, say):
    pub, keys, db = root/"pub", root/"keys", root/"state.db"
    manifest = tree(pub)
    archive = root/"release.zip"
    with zipfile.ZipFile(archive, "w", zipfile.ZIP_DEFLATED) as package:
        for name in manifest:
            package.write(pub/name, name)
    stamp = digest(archive)
    say("SHA256 zip", stamp, "DLL", manifest["RCDS.Web.dll"])
    original = digest(db)
    require(not (root/"state.db-wal").exists(), "uncheckpointed fixture")
    env.update(DOTNET_ENVIRONMENT="Production", ASPNETCORE_ENVIRONMENT="Production",
               AllowedHosts="lab.example", RCDS__ForwardedHeaders__SingleProxyHost="lab.example",
               RCDS__ForwardedHeaders__KnownProxies__0="127.0.0.1",
               RCDS__ForwardedHeaders__RequireHeaderSymmetry="true",
               RCDS__ForwardedHeaders__ClearKnownNetworksAndProxies="true",
               RCDS__LaboratoryTrial="true", RCDS__DataAccess__Provider="None",
               RCDS__DataAccess__Auditing__Enabled="false")
    del env["ConnectionStrings__ApplicationDatabase"]
    launch(pub, env, log)  # Predeclared unmeasured ring initialization.
    ring = tree(keys)
    require(ring and all(b"EncryptedData" in p.read_bytes() for p in keys.glob("key-*.xml"))
            and any(keys.glob("key-*.xml")), "missing encrypted keys")
    rows = {"normal": [], "restored": []}
    for index in range(5):
        for mode in (list(rows) if index % 2 == 0 else list(reversed(rows))):
            folder, restore = pub, 0
            if mode == "restored":
                folder = root/f"restored-{index}"
                require(digest(archive) == stamp, "archive changed")
                start = monotonic()
                with zipfile.ZipFile(archive) as package:
                    package.extractall(folder)
                restore = 1000*(monotonic()-start)
            require(tree(folder) == manifest, "package mismatch")
            load = os.getloadavg()[0]
            values = launch(folder, env, log)
            require(tree(keys) == ring and digest(db) == original and
                    not (root/"state.db-wal").exists(), "state changed")
            row = (restore, *values, load)
            rows[mode].append(row)
            say(mode, index+1, *(round(v, 3) for v in row))
    with closing(sqlite3.connect(db.as_uri()+"?mode=ro", uri=True)) as connection:
        require(connection.execute("pragma integrity_check").fetchall() == [("ok",)], "integrity")
        say("SQLite intact, migrations", connection.execute(
            "select count(*) from __EFMigrationsHistory").fetchone()[0], "encrypted ring unchanged")
    for mode, samples in rows.items():
        say(mode, "min/median/max", [tuple(round(f(col), 3) for f in (min, median, max))
                                   for col in zip(*samples)])
        typical = median(row[1] for row in samples)
        say(mode, "cold samples above twice median (1-based)",
            [i for i, row in enumerate(samples, 1) if row[1] > 2*typical])


def main():
    require(platform.system() == "Linux" and os.getuid() != 0, "Use regular Ubuntu user")
    import resource
    os.umask(0o077)
    home = Path.home()
    source = Path(sys.argv[1]).resolve() if len(sys.argv) > 1 else home/"GitHub/RCDS"
    env = {"HOME": str(home), "PATH": f"{home}/.dotnet:{home}/.dotnet/tools:/usr/bin:/bin",
           "DOTNET_ROOT": str(home/".dotnet"), "DOTNET_CLI_TELEMETRY_OPTOUT": "1", "LANG": "C.UTF-8"}
    out = Path(tempfile.mkdtemp(prefix="rcds520-report-", dir=home))
    print(out/"report.txt", flush=True)
    with tempfile.TemporaryDirectory(prefix=".rcds520-", dir=home) as tmp, (
            out/"private.log").open("wb") as log, (out/"report.txt").open("w") as report:
        root = Path(tmp)
        repo = root/"src"

        def say(*args):
            print(*args, flush=True)
            print(*args, file=report, flush=True)

        def run(*args, cwd=repo):
            sp.run(args, cwd=cwd, env=env, stdout=log, stderr=sp.STDOUT, check=True)

        run("git", "clone", "--no-local", str(source), str(repo), cwd=root)
        if len(sys.argv) > 2:
            require(re.fullmatch("[0-9a-f]{40}", sys.argv[2]), "expected full commit ID")
            run("git", "checkout", "--detach", sys.argv[2])
        run("git", "remote", "set-url", "origin", "https://github.com/cdcavell/RCDS.git")
        require(not sp.check_output(["git", "status", "--porcelain"], cwd=repo), "dirty snapshot")
        say("clean", sp.check_output(["git", "rev-parse", "HEAD"], cwd=repo, text=True).strip(),
            platform.release(), "SDK", sp.check_output(["dotnet", "--version"], cwd=repo,
            env=env, text=True).strip(), "CPU affinity", len(os.sched_getaffinity(0)),
            "nofile", resource.getrlimit(resource.RLIMIT_NOFILE))
        for limit in sorted(Path("/proc/sys/fs/inotify").iterdir()):
            say(limit.name, limit.read_text().strip())
        run("dotnet", "restore", "RCDS.slnx", "--locked-mode")
        run("dotnet", "build", "RCDS.slnx", "-c", "Release", "--no-restore", "-warnaserror", "-m:2")
        say("Runner defaults, no parallelism override. Tuples: descriptors, inotify refs, Web command lines")
        failures = tests(repo, env, out, say)
        run("dotnet", "publish", "src/RCDS.Web", "-c", "Release", "--no-build",
            "--self-contained", "false", "-p:UseAppHost=false", "-o", root/"pub")
        (root/"keys").mkdir()
        env.update(ConnectionStrings__ApplicationDatabase=f"Data Source={root}/state.db;Pooling=False",
                   RCDS__DataProtection__KeyRingPath=str(root/"keys"),
                   Serilog__WriteTo__1__Args__path=str(root/"app-.log"), DOTNET_ENVIRONMENT="Development",
                   ASPNETCORE_ENVIRONMENT="Development")
        run("dotnet", "ef", "database", "update", "--project", "src/RCDS.Infrastructure",
            "--startup-project", "src/RCDS.Web", "--context", "ApplicationDbContext",
            "--configuration", "Release", "--no-build")
        env.update(RCDS__DataProtection__KeyEncryptionCertificatePassword=secrets.token_hex(32),
                   RCDS__DataProtection__KeyEncryptionCertificatePath=str(root/"test.pfx"))
        run("openssl", "req", "-x509", "-newkey", "rsa:2048", "-nodes", "-days", "1",
            "-subj", "/CN=offline.invalid", "-keyout", root/"test.key", "-out", root/"test.crt")
        run("openssl", "pkcs12", "-export", "-inkey", root/"test.key", "-in", root/"test.crt",
            "-out", root/"test.pfx", "-passout", "env:RCDS__DataProtection__KeyEncryptionCertificatePassword")
        say("extract ms, cold ms, warm median ms, worker CPU s, peak KiB, 1m load")
        rehearse(root, env, log, say)
        say("Completed launches, failing test runs", failures)
        require(not failures, "Review failed runs. Do not retry automatically.")


if __name__ == "__main__":
    main()
