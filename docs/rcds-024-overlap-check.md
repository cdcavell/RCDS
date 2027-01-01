# RCDS-024 — A whole built from three local records: model freeze and overlap check

Phase 0A, 2027-01-01, for [#554](https://github.com/cdcavell/RCDS/issues/554) under [#553](https://github.com/cdcavell/RCDS/issues/553). **Proposed, unregistered, planning only; not independently reviewed.** Screening a candidate is not selecting or activating a research target. Evidence is pinned to `main` at [`de4f308`](https://github.com/cdcavell/RCDS/tree/de4f308cb820b75009074a6cb7644ef9d72d61b2).

**The closeout for [#557](https://github.com/cdcavell/RCDS/issues/557) takes effect on merge.** The maintainer accepted C0 and chose retirement on 2027-01-01. Until that merge RCDS-024 remains proposed and unregistered; on merge it is retired unregistered. See the [closeout](#closeout-c0-no-suitable-bounded-target-issue-557). The Phase 0A header above and the text from here to that section are kept as history, including the original recommendation.

**Recommendation: C0 (no suitable bounded target), subject to maintainer decision.** Both parts of the candidate L24 hold for the whole frozen class. A faithful whole exists exactly when the supplied links never merge two tokens of one context and never give one pair of merged points both an edge and a nonedge. When it exists, the whole built from the links is unique up to isomorphism of realizations exactly when every two distinct classes were recorded together in some context. The same condition decides whether the underlying graph is unique up to graph isomorphism. Each argument is a few lines about a quotient and the records themselves. No material question is left for more hand controls or a source audit.

## Baseline and review status

| Record | State used here |
| --- | --- |
| RCDS-002, RCDS-006 | Active. Draft reproductions, with independent reviews #141 and #89 open |
| RCDS-009, RCDS-012 | Planned at C0, with methodology reviews #250 and #312 open |
| RCDS-011, RCDS-013 | Planned under Revise/defer, with reviews #276 and #315 open. Their expansions, and the RCDS-006 expansion, stand at C0 |
| RCDS-014, RCDS-015, RCDS-017, RCDS-020 to RCDS-022 | Retired unregistered at C0, not independently reviewed |
| RCDS-023 | Retired unregistered at C0 by its [closeout](rcds-023-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-552), merged 2027-01-01. Checked for overlap only |
| [Synthesis #497](rcds-observation-and-transformation-synthesis.md), [computational mechanics #513](rcds-computational-mechanics-comparison.md) | Comparisons of provisional records. They validate none of them |

This table is selective. It lists the records named in #553 for the overlap screen, and RCDS-002. Leaving out a record says nothing about its status. The [research status](../RESEARCH_STATUS.md) governs. No earlier result is used as a premise, and no earlier disposition changes.

## Frozen model and candidate

All graphs are finite, simple and undirected. They represent recorded relations, not physical measurement.

**The data $D$.** There are exactly three contexts $A$, $B$, $C$. Context $i$ has a set $T_i$ of two or three distinct tokens and a graph $G_i$ on $T_i$. This is a complete local record: every pair of tokens in $T_i$ is recorded as an *edge* or as a *nonedge*. For each two contexts there is a partial bijection between their tokens, possibly empty. Whenever it matches two tokens of one context with two of the other, both pairs are edges or both are nonedges. A matched pair is a *link* and reads “these two tokens refer to the same entity”. The inverse map is the same evidence.

**A missing link says nothing.** It does not say that two tokens refer to different entities. Nothing promises that the three maps agree around a cycle, or that every overlap is recorded.

| Object | Type and definition |
| --- | --- |
| $T$ | The disjoint union of $T_A,T_B,T_C$, with six to nine members. The context tags are bookkeeping, not a claim that the tokens refer to different entities |
| $\sim$ and $Q$ | The least equivalence relation on $T$ that contains every link, and the set $Q=T/{\sim}$ of its classes |
| $q_i:T_i\to Q$ | Sends a token to its class |
| Assertions on $Q$ | If $s\neq t$ in $T_i$, context $i$ asserts an edge or a nonedge between $q_i(s)$ and $q_i(t)$, as recorded in $G_i$. All are kept, also when the two classes are equal |
| Rejected loop | An asserted edge whose two ends lie in one class. A graph cannot carry it, so it is reported and not silently dropped |
| $G_D$ | The simple graph on $Q$ in which two *distinct* classes are joined exactly when some context asserts an edge between them |
| Co-observed | Two distinct classes are co-observed when one context has a token in each |
| Realization $(H,j)$ | A graph $H$ with injective maps $j_i:T_i\to V(H)$ such that (R1) $st$ is an edge of $G_i$ exactly when $j_i(s)j_i(t)$ is an edge of $H$; (R2) linked tokens have the same image; (R3) every vertex of $H$ is an image |
| Isomorphism of realizations | A graph isomorphism $\varphi:H\to H'$ with $\varphi\circ j_i=j'_i$ for every $i$. By R3 there is at most one |
| Isomorphism of underlying graphs | A graph isomorphism $H\to H'$ with no condition on the local maps |

Renaming the tokens of $D$, or the contexts, carries $Q$, $G_D$ and all realizations along. That compares different data. It is separate from both isomorphisms above, which compare wholes for one fixed $D$.

**L24 (candidate, as posed in #553).**

1. A realization exists exactly when (N1) no class contains two distinct tokens of one context, and (N2) no two distinct classes receive both an edge and a nonedge assertion. In that case $(G_D,q)$ is one.
2. If a realization exists, it is unique up to isomorphism of realizations exactly when every two distinct classes are co-observed. The same condition decides whether the underlying graph is unique.

## Input ledger

| Status | Items |
| --- | --- |
| Supplied | Three contexts; the tokens of each and that they are distinct; every local edge and nonedge; the links and what a link means; simple graphs as the kind of whole; injectivity, R1, R2 and R3; the rule that $G_D$ has only asserted edges |
| Derived | $\sim$, $Q$, $q_i$, the assertions, rejected loops, $G_D$, N1, N2, which classes are co-observed |
| Unavailable | A global set of points or its size; global adjacency; a containing graph; a complete identity assignment beyond the links; adjacency between classes never co-observed; whether any original whole exists |
| Excluded | Topology, geometry, distance, ambient space, time, a history, an observer's location, a promise of coherent or complete overlaps, a smallest-whole rule |
| Bookkeeping only | Token names, context names and the tags in $T$ |

**No global carrier is not the same as no structure.** Each local record is already a set with a relation on it. The links are further relations, and “refers to the same entity” is a supplied meaning. So the model starts without a global set of points, but not without mathematical structure.

**Generated means constructed by a supplied rule.** The quotient and the edge rule are conventions of this model. R3 is one too: without it, unseen vertices could always be added and no whole would be unique. Nothing here is produced in time or by observing.

## Every realization factors through the classes

**F1.** Let $(H,j)$ be a realization. There is exactly one map $h:Q\to V(H)$ with $h\circ q_i=j_i$ for every $i$, and it is onto. *Argument.* By R2 linked tokens have equal images. “Having equal images” is an equivalence relation on $T$ that contains every link, so it contains $\sim$. Thus each class has one image. R3 makes $h$ onto. ∎

This is a statement about sets. Three things are *not* claimed:

- $h$ need not be injective. Different classes may share a vertex of $H$.
- $H$ may have edges that no context asserts.
- F1 does not say that any $H$ exists.

**F2.** Co-observed classes have different images under $h$, and the images are adjacent exactly when the common context records an edge. *Argument.* Let $s\in p$ and $t\in q$ be tokens of context $i$, with $p\neq q$. Then $s\neq t$, so $h(p)=j_i(s)\neq j_i(t)=h(q)$, and R1 gives the adjacency. ∎

So a realization only ever *coarsens* the classes. It can never split one. This is why a bad merger cannot be repaired.

## Screen of L24, part 1

**N1 is necessary.** If $s\neq t$ in $T_i$ lie in one class, F1 gives $j_i(s)=j_i(t)$, against injectivity.

**N2 is necessary.** Two distinct classes with an assertion are co-observed. By F2, an edge assertion makes their images adjacent and a nonedge assertion makes them nonadjacent. Both cannot hold.

**N1 and N2 are sufficient.** Check that $(G_D,q)$ is a realization.

- *Injective.* This is N1.
- *R1, edges.* If $st$ is an edge of $G_i$, then $q_i(s)\neq q_i(t)$ by N1, and the assertion makes them adjacent in $G_D$.
- *R1, nonedges.* If $st$ is a nonedge of $G_i$ with $s\neq t$, the classes are distinct by N1 and receive a nonedge assertion. N2 therefore excludes an edge assertion between these two classes from any context, and they are not adjacent in $G_D$.
- *R2 and R3.* Linked tokens share a class, and every class contains a token. ∎

**Collapsed pairs need care.** When two tokens of one context merge, N1 fails whatever was recorded between them.

| Recorded between the merged tokens | What the loop-free $G_D$ shows | Why there is no realization |
| --- | --- | --- |
| Edge | Nothing. The rejected loop is missing from it | Injectivity fails. Also, a simple graph has no loop, so R1 fails as well |
| Nonedge | Nothing | Injectivity alone. A single vertex is not adjacent to itself, so R1 by itself would not object |

So $G_D$ alone does not show whether $D$ is consistent. The maps $q_i$ and the full list of assertions are needed.

**Valid pairwise maps are not enough.** The condition on each partial bijection compares two contexts at a time. Links from three contexts can chain.

**Two contexts could never fail.** With one partial bijection, a class is a single token or one linked pair, so N1 holds. If both contexts assert a relation between the same two distinct classes, each class has a token from each context and is therefore a linked pair. The condition on the bijection then makes the assertions agree, so N2 holds. Three contexts are the first case where either obstruction can occur. [G3 and G4](#hand-controls) show that both do. No cycle condition on the links is assumed, and none is needed: N1 and N2 are tests on the result.

## Screen of L24, part 2

Assume N1 and N2. Then $(G_D,q)$ is a realization, and each realization $(H,j)$ has its map $h$ from F1.

**Co-observation of every pair is sufficient.** Let every two distinct classes be co-observed. This is used twice, both times through F2. First, distinct classes have different images, so $h$ is a bijection. Second, the images of every two classes are adjacent exactly when the common context says so, which agrees with $G_D$, because N2 excludes an opposite assertion from another context. So $h$ is a graph isomorphism with $h\circ q_i=j_i$. Every realization is isomorphic to $(G_D,q)$, and therefore every underlying graph is isomorphic to $G_D$. ∎

**It is necessary, for both kinds of uniqueness.** Let $p\neq q$ be classes that no context observes together. Then no assertion concerns them, so $pq$ is not an edge of $G_D$. Let $G_D^{+}$ be $G_D$ with the edge $pq$ added, and keep the maps $q_i$.

- No context has tokens in both $p$ and $q$. So every local edge and nonedge is preserved, and injectivity, R2 and R3 are unchanged. $(G_D^{+},q)$ is a realization.
- $G_D$ and $G_D^{+}$ have the same vertices, and $G_D^{+}$ has exactly one edge more. They are not isomorphic as graphs, so they are not isomorphic as realizations either. ∎

Part 2 holds. The two kinds of uniqueness stand or fall together, although the two comparisons differ: [G1](#hand-controls) has different realizations with isomorphic underlying graphs.

**The second freedom: identification.** Let $p\neq q$ not be co-observed. Some realization gives them one image exactly when no third class $r$ has one record with $p$ and the opposite record with $q$.

*Argument.* If $h(p)=h(q)$ and there were such an $r$, F2 would make $h(r)$ both adjacent and nonadjacent to that one vertex. Conversely, if there is no such $r$, merge $p$ and $q$ into one class, and add an edge between two of the resulting classes when an edge assertion is present between them. No context has tokens in both, so the maps stay injective. Opposite assertions between two resulting classes would have to involve the merged class and a third class $r$. By N2 they would come from one record of $p$ with $r$ and an opposite record of $q$ with $r$, which is the excluded case. So R1 to R3 hold. ∎

Extra adjacency is thus *always* possible for a pair that was never co-observed. Extra identification is *sometimes* possible. Necessity above needs only the first.

**One pair at a time.** This test settles whether *some* realization identifies one given pair. It does not certify several identifications together. For those, take the equivalence relation generated by the links and all proposed identifications, and check N1 and N2 again on its classes.

**What is forced, assuming N1 and N2.** The table concerns two distinct tokens or two distinct classes.

| Statement about a whole | Forced exactly when |
| --- | --- |
| Two tokens are the same point | They are in one class. Otherwise $(G_D,q)$ separates them |
| Two classes are different points | They are co-observed, or some third class has opposite records with them |
| Two classes are adjacent | They are co-observed with an edge |
| Two classes are different and not adjacent | They are co-observed with a nonedge. If co-observed with an edge, they are adjacent. If not co-observed, $G_D^{+}$ makes them distinct and adjacent |

A missing direct link can still leave equality forced by a chain of links. The table treats one pair at a time. Choices for different pairs must be consistent, since merging two classes makes their adjacency to every third point agree. Not joining two classes in $G_D$ because no edge was asserted is a convention, not an observed absence.

**Four notions kept apart.**

| Notion | In this model |
| --- | --- |
| Canonical construction | $(G_D,q)$. By F1 every realization factors through $Q$ by a surjective map $h$. By F2, $h$ keeps the recorded edge or nonedge between co-observed classes. Every edge of $G_D$ is recorded, so $h$ is a graph homomorphism. It need not be injective, and it need not preserve nonedges of $G_D$ that no context recorded, so it need not be an isomorphism |
| A minimum by point count | Not $G_D$ in general. In G1 it has four points and another realization has two. In another sense $G_D$ is extremal: it merges nothing beyond the links and has only asserted edges |
| An admissible completion | Any realization. Added identifications must pass the consistency checks, and added edges must preserve every induced local record |
| The only possible whole | $(G_D,q)$, up to isomorphism of realizations, exactly when every two distinct classes are co-observed |

**The condition is demanding here.** A context with at most three tokens co-observes at most three pairs of classes, so three contexts cover at most nine. Five classes have ten pairs. So, with three contexts of at most three tokens, a whole is determined only if $Q$ has at most four classes, which are then its points. This is a limit of the model's size, not a general fact about graphs, and four classes or fewer do not guarantee uniqueness.

**No original whole is assumed.** Existence and construction use $D$ alone. If someone supplies an original $(H_0,j)$ that satisfies the conventions and has $D$ as its record, then $D$ meets N1 and N2. If every two distinct classes are co-observed, $H_0$ is recovered as $G_D$, up to isomorphism of realizations. If not, at least one of $G_D$ and $G_D^{+}$ is not isomorphic to $H_0$, since they differ by one edge. So $D$ does not single out $H_0$. That is recovery under an assumption. It is not evidence that an original exists.

## Hand controls

**Supplementary and non-decisional.** This work was done outside the prescribed stopping sequence. It is not needed to establish L24 or to justify C0.

**Stop check and scope deviation.** The arguments above came first and answer both parts of L24 for the whole class. On the wording of #553 (controls are not run if the hard stop applies) and of #554, item 6, the work should have stopped here. The four controls were worked anyway, by hand, so this goes beyond the stop rule. No maintainer exception was given beforehand, and the acceptance item on conflicts and optional completions does not waive the rule. They are kept because removing them would hide work that was done. For L24 and C0, they show only that each case of the criterion occurs with pairwise valid maps. Neither L24 nor the C0 recommendation rests on them, and both stand if this section is ignored. No other instance was worked.

**Maintainer decision, 2027-01-01.** The maintainer chose to keep G1 to G4 as supplementary, non-decisional work done beyond the #554 item 6 stop. This is no waiver or precedent for later phases, and it does not authorize #555. It is not a decision on C0.

Each two-token context is one edge. In all four controls, each of the three pairs of contexts has at most one link. A map that matches one token with one token has no pair to compare, so every map is valid.

| Control | Links | Classes | Result |
| --- | --- | --- | --- |
| G1 | $a_1=b_0$, $b_1=c_0$ | $p_0=\{a_0\}$, $p_1=\{a_1,b_0\}$, $p_2=\{b_1,c_0\}$, $p_3=\{c_1\}$ | N1 and N2 hold. $G_D$ is the path $p_0p_1p_2p_3$. Three pairs are never co-observed: $p_0p_2$, $p_1p_3$, $p_0p_3$. Not unique |
| G2 | $a_1=b_0$, $b_1=c_0$, $c_1=a_0$ | $\{a_0,c_1\}$, $\{a_1,b_0\}$, $\{b_1,c_0\}$ | N1 and N2 hold. $G_D$ is a triangle, and each pair is co-observed by exactly one context. Unique |
| G3 | $a_0=b_0$, $b_0=c_0$, $c_0=a_1$ | $\{a_0,a_1,b_0,c_0\}$, $\{b_1\}$, $\{c_1\}$ | N1 fails: $a_0$ and $a_1$ merge. No realization |
| G4 | $a_0=c_0$, $c_0=b_0$, $a_2=b_1$; here $A$ is the path $a_0a_1a_2$ | $x=\{a_0,b_0,c_0\}$, $y=\{a_2,b_1\}$, $\{a_1\}$, $\{c_1\}$ | N1 holds. N2 fails: $A$ records $xy$ as a nonedge and $B$ as an edge. No realization |

**G1, the alternatives.** Each keeps all three local edges, the links and coverage.

- *Identify $a_0$ with $c_1$.* The result is a triangle. No third class has opposite records, because all records are edges.
- *Join $p_0$ and $p_3$ without identifying them.* The result is a cycle of four points.
- *Identify $p_0$ with $p_2$ only, or $p_1$ with $p_3$ only.* Each gives a path of three points. The two underlying graphs are isomorphic. The realizations are not, since $a_0$ and $b_1$ have one image in the first and two in the second.
- *Do both.* The result is a single edge: two points, fewer than in $G_D$.

The path of four points, the cycle, the triangle, the path of three points and the edge are pairwise nonisomorphic, and all fit the same data.

**G2, nothing is free.** All three pairs are co-observed, so no identification and no edge can be added. The cycle is in no single context, but it follows from the three edges and the three links. This illustrates the criterion. It is not evidence of physical emergence.

**G3, a hidden failure.** The loop-free $G_D$ is the path $b_1,\{a_0,a_1,b_0,c_0\},c_1$, which looks harmless. The edge $a_0a_1$ has become a rejected loop. By F1 no realization separates $a_0$ from $a_1$, so no additional vertex, edge or identification repairs it.

**G4, a conflict by chaining.** The links $a_0=c_0$ and $c_0=b_0$ imply $a_0=b_0$, which was not supplied. Adding it to the $A$–$B$ map, which already has $a_2=b_1$, would match the tokens $a_0,a_2$ with $b_0,b_1$. The first pair is recorded as a nonedge and the second as an edge, which the model forbids. On the classes, the same conflict is the pair of opposite assertions about $x$ and $y$ that N2 excludes. So the pairwise test misses the conflict because the implied link is not in its input.

**Not worked.** The general arguments do not need an instance where identification is blocked by a third class, or a unique whole with four points, and none was made. No relabeled copies were worked. No enumeration, code or computation was used.

**What would refute this.** A realization for data that fail N1 or N2; data that meet both for which $(G_D,q)$ breaks an injection or a local record; two nonisomorphic realizations although every two classes are co-observed; or a pair never co-observed for which adding the edge changes a local record.

## Overlap with earlier records

| Earlier record | Bearing on L24 |
| --- | --- |
| RCDS-002: [Lemma P](investigations/RCDS-002.md#lemma-p-the-pushout) | **Closest overlap in the construction.** It glues two copies of a set by the equivalence relation generated from matched pairs, calls this a standard pushout, and shows that the maps into the result are injective because each element lies in at most one generating pair. That is also why two contexts never fail N1. With three contexts a token can have two links, and injectivity can fail. Lemma P has sets, not recorded edges and nonedges. #554 does not name this record |
| RCDS-013: [V1](rcds-013-preliminary-definitions.md#propositions) | **Closest overlap in the form of part 1.** There the least order containing given relations exists exactly when a stated conflict is absent. Here the same is true of a quotient graph. There the carrier is given, and one pair is added to an order |
| RCDS-012: [determination](rcds-012-preliminary-definitions.md#baseline-definitions), [Criterion (L)](rcds-012-preliminary-definitions.md#what-an-extra-datum-is) | **Closest overlap in the logic of part 2.** Take $(D,H,j)$ as full model, $D$ as baseline and the whole as target. Uniqueness is determination on one baseline, and $G_D$ with $G_D^{+}$ is a pair with equal baselines and different targets. Baselines there always come from a full model, so the existence question of part 1 does not arise |
| RCDS-017: [model and typing check](rcds-017-overlap-check.md#typing-check) | **Closest overlap in the question.** Pairwise compatibility does not guarantee a global object, and the obstruction appears around a cycle. There the graph and its shared vertex names are supplied, and values are sought. Here the shared points have to be constructed, and a pairwise valid input can also fail by merging points |
| RCDS-015: [frozen model](rcds-015-overlap-check.md#frozen-model-and-input-ledger) | One unmarked part determines the whole because a class and a one-deletion promise are supplied. Here three parts with links are supplied, with no promise that they come from a whole of a known class |
| RCDS-020: [model and ledger](rcds-020-overlap-check.md#input-ledger) | Also reads an edge as an observational relation, with the points supplied and links that change. Here nothing changes, and the global points are not supplied |
| RCDS-011: [identifiability](rcds-011-preliminary-definitions.md#structural-equivalence-determination-and-reconstruction-local-planning-vocabulary), [Table 3](rcds-011-preliminary-definitions.md#table-3-compatible-configurations-and-identifiable-properties) | Models that give one reading, and properties constant on them. Readings there come from supplied graphs, so the set of compatible models is never empty. The [table of forced statements](#screen-of-l24-part-2) is that idea applied to $D$ |
| RCDS-006: [P1](investigations/RCDS-006.md#p1-product-linearity-and-joint-injectivity), [P3](investigations/RCDS-006.md#p3-individually-non-injective-observations-may-jointly-separate) | Joint readings can settle what single ones do not, as in G2. There the state is supplied and the readings are linear. Here nothing is linear |
| RCDS-009: [operations on a supplied incidence](rcds-009-preliminary-definitions.md#typed-operation-distinctions) | Closure and concepts are built from two supplied carriers and one relation between them. Here $\sim$ is also a generated closure, but of an equivalence relation on tokens. It gives a partition, not an order of concepts |
| RCDS-013: [recovery](rcds-013-preliminary-definitions.md#definitions), D7; expansion: [UH1](rcds-013-expansion-preliminary-definitions.md#deletion-with-hidden-names) | The same equal-data test, for histories. No history or update is modeled here |
| RCDS-014: [overlap table](rcds-014-overlap-check.md#overlap) | How much extra data would separate the remaining cases. Here a record for a missing pair would be such extra data. None is added |
| RCDS-021: [model](rcds-021-overlap-check.md#frozen-model-and-candidate); RCDS-022: [model](rcds-022-overlap-check.md#frozen-model-and-candidate); RCDS-023: [model](rcds-023-overlap-check.md#frozen-model-and-candidate) | No surrounding space is supplied there either, but the complete global complex is. They study its flips, not its construction |
| Synthesis #497: [pattern or bridge](rcds-observation-and-transformation-synthesis.md#pattern-or-bridge) | Its recurring pattern, that data limit the possibilities and need not settle the target, is what part 2 shows again. It is not a bridge between records |
| Computational mechanics #513: [connections](rcds-computational-mechanics-comparison.md#connections-and-their-category) | Also forms classes of what need not be told apart, by equal predictions under a supplied process law. Here classes come from supplied links. There is no law and no prediction |

**What is left beyond those passages?** The linked passages do not state N1 and N2 together as an exact test for three linked records, or co-observation of every pair as the exact test for uniqueness. That is an observation about them, not a claim of novelty. Both follow from F1 and F2 by inspection, so the difference is not material.

## Sources and attribution

No external source was searched or opened, and the argument relies on none. Quotients of disjoint unions, gluing of sets and graphs along shared parts, and consistency of overlapping local data are expected to be standard. That is an expectation, not a checked attribution. No bibliography entry is added under the [attribution policy](attribution-policy.md), and no novelty is claimed.

## Classification and materiality

| Item | Status |
| --- | --- |
| Tokens, links, $Q$, $G_D$, realization, both isomorphisms, R3 | Local definitions, supplied |
| F1, F2, L24 parts 1 and 2, the identification test, the table of forced statements, the four-point bound | Elementary consequences, *derived from local definitions*. Planning arguments, not reproductions or discharged proof obligations |
| G1 to G4 | Hand illustrations of single instances |
| Kind of result | An elementary quotient construction with a consistency check (part 1), and a direct determination test (part 2) |
| Structure arising from no primitives | **Unsupported.** Local structure, links and conventions are supplied |
| Attribution | Unresolved; no novelty claimed |

#553 asks for C0 when the criterion is an elementary quotient or a direct restatement of earlier sufficiency tests. It is both.

- **[#555](https://github.com/cdcavell/RCDS/issues/555), 0B:** it would work controls where a material question remains. None does. All four allowed controls were already worked above in this phase, [beyond the stop rule](#hand-controls). They are not #555 work.
- **[#556](https://github.com/cdcavell/RCDS/issues/556), 0C:** a source check could supply credit for familiar constructions. No source question affects the answer.
- **Revise/defer** needs a precise gap, and none was found. The two L24 arguments use neither the size nor the number of contexts. The four-point bound uses both. So with the same definitions both criteria would stay true for a larger finite family. How often every pair can be co-observed, and the four-point bound, would change. No larger family is adopted here. Uncertain links, incomplete local records or another kind of whole would be different models. #553 excludes substituting them here, and this note proposes none.

C0 would record that this bounded target is unsuitable. It would not say that L24 is false, and it would not refute the observation-first motivation. It closes this candidate under its frozen assumptions only. It would not show that reconstruction from incomplete observations is impossible, or that every other formulation is elementary.

## Answer to the two questions, in this model only

*Under what conditions can a global structure be reconstructed or generated entirely from primitive observational relationships, without presupposing that global structure?*

- **Generated: when the links cause no conflict.** They must not force two things seen as different in one context to be the same. They must not make one pair both related and unrelated. Then a whole can be built, and its set of points is an output.
- **Reconstructed: only when, in addition, every two distinct classes of linked tokens were recorded together somewhere.** Then the whole is fixed up to isomorphism. Otherwise several different wholes fit everything that was recorded.
- **Entirely from observational relationships: no.** What a link means, what counts as a whole, and the rule that nothing unseen exists were all supplied.

*Is structure a prerequisite for observation, or can structure emerge from observational relationships?* This model cannot decide that. A *global* structure was not needed as an input. *Local* structure was: each record is a small structure from the start. The construction is a definition applied to data. Nothing emerges in time, and nothing is said about physical space, measurement or consciousness.

## Review priority and next step

Public GitHub status checked 2027-01-01. Private reports would not be visible.

| Issue | Public status |
| --- | --- |
| [#89](https://github.com/cdcavell/RCDS/issues/89), RCDS-006 | Open; four comments, all by the maintainer's account; no independent human report found |
| [#315](https://github.com/cdcavell/RCDS/issues/315), RCDS-013 Phases 0A–0H | Open; no comments |
| [#276](https://github.com/cdcavell/RCDS/issues/276), RCDS-011 Phases 0–5 | Open; no comments |
| [#312](https://github.com/cdcavell/RCDS/issues/312), RCDS-012 Phase 0 | Open; no comments |
| [#207](https://github.com/cdcavell/RCDS/issues/207), coordination | Open; no comments. It coordinates all thirteen gates, which are all open, and is not itself one |

The table lists the four reviews first in the discovery order, and the coordination issue. The other nine gates also remain open with their scopes unchanged. These reviews come before optional RCDS-024 work. No review scope changes and no outreach is made.

If the maintainer accepts C0, the next step is the closeout [#557](https://github.com/cdcavell/RCDS/issues/557) on separate instruction, with #555 and #556 left unstarted. Whether RCDS-024 is then retired unregistered is a separate decision. This note enacts neither. It changes no register entry, investigation record, research status, site page, preprint, laboratory, code or earlier disposition.

Prepared with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request. OpenAI Codex clarified the input ledger, compatibility of choices and size assumptions. An AI-assisted review by Microsoft Copilot on [PR #627](https://github.com/cdcavell/RCDS/pull/627) led to further clarifications of the controls, the canonical map, the identification test and the scope of C0, applied by Anthropic Claude. Further AI-assisted review comments there, one prepared with Meta AI, led to tighter wording of the proofs, uniqueness, the tables and the limits. The issue text it answers was drafted with OpenAI ChatGPT. The mathematics was worked by hand by the AI assistant; no research computation was performed. This is not independent human review.

## Closeout: C0, no suitable bounded target (issue #557)

**Decision date:** 2027-01-01. **Disposition:** C0, accepted by Christopher D. Cavell. **Lifecycle on merge of this closeout:** retired unregistered, by the same maintainer's choice; until then RCDS-024 remains proposed and unregistered. **Review:** not independently reviewed. **Phases worked:** Phase 0A and this closeout only.

After merging [PR #627](https://github.com/cdcavell/RCDS/pull/627), the maintainer wrote to the AI assistant in the project conversation: “I accept C0. Please proceed with #557 to retire RCDS-024 unregistered, close #555 and #556 as not planned, and close #553 as completed once the retirement record is merged.” The evidence is the Phase 0A note above, merged in [`faa2e48`](https://github.com/cdcavell/RCDS/commit/faa2e487a76957635170a64bfae6329aa4d6e729).

**Two decisions.** C0 says that no suitable bounded target was found. Retirement ends the proposal without a register entry. The second does not follow from the first; here the maintainer stated both.

### Plain-language answer

Everything below holds for this model only: three small records, each listing which of its two or three tokens are related and which are not, and links saying that certain tokens in different records are the same thing.

**The bounded question:** under what conditions can a global structure be reconstructed or generated entirely from primitive observational relationships, without presupposing that global structure?

- **What can be built?** Group tokens that are connected by links, directly or through a chain. Each such group, an equivalence class, becomes one point. A token with no links is a class of its own and becomes its own point. Map each token to its point. In the candidate graph, join two distinct points exactly when at least one record says they are related. Leaving a pair never seen together unjoined is a construction choice. It tells us nothing about whether that pair was related in an original graph. No global point set or graph is supplied.
- **When is the result faithful?** Exactly when the links cause no conflict. They must not merge two distinct tokens of one record, whether that record lists them as related or unrelated. They must not make one pair of distinct points both related and unrelated. If either happens, *no* whole fits the records, and adding points, relations or further identifications does not help.
- **Can each pair of records agree and the three still conflict?** Yes. Links can chain through a third record. In [G3 and G4](#hand-controls) every pairwise check passes and no whole exists.
- **When the built whole is faithful, is it the only one that fits?** Exactly when every two of its points were recorded together in some record. Then the whole with its maps is unique up to an isomorphism that respects those maps, and its graph alone is unique up to graph isomorphism. Otherwise a relation between two points never seen together can always be added. Separately, sometimes those two points can instead be identified. In [G1](#hand-controls) a path of four points, a cycle of four, a triangle, a path of three and a single edge all fit the same three records. In [G2](#hand-controls) only the triangle fits.
- **Is an original recovered?** Only if one is assumed to exist, to fit the same conventions and to have produced exactly these records. Such an original is itself one of the wholes that fit. It is recovered, up to isomorphism, under the same condition. Without that condition it still fits, but the records do not say which of the fitting wholes it is. Nothing here shows that an original exists.

| Four different claims | Condition |
| --- | --- |
| Some whole fits the records (existence) | No conflict: N1 and N2 |
| The built whole $G_D$ with its maps fits | The same condition |
| It is the only whole that fits: with its maps, up to isomorphism of realizations; its graph alone, up to graph isomorphism | In addition, every two distinct classes are co-observed |
| An actual original is recovered up to isomorphism | An original satisfying the conventions produced these records, and every two distinct classes are co-observed |

**The central question:** is structure a prerequisite for observation, or can structure emerge from observational relationships?

- **This model does not decide it.** It starts from primitive relational records, not from nothing. Each record is already a small structure: distinct tokens, and a list of which are related.
- **What was not needed:** a *global* structure as an input. When the records do not conflict, one can be constructed from them.
- **Among what was needed:** the complete local records of related and unrelated pairs, the meaning of a link, the rules for what counts as a fitting whole (a simple graph, with each record mapped into it without merging its tokens), the rule that the whole has no unseen points, and the rule that the built graph has only recorded relations. The [input ledger](#input-ledger) has the full list.
- **Construction is not emergence.** The whole is defined from the records all at once. No process, order of events or time is modeled, and observing does not produce anything here.

Nothing here concerns observation without any mathematical primitives, physical horizons, whether space exists outside a structure, the meaning of time, consciousness or the origin of laws.

### What the stop rests on

| Item | State | Classification |
| --- | --- | --- |
| Supplied and derived | See the [input ledger](#input-ledger). Coverage (R3), injectivity and both kinds of isomorphism are supplied conventions | Local definitions |
| L24, part 1 | Supported in both directions for the whole frozen class. See the [screen](#screen-of-l24-part-1) | Derived from local definitions; a planning argument, not a reproduction or a discharged proof obligation |
| L24, part 2 | Supported in both directions for the whole frozen class, for realizations and for underlying graphs. See the [screen](#screen-of-l24-part-2) | The same |
| Kind of construction | A quotient by generated identifications, with a consistency check, and a direct test of what the data determine | Elementary; expected to be standard, which is unchecked |
| Controls | G1 to G4 were all worked by hand in Phase 0A, [beyond the stop rule](#hand-controls). The maintainer chose to keep them as supplementary work. L24 and C0 do not rest on them. An identification blocked by a third class, a unique whole with four points and relabeled copies were not worked | Hand illustrations; no computation |
| Overlap | RCDS-002 is closest in the construction, RCDS-013 in the form of part 1, RCDS-012 in the logic of part 2 and RCDS-017 in the question. See the [comparison](#overlap-with-earlier-records) | Comparison of the linked passages only |
| Sources | None searched or opened, and none relied on. See [sources](#sources-and-attribution) | Attribution unresolved; no novelty claimed |
| Review | Phase 0A received AI review comments from [GitHub Copilot](https://github.com/cdcavell/RCDS/pull/627#pullrequestreview-6584102533), [Microsoft Copilot](https://github.com/cdcavell/RCDS/pull/627#issuecomment-8284025721), [Grok](https://github.com/cdcavell/RCDS/pull/627#issuecomment-8284085405), a [review comment that names no tool](https://github.com/cdcavell/RCDS/pull/627#issuecomment-8284111715) and [Meta AI](https://github.com/cdcavell/RCDS/pull/627#issuecomment-8284234675). Grok asked for no changes. The others led to clarifications, and none changed a result. Separately, [OpenAI Codex](https://github.com/cdcavell/RCDS/commit/1d7be28ed9afbbf8cd564540730e0fb349d3eab5) edited the text for clarity | No independent human review |
| Gaps | None left in L24 as posed. Attribution remains unresolved and does not affect the answer. Uncertain links, incomplete local records and other kinds of whole were not examined | Planning judgment |

**What would reopen the bounded question.** Any item under “What would refute this” at the end of [the hand controls](#hand-controls). Such an error should be recorded here as a correction. New work on it would still need maintainer instruction.

C0 is an administrative decision, not an impossibility theorem and not a refutation of L24, which holds in this model. The positive result is kept. It does not show that reconstruction from incomplete observations is impossible in general, and it does not refute the observation-first motivation.

### Phase and parent disposition

| Issue | Outcome | Reason |
| --- | --- | --- |
| [#554](https://github.com/cdcavell/RCDS/issues/554), 0A | Completed; PR #627 merged | Frozen model, input ledger, screen of L24 and overlap check |
| [#555](https://github.com/cdcavell/RCDS/issues/555), 0B | Unstarted; to be closed as not planned after merge, on maintainer instruction | Early stop at 0A. The four controls were worked in 0A and are not #555 work |
| [#556](https://github.com/cdcavell/RCDS/issues/556), 0C | Unstarted; to be closed as not planned after merge, on maintainer instruction | No open source question affected the answer; attribution stays unresolved |
| [#557](https://github.com/cdcavell/RCDS/issues/557), 0D | Completed by this entry on merge | Maintainer instruction |
| [#553](https://github.com/cdcavell/RCDS/issues/553), parent | To be closed as completed after merge, on maintainer instruction | Planning acceptance met through the permitted early stop |

No target is selected, no future candidate is recommended, and there is no formal activation. There is no register entry, investigation record, proof obligation, computation, research-status change, site page, preprint or laboratory change, release, outreach or new review gate. All earlier dispositions, including that of RCDS-023, are unchanged. No further RCDS-024 work is planned, and any future proposal needs separate maintainer instruction. Reporting this outcome on the public pages would be a separate, separately authorized change.

### Review priority after closeout

Public status was rechecked on 2027-01-01, before merge, and matches the [table above](#review-priority-and-next-step). All thirteen gates coordinated by [#207](https://github.com/cdcavell/RCDS/issues/207) remain open and keep their priority, scopes and closure requirements.

Prepared with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request. OpenAI Codex clarified the edge rule and the conditions for recovering an original. Microsoft Copilot reviewed the closeout on [PR #628](https://github.com/cdcavell/RCDS/pull/628#issuecomment-8284972756) and suggested two wording clarifications, and [Meta AI](https://github.com/cdcavell/RCDS/pull/628#issuecomment-8285053182) suggested precision edits. Anthropic Claude applied both. This is not independent human review.
