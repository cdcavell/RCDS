# RCDS-006: Preliminary observation definitions (planning only)

> **Historical planning and preparation record for [issues #55](https://github.com/cdcavell/RCDS/issues/55) and [#78](https://github.com/cdcavell/RCDS/issues/78); not an active investigation record.** Preparation is complete. The separately authorized [RCDS-006 investigation record](investigations/RCDS-006.md) governs the single active bounded reproduction in [issue #82](https://github.com/cdcavell/RCDS/issues/82). The earlier exploratory proposals below are preserved as history, not expanded scope or findings. See the [research register](../RESEARCH_STATUS.md) and the [maintainer disposition](#maintainer-disposition-2026-12-15).

## Bounded question and status

What must be specified before asking: **Under what additional conditions, if any, may a mathematically specified observation limitation qualify as a horizon?** The eventual answer may be that no relevant observation limitation qualifies. This draft does not attempt to answer it.

**Selected narrow preparation question (maintainer decision, 2026-12-15).** Before any causal or horizon question, select and check primary literature for a mathematical reproduction asking: given a family of observation maps with a common domain, when can non-injective members have an injective joint map, and under what additional hypotheses does some finite subfamily already separate every pair? The preparation must distinguish set-theoretic maps from linear maps, finite from infinite families, pair-dependent finite witnesses from one uniformly separating finite family, and exact recovery from approximate or operational recovery. This is a literature-and-scope task only; it states no theorem and assigns no claim class.

All formulas below are **proposed local, exact, set-theoretic conventions**, unless specifically marked *pending*. They are not attributed to checked literature, and their use here is not an assertion of novelty or of external validation. In particular, the word *observation* is a name for a map, not a statement that the map is physically available to an observer. No topology, order, measure, norm, computational model, observer, causal relation, or resource budget is implicit.

## Proposed glossary and dependencies

Let $X$ be a specified set of candidate states or structures. When a comparison of observations is made, every map in that comparison has **the same declared domain $X$**. Different domains require an explicit common restriction or translation before comparison. The codomain and any structure on it must be recorded separately for each map.

| Term | Proposed definition or deliberate deferral | Status / level | Dependencies and additional assumptions |
| --- | --- | --- | --- |
| **Observation map** | $O:X\to Y$ is a total function into a declared set $Y$. Partial maps would require an explicit accessible domain. | Local; mathematical | $X,Y$ and the mapping rule. A physical reading requires a separate observer/measurement model. |
| **Observational equivalence** | $x\sim_O x'$ exactly when $O(x)=O(x')$. Equivalence is relative to $O$; it does not by itself establish ontological identity, physical indistinguishability or an observer-independent limitation. | Local; mathematical | One specified map and equality in $Y$. |
| **Fiber / equivalence class** | $O^{-1}(y)=\{x\in X:O(x)=y\}$ for $y\in O(X)$; equivalence classes are precisely the nonempty fibers. | Local; mathematical | Observation map. Not automatically a linear kernel. |
| **Pairwise distinguishability** | $O$ distinguishes $x,x'$ if $O(x)\ne O(x')$; otherwise this pair is indistinguishable **under $O$**. | Local; mathematical | Named map and two domain elements. No measurement precision implied. |
| **Global distinguishability** | $O$ distinguishes all distinct pairs in $X$ when it is injective. | Local; mathematical | Named map and its full domain. Not implied by distinguishing one pair. |
| **Restricted distinguishability** | For $S\subseteq X$, the restriction $O\vert_S$ is injective when it distinguishes every distinct pair in $S$. | Local; mathematical | Named subset $S$; does not imply injectivity on $X$. |
| **Approximate distinguishability** | **Not defined here.** A tolerance, metric/pseudometric, noise model or decision rule would first have to be specified. | Pending; mathematical/operational | Additional selected structures; exact inequality alone does not establish practical resolvability. |
| **Joint observation** | For maps $O_i:X\to Y_i$ indexed by a declared set $I$, define $O_I:X\to\prod_{i\in I}Y_i$ by $O_I(x)=(O_i(x))_{i\in I}$. | Local; mathematical | Common domain, indexing set, codomains, Cartesian product. Does not imply simultaneous realizability. |
| **Recoverability / refinement** | $O_1\preceq O_2$ means there is a set function $g:O_2(X)\to Y_1$ with $O_1=g\circ O_2$ (using $g$ only on the image). $O_2$ is *at least as fine as* $O_1$ by this candidate convention. | Local; exact set-theoretic | Common domain and an allowed class of recovery functions; stronger choices are undecided. |
| **Observation limitation** | **Specify a mode before use**: e.g. non-injectivity of one named map, failure of one named recovery relation, or an explicitly imposed access restriction. Bounded resources and causal inaccessibility are further modes that need their own models and are not defined here. The modes are not interchangeable, and no generic universal limitation is defined. | Local umbrella term; mathematical unless enriched | Map/family, comparison or access class, and quantifiers. Other modes need separate models. |
| **Structural information loss (Candidate A)** | Candidate shorthand: a map identifies some distinct domain elements (is non-injective). It means *loss of distinctions in the representation*, not destruction in $X$. This candidate is not selected over Candidate B by this planning draft. | Proposed local candidate; mathematical | Explicit map and domain. |
| **Comparative loss (Candidate B)** | Relative to a declared finer map $F$, a pair is distinguished by $F$ but not by $O$. The relationship $O\preceq F$ must be checked if *finer* is used in its formal sense. This candidate is not selected over Candidate A by this planning draft. | Proposed local candidate; mathematical | Two maps, a witness pair, and any claimed refinement. |
| **Linear kernel** | Only if $X,Y$ are vector spaces and $O$ is linear: $\ker O=\{x\in X:O(x)=0_Y\}$. | Local use of standard terminology; source checked under issue #78 ([@axler2024linear, 3.13, 3.15]) | Vector-space structure, zero vector, linearity. For arbitrary maps, say *fiber* instead. |
| **Causal boundary** | **Undefined pending a checked primary-literature review and a chosen causal setting.** | Pending; causal | Causal structure, specified boundary construction, hypotheses and precise literature locators. |
| **Horizon candidate** | **Reserved placeholder, not a positive predicate yet.** No object is classified by this term until explicit necessary/candidate sufficient conditions are proposed and reviewed. | Pending; causal/physical depending on future definition | Literature, observer or accessibility model (if relevant), invariance and boundary criteria; none chosen here. |
| **Physical horizon** | **Undefined in this draft.** A physical meaning must be selected and supported independently; not inferred from any map above. | Pending; physical | Particular physical theory, observer/region, operational interpretation and evidence. |

