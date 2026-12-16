# Research status

Established: 2026-12-08. RCDS-005 is active and open for independent review ([Issue #21](https://github.com/cdcavell/RCDS/issues/21)); RCDS-006 is active and open for independent review ([Issue #89](https://github.com/cdcavell/RCDS/issues/89)) after completion of the bounded draft reproduction ([Issue #82](https://github.com/cdcavell/RCDS/issues/82)); RCDS-003 is active and open for independent review ([Issue #104](https://github.com/cdcavell/RCDS/issues/104)) after completion of the bounded draft reproduction ([Issue #103](https://github.com/cdcavell/RCDS/issues/103)); the other investigations remain at the planning stage.

> Recursivity is a property of the structure. The horizon is a property of our relationship with it.

This is a research motivation, not a proved universal statement. No original theorem, physical prediction or independently validated reproduction is claimed at this stage. The RCDS-specific code implements finite RCDS-005 specimens, exact RCDS-006 finite linear-observation and common-kernel checks, and finite RCDS-003 specimens of the product functor (issue #105), with tests and a local interactive laboratory presenting these C# calculations. These computational artifacts illustrate finite cases; they do not prove the infinite-dimensional RCDS-005 result, the general RCDS-006 statements or the RCDS-003 universal properties. A short summary of the RCDS-005 result for new readers is under [Start here](README.md#start-here-the-current-mathematical-result) in the README; the [RCDS-005 record](docs/investigations/RCDS-005.md) is authoritative.

## Current priority

Recorded 2026-12-12; superseded by the maintainer decision recorded 2026-12-15 below. The earlier priority made completion of RCDS-005 the gatekeeper for the rest of the programme and required it to:

1. prove or disprove the stated properties ([proof obligations](docs/investigations/RCDS-005.md#proof-obligations));
2. identify what is already established in the literature;
3. state what the construction demonstrates;
4. state what it does not demonstrate;
5. then decide whether it materially informs RCDS-003, RCDS-006 or RCDS-007.

The outcome does not need to be novel. A rigorous modest, already-known or negative result is a valid completion, for example: the construction is valid under specified assumptions; it is a standard Hilbert-space isomorphism; order preservation depends on the chosen coordinatewise order; finite computational demonstrations illustrate but do not prove the infinite-dimensional result; the construction does or does not support a particular RCDS interpretation.

The mathematical work and provisional conclusions now exist, but independent review remains open. The conceptual unity of RCDS-001 to RCDS-007 remains a motivation, not evidence.

**Maintainer decision, 2026-12-15.** RCDS-005 remains Active while it awaits a technically informed independent human review under issue #21. It no longer blocks bounded preparation of the next investigation. The RCDS-005 record is frozen except for review outcomes, corrections, or a separately justified need: no further finite-test expansion, computational artifact or broad literature pass is planned. A checked source with an exact locator may later refine the source-bearing classifications, but unchecked textbook suggestions are not citations and the completed bounded search is not reopened merely to replace the phrase *proved, source not located*. The phrase means that the elementary construction was proved in the record, the exact statement was not found within the documented search scope, and no originality is claimed.

**Superseded 2026-12-15 by the activation decision below:** the next priority is **narrow preparation for RCDS-006**, while its register status remains *Exploratory*. The first task is to select and check primary literature, then formulate one bounded mathematical reproduction around joint observations: when a family of individually non-injective maps has an injective joint map, and under what hypotheses a finite subfamily suffices. The set-theoretic and linear versions, approximate recovery, operational observation, causal boundaries and physical horizons must remain separate. A separate maintainer-approved change is still required to activate RCDS-006 and create its authoritative investigation record. Any RCDS-006 statement that uses RCDS-005 must name the dependency and inherits RCDS-005's provisional review status.

**Maintainer activation decision, 2026-12-15.** Following the completed [preparation issue #78](https://github.com/cdcavell/RCDS/issues/78), the maintainer confirmed personal verification of the Birkhoff and Axler locators in [PR #83](https://github.com/cdcavell/RCDS/pull/83#issuecomment-7741507128), accepted the bounded scope and authorized a separate activation change. RCDS-006 is now Active for [issue #82](https://github.com/cdcavell/RCDS/issues/82) only: exact joint injectivity of real finite-dimensional linear observations and finite reduction preserving the full common kernel, with the proposed dimension bound. At activation the [authoritative record](docs/investigations/RCDS-006.md) assigned open proof obligations and established no findings. General set-theoretic and nonlinear observations, recovery as a separate target, approximate or operational observation, causal boundaries and physical horizons remain deferred. The title remains programme motivation, not a horizon criterion. RCDS-005 remains Active for independent review; no result is imported or review status changed. Any extension requires a subsequent maintainer decision.

**Issue #82 draft reproduction completed (2026-12-15).** PR #85 is merged and issue #82 is closed as completed; independent review is tracked separately. The [RCDS-006 record](docs/investigations/RCDS-006.md#results) now contains arguments for P1–P3, exact validation cases and provisional claim classifications for the authorized linear target. Independent mathematical review is outstanding and is requested under [issue #89](https://github.com/cdcavell/RCDS/issues/89); no validated finding or extension of scope is claimed. RCDS-005 review (#21) remains unchanged.

**Maintainer activation decision, 2026-12-16 (RCDS-003).** Following the completed [preparation issue #101](https://github.com/cdcavell/RCDS/issues/101) and the maintainer's source-locator verification on [PR #106](https://github.com/cdcavell/RCDS/pull/106#issuecomment-7775401356), the maintainer [explicitly authorized activation of RCDS-003 under issue #102](https://github.com/cdcavell/RCDS/issues/102#issuecomment-7777527552) and adopted Adámek, Milius and Moss (2018), Definition 4.3, as the local canonical-fixed-point convention for this target only. RCDS-003 is now Active for [Issue #103](https://github.com/cdcavell/RCDS/issues/103) only: in the category of sets and functions, the product endofunctor $P(X)=X\times X$, $P(f)=f\times f$, with six proposed statements on functoriality, the initial algebra, the terminal coalgebra, finite fixed points, a fixed point on $\mathbb N$ that is neither initial nor terminal, and canonical fixed points. The [authoritative record](docs/investigations/RCDS-003.md) assigned proof obligations P1–P6, all open at activation; no proof or finding was established by activation. Independent mathematical review is tracked under [issue #104](https://github.com/cdcavell/RCDS/issues/104), and any laboratory illustration under [issue #105](https://github.com/cdcavell/RCDS/issues/105) needs its own authorization. Other categories and functors, classification of infinite carriers, code, and causal, temporal or physical interpretation remain excluded. No RCDS-005 or RCDS-006 result is imported, and their independent reviews (#21, #89) are unchanged. Any extension requires a subsequent maintainer decision.

**Issue #103 draft reproduction (2026-12-16).** The [RCDS-003 record](docs/investigations/RCDS-003.md#results) now contains draft arguments for P1–P6, exact validation cases, a recorded failed approach and provisional claim classifications for the authorized target. Within that scope none of the six proposed statements was corrected or refuted; the provisional draft conclusion is that under the adopted Definition 4.3, $P$ has no canonical fixed point. Lookup L1 located sources for the finite-counting lemmas and Cantor-pairing bijectivity; their locators and provisional reproduction classifications are recorded in the authoritative record, and the maintainer verified those locators on 2026-12-16 under #103; the independent check is still pending. Issue #103 was reconciled with the record and closed as completed on 2026-12-16. Independent mathematical review is outstanding under [issue #104](https://github.com/cdcavell/RCDS/issues/104); no validated finding or extension of scope is claimed. RCDS-005 and RCDS-006 reviews (#21, #89) are unchanged.

Infrastructure remains frozen: no new workflows, release mechanisms, badges, governance documents or documentation frameworks unless an active research need exposes a gap. Maintenance of existing infrastructure, such as dependency and security updates, continues. Exceptions approved by the maintainer: [SECURITY.md](SECURITY.md) (2026-12-14), added to give security reports a private route and to close the OpenSSF Scorecard *Security-Policy* code scanning alert.

The work divides into execution units that may be tracked as GitHub issues, while each [investigation record](docs/investigations/README.md) stays authoritative: literature review, formal proof obligations, computational sanity checks, independent review, and integration of accepted findings into the [working paper](docs/paper/README.md).

## Investigation register

| ID | Investigation | Status | Initial source / next step |
| --- | --- | --- | --- |
| RCDS-001 | Causal morphisms and recursion | Planned | [Basold and Ralaivaosaona (2023)](https://doi.org/10.4230/LIPIcs.CALCO.2023.18); reproduce a selected construction and distinguish its causality notion from spacetime causality. |
| RCDS-002 | Self-similarity and reversible composition | Planned | [Leinster (2011)](https://doi.org/10.1016/j.aim.2010.10.009); study gluing constructions and universal solutions. |
| RCDS-003 | Endofunctor fixed points | Active: open for independent review ([Issue #104](https://github.com/cdcavell/RCDS/issues/104)); bounded draft reproduction completed ([Issue #103](https://github.com/cdcavell/RCDS/issues/103)) | [Adamek, Milius and Moss (2018)](https://doi.org/10.1016/j.jlamp.2017.11.003) and [Lambek (1968)](https://doi.org/10.1007/BF01110627); prove or refute P1–P6 for the product functor $X\mapsto X\times X$ on sets, distinguishing arbitrary fixed points from initial algebras and terminal coalgebras; categorical generalization and interpretation excluded. |
| RCDS-004 | Causal orders and spacetime | Planned | [Bombelli et al. (1987)](https://doi.org/10.1103/PhysRevLett.59.521); study the locally finite order and its relationship to continuum geometry. |
| RCDS-005 | Ordered Hilbert-space unfolding | Active: open for independent review ([Issue #21](https://github.com/cdcavell/RCDS/issues/21)) | Verify even/odd coordinate splitting on real square-summable sequences as a smooth order isomorphism; locate relevant prior literature before claiming any contribution. |
| RCDS-006 | Observation and horizons | Active: open for independent review ([Issue #89](https://github.com/cdcavell/RCDS/issues/89)); bounded draft reproduction completed ([Issue #82](https://github.com/cdcavell/RCDS/issues/82)) | Seek independent review of the drafted joint-injectivity criterion and finite common-kernel reduction for finite-dimensional real linear observations; causal and physical interpretation excluded. |
| RCDS-007 | Relational time | Exploratory | Survey existing approaches and identify a precise question without assuming time emerges. |

Identifiers are local research labels, not GitHub issue numbers. *Active* means an investigation record exists and its definitions and proof obligations are being worked. Detailed [investigation records](docs/investigations/README.md) are kept for investigations that have started. These are project questions; their status as unresolved problems in the wider literature has not been established.

## Investigation planning

This section lists the current document for each investigation. It does not change any status: the [register](#investigation-register) above sets status, and the [current priority](#current-priority) sets the order of work.

RCDS-003, RCDS-005 and RCDS-006 have **active authoritative investigation records**. The four other investigations have **preliminary planning** drafts, not active records: their terminology includes candidate definitions and deferred placeholders, not established findings or proof obligations. The RCDS-003 and RCDS-006 preparation drafts are retained as historical scope and source-check provenance; each active record governs its authorized target.

| ID | Investigation | Register status | Current document | Document type |
| --- | --- | --- | --- | --- |
| RCDS-001 | Causal morphisms and recursion | Planned | [RCDS-001 preliminary definitions](docs/rcds-001-preliminary-definitions.md) | Preliminary planning |
| RCDS-002 | Self-similarity and reversible composition | Planned | [RCDS-002 preliminary definitions](docs/rcds-002-preliminary-definitions.md) | Preliminary planning |
| RCDS-003 | Endofunctor fixed points | Active: open for independent review ([Issue #104](https://github.com/cdcavell/RCDS/issues/104)); bounded draft reproduction completed ([Issue #103](https://github.com/cdcavell/RCDS/issues/103)) | [RCDS-003 investigation record](docs/investigations/RCDS-003.md) ([preparation record](docs/rcds-003-preliminary-definitions.md)) | **Active authoritative investigation record** |
| RCDS-004 | Causal orders and spacetime | Planned | [RCDS-004 preliminary definitions](docs/rcds-004-preliminary-definitions.md) | Preliminary planning |
| RCDS-005 | Ordered Hilbert-space unfolding | Active: open for independent review ([Issue #21](https://github.com/cdcavell/RCDS/issues/21)) | [RCDS-005 investigation record](docs/investigations/RCDS-005.md) | **Active authoritative investigation record** |
| RCDS-006 | Observation and horizons | Active: open for independent review ([Issue #89](https://github.com/cdcavell/RCDS/issues/89)); bounded draft reproduction completed ([Issue #82](https://github.com/cdcavell/RCDS/issues/82)) | [RCDS-006 investigation record](docs/investigations/RCDS-006.md) ([preparation record](docs/rcds-006-preliminary-definitions.md)) | **Active authoritative investigation record** |
| RCDS-007 | Relational time | Exploratory | [RCDS-007 preliminary definitions](docs/rcds-007-preliminary-definitions.md) | Preliminary planning |

Each planning draft contains a proposed activation checklist. Activation requires a separate maintainer decision and record change. Those conditions are now met for the single authorized RCDS-006 target and the single authorized RCDS-003 target; the four other planning drafts remain deferred. The conceptual unity of RCDS-001 to RCDS-007 remains a motivation, not evidence.

## Candidate questions

- Which categories and functors admit nontrivial reversible fixed-point constructions?
- What prevents a finite-dimensional manifold from being smoothly isomorphic to its Cartesian square, and which alternative constructions avoid that restriction?
- Under what assumptions can recursive structural representations extend in both directions?
- Which observation maps preserve or lose distinctions, and can combined observations recover them?
- Under what conditions, if any, do recursive structures preserve causal horizons?
- Can a local temporal measure be derived without assuming an existing temporal order?

## Initial validation targets

For the real Hilbert-space specimen (RCDS-005; see its [proof obligations](docs/investigations/RCDS-005.md#proof-obligations)), check square summability, norm preservation, smoothness, order preservation in both directions and inverse identities. Compare finite projections with the identity observation and with the full family of coordinate projections. Explicitly distinguish the infinite-dimensional proof from finite computational tests. The binary product and coordinatewise order are example choices, not universal axioms.

## Findings and review

No validated findings are recorded yet. As investigations proceed, record source locators, claim classification, evidence, limitations, reviewer status and links to artifacts. Preserve failed reproductions and counterexamples. Philosophical interpretations must remain separate from mathematical findings.

See [methodology](docs/research-methodology.md), [attribution policy](docs/attribution-policy.md), [bibliography](literature/bibliography.bib), [roadmap](docs/roadmap.md) and [changelog](CHANGELOG.md).
