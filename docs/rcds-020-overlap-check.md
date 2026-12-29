# RCDS-020 — Overlap check and typing of the edge-slide model

Phase 0A, 2026-12-29, for [#490](https://github.com/cdcavell/RCDS/issues/490) under [#489](https://github.com/cdcavell/RCDS/issues/489). **Proposed, unregistered, planning only; not independently reviewed.** Freezing a candidate for screening is not selecting or activating a research target.

**Closed out on merge of [PR #495](https://github.com/cdcavell/RCDS/pull/495).** The maintainer accepted C0 and separately chose retirement without registration on 2026-12-29; retirement takes effect on merge; see the [closeout](#closeout-c0-no-suitable-bounded-target-issue-493). The text between this line and that section is the Phase 0A note as merged and is kept as history, including its original recommendation.

**Recommendation: C0 (no suitable bounded target), subject to maintainer decision.** The model is well typed, and the effect asked about is real in it: a slide can change which new partners a vertex could gain next while that vertex's own links stay the same. The exact condition fits in a four-row table and follows from the definitions in a few lines. The general pattern is already in RCDS-012 and RCDS-013, and no material question is left for more hand controls or a source audit.

## Frozen model and candidate

**State.** Fix a set $V$ with 4, 5 or 6 elements. A state is a connected simple undirected graph $G=(V,E)$. There are no other state variables.

| Object | Definition |
| --- | --- |
| Direct reading | $N_G(x)=\{y:xy\in E\}$ |
| Potential partners | $P_G(x)=\{z\ne x:\ xz\notin E,\ N_G(x)\cap N_G(z)\ne\varnothing\}$, the vertices at distance exactly two |
| Eligible triples | $A(G)$, the ordered triples $(a,b,c)$ of distinct vertices with $ab,bc\in E$ and $ac\notin E$ |
| Slide | For $(a,b,c)\in A(G)$, the graph $G'$ with edge set $E'=(E\setminus\{bc\})\cup\{ac\}$ |
| Transition relation | $G\to G'$ when some triple in $A(G)$ gives $G'$. It is a relation, not a function: nothing selects the triple |
| Literal comparison | Equality of edge sets, and of $N$ and $P$ as subsets of the fixed $V$ |
| Unmarked and marked comparison | Graph isomorphism, and graph isomorphism that carries the marked vertex $x$ to the marked vertex |

An edge is *read as* a realized, symmetric observational relationship between its ends. That reading is a stipulation. No step below uses it.

**L20 (candidate, as posed in #489).** Let $(a,b,c)\in A(G)$ and $x\notin\{a,b,c\}$. Then $N_{G'}(x)=N_G(x)$, while $P_{G'}(x)$ and $P_G(x)$ can differ. They can differ only at $a$, $b$ or $c$, and the exact condition is to be found.

## Input ledger

| Status | Items |
| --- | --- |
| Supplied | $V$; the initial $E$; the reading of an edge as an observational relationship; the direct query $N$; the definition of a potential partner; the slide rule; the comparison conventions |
| Derived from $E$ | $N_G$, $P_G$ and $A(G)$; whether any slide is possible |
| Realization information | Which eligible triple is used. The graph does not fix it |
| Bookkeeping | Vertex names; the marked $x$, which is a comparison vantage and not an input to the rule |
| Excluded | An external observer, hidden state, stored history, clock, probability, scheduler, a derivation of the vertices, the initial graph or the rule |

Three things must be kept apart: the links $x$ has, the links $x$ could gain in one slide, and the slide that actually happens. $N_G(x)$ is the first. $P_G(x)$ describes the second and is not determined by $N_G(x)$ alone in general, as the path witness below shows even with the carrier fixed. This is not a claim that every direct reading is insufficient: for example, if $N_G(x)=V\setminus\{x\}$, no new partner is possible. Neither query supplies the identity of the realized triple.

## Typing check

**The slide stays in the state space.** $ac$ is a new edge between distinct vertices, so $G'$ is simple. Any walk that used $bc$ can go through $b,a,c$ instead, so $G'$ is connected. The vertex set and the number of edges are unchanged.

**Reverse.** In $G'$ we have $ba,ac\in E'$ and $bc\notin E'$, so $(b,a,c)\in A(G')$, and its slide returns $G$. This is one more use of the same rule, not a claim about physical reversibility.

**Renaming.** The definitions mention only edges, non-edges and equality of vertices. A bijection $h$ of $V$ therefore carries $A(G)$, $N_G$, $P_G$ and every slide to those of $h(G)$. No name, order or mark enters the rule.

**When no slide exists.** $A(G)=\varnothing$ exactly when $G$ is complete. If two vertices are not adjacent, a shortest path between them starts with three vertices that form an eligible triple. In a complete graph no $ac$ is missing. A complete graph has no next state under the relation. That is neither an invalid update nor a fixed point of a function. Since the number of edges is constant, no slide leads into a complete graph, so every other state always has a next one.

**What $P$ says about the next step.** $z\in P_G(x)$ exactly when $(x,y,z)\in A(G)$ for some $y$. That slide gives $x$ the new link $xz$ and keeps $xy$. So $P_G(x)$ is exactly the set of new neighbors that $x$ could gain in one slide. This restates the definitions. It says nothing about which slide happens, or about longer sequences.

## Screen of L20

Write $N=N_G(x)$.

**The direct reading.** The slide changes three neighborhoods: $a$ gains $c$, $b$ loses $c$, and $c$ exchanges $b$ for $a$. So the direct reading of a vertex is unchanged exactly when the vertex is outside $\{a,b,c\}$.

**Where $P$ can change.** Let $x\notin\{a,b,c\}$. Membership of $z$ in $P(x)$ depends only on $N$ and $N(z)$. Neither changes when $z\notin\{a,b,c\}$. For the other three, only these common neighbors of $x$ and $z$ can appear or disappear:

- $z=a$: $c$ appears, if $c\in N$.
- $z=b$: $c$ disappears, if $c\in N$.
- $z=c$: $b$ disappears, if $b\in N$, and $a$ appears, if $a\in N$.

**Criterion.** A $z$ in $N$ is never a potential partner, before or after. Going through the possible sets $N\cap\{a,b,c\}$ gives every case:

| $N\cap\{a,b,c\}$ | Change in the potential partners of $x$ |
| --- | --- |
| $\{a\}$ | $c$ enters exactly when $N\cap N_G(c)=\varnothing$ |
| $\{b\}$ | $c$ leaves exactly when $N\cap N_G(c)=\{b\}$ |
| $\{c\}$ | $a$ enters exactly when $N\cap N_G(a)=\varnothing$; separately, $b$ leaves exactly when $N\cap N_G(b)=\{c\}$ |
| None, two or all three | No change |

*Argument.* In row $\{a\}$, $b$ keeps the common neighbor $a$, and $c$ gains $a$. In row $\{b\}$, $a$ keeps the common neighbor $b$, and $c$ loses $b$. In row $\{c\}$, $a$ gains $c$ and $b$ loses $c$. The stated conditions say that no other common neighbor exists, before the slide for an entry and after it for a loss. With $N\cap\{a,b,c\}$ empty, no common neighbor changes. With $\{a,b\}$, $c$ loses $b$ and gains $a$, so it stays a potential partner. With $\{a,c\}$, only $b$ is outside $N$, and it keeps $a$. With $\{b,c\}$, only $a$ is outside $N$, and it already has $b$. With all three, none is outside $N$. ∎

**Consequences.** A change needs $x$ to be linked to exactly one of the three participants. At most one potential partner enters and at most one leaves. In row $\{c\}$ both can happen, so an unchanged *number* of partners would not show an unchanged *set*.

**Assumptions.** Only the simple graph, the slide and $x\notin\{a,b,c\}$ are used. Connectedness and the size bounds are not used in the criterion, so a larger finite family would change nothing here.

**What would refute it.** A slide and an outside vertex $x$ for which some partner enters or leaves against the table, or for which $N(x)$ changes.

## One witness: the four-vertex path

This is the gain and loss control of #489. Start from the path $x-a-b-c$ and use the triple $(a,b,c)$.

| | Before | After |
| --- | --- | --- |
| Edges | $xa,ab,bc$ | $xa,ab,ac$ |
| Direct reading $N(x)$ | $\{a\}$ | $\{a\}$ |
| Potential partners $P(x)$ | $\{b\}$ | $\{b,c\}$ |
| Degrees | $1,1,2,2$ | $1,1,1,3$ |

- **Gain.** $N\cap\{a,b,c\}=\{a\}$ and $c$ has no neighbor in $N$ before the slide, so the first row of the table applies and $c$ enters.
- **It enables an actual step.** After the slide, $(x,a,c)$ is eligible and gives the edges $xa,ab,xc$. Now $N(x)=\{a,c\}$: the direct links of $x$ change at the second step. Before the first slide no single slide could link $x$ and $c$, because they had no common neighbor.
- **Loss.** The reverse triple $(b,a,c)$ returns the path. Its middle vertex is $a$, and $a$ is the only common neighbor of $x$ and $c$, so the second row applies and $c$ leaves. The slide $(x,a,c)$ is then no longer eligible.
- **Not an effect of names.** The degree lists differ, so the two graphs are not isomorphic. The number of potential partners of $x$ also differs, so they differ as graphs with $x$ marked.

This one graph settles that the effect occurs. A literal edit need not change the isomorphism type, however: the triple $(x,a,b)$ on the same path gives the path $a-x-b-c$.

**Controls not run.** The five-vertex swap, the alternate-witness graph and separate relabelings from #489 were not worked. The terminal case $K_4$ is covered by the general argument above.

## Overlap with earlier records

| Earlier record | Bearing on L20 |
| --- | --- |
| RCDS-013 expansion: [TD3 and TD4](rcds-013-expansion-preliminary-definitions.md#common-definitions), [rewiring RW](rcds-013-expansion-preliminary-definitions.md#rw-rewiring-of-one-covering-pair) | **Closest overlap in the rule.** A state with a set of allowed steps computed from that state alone, and a rule that replaces one relation by another, are already defined there, for finite orders. The slide is a different rule on undirected graphs, but of the same kind |
| RCDS-013 expansion: [RH3](rcds-013-expansion-preliminary-definitions.md#do-updates-commute) | One rewiring can make another inadmissible. That a step changes which steps are possible next is therefore already recorded |
| RCDS-013 expansion: [TS7](rcds-013-expansion-preliminary-definitions.md#statements), [readings before and after](rcds-013-expansion-preliminary-definitions.md#recovery-matrix-readings-before-and-after) | **Closest overlap in the reading.** A step can leave the view from a marked element unchanged. One example there even rewires $bc\to ac$ on $\{ab,bc\}$, unseen from an isolated mark. The linked passages do not ask what such a step does to the later options *of the marked element* |
| RCDS-012: [determination](rcds-012-preliminary-definitions.md#baseline-definitions) | **Closest overlap in the logic.** Take the marked graph $(G,x)$ as full model, $N_G(x)$ as baseline and $P_G(x)$ as target. The witness is one pair with equal baselines and different targets, which is that record's refutation of determination. Its table also separates the option set, the selected token and the realized outcome |
| RCDS-011: [model and reading](rcds-011-preliminary-definitions.md#declared-model-and-observation-signature-l-unless-marked-s), [determination](rcds-011-preliminary-definitions.md#structural-equivalence-determination-and-reconstruction-local-planning-vocabulary) | Same test for a graph seen from one vertex: a property is identifiable when it is constant on models with equal readings. The reading there is a complete walk view, far richer than $N_G(x)$, and nothing is updated |
| RCDS-011 expansion: [definitions](rcds-011-expansion-preliminary-definitions.md#definitions) | Paired descriptions of one fixed structure. No update |
| RCDS-006: [P1](investigations/RCDS-006.md#p1-product-linearity-and-joint-injectivity); expansion: [four cases](rcds-006-expansion-preliminary-definitions.md#the-four-cases), [comparison](rcds-006-expansion-preliminary-definitions.md#rcds-013-phase-e5-324) | The four cases compare two inputs under one fixed linear update; L20 follows one state through one step. The expansion already separates “the reading changed” from “the distinction changed”. Nothing here is linear |
| RCDS-008: [vocabulary](rcds-008-preliminary-definitions.md#provisional-mathematical-vocabulary), [gates](rcds-008-preliminary-definitions.md#non-circularity-gates) | $P_G(x)$ is a region fixed by a structure and a vantage, defined without time, as Gate 2 asks. It is not a horizon, and the sequence of slides is not a derived order |
| RCDS-017: [typing check](rcds-017-overlap-check.md#typing-check) | Separates possible values from one selected value. The same caution applies to $A(G)$ and the realized triple |
| RCDS-018: [what the description determines](rcds-018-overlap-check.md#what-the-description-determines); RCDS-019: [what the graph determines](rcds-019-overlap-check.md#what-the-graph-determines) | There the rule is unknown and partly constrained by the structure. Here the rule is supplied, and only its eligible uses depend on the state. That is not a derived law |

**Limits of this check.** Only the linked passages were compared. They do not state the four-row criterion. That is an observation about them, not a claim of novelty.

## Classification and materiality

| Item | Status |
| --- | --- |
| Typing, reverse slide, terminal case | Elementary consequences, *derived from local definitions* |
| L20 and the four-row criterion | Elementary consequence, *derived from local definitions*. A planning argument, not a reproduction or a discharged proof obligation |
| The path witness | Hand illustration of one graph |
| Attribution | Unresolved. Moving an edge along an adjacent edge, and updating distance-two pairs after one edge changes, are expected to be familiar graph theory. That is an expectation, not a checked attribution |
| Sources | None searched or opened |
| Candidate novelty | None claimed |

The candidate passes as worded: the direct reading is unchanged, the possible next steps differ, and the difference survives isomorphism. #489 also names elementary two-step bookkeeping as a reason for an early C0, and that is what was found.

- **The effect is built into the two definitions.** $N$ looks one link away and $P$ looks two links away. A change of a link two steps away can alter the second and not the first. The table lists when alternative common neighbors prevent it.
- **The recursion is reapplication.** Eligibility is recomputed from the new graph each time. No further property of repeated slides follows from L20, and asking for one would be a different question.
- **The observational reading does no work.** The proof is the same if edges are called links, roads or friendships. The model therefore gives no evidence that observation constitutes a structure.
- **Hand controls (#491).** The remaining controls would illustrate rows already argued in general. No witness or gap in the criterion is open.
- **Source check (#492).** It could supply credit for a known argument. No material source-comparison question was identified.

Revise/defer needs a precise unresolved gap, and none was found. C0 would record that this bounded target is unsuitable. It would not say that L20 is false. Other graph families, observations or rules would be new proposals, and #489 excludes substituting them here.

## Answer to the central question, in this model only

*Under what conditions can a structure be constituted entirely by internal observational relationships, such that changes in those relationships recursively transform the structure and its subsequent observational possibilities?*

- **Constituted entirely by relationships: by convention only.** The changing state is just the set of links, because the model was set up that way. The vertices, the first set of links and the rule were supplied.
- **Changes transform the structure: yes, immediately.** The links are the state, so changing a link changes the state.
- **Changes transform later possibilities: sometimes.** For a vertex not taking part in the slide, this happens exactly under the conditions in the table. Its own links do not show it.

This says nothing about observation in general, consciousness, physical time, causality or the origin of any structure.

## Review priority and next step

Public GitHub status checked 2026-12-29. Private reports would not be visible.

| Issue | Public status |
| --- | --- |
| [#89](https://github.com/cdcavell/RCDS/issues/89), RCDS-006 | Open; three comments on scope and preparation, no independent human report found |
| [#276](https://github.com/cdcavell/RCDS/issues/276), RCDS-011 Phases 0–5 | Open; no comments |
| [#312](https://github.com/cdcavell/RCDS/issues/312), RCDS-012 Phase 0 | Open; no comments |
| [#315](https://github.com/cdcavell/RCDS/issues/315), RCDS-013 Phases 0A–0H | Open; no comments |
| [#207](https://github.com/cdcavell/RCDS/issues/207), coordination | Open; no comments. It coordinates these reviews and is not itself one |

These reviews come before optional RCDS-020 work. No review scope changes and no outreach is made.

If the maintainer accepts C0, the next step is the closeout [#493](https://github.com/cdcavell/RCDS/issues/493) on separate instruction, with [#491](https://github.com/cdcavell/RCDS/issues/491) and [#492](https://github.com/cdcavell/RCDS/issues/492) left unstarted. Whether RCDS-020 is then retired unregistered is a separate decision. This note enacts neither, and it changes no register entry, investigation record, research status, site page, preprint, laboratory, code or earlier disposition.

Prepared with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request. The issue text it answers was drafted with OpenAI ChatGPT. OpenAI ChatGPT reviewed this planning note and clarified that direct readings do not determine possible partners in general, rather than in every individual case. The mathematics was worked by hand; no research computation was performed. This is not independent human review.

## Closeout: C0, no suitable bounded target (issue #493)

**Decision date:** 2026-12-29. **Disposition:** C0, accepted by Christopher D. Cavell. **Lifecycle on merge of this closeout:** retired unregistered, by the same maintainer's separate decision; until then RCDS-020 remains proposed and unregistered. **Review:** not independently reviewed. **Work done:** Phase 0A and this closeout only.

After merging [PR #494](https://github.com/cdcavell/RCDS/pull/494), the maintainer wrote “I accept C0. Please retire RCDS-020 unregistered, work issue #493 and close #491 and #492 as not planned.” The evidence is the Phase 0A note above, merged in [`ae53844`](https://github.com/cdcavell/RCDS/commit/ae5384418f8b7715085b6592c0cc30f6ebd8c6e4).

**Two decisions.** C0 says that no suitable bounded target was found. Retirement ends the proposal without a register entry. The second does not follow from the first; here the maintainer stated both.

### Plain-language answer

The central question was: under what conditions can a structure be constituted entirely by internal observational relationships, such that changes in those relationships recursively transform the structure and its subsequent observational possibilities? For this model only:

- **What was supplied?** The points, the first set of links, the reading of each link as an observational relationship, and one rule: among three distinct points, a point linked to a second point may link to one of the second point's neighbors only if it is not already linked to that neighbor. The neighbor gives up its link to the second point in exchange, while the link between the first and second points stays.
- **Is the structure made entirely of observational relationships?** Only because the model says so. The changing state is the set of links, and calling them observational was a choice. The points and the rule did not come from the links.
- **Can a change alter what is possible next?** Yes. In the four-point path x, a, b, c, one move takes x from one possible new partner to two, although x keeps its single link and takes no part in the move. A second move, linking x to c, then becomes possible. Reversing the first move removes that option.
- **When exactly?** A point outside the move is affected only if it is linked to exactly one of the three points taking part, and only if no other shared neighbor makes up for the change. The [table](#screen-of-l20) lists every case.
- **What do a point's own unchanged links tell it?** If it is given that exactly one slide took place and can compare its links before and after, it can establish that it was not one of the three participants. Unchanged links alone do not establish whether a move happened. In general they do not tell it whether its possible next partners changed. Sometimes a direct reading is sufficient: if the carrier is known and the point is already linked to every other point, it has no possible new partner. Its direct relationships do not in general establish how far the network extends.
- **Which move happens?** The links fix the set of allowed moves, but not the one that is made.
- **What is recursive here?** Only that the same supplied rule is applied again to the new links. This recovers no history, gives no clock and produces no law.

### What the stop rests on

| Item | State | Classification |
| --- | --- | --- |
| Supplied, derived and realized | See the [input ledger](#input-ledger) | Local definitions |
| L20 | Holds, with an exact four-row criterion for every vertex outside the slide. See the [screen](#screen-of-l20) | Derived from local definitions; a planning argument, not a reproduction or a discharged proof obligation |
| Controls | The four-vertex path was used for gain and loss, as the [one witness](#one-witness-the-four-vertex-path). The terminal case was settled by a general argument. The five-vertex swap, the alternate-witness graph and the separate relabelings were not worked | Hand illustration |
| Overlap | The RCDS-013 expansion is closest in the rule and the reading, and [RCDS-012](rcds-012-preliminary-definitions.md#baseline-definitions) in the logic. See the [comparison](#overlap-with-earlier-records) | Comparison of the linked passages only |
| Sources | None searched or opened. The argument is expected to be familiar graph theory, but that is unchecked | Attribution unresolved; no novelty claimed |
| Contribution | No material question remains in this bounded model | Planning judgment |

C0 is an administrative decision, not an impossibility theorem and not a refutation of L20, which holds in this model. The result depends on the slide rule, the direct query and the definition of a potential partner. Other choices were not examined. The hand example is not evidence for the wider idea that observation constitutes reality, and nothing here concerns consciousness, physical time, causality or the origin of structure or law.

### Phase and parent disposition

| Issue | Outcome | Reason |
| --- | --- | --- |
| [#490](https://github.com/cdcavell/RCDS/issues/490), 0A | Completed; PR #494 merged | Frozen model, input ledger, screen of L20 and overlap check |
| [#491](https://github.com/cdcavell/RCDS/issues/491), 0B | Unstarted; closed as not planned on maintainer instruction | Early stop at 0A; no witness or criterion question remained |
| [#492](https://github.com/cdcavell/RCDS/issues/492), 0C | Unstarted; closed as not planned on maintainer instruction | No material source-comparison question was identified |
| [#493](https://github.com/cdcavell/RCDS/issues/493), 0D | Completed by this entry on merge | Maintainer instruction |
| [#489](https://github.com/cdcavell/RCDS/issues/489), parent | Completed on merge | Planning acceptance met through the permitted early stop |

No target is selected and formal activation is deferred. There is no register entry, investigation record, proof obligation, computation, site page, preprint or laboratory change, release, outreach or new review gate. No further RCDS-020 work is planned, and any future proposal needs separate maintainer instruction.

### Review priority after closeout

Public status was rechecked on 2026-12-29 and matches the [table above](#review-priority-and-next-step): #89, #276, #312 and #315 remain open under #207, with no public independent human report found. They keep their priority and their scopes. All earlier dispositions are unchanged.

Prepared with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request. OpenAI ChatGPT reviewed the closeout and clarified the supplied move's eligibility and the information required for the single-slide nonparticipation inference. This is not independent human review.