### Joint observations: four distinct scopes

For a **single** $O_i$, indistinguishability is $\sim_{O_i}$. For a **finite family** $F\subseteq I$, the joint map is $O_F$ and its equality test uses all components in $F$. For a **countably or otherwise infinitely indexed family** $I$, $O_I$ is a mathematical product map; it does not claim that infinitely many observations can be carried out or stored. The **full joint map** distinguishes $x,x'$ exactly when at least one component does.

The distinction between *each finite family* and the *complete family* must be stated with quantifiers:

- Pairwise separation by the full family means: for each $x\ne x'$, **there exists** some $i\in I$ with $O_i(x)\ne O_i(x')$. Such a pair already has a single-component witness, but the witnessing index can depend on the pair.
- A **single uniformly separating finite subfamily** means: there exists a finite $F\subseteq I$ such that $O_F$ is injective on all of $X$. This is a stronger requirement and must not be inferred from pairwise separation.
- *Recovery from every finite subfamily*, *recovery from some finite subfamily*, and *recovery only from the complete family* are different statements. Each must name the target map, the class of recovery functions and its quantifier; none is asserted in this draft.

### Refinement choices awaiting a decision

With the candidate set-theoretic definition above, $g$ need only be defined on $O_2(X)$: extending it to all of $Y_2$ is not silently required. Before RCDS-006 uses *recoverable* as a technical conclusion, choose whether to require $g$ to be continuous, measurable, linear, computable, stable under perturbation, causally admissible, resource-bounded, or something else. Each property requires structure on its domain and target and may change which refinements exist. Likewise, reconstruction of an individual $x$ from an observation requires a specified target and an explicit uniqueness or selection convention; **recoverability of a coarser map is not automatically recoverability of the state**.

The purely set-theoretic comparison is a **candidate**, not a transfer of RCDS-005 D7 into RCDS-006 by authority. The two records may later adopt different conventions, provided their differences are documented.

### Causal boundary: what it is kept apart from

No definition is proposed. Whatever definition is later chosen from checked literature, a causal boundary is not to be identified with any of the following without an explicit construction and argument:

- a nontrivial kernel or fiber of an observation map;
- observational equivalence under a named map;
- finite measurement, such as a single projection $\pi_n$ or a finite family;
- missing coordinates;
- epistemic ignorance of a modeled observer;
- a topological boundary;
- a physical spacetime horizon.

The coordinate order and the projection examples of RCDS-005 carry no causal interpretation, and none is imported here.

## Dependency sequence without causal assumptions

1. Choose and state $X$, $Y$ and a function $O:X\to Y$; then define equivalence, fibers and pairwise distinguishability.
2. Choose a subset $S$ if restriction is relevant; then ask about injectivity on $S$ separately from injectivity on $X$.
3. Choose an index set and a family of maps with common domain; then define finite and full joint maps with their quantifiers.
4. Choose a class of admissible recovery maps; only then define refinement or recoverability at that strength.
5. Choose what *limitation* means (non-injectivity, non-recovery, restricted access or something else) and identify its map, family, observer or resource model accordingly.
6. Introduce vector-space assumptions **only if** the algebraic kernel is useful. Introduce topology, metrics, probability or computation **only if** the intended question needs them.
7. **Stop before causal or physical terminology.** Defining a causal boundary or a horizon candidate additionally needs independently justified causal/physical assumptions, reviewed literature and explicit maintainer activation.

