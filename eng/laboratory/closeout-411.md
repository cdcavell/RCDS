# RCDS-007 Pages trial closeout

**Deferred before publication.** The maintainer's [written decision](decision-409.md) sent [#402](https://github.com/cdcavell/RCDS/issues/402) directly to [#411](https://github.com/cdcavell/RCDS/issues/411). No trial or representative probe went live. No temporary public link, file, operator window or workflow change required rollback. No removal deployment was run. The local notice and test tools remain engineering materials outside the site. Both [local launch paths](../../docs/software-laboratory.md#two-supported-ways-to-run-rcds-007-and-closeout-record-issue-391) remain supported.

## Decision matrix

The evaluated [54d5e54 candidate](https://github.com/cdcavell/RCDS/commit/54d5e548001077ec8f785682b6b5d44c1cbe4d62) used SDK 10.0.405, runtime 10.0.16 and the [202-file staging manifest](staging-405.tsv). The [#391 decision](https://github.com/cdcavell/RCDS/pull/401) and earlier studies remain historical. Closing the evaluation does not qualify this candidate for publication.

| Step | Disposition and remaining risk |
| --- | --- |
| [#403](https://github.com/cdcavell/RCDS/issues/403) · [PR #412](https://github.com/cdcavell/RCDS/pull/412) | [Scope and controls](pages-trial.md) recorded. No infrastructure exception granted. |
| [#404](https://github.com/cdcavell/RCDS/issues/404) · [PR #413](https://github.com/cdcavell/RCDS/pull/413) | [Servicing](browser-servicing.md) passed at audit time. Plain string scans missed paths inside embedded symbols. Reject default publishes for exposure. |
| [#405](https://github.com/cdcavell/RCDS/issues/405) · [PR #414](https://github.com/cdcavell/RCDS/pull/414) | [Symbol-free assembly and local withdrawal](staging-405.md) passed twice, preserving a newer documentation edit. Live rollback untested. |
| [#406](https://github.com/cdcavell/RCDS/issues/406) · [PR #415](https://github.com/cdcavell/RCDS/pull/415) | [Local parity, recovery, privacy and accessibility](staged-checks-406.md) passed within tested scope. Maximum phone font size clipped the selector description. Speech settings and actual clipboard transfer remain unverified. Direct queries can reach logs and history. |
| [#407](https://github.com/cdcavell/RCDS/issues/407) · [PR #416](https://github.com/cdcavell/RCDS/pull/416) | [Performance failed](performance-407.md). All 15 constrained first edits exceeded 500 ms. The unresolved phone failure is retained below. |
| [#408](https://github.com/cdcavell/RCDS/issues/408) · [PR #417](https://github.com/cdcavell/RCDS/pull/417) | [Documentation checked](pages-408.md). Cached older content persisted. Client MIME, negotiation, live performance and mixed-version recovery remain unverified. No probe approved. |
| [#409](https://github.com/cdcavell/RCDS/issues/409) · [PR #418](https://github.com/cdcavell/RCDS/pull/418) | [No-go](decision-409.md). Retain local use. |
| [#410](https://github.com/cdcavell/RCDS/issues/410) | **Unexecuted** by decision. No implementation PR or exposure. |
| [#411](https://github.com/cdcavell/RCDS/issues/411) | Documentation-only state and local availability verified below. The deployment following this review is still pending. |

### Performance evidence

Median cold start / first valid edit in milliseconds. The linked tables retain individual samples, ranges, revalidation, errors and later edits. Limits were 10,000 / 500 ms for constrained Chromium and phone, with no failed attempts. Do not pool environments.

| Environment | Identity | gzip | Brotli |
| --- | ---: | ---: | ---: |
| [Chromium 161 limited](evidence-407/desktop.md), 5/1 Mbps, 100 ms latency, 4× CPU slowdown | 16,498 / 568 | 9,681 / 765 | 8,206 / 749 |
| [Chromium 161 unthrottled](evidence-407/desktop.md) | 731 / 89 | 766 / 87 | 802 / 94 |
| [Firefox 162 unthrottled](evidence-407/desktop.md) | 947 / 133 | 944 / 130 | 924 / 146 |
| [Android 16 Chrome 159 over USB](evidence-407/phone.md) | 824 / 80 | 782 / 82 | 757 / 79 (four completed) |

One phone Brotli attempt raised a RuntimeError without phase data. The [five separate diagnostic runs](evidence-407/phone-diagnostic.md) passed at 754 / 85 ms median. They do not erase the failure. USB results do not predict public delivery.

## Verification on 2026-12-27 UTC

**Ordinary deployment.** GitHub Actions executed the [main push workflow](https://github.com/cdcavell/RCDS/actions/runs/52141095352) for d86748b, with cdcavell recorded as deployment creator. Deployment 8884813646 ran its deploy job from 16:57:13 to 16:57:22 and reported success at 16:57:23. This was the #416 documentation update, not a trial. The subsequent #417 and #418 merges touched only engineering files outside Pages triggers.

Downloaded [artifact 17989115376](https://github.com/cdcavell/RCDS/actions/runs/52141095352/artifacts/17989115376) with `gh run download 52141095352 -n github-pages` into temporary storage. Its 61-file manifest digest using the [#403 convention](pages-trial.md) was `f30a56ad98ebeb757afbc1060742c4ddc30b535664e51ecaa2dc8b93d6776eac`. No Laboratory subtree, notice, script, WASM, locale payload or compressed sidecars. No trial-specific change to the [Pages workflow](../../.github/workflows/pages.yml).

**Public checks, 17:22:26–17:22:47.** Playwright 1.66.1 used Chromium 161.0.8219.4 and Firefox 162.0.1. In each brand-new context visit the list below, then repeat in that same context with cache intact. Compare final URL, status and SHA-256 of the decoded body with the artifact. No previously exposed trial session exists.

- Seven 200s per pass. [Home](https://cdcavell.github.io/RCDS/), software guide, preprint, archived examples, changelog, stylesheet and robots all matched. Laboratory navigation reached `#laboratory` and the interactive guide link remained present.
- Eighteen 404s per pass, each matching the site 404 rather than a calculator fallback. Under `Laboratory/Rcds007/` check the entry with and without slash, both `?reading=1&zero=0&compare=5&clock=1` and clock 2, index.html, css/app.css, js/startup.js and the _framework files dotnet.js, blazor.webassembly.js, RCDS.Core.wasm, dotnet.native.wasm, icudt_EFIGS.dat and both native .br and .gz sidecars. Also check `Laboratory/DeliveryCheck408/_framework/sample.wasm`, `trial.html`, `docs/missing-408.html` and `assets/Site.css`.
- Home and CSS advertised 600 seconds of freshness, expiring at 17:32:28 in the sampled responses. The absent entry had no explicit Cache-Control or Expires, with observed Age 0–13 seconds. No public client cache lifetime exists to measure. Browser and edge state elsewhere cannot be certified. Previously downloaded copies cannot be recalled. No public residue was observed.

**Local checks.** Windows 11, Python 3.13.17 and .NET SDK 10.0.405. The software revision was [fa032a5](https://github.com/cdcavell/RCDS/commit/fa032a56d89daf276ae7a5c768753737bcfc4b87). With a fresh temporary output directory `$ev`:

```powershell
dotnet restore --locked-mode
dotnet build -c Release --no-restore -warnaserror
dotnet publish src/RCDS.WebAssembly -c Release --no-restore -o "$ev/local"
dotnet test --solution RCDS.slnx -c Release --no-build
python -B eng/site/build_site.py --out "$ev/site"
python -B -m unittest discover -s eng/site
```

The Release build and 2,182 .NET tests passed. Using the [existing loopback helpers](https://github.com/cdcavell/RCDS/blob/a5a8d23bccca7356ea0a46bb47ef2f628e0cfd75/eng/laboratory/parity.py), GET the [31 MVC routes](../../docs/software-laboratory.md#mvc-route-and-file-inventory) without redirects. All returned 200. Serve the separate local publish's wwwroot and compare the two clock queries above on both hosts. Both browsers returned matching reproduction records including the exact revision.

All 183 site tests passed. The ordinary builder rendered 50 pages with the same 61 deployable paths after excluding the local marker. All 3,021 same-origin href and src references resolved, including directory indexes and HTML anchors. After normalizing line endings, differences from the deployed snapshot were confined to the guide, changelog and generated preprint source link. No unrelated update was reverted.

## Parent disposition

The maintainer directed deferral and closeout under #409. Parent #402 remains open pending the maintainer’s final disposition and verification of the ordinary deployment after merge. This PR does not close #402 or execute #410.

After merge, verify the resulting normal Pages run and artifact against its own revision, repeat the public checks and confirm the updated guide. If content remains or verification fails, keep #402 open, track the discrepancy and escalate to the maintainer immediately. Permanent hosting, another explorer, research activation or a release requires separate authorization.

Prepared with OpenAI Codex (AI) assistance.
