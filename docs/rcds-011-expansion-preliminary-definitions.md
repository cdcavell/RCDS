# RCDS-011 expansion — Paired descriptions and observation maps

**Phase X0 planning record — 2026-12-25.** Lifecycle of RCDS-011: **Planned**, under Revise/defer. Review: **not independently reviewed**. Parent [#337](https://github.com/cdcavell/RCDS/issues/337); this phase [#338](https://github.com/cdcavell/RCDS/issues/338). The maintainer instructed this phase on 2026-12-25. This is a planning record, not an authoritative investigation record or a mathematical finding.

**Outcome in brief.**

- The proposed comparison can be typed. A finite tree with ports, an orientation on each edge and a marked vertex $h$ has two separate readings: an undirected walk view and a marked past in a strict order. Each has its own function into the natural numbers.
- No undeclared access is needed for the two readings or for the proposed observable. One reading must be taken in the unnamed form that RCDS-013 already declares, because its named form would pass vertex names to the decoder.
- **“$h$ reaches $c$” fails as a property of the paired object.** It needs a second mark or another declared pointer to $c$. The label-free property “number of strict successors of $h$” needs neither, and is proposed instead.
- On trees the walk view determines the whole undirected port-labeled tree and its root. That is much more than it determines on the original RCDS-011 class. What it loses here is exactly the orientation.
- A concern is passed on to #339 and #340: the proposed relation may be no more than counting the edges at $h$.

No target is selected, nothing is activated, and #339 to #342 are not authorized. This phase stops for review.

**Phase X1 update, 2026-12-25.** At the maintainer's instruction, [hand controls for #339](#phase-x1-hand-controls-on-small-trees-issue-339) test the comparison. On all oriented trees only constant outputs agree. With exactly one outgoing edge promised, $\kappa-1=\rho$ holds, but the promise supplies it. No target is selected and #340 to #342 are not authorized.

**Phase X2 update, 2026-12-25.** The [source audit for #340](#phase-x2-source-audit-and-selection-gate-issue-340) finds that the promised class is exactly the set on which the equality holds, and that the general question about shared outputs is a known one about partitions. It recommended C0, no suitable bounded target, for this expansion, and the maintainer [chose C0](#maintainer-decision-c0-for-the-rcds-011-expansion-issue-340).

**Phase X4 update, 2026-12-25.** The [closeout for #341 and #342](#phase-x4-closeout-of-the-expansion-issues-341-and-342) records #341 as inapplicable, because C0 selected no target, and checks the acceptance items of #337 against the evidence. C0 is unchanged. The maintainer [accepted the closeout](#maintainer-decision-closeout-of-the-rcds-011-expansion-issue-342) on the same day.

**Relation to the existing packets.** This is a separate document. The [RCDS-011 packet](rcds-011-preliminary-definitions.md), covered by review [#276](https://github.com/cdcavell/RCDS/issues/276), and the [RCDS-013 packet](rcds-013-preliminary-definitions.md), covered by review [#315](https://github.com/cdcavell/RCDS/issues/315), are unchanged. Their definitions are used as written.

**Labels.** Both packets number their definitions D1, D2 and so on, so they are cited here as 011-D3 or 013-D8. New labels are PD (definitions), PS (statements) and PC (controls). Phases X0 to X4 are the issues #338 to #342 and are unrelated to witnesses X1 to X10 of the RCDS-013 packet.

## Question and limits

**Question, from #337.** Can two different mathematical descriptions support the same nonconstant observable consequence while differing in internal directed organization?

**This phase** fixes the types needed to ask that. It does not answer it. The observable and the hidden property are declared [below](#proposed-observable-and-hidden-property) before any test of agreement.

**Not assumed.** The pairing is an example built by the analyst, not a shared ontology. The orientation is supplied and the order it generates is not claimed to be physical causality. *Reading*, *decoder* and *reaches* name the typed objects below. They do not describe an observer, a signal or a passage of time.

**Evidence boundary.** Every record is read at commit [e674aad](https://github.com/cdcavell/RCDS/tree/e674aad9d41959b9e1d0feec60715491231fcd6f), the pin used in #337. No external source was searched or opened, and no bibliography entry was added. No computation was run. The arguments are short, local and elementary, and no novelty is claimed.

## Exact locators

| Item | Location at the pin | Use here |
| --- | --- | --- |
| 011-D1, carriers, edges and ports | [line 181](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-011-preliminary-definitions.md?plain=1#L181) | The undirected side of PD1 |
| 011-D2, admissible roots and the class $\mathcal M$ | [line 183](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-011-preliminary-definitions.md?plain=1#L183) | PD1 is a subclass with extra data; $h$ is the root |
| 011-D3, tree of all finite walks, reversals included | [line 185](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-011-preliminary-definitions.md?plain=1#L185) | The first reading |
| 011-D4, comparison of readings and of pointed models | [line 187](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-011-preliminary-definitions.md?plain=1#L187) | Equality within the first signature |
| 011-D5, one reading at one root, no oracles | [line 189](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-011-preliminary-definitions.md?plain=1#L189) | Access limits of the first decoder |
| 013-D1, finite strict order | [line 32](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-013-preliminary-definitions.md?plain=1#L32) | The directed side of PD3 |
| 013-D5, named and unnamed comparison | [lines 44–47](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-013-preliminary-definitions.md?plain=1#L44-L47) | Order isomorphism as a comparison |
| 013-D7, decoder and recovery | [line 51](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-013-preliminary-definitions.md?plain=1#L51) | “Recoverable” means that equal readings force equal values |
| 013-D8, marked past $O_h$ | [line 53](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-013-preliminary-definitions.md?plain=1#L53) | The second reading |
| 013-D11, the unnamed single reading | [line 794](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-013-preliminary-definitions.md?plain=1#L794) and [line 800](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-013-preliminary-definitions.md?plain=1#L800) | The form of 013-D8 used here |
| RCDS-011 Phase 5, what a new temporal proposal needs | [line 627](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-011-preliminary-definitions.md?plain=1#L627) | Source of the criteria below |
| RCDS-011 decision, reconsideration conditions | [line 659](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-011-preliminary-definitions.md?plain=1#L659) | The three routes to reconsideration |

**Reconsideration conditions.** The decision names three routes: a material correction to the identifiability argument, a concrete need for the exact quotient formula, or “a separately scoped question with the typed model, primitives, access rule and falsification criteria described in Phase 5”. Only the third is relevant. The Phase 5 list was written for a temporal proposal, and this question is not temporal, so it is used only as a checklist.

| Phase 5 item | State after this phase |
| --- | --- |
| Separately declared model class | PD1, a new class. 011-D1 to 011-D5 are not altered |
| Primitive provenance | [Provenance and access inventory](#provenance-and-access-inventory) |
| A named varying property | The count in PD6 and the hidden property in PD7 both vary (PC1, PC2) |
| Access and comparison rule | PD4 to PD6 |
| Source scope | **Not set here.** It belongs to #340 |
| Falsification criterion | [Falsifiers](#falsifiers) |

Whether this amounts to a reason for reconsideration is the maintainer's decision. This record does not claim that it does. Revise/defer stands.

## What is new in the question

| Earlier work | What it settled or compared | What this question adds | What it does not add |
| --- | --- | --- | --- |
| RCDS-011 graph controls: [cycle pair](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-011-preliminary-definitions.md?plain=1#L208), [three-vertex path](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-011-preliminary-definitions.md?plain=1#L299) | One undirected signature. Models with equal walk views can differ in size | A second signature with different data, and an orientation that the first signature never had | Root degree is not a new observable. Phase 1 already calls it [directly visible](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-011-preliminary-definitions.md?plain=1#L209) and not an eligible candidate property |
| RCDS-006 separation, [P1](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/investigations/RCDS-006.md?plain=1#L132) and [P3](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/investigations/RCDS-006.md?plain=1#L178), compared in [RCDS-011 Phase 3](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-011-preliminary-definitions.md?plain=1#L417) | Several linear maps on one vector space. The question is whether their **joint** output separates inputs | The opposite direction: which output can be computed from **each** reading alone | No linearity, kernel or dimension bound carries over |
| RCDS-013 recovery tables: [access inventory](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-013-preliminary-definitions.md?plain=1#L622), [full result against horizon](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-013-preliminary-definitions.md?plain=1#L873), [histories](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-013-preliminary-definitions.md?plain=1#L1062) | Orders before and after a step. The question is what a reading recovers about the outcome, the original or the history | There is no step. The other description is a port-labeled graph, not another order | The earlier criterion for equality of named readings on a fixed carrier does not rule out deductions about unseen elements under extra assumptions ([Y1](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-013-preliminary-definitions.md?plain=1#L825-L828)) |

So the new part is narrow: two readings in different signatures, taken from one paired object, and a common output that each must supply on its own. Loss of direction on one side and loss of the future on the other are built into the definitions and are not discoveries.

## Definitions

Each definition is a choice made for this record.

**PD1, paired object.** $W=(U,E,f,o,h)$, where

- $U=\{1,\ldots,n\}$ with $n\ge2$, and $(U,E)$ is a finite connected simple graph without cycles, that is, a tree;
- $f=(f_u)_{u\in U}$ is a family of port bijections as in 011-D1;
- $o$ chooses, independently for each edge $\{u,w\}\in E$, exactly one of the arcs $u\to w$ and $w\to u$;
- $h\in U$ is the mark.

$\mathcal W$ is the class of all such $W$. Every combination of ports, orientation and mark is allowed. In particular, no rule links port numbers to directions (PC5).

**PD2, supplied restriction.** $\mathcal W_1\subset\mathcal W$ contains the objects with exactly one arc leaving $h$. Membership in $\mathcal W_1$ is a promise, and it is counted as information in the inventory. #337 asks for $\mathcal W$ to be tested first.

**PD3, projections.**

- $\pi_G(W)=((U,E,f),h)$. It forgets $o$. The result is in the class $\mathcal M$ of 011-D2.
- $\pi_S(W)=((U,\prec_o),h)$, where $u\prec_o v$ means that there is a directed path with at least one arc from $u$ to $v$. It forgets $E$ and $f$. By PS1 the result is a finite strict order as in 013-D1, with a mark.

**PD4, readings.** Each has its own codomain.

- $R_G(W)=\mathcal O(\pi_G(W))\in\mathcal T$: the rooted tree of all finite walks from $h$, including immediate reversals, with both port numbers on each tree edge, up to rooted label-preserving isomorphism (011-D3 and 011-D4).
- $R_S(W)=[O_h(\pi_S(W))]\in\mathcal P$: the set $\mathord{\downarrow}h=\{u:u\preceq_o h\}$ with its inherited order and the mark, up to order isomorphism matching the marks. $\mathcal P$ is the set of isomorphism classes of finite strict orders with one marked element that all others precede.

*Choice.* 013-D8 is read here in its unnamed form, which 013-D11 already lists as a separate signature. The named form would give the decoder the names in $U$. The signature is unchanged. The comparison across sizes is a local choice: apply 013-D11 separately at each fixed carrier and mark, then compare the resulting marked pasts up to isomorphism without tagging them with the ambient size. The mark is fixed before the orientation is chosen.

**PD5, the walk tree is not the graph.** The tree in $R_G(W)$ is always infinite, because every walk can be extended by reversing. The tree $(U,E)$ is finite. PS3 says how one determines the other. They are not the same object.

**PD6, agreement.** Fix one output set $Z$ and a subclass $\mathcal V\subseteq\mathcal W$. An *agreeing pair* on $\mathcal V$ is a pair of functions $a:\mathcal T\to Z$ and $b:\mathcal P\to Z$, chosen before any $W$, with

$$a(R_G(W))=b(R_S(W))\qquad\text{for every }W\in\mathcal V.$$

It is *nonconstant* on $\mathcal V$ when the common value differs for some two members of $\mathcal V$. Each function has one argument, its own reading. The equation is required for every allowed pairing, that is, for every pair $(R_G(W),R_S(W))$ with $W\in\mathcal V$. It says nothing about pairs $(t,p)$ that no $W\in\mathcal V$ produces.

**PD7, hidden property.** $\sigma(W)=\lvert\{u\in U:h\prec_o u\}\rvert$, the number of strict successors of $h$.

### Table of maps

| Map | Domain | Codomain | Equality used in the codomain | What it discards |
| --- | --- | --- | --- | --- |
| $\pi_G$ | $\mathcal W$ | Trees in $\mathcal M$ | Pointed port-preserving graph isomorphism (011-D4) | The orientation |
| $\pi_S$ | $\mathcal W$ | Marked finite strict orders | Order isomorphism matching the marks (013-D5, 013-D11) | Ports. The edges survive as covers (PS2) |
| $\mathcal O$ | $\mathcal M$ | $\mathcal T$ | Rooted tree isomorphism preserving both labels of each edge | Vertex names; on trees nothing else (PS3) |
| $[O_h]$ | Marked finite strict orders | $\mathcal P$ | Order isomorphism matching the marks | Element names, and every element not at or before $h$ |
| $a$ | $\mathcal T$ | $Z$ | Equality in $Z$ | Depends on $a$ |
| $b$ | $\mathcal P$ | $Z$ | Equality in $Z$ | Depends on $b$ |

The composites are $a\circ\mathcal O\circ\pi_G$ and $b\circ[O_h]\circ\pi_S$, both $\mathcal W\to Z$.

**Within a signature and across signatures.** Two walk views can be equal or not, and so can two marked pasts. A walk view and a marked past are never compared, because no equality between $\mathcal T$ and $\mathcal P$ is defined. Only the values in $Z$ are compared. A shared $Z$ does not match a node of the walk tree with an element of the order. It also does not transfer the truth of a statement about one description to the other.

### Quantifiers

| Statement | Form | Refuted by |
| --- | --- | --- |
| A given pair agrees on $\mathcal V$ | For all $W\in\mathcal V$, $a(R_G(W))=b(R_S(W))$ | One $W\in\mathcal V$ with different values |
| Some nonconstant pair agrees on $\mathcal V$ | There are $a,b$ such that for all $W\in\mathcal V$ the values agree, and there are $W,W'\in\mathcal V$ with different common values | An argument about all pairs $a,b$; one example is not enough |
| A property $q$ is recoverable from $R$ on $\mathcal V$ | For all $W,W'\in\mathcal V$, $R(W)=R(W')$ implies $q(W)=q(W')$ | One pair with equal readings and different $q$ |

The functions are chosen first. Allowing $a$ or $b$ to depend on $W$ would make agreement trivial.

## Local statements

All are *derived from local definitions*, using finite paths and elementary counting. None is independently reviewed.

**PS1, reachability on an oriented tree is a strict order.** For every $W\in\mathcal W$, $\prec_o$ is irreflexive and transitive.

*Argument.* Joining two directed paths gives a directed walk. A directed walk cannot reverse an edge at once, because each edge has one direction. A walk in a tree that never reverses at once does not repeat a vertex. So every directed walk is a simple path. This gives transitivity, and it excludes a directed walk with at least one arc from $u$ to $u$. ∎

**PS2, the edges are exactly the covers.** For $W\in\mathcal W$, $u\to w$ is an arc exactly when $u\prec_o w$ and no $z$ satisfies $u\prec_o z\prec_o w$.

*Argument.* If $u\to w$ is an arc and $u\prec_o z\prec_o w$, the two directed paths join to a simple path from $u$ to $w$ through $z$. A tree has only one simple path between two vertices, and here it is the single edge. This is a contradiction. Conversely, if $u\prec_o w$ has nothing in between, a directed path from $u$ to $w$ has no inner vertex, so it is one arc. ∎

**PS3, the walk view determines the undirected tree.** For $W,W'\in\mathcal W$, $R_G(W)=R_G(W')$ exactly when $\pi_G(W)$ and $\pi_G(W')$ are isomorphic as pointed port-labeled graphs.

*Argument.* 011-D4 gives one direction. For the other, call a walk reversal-free when no step departs through the port by which the previous step arrived. This is visible in the reading. In a tree the reversal-free walks from $h$ are the simple paths, one for each vertex. So the subtree of $R_G(W)$ formed by them, with its labels, is a copy of $((U,E,f),h)$. An isomorphism of walk views preserves labels, so it restricts to an isomorphism of these copies. ∎

*Consequences.* On $\mathcal W$ the number of vertices is recoverable from $R_G$, although it is not on the full class $\mathcal M$ (the [cycle pair](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-011-preliminary-definitions.md?plain=1#L208)). The unselected acyclicity candidate is constant on $\mathcal W$, so this class says nothing about it.

**PS4, what each reading loses.**

1. Fix the undirected data $((U,E,f),h)$. Its $2^{n-1}$ orientations have the same $R_G$, and no two of the resulting paired objects are isomorphic in the sense of [T1](#transformations-and-the-side-they-act-on).
2. $R_S(W)$ does not depend on the ports, nor on arcs between two elements outside $\mathord{\downarrow}h$. In it, each element other than $h$ has exactly one immediate successor.

*Argument.* Part 1: $\pi_G$ does not use $o$. An isomorphism of the undirected data with itself fixes $h$ and preserves ports, so it fixes every neighbor of a fixed vertex, and by connectedness it is the identity. It therefore cannot carry one orientation to a different one. Part 2: the first sentence follows from PD3 and PD4. If $x\ne h$ is in $\mathord{\downarrow}h$ and $x\to u$ with $u\preceq_o h$, then $u$ is the second vertex on the one simple path from $x$ to $h$. So $u$ is unique. By PS2 it is the immediate successor. ∎

### Why a tree, and what breaks with cycles

For a finite simple graph the following are equivalent: (i) it has no cycle; (ii) every orientation has a strict reachability order; (iii) in every orientation without a directed cycle, the arcs are exactly the covers.

*Argument.* The arguments for PS1 and PS2 apply to each component of a graph without cycles, so (i) gives (ii) and (iii). If there is a cycle, directing it all the way round makes a vertex precede itself, so (ii) fails. For (iii), list the cycle as $v_1,\ldots,v_k$ with $k\ge3$, extend the list to all vertices and direct every edge from earlier to later. There is no directed cycle, but the arc $v_1\to v_k$ is not a cover, because $v_1\prec v_2\prec v_k$. ∎

So trees are the connected graphs for which the orientation can be chosen freely and both projections stay typed. With cycles:

| What breaks | Illustration |
| --- | --- |
| $\pi_S$ is no longer defined for every orientation. This is a **type failure**, not a counterexample | The triangle $a\to b\to c\to a$ |
| Arcs need not be covers, so counting arcs into $h$ and counting immediate predecessors of $h$ differ | $a\to b\to h$ with $a\to h$: two arcs into $h$, one immediate predecessor |
| The walk view no longer determines the graph | The recorded $C_4$ and $C_5$ pair |
| An element of the past can have several immediate successors | $a\to b\to h$ and $a\to c\to h$ |

A tree is sufficient but not necessary for a single orientation. In the last row the underlying graph is a four-cycle, and its arcs are still exactly the covers. In general, for an orientation without directed cycles, arcs and covers coincide exactly when no arc $u\to w$ has a second directed path from $u$ to $w$. That condition would restrict the allowed orientations. It would be a different class promise, distinct from disclosing the actual orientation. PD1 instead permits every orientation of each tree.

## Transformations and the side they act on

| Label and change | Stays in $\mathcal W$? | Effect on $R_G$ | Effect on $R_S$ | Kind |
| --- | --- | --- | --- | --- |
| T1, renaming: a bijection of $U$ carried through $E$, $f$, $o$ and $h$ | Yes; also in $\mathcal W_1$ | None | None | Representation change of the pair |
| T2, renaming the graph description alone (011-D4) | Acts on $\pi_G(W)$ | None | Not acted on | Representation change of one side |
| T3, renaming the marked order alone | Acts on $\pi_S(W)$ | Not acted on | None | Representation change of one side |
| T4, permuting ports at a vertex | Yes; also in $\mathcal W_1$ | Can change | None | Change of supplied data, not a renaming |
| T5, reversing one edge | Yes; can leave $\mathcal W_1$ if the edge meets $h$ | None | Can change | Change of the hidden organization |
| T6, moving the mark | Yes; can leave $\mathcal W_1$ | Can change | Can change | A different vantage; not an operation of either decoder |

**Required invariance.** Every declared output and property must be unchanged under T1. In addition, $a$ must be unchanged under T2 and $b$ under T3, each on its own. Two renamings applied separately need not match, and nothing in the comparison may rely on their matching. This holds automatically for functions on $\mathcal T$ and $\mathcal P$, because the elements of those sets are isomorphism classes. $\sigma$ is unchanged under T1, because a renaming carries successors of $h$ to successors of the new mark.

T4 to T6 are not representation changes. No invariance under them is assumed. Whether an output survives a class of such changes is a question for the later phases, and that class must be stated without mentioning the output.

## Proposed observable and hidden property

Declared here, before any test of agreement.

| Item | Definition | Reads | Status |
| --- | --- | --- | --- |
| Graph count $\kappa:\mathcal T\to\mathbb N$ | Number of children of the root | $R_G$ only, at depth zero (011-D5) | Proposed |
| Order count $\rho:\mathcal P\to\mathbb N$ | Number of immediate predecessors of the mark | $R_S$ only | Proposed |
| First comparison, on $\mathcal W$ | Is there a nonconstant agreeing pair $a,b$? The pair $a=\kappa$, $b=\rho$ is the first to test | Both, separately | For #339, before the next row |
| Second comparison, on $\mathcal W_1$ | $a=\kappa-1$, $b=\rho$ | Both, separately, with the promise | For #339 |
| Hidden property | $\sigma$, the number of strict successors of $h$ (PD7) | Neither reading | Proposed |

**What the counts mean.** $\kappa(R_G(W))$ is the degree of $h$, by 011-D3. $\rho(R_S(W))$ is the number of arcs into $h$: by PS2 these are the covers ending at $h$, and an element between $u$ and $h$ would itself be in $\mathord{\downarrow}h$, so covers in the reading are covers in the whole order. $\kappa-1$ is a function on all of $\mathcal T$ with values in $\mathbb N$, which here includes 0. By 011-D4, $\mathcal T$ contains only the views that arise from $\mathcal M$, and 011-D1 requires $n\ge2$ and a connected graph, so the root always has at least one child. The walk view of a one-vertex graph is not in $\mathcal T$. The least value, $\kappa-1=0$, occurs at a mark of degree one, as in PC3.

### Does “$h$ reaches $c$” need an extra mark?

**Yes, as a property of $W$. Recorded as a type failure.** $W$ contains one mark. The letter $c$ is a vertex name, and names are not part of any reading.

*Witness.* Let $W$ have $U=\{1,2,3,4\}$, mark $2$ and arcs $1\to2$, $2\to3$, $4\to3$. Exchange the names $3$ and $4$ by T1. The result has arcs $1\to2$, $2\to4$, $3\to4$. “$2$ reaches $4$” is false in the first and true in the second, although they are the same paired object up to renaming. So the statement is not a property of the object.

| Way to supply $c$ | Typed? | What it costs |
| --- | --- | --- |
| Vertex name | No | Depends on the representation |
| Second mark: objects $(W,c)$ with T1 carrying both marks | Yes, on a different class | An extra input. If a decoder is told where $c$ is, that is new access |
| Port word: “the vertex reached from $h$ through ports $2,2$” | Yes, for pairs of $W$ and a word that is valid in $W$ | An extra input, and it exists only on the graph side, since the order has no ports |
| Shape description: “the vertex at distance two from $h$” | Only where that vertex is unique | Works on the path in #337. A star centered at the mark has no vertex at distance two |
| **None: use $\sigma$** | **Yes, on all of $\mathcal W$** | **Nothing. This is the proposed choice** |

On objects with a second mark $c$, the count and the yes/no answer are **incomparable**. On the path $a$–$h$–$b$–$c$, keep the ports fixed. With $a\to h\to b\to c$ and $a\leftarrow h\to b\leftarrow c$ there are two successors in each case, but only the first reaches $c$. Changing the first orientation to $a\leftarrow h\to b\to c$ keeps $c$ reachable and raises the count to three. These are typing controls on the unrestricted class with an external pointer. They do not provide either decoder with a second mark.

“$h$ reaches $c$” can still be used by the analyst as an external remark about a drawn example, with $c$ marked in the drawing. It is not an input or an output of either decoder.

### Controls for the typing only

These show that the declarations are well typed and not constant. Comparing the complete readings and testing agreement are left to #339.

| Control | Case | What it checks |
| --- | --- | --- |
| PC1, the path of #337 | Edges $a$–$h$, $h$–$b$, $b$–$c$. Ports: $a$ has 1; $h$ has 1 to $a$ and 2 to $b$; $b$ has 1 to $h$ and 2 to $c$; $c$ has 1. Orientations $a\to h\to b\to c$ and $a\to h\to b\leftarrow c$ | Both are in $\mathcal W_1$. $\sigma$ is 2 in the first ($b$ and $c$) and 1 in the second ($b$), so $\sigma$ varies with the undirected data fixed |
| PC2, two stars centered at $h$ | Two or three leaves, all arcs into $h$ | $\kappa$ and $\rho$ each take the values 2 and 3, so neither is constant. $\sigma=0$ in both. Neither object is in $\mathcal W_1$ |
| PC3, smallest objects | $n=2$, arc into $h$ or out of $h$ | Both are in $\mathcal W$ and only the second is in $\mathcal W_1$. In the second, $\mathord{\downarrow}h=\{h\}$ and $\rho=0$ is defined |
| PC4, cyclic orientation | The triangle $a\to b\to c\to a$ | Outside $\mathcal W$. $\pi_S$ is undefined, so no comparison is made |
| PC5, ports that encode direction | A subclass in which port 1 always marks an outgoing arc at every vertex that has one | Would pass part of the orientation to the graph decoder. Excluded as an undeclared promise |

## Provenance and access inventory

*Supplied* means given as input or as a known rule. *Derived* means determined by what is supplied.

| Item | Analyst | Graph decoder ($a$) | Order decoder ($b$) | Pairing witness |
| --- | --- | --- | --- | --- |
| What it receives | $W$ | $R_G(W)$ only | $R_S(W)$ only | $W$ and both values in $Z$ |
| Class rules: tree, $n\ge2$, one arc per edge | Supplied; chosen by the analyst | Supplied | Supplied | Supplied |
| Ports | Supplied | Supplied, both ends of each walk edge | **Not supplied** | Supplied |
| Mark | Supplied | Root of the view, with no name | Marked element, with no name | Knows that both marks come from the same $h$ |
| Orientation | Supplied | **Not supplied** | Derived only for the edges inside $\mathord{\downarrow}h$; the rest not supplied | Supplied |
| Size $n$ | Supplied | Derived (PS3) | $n\ge2$ and $n\ge\lvert\mathord{\downarrow}h\rvert$. With the promise, $n\ge\lvert\mathord{\downarrow}h\rvert+1$ | Supplied |
| Observation depth | Chooses the complete view | Complete; $\kappa$ needs only depth zero | No depth; the whole of $\mathord{\downarrow}h$ | Not applicable |
| Edge and vertex names | Supplied, as external labels | **Not supplied** | **Not supplied** | Supplied |
| Endpoint equality of walks | Known | No oracle. Derived on trees from ports (PS3) | Not applicable | Known |
| Other roots | Known | No second reading. Views from other roots are derived (PS3) | **Not supplied** | Not used |
| The other reading | Known | **Not supplied** | **Not supplied** | Derived from $W$ |
| Promise of $\mathcal W_1$, when used | Supplied | Supplied | Supplied | Supplied |
| $\sigma$ | Known | Not supplied | Not supplied | Known |

**Two different senses of “not supplied”.** 011-D5 refuses the graph decoder an endpoint oracle, other roots and the size. On trees these can still be inferred from its one reading. This is a consequence of choosing trees. It is not added access, but it makes this decoder much stronger than on $\mathcal M$.

**What the promise of $\mathcal W_1$ supplies.** At a mark of degree $d$ there are $2^d$ orientations of the edges at $h$, and the promise leaves $d$ of them. It tells the graph decoder how many of the edges at $h$ point in, namely $d-1$, but for $d>1$ it does not identify the outgoing port. At $d=1$ it fixes the direction of the sole edge (PC3). It tells the order decoder that $\sigma\ge1$, a fact about elements outside its reading.

**Pairing witness.** A witness is one $W$ with its two readings. It is used to check or refute agreement from outside. That both readings come from one $W$ with one mark is known to the analyst and the witness. Neither decoder can use it, because each function has a single argument.

## Access check

| Map or statement | Needs only what is declared? | Result |
| --- | --- | --- |
| $R_G$ | Yes | Typed; 011-D1 to 011-D5 unchanged |
| $R_S$ in unnamed form | Yes | Typed; 013-D8 unchanged |
| $R_S$ in named form | No, it passes the names in $U$ | **Not used** |
| $\kappa$, $\rho$ and $\kappa-1$ | Yes | Typed |
| $\sigma$ | Yes, as a property of $W$ that neither decoder receives | Typed |
| “$h$ reaches $c$” | No, it needs a pointer to $c$ | **Type failure**, kept on record and not repaired |
| $\pi_S$ on oriented graphs with cycles | No strict order in general | **Type failure** outside $\mathcal W$ (PC4) |
| Direct comparison of $R_G(W)$ with $R_S(W)$ | No equality is defined | **Not typed**; only outputs are compared |

## Falsifiers

- PS1 to PS4 or the statement on cycles fails if one finite oriented tree or graph, as described there, contradicts it.
- The typing fails if computing $\kappa$ or $\rho$ requires information neither supplied nor derivable from the declared reading and promises. The record must then report a type failure. Labels are not to be added.
- An agreement claim on $\mathcal V$ fails at one $W\in\mathcal V$ with different outputs.
- The comparison has no content on $\mathcal V$ if only constant pairs agree there.
- $\sigma$ stops being hidden from a reading on $\mathcal V$ if equal readings force equal $\sigma$ there.

## Concern passed on to #339 and #340

The degree of $h$ is the number of arcs into $h$ plus the number of arcs out of $h$. So $\kappa=\rho+{}$(arcs out of $h$) on all of $\mathcal W$, directly from the definitions. On $\mathcal W_1$ the last term is 1 by the promise. The second comparison may therefore be a counting identity whose content is supplied by the promise. That is one of the stop conditions in #337 and #340.

This is recorded now so that the definitions are not frozen on a false expectation. No disposition is drawn from it here. #339 tests the comparison, including the unrestricted class and what happens when the promise is relaxed. #340 decides whether anything remains.

## Claims and classification

| Claim | Class | Limit |
| --- | --- | --- |
| PS1 to PS4 and the equivalence for graphs with cycles | Derived from local definitions | Finite graphs; elementary path arguments; no source searched, so nothing is said about where they appear in print |
| “$h$ reaches $c$” is not a property of $W$ | Counterexample | The four-vertex witness, stated in full |
| An arc need not be a cover when there are cycles | Counterexample | The triangle, stated in full |
| Any reading of the order as causation, or of the mark as an observer | Not claimed | Outside this record |

These are standard kinds of facts about trees and finite orders. No originality is claimed. The source check belongs to #340.

## Answers to the tasks of #338

| Task | Answer |
| --- | --- |
| Exact locators; what is new in the question | [Exact locators](#exact-locators), [What is new](#what-is-new-in-the-question) |
| Comparison domain; why a tree; what breaks for cycles; when edges are covers | PD1, PS1, PS2, [Why a tree](#why-a-tree-and-what-breaks-with-cycles) |
| Both projections, observation maps and equivalences; walk tree not identified with the graph | PD3 to PD5, PS3, [Table of maps](#table-of-maps) |
| Two functions of separate readings into one output set; every allowed pairing; invariance and sides | PD6, [Quantifiers](#quantifiers), [Transformations](#transformations-and-the-side-they-act-on) |
| Inventory for analyst, decoders and pairing witness | [Provenance and access inventory](#provenance-and-access-inventory) |
| Acceptance 1: typed table; equality within and across signatures | [Table of maps](#table-of-maps) and the paragraph after it |
| Acceptance 2: observable and hidden property declared first; extra mark tested; label-free alternative | [Proposed observable and hidden property](#proposed-observable-and-hidden-property) |
| Acceptance 3: type failures recorded, not repaired | [Access check](#access-check) |

## State after this phase

The definitions are proposed for the maintainer's review. #339 depends on their being accepted for planning and freezes them first. It is not started.

RCDS-011 stays **Planned**, under **Revise/defer**, and is not independently reviewed. The acyclicity candidate stays unselected and unactivated. The RCDS-013 dispositions, including C0 for its expansion, and reviews #276 and #315 are unchanged. No code, computation, proof obligation, publication, release or outreach follows from this record. Parent #337 and issues #339 to #342 stay open and need separate instruction.

## Phase X1: hand controls on small trees (issue #339)

**Date:** 2026-12-25. **Planning only; not independently reviewed.** The maintainer merged the Phase X0 record in [PR #343](https://github.com/cdcavell/RCDS/pull/343) and then instructed work on #339. The project assistant reads the two together as acceptance of the X0 definitions for planning. That reading is the assistant's and not a quotation.

**Definitions frozen.** PD1 to PD7, PS1 to PS4, T1 to T6, $\kappa$, $\rho$ and $\sigma$ are used as written at [bc8b2ca](https://github.com/cdcavell/RCDS/blob/bc8b2ca235510e20b70c98684192ae2efb29429b/docs/rcds-011-expansion-preliminary-definitions.md). None was changed to make a control pass. Above this section only a dated update note was added. New labels are HW (hand witnesses) and HS (local statements).

**Result in brief.**

- **On all oriented trees, only constants agree.** Any two functions of the separate readings that agree everywhere have one common value ([HS1](#unrestricted-orientations)). The first comparison, $\kappa=\rho$, already fails on two vertices.
- **With exactly one outgoing edge promised, $\kappa-1=\rho$ holds and is not constant, but the promise supplies it.** It is the count “edges at $h$ = arcs in + arcs out” with the last term set to 1. Every other agreeing pair on that class is a function of the same count ([HS2](#the-promise-of-one-outgoing-edge)).
- **Relaxing the promise in either direction leaves only constants** ([HS3](#relaxing-the-promise)).
- **The hidden property stays hidden.** The path of #337 gives equal complete readings and different $\sigma$ (HW1, HW2).
- **One comparison goes beyond discarded data.** For HW1 and HW4 the order reading itself changes and the outputs still agree. What drops the difference there is the count $\rho$, not the projection.

In the terms of #339, the unrestricted outcome is **constant-only** and the restricted outcome is **assumption-driven**. Nothing tested was inconclusive. No disposition is drawn here.

### Witnesses

Letters are external names, as in PC1. Numbering the letters of each row in the order written gives a carrier $\{1,\ldots,n\}$, and by T1 the choice does not matter.

**Ports, kept fixed throughout.** At $h$: port 1 to $a$, port 2 to $b$, port 3 to $d$. In HW8, HW9, HW11 and HW12 there is no $a$, and $h$ has only port 1, to $b$. At $b$: port 1 to $h$ and, when $c$ is present, port 2 to $c$. At $a$, $c$ and $d$: port 1.

By PS2 the arcs in the second column are exactly the covers. The third column lists all strict relations. “Out” is the number of arcs leaving $h$, so a row is in $\mathcal W_1$ exactly when it is 1.

| Witness | Arcs, which are the covers | Strict reachability | $\mathord{\downarrow}h$ in $R_S$ | $\kappa$ | $\rho$ | Out | $\kappa-1=\rho$? | $\sigma$ |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| HW1 | $a\to h\to b\to c$ | $a\prec h,b,c$; $h\prec b,c$; $b\prec c$ | $a\prec h$ | 2 | 1 | 1 | Yes | 2 |
| HW2 | $a\to h\to b\leftarrow c$ | $a\prec h,b$; $h\prec b$; $c\prec b$ | $a\prec h$ | 2 | 1 | 1 | Yes | 1 |
| HW3 | $a\leftarrow h\to b\to c$ | $h\prec a,b,c$; $b\prec c$ | $h$ alone | 2 | 0 | 2 | No | 3 |
| HW4 | $a\leftarrow h\leftarrow b\leftarrow c$ | $c\prec b,h,a$; $b\prec h,a$; $h\prec a$ | $c\prec b\prec h$ | 2 | 1 | 1 | Yes | 1 |
| HW5 | $a\to h\to b$ | $a\prec h,b$; $h\prec b$ | $a\prec h$ | 2 | 1 | 1 | Yes | 1 |
| HW6 | $a\to h\leftarrow b$ | $a\prec h$; $b\prec h$ | $a\prec h$ and $b\prec h$ | 2 | 2 | 0 | No | 0 |
| HW7 | $a\leftarrow h\to b$ | $h\prec a,b$ | $h$ alone | 2 | 0 | 2 | No | 2 |
| HW8 | $h\to b$ | $h\prec b$ | $h$ alone | 1 | 0 | 1 | Yes | 1 |
| HW9 | $h\leftarrow b$ | $b\prec h$ | $b\prec h$ | 1 | 1 | 0 | No | 0 |
| HW10 | $a\to h$, $d\to h$, $h\to b$ | $a\prec h,b$; $d\prec h,b$; $h\prec b$ | $a\prec h$ and $d\prec h$ | 3 | 2 | 1 | Yes | 1 |
| HW11 | $h\to b\to c$ | $h\prec b,c$; $b\prec c$ | $h$ alone | 1 | 0 | 1 | Yes | 2 |
| HW12 | $h\to b\leftarrow c$ | $h\prec b$; $c\prec b$ | $h$ alone | 1 | 0 | 1 | Yes | 1 |

**Which walk views are equal, and why.** The groups HW1 to HW4, HW5 to HW7, HW8 with HW9, and HW11 with HW12 each have one underlying port-labeled tree and one mark. $R_G=\mathcal O\circ\pi_G$, and $\pi_G$ does not use the orientation. So within a group the complete infinite views are equal because they are built from the same input, not because finite parts were compared. Between groups the views differ. The groups with HW1 and HW5 both have two children of the root, but the child through port 2 has two children in the first group (back to $h$, and on to $c$) and one in the second. Likewise the only child of the root has one child for HW8 and two for HW11. HW10 has three children of the root.

**Why a finite part would not be enough.** Extend the path of HW1 by one more vertex $e$ beyond $c$, with port 2 at $c$ and port 1 at $e$. Cut both views at depth one and keep the number of children of each cut node, as 011-D5 allows. The two results are equal: port 1 leads to a node with one child, port 2 to a node with two. The complete views differ, because the node for $c$ has one child in the first and two in the second.

### Same graph, different directions away from the mark

HW1 and HW2 differ only in the edge between $b$ and $c$.

- **Graph reading.** Equal, by the argument above.
- **Order reading.** Equal. In both, the elements at or before $h$ are $a$ and $h$, with $a\prec h$.
- **The marked orders are not isomorphic.** In HW1 the mark is comparable to every other element. In HW2 there is an element, $c$, not comparable to the mark. An isomorphism matching the marks would preserve this. The statement uses no vertex name. The count $\sigma$, 2 against 1, gives the same conclusion.

So equal complete readings, on both sides at once, force neither the marked order nor $\sigma$. The loss is by definition: the edge between $b$ and $c$ is not in $\mathord{\downarrow}h$, and its direction is not in $\pi_G$ (PS4). The agreement of outputs here says nothing extra, because each function receives the same input twice.

HW11 and HW12 show the same thing on three vertices, with the vertex $a$ removed. This is noted so that the four-vertex path is not taken for the smallest case.

### Does agreement on one side force agreement on the other?

| Implication | Result | Witness |
| --- | --- | --- |
| Equal $R_G$ implies equal $R_S$ | **Fails** | HW1 and HW3, one root edge reversed. The pasts have two elements and one |
| Equal $R_S$ implies equal $R_G$ | **Fails** | HW1 and HW5. The incoming part is fixed and the outgoing branch is shorter. Both are in $\mathcal W_1$ |
| $\rho$ is a function of $R_G$ on $\mathcal W$ | **Fails** | HW8 and HW9. Equal $R_G$, with $\rho=0$ and $\rho=1$ |
| $\kappa$ is a function of $R_S$ on $\mathcal W$ | **Fails** | HW5 and HW9. Both pasts are one element before the mark, with $\kappa=2$ and $\kappa=1$ |
| Equal $R_G$ and equal $R_S$ together imply isomorphic marked orders, or equal $\sigma$ | **Fails** | HW1 and HW2, both in $\mathcal W_1$ |
| Equal outputs imply equal readings, on $\mathcal W_1$ | **Fails** | HW1 and HW4 for $R_S$; HW1 and HW5 for $R_G$ |
| $\kappa=\rho$ on $\mathcal W$ (first comparison) | **Fails** | HW8: $1\ne0$ |
| $\kappa-1=\rho$ on $\mathcal W$ | **Fails** | HW9: $0\ne1$; also HW3, HW6 and HW7 |
| $\kappa-1=\rho$ on $\mathcal W_1$ (second comparison) | **Holds** | HS2. Positive control: HW8, HW5 and HW10, with values 0, 1 and 2 |

### Renaming, ports, mark and a different observable

The first four rows change HW1. The last two change the output function on the witnesses named in the row.

| Control | Change | $R_G$ | $R_S$ | $\kappa-1$ and $\rho$ | What it shows |
| --- | --- | --- | --- | --- | --- |
| Pure renaming (T1) | With $a,h,b,c$ numbered $1,2,3,4$, exchange 1 with 4 and 2 with 3, carrying ports, arcs and mark. The arcs become $4\to3\to2\to1$ and the mark is 3 | Equal | Equal | 1 and 1 | Names carry nothing. Keeping the mark at 2 would be a different object |
| Port permutation (T4) | Exchange ports 1 and 2 at $h$ | **Changes.** The child through port 1 now has two children instead of one | Equal | 1 and 1 | A change of supplied data that both counts ignore. It is not a renaming |
| Mark moved to $b$ (T6) | $a\to h\to b\to c$ marked at $b$ | **Changes.** The child through port 1 has two children instead of one | **Changes** to $a\prec h\prec b$ | 1 and 1 | Still one outgoing arc, so still in $\mathcal W_1$. Another vantage, with equal outputs |
| Mark moved to $c$ (T6) | The same arcs marked at $c$ | **Changes** | **Changes** | 0 and 1 | No outgoing arc. The promise fails, and so does the equality |
| Different order output | Replace $\rho$ by the number of **all** strict predecessors of the mark | – | – | In HW4: 1 against 2 | On $\mathcal W_1$ this output does not agree with $\kappa-1$. Agreement is not automatic for any count of the past |
| Different graph output | Replace $\kappa-1$ by the number of vertices $n$, which $R_G$ determines (PS3) | – | – | HW1 has $n=4$, HW5 has $n=3$, with equal $R_S$ | On $\mathcal W_1$ no function of $R_S$ equals $n$ |

### Unrestricted orientations

**HS1, only constant common values on $\mathcal W$.** Let $a:\mathcal T\to Z$ and $b:\mathcal P\to Z$ satisfy $a(R_G(W))=b(R_S(W))$ for every $W\in\mathcal W$. Then the common value is the same for every $W\in\mathcal W$.

*Argument.* Take any $W$ and orient all its edges away from $h$, keeping the tree, ports and mark. The result $W'$ is in $\mathcal W$, because PD1 allows every orientation. $R_G(W')=R_G(W)$. No arc of $W'$ enters $h$, so $R_S(W')$ is the marked one-element order, written $S_0$. Hence $a(R_G(W))=a(R_G(W'))=b(S_0)$, which does not depend on $W$. ∎

Here and in HS2 and HS3, constancy and dependence on a count concern the common value on realized pairs. PD6 puts no constraint on the functions at readings that the comparison class never produces. For example, no tree in $\mathcal W$ produces the walk view of the cycle in the X0 cycle control: the cycle admits arbitrarily long reversal-free walks, unlike a finite tree.

This answers the existence question of PD6 for $\mathcal W$: there is no nonconstant agreeing pair, whatever the output set. It is an argument about all pairs, which one example could not give. The cause is visible: when the order reading collapses to $S_0$, the graph reading keeps everything it had, so a shared output can retain nothing.

**Constant-output control.** $a=b=0$ agrees on all of $\mathcal W$. It is invariant under every change T1 to T6 and says nothing about any $W$. Agreement and invariance alone are therefore no evidence. PD6 permits this pair but distinguishes it from the nonconstant agreement sought in #337.

### The promise of one outgoing edge

Write $S_k$ for the marked order with $k$ elements below the mark, each immediately below it and not comparable to one another.

**HS2, agreement on $\mathcal W_1$.**

1. $\kappa-1=\rho$ on $\mathcal W_1$, and the common value is not constant.
2. Every agreeing pair on $\mathcal W_1$ has a common value that is a function of $\kappa-1$.

*Argument.* Part 1: each edge at $h$ is either an arc into $h$ or an arc out of $h$, so $\kappa=\rho+{}$out on $\mathcal W$. The promise sets the last term to 1. HW8, HW5 and HW10 give 0, 1 and 2. Part 2: let $W\in\mathcal W_1$ have a mark of degree $d$. Keep the tree, ports and mark. Choose one edge at $h$ to point out, let the other $d-1$ point in, and direct every remaining edge away from $h$. The result $W'$ is in $\mathcal W_1$ with $R_G(W')=R_G(W)$. An element before $h$ other than a neighbor would need an arc directed toward $h$ that does not meet $h$, and there is none. So $R_S(W')=S_{d-1}$, and the common value at $W$ is $b(S_{d-1})$. ∎

**Is the equality supplied by the promise?** Yes. Part 1 uses nothing about walks, ports, reachability or covers beyond the meaning of the two counts. The subtracted 1 is the promised number itself: a promise of exactly $k$ outgoing edges would give $\kappa-k=\rho$ on those objects. For $k>1$ the expression $\kappa-k$ alone does not define a natural-valued function on all of $\mathcal T$, since a root can have degree one. The total function $\max(0,\kappa-k)$ has the required values on the promised class. Part 2 adds that nothing else is hiding behind the count, since no agreeing pair on $\mathcal W_1$ retains more than the degree of $h$.

*Scope note.* Part 2 is the argument of HS1 applied to the promised class. #339 asks whether the equality is supplied by the choice, and #340 must decide whether anything remains, so it is recorded here. It is not a search for another pair.

### Relaxing the promise

**HS3, one-sided promises leave only constants.** On the class with at most one outgoing edge at $h$, and on the class with at least one, every agreeing pair is constant.

*Argument.* At least one: orienting every edge away from $h$ stays in the class, because $h$ has degree at least 1. The argument of HS1 applies. At most one: for a tree with a mark of degree $d$, the orientation in HS2 and the one with all $d$ edges at $h$ pointing in are both allowed. The remaining edges again point away from $h$. The graph reading is the same and the order readings are $S_{d-1}$ and $S_d$, so $b(S_{d-1})=b(S_d)$, and this is the common value at every member of the class with that tree, those ports and that mark. For every $d\ge1$ a star centered at the mark supplies such a tree. Hence $b(S_0)=b(S_1)=b(S_2)=\cdots$, and the common value is constant. ∎

| Class | Smallest tested pair with equal $R_G$ and different $\rho$ | Nonconstant agreeing pair? |
| --- | --- | --- |
| Exactly one outgoing edge | None; $\rho=\kappa-1$ | Yes, and only functions of $\kappa-1$ |
| At most one | HW8 and HW9 (also HW5 and HW6) | No |
| At least one | HW5 and HW7 | No |
| No restriction | HW8 and HW9 | No |

So the promise matters as an exact number. A bound on one side is not enough.

### Hidden organization beyond direction erasure

| Pair, both in $\mathcal W_1$ | $R_G$ | $R_S$ | Outputs | $\sigma$ | Where the difference is lost |
| --- | --- | --- | --- | --- | --- |
| HW1 and HW2 | Equal | Equal | 1 and 1 | 2 and 1 | In the projection and the reading. Neither function ever receives it |
| HW1 and HW4 | Equal | **Different**: $a\prec h$ against $c\prec b\prec h$ | 1 and 1 | 2 and 1 | The marked pasts have different sizes (2 and 3), but $\rho$ counts just the one immediate predecessor in each |
| HW1 and HW5 | **Different** | Equal | 1 and 1 | 2 and 1 | The graph readings distinguish sizes 4 and 3 (PS3), but both roots have degree 2 |

Distinguishing two rows does not mean recovering $\sigma$ on the class. HW2 and HW4 also have different marked pasts, yet both have $\sigma=1$. HW1 and HW2 already rule out recovering $\sigma$ even from the two readings together.

HW1 and HW4 use the same tree and ports, with all three edges reversed. This is the comparison #339 asks for: a native reading changes and the candidate output does not. It is weaker than it may sound. Any output that is less detailed than its reading will agree on some different readings. This pair shows that $\rho$ is such an output. It does not show that the two descriptions share more than the count.

### Smallest tested failures

- For $\kappa=\rho$: HW8, two vertices.
- For $\kappa-1=\rho$ without the promise: HW9, two vertices.
- For recovering $\sigma$ from both readings together: HW11 and HW12, three vertices.

These are the smallest among the twelve witnesses. PD1 starts at $n=2$, so the first two have no smaller competitor by definition. No minimality is claimed for the third, and no enumeration was made.

### What this means for #340

The concern recorded in Phase X0 is confirmed for this pair. Of the four classes compared in HS3, only $\mathcal W_1$ admits nonconstant agreement. HS2 limits the information shared on this class, not the choice of formula. For instance, taking parity on both sides also gives nonconstant agreement but distinguishes fewer counts (HW8 and HW10 both give even values). #337 lists a tautology, and a comparison that adds nothing beyond forgetting direction or supplying a count, as reasons to stop. The hand controls point that way. Whether the stop condition is met is for the source audit and the maintainer's decision under #340.

**Falsifier for HS2(2).** An agreeing pair on all of $\mathcal W_1$ whose common value differs on two objects of the same root degree would refute part 2 even if the equality in part 1 still held.

**Would refute this phase:** one row of the witness table with a wrong relation or count; one $W\in\mathcal W_1$ with $\kappa-1\ne\rho$; or a nonconstant agreeing pair on $\mathcal W$ or on either relaxed class.

### Claims of Phase X1

| Claim | Class | Limit |
| --- | --- | --- |
| HS1, HS2 and HS3 | Derived from local definitions | The declared classes and unnamed readings only; elementary; no source searched |
| Each “Fails” in the implication table | Counterexample | The stated witnesses |
| The walk view and the marked past share a structure beyond the count | Not supported | HS2 excludes any further common output on $\mathcal W_1$ under PD6 |
| Any physical, causal or temporal reading | Not claimed | Outside this record |

### Answers to #339

| Item | Answer |
| --- | --- |
| Control 1, fixed graph and varied directions | [Same graph, different directions](#same-graph-different-directions-away-from-the-mark) |
| Control 2, both implications and the four controls | [Implications](#does-agreement-on-one-side-force-agreement-on-the-other), [Renaming, ports, mark and a different observable](#renaming-ports-mark-and-a-different-observable) |
| Control 3, unrestricted orientations first | HS1 and the constant-output control |
| Control 4, the promise, two or more degrees, relaxation | HS2 with degrees 1, 2 and 3; HS3 |
| Control 5, beyond direction erasure | [HW1 and HW4](#hidden-organization-beyond-direction-erasure) |
| Acceptance 1, witness table with assumptions, positive control, counterexamples | [Witnesses](#witnesses) with ports and class membership; the implication table |
| Acceptance 2, smallest tested failure and plain outcome | [Smallest tested failures](#smallest-tested-failures); constant-only and assumption-driven |
| Acceptance 3, failures kept, no search or sweep | The failed first comparison is kept. No other pair of descriptions was tried, no code was written and nothing was run |

### State after Phase X1

RCDS-011 stays **Planned** under **Revise/defer**, with the acyclicity candidate unselected. The RCDS-011 and RCDS-013 packets, the RCDS-013 dispositions and reviews #276 and #315 are unchanged. No target, activation, proof obligation, code, publication or outreach follows. Parent #337 and issues #340 to #342 stay open and need separate instruction.

## Phase X2: source audit and selection gate (issue #340)

**Date:** 2026-12-25. **Planning only; not independently reviewed.** The maintainer merged Phase X1 in [PR #344](https://github.com/cdcavell/RCDS/pull/344) and then instructed work on #340. PD1 to PD7, PS1 to PS4 and HS1 to HS3 are used as written at [eca350a](https://github.com/cdcavell/RCDS/blob/eca350a74f8b640ff79049aeb0fbb2a61660b94e/docs/rcds-011-expansion-preliminary-definitions.md). Above this section only a dated update note was added. New labels are QA (local audit statements).

**Result in brief.**

- **The promise is the agreement.** $\mathcal W_1$ is exactly the set of objects on which $\kappa-1=\rho$ ([QA1](#local-audit-statements)). Restricting to it and then observing the equality returns what was put in.
- **The general question is a known one.** The outputs that two readings can share are the functions of the finest common coarsening of the two partitions they induce (QA2). Aumann (1976) uses that partition and describes it by the same chains. HS1 and HS2 compute it for this pair: one class on $\mathcal W$, and one class per root degree on $\mathcal W_1$.
- **Neither full reading does any work.** Replacing the walk view by the degree alone, and the marked past by its count alone, leaves the same shared outputs (QA3). Ports, depth and the order beyond the immediate predecessors do not matter.
- No checked source states this exact comparison. That is an absence in the passages checked, not evidence of novelty.
- **Recommendation: C0, no suitable bounded target, for this expansion.** The maintainer has since [chosen C0](#maintainer-decision-c0-for-the-rcds-011-expansion-issue-340).

### Existing records checked first

Read at [e674aad](https://github.com/cdcavell/RCDS/tree/e674aad9d41959b9e1d0feec60715491231fcd6f), as in Phase X0.

| Record | What it already settles | Does it answer the narrow question? |
| --- | --- | --- |
| RCDS-011 Phases 1 to 3 | Root degree is [visible directly](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-011-preliminary-definitions.md?plain=1#L209) and was ruled out as a candidate property. The [reversal-free walk argument](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-011-preliminary-definitions.md?plain=1#L395-L402) is the same device as in PS3 | No. It has no orientation and no second signature. It does settle that $\kappa$ alone is not worth a target |
| RCDS-011 [Phase 5](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-011-preliminary-definitions.md?plain=1#L627) and [decision](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-011-preliminary-definitions.md?plain=1#L650-L659) | Revise/defer, with the acyclicity candidate unselected | No. Nothing here is a correction to that packet or a need for its quotient formula |
| RCDS-013 [D8](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-013-preliminary-definitions.md?plain=1#L53) and [Phase 0E (#297)](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-013-preliminary-definitions.md?plain=1#L777) | What a marked past shows about a structure and a step. A single past does not determine what lies outside it | No. Both sides there are orders. The loss of $\sigma$ on the order side is of the kind already recorded there |
| RCDS-006 P1 and P3, as compared in [RCDS-011 Phase 3](https://github.com/cdcavell/RCDS/blob/e674aad9d41959b9e1d0feec60715491231fcd6f/docs/rcds-011-preliminary-definitions.md?plain=1#L417) | What several observations separate **together** | No. That is the common refinement of two partitions. This question concerns their common coarsening |

*A naming hazard.* In [RCDS-006](rcds-006-preliminary-definitions.md), following Birkhoff, the *meet* of two partitions is their common **refinement**. Aumann calls the finest common **coarsening** the meet. The two conventions order partitions in opposite directions. This record avoids the word and says which one is meant.

### Source register for Phase X2

The search was limited to three routes with at most two primary texts each. All were consulted on 2026-12-25. *Direct* means that the drafting assistant read the text extracted from the PDF. *Tool-mediated* means that a fetching tool returned a summary with short quotations and the page itself was not seen.

| Route | Source and version | Checked here | Reading and limits |
| --- | --- | --- | --- |
| 1, views | Dereniowski, Kosowski and Pająk [@dereniowski2015views], [arXiv:1407.2511v2](https://arxiv.org/abs/1407.2511v2) | §1, pp. 1–2; §2, pp. 2–3: consecutive ports, truncated and infinite view, Claim 2.1 on paths and non-backtracking paths | Direct. The lower-bound construction in §3 was not audited. Not compared with the journal printing |
| 1, views | Hendrickx [@hendrickx2014views], [author copy](https://perso.uclouvain.be/julien.hendrickx/availablepublications/Hendrickx_depth_view_v2013.pdf) | §§I–II, Theorem 1 in §III, the paragraph on directed graphs in §III, §IV-A | Tool-mediated. The copy has no page numbers. Proofs not audited |
| 2, orientations | Propp [@propp2025orientations], [arXiv:math/0209005v9](https://arxiv.org/abs/math/0209005v9) | §1, pp. 2–4: accessibility, pushing down, circulation, Theorem 1; Example 19, p. 13 | Direct. Proofs not audited. Not compared with the journal printing |
| 2, orientations | Develin, Macauley and Reiner [@develin2016toric], [arXiv:1211.4247v1](https://arxiv.org/abs/1211.4247v1) | §1.1, pp. 1–2: posets, acyclic orientations, transitive closure, Hasse diagram; Definition 1.3, Theorem 1.4 and Example 1.5, p. 3 | Direct. Proofs not audited. Not compared with the journal printing |
| 3, common functions | Aumann [@aumann1976agreeing], [hosted copy](https://people.hec.edu/lovo/wp-content/uploads/sites/28/2019/03/Agreing-to-disagree.pdf) | pp. 1236–1237: partitions, footnote 6, common knowledge, *reachable*, the Proposition and its proof | Tool-mediated, from a scan with damaged symbols |
| 3, common functions | Csirmaz [@csirmaz2023gacskorner], [arXiv:2306.14718v2](https://arxiv.org/abs/2306.14718v2) | §I, p. 1, and the start of §II, p. 2: definition of Gács–Körner common information, the block-structure statement | Direct. Proof not audited. For the 1973 theorem it is a secondary source |

**Leads excluded from the audit.** Only the Razenshteyn abstract was partially screened. None of these leads supplies evidence here.

| Lead | State |
| --- | --- |
| P. Gács and J. Körner, “Common information is far less than mutual information” (1973) | No accessible copy was found. It is the original for the probabilistic route, which is not used here |
| O. Pretzel (1986), on reorienting graphs | Named by both sources of route 2 as the origin of the local move. Not opened |
| N. Norris, on the depth $n-1$ | Reported by both sources of route 1. Not opened. Still unchecked, as in the RCDS-011 packet |
| D. Angluin (1980); Boldi and Vigna on fibrations | Not opened. The budget of route 1 was used |
| I. Razenshteyn, “Common information revisited”, arXiv:1104.3207 | Downloaded; only the title and the opening of the abstract were seen. Outside the budget |

**Search record.** Web searches on: depth to which port-labeled views must be compared; lattice structure for orientations, pushing down and cover graphs; tree orientations as posets with a given cover graph; maximal common function of two random variables, and Gács and Körner (three queries); “Agreeing to disagree” with the meet of partitions; and one direct query for the comparison itself (common function of a rooted view and a marked past, in-degree and orientation). The last gave no relevant title. Search results were used to find sources, not as evidence. Bibliographic data were compared with Crossref, except for Csirmaz, for which only the preprint was found.

### Local audit statements

QA1 to QA3 are *derived from local definitions*. QA4 also uses a source statement. All are elementary, none is independently reviewed and no novelty is claimed.

**QA1, the promise is the agreement.** $\mathcal W_1=\{W\in\mathcal W:\kappa(R_G(W))-1=\rho(R_S(W))\}$.

*Argument.* $\kappa=\rho+{}$out on $\mathcal W$ (HS2). So $\kappa-1=\rho$ exactly when out${}=1$, which is PD2. ∎

*Consequence.* Every class on which $\kappa-1=\rho$ holds is contained in $\mathcal W_1$. The same step works for any two readings: choose functions $a$ and $b$, keep only the objects with $a=b$, and the agreement is then certain. An equality obtained in this way tests nothing.

**QA2, what two readings can share.** Let $\mathcal V\subseteq\mathcal W$ be nonempty. Write $W\approx W'$ when a finite chain of objects of $\mathcal V$ leads from $W$ to $W'$ in which neighbors have equal $R_G$ or equal $R_S$. A function $q:\mathcal V\to Z$ is the common value of an agreeing pair exactly when it is constant on the classes of $\approx$.

*Argument.* If $q=a\circ R_G=b\circ R_S$, then $q$ does not change along a step of a chain. Conversely, if $q$ is constant on the classes, equal $R_G$ forces equal $q$, so $q$ is a function of $R_G$ on the readings that occur, and it can be given any value in $Z$ elsewhere. The same holds for $R_S$. ∎

*Values for this pair.* On $\mathcal W$ there is one class (HS1). On $\mathcal W_1$ the classes are the sets of equal root degree: the argument of HS2(2) joins any two objects of equal degree by a chain, and $\kappa-1$ is constant on classes by HS2(1). So $\kappa-1$ already carries the most that can be shared on $\mathcal W_1$. There is no better output left to look for.

**QA3, the full readings are not needed.** Let $G$ be any map on $\mathcal W_1$ that is a function of $R_G$ and determines $\kappa$, and let $P$ be any map on $\mathcal W_1$ that is a function of $R_S$ and determines $\rho$. Then $G$ and $P$ have the same common values as $R_G$ and $R_S$, namely the functions of $\kappa-1$.

*Argument.* A common value of $G$ and $P$ is one of $R_G$ and $R_S$ by composition, so HS2(2) applies. Conversely, a function of $\kappa-1$ is computed from $G$, and it equals the same function of $\rho$, which is computed from $P$. ∎

*Consequence.* The extreme choice $G=\kappa$, $P=\rho$ is allowed: two numbers and no graph or order. So is any cut of the walk view that keeps the number of children of the root, and so is the walk view with its port numbers erased.

**QA4, a move from the literature removes everything.** A *flip* at a vertex turns a source into a sink by reversing all its edges. Let $b:\mathcal P\to Z$ be such that $b\circ R_S$ is unchanged by every flip on $\mathcal W$. Then $b\circ R_S$ is constant on $\mathcal W$.

*Argument.* By Example 1.5 of Develin, Macauley and Reiner, any two orientations of a tree are connected by flips. So $b(R_S(W))$ equals its value when all edges point away from $h$, which is $b(S_0)$. ∎ The source's statement was read and not re-proved.

### Source-to-claim crosswalk

**S** marks what a source states and **L** marks local reasoning.

| Local claim | Closest checked passage (S) | Relation (L) | Gap | Novelty risk |
| --- | --- | --- | --- | --- |
| PS1, PS2: an oriented tree gives an order whose covers are its edges | Develin et al., p. 2: transitive closure and the unique smallest graph, the Hasse diagram. Example 1.5, p. 3: a tree has $2^{n-1}$ acyclic orientations “and induced partial orders” | Same objects. PS1 is implicit there | That the tree itself is the Hasse diagram is not stated in the passages checked | Very high: standard |
| PS3: on trees the walk view determines the tree | Dereniowski et al., Claim 2.1, p. 3: views to a depth agree exactly when paths match, and non-backtracking paths suffice | PS3 applies this to trees, where those paths are the simple paths | The statement for trees was not found in the passages checked | Very high |
| PS4(1): $2^{n-1}$ orientations share one undirected tree | The same count in Example 1.5; Propp, Example 19, p. 13, gives $2^n$ for a tree with $n$ edges | The same count | None | Known |
| Finite depth against the complete view | Hendrickx, end of §II (Norris bound); Dereniowski et al., p. 1: depth $n-1$ suffices for two vertices of **one** graph with $n$ vertices | Does not conflict with the X1 example of equal cuts, which compares two graphs of different size with no size bound | None needed: by QA3 depth does not affect the output | Not applicable |
| Effect of ports | Hendrickx, §III: for strongly connected directed graphs, the stated bounds depend on how port assignments relate to the direction used to build views (Fig. 2) | The present walk view has no directed edges. PC5 already excludes ports that encode direction | None needed: by QA3 ports do not affect the output | Not applicable |
| HS1, HS2(2), QA2: shared outputs are constant on chains | Aumann, p. 1237: the finest common coarsening of two partitions, whose members are found by chains of cells that alternate and overlap | The same partition, applied to the two readings. Only the partition is used | Aumann does not state the factorization for functions in the passages checked. It is one line | Very high |
| HS2(1), QA1: degree is arcs in plus arcs out | None sought | The meaning of the words | None | Not a result |
| HW1 and HW2: equal readings, different $\sigma$ | None found | Follows from what the two maps discard | None needed | High: an exercise |

**Deterministic, probabilistic and causal claims.** PD6 asks for equality on every object. It involves no probability.

- Aumann's Proposition concerns equal *posterior probabilities* under a common prior and common knowledge. None of these is declared here, so the Proposition is not used. Agreement here is not agreement between observers.
- Csirmaz, p. 1, reports from Gács and Körner that the common information of two random variables is zero unless their joint probability matrix has a block structure. The blocks resemble the classes of QA2. No distribution is declared on $\mathcal W$, so no such quantity is defined here and nothing is inferred from it.
- No source in route 2 reads an orientation as causation, and neither does this record.

### Decision test

#340 asks whether a proposed output varies, factors through each reading, and survives a class of changes stated without reference to the output. The changes below are stated as operations on the tree, the ports, the arcs and the mark.

| Change, stated without the output | Stays in $\mathcal W_1$? | $\kappa-1$ and $\rho$ | Comment |
| --- | --- | --- | --- |
| Renaming (T1) | Yes | Both unchanged | Required of any output |
| Port permutation (T4) | Yes | Both unchanged | The counts never read port numbers |
| Reversing edges that do not meet $h$ | Yes | Both unchanged | The counts read only the edges at $h$, and these are untouched |
| Exchanging the directions of the outgoing edge at $h$ and one incoming edge | Yes | Both unchanged | $R_S$ can change. The numbers in and out are kept by the wording of the change |
| Reversing one edge at $h$ | No | They separate | HW8 becomes HW9: 0 and 1 |
| A flip | Not in general | They can separate | The flip at $h$ in HW8 also gives HW9. By QA4 no varying order-side output survives all flips on $\mathcal W$ |
| Moving the mark (T6) | Not in general | Values can change, and they can separate | X1 control, mark moved to $c$ |

**Result on $\mathcal W$:** fails at the first step, since only constants are shared. **Result on $\mathcal W_1$:** the output varies, factors through each reading, and survives the first four changes. Survival has a plain reason: the first and second change only names or port numbers, the third avoids the edges at $h$, and the fourth keeps the two numbers by its own wording. Survival also does not imply agreement. The number of vertices $n$ survives the same four changes, and no function of $R_S$ equals it (HW1 and HW5).

| Comparison asked for in #340 | Finding |
| --- | --- |
| A constant | On $\mathcal W$ nothing more than a constant is shared. On $\mathcal W_1$ the output does vary, so it is not a constant |
| The definition of degree | $\kappa$ is the degree of $h$ by definition, and it is visible at the root |
| A supplied orientation count | $\rho$ is the degree minus the number of outgoing arcs. The promise supplies that number. This is the whole content |
| A property copied into the pairing | Attaching a nonconstant tag, such as $\sigma$, to both readings also gives a varying agreement by construction. By QA1 the promise plays a similar part: it admits exactly the objects on which the equality holds |

**Strongest failed converse.** *Equal complete readings on both sides imply isomorphic marked orders, or at least equal $\sigma$.* This assumes the most that the two decoders could ever supply, and it still fails, already on three vertices (HW11 and HW12). Since outputs are functions of the readings, the weaker assumption of equal outputs fails with it.

### Findings and unresolved gaps

| Kind | Content |
| --- | --- |
| Source results | Definitions of views and their depth bounds; the tree example and flips; the finest common coarsening and its chains |
| Local arguments | QA1 to QA3, with HS1 to HS3 and PS1 to PS4. QA4 combines a source statement with a local step |
| Unresolved | Whether the exact pair of a walk view and a marked past appears in print. Originals by Gács and Körner, Pretzel, Norris and Angluin unread. Two sources read only through a tool. No source proof audited |

These gaps are not material to the recommendation. It rests on QA1 to QA3, which use only local definitions, and finding the pair in print would strengthen it. Defer is therefore not recommended on grounds of evidence.

### Recommendation of Phase X2

**C0: no suitable bounded target for this expansion.** This is a judgement about the pair, classes and sources considered. It is not a proof that no target exists.

| Stop condition of #340 | Finding |
| --- | --- |
| Only a counting identity remains | **Met** (HS2(1), QA1) |
| Only an access restriction remains | **Met** for $\sigma$: it is hidden because both maps discard the data that fix it |
| Only a relabeling remains | Not the reason. Renaming plays no part in the equality |
| Only a known restatement remains | **Met** for the general form (QA2), subject to the tool-mediated reading of Aumann |
| Material evidence gap, which would mean defer | Not met |

| Alternative | Assessment |
| --- | --- |
| Revise/defer | Reasonable if the maintainer wants to keep the question open for another pair of descriptions. Nothing tested here suggests one, and proposing one is outside #340 |
| Select one candidate | Not recommended, and none is offered. The only precise statements left are $\kappa-1=\rho$ on $\mathcal W_1$, which QA1 shows to be its own hypothesis, and QA2, which is a general fact about two maps and says nothing about graphs or orders |

**An answer to #337 in plain words.** Yes, two descriptions can support the same varying consequence while the direction of edges elsewhere differs. In this pilot that happens only because the number of outgoing edges was fixed in advance, and what they share is a count. The count tells us how many edges point into the root. If the root has just one edge, the promise forces it to point out. Even both readings together can leave other directions unknown. In HW11 and HW12 the edge between $b$ and $c$ points opposite ways, so the root can reach two other vertices in one case and only one in the other.

**What would justify reopening.** These are suggestions of the drafting assistant: a pair of descriptions and a class, stated without reference to the outputs, on which the classes of QA2 are finer than any supplied count; or a checked source that treats such a pair. Either would be a new question needing the maintainer's instruction.

**Would refute this phase:** an object in $\mathcal W_1$ with $\kappa-1\ne\rho$, or one outside it with equality (QA1); an agreeing pair that is not constant on a class of $\approx$ (QA2); an agreeing pair on $\mathcal W_1$ that needs more than $\kappa-1$ (QA3); two orientations of one tree not connected by flips (QA4); or a cited passage that does not say what the crosswalk reports.

### Gate and decision requested

The maintainer was asked to choose C0, Revise/defer, or to name a target. The answer is recorded [separately](#maintainer-decision-c0-for-the-rcds-011-expansion-issue-340).

| Requirement of #340 | Where |
| --- | --- |
| Existing records checked first | [Existing records](#existing-records-checked-first) |
| Three routes, at most two texts each; queries, versions, dates, locators, inaccessible leads | [Source register](#source-register-for-phase-x2) |
| Decision test, four comparisons, strongest failed converse | [Decision test](#decision-test) |
| Acceptance 1, crosswalk, novelty risk, sources apart from local arguments and gaps | [Crosswalk](#source-to-claim-crosswalk), [Findings and gaps](#findings-and-unresolved-gaps) |
| Acceptance 2, one recommendation | [Recommendation](#recommendation-of-phase-x2) |
| Acceptance 3, stop conditions, no substitute candidate | The stop-condition table |
| Acceptance 4, maintainer's decision kept separate | [Maintainer decision](#maintainer-decision-c0-for-the-rcds-011-expansion-issue-340) |

No target is selected, nothing is activated, and no proof obligation, code or computation is created. #341 applies only after a selection and a separate activation. #342 needs its own instruction. RCDS-011 stays **Planned** under **Revise/defer**, with the acyclicity candidate unselected. The RCDS-011 and RCDS-013 packets, the RCDS-013 dispositions and reviews #276 and #315 are unchanged.

## Maintainer decision: C0 for the RCDS-011 expansion (issue #340)

**Date:** 2026-12-25. After the audit, the maintainer was offered C0, Revise/defer and naming a target, and chose **C0: no suitable bounded target**. No reason was stated, and none is supplied here.

| Item | State |
| --- | --- |
| The expansion proposed in [#337](https://github.com/cdcavell/RCDS/issues/337) | No target selected. It goes to closeout under its own gate |
| PD1 to PD7, PS1 to PS4, HS1 to HS3 and QA1 to QA4 | Local planning definitions and arguments; not independently reviewed and not accepted results |
| [#341](https://github.com/cdcavell/RCDS/issues/341) | Inapplicable, because it needs a selected target. Whether to close it is the maintainer's choice |
| [#342](https://github.com/cdcavell/RCDS/issues/342) | Not started. It needs separate instruction |
| RCDS-011 | Unchanged: Planned, under Revise/defer, not independently reviewed. The acyclicity candidate stays unselected and review [#276](https://github.com/cdcavell/RCDS/issues/276) stays open |
| RCDS-013 | Unchanged, with its own separate C0 for its expansion. Review [#315](https://github.com/cdcavell/RCDS/issues/315) stays open |

C0 applies to the pair, classes and sources considered here. It does not show that no target exists. Reopening needs the maintainer's instruction; the [reopening conditions](#recommendation-of-phase-x2) above are suggestions of the drafting assistant.

## Phase X4: closeout of the expansion (issues #341 and #342)

**Date:** 2026-12-25. **Planning only; not independently reviewed.** The maintainer merged Phase X2 in [PR #345](https://github.com/cdcavell/RCDS/pull/345) and then instructed work on [#341](https://github.com/cdcavell/RCDS/issues/341) and [#342](https://github.com/cdcavell/RCDS/issues/342) together. This section is a dated supplement in the expansion record. It is separate from the [Phases 0–5 packet](rcds-011-planning-review-packet.md) pinned for review #276. It adds no definition, argument, witness, source check or computation. Above this section only a dated update note was added.

**Result in brief.**

- **#341 is inapplicable.** It needs a selected target and a separate activation. C0 supplied neither. The instruction to work on it names no target and is not read as an activation or as a reversal of C0.
- **#342 is answered here.** The planning acceptance items of #337 are met, with the limits stated in the [table](#acceptance-items-of-337). None is recorded as unmet or bypassed.
- **The outcome is negative.** The promise fixes the outgoing count at one. Every shared answer then depends only on the incoming count, which varies with the degree of the marked vertex.
- **Proposed outcome:** the expansion ends at C0. The maintainer has since [accepted this closeout](#maintainer-decision-closeout-of-the-rcds-011-expansion-issue-342).

### Short answer in plain language

Take a tree whose edges all have a direction, and mark one vertex. One reader sees the shape of the tree from the mark but no directions. The other sees only what leads into the mark. We asked whether both could work out the same changing quantity on their own while the directions elsewhere differ.

Without further information they cannot: only an answer that never changes is common to both. If both are told in advance that exactly one edge leaves the mark, they can: the number of edges at the mark, minus one, is the number of edges coming in. That is counting, and the advance information supplies the missing number. Even then, both readers together can miss which way an edge further out points.

### Evidence commits

| Phase | Merged evidence | Reviewed in |
| --- | --- | --- |
| Pin for the existing RCDS-006, RCDS-011 and RCDS-013 records | [e674aad](https://github.com/cdcavell/RCDS/tree/e674aad9d41959b9e1d0feec60715491231fcd6f) | – |
| X0, #338 | [bc8b2ca](https://github.com/cdcavell/RCDS/blob/bc8b2ca235510e20b70c98684192ae2efb29429b/docs/rcds-011-expansion-preliminary-definitions.md) | [PR #343](https://github.com/cdcavell/RCDS/pull/343) |
| X1, #339 | [eca350a](https://github.com/cdcavell/RCDS/blob/eca350a74f8b640ff79049aeb0fbb2a61660b94e/docs/rcds-011-expansion-preliminary-definitions.md) | [PR #344](https://github.com/cdcavell/RCDS/pull/344) |
| X2 and the C0 decision, #340 | [5fbf82e](https://github.com/cdcavell/RCDS/blob/5fbf82e905ef551da883ca11ae1f3a1f22d325f0/docs/rcds-011-expansion-preliminary-definitions.md) | [PR #345](https://github.com/cdcavell/RCDS/pull/345) |
| X3, #341 | None. Not carried out | – |

*Reviewed in* means AI-assisted review and the maintainer's merge. It is not independent review. A comparison of these commits showed that each later phase only added lines to this file. The RCDS-011 packet, its review packet, the RCDS-013 packet and the RCDS-013 expansion record are identical at e674aad and 5fbf82e.

### Issue #341: inapplicable

#341 says that without a selected target and a separate activation it is to be marked deferred or inapplicable. #337 says that a negative decision at #340 skips it. *Inapplicable* is used rather than *deferred*, because no target is waiting for it.

Phases X1 and X2 touched some of its questions as controls. That does not carry out #341.

| Question of #341 | What the planning record already contains | What was not done |
| --- | --- | --- |
| Allowed maps, fixed before the outputs are examined | T1 to T6 were [declared in X0](#transformations-and-the-side-they-act-on) before any test of agreement. Only the renamings T1 to T3 were required to preserve outputs | No admissible class of partial transformations was selected. Identity, inverses, composition and closure were not analyzed. The two narrower changes in the [X2 decision test](#decision-test) were written after the counts were known |
| Agreement, preservation and reflection tested separately | HS1 to HS3 for agreement, the decision test for preservation, the [implication table](#does-agreement-on-one-side-force-agreement-on-the-other) for the failed converses | No proposition about a transformation class was stated or tested |
| Coarsest and finest shared distinctions, maximality | QA2 and HS2(2) for this pair | No independent review and no further claim of completeness |
| Changes invisible to an observer, or only to the summary | [HW1 with HW2, and HW1 with HW4](#hidden-organization-beyond-direction-erasure) | No systematic classification |

### What each description reads and what it misses

| Question of #342 | Answer | Evidence |
| --- | --- | --- |
| What the walk view reads | The whole undirected tree with its ports and the mark, but no direction | PS3, PS4(1) |
| What the marked past reads | The elements at or before the mark and their order, but no ports, and nothing about an edge between two elements outside that past | PS4(2) |
| What survives renaming | Both readings and every output | T1 to T3 |
| What survives a port permutation | Both counts and the order reading. The walk view can change | T4, X1 control |
| What survives reversing edges that do not meet the mark | Both counts and the walk view. In HW1 and HW2 the order reading is unchanged too | HW1 and HW2, decision test |
| What survives in the one pair with all edges reversed | The walk view and both counts. The order reading changes | HW1 and HW4 |
| What does not survive | Reversing one edge at the mark breaks the equality and leaves the promised class | HW8 and HW9 |
| What can differ inside | The number of strict successors of the mark, even when both complete readings are equal | HW1 and HW2; HW11 and HW12 |
| What came from the chosen pairing | One object was built to give both readings, with a common mark. Neither decoder receives that object | PD1, PD3, [access inventory](#provenance-and-access-inventory) |
| What came from the labels | Nothing in the agreement. Names are not read and the counts do not use port numbers. A property that needed a name, “$h$ reaches $c$”, was a type failure | T1, T4, [access check](#access-check) |
| What came from the supplied restriction | The equality itself. $\mathcal W_1$ is exactly the set where $\kappa-1=\rho$ | HS2(1), QA1 |

**Strongest counterexample.** HW11, $h\to b\to c$, and HW12, $h\to b\leftarrow c$. Both have exactly one edge leaving $h$, the same complete walk view and the same marked past. The mark has two strict successors in the first and one in the second. No output computed from these readings, separately or together, can tell them apart.

**Simplest reason the approach might fail.** The restriction that makes the agreement true is the agreement (QA1). One can always choose two functions, keep the objects on which they agree, and then observe agreement. The test then tests nothing.

### Three separate findings about the agreement

| Question | Finding |
| --- | --- |
| Is it nonconstant? | On all oriented trees, no: only constants are shared (HS1). With exactly one outgoing edge promised, yes: the values 0, 1 and 2 occur (HW8, HW5, HW10). With either of the two weaker promises tested (at most one or at least one outgoing edge), only constants are shared (HS3) |
| Is it only a definition or a count? | Yes. Degree is arcs in plus arcs out, and the promise sets arcs out to 1. Two plain counts in place of the full readings share the same outputs (QA3) |
| Does it bear on comparisons outside the pilot? | It gives no evidence about any other pair of descriptions. Two general remarks carry over because they concern any two maps: shared outputs are the functions constant on the chains of QA2, and an agreement secured by keeping only the agreeing objects is empty (QA1). Both are elementary, and the first is a known kind of statement |

No shared physical mechanism is inferred. Pairing the readings on one object alone gives only constant agreement (HS1). The promise supplies the link between the counts (QA1).

### Acceptance items of #337

*Met* means that the planning document contains what was asked. It does not mean that an argument has been independently checked.

| Item | Status | Evidence and limits |
| --- | --- | --- |
| 1a. One typed pair, observable and hidden property | **Met** | PD1 to PD7. The observable and hidden property were declared before any test |
| 1b. Fixed transformation class | **Met for planning, with a limit** | T1 to T6 were fixed in X0, and T1 to T3 are the class under which invariance is required. A class for a preservation result was never selected. That belonged to #341. Reading this item as met is the drafting assistant's judgement |
| 1c. Side-information ledger and hand controls | **Met** | [Access inventory](#provenance-and-access-inventory); PC1 to PC5 and HW1 to HW12 |
| 2. Bounded, versioned source comparison with exact checked locators, overlap, gaps and failure cases | **Met, with limits** | [Register](#source-register-for-phase-x2) and [crosswalk](#source-to-claim-crosswalk). Six texts on three routes. Hendrickx and Aumann were read only through a fetching tool, and the Hendrickx copy has no page numbers. Originals by Gács and Körner, Pretzel, Norris and Angluin were not read. No source proof was audited |
| 3a. Agreement of outputs | **Met** | HS1 to HS3, QA2 |
| 3b. Preservation under transformations | **Met for planning** | [X1 controls](#renaming-ports-mark-and-a-different-observable) and the decision test. The systematic analysis was conditional in #341 |
| 3c. Reflection of structure | **Met**, with a negative answer | Implication table: equal outputs do not force equal readings, and equal readings do not force isomorphic marked orders |
| 3d. Identification of hidden relations | **Met**, with a negative answer | HW11 and HW12 |
| 3e. Whether a nonconstant comparison survives | **Met** | Of the classes tested in HS1 to HS3, only the exact promise permits nonconstant agreement. All shared outputs there are functions of the incoming count (HS2, QA3) |
| 4. Dated disposition with limitations; each conditional task completed or explicitly set aside | **Met** | [C0, 2026-12-25](#maintainer-decision-c0-for-the-rcds-011-expansion-issue-340); #341 is recorded above as inapplicable. No prerequisite was waived |
| 5. Claims classified, conventions and AI assistance disclosed, no novelty or physical inference | **Met** | Claim tables of [X0](#claims-and-classification) and [X1](#claims-of-phase-x1), the crosswalk and findings of X2, and [Revision and attribution](#revision-and-attribution) |

| Kind | Content |
| --- | --- |
| Completed | X0 to X2, the C0 decision, and this closeout |
| Conditional and never authorized | The analysis in #341; activation; a proof obligation; any code or finite specimen |
| Genuinely unmet criteria | None found. The limits above are limits of evidence, not waived criteria |

### Reconciliation with the earlier decisions

| Earlier item | State after this closeout |
| --- | --- |
| [Revise/defer for RCDS-011](rcds-011-preliminary-definitions.md#maintainer-decision-revise-and-defer-issue-269) | Unchanged. The expansion has its own C0 and does not turn Revise/defer into C0. It offers no correction to the identifiability argument and no need for the quotient formula. PS3 uses a similar device on trees and is not a review of that argument |
| Acyclicity candidate | Retained, unselected and unactivated. Every object in $\mathcal W$ is acyclic, so the expansion gives no evidence about it |
| Review [#276](https://github.com/cdcavell/RCDS/issues/276) | Open. Its scope is Phases 0 to 5 at its own pin. The expansion is not part of it |
| RCDS-013 Revise/defer, and the separate C0 for its expansion | Unchanged. 013-D8 was used as written, in the unnamed form already declared there |
| Review [#315](https://github.com/cdcavell/RCDS/issues/315) | Open, with its original scope |

No earlier result is revised here.

### Conditional future work

None is planned or recommended. If the maintainer later wants to return to this question, the [reopening conditions](#recommendation-of-phase-x2) of Phase X2 apply as suggestions. Reading the unread originals could improve the attribution of QA2 and QA4 and would not by itself change C0. Independent review of this record would need its own instruction. No code, publication or review is presumed.

### Proposed outcome and decision requested

**Proposed by the drafting assistant:** accept this closeout with C0 unchanged, record #341 as inapplicable, and treat the planning of #337 as complete with a negative result. This would establish no mathematical result.

**For the maintainer to decide:** whether to accept the closeout, and whether to close #341, #342 and the parent #337. The answer is recorded [separately](#maintainer-decision-closeout-of-the-rcds-011-expansion-issue-342).

| Requirement of #342 | Where |
| --- | --- |
| Evidence commits, plain answer, acceptance table | [Evidence commits](#evidence-commits), [Short answer](#short-answer-in-plain-language), [Acceptance items](#acceptance-items-of-337) |
| What each reads, survives, differs and was supplied; strongest counterexample; reason for failure | [What each description reads](#what-each-description-reads-and-what-it-misses) |
| Nonconstant, count, bearing outside the pilot | [Three separate findings](#three-separate-findings-about-the-agreement) |
| Reconciliation; future work conditional | [Reconciliation](#reconciliation-with-the-earlier-decisions), [Conditional future work](#conditional-future-work) |
| Proposal kept apart from the decision | This subsection and the [maintainer decision](#maintainer-decision-closeout-of-the-rcds-011-expansion-issue-342) |

RCDS-011 stays **Planned** under **Revise/defer** and is not independently reviewed. There is no activation, code, site, preprint or laboratory presentation, release, outreach or new review gate.

## Maintainer decision: closeout of the RCDS-011 expansion (issue #342)

**Date:** 2026-12-25. After the closeout was drafted in [PR #346](https://github.com/cdcavell/RCDS/pull/346), the maintainer was offered three options: accept it and close #341, #342 and #337; accept it and close only #341 and #342; or have #341 carried out as planning only first. The maintainer chose **“Accept, close #341, #342 and #337”**. No reason was stated, and none is supplied here.

| Item | State once PR #346 is merged |
| --- | --- |
| [#341](https://github.com/cdcavell/RCDS/issues/341) | Closed as inapplicable. Its analysis was not carried out |
| [#342](https://github.com/cdcavell/RCDS/issues/342) | Closed. The closeout is accepted |
| [#337](https://github.com/cdcavell/RCDS/issues/337) | Closed as completed planning with a negative result. C0 is unchanged |
| RCDS-011 | Unchanged: Planned, under Revise/defer, not independently reviewed. The acyclicity candidate stays unselected |
| Reviews [#276](https://github.com/cdcavell/RCDS/issues/276) and [#315](https://github.com/cdcavell/RCDS/issues/315) | Open, with their original scopes |

Acceptance closes the planning. It is not independent review, does not make any local argument an accepted result and authorizes no further work.

## Revision and attribution

2026-12-25 — Phase X0 drafted with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request under #338. The issue text it answers was drafted by OpenAI Codex at the maintainer's request. The locators were read at the pin. The arguments were worked by hand by the drafting assistant. No source was opened and no computation was run. This is not independent human review.

2026-12-25 — After a review comment prepared with Microsoft Copilot on PR #343, the reason why $\kappa-1$ is defined on all of $\mathcal T$ was stated from 011-D1 and 011-D4. Clarified with AI assistance (Anthropic Claude). No definition changed.

2026-12-25 — OpenAI Codex assisted with PR review. This supersedes the [initial comparison of successor count and named reachability](https://github.com/cdcavell/RCDS/blob/9d3bd9481de8d51132cd882895fce1c2c77270e7/docs/rcds-011-expansion-preliminary-definitions.md) and the unqualified statement about the outgoing port. Clarified the fixed-carrier boundary of Y1, comparison across sizes and the information supplied by the promise. No change to PD1–PD7 or the disposition.

2026-12-25 — Phase X1 drafted with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request under #339, whose text OpenAI Codex drafted at the maintainer's request. Added HW1 to HW12, HS1 to HS3, the control tables and the update note at the top. No X0 definition, statement or control was changed. The controls were worked by hand by the drafting assistant. No source was opened and no computation was run. This is not independent human review.

2026-12-25 — OpenAI Codex assisted with PR review. This clarification supersedes the [initial X1 uniqueness wording](https://github.com/cdcavell/RCDS/blob/eb85da2b59315e6f466a50969ab89814148dc495/docs/rcds-011-expansion-preliminary-definitions.md). It distinguishes the common information from the choice of output, records the domain limit for subtraction and clarifies what the contrasting readings distinguish. The X0 definitions and X1 witness values are unchanged.

2026-12-25 — Phase X2 drafted with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request under #340, whose text OpenAI Codex drafted at the maintainer's request. Added the source audit, QA1 to QA4, the decision test, a recommendation and the update note at the top. Four sources were read by the assistant in extracted text and two through a fetching tool, as marked in the register. No earlier definition, statement or witness was changed and no computation was run. This is not independent human review.

2026-12-25 — The maintainer's choice of C0 was recorded with AI assistance (Anthropic Claude). The audit's findings and recommendation are unchanged.

2026-12-25 — OpenAI Codex reviewed Phase X2 and corrected the explanation of what the count reveals, the tag condition and the source register. The revised Hendrickx crosswalk distinguishes the Norris bound from Theorem 1 and limits the port claim to the bounds discussed in §III. The recommendation and maintainer decision are unchanged.

2026-12-25 — Phase X4 closeout drafted with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request under #341 and #342, whose texts OpenAI Codex drafted at the maintainer's request. Added the closeout section and the update note at the top. No earlier definition, statement, witness, source entry or decision was changed. No source was opened and no computation was run. This is not independent human review.

2026-12-25 — The maintainer's acceptance of the closeout was recorded with AI assistance (Anthropic Claude). The findings and the proposed outcome are unchanged.

2026-12-25 — OpenAI Codex corrected the X4 summary to distinguish the fixed outgoing count from the varying incoming count and limited the comparison to the classes examined in HS1 to HS3. The decision is unchanged.

**Review status:** not yet reviewed by the maintainer; not independently reviewed.
