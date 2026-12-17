# RCDS — Recursive Causal Differentiable Structure

> Recursivity is a property of the structure. The horizon is a property of our relationship with it.

RCDS is an open mathematical and computational research laboratory. It investigates existing and emerging research on recursive structures, causality, differentiability, structural invariance, observational horizons and relational time. The guiding line above is a research motivation, not a proved universal statement, and the name RCDS is a working designation, not a claim of an established theory.

Project site: <https://cdcavell.github.io/RCDS/> · [Interactive Laboratory](#rcds-interactive-laboratory)

**About the name.** In this repository RCDS means *Recursive Causal Differentiable Structure*. It is unrelated to robust conjugate direction search (RCDS), an online optimization method used in accelerator tuning ([Huang, Corbett, Safranek and Wu, IPAC 2013](https://proceedings.jacow.org/IPAC2013/papers/tupwo064.pdf)), and to Recursive Causal Discovery, a causal-discovery method whose Python package is named `rcd` ([Mokhtarian, Elahi, Akbari and Kiyavash, JMLR 26, 2025](https://jmlr.org/papers/v26/24-0384.html)). Both are listed in the [bibliography](literature/bibliography.bib). When citing this project, use the full name. The word *causal* in the name describes the wider programme. RCDS-001 uses a categorical notion of causality, expressed on streams by prefix dependence; RCDS-003, RCDS-005 and RCDS-006 do not use a notion of causality in their current mathematical scopes. None establishes a physical causal or spacetime claim.

## Start here: the current mathematical result

RCDS has four active investigations, RCDS-001, RCDS-003, RCDS-005 and RCDS-006, and no validated findings. This section restates the [RCDS-005 record](docs/investigations/RCDS-005.md) as of 2026-12-15 for readers who want the mathematics first. The record is authoritative and wins on any difference. Everything below is provisional: **no person other than those who produced the arguments has checked them.**

- **Question.** Is the even/odd coordinate splitting of real square-summable sequences a smooth order isomorphism, and which of its properties survive in finite computational tests? ([Question](docs/investigations/RCDS-005.md#question))
- **Construction.** On $\ell^2$ (real sequences indexed from $0$), $u(x) = ((x_0, x_2, x_4, \dots), (x_1, x_3, x_5, \dots))$, with the interleaving map $J$ as candidate inverse. $\ell^2 \times \ell^2$ carries the Hilbert direct-sum norm $\sqrt{\|y\|^2 + \|z\|^2}$. Two pairs of orders are compared: coordinatewise/product (primary) and lexicographic. These are recorded choices, not axioms. ([Definitions D1 to D8](docs/investigations/RCDS-005.md#definitions-and-assumptions))
- **Provisional result, if the arguments are correct.** $u$ is a linear bijection onto $\ell^2 \times \ell^2$ with inverse $J$; it preserves the direct-sum norm and inner product but not the max or sum product norms (counterexample); $u$ and $J$ are Fréchet $C^\infty$; $u$ is an order isomorphism for the coordinatewise/product orders and neither preserves nor reflects the lexicographic orders (counterexample). No finite family of coordinate projections recovers every $x$, while all finite prefixes together do. ([Draft conclusions](docs/investigations/RCDS-005.md#draft-conclusions-issue-22-provisional))
- **How each claim is classified.** P1 and P4 are provisional reproductions of results in Dieudonné; P2, P3 and the coordinatewise part of P5 are *proved, source not located*, with no originality inferred; the positive part of P6 is *derived from local definitions*; the failures are counterexamples. Here *source not located* records the outcome of the bounded search, not a suggestion that the elementary construction is absent from the literature. None is put forward as new. ([Proof obligations](docs/investigations/RCDS-005.md#proof-obligations), [claim classification](docs/research-methodology.md#claim-classification))
- **What remains unverified.** Reviews so far are maintainer self-reviews and AI reviews; independent review by a person ([issue #21](https://github.com/cdcavell/RCDS/issues/21)) is open, and the source locators have not been checked by a person. The finite checks (exhaustive on $\{-1, 0, 1\}^N$ for $N \le 6$, targeted boundary tests, and 1,000 fixed-seed generated cases per property for even lengths up to 64) illustrate the results and prove none of them. ([Review status](docs/investigations/RCDS-005.md#review-status))
- **What would overturn it.** An error in any argument found on review, a sequence in $\ell^2$ whose even or odd part is not square-summable, or a pair $x \le x'$ for which $u(x) \le u(x')$ fails (or the converse) under the coordinatewise/product orders. A source that already states a result would change its classification to *reproduction*, not its truth. A negative, modest or already-known outcome is recorded as a valid completion.
- **What it does not show.** Novelty; anything about iterating $u$ or about orders, norms or index sets the record did not choose; and any physical, causal, temporal or philosophical claim. The coordinatewise order is a partial order on sequences, not a causal order.
- **Why it matters to the programme.** The maintainer accepted the draft's bounded programme comparison on 2026-12-15: RCDS-005 offers motivation only for RCDS-003 until new categorical obligations exist, supplies RCDS-006 with a mathematical example only, and has no material connection to RCDS-007. RCDS-005 remains provisional pending independent review; any later use must say so.

**Why a possibly already-known construction is a useful first specimen.** RCDS-005 is small and concrete. It runs the whole research process end to end on one map: fixed definitions, a bounded literature search, written proofs, counterexamples, finite checks and review. It also separates properties that are easy to run together, such as norm preservation, smoothness and order preservation, and shows that the order result depends on which order is chosen. If the construction turns out to be textbook material, the specimen has still tested whether the process records that honestly, and it gives later investigations a baseline whose status is recorded instead of assumed. None of this is a claim that RCDS-005 is a mathematical contribution.

To check it yourself: read the [question](docs/investigations/RCDS-005.md#question) and [definitions](docs/investigations/RCDS-005.md#definitions-and-assumptions), then the [results](docs/investigations/RCDS-005.md#results) and [counterexamples](docs/investigations/RCDS-005.md#counterexamples-and-failed-approaches), and run the finite checks with `dotnet run --project src/RCDS.Rcds005.FiniteChecks --configuration Release`. Errors are welcome as issues; see [contributing](CONTRIBUTING.md).

## RCDS Interactive Laboratory

Explore the finite computational examples from RCDS-001, RCDS-003, RCDS-005 and RCDS-006 using your own inputs. The explorers are educational interfaces to the shared, exact C# engine in `RCDS.Core`, with editable inputs, presets and copyable reproducibility details.

| Explorer | What you can calculate | Research record |
| --- | --- | --- |
| RCDS-001 — Guarded feedback on streams (`/Laboratory/Rcds001`) | The guarded solution and traced output of one feedback loop on an integer input prefix, stage by stage, with a check of your own candidate; censuses of guarded and unguarded solutions, of chain maps and prefix-causal functions, and of sections on small truncated chains. Finite checks; they do not establish statements about streams. | [RCDS-001](docs/investigations/RCDS-001.md) · [Independent review #122](https://github.com/cdcavell/RCDS/issues/122) |
| RCDS-003 — Fixed points of P(X) = X × X (`/Laboratory/Rcds003`) | The product functor on finite functions, algebra and coalgebra morphism censuses between finite structures, every map X → X × X for small X, and the Cantor-pairing fixed point on ℕ with its two witness morphisms. Finite checks; they do not establish initiality, terminality or canonicality. | [RCDS-003](docs/investigations/RCDS-003.md) · [Independent review #104](https://github.com/cdcavell/RCDS/issues/104) |
| RCDS-005 — Finite unfolding (`/Laboratory/Rcds005`) | Even/odd splitting and recomposition, squared-norm decomposition, linearity, coordinatewise and lexicographic order, and prefix observation collisions. | [RCDS-005](docs/investigations/RCDS-005.md) · [Independent review #21](https://github.com/cdcavell/RCDS/issues/21) |
| RCDS-006 — Joint observation (`/Laboratory/Rcds006`) | Individual and joint outputs of finite families of integer matrices, exact ranks and common kernels, collision witnesses, and a finite subfamily preserving the common kernel. | [RCDS-006](docs/investigations/RCDS-006.md) · [Independent review #89](https://github.com/cdcavell/RCDS/issues/89) |

**Run the laboratory locally** from the repository root with the SDK specified in `global.json`:

```powershell
dotnet restore --locked-mode
dotnet run --project src/RCDS.Web --launch-profile https
```

Open `https://localhost:7209/Laboratory` once the application is listening (the `https` profile also binds `http://localhost:5195`). For HTTP-only startup use `dotnet run --project src/RCDS.Web --launch-profile http` and open `http://localhost:5195/Laboratory`. On Windows or macOS, if the HTTPS development certificate is not trusted, run `dotnet dev-certs https --trust` and restart the application. Use the actual listening address if your local configuration overrides the default. No sign-in is required for the laboratory pages. See the [software laboratory guide](docs/software-laboratory.md#interactive-laboratory-issue-93) for example routes, input limits and configuration.

**Scope and availability.** These are bounded, exact finite-dimensional mathematical demonstrations, not proofs of infinite-dimensional statements, independent mathematical review, empirical validation or physical models. The NCAT-derived ASP.NET Core application on `main` hosts the calculators locally; GitHub Pages provides documentation only. No public calculator is deployed.

## What RCDS is investigating

The working question is whether a structure can be described by reversible recursive unfolding and composition, with no absolute origin, terminal level or external time ordering, and what mathematics already says about such structures. The [investigation register](RESEARCH_STATUS.md#investigation-register) breaks that question into bounded investigations, each tied to primary literature:

| ID | Investigation | Status |
| --- | --- | --- |
| RCDS-001 | [Causal morphisms and recursion](docs/investigations/RCDS-001.md) | Active: open for independent review ([Issue #122](https://github.com/cdcavell/RCDS/issues/122)); bounded draft reproduction completed ([Issue #120](https://github.com/cdcavell/RCDS/issues/120)) |
| RCDS-002 | Self-similarity and reversible composition | Planned |
| RCDS-003 | [Endofunctor fixed points](docs/investigations/RCDS-003.md) | Active: open for independent review ([Issue #104](https://github.com/cdcavell/RCDS/issues/104)); bounded draft reproduction completed ([Issue #103](https://github.com/cdcavell/RCDS/issues/103)) |
| RCDS-004 | Causal orders and spacetime | Planned |
| RCDS-005 | [Ordered Hilbert-space unfolding](docs/investigations/RCDS-005.md) | Active: open for independent review ([Issue #21](https://github.com/cdcavell/RCDS/issues/21)) |
| RCDS-006 | [Observation and horizons](docs/investigations/RCDS-006.md) | Active: open for independent review ([Issue #89](https://github.com/cdcavell/RCDS/issues/89)); bounded draft reproduction completed ([Issue #82](https://github.com/cdcavell/RCDS/issues/82)) |
| RCDS-007 | Relational time | Exploratory |

These topics may turn out to be connected, but that connection is a motivation, not a result. Until investigations show it, the broader unification is not evidence for anything.

To find the current document for each investigation, see [Investigation planning](RESEARCH_STATUS.md#investigation-planning) in the research status. It distinguishes the active RCDS-001, RCDS-003, RCDS-005 and RCDS-006 records from the three remaining preliminary planning drafts, which are not investigation records and state no findings. The RCDS-001, RCDS-003 and RCDS-006 preparation documents are retained as historical scope and source-check provenance.

## Current maturity and what is not claimed

RCDS is at an early stage: RCDS-005 is active and open for independent review ([Issue #21](https://github.com/cdcavell/RCDS/issues/21)); RCDS-006 is active and open for independent review of its completed bounded draft reproduction ([Issue #89](https://github.com/cdcavell/RCDS/issues/89)); RCDS-003 is active and open for independent review ([Issue #104](https://github.com/cdcavell/RCDS/issues/104)) after completion of its bounded draft reproduction ([Issue #103](https://github.com/cdcavell/RCDS/issues/103)), whose record contains draft arguments for all six proof obligations; RCDS-001 is active and open for independent review ([Issue #122](https://github.com/cdcavell/RCDS/issues/122)) after completion of its bounded draft reproduction ([Issue #120](https://github.com/cdcavell/RCDS/issues/120)), whose record contains draft arguments for all six proof obligations and both failure checks; the other investigations remain at the planning stage. At present the repository records:

- **No validated findings.**
- **No original theorem**, and no claim that any project question is open in the wider literature.
- **No physical prediction.** Mathematical consistency alone is not empirical confirmation.
- **No independently validated reproduction** of a published result.
- **No independently validated computational implementation.** The RCDS-specific code implements finite RCDS-005 specimens, finite RCDS-006 checks on integer matrices, finite RCDS-003 specimens of the product functor, and finite RCDS-001 truncated-chain and feedback checks, with tests, in `src/RCDS.Core`; they illustrate finite cases and do not prove the general mathematical statements. The ASP.NET Core application in this repository is inherited infrastructure and implements no RCDS mathematics itself; since issue #93 it hosts a local [interactive laboratory](docs/software-laboratory.md#interactive-laboratory-issue-93) that presents `RCDS.Core` calculations for finite RCDS-005 examples, finite RCDS-006 observation families, finite RCDS-003 fixed-point specimens and, since [issue #121](https://github.com/cdcavell/RCDS/issues/121), finite RCDS-001 feedback prefixes and truncated chains (see [inherited scaffold](#inherited-application-scaffold)).

Version `0.0.0-alpha-5` marks RCDS-001 causal morphisms and recursion: the bounded RCDS-001 feedback-loop draft reproduction, pending independent human mathematical review, with finite C# truncated-chain and guarded-feedback checks and a laboratory explorer, added to the RCDS-005, RCDS-006 and RCDS-003 artifacts of earlier versions, so the local interactive laboratory now covers all four active investigations; it also includes the first revision of the [living preprint](docs/paper/preprint.md). See [GitHub Releases](https://github.com/cdcavell/RCDS/releases) for published pre-releases. A version number describes the state of the software, not of the research. [RESEARCH_STATUS.md](RESEARCH_STATUS.md) is the authoritative statement of where each investigation stands.

## Current priority: independent reviews

Reviewers may choose one alpha-5 obligation using the [commit-pinned review packet](docs/alpha-5-review-packet.md), including typed construction cards, issue links and reproducibility instructions. Independent review can proceed in parallel with RCDS-002 source verification and separately approved bounded activation; no full review or acceptance gate is waived.

The repository has enough infrastructure to support serious work, so the next step is research, not more machinery. RCDS-005 remains active while it awaits independent human review; it did not block completion of the bounded RCDS-006 draft reproduction. Further RCDS-005 tests are frozen unless review or a defect exposes a need.

RCDS-006 remains Active following completion of [issue #82](https://github.com/cdcavell/RCDS/issues/82), the bounded draft reproduction of exact joint injectivity and finite common-kernel reduction for finite-dimensional real linear observations. The preparation issue #78 is complete; source locators were verified by the maintainer. The [RCDS-006 record](docs/investigations/RCDS-006.md#results) contains draft P1–P3 arguments and exact validation cases; independent mathematical review is outstanding, requested under [issue #89](https://github.com/cdcavell/RCDS/issues/89), and no validated findings are claimed. Set-theoretic, approximate, operational, causal and physical questions remain separate and deferred. New workflows, release mechanisms, badges and governance documents remain frozen until an active research need exposes a gap. See the [current priority](RESEARCH_STATUS.md#current-priority), the [RCDS-005 record](docs/investigations/RCDS-005.md) and the [RCDS-006 preparation record](docs/rcds-006-preliminary-definitions.md).

RCDS-003 was activated by the maintainer on 2026-12-16 for one bounded reproduction ([Issue #103](https://github.com/cdcavell/RCDS/issues/103)): in the category of sets and functions, the product endofunctor $P(X)=X\times X$, its initial algebra and terminal coalgebra, its finite fixed points, a fixed point on $\mathbb N$ that is neither initial nor terminal, and whether a canonical fixed point exists under Adámek, Milius and Moss's Definition 4.3, adopted as the local convention for this target only. The [RCDS-003 record](docs/investigations/RCDS-003.md#results) contains draft arguments for the six proof obligations, exact validation cases and provisional classifications; lookup L1 located sources for the finite-counting lemmas and Cantor-pairing bijectivity, which the maintainer verified on 2026-12-16; the draft execution issue #103 is closed as completed, and independent mathematical review is outstanding under [issue #104](https://github.com/cdcavell/RCDS/issues/104), and no validated findings are claimed. No RCDS-005 or RCDS-006 result is imported. See the [RCDS-003 preparation record](docs/rcds-003-preliminary-definitions.md).

RCDS-001 was activated by the maintainer on 2026-12-17 for one bounded reproduction ([Issue #120](https://github.com/cdcavell/RCDS/issues/120)): in the category of sets and functions, one feedback loop on streams over an inhabited set, closed with the relative trace of Basold and Ralaivaosaona (2023), and whether its solution exists, is unique and gives a causal map. "Causal" here is the source's categorical property of stream maps, not physical causality. The bounded draft reproduction was completed and issue #120 closed on 2026-12-17; the record is open for independent review ([Issue #122](https://github.com/cdcavell/RCDS/issues/122)). The [RCDS-001 record](docs/investigations/RCDS-001.md) lists obligations Q1–Q6. All six, and the planned failure checks, now have provisional draft arguments that are not independently reviewed: the guarded loop has exactly one solution and the traced map is causal, while without the guard a solution can fail to exist or fail to be unique. The record also notes that the section hypothesis of the source's Theorem 4 fails for alphabets with two or more letters, while its conclusion still holds in this case. No validated result is claimed. See the [issue #118 source audit](docs/rcds-001-preliminary-definitions.md#issue-118-primary-source-audit-2026-12-17).

## Further reading

After [Start here](#start-here-the-current-mathematical-result):

1. [Research status](RESEARCH_STATUS.md): the investigation register, the current priority and what is not claimed.
2. [Research methodology](docs/research-methodology.md): the investigation lifecycle, the traceability chain from question to manuscript, and claim classification.
3. [RCDS-005 record](docs/investigations/RCDS-005.md): the full record, including prior literature, the arguments, revision history and review log.
4. [Bibliography](literature/bibliography.bib) and [attribution policy](docs/attribution-policy.md).
5. [Living preprint](docs/paper/preprint.md) (canonical URL <https://cdcavell.github.io/RCDS/docs/paper/preprint.html>): a provisional synthesis of the four active investigation records, revised as they change; not peer reviewed or independently reviewed, and no finalized paper exists yet. Its rules and revision lifecycle are in the [working paper guide](docs/paper/README.md).
6. [Contributing](CONTRIBUTING.md) and [roadmap](docs/roadmap.md).

## Development environment

Everything needs the .NET SDK selected in `global.json` (10.0 or later). To reproduce the research code only:

```powershell
dotnet restore --locked-mode
dotnet run --project src/RCDS.Rcds005.FiniteChecks --configuration Release
dotnet run --project src/RCDS.Rcds006.FiniteChecks --configuration Release
dotnet test --project tests/RCDS.Core.Tests --configuration Release
```

To build and test everything, including the inherited application, and run that application (Docker is needed only for Docker Compose):

```powershell
dotnet build --configuration Release
dotnet test --configuration Release
dotnet run --project src/RCDS.Web --launch-profile https
```

With the application running, open `https://localhost:7209/Laboratory` (or the actual listening address) for the [RCDS Interactive Laboratory](#rcds-interactive-laboratory).

The [software laboratory](docs/software-laboratory.md) document covers the inherited scaffold in full: template options, authentication and endpoint access, data access and migrations, Docker Compose, configuration and health checks. The [project site README](site/README.md) explains how to build the site locally, and [repository controls](eng/repository-controls/README.md) cover the branch model and rulesets.

### Implementation language

RCDS uses C# and .NET for all engine functionality and engine tests. Other languages may support repository operations and presentation. See the [contribution guidelines](CONTRIBUTING.md#implementation-language-policy) for details.

## Inherited application scaffold

Most of the code in this repository is not research. This section says where it came from and how to tell it apart from RCDS work.

### Why the repository contains an ASP.NET Core application

RCDS was generated from the [NetCoreApplicationTemplate](https://github.com/AsiBackbone/NetCoreApplicationTemplate) (NCAT) v2.11.15 scaffold, an ASP.NET Core application template with logging, security headers, authentication, data access, health checks, Docker support and tests. It gives the project a tested, secure host for future computational work, such as numerical specimens, experiments and an interface for exploring them, without building that infrastructure from scratch.

The interactive laboratory (issues #93, #94, #105 and #121) is the first such use. Its pages present calculations made by `RCDS.Core`; the application itself still implements no RCDS mathematics. If the research does not come to need it, the application will be explicitly reduced to supporting infrastructure rather than presented as part of the research.

### What is inherited and what is RCDS work

| Category | Where | Notes |
| --- | --- | --- |
| **Inherited NCAT code** | `src/RCDS.Web`, `src/RCDS.Infrastructure`, `tests/RCDS.Web.Tests`, `RCDS.slnx` (the solution file, which also lists the RCDS projects), `Dockerfile`, `docker-compose.yml`, `.env.example`, `ASSETS-LICENSES.md`, [software laboratory](docs/software-laboratory.md) | Generated by the scaffold under the RCDS name. Since then changed by dependency updates (package versions, lock files, container image digests) and by the laboratory pages of issues #93 and #94 (`Controllers/LaboratoryController.cs`, `Laboratory/`, `Views/Laboratory/`, the `_Laboratory*` shared views, `wwwroot/css/laboratory.css` and `tests/RCDS.Web.Tests/Laboratory/`; links from the landing and sign-in pages, Web project reference and Docker restore inputs), which present `RCDS.Core` results. Not research. The pristine scaffold is kept on the `ncat-baseline` branch and the `ncat/v2.11.15` tag. |
| **RCDS-modified infrastructure** | `.github/`, `eng/`, `.editorconfig` (header comment only), `Directory.Build.props`, `Directory.Packages.props`, `global.json`, `CITATION.cff`, `.zenodo.json`, [`SECURITY.md`](SECURITY.md) | Added or changed by RCDS for CI, security scanning, the security reporting policy, repository controls, versioning, archival metadata and the site builder. Supports the research; produces no findings. |
| **RCDS research code** | [`src/RCDS.Core`](src/RCDS.Core/) (dependency-free library), [`src/RCDS.Rcds005.FiniteChecks`](src/RCDS.Rcds005.FiniteChecks/) and [`src/RCDS.Rcds006.FiniteChecks`](src/RCDS.Rcds006.FiniteChecks/) (runners) and [`tests/RCDS.Core.Tests`](tests/RCDS.Core.Tests/) | Written in C#. Holds finite checks for RCDS-005 (issue #46), RCDS-006 (issue #91), RCDS-003 (issue #105) and RCDS-001 (issue #120); see *Computational artifacts* in the [RCDS-005](docs/investigations/RCDS-005.md#computational-artifacts), [RCDS-006](docs/investigations/RCDS-006.md#computational-artifacts), [RCDS-003](docs/investigations/RCDS-003.md#computational-artifacts) and [RCDS-001](docs/investigations/RCDS-001.md#computational-artifacts) records for how to run them. A finite check is a computational finding, never a proof. |
| **Research documents** | [`RESEARCH_STATUS.md`](RESEARCH_STATUS.md), [`docs/`](docs/research-methodology.md) (methodology, attribution policy, investigation records, working paper, roadmap), [`literature/bibliography.bib`](literature/bibliography.bib) | The authoritative research record. |
| **Generated publication output** | The [project site](https://cdcavell.github.io/RCDS/), built from `site/` and the research documents by `eng/site/build_site.py` | Derived at deploy time and never committed. The source documents stay authoritative. |

Directory-level notes in [`src/`](src/README.md), [`tests/`](tests/README.md) and [`eng/`](eng/README.md) repeat this distinction where the code lives.

## License

Copyright (c) 2026 Christopher D. Cavell. RCDS is dual-licensed by content type:

| Content | License |
| --- | --- |
| **Code:** source code, tests, build and configuration files, scripts, workflows, the site builder in `eng/site/` and the static site files in `site/`, and anything not listed as documentation | [MIT License](LICENSE.txt) |
| **Documentation:** everything under `docs/` (including the working paper and investigation records), `README.md`, `RESEARCH_STATUS.md`, `CHANGELOG.md`, `CONTRIBUTING.md`, the other Markdown documentation in the repository, `literature/bibliography.bib` as compiled, and the pages generated from these on the [project site](https://cdcavell.github.io/RCDS/) | [Creative Commons Attribution 4.0 International (CC BY 4.0)](LICENSE-CC-BY-4.0.txt) |

Exceptions:

- Code examples and snippets in the documentation are also available under the MIT License, so they can be used in code.
- [`docs/software-laboratory.md`](docs/software-laboratory.md) and the development instructions in this README come from the NetCoreApplicationTemplate scaffold, which is MIT-licensed; that text also remains available under the MIT License.
- Third-party packages and assets keep their own licenses; see [`ASSETS-LICENSES.md`](ASSETS-LICENSES.md), which is not covered by CC BY 4.0. Works cited in the bibliography belong to their authors; the license covers only the bibliography as compiled.

To reuse documentation, credit it as, for example: "RCDS documentation by Christopher D. Cavell (https://github.com/cdcavell/RCDS), licensed under CC BY 4.0", link to the license, and indicate any changes.
