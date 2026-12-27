"""Check the published browser client for RCDS-007 with the keyboard, at narrow widths and in the accessibility tree (issue #389).

Test tooling, not engine code: it uses the page as a reader does and calculates nothing. The server runs on the loopback
address of this computer and stops with the script. It hears nothing and touches no device: an accessibility tree is not
speech, and emulation is not a phone. See "Accessibility and device checks" in docs/software-laboratory.md.
"""

import argparse
import importlib.metadata
import json
import platform
import re
import sys
import time
from pathlib import Path

from playwright.sync_api import sync_playwright

import parity
import preview

RANGE = "minus sixteen to plus sixteen"
EMPTY = ""
REJECTED = "?reading=-17&zero=0&compare=5&clock=1"
CLOCK_1 = "?reading=1&zero=0&compare=5&clock=1"
CLOCK_2 = "?reading=1&zero=0&compare=5&clock=2"
LONG = "?" + "&".join(f"{name}={'-' + '7' * 99}" for name in ("reading", "zero", "compare", "clock"))
STATES = {"first visit": EMPTY, "rejected": REJECTED, "clock 2 result": CLOCK_2, "100-character values": LONG}

# Name, viewport and extra style. 320 by 256 is what 400% zoom leaves of 1280 by 1024 (WCAG 2.2, 1.4.10).
TEXT_200 = "html { font-size: 200%; }"
SPACING = "* { line-height: 1.5 !important; letter-spacing: 0.12em !important; word-spacing: 0.16em !important; } p { margin-bottom: 2em !important; }"
LAYOUTS = [
    ("320 px", (320, 640), ""),
    ("360 px", (360, 740), ""),
    ("360 px landscape", (740, 360), ""),
    ("200% zoom", (640, 512), ""),
    ("400% zoom", (320, 256), ""),
    ("200% text at 360 px", (360, 740), TEXT_200),
    ("text spacing at 320 px", (320, 640), SPACING),
]

STYLE = "css => { const sheet = new CSSStyleSheet(); sheet.replaceSync(css); document.adoptedStyleSheets = [sheet]; }"

# What does not fit: a page that scrolls sideways, or content that is cut off. Fields and the command block may scroll inside.
OVERFLOW = r"""() => {
    const found = [];
    const root = document.documentElement;
    if (root.scrollWidth > root.clientWidth) found.push(`page is ${root.scrollWidth} px wide in ${root.clientWidth} px`);
    for (const node of document.querySelectorAll('main *')) {
        if (node.closest('pre, select, textarea, .spoken') || node.matches('input') || !node.getClientRects().length) continue;
        const box = node.getBoundingClientRect();
        if (box.right > root.clientWidth + 0.5 || box.left < -0.5) found.push(`${node.tagName} reaches ${box.left} to ${box.right}`);
        if (getComputedStyle(node).display !== 'inline' && node.scrollWidth > node.clientWidth + 1) found.push(`${node.tagName} is cut off`);
    }
    return found;
}"""

# Links inside a sentence are exempt from the 24 px minimum (WCAG 2.2, 2.5.8).
TARGETS = r"""() => [...document.querySelectorAll('input, select, textarea, button, .button, li > a:only-child')]
    .filter(node => node.getClientRects().length)
    .map(node => [node.id || node.textContent.trim(), node.closest('li') ? node.closest('li').getBoundingClientRect().height : node.getBoundingClientRect().height])
    .filter(([, height]) => height < 24)
    .map(([name, height]) => `${name} is ${height} px high`)"""

FOCUSED = r"""() => {
    const node = document.activeElement;
    const box = node.getBoundingClientRect();
    const style = getComputedStyle(node);
    return {
        name: node.id || node.textContent.trim(),
        outline: style.outlineStyle !== 'none' && parseFloat(style.outlineWidth) >= 2,
        visible: box.bottom > 0 && box.top < innerHeight && box.right > 0 && box.left < innerWidth,
        body: node === document.body,
    };
}"""

FORM_ORDER = ["reading", "zero", "compare", "clock", "Calculate", "Reset", *parity.PRESETS.values()]


