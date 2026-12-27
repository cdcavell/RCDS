"""Compare the MVC laboratory page and the published browser client for RCDS-007 in Chromium and Firefox (issue #388).

Test tooling, not engine code: it opens both pages, compares what they show with each other and with the expected cases in
tests/Fixtures/Rcds007/cases.json, and calculates nothing. Both servers run on the loopback address of this computer and
stop with the script. See "Automated parity with MVC" in docs/software-laboratory.md for the steps.
"""

import argparse
import asyncio
import contextlib
import functools
import http.server
import importlib.metadata
import json
import os
import platform
import re
import socket
import subprocess
import sys
import tempfile
import threading
import time
import urllib.request
from pathlib import Path

from playwright.async_api import async_playwright

import preview

ROOT = preview.ROOT
CASES = ROOT / "tests" / "Fixtures" / "Rcds007" / "cases.json"
MVC_PATH = "/Laboratory/Rcds007"
FIELDS = ["reading", "zero", "compare", "clock"]
LOCALES = ["en-US", "fr-FR", "ar-EG"]
TABS = 3
PRESETS = {
    "target": "Target reading and one projector period later",
    "non-recurrence": "Orthogonal clock projectors",
    "shifted-zero": "Shift the clock zero by pi/2",
    "clock-2": "Swap clock and rest subsystems",
}
TIMEOUT = 30_000

# What gets the focus in the client after each change of address, by state.
FOCUS = {"untouched": "#form-title:focus", "rejected": "[aria-labelledby=error-summary-title]:focus", "evaluated": "#result-title:focus"}

# What a page shows, read the same way on both hosts. Nothing is trimmed or normalized except where stated.
SNAPSHOT = r"""() => {
    const shown = node => {
        const copy = node.cloneNode(true);
        copy.querySelectorAll('.spoken').forEach(words => words.remove());
        copy.querySelectorAll('sub').forEach(sub => sub.prepend('_'));
        copy.querySelectorAll('sup').forEach(sup => sup.prepend('^'));
        return copy.textContent;
    };
    const all = selector => [...document.querySelectorAll(selector)];
    const summary = document.getElementById('error-summary-title')?.parentElement;
    const field = name => {
        const input = document.getElementById(name);
        const described = input.getAttribute('aria-describedby').split(' ').map(id => [id, document.getElementById(id)]);
        const text = suffix => described.filter(([id, node]) => id === name + suffix && node).map(([, node]) => shown(node));
        return {
            name: input.name, labels: [...input.labels].map(shown), value: input.value, maxLength: input.getAttribute('maxlength'),
            described: described.length, hint: text('-hint'), error: text('-error'), invalid: input.getAttribute('aria-invalid'),
        };
    };
    return {
        fields: ['reading', 'zero', 'compare', 'clock'].map(field),
        options: all('#clock option').map(option => [option.value, option.textContent]),
        errors: summary ? [...summary.querySelectorAll('a')].map(link => [new URL(link.href).hash.slice(1), shown(link)]) : [],
        summaries: all('#error-summary-title').length,
        results: all('#result-title').length,
        // The values are blocks, so white space at their ends is not displayed.
        descriptions: all('[aria-labelledby=result-title] dt').map(term => shown(term) + ': ' + shown(term.nextElementSibling).trim()),
        records: all('#repro').map(record => record.value),
    };
}"""

LEAVE_FOCUS = "() => document.activeElement?.blur()"


def expected_view(case: dict, header: list[str], version: str) -> dict:
    """Turns a fixture case into the values both pages must show."""
    evaluated = "record" in case
    return {
        "inputs": case["inputs"],
        "errors": [list(pair) for pair in case.get("errors", {}).items()],
        "descriptions": case.get("descriptions", []),
        "records": ["\n".join([*header, *case["record"], "RCDS.Core version: " + version])] if evaluated else [],
    }


def state_of(case: dict) -> str:
    return "evaluated" if "record" in case else "rejected" if "errors" in case else "untouched"