Nothing in steps 1–6 introduces a causal order, observer, boundary or physical horizon.

## Required level distinctions and prohibited equivalences

| Level / notion | What this draft can say | Prohibited inference / additional requirements |
| --- | --- | --- |
| Mathematical indistinguishability | Two inputs have the same value under one named map. | $x\sim_O x'$ **does not imply** $x=x'$ or indistinguishability under every map. |
| Loss of represented distinctions | A non-injective map has a fiber containing distinct elements. | Representation-level collapse **does not imply** information was destroyed in $X$, nor a physical entropy statement. |
| Epistemic limitation | No definition yet for what a modeled observer can know. | A fiber **does not imply** an observer exists, has that map, or cannot obtain another. Requires observer and access semantics. |
| Resource or computability limitation | No complexity, finite precision or resource model is fixed. | Abstract existence of $g$ **does not imply** it is computable, stable, efficient or physically executable. |
| Causal inaccessibility | No causal relation or admissible signaling process is fixed. | Missing coordinates or a nontrivial fiber **do not imply** inaccessible causal regions. |
| Mathematical boundary | No topology, embedding, closure or boundary operator is selected. | Fiber boundary, topological boundary and causal boundary must not be equated without an explicit construction. |
| Physical horizon | No spacetime model or particular horizon definition has been chosen. | $\ker O\ne\{0\}$, non-injectivity, finite measurement, ignorance, or a topological boundary **do not imply** a physical horizon. |
| Philosophical interpretation | Not part of these definitions. | Motivating metaphors about unity, consciousness or cosmology are not mathematical or empirical conclusions. |

In particular, the invalid rule "$\ker O\ne\{0\}$ implies horizon" must not be introduced, even where a linear kernel exists. The presence of any one level above is insufficient to promote an object to a different level without new explicit assumptions and review.

## Provisional relationship to RCDS-005

