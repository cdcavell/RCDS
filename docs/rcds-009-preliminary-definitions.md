# RCDS-009 — Intrinsic duality and emergent relational order

**Lifecycle: Planned, literature and definition audit only. Review: not independently reviewed.**

Parent [#235](https://github.com/cdcavell/RCDS/issues/235). This document is a planning record, not an authoritative investigation record.

## Proposal and scope history (2026-12-21)

- Original proposal: **Dual relational structures and emergent order** — could two mutually constraining structures, without a primitive temporal order, determine relational ordering?
- Maintainer refinement: one underlying structure with two aspects is now the principal hypothesis, **Intrinsic duality and emergent relational order**; externally coupled structures remain a comparison control.
- Maintainer polarity refinement: investigate possible opposing aspects within unity. Positive/negative, masculine/feminine and polar opposites are symbolic motivations, not signs, biological properties, charges, physical forces or axioms. No equivalence between these examples is assumed.

**Question (hypothesis only):** Can intrinsic polarity within one static underlying structure, together with admissible internal relational vantages, determine a non-cyclic order without assuming succession, time or a preferred direction? Any temporal interpretation is downstream and separate.

Tentative input vocabulary only: $D=(X,Y,R)$ with $R\subseteq X\times Y$; the carriers may represent roles or descriptions, not independent ontological entities. A second tentative lead is $P:U\to U$ on a declared carrier, possibly satisfying $P\circ P=\mathrm{id}_U$. Neither is selected. A named relation or distinguished side is supplied until its provenance is established. Complementary, dual, reciprocal/mutually constraining, opposing and exchange-symmetric are distinct possibilities. An unchanged structure with different accessible views is not a sequence of actual vantage changes.

The motivation follows the [RCDS-007 provisional mixed outcome](investigations/RCDS-007.md) (independent review [#204](https://github.com/cdcavell/RCDS/issues/204)) and [RCDS-008 Phase 0 C0 decision](rcds-008-preliminary-definitions.md#maintainer-decision-c0-no-suitable-target-issue-224) (literature and methodology review [#232](https://github.com/cdcavell/RCDS/issues/232)). C0 means no suitable target within that bounded audit, not impossibility. Neither record is altered or imported as an independently established result.

## Phase sequence and boundaries

| Stage | Scope |
| --- | --- |
| [#236](https://github.com/cdcavell/RCDS/issues/236) — 0A | Bounded source and definition audit |
| [#237](https://github.com/cdcavell/RCDS/issues/237) — 0B | Exact vocabulary and primitive ledger |
| [#238](https://github.com/cdcavell/RCDS/issues/238) — 0C | Order and chain audit |
| [#239](https://github.com/cdcavell/RCDS/issues/239) — 0D | Symmetry, choices and readings |
| [#240](https://github.com/cdcavell/RCDS/issues/240) — 0E | Synthesis and comparison |
| [#241](https://github.com/cdcavell/RCDS/issues/241) | Separate maintainer disposition |

Retain the [eight RCDS-008 planning gates](rcds-008-preliminary-definitions.md#non-circularity-gates) and add a single-structure/dual-aspect provenance comparison. Distinguish partial order, strict chain, order type omega, selected or canonical chain, direction, clock reading, duration and physical arrow. When comparing admissible vantages distinguish changes of description from changes of the structure; an accessible-region subfamily need not lift to a vantage sequence without representative choices. No category, investigation-specific endofunctor or recursive fixed point $D\cong F(D)$ is defined here. No selected target, activation, proof obligation, engine/laboratory implementation, new computation, finding, novelty claim, physical interpretation or preprint revision is authorized.

## Phase 0A — bounded intrinsic polarity source audit (issue #236)

Date: 2026-12-21. Lifecycle: Planned, literature and definition audit only. Review: not independently reviewed.

### Source register

Locators are edition-specific. The requested book route remains unresolved. Two complementary routes were consulted within the cap: one author tutorial (direct authority for its own stated definitions and statements, not the original proof source) and one research article. No book theorem is reconstructed from previews or substituted page numbers.

| Source | Checked locators and access | Hypotheses, statements and limits |
| --- | --- | --- |
| A1: Ganter and Wille, *Formal Concept Analysis: Mathematical Foundations*, first edition (1999) [@ganterwille1999fca]; second edition (2024) alternative [@ganterwille2024fca] | [1999 publisher](https://doi.org/10.1007/978-3-642-59830-2), contents list chapter on concept lattices, pp. 17–61; [2024 publisher](https://doi.org/10.1007/978-3-031-63422-2), corresponding chapter pp. 23–75. Publisher subscription previews only; book text not obtained. | Metadata and chapter ranges only, **not checked theorem locators**. Requested definitions, properties and proofs unresolved in either edition. Do not transfer pagination between editions. |
| A2: Ganter, Rudolph and Stumme, *Explaining Data with Formal Concept Analysis* (2019) [@ganter2019explaining] | [Author-institution manuscript](https://iccl.inf.tu-dresden.de/w/images/4/49/IntroFCA-RW2019.pdf), 43 pages, manuscript PDF pagination (not LNCS pagination): §1 Definitions 1–2 p. 2; §3.2 Definition 4 p. 7, Proposition 1 p. 8; §3.3 Definition 5 pp. 8–9; §3.4 Definition 6 pp. 9–10; §3.8 Theorem 4 pp. 14–15 and Lemma 6 p. 16; §4.1 Definition 20 p. 29 and closure correspondence p. 30. | Given sets of objects and attributes and an incidence relation, definitions specify reciprocal subset derivations, closed subsets, mutually determining concept pairs and extent-inclusion order. Theorem 4 states completeness and a representation characterization for complete lattices. Lemma 6 identifies the order dual after reversing incidence and exchanging carriers. The authors refer readers to their reference [4] for Proposition 1 proofs and focus on finite concept lattices in their treatment; no canonical infinite chain or intrinsic side selection is established here. |
| A3: Vetterlein, *Transitivity and homogeneity of orthosets and inner-product spaces over subfields of ℝ* (2022) [@vetterlein2022orthosets] | [Publisher DOI](https://doi.org/10.1007/s10711-022-00696-5); version-of-record text via PubMed Central (PMC9119953), article pages 5–6, subsection “Reconstructing ortholattices from their associated orthosets”, introductory paragraph, Definition 2 and following paragraphs through Proposition 2. | A bounded lattice with an order-reversing involutive complement is an ortholattice. A nonempty set with symmetric irreflexive orthogonality determines double-orthogonal closure and a complete ortholattice of closed subsets. Proposition 2 states an ortholattice isomorphism with closed subsets of the atom orthoset for a complete atomistic ortholattice, and an orthoset isomorphism with the atoms of the closed-subset lattice for a point-closed orthoset. Later transitivity, homogeneity and inner-product representation results and their prerequisites are unread. No physical polarity or temporal interpretation follows. |

### Operation types and provenance

The following are source statements or elementary audit comparisons, not RCDS results.

- **A2 — one formal context, two roles.** The incidence relation $I\subseteq G\times M$ and the two carriers are given. For $A\subseteq G$, $A'=\{m\in M:\forall g\in A,\ (g,m)\in I\}$; for $B\subseteq M$, $B'=\{g\in G:\forall m\in B,\ (g,m)\in I\}$. These are maps $\mathcal P(G)\to\mathcal P(M)$ and $\mathcal P(M)\to\mathcal P(G)$, antitone relative to subset inclusion (A2 Proposition 1), which identifies them as a Galois connection. The typed equivalence $B\subseteq A'\iff A\subseteq B'$ restates the defining incidence conditions. The double derivations on their respective powersets are closure operators, extensive, monotone and idempotent (§4.1); the triple-derivation identity is stated in Proposition 1. A concept is a pair with $A'=B$ and $B'=A$ (Definition 5). The roles are mutually constraining; neither arbitrary subset need be closed. The pairs are not generally set complements, positive/negative parts or disjoint partitions of a common carrier. Knowing a concept's extent determines its intent and conversely, given $I$; no independence or intrinsic decomposition of an unspecified whole follows.
- **A2 — order and exchange.** The concept order is extent inclusion, equivalently reversed intent inclusion (Definition 6). No linear order on the object or attribute carrier is required. It is a partial order on concepts induced using a declared relation and the chosen inclusion convention, not an order-free derivation from an unspecified whole. The complete-lattice statement (Theorem 4) does not guarantee infinitely many concepts or a distinguished strict infinite chain. The particular representation $\mathcal B(L,L,\leq)$ imports the lattice order as incidence; it is a supplied-order control. Lemma 6 exchanges the two roles and transposes incidence; this gives the order dual, not necessarily an automorphism of the original context or a preferred direction. Whether exchange preserves a particular context needs separate data.
- **A3 — one carrier with a symmetric relation.** The orthoset supplies $X\ne\varnothing$ and symmetric, irreflexive $\perp\subseteq X\times X$. The subset operation $A^\perp=\{e\in X:\forall f\in A,\ e\perp f\}$ maps $\mathcal P(X)$ to itself and reverses inclusion. Double application is closure; on orthoclosed sets $\mathcal C(X)$, single application is an order-reversing involution and complement. Meets are intersections; joins are double orthogonals of unions. The ortholattice order is inclusion, not a temporal order. A unary involution on points of $X$ is not supplied by this definition; on arbitrary subsets double application need not be the identity. Orthocomplements are lattice complements, not necessarily ordinary relative set complements. The direct ortholattice definition presupposes bounded lattice order; reconstructing from an orthoset instead starts with supplied orthogonality and uses powerset inclusion. Neither derives the relation itself, a canonical partition into two sides, or a preferred oriented chain. Point-closedness is an additional condition, not part of the general orthoset definition.
- **Limiting controls (elementary audit observations).** For the proposed simple involution $P$, each orbit is a fixed point or a pair; iterates return after at most two steps. For an idempotent closure, repetition stabilizes after one application; both statements concern formal operation iteration, not events. A bare relative complement $U\setminus A$ likewise exchanges a set with its complement but presupposes $U$ and a chosen subset. Copying or relabeling a structure supplies no additional relation or preferred side merely by naming it. A same-structure dual description must not be mistaken for an independent second structure; conversely a pair of separately given carriers and an externally chosen coupling does not become intrinsically distinguished because it is packaged in one tuple. These are local provenance and recurrence controls, not universal impossibility claims.

### G1–G4 and G8 preliminary comparison

G1 reviews base-data provenance; G2 static accessible-region definition; G3 structurally selected strict non-stabilizing chain; G4 mathematical order versus temporal interpretation; G8 prior art. **Fail** means a target ingredient is supplied or the specific proposed route is obstructed; **Open** means unresolved; **Pass** for G4 means the audit explicitly separates order from temporal interpretation, not that the route establishes time. Known controls are not novelty candidates. G5–G7 and final dispositions are deferred.

| Route | G1 | G2 | G3 | G4 | G8 |
| --- | --- | --- | --- | --- | --- |
| A1 book | Open: access blocked | Open | Open | Open: no statement checked | Open: unread |
| A2 static context and concepts | Open: carriers, roles and incidence declared; intrinsic provenance unresolved | Open: static concepts, no accessible-region assignment adopted | Open: completeness does not select a strict infinite chain | Pass: inclusion, not time | Known control (standard literature); future construction open |
| A2 double-closure iteration | Fail: operation and iteration supplied | Open: no accessible-region assignment | Fail: idempotence stabilizes | Pass: formal iteration, not time | Known control (standard literature) |
| A2 context exchange and order representation | Fail: order orientation convention or lattice order supplied in the respective constructions | Open: no accessible-region assignment | Open: duality/representation does not determine a chain | Pass: order dual, not time reversal | Known control (standard literature) |
| A3 orthoset closed subsets | Open: symmetric relation supplied; intrinsic provenance unresolved | Open: static subsets, no accessible-region assignment adopted | Open: no distinguished chain established | Pass: inclusion, not time | Known control (standard literature); future construction open |
| A3 orthocomplementation on a bounded lattice | Fail: lattice order supplied | Open: no accessible-region assignment | Fail: involutive iteration cannot supply a strict infinite chain | Pass: order reversal, not time reversal | Known control (standard literature) |
| Simple involution, complement, copy/relabeling | Fail: operation, subset or labeling supplied | Open: no accessible-region assignment | Fail as iteration: recurrence or no additional ordering data | Pass: no succession inferred | Audit controls; no novelty claim |
| Externally coupled structures | Open: coupling and carriers declared; intrinsic provenance unresolved | Open | Open: no chain established | Pass: static comparison only | Audit control; no novelty claim |

### Search record and bounded disposition

Search date 2026-12-21. Web search and publisher pages: “Ganter Wille Formal Concept Analysis Mathematical Foundations 1999 2024 DOI”, “formal concept analysis Ganter Rudolph Stumme explaining data PDF”, and “orthoset orthocomplementation orthoclosed complete lattice Vetterlein”. Publisher book previews identified editions only; the author-institution manuscript and indexed version-of-record article text (including PDF page labels) were consulted for the listed passages. No locally retained source bytes, checksums or independent page-image verification are claimed. No unofficial book scan was used or linked. Manuscript and article locators apply only to the consulted versions; proofs, cited earlier authorities and other sections were not audited. The two complementary leads are not a comprehensive prior-art survey and do not satisfy the independent-expert check.

Retain A2 relational derivations and A3 symmetric-orthogonality closure as open static vocabulary, not selected targets. Keep supplied order, dual representation, external coupling, idempotence, fixed points, pairs, complement and relabeling as controls. No checked route establishes a structurally distinguished polarity, accessible-region assignment or canonical strict infinite chain; no general negative claim follows. In particular, the requested A1 book check is unresolved; a lawful accessible edition would permit a separately documented recheck using that edition's own locators.

Stop at the bounded disposition; Phase 0B may begin only after this disposition is merged, not automatically on completion of this audit. Carry A1's access limitation, A2's omitted proofs and A3's unread dependencies forward. No final no-fit decision, candidate selection, activation, proof, computation, novelty or physical claim; no preprint revision. All previous review and publication gates remain unchanged.

## Attribution and revision history

| Date | Record |
| --- | --- |
| 2026-12-21 | Maintainer's original dual-structure proposal and subsequent single-structure and intrinsic-polarity refinements, recorded in #235–#241. |
| 2026-12-21 | Phase 0A (#236): AI-assisted bounded source audit, requested book access unresolved, two complementary routes and preliminary gate dispositions recorded; no independent review. |

Prepared with AI assistance (OpenAI ChatGPT) at the maintainer's request. Source checking is not independent mathematical review.