def differences(label: str, actual, expected) -> list[str]:
    return [] if actual == expected else [f"{label}: got {json.dumps(actual)}, expected {json.dumps(expected)}"]


def check_view(host: str, view: dict, expected: dict) -> list[str]:
    """Compares one page with the fixture, and its fields with its own error summary."""
    found = []
    for name in ("errors", "descriptions", "records"):
        found += differences(f"{host} {name}", view[name], expected[name])
    found += differences(f"{host} inputs", [field["value"] for field in view["fields"]], expected["inputs"])
    found += differences(f"{host} result sections", view["results"], len(expected["records"]))
    found += differences(f"{host} error summaries", view["summaries"], 1 if expected["errors"] else 0)

    errors = dict(expected["errors"])
    for name, field in zip(FIELDS, view["fields"]):
        error = [errors[name]] if name in errors else []
        invalid = "true" if error else "false"
        if host == "mvc" and name == "clock":
            # Documented difference: the MVC clock selector shows its error in the summary only.
            error, invalid = [], None
        found += differences(f"{host} {name} error", field["error"], error)
        found += differences(f"{host} {name} aria-invalid", field["invalid"], invalid)
        for key in ("labels", "hint"):
            if len(field[key]) != 1 or not field[key][0].strip():
                found.append(f"{host} {name} needs one nonempty {key}")
        found += differences(f"{host} {name} descriptions", field["described"], 1 + len(error))
    return found


def shared_view(view: dict) -> dict:
    """Leaves out the documented presentation differences, so that everything else must be equal on both pages."""
    fields = []
    for field in view["fields"]:
        # The client gives the range in words (#370), as its own sentence.
        hint = [text.replace("minus sixteen to plus sixteen. Each", "-16 to 16; each") for text in field["hint"]]
        field = {**field, "hint": hint}
        if field["name"] == "clock":
            for name in ("error", "invalid", "described"):
                del field[name]
        fields.append(field)
    return {**{name: value for name, value in view.items() if name != "fields"}, **dict(zip(FIELDS, fields))}


def compare(mvc: dict, client: dict, expected: dict) -> list[str]:
    found = check_view("mvc", mvc, expected) + check_view("client", client, expected)
    reference = shared_view(mvc)
    for name, value in shared_view(client).items():
        found += differences(f"client {name} against mvc", value, reference[name])
    return found


class Report:
    """Collects one line for each check. A check without a finding passed."""

    def __init__(self) -> None:
        self.rows: list[tuple[str, str, str, str, list[str]]] = []

    def add(self, browser: str, locale: str, route: str, check: str, found: list[str]) -> None:
        self.rows.append((browser, locale, route, check, found))
        if found:
            print(f"FAILED {browser} {locale} {route} {check}", *found, sep="\n    ", flush=True)

    @property
    def failures(self) -> int:
        return sum(bool(row[4]) for row in self.rows)


class Client:
    """One tab with the browser client. It records every request, and every address the tab went to."""

    def __init__(self, page, address: str) -> None:
        self.page = page
        self.address = address
        self.requests: list[tuple[str, str | None]] = []
        self.addresses: list[str] = []
        self.problems: list[str] = []
        page.on("request", lambda request: self.requests.append((request.url, request.headers.get("referer"))))
        page.on("framenavigated", lambda frame: self.addresses.append(frame.url))
        page.on("pageerror", lambda error: self.problems.append(f"page error: {error}"))
        page.on("console", lambda message: self.problems.append(f"console: {message.text}") if message.type == "error" else None)

    async def open(self, query: str) -> None:
        self.requests.clear()
        await self.page.goto(self.address + query, wait_until="commit")
        await self.ready()

    async def ready(self) -> None:
        # Locators, because the page's security policy blocks wait_for_function, and turning the policy off would test another page.
        await self.page.locator("#client-status", has_text="ready").wait_for()

    async def change(self, action, state: str) -> None:
        """Runs an action that changes the address in place, and waits for the focus that follows the new content."""
        await self.page.evaluate(LEAVE_FOCUS)
        await action()
        await self.page.locator(FOCUS[state]).wait_for()

    async def view(self) -> dict:
        return await self.page.evaluate(SNAPSHOT)

    def check_requests(self) -> list[str]:
        """Every request must go to the client's own folder, and only page requests may carry the query."""
        found = [f"unexpected request {url}" for url, _ in self.requests if not url.startswith(self.address)]
        found += [f"query sent with {url}" for url, _ in self.requests if "?" in url and url.split("?")[0] != self.address]
        found += [f"referrer {referrer} sent with {url}" for url, referrer in self.requests if referrer]
        return found


