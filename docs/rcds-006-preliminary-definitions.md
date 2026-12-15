# RCDS-006: Preliminary observation definitions (planning only)

> **Planning draft for [issue #55](https://github.com/cdcavell/RCDS/issues/55) and the current preparation under [issue #78](https://github.com/cdcavell/RCDS/issues/78); not an active investigation record.** RCDS-006 remains **Exploratory** and is the next bounded preparation priority in [RESEARCH_STATUS.md](../RESEARCH_STATUS.md). The maintainer decision of 2026-12-15 removed RCDS-005 as a programme-wide gate and authorized the preparation described below; it did not activate RCDS-006, create proof obligations or authorize findings. This document supplies candidate definitions and scope controls, not claims of novelty, an approved horizon criterion or an authoritative investigation record.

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
| **Linear kernel** | Only if $X,Y$ are vector spaces and $O$ is linear: $\ker O=\{x\in X:O(x)=0_Y\}$. | Local use of standard terminology; source locator pending | Vector-space structure, zero vector, linearity. For arbitrary maps, say *fiber* instead. |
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

**No literature lookup, exact source-location check, or prior-art review is claimed here.** Later work must follow [research methodology](research-methodology.md) and [attribution policy](attribution-policy.md), supplying source versions and exact locators before promoting sourced terminology.

## Proposed activation checklist

These are conditions for a separate maintainer decision. None was marked complete by issue #55 or by this initial alignment with [issue #78](https://github.com/cdcavell/RCDS/issues/78). Issue #78 assesses the applicable conditions and records any that remain unmet or deferred; completing preparation does not itself authorize activation.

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

## Preparation and attribution

Prepared 2026-12-14 as a draft by **Microsoft 365 Copilot** at the maintainer's request for issue #55, using the issue text and the repository's existing policies and RCDS-005 definitions. This is substantive AI-assisted drafting, **not independent mathematical or literature review**. Christopher D. Cavell retains responsibility for deciding whether to accept, revise or activate any future investigation.

Revised 2026-12-14 with AI assistance (**Anthropic Claude**) at the maintainer's request, after a review against issue #55: a table row that the restriction notation broke on GitHub and on the site is repaired, the separations the issue requires for *causal boundary* and the non-implications it requires for observational equivalence are stated explicitly, the limitation modes it lists are named, an open choice on the meaning of *loss* is added, and the links to RCDS-005 P6, its provisional draft conclusions and issue #21 are added. No definition was strengthened and no finding was added. A second revision the same day, also with Claude and following the maintainer's review, corrects the drafting attribution to Microsoft 365 Copilot, labels the two candidate meanings of *loss* as Candidate A and Candidate B, and says that RCDS-005 material is checked again after RCDS-005 is settled rather than "after it closes".

Revised 2026-12-15 with AI assistance (**OpenAI Codex**) at the maintainer's request: records the decision that RCDS-005 no longer blocks bounded preparation; selects joint injectivity and finite separating subfamilies as the narrow preparation question; keeps RCDS-006 Exploratory and requires checked primary literature, precise scoping and a separate activation change; and requires any imported RCDS-005 statement to inherit its provisional review status. No source was checked, no investigation was activated and no finding or proof obligation was added.

Revised 2026-12-15 with AI assistance (**xAI Grok**) at the maintainer's request, in preparation for issue #78: the opening note now names both the completed planning issue #55 and the current preparation issue #78; the activation checklist notes the overlap between the first and fourth items (both requiring checked primary literature with exact locators) and states that they are assessed together, without deleting history. No literature was checked, no reproduction target was fixed, no investigation was activated and no finding was added.

Revised 2026-12-15 with AI assistance (**OpenAI ChatGPT**) at the maintainer's request during PR #80 review: clarified that the retained literature-search scopes are planning possibilities, that both overlapping activation items apply to the same bounded preparation target, and that an unsuccessful lookup requires a maintainer decision before scope expansion or activation. Clarified that checklist assessment is not activation. No source was checked, no finding or proof obligation was added, and no investigation status changed. This is an AI-assisted documentation review, not independent mathematical or literature review.

Revised 2026-12-15 with AI assistance (**Anthropic Claude**) at the maintainer's request during PR #80 review: named the AI tool in the Grok revision note consistently with the other notes, reworded the review status so it stays accurate after merge, and added a changelog entry. No source was checked, no finding or proof obligation was added and no investigation status changed.

**Review status:** reviewed by the maintainer (Christopher D. Cavell), including the PR #80 revisions, which the maintainer accepts by merging that pull request; not independently reviewed by an external source.
