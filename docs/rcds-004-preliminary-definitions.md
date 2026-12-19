# RCDS-004: Preliminary order and spacetime terminology (planning only)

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

This section records the primary-source audit under [issue #182](https://github.com/cdcavell/RCDS/issues/182). It is a **preparation record**. Its main finding is a **blocker**: the full text of the registered reading target, Bombelli, Lee, Meyer and Sorkin (1987), could not be opened from the environment used for this audit, so **no locator, axiom, convention or candidate construction is taken from that source here**. The section records the publication metadata that could be checked, how the source was searched for, a separately checked prerequisite source on spacetime causal relations, the reconciliation status of each term that issue #182 lists, and what remains open. It does not prove anything, assign a claim class, select a construction, activate RCDS-004 or create an investigation record. RCDS-004 remains **Planned**. The glossary, tables and checklists above are left as written. Construction selection and activation belong to [issue #183](https://github.com/cdcavell/RCDS/issues/183).

### How the source was searched for, and what is unchecked

- **Publisher full text not read.** At first the publisher's article page (`journals.aps.org`) and the Crossref API (`api.crossref.org`) were refused by the audit environment's network policy. After the maintainer allowed both hosts on 2026-12-19, the [Crossref record](https://api.crossref.org/works/10.1103/PhysRevLett.59.521) was read, but the APS article page itself answered HTTP 403 (the site's own refusal of automated access), and that refusal was not worked around. The DOI landing page was otherwise read only through an automated web-fetch tool, which returned a summary, not the page text. Crossref lists the APS default licence for the version of record, not an open licence; no free-to-read version was established.
- **No legitimate open copy located.** Web searches on 2026-12-19 for the title, authors and citation found the APS abstract page, an INIS record (IAEA), a Scilit record and many later papers that cite the letter, but no authors' copy, preprint or other freely accessible version of the 1987 text. An Internet Archive full-text search for "causal set" with "Bombelli" returned only four later arXiv papers. The letter predates arXiv. Later reviews and papers that paraphrase it were **not** used as substitutes: a paraphrase is not a locator, and the [planning draft](#causal-and-spacetime-vocabulary) forbids reconstructing the definition from secondary memory.
- **Abstract only through automated extraction.** The INIS record's abstract was read through the same automated web-fetch tool. Its returned fragments say that the authors propose that space-time at the smallest scales is a causal set, described as a locally finite set of elements endowed with a partial order, and that an appropriate action could reproduce general relativity in the classical limit. These fragments are **unchecked** (automated extraction of an abstract, not the article) and are recorded only to fix search terms. They do not settle the strict or non-strict convention, the interval convention or the exact local finiteness condition, and they are not locators.
- **Status of every BLMS item below:** *not read; unresolved blocker.* Nothing about the letter's content is claimed beyond the unchecked abstract fragments above.

### Publication metadata

| Item | Value | How obtained | Check status |
| --- | --- | --- | --- |
| Authors | Luca Bombelli, Joohan Lee, David Meyer, Rafael D. Sorkin, in that order | [Crossref record](https://api.crossref.org/works/10.1103/PhysRevLett.59.521), read 2026-12-19; [Scilit record](https://scilit.com/publications/484d58b5d9f9e219753712f6aad72fbe) agrees | Agrees with the repository bibliography |
| Affiliation | Department of Physics, Syracuse University, Syracuse, New York 13244 | [INIS record](https://inis.iaea.org/records/384jt-wvb41), automated fetch | Secondary index |
| Title | *Space-time as a causal set* (sentence case in Crossref, INIS and Scilit; the bibliography uses title case) | Crossref; INIS; Scilit | Agrees apart from capitalization |
| Journal | Physical Review Letters (American Physical Society), volume 59, issue 5, pages 521–524 (ISSN 0031-9007, CODEN PRLTA) | Crossref; INIS; Scilit | Agrees with the bibliography |
| Dates | Received 8 April 1987; published 3 August 1987 | Received: APS abstract page via automated fetch only. Published: Crossref (online date), INIS and Scilit | Received date unchecked |
| DOI | [10.1103/PhysRevLett.59.521](https://doi.org/10.1103/PhysRevLett.59.521) | Crossref; INIS; Scilit | Agrees with the bibliography |
| PubMed identifier | 10035795 | Scilit only | Not checked against PubMed |
| Errata, comments, replies | No correction registered: the Crossref record has no update or relation entries, and a Crossref query for works that update this DOI returned none on 2026-12-19. None listed on INIS or Scilit. | Crossref `filter=updates:` query; INIS; Scilit | **Partly resolved.** Errata not registered with Crossref would not show, and published comments or replies are not checked, because the APS article page (which lists them) refused automated access. |
| Version differences | Only the version of record is known. No preprint or other version was located. | Searches above | No comparison possible |

**Locator authority:** proposed as the published version of record in *Physical Review Letters* (the letter's own page numbers 521–524, with column and paragraph or equation numbers within a page). This is a proposal only: no locator has been taken from it, and the maintainer should confirm it once a legitimate copy is available.

### Reconciliation with the planning draft

Every term that issue #182 asks to reconcile is listed. "Blocked" means the source could not be read; the planning draft's local candidates stay local, and no discrepancy or agreement with BLMS is claimed.

| Term | Planning-draft status | BLMS (1987) | Prerequisite source | Disposition |
| --- | --- | --- | --- | --- |
| Strict versus non-strict order | Local candidate; translation conventions proposed | Blocked | For spacetimes, see the prerequisite table: the source defines both $<$ and $\le$ | Unresolved for BLMS |
| Interval convention | Local candidate (closed intervals in $\le$) | Blocked | Not checked | Unresolved |
| Local finiteness | Source-dependent | Blocked; the unchecked abstract uses the phrase *locally finite* without a definition | Not applicable (continuum spacetimes) | Unresolved; the reading aid in the glossary is not confirmed |
| Causal set (axioms) | Source-dependent | Blocked | — | Unresolved |
| Causal order | Source-dependent | Blocked | — | Unresolved |
| Continuum spacetime | Source-dependent | Blocked | Checked: Minguzzi and Sánchez, Definitions 2.1 and 2.5 | Prerequisite definition located; BLMS's own convention unresolved |
| Spacetime causal relation | Source-dependent | Blocked | Checked: Minguzzi and Sánchez, §2.3 | Prerequisite definition and order properties located; see below |
| Faithful embedding | Source-dependent | Blocked | — | Unresolved |
| Approximation of a continuum | Deferred | Blocked; the unchecked abstract mentions approximation by a Lorentzian manifold without a definition | — | Unresolved |
| Geometric quantity | Source-dependent | Blocked | — | Unresolved |
| Physical observable | Source-dependent | Blocked | — | Unresolved |
| Kinematics and dynamics | Deferred | Blocked; the unchecked abstract mentions an action and a classical limit | — | Unresolved; whether the letter's dynamics is a result, a proposal or a speculation is not known |

### Prerequisite source: causal relations of a spacetime

One separately checked prerequisite source was read for the spacetime side, because it is openly available and states its conventions with minimal hypotheses: E. Minguzzi and M. Sánchez, *The causal hierarchy of spacetimes*, [arXiv:gr-qc/0609119](https://arxiv.org/abs/gr-qc/0609119) v3 (24 April 2008, 63 pages), downloaded from arxiv.org on 2026-12-19 (SHA-256 `0f8f2f6897c913f870f9a2c4b1a39c44881f7b9f5fde24e1e142298bae96bfe7`). Its arXiv journal reference is H. Baum and D. Alekseevsky (eds.), *Recent developments in pseudo-Riemannian geometry*, ESI Lectures in Mathematics and Physics, European Mathematical Society, 2008, pp. 299–358; the arXiv comment says v3 matches the version to be published. The published volume was not read, so **page locators below are printed pages of arXiv v3** (the printed page equals the PDF page index; checked on pp. 8, 21 and 43) and do not transfer to the book's pages. Status of each row: *AI-checked in the extracted text of arXiv v3; maintainer verification pending.* Nothing is quoted; statements are paraphrased.

| Item | What the source says (paraphrase) | Locator (arXiv v3) | Classification as presented | Evidence type |
| --- | --- | --- | --- | --- |
| Lorentzian manifold | Smooth manifold of dimension at least 2 with a non-degenerate metric of signature $(-,+,\dots,+)$; smooth means $C^{r}$ with $r$ from 3 to $\infty$; Hausdorff and paracompact assumed | Definition 2.1, p. 3 | Definition | Careful paraphrase |
| Spacetime | A time-oriented, connected Lorentzian manifold; its points are called events | Definition 2.5, p. 5 | Definition | Careful paraphrase |
| Chronological, strict causal, causal relations | $p\ll q$, $p<q$, $p\le q$ if there is a future-directed timelike, causal, or causal-or-constant curve from $p$ to $q$; as subsets of $M\times M$, $I^+$ and $J^+$ | §2.3, p. 7 | Definition | Careful paraphrase |
| Reflexivity of $\le$ | Built into the definition by allowing constant curves | §2.3, p. 7 | Definition | Mathematical inference from the definition (not stated as a property) |
| Transitivity | $\ll$ and $\le$ are transitive, by joining curves | p. 8 | Stated as obvious | Careful paraphrase |
| Local topology | In a convex neighbourhood $U$, $J^+$ is closed in $U\times U$ and $J^+(p,U)$ is the closure of $I^+(p,U)$ in $U$ | Proposition 2.10, items 3 and 4, p. 8 | Result (cited from O'Neill) | Careful paraphrase |
| Closure is not transitive in general | The closure of $J^+$ in $M\times M$ need not be a transitive relation | Remark 2.20, p. 11 | Remark | Careful paraphrase |
| Chronological spacetime | Equivalently: no timelike loop; $\ll$ irreflexive | Definition 3.5, p. 21 | Definition | Careful paraphrase |
| Causal spacetime | Equivalently: no causal loop; $<$ irreflexive | Definition 3.7, p. 21 | Definition | Careful paraphrase |
| Antisymmetry of $\le$ | **Not stated** in the parts read (no occurrence of *antisymmetric*). In a causal spacetime, $p\le q\le p$ with $p\ne q$ would join two non-constant causal curves into a causal loop, so $\le$ is antisymmetric there | Uses Definition 3.7 and p. 8 | — | **Mathematical inference**, not a source statement; pending human check |
| Causally simple | Causal, with $J^+(p)$ and $J^-(p)$ closed for every $p$ | Definition 3.63, p. 40 | Definition | Careful paraphrase |
| Globally hyperbolic | Causal, with $J^+(p)\cap J^-(q)$ compact for all $p,q$ | Definition 3.70, p. 42 | Definition | Careful paraphrase |

**Hypotheses for the order properties used.** On the spacetime side, the draft's B4 comparisons would use $\le$ as a partial order and $<$ as a strict order. From the rows above: $\le$ is reflexive and transitive on every spacetime (definition and p. 8); antisymmetry of $\le$ and irreflexivity of $<$ need at least the **causal** condition (Definition 3.7), and antisymmetry is an inference, not a source statement. Whether, in a causal spacetime, $p<q$ holds exactly when $p\le q$ and $p\ne q$ (the planning draft's candidate translation) is also an inference from the definitions and Definition 3.7, not checked against a source. Compactness of causal intervals $J^+(p)\cap J^-(q)$ is not a consequence of being causal; it is part of global hyperbolicity (Definition 3.70). No spacetime class is selected, and whether BLMS assumes any of these conditions is unknown while the letter is unread.

**Order-theory prerequisite.** No checked order-theory source was read. The repository bibliography holds `birkhoff1948lattice`, but it was not consulted for this audit. The order-theoretic rows of the glossary therefore remain local candidates.

### Candidate construction for possible reproduction

**None identified.** Issue #182 asks for at most one manageable source-defined result or construction. Because the letter could not be read, no candidate can be taken from it, and none is supplied from memory or from later literature. **Disposition: unavailable**, pending access to the source. Rejected substitutes, retained as negative findings:

- **Constructions from later causal-set literature** (reviews, later papers on embeddings, sprinkling or dimension estimators). Rejected for this issue: they are not the registered target, and choosing one would substitute an unchecked target for the registered one.
- **A construction from the prerequisite source alone** (for example, an order-theoretic property of $J^+$ in a specified spacetime). Not proposed: it would be a spacetime-geometry reproduction, not a reading of the registered causal-set source, and would change RCDS-004's registered focus without a maintainer decision.

### Blockers, open items and how to discharge them

1. **Full text of BLMS (1987).** Discharged when a legitimate copy is available to the audit, for example a PDF the maintainer can access through a subscription or library and supplies, or permission for the audit environment to reach the publisher. Then: record the locator authority, the causal-set definition and its convention, local finiteness and interval conventions, any embedding, approximation or order-to-geometry statement, and the classification of each item exactly as the letter presents it.
2. **Comments and unregistered errata.** The Crossref check is done (no registered correction). Discharged by reading the APS article page, which lists linked errata and comments, for example in a browser by the maintainer.
3. **Antisymmetry inference.** The inference that $\le$ is antisymmetric in a causal spacetime needs either a checked source statement or human review.
4. **Order-theory source.** Needed only if the glossary's local order candidates are to be adopted with a citation.
5. **Candidate target.** Cannot be identified until item 1 is discharged. Issue #183 cannot proceed until then.

### Effect on the issue #182 acceptance criteria

- Every source-dependent definition now has either a checked prerequisite locator (continuum spacetime, spacetime causal relation) or an **explicit unresolved blocker** (all BLMS items). No candidate-target claim is made.
- The tables distinguish careful paraphrase, mathematical inference and the unchecked abstract fragments; no source text is quoted and no physical interpretation is offered.
- The locator authority is proposed, not established, and no candidate target exists, so the third criterion is **not met**. Issue #182 should stay open until blocker 1 is discharged.

## Attribution and review status

Drafted on 2026-12-14 with AI assistance (**Anthropic Claude**) at Christopher D. Cavell's request, following the scope of issue #60 (original issue drafted by Microsoft 365 Copilot). The initial draft was committed on `issue_60_work` at `fef67940b593e9c3b59e6d499a3e4dc4907822d5`; its history remains available in Git. The research register, agent guidelines, methodology, attribution policy, bibliography and the RCDS-001, RCDS-003 and RCDS-006 planning drafts were used as scope and terminology references. The RCDS-005 record was consulted for its active status, its D5 orders, its provisional draft conclusions (including the statement that the coordinatewise order is not a causal order) and the open independent review (issue #21); no result is imported. The order-theoretic definitions are proposed local candidates, not verified quotations; primary literature was not checked. The maintainer retains responsibility for review, acceptance, corrections and any later activation, in accordance with the [attribution policy](attribution-policy.md#ai-assisted-work-and-corrections).

**Initial draft review status (as recorded in the base commit):** reviewed by the maintainer (Christopher D. Cavell); not independently reviewed by an external source.

**Revision (2026-12-14):** revised with assistance from **OpenAI ChatGPT** at the maintainer's request. This revision narrows candidate order definitions, separates geometric quantities from physical observables, clarifies the conditional discrete-model bridge, and bounds the future reproduction-selection rule. It relies on issue #60 and the repository's existing planning draft and policies; no primary literature was checked and no research claim or status was changed.

**Revision review status:** reviewed by the maintainer (Christopher D. Cavell); not independently reviewed by an external source. The initial draft's review does not automatically extend to this revision.

**Revision (2026-12-15):** updated with AI assistance (**OpenAI Codex**) at the maintainer's request after the programme gate changed. RCDS-004 remains deferred; the accepted RCDS-005 comparison adds no RCDS-004 connection, and any later dependency must cite exact statements and carry their review status. No source was checked and no finding or status changed.

**Revision (2026-12-19):** added the [issue #182 primary-source audit](#issue-182-primary-source-audit-2026-12-19) with AI assistance (**Anthropic Claude**) at the maintainer's request. The full text of Bombelli et al. (1987) could not be opened, so no locator, convention or candidate construction is taken from it; this is recorded as a blocker. Publication metadata was checked against Crossref and secondary indexes (no registered correction), and one prerequisite source on spacetime causal relations (Minguzzi and Sánchez, arXiv v3) was checked in extracted text, pending maintainer verification. RCDS-004 remains Planned, and no finding, claim class or status changed. Not independently reviewed.