def alternate(cases: list[dict]) -> list[dict]:
    """Puts accepted and rejected cases in turn, so that anything left over from the previous case shows."""
    accepted = [case for case in cases if state_of(case) == "evaluated"]
    others = [case for case in cases if state_of(case) != "evaluated"]
    order = []
    while accepted or others:
        order += [group.pop(0) for group in (others, accepted) if group]
    return order


class Run:
    def __init__(self, servers, fixtures: dict, report: Report, *, selection_only=False) -> None:
        self.selection_only = selection_only
        self.mvc_address, self.client_address = servers
        self.cases = fixtures["cases"]
        self.header = fixtures["recordHeader"]
        self.commit = git("rev-parse", "HEAD")
        self.version = ""
        self.report = report
        self.browsers: dict[str, str] = {}
        self.locale_data: dict[tuple[str, str], str] = {}

    def expected(self, case: dict) -> dict:
        return expected_view(case, self.header, self.version)

    async def read_version(self, browser) -> None:
        """Takes the version line from an MVC record. Every other record must then have the same one."""
        page = await browser.new_page()
        await page.goto(self.mvc_address + "?reading=1&zero=0&compare=5&clock=1")
        record = await page.locator("#repro").input_value()
        await page.close()
        match = re.search(r"^RCDS\.Core version: (\S+)$", record, re.MULTILINE)
        if not match or not match[1].endswith("+" + self.commit):
            raise RuntimeError(f"Expected RCDS.Core from {self.commit}. Rebuild MVC and republish the client.")
        if self.version and self.version != match[1]:
            raise RuntimeError("MVC reported different RCDS.Core versions across browsers")
        self.version = match[1]

    async def browser(self, launcher) -> None:
        name = launcher.name
        browser = await launcher.launch()
        self.browsers[name] = browser.version
        await self.read_version(browser)
        queue = list(self.cases)
        await asyncio.gather(
            *(self.guard(name, "en-US", "deep link", self.deep_links(browser, name, queue)) for _ in range(TABS)),
            *(self.guard(name, locale, "in place", self.in_place(browser, name, locale)) for locale in LOCALES),
        )
        # Alone, because it depends on focus, history and the clipboard.
        await self.guard(name, "en-US", "journey", self.journey(browser, name))
        await browser.close()

    async def guard(self, name: str, locale: str, route: str, work) -> None:
        """Turns a timeout or crash into a recorded failure, so that the other checks still run."""
        try:
            await work
        except Exception as error:  # noqa: BLE001
            self.report.add(name, locale, route, "stopped early", [f"{type(error).__name__}: {error}"])

    async def tabs(self, browser, locale: str):
        context = await browser.new_context(locale=locale)
        context.set_default_timeout(TIMEOUT)
        return context, await context.new_page(), Client(await context.new_page(), self.client_address)

    async def deep_links(self, browser, name: str, queue: list[dict]) -> None:
        """Opens each case as a new page load on both hosts."""
        context, mvc, client = await self.tabs(browser, "en-US")
        while queue:
            case = queue.pop(0)
            await mvc.goto(self.mvc_address + case["query"])
            # A fragment alone would not load the page again.
            await client.page.goto("about:blank")
            await client.open(case["query"])
            found = compare(await mvc.evaluate(SNAPSHOT), await client.view(), self.expected(case))
            found += client.check_requests() + client.problems
            client.problems.clear()
            self.report.add(name, "en-US", "deep link", case["id"], found)
        await context.close()

    async def in_place(self, browser, name: str, locale: str) -> None:
        """Opens the client once and moves it through all cases by address, as its own links do."""
        context, mvc, client = await self.tabs(browser, locale)
        await client.open("")
        data = sorted({url.rsplit("/", 1)[1] for url, _ in client.requests if "/icudt" in url})
        language = await client.page.evaluate("navigator.language")
        self.locale_data[name, locale] = f"{language}, {', '.join(data)}"
        client.problems.extend(client.check_requests() + differences("browser locale", language, locale))
        client.requests.clear()

        for case in alternate([case for case in self.cases if "#" not in case["query"]]):
            await mvc.goto(self.mvc_address + case["query"])
            address = self.client_address + case["query"]
            client.addresses.clear()
            await client.change(lambda: client.page.evaluate("address => Blazor.navigateTo(address)", address), state_of(case))
            found = compare(await mvc.evaluate(SNAPSHOT), await client.view(), self.expected(case))
            found += differences("addresses visited", client.addresses, [address])
            found += differences("requests after loading", [url for url, _ in client.requests], [])
            found += client.problems
            client.problems.clear()
            client.requests.clear()
            self.report.add(name, locale, "in place", case["id"], found)
        await context.close()

    async def journey(self, browser, name: str) -> None:
        """Uses both pages as a reader does, with the same steps, and compares them after each one."""
        context, mvc, client = await self.tabs(browser, "en-US")
        page = client.page
        by_id = {case["id"]: case for case in self.cases}
        steps = 0

        async def step(title: str, case_id: str, on_mvc, on_client, *, loads: bool = False, history: int = 0) -> None:
            nonlocal steps
            steps += 1
            case, state = by_id[case_id], state_of(by_id[case_id])
            before = await page.evaluate("history.length")
            client.requests.clear()
            client.addresses.clear()
            async with mvc.expect_navigation():
                await on_mvc()
            if loads:
                await on_client()
                await client.ready()
            else:
                await client.change(on_client, state)
            # Long enough for a second navigation to show, if one page change caused another.
            await page.wait_for_timeout(100)
            found = compare(await mvc.evaluate(SNAPSHOT), await client.view(), self.expected(case))
            found += client.check_requests() + client.problems
            client.problems.clear()
            if not loads:
                found += differences("requests", [url for url, _ in client.requests], [])
                found += differences("same document", await page.evaluate("window.parityMark === true"), True)
            found += differences("navigations", len(client.addresses), 0 if title.startswith("same values") else 1)
            found += differences("history entries added", await page.evaluate("history.length") - before, history)
            self.report.add(name, "en-US", "journey", f"{steps:02} {title}", found)

        async def fill(tab, values: list[str]) -> None:
            for field, value in zip(FIELDS[:3], values):
                await tab.fill("#" + field, value)
            await tab.select_option("#clock", values[3])

        def submit(tab, values: list[str], *, enter: bool = False):
            async def action() -> None:
                await fill(tab, values)
                if enter:
                    await tab.press("#compare", "Enter")
                else:
                    await tab.click("button[type=submit]")
            return action

        async def submit_step(title: str, case_id: str, *, enter: bool = False, history: int = 1) -> None:
            values = by_id[case_id]["inputs"]
            await step(title, case_id, submit(mvc, values, enter=enter), submit(page, values, enter=enter), history=history)

        async def link_step(title: str, case_id: str, text: str) -> None:
            await step(title, case_id, *(functools.partial(tab.get_by_role("link", name=text, exact=True).click) for tab in (mvc, page)), history=1)

        async def same_step(title: str, case_id: str, method: str, *, loads: bool = False) -> None:
            await step(title, case_id, getattr(mvc, method), getattr(page, method), loads=loads)

        await mvc.goto(self.mvc_address)
        await client.open("")
        found = compare(await mvc.evaluate(SNAPSHOT), await client.view(), self.expected(by_id["initial"]))
        self.report.add(name, "en-US", "journey", "00 first visit without a query", found + client.check_requests())
        await page.evaluate("() => { window.parityMark = true; }")

        for case_id, preset in PRESETS.items():
            await link_step(f"recorded control: {preset}", case_id, preset)
        await link_step("Reset", "initial", "Reset")
        await submit_step("valid edit with Calculate", "negative-reading")
        await submit_step("same values again", "negative-reading", history=0)
        await submit_step("valid edit with Enter", "clock-2-positive-sign", enter=True)
        await submit_step("invalid edit", "reading-17")
        await submit_step("another invalid edit", "clock-2-kept-on-error")
        await submit_step("recovery", "upper-bounds")
        await same_step("Back to an error", "clock-2-kept-on-error", "go_back")
        await same_step("Back to another error", "reading-17", "go_back")
        await same_step("Back to a result", "clock-2-positive-sign", "go_back")
        await same_step("Forward to an error", "reading-17", "go_forward")
        await same_step("refresh of an error", "reading-17", "reload", loads=True)
        await page.evaluate("() => { window.parityMark = true; }")
        # This drops the two entries that were still ahead, and adds one.
        await submit_step("recovery after refresh", "clock-2", history=-1)
        await same_step("refresh of a result", "clock-2", "reload", loads=True)
        await page.evaluate("() => { window.parityMark = true; }")

        if self.selection_only:
            for clock in ("target", "clock-2"):
                case = by_id[clock]
                for host, tab, address in (("mvc", mvc, self.mvc_address), ("client", page, self.client_address)):
                    await tab.goto(address + case["query"])
                    await tab.focus("#repro")
                    await tab.keyboard.press("ControlOrMeta+a")
                    selected = await tab.locator("#repro").evaluate(SELECTION)
                    found = differences("selection", [selected], self.expected(case)["records"])
                    if not found:
                        query = record_query(selected)
                        found += differences("request", query, case["query"])
                        if not found:
                            await tab.goto(address + query)
                            found += differences("replay", await tab.locator("#repro").input_value(), selected)
                    self.report.add(name, "en-US", "journey", f"select and replay {host} {clock}", found)
        else:
            self.report.add(name, "en-US", "journey", "copy the complete record", await self.copy_record(context, mvc, page, by_id["clock-2"]))
        self.report.add(name, "en-US", "journey", "error links lead to their fields", await self.error_links(mvc, client, by_id["four-errors-reordered"]))
        self.report.add(name, "en-US", "journey", "three quick changes keep the last", await self.quick_changes(client, by_id))
        await context.close()

    async def copy_record(self, context, mvc, page, case: dict) -> list[str]:
        """Copies with the keyboard and pastes into an empty page, on both hosts."""
        found = []
        for host, tab in (("mvc", mvc), ("client", page)):
            # Replace any previous record so a failed second copy cannot pass on stale text.
            target = await context.new_page()
            await target.set_content("<textarea>copy pending</textarea>")
            await target.focus("textarea")
            await target.keyboard.press("ControlOrMeta+a")
            await target.keyboard.press("ControlOrMeta+c")
            await tab.bring_to_front()
            await tab.focus("#repro")
            await tab.keyboard.press("ControlOrMeta+a")
            await tab.keyboard.press("ControlOrMeta+c")
            await target.bring_to_front()
            await target.fill("textarea", "")
            await target.keyboard.press("ControlOrMeta+v")
            pasted = await target.locator("textarea").input_value()
            await target.close()
            if [pasted] != self.expected(case)["records"]:
                found.append(f"{host} copied text differs from expected record")
        return found

    async def error_links(self, mvc, client: Client, case: dict) -> list[str]:
        await mvc.goto(self.mvc_address + case["query"])
        await client.open(case["query"])
        found = client.check_requests()
        client.requests.clear()
        for name in case["errors"]:
            for host, tab in (("mvc", mvc), ("client", client.page)):
                await tab.locator(f"a[href$='#{name}']").click()
                if host == "client":
                    await tab.locator(f"#{name}:focus").wait_for()
                else:
                    # An ordinary fragment link: the next Tab key leads to the field.
                    found += differences("mvc link target", await tab.evaluate("document.querySelector(':target')?.id"), name)
        found += differences("client address after the links", client.page.url, self.client_address + case["query"])
        found += differences("client view after the links", (await client.view())["errors"], self.expected(case)["errors"])
        return found + client.problems + differences("client requests", [url for url, _ in client.requests], [])

    async def quick_changes(self, client: Client, by_id: dict) -> list[str]:
        """Follows three recorded controls without waiting in between. The last one must win, and Back must reach the others."""
        await client.open("")
        found = client.check_requests()
        client.requests.clear()
        client.addresses.clear()
        links = "titles => titles.forEach(title => [...document.querySelectorAll('a')].find(link => link.textContent === title).click())"
        await client.change(lambda: client.page.evaluate(links, list(PRESETS.values())[1:]), "evaluated")
        await client.page.wait_for_timeout(300)
        found += check_view("client", await client.view(), self.expected(by_id["clock-2"]))
        found += differences("navigations", len(client.addresses), 3)
        for case_id in ("shifted-zero", "non-recurrence"):
            await client.change(client.page.go_back, "evaluated")
            found += check_view("client", await client.view(), self.expected(by_id[case_id]))
        return found + client.problems + differences("requests", [url for url, _ in client.requests], [])