class Checks:
    def __init__(self) -> None:
        self.rows: list[tuple[str, str, list[str]]] = []

    def add(self, group: str, check: str, found: list[str]) -> None:
        self.rows.append((group, check, found))
        if found:
            print(f"FAILED {group}: {check}", *found, sep="\n    ", flush=True)

    @property
    def failures(self) -> int:
        return sum(bool(found) for _, _, found in self.rows)


def open_page(context, address: str, query: str):
    page = context.new_page()
    page.set_default_timeout(10_000)
    page.goto(address + query)
    page.locator("#client-status", has_text="ready").wait_for()
    return page


def tree(page) -> list[dict]:
    """The exposed accessibility nodes. Chromium only."""
    session = page.context.new_cdp_session(page)
    nodes = session.send("Accessibility.getFullAXTree")["nodes"]
    session.detach()
    text = lambda node, key: str(node.get(key, {}).get("value", ""))  # noqa: E731
    return [
        {"role": text(node, "role"), "name": text(node, "name"), "description": text(node, "description")}
        for node in nodes if not node.get("ignored") and text(node, "role") != "InlineTextBox"
    ]


def names(nodes: list[dict], role: str) -> list[str]:
    return [node["name"] for node in nodes if node["role"] == role]


def missing(text: str, *parts: str) -> list[str]:
    return [f"{part!r} is not in {text!r}" for part in parts if part not in text]


def check_tree(context, address: str, checks: Checks) -> None:
    """The words given to assistive technology. Whether it speaks them is for a listener to say."""
    group = "accessibility tree"

    def ranges(nodes: list[dict]) -> list[str]:
        fields = [node["description"] for node in nodes if node["role"] == "textbox"]
        found = parity.differences("index textboxes", len(fields), 3)
        for text in fields:
            found += missing(text, RANGE)
        return found

    page = open_page(context, address, EMPTY)
    checks.add(group, "range in words on first entry", ranges(tree(page)))

    page = open_page(context, address, REJECTED)
    nodes = tree(page)
    message = f"minus 17 is outside the supported range {RANGE}."
    links = [name for name in names(nodes, "link") if "outside" in name]
    checks.add(group, "range in words after -17", ranges(nodes))
    reading = next((node for node in nodes if node["role"] == "textbox" and node["name"].startswith("Reading k")), None)
    checks.add(group, "error with its field", missing(reading["description"] if reading else "", message))
    checks.add(group, "error link", missing(" ".join(links), message) + parity.differences("error links", len(links), 1))

    page = open_page(context, address, CLOCK_2)
    texts = names(tree(page), "StaticText")
    spoken = " ".join(" ".join(texts).split())
    checks.add(group, "signed results in words", missing(spoken, "one half (O1; nonzero)", "x | tau) = minus one half (O2/O5)", "minus Jy"))
    # The record is exact text for copying, so its signs stay as they are.
    record = page.locator("#repro").input_value().splitlines()
    signs = [text for text in texts if text not in record and re.search(r"(?<![\w-])-\w", text)]
    checks.add(group, "no sign left without words outside the record", signs)
    for opened in context.pages:
        opened.close()


