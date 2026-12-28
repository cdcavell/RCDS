# RCDS-016 — Overlap check and typing of the undirected-tree model

Phase 0A, 2026-12-28, for [#457](https://github.com/cdcavell/RCDS/issues/457) under [#456](https://github.com/cdcavell/RCDS/issues/456). **Proposed, unregistered, planning only; not independently reviewed.** Freezing a candidate for screening is not selecting or activating a research target.

**Recommendation: C0 (no suitable bounded target), subject to maintainer decision.** The candidate is well typed, and its answer follows at once from reversal of the two possible output tuples. A unique diameter path is determined by adjacency, but only up to reversal. The stated criterion never singles out one direction: either both directions are invariant or neither is. No material question is left for a hand-check.

## Frozen model and candidate

**Family.** Let $\mathcal T$ be the finite simple undirected unweighted trees on 4 to 7 vertices. A tree is a connected graph without cycles. Every such tree is admitted, and trees are compared by ordinary graph isomorphism.

**Three objects kept apart.**

1. $D(T)$ is the set of diameter paths of $T$: the paths with the greatest number of edges, each taken as an undirected path. A path and its reverse are the same element. $D(T)$ is never empty.
2. When $D(T)$ has exactly one element, that element is $P$, the unique undirected diameter path. When $D(T)$ has several, the rule gives **no output**. That is a failure of this rule, not proof that no other rule could work.
3. $P$ can be written as two ordered vertex tuples, $p=(p_0,\ldots,p_L)$ and its reverse $\bar p=(p_L,\ldots,p_0)$. They differ, because a tree on at least three vertices has $L\geq2$. Each is a *directed traversal* of $P$.

**Isomorphism action.** An isomorphism $h:T\to T'$ sends a tuple to $h(p)=(h(p_0),\ldots,h(p_L))$. A tuple is *invariant* when $\varphi(p)=p$ for every automorphism $\varphi$ of $T$. The same edges in the opposite order do not count as the same tuple.

**L16 (candidate, as posed in #456).** For a tree with a unique diameter path $P$, a directed traversal of $P$ is invariant under all automorphisms exactly when no automorphism exchanges the endpoints of $P$. If it is invariant, does the input and criterion determine one direction, or are both traversals equally invariant?

## Input ledger

| Status | Items |
| --- | --- |
| Supplied | Unmarked adjacency; the family and its size bound; ordinary isomorphism as the comparison; the criterion “greatest number of edges, and only if unique” |
| Derived | Graph distance as an edge count; $D(T)$; $P$ when unique; the pair $\{p,\bar p\}$ |
| Excluded | Names, vertex order, edge direction, root or start, coordinates, clock, history, any endpoint convention |
| Output only | Positions $0,\ldots,L$. They describe a proposed tuple and are never read from the input |

Comparing path lengths uses the order of the integers. It is a static comparison of counts and puts no order on vertices.

## Typing check

*The path is determined.* An automorphism preserves path lengths, so it permutes $D(T)$. If $P$ is the only element, every automorphism maps $P$ to itself.

*Two possible actions.* An isomorphism of a path to itself is either the identity or the reversal. Indeed, once the image of an endpoint is fixed, its successive neighbors along the path are forced. So each automorphism $\varphi$ gives $\varphi(p)=p$ or $\varphi(p)=\bar p$, and the second happens exactly when $\varphi$ exchanges the endpoints. This proves the first sentence of L16.

*The count is zero or two, never one.* If $\varphi(p)=p$, then $\varphi(\bar p)=\bar p$, and conversely.

| Case | Invariant traversals | Reading |
| --- | --- | --- |
| Some automorphism exchanges the endpoints | 0 | No direction respects the symmetry |
| No automorphism exchanges the endpoints | 2 | Both directions respect it equally |

*Invariant tuple versus rule across the family.* A rule $s$ on an isomorphism-closed domain of trees with unique diameter paths, if it picks a traversal for every tree in that domain, must satisfy $s(T')=h(s(T))$ for every isomorphism $h:T\to T'$, so that it cannot depend on labels. On one isomorphism class there is no such rule in the first case. In the second there are exactly two: choose either traversal on one representative and carry it along isomorphisms. The result is well defined because automorphisms fix the chosen tuple. So such a rule can exist without being forced, and swapping the choice gives an equally valid rule. The selector is necessarily partial wherever the frozen unique-path rule has no output or an endpoint-exchanging automorphism prevents an invariant traversal.

The argument uses only that $P$ is unique and has at least one edge. The size bound plays no other part, so moving to another tree in the family cannot produce a count of one. No classification of the trees by these cases was attempted; that belongs to the controls of #458, and the recommendation does not depend on it.

## What would count as a structurally determined direction

For this model, a direction is structurally determined only if the supplied input and criterion leave **exactly one** invariant traversal. The four notions named in #457 then separate as follows.

| Notion | Status here |
| --- | --- |
| Mathematical arrangement | Determined when $P$ is unique: which vertices lie on $P$ and which lie between which, up to reversal |
| Existence of an invariant directed tuple | Conditional: holds exactly when no automorphism exchanges the endpoints |
| Unique direction under the criterion | Never. The criterion treats a path and its reverse alike |
| Actual succession or time | Not in the model. No state, event, step or clock is present |

An asymmetric tree may let its endpoints be told apart from adjacency alone. That gives a *difference* between the ends, not a *start*. Where adjacency distinguishes the endpoints, a preference such as “nearer to a uniquely distinguished branch first” versus “farther first” (when the distances differ) can define an equivariant selection on the applicable domain. An order on distinguishing canonical codes similarly needs a declared comparison. These are additional selection conventions, not consequences of the frozen criterion. A named endpoint instead supplies extra marked data and is excluded; it need not define an equivariant rule on the original unmarked trees.

This is a statement about one criterion. It is not a claim that no structural rule of any kind could determine a direction.

## Overlap with earlier records

| Earlier record | Bearing on L16 |
| --- | --- |
| RCDS-008: [base-data and structural-determination gates](rcds-008-preliminary-definitions.md#non-circularity-gates), [C1](rcds-008-preliminary-definitions.md#c1-self-embedding-and-a-non-stabilizing-image-chain), [C2](rcds-008-preliminary-definitions.md#c2-choice-relative-accessible-regions), [C0 decision](rcds-008-preliminary-definitions.md#maintainer-decision-c0-no-suitable-target-issue-224) | Gate 1 already warns that an orientation may be hidden in the input; Gate 3 asks for determination rather than selection. C1 supplies a self-map and count, and C2 compares vantages. L16 has none of these |
| RCDS-009: [chain and selection criteria](rcds-009-preliminary-definitions.md#exact-chain-and-selection-criteria-proposed-not-adopted), [symmetry and provenance tests](rcds-009-preliminary-definitions.md#typed-symmetry-and-provenance-tests-local-planning-criteria), [C0 decision](rcds-009-preliminary-definitions.md#maintainer-decision-c0-no-suitable-bounded-target-issue-241) | **Closest overlap.** It already states that “Invariance alone is not determination” and that neither asymmetry nor equivariance alone “establishes a preferred arrow”. L16 is a small instance of that distinction |
| RCDS-001: [Q4, the guarded solution](investigations/RCDS-001.md#q4-exactly-one-guarded-solution), [failure checks](investigations/RCDS-001.md#failure-checks-without-the-guard) | Stream positions and the guard are supplied, and the solution is built along them. Positions in L16 are output only |
| RCDS-007: [declared inputs](investigations/RCDS-007.md#source-definitions-and-declared-inputs), [O3, status of order](investigations/RCDS-007.md#o3-a2-and-the-status-of-order) | Conditions on a chosen clock with a supplied parameter and sign. O3 finds the order not derived. L16 has no clock |
| RCDS-010: [proposal](rcds-010-preliminary-definitions.md#proposal-premise-reversal-and-limits-2026-12-21), [kinds of temporal structure](rcds-010-preliminary-definitions.md#alternative-types-for-a-primitive-temporal-structure) | Allows time as a primitive. L16 declares none |
| RCDS-011: [pointed description](rcds-011-preliminary-definitions.md#decision-on-the-meaning-of-from-within), [selection and symmetry](rcds-011-preliminary-definitions.md#selection-authority-and-symmetry) | Its root is supplied. It already uses the same test: a selector must commute with isomorphisms, and a symmetry without a fixed choice rules one out |
| RCDS-013: [definitions D1–D7](rcds-013-preliminary-definitions.md#definitions), [what “order” means](rcds-013-preliminary-definitions.md#what-order-means-here) | The order, the change rule and the order of composition are supplied. L16 has no change rule or history |
| RCDS-015: [frozen model](rcds-015-overlap-check.md#frozen-model-and-input-ledger), [closeout](rcds-015-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-452) | Also works from unmarked graphs without labels or history, but recovers a graph type, not a sequence |

**Finite path versus infinite region chain.** RCDS-008 and RCDS-009 sought an unending chain of accessible regions, each properly inside the next. Proper inclusion is one-way, so such a chain comes with an inclusion direction once it exists. L16 asks for less, a finite path with no regions, but adjacency is two-way and supplies no direction. L16 is therefore not a small case of that chain, and its answer does not affect either C0.

**Limits of this check.** Only the passages linked above were compared. RCDS-012, RCDS-014 and the expansion records were not. The passages do not state L16 itself; that is an observation about them, not a claim of novelty. Tree diameters and automorphism actions are standard topics, so L16 is probably elementary known material. That is an expectation, not a checked attribution: no external source was searched or opened.

## Contribution risk and recommendation

The candidate reduces to a reversal involution on the two output tuples; the induced automorphism action is either trivial or exchanges the pair. The local argument above settles both parts of it by unfolding the definitions. It is a planning consequence, not a source-attributed reproduction or a research proof obligation; no outside theorem is used. What remains is one of the following, and none justifies Phase 0B:

- sorting the trees on 4 to 7 vertices into the two cases, which is bookkeeping;
- choosing between the two directions, which is a convention;
- adding a criterion that tells a path from its reverse, which would change the frozen selection rule (and would require a separate decision even if the tree family were retained).

The model is not ill typed or blocked, so Revise/defer does not fit. C0 would record that this bounded target is unsuitable. It would not say that L16 is false, that sequence cannot arise from structure, or anything about time.

**Answer to the motivating question, in this model only.** Undirected connections can fix a nontrivial arrangement, a path, when the longest path is unique. They do so only up to reversal. This criterion does not say which end comes first.

## Review priority and next step

Public GitHub status checked 2026-12-28. Private reports would not be visible.

| Issue | Public status |
| --- | --- |
| [#89](https://github.com/cdcavell/RCDS/issues/89), RCDS-006 | Open; three comments on scope and preparation, no independent human report found |
| [#204](https://github.com/cdcavell/RCDS/issues/204), RCDS-007 | Open; one preparation comment, no independent human report found |
| [#232](https://github.com/cdcavell/RCDS/issues/232), RCDS-008 Phase 0 | Open; no comments |
| [#315](https://github.com/cdcavell/RCDS/issues/315), RCDS-013 Phases 0A–0H | Open; no comments |
| [#207](https://github.com/cdcavell/RCDS/issues/207), coordination | Open; no comments. It coordinates these gates and is not itself a review |

These reviews come before optional RCDS-016 work. No review scope changes and no outreach is made.

If the maintainer accepts C0, the next step is the closeout [#460](https://github.com/cdcavell/RCDS/issues/460) on separate instruction, with [#458](https://github.com/cdcavell/RCDS/issues/458) and [#459](https://github.com/cdcavell/RCDS/issues/459) left unstarted. Whether RCDS-016 is then retired unregistered is a separate decision. This note enacts neither, and it changes no register entry, investigation record, research status, site page, preprint, laboratory, code or earlier disposition.

Prepared with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request. The issue text it answers was drafted with OpenAI ChatGPT. OpenAI ChatGPT reviewed and clarified the selection-rule domain, provenance and scope. This is not independent human review.
