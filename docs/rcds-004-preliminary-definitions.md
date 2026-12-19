# RCDS-004: Preliminary order and spacetime terminology (planning only)

> **Historical status (2026-12-19):** RCDS-004 is now **Active** for one bounded reproduction under [issue #184](https://github.com/cdcavell/RCDS/issues/184); the [authoritative investigation record](investigations/RCDS-004.md) governs it. This document is retained as planning and source-audit provenance; its planned-status statements are superseded by the [maintainer disposition](#maintainer-disposition-2026-12-19).
>
> **Deferred planning draft for [issue #60](https://github.com/cdcavell/RCDS/issues/60); not an active investigation record.** RCDS-004 remains **Planned** in [RESEARCH_STATUS.md](../RESEARCH_STATUS.md). The 2026-12-15 priority change authorizes bounded RCDS-006 preparation only. This draft does not open or expand RCDS-004 under the [scope rule in AGENTS.md](../AGENTS.md#scope), reproduce any causal-set result, select a spacetime model or authorize substantive research.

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
| Strict order | Local candidate | A relation $<$ on $P$ that is irreflexive and transitive. | Record which of the strict or non-strict forms is primary. Candidate translation conventions for partial orders are $x<y$ if and only if $x\le y$ and $x\ne y$, and $x\le y$ if and only if $x<y$ or $x=y$. Reconcile these with the selected source before use. |
| Comparable / incomparable | Local candidate | $x$ and $y$ are comparable if $x\le y$ or $y\le x$, and incomparable otherwise. | Incomparability is a fact about the chosen relation, not a statement about separation, independence or distance. |
| Chain | Local candidate | A subset of $P$ in which every two elements are comparable. | Whether a chain must be finite, maximal or indexed is a separate choice. |
| Antichain | Local candidate | A subset of $P$ in which no two distinct elements are comparable. | An antichain is not a spatial slice, a simultaneity surface or a moment of time. |
| Interval | Local candidate | The closed interval $[x,z]=\{\,y\in P : x\le y\le z\,\}$ for $x\le z$. | Fix whether intervals are closed, open or half-open, and whether they are taken in the strict or non-strict order. These choices change which sets count as intervals. |
| Order embedding | Local candidate | An injective map $f:P\to Q$ between partial orders, with $x\le_P y$ if and only if $f(x)\le_Q f(y)$. | Specify both orders and the admissible maps. Preservation alone does not meet this candidate definition unless reflection and injectivity are also established. Reserve *order isomorphism* for a bijection satisfying the same order condition. No RCDS-005 result is used. |
| Local finiteness | Source-dependent | Candidate reading aid: for all comparable endpoints $x\le z$, the interval $[x,z]$ is a finite set. | The exact meaning, interval convention and any additional conditions must be taken from checked literature. Do not infer finite total cardinality, finite dimension, finite past or future, or a uniform bound on interval sizes from this label alone. |
| Order-theoretic invariant | Local candidate | A property or quantity assigned to a partial order that is unchanged under order isomorphisms of the declared class. | Specify the class, the target of the assignment and what counts as equality of values. A coordinate-based formula is not automatically excluded, but invariance under changes of representation must be checked. Additional data (such as weights or labels) require their own preservation conditions. |

### Causal and spacetime vocabulary

| Term | Status | Candidate meaning or placeholder | Dependencies / limits |
| --- | --- | --- | --- |
| Causal order | Source-dependent | Reserved for a relation whose causal meaning is stated by a checked source, together with its order properties. | Choose the carrier, causal criterion, direction and strict or non-strict convention. No partial order is a causal order by virtue of being a partial order. |
| Causal set | Source-dependent | Reserved for the definition in the named primary source (Bombelli et al., 1987) or another checked source. Not stated here. | Locate the exact axioms, whether the order is strict or non-strict, and the local finiteness convention used. Do not reconstruct the definition from secondary memory. |
| Continuum spacetime | Source-dependent | Reserved for a specified physical spacetime structure taken from the relevant physical literature. | The manifold, metric signature, smoothness class, time orientation and any causality conditions must all be named. No spacetime is selected. |
| Spacetime causal relation | Source-dependent | Reserved for a relation between events of a specified spacetime, with its criterion (for example via admissible curves) taken from checked literature. | Identify the particular relation and its convention for equality of events. Check separately its order properties, the spacetime assumptions needed for those properties, and any topological closedness in the product of the event space with itself. None is assumed here. |
| Faithful embedding | Source-dependent | Reserved as a literature-search label for a map from an order into a spacetime that respects the order and the spacetime causal relation in a sense the source specifies. | Locate the exact conditions, including any density, distribution or volume requirement, before use. An order embedding into some ordered set is not a faithful embedding into a spacetime. |
| Approximation of a continuum | Deferred | No notion of approximation is adopted. | Name the objects compared, what structure or quantities are compared, the criterion of agreement, and any scale, limit, probability model or error tolerance required by the chosen source. Do not assume a metric of closeness or a continuum limit exists. |
| Geometric quantity | Source-dependent | Reserved for a quantity defined by a specified geometric model, for example a length, volume or dimension. | Specify the geometric data and the source definition. Relating an order invariant or estimator to this quantity requires a separate correspondence, with its hypotheses and whether it is exact or approximate. |
| Physical observable | Source-dependent | Reserved for a quantity with an explicitly specified physical interpretation and, where relevant, an operational or empirical measurement prescription. | A geometric quantity or mathematical estimator does not by itself establish a physically measurable observable. Specify the physical model, measurement assumptions and evidence separately. |
| Discrete model | Deferred | No definition of discreteness is adopted; a later investigation would state its convention (for example, local finiteness under a checked definition). | A discrete model is a mathematical object. Calling it a model *of* spacetime, or a claim *about* physical reality, needs separate premises and evidence. |
| Kinematics / dynamics | Deferred | Separate planning labels for admissible mathematical structures and any rules for evolution, growth or weighting, respectively. | No kinematics or dynamics is selected. The index of a proposed growth rule is not assumed to represent physical time. |

## Required distinctions and prohibited inferences

Each row names a distinction from issue #60, the inference it blocks, and what a later investigation would need before comparing the two sides.

| Distinction | Prohibited inference | What would be needed before any comparison |
| --- | --- | --- |
| Partial order / causal order | A relation is causal because it is reflexive, antisymmetric and transitive. | A causal criterion from a checked source, the carrier's interpretation and the source's order convention. |
| Coordinatewise order / spacetime causal order | A product or coordinatewise order on a sequence or vector space is a light-cone or causal order. | A specified spacetime, its causal relation, the map between the two carriers and a proof that the relations correspond under that map. Whether a coordinatewise order coincides with a spacetime causal order in particular coordinates or dimensions is a literature question, not assumed either way. |
| Local finiteness / finite dimension or finite cardinality | A locally finite order must have finite total cardinality, finite dimension, finite past and future, or a uniform interval-size bound. | The exact local finiteness convention, and separately defined dimension, cardinality or boundedness conditions with their own sources. |
| Order isomorphism / geometric equivalence | Two orders that are isomorphic describe the same geometry, or orders that are not isomorphic describe different geometries. | A specified geometric structure on each side and a checked result relating the order to that structure, with its hypotheses. |
| Mathematical embedding / physical realization | An order that embeds into a spacetime is realized physically, or describes events. | Physical premises and evidence outside order theory, recorded as such. This draft provides none. |
| Discrete approximation / derivation of continuum geometry | Agreement between an order and a continuum under some approximation derives the continuum or its metric. | A precise approximation notion, a checked statement of what is and is not recovered, and the conditions under which it holds. |
| Kinematic structure / dynamics | Specifying an order specifies how it evolves, grows or is selected. | A separately defined dynamics from a checked source, outside this draft. |
| Order invariant / geometric quantity / physical observable | A number computed from the order is a geometric length, volume, time or dimension, and is therefore a physical measurement. | A stated mathematical correspondence and its hypotheses; separately, an operational interpretation and empirical evidence for a physical claim. |

## Bridge premises checklist

Moving from an abstract order to a causal interpretation, and from there to a spacetime comparison, needs explicit premises. The checklist names them; it does not supply them. B3 describes the candidate discrete causal-set route only, not a necessary stage of every order-to-spacetime comparison. For a direct comparison, state why B3 is not applicable and check the relevant B4 conditions independently. A missing applicable premise is recorded as missing, and the corresponding bridge is not crossed.

| Step | Premises to state explicitly | What the step does not supply |
| --- | --- | --- |
| B1. Abstract relation to order | The carrier $P$, the relation, the strict or non-strict convention, and a check of the order axioms. | Any causal, temporal or physical meaning. |
| B2. Order to causal order | A causal criterion from a checked source; an interpretation of elements (for example as events) and of the relation (for example as possible influence); the direction convention. | Spacetime structure, metric, dimension or locality. |
| B3. Causal order to discrete causal structure (if selected) | The local finiteness convention from the source, and any further axioms of the source's definition of a causal set or equivalent. | An embedding into a spacetime, a continuum limit or physical realization. |
| B4. Order or discrete structure to spacetime comparison | A specified spacetime and causal relation; a specified comparison map and its domain and codomain; the relation-preservation and reflection conditions, if claimed; and any source-specific faithfulness or approximation conditions. If geometry is claimed to be recovered, specify the geometric data, equivalence notion, uniqueness scope and conditions separately. | Uniqueness of the spacetime, recovery of geometry, dynamics or empirical support. |
| B5. Comparison to physical claim | A specified empirical model, measurable predictions, measurement assumptions and comparison with existing explanations, as required by the research methodology. | No purely mathematical comparison supplies empirical support by itself. |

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
- Treating a counting or estimation procedure on the order as a geometric quantity without a stated correspondence, or treating a geometric quantity as a physical measurement without a separate operational interpretation.
- Treating an order as a dynamics, or a growth rule as a derived consequence of the order.
- Citing the causal-set programme as support for an RCDS construction, or an RCDS construction as support for the causal-set programme.

## Relationship to other RCDS items (provisional only)

| Item | What this draft takes from it | What is not imported |
| --- | --- | --- |
| [RCDS-005 record](investigations/RCDS-005.md) | The record is still Active, and its independent review (issue #21) remains open. Its D5 fixes coordinatewise and lexicographic orders as choices, not as natural orders for RCDS. Its [maintainer decision](investigations/RCDS-005.md#maintainer-decision-after-issue-22-2026-12-15) accepts that the coordinatewise order is a partial order on sequences, not a causal order, and accepts bounded comparisons for RCDS-003, RCDS-006 and RCDS-007 but adds no RCDS-004 connection. The underlying mathematics remains provisionally reviewed. | Neither D5 order is imported as a causal order or as a candidate causal set. No property of either order (including local finiteness) is examined here. |
| [RCDS-006 planning draft](rcds-006-preliminary-definitions.md) | Observation maps, observational equivalence and horizon candidates are kept as RCDS-006 planning labels. | Observations or horizons are not treated as spacetime boundaries, light cones or causal structure. |
| [RCDS-001 planning draft](rcds-001-preliminary-definitions.md) | The shared order vocabulary and the source-dependent status of *causal order* and *spacetime causal relation*. | No categorical notion of causality is identified with an order-theoretic or spacetime one. |
| RCDS-007 (register entry only) | The [methodology](research-methodology.md#initial-mathematical-distinctions) distinction that restricting an existing causal order does not derive emergent time. | No temporal interpretation of any order. |

The research methodology also records that a smooth ordered manifold is not automatically a Lorentzian spacetime, and that order preservation is distinct from physical causality. This draft applies those distinctions; it does not extend them.

If RCDS-004 is explicitly activated and uses another RCDS statement, a future comparison checklist would ask, for each candidate bridge: which exact statement is the input (with source revision, section and review status); which [bridge premises](#bridge-premises-checklist) are being added; and which of those premises are supported, unsupported or rejected. If no RCDS input is suitable, RCDS-004 can still be pursued as a bounded reproduction of a literature construction, or revised or discarded; no connection is forced.

## Candidate literature preparation

The [register](../RESEARCH_STATUS.md#investigation-register) names Bombelli et al. (1987), and the existing [bibliography](../literature/bibliography.bib) records it under key `bombelli1987causalset`: Luca Bombelli, Joohan Lee, David Meyer and Rafael D. Sorkin, *Space-Time as a Causal Set*, Physical Review Letters, volume 59, number 5 (1987), pages 521–524, DOI `10.1103/PhysRevLett.59.521` ([registered reading target](https://doi.org/10.1103/PhysRevLett.59.521)). This metadata is transcribed from the repository, not independently verified against the publication. No paper, definition, claim or subsequent literature was checked for this draft. The page range is bibliographic metadata, not a locator for any result.

Future reading checklist, subject to separate maintainer authorization; source checking and target selection are prerequisites for the activation decision:

- Confirm the publication metadata and any errata; record exact page and paragraph or equation locators for material actually used (the source is a short letter, so locators may need to be finer than a section).
- Locate the source's definition of a causal set: its axioms, strict or non-strict convention, and its local finiteness condition.
- Locate any statements about embedding into, or approximating, a continuum spacetime, and record their stated hypotheses and status (definition, conjecture, argument or result) without upgrading them.
- Locate how the source relates order data to geometric quantities, if it does, and what it states as recovered and under which conditions.
- Record which statements are kinematic and which concern dynamics, and whether the source treats dynamics at all.
- Record which prerequisites (order theory, Lorentzian geometry, causal structure of spacetimes) need separate primary sources, and identify them rather than assigning locators by analogy.
- After checking the source, select at most one bounded result or construction with identifiable hypotheses, input, output and a reproducible mathematical acceptance criterion. Before attempting it, state what would count as a faithful, failed, partial or inapplicable reproduction. If no suitable target can be located, record that limitation rather than substitute an unchecked result or an RCDS extension. Definitions alone are preparation, not a completed reproduction.

Candidate literature-search scopes (no searches performed, no conclusions drawn):

- Primary definitions of causal sets and their local finiteness conventions.
- Order-theoretic background: partial orders, intervals, chains, antichains and order embeddings, from a checked order-theory source.
- Causal structure of Lorentzian spacetimes: causal and chronological relations, causality conditions, order properties and topological closedness, from checked general-relativity sources (search terms only).
- Statements relating causal order to spacetime geometry, with their exact hypotheses.
- Embedding, sprinkling or approximation notions as defined in the literature (search labels only).
- Whether a coordinatewise or product order coincides with a spacetime causal order in particular coordinates or dimensions.
- Later literature and corrections relevant to any construction selected for reproduction.

Nothing in this section claims that the causal-set programme validates RCDS, or that RCDS contributes to it.

## Unresolved choices before activation

- Is RCDS-004 still relevant given the then-current programme record, and what bounded question would it address?
- Which single bounded result or construction from the primary source could be reproduced, with what hypotheses, inputs, outputs and acceptance criterion? If only definitions can be located, is further preparation or a revised scope needed?
- Which order convention (strict or non-strict) and which interval convention should be adopted, and how do they match the source?
- Which local finiteness convention applies, and which other axioms does the selected source's definition require?
- Which spacetime class and relation would be compared, if any, and from which checked source? Which spacetime hypotheses are required for that relation to have the selected order properties?
- Is any embedding or approximation notion needed for the bounded question, or can the question stay order-theoretic? If a comparison is selected, what is preserved or recovered, under which equivalence and assumptions, and with what limits?
- Which RCDS statements, if any, are inputs, and which bridge premises would each require?
- What would count as a negative, inconclusive or failed outcome, and how would it be recorded?

## Proposed activation checklist

These are conditions for a separate maintainer decision, not steps completed under issue #60.

- [ ] Any proposed use of RCDS-005 cites the exact statement and revision in [its record](investigations/RCDS-005.md) and inherits its provisional review status while issue #21 remains open.
- [ ] The maintainer explicitly authorizes RCDS-004 activation and a bounded scope; **this issue and draft do not authorize it**.
- [ ] The primary literature is checked with exact locators, and the source-dependent terminology above is reconciled with it.
- [ ] One bounded result or construction is selected for reproduction, with its mathematical and physical assumptions stated separately.
- [ ] Every intended bridge from abstract order to causal interpretation names its premises from the [bridge premises checklist](#bridge-premises-checklist), and unsupported premises are recorded as such.
- [ ] Any dependency on RCDS-005 is traced to its then-current definitions, results and review status; unsupported dependencies are removed.
- [ ] An authoritative investigation record and bounded obligations are created only through a separate authorized change, following the [research methodology](research-methodology.md#traceability-chain).

Until then, RCDS-004 remains **Planned**. Completion of issue #60 means the planning package is prepared, not that an investigation has begun. This document introduces no causal-set reproduction, spacetime claim, claim that an RCDS order is physical, simulation, code, cosmological interpretation, novelty claim, proof obligation, literature conclusion, manuscript text or investigation record. It does not change any other investigation's scope or status.

## Issue #182 primary-source audit (2026-12-19)

This section records the primary-source audit under [issue #182](https://github.com/cdcavell/RCDS/issues/182). It is a **preparation record**. It identifies the copy of Bombelli, Lee, Meyer and Sorkin (1987) that was read, locates the letter's own definitions and statements, classifies each one as the letter presents it, reconciles the glossary above with the letter, records one separately checked prerequisite source for spacetime causal relations, and describes one candidate construction for the maintainer. It does not prove anything, assign a claim class under the research methodology, select a construction, activate RCDS-004 or create an investigation record. RCDS-004 remains **Planned**. The glossary, tables and checklists above are left as written, including the statement in *Candidate literature preparation* that no paper had been checked when they were drafted; where this section refines them, it says so. Construction selection and activation belong to [issue #183](https://github.com/cdcavell/RCDS/issues/183).

### How the source was read, and what is unchecked

- **Copy read.** The maintainer supplied the publisher's PDF of the article on 2026-12-19 (4 pages, 184,464 bytes, SHA-256 `597e072bade99a2a88d019d275b3374fcbd95b3d16d7c5d7f9cec18c712a2614`; embedded metadata: title *Space-time as a causal set*, the four authors, DOI `10.1103/PhysRevLett.59.521`, "Copyright (c) 1987 the American Physical Society", created 2011-04-06). It is a scan of the printed letter with a machine-generated text layer. The PDF is not redistributed by this repository.
- **Access before that.** The audit environment could not reach the article page or Crossref at first, and no legitimate open copy was found (the letter predates arXiv). After the maintainer allowed `journals.aps.org` and `api.crossref.org`, the [Crossref record](https://api.crossref.org/works/10.1103/PhysRevLett.59.521) was read; the APS article page answered HTTP 403 to automated access, and that refusal was not worked around. Later reviews and papers that paraphrase the letter were not used.
- **Text layer is unreliable for symbols.** The machine text renders the order symbol as `&`, drops set braces and garbles several formulas. Every formula and symbol recorded below was therefore read from page images rendered at 200 or 400 dpi: p. 521, right column; p. 522, left column (paragraphs "We thus arrive", "What recommends this idea" and the last paragraph) and right column (first three paragraphs and the *faithful* paragraph); p. 524 footnotes 9 and 10. Other passages were read in the text layer and are paraphrased without symbols.
- **Locator scheme.** Printed page (521–524), column (left or right) and paragraph, identified by its opening words; footnotes by number. The letter has no numbered sections, definitions, theorems or displayed equations apart from the action expansion on p. 523.
- **Status of every BLMS locator below:** *AI-checked against the maintainer-supplied PDF as described; locators and symbol readings confirmed by the maintainer on 2026-12-19 ([PR 189 comment](https://github.com/cdcavell/RCDS/pull/189#issuecomment-7873200565)).* That confirmation covers placement and the symbol readings, not the correctness of the paraphrases or classifications. Nothing is quoted except where a phrase is marked with quotation marks; everything else is a careful paraphrase. Neither this reading nor a later maintainer locator check is independent mathematical review.

### Publication metadata

| Item | Value | How obtained | Check status |
| --- | --- | --- | --- |
| Authors | Luca Bombelli, Joohan Lee, David Meyer, Rafael D. Sorkin, in that order | Printed letter p. 521; Crossref; PDF metadata | Agrees with the repository bibliography |
| Affiliations | Bombelli and Lee: (1) Department of Physics, Syracuse University; Meyer: (2) Department of Mathematics, Syracuse University; Sorkin: (1) and (3) Institute for Advanced Study, Princeton | Printed letter p. 521, read on page screenshots the maintainer supplied on 2026-12-19 | Checked on the page image |
| Title | *Space-Time as a Causal Set* in the printed heading; *Space-time as a causal set* in Crossref and the PDF metadata | Printed letter p. 521; Crossref | Agrees with the bibliography |
| Journal | Physical Review Letters (American Physical Society), volume 59, number 5, pages 521–524 | Printed running heads and page numbers; Crossref | Agrees with the bibliography |
| Dates | Received 8 April 1987; issue dated 3 August 1987 | Printed letter p. 521 and running heads; Crossref online date 1987-08-03 | Checked |
| DOI | [10.1103/PhysRevLett.59.521](https://doi.org/10.1103/PhysRevLett.59.521) | Crossref; PDF metadata | Agrees with the bibliography |
| Errata, comments, replies | No correction registered: the Crossref record has no update or relation entries, and a Crossref query for works that update this DOI returned none on 2026-12-19. None listed on the INIS or Scilit records. | Crossref `filter=updates:` query; INIS; Scilit | **Resolved for errata; one comment found.** The maintainer read the APS article page's *Comments & Replies* section in a browser on 2026-12-19 (screenshots in the project thread) and found no erratum and no reply, and one comment: Cristopher Moore, *Comment on "Space-time as a causal set"*, Physical Review Letters 60 (7), 655 (15 February 1988), DOI [10.1103/PhysRevLett.60.655](https://doi.org/10.1103/PhysRevLett.60.655), metadata checked in Crossref (no registered correction). **Located, not accessible:** the maintainer reported on 2026-12-19 that the comment's text could not be opened, so it has not been read. The OSTI record (OSTI ID 5402195; maintainer's browser screenshot) gives Moore's affiliation as Department of Physics, Cornell University, and an abstract that only identifies the item as a comment on the letter, with no summary of its content; its content and any bearing on the items below are unknown. |
| Version differences | Only the version of record is known; no preprint or other version was located | Searches on 2026-12-19 | No comparison possible |

**Locator authority:** the published version of record, by printed page, column and paragraph, as read in the maintainer-supplied PDF identified above. The maintainer confirmed the locators and symbol readings on 2026-12-19, as recorded above; that confirmation does not extend to the paraphrases or classifications.

### What the letter says, by item

Classifications follow the letter's own framing (for example *propose*, *by definition*, *we can expect*, *sketch an argument*, *speculate*). They are not research-methodology claim classes.

| Item | Paraphrase | Locator | As presented | Evidence type |
| --- | --- | --- | --- | --- |
| Main proposal | Space-time at the smallest scales is a causal set: a locally finite set with a partial order corresponding to the macroscopic past–future relation. | Abstract, p. 521 | Proposal | Careful paraphrase |
| Causal structure of a space-time | The relation $P$ saying which events lie to the future of which. Ordinarily regarded as derived from the light cones of the metric. Not further defined; no choice between chronological and causal relation is made at this point. | p. 521, right column, paragraph "The beginning of an answer" | Informal description | Careful paraphrase |
| Order determines most of the geometry | For a space-time with "suitable smoothness and causality conditions" and dimension greater than 2, $P$ determines the topology, the differentiable structure and the conformal metric, but not the conformal factor (volume). The conditions are not stated in the letter. | Same paragraph, continuing to p. 522 left column top; footnote 4 (Hawking, King and McCarthy 1976; Malament 1977; Kronheimer and Penrose 1967) | Known result **cited**, not proved in the letter | Careful paraphrase; exact hypotheses need the cited sources |
| Volume by counting | If a finite volume contains finitely many elements, volume can be measured by counting them; "volume is number". | p. 522, left column, paragraphs "There seems to be no way" and "We thus arrive" | Postulate ("If instead we postulate") and interpretation | Careful paraphrase |
| Lorentzian signature | Only Lorentzian signature has the two-napped light cones from which the continuum's causal order is derived. | p. 522, left column, paragraph "What recommends this idea" | Heuristic argument | Careful paraphrase |
| Partial order | A set $C$ with a relation written $<$ that is transitive ($x<y<z$ implies $x<z$) and "noncircular" ($x<y<x$ with $x\ne y$ is excluded; glossed as no closed timelike curves). The letter adds that it is customary to adopt $x<x$, in which case the ordering is called reflexive. | p. 522, left column, last paragraph "Before proceeding further" | Definition | Careful paraphrase; symbols checked on the page image |
| Alexandroff set and local finiteness | $A(x,y)$ is the set of $z$ with $x<z<y$, described as the intersection of the future of $x$ with the past of $y$. A partial ordering is *locally finite* if every $A(x,y)$ has finitely many elements. | Same paragraph | Definition | Careful paraphrase; symbols checked |
| Causal set | By definition, a locally finite, partially ordered set. | p. 522, right column, first sentence | Definition | Careful paraphrase |
| Comparison setting | A manifold $M$ with a time-oriented Lorentzian metric free of closed timelike or null curves, and an embedding $f:C\to M$. | p. 522, right column, paragraph "Let us now take up" | Setting for the following conditions | Careful paraphrase |
| Faithful embedding | An embedding satisfying three conditions: (1) $f(x)\in J^-(f(y))$ if and only if $x<y$, where $J^-(p)$ is the causal past of $p$ in $M$; (2) the embedded points are distributed uniformly with unit density; (3) the length scale over which the geometry varies appreciably is everywhere much greater than the mean spacing of embedded points. | Same paragraph, and paragraph "Let us call an embedding" (p. 522, right column) | Definition by name, but conditions (2) and (3) are informal | Careful paraphrase; condition (1) checked on the image |
| Uniform distribution | "Roughly": every Alexandroff neighbourhood in the manifold contains a number of points equal to its volume, within Poisson-type fluctuations expected from a random sprinkling. The neighbourhood is **printed as $J^-(p)\cap J^+(p)$**, with the same point twice; this looks like a misprint for two points, but it is recorded as printed. The APS online reference list renders footnote 9 the same way, and no erratum is listed (maintainer's browser check, 2026-12-19). | Footnote 9, p. 524 | Informal; the letter says the notion "can be slightly tricky to define" | Checked on the image; correction not assumed |
| Role of condition (3) | Without (3), density alone does not fix the metric, since a conformal factor can always be chosen to give unit density; the letter adds that (1) and (2) alone plausibly fix the geometry up to small-scale variations. | Footnote 10, p. 524 | Remark, then a plausibility claim | Careful paraphrase |
| Natural units and Planck density | Unit density assumes natural units; on dimensional grounds the number of elements per unit volume is expected near the Planck density. | p. 522, right column, paragraph "In specifying in condition (2)" | Heuristic estimate | Careful paraphrase |
| Existence and essential uniqueness | A space-time admitting a faithful embedding need not exist (and "probably almost never" does); if one exists it is expected to be essentially unique: two faithful embeddings should be related by a $C$-preserving diffeomorphism that is an approximate isometry. A precise formulation and proof are not given. | p. 522, right column, paragraph "Let us call an embedding" | **Conjecture** ("we can expect") | Careful paraphrase; symbols checked |
| Dimension is the same for all faithful embeddings | An argument is sketched using small Alexandroff neighbourhoods that are approximately flat, and a claim that, "with great likelihood", some such neighbourhood cannot be embedded in fewer dimensions. Proofs are deferred to a paper "to be published" (footnote 8). | p. 522, right column, paragraph "As a start in proving" to p. 523, left column, first paragraph | **Sketched argument**, not a proof | Careful paraphrase |
| Sprinkling picture | Seen from the continuum, a faithfully embedded causal set resembles a random lattice obtained by sprinkling points; the continuum approximates the causal set, not conversely. | p. 523, left column, paragraph "From the point of view" | Heuristic picture | Careful paraphrase |
| Coarse graining | A subset of $C$ with the restricted order; to be "representative", for example its elements selected at random with probability $p$, preserving features of volume scale larger than $1/p$. A causal set not faithfully embeddable might become so after coarse graining. | p. 523, left column, paragraph "Although we have so far" | Definition (subset with restricted order) plus informal representativeness condition and a possibility | Careful paraphrase |
| Scale-dependent dimension | The effective dimension, and other topological features, may vary with the degree of coarse graining. | p. 523, left column, paragraph "We see, then" to right column top | Illustration and speculation | Careful paraphrase |
| Kinematics versus dynamics | The letter separates its "stage 2" (kinematic) discussion from a "stage 3" dynamical question and says no further conclusions can be drawn at the kinematic level. | p. 523, right column, paragraph "If a causal set really does underlie" | Framing | Careful paraphrase |
| Dynamics | Assuming an amplitude for every causal set that is approximately multiplicative over regions, the effective action in the continuum would be an integral of a local scalar, expanded as constant plus curvature plus higher terms, giving general relativity with a cosmological term at low order. A specific amplitude is promised elsewhere. | p. 523, right column, paragraph "To suggest an answer" (expansion displayed there) to p. 524, left column | **Speculation** (the abstract says "speculate briefly") | Careful paraphrase |

No other mathematical definitions or results were found in the letter.

### Reconciliation with the planning draft

Discrepancies are preserved, not normalized.

| Term | Planning draft | BLMS (1987) | Disposition |
| --- | --- | --- | --- |
| Strict versus non-strict order | $<$ names a strict (irreflexive) order; $\le$ a non-strict one; translation conventions proposed | The letter's single symbol is $<$. After defining transitivity and noncircularity, it says that it is customary to add $x<x$ and call the ordering reflexive (p. 522, left column); it introduces no separate strict relation. | **Discrepancy in notation.** This audit uses the reflexive convention stated by the letter when reconciling its later formulas. A later record must declare its convention and translate the letter's $<$ to the draft's $\le$ explicitly if it makes the same choice. |
| Antisymmetry | Part of *partial order* | Stated as noncircularity: $x<y<x$ with $x\ne y$ excluded. | Agrees in content (mathematical inference: this is antisymmetry); the letter's gloss "no closed timelike curves" is an interpretation |
| Interval convention | Closed interval $[x,z]$ in $\le$, defined only for $x\le z$ | $A(x,y)$ is the set of $z$ with $x<z<y$, defined for every pair, with no restriction that $x<y$ | Under the reflexive convention stated by the letter, it is the closed interval (inference). For unrelated $x,y$ it is empty by transitivity (inference). The letter does not discuss the strict-order version. |
| Local finiteness | Reading aid: every interval with comparable endpoints is finite | Every Alexandroff set is finite | Agrees with the reading aid, by the two inferences above. Nothing about total cardinality, dimension or bounds is stated; the draft's warnings stand. |
| Causal set | Source-dependent | Locally finite partially ordered set (p. 522, right column) | **Located.** It is a purely order-theoretic definition; its causal meaning rests on the interpretation in the abstract and on p. 521 (bridge B2), which is not part of the definition. |
| Causal order | Source-dependent | Used for the relation $P$ of a space-time, derived from light cones (p. 521), and for the order of a causal set (abstract); not defined as a separate mathematical notion | Located only as usage; no criterion beyond the definition of a causal set |
| Continuum spacetime | Source-dependent | A manifold with a time-oriented Lorentzian metric free of closed timelike or null curves (p. 522, right column); smoothness, connectedness and dimension not stated; signature written $(-++\dots+)$, without a fixed dimension, on p. 522, left column, paragraph "What recommends this idea" | Partly located; the prerequisite source below supplies definitions |
| Spacetime causal relation | Source-dependent | Causal past $J^-(p)$, not defined further (p. 522, right column) | Uses the standard causal relation; see the prerequisite source |
| Faithful embedding | Source-dependent | Three conditions; only (1) is precise (p. 522, right column; footnotes 9, 10) | **Located, but not a mathematical definition as a whole.** Injectivity is not stated; it follows from condition (1) and the noncircularity of $C$ when $J^-$ is antisymmetric on $M$ (mathematical inference, using the prerequisite below). |
| Approximation of a continuum | Deferred | Defined only through faithful embedding and coarse graining, both partly informal | Remains deferred; no precise notion is available from the letter |
| Geometric quantity | Source-dependent | Volume as number of elements (postulate); dimension of a faithful embedding; topology, differentiable structure and conformal metric recovered from $P$ (cited result) | Located as statements of different status; none is a proved correspondence in the letter |
| Physical observable | Source-dependent | No measurement prescription. The Planck-density figure is a dimensional estimate. | No observable is defined |
| Kinematics and dynamics | Deferred | Explicitly separated (p. 523); dynamics is speculation with an assumed amplitude | Agrees with the draft's separation; the dynamics is not a result |

### Prerequisite sources

**Checked: spacetime causal relations.** E. Minguzzi and M. Sánchez, *The causal hierarchy of spacetimes*, [arXiv:gr-qc/0609119](https://arxiv.org/abs/gr-qc/0609119) v3 (24 April 2008, 63 pages), downloaded from arxiv.org on 2026-12-19 (SHA-256 `0f8f2f6897c913f870f9a2c4b1a39c44881f7b9f5fde24e1e142298bae96bfe7`). Its arXiv journal reference is H. Baum and D. Alekseevsky (eds.), *Recent developments in pseudo-Riemannian geometry*, ESI Lectures in Mathematics and Physics, European Mathematical Society, 2008, pp. 299–358; the arXiv comment says v3 matches the version to be published. The published volume was not read, so **page locators below are printed pages of arXiv v3** (the printed page equals the PDF page index; checked on pp. 8, 21 and 43) and do not transfer to the book's pages. Status of each row: *AI-checked in the extracted text of arXiv v3; locators confirmed by the maintainer on 2026-12-19 against a byte-identical copy ([PR 189 comment](https://github.com/cdcavell/RCDS/pull/189#issuecomment-7873255225)).* The confirmation covers locators, not the paraphrases or the inferences marked as such.

| Item | What the source says (paraphrase) | Locator (arXiv v3) | As presented | Evidence type |
| --- | --- | --- | --- | --- |
| Lorentzian manifold | Smooth manifold of dimension at least 2 with a non-degenerate metric of signature $(-,+,\dots,+)$; smooth means $C^{r}$ with $r$ from 3 to $\infty$; Hausdorff and paracompact assumed | Definition 2.1, p. 3 | Definition | Careful paraphrase |
| Spacetime | A time-oriented, connected Lorentzian manifold; its points are called events | Definition 2.5, p. 5 | Definition | Careful paraphrase |
| Chronological, strict causal, causal relations | $p\ll q$, $p<q$, $p\le q$ if there is a future-directed timelike, causal, or causal-or-constant curve from $p$ to $q$; as subsets of $M\times M$, $I^+$ and $J^+$ | §2.3, p. 7 | Definition | Careful paraphrase |
| Reflexivity of $\le$ | Built into the definition by allowing constant curves | §2.3, p. 7 | Definition | Mathematical inference from the definition |
| Transitivity | $\ll$ and $\le$ are transitive, by joining curves | p. 8 | Stated as obvious | Careful paraphrase |
| Local characterization | In a convex neighbourhood $U$, causal relation in $U$ is given by the future-pointing causal character of $\exp_p^{-1}q$; $J^+$ is closed in $U\times U$ | Proposition 2.10, p. 8 | Result (cited from O'Neill) | Careful paraphrase |
| Closure is not transitive in general | The closure of $J^+$ in $M\times M$ need not be a transitive relation | Remark 2.20, p. 11 | Remark | Careful paraphrase |
| Chronological spacetime | Equivalently: no timelike loop; $\ll$ irreflexive | Definition 3.5, p. 21 | Definition | Careful paraphrase |
| Causal spacetime | Equivalently: no causal loop; $<$ irreflexive | Definition 3.7, p. 21 | Definition | Careful paraphrase |
| Antisymmetry of $\le$ | **Not stated** in the source (no occurrence of *antisymmetric*). In a causal spacetime, $p\le q\le p$ with $p\ne q$ would join two non-constant causal curves into a causal loop, so $\le$ is antisymmetric there | Uses Definition 3.7 and p. 8 | — | **Mathematical inference**, pending human check |
| Causally simple | Causal, with $J^+(p)$ and $J^-(p)$ closed for every $p$ | Definition 3.63, p. 40 | Definition | Careful paraphrase |
| Globally hyperbolic | Causal, with $J^+(p)\cap J^-(q)$ compact for all $p,q$ | Definition 3.70, p. 42 | Definition | Careful paraphrase |

**Matching the letter's setting.** The letter's "free of closed timelike or null curves" corresponds to the causal condition of Definition 3.7 (a mathematical inference from the wording, not a source identification). Under it, the causal relation $\le$ is reflexive (definition), transitive (p. 8) and antisymmetric (inference above), so condition (1) of a faithful embedding compares the letter's reflexive $<$ with a relation that has the same order properties. The letter itself does not state these properties of $J^-$. Compactness of causal intervals is not implied by the causal condition; it is part of global hyperbolicity (Definition 3.70), which the letter does not assume.

**Not checked, needed only for some targets.**

- The order-determines-geometry statement (p. 521) rests on Hawking, King and McCarthy (1976) and Malament (1977), with Kronheimer and Penrose (1967) as background (footnote 4). Their exact hypotheses (the letter's "suitable smoothness and causality conditions") are not recorded here; they would need those sources.
- Minkowski space's causal relation as a coordinate cone condition: obtainable from Proposition 2.10 above only by an inference (Minkowski space as a single convex neighbourhood); a checked statement would be needed for any computation in coordinates.
- Poisson sprinkling (footnote 9): no definition in the letter; a probability source would be needed.
- Order theory: no checked source was read. The letter's own definitions above now fix the causal-set conventions; the remaining local order candidates in the glossary stay local.

### Candidate construction for possible reproduction

At most one candidate is identified. **It is not selected**; selection belongs to issue #183.

**K1. Causal relations induced by an embedding, on finite point sets (condition (1) only).** Source: the faithful-embedding paragraph, p. 522, right column, and the causal-set definition, p. 522.

- *Input:* a finite set $F$ of events in a specified causal spacetime, for example $1+1$ dimensional Minkowski space with rational coordinates.
- *Construction:* the relation on $F$ defined by $x<y$ if and only if $x\in J^-(y)$, which is condition (1) with $f$ the inclusion.
- *Output and checks:* that this relation is reflexive, transitive and noncircular, that every Alexandroff set is finite, so that $F$ is a causal set in the letter's sense, and that the inclusion satisfies condition (1) by construction; exact checking is possible in rational arithmetic.
- *Equivalence:* order isomorphism of finite posets.
- *Acceptance criterion:* all checks hold for every input in a declared finite family, with proofs, plus failure controls (for example a non-causal relation or an interval that is not finite in an infinite example).
- *Hypotheses to record:* the causal condition on the spacetime and a checked coordinate description of $J^-$ for Minkowski space (see the unchecked prerequisites above).
- *Why suitable:* it uses only the letter's precise definitions and its only precise embedding condition, is finite and has a clear criterion.
- *Limits:* it does **not** reproduce faithfulness, since conditions (2) and (3) and footnote 9 are informal (and footnote 9 carries an apparent misprint). It establishes nothing about approximation, uniqueness, dimension, volume or physics, and it is close to a direct consequence of definitions. A reviewer may judge it too slight to count as a reproduction; the issue's rule that definitions alone do not count applies to that judgement.

**Rejected or unsuitable candidates, retained as findings.**

- *Essential uniqueness of faithful embeddings:* stated as a conjecture without a precise formulation (p. 522). Not reproducible from the letter.
- *Invariance of dimension across faithful embeddings:* only a sketched, probabilistic argument with proofs deferred (pp. 522–523). Would need the later paper and a precise notion of faithfulness.
- *Recovery of topology, differentiable structure and conformal metric from the order:* a cited result (footnote 4) whose hypotheses are not in the letter. A legitimate target only with the cited sources checked; outside this issue's scope.
- *Volume as number, Planck-density estimate:* postulate and heuristic, not results.
- *Coarse graining by random selection:* the order part (a subset with the restricted order) is a definition; "representative" is informal and probabilistic.
- *Dynamics and the action expansion:* speculation.
- *Constructions from later causal-set literature* (sprinkling theorems, dimension estimators): not the registered target.

### Blockers, open items and how to discharge them

1. **Maintainer verification of the BLMS locators.** Done: confirmed by the maintainer on 2026-12-19 ([PR 189 comment](https://github.com/cdcavell/RCDS/pull/189#issuecomment-7873200565)), covering locators and symbol readings only. The Minguzzi and Sánchez locators were confirmed the same day ([PR 189 comment](https://github.com/cdcavell/RCDS/pull/189#issuecomment-7873255225)).
2. **Comments and errata.** Done for errata: Crossref shows no registered correction, and the APS article page (read by the maintainer in a browser) lists no erratum or reply. It lists one comment, Moore (1988): **located, not accessible** (maintainer, 2026-12-19), so unread. If it becomes accessible, read it before #183 relies on any item it might address; until then this is recorded as a limitation, not resolved.
3. **Footnote 9 misprint.** As printed, the neighbourhood is $J^-(p)\cap J^+(p)$. No erratum exists, and the APS online text has the same reading. Whether Moore (1988) addresses it is unknown. No correction is assumed.
4. **Antisymmetry inference.** That $\le$ is antisymmetric in a causal spacetime needs a checked source statement or human review.
5. **Minkowski cone condition.** Needed in checked form if K1 is selected with coordinates.
6. **Cited prerequisites** (Hawking–King–McCarthy, Malament, Kronheimer–Penrose) are needed only if the order-determines-geometry statement is used.

### Effect on the issue #182 acceptance criteria

- Every source-dependent definition and the candidate target now have a locator in the letter or in the checked prerequisite source, or an explicit open item. The letter's locators and the prerequisite locators were confirmed by the maintainer.
- The tables distinguish careful paraphrase, symbols checked on the page image, local convention, mathematical inference and the letter's interpretations; physical interpretation is attributed to the letter and not adopted.
- A maintainer can verify the locator authority (the supplied PDF, identified by checksum) and the candidate K1. Closing #182 and selecting a target are the maintainer's decisions.

## Maintainer disposition (2026-12-19)

Under [issue #183](https://github.com/cdcavell/RCDS/issues/183), the maintainer (Christopher D. Cavell) selected candidate **K1** (causal relations induced on finite point sets, condition (1) only) on 2026-12-19 and requested activation; recording that no target fits and keeping RCDS-004 Planned, and keeping it Planned while revising the scope towards the cited order-determines-geometry results, were the other options offered. The selected target, conventions C-1 to C-5, proof obligations E1–E6, the bridge mapping, the outcome definitions and lookups L1–L4 are set out in the [RCDS-004 investigation record](investigations/RCDS-004.md), which governs from the merge of the activation pull request. Open items 3 to 6 of the audit above are carried there: footnote 9 is not used by K1, the antisymmetry inference becomes obligation E3 (L4), the Minkowski cone condition is lookup L1, and the footnote 4 prerequisites are excluded. The unread comment by Moore (1988) is lookup L3. The glossary, checklists and audit above are unchanged.

## Attribution and review status

Drafted on 2026-12-14 with AI assistance (**Anthropic Claude**) at Christopher D. Cavell's request, following the scope of issue #60 (original issue drafted by Microsoft 365 Copilot). The initial draft was committed on `issue_60_work` at `fef67940b593e9c3b59e6d499a3e4dc4907822d5`; its history remains available in Git. The research register, agent guidelines, methodology, attribution policy, bibliography and the RCDS-001, RCDS-003 and RCDS-006 planning drafts were used as scope and terminology references. The RCDS-005 record was consulted for its active status, its D5 orders, its provisional draft conclusions (including the statement that the coordinatewise order is not a causal order) and the open independent review (issue #21); no result is imported. The order-theoretic definitions are proposed local candidates, not verified quotations; primary literature was not checked. The maintainer retains responsibility for review, acceptance, corrections and any later activation, in accordance with the [attribution policy](attribution-policy.md#ai-assisted-work-and-corrections).

**Initial draft review status (as recorded in the base commit):** reviewed by the maintainer (Christopher D. Cavell); not independently reviewed by an external source.

**Revision (2026-12-14):** revised with assistance from **OpenAI ChatGPT** at the maintainer's request. This revision narrows candidate order definitions, separates geometric quantities from physical observables, clarifies the conditional discrete-model bridge, and bounds the future reproduction-selection rule. It relies on issue #60 and the repository's existing planning draft and policies; no primary literature was checked and no research claim or status was changed.

**Revision review status:** reviewed by the maintainer (Christopher D. Cavell); not independently reviewed by an external source. The initial draft's review does not automatically extend to this revision.

**Revision (2026-12-15):** updated with AI assistance (**OpenAI Codex**) at the maintainer's request after the programme gate changed. RCDS-004 remains deferred; the accepted RCDS-005 comparison adds no RCDS-004 connection, and any later dependency must cite exact statements and carry their review status. No source was checked and no finding or status changed.

**Revision (2026-12-19):** added the [issue #182 primary-source audit](#issue-182-primary-source-audit-2026-12-19) with AI assistance (**Anthropic Claude**) at the maintainer's request. The letter was read in a publisher PDF supplied by the maintainer, with formulas checked on rendered page images; locators are by page, column and paragraph and were confirmed by the maintainer on 2026-12-19 (locators and symbol readings only; [PR 189 comment](https://github.com/cdcavell/RCDS/pull/189#issuecomment-7873200565)). Publication metadata was checked against Crossref (no registered correction), and one prerequisite source on spacetime causal relations (Minguzzi and Sánchez, arXiv v3) was checked in extracted text; its locators were also confirmed by the maintainer. One candidate construction (K1, causal relations induced on finite point sets) is identified, not selected. RCDS-004 remains Planned, and no finding, claim class or status changed. Not independently reviewed.

**Revision (2026-12-19, issue #183):** added the historical-status note and the [maintainer disposition](#maintainer-disposition-2026-12-19) with AI assistance (**Anthropic Claude**) at the maintainer's request, after the maintainer selected candidate K1. The audit, glossary and checklists are unchanged; the investigation record governs the selected target. Not independently reviewed.
