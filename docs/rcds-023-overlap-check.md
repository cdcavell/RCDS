# RCDS-023 — Joint choice of a move and an observer position: model freeze and overlap check

Phase 0A, 2027-01-01, for [#549](https://github.com/cdcavell/RCDS/issues/549) under [#548](https://github.com/cdcavell/RCDS/issues/548). **Proposed, unregistered, planning only; not independently reviewed.** Screening a candidate is not selecting or activating a research target. Evidence is pinned to `main` at [`67ca47a`](https://github.com/cdcavell/RCDS/tree/67ca47a551988965733db1105f966c94768ee08d).

**The closeout for [#552](https://github.com/cdcavell/RCDS/issues/552) takes effect on merge.** The maintainer accepted C0 and chose retirement on 2027-01-01. Until that merge RCDS-023 remains proposed and unregistered; on merge it is retired unregistered. See the [closeout](#closeout-c0-no-suitable-bounded-target-issue-552). The Phase 0A header above and the text from here to that section are kept as history, including the original recommendation.

**Recommendation: C0 (no suitable bounded target), subject to maintainer decision.** The candidate L23 has a negative answer for the whole frozen class, by a hand argument about symmetry. One step of joint choice does occur: an eight-vertex sphere is given below whose triangles single out exactly one pair of a position and a move. Two such steps in a row for the same position never occur. Each such step strictly enlarges the symmetry group. In a two-step chain the group orders would be 1, 2 and at least 4, so the third group would contain a nontrivial rotation at the tracked vertex. The eight-vertex screen then leaves only one possible third complex, $M$, and working backwards from it fails in every case. No material gap is left in that answer for more hand controls or a source audit. Attribution remains unresolved, as recorded below.

## Baseline and review status

| Record | State used here |
| --- | --- |
| RCDS-018 to RCDS-022 | Retired unregistered at C0. Closeouts: [018](rcds-018-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-477), [019](rcds-019-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-485), [020](rcds-020-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-493), [021](rcds-021-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-537), [022](rcds-022-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-543). None independently reviewed |
| RCDS-016 | Retired unregistered at C0, not independently reviewed |
| RCDS-009, RCDS-012 | Planned at C0, with methodology reviews #250 and #312 open |
| RCDS-011, RCDS-013 | Planned under Revise/defer, with reviews #276 and #315 open. Their expansions, and the RCDS-006 expansion, stand at C0 |
| [Synthesis #497](rcds-observation-and-transformation-synthesis.md), [computational mechanics #513](rcds-computational-mechanics-comparison.md) | Comparisons of provisional records. They validate none of them |
| Public summaries, [PR #547](https://github.com/cdcavell/RCDS/pull/547) | Merged. Not used as evidence; the records above are |

The [research status](../RESEARCH_STATUS.md) governs. This note uses the class and the flip of RCDS-021 and its two explicit spheres. It changes no earlier disposition.

## Frozen model and candidate

The carrier has exactly eight vertices. The definitions of complex, link, degree, closed surface and legal flip are those of the [RCDS-021 model](rcds-021-overlap-check.md#frozen-model-and-candidate), together with orientability as stated in the [RCDS-022 model](rcds-022-overlap-check.md#frozen-model-and-candidate). The class is the closed, connected, orientable complexes with vertices minus edges plus triangles equal to 2. So every member has 18 edges and 12 triangles. Vertex names are bookkeeping. **Nothing is marked.**

| Object | Type and definition |
| --- | --- |
| $K$ | A member of the class. Its set of triangles is the entire instance-specific input |
| Legal flip $e=ab$ | An edge whose triangles are $abc$ and $abd$ with $cd$ not an edge. The result $K_e$ has $acd$ and $bcd$ instead |
| $\mathrm{Aut}(K)$ | The group of vertex permutations that send triangles to triangles |
| Fixed vertex | A vertex $v$ with $\varphi(v)=v$ for every $\varphi\in\mathrm{Aut}(K)$ |
| Fixed edge | An edge with $\{\varphi(a),\varphi(b)\}=\{a,b\}$ for every $\varphi$. Its endpoints may be exchanged |
| $W(K)$ | The pairs $(v,e)$ with $e$ legal and fixed, $v$ fixed, and $\deg v$ different in $K$ and $K_e$ |
| $U(K)$ | The pairs $(v,e)\in W(K)$ for which $v$ is also fixed by every element of $\mathrm{Aut}(K_e)$ |
| Reading at $v$ | The closed star of $v$ up to isomorphisms that fix $v$, which [is the degree](rcds-021-overlap-check.md#frozen-model-and-candidate) |
| $S(K,v)$ | The set of degrees of $v$ after *any* legal flip of $K$, fixed or not |

$K_e$ in the definition of $U$ is a hypothetical complex computed from $K$ and $e$. It is not a report from a realized future.

**L23 (candidate, as posed in #548).** Is there a $K$ in the class with $U(K)=\{(v,e)\}$ such that $K'=K_e$ has $U(K')=\{(v,f)\}$ at the same vertex $v$, and $S(K,v)\ne S(K',v)$?

**Class membership and preservation.** The [RCDS-021 argument](rcds-021-overlap-check.md#typing-check) shows that a legal flip keeps edges in two triangles, links as single cycles, the graph connected and the counts unchanged. The [RCDS-022 argument](rcds-022-overlap-check.md#typing-check) adds orientability. The same arguments cover the reverse flip, which is always legal. None uses a surrounding space. The negative argument needs only the listed incidence and surface hypotheses, which every triangulated sphere here satisfies. For the examples, the [two disk gluings](rcds-021-overlap-check.md#one-witness-eight-vertices-degree-six) establish spherical membership for $L$ and $K_0$. The legal flips $L \to N \to M$ below replace a triangulated quadrilateral disk by the same disk with the other diagonal, keeping its boundary. Thus $N$ and $M$ are spheres too. No converse from the Euler count is needed.

**Renaming.** If $h:K\to K^*$ is an isomorphism, conjugation by $h$ carries $\mathrm{Aut}(K)$ to $\mathrm{Aut}(K^*)$, legal flips to legal flips and $K_e$ to $K^*_{h(e)}$. So $W(K^*)=h(W(K))$ and $U(K^*)=h(U(K))$. This is a check that the definitions do not depend on names. It is different from uniqueness: $U$ can be empty or have several members and still respect renaming.

**Labels cannot help.** For distinct vertices in one orbit, some automorphism sends the first to the second. It need not swap them. A rule respecting renaming cannot select either as a unique vertex. A canonical labeling algorithm outputs a standard copy of $K$. When $K$ has symmetries, it does not say which original vertex in a nontrivial orbit is meant.

## Input ledger

| Status | Items |
| --- | --- |
| Supplied | The class and the number eight; the triangles of $K$; the flip rule; the closed star as the reading; isomorphism as the comparison; the two requirements in $U$, that the degree changes and that $v$ stays fixed in $K_e$ |
| Derived from the triangles | Edges, links, degrees, automorphisms, legal flips, fixed vertices and edges, $W$, $U$, the selected pair when $U$ has exactly one member, the successor for that pair, $S$ |
| Not derived | Which flip happens when $U$ does not have exactly one member; why this rule, reading or requirement is used |
| Not supplied | A mark, an order on vertices, an outside space, coordinates, an orientation choice, a clock, a scheduler, a history, a random seed, a target |
| Bookkeeping only | Vertex names; following $v$ from $K$ to $K'$ when two sets $U$ are compared |

**$U$ is a test on the whole complex.** Fixedness quantifies over automorphisms of the entire complex. For example, $w$ has degree six in both $L$ and $N$ below. It can move in $L$ but is fixed in $N$. An observer with only the star of $v$ has one number, the degree. Nothing here says that such an observer could find $\mathrm{Aut}(K)$, $U(K)$ or its own position.

**Three sizes of $U$ and a separate orbit question.**

- $U(K)$ is empty: no joint choice is available under this test.
- $U(K)$ has several members: the test leaves the choice open.
- Before imposing fixedness, a family of candidate moves may form one orbit of size greater than one. That determines a type only. Every pair in $U$ already has a singleton orbit.
- $U(K)$ has one member: the test forces one pair on this instance. That is not a law for all instances, and it does not say that the move happens.

## The pairing control for W

Let $e=ab$ be legal and fixed, with opposite vertices $c$ and $d$. The flip lowers the degrees of $a$ and $b$ by one, raises those of $c$ and $d$ by one, and changes no other degree. Every automorphism of $K$ preserves $\{a,b\}$, hence also the two triangles on $ab$ and the pair $\{c,d\}$. So if it fixes one member of a pair, it fixes the other. If $(v,e)\in W(K)$, the degree of $v$ changes, so $v$ is one of $a,b,c,d$. Call the other member of its pair the *partner* of $v$.

**Result.** For each fixed legal $e$, the vertices that appear with $e$ in $W(K)$ come in partner pairs. So $W(K)$ has an even number of members and never exactly one. The control holds as #548 stated it. It is an elementary symmetry fact.

**Does the filter in $U$ remove the obstruction?** Yes, it can. The partner can be fixed in $K$ and moved by a new symmetry of $K_e$. The [control $N$](#three-hand-controls) below shows this happening. What the filter requires is stated next.

## Each single choice enlarges the symmetry

**G1.** If $e$ is a fixed legal edge of $K$, then $\mathrm{Aut}(K)\subseteq\mathrm{Aut}(K_e)$. *Argument.* Every automorphism preserves $\{a,b\}$ and $\{c,d\}$, so it permutes the two removed triangles, the two added ones, and all the others. ∎

**G2.** If $U(K)=\{(v,e)\}$, then $\mathrm{Aut}(K)\subsetneq\mathrm{Aut}(K_e)$, and the new edge $cd$ is not fixed by $\mathrm{Aut}(K_e)$. *Argument.* The partner $v'$ of $v$ is fixed by $\mathrm{Aut}(K)$, so $(v',e)\in W(K)$. It is not in $U(K)$, so some automorphism of $K_e$ moves $v'$. That automorphism is not in $\mathrm{Aut}(K)$. If $cd$ were fixed by $\mathrm{Aut}(K_e)$, then G1 for the reverse flip would give $\mathrm{Aut}(K_e)\subseteq\mathrm{Aut}(K)$. ∎

**G3.** An automorphism that fixes a vertex $x$ and acts as the identity on its link is the identity. So the automorphisms that fix $x$ act on the link cycle of $x$ faithfully, as a group of rotations and reflections. *Argument.* It fixes all vertices of a triangle. Each neighboring triangle shares two fixed vertices, so its third vertex is fixed too. All triangles are reached in this way. ∎

**G4.** If $(v,e)\in W(K)$, then $\mathrm{Aut}(K)$ has at most two elements, and one that is not the identity acts on the link of $v$ as a reflection. *Argument.* All of $\mathrm{Aut}(K)$ fixes $v$. If $v$ is $a$ or $b$, then its partner is a fixed vertex of the link cycle. If $v$ is $c$ or $d$, then $ab$ is a fixed edge of the link cycle. At most one reflection and no nontrivial rotation does either. ∎

**Consequence for L23.** Suppose $K$, $K'=K_e$ and $K''=K'_f$ come from a positive case. By G2 twice, $\mathrm{Aut}(K)\subsetneq\mathrm{Aut}(K')\subsetneq\mathrm{Aut}(K'')$. By G4 the middle group has at most two elements. So:

1. $\mathrm{Aut}(K)$ is trivial.
2. $\mathrm{Aut}(K')$ has order 2, and its nontrivial element acts as a reflection on the link of $v$ in $K'$.
3. $\mathrm{Aut}(K'')$ fixes $v$ and strictly contains the order-2 group $\mathrm{Aut}(K')$, so its order is at least 4. By G3 it acts faithfully on the link of $v$ in $K''$ by rotations and reflections. Any such group of order at least 4 contains a nontrivial rotation, since the product of two different reflections is one.

These steps use no count of vertices.

## Only one possible third complex

**Stop check before using examples.** The overlap tests and G1–G4 restrict a possible chain to the group sizes above. They do not exclude those sizes or show that persistence separates partners. This leaves a question about the actual incidences on eight vertices. G5 and the reverse flips address it by necessary cases. The three controls below also occur in that argument and check the separate one-step question.

Here the number eight enters. Two spheres from [RCDS-021](rcds-021-overlap-check.md#one-witness-eight-vertices-degree-six) are needed, and one new complex $M$.

| Complex | Triangles | Fixed vertices |
| --- | --- | --- |
| $L$ (open) | $v$ and $w$ each joined to all six edges of the cycle $1,2,3,4,5,6$ | **None.** Exchanging $v$ and $w$ is an automorphism, and so is rotating the cycle |
| $K_0$ (capped; called $K$ in RCDS-021) | The six at $v$; $123$, $345$, $561$; $w13$, $w35$, $w51$ | **None.** It is the tetrahedron $v135$ with one cap on each face: $w$ on $135$, $2$ on $v13$, $4$ on $v35$, $6$ on $v51$. Every permutation of $v,1,3,5$ extends to the caps |
| $M$ | $w12$, $w23$, $w34$, $w45$, $w56$, $w61$; $v23$, $v35$, $v56$, $v62$; $126$, $345$ | **Exactly $v$ and $w$,** see below |

**The group of $M$.** The degrees are 6 at $w$, 4 at $v$, 3 at $1$ and $4$, and 5 at the rest. So $v$ and $w$ are fixed, and every automorphism preserves the cycle around $w$ and the opposite pair $\{1,4\}$. That leaves four maps, and all four are automorphisms: the identity, the reflections

$$r_1=(2\,6)(3\,5),\qquad r_2=(1\,4)(2\,3)(5\,6),$$

and the half turn $(1\,4)(2\,5)(3\,6)$. They move every vertex except $v$ and $w$.

**G5.** Let $X$ be in the class, let $x$ be a vertex fixed by $\mathrm{Aut}(X)$, and let some automorphism act on the link of $x$ as a nontrivial rotation. Then $X$ is isomorphic to $M$, with $x$ corresponding to $v$ or $w$.

*Argument.* Some power $\rho$ of that rotation has prime order $p$, and $p$ divides $k=\deg x$. So $(k,p)$ is $(3,3)$, $(4,2)$, $(5,5)$, $(6,2)$, $(6,3)$ or $(7,7)$.

Two details justify the case reductions below. First, a collection of triangles already using each of its edges twice must exhaust the surface. Triangles at each vertex are connected through shared edges because its link is a cycle, and the vertex graph is connected. Second, on a four-cycle a half turn pairs opposite vertices. Specifying the two exchanged pairs therefore determines all four cycle edges. When applying a previously analyzed degree-six case at another vertex $y$, only fixedness under $\rho$ is needed for the incidence count. Fixedness of $x$ under the full group is used to exclude the resulting symmetric cases.

*Other vertices fixed by $\rho$.* At any of them $\rho$ acts nontrivially on the link, by G3, and in fact as a rotation. For odd $p$ this holds because a reflection has order 2. For $p=2$, $\rho$ preserves the orientation at $x$, hence everywhere on the connected orientable surface, while a reflection at a fixed vertex would reverse it. So no two vertices fixed by $\rho$ are adjacent, and each has as neighbors a union of $\rho$-orbits of size $p$. Write $1,\ldots,k$ for the link of $x$ in order.

- **$k=7$.** The five triangles not at $x$ are permuted by $\rho$, which has order 7, so each is preserved. A map of order 7 that preserves a triangle fixes its vertices, but $\rho$ fixes none of the seven. Impossible.
- **$k=5$.** The other two vertices are fixed by $\rho$, so each is joined to all five link vertices. With the edges at $x$ and in the link this gives 20 edges, more than 18. Impossible.
- **$k=6$.** One other vertex $y$ remains, and $\rho$ fixes it. Its degree is a multiple of $p$, at least 3, and at most 6 because $y$ is not adjacent to $x$.
  - *$\deg y=6$.* The triangles at $x$ and $y$ are all twelve, so both use the same cycle. This is $L$.
  - *$p=3$, $\deg y=3$.* Name the neighbors of $y$ as $1,3,5$. The other three triangles must supply the second triangle for the six link edges and for $13$, $35$, $51$, which are nine sides, so they have no other edges. The one on $12$ has third vertex $z$ with $2z$ among these, so $z=3$. Likewise for the rest. This is $K_0$.
  - *$p=2$, $\deg y=4$.* Name the two neighbors missing at $y$ as $1,4$. The half turn exchanges $2,5$ and $3,6$, so the link of $y$ is $2,3,5,6$. The last two triangles must supply $34$, $45$, $35$ and $61$, $12$, $26$. This is $M$, with $x=w$ and $y=v$.
- **$k=4$, $p=2$.** Three other vertices remain, so one or three are fixed by $\rho$.
  - *Three.* Each has even degree at least 3, hence at least 4, and only $1,2,3,4$ are available as neighbors. With $x$ that makes 16 edges, and the link adds 4. Impossible.
  - *One, $y$, and an exchanged pair $z,z'$.* If $\deg y=6$, the case $k=6$, $p=2$ applied at $y$ gives $L$ or $M$; in $M$ the other vertex fixed by the half turn is $v$, so $x=v$. If $y$ is joined to $1,2,3,4$, its link is the same cycle, and the eight triangles at $x$ and $y$ close up with six vertices. Impossible. Otherwise name the neighbors of $y$ as $1,3,z,z'$, with link $1,z,3,z'$. Exactly two edges are not yet listed. The triangle on $12$ away from $x$ has third vertex 3, 4, $z$ or $z'$. With 3 or 4, its image under $\rho$ closes up the surface on $x,1,2,3,4$. So name it $12z$; then $34z'$ is its image, and the two missing edges are $2z$ and $4z'$. The triangle on $23$ must then be $23z$, and its image is $41z'$. This is $L$ with $1$ and $3$ in the places of $v$ and $w$.
- **$k=3$, $p=3$.** Four other vertices remain, so one or four are fixed by $\rho$.
  - *Four.* With $x$ there are five fixed vertices, no two adjacent. So each triangle contains one of the edges $12$, $23$, $31$. That allows at most six triangles. Impossible.
  - *One, $y$, and an orbit $z_1,z_2,z_3$.* If $\deg y=6$, the case $k=6$, $p=3$ applied at $y$ gives $L$ or $K_0$. If $y$ is joined to $1,2,3$, the triangles at $x$ and $y$ close up with five vertices. Impossible. Otherwise the link of $y$ is $z_1,z_2,z_3$, and six triangles remain. None is $123$ or $z_1z_2z_3$, since either would close up with a star. So each of the six has one link edge of $x$ or of $y$ and a third vertex from the other link. Name them $12z_3$, $23z_1$, $31z_2$ (the names follow $\rho$). The triangle on $z_1z_2$ has third vertex 1, 2 or 3. With 1 the edge $1z_1$, and with 2 the edge $2z_2$, would lie in one triangle only. So it is 3, and the images under $\rho$ follow. Exchanging $x$ with $y$ and each $i$ with $z_i$ is an automorphism, so $x$ is not fixed.

In $L$ and $K_0$ no vertex is fixed, so $x$ cannot be fixed there. Only $M$ is left. ∎

## Screen of L23

By the [consequence above](#each-single-choice-enlarges-the-symmetry) and G5, a positive case has $K''=M$, and the tracked vertex is $v$ or $w$ in the names of $M$. Work backwards.

**The last step.** $K'$ comes from $M$ by a legal reverse flip of an edge $g$. By G1, $\mathrm{Aut}(K')\subseteq\mathrm{Aut}(M)$. So every element of $\mathrm{Aut}(K')$ preserves both $K'$ and $M$, hence the two triangles of $M$ that are not in $K'$, and hence their common edge $g$. The nontrivial element is not the half turn, which preserves no edge of $M$. So it is $r_1$ or $r_2$.

| Reflection | Edges of $M$ it preserves | Flip |
| --- | --- | --- |
| $r_1$ | $w1$, $w4$ | Blocked by the edges $26$ and $35$ |
| $r_1$ | $26$, $35$ | Legal: $26$ becomes $v1$, $35$ becomes $v4$. The half turn exchanges the two |
| $r_2$ | $23$, $56$ | Legal: each becomes $vw$. The half turn exchanges the two |

The half turn fixes $v$ and $w$ and exchanges $26$ with $35$ and $56$ with $23$. So $35$ and $23$ may stand for their pairs without changing the tracked vertex or the conclusion. For $26$, $K'$ is the half-turn image of the complex $N$ below, not $N$ itself.

- **$g=23$.** Then $f=vw$ in $K'$. Both $v$ and $w$ are fixed by $\mathrm{Aut}(M)$, and so by its subgroup $\mathrm{Aut}(K')$. The flip of $f$ changes both degrees. So both $(v,f)$ and $(w,f)$ are in $U(K')$. Not a single pair. Excluded.
- **$g=35$.** The four vertices involved are $3,5,4,v$, and only $v$ is fixed by $\mathrm{Aut}(M)$. So the tracked vertex is $v$, and $f=v4$. Call this complex $N$.

$$N:\quad w12,w23,w34,w45,w56,w61,\quad v23,v34,v45,v56,v62,\quad 126.$$

So $K'=N$ and $\mathrm{Aut}(N)=\{\mathrm{id},r_1\}$. As a direct check, $w$ is the only vertex of degree 6 and $1$ the only one of degree 3, which leaves at most the identity and $r_1$.

**The first step.** $K$ comes from $N$ by a legal reverse flip of an edge $g'$ with $v$ in at least one of its two triangles. Otherwise $v$ would have the same degree in $K$ and $N$, and $(v,e)$ would not be in $W(K)$. By G2, $g'$ is not preserved by $r_1$. The edges at $v$ and in the link $2,3,4,5,6$ of $v$, without the preserved $v4$ and $26$, form four pairs exchanged by $r_1$. One of each pair is enough: $r_1$ fixes $v$ and carries the $K$ for one member to the $K$ for the other, and the definitions respect renaming.

| $g'$ | Becomes | Why this $K$ fails |
| --- | --- | --- |
| $v2$ | $36$ | $K$ has triangles $w12,w23,w34,w45,w56,w61,v34,v45,v56,v36,236,126$. The map $(w\,6)(v\,4)$ is an automorphism, but $\mathrm{Aut}(K)$ must be trivial |
| $v3$ | $24$ | $K$ has triangles $w12,w23,w34,w45,w56,w61,v24,v45,v56,v62,234,126$. The map $(w\,2)(v\,5)$ is an automorphism, but $\mathrm{Aut}(K)$ must be trivial |
| $23$ | $vw$ | Then $e=vw$. If $(v,e)\in U(K)$, then $e$ is fixed by $\mathrm{Aut}(K)$. Since $w$ is fixed by $\mathrm{Aut}(N)$, and so by $\mathrm{Aut}(K)$, also $(w,e)\in U(K)$. Not a single pair |
| $34$ | $vw$ | The same |

**L23 is answered: no.** No eight-vertex sphere in the frozen class has $U(K)=\{(v,e)\}$ and then $U(K')=\{(v,f)\}$ at the same vertex. This covers the whole class. It is not inferred from failed examples. ∎

**The third condition was never in play.** L23 also asks that $S(K,v)\ne S(K',v)$. The argument does not use it. By the [accepted table](rcds-021-overlap-check.md#screen-of-l21) it would hold by itself: the degree of $v$ changes by one, and for $n=8$ the sets for degrees 3 to 7 are all different, whichever of its two values degree 6 takes.

## Three hand controls

#548 allows three unmarked controls: the two spheres of RCDS-021, and $L$ after the flip of $v1$.

**$K_0$ and $L$.** No vertex is fixed, so $W$ and $U$ are empty. These are negative controls for the choice. They say nothing about other spheres.

**$L$ after the flip of $v1$.** In $L$ the triangles on $v1$ are $v12$ and $v61$, and $26$ is not an edge. The flip is legal and gives $v26$ and $126$. The result is the complex $N$ above, so $N$ was within the allowed controls. This flip only builds an input. Its history is not used.

The vertices fixed by $\mathrm{Aut}(N)=\{\mathrm{id},r_1\}$ are $v$, $w$, $1$ and $4$. The preserved edges are $w1$, $w4$, $v4$ and $26$. The flip of $w1$ is blocked by $26$.

| Fixed legal edge | Becomes | Pairs in $W(N)$ | Symmetry of the result | Pairs in $U(N)$ |
| --- | --- | --- | --- | --- |
| $v4$ | $35$ | $(v,v4)$, $(4,v4)$ | The result is $M$. Its group fixes $v$; $r_2$ moves $4$ | $(v,v4)$ |
| $w4$ | $35$ | $(w,w4)$, $(4,w4)$ | $(v\,w)(1\,4)(2\,3)(5\,6)$ is an automorphism and moves $w$ and $4$ | None |
| $26$ | $v1$ | $(v,26)$, $(1,26)$ | The result is $L$, which fixes no vertex | None |

So $W(N)$ has six members, in partner pairs, and

$$U(N)=\{(v,v4)\}.$$

**What this control shows.** The triangles of $N$, with no mark, single out one position and one move under this test. The group of $N$ is fully known, so this is a claim of fixedness and not a sample of automorphisms.

**After that move.** $U$ is calculated again from $M$ alone, with no mark passed on. No edge of $M$ is preserved by both $r_1$ and $r_2$, so $W(M)$ and $U(M)$ are empty. The joint choice is available once and then disappears. Two flips of $M$, of $26$ and $35$, lead back to copies of $N$. These two moves form one orbit. The symmetry distinguishes their common type without choosing between them. A return is not a direction of time.

**Possible next readings.** They are found over all legal flips, not only the selected one.

| Complex | Degree of $v$ | Degree after one flip | $S$ |
| --- | --- | --- | --- |
| $N$ | 5 | 4 by $v4$, 5 by $w4$, 6 by $26$ | $\{4,5,6\}$ |
| $M$ | 4 | 3 by $v2$ (to $36$), 4 by $w2$ (to $13$), 5 by $35$ | $\{3,4,5\}$ |

A flip changes a degree by at most one, so the sets are complete.

**Not worked.** Relabeled copies were not worked, since renaming is covered by the general argument above. Spheres with a trivial group were met only as possible first complexes. Whether some of them have a $U$ with exactly one member was not examined, and L23 does not need it. No computational enumeration of the class or other computation was performed.

**What would refute this.** An eight-vertex sphere missing from G5; an error in a listed automorphism or triangle list; a legal preserved edge of $M$ or $N$ missing from a table; or an explicit pair of complexes that meets L23.

## What is and is not jointly determined

| Question | Answer in this model |
| --- | --- |
| Can the triangles single out a position and a move together, with no mark? | Yes, on some instances, under two supplied requirements. $N$ is one |
| Do they always? | No. $U$ is empty for $K_0$, $L$ and $M$ |
| Can it happen twice in a row at the same position? | No, for eight vertices |
| Could the position change between the two steps? | Not examined. L23 fixes the same vertex |
| Larger spheres | Not examined. G1 to G4 hold for any size, but G5 does not. #548 excludes a larger carrier here |
| Does the selected move happen? | Not settled. $U$ is an eligibility test, not a law |
| Does a position know that it is singled out? | Not settled. The test needs the whole complex |
| Is the full successor determined? | Yes when $U$ has one member *and* one agrees to apply that pair. The reading at $v$ is then determined too, but the reading does not give back the full successor |

## Overlap with earlier records

| Earlier record | Bearing on L23 |
| --- | --- |
| RCDS-011: [selection authority and symmetry](rcds-011-preliminary-definitions.md#selection-authority-and-symmetry) | **Closest overlap in the logic.** A selector that respects renaming must pick a fixed vertex, and a symmetric graph may have none. It also says that selectors on restricted classes are not ruled out. $N$ is such a case, with a move in place of a root alone. Nothing is updated there |
| RCDS-009: [symmetry tests](rcds-009-preliminary-definitions.md#typed-symmetry-and-provenance-tests-local-planning-criteria) | Respecting renaming is not selection, and a label that breaks a symmetry is extra data. The fixedness test applies both points |
| RCDS-016: [determined direction](rcds-016-overlap-check.md#what-would-count-as-a-structurally-determined-direction) | **Closest overlap in the obstruction.** Invariant directions come in twos there, as partners do in $W$. There the two are never separated. Here a symmetry of the *successor* can separate them |
| RCDS-013 expansion: [UH1](rcds-013-expansion-preliminary-definitions.md#deletion-with-hidden-names), [TS7](rcds-013-expansion-preliminary-definitions.md#statements) | UH1 asks which last deletion can be recovered from a result up to renaming. TS7 asks whether a supplied mark sees a deletion. Here the two returns from $M$ to copies of $N$ form one orbit, but $M$ alone does not record which edge was inserted or whether that history occurred |
| RCDS-012: [determination](rcds-012-preliminary-definitions.md#baseline-definitions), [Criterion (L)](rcds-012-preliminary-definitions.md#what-an-extra-datum-is) | The equal-data test. Whether $U$ has one member is a function of $K$, so it is determined by the full input trivially. L23 asks when that function takes one kind of value twice |
| RCDS-021: [model](rcds-021-overlap-check.md#frozen-model-and-candidate), [screen](rcds-021-overlap-check.md#screen-of-l21) | Same class, rule and reading, with a supplied mark. The two spheres and flip preservation support the controls. The degree table separately explains why the $S$ condition is redundant |
| RCDS-022: [screen of L22](rcds-022-overlap-check.md#screen-of-l22) | Marks on one complex with equal readings and unequal next readings. The mark is supplied |
| RCDS-020: [screen of L20](rcds-020-overlap-check.md#screen-of-l20) | A local change invisible at a supplied vertex. No selection is asked for |
| RCDS-018: [what the description determines](rcds-018-overlap-check.md#what-the-description-determines); RCDS-019: [what the graph determines](rcds-019-overlap-check.md#what-the-graph-determines) | The unknown there is the rule or the matching. RCDS-019 also separates unique from unique up to automorphism. Here the rule is supplied |
| RCDS-006 expansion: [four notions](rcds-006-expansion-preliminary-definitions.md#four-notions-kept-apart) | Recovery of one reading from another under a fixed linear update. Nothing here is linear, and no recovery is asked for |
| Synthesis #497: [pattern or bridge](rcds-observation-and-transformation-synthesis.md#pattern-or-bridge) | No record defines one chain from structure through selection to change. This model writes down such a chain only by supplying the rule, the reading and the requirements. It is not a bridge between records |
| Computational mechanics #513: [connections](rcds-computational-mechanics-comparison.md#connections-and-their-category) | Prediction there starts from a given probability law. Here no law or probability is given, and none is produced |

**What is left beyond those passages?** Two things: G2, that a single joint choice must enlarge the symmetry group, and the screen of eight-vertex spheres. The linked passages do not state either. That is an observation about them, not a claim of novelty. G2 is a few lines about automorphisms that preserve an edge. The screen is a short case list. Neither leaves a question open in this model.

**Could a mark enter by the back door?** Following $v$ from $K$ to $K'$ is bookkeeping for the comparison. $U(K')$ is defined from $K'$ alone, and in the screen it was computed that way. The persistence requirement does look at $K_e$, but $K_e$ is computed from $K$.

## Sources and attribution

No external source was searched or opened, and the argument relies on none. Automorphism groups of triangulated spheres, flips, and lists of small triangulations are expected to be well studied. That is an expectation, not a checked attribution. No bibliography entry is added under the [attribution policy](attribution-policy.md), and no novelty is claimed.

## Classification and materiality

| Item | Status |
| --- | --- |
| Class, flip, reading, $W$, $U$, $S$ | Local definitions, supplied |
| Pairing in $W$, G1 to G4 | Elementary consequences, *derived from local definitions* |
| G5 and the screen of L23 | *Derived from local definitions* by a hand case argument for eight vertices. A planning argument, not a reproduction or a discharged proof obligation |
| $N$, with $U(N)$ of one member | Explicit finite example, checked by hand |
| L23 | Negative for the frozen class |
| Self-determination in a stronger sense | **Unsupported.** The rule, reading and requirements are supplied |
| Attribution | Unresolved; no novelty claimed |

#548 and #549 ask for a stop when elementary symmetry reasoning settles the material question. It does. L23 is answered for every member of the class.

- **[#550](https://github.com/cdcavell/RCDS/issues/550), 0B:** it would look for one witness or obstruction and check persistence. Both are done above. The controls worked were $K_0$, $L$ and $N$. $M$ and the possible first complexes enter only as cases forced by the screen, not as additional controls.
- **[#551](https://github.com/cdcavell/RCDS/issues/551), 0C:** a source check could supply credit for known facts. No source question affects the answer.
- **Revise/defer** needs a precise gap. The unexamined items are outside L23. A larger carrier or a changing position would be a new proposal, and #548 excludes substituting one here.

C0 would record that this bounded target is unsuitable. It would not say that a structure cannot determine its own changes.

## Answer to the central question, in this model only

*Can a structure contain within itself everything necessary to determine how it changes, what can be observed from within it, and what possibilities emerge from those changes?*

- **How it changes: sometimes, for one step, and only with help.** One sphere with eight points singles out one position and one move by its triangles alone. But the kind of move and the requirements that make the choice were supplied.
- **For how long? Not twice in a row at the same position.** In this model, a single joint choice always makes the structure more symmetric. More symmetry leaves fewer things that can be told apart. With eight points, that stops the next choice at that position.
- **What can be observed from within: only given the reading.** Once “a position sees the triangles that touch it” is agreed, the triangles fix what each position sees. A position does not thereby know that it was singled out.
- **What possibilities emerge: the set of them, given the rule.** In the example they change from 4, 5 or 6 neighbors to 3, 4 or 5.

This is one small model with one test. It is not evidence for or against self-determination in general, and it says nothing about physical space, time, cosmology or consciousness.

## Review priority and next step

Public GitHub status checked 2027-01-01. Private reports would not be visible.

| Issue | Public status |
| --- | --- |
| [#89](https://github.com/cdcavell/RCDS/issues/89), RCDS-006 | Open; four comments, all by the maintainer's account; no independent human report found |
| [#315](https://github.com/cdcavell/RCDS/issues/315), RCDS-013 Phases 0A–0H | Open; no comments |
| [#276](https://github.com/cdcavell/RCDS/issues/276), RCDS-011 Phases 0–5 | Open; no comments |
| [#312](https://github.com/cdcavell/RCDS/issues/312), RCDS-012 Phase 0 | Open; no comments |
| [#207](https://github.com/cdcavell/RCDS/issues/207), coordination | Open; no comments. It coordinates all thirteen gates, which are all open, and is not itself one |

These reviews come before optional RCDS-023 work. No review scope changes and no outreach is made.

If the maintainer accepts C0, the next step is the closeout [#552](https://github.com/cdcavell/RCDS/issues/552) on separate instruction, with #550 and #551 left unstarted. Whether RCDS-023 is then retired unregistered is a separate decision. This note enacts neither. It changes no register entry, investigation record, research status, site page, preprint, laboratory, code or earlier disposition.

Prepared with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request. The issue text it answers was drafted with OpenAI ChatGPT. OpenAI Codex reviewed the hand argument and clarified sphere membership, symmetry, reading and overlap claims. An AI-assisted review by Meta AI on [PR #624](https://github.com/cdcavell/RCDS/pull/624) led to further wording and proof-step clarifications, applied by Anthropic Claude. The mathematics was worked by hand by the AI assistant; no research computation was performed. This is not independent human review.

## Closeout: C0, no suitable bounded target (issue #552)

**Decision date:** 2027-01-01. **Disposition:** C0, accepted by Christopher D. Cavell. **Lifecycle on merge of this closeout:** retired unregistered, by the same maintainer's choice; until then RCDS-023 remains proposed and unregistered. **Review:** not independently reviewed. **Work done:** Phase 0A and this closeout only.

As reported from the maintainer's conversation with the AI assistant, after [PR #624](https://github.com/cdcavell/RCDS/pull/624) was merged the maintainer was asked “Do you accept C0 and want RCDS-023 retired?” and chose the option “Accept C0 and retire”. The question stated that the argument was worked by hand and that no human mathematician has checked it. The evidence is the Phase 0A note above, merged in [`7df6ef7`](https://github.com/cdcavell/RCDS/commit/7df6ef7a17469aa34c856c30c7b042255bb0c962).

**Two decisions.** C0 says that no suitable bounded target was found. Retirement ends the proposal without a register entry. The second does not follow from the first; here one answer covered both. Retirement is without registration because no register entry was ever created.

### Plain-language answer

The central question was: can a structure contain within itself everything necessary to determine how it changes, what can be observed from within it, and what possibilities emerge from those changes? For spheres made of triangles on eight points, under this one test only:

- **What does the structure supply?** Its list of triangles. From that list follow its edges and its symmetries. Once the flip rule and the reading below are supplied, the allowed flips and each point's reading follow too. No surrounding space was needed, and nothing was marked.
- **What was supplied from outside?** We chose the flip rule, agreed to read a point by its number of neighbors, and supplied the requirements of the test. The test considers only pairs where every symmetry leaves the point in place and preserves the legal edge to flip, possibly swapping its ends. The flip must change the point's reading, and every symmetry of the result must still leave the point in place.
- **What does symmetry rule out?** If a symmetry of the structure carries one point to another, no rule that ignores names can pick just one of them. The same holds for moves.
- **Can the triangles single out one point and one move together?** Yes. In the [worked example](#three-hand-controls), $N$ singles out the point $v$ and the flip of edge $v4$. Neither of the other two controls, $K_0$ and $L$, singles out a pair.
- **Is the same point still distinguished after the change?** Flipping $v4$ gives $M$. Every symmetry of $M$ still fixes $v$, but no edge survives every symmetry as a set, so there is no next pair. By contrast, $(v,26)$ is in $W(N)$ but not in $U(N)$: flipping $26$ gives $L$, where a symmetry exchanges $v$ and $w$, so that pair fails the persistence test.
- **Can it happen twice in a row at the same point?** No, for eight points. Each such choice makes the structure strictly more symmetric, and the [screen](#screen-of-l23) excludes every remaining case.
- **What becomes possible next?** That point in $N$ has five neighbors. One allowed move can leave it with 4, 5 or 6. After the selected move it has four, and one further move can leave it with 3, 4 or 5. These sets list every possibility under the supplied flip rule. They do not select the next move, and neither says that a move actually happens.

**Conditional or stronger self-determination?** Only the conditional kind was found: given the supplied flip rule, view and requirements, the worked structure $N$ fixes one pair for one step. The stronger kind, in which a structure also produces its own rule and its own way of being observed, is unsupported here. It was not tested, so it is not refuted either.

### What the stop rests on

| Item | State | Classification |
| --- | --- | --- |
| Supplied and derived | See the [input ledger](#input-ledger) | Local definitions |
| L23 | Refuted for the whole frozen class by a hand argument, not by failed examples. See the [screen](#screen-of-l23) | Derived from local definitions; a planning argument, not a reproduction or a discharged proof obligation |
| Pairing and growth of symmetry | $W$ never has exactly one member, and a single choice in $U$ enlarges the symmetry group. See [the pairing control](#the-pairing-control-for-w) and [G1 to G4](#each-single-choice-enlarges-the-symmetry) | Derived from local definitions; elementary |
| One-step choice | $U(N)$ has exactly one member | Explicit finite example, checked by hand |
| Controls | The three inputs were $K_0$, $L$ and $N$. The successor $M$ was checked again for joint choice. The possible first complexes arose in the reverse-flip argument. Relabeled copies and asymmetric spheres as one-step examples were not separately tested | Checked by hand; no computation |
| Overlap | RCDS-011 is closest in the logic and RCDS-016 in the obstruction. See the [comparison](#overlap-with-earlier-records) | Comparison of the linked passages only |
| Sources | None searched or opened, and none relied on. See [sources](#sources-and-attribution) | Attribution unresolved; no novelty claimed |
| Review | Phase 0A received AI feedback from [OpenAI Codex](https://github.com/cdcavell/RCDS/commit/85be24095775281468e27236ee066e519b13ae39), [Meta AI](https://github.com/cdcavell/RCDS/pull/624#issuecomment-8281348399), [Grok](https://github.com/cdcavell/RCDS/pull/624#pullrequestreview-6583364401) and [GitHub Copilot](https://github.com/cdcavell/RCDS/pull/624#pullrequestreview-6583433413). Codex and Meta AI led to clarifications in the text. Grok asked for no changes, and Copilot raised no open issue but said that G5 and the reverse-flip exclusions need human mathematical review; neither changed the text | No independent human review; in particular, none of G5 or the reverse-flip exclusions |
| Gaps | None left in the answer to L23 as posed. Attribution remains unresolved and does not affect that answer. Larger spheres and a position that changes between steps were [not examined](#what-is-and-is-not-jointly-determined) | Planning judgment |

**What would reopen the bounded question.** Any item in the list under “What would refute this” at the end of [the hand controls](#three-hand-controls), such as an eight-vertex sphere missing from G5 or an explicit pair of complexes that meets L23. Such an error should be recorded here as a correction. New work on it would still need maintainer instruction.

C0 is an administrative disposition based on the bounded negative answer, not an impossibility theorem. It does not say that a structure cannot determine its own changes. The result depends on the declared class, flip rule, view and requirements, at eight vertices. Nothing here concerns all borderless structures, physical space, time, cosmology, consciousness or the origin of laws.

### Phase and parent disposition

| Issue | Outcome | Reason |
| --- | --- | --- |
| [#549](https://github.com/cdcavell/RCDS/issues/549), 0A | Completed; PR #624 merged | Frozen model, input ledger, screen of L23 and overlap check |
| [#550](https://github.com/cdcavell/RCDS/issues/550), 0B | Unstarted; to be closed as not planned after merge, on maintainer instruction | Early stop at 0A; the witness, the obstruction argument and the persistence check were already completed there |
| [#551](https://github.com/cdcavell/RCDS/issues/551), 0C | Unstarted; to be closed as not planned after merge, on maintainer instruction | No open source question affected the answer; attribution stays unresolved |
| [#552](https://github.com/cdcavell/RCDS/issues/552), 0D | Completed by this entry on merge | Maintainer instruction |
| [#548](https://github.com/cdcavell/RCDS/issues/548), parent | To be closed as completed after merge, on maintainer instruction | Acceptance met through the permitted early stop |

After merge, #550 and #551 are closed as not planned and #552 as completed, and then #548 as completed.

The first decision did not mention #548, #550 or #551. The maintainer was asked separately on 2027-01-01 and chose to close all three once this closeout is merged: #550 and #551 as not planned and #548 as completed. This entry reports both instructions from the maintainer conversation. The linked Phase 0A commit documents the argument and recommendation only. It does not itself authorize retirement or issue closure.

No target is selected, no future candidate is recommended, and there is no formal activation. There is no register entry, investigation record, proof obligation, computation, site page, preprint or laboratory change, release, outreach or new review gate. All earlier dispositions are unchanged. No further RCDS-023 work is planned, and any future proposal needs separate maintainer instruction. The maintainer separately asked on 2027-01-01 for the public site and preprint to report this outcome after merge; that is a separate change.

### Review priority after closeout

Public status was rechecked on 2027-01-01, before merge, and matched the [table above](#review-priority-and-next-step). All thirteen gates coordinated by [#207](https://github.com/cdcavell/RCDS/issues/207) remain open and keep their priority and scopes.

Prepared with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request. OpenAI Codex clarified the selection test, the worked example and the Phase 0A review record. Meta AI reviewed the closeout on [PR #625](https://github.com/cdcavell/RCDS/pull/625#issuecomment-8281705445) and suggested precision clarifications, applied by Anthropic Claude. This is not independent human review.
