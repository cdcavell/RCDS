# Research status

Established: 2026-12-08. RCDS-005 is active and open for independent review ([Issue #21](https://github.com/cdcavell/RCDS/issues/21)); the other investigations are at the planning stage.

> Recursivity is a property of the structure. The horizon is a property of our relationship with it.

This is a research motivation, not a proved universal statement. No original theorem, physical prediction, completed reproduction or validated computational implementation is claimed at this stage. The only RCDS-specific code is the RCDS-005 finite sanity checks, which illustrate finite cases and prove nothing. A short summary of the RCDS-005 result for new readers is under [Start here](README.md#start-here-the-current-mathematical-result) in the README; the [RCDS-005 record](docs/investigations/RCDS-005.md) is authoritative.

## Current priority

Recorded 2026-12-12. **Completing RCDS-005 is the gatekeeper for the rest of the programme.** Before the other investigations are expanded, RCDS-005 is to:

1. prove or disprove the stated properties ([proof obligations](docs/investigations/RCDS-005.md#proof-obligations));
2. identify what is already established in the literature;
3. state what the construction demonstrates;
4. state what it does not demonstrate;
5. then decide whether it materially informs RCDS-003, RCDS-006 or RCDS-007.

The outcome does not need to be novel. A rigorous modest, already-known or negative result is a valid completion, for example: the construction is valid under specified assumptions; it is a standard Hilbert-space isomorphism; order preservation depends on the chosen coordinatewise order; finite computational demonstrations illustrate but do not prove the infinite-dimensional result; the construction does or does not support a particular RCDS interpretation.

Until that work exists, the conceptual unity of RCDS-001 to RCDS-007 remains a motivation, not evidence.

Infrastructure is frozen in the meantime: no new workflows, release mechanisms, badges, governance documents or documentation frameworks unless a research need exposes a gap. Maintenance of existing infrastructure, such as dependency and security updates, continues. Exceptions approved by the maintainer: [SECURITY.md](SECURITY.md) (2026-12-14), added to give security reports a private route and to close the OpenSSF Scorecard *Security-Policy* code scanning alert.

The work divides into execution units that may be tracked as GitHub issues, while the [investigation record](docs/investigations/RCDS-005.md) stays authoritative: literature review, formal proof obligations, computational sanity checks, independent review, and integration of accepted findings into the [working paper](docs/paper/README.md).

## Investigation register

| ID | Investigation | Status | Initial source / next step |
| --- | --- | --- | --- |
| RCDS-001 | Causal morphisms and recursion | Planned | [Basold and Ralaivaosaona (2023)](https://doi.org/10.4230/LIPIcs.CALCO.2023.18); reproduce a selected construction and distinguish its causality notion from spacetime causality. |
| RCDS-002 | Self-similarity and reversible composition | Planned | [Leinster (2011)](https://doi.org/10.1016/j.aim.2010.10.009); study gluing constructions and universal solutions. |
| RCDS-003 | Endofunctor fixed points | Planned | [Adamek, Milius and Moss (2018)](https://doi.org/10.1016/j.jlamp.2017.11.003); distinguish arbitrary fixed points from initial algebras and final coalgebras. |
| RCDS-004 | Causal orders and spacetime | Planned | [Bombelli et al. (1987)](https://doi.org/10.1103/PhysRevLett.59.521); study the locally finite order and its relationship to continuum geometry. |
| RCDS-005 | Ordered Hilbert-space unfolding | Active: open for independent review ([Issue #21](https://github.com/cdcavell/RCDS/issues/21)) | Verify even/odd coordinate splitting on real square-summable sequences as a smooth order isomorphism; locate relevant prior literature before claiming any contribution. |
| RCDS-006 | Observation and horizons | Exploratory | Compare finite coordinate projections, joint observations and causal boundaries; identify primary literature before extending the model. |
| RCDS-007 | Relational time | Exploratory | Survey existing approaches and identify a precise question without assuming time emerges. |

Identifiers are local research labels, not GitHub issue numbers. *Active* means an investigation record exists and its definitions and proof obligations are being worked. Detailed [investigation records](docs/investigations/README.md) are kept for investigations that have started. These are project questions; their status as unresolved problems in the wider literature has not been established.

## Investigation planning

This section lists the current document for each investigation. It does not change any status: the [register](#investigation-register) above sets status, and the [current priority](#current-priority) sets the order of work.

Only RCDS-005 has an investigation record. That record is **active** and is the authoritative account of RCDS-005's definitions, arguments, classifications and review. The other six documents are **preliminary planning** drafts: they propose terminology, scope boundaries, open choices and conditions for a later activation decision. They are not investigation records, they do not activate their investigations, their terminology includes local candidate definitions and source-dependent or deferred placeholders, not verified literature definitions or established findings. They state no investigation finding, proof obligation or literature conclusion.

| ID | Investigation | Register status | Current document | Document type |
| --- | --- | --- | --- | --- |
| RCDS-001 | Causal morphisms and recursion | Planned | [RCDS-001 preliminary definitions](docs/rcds-001-preliminary-definitions.md) | Preliminary planning |
| RCDS-002 | Self-similarity and reversible composition | Planned | [RCDS-002 preliminary definitions](docs/rcds-002-preliminary-definitions.md) | Preliminary planning |
| RCDS-003 | Endofunctor fixed points | Planned | [RCDS-003 preliminary definitions](docs/rcds-003-preliminary-definitions.md) | Preliminary planning |
| RCDS-004 | Causal orders and spacetime | Planned | [RCDS-004 preliminary definitions](docs/rcds-004-preliminary-definitions.md) | Preliminary planning |
| RCDS-005 | Ordered Hilbert-space unfolding | Active: open for independent review ([Issue #21](https://github.com/cdcavell/RCDS/issues/21)) | [RCDS-005 investigation record](docs/investigations/RCDS-005.md) | **Active authoritative investigation record** |
| RCDS-006 | Observation and horizons | Exploratory | [RCDS-006 preliminary definitions](docs/rcds-006-preliminary-definitions.md) | Preliminary planning |
| RCDS-007 | Relational time | Exploratory | [RCDS-007 preliminary definitions](docs/rcds-007-preliminary-definitions.md) | Preliminary planning |

Each planning draft contains a proposed activation checklist. Activation needs a separate maintainer decision and a separate change that creates the investigation's record; neither has happened for any of the six. RCDS-005 remains the programme gatekeeper. The conceptual unity of RCDS-001 to RCDS-007 remains a motivation, not evidence.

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
