"""Check static delivery of the published RCDS-007 browser client and measure its speed (issue #390).

Test tooling, not engine code and not a deployment: it serves the published client next to the project site on the loopback
address of this computer, uses the page as a reader does and calculates nothing about RCDS. What a public host sends can
only be seen on that host. See "Startup, edits and static delivery" in docs/software-laboratory.md.
"""

import argparse
import base64
import contextlib
import functools
import hashlib
import http.server
import importlib.metadata
import json
import os
import platform
import re
import statistics
import sys
import threading
import time
from pathlib import Path
from urllib.parse import unquote, urlsplit

from playwright.sync_api import sync_playwright

import parity
import preview

ENCODINGS = {"plain": None, "gzip": ".gz", "br": ".br"}
REVALIDATE = "no-cache"
TEN_MINUTES = "max-age=600"

# Chromium settings of #369 and #370: 5 Mbps down, 1 Mbps up, 100 ms latency and a CPU slowed down four times.
NETWORK = {"offline": False, "latency": 100, "downloadThroughput": 5_000_000 / 8, "uploadThroughput": 1_000_000 / 8}
CPU_SLOWDOWN = 4
PROFILES = {"limited": "chromium", "chromium": "chromium", "firefox": "firefox"}
BUDGETS = {"cold": 10_000, "edit": 500}
RUNS = 5
# "edit" is the first valid edit after loading, which is slower than the "later" ones.
PHASES = ["cold", "query", "reload", "edit", "later", "invalid", "recovery"]
EDITS = ["target", "clock-2", "non-recurrence"]

# Runs before the page's own scripts. Notes when the form can be used and when a result is there, each after the next frame.
WATCH_STARTUP = r"""() => {
    window.startupTimes = {};
    const signs = {
        usable: () => document.getElementById('client-status')?.textContent.includes('ready'),
        result: () => document.getElementById('result-title'),
    };
    new MutationObserver(() => {
        for (const [name, sign] of Object.entries(signs)) {
            if (name in startupTimes || !sign()) continue;
            startupTimes[name] = null;
            requestAnimationFrame(() => setTimeout(() => { startupTimes[name] = performance.now(); }));
        }
    }).observe(document, { childList: true, subtree: true, characterData: true });
}"""

READ_STARTUP = r"""async name => {
    const deadline = performance.now() + 30000;
    while (!startupTimes[name]) {
        if (performance.now() >= deadline) throw new Error('Missing startup milestone: ' + name);
        await new Promise(resolve => setTimeout(resolve, 20));
    }
    return startupTimes[name];
}"""

# From the click to the first frame with the new content and the focus on it. The fields are filled in before.
SUBMIT = r"""async selector => {
    const old = document.querySelector(selector);
    const start = performance.now();
    document.querySelector('button[type=submit]').click();
    for (;;) {
        await new Promise(resolve => requestAnimationFrame(() => setTimeout(resolve)));
        const shown = document.querySelector(selector);
        if (shown && shown !== old && shown === document.activeElement) return performance.now() - start;
        if (performance.now() - start > 30000) throw new Error('No new content after 30 s');
    }
}"""

# The browser decodes the body, so the hash is that of the file it would use.
FETCH_FILES = r"""names => Promise.all(names.map(async name => {
    const response = await fetch(name, { cache: 'no-store' });
    const hash = await crypto.subtle.digest('SHA-256', await response.arrayBuffer());
    return [name, response.status, response.headers.get('Content-Encoding') ?? 'plain', response.headers.get('Content-Type'),
        response.headers.get('Vary'), btoa(String.fromCharCode(...new Uint8Array(hash)))];
}))"""

MIME = {
    ".css": "text/css", ".dat": "application/octet-stream", ".html": "text/html; charset=utf-8", ".js": "text/javascript",
    ".wasm": "application/wasm",
}