[RCDS-005 D7](investigations/RCDS-005.md#d7-observations-and-their-comparison) currently defines identity observation, finite coordinate projections, full joint coordinate observations, and exact set-theoretic recoverability. Its [P6 observation comparison](investigations/RCDS-005.md#p6-observation-comparison) works these out for $\ell^2$. The [2026-12-15 maintainer decision](investigations/RCDS-005.md#maintainer-decision-after-issue-22-2026-12-15) accepts the bounded conclusion that this supplies RCDS-006 with a mathematical example only. These are **potential examples only**, not imported RCDS-006 results. RCDS-005 remains Active and its independent review (issue #21) remains open; any later import must cite the precise definition/result anchors and limitations and must inherit that provisional review status. No RCDS-005 observation result is an example of a causal or physical horizon by default.

In particular, a projection's fiber is not an internal observer, its coordinates are not causal signals, and no continuity, computability, measurement cost or finite precision may be inserted silently into RCDS-005's set-theoretic convention. If RCDS-005 changes its domain, maps, comparison relation or conclusions, revise or supersede this planning document rather than making it fit.

## Open choices before activation

1. What is the intended domain $X$: states, histories, structures, equivalence classes or something else? Which maps are admissible and why?
2. Should *structural information loss* mean Candidate A (non-injectivity of one map) or Candidate B (comparative loss against a declared finer map)? The glossary keeps both as candidates and chooses neither.
3. Should observations remain total set functions, or be partial, stochastic, approximate or subject to specified structure?
4. What exact recovery class is relevant, and does it require operational access, stability or computability?
5. What is the formal meaning of *observer*, if any, and how is access to a family of observations specified?
6. Is a uniform finite separating family relevant, or only pair-dependent finite witnesses and the complete mathematical joint map?
7. What kind of boundary is even under consideration, and which chosen causal setting supports its definition?
8. Are *horizon candidate* and *horizon* useful terms once primary sources are checked, or should the investigation use a narrower title?
9. Which statements, if any, can be imported from the final RCDS-005 record, with exact anchors, attribution, assumptions and classification?
10. What would count as a negative answer and what evidence would distinguish a mere map limitation from an observer-relative, causal or physical restriction?

## Literature-search scopes (not searches performed)

These are preliminary programme-level search possibilities, not an authorization to pursue every topic. Issue #78 is limited to the selected joint-injectivity and finite-separation question; other search scopes remain deferred unless separately justified and approved.

- Mathematical information ordering, factorization of maps, quotient sets, partitions and observational equivalence; seek precise hypotheses and terminology.
- Reconstruction from families of maps, finite separating subfamilies, inverse problems and, **if selected**, topology or stability conditions.
- Formal models of observation/access and epistemic indistinguishability; distinguish mathematical representation from an observer model.
- Computable/continuous/measurable recovery under explicitly chosen structures, if any of these become in scope.
- Causal-boundary definitions in an explicitly selected causal or spacetime setting, including how they differ from topological boundaries.
- Distinct definitions of physical horizons in the appropriate primary literature, without assuming their equivalence or relevance to RCDS.

**No literature lookup, exact source-location check, or prior-art review is claimed in this list.** The checks done for the selected question under issue #78 are recorded in the next section. Later work must follow [research methodology](research-methodology.md) and [attribution policy](attribution-policy.md), supplying source versions and exact locators before promoting sourced terminology.

## Issue #78 preparation record (2026-12-15)

The following records the preparation phase before activation; its proposed decision and checklist assessment are historical. See the subsequent maintainer disposition below.

This section records the preparation work under [issue #78](https://github.com/cdcavell/RCDS/issues/78) for the narrow question selected above. The candidate target it describes is the one proposed in [issue #82](https://github.com/cdcavell/RCDS/issues/82). It is a **preparation record**: it checks sources and fixes a proposed scope. It does not prove anything, assign a claim class, activate RCDS-006 or create an investigation record. Everything below is subject to the separate activation decision.

### Sources checked

| Source | Locators checked | What it supplies | Version, method and limitations |
| --- | --- | --- | --- |
| [@birkhoff1948lattice] | Ch. II, §1, p. 16; Ch. I, §3, Theorem 2, p. 3; Ch. IV, §2, Theorem 4 and its proof, p. 51; Ch. I, §2, Example 6, pp. 2–3; Ch. II, §2, Example 4, p. 17 | p. 16: for a subset $X$ of a lattice, a chain of finite joins either reaches the least upper bound of $X$ or yields an infinite ascending chain; so if all chains are finite, every subset has a least upper bound and a greatest lower bound. Only the **join** version is written out; the meet version used here is its dual, by the Duality Principle (p. 3) and the remark on p. 16 that the dual of a lattice is a lattice with meets and joins interchanged. p. 51: subalgebras form a complete lattice. The statement for subspaces of a vector space is a sentence in the proof, which rests on the intersection of subalgebras being a subalgebra; there is no separately labelled corollary. pp. 2–3 and 17: partitions of a set ordered by refinement, and the meet of two partitions identifies exactly the pairs both identify. | Revised edition, AMS Colloquium Publications XXV, 1948. Read in the same Digital Library of India scan used for RCDS-005 (Internet Archive item `in.ernet.dli.2015.166886`), in its OCR text; title and copyright page checked; printed page numbers read from the OCR page markers. These were not compared with the rendered page images during the AI check. The maintainer (Christopher D. Cavell) then checked all five locators in the scan's page view on 2026-12-15 and recorded them as verified ([maintainer's verification comment on PR #83](https://github.com/cdcavell/RCDS/pull/83#issuecomment-7741507128)). Cite the printed edition only; the scan's rights were not established. |
| [@axler2024linear] | 2.37; 2.39; 3.13; 3.15 (2.32 also read; see below) | 2.37: a subspace of a finite-dimensional space has dimension at most that of the space. 2.39: a subspace of full dimension equals the whole space. Together they give the strict drop: if $U\subsetneq U'$ with $U'$ finite-dimensional, then $\dim U<\dim U'$ (a deduction, not a displayed result). 3.13: the null space of a linear map is a subspace. 3.15: a linear map is injective exactly when its null space is $\{0\}$; the proof was read. | Fourth edition (Springer, 2024). Read in the OCR text of an author-distributed PDF dated 13 December 2025 (Internet Archive item `linear-algebra-done-right_202602`). Issue #82 reports an author PDF dated 13 December 2026; the numbered locators above are the same in the 2025 version. The OCR drops boxed headings, so 3.13 and 3.15 were matched by their statements, proofs and the book's own cross-references ("by 3.15"). The convention that scalars are $\mathbf{R}$ or $\mathbf{C}$ is printed at the start of each chapter; the specific locator 1.6 cited in #82 could not be confirmed in this copy. The maintainer checked 2.37, 2.39, 3.13 and 3.15 on 2026-12-15 against the Springer open-access PDF ([maintainer's verification comment on PR #83](https://github.com/cdcavell/RCDS/pull/83#issuecomment-7741507128)). The text is CC BY-NC 4.0: paraphrase and cite; do not copy it into this CC BY 4.0 documentation. |

Issue #82 cites Axler 2.32 together with 2.37 for the strict drop. With 2.39 available, 2.32 is not needed; this is a choice of citation, not a disagreement with #82.

**Leads not relied on.** [@dieudonne1960foundations]: no locator was found for this question, so it is not used. G. Kemper, "Separating invariants", *Journal of Symbolic Computation* 44(9) (2009), 1212–1222, Theorem 2.1, appears to state that any subset $F$ of a finitely generated algebra of $K$-valued functions on a set, with $K$ a Noetherian commutative ring, contains a finite subset separating exactly the pairs $F$ separates. This was seen only in short automated excerpts of the author's 2007 preprint; **no person has read the theorem**, so it is not cited and not added to the bibliography. If it checks out, it would show that the finite reduction below comes from a chain condition rather than from linearity, which matters only for a later nonlinear scope.

### Search record and stopping point

Searches: those reported in issue #82 (finite intersections of kernels and subspaces; Birkhoff descending chains; Dieudonné on intersections of subspaces); Internet Archive catalogue searches for Birkhoff, Axler, Halmos (*Finite-Dimensional Vector Spaces*), Atiyah and Macdonald (*Introduction to Commutative Algebra*) and Derksen and Kemper (*Computational Invariant Theory*); and web searches for Kemper's "Separating invariants". Halmos and Atiyah–Macdonald were located but not read, because Birkhoff and Axler already cover the target and their full text could not be fetched in the checking environment. Hoffman–Kunze and Knapp (annihilators), surfaced in #82, were not selected. **Stopping point:** both sources for the target are checked; the set-theoretic formulation has an anchor in the same Birkhoff edition; the one general result found (Kemper) is recorded as a lead. Widening further would leave the approved scope. No inference about novelty or priority follows from this bounded search.

### First half of the question: no theorem needed

As the scoping note in issue #78 anticipated, the first half needs no cited theorem. For arbitrary maps, the joint map identifies $x,x'$ exactly when every component does, so its equivalence relation is the intersection of the component relations; it is injective exactly when that intersection is the equality relation on $X$. Birkhoff's partition lattice (pp. 2–3 and 17) supplies the standard language for this (the joint relation is the meet of the component partitions) but is cited as a formulation anchor only, not as a theorem.

### Proposed single reproduction target (from issue #82)

*Setting.* Real scalars; a finite-dimensional real vector space $V$ with $n=\dim V$; an index set $I$, possibly infinite; real vector spaces $W_i$, not necessarily finite-dimensional; linear maps $T_i:V\to W_i$. For $J\subseteq I$, $T_J(v)=(T_i(v))_{i\in J}$ in the algebraic product $\prod_{i\in J}W_i$ with componentwise operations, and $K_J=\bigcap_{i\in J}\ker T_i$, with the local conventions $K_\varnothing=V$ and the empty product a one-point (zero) space. These are local conventions; the kernel and dimension facts are from the sources above.

*Candidate statements to reproduce after activation (not findings):*

1. $\ker T_J=K_J$ for every $J\subseteq I$; hence $T_I$ is injective exactly when $K_I=\{0\}$.
2. There is a finite $J\subseteq I$ with $K_J=K_I$ and $|J|\le n-\dim K_I$. In particular, if $T_I$ is injective, some subfamily of at most $n$ of the given maps is already injective.
3. Each $T_i$ may be non-injective while $K_I=\{0\}$; individual non-injectivity is not needed for statement 2.

*Source mapping.* Statement 1 combines the product definition with Axler 3.13 and 3.15. Statement 2 is the dual of Birkhoff's p. 16 construction applied to the kernels inside the lattice of subspaces (p. 51), with termination and the bound from Axler 2.37 and 2.39. Neither source states statement 2 or the bound in this form; both are deductions for the later record to prove and classify.

*Quantifiers kept apart.*

- Injectivity of each component versus injectivity of the joint map.
- A pair-dependent witness ($\forall x\ne x'\ \exists i$) versus one finite family that works for every pair ($\exists$ finite $J\ \forall x\ne x'$). Statement 2 gives a finite $J$ with the same common kernel as the full family. It yields one uniformly separating finite family **only when $T_I$ is injective**; zero maps on a nonzero space satisfy statement 2 and have no separating subfamily.
- *Some* finite subfamily separates, versus *every* finite subfamily, versus *only the full family*. When $T_I$ is injective, statement 2 asserts the first only; it does not claim that $J$ is minimal, unique or computable.
- When $I$ is finite, statement 2 is immediate with $J=I$ except for the size bound. The substantive content is the infinite case and the bound.

### Candidate validation cases (after activation)

Issue #82 lists the cases: complementary coordinate maps on $\mathbb R^2$; repeated scalar multiples of one coordinate map; the infinite family $T_t(x,y)=x+ty$ for $t\in\mathbb R$; all coordinate maps on $\mathbb R^n$ (the bound $n$ is attained); finitely supported real sequences with all coordinate maps (the full family separates, no finite subfamily does, because a finite $J$ misses $e_m$ for any $m\notin J$; this is Birkhoff's infinite-chain alternative); and the degenerate cases $V=\{0\}$, empty $I$, zero maps, repeated maps and one injective map. During preparation, each case was checked by hand against the expected property in #82 and none disagreed. These checks are not proofs. Any later computational illustration must follow the C# policy (issue #45) and needs its own authorization.

### Set-theoretic parallel (deferred, not a second target)

For arbitrary maps on a **finite nonempty** set $X$, the same p. 16 argument in the partition lattice gives a finite subfamily $J$ whose joint relation equals the full family's joint relation $\equiv_I$, with the deduced bound $|J|\le|X/{\equiv_I}|-1$. This parallels $n-\dim K_I$. The subfamily separates every pair only if the full family does: constant maps on a two-element set have no separating subfamily. For $X=\varnothing$ the bound would be $-1$; there the empty subfamily already has the full family's (empty) relation and is trivially injective, so the case is stated separately. On an infinite set it fails in general: on $X=\mathbb N$, the indicator maps $O_k=\mathbf 1_{\{k\}}$ are each non-injective, together separate every pair, and no finite subfamily does. This is the set-level twin of the finitely supported sequence case. The linear dimension bound must not be used for arbitrary maps: for $n\ge 1$, $\mathbb R^n$ regarded only as a set has infinite descending chains of partitions. These are deductions recorded for a possible later scope decision, not targets of this preparation.

### Layers kept separate

| Layer | Status after this preparation |
| --- | --- |
| Set-theoretic exact separation | Formulation anchor located (Birkhoff); parallel statement recorded above; not a target. |
| Linear exact separation, finite-dimensional | The proposed single target. |
| Linear, infinite-dimensional | Boundary example only; no positive result sought. |
| Polynomial or Noetherian observations | Kemper lead, unchecked; deferred. |
| Approximate or stable recovery | Not searched. It needs norms, topology or a noise model, which the target excludes. |
| Operational or resource-bounded observation | Not searched. A joint map is a mathematical object; it does not mean the observations can be carried out together. |
| Causal boundaries and physical horizons | Not searched and excluded. A nonzero kernel, a nontrivial fibre or missing coordinates does not establish a horizon, and no information destruction or observer-independent limitation is inferred from representation-level loss. |

*Recovery.* Statement 2 implies that the full joint map $T_I$ factors through $T_J$: the assignment $T_J(v)\mapsto T_I(v)$ is well defined (and linear) on the image of $T_J$. That is recovery of a coarser map in the sense of the candidate refinement convention above, not recovery of the state $v$. It is noted as a possible corollary and excluded from the first target unless the maintainer adds it.

*Horizon terminology.* For this target, the word *horizon* is programme motivation only. No horizon criterion, positive or negative, is defined or assessed.

### Relationship to RCDS-005

The proposed target stands independently of RCDS-005: none of its statements, sources or validation cases uses the RCDS-005 record. The nearest RCDS-005 material is [D7](investigations/RCDS-005.md#d7-observations-and-their-comparison) and [P6](investigations/RCDS-005.md#p6-observation-comparison), whose coordinate projections on $\ell^2$ are an infinite-dimensional relative of the finitely supported boundary case. P6 compares the initial-segment projections $\pi_n$ with the full family and, in its *Combined observations* paragraph, also shows that no finite coordinate subfamily $P_F$ of $\ell^2$ is injective, by choosing an omitted coordinate. That is the $\ell^2$ counterpart of the finitely supported boundary case here. No RCDS-005 statement is imported: the boundary case is argued separately on finitely supported sequences. If a later record compares the two, it must cite the exact D7 or P6 statement, its local assumptions, classification and limitations, and inherit RCDS-005's provisional status while issue #21 is open. No conflict with the current RCDS-005 record was found, and RCDS-005 is not changed.

### What a negative or limited outcome would mean

If, after activation, statement 1 or 2 fails as formulated, the record should say so and identify which hypothesis or convention is at fault (for example the empty-family conventions or the bound), rather than adjusting the statement until it fits. A successful reproduction would establish only exact distinguishability under the stated algebraic hypotheses. It would say nothing about approximate, operational, causal or physical limitations, and the result is expected to be standard; no novelty is claimed.

### Maintainer decision (proposed)

**Recommendation: activate RCDS-006 for this single target, or revise the target first if the maintainer prefers. Activation is not recommended for anything broader.** Reasons: both sources are checked with exact locators; the statements are narrow, exact and independent of RCDS-005; and the exclusions keep causal and physical language out. This is a recommendation only; the decision rests with the maintainer.

- *Stopping condition.* The activated work stops when statements 1 to 3, the empty and degenerate cases, and the validation cases in issue #82 are written up and checked in the investigation record, or when one of them fails and the failure is recorded. Any extension (the set-theoretic parallel, recovery, nonlinear observations, approximate recovery, or any causal or horizon question) needs a new maintainer decision.
- *Next execution units if activated.* (1) An activation change creating `docs/investigations/RCDS-006.md` with these definitions, the source mapping and proof obligations for statements 1 to 3. (2) The proofs, with the empty-family conventions handled explicitly. (3) The validation cases, written out with exact witnesses. (4) Classification of each statement under the [research methodology](research-methodology.md), and a request for technically informed independent review.
- *Open choices for the maintainer.* Whether to keep real scalars only (the argument does not use them); whether the recovery corollary belongs in the first target; whether a check by someone other than the maintainer is wanted before activation (the maintainer checked the Birkhoff and Axler locators on 2026-12-15).

### Activation checklist assessment

None of the items below is marked complete. An item is not satisfied merely because a source was suggested or reviewed by an AI.

| Item | Assessment |
| --- | --- |
| 1 and 4 (checked primary literature with exact locators; source selection and conflicts) | Assessed together. Sources checked with exact locators by an AI agent; conflicts with #82 recorded (Birkhoff p. 51 has no labelled corollary; p. 16 is the join version; 2.39 for the strict drop; Axler version date). The maintainer then checked every Birkhoff and Axler locator on 2026-12-15 ([maintainer's verification comment on PR #83](https://github.com/cdcavell/RCDS/pull/83#issuecomment-7741507128)). **Open:** no check by anyone other than the maintainer; left unticked for the activation decision. |
| 2 (maintainer approval) | **Unmet.** Recommendation above. |
| 3 (reconciliation with RCDS-005) | Proposed as met for this target: no RCDS-005 statement is imported, and no conflict was found. Needs maintainer confirmation. |
| 5 (domain, observations, recovery strength, causal and physical structure) | Proposed above: finite-dimensional real domain, linear maps, exact separation; recovery excluded except as a noted corollary; causal and physical structure excluded. Needs maintainer confirmation. |
| 6 (*horizon* terminology) | Programme motivation only for this target; no criterion defined. Whether to rename the investigation is still open (open choice 8). |
| 7 (bounded questions, including a negative outcome) | Proposed above. Needs maintainer approval. |
| 8 (separate change creating the record) | **Unmet** by design. |

## Proposed activation checklist

Historical checklist as assessed during preparation. The subsequent dated disposition records the completed activation conditions without rewriting the original assessment.

These are conditions for a separate maintainer decision. None was marked complete by issue #55 or by this initial alignment with [issue #78](https://github.com/cdcavell/RCDS/issues/78). The [assessment under issue #78](#activation-checklist-assessment) leaves every item open. Issue #78 assesses the applicable conditions and records any that remain unmet or deferred; completing preparation does not itself authorize activation.

The first and fourth items both require checked primary literature with exact locators. They are assessed together under issue #78: the first concerns the selected narrow question and reproduction target, while the fourth concerns the source selection, verification and conflict documentation supporting that same bounded target. This does not authorize a broader literature search into the deferred topics above, including causal or physical horizons. If no suitable source can be verified within the approved scope, document the outcome and seek a maintainer decision before expanding the search or activating the investigation. The original overlapping checklist items are retained.

- [ ] The selected narrow question has checked primary literature with exact locators and a stated reproduction target.
- [ ] The maintainer explicitly approves activating RCDS-006; the 2026-12-15 decision approves preparation only.
- [ ] Proposed definitions are reconciled against the then-current RCDS-005 record; each imported claim has a precise link, classification and provisional dependency notice while issue #21 remains open.
- [ ] Primary literature has been selected and checked with exact locators, with unresolved conflicts documented. (Assessed together with the first item; see note above.)
- [ ] The intended domain, admissible observations, recovery strength and any causal/physical structures have been selected or explicitly excluded.
- [ ] The terms *horizon candidate* and *horizon* are either justified within a bounded question or omitted/renamed.
- [ ] Bounded questions, including a possible negative outcome, are approved without presuming a result.
- [ ] A **separate authorized change** creates `docs/investigations/RCDS-006.md` and updates its status only if activation is approved.

No proof obligations, findings, experiments, simulation, code, working-paper text or active investigation record are produced by this planning issue. Revisions should mark superseded proposals explicitly rather than silently rewriting them as discoveries.

## Maintainer disposition (2026-12-15)

The maintainer confirmed personal verification of the Birkhoff and Axler locators in [PR #83](https://github.com/cdcavell/RCDS/pull/83#issuecomment-7741507128), explicitly accepted the recommendation to finalize [issue #78](https://github.com/cdcavell/RCDS/issues/78) and authorized separate activation of RCDS-006. Issue #78 was closed as completed; this separate change records that decision and starts the [authoritative investigation record](investigations/RCDS-006.md).

Accepted decisions: retain real scalars and exact linear observation on a finite-dimensional domain; defer the recovery corollary and the set-theoretic parallel; keep the investigation title, with horizons as programme motivation only; accept the checked literature and scope without requiring an additional independent external literature review before activation. RCDS-005 is not a premise of this target and remains open for its independent review (#21). No proof, result or claim classification is accepted by this decision.

Activation checklist disposition (supersedes the historical unchecked assessment without deleting it):

- [x] Items 1 and 4: checked source locators, documented scope and conflicts, confirmed by the maintainer in PR #83; external review not a prerequisite for activation.
- [x] Item 2: explicit maintainer approval of this single activation.
- [x] Item 3: reconciled with RCDS-005 D7/P6; no claim imported and no conflict identified.
- [x] Item 5: real finite-dimensional domain, algebraic joint products and linear maps; exact separation only; recovery, approximate and operational observation and causal/physical structure excluded.
- [x] Item 6: title retained as programme motivation; no horizon term or criterion in the mathematical target.
- [x] Item 7: bounded question, negative outcomes and stopping condition accepted.
- [x] Item 8: separate activation change creates the authoritative record and updates the register (effective on merge).

No expansion of any other investigation, proof, implementation, simulation or manuscript change is included.

## Preparation and attribution

Prepared 2026-12-14 as a draft by **Microsoft 365 Copilot** at the maintainer's request for issue #55, using the issue text and the repository's existing policies and RCDS-005 definitions. This is substantive AI-assisted drafting, **not independent mathematical or literature review**. Christopher D. Cavell retains responsibility for deciding whether to accept, revise or activate any future investigation.

Revised 2026-12-14 with AI assistance (**Anthropic Claude**) at the maintainer's request, after a review against issue #55: a table row that the restriction notation broke on GitHub and on the site is repaired, the separations the issue requires for *causal boundary* and the non-implications it requires for observational equivalence are stated explicitly, the limitation modes it lists are named, an open choice on the meaning of *loss* is added, and the links to RCDS-005 P6, its provisional draft conclusions and issue #21 are added. No definition was strengthened and no finding was added. A second revision the same day, also with Claude and following the maintainer's review, corrects the drafting attribution to Microsoft 365 Copilot, labels the two candidate meanings of *loss* as Candidate A and Candidate B, and says that RCDS-005 material is checked again after RCDS-005 is settled rather than "after it closes".

Revised 2026-12-15 with AI assistance (**OpenAI Codex**) at the maintainer's request: records the decision that RCDS-005 no longer blocks bounded preparation; selects joint injectivity and finite separating subfamilies as the narrow preparation question; keeps RCDS-006 Exploratory and requires checked primary literature, precise scoping and a separate activation change; and requires any imported RCDS-005 statement to inherit its provisional review status. No source was checked, no investigation was activated and no finding or proof obligation was added.

Revised 2026-12-15 with AI assistance (**xAI Grok**) at the maintainer's request, in preparation for issue #78: the opening note now names both the completed planning issue #55 and the current preparation issue #78; the activation checklist notes the overlap between the first and fourth items (both requiring checked primary literature with exact locators) and states that they are assessed together, without deleting history. No literature was checked, no reproduction target was fixed, no investigation was activated and no finding was added.

Revised 2026-12-15 with AI assistance (**OpenAI ChatGPT**) at the maintainer's request during PR #80 review: clarified that the retained literature-search scopes are planning possibilities, that both overlapping activation items apply to the same bounded preparation target, and that an unsuccessful lookup requires a maintainer decision before scope expansion or activation. Clarified that checklist assessment is not activation. No source was checked, no finding or proof obligation was added, and no investigation status changed. This is an AI-assisted documentation review, not independent mathematical or literature review.

Revised 2026-12-15 with AI assistance (**Anthropic Claude**) at the maintainer's request during PR #80 review: named the AI tool in the Grok revision note consistently with the other notes, reworded the review status so it stays accurate after merge, and added a changelog entry. No source was checked, no finding or proof obligation was added and no investigation status changed.

Revised 2026-12-15 with AI assistance (**Anthropic Claude**) at the maintainer's request for issues #78 and #82: added the issue #78 preparation record (sources checked with locators, search record and stopping point, the single proposed target from issue #82 with its source mapping and quantifiers, the set-theoretic parallel, the separation of layers, the relationship to RCDS-005, a proposed maintainer decision and an activation checklist assessment), pointed the opening note and the literature-scope paragraph to it, and replaced "source locator pending" for the linear kernel with the checked Axler locators. The Birkhoff and Axler locators were checked by Claude in OCR text of Internet Archive copies; ChatGPT's earlier check reported in issue #82 used other copies. The maintainer then checked the Birkhoff and Axler locators on 2026-12-15 ([maintainer's verification comment on PR #83](https://github.com/cdcavell/RCDS/pull/83#issuecomment-7741507128)); that is a maintainer check, not independent external review. No proof was written, no claim class was assigned, no investigation was activated and RCDS-006 remains Exploratory. This is AI-assisted source checking, not independent mathematical or literature review.

Revised 2026-12-15 with AI assistance (**OpenAI ChatGPT**) at the maintainer's explicit request: recorded the closure of #78, the accepted bounded scope and the separate activation decision. Preserved the earlier planning assessment as history. No mathematical result or claim classification was added.

**Review status:** PR #80 revisions were accepted by the maintainer; PR #83 locators were personally verified by the maintainer, who subsequently accepted the bounded preparation scope and authorized activation. This records scope acceptance, not independent verification of a mathematical derivation. Not independently reviewed by an external source.