def check_keyboard(context, address: str, checks: Checks, label: str, selection_only=False) -> None:
    """The whole task by keyboard alone: no click or focus call by the script. Only Back is a browser command."""
    group = f"keyboard, {label}"
    page = open_page(context, address, EMPTY)
    press = page.keyboard.press
    stops: list[dict] = []

    def tab_to(name: str, key: str = "Tab") -> None:
        for _ in range(60):
            press(key)
            stops.append(page.evaluate(FOCUSED))
            if stops[-1]["name"] == name:
                return
        raise RuntimeError(f"{key} did not reach {name}")

    def replace(text: str) -> None:
        press("ControlOrMeta+a")
        page.keyboard.type(text)

    def descriptions() -> list[str]:
        return page.evaluate(parity.SNAPSHOT)["descriptions"]

    tab_to("reading")
    start = len(stops) - 1
    tab_to(FORM_ORDER[-1])
    checks.add(group, "order of the form and recorded controls", parity.differences("order", [stop["name"] for stop in stops[start:]], FORM_ORDER))
    tab_to("reading", "Shift+Tab")

    replace("-17")
    press("Enter")
    page.locator(parity.FOCUS["rejected"]).wait_for()
    checks.add(group, "-17 shows no result", descriptions())
    press("Tab")
    link = page.evaluate(FOCUSED)["name"]
    press("Enter")
    page.locator("#reading:focus").wait_for()
    fields = [node["description"] for node in tree(page) if node["role"] == "textbox" and node["name"].startswith("Reading k")]
    checks.add(group, "range and error after following the link", missing(" ".join(fields), RANGE, "minus 17 is outside"))
    checks.add(group, "error link leads to its field", missing(link, "Clock reading index") + parity.differences("value", page.locator("#reading").input_value(), "-17"))

    replace("1")
    press("Enter")
    page.locator(parity.FOCUS["evaluated"]).wait_for()
    checks.add(group, "recovery with clock 1", missing(" ".join(descriptions()), "D(tau): 1/2 (O1", "= 1/2 (O2/O5)", "same projector"))

    tab_to("clock", "Shift+Tab")
    press("ArrowDown")
    tab_to("Calculate")
    press("Enter")
    page.get_by_text("-1/2", exact=True).wait_for()
    page.locator(parity.FOCUS["evaluated"]).wait_for()
    checks.add(group, "clock 2", missing(" ".join(descriptions()), "D(tau): 1/2 (O1", "= -1/2 (O2/O5)", "same projector"))

    tab_to("repro")
    record = page.locator("#repro").input_value()
    # A stale copy from the previous run must not satisfy this check.
    target = context.new_page()
    if selection_only:
        page.bring_to_front()
        press("ControlOrMeta+a")
        copied = page.locator("#repro").evaluate(parity.SELECTION)
        checks.add(group, "select full record", [] if record and copied == record else ["Incomplete selection"])
    else:
        target.set_content("<textarea>copy pending</textarea>")
        target.focus("textarea")
        target.keyboard.press("ControlOrMeta+a")
        target.keyboard.press("ControlOrMeta+c")
        page.bring_to_front()
        press("ControlOrMeta+a")
        press("ControlOrMeta+c")
        target.bring_to_front()
        target.fill("textarea", "")
        target.keyboard.press("ControlOrMeta+v")
        copied = target.locator("textarea").input_value()
        checks.add(group, "exact copy of the record", [] if record and copied == record else ["Clipboard did not match the record"])
    query = parity.record_query(copied)
    replay = "reuse selected request" if selection_only else "reuse copied request"
    if copied == record and query == CLOCK_2:
        target.goto(address + query)
        checks.add(group, replay, parity.differences("record", target.locator("#repro").input_value(), record))
    else:
        checks.add(group, replay, ["Missing or incorrect clock 2 request"])
    target.close()
    page.bring_to_front()

    tab_to("Reset", "Shift+Tab")
    press("Enter")
    page.locator(parity.FOCUS["untouched"]).wait_for()
    checks.add(group, "Reset", parity.differences("address", page.url, address) + descriptions())
    tab_to(FORM_ORDER[-1])
    press("Enter")
    page.locator(parity.FOCUS["evaluated"]).wait_for()
    checks.add(group, "recorded control", missing(" ".join(descriptions()), "= -1/2 (O2/O5)"))
    # The browser handles its Back shortcut outside the page, where a script's keys do not arrive.
    page.go_back(wait_until="commit")
    page.locator(parity.FOCUS["untouched"]).wait_for()
    checks.add(group, "Back by browser command", parity.differences("address", page.url, address) + descriptions())

    # Through the rest of the page and out of it: a trap would never give the focus back to the browser.
    commands = page.get_by_role("region", name="Commands", exact=True)
    reached = False
    for _ in range(60):
        press("Tab")
        stop = page.evaluate(FOCUSED)
        if stop["body"]:
            break
        stops.append(stop)
        if commands.count() == 1 and commands.evaluate("node => node === document.activeElement"):
            reached = True
            if commands.evaluate("node => node.scrollWidth > node.clientWidth"):
                press("ArrowRight")
                deadline = time.monotonic() + 2
                while not commands.evaluate("node => node.scrollLeft > 0") and time.monotonic() < deadline:
                    page.wait_for_timeout(50)
                reached = commands.evaluate("node => node.scrollLeft > 0")
    checks.add(group, "keyboard reaches and can scroll commands when needed", [] if reached else ["Commands unreachable or did not scroll"])
    checks.add(group, "no focus trap", [] if stop["body"] else [f"focus stays at {stop['name']}"])
    hidden = sorted({stop["name"] for stop in stops if not stop["outline"] or not stop["visible"]})
    checks.add(group, f"visible focus at all {len(stops)} stops", hidden)
    page.close()