class StaticServer(parity.PreviewServer):
    """The client and the site below /RCDS/, with exact file names on every operating system and no fallback page."""

    daemon_threads = True

    def __init__(self, client: Path, site: Path, port: int = 0) -> None:
        super().__init__(("127.0.0.1", port), Handler)
        self.client = client / preview.CLIENT_PATH
        self.site = site
        self.encoding = "plain"
        self.cache = REVALIDATE
        # File of the client to "blocked", "missing", "truncated" or other bytes.
        self.faults: dict[str, str | bytes] = {}
        self.log: list[dict] = []

    @property
    def origin(self) -> str:
        return f"http://127.0.0.1:{self.server_port}"

    @property
    def address(self) -> str:
        return f"{self.origin}/{preview.CLIENT_PATH}"

    def find(self, path: str) -> Path | None:
        """The file or folder of a path. Compares names itself, because Windows would accept another case."""
        for prefix, folder in ((f"/{preview.CLIENT_PATH}", self.client), ("/RCDS/", self.site)):
            if (path + "/").startswith(prefix):
                for part in path[len(prefix):].split("/"):
                    if part and (not folder.is_dir() or part not in os.listdir(folder)):
                        return None
                    folder /= part
                return folder
        return None

    def take_log(self) -> list[dict]:
        entries, self.log = self.log, []
        return entries


