# RCDS-019 — Overlap check and typing of the matching model

Phase 0A, 2026-12-29, for [#482](https://github.com/cdcavell/RCDS/issues/482) under [#481](https://github.com/cdcavell/RCDS/issues/481). **Proposed, unregistered, planning only; not independently reviewed.** Freezing a candidate for screening is not selecting or activating a research target.

**Recommendation: C0 (no suitable bounded target), subject to maintainer decision.** The candidate is well typed and holds in both directions. A graph can force a reading that differs from vertex to vertex while leaving two inequivalent rules open. But the argument is one short exchange of edges along cycles, the general idea is already in RCDS-012, and no material question is left for a hand-check or a source audit.

## Frozen model and candidate

**Input.** A finite connected simple undirected graph $G=(V,E)$ with 4, 6 or 8 vertices. Every such graph is admitted, whether or not it has a solution. $\deg_G(v)$ is the number of neighbors of $v$ in $G$.

| Object | Definition |
| --- | --- |
| Configuration | A perfect matching $M\subseteq E$: every vertex lies on exactly one edge of $M$. Write $M(v)$ for the partner of $v$ |
| Configuration space | $C(G)$, the set of all perfect matchings of $G$, possibly empty |
| Compatible rule | A map $T:V\to V$ with $T(T(v))=v$, $T(v)\neq v$ and $\{v,T(v)\}\in E$ for every $v$. The first condition makes $T$ a bijection. $R(G)$ is the set of them |
| Reading | $r_T:V\to\mathbb N$, $r_T(v)=\deg_G(T(v))$: the degree of the *partner* of $v$, not of $v$ itself |
| Literal equality | On one fixed $G$, equality of edge sets, of maps, and of functions on $V$ |
| Equivalence | $M\sim P(M)$ and $T\sim PTP^{-1}$ for an automorphism $P$ of $G$ |
| Comparison of inputs | An isomorphism $h:G\to G'$ carries $M$ to $h(M)$, $T$ to $hTh^{-1}$ and $r$ to $r\circ h^{-1}$ |
| Alternating cycle | For $M\in C(G)$, a simple cycle of $G$ whose edges are alternately in $M$ and not in $M$. It has no start or direction |

**L19 (candidate, as posed in #481).** Let $G$ have at least one perfect matching $M$. The reading $r_T$ is the same function for every $T\in R(G)$ if and only if, on every $M$-alternating simple cycle, the two cycle neighbors of each vertex have equal degree in $G$.

## Input ledger

| Status | Items |
| --- | --- |
| Supplied | The edge relation; the graph family; the convention that a configuration must pair every vertex; the rule class; the degree query; the comparison convention |
| Derived | Whether $C(G)$ is empty; its members; whether rules are unique, literally or up to automorphism; whether the reading is forced, and its values |
| Unknown | Which matching or rule is realized. Nothing in the model realizes one |
| Bookkeeping | Vertex names in the witness; the reference matching $M$ in L19 |
| Excluded | A selected matching or rule, marked vertices or edges, labels, order, coordinates, clock, trajectory, history, probability, an observer or physical meaning |

## Typing check

**Configurations and rules are the same data.** Send $T$ to the set of pairs $\{v,T(v)\}$, and send $M$ to the map that exchanges the ends of each of its edges. These are inverse to each other, so $R(G)$ and $C(G)$ correspond one to one, and automorphisms act on both in the same way. The correspondence is built into the rule class. It is not evidence that a configuration produces a law, and the two should not be counted as separate findings.

**Transport.** Let $h:G\to G'$ be an isomorphism and $T'=hTh^{-1}$. Since $h$ preserves degrees, $r_{T'}(h(v))=\deg_{G'}(h(T(v)))=r_T(v)$. So the whole family of readings is carried along. An individual reading need not be invariant under automorphisms: an automorphism $P$ carries $r_T$ to the reading of $PTP^{-1}$, which may be a different rule. If all compatible rules share one reading $r$, then $r(P(v))=r(v)$ for every $P$.

**Empty case.** In the four-vertex star, each of the three outer vertices can pair only with the center, so $C(G)$ is empty although every edge is permitted. There is then no rule and no realized reading. “The same for every rule” would be vacuously true there, which is why L19 assumes a perfect matching. Nonexistence is reported as nonexistence, not as determination.

## Screen of L19

Fix $M\in C(G)$.

**If the reading is forced, the cycle condition holds.** Let $Z$ be an $M$-alternating simple cycle. Exchange the edges of $Z$ in $M$ with those not in $M$, and leave the rest of $M$ alone. Each vertex of $Z$ still lies on exactly one chosen edge, so the result $M'$ is a perfect matching. For $v$ on $Z$, its two cycle neighbors are $M(v)$ and $M'(v)$. The two readings agree at $v$, so these neighbors have equal degree.

**If the cycle condition holds, the reading is forced.** Let $M'$ be any perfect matching and take the edges that lie in exactly one of $M$ and $M'$. A vertex with $M(v)=M'(v)$ meets none of them. Every other vertex meets exactly two, one from each matching. These edges therefore form disjoint simple cycles that alternate between $M$ and $M'$, so each is $M$-alternating. If $v$ is on one of them, its cycle neighbors are $M(v)$ and $M'(v)$, which have equal degree by assumption. If not, its partner is unchanged. Either way the readings agree at $v$. ∎

**The reference matching is not an extra input.** The left side of L19 does not mention $M$, and the argument works for any $M$. So the cycle condition has the same answer for every reference matching. It can also be stated without one: a cycle $Z$ is alternating for *some* perfect matching exactly when it has even length and the vertices outside $Z$ can be perfectly matched among themselves. The condition must hold on all such cycles. Here a perfect matching of the empty complement is the empty set of edges, so a cycle spanning the graph is not excluded.

**It is not circular, but it is close to the definition.** The cycle condition mentions no reading and no second matching. Each alternating cycle does, however, encode one other matching, the one obtained by exchanging along it. L19 therefore says that single exchanges are enough to test all matchings. That reduction is its whole content.

**What the argument does not use.**

- *The size and connectedness of $G$.* It works for every finite simple graph with a perfect matching.
- *The meaning of degree.* The number $\deg_G(v)$ enters only as a value attached to each vertex. Any other vertex function fixed by $G$ could replace it, with the same proof.

## One witness: forced, nonconstant and still ambiguous

This is the graph of control 4 in #481, checked only as far as the materiality test needs. Take triangles $a_1a_2a_3$ and $b_1b_2b_3$ joined by the edges $a_ib_i$ (a triangular prism). Add vertices $w,z$, the edge $wz$, and an edge from $w$ to each of the six prism vertices. The names are bookkeeping.

- **Degrees.** Each prism vertex has degree 4, $w$ has degree 7 and $z$ has degree 1.
- **All matchings.** The only neighbor of $z$ is $w$, so $wz$ is in every perfect matching, and the rest is a perfect matching of the prism. If it uses $j$ cross edges $a_ib_i$, then $3-j$ vertices of each triangle must be paired inside that triangle, so $j$ is 1 or 3. That gives one matching with $j=3$ and three with $j=1$, four in total.
- **Reading.** Every prism vertex is paired with a prism vertex and reads 4. $w$ reads 1 and $z$ reads 7. All four rules give this one function, and it is not constant over the vertices.
- **Inequivalent rules.** An automorphism fixes $z$, the only vertex of degree 1, and hence $w$, its only neighbor. So it maps the prism to itself. The two triangles are the only triangles of the prism, so cross edges go to cross edges and $j$ is preserved. The matching with $j=3$ is not equivalent to any with $j=1$. Rotating both triangles together carries the three with $j=1$ to one another, so there are exactly two classes.
- **Agreement with L19.** No cycle contains $z$. An alternating cycle through $w$ would have to use $wz$, so none contains $w$. Every alternating cycle therefore stays among prism vertices, which all have degree 4.

**A limit of this witness.** The ambiguity and the variation sit in different places. The prism vertices, whose partners are open, all read the same value. The values that differ come from the pair $wz$, which is forced. This note does not claim that this must always happen.

## What the graph determines

| Question | Condition | In the witness |
| --- | --- | --- |
| Which pairings are permitted? | Always answered: the edges, as supplied | 16 edges |
| Does a full configuration exist? | $C(G)\neq\varnothing$; can fail | Yes |
| Which configurations are possible? | $C(G)$ is always determined as a set. That does not select a member | Four |
| Is the rule unique? | Exactly one perfect matching. By the exchange above, this means that one exists and has no alternating cycle | No |
| Is the rule unique up to automorphism? | $R(G)$ is a single class under $\sim$ | No, two classes |
| Is the reading the same for every rule? | The cycle condition of L19 | Yes |
| Is the reading the same at every vertex? | A separate question, about one function on $V$ | No: values 4, 1 and 7 |

The last two rows are easily confused. The first of them compares *rules*, the second compares *vertices*. A unique rule forces the reading. The witness shows that the converse fails, even up to automorphism.

## Overlap with earlier records

| Earlier record | Bearing on L19 |
| --- | --- |
| RCDS-002: [definitions](investigations/RCDS-002.md#definitions-and-assumptions) | The gluing data and structure map are supplied, and the question is a universal property. No rule is left open. Pairing vertices and gluing copies share only informal vocabulary |
| RCDS-006: [P1](investigations/RCDS-006.md#p1-product-linearity-and-joint-injectivity) | Asks which states a *supplied* linear observation separates. The reading here is a query about an unknown rule, and nothing is linear |
| RCDS-011: [identifiability](rcds-011-preliminary-definitions.md#structural-equivalence-determination-and-reconstruction-local-planning-vocabulary) | Same form. A property is identifiable when it is constant on the models that share a reading, and one feature can be determined without reconstructing the whole. Its [Phase 3 controls](rcds-011-preliminary-definitions.md#restricted-full-and-additional-information-controls) also use a triangular prism, with port labels and for a different question |
| RCDS-012: [determination](rcds-012-preliminary-definitions.md#baseline-definitions), [control K3](rcds-012-preliminary-definitions.md#what-the-pilot-settles-by-hand) | **Closest overlap.** Take pairs $(G,T)$ as full models, $G$ as the baseline and $r_T$ as the target. The left side of L19 is then exactly “the baseline determines the target” over $G$. K3 already records a target that is determined although the outcome is not. Only the cycle test is specific to matchings |
| RCDS-013: [definitions](rcds-013-preliminary-definitions.md#definitions), [recovery propositions](rcds-013-preliminary-definitions.md#recovery-propositions) M1 and M3 | The transformation rule is known, and an earlier structure or outcome is recovered from a result. Here the rule itself is open, and there is no earlier state |
| RCDS-014: [overlap](rcds-014-overlap-check.md#overlap) | Asks how much extra information separates the targets that share a reading. L19 supplies none |
| RCDS-015: [frozen model](rcds-015-overlap-check.md#frozen-model-and-input-ledger) | Recovers a whole graph from a part. Here the whole graph is given. Both use degrees, for different purposes |
| RCDS-016: [typing check](rcds-016-overlap-check.md#typing-check), [determined direction](rcds-016-overlap-check.md#what-would-count-as-a-structurally-determined-direction) | Invariance is not selection. The same caution applies here: $C(G)$ is invariant, and no member of it is selected |
| RCDS-017: [typing check](rcds-017-overlap-check.md#typing-check) | Closest in shape: local permission does not guarantee a global solution, and a condition on cycles decides the question. There the condition is parity of supplied bits and decides *existence*. Here existence is assumed, and the condition concerns degrees and decides whether a reading is *forced* |
| RCDS-018: [what the description determines](rcds-018-overlap-check.md#what-the-description-determines) | Also has an unknown rule, inequivalent compatible rules, and facts shared by all of them. The rule class there is linear and is constrained by fixed states; here a rule has no fixed vertex |

**Limits of this check.** Only the linked passages were compared. They do not state L19. That is an observation about them, not a claim of novelty.

## Classification and contribution

| Item | Status |
| --- | --- |
| L19, both directions | Elementary consequence, *derived from local definitions*. No matching theorem is applied. A planning argument, not a reproduction or a discharged proof obligation |
| The witness | Hand illustration of one graph |
| Attribution | Unresolved. Exchanging edges along alternating cycles, and comparing two matchings through the edges in which they differ, are expected to be standard matching theory. That is an expectation, not a checked attribution |
| Sources | None searched or opened |
| Candidate novelty | None claimed |

**Materiality test of #481.** The criterion passes it as worded. It separates a forced, nonconstant reading from an ambiguous rule, even up to automorphism, and it says exactly when a reading stops being forced. #481 also says that a criterion which is elementary should lead to an early C0, and that is the case here:

- **Overlap.** The question is an instance of the RCDS-012 test, and the answer adds one familiar kind of exchange argument.
- **The exchange argument does not use a special property of degree.** The same argument works for any function on the vertices fixed by the graph before a rule is chosen. The degree convention matters to the readings and the witness, but not to the exchange criterion's general form.
- **Hand controls (#483).** The criterion is already argued in both directions. The path, the four-cycle, the edge deletion and the relabeling would illustrate it. They were not run, so this note exhibits no graph on which the reading varies.
- **Source check (#484).** It could supply credit for a known argument. No material source-comparison question has been identified.
- **Other settings.** Another graph family, rule class or reading would be a new proposal, not a repair of this one. #481 excludes substitution.

The model is neither ill typed nor blocked, so Revise/defer does not fit. C0 would record that this bounded target is unsuitable. It would not say that L19 is false.

## Answer to the motivating question, in this model only

*Under what conditions can a structure's internal relationships determine its possible configurations, governing transformations and observable properties without additional information being supplied?*

- **Possible configurations: always, as a set.** The graph fixes which full pairings are possible, including the case where there are none. It fixes a single one only when exactly one exists.
- **Governing transformation: literally unique only when exactly one full pairing exists.** This is the same condition because a rule and a pairing are the same data. Uniqueness up to graph automorphism instead means that the nonempty set of full pairings forms a single equivalence class; it need not contain just one pairing.
- **Observable property: under a weaker condition.** Given that some full pairing exists, the partner-degree reading is fixed exactly when every alternating cycle relative to any one reference matching passes the degree test of L19 (equivalently, every even cycle with a perfectly matchable complement passes). That can happen while the rule stays open.

“Without additional information” means that no particular pairing or rule was given. The meaning of a full pairing, the kind of rule allowed and the question asked of it were all supplied. The graph determines answers only relative to those conventions. This says nothing about structures in general, physical laws, observers, time or the origin of any structure.

## Review priority and next step

Public GitHub status checked 2026-12-29. Private reports would not be visible.

| Issue | Public status |
| --- | --- |
| [#89](https://github.com/cdcavell/RCDS/issues/89), RCDS-006 | Open; three comments on scope and preparation, no independent human report found |
| [#276](https://github.com/cdcavell/RCDS/issues/276), RCDS-011 Phases 0–5 | Open; no comments |
| [#312](https://github.com/cdcavell/RCDS/issues/312), RCDS-012 Phase 0 | Open; no comments |
| [#315](https://github.com/cdcavell/RCDS/issues/315), RCDS-013 Phases 0A–0H | Open; no comments |
| [#207](https://github.com/cdcavell/RCDS/issues/207), coordination | Open; no comments. It coordinates these reviews and is not itself one |

These reviews come before optional RCDS-019 work. No review scope changes and no outreach is made.

If the maintainer accepts C0, the next step is the closeout [#485](https://github.com/cdcavell/RCDS/issues/485) on separate instruction, with [#483](https://github.com/cdcavell/RCDS/issues/483) and [#484](https://github.com/cdcavell/RCDS/issues/484) left unstarted. Whether RCDS-019 is then retired unregistered is a separate decision. This note enacts neither, and it changes no register entry, investigation record, research status, site page, preprint, laboratory, code or earlier disposition.

Prepared with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request. The issue text it answers was drafted with OpenAI ChatGPT. OpenAI ChatGPT reviewed the hand argument, clarified literal versus equivalence-class uniqueness, the reference-free cycle condition and the role of the degree query. The mathematics was worked by hand; no research computation was performed. This is not independent human review.
