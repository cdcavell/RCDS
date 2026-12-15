# RCDS-007: Preliminary relational-time terminology (planning only)

> **Deferred planning draft for [issue #57](https://github.com/cdcavell/RCDS/issues/57); not an active investigation record.** RCDS-007 remains **Exploratory** in [RESEARCH_STATUS.md](../RESEARCH_STATUS.md). The 2026-12-15 priority change authorizes bounded RCDS-006 preparation only. This draft does not open or expand RCDS-007 under the [scope rule in AGENTS.md](../AGENTS.md#scope), define a temporal measure, state an emergence theorem, select a physical model or authorize substantive research.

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

## Attribution and review status

Drafted on 2026-12-14 with AI assistance (**Anthropic Claude**) at Christopher D. Cavell's request, following the scope of issue #57 (original issue drafted by Microsoft 365 Copilot). No `issue_57_work` branch existed on GitHub or in the maintainer's local clone when the work began, so the draft was written against `main`. The research register, agent guidelines, methodology, attribution policy, bibliography and the RCDS-001, RCDS-002, RCDS-003, RCDS-004 and RCDS-006 planning drafts were used as scope and terminology references. The RCDS-005 record was consulted for its active status, its D1 index convention, its provisional draft conclusions (including the proposed *no material connection* classification for RCDS-007) and the open independent review (issue #21); no result is imported. The definitions are proposed local candidates, not verified quotations; primary literature was not checked. The maintainer retains responsibility for review, acceptance, corrections and any later activation, in accordance with the [attribution policy](attribution-policy.md#ai-assisted-work-and-corrections).

**Original draft review status:** reviewed by the maintainer (Christopher D. Cavell); not independently reviewed by an external source.

**Revision (2026-12-14):** refined with AI assistance (**OpenAI ChatGPT**) against the existing `issue_57_work` draft. Clarifies ordering-variable and clock boundaries, adds a target-relative audit template, separates declared inputs from derived structure, and distinguishes bounded negative outcomes from impossibility claims. No primary literature was checked and no candidate route was evaluated. This revision was reviewed by the maintainer (Christopher D. Cavell); not independently reviewed by an external source. The original draft's review does not automatically extend to this revision.

**Revision (2026-12-15):** updated with AI assistance (**OpenAI Codex**) at the maintainer's request after the programme gate changed. The accepted bounded comparison records no material connection from RCDS-005 to RCDS-007, subject to RCDS-005's open review. RCDS-007 remains deferred, and any later dependency must cite exact statements and carry their review status. No source was checked and no finding or status changed.