class Handler(preview.Handler):
    # Windows may associate .dat with an installed application.
    extensions_map = {**preview.Handler.extensions_map, ".dat": "application/octet-stream"}
    protocol_version = "HTTP/1.1"
    disable_nagle_algorithm = True
    server: StaticServer

    def handle(self) -> None:
        # A browser can cancel a keep-alive connection while the server awaits the next request.
        with contextlib.suppress(ConnectionAbortedError, ConnectionResetError):
            super().handle()

    def log_message(self, *arguments) -> None:
        pass

    def end_headers(self) -> None:
        # Not the preview's: caching is what is tested here.
        http.server.BaseHTTPRequestHandler.end_headers(self)

    def do_HEAD(self) -> None:
        self.send_error(405)

    def do_GET(self) -> None:
        url = urlsplit(self.path)
        path = unquote(url.path)
        self.entry = {"path": path, "query": url.query, "referrer": self.headers.get("Referer"), "status": 0, "encoding": "", "bytes": 0}
        self.server.log.append(self.entry)
        file = self.server.find(path)
        if file and file.is_dir():
            if not path.endswith("/"):
                self.reply(301, b"", {"Location": url.path + "/" + (f"?{url.query}" if url.query else "")})
                return
            file /= "index.html"
        fault = self.server.faults.get(path.removeprefix(f"/{preview.CLIENT_PATH}")) if file else None
        if fault == "blocked":
            self.close_connection = True
            return
        if fault == "missing" or file is None or not file.is_file():
            missing = self.server.site / "404.html"
            self.reply(404, missing.read_bytes(), {"Content-Type": self.guess_type(missing)})
            return

        headers = {"Content-Type": self.guess_type(file), "Cache-Control": self.server.cache, "Vary": "Accept-Encoding"}
        suffix = ENCODINGS[self.server.encoding]
        encoded = file.with_name(file.name + suffix) if suffix else file
        if isinstance(fault, bytes):
            body = fault
        elif suffix and encoded.is_file() and self.server.encoding in re.split(r"[,;\s]+", self.headers.get("Accept-Encoding", "")):
            body = encoded.read_bytes()
            headers["Content-Encoding"] = self.server.encoding
        else:
            body = file.read_bytes()
        headers["ETag"] = f'"{hashlib.sha256(body).hexdigest()[:32]}"'
        if self.headers.get("If-None-Match") == headers["ETag"]:
            self.reply(304, None, headers)
        else:
            self.reply(200, body, headers, truncated=fault == "truncated")

    def reply(self, status: int, body: bytes | None, headers: dict[str, str], *, truncated: bool = False) -> None:
        self.send_response(status)
        for name, value in headers.items():
            self.send_header(name, value)
        if body is not None:
            self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        sent = (body or b"")[: len(body or b"") // 2 if truncated else None]
        self.entry.update(status=status, encoding=headers.get("Content-Encoding", "plain"), bytes=len(sent))
        # The browser closes connections it no longer needs.
        with contextlib.suppress(ConnectionError):
            self.wfile.write(sent)
        if truncated:
            self.close_connection = True


@contextlib.contextmanager
def serve(client: Path, site: Path):
    with StaticServer(client, site) as server:
        threading.Thread(target=server.serve_forever, daemon=True).start()
        yield server
        server.shutdown()


def ready(page) -> None:
    page.locator("#client-status", has_text="ready").wait_for()


def published(server: StaticServer) -> dict[str, Path]:
    files = {path.relative_to(server.client).as_posix(): path for path in sorted(server.client.rglob("*")) if path.is_file()}
    return {name: path for name, path in files.items() if path.suffix not in (".br", ".gz")}


class Cases:
    """The expected content of #388, for the client only."""

    def __init__(self, version: str) -> None:
        fixtures = json.loads(parity.CASES.read_text(encoding="utf-8"))
        self.by_id = {case["id"]: parity.expected_view(case, fixtures["recordHeader"], version) for case in fixtures["cases"]}
        self.queries = {case["id"]: case["query"] for case in fixtures["cases"]}

    def differences(self, page, case_id: str) -> list[str]:
        return parity.check_view("client", page.evaluate(parity.SNAPSHOT), self.by_id[case_id])


def read_version(browser, server: StaticServer) -> str:
    page = browser.new_page()
    page.goto(server.address + "?reading=1&zero=0&compare=5&clock=1")
    ready(page)
    version = page.locator("#repro").input_value().rsplit(" ", 1)[1]
    page.close()
    if not version.endswith("+" + parity.git("rev-parse", "HEAD")):
        raise RuntimeError("The client version differs from the checkout. Publish the Release client again.")
    return version


# Checks ---------------------------------------------------------------------------------------------------------------


class Checks:
    def __init__(self) -> None:
        self.rows: list[tuple[str, str, str, list[str]]] = []

    def add(self, browser: str, group: str, check: str, found: list[str]) -> None:
        self.rows.append((browser, group, check, found))
        if found:
            print(f"FAILED {browser} {group}: {check}", *found, sep="\n    ", flush=True)

    @property
    def failures(self) -> int:
        return sum(bool(row[3]) for row in self.rows)


def check_log(server: StaticServer, requested: list[str]) -> list[str]:
    """No other host, no referrer, and the query only on the page itself."""
    found = [f"unexpected host: {url}" for url in requested if not url.startswith((server.origin + "/", "data:", "blob:"))]
    for entry in server.take_log():
        # The site home has its own policy. Exempt only requests from that page.
        if entry["referrer"] and entry["referrer"] != server.origin + "/RCDS/":
            found.append(f"referrer {entry['referrer']} sent with {entry['path']}")
        if entry["query"] and entry["path"].rstrip("/") != "/" + preview.CLIENT_PATH.rstrip("/"):
            found.append(f"query sent with {entry['path']}")
    return found


def check_files(page, server: StaticServer, name: str, checks: Checks) -> None:
    files = published(server)
    for encoding, suffix in ENCODINGS.items():
        server.encoding = encoding
        found = []
        for file, status, sent, mime, vary, digest in page.evaluate(FETCH_FILES, list(files)):
            path = files[file]
            expected = base64.b64encode(hashlib.sha256(path.read_bytes()).digest()).decode()
            if suffix and not path.with_name(path.name + suffix).is_file():
                found.append(f"{file} has no {suffix} file")
            found += parity.differences(file, [status, sent, mime, vary, digest], [200, encoding, MIME[path.suffix], "Accept-Encoding", expected])
        checks.add(name, "files", f"{len(files)} files as {encoding}: status, encoding, type and decoded content", found)
    server.encoding = "br"


def check_paths(page, server: StaticServer, name: str, cases: Cases, checks: Checks) -> None:
    query = cases.queries["clock-2"]
    page.goto(server.address.rstrip("/") + query)
    ready(page)
    checks.add(name, "paths", "address without the last slash keeps its query", parity.differences("address", page.url, server.address + query) + cases.differences(page, "clock-2"))
    page.reload()
    ready(page)
    checks.add(name, "paths", "refresh keeps query and result", parity.differences("address", page.url, server.address + query) + cases.differences(page, "clock-2"))
    page.goto(server.origin + "/RCDS/")
    home = page.title()
    page.go_back()
    ready(page)
    checks.add(name, "paths", "site home and Back to the result", cases.differences(page, "clock-2") + ([] if home and "relational clock" not in home else [f"title {home!r}"]))
    for title, path, status in (
        ("another page of the site", "/RCDS/changelog.html", 200),
        ("client path in another case", "/RCDS/laboratory/rcds007/", 404),
        ("missing file of the client", f"/{preview.CLIENT_PATH}missing.js", 404),
        ("path below the client", f"/{preview.CLIENT_PATH}reading/1", 404),
        ("folder above the client", "/RCDS/Laboratory/", 404),
        ("missing page of the site", "/RCDS/missing.html", 404),
        ("framework file in another case", f"/{preview.CLIENT_PATH}_framework/rcds.core.wasm", 404),
    ):
        response = page.request.get(server.origin + path)
        found = parity.differences("status", response.status, status)
        if "RCDS browser laboratory" in response.text():
            found.append("the client was sent instead")
        checks.add(name, "paths", f"{title}: {status}", found)


def check_reuse(browser, server: StaticServer, name: str, checks: Checks) -> None:
    for cache in (REVALIDATE, TEN_MINUTES):
        server.cache = cache
        context = browser.new_context()
        page = context.new_page()
        requested: list[str] = []
        page.on("request", lambda request: requested.append(request.url))
        server.take_log()
        page.goto(server.address)
        ready(page)
        found = check_log(server, requested)
        requested.clear()
        page.reload()
        ready(page)
        again = [entry["path"] for entry in server.log if entry["status"] == 200]
        checks.add(name, "cache", f"reload with {cache} sends no file twice", again + found + check_log(server, requested))
        context.close()
    server.cache = REVALIDATE


def older_release(server: StaticServer) -> dict[str, bytes]:
    """Stand-in for an earlier release: a working RCDS.Core file with other bytes, and the loader that names its hash."""
    core, loader = "_framework/RCDS.Core.wasm", "_framework/dotnet.js"
    current = (server.client / core).read_bytes()
    # An empty custom section, which WebAssembly ignores.
    old = current + b"\x00\x06\x05older"
    digest = lambda content: base64.b64encode(hashlib.sha256(content).digest())  # noqa: E731
    script = (server.client / loader).read_bytes()
    if script.count(digest(current)) != 1:
        raise RuntimeError(f"{loader} does not name the hash of {core}")
    return {core: old, loader: script.replace(digest(current), digest(old))}


HELP = "[role=region][aria-label=Commands]"


def failed_view(page, message: str) -> list[str]:
    """What a failed start must look like: help and a message, but no form and no result."""
    page.locator(message).wait_for()
    # Long enough for anything that would still appear.
    page.wait_for_timeout(300)
    found = [] if page.locator(HELP).is_visible() and page.locator(HELP).inner_text().count("dotnet") == 2 else ["no instructions"]
    found += [f"{selector} is shown" for selector in ("form", "#result-title", "#repro", "#client-status") if page.locator(selector).count()]
    others = {"#startup-status", "#blazor-error-ui"} - {message}
    return found + [f"{other} is shown too" for other in others if page.locator(other).is_visible()]


def check_faults(browser, server: StaticServer, name: str, cases: Cases, checks: Checks) -> None:
    query = cases.queries["clock-2"]

    def attempt(check: str, faults: dict, message: str | None, *, retry: str = "#startup-retry", before: dict | None = None) -> None:
        context = browser.new_context()
        context.set_default_timeout(15_000)
        page = context.new_page()
        requested: list[str] = []
        page.on("request", lambda request: requested.append(request.url))
        server.take_log()
        found = []
        try:
            if before is not None:
                server.faults = before
                page.goto(server.address)
                ready(page)
            server.faults = faults
            page.goto(server.address + query)
            found += failed_view(page, message) if message else (ready(page) or cases.differences(page, "clock-2"))
            keyboard_retry = faults.get("_framework/dotnet.js") in ("blocked", "missing")
            if keyboard_retry:
                # Keep the fault for one retry. The same document must offer another attempt.
                page.evaluate("window.retryMark = true")
                # Try again is the first tab stop on the failed startup page.
                page.keyboard.press("Tab")
                page.locator(f"{retry}:focus").wait_for()
                page.keyboard.press("Enter")
                page.locator("#blazor-error-ui [role=status]", has_text="Refresh failed").wait_for()
                found += parity.differences("same document", page.evaluate("window.retryMark === true"), True)
                found += parity.differences("focus on the button", page.locator(f"{retry}:focus").count(), 1)
                found += parity.differences("retry enabled", page.locator(retry).is_enabled(), True)
                found += failed_view(page, message)
            server.faults = {}
            if message:
                if keyboard_retry:
                    # A locator click would move focus back and hide a regression.
                    page.keyboard.press("Space")
                elif retry:
                    page.locator(retry).click()
                else:
                    page.reload()
                ready(page)
                found += cases.differences(page, "clock-2")
        except Exception as error:  # noqa: BLE001
            found.append(f"{type(error).__name__}: {str(error).splitlines()[0]}")
        finally:
            server.faults = {}
        checks.add(name, "failure and retry", check, found + check_log(server, requested))
        context.close()

    alert, loading = "#blazor-error-ui", "#startup-status"
    scripts = ["_framework/blazor.webassembly.js", "_framework/dotnet.js", "_framework/dotnet.native.js", "_framework/dotnet.runtime.js"]
    hashed = ["_framework/dotnet.native.wasm", "_framework/RCDS.Core.wasm", "_framework/icudt_EFIGS.dat"]
    for file in scripts + hashed:
        for fault in ("blocked", "missing", "truncated"):
            attempt(f"{fault} {file}", {file: fault}, alert)
    for file in hashed:
        altered = bytearray((server.client / file).read_bytes())
        altered[len(altered) // 2] ^= 1
        attempt(f"one changed bit in {file}", {file: bytes(altered)}, alert)
    for fault in ("blocked", "missing", "truncated"):
        attempt(f"{fault} js/startup.js: loading message stays, reload recovers", {"js/startup.js": fault}, loading, retry="")
        attempt(f"{fault} css/app.css: result still correct", {"css/app.css": fault}, None)
    attempt("every file of _framework missing", {file: "missing" for file in published(server) if file.startswith("_framework/")}, alert)

    old = older_release(server)
    loader = {name: content for name, content in old.items() if name.endswith("dotnet.js")}
    attempt("stale loader from the server with new files", loader, alert)
    for cache in (REVALIDATE, TEN_MINUTES):
        server.cache = cache
        # With files the browser may reuse without asking, the first start after an update can fail. Try again must then help.
        attempt(f"older release in the browser cache, {cache}", {}, alert if cache == TEN_MINUTES else None, before=old)
    server.cache = REVALIDATE


def run_checks(playwright, server: StaticServer, names: list[str], report: list[str]) -> int:
    checks = Checks()
    server.encoding = "br"
    for name in names:
        browser = getattr(playwright, name).launch()
        version = read_version(browser, server)
        cases = Cases(version)
        report.append(f"- {name} {browser.version}, RCDS.Core `{version}`")
        context = browser.new_context()
        page = context.new_page()
        requested: list[str] = []
        page.on("request", lambda request: requested.append(request.url))
        server.take_log()
        page.goto(server.address)
        ready(page)
        check_files(page, server, name, checks)
        check_paths(page, server, name, cases, checks)
        checks.add(name, "privacy", "own host only, no client referrer, query only with the page", check_log(server, requested))
        context.close()
        check_reuse(browser, server, name, checks)
        check_faults(browser, server, name, cases, checks)
        browser.close()
    report += ["", "| Browser | Group | Check | Outcome |", "| --- | --- | --- | --- |"]
    report += [f"| {browser} | {group} | {check} | {'FAILED' if found else 'pass'} |" for browser, group, check, found in checks.rows]
    if checks.failures:
        report += ["", "```text", *(f"{row[:3]}: {finding}" for row in checks.rows for finding in row[3]), "```"]
    print(f"{len(checks.rows)} checks, {checks.failures} failed")
    return checks.failures


# Measurements ---------------------------------------------------------------------------------------------------------


def one_context(browser, server: StaticServer, cases: Cases, limited: bool) -> dict:
    """One reader: cold start, then the other steps in the same context. Times in milliseconds."""
    context = browser.new_context()
    try:
        return measure_context(context, server, cases, limited)
    finally:
        context.close()


def measure_context(context, server: StaticServer, cases: Cases, limited: bool, *, direct="upper-bounds", tab=None, sample=None) -> dict:
    page = tab or context.new_page()
    page.set_default_timeout(90_000)
    page.add_init_script(f"({WATCH_STARTUP})()")
    if limited:
        session = context.new_cdp_session(page)
        session.send("Network.enable")
        session.send("Network.emulateNetworkConditions", NETWORK)
        session.send("Emulation.setCPUThrottlingRate", {"rate": CPU_SLOWDOWN})
    requested: list[str] = []
    page.on("request", lambda request: requested.append(request.url))
    server.take_log()
    if sample is None:
        sample = {}

    def loaded(phase: str, sign: str) -> None:
        ready(page)
        sample[phase] = page.evaluate(READ_STARTUP, sign)
        if found := cases.differences(page, "initial" if phase == "cold" else direct):
            raise RuntimeError("; ".join(found))
        entries = server.take_log()
        sample[phase + "Requests"] = len(entries)
        sample[phase + "Bytes"] = sum(entry["bytes"] for entry in entries)
        sample[phase + "304"] = sum(entry["status"] == 304 for entry in entries)
        sample["encodings"] = sorted(set(sample.get("encodings", [])) |
                                     {entry["encoding"] for entry in entries if entry["bytes"]})
        if phase == "cold" and (not entries or any(entry["status"] != 200 for entry in entries)):
            raise RuntimeError("Cold load did not receive fresh responses")

    def submit(case_id: str) -> float:
        for field, value in zip(parity.FIELDS[:3], cases.by_id[case_id]["inputs"]):
            page.fill("#" + field, value)
        page.select_option("#clock", cases.by_id[case_id]["inputs"][3])
        selector = "[aria-labelledby=error-summary-title]" if cases.by_id[case_id]["errors"] else "#result-title"
        taken = page.evaluate(SUBMIT, selector)
        if found := cases.differences(page, case_id):
            raise RuntimeError("; ".join(found))
        return taken

    page.goto(server.address, wait_until="commit")
    loaded("cold", "usable")
    page.goto(server.address + cases.queries[direct], wait_until="commit")
    loaded("query", "result")
    page.reload(wait_until="commit")
    loaded("reload", "usable")
    requested.clear()
    sample["edit"], *sample["later"] = [submit(case_id) for case_id in EDITS]
    sample["invalid"] = submit("reading-17")
    sample["recovery"] = submit("target")
    # The browser and server usually observe the same requests.
    sample["editRequests"] = max(len(requested), len(server.take_log()))
    return sample


def values(samples: list[dict], phase: str) -> list[float]:
    return [value for sample in samples if phase in sample for value in (sample[phase] if isinstance(sample[phase], list) else [sample[phase]])]


def run_measurements(playwright, server: StaticServer, profiles: list[str], report: list[str]) -> int:
    order = list(ENCODINGS)
    results: dict[tuple[str, str], list[dict]] = {}
    problems: list[str] = []
    # One profile and one context at a time, so that no measurement slows down another.
    for profile in profiles:
        browser = getattr(playwright, PROFILES[profile]).launch()
        cases = Cases(read_version(browser, server))
        report.append(f"- {profile}: {PROFILES[profile]} {browser.version}")
        for run in range(RUNS):
            for encoding in order[run % 3:] + order[:run % 3]:
                server.encoding = encoding
                try:
                    sample = one_context(browser, server, cases, profile == "limited")
                    if sample["encodings"] != [encoding]:
                        problems.append(f"{profile} {encoding} run {run}: sent as {sample['encodings']}")
                    if sample["editRequests"]:
                        problems.append(f"{profile} {encoding} run {run}: {sample['editRequests']} requests after edits")
                except Exception as error:  # noqa: BLE001
                    problems.append(f"{profile} {encoding} run {run}: {type(error).__name__}: {str(error).splitlines()[0]}")
                    sample = {"failed": True}
                results.setdefault((profile, encoding), []).append(sample)
                print(profile, encoding, run, *(f"{phase}={'/'.join(f'{value:.0f}' for value in values([sample], phase))}" for phase in PHASES), flush=True)
        browser.close()

    return measurement_report(results, profiles, problems, report)


def measurement_report(results, profiles, problems, report):
    order = list(ENCODINGS)
    table = sorted(results.items(), key=lambda item: (profiles.index(item[0][0]), order.index(item[0][1])))
    report += ["", "Median [range] in milliseconds.", "", "| Profile | Delivery | Cold start | Direct query | Reload | First edit | Later edits | Invalid edit | Recovery |", "| --- " * 9 + "|"]
    for (profile, encoding), samples in table:
        cells = [f"{statistics.median(found):.0f} [{min(found):.0f}–{max(found):.0f}]" if (found := values(samples, phase)) else "-" for phase in PHASES]
        report.append(f"| {profile} | {encoding} | " + " | ".join(cells) + " |")
    report += ["", "| Profile | Delivery | Failed runs | Cold over 10 s | First edits over 500 ms | Cold bytes | Reload bytes | Requests: cold, reload, five edits |", "| --- " * 8 + "|"]
    for (profile, encoding), samples in table:
        over = {phase: f"{sum(value > limit for value in values(samples, phase))}/{len(values(samples, phase))}" for phase, limit in BUDGETS.items()}
        distinct = {key: "/".join(f"{value:,.0f}" for value in sorted(set(values(samples, key)))) for key in ("coldBytes", "reloadBytes", "coldRequests", "reloadRequests", "editRequests")}
        report.append(
            f"| {profile} | {encoding} | {sum('failed' in sample for sample in samples)}/{len(samples)} | {over['cold']} | {over['edit']} "
            f"| {distinct['coldBytes']} | {distinct['reloadBytes']} | {distinct['coldRequests']}, {distinct['reloadRequests']}, {distinct['editRequests']} |"
        )
    report += ["", "Every run, in milliseconds:", "", "```text", "profile delivery run " + " ".join(PHASES)]
    for (profile, encoding), samples in results.items():
        for run, sample in enumerate(samples):
            report.append(f"{profile} {encoding} {run} " + " ".join("/".join(f"{value:.0f}" for value in values([sample], phase)) or "-" for phase in PHASES))
    report += ["", "profile delivery run observed cold/bytes,requests,304 query/bytes,requests,304 reload/bytes,requests,304 editRequests"]
    for (profile, encoding), samples in results.items():
        for run, sample in enumerate(samples):
            transfers = [" ".join(str(sample.get(phase + key, "-")) for key in ("Bytes", "Requests", "304"))
                         for phase in ("cold", "query", "reload")]
            observed = "/".join(sample.get("encodings", [])) or "-"
            report.append(f"{profile} {encoding} {run} {observed} {' | '.join(transfers)} {sample.get('editRequests', '-')}")
    report += [*problems, "```"]
    print(*problems, f"{len(problems)} problems", sep="\n")
    return len(problems)


def main() -> None:
    parser = argparse.ArgumentParser(description="Check static delivery of the published RCDS-007 browser client, or measure its speed.")
    parser.add_argument("action", choices=["check", "measure", "serve"], help="serve only keeps the server running, for a look by hand")
    parser.add_argument("--browser", action="append", choices=["chromium", "firefox"], help="for check (default: both)")
    parser.add_argument("--profile", action="append", choices=list(PROFILES), help="for measure (default: all)")
    parser.add_argument("--encoding", choices=list(ENCODINGS), default="br", help="for serve")
    parser.add_argument("--port", type=int, default=5196, help="for serve")
    parser.add_argument("--directory", type=Path, default=preview.ROOT / "artifacts" / "RCDS.WebAssembly" / "wwwroot")
    parser.add_argument("--site", type=Path, default=preview.ROOT / "artifacts" / "site", help="output of eng/site/build_site.py")
    parser.add_argument("--report", type=Path, help="write the outcome and every sample to this Markdown file")
    parser.add_argument("--candidate", type=Path, help="source checkout matching the staged files")
    arguments = parser.parse_args()
    if arguments.candidate:
        parity.use_candidate(arguments.candidate)
    if not (arguments.directory / preview.CLIENT_PATH / "index.html").is_file():
        parser.error(f"{arguments.directory} has no {preview.CLIENT_PATH}index.html; publish src/RCDS.WebAssembly first")
    if not (arguments.site / "404.html").is_file():
        parser.error(f"{arguments.site} has no 404.html; build the site first")

    if arguments.action == "serve":
        with StaticServer(arguments.directory, arguments.site, arguments.port) as server:
            server.encoding = arguments.encoding
            print(f"Open {server.address} (Ctrl+C stops the server)", flush=True)
            with contextlib.suppress(KeyboardInterrupt):
                server.serve_forever()
        return

    start = time.monotonic()
    report = [
        f"# RCDS-007 delivery report: {arguments.action}", "",
        f"- Commit: {parity.git('rev-parse', 'HEAD')} ({'with uncommitted changes' if parity.git('status', '--porcelain') else 'clean checkout'})",
        f"- System: {platform.platform()}, {os.cpu_count()} processors, Python {platform.python_version()}, Playwright {importlib.metadata.version('playwright')}",
    ]
    with serve(arguments.directory, arguments.site) as server, sync_playwright() as playwright:
        if arguments.action == "check":
            failures = run_checks(playwright, server, arguments.browser or ["chromium", "firefox"], report)
        else:
            failures = run_measurements(playwright, server, arguments.profile or list(PROFILES), report)
    report.insert(4, f"- Duration: {time.monotonic() - start:.0f} s")
    if arguments.report:
        arguments.report.write_text("\n".join(report) + "\n", encoding="utf-8")
    sys.exit(1 if failures else 0)


if __name__ == "__main__":
    main()
