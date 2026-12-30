# Agent guidelines

Rules for AI agents and coding assistants working in this repository. The same rules apply to human contributors through [CONTRIBUTING.md](CONTRIBUTING.md). This file points to the documents that hold the detail; where they say more, they govern.

## Research integrity

- Make no assumptions and never force a fit. If something does not work, record that it does not work.
- Record failures, counterexamples and dead ends in the investigation record. They are results, not noise.
- Computation illustrates or refutes; it never proves. A finite test never discharges an infinite-dimensional statement. Proofs live in the investigation record.
- Keep motivation, interpretation and established results separate, and classify every claim using the [claim classification](docs/research-methodology.md#claim-classification).
- Claim no novelty without a literature search. Cite only sources you have checked, with exact locators (theorem, section, page), and never invent a citation, author, identifier or quotation. Follow the [attribution policy](docs/attribution-policy.md) and add entries to [bibliography.bib](literature/bibliography.bib).
- Record each convention (a chosen order, norm, product or notion of smoothness) as a choice, and state what depends on it.
- Never edit a recorded result to improve it after the fact. Add a new entry and mark the old one as superseded; the record keeps its history.

## Where things live

| What | Where |
| --- | --- |
| Method, traceability chain, claim classification | [docs/research-methodology.md](docs/research-methodology.md) |
| Citation and AI-assistance rules | [docs/attribution-policy.md](docs/attribution-policy.md) |
| Investigation register and current priority | [RESEARCH_STATUS.md](RESEARCH_STATUS.md) |
| Investigation records and template | [docs/investigations/](docs/investigations/README.md) |
| Working paper and rules for manuscript text | [docs/paper/](docs/paper/README.md) |
| Version milestones and release procedure | [docs/roadmap.md](docs/roadmap.md) |
| Branch model, rulesets, NCAT refresh run sheet | [eng/repository-controls/](eng/repository-controls/README.md), [refresh-ncat-baseline.md](eng/repository-controls/refresh-ncat-baseline.md) |
| Inherited scaffold documentation | [docs/software-laboratory.md](docs/software-laboratory.md) |

GitHub issues are execution units. The investigation record is the authority: a result is not established because an issue was closed.

## Scope

- Infrastructure is frozen: no new workflows, release mechanisms, badges, governance documents or documentation frameworks unless a research need exposes a gap. Dependency and security maintenance continues. Maintainer-approved exceptions are listed in the [current priority](RESEARCH_STATUS.md#current-priority).
- Follow the current priority in `RESEARCH_STATUS.md`. RCDS-005 remains active, open for independent review under issue #21; the maintainer accepted its results without that review on 2026-12-30 (never describe it as independently reviewed); RCDS-006 remains active for independent review under issue #89 following completion of the single bounded draft reproduction in issue #82; RCDS-003 remains active for independent review under issue #104 following completion of the single bounded draft reproduction in issue #103; RCDS-001 remains active for independent review under issue #122 following completion of the single bounded draft reproduction in issue #120; RCDS-002 remains active for independent review under issue #141 following completion of the single bounded draft reproduction in issue #138; RCDS-004 remains active for independent review under issue #187 following completion of the single bounded draft reproduction in issue #184; RCDS-007 remains active for independent review under issue #204 following completion of the single bounded Page–Wootters draft reproduction in issue #203. Do not expand any investigation or activate another target without a separate maintainer decision and the required record change.

## Implementation language

C# is the primary language of RCDS. Implement all RCDS engine functionality in C# using .NET.

- Write RCDS mathematical models, computational algorithms, numerical methods, simulations, state transitions and computational research experiments in C#.
- Write engine unit, integration and regression tests in C#.
- Maintain a single engine implementation. Do not add parallel implementations in another language or delegate RCDS computations to scripts, external processes or other language runtimes.
- Other languages may support builds, deployment, CI, repository maintenance, documentation, user interface presentation and visualization of results produced by the C# engine. Supporting code must never implement, replace or duplicate engine behavior.
- Established .NET libraries may use native dependencies for general-purpose operations such as linear algebra. This allowance does not extend to RCDS-specific logic written in another language.
- If the boundary is unclear, default to C# and ask the maintainer before introducing another language.

## Repository conventions

- `ncat-baseline` holds only pristine NetCoreApplicationTemplate releases and never receives RCDS changes. Refresh it only by following the [run sheet](eng/repository-controls/refresh-ncat-baseline.md).
- `main` accepts pull requests only, merged by squash, with the required checks listed in the [repository controls](eng/repository-controls/README.md#main-branch-security-baseline-main-branch-rulesetjson), including `Build and test` and `Analyze (csharp)` (CodeQL).
- Record notable changes under `[Unreleased]` in [CHANGELOG.md](CHANGELOG.md).
- Code is under the [MIT License](LICENSE.txt) and documentation under [CC BY 4.0](LICENSE-CC-BY-4.0.txt); see the [License section of the README](README.md#license).
- Commit `packages.lock.json` changes with any dependency change; restore with `dotnet restore --locked-mode`.
- Inherited NCAT code is infrastructure, not research output; see [src/README.md](src/README.md) and [tests/README.md](tests/README.md).
- RCDS research code lives in the dependency-free `src/RCDS.Core` project (no package references), with runners in separate, clearly named projects such as `src/RCDS.Rcds005.FiniteChecks` and `src/RCDS.Rcds006.FiniteChecks`. Its tests live in `tests/RCDS.Core.Tests`, name the proof obligation they relate to and use fixed seeds wherever randomness is involved. See [src/README.md](src/README.md).

## Conduct

- Say what you verified and what you inferred. Do not report a check you did not run.
- Ask the maintainer before any outward-facing or irreversible action, such as tags, releases, Zenodo archival or ruleset changes.
- Disclose AI authorship in every comment, review, issue, pull request description and commit message that an AI posts, drafts or writes, even when a human requested it, edited it or posts it. State it in the text itself, for example with a closing line or a `Co-Authored-By` trailer that names the AI tool. A human request does not remove the disclosure; see the [attribution policy](docs/attribution-policy.md#ai-assisted-work-and-corrections).
- Disclose substantive AI assistance as the [attribution policy](docs/attribution-policy.md#ai-assisted-work-and-corrections) requires. The human contributor remains responsible for the work.
