# RCDS-004: Preliminary order and spacetime terminology (planning only)

> **Deferred planning draft for [issue #60](https://github.com/cdcavell/RCDS/issues/60); not an active investigation record.** RCDS-004 remains **Planned** in [RESEARCH_STATUS.md](../RESEARCH_STATUS.md). RCDS-005 remains the programme gatekeeper. This draft does not open or expand RCDS-004 under the [scope rule in AGENTS.md](../AGENTS.md#scope), reproduce any causal-set result, select a spacetime model or authorize substantive research.

## Bounded question

What definitions and evidence boundaries are required before a partial order may be compared with a spacetime causal structure, without treating every order as causal or every locally finite order as a spacetime model?

The question does not assume that any RCDS order is causal, that a comparison with spacetime is possible or useful, or that the causal-set programme bears on RCDS. A negative or inconclusive answer would be acceptable in a future investigation. No answer is attempted here.

## Proposed glossary and source status

The labels below describe planning status, not the claim classifications in the [research methodology](research-methodology.md#claim-classification).

- **Local candidate:** a provisional convention using familiar order-theoretic terminology, without a checked literature locator. It must be reconciled with the selected source before adoption.
- **Source-dependent:** a definition whose operative formulation must be taken from, or explicitly compared with, checked literature with exact locators. Where a schematic formula is supplied, it is a reading aid, not an attribution to a source.
- **Deferred:** no operative definition is proposed; the term is kept to identify a future decision or literature-search scope.

The order vocabulary is consistent with the [relations and orders](rcds-001-preliminary-definitions.md#relations-and-orders) table of the RCDS-001 planning draft, which also reserves *causal order* and *spacetime causal relation* as source-dependent. Neither draft is an authoritative source. All letters below denote elements of a hypothetical set $P$ with a relation yet to be chosen; no RCDS carrier or relation is selected.

### Order-theoretic vocabulary

| Term | Status | Candidate meaning or placeholder | Dependencies / limits |
| --- | --- | --- | --- |
| Preorder | Local candidate | A relation $\preceq$ on $P$ that is reflexive ($x\preceq x$) and transitive ($x\preceq y$ and $y\preceq z$ imply $x\preceq z$). | Antisymmetry is not assumed, so distinct elements may be mutually related. |
| Partial order | Local candidate | A preorder $\le$ that is also antisymmetric ($x\le y$ and $y\le x$ imply $x=y$). | Totality is not assumed: two elements may be incomparable. |
| Strict order | Local candidate | A relation $<$ on $P$ that is irreflexive and transitive, hence asymmetric. | Record which of the strict or non-strict forms is primary. The candidate correspondence $x<y$ if and only if $x\le y$ and $x\ne y$ is a convention to state, not to assume silently; a source may take either form as primary. |
| Comparable / incomparable | Local candidate | $x$ and $y$ are comparable if $x\le y$ or $y\le x$, and incomparable otherwise. | Incomparability is a fact about the chosen relation, not a statement about separation, independence or distance. |
| Chain | Local candidate | A subset of $P$ in which every two elements are comparable. | Whether a chain must be finite, maximal or indexed is a separate choice. |
| Antichain | Local candidate | A subset of $P$ in which no two distinct elements are comparable. | An antichain is not a spatial slice, a simultaneity surface or a moment of time. |
| Interval | Local candidate | The closed interval $[x,z]=\{\,y\in P : x\le y\le z\,\}$ for $x\le z$. | Fix whether intervals are closed, open or half-open, and whether they are taken in the strict or non-strict order. These choices change which sets count as intervals. |
| Order embedding | Local candidate | A map $f:P\to Q$ between ordered sets with $x\le_P y$ if and only if $f(x)\le_Q f(y)$. | For partial orders this makes $f$ injective. A surjective order embedding is an order isomorphism in the sense of [RCDS-005 D5](investigations/RCDS-005.md#d5-orders-and-order-isomorphism); that record's use of the term is not imported here. A map that only preserves the order (one direction) is not an embedding. |
| Local finiteness | Source-dependent | Candidate reading aid: every interval $[x,z]$ is a finite set. | The exact meaning, interval convention and any additional conditions must be taken from checked literature. Under the candidate reading, local finiteness constrains intervals only; it says nothing about the cardinality of $P$ or a dimension. |
| Order-theoretic invariant | Local candidate | A property or quantity determined by the order alone, so that it is preserved by every order isomorphism. | Name the property and check invariance; a quantity that depends on a labelling or coordinate choice is not an order invariant. |

### Causal and spacetime vocabulary

| Term | Status | Candidate meaning or placeholder | Dependencies / limits |
| --- | --- | --- | --- |
| Causal order | Source-dependent | Reserved for a relation whose causal meaning is stated by a checked source, together with its order properties. | Choose the carrier, causal criterion, direction and strict or non-strict convention. No partial order is a causal order by virtue of being a partial order. |
| Causal set | Source-dependent | Reserved for the definition in the named primary source (Bombelli et al., 1987) or another checked source. Not stated here. | Locate the exact axioms, whether the order is strict or non-strict, and the local finiteness convention used. Do not reconstruct the definition from secondary memory. |
| Continuum spacetime | Source-dependent | Reserved for a specified physical spacetime structure taken from the relevant physical literature. | The manifold, metric signature, smoothness class, time orientation and any causality conditions must all be named. No spacetime is selected. |
| Spacetime causal relation | Source-dependent | Reserved for a relation between events of a specified spacetime, with its criterion (for example via admissible curves) taken from checked literature. | Several related relations may exist in a source; record which one is used and whether it is strict, reflexive or closed. |
| Faithful embedding | Source-dependent | Reserved as a literature-search label for a map from an order into a spacetime that respects the order and the spacetime causal relation in a sense the source specifies. | Locate the exact conditions, including any density, distribution or volume requirement, before use. An order embedding into some ordered set is not a faithful embedding into a spacetime. |
| Approximation of a continuum | Deferred | No notion of approximation is adopted. | Name the objects compared, the measure of closeness and the limit or scale involved, from a checked source, before claiming any approximation. |
| Geometric or physical observable | Source-dependent | Reserved for a quantity defined on a specified spacetime or physical model (for example a length, volume or dimension) under the source's definitions. | Distinguish from an order-theoretic invariant: an estimator defined from the order is not the geometric quantity unless a source states, and a later investigation checks, a precise correspondence with its hypotheses. |
| Discrete model | Deferred | No definition of discreteness is adopted; a later investigation would state its convention (for example, local finiteness under a checked definition). | A discrete model is a mathematical object. Calling it a model *of* spacetime, or a claim *about* physical reality, needs separate premises and evidence. |
| Kinematics / dynamics | Deferred | Kept as separate labels: a kinematic structure is the order (and any fixed data on it); dynamics is a rule for how such structures arise, grow or are weighted. | No dynamics is defined or selected here. A kinematic structure does not supply a dynamics. |

## Required distinctions and prohibited inferences

Each row names a distinction from issue #60, the inference it blocks, and what a later investigation would need before comparing the two sides.

| Distinction | Prohibited inference | What would be needed before any comparison |
| --- | --- | --- |
| Partial order / causal order | A relation is causal because it is reflexive, antisymmetric and transitive. | A causal criterion from a checked source, the carrier's interpretation and the source's order convention. |
| Coordinatewise order / spacetime causal order | A product or coordinatewise order on a sequence or vector space is a light-cone or causal order. | A specified spacetime, its causal relation, the map between the two carriers and a proof that the relations correspond under that map. Whether a coordinatewise order coincides with a spacetime causal order in particular coordinates or dimensions is a literature question, not assumed either way. |
| Local finiteness / finite dimension or finite cardinality | A locally finite order is finite, or has a dimension, or has finitely many elements below or above each element. | The exact local finiteness convention, and a separately defined notion of dimension or cardinality condition with its own source. |
| Order isomorphism / geometric equivalence | Two orders that are isomorphic describe the same geometry, or orders that are not isomorphic describe different geometries. | A specified geometric structure on each side and a checked result relating the order to that structure, with its hypotheses. |
| Mathematical embedding / physical realization | An order that embeds into a spacetime is realized physically, or describes events. | Physical premises and evidence outside order theory, recorded as such. This draft provides none. |
| Discrete approximation / derivation of continuum geometry | Agreement between an order and a continuum under some approximation derives the continuum or its metric. | A precise approximation notion, a checked statement of what is and is not recovered, and the conditions under which it holds. |
| Kinematic structure / dynamics | Specifying an order specifies how it evolves, grows or is selected. | A separately defined dynamics from a checked source, outside this draft. |
| Order invariant / physical observable | A number computed from the order is a physical length, volume, time or dimension. | A stated correspondence from a checked source, its hypotheses, and a check of those hypotheses for the case at hand. |

## Bridge premises checklist

Moving from an abstract order to a causal interpretation, and from there to a spacetime comparison, needs explicit premises at each step. The checklist names them; it does not supply them. A missing premise is recorded as missing, and the bridge is not crossed.

| Step | Premises to state explicitly | What the step does not supply |
| --- | --- | --- |
| B1. Abstract relation to order | The carrier $P$, the relation, the strict or non-strict convention, and a check of the order axioms. | Any causal, temporal or physical meaning. |
| B2. Order to causal order | A causal criterion from a checked source; an interpretation of elements (for example as events) and of the relation (for example as possible influence); the direction convention. | Spacetime structure, metric, dimension or locality. |
| B3. Causal order to discrete causal structure | The local finiteness convention from the source, and any further axioms of the source's definition of a causal set or equivalent. | An embedding into a spacetime, a continuum limit or physical realization. |
| B4. Discrete structure to spacetime comparison | A specified spacetime and causal relation; a specified map from the order to its events; the source's faithfulness or approximation conditions. | Uniqueness of the spacetime, recovery of geometry, dynamics or empirical support. |
| B5. Comparison to physical claim | Physical premises and evidence, outside order theory and outside this draft. | Nothing in B1 to B4 supplies this step. |

Each step must be justified on its own. Satisfying an earlier step never discharges a later one, and a later investigation may stop at any step with a negative or inconclusive outcome.

## Category-error list

These are category errors to watch for in later work. Each mixes two of the levels in the [bridge premises checklist](#bridge-premises-checklist).

- Calling a relation causal because of its notation, arrow direction or order axioms (B1 read as B2).
- Reading an index order, iteration order or sequence position as time order or causal precedence.
- Treating an antichain as a spatial slice, or a chain as a worldline, without a spacetime and a map to it (B1 read as B4).
- Treating incomparability as spacelike separation.
- Treating local finiteness as finiteness, discreteness of physical spacetime or evidence of a minimum length.
- Treating an order embedding into an arbitrary ordered set as an embedding into a spacetime (B1 read as B4).
- Treating the existence of an embedding as physical realization, or as uniqueness of the spacetime (B4 read as B5).
- Treating a counting or estimation procedure on the order as a measurement of a geometric quantity.
- Treating an order as a dynamics, or a growth rule as a derived consequence of the order.
- Citing the causal-set programme as support for an RCDS construction, or an RCDS construction as support for the causal-set programme.

## Relationship to other RCDS items (provisional only)

| Item | What this draft takes from it | What is not imported |
| --- | --- | --- |
| [RCDS-005 record](investigations/RCDS-005.md) | The record is still Active, and its independent review (issue #21) remains open as of this draft. Its D5 fixes coordinatewise and lexicographic orders as choices, not as natural orders for RCDS. Its [provisional draft conclusions](investigations/RCDS-005.md#draft-conclusions-issue-22-provisional) list, among what the construction does not demonstrate, that the coordinatewise order is a partial order on sequences, not a causal order, and propose a connection for RCDS-003, RCDS-006 and RCDS-007 but not for RCDS-004. Those conclusions await maintainer decision and have not been reviewed by a person. | Neither D5 order is imported as a causal order or as a candidate causal set. No property of either order (including local finiteness) is examined here. |
| [RCDS-006 planning draft](rcds-006-preliminary-definitions.md) | Observation maps, observational equivalence and horizon candidates are kept as RCDS-006 planning labels. | Observations or horizons are not treated as spacetime boundaries, light cones or causal structure. |
| [RCDS-001 planning draft](rcds-001-preliminary-definitions.md) | The shared order vocabulary and the source-dependent status of *causal order* and *spacetime causal relation*. | No categorical notion of causality is identified with an order-theoretic or spacetime one. |
| RCDS-007 (register entry only) | The [methodology](research-methodology.md#initial-mathematical-distinctions) distinction that restricting an existing causal order does not derive emergent time. | No temporal interpretation of any order. |

The research methodology also records that a smooth ordered manifold is not automatically a Lorentzian spacetime, and that order preservation is distinct from physical causality. This draft applies those distinctions; it does not extend them.

After RCDS-005 is settled and RCDS-004 is explicitly activated, a future comparison checklist would ask, for each candidate bridge: which settled RCDS-005 or other RCDS statement is the input (with source revision and section); which [bridge premises](#bridge-premises-checklist) are being added; and which of those premises are supported, unsupported or rejected. If no RCDS input is suitable, RCDS-004 can still be pursued as a bounded reproduction of a literature construction, or revised or discarded; no connection is forced.

## Candidate literature preparation

The [register](../RESEARCH_STATUS.md#investigation-register) names Bombelli et al. (1987), and the existing [bibliography](../literature/bibliography.bib) records it under key `bombelli1987causalset`: Luca Bombelli, Joohan Lee, David Meyer and Rafael D. Sorkin, *Space-Time as a Causal Set*, Physical Review Letters, volume 59, number 5 (1987), pages 521–524, DOI `10.1103/PhysRevLett.59.521` ([registered reading target](https://doi.org/10.1103/PhysRevLett.59.521)). This metadata is transcribed from the repository, not independently verified against the publication. No paper, definition, claim or subsequent literature was checked for this draft. The page range is bibliographic metadata, not a locator for any result.

Future reading checklist, subject to activation:

- Confirm the publication metadata and any errata; record exact page and paragraph or equation locators for material actually used (the source is a short letter, so locators may need to be finer than a section).
- Locate the source's definition of a causal set: its axioms, strict or non-strict convention, and its local finiteness condition.
- Locate any statements about embedding into, or approximating, a continuum spacetime, and record their stated hypotheses and status (definition, conjecture, argument or result) without upgrading them.
- Locate how the source relates order data to geometric quantities, if it does, and what it states as recovered and under which conditions.
- Record which statements are kinematic and which concern dynamics, and whether the source treats dynamics at all.
- Record which prerequisites (order theory, Lorentzian geometry, causal structure of spacetimes) need separate primary sources, and identify them rather than assigning locators by analogy.
- Define, before reading, what a faithful reproduction of a selected construction would be, including what a failed or partial reproduction would look like.

Candidate literature-search scopes (no searches performed, no conclusions drawn):

- Primary definitions of causal sets and their local finiteness conventions.
- Order-theoretic background: partial orders, intervals, chains, antichains and order embeddings, from a checked order-theory source.
- Causal structure of Lorentzian spacetimes: causal relations and causality conditions, from a checked general-relativity source.
- Statements relating causal order to spacetime geometry, with their exact hypotheses.
- Embedding, sprinkling or approximation notions as defined in the literature (search labels only).
- Whether a coordinatewise or product order coincides with a spacetime causal order in particular coordinates or dimensions.
- Later literature and corrections relevant to any construction selected for reproduction.

Nothing in this section claims that the causal-set programme validates RCDS, or that RCDS contributes to it.

## Unresolved choices before activation

- Is RCDS-004 still relevant after RCDS-005 is settled, and what bounded question would it address?
- Should the first reproduction target be a definition, a construction or a stated result from the primary source? Which one, with what inputs and outputs?
- Which order convention (strict or non-strict) and which interval convention should be adopted, and how do they match the source?
- Which local finiteness convention applies, and which other axioms does the selected source's definition require?
- Which spacetime class and causal relation would be compared, if any, and from which checked source?
- Is any embedding or approximation notion needed for the bounded question, or can the question stay order-theoretic?
- Which RCDS statements, if any, are inputs, and which bridge premises would each require?
- What would count as a negative, inconclusive or failed outcome, and how would it be recorded?

## Proposed activation checklist

These are conditions for a separate maintainer decision, not steps completed under issue #60.

- [ ] RCDS-005 is settled, with its remaining review and closing decision recorded in [its record](investigations/RCDS-005.md).
- [ ] The maintainer explicitly authorizes RCDS-004 activation and a bounded scope; **this issue and draft do not authorize it**.
- [ ] The primary literature is checked with exact locators, and the source-dependent terminology above is reconciled with it.
- [ ] One bounded result or construction is selected for reproduction, with its mathematical and physical assumptions stated separately.
- [ ] Every intended bridge from abstract order to causal interpretation names its premises from the [bridge premises checklist](#bridge-premises-checklist), and unsupported premises are recorded as such.
- [ ] Any dependency on RCDS-005 is traced to its settled definitions and results; unsupported dependencies are removed.
- [ ] An authoritative investigation record and bounded obligations are created only through a separate authorized change, following the [research methodology](research-methodology.md#traceability-chain).

Until then, RCDS-004 remains **Planned**. Completion of issue #60 means the planning package is prepared, not that an investigation has begun. This document introduces no causal-set reproduction, spacetime claim, claim that an RCDS order is physical, simulation, code, cosmological interpretation, novelty claim, proof obligation, literature conclusion, manuscript text or investigation record. It does not change any other investigation's scope or status.

## Attribution and review status

Drafted on 2026-12-14 with AI assistance (**Anthropic Claude**) at Christopher D. Cavell's request, following the scope of issue #60 (original issue drafted by Microsoft 365 Copilot). The `issue_60_work` branch held no earlier draft, so this is the first draft and there is no prior revision to record. The research register, agent guidelines, methodology, attribution policy, bibliography and the RCDS-001, RCDS-003 and RCDS-006 planning drafts were used as scope and terminology references. The RCDS-005 record was consulted for its active status, its D5 orders, its provisional draft conclusions (including the statement that the coordinatewise order is not a causal order) and the open independent review (issue #21); no result is imported. The order-theoretic definitions are proposed local candidates, not verified quotations; primary literature was not checked. The maintainer retains responsibility for review, acceptance, corrections and any later activation, in accordance with the [attribution policy](attribution-policy.md#ai-assisted-work-and-corrections).

**Review status:** reviewed by the maintainer (Christopher D. Cavell); not independently reviewed by an external source.
