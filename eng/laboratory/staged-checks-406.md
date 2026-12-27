# RCDS-007 staged client checks

[Issue #406](https://github.com/cdcavell/RCDS/issues/406) under [#402](https://github.com/cdcavell/RCDS/issues/402), following [#405](staging-405.md). Local rehearsal only. No public approval, change to #204, new research result or performance measurement.

## Candidate and scope

Both hosts use [54d5e54](https://github.com/cdcavell/RCDS/commit/54d5e548001077ec8f785682b6b5d44c1cbe4d62). Verified the [202-file inventory](staging-405.tsv) and combined manifest SHA-256 `061bea2d59ad06e567b438c61108433d09c0345290145dae31e2f83073d99e71`. The symbol-free publish remains intact. The separate [trial introduction](https://github.com/cdcavell/RCDS/blob/a5a8d23bccca7356ea0a46bb47ef2f628e0cfd75/eng/laboratory/trial.html) exists only at the loopback server's `/trial.html`. It explains the temporary status, example values, URL privacy and local MVC commands. It links to both clocks and back to the Laboratory documentation. Direct query links bypass this notice. Any public entry design needs its own review, inventory and retest.

## Reproduce

Follow [#405](staging-405.md) including its build flags. Keep `$work` and the Playwright Python interpreter `$py`. Set `$axe` to the local axe-core 4.14.1 axe.min.js. Install the matching Playwright Firefox alongside Chromium and use installed Edge. Run in the checkout containing this note. Use the staged client directory and the matching clean source checkout, never the current engineering commit as the client version.

```powershell
$source = "$work/source"
$trial = "$work/trial"
$root = "$trial/RCDS"
$evidence = New-Item -ItemType Directory -Path "$work/check406"
& $py -B eng/laboratory/trial_checks.py $root
& $py -B eng/laboratory/parity.py --candidate $source --directory $trial --selection-only --report "$evidence/parity.md"
& $py -B eng/laboratory/accessibility.py --candidate $source --directory $trial --selection-only --channel msedge --axe $axe --report "$evidence/access.md"
Push-Location $source
try {
    & $py -B eng/laboratory/delivery.py check --directory $trial --site $root --report "$evidence/delivery.md"
} finally {
    Pop-Location
}
```

For human checks run `& $py -B eng/laboratory/trial_preview.py $root --port 8406` and open `http://127.0.0.1:8406/trial.html`. In another terminal use port 8407 with `--fault` for the missing loader. After the failed retry, press Enter in that terminal to restore it. Return to the focused button and press Space. Stop the fault server with another Enter and the normal preview with Ctrl+C. Use only public inputs. Remove any temporary USB reverse mapping and restore changed settings.

## Automated results

Windows 11 build 26300, SDK 10.0.405, runtime 10.0.16, Python 3.13.17, Playwright 1.66.1. Locked restore and warning-free Release build succeeded. All 2,182 .NET tests passed including the fixed fixtures and MVC suite. The engineering checkout also passed the Release build, 2,182 .NET tests, the 50-page site build and 183 site tests.

| Evidence | Observed |
| --- | --- |
| [Parity](evidence-406/parity.md) | 606 passed across Chromium 161.0.8219.4 and Firefox 162.0.1. All 71 deep links, valid and invalid edits in three locales, signed values, ordered errors, focus, rapid changes, history and refresh. |
| [Accessibility](evidence-406/access.md) | 96 passed in Edge 159.0.4402.78 with axe-core 4.14.1. Keyboard, accessible names, forced colors, narrow layouts and touch emulation. Separate notice in Edge at 1280 and 320 pixels (forced colors at 320) had no axe violations or incomplete rules, no overflow and a working keyboard link to #laboratory. |
| [Delivery](evidence-406/delivery.md) | 100 passed across Chromium and Firefox. All 47 originals checked plain, gzip and Brotli. Includes blocked, missing, truncated, bit-altered and stale files, cache reuse, missing startup helper, missing CSS and recovery. |

**Clipboard boundary.** At maintainer request no system copy or paste was performed. On each host and in both parity browsers, Ctrl+A selected the full record for each clock. The selected text matched the fixture including signs and line breaks. Its request reproduced the record. The Edge keyboard check selected and reused the Clock 2 request. Clipboard transfer remains unverified on this candidate. Historical copy tests do not fill that gap.

### Privacy and failure behavior

Reviewed the published HTML policy, [startup script](https://github.com/cdcavell/RCDS/blob/a5a8d23bccca7356ea0a46bb47ef2f628e0cfd75/src/RCDS.WebAssembly/wwwroot/js/startup.js) and application source. The calculator uses local assets. The recovery fetches refresh the scripts and stylesheet. No analytics endpoint or application storage of inputs was identified. The initial URL **including its query** reaches the host, as does a refresh or reopened link. It can persist in history and logs. A no-referrer policy cannot prevent that. Use public specimens only.

[Loopback checks](https://github.com/cdcavell/RCDS/blob/a5a8d23bccca7356ea0a46bb47ef2f628e0cfd75/eng/laboratory/trial_checks.py) used fresh contexts for each clock in each engine. Each visit made 46 requests including the notice. Only the document carried the query. No external requests, referrers, automatic downloads, sockets or additional requests on a clock edit were observed. Cookie, local storage, session storage, Cache Storage, IndexedDB and service worker counts were zero. Ordinary HTTP caching and browser history remain possible. The first Firefox run flagged a CSP-blocked default favicon on the notice. An explicit empty data icon fixed it. The repeat had no console errors, page exceptions or CSP violations on the successful visits.

Faults can intentionally produce console errors. With a missing loader the first Tab reached Try again. Enter under the continuing fault showed Refresh failed in the same document, with focus retained and no form or result. After restoration Space recovered the Clock 2 query and record. The separate truncated dotnet.js retry also stayed in the same document in both tested versions. The earlier [#390 Firefox reload observation](../../docs/software-laboratory.md#startup-edits-and-static-delivery-issue-390) was not reproduced for that case. Do not generalize across versions or faults. Missing startup.js leaves the static loading instructions and needs reload. Missing CSS still allowed correct results. Local MVC instructions remained available on failed startup.

For the site checks run `python -B eng/site/build_site.py --out "$evidence/site"` and `python -B -m unittest discover -s eng/site`. The normal browser tests use fresh temporary contexts. No raw captures, device IDs or speech recordings are retained in the repository.

## Human observations

Maintainer testing on Windows 11 with Edge. Narrator language, voice, punctuation level and scan mode were requested but not reported.

1. Keyboard only, Narrator off, 100% zoom. Passed focus on the three notice links, Clock 1, invalid Reading -17, error link back to Reading, correction to 1, Clock 2 and browser Back and Forward.
2. Edge at 200% and 400% zoom, then Night sky contrast. Sign, selector, focus and recovery passed. Original settings restored.
3. Narrator. No issues reported on the signed bounds of the three fields, -17, error recovery, one half versus minus one half, probability one half and reproduction record signs.
4. Narrator on the separate fault preview announced the initial failure and the retry failure. Focus remained on Try again. After restoration Space recovered Clock 2, minus one half and probability one half without a stale error. Narrator was restored.

Physical phone, Android 16 with Chrome 159.0.8154.112, connected to loopback over USB. For an authorized test device, use `adb reverse --no-rebind tcp:8406 tcp:8406` and the same command with 8407 for the fault preview. After testing, remove only the mappings created for the rehearsal with `adb reverse --remove tcp:8406` and `adb reverse --remove tcp:8407`.

5. Clock 2, probability, record, rotation and recovery from -17 passed. **The selector description still clipped at maximum font size.** The particle number remained visible. Retain this limitation from #389. The original font size was restored.
6. TalkBack. No issues reported with the three signed bounds, -17, error link, correction, both clocks, probability and record. Language, voice, punctuation and navigation mode were requested but not reported.
7. TalkBack announced both startup and retry failures. Try again remained reachable without a stale result. Once the loader returned, double-tapping recovered the Clock 2 result and probability without a stale failure. TalkBack was restored. Both temporary USB mappings and previews were removed.

These observations cover the tested configurations only. Clipboard transfer and exact speech settings remain evidence gaps. Keep the client local and review these limitations before any exposure decision.

Prepared with OpenAI Codex (AI) assistance. Human observations are maintainer reports, separate from automation.