def check_layouts(browser, address: str, checks: Checks, images: Path | None) -> None:
    for name, (width, height), css in LAYOUTS:
        context = browser.new_context(viewport={"width": width, "height": height})
        page = open_page(context, address, EMPTY)
        for state, query in STATES.items():
            page.goto("about:blank")
            page.goto(address + query)
            page.locator("#client-status", has_text="ready").wait_for()
            page.evaluate(STYLE, css)
            checks.add("layout", f"{name}, {state}", page.evaluate(OVERFLOW) + page.evaluate(TARGETS))
            if images:
                page.screenshot(path=images / f"{name} {state}.png".replace(" ", "-").replace("%", ""), full_page=True)
        context.close()


def check_touch(browser, address: str, checks: Checks) -> None:
    """Taps in an emulated phone. This says nothing about a finger, a phone keyboard or a phone's speed."""
    context = browser.new_context(viewport={"width": 360, "height": 740}, has_touch=True, is_mobile=True, device_scale_factor=3)
    page = open_page(context, address, EMPTY)
    page.locator("#reading").tap()
    page.locator("#reading").fill("-17")
    page.get_by_role("button", name="Calculate").tap()
    page.locator(parity.FOCUS["rejected"]).wait_for()
    page.locator("a[href$='#reading']").tap()
    page.locator("#reading:focus").wait_for()
    page.locator("#reading").fill("1")
    page.locator("#clock").select_option("2")
    page.get_by_role("button", name="Calculate").tap()
    page.locator(parity.FOCUS["evaluated"]).wait_for()
    before = page.evaluate(parity.SNAPSHOT)
    page.locator("#compare").fill("7")
    page.set_viewport_size({"width": 740, "height": 360})
    after = page.evaluate(parity.SNAPSHOT)
    checks.add("emulated touch", "error, correction and clock 2 by tap", missing(" ".join(before["descriptions"]), "= -1/2 (O2/O5)"))
    found = parity.differences("result", after["descriptions"], before["descriptions"])
    found += parity.differences("unsent edit", after["fields"][2]["value"], "7") + page.evaluate(OVERFLOW)
    checks.add("emulated touch", "turning keeps the result and an unsent edit", found)
    context.close()


def check_rules(browser, address: str, checks: Checks, axe: str) -> None:
    """axe-core in each state, with light, dark and forced colors, wide and narrow."""
    # Undecided results count as findings, with one exception: axe-core cannot measure contrast in the command block once it
    # scrolls. Its colors are those of the other text, which are measured.
    run = r"""axe.run(document).then(r => [...r.violations, ...r.incomplete.filter(v =>
        v.id !== 'color-contrast' || v.nodes.some(n => String(n.target) !== 'pre > code'))]
        .map(v => `${v.id}: ${v.nodes.map(n => n.target).join(', ')}`))"""
    for scheme, forced in (("light", "none"), ("dark", "none"), ("light", "active"), ("dark", "active")):
        for width in (1280, 320):
            context = browser.new_context(viewport={"width": width, "height": 800}, color_scheme=scheme, forced_colors=forced)
            for state, query in STATES.items():
                page = open_page(context, address, query)
                # The page leaves its background to the browser, and axe-core takes that for white even in dark colors.
                page.evaluate(STYLE, "html { background: Canvas; }")
                page.evaluate(axe)
                colors = f"{scheme}, forced colors" if forced == "active" else scheme
                checks.add("axe-core", f"{state}, {colors}, {width} px", page.evaluate(run))
                page.close()
            context.close()


