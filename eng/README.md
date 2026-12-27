# Engineering

> **Provenance: RCDS-modified infrastructure.** Everything in this folder was added by RCDS; none of it comes from the NetCoreApplicationTemplate scaffold. It supports the research (repository integrity, publishing, supply-chain checks) and produces no research findings.

| Path | Purpose |
| --- | --- |
| [`repository-controls/`](repository-controls/README.md) | Branch model, version-controlled rulesets and the upstream maintenance flow for `ncat-baseline`, with a [run sheet](repository-controls/refresh-ncat-baseline.md) for refreshing it to a new NCAT release. |
| [`site/`](../site/README.md) | Builder and tests for the [project site](https://cdcavell.github.io/RCDS/). Its output is generated at deploy time and never committed. |
| `laboratory/preview.py` | Serves the published [browser client](../docs/software-laboratory.md#standalone-browser-client-issue-386) on the loopback address of this computer (issue #386). Not a deployment. |
| `laboratory/parity.py` | Compares the MVC page and the published browser client for RCDS-007 in Chromium and Firefox ([issue #388](../docs/software-laboratory.md#automated-parity-with-mvc-issue-388)). Run by hand; it calculates nothing. |
| `laboratory/accessibility.py` | Checks the published browser client with the keyboard, at narrow widths and in the accessibility tree ([issue #389](../docs/software-laboratory.md#accessibility-and-device-checks-issue-389)). Run by hand; it replaces no listener and no device. |
| `laboratory/delivery.py` | Checks static delivery of the published browser client next to the project site, and measures startup and edits ([issue #390](../docs/software-laboratory.md#startup-edits-and-static-delivery-issue-390)). Run by hand on the loopback address; not a deployment. |
| `Validate-DependencyCheckSuppressions.ps1` | Validates OWASP Dependency-Check suppressions. |

The [RCDS-007 Pages trial baseline](laboratory/pages-trial.md) records the existing artifact, proposed evidence and decision gates for #403. Support remains local only.

The [browser servicing review](laboratory/browser-servicing.md) records the #404 runtime and package checks, output boundaries and reproduction steps.
The [offline staging rehearsal](laboratory/staging-405.md) records the #405 combined artifact, local checks and withdrawal procedure.
The [staged client retest](laboratory/staged-checks-406.md) covers #406, including the separate trial notice, privacy checks and human verification.
The [staged performance record](laboratory/performance-407.md) covers #407, including separate desktop and USB phone samples, limits and delivery decisions.
The [read-only Pages observations](laboratory/pages-408.md) cover #408, including the documentation update, cache behavior and unresolved browser-client hosting questions.
The [maintainer decision](laboratory/decision-409.md) defers the public trial under #409 and retains both local paths.
The [closeout record](laboratory/closeout-411.md) links the evidence and confirms the documentation-only site and local paths under #411.

New infrastructure is frozen while RCDS-005 is completed, unless a research need exposes a gap; see the [current priority](../RESEARCH_STATUS.md#current-priority).

See [What is inherited and what is RCDS work](../docs/software-laboratory.md#what-is-inherited-and-what-is-rcds-work) in the software laboratory guide.
