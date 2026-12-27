# RCDS-007 performance before exposure

[Issue #407](https://github.com/cdcavell/RCDS/issues/407) under [#402](https://github.com/cdcavell/RCDS/issues/402), after the [#405 build](staging-405.md) and [#406 retest](staged-checks-406.md).

**No-go for public exposure.** No tested delivery mode meets both budgets. All 15 constrained first edits exceeded 500 ms. Keep both supported local paths. The measurement task is complete with a negative result. This record grants no authorization for a host probe or deployment.

## What was measured

Verified all 202 paths and SHA-256 hashes of the #405 tree before sampling. The combined digest was `061bea2d59ad06e567b438c61108433d09c0345290145dae31e2f83073d99e71` at [54d5e54](https://github.com/cdcavell/RCDS/commit/54d5e548001077ec8f785682b6b5d44c1cbe4d62). No changes to the staged code or compression. This measures local static delivery, with no Pages request, external tunnel, public deployment or firewall change.

Before sampling, the maintainer approved the [#403 criteria](pages-trial.md) and consented to the phone runs. Require **both** median cold ≤10,000 ms and median first valid edit ≤500 ms independently for each constrained desktop and phone mode. A failed run or edit traffic blocks that condition. An isolated time above budget is counted but does not by itself fail a median. Keep every run, including failed and diagnostic attempts, and keep the populations separate.

- Cold measures navigation to the first frame after the form is usable. Direct query measures navigation to the first frame with a result after cold start. Reload revalidates that query and measures usability. Desktop keeps the #390 upper-bounds query. The phone uses Clock 2 as specified in #403. These are different requests.
- Calculate to a focused, visible result excludes typing. The first valid edit is the target case, followed by Clock 2 and non-recurrence. Later edit summaries use both later observations per completed run. Rejection uses Reading -17, followed by correction. Each state is checked against the fixed fixtures. Speech is excluded. No separate Core stopwatch was added to the pinned build. The historical #390 Core timings are not measurements of this candidate.
- Five rounds per profile. Rotate plain/gzip/br, gzip/br/plain, br/plain/gzip, then repeat the first two orders. Within each run retain the same page through all phases. The server uses `Cache-Control: no-cache`, ETags and `Vary: Accept-Encoding`. Reports give rounded milliseconds, medians with ranges, threshold counts computed before rounding, observed response encoding and body bytes excluding headers. In the final block each phase triple is **bytes, requests, HTTP 304 responses**. The last number counts requests across all five edits. Zero-byte revalidations are still requests.
- [Desktop samples](evidence-407/desktop.md) use individual new Playwright contexts on Windows 11, Chromium 161.0.8219.4 and Firefox 162.0.1. Only limited Chromium uses 5 Mbps down, 1 Mbps up, 100 ms latency and 4× CPU slowdown. Unthrottled desktop results do not substitute for that profile.
- [Phone samples](evidence-407/phone.md) use a Samsung Galaxy S21 FE, Android 16, Chrome 159.0.8154.112 and ADB 37.0.1 over USB reverse forwarding. One foreground Chrome session, fresh test tab and distinct loopback port per sample, including a separate version check. New origins isolate HTTP asset caches without clearing the user's data. These are cold asset loads in a running browser, not phone reboots or cellular timings. The server saw 45 fresh responses on each completed cold load. No concurrent desktop sampling. Temporary mappings removed, zero remaining reverse or Chrome debugging mappings verified, and the maintainer confirmed disconnection and restoration of settings.

## Results

Medians below are in milliseconds. Counts show cold starts over 10 seconds and first edits over 500 ms, respectively. See the linked reports for every observation, warm behavior, later edits, ranges and failed attempts.

| Profile | Mode | Cold | First edit | Over cold / edit | Failed attempts |
| --- | --- | ---: | ---: | --- | ---: |
| Limited Chromium | Identity | 16,498 | 568 | 5 / 5 | 0 |
| Limited Chromium | gzip | 9,681 | 765 | 2 / 5 | 0 |
| Limited Chromium | Brotli | 8,206 | 749 | 0 / 5 | 0 |
| Chromium | Identity | 731 | 89 | 0 / 0 | 0 |
| Chromium | gzip | 766 | 87 | 0 / 0 | 0 |
| Chromium | Brotli | 802 | 94 | 0 / 0 | 0 |
| Firefox | Identity | 947 | 133 | 0 / 0 | 0 |
| Firefox | gzip | 944 | 130 | 0 / 0 | 0 |
| Firefox | Brotli | 924 | 146 | 0 / 0 | 0 |
| Phone | Identity | 824 | 80 | 0 / 0 | 0 |
| Phone | gzip | 782 | 82 | 0 / 0 | 0 |
| Phone | Brotli (four completed) | 757 | 79 | 0 / 0 | 1 |

Successful cold loads transferred 7,483,782 bytes plain, 2,968,119 gzip or 2,393,149 Brotli. All completed samples matched their requested mode. Each direct query fetched the HTML with 44 other resources revalidated. Reload returned 45 responses with status 304 and zero body bytes. No completed sequence required an edit request.

### Phone failure

Brotli round **2** (zero-based) raised a RuntimeError. The initial harness recorded only the exception class and lost that run's phase data. The missing cells are unknown, not zeros. The four completed runs alone cannot qualify this mode. No basis was established for attributing the failure to compression, the device or the harness. Before a [separate five-run diagnostic](evidence-407/phone-diagnostic.md) the harness was changed to retain partial data and a failure stage. The diagnostic kept the candidate fixed and passed all five attempts (754 ms cold median, 85 ms first edit). It neither replaces nor pools with the failed series.

### Interpretation

The [#390 comparison with #370](../../docs/software-laboratory.md#startup-edits-and-static-delivery-issue-390) gives earlier constrained cold medians of 17.7/9.7/9.7 seconds for #370 and 14.86/7.56/6.42 for #390 (plain/gzip/Brotli). First edits were 366–378 ms in #370 and 349/321/340 ms in #390. Neither study qualifies this build. Machines, builds and timing procedures differ. Keep their values separate and do not infer a code regression or a speedup from the differences alone.

- At 5 Mbps the identity payload alone takes about 12 seconds before startup work. This explains the recurring plain-mode problem. A client receiving identity needs the documentation and local MVC fallback. If that delivery is unavoidable for the intended audience, do not proceed.
- Compression reduces transfer enough for both cold medians. Gzip still crossed 10 seconds in rounds 3 and 4. The slowest first edit (865 ms, gzip round 2) occurred with a 5,224 ms reload and slower later edits. Times rose across several modes late in the series. No CPU or thermal cause was established. Even the fastest constrained edit (536 ms) missed the limit. Removing the slowest observations would not reverse that result.
- There was no edit traffic to compress. First use is consistently slower than later edits. Profile the first browser interaction separately from Core in a future authorized investigation. Gzip is a possible retest target because it passed all five phone runs and the constrained cold median. It is **not qualified**. Brotli also needs the unexplained failure resolved. Any tuned build requires a new manifest and fresh checks, without changing thresholds.

## Reproduce

Use [#405](staging-405.md) to recreate the symbol-free build. Keep its `$work` and Playwright Python `$py` (Python 3.13.17 and Playwright 1.66.1). Install the matching Firefox alongside Chromium. Run from the checkout containing these tools, with no other measurements or builds competing. Use a consenting, unlocked, USB-authorized Android device with Chrome foreground and the screen awake. Set `$adb` to its platform-tools executable. The phone script creates and closes only its own tabs, uses the USB device selected by `adb -d` and does not clear the browser profile. Review test history on the phone afterward. Only public fixture values are used.

```powershell
$source = "$work/source"
$trial = "$work/trial"
$root = "$trial/RCDS"
$reports = New-Item -ItemType Directory "$work/check407"
& $py -B -u eng/laboratory/phone_measure.py $root --candidate $source --adb $adb --report "$reports/phone.md"
# Keep any nonzero exit and inspect the report before a separate diagnostic.
& $py -B -u eng/laboratory/phone_measure.py $root --candidate $source --adb $adb --report "$reports/phone-diagnostic.md" --diagnostic br
& $py -B -u eng/laboratory/delivery.py measure --candidate $source --directory $trial --site $root --report "$reports/desktop.md"
```

Check removal of temporary mappings locally and restore phone settings. Never post device lists, debugging endpoints, traces or local paths. An interrupted run requires checking the specific temporary mappings before disconnecting. The measurement command reports operational problems separately from timing budgets. A zero process exit alone does not qualify a mode.

Prepared with OpenAI Codex (AI) assistance.
