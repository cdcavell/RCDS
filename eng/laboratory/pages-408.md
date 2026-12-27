# GitHub Pages delivery observations for RCDS-007

[Issue #408](https://github.com/cdcavell/RCDS/issues/408) under [#402](https://github.com/cdcavell/RCDS/issues/402), 2026-12-27 UTC. **Hosting unverified. Public calculator blocked.** Only existing documentation and expected missing paths were read. No representative probe was authorized, added or deployed. There is no probe to remove. This review leaves the [#407 no-go](performance-407.md) in effect and does not make the #409 decision.

## Evidence and disposition

| Question | Finding | Status |
| --- | --- | --- |
| Does the existing documentation work at the project prefix? | Home, CSS, nested preprint, SVG, guide, archived examples, changelog and robots returned the expected bytes. The root without a slash redirected once by 301 to [the project root](https://cdcavell.github.io/RCDS/). | Pass for tested paths |
| Are misses distinct from calculator content? | Wrong-case `assets/Site.css`, absent `docs/missing-408.html` and `Laboratory/Rcds007/` returned 404 and the deployed 404 body in all three explicit modes and both browsers. | Pass for tested paths |
| Does negotiation yield compressed files? | Both browsers offered gzip, deflate, br and zstd and received gzip for the traced HTML and CSS. Explicit br requests received identity throughout. An offer of br still permits identity. Even gzip requests returned identity for the 81-byte robots file. | gzip observed for selected assets. No Brotli observed |
| Can the host reliably deliver the actual client? | Neither artifact contained .wasm, .js, .dat, .br or .gz files. No evidence about sidecar selection, executable MIME, large binary compression or a coordinated client update. | Unverified |
| Is any delivery qualified for this build? | No mode passed both constrained medians in #407. | Fail |

[GET table](evidence-408/get.tsv) and [browser trace summary](evidence-408/browser.tsv) contain only public observations. The comparison used the ordinary Pages artifacts of [03aad5a, run 52138644720](https://github.com/cdcavell/RCDS/actions/runs/52138644720) (`old`) and [d86748b, run 52141095352](https://github.com/cdcavell/RCDS/actions/runs/52141095352) (`new`). Each contained 61 files. The two changed hashes were the changelog and the preprint HTML, whose generated source link changed revision. For each response with a body, compare the decoded SHA-256 with the corresponding tar member, using index.html for the root and 404.html for misses. All matched. `old+new` means the hashes coincide. `-` means absent or unavailable, including no Content-Encoding for identity bodies. A 304 has no new body.

| File | Identity bytes | gzip offer, body bytes | br offer, body bytes |
| --- | ---: | ---: | ---: |
| Home | 71,982 | 18,449 | 71,982 |
| assets/site.css | 8,685 | 2,748 | 8,685 |
| docs/paper/preprint.html | 376,314 | 72,016 | 376,314 |
| Updated changelog | 263,428 | 67,320 | 263,428 |
| robots.txt | 81 | 81 | 81 |

### Cache and update

The #416 documentation deployment was already running. We observed the transition without triggering a deployment or changing any file on the host. This was a natural update, not a controlled binary replacement.

1. At 16:56:44 the identity changelog was 263,138 bytes. Both browsers loaded that revision at 16:57:09 and reused it on the warm visit. The updated representation showed Last-Modified 16:57:17.
2. At 16:57:37 a GET carrying the previous identity ETag returned 200 and the 263,428-byte replacement. The existing browser contexts still reused the old changelog on revisit with zero transfer. Fresh contexts received the new hash. This shows overlapping versions across readers. It does not establish compatibility between a cached loader and updated assemblies in one page.
3. Successful assets advertised `Cache-Control: max-age=600` and `Vary: Accept-Encoding`. Changelog and stylesheet returned strong identity and weak gzip ETags. Matching If-None-Match on each of the three offers returned 304 for both paths. This differs from the #405–#407 loopback server's forced revalidation. A ten-minute freshness lifetime is not a promise of propagation or immediate withdrawal.
4. In Chromium and Firefox, selecting Laboratory reached `#laboratory`. Following its interactive guide link reached the correct guide bytes. The request Referer and document.referrer were the project root without the fragment. Network stylesheet requests likewise carried the same-origin page URL. There were no private inputs or calculator queries. The [#406 no-referrer check](staged-checks-406.md) was local. Neither this trace nor a no-referrer policy prevents the host receiving a direct query.

### Repeat the read-only checks

Windows 11, PowerShell 7, curl 8.23.0 with Schannel, Python 3.13.17, Playwright 1.66.1, Chromium 161.0.8219.4 and Firefox 162.0.1. Use an empty temporary directory and the repository's GitHub CLI context. While available, download each run's `github-pages` artifact with `gh run download RUN_ID -n github-pages -D DIRECTORY`. Inspect artifact.tar without deploying it. For example, from the temporary directory:

```powershell
$url = 'https://cdcavell.github.io/RCDS/assets/site.css'
foreach ($mode in 'identity','gzip','br') {
    curl.exe -sS --proto '=https' -L --max-redirs 3 -H "Accept-Encoding: $mode" -D "$mode.headers" -o "$mode.body" -w '%{url_effective} %{http_code} %{num_redirects} %{size_download}' $url
}
```

Repeat for the GET table's URLs and add `-H "If-None-Match: $tag"` using the corresponding response validator. Keep the body encoded during transfer, then decompress according to the actual header before hashing. GET sizes exclude headers and refer to the final response. Table order groups the transition and redirect first. Response Date and Age can reflect cached metadata.

In fresh headless contexts navigate to changelog twice, then revisit after an independently authorized update. In another fresh context visit home, preprint and changelog in that order and repeat. Record Playwright response headers and decoded body hashes plus navigation and resource timing transferSize, encodedBodySize, decodedBodySize and redirectCount. Browser transferSize includes browser-estimated overhead. Zero transfer on a repeat denotes reuse, not an empty representation. Cached resource headers can describe the original fetch. The cold phase starts with a new context, so CSS can already be cached at the second navigation. No expiry interval or geographic coverage was measured.

## Contingent inert probe design only

**Do not publish this now.** [#407](performance-407.md) found constrained medians of 16.498 s / 568 ms identity, 9.681 s / 765 ms gzip and 8.206 s / 749 ms Brotli. The limits are 10 s and 500 ms. Identity misses both. Compression cannot fix an edit with no network requests. One original phone Brotli attempt also failed. Keep the documented local paths. Reconsider a probe only after a separately authorized candidate clears the performance gates and the [#403 controls](pages-trial.md) are accepted.

If separately approved, use a single disposable nested directory `Laboratory/DeliveryCheck408/` with no index, link, input, executable logic or real client data. Use a valid inert WASM module with custom padding only, comments for text files and synthetic bytes for the data file. Match the [#405 inventory](staging-405.tsv) approximately in size and compressibility, for example within 5% per representation as a proposed tolerance. Record actual hashes and sizes in advance.

| Proposed relative path | Expected type | Original / gzip / br target bytes |
| --- | --- | ---: |
| _framework/sample.wasm | application/wasm | 3,002,854 / 1,208,193 / 976,823 |
| _framework/sample.js | JavaScript MIME, e.g. text/javascript | 48,763 / 14,920 / 13,091 |
| _framework/sample.dat | application/octet-stream | 550,832 / 220,093 / 143,983 |
| css/sample.css | text/css | 2,214 / 845 / 661 |

- Compare originals alone and then with .gz and .br siblings, requesting the **original URL** each time. Capture actual coding, MIME, validators, Vary, cache state and decoded hashes under each offer and normal browsers. Direct sidecar downloads cannot demonstrate negotiation. Test path case, misses and redirects, one approved same-name A/B content change, a retained A tab versus a new B tab and conditional GETs. A test of static bytes cannot validate runtime startup, integrity enforcement, retry, accessibility, phone speed or the complete application request graph.
- Proposed owner @cdcavell or an explicitly accepted delegate, with a named backup. Before any merge require recorded authorization for files, variants, exact UTC window, removal PR number, owner and any freeze exception. No workflow change proposed. Prepare and review a removal PR deleting just that directory before publication. No such PR has been opened. Treat all unlinked contents as public.
- Proposed expiry within one hour of first exposure, earlier on completion, failed checks, lost operator coverage or cancellation. Reserve time to withdraw before expiry. Check queued jobs and merge the prepared removal against current main through existing controls. Verify ordinary 404s for originals and siblings in new and retained contexts, confirm the next artifact excludes them, preserve newer docs and record cached remnants separately. Escalate residual exposure immediately to the maintainer and GitHub Support. No fallback domain, CDN or workflow bypass.

Prepared with OpenAI Codex (AI) assistance.
