# Changelog

All notable changes to RCDS are recorded in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/). Versions follow [Semantic Versioning](https://semver.org/spec/v2.0.0.html) with pre-release suffixes (`0.0.0-alpha-N`) while the project is in its initial research phase. Each release is tagged `vX.Y.Z[-suffix]` on `main` and archived on Zenodo. Planned milestones are listed in the [roadmap](docs/roadmap.md); they are proposals, not commitments.

Release entries describe software, infrastructure and documentation changes. They do not report research findings; see [RESEARCH_STATUS.md](RESEARCH_STATUS.md) for the state of each investigation.

## [Unreleased]

### Added

- `docs/rcds-004-preliminary-definitions.md`: a deferred planning draft for RCDS-004 (issue #60), separating abstract partial orders, causal orders and spacetime causal structure; includes a source-status glossary (order vocabulary as local candidates; local finiteness, causal set, spacetime causal relation and faithful embedding left source-dependent), required distinctions with prohibited inferences, a bridge-premises checklist from abstract order to causal and spacetime interpretation, a category-error list, literature-search scopes (none performed) and a proposed activation checklist. RCDS-004 stays *Planned* and RCDS-005 remains the gatekeeper. No causal-set reproduction, spacetime claim, finding, proof obligation or investigation record is added. Initial draft prepared with AI assistance (Anthropic Claude) and reviewed by the maintainer (Christopher D. Cavell); revised with AI assistance (OpenAI ChatGPT) to tighten order terminology, distinguish geometric quantities from physical observables, clarify conditional bridge premises and bound future reproduction selection; reviewed by the maintainer (Christopher D. Cavell); not independently reviewed by an external source.
- `docs/rcds-003-preliminary-definitions.md`: a deferred planning draft for RCDS-003 (issue #58), separating object isomorphisms, endofunctor fixed points, algebras, coalgebras and universal properties; includes source-dependent terminology, a dependency map, candidate category comparisons, minimum evidence and activation checklists, and literature-reading scopes (none performed). RCDS-003 stays *Planned* and RCDS-005 remains the gatekeeper. No finding, proof obligation or investigation record is added. Drafted with AI assistance (OpenAI ChatGPT, revised with Anthropic Claude); reviewed by the maintainer (Christopher D. Cavell); not independently reviewed by an external source.
- `docs/rcds-001-preliminary-definitions.md`: a deferred planning draft for RCDS-001 (issue #56), separating categorical, computational, relational and physical meanings of causality; includes provisional terminology, source-dependent placeholders, a bounded future reproduction selection rule, literature-search scopes (none performed) and activation criteria. RCDS-001 stays *Planned* and RCDS-005 remains the gatekeeper. No finding, proof obligation or investigation record is added. Drafted with AI assistance (OpenAI ChatGPT, revised with Anthropic Claude); reviewed by the maintainer (Christopher D. Cavell); not independently reviewed by an external source.
- `docs/rcds-006-preliminary-definitions.md`: a deferred planning draft for RCDS-006 (issue #55) with proposed set-theoretic definitions for observation maps, observational equivalence, distinguishability, joint observation, recoverability, observation limitation and information loss; causal boundary, horizon candidate and physical horizon left undefined pending literature; a table of prohibited equivalences, open choices, literature-search scopes (none performed) and a proposed activation checklist. Planning only: RCDS-006 stays *Exploratory*, no finding, proof obligation or investigation record is added, and RCDS-005 remains the gatekeeper. Drafted with AI assistance (Microsoft 365 Copilot, revised with Anthropic Claude); reviewed by the maintainer (Christopher D. Cavell); not independently reviewed by an external source.
- `SECURITY.md`: how to report a vulnerability privately through GitHub private vulnerability reporting, what is in and out of scope, and that only `main` receives fixes. Added at the maintainer's request as a recorded exception to the infrastructure freeze (listed in the research status current priority) and closes the OpenSSF Scorecard *Security-Policy* code scanning alert. `AGENTS.md` and the README's inherited-versus-RCDS table point to it.
- Provisional draft conclusions in the RCDS-005 record (issue #22): what the construction demonstrates and does not demonstrate, a proposed connection for each of RCDS-003, RCDS-006 and RCDS-007, and a draft note on the infrastructure freeze for maintainer decision. Not reviewed by a person; no closure outcome or status change, which waits on issue #21.
- RCDS research code in C#: the dependency-free `src/RCDS.Core` library, the `src/RCDS.Rcds005.FiniteChecks` runner and `tests/RCDS.Core.Tests`, holding the RCDS-005 finite computational sanity checks ported from Python (issue #46). The C# report matches the original Python output exactly. The tests run in the existing build-and-test workflow; no workflow or package dependency of `RCDS.Core` was added.
- RCDS-005 finite computational sanity-check artifact for P1 to P3, P5 and P6, using exhaustive deterministic finite inputs and exact integer arithmetic with no new dependency or workflow; P1's slicing-shape check is explicitly trivial.
- Bibliography entry for Birkhoff, *Lattice Theory* (revised edition, 1948), cited in the RCDS-005 record for order definitions.
- Bibliography entry for Loomis's 1962 review of Dieudonné's *Foundations of Modern Analysis* in the *Canadian Mathematical Bulletin*, cited in the RCDS-005 record.
- Bibliography entry for Dieudonné, *Foundations of Modern Analysis* (1960), the source for the RCDS-005 P4 norm question.
- `AGENTS.md` with research-integrity, scope, repository and conduct rules for AI agents, pointing to the existing documents rather than repeating them, and a `CLAUDE.md` that points to it. `CONTRIBUTING.md` applies the same rules to human contributors.
- Working paper folder `docs/paper/` with the rules for manuscript text and its writing format. It holds no manuscript text yet.
- Run sheet for refreshing `ncat-baseline` to a new NetCoreApplicationTemplate release and bringing it into `main`: `eng/repository-controls/refresh-ncat-baseline.md`, linked from the repository controls README.
- Investigation records in `docs/investigations/`, with a record template and a first record for RCDS-005 that restates its register entry.
- Site builder: Markdown in subfolders of `docs/` is published (a `README.md` becomes its folder's index page), TeX math (`$...$`, `$$...$$`) is rendered as MathML at build time, and Pandoc-style citations (`[@key]`) link to the references page. Math that cannot be converted or an unknown citation key fails the build.

### Changed

- OWASP Dependency-Check suppressions for seven CPE-matching false positives that were open as code scanning alerts: six OpenTelemetry CVEs that belong to the Go, JavaScript and C++ implementations but were matched to the .NET OpenTelemetry NuGet packages, and CVE-2012-2055 (a 2012 GitHub Enterprise server flaw) matched to NuGet packages with "GitHub" in their name. Each suppression lists only its CVEs, applies to NuGet packages (the scanner attached the same CVEs to several packages), states its rationale and expires on 2027-06-14 for re-review. No package or code changed.
- README and project site: a short *Start here: the current mathematical result* path that restates the RCDS-005 record (question, construction, provisional result, classification, what remains unverified, what would overturn it, what it does not show) with links into the record, and a paragraph on why a possibly already-known construction is a useful first specimen. The record stays authoritative; no result, classification or status changed. A name note distinguishes RCDS from robust conjugate direction search and Recursive Causal Discovery, and says RCDS-005 uses no notion of causality. Both cited works are added to the bibliography. The README and research status now say there is no *validated* computational implementation, resolving the contradiction with the RCDS-005 finite checks in `src/RCDS.Core`. The README moves the inherited ASP.NET Core scaffold material below the research sections and lists the research-code commands first. No workflow, badge or document was added.
- RCDS-005 record: the review status table gains a *Review type* column using the four types named in issue #21, separates reviewer identity from review type, and logs the two AI-assisted reviews posted on #21 (Grok and Microsoft Copilot), and addresses Copilot's editorial findings 2 to 4 (stale #18 references annotated as resolved, the P4 smoothness bridge stated, the *Division by 2* note extended to P5). Neither review satisfies the independent closure requirement; #21 stays open. No result or classification changed.
- `.editorconfig` header now describes the file as the RCDS baseline inherited from the NCAT v2.11.15 scaffold, replacing wording that described it as the AsiBackbone shared baseline synchronized across AsiBackbone repositories. The formatting and analyzer rules are unchanged. The README lists `.editorconfig` as RCDS-modified infrastructure, and the NCAT refresh run sheet says to keep the header and adopt NCAT rule changes.
- README, `AGENTS.md`, `src/README.md`, `tests/README.md` and the RCDS-005 record name the C# research projects and point current run instructions to C#; the record keeps the issue #20 Python run with its source pinned to commit `66354de` (issue #46).
- `AGENTS.md`, `CONTRIBUTING.md` and `README.md` require C# on .NET for all RCDS engine functionality, computational experiments and engine tests, with one engine implementation and no delegation of RCDS computation to another language. Other languages may support builds, CI, documentation, presentation and visualization of engine results (issue #45). Documentation only; the existing Python RCDS-005 artifact is migrated under issue #46.
- RCDS-005 record: corrected the attribution of the automated Copilot review of PR #32, distinguishing it from the AI-assisted maintainer self-review.
- RCDS-005 record: issue #20 computational artifact environment, AI runner, exact command and arithmetic, inclusive dimension range, outputs, obligation links, lexicographic counterexamples, commit-pinned one-time run, absence of an automated rerun and finite/infinite limitations recorded; classified as a computational finding that does not discharge or independently review an obligation.
- Research methodology: new claim class *Derived from local definitions*, for complete derivations from identified local conventions that make no external attribution or originality claim; its maintainer adoption and boundary against source-bearing and source-pending classes are recorded after review, and it is applied to RCDS-005 P6's positive observation factorizations.
- RCDS-005 record: follow-ups to the P6 review record the D7 recovery-wording clarification, assign the positive P6 classification, identify why no external result is applied, distinguish P6 from P5's completed literature lookup, correct the header's finite-observation summary and link the closed drafting issue to independent review issue #21.
- RCDS-005 record: observation comparison P6 (issue #19), with formal recovery by factorization, strict information loss for every finite coordinate projection and finite coordinate subfamily, mutual recovery between the identity and full coordinate family, recovery from all finite prefixes jointly, and explicit non-physical limitations. The argument is not independently reviewed.
- RCDS-005 record: arguments for P4 and P5 (issue #18), including completeness of the D3 product, equivalence of the three named product norms, Fréchet smoothness of $u$ and $J$, the coordinatewise/product order-isomorphism result, and a counterexample for both directions under the lexicographic orders. The arguments are not independently reviewed.
- Research methodology: new claim class *Proved, source not located*, for a claim with a complete argument whose bounded literature lookup ended without a source. No originality is inferred, and no novelty review follows. *Unclassified: source pending* now resolves to it when a lookup ends empty, instead of going to review as a possible candidate original result.
- RCDS-005 record: P2 and P3 classified *proved, source not located*, and the prior-literature link (P7) marked completed.
- RCDS-005 record: P5 proof work now points to issue #18 instead of #19, and independent human review of P1 to P3 is recorded as deferred to issue #21.
- RCDS-005 record: final bounded literature pass for issue #16, with search scope, catalogue queries, access limits and stopping point. Order definitions for P5 located in Birkhoff (1948). The statements of P2, P3 and P5 for the map were not located, and no novelty is inferred from that.
- Research methodology: new temporary claim class *Unclassified: source pending*, for a claim with a complete argument whose expected standard source has not been located yet. It is allowed only while a named lookup is open and is replaced when the lookup ends: by *reproduction* if a source is found, otherwise by review as a possible candidate original result.
- RCDS-005 record: P2 and P3 classified *unclassified: source pending*, with the literature lookup (issue #16) as the open lookup; the (5.3.4) locator added to the checked sources; the PR #32 review logged.
- RCDS-005 record: arguments for proof obligations P1 (square summability), P2 (norm preservation under the D3 norm) and P3 (inverse identities, both compositions) drafted under Results (issue #17), with a counterexample showing norm preservation fails under the other two product norms named in D3. Not reviewed by a person; claim classifications provisional until P7.
- RCDS-005 record: the "contemporary review" used to check the Dieudonné bibliographic details is identified and cited (Loomis, 1962), and the details are also checked against the title and copyright pages of the fourth printing (1963), recorded as a correction.
- RCDS-005 record: prior-literature review (issue #16). Dieudonné (1960) checked against a copy, with exact locators for the P1, P2 and P4 ingredients and the deviations from the record's definitions; order structure for P5 not yet located in a checked source; P7 set to In progress. No proof obligation is discharged.
- `AGENTS.md`, the shared rules in `CONTRIBUTING.md` and `docs/attribution-policy.md` require any comment, review, issue, pull request description or commit message posted, drafted or written by an AI to disclose that in its text, even when a human requested it or posts it.
- RCDS-005 record: definitions and assumptions fixed as D1 to D8, each marked as a standard definition (source locator pending) or a local convention, with what depends on it; proof obligations P1 to P6 now name every definition they are read against and their prerequisites; status set to Active in the record, `RESEARCH_STATUS.md`, the README and the landing page, with *Active* defined in the register and the stage wording updated to match. No proof obligation is discharged.
- Inherited scaffold refreshed from NCAT v2.11.13 to v2.11.15 (baseline tag `ncat/v2.11.15`).
- README rewritten research-first: what RCDS investigates, current maturity and what is not claimed, the RCDS-005 priority, why the repository contains an ASP.NET Core application, which parts are inherited from NetCoreApplicationTemplate and which are RCDS work, and where to start reading. The scaffold documentation moved, otherwise unchanged, to `docs/software-laboratory.md`.
- Provenance notes for inherited and RCDS-added code in `src/README.md`, `tests/README.md` and `eng/README.md`.
- Research methodology: an explicit traceability chain (question, definitions, prior literature, proof obligations, computational artifact, result, limitations, review status, manuscript section). The investigation record template follows it, and the RCDS-005 record lists its validation targets as proof obligations.
- `RESEARCH_STATUS.md` and the roadmap record that completing RCDS-005 is the current priority and that new infrastructure is frozen unless a research need exposes a gap.
- Dual licensing: code stays under the MIT License, and documentation (`docs/`, the root Markdown documents, the bibliography and the generated site pages) is licensed under CC BY 4.0 (`LICENSE-CC-BY-4.0.txt`). The scope is set out in the README's License section; site footers, `CONTRIBUTING.md`, `CITATION.cff` and `.zenodo.json` say so.

### Removed

- `docs/investigations/RCDS-005-finite-checks.py`, the Python RCDS-005 finite-check script, after its C# port was shown to give the same output (issue #46). Its source stays available at commit `66354de`, linked from the RCDS-005 record.

### Dependencies

- `Microsoft.EntityFrameworkCore.Tools` realigned from 11.0.0 to 10.0.16 so the EF tooling major matches the .NET 10 and EF Core 10 baseline.
- Runtime container base changed to the NCAT v2.11.15 pinned .NET 10.0.16 Azure Linux 3.0 ASP.NET image, replacing the affected Ubuntu layer.
- Site builder: `latex2mathml` 3.81.1, hash-pinned.

## [0.0.0-alpha-1] - 2026-12-11

Research infrastructure, governance and archival foundation.

### Added

- Research identity and documentation: RCDS project README introduction, `RESEARCH_STATUS.md` with the investigation register (RCDS-001 to RCDS-007), `docs/research-methodology.md`, `docs/attribution-policy.md` and `literature/bibliography.bib` ([#5](https://github.com/cdcavell/RCDS/pull/5)).
- Citation and archival metadata: `CITATION.cff` ([#5](https://github.com/cdcavell/RCDS/pull/5)) and `.zenodo.json`, which records RCDS as derived from NCAT v2.11.13 ([10.5281/zenodo.24866123](https://doi.org/10.5281/zenodo.24866123)) ([#9](https://github.com/cdcavell/RCDS/pull/9)).
- Contribution guidelines in `CONTRIBUTING.md` ([#5](https://github.com/cdcavell/RCDS/pull/5), [#8](https://github.com/cdcavell/RCDS/pull/8)).
- Security and supply-chain workflows: CodeQL, OpenSSF Scorecard, OWASP Dependency-Check, workflow security checks (zizmor, actionlint), dependency-check suppression validation (`eng/Validate-DependencyCheckSuppressions.ps1`) and Dependabot configuration ([#1](https://github.com/cdcavell/RCDS/pull/1)).
- `Build and test` workflow: locked-mode restore, Release build with warnings as errors, and the full test suite on every pull request ([#7](https://github.com/cdcavell/RCDS/pull/7)).
- CodeQL analysis of C# ([#7](https://github.com/cdcavell/RCDS/pull/7)).
- Version-controlled repository rulesets for `main`, `ncat-baseline` and `ncat/*` tags under `eng/repository-controls/` ([#1](https://github.com/cdcavell/RCDS/pull/1), [#6](https://github.com/cdcavell/RCDS/pull/6), [#8](https://github.com/cdcavell/RCDS/pull/8)).
- Branch model and repository controls documentation in `eng/repository-controls/README.md` ([#8](https://github.com/cdcavell/RCDS/pull/8)).
- This changelog and the proposed version [roadmap](docs/roadmap.md).
- Project site at <https://cdcavell.github.io/RCDS/>: static source in `site/`, published to GitHub Pages by the `Deploy project site` workflow ([#11](https://github.com/cdcavell/RCDS/pull/11)).
- Research documents on the project site: `RESEARCH_STATUS.md`, `CHANGELOG.md`, `CONTRIBUTING.md` and `docs/*.md` are rendered as site pages and `literature/bibliography.bib` as a references page by `eng/site/build_site.py` ([#12](https://github.com/cdcavell/RCDS/pull/12)), with links between them kept on the site. The source files stay the single source. Pull requests that touch these files build the site without deploying it.
- Dependabot updates for the site builder's hash-pinned Python dependency ([#12](https://github.com/cdcavell/RCDS/pull/12)).

### Changed

- Project version moved from the inherited NCAT `2.11.13` to the RCDS `0.0.0` series ([#1](https://github.com/cdcavell/RCDS/pull/1)), now `0.0.0-alpha-1`.
- .NET SDK pinned to `10.0.404` in `global.json` ([#1](https://github.com/cdcavell/RCDS/pull/1)).
- `ncat-baseline` is an integrity lock only: it holds pristine NCAT releases and has no required checks. All required checks run when a release is brought into `main` ([#8](https://github.com/cdcavell/RCDS/pull/8), correcting [#6](https://github.com/cdcavell/RCDS/pull/6)).
- `RepositoryUrl` now names the RCDS repository instead of the NCAT upstream; `PackageProjectUrl` and the `CITATION.cff` `url` name the project site ([#11](https://github.com/cdcavell/RCDS/pull/11)).
- The project site's links to research documents now open the generated site pages instead of the files on GitHub ([#12](https://github.com/cdcavell/RCDS/pull/12)).

### Dependencies

- Entity Framework Core, ASP.NET Core authentication and related `Microsoft.*` packages updated to 10.0.16; `Microsoft.EntityFrameworkCore.Tools` updated to 11.0.0 ([#1](https://github.com/cdcavell/RCDS/pull/1), [#4](https://github.com/cdcavell/RCDS/pull/4)).
- .NET base images in the `Dockerfile` updated ([#2](https://github.com/cdcavell/RCDS/pull/2)).
- GitHub Actions used by CodeQL, OpenSSF Scorecard and OWASP Dependency-Check updated ([#3](https://github.com/cdcavell/RCDS/pull/3)).

## [0.0.0-alpha-0] - 2026-12-11

Pristine software initialization.

### Added

- Initial RCDS scaffold from NetCoreApplicationTemplate (NCAT) v2.11.13, unmodified. The tag points at the same commit as `ncat-baseline` and `ncat/v2.11.13`.

[Unreleased]: https://github.com/cdcavell/RCDS/compare/v0.0.0-alpha-1...HEAD
[0.0.0-alpha-1]: https://github.com/cdcavell/RCDS/compare/v0.0.0-alpha-0...v0.0.0-alpha-1
[0.0.0-alpha-0]: https://github.com/cdcavell/RCDS/releases/tag/v0.0.0-alpha-0
