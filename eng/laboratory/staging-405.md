# RCDS-007 offline staging and withdrawal

[Step #405](https://github.com/cdcavell/RCDS/issues/405) of [#402](https://github.com/cdcavell/RCDS/issues/402) follows the [#403 baseline](pages-trial.md) and [#404 servicing review](browser-servicing.md). **Local only.** Candidate [54d5e54](https://github.com/cdcavell/RCDS/commit/54d5e548001077ec8f785682b6b5d44c1cbe4d62) includes both merged prerequisites. The staging tool, evidence and later changelog entry are outside that candidate. No change to the project site builder, Pages workflow, application or research status.

## Reproduce in a disposable directory

Run from the root of the checkout containing this note and the candidate commit. Windows x64, PowerShell 7.7.0, SDK 10.0.405, browser pack 10.0.16, no optional wasm-tools, Python 3.13.17. Use the [site requirements](../site/requirements.txt) with `python -m pip install --require-hashes --no-deps -r eng/site/requirements.txt`. The separate Playwright interpreter below uses Playwright 1.66.1 with Chromium 161.0.8219.4. Provision dependencies before the loopback test. Restore needs a working NuGet feed.

```powershell
$work = Join-Path ([IO.Path]::GetTempPath()) ([guid]::NewGuid().ToString())
$py = (Get-Command python).Source
# For a new browser environment use a separate venv and set $py to its Python.
# & $py -m pip install playwright==1.66.1
# & $py -m playwright install chromium
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$tool = (Resolve-Path eng/laboratory/stage_pages.py).Path
$rev = '54d5e548001077ec8f785682b6b5d44c1cbe4d62'
git clone --no-local --no-checkout . "$work/source"
Push-Location "$work/source"
try {
    git remote set-url origin https://github.com/cdcavell/RCDS.git
    git -c core.autocrlf=true checkout --detach $rev
    if (git status --porcelain) { throw 'Dirty candidate' }
    dotnet restore --locked-mode
    dotnet build -p:ContinuousIntegrationBuild=true -p:DebugType=None -p:DebugSymbols=false -c Release --no-restore -warnaserror
    dotnet publish src/RCDS.WebAssembly -p:ContinuousIntegrationBuild=true -p:DebugType=None -p:DebugSymbols=false -c Release --no-restore -o "$work/publish"
    python -B eng/site/build_site.py --out "$work/site"
    dotnet test --solution RCDS.slnx -c Release --no-build
    if (git status --porcelain) { throw 'Changed candidate' }
    try {
        Add-Content -LiteralPath CONTRIBUTING.md -Value "`nOffline withdrawal sentinel 405."
        python -B eng/site/build_site.py --out "$work/newer"
    } finally {
        git restore --worktree -- CONTRIBUTING.md
    }
} finally {
    Pop-Location
}
& $py -B $tool $work
```

The final command assembles and serves all three trees on a single ephemeral loopback port, checks them and stops. For interactive inspection append `--serve` to that command **on the first invocation**. After the checks it opens the disposable trial copy on a new loopback port until Enter. Use a fresh directory each run. For checks on this PR itself also run `python -B eng/site/build_site.py --out "$work/prsite"` and `python -B -m unittest discover -s eng/site` from the engineering checkout.

## Artifact and results

The [tab-separated inventory](staging-405.tsv) lists SHA-256, byte length and artifact-relative path. Baseline uses the `site` rows, trial adds only `add` rows, withdrawal replaces only the `edit` row in baseline. Hash each tree by the sorted UTF-8 manifest convention in #403. The script checks every input against this record before copying and checks each finished tree against its inputs. Any mismatch requires investigation and a new reviewed record for a changed candidate. Never regenerate expected hashes just to pass.

| Tree | Files | Bytes | Manifest SHA-256 |
| --- | ---: | ---: | --- |
| Documentation | 61 | 8113029 | `0e1a91a76f37adac9e7ab14a1bbabb111035c8eba54ddd80f936ad7f4f6f9a8e` |
| Combined | 202 | 24200277 | `061bea2d59ad06e567b438c61108433d09c0345290145dae31e2f83073d99e71` |
| Withdrawal with edit | 61 | 8113070 | `e7874ba2ee7e31b89de801f2b5dd01b34843dc033f30c93315490ac29e09f507` |

The artifact root is the **contents** of each local `RCDS` folder. Mount it at `/RCDS/`. Exclude the builder marker and all publish-root files outside `wwwroot`. Strip exactly one `RCDS/` from the published path. Only `Laboratory/Rcds007/` is added. The existing [delivery server](https://github.com/cdcavell/RCDS/blob/a5a8d23bccca7356ea0a46bb47ef2f628e0cfd75/eng/laboratory/delivery.py) maps both prefixes into this same physical tree. No client link or fallback was introduced.

The 47 originals total 9,547,366 bytes, their 47 gzip files 3,675,643 and 47 Brotli files 2,864,239. The expected original types are `text/html`, `text/css`, `text/javascript`, `application/wasm` and `application/octet-stream` for ICU data. Sidecars are stored alongside each original. Encoded delivery would require the original MIME type and matching Content-Encoding. The rehearsal uses plain delivery and verifies sidecar bytes separately. It makes no assumption about Pages negotiation, caches, propagation or speed.

### Rejected builds and correction

The initial local rehearsal passed navigation but a second clean build failed the hash check. The three project assemblies, dotnet.js and their sidecars differed (12 files). CI path normalization alone left six differences. Inflating the MPDB payload in RCDS.WebAssembly.wasm and its embedded source records exposed absolute checkout paths in four Razor-generated sources. A scan for loose PDB files or plain strings misses this. The default and CI-only builds are disqualified. Nothing was uploaded.

For this candidate only, pass the two debug overrides above to both build and publish. The tool rejects the MPDB marker in any WASM before assembly. Two separate clean Windows checkouts then matched across all 141 files. No embedded portable PDB marker remained. All 94 sidecars decoded byte for byte to their originals using GZipStream and BrotliStream. The #404 pattern scan found only the existing localhost fallback, loader symbol references and virtual filesystem path. This bounded check does not certify future builds or other platforms.

### Local checks

- Locked restore, warning-free Release build, publish and 2,182 .NET tests passed. The PR site build rendered 50 pages and the site suite passed.
- Both corrected rehearsals passed. Each served all documentation files by exact path and compared response hashes, including home, the Laboratory anchor in home, software guide, preprint, archived examples, robots and 404. Byte identity preserves existing link targets in the markup. External sites were outside the check.
- Chromium opened a direct query without the trailing slash, followed the query-preserving redirect and resolved the exact base. Switching clocks, refreshing, Back and Forward restored the matching URL and record. Incorrect case, a doubled prefix, unknown routes and missing assets returned the original 404 without a site-wide rewrite.
- Before staging and after the same-origin switch to fresh edited documentation, all 141 client paths and both forms of the entry URL returned the ordinary 404. The only changed documentation file was contributing.html with the temporary sentinel. No source edit persisted.
- Separate negative checks rejected a case collision, extra web.config, changed client entry, unexpected second documentation edit and a build with embedded symbols. All fixtures stayed local.

## Future controls and withdrawal

These are proposals for #409, subject to an explicit infrastructure exception and separate authorization. Keep ordinary pushes, dispatches and releases documentation-only. Keep PRs non-deploying. Retain SHA-pinned actions, no default permissions, contents read only for build, Pages and OIDC write only for the protected main deploy job. Never grant a PR token deployment privileges.

1. Require a one-use main dispatch bound to the reviewed commit, artifact digest, operator, UTC window and run attempt. Check again immediately before deployment. Reject a changed main tip, expired or reused approval, rerun, queued stale job or missing operator. Use the shared Pages concurrency group and a fresh whole artifact. Never overlay a previous deployment. If these controls cannot be enforced, defer.
2. Treat any unrelated main merge as ending the window. A path-filtered merge may produce no deployment. In that case explicitly dispatch the ordinary build on current main. At expiry or any stop condition in #403, halt promotion, revoke trial eligibility, check queued and active runs and prevent a delayed trial overwrite. Remove any temporary link and logic through review. Build fresh documentation from current main, retain unrelated edits, compare its manifest and deploy through existing protected controls.
3. Verify the active deployment revision and repeat the site, anchor, client and missing-file checks from fresh and warm clients, including the next ordinary deployment. Expect asynchronous propagation. No measured upper bound exists here. An open tab can keep running and cached or downloaded files can survive withdrawal. Check mixed versions and stale responses until resolved. Record timestamps and residual exposure under #411.
4. Escalate immediately to repository maintainer @cdcavell and the named backup for stale exposure, failed removal or loss of coverage. The operator should contact GitHub Support for persistent Pages delivery problems and use a private security channel for sensitive findings. Ownership, backup and response deadline still require explicit acceptance before any trial.

Prepared with OpenAI Codex (AI) assistance.