class PreviewServer(http.server.ThreadingHTTPServer):
    # Concurrent cold starts request many framework files before the first response.
    request_queue_size = 128


class QuietHandler(preview.Handler):
    def log_message(self, *arguments) -> None:
        pass


@contextlib.contextmanager
def serve_client(directory: Path):
    handler = functools.partial(QuietHandler, directory=str(directory))
    with PreviewServer(("127.0.0.1", 0), handler) as server:
        threading.Thread(target=server.serve_forever, daemon=True).start()
        yield f"http://127.0.0.1:{server.server_port}/{preview.CLIENT_PATH}"
        server.shutdown()


@contextlib.contextmanager
def serve_mvc(assembly: Path):
    with socket.socket() as probe:
        probe.bind(("127.0.0.1", 0))
        address = f"http://127.0.0.1:{probe.getsockname()[1]}"
    # The rate limit is for public use; this script opens several hundred pages in a minute.
    environment = {
        **os.environ, "ASPNETCORE_ENVIRONMENT": "Development", "ASPNETCORE_URLS": address, "RCDS__RateLimiting__Enabled": "false",
    }
    with tempfile.TemporaryFile() as log:
        process = subprocess.Popen(["dotnet", str(assembly)], cwd=ROOT / "src" / "RCDS.Web", env=environment, stdout=log, stderr=log)
        try:
            deadline = time.monotonic() + 60
            while True:
                try:
                    with urllib.request.urlopen(address + MVC_PATH, timeout=5):
                        break
                except OSError:
                    if process.poll() is not None or time.monotonic() > deadline:
                        log.seek(0)
                        sys.exit("The MVC application did not start:\n" + log.read().decode(errors="replace"))
                    time.sleep(0.2)
            yield address + MVC_PATH
        finally:
            process.terminate()
            process.wait()


