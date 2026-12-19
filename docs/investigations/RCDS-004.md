# RCDS-004: Causal orders and spacetime

| Field | Value |
| --- | --- |
| Status | Active: bounded reproduction ([Issue #184](https://github.com/cdcavell/RCDS/issues/184)) |
| Classification | None. No obligation has an argument; activation establishes no finding. |
| Contributors | Christopher D. Cavell (maintainer and activation authority); Anthropic Claude (AI-assisted activation record, issue #183) |
| Review | Not reviewed. The maintainer confirmed the issue #182 locators for Bombelli et al. (1987) and Minguzzi and Sánchez (arXiv v3) on 2026-12-19; this covers placement and symbol readings, not mathematics. New locators introduced here are pending (lookup L2). Independent human mathematical review is tracked under [issue #187](https://github.com/cdcavell/RCDS/issues/187). |

## Question

Let $(M,g)$ be a causal spacetime and $F\subseteq M$ a finite set of events. Give $F$ the relation induced by the spacetime causal relation: $x\preceq_F y$ if and only if $x\in J^-(y)$. Is $(F,\preceq_F)$ a **causal set** in the sense of Bombelli, Lee, Meyer and Sorkin (1987), that is, a locally finite partially ordered set [@bombelli1987causalset, p. 522], and does the inclusion $F\hookrightarrow M$ satisfy their embedding **condition (1)**, $f(x)\in J^-(f(y))$ if and only if $x<y$ [@bombelli1987causalset, p. 522, right column]? Which hypotheses does each part use, and what fails when the causal hypothesis or the finiteness of $F$ is dropped?

This is one bounded reproduction of a construction taken from the letter's precise definitions, the candidate labelled **K1** in the [issue #182 primary-source audit](../rcds-004-preliminary-definitions.md#candidate-construction-for-possible-reproduction). It is close to a direct consequence of the definitions, and the record says so: its content is the explicit check of each order axiom against its source hypothesis, the controls that show which hypothesis each axiom needs, and the boundary between condition (1) and the letter's informal notion of a faithful embedding. A reviewer may judge it too slight to count as a reproduction; that judgement is an acceptable outcome and is recorded, not argued away. A negative or inconclusive answer is acceptable: a failed axiom, a source mismatch, or a step that needs a hypothesis the sources do not supply is a result to record, not a reason to change the target.

It is not a reproduction of a faithful embedding, a sprinkling, a continuum approximation, the recovery of geometry from order, a dimension or volume result, a dynamics, or any physical claim. It does not say that any partial order, or any RCDS order, is causal.

**Authorization.** On 2026-12-19 the maintainer selected candidate K1 under [issue #183](https://github.com/cdcavell/RCDS/issues/183), from three options: select K1 and activate; record that no target fits and keep RCDS-004 Planned (deferral); or keep RCDS-004 Planned and revise the scope towards the cited order-determines-geometry results (Hawking, King and McCarthy 1976; Malament 1977), which would need a further source audit. Activation takes effect in the register when the maintainer merges the activation pull request. [Issue #184](https://github.com/cdcavell/RCDS/issues/184) tracks the reproduction, [issue #185](https://github.com/cdcavell/RCDS/issues/185) any bounded bridge to an existing RCDS order-theoretic example, [issue #186](https://github.com/cdcavell/RCDS/issues/186) a conditional laboratory specimen, [issue #187](https://github.com/cdcavell/RCDS/issues/187) independent human review and [issue #188](https://github.com/cdcavell/RCDS/issues/188) reconciliation of the living preprint with the outcome.

### Term clash: "faithful"

The letter calls an embedding *faithful* when it satisfies its conditions (1), (2) and (3) [@bombelli1987causalset, p. 522, right column]. Issue #183 also uses *faithful* for a reproduction outcome. To keep them apart, this record writes **faithful embedding** only in the letter's sense, and names reproduction outcomes **agrees, partial, fails** and **inapplicable** (see [Outcomes](#outcomes)). K1 concerns condition (1) alone and never establishes a faithful embedding.

## Definitions and assumptions

**Sources and locator authority.** Both sources, their editions, checksums and confirmed locators are recorded in the [issue #182 audit](../rcds-004-preliminary-definitions.md#issue-182-primary-source-audit-2026-12-19); they are not repeated in full here.

- Bombelli, Lee, Meyer and Sorkin, *Space-time as a causal set*, Physical Review Letters 59 (1987) 521–524, DOI [10.1103/PhysRevLett.59.521](https://doi.org/10.1103/PhysRevLett.59.521). Version of record, read in the maintainer-supplied publisher PDF (SHA-256 `597e072bade99a2a88d019d275b3374fcbd95b3d16d7c5d7f9cec18c712a2614`). Locators are printed page, column and paragraph; formulas were read on rendered page images. Locators and symbol readings confirmed by the maintainer on 2026-12-19 ([PR 189 comment](https://github.com/cdcavell/RCDS/pull/189#issuecomment-7873200565)).
- E. Minguzzi and M. Sánchez, *The causal hierarchy of spacetimes*, [arXiv:gr-qc/0609119](https://arxiv.org/abs/gr-qc/0609119) v3 (SHA-256 `0f8f2f6897c913f870f9a2c4b1a39c44881f7b9f5fde24e1e142298bae96bfe7`) [@minguzzi2008causalhierarchy]. Locators are printed pages of arXiv v3, which equal PDF page indices; they do not transfer to the published book. The issue #182 locators were confirmed by the maintainer on 2026-12-19 ([PR 189 comment](https://github.com/cdcavell/RCDS/pull/189#issuecomment-7873255225)); the locators marked *L2* below are new in this record and pending.

**Source definitions used (paraphrased).**

- *Spacetime* (Minguzzi–Sánchez Definition 2.5, p. 5, with Definition 2.1, p. 3): a time-oriented, connected Lorentzian manifold of dimension at least 2, smooth of class $C^r$ with $3\le r\le\infty$, Hausdorff and paracompact.
- *Causal relations* (§2.3, p. 7): $p<q$ (strictly causally related) if a future-directed causal curve connects $p$ with $q$; $p\le q$ (causally related) if a future-directed causal curve **or a constant curve** connects them. As sets, $J^+=\{(p,q):p\le q\}$, $J^-$ is obtained by exchanging the pair, and $J^-(q)=\{p\in M:p\le q\}$ (p. 7). Transitivity of $\le$ "by juxtapositions of curves" (p. 8).
- *Loop* (Definition 3.1(a), p. 18; *L2*): a piecewise-smooth curve $\gamma:[a,b]\to M$ with non-vanishing velocity and $\gamma(a)=\gamma(b)=p$.
- *Causal spacetime* (Definition 3.7, p. 21): equivalently, no causal loop exists, or the strict causal relation is irreflexive.
- *Totally vicious spacetime* (Definition 3.2, p. 19; *L2*): equivalently $I^+(p)=I^-(p)=M$ for every $p$, or $p\ll p$ for every $p$. *Theorem 3.3* (p. 19; *L2*), attributed there to reference [47] (not read): a compact spacetime admitting a timelike conformal Killing vector field is totally vicious. Used only for control E5(i).
- *Partial order, Alexandroff set, local finiteness and causal set* (Bombelli et al., p. 522, left column, last paragraph, and right column, first sentence): a set $C$ with a relation $<$ that is transitive and noncircular ($x<y<x$ with $x\ne y$ excluded), with the customary addition $x<x$, "in which case the ordering is called reflexive"; $A(x,y)=\{z:x<z<y\}$; the order is locally finite if every $A(x,y)$ is finite; a causal set is, by definition, a locally finite partially ordered set.
- *Comparison setting and condition (1)* (Bombelli et al., p. 522, right column, paragraph "Let us now take up"): a manifold with a time-oriented Lorentzian metric free of closed timelike or null curves, an embedding $f:C\to M$, and condition (1): $f(x)\in J^-(f(y))$ if and only if $x<y$, with $J^-$ the causal past. Conditions (2) and (3), and footnote 9, are informal and are not used.

**Local conventions (recorded choices).**

- *C-1 (one relation, three spellings).* Bombelli et al. write the reflexive order as $<$ (their stated convention); Minguzzi and Sánchez write the causal relation as $\le$ and reserve $<$ for the strict causal relation; the RCDS-004 planning glossary writes a non-strict order as $\le$. This record writes the induced order as $\preceq_F$ and translates explicitly: the letter's $x<y$ on $C$ is read as $x\preceq_F y$, and $x\preceq_F y$ means $x\le y$ in $M$. Minguzzi–Sánchez's strict $<$ is written $<_M$ where it occurs.
- *C-2 (causal past).* The letter does not define $J^-$. This record adopts Minguzzi–Sánchez's: $J^-(q)$ contains $q$ itself, because constant curves are allowed. This choice is what makes condition (1) compatible with the letter's reflexive convention; with a causal past that excluded $q$, condition (1) would fail at $x=y$. The choice is recorded, not derived from the letter.
- *C-3 (spacetime class).* The letter's setting ("free of closed timelike or null curves") is read as Minguzzi–Sánchez's *causal spacetime*. This reading is an inference (lookup L4): the letter speaks of closed curves, Minguzzi–Sánchez of loops, which need not close smoothly (Definition 3.1(a) versus (b)). Every obligation below assumes Definition 3.7 explicitly, so nothing rests on the reading except the claim that K1 is in the letter's setting.
- *C-4 (embedding and comparison).* $f$ is the inclusion $F\hookrightarrow M$, which is injective; $F$ is a set, so no event is counted twice. Two outputs are compared by **order isomorphism** of finite posets. Coordinates, distances and volumes of the points of $F$ are not part of the output.
- *C-5 (coordinates, only for E5(ii) and E6).* $1+1$ dimensional Minkowski space $\mathbb L^2$ with coordinates $(t,x)$, metric $-dt^2+dx^2$ and time orientation $\partial_t$. The coordinate description of its causal relation, $p\le q$ if and only if $t_q-t_p\ge\vert x_q-x_p\vert$, is **not** stated in the checked sources; it is lookup L1.

## Prior literature

- [@bombelli1987causalset], p. 522: the partial-order, Alexandroff-set, local-finiteness and causal-set definitions; the comparison setting and condition (1); conditions (2) and (3) and footnotes 9 and 10 for what K1 excludes. The full evidence table, with the classification of every item in the letter, is the [issue #182 audit](../rcds-004-preliminary-definitions.md#what-the-letter-says-by-item).
- [@minguzzi2008causalhierarchy], arXiv v3: Definition 2.1 p. 3, Definition 2.5 p. 5, §2.3 p. 7 (relations and $J^\pm$), transitivity p. 8, Proposition 2.10 p. 8 (local characterization, cited for lookup L1 only), Definition 3.1 p. 18, Definition 3.2 and Theorem 3.3 p. 19, Definition 3.7 p. 21. The source does not state antisymmetry of $\le$ (issue #182 audit); E3 must supply it.
- **Comment located, not read.** C. Moore, *Comment on "Space-time as a causal set"*, Physical Review Letters 60 (1988) 655, DOI [10.1103/PhysRevLett.60.655](https://doi.org/10.1103/PhysRevLett.60.655) [@moore1988causalsetcomment]. The maintainer reported on 2026-12-19 that its text could not be opened. Its content and any bearing on K1 are unknown (lookup L3).
- **Not read and not used:** the order-determines-geometry sources of the letter's footnote 4 (Hawking, King and McCarthy 1976; Malament 1977; Kronheimer and Penrose 1967), the reference behind Minguzzi–Sánchez Theorem 3.3, any probability source for sprinkling, and later causal-set literature. No checked order-theory textbook is used; the order vocabulary is the letter's.

No literature conclusion is drawn. The expected answer is standard, and no novelty is claimed.

## Proof obligations

At activation every obligation is **Open**. Each must be proved or refuted with the hypotheses it uses listed; a computation never discharges E1–E5.

| ID | Proposed statement to prove or refute | Status | Source anchor / required checks |
| --- | --- | --- | --- |
| E1 | (Reflexivity.) For every spacetime $(M,g)$ and every $x\in F$, $x\preceq_F x$. | Open | Minguzzi–Sánchez §2.3, p. 7 (constant curves allowed in $\le$). State that no causality condition is used. |
| E2 | (Transitivity.) For every spacetime and all $x,y,z\in F$, $x\preceq_F y$ and $y\preceq_F z$ imply $x\preceq_F z$. | Open | Minguzzi–Sánchez p. 8 ("juxtapositions of curves"). Check the juxtaposition of two future-directed causal curves, including the cases where one is constant, against the curve class of §2.3 and Definition 3.1 (piecewise smooth, non-vanishing velocity); state that no causality condition is used. |
| E3 | (Noncircularity.) If $(M,g)$ is causal (Definition 3.7), then for all $x,y\in F$, $x\preceq_F y\preceq_F x$ implies $x=y$. | Open | Minguzzi–Sánchez Definition 3.7 p. 21 and §2.3 p. 7. This is the antisymmetry inference left open by issue #182 (lookup L4). The argument must show that $x\le y$ with $x\ne y$ gives $x<_M y$, and that $x<_M y<_M x$ yields a causal loop or $x<_M x$, using only the stated definitions; record exactly which form of Definition 3.7, (i) or (ii), is used and whether that form's equivalence (stated, not proved, in the source) is relied on. |
| E4 | (Causal set and condition (1).) If $(M,g)$ is causal, then $(F,\preceq_F)$ is a causal set in the letter's sense: E1–E3 give a reflexive partial order, and every Alexandroff set $A(x,y)\subseteq F$ is finite. The inclusion satisfies condition (1) under C-1 and C-2. | Open | Bombelli et al. p. 522 (definitions and condition (1)). Local finiteness follows from finiteness of $F$; condition (1) holds by construction. Record both as consequences of the definitions, not as content, and record that nothing beyond E1–E3 is used. |
| E5 | Controls that show which hypothesis each axiom needs and where condition (1) stops: **(i)** on the flat torus $T^2=\mathbb R^2/\mathbb Z^2$ with metric $-dt^2+dx^2$ and time orientation $\partial_t$, for any $F$ with at least two points, $\preceq_F$ is total and noncircularity fails, so $(F,\preceq_F)$ is not a causal set; **(ii)** with the finiteness of $F$ dropped, the set $Q=\mathbb L^2\cap\mathbb Q^2$ with the induced relation is a partial order that is not locally finite; **(iii)** condition (1) does not determine the embedded points: there are finite $F,F'\subset\mathbb L^2$, not related by any isometry of $\mathbb L^2$, whose causal sets are order-isomorphic. | Open | (i) Minguzzi–Sánchez Definition 3.2 and Theorem 3.3, p. 19 (*L2*); check that $T^2$ is a compact spacetime in the sense of Definition 2.5 and that $\partial_t$ is a timelike Killing field, and that $I^+(p)=M$ gives $J^+(p)=M$. Theorem 3.3 is a cited result whose proof is in an unread reference; record the control as conditional on its statement, or give a direct argument (an explicit timelike loop through two given points). (ii) Needs lookup L1; exhibit $x,y\in Q$ with $A(x,y)$ infinite. (iii) Needs lookup L1; exhibit the pair with exact coordinates and the order isomorphism, and show no isometry relates them (for example, different time separations of a two-element chain). Each control is local, not attributed to the letter. |
| E6 | Finite validation cases in exact rational arithmetic in $\mathbb L^2$ (C-5, conditional on L1): a declared family of finite sets, including a chain, an antichain, a four-point diamond, a pair on a common null line (boundary case $t_q-t_p=\vert x_q-x_p\vert$) and the pair for E5(iii). For each, before running, record the coordinates and the expected relation matrix independently of the implementation; then check reflexivity, transitivity, antisymmetry, finiteness of every Alexandroff set and condition (1), and the order isomorphism for E5(iii). Include the E5(i) torus control with its relation taken from E5(i), and, for E5(ii), the growth of $\vert A(x,y)\vert$ on refining rational grids, labelled as an illustration only. | Open | Any code is C# in `RCDS.Core` under #184, with exact rationals. Computations can refute a coordinate transcription or an expected matrix; they never discharge E1–E5 or L1, and finite grids prove nothing about $Q$. |

**Lookups.**

- **L1 (Minkowski coordinate condition; open).** E5(ii), E5(iii) and E6 need the coordinate description of the causal relation of $\mathbb L^2$ in C-5 from a checked source, or a written inference from Minguzzi–Sánchez Proposition 2.10 (p. 8) that names every step (that $\mathbb L^2$ is a convex neighbourhood of each of its points, that $\exp_p$ is the affine map, and that "future-pointing causal" for the vector $q-p$ is the stated inequality under the orientation $\partial_t$). If neither is supplied, E5(ii), E5(iii) and E6 are recorded as blocked, not assumed.
- **L2 (new Minguzzi–Sánchez locators; pending).** Definition 3.1 (p. 18), Definition 3.2 and Theorem 3.3 (p. 19) were located by Anthropic Claude in the extracted text of arXiv v3 for this record. They need the same maintainer locator check as the issue #182 locators.
- **L3 (Moore 1988; open limitation).** The comment is located but unread. If it becomes accessible, read it before any E-obligation is marked drafted, and record whether it bears on the letter's definitions or condition (1). Until then this is a recorded limitation.
- **L4 (antisymmetry and the letter's setting; open).** The antisymmetry of $\le$ in a causal spacetime is carried into E3 as a proof obligation, pending human check. The reading of "free of closed timelike or null curves" as Definition 3.7 (convention C-3) is an inference; record it as such in the result.

### Bridge premises

Each step of K1 is mapped to the [bridge premises checklist](../rcds-004-preliminary-definitions.md#bridge-premises-checklist). A bridge whose premises are absent is not crossed.

| Bridge | Used by K1? | Premises supplied | Not supplied, and excluded |
| --- | --- | --- | --- |
| B1. Abstract relation to order | Yes: E1–E3 | Carrier $F$; relation $\preceq_F$; non-strict (reflexive) convention C-1; axioms checked as E1–E3. | Any meaning beyond the order axioms. |
| B2. Order to causal order | Only by construction | The relation is *defined* from a spacetime causal relation (C-2), so its causal reading is built in, not inferred. | No criterion that makes an abstract order causal. No claim that any other order, any RCDS order or every partial order is causal. |
| B3. Causal order to discrete causal structure | Yes: E4 | The letter's local-finiteness convention and causal-set definition (p. 522), applied to a finite carrier. | Any claim that local finiteness supplies dimension, geometry, volume, dynamics or physical discreteness. |
| B4. Comparison with a spacetime | Condition (1) only: E4, E5(iii) | Specified spacetime class (C-3), relation ($J^-$, C-2) and map (inclusion, C-4); preservation and reflection of the relation as condition (1). | Conditions (2) and (3), faithful embedding, sprinkling, approximation, uniqueness of the spacetime, recovery of topology, differentiable structure, conformal metric, dimension or volume. |
| B5. Physical claim | No | None. | Every empirical or physical claim, including Planck-scale discreteness. |

## Outcomes

- **Agrees** (the issue's *faithful* reproduction): E1–E4 are each supported by a written, checked argument from the stated source definitions, every hypothesis used is listed (in particular, among E1–E3, causality is used only in E3; E4 inherits that dependence through E3), and E5 and E6 are reconciled with the result, including any blocked parts and their reasons.
- **Partial:** E1 and E2 and the local-finiteness and condition-(1) parts of E4 are supported, but E3 holds only under an inference that cannot be checked against a source or reviewed (L4), so E4's causal-set conclusion remains unresolved; or a control in E5 is blocked (for example by L1). The record states which parts stand.
- **Fails:** an axiom fails for some finite set in some causal spacetime, condition (1) fails for the inclusion under C-1 and C-2, or a control contradicts a stated obligation. The failing case is kept with its wording.
- **Inapplicable:** the letter's definitions cannot be applied as stated, for example if its reflexive convention and condition (1) cannot be made consistent with any reading of $J^-$ that the checked sources support. Record the mismatch; do not change C-1 or C-2 to force agreement.

Results are classified under the existing [claim classification](../research-methodology.md#claim-classification). A successful argument is provisional pending independent review (#187); a consequence of definitions is classified as such; controls, computational findings and counterexamples are recorded separately. No finding is inferred from activation.

**Stop rule.** Stop when E1–E6 are written up and checked, or when a blocking failure is recorded. Record the disposition of every obligation and lookup, including blocked or unattempted ones. Return to the maintainer for a scope decision if E3 cannot be completed from the sources, if L1 cannot be closed and the maintainer wants the coordinate controls, or if Moore (1988) is read and bears on K1. Anything outside the exclusions below needs a new maintainer decision.

## Computational artifacts

None yet. Finite C# checks for E6 may be added under #184 in `RCDS.Core`. A laboratory specimen is conditional and tracked under #186. A finite computation illustrates; it never discharges E1–E5.

## Results

None yet.

## Counterexamples and failed approaches

None yet.

## Limitations and open steps

- **Excluded:**
  - any generic equivalence between partial orders and causal orders, and any claim that a partial order is causal without a source criterion;
  - conditions (2) and (3) of a faithful embedding, footnote 9 (including its apparent misprint, which K1 does not use), uniform distribution, Poisson sprinkling and coarse graining;
  - existence or essential uniqueness of faithful embeddings, invariance of dimension, scale-dependent dimension, volume as number and the Planck-density estimate;
  - recovery of topology, differentiable structure or conformal metric from the order (the letter's footnote 4), and any continuum derivation or approximation;
  - dynamics, the action expansion and any empirical or physical claim;
  - spacetimes beyond the causal class except as the E5(i) control, and dimensions other than $1+1$ for the coordinate cases;
  - later causal-set literature and any novelty claim.
- **Open source questions carried from issue #182.** Footnote 9 is not used. The antisymmetry inference is E3 (L4). The Minkowski cone condition is L1. Moore (1988) is L3. The cited prerequisites of footnote 4 are excluded.
- **No dependency on another record.** No statement, definition or computation from RCDS-001, RCDS-002, RCDS-003, RCDS-005 or RCDS-006 is used, and none of their review statuses (#122, #141, #104, #21, #89) is affected. RCDS-001's *causal* (the categorical prefix property of stream maps) is a different notion. The RCDS-005 record's statement that its coordinatewise order is not a causal order is not imported or tested. Any bridge to an RCDS order-theoretic example belongs to #185 and must cite exact statements, revisions and review status.
- **No physical or temporal interpretation** is adopted. The letter's interpretations are attributed to the letter.

## Review status

| Part | Reviewer | Date | Outcome |
| --- | --- | --- | --- |
| Primary-source audit (issue #182) | Anthropic Claude (AI-assisted audit); OpenAI Codex follow-up | 2026-12-19 | AI-checked locators and symbol readings in the maintainer-supplied PDF and arXiv v3. Not a review of mathematics. |
| Source locators (issue #182) | Christopher D. Cavell (maintainer) | 2026-12-19 | Bombelli et al. locators and symbol readings, and the issue #182 Minguzzi–Sánchez locators, confirmed ([PR 189 comment](https://github.com/cdcavell/RCDS/pull/189#issuecomment-7873200565), [PR 189 comment](https://github.com/cdcavell/RCDS/pull/189#issuecomment-7873255225)). Placement only. |
| Construction selection and activation (issue #183) | Christopher D. Cavell (selection and authorization); Anthropic Claude (AI-assisted drafting) | 2026-12-19 | K1 selected; E1–E6 open; no proof reviewed. |
| New locators (L2) | Not yet checked | Pending | Pending. |
| Independent mathematical review | Not assigned; tracked in #187 | Not started | Pending. |

## Manuscript sections

The [living preprint](../paper/preprint.md) lists RCDS-004 as active with its bounded target and no results (revision 9). No draft finding is summarized there; [issue #188](https://github.com/cdcavell/RCDS/issues/188) reconciles the preprint with the outcome.

## Revision history

| Date | Change |
| --- | --- |
| 2026-12-19 | Initial record (issue #183), written with AI assistance (Anthropic Claude) at the maintainer's request after the maintainer selected candidate K1. States the bounded question (finite sets of events in a causal spacetime with the induced causal relation, as causal sets satisfying the letter's condition (1)); records conventions C-1 to C-5, the term clash for *faithful*, the bridge mapping, the four outcomes and the stop rule; lists E1–E6 and lookups L1–L4. All obligations are open. Activation takes effect in the register when the maintainer merges the activation pull request. |
