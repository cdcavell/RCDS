"""Local inspection of the #405 tree. Report counts only, never record URLs or console text."""
import argparse
import threading
from pathlib import Path
from urllib.parse import urlsplit

from playwright.sync_api import sync_playwright

import accessibility
import delivery
from stage_pages import require
from trial_preview import Preview, verify


def inspect(browser, server, clock):
    context = browser.new_context()
    page = context.new_page()
    problems = []
    page.on("pageerror", lambda _: problems.append("exception"))
    page.on("console", lambda msg: problems.append("console error") if msg.type == "error" else None)
    page.on("download", lambda _: problems.append("download"))
    page.on("websocket", lambda _: problems.append("socket"))
    page.add_init_script("addEventListener('securitypolicyviolation', () => window.cspFailed = true)")
    page.on("request", lambda r: problems.append("outside request") if not r.url.startswith(server.origin + "/") else None)
    page.goto(server.origin + "/trial.html")
    require(not page.evaluate("window.cspFailed === true"), "notice CSP")
    page.get_by_role("link", name=f"Open the Clock {clock} example").click()
    delivery.ready(page)
    query = accessibility.CLOCK_1 if clock == 1 else accessibility.CLOCK_2
    require(page.url == server.address + query, "wrong entry")
    require(page.evaluate("document.referrer === '' && !window.cspFailed"), "referrer or CSP")
    requests = server.take_log()
    require([r["query"] for r in requests if r["query"]] == [query[1:]], "query count")
    require(all(not r["referrer"] and (not r["query"] or r["path"] == urlsplit(server.address).path)
                for r in requests), "query or referrer")
    page.select_option("#clock", str(3 - clock))
    page.click("button[type=submit]")
    page.wait_for_url(server.address + (accessibility.CLOCK_2 if clock == 1 else accessibility.CLOCK_1))
    page.wait_for_timeout(500)
    require(not server.take_log(), "edit request")
    counts = page.evaluate("""async () => [
        localStorage.length, sessionStorage.length, (await caches.keys()).length,
        indexedDB.databases ? (await indexedDB.databases()).length : null,
        (await navigator.serviceWorker.getRegistrations()).length]""")
    print("Clock", clock, "requests", len(requests), "storage counts", counts, "cookies", len(context.cookies()))
    require(not problems and not page.evaluate("window.cspFailed === true"), str(problems))
    require(not context.cookies() and not any(counts), "review storage")
    context.close()


def retry(browser, server, fault):
    context = browser.new_context()
    page = context.new_page()
    server.faults = {"_framework/dotnet.js": fault}
    url = server.address + accessibility.CLOCK_2
    page.goto(url)
    require(not delivery.failed_view(page, "#blazor-error-ui"), "failure view")
    page.keyboard.press("Tab")
    page.locator("#startup-retry:focus").wait_for()
    page.evaluate("window.samePage = true")
    page.keyboard.press("Enter")
    page.wait_for_function("""() => !window.samePage ||
        document.querySelector('#blazor-error-ui [role=status]')?.textContent.includes('Refresh failed')""")
    retained = page.evaluate("window.samePage === true")
    print(fault, "same document", retained)
    require(retained or fault == "truncated", "unexpected reload")
    require(not delivery.failed_view(page, "#blazor-error-ui"), "retry view")
    if not retained:
        page.keyboard.press("Tab")
    page.locator("#startup-retry:focus").wait_for()
    server.faults = {}
    page.keyboard.press("Space")
    delivery.ready(page)
    require(page.url == url and accessibility.CLOCK_2 in page.locator("#repro").input_value(), "lost query")
    context.close()
    server.take_log()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("root", type=Path)
    root = parser.parse_args().root
    verify(root)
    with Preview(root.parent, root) as server, sync_playwright() as pw:
        threading.Thread(target=server.serve_forever, daemon=True).start()
        try:
            for launcher in (pw.chromium, pw.firefox):
                browser = launcher.launch()
                print(launcher.name, browser.version)
                for clock in (1, 2):
                    inspect(browser, server, clock)
                for fault in ("missing", "truncated"):
                    retry(browser, server, fault)
                browser.close()
        finally:
            server.shutdown()


if __name__ == "__main__":
    main()