def write_report(path: Path, checks: Checks, facts: list[str]) -> None:
    lines = ["# RCDS-007 automated accessibility report", "", *(f"- {fact}" for fact in facts), "", "| Group | Check | Outcome |", "| --- | --- | --- |"]
    lines += [f"| {group} | {check} | {'FAILED' if found else 'pass'} |" for group, check, found in checks.rows]
    if checks.failures:
        lines += ["", "```text", *(f"{group}: {check}: {finding}" for group, check, found in checks.rows for finding in found), "```"]
    path.write_text("\n".join(lines) + "\n", encoding="utf-8")


def main() -> None:
    parser = argparse.ArgumentParser(description="Check the published RCDS-007 browser client without a listener or a device.")
    parser.add_argument("--channel", help="an installed browser, for example msedge (default: Playwright's Chromium)")
    parser.add_argument("--executable", type=Path, help="path of a Chromium-based browser")
    parser.add_argument("--axe", type=Path, help="axe.min.js from the axe-core package; without it those checks are skipped")
    parser.add_argument("--directory", type=Path, default=preview.ROOT / "artifacts" / "RCDS.WebAssembly" / "wwwroot")
    parser.add_argument("--report", type=Path, help="write the outcome of every check to this Markdown file")
    parser.add_argument("--images", type=Path, help="save a picture of every layout in this directory")
    parser.add_argument("--candidate", type=Path, default=parity.ROOT, help="checkout matching the client")
    parser.add_argument("--selection-only", action="store_true", help="select and replay without the system clipboard")
    arguments = parser.parse_args()
    parity.use_candidate(arguments.candidate)
    if not (arguments.directory / preview.CLIENT_PATH / "index.html").is_file():
        parser.error(f"{arguments.directory} has no {preview.CLIENT_PATH}index.html; publish src/RCDS.WebAssembly first")
    if arguments.images:
        arguments.images.mkdir(parents=True, exist_ok=True)

    checks = Checks()
    start = time.monotonic()
    axe = arguments.axe.read_text(encoding="utf-8") if arguments.axe else None
    with parity.serve_client(arguments.directory) as address, sync_playwright() as playwright:
        browser = playwright.chromium.launch(channel=arguments.channel, executable_path=arguments.executable)
        context = browser.new_context()
        check_tree(context, address, checks)
        page = open_page(context, address, CLOCK_1)
        version = page.locator("#repro").input_value().rsplit(" ", 1)[1]
        if not version.endswith("+" + parity.git("rev-parse", "HEAD")):
            raise RuntimeError("Client version differs from the checkout. Republish the Release client.")
        page.close()
        check_keyboard(context, address, checks, "normal colors", arguments.selection_only)
        context.close()
        context = browser.new_context(viewport={"width": 320, "height": 640}, forced_colors="active")
        check_keyboard(context, address, checks, "forced colors at 320 px", arguments.selection_only)
        context.close()
        check_layouts(browser, address, checks, arguments.images)
        check_touch(browser, address, checks)
        if axe:
            check_rules(browser, address, checks, axe)
        facts = [
            f"RCDS.Core version shown by the client: `{version}`",
            f"Browser: {arguments.channel or (arguments.executable.name if arguments.executable else 'chromium')} {browser.version}",
            f"System: {platform.platform()}, Python {platform.python_version()}, Playwright {importlib.metadata.version('playwright')}",
            "axe-core: " + (json.dumps(re.search(r"axe v([\d.]+)", axe)[1]) if axe else "skipped"),
            f"Checks: {len(checks.rows)}, failed: {checks.failures}, {time.monotonic() - start:.0f} s",
        ]
        browser.close()
    if arguments.report:
        write_report(arguments.report, checks, facts)
    print(*facts, sep="\n")
    sys.exit(1 if checks.failures else 0)


if __name__ == "__main__":
    main()
