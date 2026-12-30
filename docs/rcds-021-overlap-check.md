# RCDS-021 — Overlap check and typing of the flip model on abstract spheres

Phase 0A, 2026-12-30, for [#534](https://github.com/cdcavell/RCDS/issues/534) under [#533](https://github.com/cdcavell/RCDS/issues/533). **Proposed, unregistered, planning only; not independently reviewed.** Freezing a candidate for screening is not selecting or activating a research target. Evidence is pinned to `main` at [`093696f`](https://github.com/cdcavell/RCDS/tree/093696f6cc8448001d7e5ff7d76dc7aaf3624b9a).

**Closed out on merge of the closeout for [#537](https://github.com/cdcavell/RCDS/issues/537).** The maintainer accepted C0 and separately chose retirement on 2026-12-30; retirement takes effect on that merge; see the [closeout](#closeout-c0-no-suitable-bounded-target-issue-537). The text between this line and that section is the Phase 0A note as merged and is kept as history, including its original recommendation.

**Recommendation: C0 (no suitable bounded target), subject to maintainer decision.** The model is well typed and needs no surrounding space. The candidate L21 has a complete answer by hand: it holds with 6 or 7 vertices and fails with 8, with degree 6 the only degree at which equal readings can have unequal next-reading sets. The proof is short bookkeeping with degrees and one separation argument. The form of the question is already in RCDS-012 and the RCDS-006 and RCDS-013 expansions, and no material gap is left for more hand controls or a source audit.

## Frozen model and candidate

Everything is a finite set of vertices and a list of triples. There is no picture, position, length or surrounding space.

| Object | Definition |
| --- | --- |
| Carrier | A set $V$ with $n$ elements, $n$ fixed as 6, 7 or 8 |
| Complex $K$ | A set of three-element subsets of $V$, called triangles. Its edges are the pairs inside triangles. Every vertex is in some triangle |
| Link of $x$ | The graph with an edge $ab$ for each triangle $xab$ |
| Closed surface | Every edge is in exactly two triangles, every link is one cycle, and the edge graph is connected |
| Sphere condition | Vertices minus edges plus triangles equals 2 |
| Degree $\deg x$ | The number of edges at $x$, which is the length of its link |
| Legal flip of $ab$ | Let $abc$ and $abd$ be the two triangles on $ab$. If $cd$ is not an edge, replace them by $acd$ and $bcd$. If $cd$ is an edge, the flip of $ab$ is *blocked* |
| Transition relation | $K\to K'$ when some legal flip of $K$ gives $K'$. Nothing selects the flip |
| Rooted state | $(K,v)$ with a marked vertex $v$. The mark stays on the same element of $V$ through a flip and does not affect which flips are legal |
| Reading | The closed star of $v$: the triangles at $v$ and all their edges and vertices, compared by isomorphisms that send mark to mark |
| Next readings $S(K,v)$ | The set of reading types of $(K',v)$ over all legal flips $K\to K'$ |

**L21 (candidate, as posed in #533).** Fix $n$. If $(K,v)$ and $(L,w)$ have the same reading, then $S(K,v)=S(L,w)$.

**The reading is the degree.** The triangles at $v$ form a cone over the link cycle. Two such cones are isomorphic with marks matched exactly when the cycles have equal length. So the reading of $(K,v)$ is the number $k=\deg v$, and $S(K,v)$ is a set of numbers. An edge of $K$ that joins two neighbors of $v$ without being in the link is not part of the closed star, so the reading does not show it.

**What is hidden.** The *completions* of a reading $k$ are all rooted spheres on $n$ vertices whose mark has degree $k$. The visible star and this set of completions are different things. The mark is not assumed to know the set.

## Input ledger

| Status | Items |
| --- | --- |
| Supplied | $V$ and its size; the class of complexes, including the sphere condition; the initial triangles; the flip rule and its condition; the mark; the closed star as the reading; the comparison by isomorphism |
| Derived from the triangles | Edges, links and degrees; that no edge lies in only one triangle; which flips are legal; the possible successors; the star of each vertex; the classes of states with equal readings |
| Realization information | Which legal flip happens. The complex does not fix it |
| Notation only | Vertex names; the word “next”, which refers to one application of the relation and not to a time |
| Not supplied and not derived | A surrounding space, coordinates, lengths, angles, an inside or outside, an orientation, a clock, a scheduler, probabilities, stored history, a reason for the flip rule |

**No surrounding space.** Each definition above mentions only membership, equality and counting. A drawing could illustrate a complex but would supply nothing. Not needing an outside is a property of these definitions. It does not show that anything physical has no outside.

**Three distinct notions.** Do not infer one merely from another.

- *The surface has no boundary:* every edge is in two triangles.
- *The star has a boundary:* the link cycle, where the reading stops. The surface continues past it.
- *No terminal state:* some legal flip always exists. This is a fact about the relation and is proved [below](#screen-of-l21). It does not follow from the definition of a closed surface.

## Typing check

**The sphere condition can be used as a count.** Write $n$, $e$ and $f$ for the numbers of vertices, edges and triangles. For a subset of triangles, define its mod 2 boundary as the edges incident to an odd number of selected triangles. Every vertex has even degree in this boundary, because each selected triangle contributes two incident edges at each of its vertices, counted modulo two.

Triangles are connected by chains across shared edges: triangles at a vertex form a cyclic sequence by the link condition, and the connected edge graph joins these sequences. Consequently a subset with empty mod 2 boundary is either empty or all the triangles: membership must agree across every shared edge. Two subsets have the same boundary exactly when their symmetric difference has empty boundary, so there are exactly $2^{f-1}$ distinct boundaries.

There can be at most $2^{e-n+1}$ edge subsets having even degree at every vertex. Indeed, take a spanning tree of the connected edge graph (grow it from one vertex by adding an edge to a new vertex until all vertices are reached). It has $n-1$ edges. Two even-degree subsets agreeing off the tree have an even-degree symmetric difference supported on the tree, which must be empty: a nonempty set of tree edges has a vertex incident to exactly one of them. Thus the choices off the tree determine such subsets. Since $n-e+f=2$, the two counts agree. Every even-degree edge subset, including each simple cycle of edges, is therefore the mod 2 boundary of some triangle subset. Also, counting triangle-edge incidences gives $3f=2e$, hence $e=3n-6$.

This is an intrinsic counting argument; it uses no metric, embedding, ambient space, classification theorem or topological separation theorem. The identification of the entire connected closed count-2 class with the sphere homeomorphism type is a standard surface-classification statement and remains an unchecked source lead, not a checked citation. The argument applies directly to the declared count-2 class and hence to its sphere instances; for the specific witnesses below the sphere type is also apparent from their intrinsic two-disk constructions.

**A flip stays in the class.** Let $ab$ be flipped to $cd$. The four outer edges $ac$, $ad$, $bc$, $bd$ each lose one triangle and gain one. The new edge $cd$ is in exactly the two new triangles. In the link of $a$, the path $c,b,d$ becomes the edge $cd$, and likewise at $b$. This leaves a cycle, because $\deg a=3$ would make $cd$ an edge already. In the link of $c$, the edge $ab$ becomes the path $a,d,b$, where $d$ is new because $cd$ was not an edge; likewise at $d$. The path $a,c,b$ keeps the graph connected. The numbers of vertices, edges and triangles are unchanged.

**Reverse and repetition.** After the flip, $ab$ is not an edge, so $cd$ can be flipped back. The rule can be applied again to the new triangles. That is all that “recursive” means here. It gives no direction of time and no claim that states never repeat.

**Renaming.** The rule mentions only triangles, edges and non-edges, so a renaming of $V$ carries legal flips to legal flips and readings to readings.

## Screen of L21

**How a flip changes the reading.** Let $ab$ become $cd$.

- If $v$ is $a$ or $b$, then $k$ falls by one. This is the flip of an edge at $v$.
- If $v$ is $c$ or $d$, then $k$ rises by one. This is the flip of a link edge of $v$.
- Otherwise $k$ is unchanged.

So $S(K,v)\subseteq\{k-1,k,k+1\}$, and the question is which of the three occur.

**Separation.** Let $C$ be a cycle $x,p,r$ of three edges, and let $D$ be a set of triangles with mod 2 boundary $C$. At a vertex not on $C$, either all triangles are in $D$ or none is. Two such vertices joined by an edge share a triangle, so they have the same status. Around $x$, the status switches exactly at the edges $xp$ and $xr$. Two consequences follow.

- **(S1)** If $p,q,r,s$ are neighbors of $x$ in this cyclic order, then $pr$ and $qs$ are not both edges. Suppose $pr$ exists. In the link cycle of $x$, the switches across $xp$ and $xr$ split the incident triangles into two runs, with opposite membership in $D$. The vertices $q$ and $s$ lie in different runs, and neither is on $C$. Each has all incident triangles of one status, so their statuses differ. An edge $qs$ would give a common incident triangle and force those statuses to agree, a contradiction.
- **(S2)** If $\deg x\ge4$, some edge at $x$ has a legal flip. Take consecutive neighbors $u_1,u_2,u_3,u_4$. The flip of $xu_2$ is blocked only by $u_1u_3$, and that of $xu_3$ only by $u_2u_4$. By S1 not both are edges.

**Closing up.** If a nonempty set of triangles contains both triangles on each of its edges, it is all of $K$. This is again connectedness.

**Result.** Let $n\ge6$ and $k=\deg v$, so $3\le k\le n-1$. Call a link edge of $v$ *open* if the third vertex of its other triangle is not a neighbor of $v$.

| Next reading | Occurs exactly when |
| --- | --- |
| $k-1$ | $k\ge4$ |
| $k$ | Always |
| $k+1$ | Some link edge of $v$ is open. This is automatic when $k\le5$ and $k\le n-2$, and impossible when $k=n-1$ |

*Row $k-1$.* For $k\ge4$ use S2 at $v$. For $k=3$ each flip at $v$ is blocked, because any two of its three neighbors are adjacent.

*Row $k$.* We need a legal flip of an edge $ab$ with $v\notin\{a,b,c,d\}$, writing $abc$ and $abd$ for its triangles.

- *Some $y$ is not a neighbor of $v$ and has degree at least 4.* Use S2 at $y$. No triangle at $y$ contains $v$.
- *Some $y$ is not a neighbor of $v$ and has degree 3,* with link $a,b,c$. If all three other triangles on $ab$, $bc$, $ca$ contain $v$, the six triangles close up and $n=5$. So one of them, say on $ab$, has a third vertex $z\ne v$. If $yz$ were an edge, then $z=c$, the four triangles on $y,a,b,c$ would close up, and $n=4$. So $ab$ flips legally to $yz$.
- *Every other vertex is a neighbor of $v$.* Then $k=n-1$. There are $3n-6$ edges, of which $2(n-1)$ are at $v$ or in its link, so $n-4\ge2$ remain. Let $ab$ be one of them. Its triangles do not contain $v$. In the cycle $v,a,b$, the edge $ab$ has one triangle in $D$ and one outside it, so their third vertices have different status and are not adjacent. The flip is legal.

*Row $k+1$.* A link edge $ab$ has triangles $vab$ and $abz$. Its flip is legal exactly when $vz$ is not an edge, that is, when $ab$ is open. If $k=n-1$ there is no such $z$. Now let $k\le5$ and suppose no link edge is open, so every such $z$ is a neighbor of $v$. Write the link as $u_1,\ldots,u_k$.

- *$k=3$.* The triangle on $u_1u_2$ is $u_1u_2u_3$. With the star it closes up, so $n=4$.
- *$k=4$.* By S1 one of the two diagonals is missing, say $u_2u_4$. Then the outer triangles must be $u_1u_2u_3$ and $u_1u_3u_4$. With the star they close up, so $n=5$.
- *$k=5$.* If every outer triangle had three consecutive link vertices, each would cover two of the five link edges and none would be covered twice. Five is odd, so this is impossible. So some link edge, say $u_3u_4$, has the opposite vertex $u_1$. By S1 the edges $u_1u_3$ and $u_1u_4$ exclude $u_2u_4$, $u_2u_5$ and $u_3u_5$. The outer triangles are then $u_1u_2u_3$, $u_1u_3u_4$ and $u_1u_4u_5$. With the star they close up, so $n=6=k+1$.

So for $k\le5$ and $k\le n-2$ some link edge is open. ∎

**What this says about L21.** The degree settles all three rows except when $6\le k\le n-2$. For $n\le8$ that is the single case $n=8$, $k=6$.

| $n$ | $k$ | Next readings | Settled by the reading? |
| --- | --- | --- | --- |
| 6, 7, 8 | 3 | 3, 4 | Yes |
| 6, 7, 8 | 4 or 5, with $k\le n-2$ | $k-1$, $k$, $k+1$ | Yes |
| 6, 7, 8 | $n-1$ | $k-1$, $k$ | Yes |
| 8 | 6 | 5, 6 and possibly 7 | **No** |

So L21 holds for $n=6$ and $n=7$ and fails for $n=8$. The middle row of the first table also shows that $S(K,v)$ is never empty: no state in the frozen class is terminal.

**What would refute this.** A sphere on 6, 7 or 8 vertices whose next readings differ from the table, or an error in the witness below.

## One witness: eight vertices, degree six

Both complexes use the vertices $v,w,1,2,3,4,5,6$. In both, the six triangles at $v$ are $v12$, $v23$, $v34$, $v45$, $v56$, $v61$, so the readings are not only equivalent but literally the same. Intrinsically, the star at $v$ is a disk with hexagonal boundary. The complementary disk in $L$ is the cone from $w$ over the same cycle. In $K$ it is the cone from $w$ over $1,3,5$, with the three triangles $123$, $345$, $561$ attached along its three boundary edges, yielding the same hexagonal boundary. Each complex is the double of a disk up to homeomorphism (two disks glued along their boundary), i.e. an abstract sphere, without requiring any enclosing space.

| | $K$ (capped) | $L$ (open) |
| --- | --- | --- |
| Other six triangles | $123$, $345$, $561$, $w13$, $w35$, $w51$ | $w12$, $w23$, $w34$, $w45$, $w56$, $w61$ |
| Edges | 6 at $v$, 6 in the link, $13$, $35$, $51$, $w1$, $w3$, $w5$ | 6 at $v$, 6 in the link, $w1$ to $w6$ |
| Count | $8-18+12=2$ | $8-18+12=2$ |
| Link of $w$ | $1,3,5$ | $1,2,3,4,5,6$ |
| Links of $1$ and $2$; the others follow by rotation | $v,2,3,w,5,6$ and $v,1,3$, rotating by two places | $v,2,w,6$ and $v,1,w,3$, rotating by two places |
| Legal flips at $v$ | $v1$, $v3$, $v5$. The others are blocked by $13$, $35$, $51$ | All six |
| Legal flips of link edges | None. For example $12$ would become $v3$, already an edge | All six. Each becomes $vw$ |
| Other legal flips | $13$, $35$, $51$, which become $2w$, $4w$, $6w$ | $w1$ to $w6$ |
| Next readings $S$ | $\{5,6\}$ | $\{5,6,7\}$ |

The remaining flips of $K$, at $w$, are blocked by the edges $13$, $35$, $51$. All 18 edges of each complex are covered, so the missing 7 is an absence over every flip, not one failed attempt.

- **Not an effect of names or counts.** The readings are degrees, and the sets themselves differ.
- **What the reading misses.** It does not show whether the link edges are capped by triangles among the neighbors of $v$. In $K$ those triangles screen $w$ from every link edge.
- **What it does not show.** Neither complex says which flip happens. The witness concerns sets of possibilities only.

**Controls not run.** No relabeled copies, second steps or other complexes were worked, and the complexes in the class were not enumerated. No computation was performed.

## Does closedness matter?

**In the proof, yes.** Every link edge has a second triangle only because the surface has no boundary. S1 needs the sphere condition. Together they force the answer everywhere except in one case. A general graph, as in RCDS-020, has neither.

**In the question, no.** Asking whether equal readings force equal sets of next readings makes sense for any relation and any reading. Closedness changes where the answer is yes, not what is asked. This is a different setting for a known test and not a new kind of question. Other surfaces were not examined.

## Overlap with earlier records

| Earlier record | Bearing on L21 |
| --- | --- |
| RCDS-012: [determination](rcds-012-preliminary-definitions.md#baseline-definitions) | **Closest overlap in the logic.** With $(K,v)$ as full model, the reading as data and $S(K,v)$ as target, L21 is that condition and the witness is its refutation by one pair. That record also separates the option set from the realized outcome |
| RCDS-006 expansion: [four cases](rcds-006-expansion-preliminary-definitions.md#the-four-cases), [US2](rcds-006-expansion-preliminary-definitions.md#four-notions-kept-apart) | **Closest overlap in the question.** US2, line 1, asks whether the earlier reading settles the later one under one fixed linear update. L21 asks the same with a set of possible successors in place of one |
| RCDS-006: [P1](investigations/RCDS-006.md#p1-product-linearity-and-joint-injectivity) | Joint readings of a vector through a kernel. Nothing here is linear |
| RCDS-013 expansion: [TD3 and TD4](rcds-013-expansion-preliminary-definitions.md#common-definitions), [RW](rcds-013-expansion-preliminary-definitions.md#rw-rewiring-of-one-covering-pair), [RH3](rcds-013-expansion-preliminary-definitions.md#do-updates-commute) | **Closest overlap in the rule.** Allowed steps computed from the state, a rule that replaces one relation by another, and steps that make others impossible are recorded there for finite orders |
| RCDS-013 expansion: [SH1](rcds-013-expansion-preliminary-definitions.md#when-is-a-rule-memory-free), [TS7](rcds-013-expansion-preliminary-definitions.md#statements) | SH1 compares the sets of possible continuations of two histories with the same current order. TS7 finds steps that a marked element cannot see. L21 compares two current states with the same partial reading |
| RCDS-020: [screen of L20](rcds-020-overlap-check.md#screen-of-l20) | Also one local edge replacement whose effect on later options is not visible in a vertex's direct links. It follows one vertex through one step. L21 compares two states before any step |
| RCDS-011: [model](rcds-011-preliminary-definitions.md#declared-model-and-observation-signature-l-unless-marked-s), [determination](rcds-011-preliminary-definitions.md#structural-equivalence-determination-and-reconstruction-local-planning-vocabulary); expansion: [definitions](rcds-011-expansion-preliminary-definitions.md#definitions) | Same test for a graph seen from a root. That view follows all walks and is far richer than a closed star. Nothing is updated |
| RCDS-008: [vocabulary](rcds-008-preliminary-definitions.md#provisional-mathematical-vocabulary), [terminology rule](rcds-008-preliminary-definitions.md#prospective-gate-7-terminology-rule) | The closed star is a region fixed by a structure and a vantage. By that rule neither it nor a class of equal readings is a physical horizon |
| RCDS-009: [symmetry tests](rcds-009-preliminary-definitions.md#typed-symmetry-and-provenance-tests-local-planning-criteria); RCDS-016: [determined direction](rcds-016-overlap-check.md#what-would-count-as-a-structurally-determined-direction) | Respecting renaming does not select anything. Here the rule respects renaming and leaves the flip open. Flips can be reversed, so no direction is supplied |
| RCDS-018: [what the description determines](rcds-018-overlap-check.md#what-the-description-determines); RCDS-019: [what the graph determines](rcds-019-overlap-check.md#what-the-graph-determines) | There the rule is unknown and the structure limits it. Here the rule is supplied, so nothing about its origin is tested |
| RCDS-002: [self-similarity](investigations/RCDS-002.md#what-counts-as-self-similarity-in-this-record); RCDS-004: [definitions](investigations/RCDS-004.md#definitions-and-assumptions) | No universal solution and no causal order appears here. Repeating a rule is not self-similarity, and a triangulated sphere is not a spacetime |
| Synthesis [#497](https://github.com/cdcavell/RCDS/issues/497): [pattern or bridge](rcds-observation-and-transformation-synthesis.md#pattern-or-bridge) | It records that “accessible information limits the possibilities and need not settle a target” is a restated definition that predicts nothing by itself. L21 is another instance |
| Computational mechanics [#513](https://github.com/cdcavell/RCDS/issues/513): [connections](rcds-computational-mechanics-comparison.md#connections-and-their-category) | Exact match only in the form of the test. Its processes have a supplied law and index. L21 has no probabilities, and no bridge is claimed |

**Statuses used.** RCDS-002, RCDS-004 and RCDS-006 are Active and not independently reviewed. RCDS-011 and RCDS-013 are Planned under Revise/defer. RCDS-008, RCDS-009 and RCDS-012 are Planned at C0. The expansions stand at C0, and RCDS-016 and RCDS-018 to RCDS-020 are retired unregistered. The [research status](../RESEARCH_STATUS.md) governs. Nothing here promotes any of them.

**Limits of this check.** Only the linked passages were compared. They do not state the three-row result or the witness. That is an observation about them, not a claim of novelty.

## Classification and materiality

| Item | Status |
| --- | --- |
| Typing, reversal, renaming | Elementary consequences, *derived from local definitions* |
| S1, S2 and the three-row result | *Derived from local definitions*: the explicit finite subset-counting and separation arguments above use only the declared incidence, cycle and count conditions and elementary counting/logic; no surface-classification result is used. A planning argument, not a reproduction or a discharged proof obligation |
| The witness | Counterexample to L21 at $n=8$, checked by hand |
| Attribution | Unresolved. Flips of triangulated surfaces, degree changes under flips, and the compatibility of an equivalence with a transition relation (known under names such as lumpability and bisimulation) are expected to be familiar topics. That is an expectation, not a checked attribution |
| Sources | None searched or opened |
| Candidate novelty | None claimed |

#533 and #534 name an elementary answer as a reason to stop. The difference found is real and survives isomorphism, but nothing is left to investigate in the frozen model.

- **The question is fully answered.** Every pair of $n$ and $k$ in the class is settled, one of them by a counterexample.
- **The reason is structural.** A closed star reaches one step from $v$. Whether the degree can rise depends on the other triangles incident to its link edges. For $k$ at most 5, if there are any nonneighbors at all, the closure and separation conditions force at least one open link edge; they do not reveal the complete unseen configuration.
- **Hand controls (#535).** They would repeat cases already covered by the general argument or by the witness.
- **Source check (#536).** It could supply credit for known arguments. No open source question affects the answer.

Revise/defer needs a precise unresolved gap, and none was found. C0 would record that this bounded target is unsuitable. It would not say that borderless self-determining structures are impossible. Larger carriers, other surfaces, readings or rules would be new proposals, and #533 excludes substituting them here.

## Answer to the central question, in this model only

*Can there exist a borderless, recursively transforming structure whose internal relationships determine both its subsequent configurations and its observational horizons?*

- **Borderless: yes, by definition.** The triangles alone say that no edge is a border. No surrounding space is used. The choice of a closed surface was supplied.
- **Recursively transforming: yes, under a supplied rule.** A legal flip always exists and leaves another surface of the same kind.
- **Determines its subsequent configurations: only the set of possible ones, and only given the rule.** The triangles fix which flips are legal. They do not fix which flip happens or why this is the rule.
- **Determines its observational horizons: only given the reading.** Once the closed star is chosen as the reading, the triangles fix what it contains and which complexes look the same. The choice itself was supplied.
- **Does a local view settle its own possible next views? Not always.** It does for 6 and 7 vertices. With 8 vertices, two surfaces can look the same from the mark and allow different next views.

So the model does not establish self-determination in the stronger sense of a structure producing its own rule, access convention or outcome. The rule and access convention are supplied here; this is not a general impossibility result. It says nothing about physical space, time, cosmology or consciousness.

## Review priority and next step

Public GitHub status checked 2026-12-30. Private reports would not be visible.

| Issue | Public status |
| --- | --- |
| [#89](https://github.com/cdcavell/RCDS/issues/89), RCDS-006 | Open; four comments by the maintainer's account on scope, packets and an invitation, no independent human report found |
| [#315](https://github.com/cdcavell/RCDS/issues/315), RCDS-013 Phases 0A–0H | Open; no comments |
| [#276](https://github.com/cdcavell/RCDS/issues/276), RCDS-011 Phases 0–5 | Open; no comments |
| [#312](https://github.com/cdcavell/RCDS/issues/312), RCDS-012 Phase 0 | Open; no comments |
| [#207](https://github.com/cdcavell/RCDS/issues/207), coordination | Open; no comments. It coordinates all thirteen gates, which are all open, and is not itself one |

These reviews come before optional RCDS-021 work. A correction to any record in the overlap table would call for rereading that row; the screen of L21 uses none of them. No review scope changes and no outreach is made.

If the maintainer accepts C0, the next step is the closeout [#537](https://github.com/cdcavell/RCDS/issues/537) on separate instruction, with [#535](https://github.com/cdcavell/RCDS/issues/535) and [#536](https://github.com/cdcavell/RCDS/issues/536) left unstarted. Whether RCDS-021 is then retired unregistered is a separate decision. This note enacts neither, and it changes no register entry, investigation record, research status, site page, preprint, laboratory, code or earlier disposition.

Prepared with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request. The issue text it answers was drafted with OpenAI ChatGPT. The mathematics was worked by hand by the AI assistant; no research computation was performed. This is not independent human review.

**PR #538 review clarification (OpenAI ChatGPT, AI-assisted; not independent human review).** The original conclusions and proposed C0 disposition are unchanged. The count argument now explicitly derives the cycle-boundary property without relying on an unchecked homology or separation theorem, the S1 contradiction is spelled out, the witnesses' intrinsic disk decompositions are recorded, and the scope of the self-determination claim is clarified. No additional research model, controls, code or computation was introduced.

## Closeout: C0, no suitable bounded target (issue #537)

**Decision date:** 2026-12-30. **Disposition:** C0, accepted by Christopher D. Cavell. **Lifecycle on merge of this closeout:** retired unregistered, by the same maintainer's separate decision; until then RCDS-021 remains proposed and unregistered. **Review:** not independently reviewed. **Work done:** Phase 0A and this closeout only.

After merging [PR #538](https://github.com/cdcavell/RCDS/pull/538), the maintainer wrote “I have merged #538 and Approve C0, retiring RCDS-021 and starting the closeout (#537).” The evidence is the Phase 0A note above, merged in [`7bb30df`](https://github.com/cdcavell/RCDS/commit/7bb30df15be7b5369b08afca8d74c32e033a8ef7).

**Two decisions.** C0 says that no suitable bounded target was found. Retirement ends the proposal without a register entry. The second does not follow from the first; here the maintainer stated both.

### Plain-language answer

The central question was: can there exist a borderless, recursively transforming structure whose internal relationships determine both its subsequent configurations and its observational horizons? For this model only:

- **What makes the surface borderless?** Only its list of triangles. Every edge belongs to exactly two of them, so no edge is a border. No surrounding space, position or distance is used. That is a feature of the mathematics. It is not a claim that a universe has no outside.
- **What does a move do?** Two triangles that share an edge are replaced by two others on the same four points, if the new edge is not already there. The surface stays borderless, and in this class some move is always possible.
- **What can a point see?** By the chosen convention, only the triangles that touch it. That view comes down to how many neighbors it has. The view has an edge although the surface has none.
- **Does the view settle the possible next views?** With 6 or 7 points, yes. With 8 points, it can fail only when the point has six neighbors. Two surfaces then look the same from that point, but only in one of them can it gain a seventh neighbor. The [witness](#one-witness-eight-vertices-degree-six) lists both.
- **Does the structure determine what happens next?** Given the rule, it determines which moves are allowed. It does not determine which one happens.
- **Does it determine its own rule or its own horizon?** Not shown. The rule and the choice of view were supplied. Self-determination in that stronger sense was not established, and not ruled out in general.
- **What is recursive here?** Only that the same supplied rule is applied again to the new triangles. This gives no clock, history or law.

### What the stop rests on

| Item | State | Classification |
| --- | --- | --- |
| Supplied, derived and realized | See the [input ledger](#input-ledger) | Local definitions |
| L21 | Holds for 6 and 7 vertices. Fails for 8, only at degree 6. See the [screen](#screen-of-l21) | Derived from local definitions; a planning argument, not a reproduction or a discharged proof obligation |
| Controls | One pair of 8-vertex spheres, checked over every flip. Relabeled copies and second steps were not worked | Counterexample, checked by hand |
| Overlap | [RCDS-012](rcds-012-preliminary-definitions.md#baseline-definitions) is closest in the logic, the RCDS-006 expansion in the question and the RCDS-013 expansion in the rule. See the [comparison](#overlap-with-earlier-records) | Comparison of the linked passages only |
| Sources | None searched or opened. The arguments are expected to be familiar, but that is unchecked. The surface-classification statement remains an unchecked source lead and is not used in the screen | Attribution unresolved; no novelty claimed |
| Gaps | None left within the frozen model. Larger carriers, other surfaces, views and rules were not examined | Planning judgment |

C0 is an administrative decision, not an impossibility theorem. The result depends on the declared class, flip rule and view, for 6 to 8 vertices. Nothing here concerns physical space, cosmology, time, consciousness or the origin of laws.

### Phase and parent disposition

| Issue | Outcome | Reason |
| --- | --- | --- |
| [#534](https://github.com/cdcavell/RCDS/issues/534), 0A | Completed; PR #538 merged | Frozen model, input ledger, screen of L21 and overlap check |
| [#535](https://github.com/cdcavell/RCDS/issues/535), 0B | Unstarted; closed as not planned on maintainer instruction, after merge | Early stop at 0A; no witness or criterion question remained |
| [#536](https://github.com/cdcavell/RCDS/issues/536), 0C | Unstarted; closed as not planned on maintainer instruction, after merge | No open source question affected the answer |
| [#537](https://github.com/cdcavell/RCDS/issues/537), 0D | Completed by this entry on merge | Maintainer instruction |
| [#533](https://github.com/cdcavell/RCDS/issues/533), parent | Completed after merge, on maintainer instruction | Acceptance met through the permitted early stop |

The decision quoted above did not mention #533, #535 or #536. The maintainer was asked separately on 2026-12-30 and chose to close #535 and #536 as not planned and #533 as completed, once this closeout is merged.

No target is selected and formal activation is deferred. There is no register entry, investigation record, proof obligation, computation, site page, preprint or laboratory change, release, outreach or new review gate. No further RCDS-021 work is planned, and any future proposal needs separate maintainer instruction.

### Review priority after closeout

Public status was rechecked on 2026-12-30 and matches the [table above](#review-priority-and-next-step). All thirteen gates coordinated by [#207](https://github.com/cdcavell/RCDS/issues/207) remain open and keep their priority and scopes, and all earlier dispositions are unchanged.

Prepared with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request. This is not independent human review.