def git(*arguments: str) -> str:
    return subprocess.run(["git", *arguments], cwd=ROOT, capture_output=True, text=True, check=True).stdout.strip()


def write_report(path: Path, run: Run, report: Report, seconds: float) -> None:
    changed = "with uncommitted changes" if git("status", "--porcelain") else "clean checkout"
    lines = [
        "# RCDS-007 parity report", "",
        f"- Commit: {run.commit} ({changed})",
        f"- RCDS.Core version in every record: `{run.version}`",
        f"- System: {platform.platform()}, Python {platform.python_version()}, Playwright {importlib.metadata.version('playwright')}",
        *(f"- {name}: {version}" for name, version in run.browsers.items()),
        *(f"- {name} with {locale}: {data}" for (name, locale), data in sorted(run.locale_data.items())),
        f"- Checks: {len(report.rows)}, failed: {report.failures}, {seconds:.0f} s", "",
    ]
    columns = sorted({row[:3] for row in report.rows if row[2] != "journey"}, key=lambda row: (row[0], row[2], LOCALES.index(row[1])))
    cells = {(row[:3], row[3]): "FAILED" if row[4] else "pass" for row in report.rows}
    lines += ["## Cases", "", "| Case | Origin | " + " | ".join(" ".join(column) for column in columns) + " |", "| --- " * (len(columns) + 2) + "|"]
    for case in run.cases:
        lines.append(f"| {case['id']} | {case['origin']} | " + " | ".join(cells.get((column, case["id"]), "-") for column in columns) + " |")
    lines += ["", "## Journey", "", "| Step | " + " | ".join(run.browsers) + " |", "| --- " * (len(run.browsers) + 1) + "|"]
    for check in dict.fromkeys(row[3] for row in report.rows if row[2] == "journey"):
        lines.append(f"| {check} | " + " | ".join(cells.get(((name, "en-US", "journey"), check), "-") for name in run.browsers) + " |")
    if report.failures:
        lines += ["", "## Failures", "", "```text", *(f"{row[:4]}: {finding}" for row in report.rows for finding in row[4]), "```"]
    path.write_text("\n".join(lines) + "\n", encoding="utf-8")


