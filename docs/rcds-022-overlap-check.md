# RCDS-022 — Sphere and torus under one flip rule: matched comparison and overlap check

Phase 0A, 2026-12-30, for [#540](https://github.com/cdcavell/RCDS/issues/540) under [#539](https://github.com/cdcavell/RCDS/issues/539). **Proposed, unregistered, planning only; not independently reviewed.** Screening a candidate is not selecting or activating a research target. Evidence is pinned to `main` at [`0a2c632`](https://github.com/cdcavell/RCDS/tree/0a2c632a9cba03542e12fb8de384839781900954).

**Closed out on merge of the closeout for [#543](https://github.com/cdcavell/RCDS/issues/543).** The maintainer accepted C0 and separately chose retirement on 2026-12-30; retirement takes effect on that merge; see the [closeout](#closeout-c0-no-suitable-bounded-target-issue-543). The text between this line and that section is the Phase 0A note as merged and is kept as history, including its original recommendation.

**Recommendation: C0 (no suitable bounded target), subject to maintainer decision.** The candidate L22 has a positive answer by hand. An eight-vertex torus and an eight-vertex sphere can look the same from a marked vertex of degree 6, and only the sphere must allow degree 5 next. The reason is elementary: on the torus below, every pair of old vertices is already joined, so no flip can lower the mark's degree. On an eight-vertex sphere there are too few edges for that to happen. No material gap is left for more hand controls or a source audit.

## Baseline: RCDS-021 as accepted

| Item | State used here |
| --- | --- |
| Disposition | C0, retired unregistered, decided by the maintainer on 2026-12-30. [Closeout](rcds-021-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-537) merged in [PR #544](https://github.com/cdcavell/RCDS/pull/544); #533, #534 and #537 are completed, #535 and #536 were not started |
| Accepted text | The Phase 0A note merged in [`7bb30df`](https://github.com/cdcavell/RCDS/commit/7bb30df15be7b5369b08afca8d74c32e033a8ef7). It is identical to the reviewed head `f19180f` named in #540, so nothing needed reconciling beyond the closeout |
| Degree-six guarantee | Retained: row $k-1$ of the [result](rcds-021-overlap-check.md#screen-of-l21). Every sphere state with $k\ge4$ has $k-1$ among its next readings |
| Eight-vertex witnesses | Retained: [$K$ and $L$](rcds-021-overlap-check.md#one-witness-eight-vertices-degree-six), with next readings $\{5,6\}$ and $\{5,6,7\}$ |
| Classification and review | Derived from local definitions; a planning argument, not independently reviewed |

This note reopens nothing in RCDS-021. The one entry of its result that matters here is also [derived again below](#why-the-sphere-differs) by counting, so the comparison does not rest on the rest of that screen.

## Frozen model and candidate

The definitions of complex, link, degree, legal flip, rooted state, reading and next readings $S(K,v)$ are those of the [RCDS-021 model](rcds-021-overlap-check.md#frozen-model-and-candidate). The flip rule and the reading are identical for both surfaces. Only the admitted class changes.

| Object | Definition |
| --- | --- |
| Carrier | A set of $n$ vertices, $n$ fixed as 7 or 8, all used |
| Closed surface | Every edge is in exactly two triangles, every link is one cycle, and the edge graph is connected |
| Orientable | The triangles can be given cyclic orders so that each edge is run through in opposite directions by its two triangles. This is a condition that such orders exist. None is chosen, and none enters the rule or the reading |
| $\chi$ | Vertices minus edges plus triangles, $n-E+F$ |
| Sphere (genus 0) | Closed, orientable, $\chi=2$ |
| Torus (genus 1) | Closed, orientable, $\chi=0$ |

**Orientability must be stated.** The count $\chi=0$ alone would also admit a Klein bottle, which is excluded.

**The names are a source lead.** That these two classes are exactly the triangulated spheres and tori is the standard classification of surfaces. It was not checked here. Every argument below uses only the conditions in the table, so nothing depends on the names.

**L22 (candidate, as posed in #539).** With $n=8$ and $k=6$, is there a torus state $(K,v)$ whose $S(K,v)$ is not empty and does not contain 5?

**Edge count.** Each triangle has three edges and each edge is in two triangles, so $3F=2E$. With $n-E+F=\chi$ this gives $E=3(n-\chi)$.

| $n$ | Pairs of vertices | Sphere edges | Torus edges |
| --- | --- | --- | --- |
| 6 | 15 | 12 | 18, impossible |
| 7 | 21 | 15 | 21, every pair |
| 8 | 28 | 18 | 24, all but four pairs |

So a torus has no six-vertex member in this class. At fixed $n$, genus and edge count always change together. **This matched comparison cannot isolate an effect of genus independently of edge count or density. This count constraint does not say that edge count alone fixes flip eligibility or next readings.**

## Input ledger

| Status | Items |
| --- | --- |
| Supplied | The carrier and its size; the class, including closure, orientability and $\chi$; the initial triangles; the flip rule and its condition; the mark; the closed star as the reading; comparison by isomorphism |
| Derived from the triangles | Edges, links, degrees and $\chi$; whether consistent orientations exist; which flips are legal; the possible successors; whether a state is terminal; the reading $k$; the set $S(K,v)$; which states have equal readings |
| Realization information | Which legal flip happens. The complex does not fix it |
| Notation only | Vertex names, including the numbers modulo seven; the word “next”, which means one application of the relation |
| Not supplied and not derived | A surrounding space, an embedding, coordinates, lengths, an inside or outside, a chosen orientation, a clock, a scheduler, probabilities, stored history, a reason for the rule or for the reading |

**No surrounding space.** Every definition uses only membership, equality and counting. No drawing or three-dimensional model is evidence for any step.

Five things stay separate:

- **What the mark can access:** its closed star, which is the degree $k$ up to isomorphism.
- **What it cannot tell apart:** the *completions* of $k$, meaning all states of the class with that reading.
- **Which flips are legal**, as instances.
- **Which next readings occur:** the set $S(K,v)$. Different flips can give the same one, and different full successors can too.
- **Which successor is realized.** Nothing here says.

## Typing check

**A flip stays in the class.** The [RCDS-021 argument](rcds-021-overlap-check.md#typing-check) that a legal flip keeps edges in two triangles, links as single cycles, the graph connected and all counts unchanged never uses the sphere condition. It applies as it stands, and so does the reverse flip.

*Orientability also survives.* Let $abc$ and $abd$ be ordered consistently as $(a,b,c)$ and $(b,a,d)$. The outer edges are run as $b\to c$, $c\to a$, $a\to d$, $d\to b$. The new triangles $(c,a,d)$ and $(d,b,c)$ run those four edges the same way, and run $cd$ in opposite directions. So the old orders on all other triangles still fit.

| Preserved | What it needs |
| --- | --- |
| Closure and single-cycle links | The condition that $cd$ was not an edge |
| $\chi$ | Unchanged counts of vertices, edges and triangles |
| Orientability | The re-ordering above |
| Labels as bookkeeping | The rule mentions only triangles, edges and non-edges |

That the class is preserved is a property of the supplied rule. It is not a law that the surface gives itself.

**Mod 2 boundary or not, from inside.** Whether a cycle of edges is the mod 2 boundary of a set of triangles is a question about the triangle list alone. This algebraic boundary test is not a general test of whether a loop is contractible. On the sphere class every cycle is such a boundary; this is the counting step behind [separation S1](rcds-021-overlap-check.md#screen-of-l21). On a torus S1 cannot be assumed, and [it fails below](#where-the-separation-argument-fails).

## Terminal control: seven vertices

This is a control, not the candidate. Take vertices $0,\ldots,6$ and add modulo seven. For each $i$ let

$$A_i=\{i,i+1,i+3\},\qquad B_i=\{i,i+2,i+3\}.$$

| Check | Result |
| --- | --- |
| Edges | $\{j,j+1\}$ is in $A_j$ and $B_{j-2}$ only; $\{j,j+2\}$ in $A_{j-1}$ and $B_j$ only; $\{j,j+3\}$ in $A_j$ and $B_j$ only. These are all 21 pairs, each in two triangles |
| Link of 0 | The cycle $1,3,2,6,4,5$. Adding $i$ gives the link of $i$ |
| Connected | Every pair is an edge |
| Orientable | Order $A_i$ as $(i,i+1,i+3)$ and $B_i$ as $(i,i+3,i+2)$. The $A$ triangles use steps $+1,+2,-3$ and the $B$ triangles use $+3,-1,-2$. Each edge is in one of each, so the directions are opposite |
| Count | $7-21+14=0$ |

Call this torus $T$. A flip must create an edge that is not there, and none is missing. So every flip is blocked, $T$ is terminal, and every $S(T,v)$ is empty.

The [edge count](#frozen-model-and-candidate) shows more: **every** seven-vertex member of the torus class has all 21 pairs as edges, so every one is terminal. No uniqueness statement is needed. By contrast, RCDS-021 found that no sphere state on 6 to 8 vertices is terminal. This is saturation by counting. It does not justify further work, and a difference between an empty and a nonempty set does not answer L22.

## Screen of L22

**The eight-vertex torus.** Take $T$ and one of its triangles, $A_0=\{0,1,3\}$. Replace it by $w01$, $w13$, $w03$ with a new vertex $w$. Call the result $T^+$ and mark the vertex 6. This only builds an input. It is not a move of the model.

| Part | Triangles of $T^+$ |
| --- | --- |
| At the mark | $612$, $615$, $635$, $634$, $604$, $602$ |
| Others from $T$ | $124$, $235$, $045$, $023$, $134$, $245$, $015$ |
| New | $w01$, $w13$, $w03$ |

| Check | Result |
| --- | --- |
| Edges | The 21 edges of $T$ and $w0$, $w1$, $w3$. Each of $01$, $13$, $03$ exchanges $A_0$ for one new triangle, and each new edge is in two new triangles |
| Links | $w$: $0,1,3$. In the links of 0, 1 and 3, the edge that $A_0$ gave is replaced by a path through $w$. Links of 2, 4, 5 and 6 are as in $T$ |
| Orientable | Order the new triangles as $(0,1,w)$, $(1,3,w)$, $(3,0,w)$. They run $01$, $13$, $30$ as $A_0$ did, and each edge at $w$ both ways |
| Count | $8-24+16=0$ |
| Mark | Link $1,5,3,4,0,2$, so $k=6$. The only vertex not joined to 6 is $w$ |

**Every legal flip.** The missing edges of $T^+$ are $w2$, $w4$, $w5$, $w6$. A legal flip creates one of them, so one of its two triangles contains $w$ and the other does not. The shared edge is then $01$, $13$ or $03$.

| Flip | Triangles removed | Triangles added | Degree of 6 afterwards |
| --- | --- | --- | --- |
| $01\to w5$ | $w01$, $015$ | $w05$, $w15$ | 6 |
| $13\to w4$ | $w13$, $134$ | $w14$, $w34$ | 6 |
| $03\to w2$ | $w03$, $023$ | $w02$, $w23$ | 6 |

All three are legal, and there are no others. So

$$S(T^+,6)=\{6\}.$$

**The six blocked flips at the mark.** Listing them guards against an error in the count.

| Edge at 6 | Would become | Present in |
| --- | --- | --- |
| $61$ | $25$ | $235$ |
| $65$ | $13$ | $134$ |
| $63$ | $45$ | $245$ |
| $64$ | $03$ | $023$ |
| $60$ | $24$ | $124$ |
| $62$ | $01$ | $015$ |

The degree cannot rise either. That needs a link edge of 6 whose other triangle contains $w$, and the three edges opposite $w$ are not in the link of 6.

**L22 is answered: yes.** The state is not terminal, and its next-reading set omits 5. The absence of 5 and 7 covers every flip. It is not one failed attempt.

**Choice of mark.** Vertex 6 was selected. The same three flips also settle the other old vertices outside $A_0$. Vertices 2, 4 and 5 have degree 6, and each gains the edge to $w$ in one flip and is unaffected by the other two, so their set is $\{6,7\}$. It omits 5 as well. Thus even within this very same torus, identical rooted-star types, identical genus and identical total edge count do not determine the exact set of next readings: marks 6 and 2 give $\{6\}$ and $\{6,7\}$ respectively. This follows from the already listed flips, without another model or control. It is an instance of the same determination test, not a new target or a claim about all tori.

## Matched comparison

| | Sphere $K$ | Sphere $L$ | Torus $T^+$, mark 6 |
| --- | --- | --- | --- |
| Vertices, rule, reading | 8, 2–2 flip, closed star | Same | Same |
| Reading of the mark | 6 | 6 | 6 |
| Orientable | Yes | Yes | Yes |
| $\chi$ | $8-18+12=2$ | $8-18+12=2$ | $8-24+16=0$ |
| Missing pairs | 10 | 10 | 4 |
| Next readings | $\{5,6\}$ | $\{5,6,7\}$ | $\{6\}$ |

*Orientations of the spheres.* RCDS-021 gave their two-disk construction but no explicit orders. In both, order the star as $(v,i,i+1)$, with 1 after 6. For $L$ use $(w,i+1,i)$. For $K$ use $(1,3,2)$, $(3,5,4)$, $(5,1,6)$, $(w,3,1)$, $(w,5,3)$, $(w,1,5)$. Each edge is run both ways.

The three stars are isomorphic with marks matched, since each is a cone over a six-cycle. The full complexes differ: the edge counts separate the torus from the spheres, and RCDS-021 separates $K$ from $L$. **So a local star need not reveal the genus when both topological classes are admissible.** If the class is supplied in advance, the conclusion is about the star alone, not what the observer can infer using that additional information. What differs is the set of possible next readings, not which one happens.

### Why the sphere differs

Let $n=8$ and $k=6$ on any closed surface in the frozen sense. Write the link of $v$ as $u_1,\ldots,u_6$ in cyclic order and let $w$ be the one vertex not joined to $v$. The flip of $vu_i$ would create $u_{i-1}u_{i+1}$. So degree 5 is *not* a next reading exactly when all six of these short diagonals are edges.

In that case the edges include 6 at $v$, 6 in the link, 6 short diagonals and at least 3 at $w$. These are all different, so

$$E\ge21.$$

- **Sphere:** $E=18$. The six diagonals cannot all be present, so 5 always occurs. This proves the RCDS-021 guarantee for this case again, without S1 or S2.
- **Torus:** $E=24$. The count allows all six, and $T^+$ has them.

The edge count therefore gives a necessary obstruction condition: the sphere cannot block all six degree-decreasing flips, whereas the torus has enough edges to permit such blocking. The explicit incidence pattern of $T^+$, not the number 24 alone, establishes that the blocking occurs. In this particular counting argument genus enters through $E=3(n-\chi)$; the comparison does not isolate a causal effect of genus or establish that total edge count determines $S$. Indeed, the [choice-of-mark observation](#screen-of-l22) shows different next-reading sets in the very same complex at the same degree, genus and edge count.

### Where the separation argument fails

In $T^+$ the vertices $1,5,3,4$ are consecutive in the link of 6, and both $13$ and $45$ are edges. S1 forbids this on a sphere. Beyond the closed-surface conditions, its argument uses only that the three-edge cycle $6,1,3$ is the mod 2 boundary of some set of triangles. So on $T^+$ that cycle is not such a boundary. This is a fact about the triangle list. It explains which step does not carry over, but the count above already settles L22 without it.

## What the comparison does not show

- **Not topology alone, nor edge count alone.** Genus and edge count change together here; the sphere's smaller count rules out the blocked degree-decrease pattern, but the torus's higher count merely permits it. The arrangement of edges determines eligibility. The existing marks 6 and 2 demonstrate that neither genus and edge count together nor degree and genus and edge count together specify the exact next-reading set.
- **Not all tori.** One torus was examined at eight vertices. Whether every torus state with $n=8$ and $k=6$ omits 5 was not examined.
- **Not a selection.** $T^+$ has three legal flips. Its next *reading* is settled at 6, but which flip happens is not.
- **Not a self-made rule or view.** The rule, the class and the closed star were supplied. That they arise from the structure is unsupported.
- **Not a horizon or a physical statement.** The star is a chosen local view. Nothing here concerns space, time, cosmology or consciousness.

**Falsifiers and checks.** An error in the triangle lists or membership checks could invalidate the witness. A legal flip missing from the table would refute its completeness; a flip lowering the degree of 6 would refute L22's witness, and a flip raising it would refute the asserted singleton set but not necessarily L22. An eight-vertex sphere with a degree-6 mark and all six short diagonals would contradict the sphere count argument.

**Controls not run.** No relabeled copies, second flips, other eight-vertex tori or marks of another degree were worked, and no complexes were enumerated. No computation was performed.

## Overlap with earlier records

Exact locators in this repository, compared at the pinned commit.

| Earlier record | Bearing on L22 |
| --- | --- |
| RCDS-021, [#533](https://github.com/cdcavell/RCDS/issues/533) and [#534](https://github.com/cdcavell/RCDS/issues/534): [model](rcds-021-overlap-check.md#frozen-model-and-candidate), [screen](rcds-021-overlap-check.md#screen-of-l21) | **Closest overlap.** Same rule, reading and case $n=8$, $k=6$. It says other surfaces were not examined. L22 adds one torus |
| RCDS-012: [determination](rcds-012-preliminary-definitions.md#baseline-definitions) | **Same logic.** Two models with equal data and different target values refute determination. Here the data are the reading and the target is $S(K,v)$, over a class with both surfaces. That record also separates an option set from a realized outcome |
| RCDS-013 expansion: [RW](rcds-013-expansion-preliminary-definitions.md#rw-rewiring-of-one-covering-pair), [TD3 and TD4](rcds-013-expansion-preliminary-definitions.md#common-definitions), [TS7](rcds-013-expansion-preliminary-definitions.md#statements) | Replacing one relation by another, with allowed steps computed from the state, is recorded there for finite orders. So are steps that a marked element cannot see; here all three flips are of that kind for the mark |
| RCDS-020: [screen of L20](rcds-020-overlap-check.md#screen-of-l20) | One local edge replacement, and a vertex whose direct links do not show a change in its later options. A different object, with no closure or genus |
| RCDS-006 expansion: [US2](rcds-006-expansion-preliminary-definitions.md#four-notions-kept-apart) | Asks whether an earlier reading settles a later one, for one fixed linear update. Nothing here is linear |
| RCDS-011: [determination](rcds-011-preliminary-definitions.md#structural-equivalence-determination-and-reconstruction-local-planning-vocabulary) | The same test for a graph seen from a root, with a far richer view and no update |
| RCDS-008: [terminology rule](rcds-008-preliminary-definitions.md#prospective-gate-7-terminology-rule) | A closed star is not to be called a physical horizon |
| RCDS-018: [what the description determines](rcds-018-overlap-check.md#what-the-description-determines); RCDS-019: [what the graph determines](rcds-019-overlap-check.md#what-the-graph-determines) | There the structure limits an unknown rule. Here the rule is supplied |
| Synthesis [#497](https://github.com/cdcavell/RCDS/issues/497): [pattern or bridge](rcds-observation-and-transformation-synthesis.md#pattern-or-bridge) | “Accessible information limits the possibilities and need not settle a target” is already recorded as a restated definition. L22 is one more instance |
| Computational mechanics [#513](https://github.com/cdcavell/RCDS/issues/513): [connections](rcds-computational-mechanics-comparison.md#connections-and-their-category) | Shares only the form of the test. No probabilities appear here and no bridge is claimed |

The review status and disposition of each record are as listed in the [RCDS-021 comparison](rcds-021-overlap-check.md#overlap-with-earlier-records) and governed by the [research status](../RESEARCH_STATUS.md). Nothing here promotes or changes any of them. Only the linked passages were compared. They do not state the torus witness or the edge count of 21; that is an observation about them, not a claim of novelty.

## Sources and attribution

No external source is relied on for the finite incidence and count argument; the retained RCDS-021 sphere comparison is identified above. The general identification of the orientable count classes with the named surface types remains an unchecked source lead.

| Lead | State |
| --- | --- |
| Seven-vertex torus: [Electronic Journal of Combinatorics 30(4), #P4.17 (2023), p. 2](https://www.combinatorics.org/ojs/index.php/eljc/article/download/v30i4p17/pdf/), as listed in #539 | Seen only through an automated text summary, not read directly; bibliographic metadata and exact statements are not verified. Neither uniqueness nor historical attribution is used here |
| [Császár polyhedron](https://mathworld.wolfram.com/CsaszarPolyhedron.html), MathWorld | Secondary, seen the same way. It reports 7 vertices, 21 edges and 14 faces, and cites Császár's paper of 1949–1950, which was not opened |
| Classification of closed surfaces | Not searched. Needed only for the names “sphere” and “torus” |
| Flips of triangulated surfaces, and subdividing a triangle | Not searched. Expected to be familiar, which is not a checked attribution |

The seven-vertex torus is a known object and is not claimed as new. No bibliography entry is added, because no source was checked to the standard of the [attribution policy](attribution-policy.md). No novelty is claimed for anything in this note.

## Classification and materiality

| Item | Status |
| --- | --- |
| Class, rule, reading, mark | Local definitions, supplied |
| $E=3(n-\chi)$, preservation under flips, terminality at $n=7$ | Elementary consequences, *derived from local definitions* |
| $T$ and $T^+$ | Explicit finite examples, checked by hand |
| L22 | Positive, by the one witness $T^+$. *Derived from local definitions*; a planning argument, not a reproduction or a discharged proof obligation |
| Sphere side, $E\ge21$ | *Derived from local definitions*, for $n=8$ and $k=6$ only |
| Genus as the cause | **Unsupported**; not separable from edge count in this model |
| Attribution | Unresolved; no novelty claimed |

#539 and #540 ask for a stop when L22 follows from saturation, subdivision or simple degree and incidence reasoning. It does:

- **Torus side:** seven old vertices are already joined in all pairs. Subdivision adds one vertex and leaves only pairs with $w$ missing. The mark is not joined to $w$, so no flip can lower its degree.
- **Sphere side:** 18 edges are fewer than the 21 needed.

**Later phases.** The hand audit planned for [#541](https://github.com/cdcavell/RCDS/issues/541) is already complete above for the named witness. The source check in [#542](https://github.com/cdcavell/RCDS/issues/542) could improve credit for known objects, but no source question affects the answer.

Revise/defer needs a precise unresolved gap. The unexamined tori are not one: L22 asked only whether an example exists, and #539 excludes a full classification. C0 would record that this bounded target is unsuitable. It would not say that topology has no effect on transformation.

## Answer to the central question, in this model only

*How does the intrinsic topology of a borderless structure constrain its ability to transform and determine its subsequent observational possibilities, without reference to external space?*

- **Without external space:** yes. Both surfaces are lists of triangles, and every check uses only the lists.
- **Ability to transform:** the class fixes the number of edges, and a flip needs a missing edge. With 7 vertices a torus has none missing and cannot move at all. A sphere of the same size always can.
- **Subsequent observational possibilities:** with 8 vertices, a sphere and a torus can look the same from a point with six neighbors. On the sphere some move always takes one neighbor away. On the torus examined, no move does.
- **Is topology the reason?** The surface counts constrain which patterns of edges are possible, and the actual pattern determines which flips are legal. This comparison cannot separate topology from total edge count, and neither fixes the exact next readings by itself. Even different marks with the same local view on the very same torus can have different sets of possible next views.
- **Determine:** the triangles and the supplied rule fix the set of possible next views. They do not fix which move happens, or why this is the rule or the view.

## Review priority and next step

Public GitHub status checked 2026-12-30. Private reports would not be visible.

| Issue | Public status |
| --- | --- |
| [#89](https://github.com/cdcavell/RCDS/issues/89), RCDS-006 | Open; four comments, all by the maintainer's account; no independent human report found |
| [#315](https://github.com/cdcavell/RCDS/issues/315), RCDS-013 Phases 0A–0H | Open; no comments |
| [#276](https://github.com/cdcavell/RCDS/issues/276), RCDS-011 Phases 0–5 | Open; no comments |
| [#312](https://github.com/cdcavell/RCDS/issues/312), RCDS-012 Phase 0 | Open; no comments |
| [#207](https://github.com/cdcavell/RCDS/issues/207), coordination | Open; no comments. It coordinates all thirteen gates, which are all open, and is not itself one |

These reviews come before optional RCDS-022 work. No review scope changes and no outreach is made.

If the maintainer accepts C0, the next step is the closeout [#543](https://github.com/cdcavell/RCDS/issues/543) on separate instruction, with #541 and #542 left unstarted. Whether RCDS-022 is then retired unregistered is a separate decision. This note enacts neither. It changes no register entry, investigation record, research status, site page, preprint, laboratory, code or earlier disposition.

Prepared with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request. The issue text it answers was drafted with OpenAI ChatGPT. The mathematics was worked by hand by the AI assistant; no research computation was performed. This is not independent human review.

**PR #545 review clarification (OpenAI ChatGPT, AI-assisted; not independent human review).** The finite examples, L22 answer and recommendation of C0 are unchanged. Clarified that the edge-count inequality is necessary rather than sufficient for blocking all six degree-decreasing flips; the actual incidence pattern supplies the witness. Made the distinction between a mod 2 boundary and contractibility explicit, qualified inference of genus from the local view, and noted the within-torus distinction already present in the listed marks and flips. Unchecked bibliographic details remain leads, not citations. No new model, controls, research computation or source audit was performed.

## Closeout: C0, no suitable bounded target (issue #543)

**Decision date:** 2026-12-30. **Disposition:** C0, accepted by Christopher D. Cavell. **Lifecycle on merge of this closeout:** retired unregistered, by the same maintainer's separate decision; until then RCDS-022 remains proposed and unregistered. **Review:** not independently reviewed. **Work done:** Phase 0A and this closeout only.

After merging [PR #545](https://github.com/cdcavell/RCDS/pull/545), the maintainer wrote “I approve C0 and retirement of RCDS-022. Please work issue #543 and close #541 and #542 as not planned.” The evidence is the Phase 0A note above, merged in [`9e2a2c0`](https://github.com/cdcavell/RCDS/commit/9e2a2c0).

**Two decisions.** C0 says that no suitable bounded target was found. Retirement ends the proposal without a register entry. The second does not follow from the first; here the maintainer stated both.

### Plain-language answer

The central question was: how does the intrinsic topology of a borderless structure constrain its ability to transform and determine its subsequent observational possibilities, without reference to external space? For this comparison only:

- **What is compared?** Two kinds of borderless surface, a sphere and a torus (the surface of a ring), each given only as a list of triangles. No surrounding space is used. Both follow the same supplied move and the same supplied way of looking.
- **What does the kind of surface fix?** With the number of points held fixed, it fixes the number of edges. A torus has more edges than a sphere, so fewer pairs of points are left unjoined.
- **Can it block all change?** Yes, in one case. A move needs an unjoined pair. A torus with 7 points has none, so it cannot move at all. A sphere with 7 points always can.
- **What about 8 points?** A point with six neighbors has the same local view on both surfaces. On the sphere, some move always takes one neighbor away. On the torus worked here, no move does, although three moves are possible elsewhere. The [comparison](#matched-comparison) lists them.
- **Is the kind of surface the cause?** Not shown. Surface type and edge count always change together here, so the comparison cannot separate them. The sphere has too few edges to block those moves. The torus has enough, but it is the actual arrangement of its edges that blocks them.
- **Does the kind of surface settle what can be seen next?** No. On this same torus, two points with the same local view have different possible next views: marks 6 and 2 give $\{6\}$ and $\{6,7\}$.
- **Can a point tell which surface it is on?** Not from this local view alone, when both kinds are allowed.
- **Does the structure determine what happens?** Its triangles and the supplied rule fix which moves are allowed. They do not fix which one happens, and the rule and the view were supplied, not produced by the surface.

### What the stop rests on

| Item | State | Classification |
| --- | --- | --- |
| Supplied and derived | See the [input ledger](#input-ledger) | Local definitions |
| Seven-vertex control | Every seven-vertex torus in the class is terminal. See the [control](#terminal-control-seven-vertices) | Derived from local definitions |
| L22 | Positive, by one eight-vertex torus checked over every flip. See the [screen](#screen-of-l22) | Derived from local definitions; a planning argument, not a reproduction or a discharged proof obligation |
| Sphere side | Blocking needs at least 21 edges and a sphere has 18. This is necessary for blocking, not sufficient. See [why the sphere differs](#why-the-sphere-differs) | Derived from local definitions, for 8 vertices and degree 6 only |
| Genus as the cause | Not separable from edge count in this comparison | Unsupported |
| Controls | Worked: the seven-vertex torus, one eight-vertex torus, and the two retained RCDS-021 spheres. Not worked: relabeled copies, second flips, other eight-vertex tori, and marks of another degree. No attempted witness failed | Checked by hand; no computation |
| Overlap | RCDS-021 is closest in the model and RCDS-012 in the logic. See the [comparison](#overlap-with-earlier-records) | Comparison of the linked passages only |
| Sources | None relied on. The leads in the [source table](#sources-and-attribution) were not verified | Attribution unresolved; no novelty claimed |
| Gaps | None left in L22 as posed. Whether every such torus omits degree 5 was outside the question | Planning judgment |

C0 is an administrative decision, not an impossibility theorem. It does not say that topology has no effect on transformation. The result depends on the declared classes, flip rule and view, at 7 and 8 vertices. Nothing here concerns physical space, horizons, cosmology, time, consciousness or the origin of laws.

### Phase and parent disposition

| Issue | Outcome | Reason |
| --- | --- | --- |
| [#540](https://github.com/cdcavell/RCDS/issues/540), 0A | Completed; PR #545 merged | Frozen model, terminal control, screen of L22 and overlap check |
| [#541](https://github.com/cdcavell/RCDS/issues/541), 0B | Unstarted; closed as not planned on maintainer instruction, 2026-12-30 | Early stop at 0A; the named witness was already fully checked |
| [#542](https://github.com/cdcavell/RCDS/issues/542), 0C | Unstarted; closed as not planned on maintainer instruction, 2026-12-30 | No open source question affected the answer |
| [#543](https://github.com/cdcavell/RCDS/issues/543), 0D | Completed by this entry on merge | Maintainer instruction |
| [#539](https://github.com/cdcavell/RCDS/issues/539), parent | Completed on merge | Acceptance met through the permitted early stop |

The decision quoted above did not mention #539. It is set to close with this closeout because no phase remains; the maintainer accepts that by merging.

No target is selected and formal activation is deferred. There is no register entry, investigation record, proof obligation, computation, site page, preprint or laboratory change, release, outreach or new review gate. RCDS-021 and all other dispositions are unchanged. No further RCDS-022 work is planned, and any future proposal needs separate maintainer instruction.

### Review priority after closeout

Public status was rechecked on 2026-12-30 and matches the [table above](#review-priority-and-next-step). All thirteen gates coordinated by [#207](https://github.com/cdcavell/RCDS/issues/207) remain open and keep their priority and scopes.

Prepared with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request. This is not independent human review.
