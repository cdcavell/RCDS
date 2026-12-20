# RCDS-007: Preliminary relational-time terminology (planning only)

> **Historical preparation record.** This document began as a deferred planning draft for [issue #57](https://github.com/cdcavell/RCDS/issues/57) and later became the issue #201 source audit and decision packet. Its original Exploratory statements are retained as history. **Superseded on 2026-12-20:** the maintainer selected T2 under [issue #202](https://github.com/cdcavell/RCDS/issues/202), and the active authoritative record is now [RCDS-007.md](investigations/RCDS-007.md). This preparation record establishes no result.

## Bounded question

What definitions and non-circularity tests are required to ask whether a local temporal measure can be derived without presupposing temporal order in the structures used by the derivation?

The question does not assume that time emerges from differentiation, recursion, order or observation, that any such derivation exists, or that relational accounts of time bear on RCDS. A future investigation may find that no non-circular derivation is available, or that the question cannot be made precise; either outcome would be acceptable and would be recorded. No answer is attempted here.

## Proposed glossary and source status

The labels below describe planning status, not the claim classifications in the [research methodology](research-methodology.md#claim-classification).

- **Local candidate:** a provisional convention using familiar mathematical terminology, without a checked literature locator. It must be reconciled with any selected source before adoption.
- **Source-dependent:** a term whose operative meaning must be taken from, or explicitly compared with, checked literature with exact locators. No meaning is supplied here.
- **Deferred:** no operative definition is proposed; the term is kept only to identify a future decision or literature-search scope.

All letters below denote parts of a hypothetical structure that is not yet chosen. No RCDS carrier, relation, dynamics or physical theory is selected. Where a temporal word appears in a candidate meaning, it names what the term is kept apart from, not a property assumed of any structure.

### Change, state and relation

| Term | Status | Candidate meaning or placeholder | Dependencies / limits |
| --- | --- | --- | --- |
| Change | Local candidate | A difference between two declared elements of a set $C$ of configurations, recorded as an unordered pair $\{c,c'\}$ with $c\ne c'$, or as a declared relation on $C$. | No index, before/after relation or direction is attached. Saying that one element *becomes* another, or that a change *occurs*, adds an ordering or temporal reading that must be stated separately. |
| State | Local candidate | An element of a declared set $S$, with its mathematical type stated (for example a point of a set, a vector, a probability measure or an equivalence class). | The word does not imply an instant, a moment or a time slice. State the type before any use. |
| Configuration | Local candidate | An element of a declared set $C$ that specifies the values of named variables or the arrangement of named parts. | Whether configurations and states coincide is a choice to record. A space of configurations carries no ordering unless one is declared. |
| Relation | Local candidate | A subset of a declared product, for example $R\subseteq C\times C$, with its carrier and properties (reflexive, symmetric, transitive and so on) stated. | A relation is not an order, a transition or a dependence unless its properties and reading are stated and checked. |

### Order, succession and orientation

| Term | Status | Candidate meaning or placeholder | Dependencies / limits |
| --- | --- | --- | --- |
| Order (formal) | Local candidate | A relation on a declared carrier with stated order properties, using the vocabulary of the [RCDS-004 planning draft](rcds-004-preliminary-definitions.md#order-theoretic-vocabulary) (preorder, partial order, strict order). | A formal order has no temporal meaning by virtue of its axioms. |
| Succession | Local candidate | For a declared order, an immediate-successor relation: $y$ succeeds $x$ if $x<y$ and no $z$ satisfies $x<z<y$. | Defined only relative to a declared order; it may be empty, for example in a dense order. *Next* in this sense is not *later*. |
| Orientation | Local candidate | A declared choice between a relation and its converse, or a sign convention on a declared one-dimensional structure. | Choosing an orientation is a convention. It does not establish an arrow of time, an irreversible process or a causal direction. |
| Temporal order | Local candidate (as in RCDS-001) | The label used in the [RCDS-001 planning draft](rcds-001-preliminary-definitions.md#relations-and-orders): an ordering of declared occurrences or indices by a stated earlier/later convention. | Any structure that is given a temporal order has that order as an input. A derivation that starts from one does not derive temporal order. |

### Records, clocks and parameters

| Term | Status | Candidate meaning or placeholder | Dependencies / limits |
| --- | --- | --- | --- |
| Record | Local candidate | A pair of declared configurations, or of declared subsystem states, together with a stated correlation criterion between them. | No direction is assumed: a correlation between $a$ and $b$ does not by itself make $a$ a record *of* $b$ rather than the reverse. Reading a correlation as a record of an *earlier* state assumes a past-directed semantics, which must be stated as an input. |
| Memory | Deferred | No definition is proposed. | Kept as a label for a later choice. A memory defined as storage of past states presupposes a temporal order; any definition must say which audit item it uses. |
| Clock / local temporal measure | Deferred | No definition is proposed, operationally or mathematically. | Kept open by issue #57. A future definition must distinguish a clock procedure from the mathematical quantity it reports, state its domain and reference, and specify which properties (monotonicity, additivity, units, locality) are required. A monotone function on a declared order is not by itself a clock. Neither a measure-theoretic meaning nor a metric meaning of *measure* is assumed. |
| Parameter | Local candidate | A variable that labels the members of a declared family, for example $t$ in a family $(x_t)_{t\in T}$ indexed by a declared set $T$. | The index set $T$ may carry an order or topology; if so, that structure is an input. A parameter is not physical time unless a separate physical premise identifies it as such. |
| Ordering variable | Local candidate | A function $f:C\to Q$ into a declared partially ordered set $Q$. As a candidate convention, compare configurations by $f(c)\le_Q f(c')$. | The order on $Q$ is an input; the choice or construction of $f$ must also be accounted for. Distinct configurations with equal values are not distinguished by this comparison. Do not assume a partial or total order on $C$, injectivity, monotonicity relative to another relation, or a clock interpretation. |
| Physical time | Source-dependent | Reserved for the notion of time of a specified physical theory, with its meaning taken from that theory's checked literature. | No physical theory is selected. No parameter, ordering variable or order is identified with physical time in this draft. |

### Relational time, emergence and arrows

| Term | Status | Candidate meaning or placeholder | Dependencies / limits |
| --- | --- | --- | --- |
| Relational time | Source-dependent | Not defined. Reserved for a definition taken from a checked source, which the investigation would name. | Issue #57 requires that this term is not defined from project intuition. Different traditions may use the phrase for different claims; no common meaning is assumed. |
| Emergence | Deferred | No definition is proposed. Any use must state a **base structure**, a **target structure** and a **derivation criterion**. | A claim of emergence without all three is not a mathematical claim under this draft. The criterion must also say whether the target is recovered exactly, approximately or only in part. |
| Arrow of time | Source-dependent | Reserved for a definition taken from checked literature, with the kind of asymmetry it names stated (for example thermodynamic, causal or other). | Kept apart from orientation, from ordering and from irreversibility of a map. It is not tied to entropy unless a checked source and a specified model connect them. |
| Reversibility | Local candidate | For a declared map $g:C\to C$, the existence of an inverse $g^{-1}:C\to C$; for a declared relation, a stated symmetry condition. | Reversibility of a map is a mathematical property. It does not establish the absence of an arrow of time, and its failure does not establish one. |
| Atemporal model | Local candidate | A model in which a stated list of structures (for example an external time parameter, a temporal order or a dynamics parameterized by time) is absent from the formalism. | A modeling claim, with its precise semantics stated. It is not a claim that reality is atemporal, and it does not imply that time can be derived from the remaining structure. |

## Non-circularity audit

For every proposed route to a temporal notion, record whether the route already assumes any of the items below. The checklist follows issue #57. It is a recording tool, not a test that certifies non-circularity: a route that passes every item may still depend on a temporal assumption that the list does not name, and any such assumption is recorded when found.

| Item | Assumption | How it can enter without being named | What to record |
| --- | --- | --- | --- |
| A1 | An ordered index | Sequences, iterations, recursion depth or a natural-number index whose order is inherited from $\mathbb{N}$ or another ordered set. | The index set, its order and where the order comes from. |
| A2 | A before/after relation | Words such as *initial*, *final*, *next*, *previous*, *history* or *becomes* in a definition. | The relation, its carrier and whether it is read temporally. |
| A3 | Directed transitions | A transition relation, a map applied repeatedly, an arrow in a category or a graph with oriented edges. | The direction convention and whether it is reversible. |
| A4 | A dynamical law parameterized by time | Equations of motion, flows, semigroups or evolution operators with a real or integer parameter. | The parameter, its domain and its order or group structure. |
| A5 | Histories or trajectories | Paths, curves or sequences of states treated as one object. | The parameterization of the path and any orientation on it. |
| A6 | Records defined as being of earlier states | Memory, traces, records or evidence whose definition refers to a past. | Which direction the definition fixes and whether it is an input. |
| A7 | Causality with temporal meaning | *Cause*, *effect*, *influence* or *signal* with a reading in which causes come first. | The causal criterion and its source, separately from the formal relation (see the [RCDS-001](rcds-001-preliminary-definitions.md) and [RCDS-004](rcds-004-preliminary-definitions.md) drafts). |
| A8 | Entropy production or boundary conditions | A low-entropy initial condition, a boundary condition at one end only, or a coarse-graining that is applied in one direction. | The condition, where it is imposed and what asymmetry it introduces. |

For each item, the audit records one of: *used* (with location), *not used* (with the reason the route does not need it), or *unclear*. As issue #57 states, a route that uses an item may still be studied, but it must not be described as deriving time without assumptions. A route that merely relabels an input order, parameter or orientation as time is a re-description of that input, not a derivation of new temporal structure.

### Target-relative audit procedure

Record the chosen target before auditing a route. The presence of an audit item is a dependency to examine, not automatic evidence of circularity. An explicitly non-temporal order may be an admissible mathematical input; this does not license a temporal interpretation of its output. Conversely, omitting the word *time* does not remove temporal semantics supplied by another assumption.

For each item record the following fields (planning template only):

| Field | Required entry |
| --- | --- |
| Audit item and status | A1 to A8, or an additional assumption; used, not used or unclear. |
| Provenance and location | Exact definition, input, auxiliary construction, source locator or interpretation where it enters. |
| Role | Formal structure, temporal premise, physical premise or unresolved semantics. |
| Target dependence | Whether the target or an equivalent encoding is already supplied, merely constrained, or not established by this input; give reasons. |
| Additional choices | Any parameter, ordering, orientation, scale, reference, boundary or selection rule introduced by the proposed method. |
| Disposition | Retain as a declared assumption, reject as circular relative to the target, or leave unresolved pending evidence. |

Inspect the entire proposed route, including the semantics of its inputs, auxiliary structures and the criterion used to select the output. A route with an unresolved target-relevant dependency cannot be certified non-circular. A conditional derivation of additional structure from declared inputs is different from deriving those inputs themselves. No audit is carried out here.

## Required distinctions and prohibited inferences

Each row names a distinction from issue #57, the inference it blocks, and what a later investigation would need before relating the two sides.

| Distinction | Prohibited inference | What would be needed before any comparison |
| --- | --- | --- |
| Mathematical order / temporal order | A relation is temporal because it is an order, or because its notation reads left to right. | A stated temporal interpretation as a separate premise, audited against A1 and A2. |
| Change / time-parameterized change | A difference between configurations implies that one came after the other. | An ordering of the configurations, stated as an input or derived under an explicit criterion. |
| Sequence index / physical time | Successive indices measure physical time, or an iteration count is a duration. | A specified physical theory, a correspondence to its time and the metric or duration data it requires. |
| Reversibility / absence of an arrow of time | An invertible map shows that there is no arrow of time, or a non-invertible one shows that there is one. | A checked definition of the arrow in question and a specified model linking it to the map. |
| Local clock reading / global time | A reading defined for one subsystem or region orders all events, or extends to a global time. | A specified extension procedure and the conditions under which it holds or fails. |
| Relational description / emergent ontology | Describing change relative to a chosen variable shows that time is not fundamental, or that it emerges. | A stated base and target structure, a derivation criterion and, for an ontological claim, separate philosophical argument. |
| Philosophical motivation / testable mathematical claim | A motivating picture, including the guiding line in [RESEARCH_STATUS.md](../RESEARCH_STATUS.md), supports a mathematical or physical claim. | A precise mathematical statement with a proof or checked source, or a physical claim with a specified empirical model, as the [methodology](research-methodology.md#research-record-template) requires. |
| Restriction of an order / derivation of time | Restricting an existing causal order to a subset derives emergent time. | Excluded by the [methodology](research-methodology.md#initial-mathematical-distinctions): a restriction keeps an existing order and derives nothing temporal from it. |

## Candidate-question matrix

The questions below are candidates for a later scope decision, classified by domain. None is selected, and none is claimed to be open, settled or novel in the wider literature. Each lists the audit items that a careless formulation would most easily assume; any item can still apply.

| ID | Domain | Candidate question | Base structure | Target structure | Audit items most at risk |
| --- | --- | --- | --- | --- | --- |
| M1 | Mathematical | Given a declared set $C$ and a declared relation on it with no order properties assumed, under which stated conditions does the relation induce a partial or total order on $C$? | Set and relation | Order (formal only) | A1, A3 |
| M2 | Mathematical | Given a declared family of subsystem configurations and a correlation criterion, can one subsystem's values serve as an ordering variable for another's, and when does that variable fail to be injective or monotone? | Product of configuration sets, correlation criterion | Ordering variable | A4, A5, A6 |
| M3 | Mathematical | Given a declared invertible map or group action on $C$ with no distinguished parameter, which additional data single out a one-parameter family, if any? | Set and invertible maps | Parameterized family | A3, A4 |
| P1 | Physical | In a specified physical theory, selected from checked literature, that has no external time parameter, what operational procedure defines a local clock reading? | Specified theory | Local temporal measure | A4, A6, A7 |
| P2 | Physical | In a specified theory, which of the theory's assumptions (dynamics, boundary conditions, coarse-graining) introduce a temporal asymmetry, and which are time-symmetric? | Specified theory and model | Arrow (as defined by a checked source) | A4, A8 |
| H1 | Philosophical | What separates a claim that time is relational from a claim that time is emergent, and which of them, if either, a mathematical result could bear on? | Conceptual | Distinctions only | A2, A7 |
| H2 | Philosophical | Is a description of a model as atemporal a claim about its formalism or about what it represents, and what would support each reading? | Conceptual | Distinctions only | A1, A2 |

Answers to M1 to M3 would be mathematical statements only. Answers to P1 and P2 would need the physical evidence the [methodology](research-methodology.md#research-record-template) requires. Answers to H1 and H2 would be conceptual clarifications, not derivations.

## Minimum evidence for a derivation claim

Before any future work describes a temporal notion as derived, the record would need all of the following. Missing evidence is recorded as missing, and the claim is not made.

1. **Base structure:** the carrier sets, relations, maps and any other data, with their mathematical types. Distinguish declared inputs from auxiliary choices and state which structures are allowed to be temporal.
2. **Target structure:** which notion is claimed (formal order, ordering variable, parameter, duration or metric, orientation, arrow, or local clock reading), with its definition and source status. Specify whether the target is mathematical or physically interpreted. Recovering one of these does not recover the others.
3. **Derivation criterion:** what counts as deriving the target from the base (construction, uniqueness up to a stated equivalence, approximation within a stated tolerance), fixed before the derivation is attempted. State which extra choices are allowed and whether the claim concerns existence, uniqueness, invariance or operational recoverability; these are separate criteria. Where a target is only specified up to a transformation, state which transformations and which properties remain meaningful.
4. **Audit record:** every item A1 to A8 marked *used*, *not used* or *unclear*, with locations, roles and target dependence, and any further temporal assumption found. Separate new structure from structure already supplied by the inputs or selection rule. Record unresolved dependencies rather than declare them absent.
5. **Argument:** a proof, or a checked source with an exact locator, for each step, classified under the [claim classification](research-methodology.md#claim-classification). Computation may illustrate or refute but does not prove.
6. **Scope:** what is recovered exactly, what only approximately and what not at all, including whether the result is local or global. Identify any freedom in orientation, calibration, origin or scale rather than treating it as determined by the base. A local-to-global extension requires its own criterion and evidence.
7. **Physical evidence, if a physical claim is made:** a specified empirical model, measurable predictions and comparison with existing explanations. Mathematical consistency alone is not empirical confirmation.

## Negative-outcome criteria

Each of the following is an acceptable outcome for a future investigation and would be recorded according to its evidence and review status, not discarded.

- **N1. No non-circular route found:** within the stated search scope, no examined route satisfies the chosen derivation criterion without assuming the target or leaving a relevant dependency unresolved. Distinguish circular re-descriptions, conditional derivations, failed attempts and unresolved routes. Report the scope and stopping point; this outcome does not establish impossibility for every possible route.
- **N2. Partial recovery only:** a route recovers some target notions (for example a formal order) but not others (for example a duration or an arrow). The missing parts, assumptions and any remaining freedom in the recovered structure are recorded.
- **N3. Ill-posed question:** a candidate question cannot be stated precisely enough to admit a proof, counterexample or source check. It is recorded as such, with the reason.
- **N4. Sources unsupportive or in conflict:** the checked literature does not support a candidate definition, or different sources conflict. The conflict is recorded with locators and is not resolved by choosing the more convenient reading.
- **N5. No material connection to RCDS:** the questions can be studied but no RCDS structure bears on them. RCDS-007 is then revised, narrowed or discarded rather than connected by force.
- **N6. Inconclusive:** the available evidence does not decide the question. The stopping point and what would be needed to continue are recorded.

## Relationship to other RCDS items (provisional only)

| Item | What this draft takes from it | What is not imported |
| --- | --- | --- |
| [RCDS-005 record](investigations/RCDS-005.md) | The record is still Active, and its independent review (issue #21) remains open. Its D1 assumes the natural order of $\mathbb{N}$ on indices. The [2026-12-15 maintainer decision](investigations/RCDS-005.md#maintainer-decision-after-issue-22-2026-12-15) accepts the bounded conclusion that RCDS-005 has no material connection to RCDS-007, because nothing in D1 to D8 or P1 to P7 involves time or a temporal order and the index order is assumed, not derived. The underlying mathematics remains provisionally reviewed. | No natural-number indexing, order, unfolding or observation from RCDS-005 is treated as evidence of time. The audit items above are offered as a checklist for later candidate structures only. |
| [RCDS-001 planning draft](rcds-001-preliminary-definitions.md) | The *temporal order* label, and the separations between iteration index, arrow direction, composition and time. | No categorical notion of causality or composition is read as temporal. |
| [RCDS-004 planning draft](rcds-004-preliminary-definitions.md) | The order vocabulary, and the category errors of reading an index order as time order or causal precedence. | No order or causal-set structure is given a temporal reading. |
| [RCDS-006 planning draft](rcds-006-preliminary-definitions.md) | The separation of a mathematical observation map from a physical observer. | Observation maps and their fibers are not treated as records, clocks or temporal limits. |
| [RCDS-002](rcds-002-preliminary-definitions.md) and [RCDS-003](rcds-003-preliminary-definitions.md) planning drafts | RCDS-002's iteration depths $0,1,\dots,n$ are an example of an ordered index (audit item A1). RCDS-003 lists a categorical fixed point read as a temporal process among its prohibited equivalences. | Neither iteration depth nor any fixed-point construction is read as time. |

If RCDS-007 is explicitly activated, any proposed link from an RCDS structure to a temporal notion would be checked against the [non-circularity audit](#non-circularity-audit) and the [minimum evidence](#minimum-evidence-for-a-derivation-claim) above. If no RCDS input is suitable, RCDS-007 can still be pursued as a bounded survey of existing approaches, as its register entry proposes, or revised or discarded; no connection is forced.

## Candidate literature preparation

The [register](../RESEARCH_STATUS.md#investigation-register) names no initial source for RCDS-007; its next step is to survey existing approaches and identify a precise question without assuming time emerges. The [bibliography](../literature/bibliography.bib) contains no entry for it. No paper, author, definition or claim was checked for this draft, and no survey was performed.

Candidate search scopes, written from general background knowledge as labels for a later survey (no searches performed, no conclusions drawn, and no claim that each label names one distinct tradition):

- relational accounts of time and change in the philosophy of physics;
- the treatment of time in theories without an external time parameter, including what is called the problem of time in quantum gravity;
- approaches in which one subsystem serves as a clock for another (conditional or relational parameterization);
- proposals that derive a time flow or parameter from states, statistics or thermodynamic considerations;
- accounts of the arrow of time, including thermodynamic, cosmological and causal arrows, and what each assumes;
- formulations described as timeless or atemporal, and what their formalism omits;
- philosophy-of-time positions on the ordering and passage of time, as background for H1 and H2.

Future reading checklist, subject to separate maintainer authorization:

- For each scope actually pursued, identify primary sources and confirm their metadata before adding a bibliography entry.
- Record exact locators (section, equation, page) for every definition or claim used, and its stated status (definition, conjecture, argument or result) without upgrading it.
- For each approach, apply the [non-circularity audit](#non-circularity-audit) to its own stated assumptions, and record where the source itself discusses them.
- Record which approaches are mathematical, which physical and which philosophical, and do not carry a conclusion across domains.
- Select at most one precise question with a base structure, a target structure and a derivation or failure criterion. If none can be selected, record that limitation.

Nothing in this section claims a completed survey, a consensus, novelty, or support for RCDS or for the Eden Hypothesis.

## Unresolved choices before activation

- Is RCDS-007 still relevant given the then-current programme record, and what single bounded question would it address?
- Should the investigation be mathematical (M questions), physical (P questions) or conceptual (H questions)? Mixing domains in one question is not proposed.
- Which target notion is meant: formal order, ordering variable, parameter, duration, orientation, arrow or local clock reading?
- What base structure is admissible, and which audit items, if any, may it contain as declared inputs?
- What derivation criterion applies, and what would count as exact, approximate or partial recovery?
- Which checked source defines *relational time*, *physical time* and *arrow of time* for the selected question, if any?
- What would count as a negative, inconclusive or failed outcome, and how would it be recorded?

## Proposed activation checklist

These are conditions for a separate maintainer decision, not steps completed under issue #57.

- [ ] Any proposed use of RCDS-005 cites the exact statement and revision in [its record](investigations/RCDS-005.md) and inherits its provisional review status while issue #21 remains open.
- [ ] The maintainer explicitly authorizes RCDS-007 activation and a bounded scope; **this issue and draft do not authorize it**.
- [ ] Primary literature is selected and checked with exact locators, and the source-dependent terms above are reconciled with it.
- [ ] One precise question is chosen, with its domain, base structure, target structure and derivation or failure criterion stated.
- [ ] The [non-circularity audit](#non-circularity-audit) is applied to the chosen question and its candidate routes, with the results recorded.
- [ ] Any dependency on RCDS-005 is traced to its then-current definitions, results and review status; unsupported dependencies are removed.
- [ ] An authoritative investigation record and bounded obligations are created only through a separate authorized change, following the [research methodology](research-methodology.md#traceability-chain).

Until then, RCDS-007 remains **Exploratory**. Completion of issue #57 means the planning package is prepared, not that an investigation has begun. This document introduces no temporal measure, emergence theorem, arrow-of-time claim, equation presented as a derivation, physical model, cosmological or consciousness interpretation, code, novelty claim, proof obligation, literature conclusion, working-paper text or investigation record. It does not change any investigation's scope or status.

## Issue #201 primary-source audit and route comparison (2026-12-20)

This section records the bounded primary-source audit under [issue #201](https://github.com/cdcavell/RCDS/issues/201). It is a **preparation record**. It identifies the copies that were read, records metadata and locators, paraphrases what each source states with its own status, applies the [non-circularity audit](#non-circularity-audit) route by route with the [target-relative fields](#target-relative-audit-procedure), and lists at most three candidate targets together with an explicit no-fit option. It does not define time, select a target, create proof obligations, assign a claim class under the research methodology, activate RCDS-007 or create an investigation record. RCDS-007 remains **Exploratory**. The glossary, tables and checklists above are left as written, including the statement in *Candidate literature preparation* that no paper, author, definition or claim had been checked when they were drafted; where this section refines them, it says so. Target selection, revision, deferral or retirement belongs to [issue #202](https://github.com/cdcavell/RCDS/issues/202).

**Summary for issue #202:**

- **Bounded finding:** none of the four audited routes derives temporal order from a base that lacks it; routes 1–3 construct additional structure from inputs already containing an ordered parameter or path, while route 4 takes order as given. This is not an impossibility claim beyond the audited sources.
- **Unselected candidates:** [T1–T3](#candidate-bounded-targets-for-issue-202) respectively concern modular flow, Page–Wootters conditional expectation and a distinguished parametrization. If #202 requires an order-free derivation, the explicit no-fit option applies.
- **Locator closure is not verification closure:** no maintainer locator check remains, but the claimed Kuchař resolutions, the ephemeris-time attribution to unread Barbour (1994), Isham's intended scope, the route-3 origin/orientation inference and cited operator-algebra results remain unchecked or require human review; see [Open items](#open-items).
- **Decision boundary:** no target, claim class or proof obligation is selected here. RCDS-007 remains **Exploratory**, and selection, revision, deferral or retirement belongs to #202.

### How the sources were read, and what is unchecked

- **Copies read.** Each open copy below was downloaded from arxiv.org on 2026-12-20, its SHA-256 recorded, and its text extracted with `pdftotext`. Formulas were read in the extracted text; none of the locators below depends on a symbol that the text layer rendered ambiguously, but they have not yet been compared with page images or checked by a human. *Superseded for the relied-on locators:* the maintainer later supplied or opened checksum-identical copies and confirmed the cited pages, sections, equations and footnote on rendered pages, as recorded below. The files are not redistributed by this repository.
- **Metadata.** For every source, title, authors, journal data and correction status were checked against the [Crossref](https://api.crossref.org/) record of its DOI on 2026-12-20, and the arXiv abstract page was read for version, date and journal reference. No registered correction (Crossref `update-to` or `relation` entries) was found for any DOI in this section.
- **Not accessible.** The APS full text of Page and Wootters (1983) answered HTTP 403 to automated access; this was not worked around. The Royal Society full text of Barbour and Bertotti (1982) is on a host outside the audit environment's allow-list and was not requested. Both are recorded below with Crossref metadata only, and **nothing in this section rests on their content**. *Superseded for Page and Wootters:* the maintainer later supplied the original, which is read in *Page and Wootters (1983): original read* below. *Superseded for Barbour and Bertotti:* also supplied later; see *Barbour and Bertotti (1982): original read*.
- **Supplied leads and earlier drafts.** The leads named in issue #201 were used only as search terms. Four AI-assisted preliminary drafts posted on #201 on 2026-12-20 (their own disclosures name Microsoft 365 Copilot and Grok for the first two; the other two name no tool) were read as leads. Their claims were not adopted; every statement below was checked in the copy named, and where a draft's reading differs from the checked text this section follows the text.
- **Status of every locator below:** the relied-on locators were AI-checked in the copies identified by checksum and confirmed by the maintainer on 2026-12-20, as recorded below. Paraphrases are careful paraphrases unless a phrase is in quotation marks. Neither the AI reading nor the maintainer's locator confirmation is independent review, and confirmation of placement and transcription does not validate a cited theorem, interpretation or unread dependency.

### Source and locator table

| Route or role | Source and edition read | Metadata check | Locators used | Type and domain | Unread dependencies |
| --- | --- | --- | --- | --- | --- |
| Route 2: state-selected flow | A. Connes and C. Rovelli, *Von Neumann algebra automorphisms and time-thermodynamics relation in generally covariant quantum theories*, Classical and Quantum Gravity 11 (12), 2899–2917 (1 December 1994), DOI [10.1088/0264-9381/11/12/007](https://doi.org/10.1088/0264-9381/11/12/007). Read: [arXiv:gr-qc/9406019](https://arxiv.org/abs/gr-qc/9406019) v1 (14 June 1994), 25 pages, SHA-256 `82c43e2a66c3964cd1a1b286a9006691b6bff49651969c96ccfd5e5a1a292dd6`. | Crossref, 2026-12-20. Discrepancies kept: the arXiv title reads "general covariant", Crossref "generally covariant"; the arXiv journal reference gives pp. 2899–2918, Crossref 2899–2917. The date "November 26, 2024" printed on p. 1 of the downloaded PDF is a rebuild date, not the paper's date. Two subsections are both numbered 4.3 (pp. 19 and 21). | arXiv v1 PDF page (= printed page), section and equation. Journal pages not read. | Primary research paper; mathematics (operator algebras) with a physical postulate | Tomita–Takesaki theorem (Takesaki 1970, ref. [14]); Cocycle Radon–Nikodym theorem (Connes 1973, ref. [12]); Haag–Hugenholtz–Winnink 1967 (ref. [19]); Bisognano–Wichmann 1975–76 (ref. [21]); Rovelli 1993 (refs. [4], [11]) |
| Route 1: subsystem clock (checked modern treatment) | P. A. Höhn, A. R. H. Smith and M. P. E. Lock, *Trinity of relational quantum dynamics*, Physical Review D 104 (6), 066001 (2021), DOI [10.1103/PhysRevD.104.066001](https://doi.org/10.1103/PhysRevD.104.066001). Read: [arXiv:1912.00033](https://arxiv.org/abs/1912.00033) v3 (13 April 2021), 53 pages, SHA-256 `44d95290533f69f7fae4627c0c3a4615cae63bf65878e9ec5d6befefcb803204`. | Crossref, 2026-12-20. The arXiv v3 title has a leading "The"; the arXiv comment says v3 addresses the Unruh–Wald non-monotonicity issue and expands the comparison with resolutions of Kuchař's criticisms. Whether v3 matches the published version was not checked. | arXiv v3 PDF page (= printed page), section and equation. | Modern technical treatment and reconstruction; mathematical physics (constrained quantum theory) | Page and Wootters 1983 (ref. [44]); Wootters 1984 (ref. [45]); Kuchař 2011 reprint (ref. [10]); Unruh–Wald (ref. [77]); compact-clock follow-up "in preparation" (ref. [84]); group-averaging literature (refs. [3], [107]) |
| Route 1: original | D. N. Page and W. K. Wootters, *Evolution without evolution: Dynamics described by stationary observables*, Physical Review D 27 (12), 2885–2892 (15 June 1983), DOI [10.1103/PhysRevD.27.2885](https://doi.org/10.1103/PhysRevD.27.2885). | Crossref, 2026-12-20. | At first none (APS, HTTP 403); later read in a maintainer-supplied copy: see *Page and Wootters (1983): original read*. | Primary research paper; quantum foundations | Refs. 14, 20, 21 (clock precision and "time is defined so that motion looks simple") |
| Route 3: relational dynamics (closely related source) | J. Barbour, B. Z. Foster and N. Ó Murchadha, *Relativity without relativity*, Classical and Quantum Gravity 19 (12), 3217–3248 (2002), DOI [10.1088/0264-9381/19/12/308](https://doi.org/10.1088/0264-9381/19/12/308). Read: [arXiv:gr-qc/0012089](https://arxiv.org/abs/gr-qc/0012089) v3 (9 May 2002, "accepted for publication"), 25 pages, SHA-256 `fdf8d4fed17e7eb446dca84b70197b250f3a24cc771f10cf4eb36446ab75be09`. | Crossref, 2026-12-20 (Crossref renders the third author's name with a broken accent entity). Whether v3 matches the published version was not checked. | arXiv v3 PDF page, section and equation. Only §I and §II (pp. 1–7) and the thin-sandwich remark on p. 10 were read closely. | Primary research paper; classical mechanics and gravitation | Barbour and Bertotti 1982 and Barbour 1994 (ref. [6]), cited for the timeless motivation and for ephemeris time; Lanczos (ref. [8]) for Jacobi's principle; thin-sandwich literature (ref. [15]) |
| Route 3: original | J. B. Barbour and B. Bertotti, *Mach's principle and the structure of dynamical theories*, Proceedings of the Royal Society of London A 382 (1783), 295–306 (9 August 1982), DOI [10.1098/rspa.1982.0102](https://doi.org/10.1098/rspa.1982.0102). | Crossref, 2026-12-20. | At first none; later read in a maintainer-supplied scan: see *Barbour and Bertotti (1982): original read*. | Primary research paper; classical mechanics | Barbour (1982, Br. J. Phil. Sci., then to be published); Barbour and Bertotti (1977) |
| Route 4: order as primitive (control) | L. Bombelli, J. Lee, D. Meyer and R. D. Sorkin, *Space-time as a causal set*, Physical Review Letters 59, 521–524 (1987), bibliography key `bombelli1987causalset`. Read: the maintainer-supplied publisher PDF in the project files, SHA-256 `597e072bade99a2a88d019d275b3374fcbd95b3d16d7c5d7f9cec18c712a2614`, the same file as the [issue #182 audit](rcds-004-preliminary-definitions.md#issue-182-primary-source-audit-2026-12-19). | Checked for issue #182 (Crossref and the APS page; one comment, Moore 1988). Checksum re-verified 2026-12-20. | p. 522, left column, last paragraph (partial order, Alexandroff set, local finiteness) and right column, first sentence (causal set); placement re-found in the text layer on 2026-12-20; locators and symbol readings already confirmed by the maintainer for #182 (PR 189). | Primary physical proposal; order theory with a physical reading | Later causal-set literature (Sorkin; Rideout–Sorkin) not used |
| Route 5: problem-of-time context | C. J. Isham, *Canonical quantum gravity and the problem of time*, [arXiv:gr-qc/9210011](https://arxiv.org/abs/gr-qc/9210011) v1 (21 October 1992; report Imperial/TP/91-92/25), 125 pages, SHA-256 `2a736c76a07caa2f3808d55b62a5ee2da92662943871b93f8a425505276934f3`. | arXiv record only. A proceedings publication (Springer, Dordrecht, 1993, pp. 157–287) is given by Höhn–Smith–Lock's ref. [11]; it was not checked and its pages are not used. | Printed page of arXiv v1 (= PDF page − 1), section and equation. | Review lectures; physics and interpretation | Kuchař 1992b (cited in §6.2.3); Page and Wootters 1983 and later Page papers |

**Not used.** E. Anderson's arXiv survey (1009.2157 v3) was opened but not used, so that only one context survey is relied on. Sorkin's causal-set lecture notes (gr-qc/0309009) were opened but not needed for the control disposition, which rests on the 1987 letter. Kuchař, Unruh–Wald, Rovelli (1991, 1996, 2009), Giovannetti–Lloyd–Maccone, Rideout–Sorkin and Earman were not opened and remain **unchecked leads**. Whether the issue's "2021 Page–Wootters treatment" lead refers to Höhn–Smith–Lock (published 2021) was not established.

### What each source states, by item

Classifications follow each source's own framing (for example *hypothesis*, *postulate*, *theorem*, *we argue*). They are not research-methodology claim classes.

**Connes and Rovelli (arXiv v1).**

**Locator status:** the maintainer confirmed the cited pages, sections, equations and footnote in the rendered arXiv v1 PDF on 2026-12-20. This confirms placement and transcription, not the cited theorems or the physical interpretation, and is not independent review.

| Item | Paraphrase | Locator | As presented |
| --- | --- | --- | --- |
| Setting | A $C^\ast$-algebra $\mathcal A$ and a preferred state $\omega$; the GNS construction gives a representation, and the von Neumann algebra $\mathcal R$ is the weak closure determined by the folium of $\omega$. | §2.1, pp. 6–7, Eqs. (1)–(5) | Recalled background |
| Modular group | For a von Neumann algebra $\mathcal R$ with a cyclic and separating vector $\Psi$, the operator $S$ with $SA\Psi=A^\ast\Psi$ has a polar decomposition $S=J\Delta^{1/2}$, and $\alpha_t A=\Delta^{-it}A\Delta^{it}$ is a one-parameter group of automorphisms of $\mathcal R$ (Tomita–Takesaki). The theorem also applies to any faithful state on an abstract $C^\ast$-algebra via GNS. | §2.1, p. 7, Eqs. (6)–(8) | Cited theorem, not proved in the paper |
| Sign convention | The authors reverse the usual sign of $t$ "to make contact with standard physics usage". | Footnote 3, p. 7 | Convention |
| Outer automorphisms | Modular groups of two states are inner-equivalent (Cocycle Radon–Nikodym), so all states give the same one-parameter group in $\mathrm{Out}(\mathcal R)$. | §2.1, pp. 7–8, Eqs. (9)–(10); second §4.3, p. 21 | Cited theorem and its consequence |
| KMS link | Any faithful state is a KMS state at $\beta=1$ with respect to its own modular group; for finitely many degrees of freedom the KMS condition reduces to the Gibbs form $\omega=Ne^{-\beta H}$. | §3.1, pp. 13–14, Eqs. (20)–(24) | Cited results (refs. [14], [19]) |
| Thermal time hypothesis | "The physical time depends on the state. When the system is in a state $\omega$, the physical time is given by the modular group $\alpha_t$ of $\omega$." | §3.1, p. 14 | **Hypothesis** (also called a postulate, pp. 3–4) |
| Direction not claimed | What is ascribed to thermodynamics "is not the versus of the time flow", only which variable plays the role of time. | §3.1, p. 13 | Authors' scope statement |
| Finite Gibbs example | For $\omega=Ne^{-\beta H}$ on a finite-dimensional system, the modular group is computed explicitly in the Hilbert–Schmidt representation ($k_0=\omega^{1/2}$, $J$ and $\Delta^{1/2}$ given by Eqs. (39)–(40)) and equals $\alpha_t A=e^{i\beta tH}Ae^{-i\beta tH}$, that is $\alpha_t=\gamma_{\beta t}$. | §4.1, pp. 16–18, Eqs. (27)–(44) | Worked construction, plus an alternative argument by "uniqueness of the KMS flow of a given state" (p. 16), cited without proof |
| Scale not fixed | The thermal state determines the flow only up to the constant factor $\beta$, which depends on the unit of time. | §1, p. 3; §3.1, p. 14 | Remark |
| Classical limit | Formally, the modular flow becomes the Hamiltonian flow of $H=-\ln\rho$. | §4.2, pp. 18–19, Eqs. (45)–(50) | Formal limit ("the formal classical limit") |
| Admitted vagueness | No precise definition of physical time is given; the hypothesis is "deliberately" left vague; whether all states are on the same footing is left open. | §5, p. 23 | Authors' limitation |

**Höhn, Smith and Lock (arXiv v3).**

**Locator status:** the maintainer supplied a copy whose SHA-256 matches the audited arXiv v3 copy and confirmed the cited pages, sections and equations in the rendered PDF on 2026-12-20. This confirms copy identity, placement and transcription, not the paper's claimed resolutions of Kuchař's criticisms, and is not independent review.

| Item | Paraphrase | Locator | As presented |
| --- | --- | --- | --- |
| Scope of equivalence | The three relational dynamics are shown equivalent under conditions amounting to a "well-behaved" clock that does not couple to the evolving degrees of freedom. | §I, p. 3 | Claim of the paper |
| Clock POVM | A covariant time observable of clock $C$ is a POVM covariant under $U_C(t)=e^{-i\hat H_C t}$; clock states carry a free real function $g(\varepsilon)$; the time operator need not be self-adjoint. Covariance is said to resolve the Unruh–Wald objection. | §III.B, pp. 8–10, Eqs. (6)–(18) | Definitions and stated results |
| Compact versus noncompact clocks | A continuous-spectrum clock generates $G=\mathbb R$; a covariant POVM of the kind used cannot be built for a discrete spectrum with noncompact $G$; for a compact $G$ the spectrum must be rational. Periodic (compact) clocks are deferred to a follow-up. | §III.B, pp. 8–10; ref. [84] ("in preparation") | Stated results and deferral |
| Assumptions for Dynamics I | Kinematical Hilbert space $\mathcal H_C\otimes\mathcal H_S$; self-adjoint, non-degenerate $\hat H_C$ with continuous spectrum; a chosen system observable algebra with factor-ordering choices. | §IV.A, p. 12 | Stated assumptions |
| Constraint and physical states | $(\hat H_C\otimes I_S+I_C\otimes\hat H_S)\psi_{\rm phys}=0$, solved by group averaging; a new physical inner product; physical states called "clock-neutral" rather than "timeless". | §IV.A, p. 12, Eqs. (23)–(26) | Construction and interpretation |
| Page–Wootters conditional probability | Probability of outcome $f$ given clock reading $\tau$, Eq. (35), which the authors label a postulate pending their gauge-invariance result. | §V.A.1, p. 17, Eq. (35) | Postulate as used in the literature |
| Conditional states | $\psi_S(\tau)=(\langle\tau\vert\otimes I_S)\psi_{\rm phys}$ satisfies the Schrödinger equation in $\tau$, derived from clock covariance (Eq. (10)) and the constraint (Eq. (23)). Permissible system observables are restricted to those preserving $\mathcal H_S^{\rm phys}$. | §V.A.1, p. 17, Eqs. (36)–(39) | Derivation (attributed to refs. [44], [45]) |
| Kuchař's criticisms | Three criticisms are paraphrased (Klein–Gordon mismatch, violation of the constraints, wrong propagators); the authors claim to resolve all three. | §VIII.C, p. 33 onward | Paraphrase of an unread source, and a claim of the paper; the claimed resolution was not checked here |

**Barbour, Foster and Ó Murchadha (arXiv v3).**

**Locator status:** the maintainer supplied a copy whose SHA-256 matches the audited arXiv v3 copy and confirmed the cited pages, sections and equations on 2026-12-20. This confirms copy identity, placement and transcription, not the ephemeris-time identification attributed to unread Barbour (1994), and is not independent review.

| Item | Paraphrase | Locator | As presented |
| --- | --- | --- | --- |
| Objects | The fundamental object is a curve in configuration space, labelled by a parameter $\lambda$; time is said to emerge from geodesic-type curves. | §I, p. 2 | Programme statement |
| Motivation | Time is read from clocks that are part of the universe's dynamics; dynamics establishes correlations between displacements, not between displacements and time. | §I, p. 3 | Motivation, with ref. [6] |
| Jacobi action | For $N$ particles with masses, potential $V$ and total energy $E$, $I_G=2\int\sqrt{E-V}\sqrt{T}\,d\lambda$ with $T$ the kinetic energy written with $\lambda$; invariant under $\lambda\to f(\lambda)$. | §II, pp. 5–6, Eqs. (2.1)–(2.2) | Definition |
| Square-root identity | The canonical momenta satisfy a quadratic identity on all curves, which becomes a constraint. | §II, p. 6, Eqs. (2.3)–(2.4) | Derivation |
| Distinguished parameter | Choosing $\lambda$ so that $T=E-V$ turns the Euler–Lagrange equations into Newton's second law; the energy relation becomes the definition of "Newtonian" time, said to be the astronomers' ephemeris time. | §II, pp. 6–7, Eqs. (2.5)–(2.8) | Construction, with the ephemeris-time identification resting on ref. [6] |
| Heuristic status | The gravitational Lagrangian depends on the thin-sandwich problem, which "is burdened with difficulties"; the Lagrangian is to be seen "as heuristic rather than practical". | §IV, p. 10 | Authors' limitation (gravitational case only) |

**Isham (arXiv v1).**

**Locator status:** the maintainer supplied a copy whose SHA-256 matches the audited arXiv v1 copy and confirmed the cited printed pages, sections and equations on 2026-12-20, including the one-page PDF/printed-page offset. This confirms copy identity, placement and transcription, not the intended scope or provenance of Isham's general description or the unread sources behind the survey, and is not independent review.

| Item | Paraphrase | Locator | As presented |
| --- | --- | --- | --- |
| Classification | Approaches are grouped as *tempus ante quantum* (time identified before quantization), *tempus post quantum* (after) and *tempus nihil est* (no fundamental time); ten specific approaches are listed. | §2.3, pp. 17–18 | Survey classification |
| Conditional probability interpretation | Listed under *tempus nihil est*; one observable may be regarded as an imperfect physical clock, and evolution is equated with the dependence of conditional probabilities on its values. | §2.3, p. 18; §6.2.1, p. 92 | Survey description |
| Page–Wootters setting as reported | The total Hamiltonian in the eigenvalue equation includes the physical clock **and its interaction** with the rest of the system. | §6.2.1, p. 92, Eq. (6.2.1) | Survey description |
| Timeless rule | The conditional probability rule carries no time labels and is postulated rather than obtained by state reduction. | §6.2.3, p. 94, Eq. (6.2.9) | Survey description |
| Difficulties | (1) a criterion for when it is appropriate to condition on a variable is needed; a "bad" clock taking the same value twice makes the conditional probability ill-defined; (2) no sense of history; (3) an internal clock cannot commute with the constraint (citing Kuchař 1992b); (4) the spacetime problem. | §6.2.3, pp. 94–95, Eq. (6.2.10) | Survey criticisms |

**Bombelli, Lee, Meyer and Sorkin.** A partial order is a set with a transitive, noncircular relation, glossed as excluding closed timelike curves; a causal set is by definition a locally finite partially ordered set; the order corresponds to the macroscopic past–future relation by interpretation (abstract; p. 522). Full item table: [issue #182 audit](rcds-004-preliminary-definitions.md#what-the-letter-says-by-item).

**Source conflict recorded (N4).** In a general description of the conditional-probability approach, Isham states that the total Hamiltonian includes the physical clock and its interaction with the rest of the system (§6.2.1, p. 92); the review's cited sources include Page and Wootters (1983) and later Page papers. Höhn, Smith and Lock assume a constraint with no clock–system interaction term and state their equivalence under that condition (§I, p. 3; Eq. (23)). Three later secondary sources supplied by the maintainer describe the 1983 mechanism as non-interacting (see *Additional Page–Wootters sources* below). At the time of writing the original was not read, so this was left undecided. *Superseded:* the original was later read and decides the question for its own derivation, but does not establish whether Isham intended this sentence to describe the 1983 paper specifically or later work (see *N4 disposition* below). Höhn–Smith–Lock is therefore treated as a **reconstruction under its own hypotheses**, not as a statement of the original.

### Additional Page–Wootters sources supplied by the maintainer (2026-12-20)

After the audit above was written, the maintainer supplied six files in the project thread on 2026-12-20. Two are byte-identical copies of one article, so five sources were received. They were read in the same way as the copies above (text extraction; the Quantum Views printout has no text layer and was read on rendered page images). Status: *AI-checked; the maintainer confirmed the used pages and locators on 2026-12-20; not independently reviewed.* None of them is the Page and Wootters original, so none changed the rule at that stage that nothing rested on the original's content. *Superseded:* the original was later supplied and read, and the original-source audit below now rests on its content.

| Source and edition read | Metadata check | What it states about the original or about the clock (paraphrase) | Locator | Use here |
| --- | --- | --- | --- | --- |
| M. Woods, *The Page-Wootters mechanism 36 years on: a consistent formulation which accounts for interacting systems*, Quantum Views 3, 16 (21 July 2019), DOI [10.22331/qv-2019-07-21-16](https://doi.org/10.22331/qv-2019-07-21-16). Read: the maintainer's 3-page printout of the journal web page (created 2026-12-20, image-only), SHA-256 `cb37720ddb16dba2029ceb281ece3e19fbcf64c02e013946af50df9bf94e868c`. | Crossref, 2026-12-20 (CC BY 4.0 per the page). | A perspective, not a research paper. The original mechanism uses a Hamiltonian over clock and system "which is local, i.e. does not have any interaction terms coupling the clock to $S$"; the stationarity of the global state is a consequence of the initial clock–system correlations. Smith and Ahmadi (Quantum 3, 160 (2019)) add an interaction term, giving a time-nonlocal modification of the Schrödinger equation, and do not assume an idealized clock. | Printout pp. 1–2 (no internal page numbers) | Secondary description of the original (non-interacting); pointer to an interacting formulation |
| C. Foti, A. Coppo, G. Barni, A. Cuccoli and P. Verrucchi, *Time and classical equations of motion from quantum entanglement via the Page and Wootters mechanism with generalized coherent states*, Nature Communications 12, 1787 (2021), DOI [10.1038/s41467-021-21782-4](https://doi.org/10.1038/s41467-021-21782-4). Read: publisher PDF, 9 pages, SHA-256 `61dcb296f8c2dc00ac0f83d3f267da9117e9503d935dd79bc58e6d1d532a1e8e` (supplied twice under two file names; identical). | Crossref, 2026-12-20. | The mechanism rests on three assumptions: (i) the clock does not interact with the system, (ii) it is entangled with it, (iii) together they are in an eigenstate of the total Hamiltonian (eigenvalue set to zero). Their own setting is two non-interacting, entangled systems with a large-$N$ classical limit. | p. 2, introduction | Secondary description of the original (non-interacting) |
| L. R. S. Mendes, F. Brito and D. O. Soares-Pinto, *Non-linear equation of motion for Page-Wootters mechanism with interaction and quasi-ideal clocks*, [arXiv:2107.11452](https://arxiv.org/abs/2107.11452) v1 (23 July 2021), 10 pages, SHA-256 `553b34a8b287c94f666a54508a0702f243bf35798ef62a92a64c344029157ede`. | arXiv record only (single version, no journal reference). | "Originally" the mechanism used a stationary bipartite non-interacting global system. With an interaction term $H_I$ the conditional state obeys a time-nonlocal Schrödinger equation (citing Smith and Ahmadi). A finite-dimensional clock with evenly spaced levels (the Salecker–Wigner–Peres clock) and its quasi-ideal refinement are described as non-ideal clocks. | Abstract, p. 1; §II, p. 2, Eqs. (2)–(6); §III, p. 2, Eqs. (7)–(11) | Secondary description of the original (non-interacting); finite-dimensional clock model, not checked further |
| A. Calcinari and S. Gielen, *Relational dynamics and Page–Wootters formalism in group field theory*, [arXiv:2407.03432](https://arxiv.org/abs/2407.03432) v3 (23 January 2025), 34 pages, SHA-256 `fb8155bcf9d653c673871d6975012a21c70e3087079e791f4e47fdbc505a1ee6`; journal reference Quantum 9, 1610 (2025), DOI 10.22331/q-2025-01-27-1610 (from arXiv; not checked in Crossref). | arXiv record. | Not used. | — | Outside the bounded scope (group field theory) |
| Z. Wei, *Observers and timekeepers: from the Page-Wootters mechanism to the gravitational path integral*, [arXiv:2506.21489](https://arxiv.org/abs/2506.21489) v1 (26 June 2025), 48 pages, SHA-256 `41d79c2abe52db7c05eb7ffca4ffa8f6c698b89d2b71e2c7ef9751f081adf834`. | arXiv record only. | Not used. | — | Outside the bounded scope (gravitational path integral) |

**Effect on this audit.** (1) The interaction conflict (N4) is recorded with these three secondary descriptions of the 1983 mechanism on the non-interacting side and Isham's broader description on the other; it stays undecided until the original is read (*superseded*: the original decides its own derivation below, while Isham's intended scope remains unestablished). (2) Interacting-clock formulations exist in the literature (Smith and Ahmadi 2019, as described by Woods and by Mendes et al.; Smith and Ahmadi itself was not read), so Höhn–Smith–Lock's no-interaction hypothesis is a restriction chosen by that source, not a limit of the route. (3) A finite-dimensional clock model is described in Mendes et al. §III; whether it supports an exact finite version of candidate T2 was not checked, and it is a non-ideal clock, outside Höhn–Smith–Lock's hypotheses. (4) Route 1's A1–A8 entries, the route comparison, the bounded N1 finding and the candidates are unchanged. Calcinari–Gielen and Wei were not read beyond their first pages and a keyword search, because the stop rule does not need group field theory or the gravitational path integral to distinguish the routes.

### Page and Wootters (1983): original read (2026-12-20)

The maintainer supplied the original article in the project thread on 2026-12-20, after the subsections above were written. It is recorded here; the earlier statements that it could not be read are kept as a record of the audit's state at that time and are marked as superseded where they appear.

- **Copy read.** Publisher PDF, 8 pages (printed pp. 2885–2892), SHA-256 `320bca34918426b2d0e736baadba25e06999cf7feeb3138d5b94597b97b7df62`; embedded metadata: title as below, "Copyright (c) 1983 the American Physical Society", created 2011-04-03. Received 17 June 1982 (p. 2885). It is a scan with a machine text layer that garbles formulas: every formula used below, and the passages on p. 2886 and p. 2890, were read on page images rendered at 110 and 150 dpi; other passages were read in the text layer. Metadata agree with the Crossref record checked earlier. The PDF is not redistributed by this repository.
- **Locator scheme.** Printed page, column, section and equation number.
- **Status:** *AI-checked as described; pages and locators confirmed by the maintainer on 2026-12-20; not independently reviewed.*

| Item | Paraphrase | Locator | As presented |
| --- | --- | --- | --- |
| Motivation | Because coordinate time $t$ is unobservable, energy should obey a superselection rule, so observables commute with the Hamiltonian and are stationary; a closed system can consistently be taken to be in a stationary state. Applied to the Universe under an assumption of asymptotic flatness. | Abstract and §I, p. 2885; p. 2886, left column | Argument; "a rigorous demonstration is lacking" for the gravitational case (p. 2886, left) |
| Spin example | $n$ spin-$j$ particles at fixed positions precess about $z$ with $H=\hbar\omega J_z$, a sum with no coupling between particles (Eq. (1)); a surrounding laboratory is assumed as the reference frame and is stationary. Particle 1 serves as the clock; reading "12 o'clock" means $J_{1x}$ is found to be $j$. The clock reading does not fix $t$ precisely. | §II, p. 2886, Eqs. (1)–(6), right column | Worked example |
| Conditional probabilities | What is measurable is the value of $J_{2x}$ given a value of $J_{1x}$; the predictions use time averages of projection operators over the unobservable $t$. | pp. 2886–2888, Eqs. (8)–(17) | Worked example |
| Stationary versus nonstationary | Conditional probabilities cannot distinguish a state from its time-averaged stationary counterpart, so there is no way to tell whether the Universe is in a stationary state; a system not in an energy eigenstate may be part of a larger one that is. | p. 2888, left column; pp. 2888–2889, Eqs. (18)–(22) | Argument with example |
| General formula | For a clock-reading projector $P_\tau$, the dependence of a variable $A$ on $\tau$ is its conditional expectation, Eq. (23), with an overbar denoting averaging over the unobservable $t$. | p. 2889, right column, Eqs. (23)–(24) | Definition |
| Non-interacting clock | The closed system ($[\rho,H]=0$) consists of a clock with Hamiltonian $H_c$ and the rest with $H_r$; "We assume the clock does not interact dynamically with the rest of the system, so that $H=H_c\otimes I_r+I_c\otimes H_r$." | §III, p. 2890, left column | **Stated assumption** |
| Clock time | A chosen state $\psi_c(0)$ marks the zero of clock time, and the value $\tau$ is associated with $e^{-iH_c\tau}\psi_c(0)$; other clock states have no definite $\tau$. The choice of zero state is said to be inessential. | §III, p. 2890, left column | Definition |
| Heisenberg evolution in clock time | With $P_\tau=\vert\psi_c(\tau)\rangle\langle\psi_c(\tau)\vert\otimes I_r$, Eq. (25), stationarity and the non-interaction assumption give $E(A\vert\tau)=\mathrm{tr}_r[A_r(\tau)\rho_r]$ with $A_r(\tau)=e^{iH_r\tau}A_re^{-iH_r\tau}$ and $\rho_r=\mathrm{tr}_c(P_0\rho)/\mathrm{tr}(P_0\rho)$. | §III, p. 2890, left column, Eqs. (25)–(29) | **Derivation** |
| Realistic clocks | Realistic clocks "do interact with the rest of the Universe", so the clock-time dependence "will not be so simple as in the noninteracting case analyzed above"; "such an interaction is necessary if the clock is to be read". Precise time resolution needs large energy exchange, so finite energy limits clock precision. | §III, p. 2890, right column (refs. 20, 21) | Remark; the interacting case is **not analysed** |
| Arrow of time | The second law must be formulated as the dependence of an observable entropy on clock times; whether entropy increases with coordinate time is unobservable; an observable entropy would need coarse-graining. | §IV, p. 2890, right column, to p. 2891, left column | Discussion; nothing is derived |

**N4 disposition.** For its derivation, the checked 1983 text decides: Page and Wootters **assume a non-interacting clock** (p. 2890, left column), as Höhn–Smith–Lock (Eq. (23)), Woods, Foti et al. and Mendes et al. describe. Isham's general description states that the total Hamiltonian includes the physical clock and its interaction with the rest of the system (§6.2.1, p. 92), which does not match the 1983 derivation's stated assumption. The 1983 paper notes that realistic clocks interact (p. 2890, right column) but does not analyse that case. Whether Isham intended the sentence to describe the 1983 paper specifically or later work is not established from the checked review and its unread dependencies. The difference is therefore recorded without treating the 1983 text as deciding Isham's intended scope.

#### Route 1, original: Page and Wootters (1983)

**Target:** the conditional expectation $E(A\vert\tau)$ as a function of the clock value $\tau$, shown to follow Heisenberg evolution under $H_r$ (Eqs. (25)–(29)).

| Item | Status, provenance and location | Role | Target dependence | Additional choices | Disposition |
| --- | --- | --- | --- | --- | --- |
| A1 | **Used.** $\tau$ is the real parameter of $e^{-iH_c\tau}$ (p. 2890). Coordinate time $t$ also stays in the formalism: stationarity is defined with respect to it and Eq. (23) averages over it (pp. 2886, 2889). | Formal structure | The clock-time parameter is the parameter of the clock's own Hamiltonian flow; the paper argues that $t$ is unobservable, not that it is absent. | Zero state $\psi_c(0)$ | Retain as declared assumption |
| A2 | **Unclear.** "Zero of clock time" and "12 o'clock" are labels; no before/after relation is derived. | Unresolved semantics | Not established | — | Leave unresolved |
| A3 | **Used.** Sign convention of $e^{-iH_c\tau}$. | Formal structure | Orientation is a convention | Sign | Retain |
| A4 | **Used.** $H=H_c\otimes I_r+I_c\otimes H_r$ and $[\rho,H]=0$; Eq. (26) moves the clock translation onto $H_r$. | Formal structure | The Heisenberg evolution in $\tau$ re-expresses $H_r$; it is not new dynamics. | Non-interaction | Retain |
| A5 | **Not used** as input; a sequence of clock readings with the corresponding states "forms an evolution" (p. 2888, left column) as an output. | — | — | — | — |
| A6 | **Not used** in the derivation. Repeated readings of one clock disturb it (p. 2888, left column). Isham's "no sense of history" criticism (§6.2.3, p. 94) is recorded separately. | — | — | — | — |
| A7 | **Not used.** | — | — | — | — |
| A8 | **Not used** in the derivation; the arrow is discussed in §IV as something still to be formulated. | — | — | — | — |
| Other | **Used.** Clock/rest split; choice of clock (several examples, p. 2890, right column); stationary reference laboratory (§II); asymptotic flatness (§I). | Formal and physical premises | — | As listed | Retain |

**Route disposition:** conditional construction relative to a chosen, non-interacting clock, as in the reconstruction above. The original adds two points: the clock value is the parameter of the clock Hamiltonian's flow, and coordinate time remains in the formalism as the variable with respect to which states are stationary and over which operators are averaged. The original places no spectral restriction on the clock in §III, and its worked example (§II) is finite-dimensional.

### Barbour and Bertotti (1982): original read (2026-12-20)

The maintainer supplied the original article in the project thread on 2026-12-20. As for Page and Wootters, earlier statements that it was unread are kept and marked as superseded.

- **Copy read.** The maintainer's print-to-PDF of a scan, 6 sheets each holding two printed pages, so printed pp. 295–306 are all present; image-only (no text layer); SHA-256 `0ff8dfc4ec5a9624098cd2b7061126ab4333a64a583527a2994055a409e1c024`; created 2026-12-20. Every page was read on images rendered at 170 dpi and split into single pages. Communicated by R. Penrose; received 6 March 1981, revised 18 February 1982 (p. 295). Metadata agree with the Crossref record checked earlier. The PDF is not redistributed by this repository.
- **Locator scheme.** Printed page, section and equation number.
- **Status:** *AI-checked on page images; pages and locators confirmed by the maintainer on 2026-12-20; not independently reviewed.*

| Item | Paraphrase | Locator | As presented |
| --- | --- | --- | --- |
| Standard setting | In the usual framework a history is a curve in the space $QT$ (configuration space with time adjoined), its points labelled by an arbitrary, monotonic parameter $\lambda$; a Lagrangian homogeneous of degree one in $dq/d\lambda$ makes the action invariant under arbitrary changes of $\lambda$. | §1, p. 295 | Background |
| Relative configuration space | Configurations related by the Euclidean group $E_0$ (Eq. (1.1)) form orbits; the set of orbits is the intrinsic configuration space $Q_0$. A theory formulated in $Q_0$ implements the "first Mach principle". | §1, p. 296 | Definition |
| Time as succession | The Universe is taken to evolve in $Q_0$ alone, with no independent time; following Leibniz, "instants are defined by the successive relative configurations of the Universe". These define a curve in $Q_0$ whose points "can be labelled by a monotonic and continuous parameter $\lambda$, a purely topological label with no metrical properties". A theory without independent time implements the "second Mach principle". | §1, pp. 296–297 | Programme statement |
| Leibniz group | Invariance under $\lambda$-dependent rotations and translations (Eq. (1.2a)) and $\lambda\to f(\lambda)$ with $df/d\lambda\ne 0$ (Eq. (1.2b)). | §1, p. 297 | Definition |
| Intrinsic differential and best matching | The part of $dq$ orthogonal to the group orbit (Eqs. (2.2)–(2.4)); the action (2.7) built from it; the physically distinct solutions are the geodesics of (2.5) that cut the orbits orthogonally, with vanishing total momentum and angular momentum. | §2, pp. 297–300, Eqs. (2.1)–(2.8) | Construction and theorem with proof |
| Newtonian recovery | For $N$ gravitating masses with flat metric (Eq. (3.1)) and conformal factor $V=\sum_{i<j}m_im_j/r_{ij}$, the action (3.2) gives Euler–Lagrange equations (3.3). There is "a unique choice of the arbitrary label $\lambda$" that simplifies them, namely $T^{1/2}=V^{1/2}$ (Eq. (3.4)); with respect to this "distinguished time label" Newton's second law holds (gravitational constant $\tfrac12$). Eq. (3.4) means the total energy is exactly zero. The source's uniqueness language concerns the rate fixed by Eq. (3.4); freedom of origin and orientation is the mathematical inference recorded below. | §3, pp. 300–301, Eqs. (3.1)–(3.4) | Derivation; residual-freedom statement is a local inference |
| Status of absolute time | "Absolute time does not exist in the scheme but rather is constructed from the Machian dynamics and the arbitrary Leibnizian time label $\lambda$" by choosing $\lambda$ to enforce a simplicity requirement. | §3, p. 301 | Authors' interpretation of the derivation |
| Jacobi form with energy constant | With an additive Lagrangian and conserved energy $W$, Jacobi's principle (Eq. (3.6)) gives a time-free formulation; $W$ is a fixed constant, and its possible appearance "is a weakness of the theory". | §3, p. 301 | Remark (credited to Kuchař) |
| Field theory and gravitation | Scalar field, electromagnetism (Eqs. (4.1)–(4.4)) and the Baierlein–Sharp–Wheeler form of geometrodynamics (Eqs. (4.5)–(4.8)) fit the scheme. | pp. 302–305 | Constructions |
| Reservations | $Q_0$ is not meaningful unless the Universe is finite, preferably closed; for geometrodynamics, unique solvability of the Cauchy problem is the unsolved thin-sandwich problem. | §4, p. 305 | Authors' limitations |

**Checked against the 2002 paper.** The 1982 paper's distinguished label and Barbour–Foster–Ó Murchadha's Eq. (2.7) are the same construction in two forms: 1982 uses the zero-energy gravitational case (Eq. (3.4)), and the 2002 paper uses a general energy constant $E$, which the 1982 paper calls a weakness (p. 301). The 1982 paper does not use the phrase "ephemeris time" anywhere in pp. 295–306; that identification in the 2002 paper rests on Barbour (1994), which remains unread.

#### Route 3, original: Barbour and Bertotti (1982)

**Target:** the distinguished parametrization rate fixed by Eq. (3.4), with respect to which the equations of motion take Newton's form. Neither origin nor orientation is recovered: the source does not discuss the origin, and orientation remains an additional choice because Eq. (1.2b) admits orientation-reversing relabellings (inference requiring the human check in [open item 5](#open-items)).

| Item | Status, provenance and location | Role | Target dependence | Additional choices | Disposition |
| --- | --- | --- | --- | --- | --- |
| A1 | **Used.** $\lambda$ is real, monotonic and continuous (pp. 295–296). | Formal structure | — | — | Retain |
| A2 | **Used.** Instants are "the successive relative configurations"; the curve in $Q_0$ carries their succession, and $\lambda$ labels it monotonically (pp. 296–297). Eq. (1.2b) requires only $df/d\lambda\ne0$, which admits orientation-reversing relabellings (mathematical inference from the stated condition; the paper does not discuss orientation). | Temporal premise | The order of instants is supplied by the curve, up to reversal; it is not derived. | Orientation | Retain as declared input; record that orientation is left free |
| A3 | **Not used** separately. | — | — | — | — |
| A4 | **Used.** The Euler–Lagrange equations (3.3) in the arbitrary label. | Formal structure | The target selects a parameter within this family. | — | Retain |
| A5 | **Used.** Histories are curves in $Q_0$ (p. 296). | Formal structure | Supplied | — | Retain |
| A6 | **Not used.** | — | — | — | — |
| A7 | **Not used.** | — | — | — | — |
| A8 | **Not used.** The finiteness/closedness reservation and possible boundary conditions at spatial infinity on p. 305 are spatial scope premises, not the one-sided temporal boundary condition or entropy asymmetry described by A8. | — | — | — | — |
| Other | **Used.** Masses, the gravitational potential, the zero-energy condition implied by Eq. (3.4), vanishing total momentum and angular momentum, and, for the intended physical scheme, a finite and preferably closed Universe (p. 305). | Formal structure and physical scope premise | Scale is fixed by Eq. (3.4) | Origin (not discussed); orientation (additional choice, by inference from Eq. (1.2b)) | Retain; "unique" in the source concerns the rate that simplifies Eq. (3.3). Neither origin nor orientation is recovered; see open item 5. |

**Route disposition:** unchanged and sharpened. The original states the base explicitly: succession of configurations along a curve is given, and only a metrical label is constructed. Route 3 therefore constructs a rate (a distinguished parametrization) from an ordered input and does not derive order.

### Route audit (A1–A8, target-relative)

Each route's target is recorded first, as the [procedure](#target-relative-audit-procedure) requires. "Used" means the checked source supplies the item as an input; locations refer to the tables above. The original route-audit pass omitted unread originals. *Superseded:* both originals were later supplied and are audited in their own subsections above; the combined comparison below uses those audits.

#### Route 1: subsystem clock (Höhn–Smith–Lock reconstruction)

**Target:** conditional system states $\psi_S(\tau)$ indexed by a clock reading $\tau$, and the conditional probabilities of Eq. (35), satisfying a Schrödinger equation in $\tau$ (Eq. (37)).

| Item | Status, provenance and location | Role | Target dependence | Additional choices | Disposition |
| --- | --- | --- | --- | --- | --- |
| A1 | **Used.** $\tau\in G=\mathbb R$, the parameter of the group generated by $\hat H_C$ (§III.B, pp. 9–10). | Formal structure | The index set of the target, with its order and group structure, is supplied by the clock's spectrum and covariance. | Choice of clock; continuous spectrum | Retain as declared assumption |
| A2 | **Unclear.** No before/after reading is attached to $\tau$ in the checked passages; the reading of $\tau$ as "time" is the authors' interpretation. | Unresolved semantics | Not established by the source | — | Leave unresolved |
| A3 | **Used.** Clock states transform by $U_C(t'-t)$ (Eq. (10)); the derivation of Eq. (37) depends on it. | Formal structure | Direction convention of $U_C$ is an input. | Sign convention | Retain |
| A4 | **Used.** $\hat H_S$ and the constraint Eq. (23) encode the dynamics that Eq. (37) displays. | Formal structure | The Schrödinger evolution is a re-expression of the constraint relative to the clock, not new dynamics. | Factor ordering; observable algebra; no interaction term | Retain |
| A5 | **Not used** as input; the family $\tau\mapsto\psi_S(\tau)$ is an output. | — | — | — | — |
| A6 | **Not used.** | — | — | — | — |
| A7 | **Not used.** | — | — | — | — |
| A8 | **Not used.** | — | — | — | — |
| Other | **Used.** Clock/system split, clock choice among many, free function $g(\varepsilon)$, restriction to $\mathcal H_S^{\rm phys}$ (pp. 9, 12–13, 17). | Formal structure | Non-uniqueness is acknowledged by the source (clock-dependent reductions, §VIII.B). | As listed | Retain; record non-uniqueness |

**Route disposition:** conditional construction relative to a chosen clock; the ordering variable is supplied by the clock, not derived. HSL's hypotheses (continuous, non-degenerate clock spectrum; no interaction) exclude finite-dimensional exact models, and the compact-clock case is deferred to an unread follow-up.

#### Route 2: state-selected flow (Connes–Rovelli)

**Target:** the modular automorphism group $\alpha_t$ of a specified faithful state on a specified von Neumann algebra (formal structure only). The thermal time hypothesis is a separate physical premise, not part of the target.

| Item | Status, provenance and location | Role | Target dependence | Additional choices | Disposition |
| --- | --- | --- | --- | --- | --- |
| A1 | **Used.** The output is indexed by $t\in\mathbb R$ by the form of the Tomita–Takesaki theorem (Eq. (8)). | Formal structure | The index set and its group structure are supplied by the theorem's form; the state selects which one-parameter group. | — | Retain |
| A2 | **Not used** by the mathematics; the authors explicitly do not ascribe the direction of time to thermodynamics (p. 13). | — | — | — | — |
| A3 | **Used.** Sign convention reversed from the usual one (footnote 3, p. 7). | Formal structure | Orientation of the flow is a convention. | Sign | Retain as convention |
| A4 | **Unclear, target-relative.** If the base is a Gibbs state $Ne^{-\beta H}$ with $H$ given (§4.1), the flow is already encoded by $H$ and is recovered up to the rescaling $\beta$ (Eq. (44)): a re-description. If the base is only a faithful state, $\alpha_t$ is constructed from it (Eqs. (6)–(8)). | Formal structure | Supplied (Gibbs input) or constructed (state input) | $\beta$ (scale, pp. 3, 14) | Record which base is declared; leave unresolved until then |
| A5 | **Not used.** | — | — | — | — |
| A6 | **Not used.** | — | — | — | — |
| A7 | **Not used** by the mathematics. | — | — | — | — |
| A8 | **Not used.** A thermal state and a coarse-grained Gibbs description do not by themselves introduce the one-sided temporal boundary condition, directional coarse-graining or entropy-production asymmetry described by A8. The authors explicitly say thermodynamics is not being used to determine the *versus* of the flow (§3.1, p. 13). | — | — | — | — |
| Other | **Used.** Choice of algebra, representation and folium (pp. 6–7); state selection; inner equivalence of different states' flows (Eq. (10), p. 21). The thermal state and coarse-grained Gibbs description are physical premises for the thermal-time interpretation, not A8 inputs. | Formal structure and physical premise | Only the class in $\mathrm{Out}(\mathcal R)$ is state-independent; the physical reading does not affect the formal target. | Choice of state (left open, p. 23) and coarse-graining for the physical reading | Retain the formal inputs; exclude the physical premise from the formal target |

**Route disposition:** conditional construction of a one-parameter automorphism group from a state; identifying it with physical time is a hypothesis. The source supplies an explicit finite-dimensional construction (§4.1).

#### Route 3: relational dynamics (Barbour–Foster–Ó Murchadha, Jacobi part)

**Target:** the distinguished parameter along a solution curve of Jacobi's principle fixed by $T=E-V$ (Eq. (2.7)), with respect to which Newton's second law holds (Eq. (2.8)). The ephemeris-time identification is attributed to an unread source.

| Item | Status, provenance and location | Role | Target dependence | Additional choices | Disposition |
| --- | --- | --- | --- | --- | --- |
| A1 | **Used.** $\lambda$ is real and labels points on curves (pp. 2, 6). | Formal structure | — | — | Retain |
| A2 | **Unclear.** Whether the reparametrisations $\lambda\to f(\lambda)$ in Eq. (2.2) must preserve orientation is not stated in the checked text. | Unresolved semantics | Whether an order along the curve is supplied depends on this | — | Leave unresolved |
| A3 | **Not used** as a separate input. | — | — | — | — |
| A4 | **Used.** The Euler–Lagrange equations (2.5) are written in the arbitrary parameter $\lambda$. | Formal structure | The target is a choice of parameter within this family, not a new dynamics. | — | Retain |
| A5 | **Used.** Curves in configuration space are the basic objects (p. 2). | Formal structure | The succession of configurations along a curve is supplied; what is constructed is a rate (a preferred parametrization). | — | Retain |
| A6 | **Not used.** | — | — | — | — |
| A7 | **Not used.** | — | — | — | — |
| A8 | **Not used.** | — | — | — | — |
| Other | **Used.** The constant $E$; masses; potential $V$; origin of the distinguished parameter (mathematical inference: Eq. (2.7) fixes $d\lambda$ only up to sign and the origin is free). | Formal structure | Scale is fixed by $E$, not by the curve alone | Origin, sign | Retain; the inference needs human check (see [open item 5](#open-items)) |

**Route disposition for this reconstruction:** conditional construction of a preferred parametrization (a duration-like rate) along a supplied path; it does not construct order. This subsection records the closely related 2002 source. The original-source audit above supersedes its unresolved A2 entry for the combined route comparison below.

#### Route 4: causal sets (negative control)

**Target (control):** temporal or causal order on the carrier.

| Item | Status, provenance and location | Role | Target dependence | Additional choices | Disposition |
| --- | --- | --- | --- | --- | --- |
| A1 | **Not used** (no index set). | — | — | — | — |
| A2 | **Used.** The partial order is part of the definition, with a past–future interpretation (p. 522; abstract). | Formal structure and temporal premise | The target is supplied as the defining relation. | Reflexive convention (per #182) | Reject as derivation relative to this target; retain as control |
| A3 | **Not used** separately. | — | — | — | — |
| A4–A6, A8 | **Not used** in the definition; dynamics is speculation in the letter (#182 audit). | — | — | — | — |
| A7 | **Used** in the interpretation only: the order "corresponds to" the macroscopic past–future relation. | Temporal premise | Supplied | — | Reject as derivation; retain as control |

**Route disposition:** control. The order is an input; any temporal reading of it is an interpretation. A target of recovering geometry from order and number would be a different, renamed target.

#### Route 5: problem-of-time context (Isham)

Not audited as a route. Used only to state the setting (classification, §2.3) and to record a checked critical treatment of the conditional-probability interpretation (§6.2.3).

### Route comparison

| Route | Checked source | What is supplied | What is constructed | Main extra choices | Fit to "derive without presupposing temporal order" |
| --- | --- | --- | --- | --- | --- |
| 1 Subsystem clock | Page–Wootters 1983 (original) and Höhn–Smith–Lock v3 | Clock parameter $\tau\in\mathbb R$ from the clock's Hamiltonian flow, non-interacting dynamics, clock split; in the original, coordinate time as the stationarity variable | Conditional states and probabilities as functions of $\tau$ | Clock, split, $g(\varepsilon)$, no interaction | No: conditional construction (N2 at most) |
| 2 State-selected flow | Connes–Rovelli v1 | Algebra, faithful state, real one-parameter form, sign convention | One-parameter automorphism group from the state | State, algebra, $\beta$ (if Gibbs) | No: conditional construction of a flow; physical time is a hypothesis |
| 3 Relational dynamics | Barbour–Bertotti 1982 (original) and Barbour–Foster–Ó Murchadha v3 | Curves in relative configuration space with their succession (stated in the original), energy constant or zero energy, potential | Preferred parametrization (rate) | $E$, origin, sign | No: constructs a rate, not an order |
| 4 Causal sets | BLMS 1987 (checked for #182) | The order itself | Nothing temporal | — | No: control |

**Finding within the stated scope (N1, bounded):** none of the four audited routes derives a temporal order from a base that lacks one. Each is either a conditional construction of additional structure from declared inputs that already contain an ordered parameter or path (routes 1–3) or takes the order as given (route 4). This does not establish impossibility beyond these sources.

### Candidate bounded targets for issue #202

No candidate is selected. Each is a conditional construction; none would count as an order-free derivation of time.

#### T1. Modular flow of a faithful state on a finite matrix algebra

- *Domain:* mathematical (operator algebras).
- *Checked source:* Connes–Rovelli arXiv v1, §2.1, Eqs. (6)–(8), and §4.1, Eqs. (27)–(44). All locators are arXiv v1 pages; the journal version was not read.
- *Base:* one declared algebra of $n\times n$ complex matrices and one declared faithful density matrix $\rho$. No Hamiltonian, thermal-time interpretation or independently supplied dynamics belongs to this candidate's base; the Gibbs-input branch discussed under A4 is excluded.
- *Target:* the modular automorphism group $\alpha_t$ of $\rho$, constructed through the Hilbert–Schmidt representation, $S$, $J$ and $\Delta$.
- *Derivation or failure criterion (fixed in advance):* for the declared $\rho$, reproduce the finite Hilbert–Schmidt construction of $S$, $J$, $\Delta$ and $\alpha_t$ in Eqs. (36)–(43), including the group law and the source's sign convention; failure if any step needs an undeclared Hamiltonian or other dynamics, if the construction is undefined for faithful $\rho$, or if the claimed group law fails.
- *Likely dependencies:* A1 (real parameter) and A3 (sign). Under this state-only base, A4 is not supplied as an independent input. The thermal state and any coarse-grained Gibbs description belong under *Other* for a physical reading, not A8.
- *Exclusions:* an independently supplied Gibbs Hamiltonian; the thermal time hypothesis; any arrow of time; Type III or infinite-dimensional algebras; the Rindler and Unruh examples; the $\mathrm{Out}(\mathcal R)$ statement.
- *Notes:* the only candidate whose source gives an explicit finite construction. Exact rational computation is not generally available because the spectral powers $\rho^{it}$ need not have rational entries; a reproduction would need a declared exact representation (for example diagonal $\rho$, where the result is close to immediate).
- *Target type:* **oriented parameter/flow** — specifically a formal one-parameter automorphism flow. It is not physical time, duration, temporal order or an arrow.
- *Candidate-specific A1–A8 mapping:* [route 2](#route-2-state-selected-flow-connesrovelli) supplies the full audit. For this state-only candidate: A1 **used**; A2 **not used**; A3 **used**; A4 **not used as an input** (the flow is the target constructed from $\rho$); A5, A6, A7 and A8 **not used**. *Other* remains **used** for the declared algebra, representation and faithful state. This specialization resolves route 2's A4 fork by excluding the Gibbs-input branch rather than hiding it.
- *Expected outcomes:* **positive** — the declared finite construction is defined and yields the stated one-parameter group with the checked sign; **negative** — it needs an undeclared dynamical input, is undefined despite faithful $\rho$, or fails the group law; **inconclusive** — the exact representation is insufficient to decide the equalities or the calculation reaches a cited theorem that has not been independently checked. An inconclusive outcome does not license a numerical approximation or a physical-time interpretation.
- *Stop rule:* stop after one declared finite matrix algebra and faithful state have been checked against the construction and group law. Do not move to another algebra class, a Gibbs/Hamiltonian base, a theorem survey or the thermal-time interpretation to rescue an outcome.
- *Why one bounded target:* one checked source, one finite algebra/state pair and one formal automorphism-group construction are tested; no general operator-algebra theorem or physical interpretation is the target.

#### T2. Page–Wootters conditional expectation in clock time (non-interacting clock)

- *Domain:* quantum mechanics; finite-dimensional models are within the original's general derivation.
- *Checked source:* Page and Wootters (1983), §III, p. 2890, Eqs. (25)–(29), with the §II spin example (pp. 2886–2888) as a finite model; Höhn–Smith–Lock, §IV.A and §V.A.1, Eqs. (23)–(26) and (35)–(39), as a checked cross-check for continuous-spectrum clocks; Isham §6.2.3 for the recorded criticisms.
- *Base:* a clock and a rest system with Hamiltonians $H_c$ and $H_r$, the non-interacting total $H=H_c\otimes I_r+I_c\otimes H_r$, a stationary density operator ($[\rho,H]=0$) and a chosen zero clock state.
- *Target:* $E(A\vert\tau)=\mathrm{tr}_r[A_r(\tau)\rho_r]$ with Heisenberg-evolved $A_r(\tau)$ and relative density matrix $\rho_r$ (Eqs. (27)–(29)).
- *Derivation or failure criterion:* reproduce Eqs. (25)–(29) for the original's declared finite §II spin model and record the dependence on the choice of clock and zero state, the finite set of available clock readings and the source's warning that a reading does not determine coordinate time precisely; failure if an undeclared input (an interaction, an external parameter or an approximation) is needed, if the identity fails in the declared model or if the finite clock is treated as ideal or continuous without a separate argument.
- *Likely dependencies:* A1 (clock flow parameter, and coordinate time in the stationarity condition), A3, A4.
- *Exclusions:* interacting clocks (not analysed in the original); the Mendes et al. §III non-ideal clock; any ideal-clock, continuous-reading or perfect-precision conclusion from the original's finite spin example; the conditional-probability rule as a fundamental postulate; Kuchař's criticisms and their claimed resolution; quantum-gravity applications; the arrow of time; global time.
- *Notes:* the finite model named for T2 is the original's §II spin example, not the Mendes et al. non-ideal clock. The earlier version of this candidate rested on Höhn–Smith–Lock alone, whose hypotheses exclude finite-dimensional models; the original removes that limit. Exact arithmetic depends on the declared model and the clock values chosen (phases $e^{-i\varepsilon\tau}$); this is not decided here.
- *Target type:* **local clock reading used as an ordering variable for conditional dynamics**. The target is the conditional expectation indexed by that reading, not duration, temporal order, global time or an arrow.
- *Candidate-specific A1–A8 mapping:* [the original route-1 audit](#route-1-original-page-and-wootters-1983) supplies the full mapping: A1 **used** (clock-flow parameter $\tau$ and coordinate-time averaging); A2 **unclear**; A3 **used**; A4 **used**; A5 **not used as an input**; A6, A7 and A8 **not used**. *Other* is **used** for the clock/rest split, clock and zero-state choices, stationary reference laboratory and asymptotic-flatness premise. The Höhn–Smith–Lock [route-1 reconstruction](#route-1-subsystem-clock-hohnsmithlock-reconstruction) is a cross-check under different spectral hypotheses, not this candidate's audit.
- *Expected outcomes:* **positive** — for one declared finite spin instance and a clock reading of nonzero probability, Eqs. (25)–(29) are well defined and give the stated conditional Heisenberg evolution while the reading and precision limits remain explicit; **negative** — the conditional expression is undefined, the identity fails, or an interaction, ideal-clock limit or other undeclared input is required; **inconclusive** — the selected reading has zero probability, or the declared finite instance does not distinguish the claimed identity without an additional convention or approximation. Finite-reading or precision limitations are results to record, not reasons to change clocks.
- *Stop rule:* test only the 1983 §III identity in one declared instance of the §II finite spin model. Stop after the conditional expression and its dependence on the clock/rest split, clock, zero state and available readings are recorded. Do not switch to an ideal, continuous-spectrum or interacting clock, the Höhn–Smith–Lock reconstruction, or another source to rescue the result.
- *Why one bounded target:* one checked original, one finite spin instance and one conditional-expectation identity are tested; criticisms, interpretations and alternative clock formalisms are exclusions rather than a survey programme.

#### T3. Distinguished time label from a reparametrization-invariant action

- *Domain:* classical mechanics.
- *Checked source:* Barbour and Bertotti (1982), §3, pp. 300–301, Eqs. (3.1)–(3.4) (zero-energy gravitational case). Barbour–Foster–Ó Murchadha, §II, Eqs. (2.1)–(2.8), remains a checked comparison for the general-energy form, not an alternative target.
- *Base:* $N$ point masses, the gravitational potential and the 1982 reparametrization-invariant action on curves in relative configuration space, with the succession of configurations supplied and total energy fixed to zero.
- *Target:* the duration-like parametrization rate fixed by $T^{1/2}=V^{1/2}$ in Eq. (3.4), and the statement that Eqs. (3.3) take Newton's form in that parametrization. Origin and orientation are not part of the recovered target.
- *Derivation or failure criterion:* reproduce Eqs. (3.3)–(3.4) for the 1982 zero-total-energy case, record succession along the curve as a supplied input rather than an output, and determine the remaining choices of origin and orientation; failure if the rate is not determined under the declared restriction, if succession is silently treated as derived, or if origin or orientation is claimed as recovered. The origin/orientation inference requires the human check recorded in [open item 5](#open-items).
- *Likely dependencies:* A1, A2 (succession supplied by the curve, stated in the 1982 original), A4, A5.
- *Exclusions:* derivation of succession or order; a nonzero-energy generalization attributed to the 1982 source; best matching, field theory and geometrodynamics (thin-sandwich problem unsolved, p. 305 of the 1982 paper; heuristic, p. 10 of the 2002 paper); the ephemeris-time identification (Barbour 1994, unread); any claim about emergent spacetime.
- *Target type:* **duration-like parametrization rate on a supplied ordered curve**. It is not a construction of succession, orientation, temporal order or an arrow.
- *Candidate-specific A1–A8 mapping:* [the original route-3 audit](#route-3-original-barbour-and-bertotti-1982) supplies the full mapping: A1 **used**; A2 **used**; A3 **not used separately**; A4 and A5 **used**; A6, A7 and A8 **not used**. *Other* is **used** for masses, potential, zero total energy, vanishing total momentum and angular momentum, and the stated physical-scope premises. Origin is unaddressed and orientation is an additional choice by the inference retained in open item 5.
- *Expected outcomes:* **positive** — Eqs. (3.3)–(3.4) reproduce Newton's form and fix the rate under the declared zero-energy assumptions while succession, origin and orientation remain visibly supplied or free; **negative** — the rate is not fixed, an undeclared input is required, or the construction is claimed to recover succession, origin or orientation; **inconclusive** — the checked equations reproduce the rate but the residual-origin or orientation inference cannot be settled from the checked source. That uncertainty remains an open item rather than being resolved by convention.
- *Stop rule:* stop after the 1982 §3 zero-energy equations and residual choices have been recorded. Do not switch to the 2002 general-energy form, best matching, field theory, geometrodynamics, ephemeris time or another Machian source to rescue an outcome.
- *Why one bounded target:* one checked original, one zero-energy point-particle construction and one rate-recovery statement are tested; the broader Machian programme and the checked 2002 comparison are outside the target.

**No suitable target.** If the maintainer requires a derivation of temporal order from an order-free base, no candidate qualifies (see the bounded N1 finding), and RCDS-007 can stay Exploratory, be revised (for example towards a conditional-construction question such as M3 in the [candidate-question matrix](#candidate-question-matrix)), or be retired. Causal sets remain available only as a control.

### Open items

1. The maintainer confirmed the Connes–Rovelli arXiv v1, Höhn–Smith–Lock arXiv v3, Barbour–Foster–Ó Murchadha arXiv v3 and Isham arXiv v1 locators on 2026-12-20. No maintainer locator check remains open; the substantive open items below are unchanged.
2. Both originals, Page and Wootters (1983) and Barbour and Bertotti (1982), were read on 2026-12-20 in maintainer-supplied copies (see above); the maintainer confirmed their pages and locators on 2026-12-20. This is locator confirmation, not independent review.
3. The interaction conflict (N4): decided by the original for its own derivation (non-interacting, p. 2890). Isham's broader description does not match that assumption, but whether it is meant to describe the 1983 paper specifically or later work is not established. Smith and Ahmadi (2019), the interacting formulation that later sources cite, was not read.
4. Höhn–Smith–Lock's claimed resolution of Kuchař's criticisms: not checked; Kuchař unread.
5. Orientation in route 3: the 1982 original's Eq. (1.2b) requires only $df/d\lambda\ne0$, so orientation-reversing relabellings are admitted (inference from the stated condition); neither paper discusses the origin or orientation of the distinguished label. Both inferences need a human check.
6. Tomita–Takesaki, Cocycle Radon–Nikodym and KMS uniqueness are cited by Connes–Rovelli, not proved there; a reproduction of T1 relying on them would need a checked mathematical source.

### Effect on the issue #201 acceptance criteria

- Every relied-on statement above has a checked source and an exact locator. The two originals that were initially inaccessible were later read in maintainer-supplied copies; their pages and locators are maintainer-confirmed, while the earlier inaccessible-source statements remain in place and are marked superseded.
- Supplied leads that were not opened remain labelled as unchecked leads.
- A1–A8 is applied route by route with statuses *used*, *not used* or *unclear*, without forcing a fit; the conflict and the no-fit option are retained.
- T1–T3 each carry the additional decision fields required by issue #202: explicit target type, candidate-specific A1–A8 mapping, expected positive/negative/inconclusive outcomes, stop rule and boundedness statement. These fields select no candidate.
- Mathematical statements, physical premises (thermal time hypothesis, ephemeris identification, causal interpretation) and survey criticisms are kept in separate rows.
- RCDS-007 remains Exploratory. The only material taken from another investigation is the issue #182 source audit of the 1987 letter (source locators, not a result).

### Issue #202 maintainer disposition (2026-12-20)

After issue #201 and its decision-packet supplement were merged, the maintainer selected **T2: Page–Wootters conditional expectation in clock time (non-interacting clock)** and authorized activation under [issue #202](https://github.com/cdcavell/RCDS/issues/202). The selected target is limited to Page and Wootters (1983), §III, Eqs. (25)–(29), in one declared finite instance of the original §II spin model.

The question is now the conditional-construction question M3: whether the declared assumptions yield the stated conditional dynamics relative to a specified finite clock reading, together with the reading's exact limitations. It is not an order-free derivation. The clock/rest split, stationary constraint, non-interacting Hamiltonian, clock and zero-state choices, clock-flow parameter $\tau$ and coordinate-time parameter $t$ remain declared inputs. A2 remains **unclear** and becomes an open obligation; finite-reading recurrence and its consequences for global ordering are also open rather than findings at activation.

The [authoritative investigation record](investigations/RCDS-007.md) assigns O1–O5, all Open, and carries forward T2's source, A1–A8 mapping, outcomes, exclusions and stop rule. Activation establishes no result, claim class, computation, preprint result or review outcome. Execution belongs to [issue #203](https://github.com/cdcavell/RCDS/issues/203) after the activation change is merged, and independent human review remains conditional under [issue #204](https://github.com/cdcavell/RCDS/issues/204). The historical statements above that RCDS-007 remains Exploratory are superseded by this disposition but are not rewritten.

## Attribution and review status

Drafted on 2026-12-14 with AI assistance (**Anthropic Claude**) at Christopher D. Cavell's request, following the scope of issue #57 (original issue drafted by Microsoft 365 Copilot). No `issue_57_work` branch existed on GitHub or in the maintainer's local clone when the work began, so the draft was written against `main`. The research register, agent guidelines, methodology, attribution policy, bibliography and the RCDS-001, RCDS-002, RCDS-003, RCDS-004 and RCDS-006 planning drafts were used as scope and terminology references. The RCDS-005 record was consulted for its active status, its D1 index convention, its provisional draft conclusions (including the proposed *no material connection* classification for RCDS-007) and the open independent review (issue #21); no result is imported. The definitions are proposed local candidates, not verified quotations; primary literature was not checked. The maintainer retains responsibility for review, acceptance, corrections and any later activation, in accordance with the [attribution policy](attribution-policy.md#ai-assisted-work-and-corrections).

**Original draft review status:** reviewed by the maintainer (Christopher D. Cavell); not independently reviewed by an external source.

**Revision (2026-12-14):** refined with AI assistance (**OpenAI ChatGPT**) against the existing `issue_57_work` draft. Clarifies ordering-variable and clock boundaries, adds a target-relative audit template, separates declared inputs from derived structure, and distinguishes bounded negative outcomes from impossibility claims. No primary literature was checked and no candidate route was evaluated. This revision was reviewed by the maintainer (Christopher D. Cavell); not independently reviewed by an external source. The original draft's review does not automatically extend to this revision.

**Revision (2026-12-15):** updated with AI assistance (**OpenAI Codex**) at the maintainer's request after the programme gate changed. The accepted bounded comparison records no material connection from RCDS-005 to RCDS-007, subject to RCDS-005's open review. RCDS-007 remains deferred, and any later dependency must cite exact statements and carry their review status. No source was checked and no finding or status changed.

**Revision (2026-12-20, issue #201):** added the section *Issue #201 primary-source audit and route comparison* with AI assistance (**Anthropic Claude**) at the maintainer's request. Sources were downloaded and checked as described there; Page and Wootters (1983) and Barbour and Bertotti (1982) could not be read and carry no content. The original statement in *Candidate literature preparation*, that no paper, author, definition or claim had been checked when this draft was written, is preserved unchanged as a record of the draft's state on 2026-12-14. No target is selected, no status changes and RCDS-007 remains Exploratory. This revision has not yet been reviewed by the maintainer and has not been independently reviewed; earlier reviews do not extend to it.

**Revision (2026-12-20, issue #201, follow-up):** added *Additional Page–Wootters sources supplied by the maintainer* (five sources from six uploaded files) with AI assistance (**Anthropic Claude**), and updated the N4 paragraph, candidate T2's notes and open item 3 to match. No route disposition, finding or candidate changed. Not yet reviewed by the maintainer.

**Revision (2026-12-20, issue #201, second follow-up):** recorded the Page and Wootters (1983) original supplied by the maintainer, with AI assistance (**Anthropic Claude**): item table, N4 disposition (non-interacting clock, p. 2890), an A1–A8 audit of the original, and candidate T2 rebased on the original's §III with its finite §II example. Earlier statements that the original was unread are kept and marked as superseded. The route disposition, the bounded N1 finding and the other candidates are unchanged. Not yet reviewed by the maintainer.

**Revision (2026-12-20, issue #201, third follow-up):** recorded the Barbour and Bertotti (1982) original supplied by the maintainer, with AI assistance (**Anthropic Claude**): item table, comparison with the 2002 paper (ephemeris-time wording absent from 1982), an A1–A8 audit of the original (succession supplied by the curve, A2 used), and candidate T3 rebased on its §3. Earlier statements that the original was unread are kept and marked as superseded. Route dispositions, the bounded N1 finding and the other candidates are unchanged. Not yet reviewed by the maintainer.

**Revision (2026-12-20, issue #201, fourth follow-up):** reviewed with AI assistance (**OpenAI Codex**) after the maintainer confirmed the pages and locators in the maintainer-supplied copies. The supplied-source status and open-item language now record that confirmation without treating it as independent review. The Barbour–Bertotti audit corrects A8 from *used* to *not used*: the paper's finiteness/closedness reservation and possible boundary conditions at spatial infinity are spatial scope premises, not a one-sided temporal boundary condition or entropy asymmetry. They are retained under *Other*. The target and source-uniqueness wording now distinguish the rate fixed by Eq. (3.4) from the locally inferred freedom of origin and orientation. No route disposition, bounded finding, candidate selection, claim class or investigation status changed.

**Revision (2026-12-20, issue #201, fifth follow-up):** updated with AI assistance (**OpenAI Codex**) after the maintainer confirmed the cited Connes–Rovelli arXiv v1 pages, sections, equations and footnote from rendered pages. The confirmation covers locator placement and transcription only; it is not confirmation of the cited operator-algebra theorems, the thermal time hypothesis or its physical interpretation, and is not independent review. Locator checks remain open for the three other identified arXiv copies. No source paraphrase, route audit, finding, candidate, claim class or investigation status changed.

**Revision (2026-12-20, issue #201, sixth follow-up):** updated with AI assistance (**OpenAI Codex**) after the maintainer supplied the Höhn–Smith–Lock arXiv v3 PDF, whose SHA-256 matches the audited copy, and confirmed the cited pages, sections and equations from rendered pages. The confirmation covers copy identity, locator placement and transcription only; the paper's claimed resolutions of Kuchař's criticisms remain unchecked and the confirmation is not independent review. Locator checks remain open for Barbour–Foster–Ó Murchadha arXiv v3 and Isham arXiv v1. No source paraphrase, route audit, finding, candidate, claim class or investigation status changed.

**Revision (2026-12-20, issue #201, seventh follow-up):** updated with AI assistance (**OpenAI Codex**) after the maintainer supplied the Barbour–Foster–Ó Murchadha arXiv v3 PDF, whose SHA-256 matches the audited copy, and confirmed the cited pages, sections and equations. The confirmation covers copy identity, locator placement and transcription only; the ephemeris-time identification attributed to unread Barbour (1994) remains unchecked and the confirmation is not independent review. The locator check remains open for Isham arXiv v1. No source paraphrase, route audit, finding, candidate, claim class or investigation status changed.

**Revision (2026-12-20, issue #201, eighth follow-up):** updated with AI assistance (**OpenAI Codex**) after the maintainer supplied the Isham arXiv v1 PDF, whose SHA-256 matches the audited copy, and confirmed the cited printed pages, sections and equations, including the one-page PDF/printed-page offset. The confirmation covers copy identity, locator placement and transcription only; it does not establish the intended scope or provenance of Isham's general Page–Wootters description or validate the unread sources behind the survey, and is not independent review. No maintainer locator check remains open. No source paraphrase, route audit, finding, candidate, claim class or investigation status changed.

**Revision (2026-12-20, issue #201, evaluation follow-up):** revised with AI assistance (**OpenAI Codex**) after review of a supplied evaluation. Historical initial-audit statements now carry explicit supersession notes. Route 2 changes A8 from *used for the physical reading* to *not used* because neither a thermal state nor Gibbs coarse-graining supplies the temporal asymmetry defined by A8; those physical premises move to *Other*, and T1 is synchronized. The Page–Wootters/Isham comparison now states only that Isham's general description does not match the 1983 derivation's assumption; whether it refers specifically to 1983 or to later work is unestablished. Route 3 links its residual-freedom inference to open item 5, and T2 names the original §II spin example, not the excluded Mendes et al. non-ideal clock, as its finite model. No route disposition, bounded finding, candidate selection, claim class or investigation status changed. The supplied evaluation is not independent review.

**Revision (2026-12-20, issue #201, second evaluation follow-up):** revised with AI assistance (**OpenAI Codex**) after review of two supplied conditional-approval evaluations. Added a four-point summary for issue #202 that makes the distinction between locator closure and verification closure explicit. Candidate T1 now repeats that its locators are from arXiv v1 and the journal version is unread. T2's criterion and exclusions state the original finite spin clock's limited readings and precision and do not substitute the excluded Mendes et al. model. T3's target, criterion and exclusions state the 1982 zero-energy restriction, treat succession as supplied and record origin and orientation as unrecovered choices, with the inference linked to open item 5. These are scope, navigation and traceability clarifications only; no source reading, route audit, disposition, bounded finding, candidate selection, open item, claim class or investigation status changed. The supplied evaluations are not independent review.

**Revision (2026-12-20, issue #201, decision-packet supplement):** completed with AI assistance (**OpenAI Codex**) at the maintainer's request so issue #202 can make its separate decision from explicit candidate fields. T1–T3 now each state a target type, candidate-specific A1–A8 mapping by exact reference to the existing route audit, expected positive/negative/inconclusive outcomes, a stop rule and why the target is bounded. T1 is specialized to the state-only finite-matrix branch; T3 is specialized to the 1982 zero-energy construction, with the 2002 source retained only as a checked comparison. No candidate is selected, no investigation record or obligation is created, no source claim or bounded finding changes, and RCDS-007 remains Exploratory. This supplement is not independent review.

**Revision (2026-12-20, issue #202 activation):** updated with AI assistance (**OpenAI Codex**) at the maintainer's request after the maintainer selected T2. Added the maintainer disposition and a supersession note at the top while preserving the planning and audit history. The active record carries the exact T2 boundary and starts every obligation Open. No source statement, issue #201 finding or route audit changes, and activation establishes no result.
