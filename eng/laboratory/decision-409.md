# RCDS-007 public trial decision

**No-go. Retain local support.** On 2026-12-27 the maintainer gave this written decision for [#409](https://github.com/cdcavell/RCDS/issues/409) under [#402](https://github.com/cdcavell/RCDS/issues/402):

> Defer this trial, retain local support and route to #411 closeout with #410 unexecuted

The [#391 local support decision](../../docs/software-laboratory.md#maintainer-decision) stands. Readers can run MVC or serve the standalone client locally using the [two supported procedures](../../docs/software-laboratory.md#two-supported-ways-to-run-rcds-007-and-closeout-record-issue-391). The existing site retains its Laboratory documentation and archived examples. There is no change to #204 or research status.

Proceeding was ruled out by failed timing gates and missing host evidence. Correction and retesting would require separate authorization. The maintainer chose deferral. No trial, probe, link, workflow exception or deployment is approved. Merging this decision does not grant any of them.

## Candidate and gate review

The only candidate assessed was [54d5e548001077ec8f785682b6b5d44c1cbe4d62](https://github.com/cdcavell/RCDS/commit/54d5e548001077ec8f785682b6b5d44c1cbe4d62), built with the [#405 symbol-free flags](staging-405.md). The [manifest](staging-405.tsv) uses the site and add rows only. Rechecking all 202 files (61 documentation and 141 client files) gave the combined SHA-256 `061bea2d59ad06e567b438c61108433d09c0345290145dae31e2f83073d99e71`. The proposed path was `https://cdcavell.github.io/RCDS/Laboratory/Rcds007/`. The staged documentation predates subsequent changelog edits. Never replace current documentation with this snapshot.

| Gate and evidence | Decision basis |
| --- | --- |
| [#403 scope and controls](pages-trial.md) | **Bounded locally.** One client, no API, telemetry, service worker or additional explorer. No public operator or authorized window. |
| [#404 servicing](browser-servicing.md) and [#405 correction](staging-405.md) | **Pass for the audited local candidate only.** SDK 10.0.405, browser runtime 10.0.16. No known vulnerable package reported across 11 projects at audit time. Default output contained checkout paths inside embedded symbols and was rejected. Two symbol-free builds matched. Refresh runtime and advisory evidence before reconsideration. |
| [#405 assembly and removal](staging-405.md) | **Local pass.** Fresh documentation preserved a newer edit and all 141 client URLs returned the ordinary 404 after removal. Public withdrawal and cache propagation remain unverified. |
| [#406 parity](evidence-406/parity.md) and [MVC and browser record](staged-checks-406.md) | **Local pass for tested scope.** Both hosts matched the fixtures across 606 checks, including signs, ordered errors, history and selected record replay. System clipboard transfer remains unverified for this candidate. |
| [#406 privacy and recovery](staged-checks-406.md) and [delivery results](evidence-406/delivery.md) | **Local pass.** 100 delivery checks. No observed outside traffic or edit requests. Failed startup retained help and recovery. Direct and refreshed queries reach the host and can persist in logs or history. Public referrers and mixed client versions remain unverified. |
| [#406 accessibility](evidence-406/access.md) and [human observations](staged-checks-406.md#human-observations) | **Pass with limitations on tested configurations.** 96 automated checks plus keyboard, zoom, contrast, Narrator and TalkBack checks including retry. At maximum phone font size the selector description clipped while the particle number stayed visible. Exact speech settings were unrecorded. |
| [#407 constrained desktop](evidence-407/desktop.md) | **Fail.** Cold / first-edit medians were 16.498 s / 568 ms identity, 9.681 s / 765 ms gzip and 8.206 s / 749 ms Brotli. Require ≤10 s and ≤500 ms together. All 15 first edits missed the limit. Compression cannot eliminate work on a request-free edit. Identity also failed every cold start. |
| [#407 phone](performance-407.md) | **Partial.** USB loopback medians passed for identity and gzip. One original Brotli attempt failed for an unresolved reason. Five later diagnostic successes do not replace it. No public phone timing. |
| [#408 Pages observations](pages-408.md) | **Unverified for the client.** Documentation used gzip in both browsers and identity on br-only offers. Readers retained old content after an update. No representative WASM, JS, locale or sidecar delivery evidence. No inert probe was published, so probe removal is inapplicable. |

## Exposure and withdrawal boundaries

**No activation parameters exist.** There is no approved audience, UTC start or expiry, monitoring assignment, accountable operator, rollback owner, backup, response deadline or removal PR. An unlinked Pages URL would still be public. The [local notice](https://github.com/cdcavell/RCDS/blob/a5a8d23bccca7356ea0a46bb47ef2f628e0cfd75/eng/laboratory/trial.html) lived separately at loopback `/trial.html`, with example links, query warning, documentation return and local MVC commands. Direct queries bypass it. No link was placed on the project site.

For any future proposal, review a fresh candidate, manifest, scope and delivery assumptions before deciding again. Require a new decision for any change. The following safeguards would need approval before exposure:

- Specify one public audience and exact UTC start and expiry, named operator, rollback owner and backup, and an enforceable response deadline. The [#403 proposal](pages-trial.md) limits the window to 24 hours with continuous operator availability. Check at opening, before linking, at least hourly, after every deployment and at expiry. A possible link location is the existing home `#laboratory` section beside the local guide, leading through a trial notice. Review direct-entry warnings separately. No link before live checks.
- The [existing workflow](../../.github/workflows/pages.yml) builds documentation only. Pushes to main matching `site/**`, `docs/**`, `literature/**`, `eng/site/**`, `RESEARCH_STATUS.md`, `CHANGELOG.md`, `CONTRIBUTING.md` or the workflow itself trigger it. Matching PRs build and test without deploying. Manual dispatch is available. Deployment requires main and the github-pages environment. This decision changes only engineering files outside those paths.
- A future combined build needs a narrow, explicit [freeze exception](../../RESEARCH_STATUS.md#current-priority) for reviewed publish and assembly steps. Keep ordinary builds documentation-only, actions pinned, build access read-only and Pages and OIDC writes confined to deployment. Bind a one-use authorization to the exact main revision, artifact digest and window. Reject reruns, superseded builds and queued stale deployments. No exception was requested or granted here.
- Only an authorized live trial could establish the final URL's actual negotiated delivery, load and edit performance on real networks, mixed-cache recovery, accessibility, privacy and withdrawal behavior. These checks cannot waive failed prerequisites. Before opening, review a removal PR and the [withdrawal procedure](staging-405.md). On failure, expiry, cancellation, lost coverage or unrelated merge, stop promotion, prevent stale runs, remove temporary content and logic, and rebuild documentation from current main. Check both retained and fresh contexts, absent client paths, preserved site links and the next ordinary build. Escalate persistent exposure to the maintainer and GitHub Support. Downloaded copies cannot be recalled.

## Handoff

[#410](https://github.com/cdcavell/RCDS/issues/410) is **unexecuted**. No public calculator, monitoring window or trial rollback occurred. Route directly to [#411](https://github.com/cdcavell/RCDS/issues/411) for separately authorized closeout, including confirmation of ordinary site and local paths and the final parent disposition. This record does not execute closeout.

Prepared with OpenAI Codex (AI) assistance. The quoted decision is the maintainer's.
