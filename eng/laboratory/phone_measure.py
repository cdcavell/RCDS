"""Measure the #405 stage on one consenting Android phone with foreground Chrome and USB debugging."""
import argparse
import contextlib
from pathlib import Path
import subprocess

from playwright.sync_api import sync_playwright

import delivery
import parity
from trial_preview import verify


@contextlib.contextmanager
def route(adb, used, root):
    with delivery.serve(root.parent, root) as server:
        port = server.server_port
        if port in used:
            raise RuntimeError("Repeated origin")
        used.add(port)
        endpoint = f"tcp:{port}"
        adb("reverse", "--no-rebind", endpoint, endpoint)
        try:
            yield server
        finally:
            adb("reverse", "--remove", endpoint)


def measure(context, adb, root, report, diagnostic):
    used = set()
    with route(adb, used, root) as server:
        page = context.new_page()
        try:
            page.goto(server.address + "?reading=1&zero=0&compare=5&clock=1")
            delivery.ready(page)
            version = page.locator("#repro").input_value().rsplit(" ", 1)[1]
            if not version.endswith("+" + parity.git("rev-parse", "HEAD")):
                raise RuntimeError("Candidate mismatch")
            report.append(f"Core {version}")
            cases = delivery.Cases(version)
        finally:
            page.close()

    results, problems = {}, []
    order = [diagnostic] if diagnostic else list(delivery.ENCODINGS)
    for run in range(delivery.RUNS):
        for encoding in order[run % 3:] + order[:run % 3]:
            with route(adb, used, root) as server:
                server.encoding = encoding
                page = context.new_page()
                sample = {}
                try:
                    page.bring_to_front()
                    delivery.measure_context(context, server, cases, False, direct="clock-2", tab=page, sample=sample)
                    if sample["encodings"] != [encoding] or sample["editRequests"]:
                        problems.append(f"{encoding} {run} encoding or edit traffic mismatch")
                except Exception as error:
                    stage = list(sample)[-1] if sample else "start"
                    reason = str(error).split(":")[0][:50]
                    if not reason.startswith(("client ", "Cold load")):
                        reason = type(error).__name__
                    problems.append(f"{encoding} {run} after {stage}: {reason}")
                    sample["failed"] = True
                finally:
                    page.close()
                results.setdefault(("phone", encoding), []).append(sample)
                print(encoding, run, sample, flush=True)
    return delivery.measurement_report(results, ["phone"], problems, report)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("root", type=Path)
    parser.add_argument("--candidate", required=True, type=Path)
    parser.add_argument("--report", required=True, type=Path)
    parser.add_argument("--adb", default="adb")
    parser.add_argument("--diagnostic", choices=list(delivery.ENCODINGS), help="separate five-run follow-up only")
    args = parser.parse_args()
    verify(args.root)
    parity.use_candidate(args.candidate)

    def adb(*command):
        return subprocess.run([args.adb, "-d", *command], check=True, text=True, stdout=subprocess.PIPE).stdout.strip()

    port = int(adb("forward", "tcp:0", "localabstract:chrome_devtools_remote"))
    try:
        with sync_playwright() as pw:
            browser = pw.chromium.connect_over_cdp(f"http://127.0.0.1:{port}", no_defaults=True)
            report = ["# USB loopback measurements", "", f"Android Chrome {browser.version}", ""]
            failures = measure(browser.contexts[0], adb, args.root, report, args.diagnostic)
            args.report.write_text("\n".join(report) + "\n", encoding="utf-8")
    finally:
        adb("forward", "--remove", f"tcp:{port}")
    raise SystemExit(1 if failures else 0)


if __name__ == "__main__":
    main()
