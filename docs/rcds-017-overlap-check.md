# RCDS-017 — Overlap check and typing of the binary constraint model

Phase 0A, 2026-12-29, for [#465](https://github.com/cdcavell/RCDS/issues/465) under [#464](https://github.com/cdcavell/RCDS/issues/464). **Proposed, unregistered, planning only; not independently reviewed.** Freezing a candidate for screening is not selecting or activating a research target.

**Recommendation: C0 (no suitable bounded target), subject to maintainer decision.** The candidate is well typed and holds in full. Local compatibility does not guarantee a common assignment. Even parity on every simple cycle is the exact condition, and it is not circular. But the whole argument is a few elementary lines, and no material question is left for a hand-check or a source audit.

## Frozen model and candidate

**Family.** An instance $(G,b)$ is a finite connected simple undirected graph $G=(V,E)$ on 3 to 6 vertices with a bit $b(uv)$ on each edge: 0 for *equal* (E), 1 for *unequal* (N). Every such graph and every choice of bits is admitted. Two constraints concern the same variable exactly when they name the same vertex. Those shared names are supplied.

**Typed objects.** Below, $\oplus$ is addition modulo 2. An edge has no direction, so its allowed pairs are written as functions on its two ends.

| Object | Definition |
| --- | --- |
| Local relation | $R_{uv}=\{s:\{u,v\}\to\{0,1\}\ \text{with}\ s(u)\oplus s(v)=b(uv)\}$ |
| Local satisfiability | $R_{uv}\neq\varnothing$ |
| Overlap compatibility | For edges $e,f$ sharing a vertex $v$, the value sets $\{s(v):s\in R_e\}$ and $\{s(v):s\in R_f\}$ are equal. For disjoint edges nothing is required |
| Global realization | A function $x:V\to\{0,1\}$ with $x(u)\oplus x(v)=b(uv)$ on every edge. $S(G,b)$ is the set of them, possibly empty |
| Global existence | $S(G,b)\neq\varnothing$ |
| Solution count | $\lvert S(G,b)\rvert$, counting literal assignments |
| Complement equivalence | $x\sim y$ if and only if $y=x$ or $y=\bar x$, where $\bar x(v)=x(v)\oplus1$ for every $v$ at once |
| Comparison of instances | Graph isomorphisms $h$ with $b'(h(u)h(v))=b(uv)$. They carry $x$ to $x\circ h^{-1}$ |

**L17 (candidate, as posed in #464).** (i) Nonempty local relations and overlap compatibility do not guarantee global existence. (ii) $S(G,b)\neq\varnothing$ exactly when the bits on every simple cycle sum to 0 modulo 2. (iii) If $S(G,b)\neq\varnothing$, it consists of exactly two assignments, complements of each other.

## Input ledger

| Status | Items |
| --- | --- |
| Supplied | The incidence graph and its shared vertex names; the domain $\{0,1\}$; the relation on each edge; the family and its size bound; the comparison of instances; complement equivalence |
| Derived | $R_{uv}$ and its value sets; cycle parities; whether $S(G,b)$ is empty; its size; its classes under complement |
| Unknown | Only the common assignment. The graph and the rules are not unknown, and nothing here explains where they come from |
| Excluded | A supplied global assignment; a promise that one exists; a preferred value, vertex or starting point; edge direction, time, transition rule, observer, probability or physical meaning |
| Bookkeeping only | The reference vertex and spanning tree used in the argument below |

## Typing check

**The local conditions are always met.** Each $R_{uv}$ has exactly two elements, one for each value at $u$. So it is nonempty, and its value set at either end is all of $\{0,1\}$. Overlap compatibility therefore holds for *every* instance. It is constant on the family and says nothing about which instances have a realization.

**Two constraints alone never conflict.** Two edges of a simple graph share at most one vertex. If they share one, fix its value and the other two values follow. If they share none, solve them separately. So any two constraints can be satisfied together.

**Possibilities against selections.** The gap lies between two different kinds of agreement.

| Condition | What agrees at a shared vertex | Strength |
| --- | --- | --- |
| Overlap compatibility | The *sets* of possible values | Always true here |
| Compatible selection | One *chosen* $s_e\in R_e$ for each edge, with $s_e(v)=s_f(v)$ whenever $e$ and $f$ share $v$ | The same as a global realization |

The second row holds because every vertex lies on an edge, so agreeing choices define one function on $V$, and a global realization restricts to agreeing choices. Requiring a compatible selection would therefore restate global existence. Overlap compatibility does not.

**How it fails, part (i).** Take a triangle with three N edges. Going round, each edge demands a change of value. Three changes cannot return to the starting value, so $S$ is empty although every local condition holds. This is the example that motivated the proposal and the one witness part (i) needs. It is not a run of the controls in #466.

**Parity is necessary.** Let $x\in S(G,b)$ and add the edge equations around a simple cycle. Each vertex value occurs twice and cancels, so the bits sum to 0.

**Parity is sufficient.** Let every simple cycle have even parity. Choose any reference vertex $r$ for the argument. Start with just $r$ and no edges, and while a vertex is missing, add an edge joining a reached vertex to an unreached one. Connectedness ensures that such an edge exists: a path from $r$ to an unreached vertex must first leave the reached set. Adding one new vertex by one edge preserves connectedness and cannot create a cycle. Finiteness makes this terminate with a connected acyclic spanning subgraph (a spanning tree). Its path between two vertices is unique: two distinct simple paths would contain a cycle. Let $x(v)$ be the sum of the bits on the tree path from $r$ to $v$, with the empty sum at $r$ equal to 0.

- A tree edge satisfies its constraint, because one of the two paths extends the other by that edge.
- For an edge $uv$ outside the tree, the tree path from $u$ to $v$ has sum $x(u)\oplus x(v)$, since the common part of the paths from $r$ cancels. Adding $uv$ closes a simple cycle. Even parity gives $b(uv)=x(u)\oplus x(v)$.

So $x\in S(G,b)$, which proves part (ii).

**The count, part (iii).** Complementing both ends leaves $x(u)\oplus x(v)$ unchanged, so $\bar x\in S(G,b)$ whenever $x$ is. If $x,y\in S(G,b)$, then $x\oplus y$ takes the same value at both ends of every edge. By connectedness it is constant, so $y=x$ or $y=\bar x$. These differ, so the count is 0 or 2, never 1.

| Question | Answer in this model |
| --- | --- |
| Does a common assignment exist? | Exactly when every simple cycle has even parity. A tree always admits a realization |
| Is it literally unique? | Never |
| Is it unique up to complement? | Yes, whenever it exists. This uses the *declared* equivalence |

**Which hypotheses are used.** Connectedness is used to construct a single spanning tree and to establish the two-assignment count. The existence criterion alone would apply component by component, but disconnected instances are outside the frozen family. The size bounds 3 and 6 do not enter the argument, so enlarging the connected finite family would not change the criterion or count. Simplicity excludes loops and parallel edges, which would need their own convention for cycles. The two-value domain is used throughout. Other domains and constraint types were not examined.

## Is the criterion circular?

No. The parity of a cycle is computed from the supplied bits. It mentions no assignment, and the argument derives existence from it. The reference vertex and the tree are not inputs: another choice gives either the same $x$ or $\bar x$.

It is, however, a condition on whole cycles, not just on unary overlaps. In this model the truth values of the individual local-satisfiability and pairwise overlap-compatibility tests are identical for every instance and cannot distinguish realizable from unrealizable specifications. This does not say that the full edge relations and their shared identities, collected over all pairs, lack the information needed to decide existence: they describe the supplied network.

## Overlap with earlier records

| Earlier record | Bearing on L17 |
| --- | --- |
| RCDS-002: [Lemma P](investigations/RCDS-002.md#lemma-p-the-pushout), [G4](investigations/RCDS-002.md#g4-terminality-theorem-21), [G5](investigations/RCDS-002.md#g5-controls) | Gluing there *builds* a quotient, which always exists, and asks for a universal solution among coalgebras. L17 does not construct a quotient or a new carrier. It asks whether one assignment meets given constraints, and constructs a witness when the criterion holds; it has no claimed universal property or self-similarity |
| RCDS-006: [P1](investigations/RCDS-006.md#p1-product-linearity-and-joint-injectivity), [P3](investigations/RCDS-006.md#p3-individually-non-injective-observations-may-jointly-separate) | A state is supplied and the question is whether joint readings determine it: *at most one* solution. L17 (ii) asks for *at least one*. Only the count in (iii) resembles P1, since the difference of two solutions satisfies the all-E constraints. P1 is stated over the real numbers and is not used here |
| RCDS-011: [determination vocabulary](rcds-011-preliminary-definitions.md#structural-equivalence-determination-and-reconstruction-local-planning-vocabulary); [expansion definitions](rcds-011-expansion-preliminary-definitions.md#definitions), PD6 | The models compatible with an attained reading form a nonempty set by construction. PD6 compares two readings of one supplied object. In L17 no common object is supplied |
| RCDS-012: [pilot](rcds-012-preliminary-definitions.md#provisional-pilot-stated-exactly), [hand observation](rcds-012-preliminary-definitions.md#what-the-pilot-settles-by-hand) | Every full model already contains a realized successor, so the fiber over any attained baseline is nonempty. The question is whether they agree on a target, not whether one exists |
| RCDS-013: [V1](rcds-013-preliminary-definitions.md#propositions); [expansion models](rcds-013-expansion-preliminary-definitions.md#models) | **Closest in form among the records #465 names.** V1 shows that no strict order contains both a given order and a pair that is not admissible, because a closed loop of relations would arise. That is also an exact existence condition with self-relation or a directed cycle as obstruction. But V1 starts from one global order and adds a pair under a supplied rule. The expansion's tokens and transitions are likewise supplied |
| [RCDS-014](rcds-014-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-445), [RCDS-015](rcds-015-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-452), [RCDS-016](rcds-016-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-460) | These concern missing information, recovery of a whole from a part known to come from one, and direction along a path. In each the whole is supplied. RCDS-016 also ends in a count of 0 or 2 from a two-way symmetry, but of traversals, not solutions |

**One further passage.** #465 does not name RCDS-004, but [RB6 in its expansion](rcds-004-expansion-preliminary-definitions.md#c-hypotheses-dropped) has a similar pattern. For the dimension-at-least-three pair there, two orientable pieces are joined in two places. The result is orientable when the two joins have the same sign and not when the signs are opposite. That is also a local-to-global obstruction by signs around a loop. It is a step inside a different, unreviewed argument, and neither result is used for the other.

**Limits of this check.** Only the linked passages were compared. They do not state L17. That is an observation about them, not a claim of novelty.

## Classification and contribution

| Item | Status |
| --- | --- |
| L17 (i) to (iii) | Elementary consequence, *derived from local definitions*: the spanning subgraph, paths, cancellations and complement count are justified from the finite connected simple graph and binary equations, with no external theorem applied. A planning argument, not a reproduction or a discharged proof obligation |
| Attributed reproduction | None. No external source was searched or opened |
| Attribution | Unresolved. Signed-graph balance and binary parity constraints are where L17 is expected to be known. That is an expectation, not a checked attribution |
| Candidate novelty | None claimed |

What could still be done does not justify a later phase:

- **Hand controls (#466).** Each listed case is a direct application of (ii) and (iii). They would illustrate the criterion, not test an open point.
- **Source check (#467).** It could establish attribution to a checked source or compare exact hypotheses; priority of discovery would require separate evidence. No material source-comparison question has been identified that would justify proceeding.
- **Richer constraints.** Overlap compatibility is always true here, so the model cannot show a local condition doing partial work. Another constraint language might, but #464 excludes it. It would be a new proposal, not a repair of this one.

The model is neither ill typed nor blocked, so Revise/defer does not fit. C0 would record that this bounded target is unsuitable. It would not say that L17 is false or that local-to-global questions are exhausted.

**Answer to the motivating question, in this model only.** A global assignment need not be supplied in advance. The full set of constraints decides whether one exists, and then fixes it up to swapping the two values. Checking neighboring constraints against each other is not enough. The network of constraints is itself supplied, so this does not show structure arising from nothing.

**What this leaves open.** The discussion behind #464 listed six directions. Only the first, local compatibility and global existence, is screened here, and only for this model. The others are whether a structure can determine its own governing rules, what makes a configuration admissible, observation that changes the observed structure, stability under imperfect observation, and properties that depend on the level of description. They were not examined. C0 would not count against any of them, and this note proposes none.

## Review priority and next step

Public GitHub status checked 2026-12-29. Private reports would not be visible.

| Issue | Public status |
| --- | --- |
| [#141](https://github.com/cdcavell/RCDS/issues/141), RCDS-002 | Open; no comments |
| [#89](https://github.com/cdcavell/RCDS/issues/89), RCDS-006 | Open; three comments on scope and preparation, no independent human report found |
| [#276](https://github.com/cdcavell/RCDS/issues/276), RCDS-011 Phases 0–5 | Open; no comments |
| [#312](https://github.com/cdcavell/RCDS/issues/312), RCDS-012 Phase 0 | Open; no comments |
| [#315](https://github.com/cdcavell/RCDS/issues/315), RCDS-013 Phases 0A–0H | Open; no comments |
| [#207](https://github.com/cdcavell/RCDS/issues/207), coordination | Open; no comments. It coordinates these reviews and is not itself one |

These reviews come before optional RCDS-017 work. No review scope changes and no outreach is made.

If the maintainer accepts C0, the next step is the closeout [#468](https://github.com/cdcavell/RCDS/issues/468) on separate instruction, with [#466](https://github.com/cdcavell/RCDS/issues/466) and [#467](https://github.com/cdcavell/RCDS/issues/467) left unstarted. Whether RCDS-017 is then retired unregistered is a separate decision. This note enacts neither, and it changes no register entry, investigation record, research status, site page, preprint, laboratory, code or earlier disposition.

Prepared with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request. The issue text it answers was drafted with OpenAI ChatGPT. OpenAI ChatGPT also reviewed and clarified the local derivation, scope of the compatibility test, and attribution limits. This is not independent human review.
