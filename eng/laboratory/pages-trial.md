# RCDS-007 Pages trial scope and baseline

[Step 1, #403](https://github.com/cdcavell/RCDS/issues/403) of [#402](https://github.com/cdcavell/RCDS/issues/402). **Local support only. Public trial on hold.** This engineering note records the starting point and proposes tests. It does not authorize a probe, infrastructure change or deployment.

The question is whether a reader could run the existing two-spin calculator without installing .NET. Limit the candidate to the standalone RCDS-007 client and, if later approved, one temporary link in the Laboratory section. Preserve the shared C# implementation, every MVC route, all existing site content and [independent review #204](https://github.com/cdcavell/RCDS/issues/204). Exclude other explorers, APIs, custom origins, redirects, telemetry, service workers and releases.

## What is published today

The clean baseline was [d962b4b1f4c180b3af204fc5ac74200e2f27b94b](https://github.com/cdcavell/RCDS/commit/d962b4b1f4c180b3af204fc5ac74200e2f27b94b) on main. Both jobs in [run 52127072777](https://github.com/cdcavell/RCDS/actions/runs/52127072777) succeeded. The following observations come from source, GitHub configuration, the downloaded artifact and local tests. No request was made to the public site for this step.

1. [pages.yml](../../.github/workflows/pages.yml) builds on pull requests and pushes to main matching **any** of `site/**`, `docs/**`, `literature/**`, `eng/site/**`, `RESEARCH_STATUS.md`, `CHANGELOG.md`, `CONTRIBUTING.md` or `.github/workflows/pages.yml`. A documentation-only merge can therefore publish the entire site. Manual dispatch on main can also deploy without a path change. A rerun of an eligible deployment must be treated as publication. Changes only under `src/`, `eng/laboratory/`, `eng/README.md` or the root README do not match these filters.
2. Permissions default to none. The Ubuntu 24.04 build has only contents read, checks out without persistent credentials, installs hash-pinned Python dependencies, runs the site tests and builds into `$RUNNER_TEMP/site`. [build_site.py](../site/build_site.py) copies `site/` except README files, renders the three root Markdown inputs and eligible Markdown below `docs/` (README becomes index, hidden and underscore directories are skipped), emits the references and bibliography, and writes the sitemap.
3. The upload step packages that output as `github-pages`. Pull requests can build and upload but cannot deploy. The deploy job needs a successful build, a non-PR event and `refs/heads/main`. Only this job has Pages write and ID-token write. Shared Pages concurrency lets a running deployment finish. Superseded PR runs can be cancelled.
4. The repository uses the workflow source. The `github-pages` environment had a custom branch policy for main only and no reviewer rule in the returned protection list. Main has PR, status, scanning and linear-history rules. A branch restriction does not enforce trial approval or expiry. Check settings again at each decision, including outstanding runs that could overwrite a rollback.

### Artifact and routes to preserve

[Artifact 17983545374](https://github.com/cdcavell/RCDS/actions/runs/52127072777/artifacts/17983545374) contained 61 regular files, 8,069,654 bytes, with 61 distinct case-folded paths. There were 50 generated HTML pages plus index and 404, and nine other files. The SHA-256 of the sorted file manifest was `bc9c7ce2d0401168a9837dd24db4e171223cb3d4e14ba062d01f53c06a588108`. For each regular tar member remove the leading `./`, sort by path, then concatenate lowercase SHA-256 of the original bytes, two spaces, path and LF, encoded as UTF-8. Hash that stream. This identifies the contents even after the Actions download expires.

The artifact excludes the local `.rcds-site-build` marker, the repository README, source projects, tests, build tools, publish directories and all client files. No existing file or folder occupies `Laboratory/`, even ignoring case. Before adding assets, reject duplicate paths, case-only collisions, file/directory conflicts, links escaping the root or differences outside the approved allowlist.

| Surface | Baseline and required behavior |
| --- | --- |
| Project root | `https://cdcavell.github.io/RCDS/` maps to the artifact root. The Laboratory navigation link targets `#laboratory` in `index.html`. Keep the section and its link to `docs/software-laboratory.html#interactive-laboratory-issue-93`. |
| Existing content | Preserve relative URLs, fragments and assets including `docs/paper/preprint.html`, `docs/investigations/RCDS-007.html`, `docs/rcds-007-review-packet.html`, `docs/archived-finite-examples.html`, `changelog.html`, `references.html`, `literature/bibliography.bib`, `robots.txt` and `sitemap.xml`. The current robots file allows crawling. An unlinked URL is public. |
| Proposed client | The [project base](https://github.com/cdcavell/RCDS/blob/a5a8d23bccca7356ea0a46bb47ef2f628e0cfd75/src/RCDS.WebAssembly/RCDS.WebAssembly.csproj) and [HTML base](https://github.com/cdcavell/RCDS/blob/a5a8d23bccca7356ea0a46bb47ef2f628e0cfd75/src/RCDS.WebAssembly/wwwroot/index.html) agree. Map the contents of published `wwwroot/RCDS/Laboratory/Rcds007/` to artifact `Laboratory/Rcds007/`. Pages supplies `/RCDS/` once. Require exact case, a trailing slash, and query preservation on slash correction, direct entry and refresh. |
| Negative controls | Before exposure and after removal, the candidate path must be absent. At all times preserve ordinary 404 status and the return link in `404.html` for unknown pages, wrong case, missing resources, nested path segments and a doubled project prefix. No global SPA rewrite. |
| Local MVC | [Controller](../../src/RCDS.Web/Controllers/LaboratoryController.cs) and [complete route inventory](../../docs/software-laboratory.md#mvc-route-and-file-inventory). Keep `/Laboratory`, prefixes Rcds001–007 and Rcds013, and respectively 2, 5, 4, 2, 5, 2, 0 and 2 subordinate GETs. All 31 returned 200 without a redirect locally. The MVC calculator remains at `/Laboratory/Rcds007`. |

### Reproducing the baseline

On Windows with SDK 10.0.404, Python 3.13.17, Markdown 3.11.4 and latex2mathml 3.81.1, use a clean checkout of the pinned commit and the [site dependencies](../site/requirements.txt). Use fresh temporary output directories. These commands inspect the existing run and build locally.

```powershell
gh run download 52127072777 -R cdcavell/RCDS -n github-pages -D "$env:TEMP/rcds403-baseline"
tar -tf "$env:TEMP/rcds403-baseline/artifact.tar"
gh api repos/cdcavell/RCDS/pages
gh api repos/cdcavell/RCDS/environments/github-pages
gh api repos/cdcavell/RCDS/environments/github-pages/deployment-branch-policies
gh api repos/cdcavell/RCDS/rules/branches/main
dotnet restore RCDS.slnx --locked-mode
dotnet build RCDS.slnx -c Release --no-restore -warnaserror
dotnet test --solution RCDS.slnx -c Release --no-build
python -B -m unittest discover -s eng/site
```

In a disposable shell set `GITHUB_REF=refs/heads/main` and `GITHUB_SHA` to the pinned SHA for the local site build only. Run `python -B eng/site/build_site.py --out artifacts/site`. The first Windows comparison differed on 51 files. Normalizing CRLF to LF left one difference because the local preprint linked to main. With the two build variables all 61 matched after newline normalization. Retain raw hashes for real delivery checks.

On loopback, [delivery.serve](https://github.com/cdcavell/RCDS/blob/a5a8d23bccca7356ea0a46bb47ef2f628e0cfd75/eng/laboratory/delivery.py) with an empty client root and the rebuilt site returned 200 for the root, robots, sitemap and the software guide and the six HTML paths in the existing-content row. The six negative requests below returned 404 with the site's exact 404 body. Repeat using the paths relative to `/RCDS/`. [parity.serve_mvc](https://github.com/cdcavell/RCDS/blob/a5a8d23bccca7356ea0a46bb47ef2f628e0cfd75/eng/laboratory/parity.py) served the Release MVC DLL independently for the controller GET checks.

```text
missing.html
Laboratory/
Laboratory/Rcds007/?reading=1&zero=0&compare=5&clock=2
laboratory/rcds007/
Laboratory/Rcds007/reading/1
RCDS/Laboratory/Rcds007/
```

## Prior evidence and gates to reopen

[Studies #368](https://github.com/cdcavell/RCDS/issues/368), [#369](https://github.com/cdcavell/RCDS/issues/369) and [#370](https://github.com/cdcavell/RCDS/issues/370) inform the [decision history](../../docs/software-laboratory.md#maintainer-decision) and [performance comparison](../../docs/software-laboratory.md#startup-edits-and-static-delivery-issue-390). The historical [#382 backlog](https://github.com/cdcavell/RCDS/issues/382) established local use. Its [step and PR index](../../docs/software-laboratory.md#evidence) links the implementation and closeout. The table separates recorded observations from the proposed trial. Each next issue must replace **Unverified** with **Pass** or **Fail** only against linked evidence for the actual candidate. Keep unavailable checks unverified.

| Gate and baseline evidence | Prior outcome | Candidate status and evidence destination |
| --- | --- | --- |
| [#383 MVC](../../docs/software-laboratory.md#mvc-baseline-and-proposed-shared-boundary-issue-383), [#384 validation](../../docs/software-laboratory.md#shared-validation-library-issue-384), [#385 shared operation](../../docs/software-laboratory.md#shared-rcds-007-operation-issue-385) | Pass locally. MVC independent of client | Unverified — [#406](https://github.com/cdcavell/RCDS/issues/406) |
| [#386 static output](../../docs/software-laboratory.md#standalone-browser-client-issue-386), [#387 calculator](../../docs/software-laboratory.md#rcds-007-in-the-browser-client-issue-387) | Pass locally. No combined public build | Unverified — [#405](https://github.com/cdcavell/RCDS/issues/405) staging and removal rehearsal |
| [#388 parity and privacy](../../docs/software-laboratory.md#automated-parity-with-mvc-issue-388) | Pass locally, 71 cases and 600 checks. The initial query reaches the host | Unverified — [#406](https://github.com/cdcavell/RCDS/issues/406) |
| [#389 accessibility](../../docs/software-laboratory.md#accessibility-and-device-checks-issue-389), [#400 retry](https://github.com/cdcavell/RCDS/pull/400) | Pass on tested configurations, including Test 21. Retain selector clipping and missing speech metadata | Unverified — [#406](https://github.com/cdcavell/RCDS/issues/406) |
| [#390 local delivery](../../docs/software-laboratory.md#startup-edits-and-static-delivery-issue-390) | Pass for constrained gzip and Brotli at 7.56 and 6.42 s. **Fail** for plain at 14.86 s. First edits passed | Unverified — [#407](https://github.com/cdcavell/RCDS/issues/407) per mode |
| [Phone and public delivery gaps](../../docs/software-laboratory.md#startup-edits-and-static-delivery-issue-390) | Unverified for phone speed and actual host headers, caching and transfers | Unverified — [#407 phone](https://github.com/cdcavell/RCDS/issues/407), [#408 host](https://github.com/cdcavell/RCDS/issues/408) |
| [#391 dependency limits](../../docs/software-laboratory.md#evidence) | Unverified runtime applicability. The package audit did not cover the browser runtime | Unverified — [#404](https://github.com/cdcavell/RCDS/issues/404) |
| [#402 trial authority](https://github.com/cdcavell/RCDS/issues/402) | Local only. No public approval | Unverified — [#409 decision](https://github.com/cdcavell/RCDS/issues/409), [#410 live checks](https://github.com/cdcavell/RCDS/issues/410), [#411 withdrawal](https://github.com/cdcavell/RCDS/issues/411) |

### Proposed evidence contract

Keep one manifest per candidate outside the published tree. Include source and baseline SHAs, clean status, SDK, browser runtime, lock file digests, Python and browser versions, build commands, workflow revision, artifact identifier, digest and explicit approved path differences. List every file by case-sensitive destination, source, MIME, raw size, SHA-256, available encoded sizes and hashes and expected decoded hash. Record observed negotiation, redirects, headers and cache validators separately. Tie each result to the manifest, gate, environment, command, run, operator role, UTC time, sanitized observations, failures and issue or PR link. A changed binary, hosting policy or layout requires repeating affected checks.

**Proposed phone rule for maintainer review before sampling.** Carry the existing ≤10 s median cold start and ≤500 ms median first valid edit to the physical phone as a separate trial criterion. This is a proposed threshold, not a previous phone result. Record consent, phone model class, OS, browser, network route, cache controls and actual encoding. Use a physical phone on the staged USB loopback route first. Repeat on the approved public URL only during #410. Never combine phone, desktop, loopback and public samples.

- For each evaluated mode rotate order, run at least five independent cold sessions, and verify empty cache. Time navigation to the first frame with a usable form. In the same session record direct clock 2 query to visible result, warm reload, then first valid Calculate activation to the new focused visible result. Exclude typing. Record two further edits, rejection and recovery. Separate speech and Core time.
- Retain each sanitized sample, transfer bytes, request counts, ranges, medians, counts above each budget, failures and retries. A failure blocks that condition even if the remaining median passes. Require correct outputs, no edit requests and both medians within limits. Missing evidence stays unverified. Restore device settings. Do not post identifiers or raw recordings.
- Repeat the constrained desktop profile separately (Chromium, 5 Mbps down, 1 Mbps up, 100 ms latency, 4× CPU slowdown), plus unthrottled Chromium and Firefox. Block a mode that fails. If a necessary client can receive only a failing mode, stop. A compressed file in an artifact does not establish negotiated delivery.

## Decision and removal authority

**Proposed owner:** repository maintainer @cdcavell for the decision, operation and removal, subject to explicit acceptance or a named authorized delegate. **Blocker:** no accepted removal assignment or tested isolation is recorded here. Remain local only. Proposed maximum window is 24 hours with an operator available throughout. Set exact UTC start and expiry, a backup, an approved removal PR and a response limit in #409. Check at opening, before linking, at least hourly, after every deployment and at expiry. If coverage lapses, withdraw.

- #404–#407 are separate offline steps. Keep trial content out of `site/`, site inputs and uploaded artifacts. The current build cannot produce the client. Local staging needs no workflow change. A reproducible live build from source would require a change to the existing build path to publish and selectively assemble the client. No new workflow is proposed. Under the [infrastructure freeze](../../RESEARCH_STATUS.md#current-priority), obtain a recorded exception for the precise steps, files, triggers, permissions, expiry and removal **before** changing infrastructure. Keep PRs non-deploying and retain main-only protections.
- #408 begins read-only. Any public inert probe requires its own advance approval and cleanup. If representative host behavior cannot be established, stop. A probe never grants calculator approval.
- #409 must resolve every prerequisite and bind authorization to the exact candidate. Prefer an explicitly authorized main dispatch for a temporary build with ordinary builds remaining documentation-only. A later normal deployment ends the trial. Do not let another merge, dispatch or rerun silently republish it. If this cannot be guaranteed, defer. No trial link before live checks pass.
- In #410 stop on an unexpected deployment, changed manifest, failed check, accessibility or privacy regression, budget miss, missing operator, maintainer cancellation or expiry. The authorized operator halts promotion, checks queued and running jobs, and restores a reviewed documentation-only build from current main through existing controls. Remove the link, files and temporary logic without reverting newer documentation or disabling the whole site. A link removal alone is insufficient.
- #411 verifies deployment completion, absent paths, baseline links, MVC and local client, fresh and warm caches, and the next ordinary build. Escalate residual exposure to the maintainer immediately. Downloaded copies cannot be recalled. Record a no-go and skipped work even if nothing went live. Any continuation requires a new decision.

Prepared with OpenAI Codex (AI) assistance for the maintainer.
