# Engineering

> **Provenance: RCDS-modified infrastructure.** Everything in this folder was added by RCDS; none of it comes from the NetCoreApplicationTemplate scaffold. It supports the research (repository integrity, publishing, supply-chain checks) and produces no research findings.

| Path | Purpose |
| --- | --- |
| [`repository-controls/`](repository-controls/README.md) | Branch model, version-controlled rulesets and the upstream maintenance flow for `ncat-baseline`, with a [run sheet](repository-controls/refresh-ncat-baseline.md) for refreshing it to a new NCAT release. |
| [`site/`](../site/README.md) | Builder and tests for the [project site](https://cdcavell.github.io/RCDS/). Its output is generated at deploy time and never committed. |
| `Validate-DependencyCheckSuppressions.ps1` | Validates OWASP Dependency-Check suppressions. |

### Historical browser client evidence

The [retirement decision](../docs/software-laboratory.md#standalone-client-retirement) supersedes standalone support. The following records describe earlier builds. Use the [archived tools](https://github.com/cdcavell/RCDS/tree/a5a8d23bccca7356ea0a46bb47ef2f628e0cfd75/eng/laboratory) and the revision specified in each record for historical reproduction. The current solution runs the MVC Laboratory.

The [RCDS-007 Pages trial baseline](laboratory/pages-trial.md) records the existing artifact, proposed evidence and decision gates for #403. The client was local only.

The [browser servicing review](laboratory/browser-servicing.md) records the #404 runtime and package checks, output boundaries and reproduction steps.
The [offline staging rehearsal](laboratory/staging-405.md) records the #405 combined artifact, local checks and withdrawal procedure.
The [staged client retest](laboratory/staged-checks-406.md) covers #406, including the separate trial notice, privacy checks and human verification.
The [staged performance record](laboratory/performance-407.md) covers #407, including separate desktop and USB phone samples, limits and delivery decisions.
The [read-only Pages observations](laboratory/pages-408.md) cover #408, including the documentation update, cache behavior and unresolved browser-client hosting questions.
The [maintainer decision](laboratory/decision-409.md) defers the public trial under #409 and retains both local paths.
The [closeout record](laboratory/closeout-411.md) links the evidence and confirms the documentation-only site and local paths under #411.

New infrastructure is frozen while RCDS-005 is completed, unless a research need exposes a gap; see the [current priority](../RESEARCH_STATUS.md#current-priority).

See [What is inherited and what is RCDS work](../docs/software-laboratory.md#what-is-inherited-and-what-is-rcds-work) in the software laboratory guide.
