# Browser-executable laboratory: assessment (issue #150)

> **Assessment only.** This page records a bounded feasibility assessment for [issue #150](https://github.com/cdcavell/RCDS/issues/150). It adds no devcontainer, badge, project, package, workflow, deployment, billing or public service, and it changes no code, investigation record, classification or review gate. The infrastructure freeze in [`RESEARCH_STATUS.md`](../RESEARCH_STATUS.md#current-priority) stays in force. Implementing either new-infrastructure option (A or B) needs the maintainer's explicit approval of a narrowly scoped freeze exception and a separate implementation issue. Continuing option C requires no exception. This is reviewer-enablement work, not a mathematical investigation or an independent review; no finite demonstration is a proof.

> **Later update, 2026-12-31.** The maintainer has since authorized a [public deployment](software-laboratory.md#public-azure-laboratory): the [live Laboratory](https://rcds-laboratory.azurewebsites.net/Laboratory) serves the RCDS-001 to RCDS-007 explorers with nothing to install. The assessment below is kept as written on 2026-12-18.

## Question

Can a reviewer run the four finite explorers (RCDS-001, RCDS-003, RCDS-005, RCDS-006) and the finite-check runners without installing the .NET SDK, while `RCDS.Core` stays the single C# engine with exact arithmetic and the established input bounds? Three options were compared:

- **A.** A minimal repository DevContainer for GitHub Codespaces that runs the existing ASP.NET Core laboratory.
- **B.** A static Blazor WebAssembly front end, served from the existing GitHub Pages site, calling `RCDS.Core` directly in the browser.
- **C.** No new infrastructure: the [archived finite examples](archived-finite-examples.md) (issue #149) plus the existing [local laboratory](software-laboratory.md#interactive-laboratory-issue-93).

## Recommendation

**No change now (option C).** Keep the archived examples and the local workflow, and add no infrastructure until a reviewer reports that installing the SDK is what stops them. As of 2026-12-18 the original assessment found no such report in the repository issues it examined, and the reviewer outreach drafts of issue #151 had not been sent. This is an absence of documented feedback, not evidence that installation is not a barrier. Revisit after outreach and if reviewers report SDK, platform or browser-access friction; do not require a reviewer to demonstrate a failed installation. The review obligations in the [alpha-5 review packet](alpha-5-review-packet.md) need no software at all.

**If that need appears, prefer option B over option A.** Of these three choices, B alone could provide arbitrary-input computation restricted to established bounds without a reviewer account, Codespaces quota or application server. GitHub Pages hosting limits and the reader's device/network constraints still apply. The reported probe (below) ran the unchanged `RCDS.Core` and the laboratory's own parsers and reproducibility formatters in a browser and reported matching output for three archived cases from two investigations and both console runners; it did not exercise the RCDS-001 or RCDS-003 browser explorers. Its costs are real and are listed in full under [option B](#option-b-blazor-webassembly-on-github-pages): a new project and dependencies, a change to the Pages workflow, a refactor so that form handling is shared rather than copied, and a download of several megabytes.

**Option A is not recommended as the reviewer route**, because it requires a GitHub account and spends the reviewer's own Codespaces quota, which is the friction the issue is trying to remove. It may still suit a contributor who already uses Codespaces; that is a separate, lower-value decision.

This is a recommendation for the maintainer's decision, not a decision.

## What was measured

The original AI-assisted assessment reports measurements from 2026-12-18 at `main` commit [`c81fa38`](https://github.com/cdcavell/RCDS/commit/c81fa38a9b0c4b4783b78b0068802336e9f0c308) with .NET SDK 10.0.404 (the `global.json` pin) on Linux x64 (Ubuntu 24.04 container), and headless Chromium 158.0.8127.88. Timings come from one run on one machine and are indications, not benchmarks. The temporary probe source, build manifest, browser logs and raw measurements were not retained in the repository; its results are reported feasibility observations, not independently reproduced checks or an auditable browser artifact. The later documentation review did not rerun them.

| Check | Result |
| --- | --- |
| `dotnet restore ./RCDS.slnx --locked-mode` on Linux, empty package cache | Succeeded, 35 s wall clock |
| `dotnet build ./RCDS.slnx --configuration Release --no-restore -warnaserror` | Succeeded, 27 s |
| `dotnet test --solution ./RCDS.slnx --configuration Release --no-build` | 1,158 of 1,158 passed, 37 s |
| RCDS-005 and RCDS-006 finite-check runners (`--no-build`) | Both exit 0 with `"status": "passed"`; 1.3 s and 2.5 s |
| `RCDS.Web` in `Development` on `http://127.0.0.1:5080`, no launch profile | Listening after about 4 s; `/Laboratory/Rcds001`, `/Laboratory/Rcds003`, `/Laboratory/Rcds005/Unfold` and `/Laboratory/Rcds006/Family` return 200; `/` redirects to `/Account/Login` |
| Same, with a forwarded-style `Host: example-5080.app.github.dev` and `X-Forwarded-Proto: https` | `/Laboratory` returns 200 (the Development configuration sets root `AllowedHosts` to `*`; sending those headers locally does not establish that a real Codespaces proxy, host-filtering setup or forwarded-header trust configuration works) |
| Throwaway Blazor WebAssembly probe (see below), published Release | Built; `RCDS.Core.wasm` 177 KB (71 KB Brotli) |
| Probe served from a `/RCDS/lab/` subpath with a strict Content Security Policy | Ran; see the next table |

### The browser probe

The probe was a throwaway project outside the repository and was not committed. It was the `blazorwasm --empty` template with a project reference to an unmodified copy of `src/RCDS.Core` and with the files of `src/RCDS.Web/Laboratory/` compiled in as they are, except `LaboratoryForm.cs` (see [option B](#option-b-blazor-webassembly-on-github-pages)). One page called the laboratory's parsers, calculations and `*Reproducibility.For` formatters for three archived requests, a `BigInteger` Cantor pairing far beyond 64 bits, and the RCDS-005 and RCDS-006 `FiniteChecks.Run().ToJson()` reports. A Python static file server stood in for GitHub Pages; it sends no compression. These were direct calls to parsers, calculations and formatters, not HTTP requests to a WASM implementation of the laboratory routes or end-to-end form submissions. No error/input-limit parity or all-four-explorer parity was demonstrated.

| Probe check | Result |
| --- | --- |
| `/Laboratory/Rcds005/Norm?x=3,4,0,12` in the browser vs the [archived block](archived-finite-examples.md) | Identical line for line (engine version line excepted, as in `ArchivedFiniteExamplesTests`) |
| `/Laboratory/Rcds006/Family?n=2&family=1,0;0,1&v=3,5` | Identical |
| `/Laboratory/Rcds006/Family?n=2&family=1,0;-2,0;3,0;1,0&v=3,5&w=3,9` (exact rational rank work) | Identical |
| `CantorPairing.Pair(10^40 + 7, 10^40 + 8)` and `Unpair` of the result | Byte-identical to the same call in a native .NET console |
| RCDS-005 and RCDS-006 finite-check JSON reports | Byte-identical to the console runners' output |
| Engine version line | Showed `0.0.0-alpha-5+c81fa38…`, so commit pinning carries into the browser build |
| Content Security Policy `default-src 'self'; script-src 'self' 'wasm-unsafe-eval' '<hash>'; connect-src 'self'; …` | Ran with the hash of the template's inline import map; **without that hash the runtime did not start** (blocked inline script) |
| First load, local server, cold cache | 45 requests, 7.55 MB uncompressed |
| Time to rendered output | About 0.9 s for the laboratory calculations alone; about 10 s when the page also ran both finite-check runners, against about 4 s for the two native runners including process start |
| Template package version | The template pinned `Microsoft.AspNetCore.Components.WebAssembly` 10.0.15, and restore warned `NU1903` (high-severity advisory) for the transitive `Microsoft.Extensions.Validation` 10.0.15. The repository's central versions are at 10.0.16. Before any implementation, resolve the advisory with a verified patched dependency graph, locked restore, dependency auditing and warnings-as-errors; do not infer that a particular version is sufficient simply because the repository uses it |

Not measured: browser RCDS-001 and RCDS-003 paths, other archived cases and malformed/oversized input behavior, transfer size from GitHub Pages itself (its compression of `.wasm` files was not verified), load time over a real network, browsers other than Chromium, mobile devices, Codespaces creation time and the four explorers' full user interfaces.

## Option A: DevContainer and GitHub Codespaces

**What it would add.** One `.devcontainer/devcontainer.json` pinning SDK 10.0.404, a post-create `dotnet restore ./RCDS.slnx --locked-mode`, and a forwarded port for the `http` launch profile (5195), with written start, test and runner instructions.

| Criterion | Assessment |
| --- | --- |
| Account | A GitHub account is required. Codespaces is not anonymous. |
| Cost and quota | For a reviewer creating a personal codespace, consumption is charged against their personal allowance and then billed to them if permitted; organization-sponsored codespaces have different billing and policy rules. GitHub Free personal accounts include 120 hours of compute and 15 GB-month of storage per month, GitHub Pro 180 hours and 20 GB-month; compute is multiplied by the machine's core count, so a 2-core machine has 60 hours on Free. Without a payment method, usage is blocked once the quota is used. Not free for the reviewer in any guaranteed sense. |
| Port exposure and authentication | A forwarded port is private by default, visible only to the codespace owner, and reached through GitHub authentication at `https://CODESPACENAME-PORT.app.github.dev`. The laboratory must stay private; explicitly check port visibility before supplying instructions. A forwarded port declaration alone does not enforce a permanent access policy, and a private port can still be made public by its owner. Making it public would expose the inherited application. |
| Linux compatibility | Measured above: locked restore, Release build, all 1,158 tests, both runners and the laboratory routes work on Linux x64 with the pinned SDK. |
| Application fit | Use the `http` profile: Linux development-certificate trust is not the same as on Windows or macOS. The reviewer must open `/Laboratory`, because `/` goes to the inherited sign-in page. The tested configuration was `Development`, with wildcard host acceptance and detailed error pages, suitable only for controlled private development. Production host acceptance and proxy trust were not assessed; a real Codespace must verify forwarded HTTPS, private visibility and correct host behavior, without trusting arbitrary forwarded headers. |
| Cold start | Not measured in Codespaces. Restore plus build took about 1 minute here, before any container creation. |
| Resource footprint | The test run is the heaviest step (37 s here); a 2-core machine should be enough, not verified. |
| Commit pinning | Use a branch or commit that contains an approved devcontainer configuration to provision the environment. Then check out the exact review commit, verify `git rev-parse HEAD` and SDK version, and restore/build at that commit. The historical alpha-5 tag does not contain such a configuration; it must not be moved or modified to add one. Rebuilding a container from the historical checkout is not equivalent to provisioning from a later configured branch. |
| Accessibility | The laboratory's own markup is unchanged. The reviewer also has to use the Codespaces editor or the GitHub CLI, which adds steps. |
| Maintenance | Small: one file, plus keeping its SDK pin in step with `global.json`. |
| Freeze impact | A new devcontainer and any README badge are new infrastructure and need an exception. |

### Candidate commands (not a Codespaces validation)

If A were separately approved, the container would provision SDK 10.0.404. In the terminal, after checking out the selected immutable snapshot, run:

```bash
git rev-parse HEAD
dotnet --version
dotnet restore ./RCDS.slnx --locked-mode
dotnet build ./RCDS.slnx --configuration Release --no-restore -warnaserror
dotnet test --solution ./RCDS.slnx --configuration Release --no-build
dotnet run --project src/RCDS.Rcds005.FiniteChecks --configuration Release --no-build
dotnet run --project src/RCDS.Rcds006.FiniteChecks --configuration Release --no-build
dotnet run --project src/RCDS.Web --configuration Release --launch-profile http --no-build
```

Forward port 5195 privately (verify the visibility in the Ports panel); append `/Laboratory` to the forwarded HTTPS URL. Stop the app and stop or delete the codespace when done, accounting for storage usage even while stopped. These commands use the existing projects and HTTP profile; the actual hosted proxy and startup remain untested.

## Option B: Blazor WebAssembly on GitHub Pages

**What it would add.** A new presentation project (for example `src/RCDS.Laboratory.Browser`) referencing `RCDS.Core`, published as static files under a subpath of the existing site (for example `/RCDS/lab/`), with the computation running entirely in the reader's browser. No application server or cloud computation of reviewer inputs is proposed; static hosting serves files.

| Criterion | Assessment |
| --- | --- |
| Engine and exactness | Reported in the probe: the unmodified engine, including `BigInteger` and exact rational rank work, gave matching results for the selected cases, not a verified equivalence for all operations. No calculation is reimplemented; the C# code is compiled to WebAssembly. |
| Input bounds | The probe compiled existing parsers and `*Limits` classes, but omitted `LaboratoryForm` and the controller. A real UI must preserve validation order, required fields, duplicate/oversized-input rejection and all established bounds before computation. The single-threaded probe took about 0.9 s including startup for selected examples, not all explorers; the full runners took about 10 s and could block the UI. Assess responsiveness, cancellation or separate worker execution before exposing runners; do not loosen bounds or add a parallel engine. |
| Sharing, not duplicating | `LaboratoryForm` takes ASP.NET Core's `IQueryCollection`, and the order of field checks, the retention of rejected values and the request text live in `LaboratoryController`. A browser front end would need that orchestration moved into a shared library used by both front ends, or it would be copied and could drift. The 21 Razor views would also need component equivalents: presentation code, not engine code, but a second user interface to maintain. `ArchivedFiniteExamplesTests` could be extended to compare both front ends. |
| Size and first load | About 7.6 MB in 45 requests uncompressed in the probe; the published Brotli and gzip files total 2.9 MB and 3.7 MB across all assets, but GitHub Pages does not serve the Brotli files natively, and Microsoft's guide adds a `decode.js` workaround for that. Later visits use the browser cache. Invariant globalization and trimming could reduce this; not measured. |
| GitHub Pages subpath | The `<base href>` must be the subpath. Deep links to client routes would require a tested fallback at the project-site level; a `404.html` under the lab subpath alone is not assumed to handle them. Prefer a single static entry route with in-memory state or an explicitly shared URL fragment; avoid query strings for private inputs. Microsoft's guide also recommends `*.js binary` in `.gitattributes` to avoid integrity failures, and a `.nojekyll` file for its default Pages workflow. This repository's workflow uploads an artifact directly, so `.nojekyll` is probably unnecessary; not verified. |
| Runtime security | Computations can run locally in the browser, but static assets still require network requests and URL queries can appear in hosting logs or referrers. Keep reviewer inputs in memory by default, avoid network submissions/analytics, and verify actual network traffic, caching and any share-link behavior. `connect-src 'self'` permits same-origin network requests; it is not proof of input privacy. The probe needed `'wasm-unsafe-eval'` and an import-map hash; an implementation must validate its complete deployed CSP, avoid broad `unsafe-inline`/`unsafe-eval`, prefer a page-scoped meta policy if response headers cannot be controlled, and recognize that `frame-ancestors` requires a response header. No new header-providing service is assumed. |
| Dependencies | New package references (`Microsoft.AspNetCore.Components.WebAssembly` and its development server), new lock files, Dependabot and CodeQL coverage of a new project, and the advisory seen in the probe show this is a real maintenance surface. |
| Build and deploy | `pages.yml` would need .NET set-up and a `dotnet publish` step; today it builds only the Python site. The Build and test and CodeQL checks would cover the new project. |
| Commit pinning | The engine version line shows the build commit, as measured. A deployed page built from `main` is a moving target, not the configured alpha-5 review snapshot. Display and link the full build commit, preserve pinned archived examples, and explicitly label any mismatch; reproducible review builds at fixed commits or separately authorized versioned static artifacts would need a defined procedure. Never retag a release. |
| Accessibility | Server-rendered forms today need no JavaScript. A WebAssembly page needs JavaScript and WebAssembly enabled and a recent browser; markup and keyboard use would have to be re-checked. |
| Freeze impact | A new project, packages and a workflow change: the largest exception of the three. |

## Option C: static presets and the local workflow

The [archived finite examples](archived-finite-examples.md) already give eight exact outputs, two per explorer, readable in any browser and kept in step with the engine by `ArchivedFiniteExamplesTests`. Arbitrary inputs, and the runners, still need the local SDK. There is no new cost, permission, dependency or exception. Its limit is the one issue #150 names: a reviewer cannot try their own inputs without installing .NET.

## Comparison

| | A. Codespaces | B. WebAssembly on Pages | C. Archived examples and local run |
| --- | --- | --- | --- |
| Reviewer needs an account | Yes (GitHub) | No | No for examples; no for local run |
| Cost to reviewer | Own Codespaces quota | Bandwidth only | None; local run needs the SDK |
| Arbitrary inputs without installing | Yes | Yes | No |
| Finite-check runners | Yes (terminal) | Prototype only; responsiveness unverified | Local only |
| All four explorers | Yes, unchanged | Proposed; only two investigations probed | Eight fixed examples |
| Single C# engine kept | Yes | Yes (probe of selected cases) | Yes |
| Security and privacy | Private port in reviewer's own codespace | Client computation intended; input privacy and deployed CSP need validation | Unchanged |
| New infrastructure | One devcontainer file | New project, packages, Pages workflow change | None |
| Maintenance cost | Low | Medium to high | None beyond the existing test |

## Rejected approaches and explicit limits

- **Public hosting of `RCDS.Web`** on a server or a public Codespaces port: rejected. It would expose the inherited authentication, data and logging scaffold publicly and need a hosting service to run and pay for, and the issue rules out new public services before approval.
- **Reimplementing any calculation in JavaScript**, or using a JavaScript big-number library for display: rejected by the C# policy in `AGENTS.md`. Option B does neither; the C# engine runs as compiled code.
- **Calling a server from the static site** for live computation: rejected. GitHub Pages serves static files only.
- **WebAssembly ahead-of-time compilation**: not assessed; it would need the `wasm-tools` workload and a larger download, and the explorer bounds do not need the speed.
- **Both A and B**: rejected, since the issue asks to avoid more than one hosting system.

Limits that hold for every option: a finite demonstration illustrates or refutes and never proves; the investigation records and their claim classifications govern; the four full human review gates (#21, #89, #104, #122), the #23 accepted-findings gate and the RCDS-002 scope (#136 to #142) are unchanged.

## If the maintainer approves option B later

A separate implementation issue would record the freeze exception in `RESEARCH_STATUS.md` and scope it to: one browser project referencing `RCDS.Core`; factoring `LaboratoryForm` validation and controller orchestration into shared non-ASP.NET code used by both front ends; a Pages subpath with a validated Content Security Policy and input privacy; comparison tests against all eight pinned archived examples with a distinguished engine-version line; and keeping the local laboratory available. Require all four explorers, both runners, boundary and malformed inputs (including oversized and duplicate values), exact BigInteger and rational results, responsive runner UX, accessibility and subpath/deep-link checks on fresh supported browsers. Preserve existing C# tests and shared validation, verify real deployment behavior and network requests, document source/SDK/package pins and reproducible probe commands, and retain Build and test, CodeQL and site checks. Approval is not implied by this assessment.

## Sources

Checked on 2026-12-18.

- GitHub Docs, [How use of GitHub Codespaces is measured](https://docs.github.com/en/billing/concepts/product-billing/github-codespaces): included usage table, core multiplier, blocking without a payment method, billing to the creating account.
- GitHub Docs, [Forwarding ports in your codespace](https://docs.github.com/en/codespaces/developing-in-a-codespace/forwarding-ports-in-your-codespace): private default visibility, authentication for private ports, `app.github.dev` addresses, HTTP by default.
- Microsoft Learn, [Host and deploy ASP.NET Core Blazor WebAssembly with GitHub Pages](https://learn.microsoft.com/aspnet/core/blazor/host-and-deploy/webassembly/github-pages): base href, `.nojekyll`, `404.html`, `.gitattributes`, Brotli workaround.
- Microsoft Learn, [Enforce a Content Security Policy for ASP.NET Core Blazor](https://learn.microsoft.com/aspnet/core/blazor/security/content-security-policy): `'wasm-unsafe-eval'`, inline-script hashes, directives unavailable in a `<meta>` tag.

---

Written by Anthropic Claude (AI) at the maintainer's request, from the measurements described above. Reviewed and clarified by OpenAI ChatGPT (AI), without rerunning the temporary probe. Not yet reviewed by the maintainer.