async def run_all(run: Run, names: list[str]) -> None:
    async with async_playwright() as playwright:
        # The keyboard journeys can share the system clipboard on desktop hosts.
        for name in names:
            await run.browser(getattr(playwright, name))


SELECTION = "field => field.value.slice(field.selectionStart, field.selectionEnd)"


def record_query(record: str) -> str:
    prefix = "Request: /Laboratory/Rcds007"
    return next((line.removeprefix(prefix) for line in record.splitlines() if line.startswith(prefix)), "")


def use_candidate(source: Path) -> None:
    """Use the candidate checkout for Git identity, fixtures and the MVC working directory."""
    global ROOT, CASES
    ROOT = source.resolve()
    CASES = ROOT / "tests" / "Fixtures" / "Rcds007" / "cases.json"


def main() -> None:
    parser = argparse.ArgumentParser(description="Compare the MVC page and the published browser client for RCDS-007.")
    parser.add_argument("--browser", action="append", choices=["chromium", "firefox"], help="default: both")
    parser.add_argument("--selection-only", action="store_true", help="check selection and replay without the system clipboard")
    parser.add_argument("--candidate", type=Path, default=ROOT, help="source checkout matching both hosts")
    parser.add_argument("--directory", type=Path, default=ROOT / "artifacts" / "RCDS.WebAssembly" / "wwwroot")
    parser.add_argument("--mvc", type=Path)
    parser.add_argument("--report", type=Path, help="write the outcome of every check to this Markdown file")
    arguments = parser.parse_args()
    use_candidate(arguments.candidate)
    if not arguments.mvc:
        arguments.mvc = ROOT / "src" / "RCDS.Web" / "bin" / "Release" / "net10.0" / "RCDS.Web.dll"
    if not (arguments.directory / preview.CLIENT_PATH / "index.html").is_file():
        parser.error(f"{arguments.directory} has no {preview.CLIENT_PATH}index.html; publish src/RCDS.WebAssembly first")
    if not arguments.mvc.is_file():
        parser.error(f"{arguments.mvc} does not exist; build RCDS.slnx in Release first")

    report = Report()
    start = time.monotonic()
    with serve_mvc(arguments.mvc.resolve()) as mvc, serve_client(arguments.directory) as client:
        run = Run((mvc, client), json.loads(CASES.read_text(encoding="utf-8")), report, selection_only=arguments.selection_only)
        asyncio.run(run_all(run, arguments.browser or ["chromium", "firefox"]))
    seconds = time.monotonic() - start
    if arguments.report:
        write_report(arguments.report, run, report, seconds)
    print(f"{len(report.rows)} checks, {report.failures} failed, {seconds:.0f} s")
    sys.exit(1 if report.failures else 0)


if __name__ == "__main__":
    main()
