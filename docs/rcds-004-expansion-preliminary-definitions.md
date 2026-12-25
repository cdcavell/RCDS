# RCDS-004 expansion — What causal order can and cannot fix

**Phase R0 planning record — 2026-12-25.** Parent [#349](https://github.com/cdcavell/RCDS/issues/349); this phase [#350](https://github.com/cdcavell/RCDS/issues/350). The maintainer instructed this phase on 2026-12-25. **Not independently reviewed.** This is a planning record beside the [RCDS-004 investigation record](investigations/RCDS-004.md), not part of it, and not a mathematical finding.

**Outcome in brief.**

- The vocabulary, the six input levels of #350 and an empty property map are fixed below. No reconstruction theorem is used, and no verdict is entered.
- **Stop condition met and reported.** Of the seven properties in #349, only causal precedence is fully typed on a bare order. The others need a spacetime on the other side of the comparison. No structure was added to the order to avoid this. The properties are typed on the spacetime, the order is treated as a reading of it, and “this order comes from a spacetime” is listed as a supplied input.
- “The given map is a conformal isometry” **cannot be typed for a finite order**. The map is defined on finitely many events only. A finite question must ask whether it extends, or compare the host spacetimes.
- A bare count adds nothing to a complete finite order, which already contains it.
- “A volume for every region” hides an input: somebody must say which sets are regions.

No target is selected, nothing is activated, and #351 to #354 are not authorized.

**What stays unchanged.** The RCDS-004 record, its [review packet](rcds-004-review-packet.md), obligations E1–E6, the bridge of issue #185 and review [#187](https://github.com/cdcavell/RCDS/issues/187). RCDS-004 stays Active and open for independent review.

**Labels.** Phases R0 to R4 are issues #350 to #354. New labels are RD (definitions), RL (input levels), RH (hidden inputs), RS (local statements), RT (typing checks) and RQ (lookups). RL1 is not lookup L1 of the RCDS-004 record.

**Phase R1 update, 2026-12-25.** The [source audit for #351](#phase-r1-source-audit-of-the-order-theorems-issue-351) reads the order theorems at their sources and fills in the continuum, order-alone part of the property map. In dimension 4, and for past and future distinguishing spacetimes, the complete order fixes the conformal structure. For strongly causal spacetimes this holds in every dimension from 3 up. #352 to #354 are not authorized.

**Phase R2 update, 2026-12-25.** The [counterexamples for #352](#phase-r2-counterexamples-to-what-order-fixes-issue-352) display pairs of spacetimes with the same order and different geometry. Duration, volume and metric are underdetermined by the complete order. Duration and metric stay so when the total volume is added. In dimension 2 conformal structure is underdetermined too, and under one-sided distinction so is topology. These concern complete orders. Separately, a finite order alone excludes no dimension, by a provisional construction of hosts that are not globally hyperbolic. The arguments are local and not independently reviewed. #353 and #354 are not authorized.

**Phase R3 update, 2026-12-25.** The [volume and counting phase for #353](#phase-r3-what-volume-and-counting-add-issue-353) climbs the access ledger. For strongly causal spacetimes the order together with the volume of every diamond fixes the metric, in dimension 2 as well. A finite count, a total volume, finitely many durations, one finite sample or finitely many sample sizes do not. The finite part of the property map is filled in: a finite order alone fixes only precedence. The levels that succeed do so because they supply the missing volume in some form, and this is reported under the stop condition. The local arguments are not independently reviewed. #354 is not authorized.

**Phase R4 update, 2026-12-25.** The [synthesis and target test for #354](#phase-r4-synthesis-target-test-and-closeout-issue-354) completes the property map and tests the one lead of #354. The textbook objection to that lead holds, so it is not proposed as a target. The drafting assistant recommended Revise/defer. The maintainer instead [selected RB5](#maintainer-decision-on-354) as the sole bounded target, **without activating it**. Qualified independent human review and further literature verification are required before activation. RB6 stays provisional and unselected.

**Closing review, 2026-12-25.** The [closing review of #349](#closing-review-of-parent-issue-349) checks the parent issue against its five acceptance items. All are met, two of them with limits. RB5 stays selected and not activated, and its two requirements stay open after #349 closes.

## Question and limits

**Question, from #349.** Given only the causal order of events, which geometric properties are uniquely determined, which only up to a stated equivalence, which need more information, and which stay undetermined?

**This phase** fixes the types needed to ask that, and answers none of it.

**Evidence boundary.** Repository records are read at commit [c28da75](https://github.com/cdcavell/RCDS/tree/c28da75dc055923b0b2da36c9bc600bb4aa7476b), the pin used in #349. One external source was opened: Minguzzi and Sánchez, arXiv:gr-qc/0609119v3 [@minguzzi2008causalhierarchy], already pinned by RCDS-004, in a copy with the recorded SHA-256 `0f8f2f6897c913f870f9a2c4b1a39c44881f7b9f5fde24e1e142298bae96bfe7`. It was used for definitions and for how one relation is obtained from the other. Its reconstruction statements are listed as leads for R1, not used. No other source was opened for this phase, no search was made and no computation was run.

**Standing of RCDS-004 arguments.** E1–E6 are provisional. Where one is mentioned below it is named, and it keeps that status.

## Sourced definitions and their locators

Pages are printed pages of arXiv v3. “Confirmed” means that the maintainer confirmed the locator for RCDS-004 on 2026-12-19. “New” means that the drafting assistant read it in extracted text for this phase and the maintainer has not confirmed it.

| Item | Locator | Status |
| --- | --- | --- |
| Spacetime: connected, time-oriented Lorentzian manifold of dimension at least 2 | Definitions 2.1 and 2.5, pp. 3, 5 | Confirmed |
| Pointwise conformal metrics: $g^*=e^{2u}g$. Conformal spacetimes: a diffeomorphism matches metrics up to such a factor and matches time orientation | §2.2, p. 6 | New |
| Conformal structure: the class of a spacetime under that relation | Definition 2.8, p. 6 | New |
| Chronological $\ll$, strict causal $<$, causal $\le$ and horismotic $\to$ relations. $E^+=J^+\setminus I^+$ | §2.3, p. 7 | Confirmed for the first three; $\to$ new |
| Relations obtained from one another | Definition 2.22, p. 12 | New |
| Time separation $d$; $d(p,q)>0$ if and only if $p\ll q$ | Definition 2.23, p. 12; Proposition 2.24(1), p. 13 | Definition confirmed; proposition new |
| Causal spacetime | Definition 3.7, p. 21 | Confirmed |
| Future, past and two-sided distinguishing | Lemma 3.10, p. 22; Definition 3.11, p. 23 | New |
| Alexandrov topology, with base $I^+(p)\cap I^-(q)$ | Definition 3.25, p. 27 | New |
| Causally continuous | Definition 3.59, p. 40 | New |

The definitions of partial order, local finiteness and causal set are those of Bombelli et al. (1987), p. 522, as fixed in the [RCDS-004 record](https://github.com/cdcavell/RCDS/blob/c28da75dc055923b0b2da36c9bc600bb4aa7476b/docs/investigations/RCDS-004.md#definitions-and-assumptions).

## Definitions

### Three carriers

**RD1, finite order.** A finite set $C$ with a reflexive, transitive, antisymmetric relation $\preceq$. Nothing else. It is not assumed to come from a spacetime, or from only one.

**RD2, causal set.** A partial order in which every set $A(x,y)=\{z:x\preceq z\preceq y\}$ is finite. Every finite order is a causal set in this sense. The converse fails, for example for the integers.

**RD3, continuum order.** For a causal spacetime $X=(M,g)$ with its time orientation, the set of **all** events with the full relation $\le$. After the order is read off, the event set has no topology, coordinates, smooth structure or dimension unless one is supplied. This class is wider than the classes used by the reconstruction theorems, which add conditions (RH3).

**RS1. A continuum order is never a causal set.** Take a future-directed timelike curve through any event, with nonzero velocity. A short piece $\gamma:[0,1]\to M$ of it is injective. Every $\gamma(s)$ satisfies $\gamma(0)\le\gamma(s)\le\gamma(1)$, so $A(\gamma(0),\gamma(1))$ is infinite. RD2 and RD3 therefore have no common member. A statement about one is not a special case of a statement about the other.

### Relations

**RD4, the relation used.** Unless a line says otherwise, *order* means the reflexive causal relation $\le$. This keeps conventions [C-1 to C-3](https://github.com/cdcavell/RCDS/blob/c28da75dc055923b0b2da36c9bc600bb4aa7476b/docs/investigations/RCDS-004.md#definitions-and-assumptions) as they are:

| Relation | Reflexive? | RCDS-004 convention | Remark |
| --- | --- | --- | --- |
| Causal $\le$ ($J^+$) | Yes | C-1 writes the induced order $\preceq_F$. C-2 puts $q$ in $J^-(q)$ | The letter of 1987 writes this relation as $<$ |
| Strict causal $<$ | No, in a causal spacetime | C-1 writes it $<_M$ | In a causal spacetime it is $\le$ with equal pairs removed. This is **not** $\ll$ |
| Chronological $\ll$ ($I^+$) | No, in a causal spacetime | Not used by K1 | Needs a timelike curve. A pair joined only by a light ray is in $\le$ but not in $\ll$ |

C-3 reads the 1987 setting as *causal spacetime*, and that comparison stays open there. RD3 uses Definition 3.7 directly and does not depend on it.

**Passing from one relation to the other**

| Step | What the source supplies | Use here |
| --- | --- | --- |
| $\ll$ to $\le$ | Put $x$ below $y$ if $I^+(y)\subseteq I^+(x)$ and $I^-(x)\subseteq I^-(y)$ (Definition 2.22). This equals $\le$ in causally simple spacetimes (Theorem 3.69, p. 42) | Causal simplicity is an extra input. Not claimed for a weaker class |
| $\le$ to $\ll$ | Obtain $\to$ from $\le$ (Definition 2.22, item 3), then remove it. This gives $\to$ in causal spacetimes (Theorem 3.9, pp. 21–22) | **Not settled here.** The definition says “total linear order” but glosses it as a topological space isomorphic to $[0,1]$, and the printed proof uses that. Whether order alone is enough is lookup RQ2 |
| Either one, on finitely many events | Nothing | Fails in both directions, by RS2 |

**RS2. On finite sets neither relation gives the other.** Use $1+1$ Minkowski space with events $(t,x)$. By the coordinate condition (lookup [L1](https://github.com/cdcavell/RCDS/blob/c28da75dc055923b0b2da36c9bc600bb4aa7476b/docs/investigations/RCDS-004.md#l1-the-coordinate-condition-in-minkowski-space) of the record, and its strict form for $\ll$ from the same source passage):

- $\{(0,0),(1,1)\}$ and $\{(0,0),(1,0)\}$ are both two-element chains for $\le$. The first pair is not related by $\ll$ and the second is.
- $\{(0,0),(1,1)\}$ and $\{(0,0),(0,1)\}$ both have an empty relation $\ll$. The first is a chain for $\le$ and the second is not.

### Equivalences

Each row compares two objects. The choice about time orientation is a local convention.

| Label | Equivalence | Map | Time orientation |
| --- | --- | --- | --- |
| RD5 | Order isomorphism | Bijection $h$ with $x\le y$ if and only if $h(x)\le h(y)$. *Chronological isomorphism* is the same with $\ll$ | Direction is preserved. Reversing time gives an order *anti*-isomorphism, which is not allowed |
| RD6 | Homeomorphism | Bijection, continuous in both directions, between event sets that each have a topology | No time-orientation condition in RD6 |
| RD7 | Conformal isometry | Diffeomorphism $\Phi$ with $\Phi^*g'=e^{2u}g$ | Preserved, as in the source |
| RD8 | Isometry | RD7 with $u=0$ | Preserved. **Choice.** The [E5(iii)](https://github.com/cdcavell/RCDS/blob/c28da75dc055923b0b2da36c9bc600bb4aa7476b/docs/investigations/RCDS-004.md#e5-controls) argument allows isometries that reverse time, which makes its non-isometry claim stronger |
| — | Approximate isometry | **Name only.** No definition is adopted | — |

Consequence of the choice in RD7 and RD8: two spacetimes that differ only by reversing time may count as different. An example used to show that something is undetermined must therefore also be checked with time-reversing maps allowed, so that it does not rest on this convention alone.

### What “recover” means

**RD9, reading and class.** A question fixes a class $\mathcal K$ of objects, a reading $R$ that each object gives, a property $P$ and an equivalence $\sim$ for that property. For the continuum, an object is a spacetime $X$ in RD3 and $R(X)=(M,\le)$ up to RD5. For the finite question, an object is a pair $(X,F)$ with $F\subseteq M$ finite and nonempty, and $R(X,F)=(F,\preceq_F)$ up to RD5.

For a given-map question, keep the actual event sets and relations as representatives of the readings. Quantify over all isomorphisms between those representatives. An abstract isomorphism class alone has no specified correspondence between events.

**RD10, three claims.** In the continuum case, with $\sim$ given by a kind of map such as RD7:

| Claim | Quantifiers | Says |
| --- | --- | --- |
| **Given map** | For all $X,X'$ in $\mathcal K$ and **every** order isomorphism $h$ from $R(X)$ to $R(X')$: $h$ itself is a map of that kind | Uniqueness, through this map |
| **Existence** | For all $X,X'$ in $\mathcal K$: if **some** order isomorphism exists, then **some** map of that kind exists, possibly a different one | Uniqueness only |
| **Procedure** | There is a rule $D$, stated using only the reading, that sends isomorphic readings to equivalent results, with $D(R(X))\sim P(X)$ for all $X$ in $\mathcal K$ | Construction |

**RS3. Relations between the claims.** Given map implies existence: if the readings are isomorphic, take $h$. Procedure implies existence, for the property it returns: isomorphic readings give equivalent results. Existence implies neither by this argument. It does make “the class of any spacetime in $\mathcal K$ with this order” a well-defined function, but that function searches among spacetimes. It is not a construction from the order. For a number such as dimension, ask whether isomorphic readings force equal values. There is no separate map condition on the number.

**RD11, verdicts.** For one property, reading, class, equivalence and claim:

- **recoverable**: the claim holds with $\sim$ replaced by equality, carried along the order isomorphism;
- **recoverable up to a stated equivalence**: it holds with $\sim$, which must be named;
- **recoverable with named extra information**: it holds for a richer reading (RL1 to RL5), which must be named;
- **underdetermined**: two objects in $\mathcal K$ have isomorphic readings but inequivalent values. Both objects must be shown;
- **given map refuted**: exhibit an isomorphism of readings that fails the required property. This alone does not show underdetermination. A different map might work;
- **open**: the claim remains unsettled. This is the default.

**RS4. Assumptions are information.** Fix the property, comparison and claim. Here *enriching* means that forgetting the extra data recovers the original reading, and each allowed map restricts to the same map on that reading. A procedure can ignore the extra data. Shrinking $\mathcal K$, or enriching the reading, keeps a positive verdict and may destroy an underdetermined one: fewer pairs remain to be compared, because an isomorphism of the richer reading is also one of the poorer reading. Enlarging $\mathcal K$ keeps an underdetermined verdict and may destroy a positive one. So a verdict without its class is not a verdict, and each condition on the class is recorded as something supplied.

## Access ledger

*Decoder* means whoever must answer from the reading alone. RL1 to RL4 retain RL0. A map must preserve the order in both directions and match the supplied data, including marked pairs and their values. For measures it must match the region families and their measures. RL5 distinguishes several experiments.

| Level | Decoder receives | Decoder does not receive | What must be declared |
| --- | --- | --- | --- |
| **RL0**, order alone | A set with $\le$, up to order isomorphism, and the direction of the order | Names, coordinates, topology, smooth structure, dimension, $\ll$ as a second relation, or any number. Not that the order comes from a spacetime | Which relation; whether all events or only some are listed; the class $\mathcal K$ |
| **RL1**, plus a count | The number of listed events | A density, or any link between number and volume | For a complete finite order this **adds nothing** (RS5). For a continuum order the event set is infinite. A count matters only for a sample placed inside something else, and then that placement is a further input |
| **RL2**, plus total volume | One number, $\mathrm{vol}_g(M)$ | Volume of any part, or where volume sits | That the volume is finite, and the unit |
| **RL3**, plus volume on regions | **RL3a:** a measure on a stated family of sets. **RL3b:** only the number $\mathrm{vol}_g(I^+(p)\cap I^-(q))$ for each pair | Curve lengths and durations | RL3a: declare the measurable sets. A supplied Borel family need not identify the generating topology. RL3b: specify the event pairs indexing the numbers. The decoder need not receive the regions or chronology. Using causal rather than chronological diamonds would require a separate justification |
| **RL4**, plus durations between chosen events | The value $d(p,q)$ for a finite list of pairs | Durations for other pairs | How the events are pointed to: marks on events are an input. If **all** pairs are given, $\ll$ is already contained in $d$ (Proposition 2.24(1)), so this is no longer “order plus a little” |
| **RL5**, sampling | **RL5a:** a sampled finite order plus its sampling assumptions. **RL5b:** the exact distribution of sampled orders at stated sizes. Specify whether it accompanies RL0 or replaces it | The host spacetime, and which event is which, unless labels are kept | Rule for drawing points; density; finite total volume if volume is normalized to 1, in which case the total itself is lost; whether sample labels are kept; one size or every size |

For RL5b compare distributions for equality on the declared outcomes at each stated size. A law alone supplies no particular realization or correspondence of host events. RD10's given-map claim then has no event map to test. RS4 does not apply to replacing a reading by a law. Likewise, a single sample in RL5a does not retain the full continuum order.

**RS5. Counting adds nothing to a complete finite order.** An order isomorphism is a bijection, so isomorphic finite orders have equally many elements. The count is a function of RL0. Interpreting the count as volume requires a separate assumption. A supplied sampling density alone does not make one random count an exact volume measurement. In the 1987 letter “volume is number” is a [postulate](https://github.com/cdcavell/RCDS/blob/c28da75dc055923b0b2da36c9bc600bb4aa7476b/docs/rcds-004-preliminary-definitions.md#what-the-letter-says-by-item).

### Hidden inputs

A later claim is checked against every row. An input that is used but not declared stops the claim.

| Label | Hidden input | Question that exposes it |
| --- | --- | --- |
| RH1 | Dimension | Is a number of dimensions fixed, are the two dimensions assumed equal, or is a minimum such as 3 assumed? These are three different inputs |
| RH2 | Smoothness or regularity of the map | Is the order isomorphism assumed continuous or a diffeomorphism, or is that concluded? |
| RH3 | Causality condition | Which one, exactly, and on one spacetime or both? One-sided and two-sided distinguishing differ |
| RH4 | “Comes from a spacetime” | Would the claim make sense for an arbitrary order? This promise is bridge premise B4 |
| RH5 | Density | Where does a count turn into a volume? |
| RH6 | Point labels, marks or sample order | Could the decoder still answer after the events are renamed? |
| RH7 | Completeness | Are all events listed, or a sample? Is the complete relation given? |
| RH8 | Choice of relation | Is $\ll$ used when only $\le$ was given, or the reverse? |
| RH9 | Direction of time | Is the order given with its direction, or only up to reversal? |
| RH10 | Family of regions | Who says which sets have a volume? |
| RH11 | Finite volume and units | Is the total finite? Is a scale supplied? |
| RH12 | Which comparison | For a finite order: are the host spacetimes compared, or the placed events too? (RD12) |

**Example of RH2.** Proposition 3.13, p. 24, of the source concludes that conformal structures agree, but it *assumes* that the first spacetime is distinguishing and that the map preserving and reflecting causal order is a diffeomorphism. That is a weaker statement than one that starts from a bare bijection. It is not used here and is passed to R1.

## Typing the seven properties

| Property | On a bare order | On a spacetime | Continuum comparison | Finite comparison |
| --- | --- | --- | --- | --- |
| Causal precedence | Yes: it is the order | $\le$ | Equality along $h$ | Equality along $h$ |
| Light-cone structure | Only the sets of events above and below an event | Cones in each tangent space. Compared here through the conformal structure, RD7. This is a choice; Lemma 2.7, p. 6 (New), links lightlike vectors to conformal metrics in dimension above 2 | RD7 | Host only |
| Topology | A family of subsets can be *defined* from an order. That it is the spacetime's topology cannot be stated | Manifold topology of $M$ | RD6 | Host only. The topology that $F$ inherits is always discrete, so it says nothing |
| Dimension | No | $\dim M$ | Equal numbers | Host only |
| Duration | No | $d$ on pairs of events | $d'(h(p),h(q))=d(p,q)$ | Same, on pairs in $F$ |
| Volume | No | $\mathrm{vol}_g$ on regions, or its total | Equal values on matching regions, or equal totals. These are two properties | Host only, unless regions are defined from $F$ |
| Full metric geometry | No | $g$ | RD8 | Host, or placed events (RD12) |

**RD12, two finite comparisons.** For pairs $(X,F)$ and $(X',F')$: the *host* comparison asks for $X\sim X'$ and ignores $F$; the *placed* comparison asks for a map $\Phi:M\to M'$ of the stated kind with $\Phi(F)=F'$, and may also ask that $\Phi$ extend a given $h$. A placed isometry gives a host isometry. The converse fails if E5(iii) holds: its two sets lie in the **same** spacetime, but no isometry carries one onto the other. So E5(iii) bears on the placed comparison and on duration. It says nothing about two different spacetimes.

### Typing checks

| Label | Attempt | Result |
| --- | --- | --- |
| RT1 | Ask for the duration, volume, dimension or metric *of* a bare order | **Type failure.** No such value exists until a spacetime is supplied. Asked of the spacetime instead, with RH4 declared |
| RT2 | Ask whether an order isomorphism $h:F\to F'$ of finite orders *is* a conformal isometry | **Type failure.** $h$ is not defined on $M$. Replaced by the two questions of RD12, which are different questions |
| RT3 | Ask for the light cones in tangent spaces from the order | **Type failure on the order alone.** Tangent spaces need a smooth structure |
| RT4 | “A volume for every region”, with nothing else | **Incomplete.** RL3a and RL3b must be told apart (RH10) |
| RT5 | “An explicit procedure” | **Only partly typed.** RD10 asks that the rule use only the reading. How explicit it must be is not made precise, because that would need a choice of formal language. A later claim must display its rule |
| RT6 | Treat order dimension, a notion of order theory, as spacetime dimension | **Not allowed.** The names are similar, no link is assumed, and no definition is adopted |
| RT7 | Apply a continuum theorem to a finite order, or the reverse | **Not allowed.** The readings are different (RS1) and so are the objects (RD9) |

**Report under the stop condition.** #350 asks to stop and report if a property cannot be typed without adding structure to the order. RT1 to RT3 are that case. They are kept as failures. Typing the properties on the spacetime does not repair them: it changes the question from “what is in this order?” to “what do all spacetimes in this class with this order share?”. That is the question #349 asks about spacetimes, but the promise RH4 is now visible as an input. Whether that is acceptable for R1 is for the maintainer to decide.

## Property map

Empty on purpose. Every verdict is **open**. R1 and R2 fill the continuum table and R3 the finite one. *Origin* will use the four sources of information in #349: the order itself, a mathematical assumption, measurement or sampling, or not recoverable. A filled row also needs its claim (RD10), exact hypotheses and a locator or local argument.

**Continuum: all events of a spacetime, reading RL0** (superseded on 2026-12-25 by the [Phase R1 table](#property-map-continuum-order-alone); kept as recorded)

| Property | Compared by | Verdict | Claim and hypotheses | Origin | Evidence |
| --- | --- | --- | --- | --- | --- |
| Causal precedence | Equality along $h$ | Open | — | — | — |
| Light-cone structure | RD7 | Open | — | — | — |
| Topology | RD6 | Open | — | — | — |
| Dimension | Equal numbers | Open | — | — | — |
| Duration | Equality of $d$ | Open | — | — | — |
| Volume | On regions; total | Open | — | — | — |
| Full metric geometry | RD8 | Open | — | — | — |

**Finite: the induced order on finitely many events, reading RL0** (superseded on 2026-12-25 by the [Phase R3 table](#property-map-finite-orders); kept as recorded)

| Property | Compared by | Verdict | Claim and hypotheses | Origin | Evidence |
| --- | --- | --- | --- | --- | --- |
| Causal precedence | Equality along $h$ | Open | — | — | — |
| Light-cone structure | Host, RD7 | Open | — | — | — |
| Topology | Host, RD6 | Open | — | — | — |
| Dimension | Host | Open | — | — | — |
| Duration | Pairs in $F$ | Open | — | — | — |
| Volume | Host total, or regions defined from $F$ | Open | — | — | — |
| Full metric geometry | Host; placed (RD12) | Open | — | — | — |

Causal precedence is the reading itself. Any verdict there holds by definition and must be labeled that way, not counted as a recovery.

## Links to earlier records

**Bridge premises.** The [checklist B1–B5](https://github.com/cdcavell/RCDS/blob/c28da75dc055923b0b2da36c9bc600bb4aa7476b/docs/rcds-004-preliminary-definitions.md#bridge-premises-checklist) is reused, not changed.

| Premise | Here |
| --- | --- |
| B1, relation to order | RD1 to RD4 |
| B2, order to causal order | By construction only: the order is read off a spacetime. No criterion is offered that makes an arbitrary order causal |
| B3, causal order to discrete structure | RD2. Not applicable to RD3, by RS1 |
| B4, comparison with a spacetime | Spacetime, map, equivalence and uniqueness claim are RD3, RD5 to RD8 and RD10. The promise RH4 belongs here |
| B5, physical claim | Not crossed |

**Reconstruction is not emergence.** RCDS-010 [Phase 0C, comparison A1 (b)](https://github.com/cdcavell/RCDS/blob/c28da75dc055923b0b2da36c9bc600bb4aa7476b/docs/rcds-010-preliminary-definitions.md?plain=1#L441) and its [circularity check](https://github.com/cdcavell/RCDS/blob/c28da75dc055923b0b2da36c9bc600bb4aa7476b/docs/rcds-010-preliminary-definitions.md?plain=1#L517) record that a conformal structure recovered from an order read off that same structure is a reconstruction. RD9 has exactly that form, so no positive verdict in this map can show that geometry emerges from order.

## Local choices

| Choice | What depends on it |
| --- | --- |
| *Order* means $\le$, not $\ll$ (RD4) | Every verdict. Results stated for $\ll$ need a passing step first |
| Continuum class starts at *causal* (RD3) | Antisymmetry of $\le$. Each theorem will shrink this class |
| Maps preserve time direction (RD5, RD7, RD8) | Whether a spacetime and its time reverse count as different |
| The reading is unlabeled (RD9) | Labels become an input (RH6). With labels, a sampled order says more |
| *Recoverable* means carried along the order isomorphism (RD11) | Separates it from “up to an equivalence” |
| Finite objects are pairs $(X,F)$ (RD9, RD12) | Which finite questions can be asked at all |
| RL3 split into a measure and diamond volumes; RL5 into one sample and a full law | How much each level supplies. R3 must say which it uses |

## Lookups for R1

Not filled in from memory. If a source uses a different definition, the difference is recorded and not smoothed over.

| Label | Lookup |
| --- | --- |
| RQ1 | *Isometry*, *homeomorphism* and *conformal isometry* as each core source uses them, including smoothness and time orientation. RD6 and RD8 are local wording |
| RQ2 | Does a bijection that preserves and reflects $\le$ also preserve and reflect $\ll$, and under which condition? Compare Theorem 3.9 with its topological gloss against the result credited to Levichev (1987) in #351 |
| RQ3 | The definition of *spacetime* in each core source, especially dimension. #351 notes that both 1976–1977 papers fix dimension 4, while the source used here allows 2 or more |
| RQ4 | Which form of distinguishing each theorem uses, matched to Lemma 3.10 |
| RQ5 | The volume measure $\mathrm{vol}_g$ of a spacetime that need not be orientable, and the family of sets it is defined on. Do the diamond volumes RL3b determine it, and under which condition? |
| RQ6 | *Volume-preserving*, *random order matrix*, *future chronocomplete* and the sampling law, as defined in Braun's preprint |
| RQ7 | A definition of approximate isometry and of the causal-set *Hauptvermutung*, only to cite them as open problems |
| RQ8 | Two leads in the source used here: Proposition 3.13, p. 24 (order, with a diffeomorphism assumed) and Theorem 3.34, p. 30 (all time separations, equal dimension, one spacetime strongly causal). Neither proof was checked |
| RQ9 | An apparent mismatch in that source: p. 12 announces Theorem 3.24 for *distinguishing* spacetimes, but the theorem on p. 27 is stated for *strongly causal* ones. Nothing here uses it |
| RQ10 | Maintainer confirmation of the locators marked New above, and of those cited in RQ8 and RQ9 and in the table on passing between relations |

## Claims and classification

| Claim | Class | Limit |
| --- | --- | --- |
| RS1 | Unclassified: source pending (R1, #351) | Uses the source's curve and relation definitions. Expected to be standard |
| RS2 | Counterexamples to “one relation gives the other on finite sets” | Conditional on L1, which is provisional |
| RS3, RS4, RS5 | Derived from local definitions | Elementary; they unfold RD5 and RD9 to RD11 |
| RT1 to RT7 | Typing decisions | Not theorems. They depend on the local choices above |
| Any reconstruction theorem | **Not claimed** | Belongs to R1 |

The arguments were worked by hand by the drafting assistant and are not independently reviewed. No novelty is claimed.

## Acceptance items of #350

| Item | Answer |
| --- | --- |
| Typed table of carriers, relations, maps, equivalences and quantifiers | [Definitions](#definitions) and [Typing the seven properties](#typing-the-seven-properties) |
| Access ledger complete enough to spot a hidden input | [Access ledger](#access-ledger), RL0 to RL5 and RH1 to RH12. Completeness is a judgment, not a proof. A later claim may expose a new row |
| Local conventions marked as choices, with what depends on them | [Local choices](#local-choices) |
| Unsourced definitions listed as lookups | [Lookups for R1](#lookups-for-r1) |
| Stop and report if a property cannot be typed without adding structure | **Reported:** RT1 to RT3 and the [report](#typing-checks) |

## State after this phase

The definitions are proposed for the maintainer's review. #351 depends on their being accepted for planning and is not started. Parent #349 and #351 to #354 stay open and need separate instruction. No code, laboratory, preprint, release or outreach follows from this record.

## Phase R1: source audit of the order theorems (issue #351)

**Planning only; not independently reviewed.** Dated 2026-12-25. The maintainer instructed this phase after #350 was merged and closed. It reads the sources named in [#351](https://github.com/cdcavell/RCDS/issues/351), records what they state and fills in the *order alone, continuum* part of the property map. Finite orders, counting and volume measures belong to #352 and #353.

**Result in brief.**

- **The core theorem was read at its source.** For two past and future distinguishing spacetimes of dimension 4, every bijection that preserves the chronological relation both ways is a smooth conformal isometry (Malament, Theorem 2, p. 1401). The conclusion is about the given map.
- **The 1976 paper does not contain that theorem.** Hawking, King and McCarthy treat homeomorphisms of one spacetime to itself in a topology of their own. Malament uses their Theorem 5 as a step.
- **The step from $\le$ to $\ll$ is settled where it is needed.** A rule stated only in terms of $\le$ gives $\ll$ in every future or past distinguishing spacetime (RA1). This answers RQ2 for that class. It stays open for spacetimes that are only causal.
- **Dimension is an output, not an input,** when both spacetimes are future distinguishing, or both past distinguishing.
- **Other dimensions.** The papers of 1976 and 1977 define spacetime as four-dimensional. Hawking's essay of 1966, published in 2014 and supplied by the maintainer during this phase, states the key step and gives an argument for every dimension from 3 up, for strongly causal spacetimes (A8, Lemma 19).
- **A smaller gap remains.** For spacetimes that are past and future distinguishing but **not** strongly causal, no proof was read for dimension 3 or for 5 and above (RQ11).
- **A procedure implies uniqueness up to the chosen equivalence (RS3).** Uniqueness alone supplies no explicit construction. An explicit rule was found for topology in strongly causal spacetimes. No source read gives a rule that builds the conformal metric from the order.
- Duration, volume and the full metric need **not** be preserved by an order isomorphism. That refutes the claim about the given map. A pair of spacetimes that proves underdetermination is left to R2.

Everything positive here is published work. No novelty is claimed.

### Sources read

All were opened on 2026-12-25. *Followed* means that the drafting assistant went through the printed steps and noticed no gap, taking cited results as given. It is not an independent proof check.

| Label | Source and copy | Read | Proofs |
| --- | --- | --- | --- |
| A1 | Hawking, King and McCarthy (1976) [@hawking1976topology]. Publisher scan supplied by the maintainer, 8 pages, SHA-256 `04a565281c45e9c6ea8e7da3f2a47b919bd2aad4183f52e0256a1c9b5863efe8` | Whole paper, on page images | Propositions 5.3 to 6.1 and Theorems 5 and 6 followed; the rest read only |
| A2 | Malament (1977) [@malament1977topology]. Publisher scan supplied by the maintainer, 6 pages, SHA-256 `a49cac778e4f7e024879defe1ef8499fbecb093f102aeff8dab2ddd711a0a038` | Whole paper, on page images | Lemmas 1 to 3 and the example on p. 1402 followed. The proof of Theorem 1 (§5) was read, not verified |
| A3 | Parrikar and Surya (2011) [@parrikar2011causal], arXiv v2, SHA-256 `16d856ebca7870badab4a8b13ed60eb330f8cba2033d785f8c76bd0cb9b8da0c` | §§1 to 4, in extracted text | Claims 7, 12, 16 and 17 and Proposition 4 followed. §4 read only |
| A4 | Braun (2026) [@braun2026reconstruction], arXiv v1, SHA-256 `5c6fbb7b50b256a761bb75d71c62e38912936d23e07771c62d4afbe8fb9d2423` | §§1, 2, 3.1 to 3.3 and Remark 3.10, in extracted text | Not needed for this phase. Theorems 1.3 and 1.4 are passed to R3 |
| A5 | Surya (2019) [@surya2019causalset], arXiv v2, SHA-256 `6258f2820fa9f443de72cb1185acaeba03664a70203a47cdd6d404af9e382f52` | pp. 8–9 only, in extracted text | Secondary review; none given |
| A6 | Minguzzi and Sánchez (2008) [@minguzzi2008causalhierarchy], arXiv v3, the copy pinned in R0 | §§2.2, 2.4 and 3.3 to 3.6, in extracted text | Theorem 3.9 followed |
| A7 | Minguzzi (2019) [@minguzzi2019causality], [publisher PDF via CERN](https://s3.cern.ch/inspire-prod-files-7/7a575d682fd15aaad8463a778fac1609), SHA-256 `0fe164b293c9697d6f1dd24ae329d7e7087b5655b910b53ab3425eb96ee9588d` | Definition 4.54, Theorem 4.55 and Remark 4.56, p. 126. Dimension note, p. 127, and Theorems 4.60–4.64, p. 128, checked for RQ11 in extracted text | Statements checked by OpenAI Codex on 2026-12-25. Claude then read pp. 37 and 125–129 in the copy supplied by the maintainer (same SHA-256) and followed the proof of Theorem 4.55. Theorems 4.60 to 4.66 are stated there without proof |
| A8 | Hawking (2014) [@hawking2014singularities], a reprint of the Adams Prize essay of 1966. Publisher PDF supplied by the maintainer on 2026-12-25, 91 pages, SHA-256 `292e568fa61236277d6019a3605839ece4bfff2b6a57326ceb3d832a73a5d515`. Pages are those printed in this file, 1 to 91; the journal pages are 413–503 | §5.3, opening definitions, and the passage on strong causality, pp. 63–65, in extracted text; pp. 64–65 also on page images | Lemma 19 followed. Its comparisons with Minkowski space are asserted there, not calculated |

**Versions of A4.** arXiv lists only v1. Crossref records a published form: *Classical and Quantum Gravity* 43 (2026) 045015, DOI [10.1088/1361-6382/ae456c](https://doi.org/10.1088/1361-6382/ae456c). It was not read, so differences from v1 are unknown.

**Not read.**

- **Vyas and Akolia (1984)**, *Gen. Relativ. Gravit.* 16, 1045–1051. A7 credits to it part of RA2 (RQ13).
- **Levichev (1987)**: *Dokl. Akad. Nauk SSSR* 293(6), 1301–1305, in Russian. The English translation is cited by A3 as *Sov. Math. Dokl.* 35, 452. It is no longer needed, because A3 prints its own argument (Claim 16).
- **Kronheimer and Penrose (1967)**: not needed by a core source for this phase.

### Notation differs between sources

The word *causal* and the sign $<$ change meaning. Reading one paper with another paper's notation gives a wrong statement.

| Source | Chronological $\ll$ | Causal $\le$ | Name for a map that preserves $\ll$ both ways |
| --- | --- | --- | --- |
| A1, p. 175 | $<$ | $\le$ | None; “preserve chronological relations” |
| A2, pp. 1399, 1401 | $\ll$ | $<$, and it contains equal pairs | **Causal isomorphism** |
| A3, pp. 2, 4 | $\prec\prec$ | $\prec$, reflexive | Chronological bijection. *Causal bijection* there preserves $\prec$ |
| A4, pp. 7, 9 | $\ll$ | $\le$ | Chronological isomorphism |
| A7, pp. 126, 128 | $\ll$, or the set $I$ | $\le$, or the set $J$ | Chronological bijection. A *causal* bijection there preserves $\le$ |
| A8, §5.3 | $\ll$ | $<$, and it contains equal pairs | None. “Preserve causal relationships” covers $\ll$ and $\to$, since the proof uses both |

So Malament's “causal structure” is $\ll$, not the relation $\le$ of RD4. Using his theorem for an order isomorphism (RD5) needs the passing step RA1.

### Source-to-claim table

*Proves* means that the source prints a proof. *Cites* means that it states the result and points elsewhere.

| Statement | Locator | Hypotheses | Conclusion | Status in the source |
| --- | --- | --- | --- | --- |
| Null-geodesic theorem | A1, Theorem 5, p. 180 | Dimension 4 (p. 175); homeomorphism of $M$ **to itself** taking null geodesic curves to null geodesic curves | It is a $C^\infty$ diffeomorphism | Proves, crediting unpublished work of Hawking |
| Path topology determines conformal structure | A1, Theorems 6 and 7, p. 180 | Dimension 4; strongly causal (assumed from Proposition 6.1, p. 179); path-topology homeomorphism of $M$ to itself | It is a smooth conformal diffeomorphism, and these maps form the conformal group | Proves |
| Hawking's theorem for two spacetimes | A2, §3, p. 1400, and note 4, p. 1404 | Dimension 4 (p. 1399); homeomorphism $M\to M'$; it and its inverse preserve future-directed continuous null geodesics | **That map** is a smooth conformal isometry | Cites A1. Note 4 says that A1 has a different formulation but “the argument carries over intact” |
| Timelike curves determine topology | A2, Theorem 1, p. 1401 | Dimension 4; any two spacetimes; bijection preserving future-directed continuous timelike curves both ways | That map is a homeomorphism, hence a smooth conformal isometry | Proves the first part (§5) |
| **Order determines conformal structure** | A2, Theorem 2, p. 1401 | Dimension 4; both past and future distinguishing; bijection with $p\ll q$ if and only if $f(p)\ll f(q)$ | **That map** is a homeomorphism, hence a smooth conformal isometry | Proves through Lemma 3 and Theorem 1; the second part uses Hawking's theorem |
| Two-sided distinction cannot be weakened to one side | A2, p. 1402 and Fig. 1 | A two-dimensional future distinguishing spacetime that is not past distinguishing | A discontinuous causal isomorphism of the spacetime onto itself | Displays the example in dimension 2 “to simplify matters” |
| Topology from $\ll$ | A2, p. 1400; A1, 2.7, p. 176; A6, Theorem 3.27, p. 28 | Strongly causal | The Alexandrov topology is the manifold topology, and conversely | A6 allows dimension 2 or more. Proof not checked |
| $\le$ determines $\ll$ | A3, Claim 16, p. 9 | Two spacetimes, both future distinguishing or both past distinguishing; bijection preserving $\le$ both ways | It preserves $\ll$ both ways | Proves. Credits Levichev for the two-sided case |
| Conformal isometry for dimension $n>2$ | A3, Theorem 2, p. 2 | Both past and future distinguishing; same $n>2$; a causal bijection exists | The spacetimes are conformally isometric. Worded as **existence** | Cites |
| Dimension is preserved | A3, Proposition 4, p. 3; proof p. 10 | Both future, or both past, distinguishing; a causal bijection exists. No lower bound above 2 and no equal dimension assumed | Equal dimensions | Proves |
| The two combined | A3, Corollary 18, p. 10 | Both past and future distinguishing; dimensions greater than 2 | Equal dimensions, and conformally isometric | Derives from the two rows above |
| Conformal isometry for dimension at least 3 | A4, Theorem 1.1, p. 2; Theorem 2.13, p. 9 | Both distinguishing; same dimension, at least 3 (convention, p. 2); chronological isomorphism | **That map** is a smooth conformal isometry | Cites A1 and A2 |
| The same, in a review | A5, Theorem 1, p. 9 | Both past and future distinguishing; same $d>2$; a chronological bijection exists | Conformally isometric. Worded as existence | Cites |
| A weaker relative | A6, Proposition 3.13, p. 24 | First spacetime distinguishing; the map is **already a diffeomorphism**; preserves $\le$ both ways | Second is distinguishing, and the conformal structures agree | Proves. Continuity and smoothness are assumed, so it does not start from a bare bijection |

**Additional checks on A7.** Definition 4.54 requires a bijection preserving the specified relation in both directions.

| Statement | Locator | Hypotheses | Conclusion | Status in the source |
| --- | --- | --- | --- | --- |
| Fixed manifold | A7, Theorem 4.55(a) and Remark 4.56, p. 126 | Two moderately distinguishing metrics on the same manifold, with the same chronological, causal or horismos relation | The metrics are conformally related. The remark describes determination of the other relations and the conformal class in this setting | Proves. The manifold is already supplied |
| Given regular map | A7, Theorem 4.55(b), p. 126 | Moderately distinguishing spacetimes and a $C^{2,1}$ diffeomorphism preserving and reflecting one of those relations | That map is conformal. For equality of causal or chronological relations the theorem also allows dropping moderate distinction of the target | Proves. The text discusses $C^{1,1}$ metric regularity. This does not derive smoothness from order |
| Given bijection | A7, Theorems 4.63 and 4.64, p. 128 | Distinguishing spacetimes, chronological or causal bijection respectively | The given map is reported to be a smooth conformal isometry | Cites Malament and Levichev respectively. The dimension warning on p. 127 introduces Theorem 4.60. The later statements do not repeat it. RA4 rules out reading the smoothness conclusion in dimension 2. These citations do not supply the proof sought in RQ11 |
| Given bijection, dimension 3 or more | A7, Theorem 4.60, p. 128 | Dimension $n+1$ with $n\ge2$; $M$ strongly causal; $C^r$ manifolds with $C^{r-1}$ metrics, $r\ge3$; bijection preserving **both** $\ll$ and $\le$ both ways | That map is a $C^r$ diffeomorphism. By Theorem 4.55(b) it is then a conformal isometry | Cites A8, Lemma 19. No proof printed |
| **Order determines smooth structure, dimension 3 or more** | A8, Lemma 19, p. 64; proof pp. 64–65 | Same dimension $n\ge3$; $C^r$ manifolds with $C^{r-1}$ Lorentz metrics, $r\ge3$; $M$ strongly causal; bijection such that it and its inverse preserve causal relationships | **That map** is a $C^r$ diffeomorphism. The proof also shows that it takes null geodesic curves to null geodesic curves | Gives a proof. The last step, on local coordinates, is written with four null congruences although the lemma allows any $n\ge3$ |
| Horismos generates causality | A7, Theorem 4.66, p. 129 | Distinguishing | $\le$ is the smallest reflexive and transitive relation containing $\to$ | Cites an earlier paper by the same author |

*Moderately distinguishing* means that every event has arbitrarily small neighborhoods that are future or past distinguishing (Definition 4.50, p. 125). Future or past distinguishing spacetimes have this property (Proposition 4.51, p. 125).

### Where the sources and the citations differ

These are differences in what is printed. None of them shows that a theorem is false.

1. **A1 is cited for more than it states.** A5, p. 9, says that A1 equates a chronological bijection between two strongly causal spacetimes with a conformal isometry. A4, p. 2, says that A1 proves that a bijection preserving time separations is an isometry. Neither statement was found in the 8 pages of A1. The first is close to what its §§5 and 6 prove along the way for self-maps. For two strongly causal spacetimes the smoothness step is A8, Lemma 19, written in 1966 and first published in 2014. The second resembles A6, Theorem 3.34, p. 30, which A6 credits to a textbook.
2. **Theorem number.** A4, Theorem 2.13, cites Malament's Theorem 1. The statement about $\ll$ is his Theorem 2.
3. **Time reversal.** A4 states Theorem 1.1 as “if and only if”, and its Definition 2.11, p. 9, does not ask a conformal isometry to preserve time orientation. Read literally, the direction from conformal isometry to chronological isomorphism fails: $t\mapsto -t$ on Minkowski space is an isometry that reverses $\ll$. RD7 avoids this by preserving orientation.
4. **Given map or existence.** A2 and A4 speak about the map. A3 and A5 say only that the spacetimes are conformally isometric. By RS3 the first wording is stronger.
5. **Dimension.** A1 and A2 fix dimension 4. A3, A4 and A5 state other dimensions and cite A1 and A2 for them. A7, Theorem 4.60, points to A8, which states the smoothness step for every dimension from 3 up in the strongly causal case.
6. **What Remark 4.56 of A7 covers.** Its proof compares metrics on one manifold, or uses a map already known to be a diffeomorphism. A7, p. 129, uses the remark to pass from $\le$ to $\ll$ for a bare bijection. The printed proof does not cover that case. RA1 does, for future or past distinguishing spacetimes.

### Local statements

**RA1. A rule that gives $\ll$ from $\le$.** Let $X$ be future distinguishing or past distinguishing, of dimension at least 2. Write $[x,y]=\{z:x\le z\le y\}$. For $x\ne y$:

- $x\to y$ if and only if $x\le y$ and, for every $w\in[x,y]$ other than $x$ and $y$, both $[x,w]$ and $[w,y]$ are totally ordered by $\le$;
- $x\ll y$ if and only if $x\le y$ and not $x\to y$.

Such an $X$ is causal, so $x\ll x$ never holds.

*Source and argument.* This adapts A3, Claim 7 (pp. 5–6), by explicitly requiring comparability in the stated direction. Without that guard an empty interval would satisfy the universal test vacuously. We use Claim 7, whose extra condition is supplied by the proof of Claim 12 (p. 8). If $x\to y$, a second null geodesic from $x$ to $w$, continued to $y$, would give a broken causal curve and hence $x\ll y$. So the geodesic from $x$ to $w$ is unique, and $[x,w]$ lies on it. The same holds for $[w,y]$. Conversely, if $x\ll y$, choose $w$ with $x\ll w\ll y$. The nonempty open set $I^+(x)\cap I^-(w)$ contains two unrelated events, so $[x,w]$ is not totally ordered. The existence of that unrelated pair is where distinction is used, and it rests on a theorem of Penrose that A3 cites.

The rule uses only $\le$. It is therefore a procedure in the sense of RD10. Because it works in each spacetime separately, an order isomorphism preserves $\ll$ as soon as **each** spacetime is future or past distinguishing. Claim 16 is stated for the same side in both.

*Compared with R0.* A6, Theorem 3.9, needs only a causal spacetime, but its printed proof uses the topology of $[0,1]$. For that wider class A3, p. 6, leaves the order-only question open. A7, Theorem 2.26, p. 37, gives one direction for causal spacetimes: if $x\to y$, every proper subinterval is totally ordered. It gives no converse. The question is not settled here.

**RA2. The causality condition can be read from $\ll$.** Future distinguishing means that $I^+(p)=I^+(q)$ implies $p=q$ (A2, p. 1400), and past distinguishing is the dual. Both mention only $\ll$, so a chronological isomorphism carries each of them across. Strong causality is equivalent to the Alexandrov topology being Hausdorff (A1, 2.7, p. 176). That topology is defined from $\ll$, so strong causality is carried across too. In A2, Theorem 2, it is therefore enough to assume the condition for one of the two spacetimes. For an order isomorphism of $\le$, first use RA1, which needs a one-sided condition on each. A7, p. 128, reports the one-spacetime form of Malament's theorem and credits it to Vyas and Akolia (1984). The proof of A8, Lemma 19, p. 64, also states that strong causality passes to the second spacetime.

The reading still does not say that the order comes from a spacetime. RH4 remains an input.

**RA3. Topology by a rule, in the strongly causal case.** Obtain $\ll$ by RA1. Call a set $A$ open if every $p\in A$ has $r,s\in A$ with $p\in I^+(r)\cap I^-(s)\subseteq A$. In a strongly causal spacetime this is the manifold topology (A2, p. 1400; A6, Theorem 3.27, in dimension 2 or more; A8, p. 64). Only $\le$ enters. The dimension is then that of the resulting manifold.

**RA4. Why dimension 2 is excluded.** There are two separate reasons.

- *The proof stops.* A1, p. 180, notes that condition (4) in the proof of Theorem 5 cannot be met in fewer than three dimensions. In dimension 2 this can be seen directly. In a small convex neighborhood each null geodesic keeps one of the two light-line coordinates $u,v$ constant. The construction goes from $\gamma_1(t_1)$ along a null line to a point $q$ that is also null related to $\gamma_3(t_3)$. So one coordinate of $q$ comes from $t_1$ and the other from $t_3$. The point of $\gamma_4$ null related to $q$ shares just one of them. Hence $\psi(t_1,t_3)$ depends on at most one variable, while (4) needs both partial derivatives to be nonzero. A8, p. 65, notes the same obstruction in its own proof: in two dimensions its map $\psi$ would be the identity.
- *The conclusion fails for the given map.* On $1+1$ Minkowski space, $(u,v)\mapsto(u^3,v)$ is a bijection that preserves and reflects $\le$, because $u\le u'$ if and only if $u^3\le u'^3$. Its inverse is not differentiable at $u=0$. This is the control listed in #352. It agrees with the remark of A8, p. 64, that in two dimensions causality does not determine the differential structure. The space is strongly causal, so no stronger causality condition in A1 or A2 repairs it.

The map goes from one space to itself, so it does not show underdetermination.

**RA5. Malament's one-sided example, checked for the order.** The metric is $(\cosh t-1)^2(dt^2-dx^2)+dt\,dx$ on the cylinder $x\sim x+2$, with the closed half-lines $x=0$, $t\ge0$ and $x=1$, $t\ge0$ removed. The map is the identity for $t<0$ and $x\mapsto x+1$ for $t\ge0$.

- The coordinate $t$ increases along future timelike curves, so no event with $t\ge0$ precedes one with $t<0$.
- Every event with $t<0$ precedes every event with $t\ge0$: as $t\to0^-$ the cones become horizontal, so a timelike curve can circle the cylinder as often as needed and cross the equator into either slab.
- Within $t<0$ the map is the identity. Within $t\ge0$ it exchanges the two slabs by a translation that preserves the metric, and no timelike curve joins the slabs.

So the map preserves $\ll$ both ways. The same three points hold for $\le$. It is discontinuous at $t=0$. That the spacetime is future but not past distinguishing is taken from the source.

It defeats the claim that the **given map** is a homeomorphism. It does not give two spacetimes that differ. Malament's definition of spacetime is four-dimensional and his example is not. He presents this as a simplification, and no four-dimensional version is displayed. By contrast, dimension survives one-sided distinction (A3, Proposition 4). These are two different properties with two different answers.

**RA6. Rescaling defeats the given-map claim for metric quantities.** For any strongly causal $(M,g)$ the identity map from $(M,g)$ to $(M,4g)$ is an order isomorphism, because both metrics have the same causal vectors (A6, §2.2, p. 6). It doubles every finite positive time separation and multiplies the volume of each region by $2^n$. So an order isomorphism need not preserve duration, volume or metric. This is **not** yet underdetermination. For all of Minkowski space the two geometries are isometric through a dilation, which is the trap named in #352.

### Property map: continuum, order alone

This table supersedes the continuum table of the [R0 property map](#property-map), which is kept as recorded. The finite table there is unchanged. The reading is RL0: all events, the relation $\le$ and its direction. Every row also uses the promise RH4, that the order comes from a spacetime. By RS3, a positive given-map verdict includes existence.

| Property | Class of spacetimes | Claim | Verdict | Where the information comes from | Evidence |
| --- | --- | --- | --- | --- | --- |
| Causal precedence | Causal | All | **Recoverable, by definition** | The order. It is the reading itself, not a recovery | RD4 |
| Chronological relation (added row) | Each future or past distinguishing; $n\ge2$ | Given map; procedure | **Recoverable** | Order, with an assumed causality condition | RA1; A3, Claims 7, 12, 16 |
| Same | Only causal | Procedure | **Open** | — | RQ12 |
| Topology | Strongly causal; $n\ge2$ | Given map; procedure | **Recoverable** | Order, with strong causality assumed | RA3 |
| Topology | Past and future distinguishing; $n=4$ | Given map | **Recoverable** | Order, with distinction and dimension assumed | A2, Theorem 2, with RA1 |
| Topology | Future (or past) distinguishing only | Given map | **Given map refuted**, in dimension 2 | — | RA5 |
| Same | Same | Existence | **Open** | — | Passed to R2 |
| Dimension | Both future, or both past, distinguishing; $n\ge2$; equal dimension **not** assumed | Equal numbers | **Recoverable** | Order, with a one-sided condition assumed | A3, Proposition 4 |
| Light-cone structure | Past and future distinguishing; $n=4$ | Given map | **Recoverable up to conformal isometry (RD7)** | Order, with distinction and dimension assumed | A2, Theorem 2, with RA1 and A1, Theorem 5 |
| Same | Strongly causal; same $n\ge3$ | Given map | **Recoverable up to conformal isometry (RD7)** | Order, with strong causality and dimension assumed | A8, Lemma 19, with RA1; then A7, Theorem 4.55(b). Relies on the stated lemma (RQ11) |
| Same | Past and future distinguishing, not strongly causal; $n=3$ or $n\ge5$ | Given map | **Open here.** A4 and A7 state the given-map conclusion, A3 and A5 existence only. No proof read for these dimensions | — | RQ11 |
| Same | Strongly causal; $n=2$ | Given map | **Given map refuted** | — | RA4 |
| Same | Same | Existence | **Open** | — | Passed to R2 |
| Same | One-sided distinguishing only | Given map | **Given map refuted**, in dimension 2 | — | RA5: the map is not even continuous |
| Same | Same | Existence | **Open** | — | Passed to R2 |
| Same | Any class above | Procedure | **Open.** None found in the sources read | — | See the answers below |
| Duration | Strongly causal; $n\ge2$ | Given map | **Given map refuted** | — | RA6 |
| Volume, on regions and in total | Strongly causal; $n\ge2$. For the total, also finite | Given map | **Given map refuted** | — | RA6 |
| Full metric geometry | Strongly causal; $n\ge2$ | Given map | **Given map refuted** | — | RA6 |
| Duration, volume, full metric | Same | Existence | **Open.** RD11 requires a displayed pair | — | Passed to R2, items 3 to 5 of #352 |

The existence rows marked *Passed to R2* are superseded by the [Phase R2 table](#property-map-after-phase-r2). They are kept as recorded.

### Answers to the questions of #351

| Question | Answer |
| --- | --- |
| Which causality condition does each result use? | A1: chronological from before Proposition 5.3, strongly causal from Proposition 6.1 (both p. 179). A2: none for Theorem 1; past **and** future distinguishing for Theorem 2. A3: one-sided for Claim 16 and Proposition 4, two-sided for Corollary 18. A4: two-sided for Theorem 1.1. A8: strong causality of one spacetime for Lemma 19 |
| Given map or existence? | The primary source, A2, is about the given map. A3, Theorem 2, and A5 are worded as existence. A4, Theorem 1.1, and A8, Lemma 19, are about the given map |
| Why is dimension 2 excluded? | The smoothness proof needs a condition that fails there, and a direct example defeats the conclusion for the given map (RA4). For strongly causal spacetimes topology survives in dimension 2 (RA3); smoothness is what is lost |
| One-sided distinction | Checked separately. The given map can fail to be continuous (RA5), and dimension is still preserved (A3, Proposition 4) |
| Which results assume equal dimension? | A1 and A2 fix 4 for every spacetime. A3, Theorem 2, A4, A5 and A8 assume it. A3, Proposition 4 and Corollary 18, derive it |
| Does any source build the geometry? | Topology: yes, for strongly causal spacetimes (RA3). A3, §4, Definitions 19 and 25, defines a further topology through sequences of chain intervals, equal to the manifold topology for distinguishing spacetimes under an extra condition on where strong causality fails (Proposition 24, p. 13). That proof was not checked. Smooth structure: A8, p. 65, gives a test for charts. A bijection from a subset of $M$ to an open set of $\mathbb R^4$ is admissible if it preserves causal relations both ways for *some* Lorentz metric there. This is a local form of the search described in RS3, over all candidate metrics. Whether it counts as a procedure depends on how explicit a rule must be, which RT5 leaves open, so the map keeps **Open**. Conformal metric: no explicit rule was found. The atlas in A1, Theorem 5, uses smooth parameters on null geodesics that already come from the manifold, so it proves uniqueness and does not construct |

### Lookups after R1

| Lookup | State |
| --- | --- |
| RQ1 | **Answered.** A2, p. 1400, A3, p. 2, and A4, Definition 2.11, define a conformal isometry as a bijection, smooth both ways, that matches the metrics up to a nonvanishing factor squared. None requires time orientation to be kept, so RD7 is stricter. In A2, Theorem 2, the map preserves future direction by hypothesis |
| RQ2 | **Answered** for future or past distinguishing spacetimes (RA1). Open for causal ones (RQ12) |
| RQ3 | **Answered.** A1 and A2: dimension 4. A3: general $n$. A4: at least 2 in the definition (p. 6), at least 3 by convention (p. 2) |
| RQ4 | **Answered.** A2, p. 1400, uses form (i) of Lemma 3.10 of A6 for each side |
| RQ5, RQ6, RQ7 | Not started; they belong to R3. For RQ7, A4, Remark 3.10, p. 14, calls the rigorous formulation of the *Hauptvermutung* an open problem |
| RQ8 | Proposition 3.13 is placed in the table above. Theorem 3.34 needs all time separations (RL4) and is passed to R3 |
| RQ9 | **Answered.** A7, Theorem 4.66, p. 129, states the result for distinguishing spacetimes, as p. 12 of A6 announces. A7 describes it as an improvement of an earlier theorem that assumed strong causality |
| RQ10 | **Waiting for the maintainer**, together with the locators listed below |
| RQ11 (new) | A printed proof of the conformal theorem for dimension 3 and for 5 or more. **Source located for strongly causal spacetimes.** A8, Lemma 19, states the result for all $n\ge3$. On p. 65 the final atlas argument uses $t_1,t_2,t_3,t_4$. How to justify that step for $n\ne4$ was not checked here. This qualification concerns proof coverage and does not refute the lemma. Open for spacetimes that are past and future distinguishing but not strongly causal. A7, Theorem 4.55, does not supply it, because it assumes the manifold or a regular map. One route to check is whether the proof of A2, Theorem 1, works for every $n\ge3$; the smoothness step of A8 is local |
| RQ12 (new) | Does $\le$ alone determine $\ll$ in a spacetime that is only causal? |
| RQ13 (new) | A source that states RA2, that the causality conditions pass along a chronological isomorphism. Candidate named by A7, p. 128: Vyas and Akolia (1984), not read. For strong causality A8, p. 64, states it inside the proof of Lemma 19 |

### For the maintainer to confirm

**Locators.** In A1: definition of space-time and the relations, p. 175; 2.7, p. 176; Propositions 5.3 to 6.1, p. 179 (two propositions are printed with the number 5.4); Theorems 5 to 7 and the dimension remark, p. 180. In A2: definitions, pp. 1399–1400; Hawking's theorem, p. 1400; Theorems 1 and 2 and Lemma 3, p. 1401; example and Fig. 1, p. 1402; note 4, p. 1404. In A3: Theorem 2, p. 2; Corollary 3 and Proposition 4, p. 3; Claim 7, p. 5; Claim 12, p. 8; Claim 16, p. 9; Corollary 18, p. 10. In A4: pp. 2, 6 and 9 as cited. In A5: p. 9. In A6: Theorem 3.27, p. 28, besides those of RQ10. In A7: Definition 4.54, Theorem 4.55 and Remark 4.56 on p. 126, the dimension qualification on p. 127 and Theorems 4.60–4.64 on p. 128; also Theorem 2.26 on p. 37, Definition 4.50 and Proposition 4.51 on p. 125, and Theorem 4.66 on p. 129. In A8: §5.3, p. 57, Lemma 19, p. 64, its proof, pp. 64–65, and the test for charts, p. 65.

**Symbol readings on the two scans.**

- A1, p. 175: “$q<p$, $q\le p$, and $q\to p$” for $p\in I^+(q)$, $J^+(q)$ and $E^+(q)$.
- A1, p. 180, condition (4): $\partial\psi/\partial t_1$ and $\partial\psi/\partial t_3$ are nonzero.
- A2, p. 1401, proof of Lemma 3: the print shows a superscript $-1$ in “$p\in O\subseteq I^{-1}(q)$”. It is read as $I^-(q)$, the past of $q$.
- A2, p. 1402: the metric is read as $ds^2=(\cosh t-1)^2(dt^2-dx^2)+dt\,dx$.

### Claims and classification: Phase R1

| Claim | Class | Limit |
| --- | --- | --- |
| A2, Theorem 2, and the other sourced theorems | Established results, attributed in the table | Dimension and causality conditions as stated there. Not reproduced here |
| RA1 | Established result (A3), restated as a rule | Relies on a theorem of Penrose cited by A3. The remark on unlike sides is a direct consequence |
| RA2 | Unclassified: source pending (RQ13) | Short consequence of two sourced definitions. Expected to be standard |
| RA3 | Established result, with RA1 | Strongly causal only |
| RA4 | First part: source remark with a local argument. Second part: counterexample to the given-map claim in dimension 2 | Not a counterexample to the theorem, whose hypotheses exclude dimension 2 |
| RA5 | Counterexample to the given-map claim under one-sided distinction, attributed to A2 | Dimension 2; distinction properties taken from the source |
| RA6 | Counterexample to the given-map claim for duration, volume and metric | Does not show underdetermination |

**Overlap with published work.** The positive verdicts are the results of A2, A3 and the standard fact on the Alexandrov topology. The negative ones are standard or attributed. What this phase adds is bookkeeping: which relation, which map, which dimension and which condition. No search for a novel statement was made and none is claimed.

### Acceptance items of #351

| Item | Answer |
| --- | --- |
| Source-to-claim table with edition, checksum, access date, locator, hypotheses, conclusion and status | [Sources read](#sources-read) and [Source-to-claim table](#source-to-claim-table) |
| Locators and symbol readings listed | [For the maintainer to confirm](#for-the-maintainer-to-confirm) |
| Continuum, order-alone verdicts, each with hypotheses | [Property map: continuum, order alone](#property-map-continuum-order-alone). Open rows are marked |
| Overlap stated, no novelty claim | [Claims and classification: Phase R1](#claims-and-classification-phase-r1) |
| Bibliography entries only for sources read | Six added. Minguzzi (2019) already had one, whose note now lists the passages read here. Levichev and Vyas and Akolia have none |
| Stop if neither core theorem can be read | **Not triggered.** Both papers were read in full |

### State after Phase R1

All five core sources were accessed. RQ11 distinguishes a missing proof for the weaker causality hypothesis from a coordinate step still to check in the strongly causal case. The dependency of #352 allows for that: R1 completed, or its gaps recorded. #352 to #354 are not authorized and need separate instruction. Parent #349 stays open. No target is selected, nothing is activated, and there is no code or computation. The RCDS-004 record, its review packet, obligations E1–E6, the issue #185 bridge and review #187 are unchanged.

## Phase R2: counterexamples to what order fixes (issue #352)

**Planning only; not independently reviewed.** Dated 2026-12-25. The maintainer instructed this phase after #351 was merged and closed. It works the candidates of [#352](https://github.com/cdcavell/RCDS/issues/352) by hand. Order means $\le$ (RD4). Input is order alone (RL0), except in RB4, which also supplies the total volume.

**Result in brief.** RB2 to RB6 compare spacetimes whose **complete** orders are isomorphic. RB7 and RB8 compare only the order induced on **finitely many events**. Agreement there does not imply that the complete orders of the hosts agree.

- **Duration, volume and metric are underdetermined** by the complete order, even in globally hyperbolic spacetimes of any dimension $n\ge2$ (RB2). The pair is one bounded diamond with two scales.
- **Adding the total volume is not enough.** Two metrics on the same diamond have the same order and the same total volume, but different longest durations (RB4).
- **Dimension 2 really is an exception.** Two flat, globally hyperbolic regions of $1+1$ Minkowski space have isomorphic orders, but no conformal isometry exists between them (RB5). R1 had refuted only the given map.
- **One-sided distinction is not enough for topology, even in dimension 4.** A change to Malament's example gives two future distinguishing spacetimes with isomorphic orders, one orientable and the other not (RB6). R1 had left this open.
- **A finite order excludes no dimension on its own.** Every nonempty finite order sits inside a strongly causal spacetime of every dimension $n\ge2$ (RB7). The host is built to fit the order and is not globally hyperbolic, and the construction awaits a specialist audit. A finite order can exclude a *named* host: a six-event order fits in $1+2$ but not in $1+1$ Minkowski space (RB8).
- Candidates that did not work are [kept below](#candidates-that-failed-or-fell-short).

RB5, RB6 and RB7 go beyond the examples named in #352 and most need checking. The [bounded source check](#lookups-after-r2) leaves the three constructions open for attribution, and no novelty is claimed.

### Conventions for this phase

- $\eta=-dt^2+\lvert dx\rvert^2$ on $\mathbb R^n$, $n\ge2$. Its relation is $(t,x)\le(t',x')$ if and only if $t'-t\ge\lvert x'-x\rvert$, with $>$ for $\ll$ (A7, §1.11, p. 16). A7 prints $\mathbb R^4$ for the events but indexes spatial coordinates through $n$. Here $n$ counts **all** dimensions. In any such dimension, integrating $\lvert\dot x\rvert\le\dot t$ along a future causal curve gives the inequality by the triangle inequality, strictly for a timelike curve. The straight segment gives the converse, with equality of events included by reflexivity. Lookup L1 stays provisional in RCDS-004.
- In dimension 2, $u=t+x$ and $v=t-x$. Then $\le$ means $u\le u'$ and $v\le v'$.
- $d$ is the time separation, and *longest duration* is the supremum of $d$ over all pairs. An isometry preserves total volume and longest duration, **even if it reverses time**. So the examples do not rest on the orientation choice in RD8.
- *Strongly causal* and *globally hyperbolic* are Definitions 3.22 (with Lemma 3.21), p. 26, and 3.70, p. 42, of A6. Globally hyperbolic means causal, with every $J^+(p)\cap J^-(q)$ compact.
- **Convex regions.** Let $N\subseteq\mathbb R^n$ be open, convex and *causally convex* (if $a\le z\le b$ with $a,b\in N$, then $z\in N$). The straight segment between related events stays in $N$, so the order of $(N,\eta)$ is the Minkowski order restricted to $N$. Each $J^+(a)\cap J^-(b)$ is the compact Minkowski one, so $(N,\eta)$ is globally hyperbolic, and hence strongly causal.

### A. The same complete order, different geometry

**RB1. Invariance.** Let $\Omega>0$ be smooth. A vector is causal, or timelike, for $\Omega^2g$ exactly when it is for $g$, because $\Omega^2g(w,w)$ has the sign of $g(w,w)$ (A6, §2.2, pp. 6–7). With the time orientation kept, the causal curves are the same. So $\le$, $\ll$ and every causality condition defined from causal curves are the same, and the identity is an order isomorphism. Lengths are integrated with an extra factor $\Omega$, and volumes with $\Omega^n$.

**RB2. One diamond, two scales.** Let $D=\{(t,x):\lvert t\rvert+\lvert x\rvert<1\}$, the open diamond between $(-1,0)$ and $(1,0)$. Compare $(D,\eta)$ and $(D,4\eta)$.

- *Hypotheses.* $D$ is convex. It is causally convex, since it equals $I^+(-1,0)\cap I^-(1,0)$. So both spacetimes are globally hyperbolic. The causality requirements hold. A2 fixes $n=4$ and A8 requires $n\ge3$.
- *Order.* The same, by RB1.
- *Not isometric.* The total volumes are $V$ and $2^nV$, with $0<V<\infty$.
- *Durations.* In $(D,\eta)$ a causal curve has length at most its increase in $t$, so $d<2$. The time axis shows that the supremum is 2. In $(D,4\eta)$ it is 4. So **no** order isomorphism at all preserves $d$.
- *Diamond volumes.* The supremum of $\mathrm{vol}(I^+(p)\cap I^-(q))$ is $V$ in one and $2^nV$ in the other. So no order isomorphism matches these volumes either.

Duration, volume (total and on diamonds) and full metric geometry are therefore **underdetermined** in the sense of RD11. This does not contradict A2, Theorem 2. For $n=4$ every order isomorphism between the two is a conformal isometry.

**RB3. A position-dependent factor.** Let $H=\{t<0\}\subset\mathbb R^n$. Compare $(H,\eta)$ and $(H,t^{-2}\eta)$. $H$ is convex and causally convex, so both are globally hyperbolic with the same order.

- *By curvature.* Put $\tau=-\ln(-t)$. The second metric becomes $-d\tau^2+e^{2\tau}\lvert dx\rvert^2$. Its nonzero Christoffel symbols are $\Gamma^i_{\tau j}=\Gamma^i_{j\tau}=\delta^i_j$ and $\Gamma^\tau_{ij}=e^{2\tau}\delta_{ij}$. Hence $\mathrm{Ric}_{\tau\tau}=-\partial_\tau\Gamma^i_{i\tau}-\Gamma^i_{\tau j}\Gamma^j_{i\tau}=-(n-1)\ne0$. The first metric is flat. So they are not isometric.
- *By duration, as a second check.* In $(H,\eta)$, no event $p$ has a future duration longer than $\lvert t_p\rvert$. In $(H,t^{-2}\eta)$, a vertical line has infinite length to the future (as $t\to0^-$) and to the past (as $t\to-\infty$), because $\int dt/\lvert t\rvert$ diverges at both ends. No isometry, time-reversing or not, can match these.

**RB4. The same order and the same total volume.** On the diamond $D$ of RB2, let $m$ be the mean of $\lvert x\rvert^2$ for $\eta$-volume, and let
$$g'=\Omega^2\eta,\qquad \Omega=\left(1+m-\lvert x\rvert^2\right)^{1/n},\qquad m=\frac{n(n-1)}{(n+1)(n+2)}.$$

- *The mean.* With $k=n-1$ space dimensions, the slice at radius $r=\lvert x\rvert$ has length $2(1-r)$ in $t$. So $m=\int_0^1r^{k+1}(1-r)\,dr\big/\int_0^1r^{k-1}(1-r)\,dr=\frac{k(k+1)}{(k+2)(k+3)}$. For $n=2$ it is $1/6$, and for $n=4$ it is $2/5$.
- *Allowed factor.* $\lvert x\rvert<1$ on $D$, so $\Omega^n>m>0$, and $\Omega$ is smooth.
- *Same volume.* $\int_D\Omega^n=\int_D(1+m-\lvert x\rvert^2)=V$.
- *Not isometric.* On the time axis $\Omega=(1+m)^{1/n}>1$. The axis has length $2(1+m)^{1/n}>2$ in $g'$, so the longest duration is more than 2. For $\eta$ it is 2.

So the order together with the total volume (RL2) does not fix durations or the metric. What volume on every region would add is left to #353.

### B. Finite orders

**Known starting case.** [E5(iii)](https://github.com/cdcavell/RCDS/blob/c28da75dc055923b0b2da36c9bc600bb4aa7476b/docs/investigations/RCDS-004.md#e5-controls) of RCDS-004 gives two two-event chains with durations 1 and 2. They have the same order and the same number of events. Both lie in one spacetime, so this is a limit on finite data and not a conformal ambiguity. It is provisional, and nothing below uses it.

**RB7. Every finite order has a host of every dimension $n\ge2$.** Let $C$ be a nonempty finite order. There is a strongly causal, flat spacetime $M_C$ of dimension $n$ that contains $C$ with exactly its own order. This is condition (1) of the 1987 letter.

*Construction, $n=2$.* Choose an injective $\ell:C\to\{1,\dots,N\}$ with $\ell(x)<\ell(y)$ whenever $x\prec y$. All pieces carry $-dt^2+ds^2$.

1. For each $x\in C$ take an open rectangle $U_x$ with $\lvert s\rvert<1$ and $\lvert t-10\ell(x)\rvert<2$. Place the event $x$ at its center.
2. Take one extra rectangle $U_0$ with $\lvert s\rvert<1$ and $\lvert t-10(N+1)\rvert<2$ and no listed event.
3. For each pair $x\prec y$, join the top of $U_x$ to the bottom of $U_y$ by a narrow vertical strip $S_{xy}$ with $10\ell(x)+1<t<10\ell(y)-1$. Overlaps have height 1 and are glued by translations in $s$ only. Also join the top of every $U_x$ to $U_0$ in the same way. Choose a common open strip width small enough to fit all incident strips at each edge inside $(-1,1)$ with disjoint closures. Attach the full width at each end. There are no strip-to-strip identifications.

*It is a spacetime.* There are finitely many flat pieces, $U_0$ makes the result connected, and $t$ and $\partial_t$ are globally defined. It is Hausdorff: a rectangle and a strip share only $I\times(\text{an interval of height }1)$. A boundary point of that overlap that lies in the rectangle is at the sides or the inner end. One that lies in the strip is at the other end. Thus the graph of each overlap identification is closed **in the product of the two open pieces**. No point belongs to three pieces. The equivalence relation on the disjoint union is therefore closed, being a finite union of these graphs, their inverses and the diagonals. The quotient map is open because the gluings are between open sets. Inequivalent representatives have product neighborhoods missing the relation, whose open images separate the two classes. The finitely many charts give a countable base.

*It is strongly causal.* $t$ increases along every causal curve. Within any neighborhood of $p$ take a flat chart box $\lvert t-t_p\rvert<r$, $\lvert s-s_p\rvert<r$ with closure in the chart. A future causal curve with endpoints in the concentric box of radius $r/4$ has total time increase less than $r/2$. It cannot reach a time face by monotonicity. Reaching a spatial face before leaving the chart would require at least $3r/4$ of time by the flat speed bound. This proves A6, Lemma 3.21(ii).

*The order is exact.* If $x\prec y$, go from $x$ by a timelike segment to the strip $S_{xy}$, whose entry is at height more than 1 above $x$ and at a sideways distance less than 1. Then go up the strip and to $y$ in the same way. So $x\ll y$. Conversely, a causal curve can leave a rectangle only upward, through a strip. Indeed, at an incoming strip the endpoint where the strip continues beyond the rectangle is below the overlap. It cannot be reached from the center or from that overlap in the future direction. The side edges of a strip outside the rectangles have no continuation in the space. A curve from $x$ to $y\ne x$ passes through $U_x,U_{z_1},\dots,U_y$ with $x\prec z_1\prec\dots\prec y$, so $x\prec y$ by transitivity. No strip leaves $U_0$.

*Higher dimensions.* Use $M_C\times(0,1)^{n-2}$ with the flat product metric, and place all events over one point of the cube. A causal curve projects to a causal curve of $M_C$, and a causal curve of $M_C$ lifts with the extra coordinates constant. The argument for strong causality is the same.

*Consequences.* Each of these keeps the same finite order $C$ and gives two strongly causal hosts.

| Property | Pair of hosts | Why they differ |
| --- | --- | --- |
| Dimension | $M_C$ in dimensions $n\ne n'$ | The numbers differ |
| Volume, metric | $M_C$ with $g$ and with $4g$ | Total volume is finite, and is multiplied by $2^n$ |
| Duration on pairs in $C$, if $C$ has a distinct comparable pair | The same | The largest duration within $C$ is positive and finite, and it doubles |
| Topology, light-cone structure | $M_C$, and $M_C$ without one event $z$ of $U_0$ | No causal curve between listed events enters $U_0$. Puncturing increases the finite rank of $H_{n-1}$ by one, as detailed below. So they are not homeomorphic |

*Puncture check.* Use homology over $\mathbb F_2$. The pieces and their nonempty intersections are contractible, including after taking the product with the cube. Their nerve is a finite graph since there are no triple intersections. By the good-cover nerve theorem the host $M$ has finite homology ranks and $H_n(M)=0$ for $n\ge2$. Excision in a chart gives $H_i(M,M\setminus\{z\})$ equal to the coefficient field for $i=n$ and zero otherwise. The exact sequence of the pair then adds one generator in degree $n-1$. The punctured host remains connected (paths can detour in a punctured ball) and strongly causal (restrict the neighborhoods in Lemma 3.21(ii)). For an antichain every listed separation is zero, so the duration row does not apply.

**RB8. What a finite order can still exclude.** Every finite order found in $1+1$ Minkowski space is also found in $1+2$, by $(t,x)\mapsto(t,x,0)$. The converse fails. Let $C_6$ have events $a_1,a_2,a_3,b_1,b_2,b_3$ and only the relations $a_i\prec b_j$ for $i\ne j$.

- *In $1+2$.* Take three unit vectors $e_1,e_2,e_3$ in the plane at $120^\circ$, so that $e_1+e_2+e_3=0$. Put $a_i=(0,e_i)$ and $b_i=(\tfrac32,-e_i)$. For $i\ne j$, $\lvert -e_j-e_i\rvert=1\le\tfrac32$. For $i=j$ the distance is $2>\tfrac32$. Events at equal times are unrelated. So the order is $C_6$. The same works in every $1+k$ Minkowski space with $k\ge2$.
- *Not in $1+1$.* For each $i$, $a_i\not\le b_i$, so $u(a_i)>u(b_i)$ or $v(a_i)>v(b_i)$. Two of the three indices use the same coordinate. Say it is $u$, with indices 1 and 2. Then $u(a_1)>u(b_1)\ge u(a_2)>u(b_2)\ge u(a_1)$, a contradiction.

So $C_6$ excludes one named host. By RB7 it does **not** exclude dimension 2, since $C_6$ has a strongly causal host of dimension 2. To exclude a **dimension** one must restrict the host class (RH1, RH4). Excluding a specific host does not require such a restriction.

### C. Hypotheses dropped

**RB5. Dimension 2: a pair with no conformal isometry.** In light-line coordinates on $1+1$ Minkowski space let
$$M_1=\{v>-u\},\qquad M_2=\{v>-u^3\},$$
both with the flat metric.

- *Hypotheses.* If $a\in M_i$ and $a\le b$, then $b\in M_i$, because $-u$ and $-u^3$ decrease. So $M_i$ contains the whole Minkowski set $J^+(a)\cap J^-(b)$, including the segment. As for convex regions, its order is the restricted one and it is globally hyperbolic. Only the dimension condition of A8, Lemma 19, and A2, Theorem 2, is missing.
- *Order isomorphism.* $h(u,v)=(u^3,v)$ maps $M_2$ onto $M_1$ and preserves $\le$ both ways. It is also a homeomorphism, so the topologies agree.
- *No conformal isometry, of either time direction.* Suppose $\Phi:M_1\to M_2$ is a diffeomorphism that is conformal. It takes null directions to null directions. By connectedness it either keeps or swaps the two families. Lines of constant $u$ or $v$ meet $M_1$ in connected sets, so $\Phi=(f(u),g(v))$ or $\Phi=(f(v),g(u))$, with $f$ and $g$ smooth and $f',g'$ never zero. Both coordinates take all real values on $M_2$, so $f$ and $g$ map $\mathbb R$ onto $\mathbb R$.
  - *Kept.* Since $f\times g$ is injective on $\mathbb R^2$ and takes $M_1$ exactly onto $M_2$, we have $v>-u$ if and only if $g(v)>-f(u)^3$. For fixed $u$ this forces $g$ to increase and $g(-u)=-f(u)^3$ for every $u$. Differentiate at a zero $u_0$ of $f$: $-g'(-u_0)=-3f(u_0)^2f'(u_0)=0$. This contradicts $g'\ne0$.
  - *Swapped.* The same argument gives $g(-v)=-f(v)^3$ for every $v$, with the same contradiction.

So for strongly causal spacetimes of dimension 2, light-cone structure up to RD7 is **underdetermined**, although topology is recoverable (RA3). The displayed order isomorphism has no smooth inverse. This proof rules out even a $C^1$ diffeomorphism respecting the two null families.

**RB6. One-sided distinction: a pair with different topology.** This changes the example of Malament (A2, p. 1402, Fig. 1). The metric is his, and so is the reason that all of the past precedes the upper part. The regluing and the pair are local. **A2 does not establish this statement:** its example is one two-dimensional spacetime mapped to itself. The claim rests on the argument below, whose parts are attributed in [RB6: what is sourced and what is local](#rb6-what-is-sourced-and-what-is-local).

*Pieces.* Let $c(t)=(\cosh t-1)^2$ and $g_0=c\,(dt^2-dx^2)+dt\,dx$, with timelike vectors positive, as in the source. In the direction $dx/dt=s$ its value is $c+s-cs^2$. For $t\ne0$ this is positive for $0\le s\le1/c$. The field $\partial_t+\partial_x$ has value 1 everywhere, and it fixes the time orientation. Along causal curves $t$ never decreases, and along timelike curves it increases strictly.

- *Lower part* $P$: the cylinder $x\sim x+2$ with $t<0$.
- *Upper part* $W$: all $(t,x)$ with $t\ge0$ and $0<x<3$, where $x$ must lie in $(0,1)\cup(2,3)$ while $t\le1$. It is one sheet standing on two legs.

For $n\ge3$ use $P\times\mathbb R^k$ and $W\times\mathbb R^k$ with $k=n-2$ and metric $g_0-\lvert dy\rvert^2$. Attach the edge $t=0$ of the legs to the top of the cylinder, by $x\mapsto x$ on the first leg and $x\mapsto x-1$ on the second. More precisely, extend each leg to $-\delta<t<0$ and identify this open collar with the corresponding arc of the lower cylinder at those times. The same translations and orthogonal maps apply throughout each collar, so the metric and time orientation agree. Distinct points at different heights separate by $t$. Points at the same height lie together in a Hausdorff chart domain (the lower cylinder or the extended upper space), open in the quotient. For two upper copies their open extensions are disjoint. There are two versions:

- $X$: both legs are attached with $y\mapsto y$;
- $X'$: the second leg is attached with $y_1\mapsto-y_1$. This also preserves the metric.

*The map $h$.* Every event of $X$, and every event of $X'$, has **exactly one representative** in the disjoint union of $P\times\mathbb R^k$ (where $t<0$) and $W\times\mathbb R^k$ (where $t\ge0$). The collars add no events. A collar point has $t<0$, so it is a second name for a lower event, and the gluing says which one. Points of $W\times\mathbb R^k$ itself, including the edge, are never identified with lower events. So the following is a well-defined bijection, with inverse of the same form:

$$h([p]_X)=[p]_{X'}\ \text{ for } p\in P\times\mathbb R^k,\qquad h([w]_X)=[w]_{X'}\ \text{ for } w\in W\times\mathbb R^k.$$

No rule is given for collar names, so none can conflict. The value follows from the lower representative. Write $\rho$ for the reflection $y_1\mapsto-y_1$. On the second leg the collar name $(t,x,y)$, $t<0$, means the lower event $(t,x-1,y)$ in $X$ and $(t,x-1,\rho y)$ in $X'$. Hence in collar names $h$ is $(t,x,y)\mapsto(t,x,\rho y)$ for $t<0$, and it is $(t,x,y)\mapsto(t,x,y)$ for $t\ge0$. It would be wrong to call $h$ the identity in collar names. It is **discontinuous** at every edge event of the second leg with $y_1\ne0$. RD5 requires a bijection that preserves and reflects the order. It does not assume continuity. For a direct check of the overlap, the target collar point $(t,x,\rho y)$ represents $(t,x-1,\rho^2 y)=(t,x-1,y)$ below the edge, exactly the image given by the lower representative. The steps below use representatives only and never continuity of $h$.

*Order.* The three cases for two events are both lower, both upper, and one of each. In the mixed case an upper event cannot precede a lower one, because $t$ never decreases in either spacetime.

1. Since $t$ never decreases, a causal curve between two events of the lower part stays there, and one that starts in the upper part stays there. So these relations do not depend on the gluing.
2. Let $p$ be in the lower part and $w$ in the upper part. If $p\le w$, the curve crosses the edge, so some edge event is $\le w$. Conversely, every lower event precedes **every** edge event $e=(0,x_0,y_0)$. Near $t=0$ we have $c\approx t^4/4$. Speeds up to $1/c$ are allowed, and $\int dt/c$ diverges at $t=0$, so a timelike curve can go around the cylinder and reach any $x$ before $t=0$. At speed $s=1/(2c)$ the length element is $\sqrt{c+1/(4c)}\,dt\ge dt/(2\sqrt c)$, whose integral also diverges. So the curve can first collect any length $L$, then reach $x_0-\varepsilon$ at $t=-\varepsilon$, and finish along $dx=dt$, where the value of $g_0$ is 1. For precision, fix a cutoff $-\delta$ before the edge after accumulating that length. Take $0<\varepsilon<\delta$ small enough that $\int_{-\delta}^{-\varepsilon}dt/c$ exceeds the circumference. On that interval use $s=\alpha/c$ with $0\le\alpha\le1$ chosen to hit the required residue. Lift the resulting base curve by interpolating linearly in its proper time from the initial $y$ to the collar image of the target $y_0$, reflected if required. The transverse speed in this parameter is less than one, so the lift remains timelike.
3. Hence $p\le w$ if and only if some edge event is $\le w$ within the upper part. This does not depend on the gluing.

So $h$ preserves $\le$ both ways. For $\ll$, distinguish an endpoint on the edge from an endpoint above it. Every lower event is strictly before every edge event by step 2. For $t_w>0$, a timelike curve from below crosses at an edge event $e$ with $e\ll w$, and conversely one concatenates the two timelike segments. Requiring $e\ll w$ also for an edge endpoint would be wrong, since two edge events cannot be timelike related.

*Causality.* A closed causal curve would have constant $t$. This is possible only at $t=0$, where $x$ increases inside an open interval, so it cannot close. Both spacetimes are therefore causal.

- *Future distinguishing.* Suppose $I^+(a)=I^+(b)$. Each of $a,b$ is a limit of its own future, hence of the other's, so $t_a=t_b=T$. If $T\ne0$, speeds in $x$ and $y$ are bounded near $T$, so the only event at height $T$ in the closure of $I^+(a)$ is $a$, and $b=a$. If $T=0$, curves from $a$ stay in its leg for $t\le1$, and $x\ge x_a-\int_0^tc$ along them. So $b$ is in the same leg with $x_b\ge x_a$, and by symmetry $x_b=x_a$. For $y$: a curve from $a$ that rises by $\Delta t$ and moves by $\Delta x$ changes $y$ by at most $\int\sqrt{c+s}\,dt\le\sqrt{\Delta t\,(\int c\,dt+\Delta x)}$, which tends to 0 as $\Delta t,\Delta x\to0$. So $b=a$.
- *Not past distinguishing.* Every edge event has the whole lower part as its chronological past.

*Not homeomorphic.* Cover each spacetime by the lower part and the upper part with its legs extended slightly below $t=0$. Both are connected and orientable, and they overlap in two connected pieces, one for each leg. In $X$ the two gluings have the same orientation sign, so $X$ is orientable. In $X'$ the signs are opposite, so $X'$ is not. A spacetime need not be orientable (Definitions 2.1 and 2.5 of A6 ask only for time orientation).

*Dimension 2.* There is no $y$ to reflect. Use a cylinder $x\sim x+4$ and **two** copies of $W$. In $Y$ the first copy stands on $(0,1)$ and $(1,2)$, and the second on $(2,3)$ and $(3,4)$. In $Y'$ the first stands on $(0,1)$ and $(2,3)$, and the second on $(1,2)$ and $(3,4)$. The map is again the identity on the unique representatives, in the cylinder for $t<0$ and in the two copies of $W$ for $t\ge0$. The order and distinction arguments apply with the four arcs and no transverse coordinate.

*Surface check.* View the lower cylinder as an open annulus and mark the four attachment arcs on its outer circle in cyclic order. Each copy of $W$ is a band with two feet: truncate at $t=2$ by compressing $t>1$ into $(1,2)$, then include its missing sides and top temporarily. The resulting closed polygon is a disk with two marked bottom intervals. It can be mapped to a rectangle with these intervals as opposite ends by extending a boundary homeomorphism over the disk. Remove the added boundary again. The attachments preserve surface orientation, so the bands have no twist.

In $Y$ each pair is adjacent. Route the two bands in disjoint exterior sectors joining the paired arcs (narrow them away from their feet). This embeds $Y$ in the plane. A simple closed curve separates it by the Jordan curve theorem, since the open surface meets both sides. In $Y'$ join the midpoints of each paired set by a band core and an arc inside the annulus. The two inner arcs can cross transversely just once: cut the annulus along a radius between the fourth and first feet and draw semicircles with alternating endpoints in the resulting strip, compressing their heights to fit. The disjoint band cores close these arcs without further intersections. A separating two-sided loop would have to be crossed an even number of times by a transverse closed loop. Thus $Y'$ has a nonseparating simple loop and cannot be homeomorphic to $Y$.

So for future distinguishing spacetimes, topology and light-cone structure are **underdetermined** in every dimension $n\ge2$. Reversing time gives the same for past distinguishing ones. Only the past condition of A2, Theorem 2, is missing for $n=4$. Dimension is still recoverable for this class (A3, Proposition 4), and the pair agrees with that.

**The torus, for comparison.** In [E5(i)](https://github.com/cdcavell/RCDS/blob/c28da75dc055923b0b2da36c9bc600bb4aa7476b/docs/investigations/RCDS-004.md#e5-controls) every event of the flat torus precedes every other. The same argument works for the flat torus of dimension 3. Both relations relate all pairs, and both sets have the cardinality of $\mathbb R$, so *any* bijection is an isomorphism. Even dimension is lost. These spacetimes are not causal, so they lie outside RD3 and outside the property map. This inherits the provisional status of E5(i).

### Witness table

| Label | Pair | Order isomorphism | Property that differs | Why it differs | Hypotheses met | Dropped or missing | Origin |
| --- | --- | --- | --- | --- | --- | --- | --- |
| RB2 | $(D,\eta)$, $(D,4\eta)$ | Identity | Duration, volume, metric | Volumes $V$ and $2^nV$; longest durations 2 and 4 | Globally hyperbolic, $n\ge2$ | None. The theorems never promised these | Candidate of #352 |
| RB3 | $(H,\eta)$, $(H,t^{-2}\eta)$ | Identity | Metric, duration | Flat and not flat | Globally hyperbolic, $n\ge2$ | None | Local choice for item 4 |
| RB4 | $(D,\eta)$, $(D,\Omega^2\eta)$ | Identity | Metric, duration | Longest duration 2 and more than 2 | Globally hyperbolic, equal total volume | Volume on regions | Local |
| RB5 | $\{v>-u\}$, $\{v>-u^3\}$ | $M_2\to M_1:(u,v)\mapsto(u^3,v)$ | Conformal structure | A smooth map with nonzero derivative cannot straighten the edge | Globally hyperbolic | Dimension at least 3 | Local, from item 9 |
| RB6 | $X$, $X'$; $Y$, $Y'$ | Identity on unique representatives ($t<0$ in the lower part, $t\ge0$ in the upper); not continuous | Topology, conformal structure | Orientable and not; planar and not | Future distinguishing, $n\ge2$ | Past distinguishing | Changed from A2, p. 1402 |
| RB7 | Hosts of one finite order | Identity on $C$ | Host properties except precedence; listed duration only for a distinct comparable pair | Table in RB7 | Strongly causal, $n\ge2$ | Completeness: only finitely many events | Local |

### Positive controls

Cases where the order does decide, so that the method is not one that finds a difference everywhere.

1. **$1+1$ and $1+2$ Minkowski space have non-isomorphic orders.** An isomorphism would carry a copy of $C_6$ into $1+1$ Minkowski space, against RB8. This is a local check of one case of dimension recovery (A3, Proposition 4).
2. **RB2 in dimension 4.** The scale is lost, but by A2, Theorem 2, with RA1, every order isomorphism between the two diamonds is a smooth conformal isometry. Dimension, topology and light-cone structure are kept.
3. **RB5.** Topology is kept, as RA3 requires.

### Property map after Phase R2

These rows supersede the matching **existence** rows of the [R1 table](#property-map-continuum-order-alone), which is kept as recorded. The corresponding procedure claims are also resolved below. Other R1 rows stand. The input is RL0 except in the last row. RH4 is supplied throughout. *Underdetermined* is used as in RD11, with the pair displayed. The rows that cite RB5 or RB6 rest on local arguments that are not independently reviewed and have no located source (RQ14, RQ15). They are provisional in that sense, and a gap found in either argument would reopen them.

| Property | Class of spacetimes | Claim | Verdict | Evidence |
| --- | --- | --- | --- | --- |
| Topology | Future (or past) distinguishing only; every $n\ge2$ | Existence | **Underdetermined** | RB6 |
| Light-cone structure (RD7) | Strongly causal, also globally hyperbolic; $n=2$ | Existence | **Underdetermined** | RB5 |
| Light-cone structure (RD7) | Future (or past) distinguishing only; every $n\ge2$ | Existence | **Underdetermined** | RB6 |
| Duration | Strongly causal, also globally hyperbolic; every $n\ge2$ | Existence | **Underdetermined** | RB2 |
| Volume, on diamonds and in total | Same | Existence | **Underdetermined** | RB2 |
| Full metric geometry (RD8) | Same | Existence | **Underdetermined** | RB2, RB3 |
| Duration, full metric geometry | Same, with total volume supplied (**RL2**) | Existence | **Underdetermined** | RB4 |

By RS4 an underdetermined verdict survives when the class is enlarged. So the RB6 and RB2 rows also hold for all causal spacetimes. For **each row above**, a procedure using only its stated input is impossible by RS3: the same reading would have to yield equivalent outputs for two inequivalent targets. This supersedes the matching open procedure cases in R1. It leaves open the conformal reconstruction procedure on narrower classes where these pairs do not apply, and the given-map question in RQ11 for distinguishing but not strongly causal spacetimes in dimension 3 or at least 5.

**Finite table.** RB7 supplies host comparisons and, for orders with a distinct comparable pair, a duration comparison on listed events. The finite table of R0 is left as recorded, because #353 is the phase that fills it.

### Candidates that failed or fell short

| Candidate | What happened |
| --- | --- |
| Minkowski space with $\eta$ and with $\lambda^2\eta$ | **Fails.** $x\mapsto\lambda x$ is an isometry from $(\mathbb R^n,\lambda^2\eta)$ to $(\mathbb R^n,\eta)$. It is the same geometry with other labels |
| $(u,v)\mapsto(u^3,v)$ on all of $1+1$ Minkowski space (item 9) | Defeats the given map only (RA4). The space is the same on both sides. Moving the cube into the *edge* of a region gave RB5 |
| Malament's example as printed (item 10) | Defeats the given map only (RA5). Again one spacetime |
| Exchanging plain slabs of equal width in that example | **Fails.** It gives the same spacetime back. The upper part needs pieces with two legs |
| The pair $Y,Y'$ times $\mathbb R^k$ for higher dimensions | **Not used.** No topological difference was shown after taking the product. The reflected gluing in RB6 replaces it |
| $C_6$ as an order that excludes dimension 2 | **Fails.** It excludes $1+1$ Minkowski space only (RB7, RB8) |

**Not found or not attempted.** Two causal spacetimes of *different dimension* with isomorphic orders, when neither side condition holds, were not looked for. No pair was found for the open light-cone row of RQ11, and none was sought.

### Lookups after R2

| Lookup | State |
| --- | --- |
| RQ14 (new) | A source for RB5: conformal classes of simply connected Lorentzian surfaces, and whether order alone separates them. **Answered in part** by Kim (2013), below: the classes up to order. A displayed pair that order does not separate is still open |
| RQ15 (new) | A source for RB6: a displayed pair showing that one-sided distinction does not fix topology. **Open, partial literature support:** A2, p. 1402, is a direct predecessor and a weaker counterexample ([details](#rb6-what-is-sourced-and-what-is-local)) |
| RQ16 (new) | A source for RB7: finite orders induced in two-dimensional spacetimes. **Open, source pending:** related embedding literature was located, but no universal theorem. A specialist audit of the proof now has priority over further searching ([details](#rb7-literature-and-proof-audit)). The order-theoretic exclusion in RB8 is **answered** by Bergman, below |

**Bounded source check, 2026-12-25 (OpenAI Codex).** Searches covered two-dimensional causal versus conformal isomorphisms, nonhomeomorphic future distinguishing spacetimes, finite poset embeddings in two-dimensional Lorentzian manifolds, and standard examples of order dimension. No exact source was located for RB5–RB7. This does not establish novelty.

- Kim [@kim2015causal], p. 8, Theorem 4.2, reports the light-coordinate description of causal automorphisms of the whole Minkowski plane. It does not by itself address the two different open regions in RB5. The maintainer supplied the paper (arXiv v1, 17 pages, SHA-256 `f95057abe03d70e09daa7a52f0956b4ac59339c3feac3962baa0b009aec851fe`), and Claude read it in extracted text on 2026-12-25. Statements were read; proofs were not checked. Further passages bear on RB5:
  - The remark after Theorem 4.2, p. 8, extends that description to causal isomorphisms between **two** open subsets of the plane, if each contains the $x$-axis as a Cauchy surface. It credits Theorem 4.3 of Kim (2013), the next source in this list.
  - Lemma 5.2, p. 14, assumes a globally hyperbolic open domain with the $x$-axis as a Cauchy surface and a smooth conformal diffeomorphism onto an open image containing that axis. It gives the matching form: one smooth diffeomorphism of $\mathbb R$ for each light-line coordinate. Its proof is a sketch. It agrees with the form derived in RB5. It does not apply to $M_2$ as displayed, because $v>-u^3$ contains no complete straight spacelike line. RB5 therefore keeps its own argument.
  - Page 12 uses the cube in **both** light-line coordinates as a smooth causal automorphism of the plane that is not a conformal diffeomorphism. This is a related example in the cited preprint. Again it is one space mapped to itself.
  - No statement was found that two such spacetimes with isomorphic orders can fail to be conformally isometric. This paper leaves RQ14 open; Kim (2013), next, answers part of it.
  - Page 3 says that Malament showed the conformal conclusion for a causal isomorphism “on any spacetime”. A2, Theorem 2, assumes past and future distinguishing, and A2, p. 1402, shows that one side is not enough. The wording of A2 is followed here.
- Kim [@kim2013classification], supplied by the maintainer (publisher PDF, 8 pages, SHA-256 `9192c12e7ab0933ba8ece9ec57d94ff2546bd4bfb9758017fb82894fa0cd2422`), was read by Claude in extracted text on 2026-12-25. Proofs were not checked. It is the closest source found for RB5, and it classifies the spacetimes RB5 belongs to: two-dimensional, with noncompact Cauchy surfaces, **up to causal isomorphism**.
  - Theorem 3.6, p. 254, places every such spacetime, with its order, inside the diamond $D$ of dimension 2. Theorems 4.2 and 4.3, p. 255, specify the images: connected open subsets containing $I_0$ and satisfying the boundary condition. At every boundary point at least one of its chronological future and past misses the subset. A causal isomorphism between two such images extends uniquely to a causal automorphism of $D$. By the formulas in its proof, p. 256, this is one homeomorphism for each light-line coordinate. Theorems 4.6, p. 257, and 5.3, p. 258, give the classes as orbits, of the regions or of their boundaries.
  - This agrees with RB5, where $(u,v)\mapsto(u^3,v)$ is a pair of homeomorphisms that moves one boundary to the other.
  - Page 253 says that in dimension 2 a causal isomorphism may take a smooth Cauchy surface to one that is not smooth. This is the same loss of smoothness.
  - **What it does not contain.** The paper does not classify up to conformal isometry, and it displays no pair that is causally isomorphic but not conformally isometric. The step from homeomorphisms to diffeomorphisms, and the obstruction at the zero of $f$, remain local to RB5. RQ14 is therefore answered in part only.
- Kim [@kim2008noncompact], supplied by the maintainer (arXiv v1, 19 pages, SHA-256 `e51040eef65afd78803dced1a3c2849332102fcc6954ebe6486a91ae87f66d64`), was read by Claude in extracted text on 2026-12-25. Proofs were not checked. It is not a source for RB5–RB7. Two of its statements, read as printed, are **too broad**, and the examples here show why:
  - Theorem 5.1, p. 14, says that a causal isomorphism between two *chronological* spacetimes is a homeomorphism and a smooth conformal diffeomorphism. It gives no proof and cites A1, A2 and a paper of Fullwood (1992, not read). No dimension is excluded (p. 2 says “$n$-dimensional”). A2, p. 1402, already defeats it for causal, hence chronological, spacetimes, and RA4 defeats it in dimension 2. RB5 and RB6 show that even the existence form fails.
  - Theorem 5.6, p. 18, concludes that two globally hyperbolic spacetimes with noncompact Cauchy surfaces are isometric up to a conformal factor if a bijection of the surfaces matches the sets $J^\mp(p)\cap\Sigma$. It rests on Theorem 5.1. In dimension 2 the pair of RB5 is a counterexample when a Cauchy surface is only required to be a hypersurface met exactly once by each inextendible timelike curve, as on pp. 1 and 4. Take $\{v=1-u^3\}$ in $M_2$ and its image $\{v=1-u\}$ in $M_1$. Along a future timelike curve $v+u^3$ increases strictly, from 0 to $\infty$ if the curve is inextendible, so it equals 1 exactly once; the same holds for $v+u$. The order isomorphism $h$ of RB5 matches the sets. The first curve has a null tangent at $u=0$. This choice alone does not address the spacelike assumption allowed on p. 4. The separate check below does. Kim (2013), p. 252, uses the topological definition, and its Theorem 3.2 keeps only the causal part of the statement.
  - This concerns the stated scope only. The later paper of the same author, pp. 3 and 12 above, says that the conformal conclusion does not hold in dimension 2. Nothing here affects dimension 3 or more under the hypotheses of A2 or A8.
- Bergman [@bergman2026products], final preprint p. 2, Definition 1.1(ii), (1.6) and the argument following (1.7), gives the obstruction in RB8. The six-event order is the standard example $S_3$ of order dimension 3, so it cannot embed in a product of two chains. The translation to light coordinates and the three-dimensional realization are local here. Order dimension and spacetime dimension are different quantities. The maintainer supplied two copies: the final preprint from eScholarship (15 PDF pages with its cover, SHA-256 `6408b494e06c1cf10882cd0781df5c1f5fb0110e5883eab9a46806bf5bdc5cdd`) and arXiv:2312.12615v4 (14 pages, SHA-256 `9a95fccd4392073e11feb27ebe37c748cb9c66f59b2f7b56efcbb48af16ddd25`). Claude read pp. 1–3 of both in extracted text on 2026-12-25. The locators are the same in each, on printed p. 2. Claude followed the proof that $\dim S_n=n$ for $n\ge3$ and noticed no gap. For $n=3$ it uses the same step as RB8: two indices cannot share one linear order.

RQ5 to RQ7 still belong to #353. RQ10 and the R1 locators still wait for the maintainer. **Locators checked by OpenAI Codex, still awaiting maintainer confirmation:** in A6, Lemma 3.21 and Definition 3.22, p. 26, and Definition 3.70, p. 42; in A7, §1.11, p. 16, for the Minkowski relation. The metric on p. 1402 of A2 was read again on the page image and agrees with R1.

#### RB6: what is sourced and what is local

The maintainer raised this limit on 2026-12-25 and supplied A2 and A3 again. Both files are byte-identical to the copies listed in R1. Claude reread A2, pp. 1401–1402, and all of A3 for this question.

| Part of RB6 | Origin |
| --- | --- |
| The metric, the cylinder with half-lines removed, and future but not past distinction of that example | A2, p. 1402. RB6 proves distinction again for its own spacetimes |
| Every event below the equator precedes every event of both slabs, so the two slabs can be exchanged without changing $\ll$ | A2, p. 1402, stated for its own two-dimensional example |
| Dimension is preserved under one-sided distinction | A3, Proposition 4, p. 3. The pairs of RB6 agree with it |
| Upper parts that stand on two legs, the factor $\mathbb R^k$, and the reflected gluing | Local |
| The order depends only on the pieces, including unbounded length near the edge (steps 1 to 3) | Local |
| Orientable against nonorientable for $n\ge3$; planar against nonplanar for $n=2$ | Local |

*What A3 adds.* It marks the boundary from the other side. For one-sided distinction it claims equal **dimension** only (Proposition 4). Proposition 24, p. 13, equates $N$-convergence with manifold convergence for past **and** future distinguishing spacetimes when the set of failures of strong causality is empty or locally manifold achronal. Page 12 explains where the two directions enter this convergence test. It displays no pair of spacetimes with isomorphic orders and different topology, and it does not say that none exists. So it neither proves nor contradicts RB6.

*State of the proof.* The full argument is written out in RB6. Claude checked it again on 2026-12-25, step by step: the gluing, the order in all three cases, causality, future distinction, and the topological difference. No gap was noticed. This is a recheck by the drafting assistant, not independent review. RB6 stays a local, unreviewed argument, and RQ15 stays open until an exact published counterpart is found or the lookup is ended.

#### RB7: literature and proof audit

On 2026-12-25 the maintainer supplied three papers, found that none proves RB7, and asked that a specialist audit of the gluing come before more searching. Claude read the relevant parts of each in extracted text, followed Madsen's reference to Müller and searched once more. Proofs in these sources were not checked. No source for the universal statement was found, and no novelty is claimed.

| Source | What it gives | Why it is not RB7 |
| --- | --- | --- |
| Surya [@surya2008topology], arXiv v2, p. 7 and p. 19 | Faithful embedding, which needs a match of number to volume, and a topological uniqueness **conjecture** for faithful embeddings | Background. No existence statement for an arbitrary finite order was found |
| Johnston [@johnston2025simpler], arXiv v1, p. 3 | An embedding as a map preserving the order both ways, the condition used here, with a numerical method for Minkowski space of dimensions 2 to 4 | A method with simulations, for Minkowski hosts only |
| Madsen [@madsen2026uniqueness], arXiv v1, Definition 2.6, pp. 3–4 and Theorem 4.18, p. 24 | For two well-conditioned embeddings into **globally hyperbolic** hosts of the same dimension, subject to the theorem's density and curvature-scale bound, the preprint states an approximate isometry on the open subdomains of Eq. (36). The definition alone gives no uniqueness conclusion | RB7 meets the order condition only, and its hosts are not globally hyperbolic. The two do not conflict |
| Müller [@muller2025hauptvermutung], arXiv v4, Theorem 3, p. 4, and Theorem 5, p. 6, cited by Madsen | Hosts far apart in one distance whose random finite orders have nearly equal probabilities | About probabilities in spatially compact Cauchy slabs, not about hosting a given order. Madsen, p. 31, describes explicit finite examples; in v4 the statements have the probabilistic form given here |
| Brightwell and Luczak [@brightwell2016mathematics], arXiv v1, p. 8 | Report that Felsner, Fishburn and Trotter (1999, not read) found a finite order that embeds in **no** Minkowski space of any dimension | Opposite direction |
| Meyer [@meyer2026boolean], arXiv v1, Theorem 6.1, p. 9 and conclusion of its proof, p. 10 | The 64 subsets of a six-element set, ordered by inclusion, embed in no Minkowski space of any dimension. This names an explicit example | Opposite direction. A recent preprint |

**Why the last two matter.** If they are right, RB7 is false when the hosts are limited to Minkowski spaces, even if every dimension is allowed. The specially built hosts are then needed, and RB8 has a stronger relative: one finite order can exclude *all* Minkowski hosts at once.

**A limit of the construction.** $M_C$ is never globally hyperbolic. Every $M_C$ has a strip whose part outside the rectangles is longer than it is wide. Choose center-line events $p,q$ strictly inside this free part, separated in time by more than the strip width. At their midpoint time every point across the width lies in the diamond by straight timelike segments. A sequence approaching one missing side there has no convergent subsequence: the strip is the entire connected component of the time slice there, and the limiting coordinate is absent. A limit in the spacetime would have to lie in this slice by continuity of $t$. The same sequence at fixed extra coordinates works in the product by projection. In dimension 2, **if the Cauchy surface is required to be noncompact**, global hyperbolicity can obstruct an embedding: by Theorem 3.6 of Kim (2013), read as a statement only, a globally hyperbolic host with noncompact Cauchy surfaces places the order inside two-dimensional Minkowski space, which $C_6$ does not fit (RB8). Whether every finite order has a globally hyperbolic host in some or every dimension is **not settled here**.

**Audit by the drafting assistant.** Claude worked through the proof again on 2026-12-25. The table is meant as a checklist for a specialist.

| Step | What must hold | Result of this pass |
| --- | --- | --- |
| Overlaps | The two overlaps of a strip are disjoint, and strips at one edge are disjoint | Holds. A strip is at least 8 high and each overlap has height 1; the widths are chosen with disjoint closures |
| Equivalence relation | Identifications are transitive without further gluing | Holds. A strip point meets at most one rectangle and a rectangle point at most one strip |
| Hausdorff quotient | The graph of each identification is closed in the product of the open pieces | Holds. A limit on the overlap's boundary lies at the inner end or sides seen from the rectangle, but only at the other end seen from the strip. These never correspond, so no sequence has two limits |
| Connected, second countable, time-oriented | $U_0$ joins all pieces; $t$ and $\partial_t$ agree on overlaps | Holds |
| Strong causality | For every neighborhood $U$, some smaller $V$ confines every causal curve with both endpoints in $V$ to $U$ | Holds by the nested boxes in RB7 and A6, Lemma 3.21(ii). Monotonicity limits elapsed time and the speed bound prevents reaching a spatial face of the larger box. A curve may leave and re-enter the smaller box |
| Order, forward | $x\prec y$ gives $x\ll y$ | Holds. Each sideways move is less than 1 in a time greater than 1 |
| Order, backward | A causal curve between listed events yields a chain in $C$ | Holds. The boundary of $U_x$ in $M_C$ consists of strip points at $t=10\ell(x)\pm2$. A future curve can cross only the upper ones. Beyond that level the only forward continuation to another rectangle is along that strip to its designated target. A strip to $U_0$ cannot lead to a listed event. Otherwise $\ell$ increases strictly at each transition, so only finitely many occur and transitivity gives the required comparison |
| Higher dimensions | The projection to $M_C$ keeps causal curves causal | Holds for the product metric |

No gap was noticed. This is a pass by the assistant that helped draft the proof, so it is **not** the specialist audit and gives no independent validation. The rows on the Hausdorff quotient and on the backward direction of the order are the ones to examine first. RQ16 stays open for RB7.

#### RB5 check with two spacelike Cauchy surfaces

This is a local argument about Kim (2008), arXiv v1, Theorem 5.6, p. 18, using the admissibility conditions on pp. 14–17. No claim is made about the journal version. Keep the two metrics and regions of RB5 but change the order isomorphism.

1. In $M_2$ take $\Sigma_2$ given by $v=-P(u)$, where $P(u)=u^3-u^2+u-1$. In $M_1$ take $\Sigma_1$ given by $v=1-u$. Both graphs are noncompact and spacelike since $P'(u)=3(u-1/3)^2+2/3>0$. The first lies strictly inside $M_2$ since $u^3-P(u)=u^2-u+1>0$.
2. Both are Cauchy. Along an inextendible future timelike curve in $M_2$, both coordinates increase. At the past end they have finite limits: each is bounded above by its value at a fixed later event, and $v>-u^3$ then bounds both below. The limit lies on the boundary, since an interior endpoint would permit extension. Thus $v+P(u)$ starts negative. At the future end at least one coordinate tends to infinity, since a finite limit would be interior. So $v+P(u)$ increases strictly through zero exactly once. For $M_1$ the same reasoning uses $v>-u$ and $v+u-1$.
3. Put $T(u)=\sqrt[3]{P(u)}$. This increasing homeomorphism of the line satisfies $T(u)<u$. Choose any increasing homeomorphism $a:[T(0),0]\to[-1,0]$ and extend by $a(T^k u)=a(u)-k$ for integers $k$. The endpoint prescriptions agree and the intervals tile the line: the iterates in either direction are monotone and a finite limit would be a fixed point. Thus $a$ is an increasing homeomorphism of the line.
4. Define $H(u,v)=(a(u),-a(\sqrt[3]{-v}))$. Both coordinate functions are increasing homeomorphisms. The condition $v>-u^3$ is exactly that the two output coordinates sum to a positive number. Hence $H$ carries $M_2$ onto $M_1$ and preserves and reflects both causal and chronological order. On $\Sigma_2$ the sum is $a(u)-a(T(u))=1$, so $H(\Sigma_2)=\Sigma_1$.
5. Consequently $H(J^\pm(p)\cap\Sigma_2)=J^\pm(H(p))\cap\Sigma_1$. The inverse gives surjectivity on both families of slices, and the bijection preserves and reflects inclusion. Thus the restriction is causally admissible even with both surfaces spacelike. RB5 still rules out **any** conformal diffeomorphism of the regions. No differentiability of the admissible bijection is assumed.

### Claims and classification: Phase R2

| Claim | Class | Limit |
| --- | --- | --- |
| RB1 | Established result (A6, §2.2) | Source proof not checked; the short reason is given |
| RB2, RB3, RB4 | Counterexamples to “order fixes duration, volume or metric”, and RB4 to the same with total volume added | Elementary. Expected to be standard |
| RB5 | Counterexample to “isomorphic orders imply conformally isometric” in dimension 2 | Not a counterexample to the theorems read with proofs in R1 (A2, Theorem 2; A8, Lemma 19), which exclude dimension 2. Like RA4, it rules out reading A7, Theorems 4.63 and 4.64, in dimension 2. Source pending (RQ14) |
| RB5 spacelike check | Local counterexample to the conformal conclusion of Kim (2008), Theorem 5.6, in dimension 2 | arXiv v1 only. Not independently reviewed. No change to the causal classification in Kim (2013) |
| RB6 | Counterexample to the same statement, and to its topological form, with one-sided distinction | The hypothesis of A2, Theorem 2, is not met. Starts from A2, p. 1402, but neither A2 nor A3 establishes it; the proof is local. Source pending (RQ15) |
| RB7 | Unclassified: source pending (RQ16) | Local construction, awaiting a specialist proof audit. The hosts are artificial, are not globally hyperbolic, and no physical meaning is claimed |
| RB8 | Counterexample to “every finite order in $1+2$ Minkowski space occurs in $1+1$”. Order obstruction sourced above (RQ16) | About two named hosts, not about dimension |

The arguments were worked by hand by the drafting assistant. No computation was run and nothing is independently reviewed. No originality is claimed for any item.

### Acceptance items of #352

| Item | Answer |
| --- | --- |
| Witness table | [Witness table](#witness-table) |
| A positive control | [Positive controls](#positive-controls), three |
| Classified, with “counterexample” only where the hypotheses hold and the conclusion fails | [Claims and classification: Phase R2](#claims-and-classification-phase-r2). Each names the statement it defeats |
| No code or sweeps; long arguments recorded as open | None was run. No argument was left out for length |

### State after Phase R2

Items 1 to 10 of #352 are answered, with the failures kept. #353 and #354 are not authorized and need separate instruction. Parent #349 stays open. No target is selected, nothing is activated, and there is no code or computation. The RCDS-004 record, its review packet, obligations E1–E6, the issue #185 bridge and review #187 are unchanged.

## Phase R3: what volume and counting add (issue #353)

**Planning only; not independently reviewed.** Dated 2026-12-25. The maintainer instructed this phase after #352 was merged and closed. It climbs the [access ledger](#access-ledger) one level at a time for [#353](https://github.com/cdcavell/RCDS/issues/353) and fills in the finite part of the property map. Order means $\le$ (RD4). $D$, $\eta$, $u$ and $v$ are as in [Phase R2](#conventions-for-this-phase).

**Result in brief.**

- **Volume on regions repairs what order loses, for strongly causal spacetimes.** Order together with the volume of every diamond fixes the metric (RC2). In dimension 2 the volumes also restore the smoothness that order alone loses (RC3).
- **It repairs nothing under one-sided distinction.** The two spacetimes of RB6 agree in order, in the volume of every Borel set, in every duration and in every sampling law, but not in topology (RC4). This inherits the provisional status of RB6.
- **Finitely many clock readings are not enough,** even with the total volume (RC5).
- **A bare count says nothing about volume** (RC6). With a known density a count *estimates* a volume, with a stated error, and never determines it (RC7).
- **One finite sampled order cannot always identify a geometric property of its host,** whatever its size (RC8). Some outcomes may exclude some hosts. One *infinite* sample, with its points numbered, does determine the geometry in the classes covered by two recent papers (RC9).
- **In the law theorem, “every sample size” cannot be cut to finitely many sizes** (RC10). For each size $K$ there are two spacetimes that are not isometric but give the same law for all samples of up to $K$ points.

**Stop condition met and reported.** Three levels work because the missing answer is supplied in another form: volume on every region, all durations, and the full sampling law. See the [report](#report-under-the-stop-condition-of-353).

The positive results for dimension 3 and above are published or follow quickly from published ones. No novelty is claimed for the local statements.

### Sources read for R3

All were read in extracted text on 2026-12-25. *Followed* is used as in R1 and is not an independent proof check.

| Label | Source and copy | Read | Proofs |
| --- | --- | --- | --- |
| A4 | Braun [@braun2026reconstruction], arXiv v1, the copy pinned in R1 | §§1 to 3, pp. 2–14 | Theorem 1.3, Lemma 3.2, Theorem 3.3, Lemma 3.7, Corollary 3.9 and §§3.3 and 3.4 followed, taking cited results as given |
| A5 | Surya [@surya2019causalset], arXiv v2, the copy pinned in R1 | pp. 12, 14, 16, 18–20, 25–26 | Review; none given |
| A6 | Minguzzi and Sánchez [@minguzzi2008causalhierarchy], the copy pinned in R0 | Figure 4, p. 19; Theorem 3.34, p. 30; §3.7.1, pp. 30–31 | Theorem 3.34 is credited there to a textbook, not proved |
| A7 | Minguzzi [@minguzzi2019causality], the copy pinned in R1 | p. 108, on the measure of $\partial I^+(p)$ | Not needed |
| A9 | Bombelli (2000) [@bombelli2000statistical], arXiv v2, 22 pages, SHA-256 `d25ea7c51f579fbfed6a24a056993f76efc320359f9685fa8ddb94e03180e7fb` | §§I to III, pp. 2–8 | Statements read. Equations (3) and (4), p. 4, are the binomial law and its Poisson limit |
| A10 | Müller [@muller2025hauptvermutung], arXiv v4, the copy pinned in R2 | pp. 1–7 | Theorems 1 to 3 read; not verified |

**Not read.** The published form of A4, so differences from v1 are unknown. Brightwell and Gregory (1991), which A4, p. 3, names for recovering time separation from sampled orders. No textbook on probability was opened (RQ19).

### Checking the two theorems of Braun

**Theorem 1.3, p. 3** (order and volume). A map between distinguishing spacetimes of the same dimension, at least 3, is a smooth isometry if and only if it is a volume-preserving chronological isomorphism.

| Step | What it uses | Result of this pass |
| --- | --- | --- |
| The map $\iota$ is a smooth conformal isometry, $\iota^*g'=\Sigma^2g$ | Theorem 1.1 of A4, cited from A1 and A2 | Inherits the R1 verdicts: proof read for $n=4$ (A2), and for strongly causal spacetimes with $n\ge3$ (A8, Lemma 19, with the coordinate step of RQ11). Open here otherwise |
| “Volume-preserving” makes sense | $\iota$ is a homeomorphism, so it matches Borel sets | Holds, but only after the first step |
| $\mathrm{vol}_g=\mathrm{vol}_{\iota^*g'}=\mathrm{vol}_{\Sigma^2g}=\Sigma^d\,\mathrm{vol}_g$ | Change of variables, Lemma 2.2, p. 7 | Holds with $\lvert\Sigma\rvert^d$. Only $\Sigma^2$ matters, so take $\Sigma>0$ |
| $\Sigma=1$ everywhere | $\Sigma$ is continuous and every nonempty open set has positive volume | Holds |
| “Only if” is “trivially true” | An isometry preserves $\ll$ | **Fails as printed.** Definition 2.11, p. 9, lets an isometry reverse time. Then $t\mapsto-t$ on Minkowski space is an isometry that reverses $\ll$. It holds with RD8. R1 noted the same for Theorem 1.1 |

**Theorem 1.4, p. 4** (the law of the sampled order). Let $X_1,X_2,\dots$ be independent samples from the normalized volume, and let $C^k$ be the 0–1 matrix that says which $X_i\ll X_j$. If $C^k$ has the same law in both spacetimes for **every** $k$, the spacetimes are smoothly isometric.

*Everything supplied:*

| Input | Where | What it does |
| --- | --- | --- |
| Finite volume | p. 4 | Makes the normalized volume a probability |
| **Equal** total volume $\lambda$ | p. 4 | Restores the scale, which no law contains (RC7) |
| Equal dimension, at least 3 | Convention, p. 2 | Needed to cite Theorem 1.1 |
| Causal continuity: distinguishing and reflecting | Definitions 2.4 to 2.6, p. 8 | Extends the map from the sample to all events. By the causal ladder (A6, Figure 4, p. 19) it implies strong causality |
| Future chronocompleteness: an increasing sequence for $\ll$ with an upper bound in the spacetime converges | Definition 2.8, p. 8 | The same. It holds for globally hyperbolic spacetimes (Lemma 2.10, p. 9) |
| Independent samples from the normalized volume | Eq. (1.2), p. 3 | This is where volume enters |
| Labels: entry $(i,j)$ of $C^k$ is about the $i$-th and $j$-th sample | Eq. (1.3), p. 4; Remark 3.10, p. 14 | Matches the samples of the two spacetimes one by one |
| The law itself, for every $k$ | Eq. (1.4), p. 4 | An exact probability distribution, not data |
| Both orders come from spacetimes (RH4) | Throughout | As in every row of the property map |

*How the proof runs.* The laws for all $k$ give one law on infinite matrices. Almost every infinite sample is dense and has the right frequencies (Lemma 3.7 and Corollary 3.9, p. 12). So some sample in one spacetime and some sample in the other have the same matrix. Matching them gives a map between dense sets that keeps $\ll$. It extends to all events (Theorem 3.3, p. 11). The frequencies make it volume-preserving, and Theorem 1.3 applies. No gap was noticed.

*Remarks.*

- The “only if” half has the same time-orientation problem as above. Reversing time replaces each matrix by its transpose. With RD8 the half holds.
- Printing slips, none of which affects the argument: Definition 2.9(b), p. 9, asks $I^+(x)\cap I^-(y)$ to be compact where $J$ is meant; Definition 2.11(b) puts $\Sigma$ on $M'$, while it is used on $M$; and the proof of Theorem 3.3 uses reflectivity of $M'$ where $M$ is printed.
- The dimension enters the proof, as far as noticed, only through Theorem 1.1. If so, equal dimension follows from A3, Proposition 4, and RC3 would cover $n=2$. This is a local remark, not a claim of the source.

### Volume on regions

**RC1. Order and a measure on every Borel set (RL3a).** Where R1 has a positive given-map row for light-cone structure, an order isomorphism that also preserves the volume of every Borel set is an isometry (RD8). This is Theorem 1.3 above, with RA1 to pass from $\le$ to $\ll$. The remaining open class is that of RQ11.

**RC2. Diamond volumes are enough (RL3b), strongly causal, same dimension $n\ge3$.** Let $h$ be an order isomorphism with $\mathrm{vol}_{g'}(I^+(hp)\cap I^-(hq))=\mathrm{vol}_g(I^+(p)\cap I^-(q))$ for all $p,q$. Then $h$ is an isometry.

*Argument.* By R1, $h$ is a smooth conformal isometry, $h^*g'=\Sigma^2g$ with $\Sigma>0$. By RA1 it carries diamonds onto diamonds. So $\int_{I^+(p)\cap I^-(q)}(\Sigma^n-1)\,d\mathrm{vol}_g=0$ for every diamond of finite volume. Suppose $\Sigma(x)>1$. Then $\Sigma>1$ on a neighborhood of $x$ with compact closure. By strong causality this neighborhood contains a diamond around $x$ (RA3), whose volume is finite and positive. The integral is then positive, a contradiction. The case $\Sigma(x)<1$ is the same.

- *Regions need not be named (RH10).* The diamonds are defined from the order by RA1. Only their numbers are supplied.
- *Units (RH11).* If the volumes match only up to one common positive constant $c$, the same argument gives $\Sigma^n=c$. The metric is then fixed up to a constant scale.
- For $n\ne4$ this rests on A8, Lemma 19, as in R1.

**RC3. The same in dimension 2.** Let $M,M'$ be strongly causal of dimension 2 and $h$ an order isomorphism that preserves the volume of every diamond. Then $h$ is a smooth isometry.

*Argument.*

1. *Local form.* $h$ is a homeomorphism (RA3). Around $x$ choose an open set $U$ with coordinates that map it onto an open rectangle, in which the null lines are $u=$ const and $v=$ const, both increasing strictly on future timelike curves. Such coordinates come from taking a local first integral with nonzero differential for each smooth null line field. The fields are transverse, so these functions are coordinates after shrinking the neighborhood and choosing their signs. Choose $U'$ around $h(x)$ in the same way. By strong causality (A6, Lemma 3.21(ii)) there are neighborhoods $V\subseteq U$ of $x$ and $V'\subseteq U'$ of $h(x)$ such that every causal curve with both ends in $V$ stays in $U$, and the same for $V',U'$. Since $h$ is continuous, some closed rectangle $B=[a_1,a_2]\times[b_1,b_2]$ with $x$ in its interior satisfies $B\subseteq V$ and $h(B)\subseteq V'$. For two events of $B$, every causal curve between them stays in $U$, where both coordinates never decrease along it. So for them $\le$ is the coordinatewise order and $\ll$ is strict increase in both coordinates. All causal curves between them stay in the rectangle they span, hence in $B$. For events of $h(B)$ the same holds inside $U'$: the order is coordinatewise, and causal curves between them stay in the rectangle they span in $U'$.
2. *Null lines go to null lines.* By RA1, $h$ preserves the relation $\to$. The points of a null segment in $B$ are pairwise related by $\to$. Points of a coordinate box that are pairwise related by $\to$ lie on one null line. So each null segment goes into a null line. A horizontal and a vertical segment through one point go to different families. Choose one point on each segment away from the intersection. They differ in both coordinates, so they are incomparable or timelike related. If the images lay on the same null line they would be distinct and null related, contradicting RA1 applied to the inverse. Every vertical segment of $B$ meets every horizontal one, so the choice is the same throughout $B$. After renaming the target coordinates if needed, $h(u,v)=(f(u),k(v))$ with $f$ and $k$ continuous and strictly increasing. So $h(B)$ is the closed rectangle $f([a_1,a_2])\times k([b_1,b_2])$.
3. *Volumes give smoothness.* Write the volume as $\omega\,du\,dv$ and $\omega'\,du'\,dv'$, with $\omega,\omega'$ smooth and positive. The diamond between two corners is the whole open coordinate box, by step 1. Fix a nondegenerate closed $v$-interval $J$ inside the box and put $W(u)=\int_J\omega\,dv$, $W'(u')=\int_{k(J)}\omega'\,dv'$. Equal volumes say $\int_a^uW=\int_{f(a)}^{f(u)}W'$. Each integral as a function of its upper limit is smooth with positive derivative. Compose the first primitive with the smooth inverse of the second. So $f$ is smooth with positive derivative. The same holds for $k$.
4. *From boxes to the whole spacetime.* $h$ is one map defined on all of $M$, so nothing has to be glued. Smoothness and an invertible derivative are local properties. The interiors of the rectangles $B$ cover $M$, and steps 1 to 3 give both properties on each. Different rectangles may use different $f$ and $k$. A smooth bijection with invertible derivative everywhere is a diffeomorphism.
5. *Isometry.* In these coordinates both $g$ and $h^*g^\prime$ have zero diagonal and a mixed coefficient of the same sign, since the coordinate null directions are future directed. The absolute value of that coefficient is the volume density. The densities agree on integration over every subrectangle, hence pointwise by continuity. Thus the metrics agree.

So the ambiguity of RB5 disappears at this level: no order isomorphism between $\{v>-u\}$ and $\{v>-u^3\}$ preserves all diamond volumes, since these regions are not even conformally isometric. Without volumes the map $(u,v)\mapsto(u^3,v)$ is allowed.

**RC4. One-sided distinction is not repaired by any of these.** **Conditional on RB6**, whose proof is local and unreviewed.

*The map.* Take $h:X\to X'$ of RB6 (or $Y\to Y'$ for $n=2$). Every event of $X$ has exactly one representative, either in the lower part $P\times\mathbb R^k$ ($t<0$) or in the upper part $W\times\mathbb R^k$ ($t\ge0$, edge included). The same holds for $X'$. $h$ sends the event with a given representative to the event of $X'$ with the **same** representative. The gluing identifies only collar names, which have $t<0$ and stand for lower events. It never identifies two representatives, so $h$ is a well-defined bijection. It is not the identity in collar names: on the second leg it reads $(t,x,y)\mapsto(t,x,\rho y)$ for $t<0$, and it is discontinuous at edge events with $y_1\ne0$. Neither fact matters below, because nothing uses continuity. RB6, steps 1 to 3, shows that $h$ preserves $\le$ and $\ll$ both ways. Besides the order, $h$ preserves:

- *the volume of every Borel set.* The lower part is open and the upper part is its closed complement, in $X$ and in $X'$. On each part $h$ is a homeomorphism onto the matching part, so $h$ and its inverse are Borel maps. On the open sets $t<0$ and $t>0$ it is an isometry, since the metric in the representatives is the same. The edge $t=0$ is a smooth hypersurface in each spacetime, so it has volume zero. Adding the two parts gives the claim;
- *every duration $d(p,q)$.* If both events are lower, or both upper, all causal curves between them stay in that part, so $d$ is the same. If $p$ is lower and $q$ is upper with $p\le q$, step 2 of RB6 gives timelike curves of arbitrarily large length from $p$ to every edge event. So $d(p,q)=\infty$ in both. Otherwise $d=0$ in both.

Yet the two spacetimes are not homeomorphic.

*Finite total volume.* Take $\psi=\exp(-t^2-\lvert y\rvert^2)$ and multiply both metrics by $\psi^2$, omitting $y$ in dimension two. This respects the gluings and keeps the order. The density $\psi^n\sqrt{c(t)^2+1/4}$ is integrable since the spatial $x$ widths are bounded and $c$ grows at most exponentially. For fixed endpoints the RB6 lifts keep $y$ on a bounded segment and $t$ between the starting time and zero up to the edge. Thus $\psi$ has a uniform positive lower bound throughout the winding portion, so its lengths remain unbounded. Everything above still holds. By RC7 all sampling laws agree as well.

So for future (or past) distinguishing spacetimes, topology, light-cone structure and the metric stay **underdetermined, provisionally**, at levels RL2 to RL4, at RL5b, and with all of them together. On the same condition, future distinction cannot replace strong causality of the source in A6, Theorem 3.34.

For A4, Theorem 1.4, the example only tests replacing **both** causal continuity and future chronocompleteness by future distinction. In $X$ and $X'$ the lower events $(t,x,y)=(-1/j,0,0)$ increase chronologically along a timelike line and precede any fixed edge event by RB6, step 2. They cannot converge. A limit would have $t=0$, but neither open collar contains the cylinder residue $x=0$. Thus both spaces fail Definition 2.8 of A4 (p. 8). Whether future distinction suffices with future chronocompleteness retained does not follow from this pair. A gap in RB6 would reopen every one of these verdicts. Below they are marked *provisional (RC4)*.

### Total volume and a few durations

**What total volume (RL2) adds.** If two metrics are known to differ by a **constant** factor, a finite total volume fixes the constant. That removes the ambiguity of RB2, and only that one. RB4 shows that a position-dependent factor remains. RB5 and RB6 remain too: conformal factors can give both members of each pair the same finite total without changing order, topology or conformal class.

**RC5. Finitely many durations (RL4) leave the metric open.** Take any finite list of pairs in the diamond $(D,\eta)$, $n\ge2$. There is a metric $g'$ on $D$ with the same order, the same total volume and the same $d$ on every listed pair, and $(D,g')$ is not isometric to $(D,\eta)$.

*Argument.* Let $K$ be the union of the sets $J^+(p)\cap J^-(q)$ over the listed pairs. It is compact, since $(D,\eta)$ is globally hyperbolic, and every causal curve between listed events lies in it. $D$ is not compact, so $D\setminus K$ contains two disjoint small balls. Let $\varphi_1,\varphi_2\ge0$ be nonzero smooth functions supported in them. Put $w=1+s\varphi_1-r\varphi_2$ and
$$g'=w^{4/(n-2)}\eta\ \ (n\ge3),\qquad g'=e^{2(w-1)}\eta\ \ (n=2).$$
For small $s>0$, a small $r>0$ makes the total volume equal to that of $\eta$, by continuity. Indeed the volume density relative to flat volume is $w^{2n/(n-2)}$ or $e^{2(w-1)}$, respectively. At $s=0$ any fixed small positive $r$ lowers the total strictly, which persists for small $s>0$, while $r=0$ raises it. The order is the same by RB1. The metric is unchanged on $K$, so the listed durations are the same, and so are the volumes of the listed diamonds. The scalar curvature of $g'$ is a nonvanishing factor times $\square w$, with $\square$ the wave operator of $\eta$. If it vanished everywhere, $w-1$ would be a solution of the wave equation with compact support. Its data vanish at early times, so it would be zero everywhere, which it is not. So $g'$ is not flat, and $\eta$ is.

*All pairs.* If **every** time separation is supplied, A6, Theorem 3.34, p. 30, gives an isometry: same dimension, one spacetime strongly causal, and a map onto that preserves $d$. The proof was not read. It follows that no order isomorphism between the two metrics above preserves all of $d$. So durations of unlisted pairs are underdetermined too. Whether an infinite but smaller list suffices was not studied.

### Counting and sampling

**RC6. A bare count carries no volume (RL1).** Let $F\subset D$ be any finite set. For $\lambda>0$ the pairs $((D,\eta),F)$ and $((D,\lambda^2\eta),F)$ have the same order and the same number of events. The total volumes are $V$ and $\lambda^nV$. So one count is compatible with **every** positive volume. Durations scale by $\lambda$, which is the effect seen in [E5(iii)](https://github.com/cdcavell/RCDS/blob/c28da75dc055923b0b2da36c9bc600bb4aa7476b/docs/investigations/RCDS-004.md#e5-controls), but this argument does not use E5(iii). In the 1987 letter “volume is number” is a [postulate](https://github.com/cdcavell/RCDS/blob/c28da75dc055923b0b2da36c9bc600bb4aa7476b/docs/rcds-004-preliminary-definitions.md#what-the-letter-says-by-item).

**RC7. With a sampling law, a count estimates volume.** Two models must be kept apart. In both, the region $A$ is fixed **before** sampling.

| Model | Supplied | Law of the count $N(A)$ | Estimate and error | What stays unknown |
| --- | --- | --- | --- | --- |
| Fixed number $k$ of independent samples from normalized volume (A9, Eqs. (1) to (3), p. 4) | Finite total $V$ of unknown value and uniform sampling | Binomial with $p=\mathrm{vol}(A)/V$ | $N(A)/k$ has mean $p$ and standard deviation $\sqrt{p(1-p)/k}$ | The total $V$. If $V$ is supplied, $VN(A)/k$ estimates volume |
| Poisson sampling at density $\rho$ (A9, Eq. (4), p. 4, as a limit; A5, pp. 14–18) | $\rho$ | Poisson with mean $\rho\,\mathrm{vol}(A)$ | $N(A)/\rho$ has mean $\mathrm{vol}(A)$ and standard deviation $\sqrt{\mathrm{vol}(A)/\rho}$; relative standard deviation for positive volume $1/\sqrt{\rho\,\mathrm{vol}(A)}$ | If $\rho$ is not supplied, only the product $\rho\,\mathrm{vol}(A)$ |

- *Size of the error.* A relative standard deviation of 10% needs an expected count of 100, and 1% needs 10,000.
- *A bound.* Chebyshev's inequality gives $P(\lvert N(A)/\rho-\mathrm{vol}(A)\rvert\ge\varepsilon)\le\mathrm{vol}(A)/(\rho\varepsilon^2)$. The binomial variance is the sum of $k$ equal variances $p(1-p)$ of independent indicators. The Poisson variance equals its mean. These are textbook facts (RQ19).
- *Estimated, never determined.* For $\mathrm{vol}(A)>0$ every value $0,1,2,\dots$ of a Poisson count has positive probability. So no count excludes any positive volume. The average being right does not make a single count exact.
- *Naming the region from the sample.* With $k$ independent samples, given $X_i=p$ and $X_j=q$, the number of other samples between them is binomial with $k-2$ trials and $p=\mathrm{vol}(I^+(p)\cap I^-(q))/V$. This works for a pair of labels chosen in advance. If the pair is chosen **after** looking, for example because its interval is the largest, this law need not apply.
- *$\le$ or $\ll$.* For distinct sample indices the entries agree almost surely. The diagonal is fixed by convention ($1$ for $\le$, $0$ for $\ll$). $\partial I^+(p)$ has volume zero (A7, p. 108; A6, p. 31, for the comparable measures there), so almost surely no two sampled events are related by $\le$ but not by $\ll$.

*The law sees only the order and the normalized volume.* Suppose a bijection $h$ preserves $\ll$ both ways, is Borel in both directions, and matches the **normalized** volumes. Then $h(X_i)$ has the law of the samples in the second spacetime and gives the same matrix. So the laws of $C^k$ agree for every $k$. Two uses:

- $(D,\eta)$ and $(D,4\eta)$ have the same laws for every $k$ and are not isometric (RB2). So **equal total volume** in A4, Theorem 1.4, is a real input.
- The pair of RC4 has the same laws for every $k$, on the same condition as RC4.

**RC8. One finite sampled order cannot always identify its host.** Let $X$ be a causal spacetime of finite volume, of any dimension $n\ge2$. For every $k$, the outcome $X_1\ll X_2\ll\dots\ll X_k$ has positive probability. *Reason:* the set of such $k$-tuples is open, because $\ll$ is open, and it is not empty, because it contains $k$ successive points of a timelike curve. A9, p. 7, uses the chain in a similar way.

So the chain of $k$ events can come from every such host. A rule that reads one sampled order of size $k$ must give the same answer on that outcome. It is therefore wrong with positive probability for one of any two hosts that differ in the property asked about. This holds for dimension, topology, conformal structure, duration, volume and metric. With the total volume supplied, the argument applies only to properties that still vary among hosts of that volume, such as the metric (RC5). Other outcomes may exclude some hosts. Statistical confidence between *stated* candidates is a different matter, and can be high.

**RC9. One infinite sample, with its points numbered, is enough in two published classes.**

- *A10, Theorem 2, p. 3 (“countable Hauptvermutung”).* For spatially compact Cauchy slabs of **unit volume**, at most one, up to isometry, can produce a given order on $\mathbb N$ through a sequence that satisfies the volume law of Eq. (1), p. 2. This is a statement about one sequence, not about probabilities. No condition on dimension is printed. The proof cites the conformal theorem, so it needs that theorem's conditions, or RC3 for $n=2$. The proof was read and not verified.
- *A4, read off its proof.* If one generic sequence in $M$ and one in $M'$ have the same infinite matrix, §§3.3 and 3.4 already give the isometry. So under the hypotheses of Theorem 1.4, two spacetimes that are not isometric give disjoint sets of matrices of generic sequences. In each spacetime the sampled sequence is generic almost surely. A4 does not state this form.

Consequence for growing samples: for two **fixed** spacetimes in the class of A4 that are not isometric, some test based on the first $k$ samples has error probabilities that tend to 0 as $k\to\infty$. By A4, Theorem 1.4, some finite matrix has different probabilities in the two hosts. Split the sample into disjoint independent blocks of that size and compare the frequency of this matrix with the midpoint of those probabilities. RC7 gives a variance tending to zero and hence the claim by Chebyshev. There is no uniform rate over all pairs. At each size RC10 gives a pair with identical laws, so the two testing errors sum to one.

*What the numbering does.* The frequency of samples in a region is a limit along the numbering. If the infinite set is given **without** it, an order isomorphism between two dense samples still extends to a chronological isomorphism (A4, Corollary 3.4, p. 11), so conformal structure is kept. Whether volume is kept was not settled (RQ18).

**RC10. Finitely many sample sizes are not enough.** For every $n\ge2$ and every positive integer $K$ there are two globally hyperbolic metrics on $D$ with the same order and the same finite total volume that are **not isometric**, although the laws of $C^k$ agree for every $k\le K$.

*Argument.*

1. The law for size $K$ fixes the laws for smaller sizes: use the first $k$ samples. It consists of at most $N=2^{K^2}$ numbers.
2. Put $m=N+2$. In disjoint small balls of $D$ place translates $\varphi_1,\dots,\varphi_m$ of one nonzero smooth function $\varphi\ge0$ of compact support. For $\varepsilon>s_1>s_2>\dots>s_m>0$ let $g_s$ be the metric of RC5 with $w=1+\sum_is_i\varphi_i$. By RB1 all $g_s$ have the order of $\eta$ and are globally hyperbolic.
3. Write $a_s$ for the volume density relative to flat volume and $V_s$ for its integral. Each matrix probability integrates its fixed order indicator on $D^K$ against $V_s^{-K}\prod_{i=1}^K a_s(x_i)$. The densities are uniformly bounded for bounded parameters and $V_s$ is bounded away from zero. Continuity follows by dominated convergence. They give a continuous map from an open subset of $\mathbb R^m$ to $\mathbb R^{N+1}$. Since $m>N+1$, it is not injective. Otherwise appending a zero coordinate would give a continuous injection into $\mathbb R^m$ whose image lies in a hyperplane, contradicting invariance of domain. So there are $s\ne s'$ with equal total volume and equal laws up to size $K$.
4. $g_s$ and $g_{s'}$ are not isometric, because $s$ can be recovered from the scalar curvature $R$, as follows.

*Recovering $s$.* Choose $\varepsilon$ with $\varepsilon\max\varphi<\tfrac14$.

- *Curvature in one ball.* $R=0$ outside the balls. At the point of ball $i$ that corresponds to $z$, $\lvert R\rvert=F(s_i,z)$. Here $F(s,z)=c_n\,s\,\lvert\square\varphi(z)\rvert\,(1+s\varphi(z))^{-(n+2)/(n-2)}$ with $c_n=4(n-1)/(n-2)$ for $n\ge3$, and $F(s,z)=2s\,\lvert\square\varphi(z)\rvert\,e^{-2s\varphi(z)}$ for $n=2$. Where $\square\varphi(z)\ne0$, the derivative in $s$ has the sign of $1-\frac{4}{n-2}s\varphi(z)$, or of $1-2s\varphi(z)$ for $n=2$. Both are positive by the choice of $\varepsilon$. So $F$ increases strictly in $s$ where $\square\varphi(z)\ne0$ and is identically zero elsewhere.
- *Components.* Let $G_1,G_2,\dots$ be the connected components of $\{\square\varphi\ne0\}$. There is at least one, by the wave equation argument in RC5, and there may be infinitely many. They do not depend on $i$ or $s$. Put $\sigma_j(s)=\sup_{G_j}F(s,\cdot)$. The supremum is attained inside $G_j$, because $\overline{G_j}$ is compact and $F=0$ on its boundary. So $\sigma_j$ is positive and strictly increasing in $s$.
- *Finiteness.* For fixed $s$ and $\delta>0$ only finitely many $j$ have $\sigma_j(s)\ge\delta$. The set $\{F(s,\cdot)\ge\delta\}$ is compact and covered by the disjoint open sets $G_j$, so it meets finitely many. Hence $\tau(s)=\max_j\sigma_j(s)$ exists. It is strictly increasing: if $s<s'$ and $\tau(s)=\sigma_j(s)$, then $\tau(s')\ge\sigma_j(s')>\tau(s)$.
- *The invariant.* Let $\Lambda(s)$ be the multiset of all values $\sigma_j(s_i)$, over all $i$ and $j$. Values from different balls or components may coincide, and are then counted with multiplicity. The components of $\{R\ne0\}$ for $g_s$ are exactly the copies of $G_j$ in ball $i$. An isometry, time-reversing or not, preserves $R$. It therefore carries these components one to one onto those of the other metric, with the same suprema. So isometric metrics have $\Lambda(s)=\Lambda(s')$.
- *Recovery.* Suppose $\Lambda(s)=\Lambda(s')$. Since $s_1$ is the largest entry and $\tau$ increases, the largest element of $\Lambda(s)$ is $\tau(s_1)$. So $\tau(s_1)=\tau(s'_1)$ and $s_1=s'_1$. The multiset $\{\sigma_j(s_1)\}_j$ is then the same for both. Every multiplicity is finite, so it can be subtracted from both sides. What is left are the values from $s_2>\dots>s_m$ and $s'_2>\dots>s'_m$, and the step repeats. After $m$ steps $s=s'$.

The subtraction uses the whole known multiset of $s_1$, so overlaps between the ranges of different balls do no harm. Since $s\ne s'$ in step 3, the two metrics are not isometric.

For $n\ge3$ both metrics satisfy every hypothesis of A4, Theorem 1.4. So some larger size tells them apart, but no fixed finite list of sizes works for the whole class. The laws without labels agree up to size $K$ as well, since they are functions of the labeled ones.

*Compared with published work.* A9, p. 7, notes that finitely many probabilities cannot capture an infinite-dimensional space of geometries, which is the idea made precise here. It does not conflict with conjecture (ii) of A9, p. 8, where the size may depend on the family. A10, Theorem 3, p. 4, gives spacetimes far apart in one distance whose laws for one size are *nearly* equal. RC10 gives equality, with no claim about distance.

### Completed ledger

*Provisional (RC4)* marks an entry that depends on the unreviewed construction RB6.

| Level | Ambiguity removed | Ambiguity left | Assumed | Source or argument |
| --- | --- | --- | --- | --- |
| **RL0**, complete order | See the [R1](#property-map-continuum-order-alone) and [R2](#property-map-after-phase-r2) tables | Duration, volume, metric; also conformal structure for $n=2$; also topology under one-sided distinction | RH4, a causality condition | R1, R2 |
| **RL1**, plus a finite count | None | All of the above, and every volume | — | RS5, RC6 |
| **RL2**, plus total volume | A constant scale | A position-dependent factor, hence duration and metric. The RB5 and RB6 cases | Finite volume, unit | RB4 and the paragraph before RC5 |
| **RL3a**, plus volume on every Borel set | The whole conformal factor | One-sided distinction, provisional (RC4); the class of RQ11 | The measure; distinction with $n=4$, or strong causality with $n\ge2$ | A4, Theorem 1.3; RC1, RC3, RC4 |
| **RL3b**, plus the volume of each diamond | The whole conformal factor; for $n=2$ also the smooth structure | One-sided distinction, provisional (RC4). A common constant if the unit is unknown | One number per pair; strong causality; same dimension | RC2, RC3, RC4 |
| **RL4**, plus finitely many durations | The values listed | Metric, and unlisted durations, even with the total volume | Marks on the listed events (RH6) | RC5 |
| RL4 with **all** durations | Everything | One-sided distinction, provisional (RC4) | Same dimension, one spacetime strongly causal | A6, Theorem 3.34, proof not read; RC4 |
| **RL5a**, one sampled order, sampling law, known density | None with certainty. Volumes of regions fixed in advance are **estimated** | Every property in the map except precedence among the listed events | Independent uniform samples; density; region or labels chosen before looking | RC7, RC8 |
| RL5a, one **infinite** numbered sample | Everything, almost surely | Nothing in the stated classes. Outside them open | Numbering, total volume, and the class | A10, Theorem 2; A4 (RC9) |
| **RL5b**, laws for sizes up to $K$ | At most finitely many numbers | Metric, even with order and total volume | As in the next row | RC10 |
| RL5b, law for **every** size | Everything | The total volume, unless supplied. One-sided distinction, provisional (RC4) | The inputs listed for Theorem 1.4 | A4, Theorem 1.4; RC4, RC7 |

### Report under the stop condition of #353

#353 asks to stop and report if a level only works because the answer was supplied. That is the case, in different degrees, at three levels.

1. **RL3a and RL3b.** A metric is its conformal class together with one positive function, the volume density. For strongly causal spacetimes of the same dimension $n\ge3$, order gives the first under the R1 qualifications. In dimension two order alone need not do so (RB5). RC3 uses the volumes to obtain smoothness as well. A volume for every Borel set *is* the second. So “order plus volume gives geometry” adds the missing function by hand. RL3b supplies the same function as limits over small diamonds.
2. **All durations.** $d$ on all pairs already contains $\ll$ (A6, Proposition 2.24(1), p. 13) and the lengths of curves in the small.
3. **RL5b for every size.** The laws for all $k$ are one probability law on infinite matrices. Almost every matrix drawn from it contains the order on a dense set and the volume of every diamond as a frequency. Under the hypotheses of A4, Theorem 1.4, this encodes RL0 and normalized RL3b in another form, and the total volume is a separate input.

Each reconstruction depends on its own hypotheses. The inputs are **equivalent** for determining the isometry class only where the corresponding arguments all apply. They do not show that geometry comes from order or from finite counting. The levels that supply less (RL1, RL2, finitely many durations, one finite sample, finitely many sizes) all fail to fix the metric.

### Property map: finite orders

This table supersedes the finite table of the [R0 property map](#property-map), which is kept as recorded. The reading is RL0: the order on finitely many listed events. Hosts are globally hyperbolic, with RH4 supplied. By RS3 no procedure exists for an underdetermined row.

**Witnesses, for every $k\ge1$.** A chain of $k$ events lies on a timelike curve of any host. So any two hosts share the reading “chain of $k$ events”.

| Property | Compared by | Verdict | Pair, each with a chain of $k$ events | Origin of the information |
| --- | --- | --- | --- | --- |
| Causal precedence | Equality along $h$ | **Recoverable, by definition** | — | The order. It is the reading itself |
| Light-cone structure | Host, RD7 | **Underdetermined** | Minkowski space $\mathbb R^n$ and the flat cylinder $\mathbb R\times S^1\times\mathbb R^{n-2}$. Not even homeomorphic | Not recoverable |
| Topology | Host, RD6 | **Underdetermined** | The same pair | Not recoverable |
| Dimension | Host | **Underdetermined** | Minkowski spaces of dimensions 2 and 3 | Not recoverable |
| Duration | Pairs in $F$; $k\ge2$ | **Underdetermined** | One chain for $\ll$ in $(D,\eta)$ and in $(D,4\eta)$. The only order isomorphism doubles every positive duration | Not recoverable |
| Volume | Host total, or diamonds between listed events with $k\ge2$ | **Underdetermined** | The same pair. Volumes are multiplied by $2^n$ | Not recoverable |
| Full metric geometry | Host; placed (RD12) | **Underdetermined** | The same pair. A placed isometry would be a host isometry | Not recoverable |

*The cylinder.* Its relation is the image of the Minkowski one. $t$ increases along causal curves, so it is causal. $J^+(p)\cap J^-(q)$ is the image of finitely many compact Minkowski diamonds, so it is compact.

*Scope.* These pairs show that **some** finite order of each size fails to decide. That is what RD11 asks for. RB7 says more, that **every** finite order fails to decide between dimensions among strongly causal hosts, but it is provisional and its hosts are not globally hyperbolic. A finite order can still exclude a *named* host (RB8).

**At the higher levels, for one finite sample.** A count adds nothing (RS5). A supplied total volume settles that one number and nothing else in the table except by assumption. A supplied density gives estimates (RC7). RC8 shows that all rows except the first stay undecided with certainty.

### Finite versus continuum

For each continuum verdict of R1: does it survive for one finite sample, for one growing sample, or only for the full law? *Growing* means one infinite sample with its points numbered. The last two columns also use the normalized volume built into the sampling, so they are **not** order-alone results. “Class C” means the hypotheses of A4, Theorem 1.4, or for growing samples also those of A10, Theorem 2.

| Continuum verdict, from the complete order | One finite sample | One growing sample | Full law, every size |
| --- | --- | --- | --- |
| Precedence, by definition | Yes, on the listed events only | On the sampled events | As probabilities only. A law contains no particular events |
| $\le$ determines $\ll$ (RA1) | **No** by a rule (RS2). For random samples the two agree almost surely off the diagonal (RC7), so nothing needs to be recovered | The same | The same |
| Topology, strongly causal (RA3) | **No** (RC8, finite table) | Yes in class C (RC9). Otherwise open | Yes in class C. Otherwise open |
| Topology and conformal structure, $n=4$, distinguishing (A2) | **No** | Yes in class C. Otherwise open | Yes in class C. Otherwise open |
| Dimension, one-sided distinction (A3, Proposition 4) | **No** | Open here. A10, Theorem 2, prints no condition on dimension, but its proof cites the conformal theorem, which assumes equal dimension above 2 | Open here. A4 assumes equal dimension |
| Conformal structure, strongly causal, $n\ge3$ (A8) | **No** | Yes in class C. Otherwise open | Yes in class C. Otherwise open |
| Duration, volume, metric: *underdetermined* by order | Still underdetermined | **Changes to recoverable** in class C with the total volume supplied. This comes from sampling, not from order | The same change, for the same reason |
| One-sided distinction: topology *underdetermined* (RB6) | Still underdetermined (RC8) | Still underdetermined, provisional (RC4): $h$ carries samples to samples with the same matrix | Still underdetermined, provisional (RC4) |

No verdict other than precedence survives for one finite sample. The full law for every size is an exact distribution over infinitely many sizes. No finite observation supplies it, and RC10 shows that no finite part of it is enough.

**Open problems, cited only.** Neither is attempted here.

- *Bombelli's conjecture.* The conclusion of A4, Theorem 1.4, should hold for the laws **without** labels (A4, Remark 3.10, p. 14). A9, p. 8, conjecture (iii), is an earlier form: for two different geometries some finite size separates the laws of unlabeled orders. A4 calls its theorem a weak version. The remark names two obstacles: the unlabeled laws do not form a consistent family, and shuffling can destroy genericity.
- *The* Hauptvermutung. A5, p. 19, states it: one causal set embeds faithfully at one density into two spacetimes if and only if these are approximately isometric. A5 defines *approximately isometric* only informally, as differing at scales below the density, and A4 calls the rigorous formulation open. A10 proves and refutes several precise versions, and says that they probably do not match what is expected in the field. The project adopts none of them.

### Compared with RCDS-004

K1 supplies condition (1) of the 1987 letter, and nothing else. Conditions (2), uniform distribution at unit density, and (3), a geometry that varies slowly on the scale of the spacing, are [informal there](https://github.com/cdcavell/RCDS/blob/c28da75dc055923b0b2da36c9bc600bb4aa7476b/docs/rcds-004-preliminary-definitions.md#what-the-letter-says-by-item).

| Level | Condition (1) | Condition (2) | Condition (3) |
| --- | --- | --- | --- |
| RL0, finite | Holds by construction in K1 | Not supplied | Not supplied |
| RL1 | As above | **Needed** before a count means volume. K1 does not give it | Not used for the count itself |
| RL2, RL3, RL4 | The complete order plays this role | Does not apply: volumes or durations are supplied directly, not counted | Does not apply |
| RL5a, one finite sample | Holds for the sampled order | Replaced by an explicit sampling law, which is an **assumption** | Needed for any approximate reading of the geometry. By footnote 10 of the letter, density alone does not fix the metric without it |
| RL5b, or an infinite sample | Holds | Built into independent uniform sampling, up to the total volume | Not used. Unlimited sample size resolves every scale |

K1 never establishes a faithful embedding, and nothing here changes that. A single finite sample from uniform sampling need not satisfy condition (2) either. RC8 gives the chain positive probability in every host.

### Candidates that failed or fell short in R3

| Candidate | What happened |
| --- | --- |
| Use RB7 for the finite table | **Not needed.** Chains give witnesses with globally hyperbolic hosts that do not depend on the provisional gluing |
| Diamond volumes to repair RB6 | **Fails**, provisionally. The map of RB6 already preserves every volume and duration (RC4) |
| Drop “equal volume” from A4, Theorem 1.4 | **Fails.** $(D,\eta)$ and $(D,4\eta)$ have the same laws (RC7) |
| Cut “every sample size” to a finite list | **Fails** (RC10) |
| One error bound for all intervals of a sample at once | **Not done.** It needs a stronger inequality than Chebyshev's, and no source was opened |
| Volume from an infinite sample without numbering | **Not settled** (RQ18) |

### Lookups after R3

| Lookup | State |
| --- | --- |
| RQ5 | **Answered for the classes used.** A6, §3.7.1, p. 31, builds a measure on a manifold that need not be orientable through the oriented double cover, as a Borel measure that may be completed. A4, Lemma 2.2, p. 7, works with Borel measures. Diamond volumes together with the order determine the measure for strongly causal spacetimes of equal dimension (RC2, RC3) |
| RQ6 | **Answered.** *Random adjacency matrix*: A4, p. 4. *Future chronocomplete*: Definition 2.8, p. 8. *Sampling law*: Eqs. (1.2) and (1.3), pp. 3–4. *Volume-preserving* has no numbered definition there. The proof on p. 3 uses it for the pushforward measure |
| RQ7 | **Answered as far as intended.** See the open problems above. No definition is adopted |
| RQ8 | Theorem 3.34 of A6 is used for *all* durations. Its proof was not read |
| RQ17 (new) | A source for RC3: in dimension 2, order and diamond volumes fix a strongly causal metric |
| RQ18 (new) | Does one infinite sampled order **without** numbering fix the volume density, given the class of A4 and the total volume? |
| RQ19 (new) | A textbook with exact hypotheses for the binomial and Poisson variance, Chebyshev's inequality and invariance of domain. The laws themselves are sourced to A9, p. 4 |
| RQ20 (new) | A source for RC10, or for the weaker statement that a finite list of sizes does not suffice |
| RQ21 (new) | Does the published version of A4 differ from arXiv v1 in Theorems 1.3 and 1.4 or in the points noted above? |

RQ10 to RQ16 keep the state recorded in R1 and R2.

**Locators for the maintainer to confirm.** In A4: Theorem 1.3, p. 3; Eqs. (1.2) to (1.4) and Theorem 1.4, pp. 3–4; Lemma 2.2, p. 7; Definitions 2.4–2.6, 2.8 and 2.9, pp. 8–9; Lemma 2.10 and Definition 2.11, p. 9; Theorem 3.3 and Corollary 3.4, p. 11; Lemma 3.7 and Corollary 3.9, p. 12; Remark 3.10, p. 14. In A5: pp. 14, 16, 18, 19. In A6: Figure 4, p. 19; Theorem 3.34, p. 30; §3.7.1, p. 31. In A7: p. 108. In A9: Eqs. (1) to (4), p. 4; pp. 7 and 8. In A10: Eq. (1), p. 2; Theorem 2, p. 3; Theorem 3, p. 4.

### Claims and classification: Phase R3

| Claim | Class | Limit |
| --- | --- | --- |
| A4, Theorems 1.3 and 1.4; A6, Theorem 3.34; A10, Theorem 2 | Results reported from the sources, attributed | A4 followed, not independently checked. The other two proofs not verified. A10 is a preprint |
| RC1 | Restates A4, Theorem 1.3, with RA1 | Classes of R1 only |
| RC2 | Unclassified: source pending. A small variation on A4, Theorem 1.3 | $n\ne4$ rests on A8, Lemma 19 |
| RC3 | Unclassified: source pending (RQ17) | Local argument; needs checking |
| RC4 | Conditional counterexample to “volume, durations or laws repair one-sided distinction” | Holds only if RB6 does. Not independently reviewed |
| RC5, RC6 | Counterexamples to “finitely many durations fix the metric” and “a count fixes a volume” | Elementary. Expected to be standard |
| RC7 | Standard probability with local bookkeeping | Textbook source pending (RQ19) |
| RC8 | Local statement, elementary | About certainty, not about statistical confidence |
| RC9 | First part: result reported from A10. Second part: read off the proof of A4 | A4 does not state it |
| RC10 | Counterexample to “finitely many sample sizes suffice” | Local argument; needs checking (RQ20) |

The arguments were worked by hand by the drafting assistant. No computation was run, no sample was drawn and nothing is independently reviewed. Only the sources listed above were consulted for overlap, so this is not a literature search, and no originality is claimed.

### Acceptance items of #353

| Item | Answer |
| --- | --- |
| Completed ledger | [Completed ledger](#completed-ledger) |
| Finite column of the property map | [Property map: finite orders](#property-map-finite-orders). Every row is filled |
| No finite result presented as a continuum theorem, or the reverse | [Finite versus continuum](#finite-versus-continuum) keeps four kinds of information apart |
| Probability statements cited with exact hypotheses, or listed as open | Laws: A9, p. 4. Law theorem: A4. Elementary facts: argument given and textbook source listed as open (RQ19) |
| Stop and report if a level only works because the answer was supplied | **Reported** for three levels [above](#report-under-the-stop-condition-of-353) |

### State after Phase R3

The questions of #353 are answered, with the open cases marked. #354 is not authorized and needs separate instruction. Parent #349 stays open. No target is selected, nothing is activated, and there is no code or computation. The RCDS-004 record, its review packet, obligations E1–E6, the issue #185 bridge and review #187 are unchanged.

## Phase R4: synthesis, target test and closeout (issue #354)

**Planning only; not independently reviewed.** Dated 2026-12-25. The maintainer instructed this phase after #353 was merged and closed. It gathers the results of R0 to R3 for [#354](https://github.com/cdcavell/RCDS/issues/354), tests the one lead named there, and makes a recommendation. It adds no definition, proof or counterexample. Earlier sections stand as recorded.

**Result in brief.**

- **The map is complete.** Every property has a verdict or is marked open, and every verdict says where the information came from. One row that R1 had left out is added, as open.
- **The lead does not pass the target test.** The textbook objection holds: its central statement is printed in a review article, and the 1987 letter already names the gap. The volume that settles the difference is the missing answer itself.
- **What is not in the sources read is a small set of local counterexamples.** RB5, in dimension 2, is the only one that appears to pass every line of the test. Its argument is already written out. What it lacks is a qualified reader, not more drafting.
- **Recommendation of the drafting assistant: Revise/defer,** waiting for a qualified human check of RB5 and RB6.
- **Maintainer's decision: RB5 is selected as the sole bounded target and is not activated.** Qualified independent human review and further literature verification come first. RB6 stays provisional and unselected. See the [decision](#maintainer-decision-on-354).

### Short answer in plain language

*How much geometry is in the order?* Suppose we are told which events can influence which, for **all** events of a spacetime with at least three dimensions, and that spacetime has no near-loops in time (strong causality). Then the order fixes the shape of the space, the number of dimensions and the light cones. One thing is missing: a size at each event. The order cannot say how long a clock runs or how large a region is.

*How much was supplied?* More than it seems. We were told that the order comes from a spacetime, that the list of events is complete, and that a causality condition holds. The missing size can be supplied as the volume of each region, but that is handing over the missing piece, not finding it in the order.

*What stays undetermined?* Durations, volumes and the metric, in every class of spacetimes considered here. In two dimensions the light-cone structure as well, in the smooth sense used here. If the causality condition is imposed in one time direction only, even the overall shape, on an argument that nobody independent has checked. From **finitely many** events the order fixes none of these properties in general. It fixes only itself.

### Final property map: continuum

The reading is the **complete** order of all events (RL0) unless a row names more. RH4, “this order comes from a spacetime”, is supplied in every row. *Origin* uses the four kinds of #349. This table collects the [R1](#property-map-continuum-order-alone) and [R2](#property-map-after-phase-r2) tables and the [R3 ledger](#completed-ledger). Those keep the full conditions.

| Property | Class of spacetimes | Verdict | Origin of the information | Evidence |
| --- | --- | --- | --- | --- |
| Causal precedence | Causal | **Recoverable, by definition** | Order | RD4 |
| Chronological relation | Each future or past distinguishing; $n\ge2$ | **Recoverable** (given map; procedure) | Order; causality condition assumed | RA1 |
| Same | Only causal | **Open** | — | RQ12 |
| Topology | Strongly causal; $n\ge2$ | **Recoverable** (given map; procedure) | Order; strong causality assumed | RA3 |
| Same | Past and future distinguishing; $n=4$ | **Recoverable** (given map) | Order; distinction and dimension assumed | A2, Theorem 2, with RA1 |
| Same (row added in R4) | Past and future distinguishing, not strongly causal; $n\ne4$ | **Open here.** For $n\ge3$, A4 and A7 state more than this, by citation. No proof was read | — | RQ11 |
| Same | Future (or past) distinguishing only; $n\ge2$ | **Underdetermined**, provisional: conditional on the unresolved RB6 construction | Not recoverable | RB6 |
| Dimension | Both future, or both past, distinguishing; $n\ge2$ | **Recoverable** | Order; one-sided condition assumed | A3, Proposition 4 |
| Same | Only causal | **Open.** No pair was looked for | — | [R2 failures](#candidates-that-failed-or-fell-short) |
| Light-cone structure | Strongly causal; same $n\ge3$ | **Recoverable up to conformal isometry (RD7)** (given map) | Order; strong causality and dimension assumed | A8, Lemma 19, with RA1 and A7, Theorem 4.55(b) |
| Same | Past and future distinguishing; $n=4$ | **Recoverable up to conformal isometry (RD7)** (given map) | Order; distinction and dimension assumed | A2, Theorem 2, with RA1 |
| Same | Past and future distinguishing, not strongly causal; $n=3$ or $n\ge5$ | **Open here** | — | RQ11 |
| Same | Strongly causal, also globally hyperbolic; $n=2$ | **Underdetermined**, provisional | Not recoverable | RB5 |
| Same | Future (or past) distinguishing only; $n\ge2$ | **Underdetermined**, provisional: conditional on the unresolved RB6 construction | Not recoverable | RB6 |
| Same, by an explicit procedure | The two positive classes above | **Open.** None found in the sources read | — | [Answers of R1](#answers-to-the-questions-of-351) |
| Duration | Strongly causal, also globally hyperbolic; $n\ge2$ | **Underdetermined** | Not recoverable | RB2 |
| Volume, on diamonds and in total | Same | **Underdetermined** | Not recoverable | RB2 |
| Full metric geometry | Same | **Underdetermined** | Not recoverable | RB2, RB3 |
| Duration and metric, with the total volume | Same | **Underdetermined** | One number supplied by measurement; not enough | RB4 |
| Metric, hence duration and volume, with the volume of every diamond | Strongly causal; same $n\ge2$ | **Recoverable with named extra information** (given map) | Order for the light cones if $n\ge3$; the size at each event **supplied** as volume | RC2 for $n\ge3$; RC3 for $n=2$ (local, unreviewed) |
| The same, with every duration instead | Same dimension, one spacetime strongly causal | **Recoverable with named extra information** (given map) | Supplied by measurement | A6, Theorem 3.34, proof not read |
| Metric, from the sampling law for every size instead of the order | Class of A4, Theorem 1.4, with equal total volume | **Recoverable with named extra information** | Sampling, which has volume built in | A4, Theorem 1.4 |

### Final property map: finite orders

The reading is the order on **finitely many** listed events. No row here is a special case of a row above (RS1, RT7). The verdicts and pairs are those of the [R3 table](#property-map-finite-orders), whose hosts are globally hyperbolic.

| Property | Verdict | Origin of the information |
| --- | --- | --- |
| Causal precedence | **Recoverable, by definition** | Order, on the listed events only |
| Light-cone structure, topology, dimension | **Underdetermined** | Not recoverable |
| Duration (at least two events), volume, full metric geometry | **Underdetermined** | Not recoverable. A count adds nothing (RS5, RC6). With a sampling law and a known density a count **estimates** the volume of a region fixed in advance (RC7) |

*Underdetermined* means that some finite order of each size fails to decide. RB7 would say this for dimension and **every** finite order, but it waits for a specialist audit.

### What happens when a hypothesis is dropped

| Statement | Hypothesis dropped or weakened | Counterexample |
| --- | --- | --- |
| Order fixes light-cone structure (A2, Theorem 2; A8, Lemma 19) | Dimension at least 3 | RB5, local. RA4 defeats the given map only |
| Same | Distinction on both sides, kept on one | RB6, local. RA5 (from A2, p. 1402) defeats the given map only |
| Same | Strong causality, with two-sided distinction kept; $n=3$ or $n\ge5$ | **Not found**, and none was sought (RQ11). For $n=4$ it is not needed |
| Same | All events listed | Finite chains, [R3 table](#property-map-finite-orders) |
| Same | Equal dimension | None exists under these causality conditions: dimension follows from the order (A3, Proposition 4) |
| Same | “Comes from a spacetime” (RH4) | Not applicable. The conclusion cannot be stated without it (RT1, RT3) |
| Same | The bijection must preserve the order **both** ways | **Not found.** No search was made. It is part of the definition RD5 |
| $\le$ gives $\ll$ (RA1) | One-sided distinction | **Not found** (RQ12). On finite sets it fails (RS2) |
| Topology by a rule (RA3) | Strong causality, weakened to one-sided distinction | RB6, local. With two-sided distinction and $n\ne4$: **not found** |
| Order fixes dimension (A3, Proposition 4) | Distinction | **Not found** among causal spacetimes. Tori that are not causal lie outside the map and inherit the provisional status of E5(i) |
| Order and diamond volumes fix the metric (RC2, RC3) | The volumes | RB2, RB3 |
| Same | Volumes weakened to one total, or to finitely many durations | RB4, RC5 |
| Same | Strong causality, weakened to one-sided distinction | RC4, conditional on RB6 |
| Same | The order, keeping the volumes | **Not found.** No search was made. Diamonds are defined from the order |
| All durations fix the metric (A6, Theorem 3.34) | Strong causality, weakened to one-sided distinction | RC4, conditional on RB6 |
| Same | All durations, weakened to finitely many | RC5 |
| Same | Equal dimension | **Not found.** No search was made |
| The full sampling law fixes the metric (A4, Theorem 1.4) | Equal total volume | $(D,\eta)$ and $(D,4\eta)$, RC7 |
| Same | Every size, weakened to finitely many sizes | RC10, local |
| Same | Causal continuity **and** future chronocompleteness, replaced by future distinction | RC4, conditional on RB6. Dropping only one of the two: **not found** |
| Same | Labels on the samples | **Not found.** This is Bombelli's conjecture, an open problem |
| Same | Finite volume | Not applicable. The law is not defined without it |
| Same | Equal dimension at least 3 | **Not found.** An R3 remark suggests it may not be needed |

### Strongest counterexample, weakest step, sources not read

**Strongest counterexample: RB4.** One bounded diamond carries two metrics with the same complete order and the same total volume, but different longest durations. Both are globally hyperbolic, in every dimension from 2 up. The proof is one integral and one length. It is an elementary local construction, not independently reviewed, and it does not depend on RB5, RB6 or RB7. RC10 reaches further, since it also matches the sampling laws up to any chosen size, but its proof is longer. RB6 is more surprising, since it changes the topology, but it is the least secure.

**Weakest step.**

- *Among the negative results:* RB6. It needs a gluing, a winding argument near a null edge, a one-sided causality check and a topological distinction, all local. A gap would reopen the RB6 rows above and every *provisional (RC4)* entry of R3.
- *Among the positive results:* the last step of A8, Lemma 19, for $n\ne4$ (RQ11). It is written with four coordinates. The light-cone row for $n=3$ and $n\ge5$, and RC2 in those dimensions, rest on the lemma as stated.
- *At the edge of the map:* RB7. No verdict in either final table depends on it.

**Not read, or read without checking the proof.**

| Source | Where it matters |
| --- | --- |
| Vyas and Akolia (1984) | RA2 (RQ13) |
| Levichev (1987); Kronheimer and Penrose (1967) | Attribution only. A3 prints its own argument |
| The theorem of Penrose cited by A3 | RA1 |
| The published form of A4; Brightwell and Gregory (1991) | RQ21; background |
| Fullwood (1992); Felsner, Fishburn and Trotter (1999) | Comparison with Kim (2008); background to RB7 |
| Textbooks behind A6, Theorem 3.34, and the facts in RQ19 | The row on all durations; RC7 and RC10 |
| Proofs of A2, Theorem 1, of A10 and of the Kim papers: read or reported, not verified | The $n=4$ rows; RC9; RQ14 |

### What is already published

| Statement | Where |
| --- | --- |
| Order fixes topology and conformal structure, with a causality condition | A2, Theorem 2; A8, Lemma 19; cited in A3, A4, A5 and A7 |
| Order fixes dimension | A3, Proposition 4 |
| Two metrics on one manifold have the same light cones exactly when they differ by a positive factor | A7, Corollary 1.13, p. 14 |
| Same cones and same volume form, on one oriented manifold, exactly when the metrics are equal | A7, Corollary 1.14, p. 14 |
| Order and volume fix the metric | A4, Theorem 1.3, p. 3, called folklore there; A5, Eq. (4), p. 12, as a slogan |
| The order lacks the conformal factor; counting is proposed to supply it | Bombelli et al. [@bombelli1987causalset], pp. 521–522, as motivation |
| The full sampling law fixes the metric | A4, Theorem 1.4 |

So the main answer to #349 is known. This expansion gives an account of it with the hypotheses, the meaning of “recover” and the supplied inputs written out. That is an acceptable outcome under #354 and **not an original contribution**.

### Testing the textbook objection

#354 asks for this first. The lead was: exhibit two non-isometric spacetimes with the same complete order and different duration and volume, say which extra volume information settles the difference, and give one counterexample for each dropped hypothesis. The three parts were compared with passages in sources already listed. A5, A7 and the 1987 letter were reopened on 2026-12-25 for the passages cited here, in copies with the recorded checksums. No new source was opened and no search was made.

| Part of the lead | Found | Verdict on the objection |
| --- | --- | --- |
| The pair | A7, Corollary 1.13, gives the same cones for $g$ and $\Omega^2g$. With RB1 every such pair has the same order. In RB2 the same bounded diamond has finite positive volume for $\eta$ and $4\eta$. Their total volumes differ by the factor $2^n$, which rules out an isometry. No displayed pair was found in the passages read | **Holds** |
| The extra volume | A7, Corollary 1.14, prints it for one manifold and comments that a spacetime is “nothing but a distribution of round cones and a volume form”. A4, Theorem 1.3, prints it for two spacetimes | **Holds.** It is a restated theorem |
| The dropped hypotheses | RB5 and RB6 have no located source as displayed pairs (RQ14, RQ15). A2, p. 1402, and Kim (2013) come close | **Does not hold, as far as is known.** Not finding a source is not evidence of novelty |

### Target test

The lead is tested first. The other rows are statements **already in this record**. They are screened so that the recommendation is not blind to them. No replacement was searched for.

| Line of #354 | The lead | RB5 alone |
| --- | --- | --- |
| 1. Exact typed statement, sourced or marked local | **Pass**, as RB2 or RB4 with RC2 and RC3 | **Pass.** Marked local |
| 2. Nothing supplied that contains the answer | **Fail** for the positive half. The volumes are the missing factor ([R3 report](#report-under-the-stop-condition-of-353)). The pair alone passes | **Pass.** Order alone |
| 3. More than a definition, relabeling or restated theorem, or labeled a reproduction | Only as a labeled reproduction | **Pass, provisionally.** RQ14 is open in part. Given Kim's classification a specialist may find it immediate |
| 4. A stated way to fail | **Pass** | **Pass.** A conformal isometry in either time direction would refute RB5. So would failure of global hyperbolicity in either region or a proof that no order isomorphism exists. A defect in the particular map $h$ alone would invalidate that proof step and leave the existence question open |
| 5. Small enough to review | **Fail** as a whole, because it includes RB6. Pass without it | **Pass.** About one page |
| 6. RCDS-004 arguments used, with #187 status | None | None |

| Other statement | Why it is not proposed |
| --- | --- |
| RB6 | Line 5 is doubtful: a long gluing argument. It needs a reader first |
| RB7 | A specialist audit has priority, by the maintainer's disposition of RQ16 |
| RC3 | Fails line 2, since the volumes supply the missing density. Source pending (RQ17) |
| RC10 | Line 5 is doubtful. Source pending (RQ20) |

*On line 6.* Neither the lead nor RB5 uses E1 to E6 or the #185 bridge. The Minkowski relation is derived in the [R2 conventions](#conventions-for-this-phase), so L1 is not used either. If so, the #187 condition of #349 has nothing to cover. That reading is for the maintainer to confirm. It gives no status to #187 itself.

### Recommendation

**Revise/defer.** This is the drafting assistant's proposal, not a decision.

- *Missing review outcome:* a check by a qualified human reader of **RB5**, and of **RB6** with it. RB5 decides whether a small target exists. RB6 decides whether the provisional rows of the map stand.
- *Missing source:* a published counterpart of RB5 (rest of RQ14). If one is found, RB5 becomes an attributed example and the case for a target disappears.
- *Why not select RB5 now?* Its argument is complete in this record. Activation would copy it and add nothing. Drafting by an AI assistant cannot supply the independent check that it lacks.
- *Why not C0?* C0 says that no suitable bounded target exists. RB5 appears to pass every line, so that would say more than was found.
- *The case for C0* is still reasonable. The lead fails, the main question is answered by known theorems, and RB5 can be read by anyone without the expansion staying open.

Under the proposed deferral, confirmation without a located source would have led to a selection decision. Refutation or a published counterpart would have led to a C0 recommendation. The [actual decision](#maintainer-decision-on-354) supersedes this proposal. No reviewer is approached and no review issue is opened by this record.

### Evidence commits

| Phase | Merged evidence | Merged in |
| --- | --- | --- |
| Pin for the RCDS-004 record | [c28da75](https://github.com/cdcavell/RCDS/tree/c28da75dc055923b0b2da36c9bc600bb4aa7476b) | – |
| R0, #350 | [2d9ab03](https://github.com/cdcavell/RCDS/blob/2d9ab036ddf76c483a1cd06ec2cf472901c4405f/docs/rcds-004-expansion-preliminary-definitions.md) | [PR #356](https://github.com/cdcavell/RCDS/pull/356) |
| R1, #351 | [009863d](https://github.com/cdcavell/RCDS/blob/009863d1c3f35b886a9d5b6e71228342a81c6788/docs/rcds-004-expansion-preliminary-definitions.md) | [PR #357](https://github.com/cdcavell/RCDS/pull/357) |
| R2, #352 | [08da9b2](https://github.com/cdcavell/RCDS/blob/08da9b2c775bf39b120b6008d3d6e4483070471d/docs/rcds-004-expansion-preliminary-definitions.md) | [PR #358](https://github.com/cdcavell/RCDS/pull/358) |
| R3, #353 | [c14be43](https://github.com/cdcavell/RCDS/blob/c14be43a9797910e3232223bfb1785b5714a78da/docs/rcds-004-expansion-preliminary-definitions.md) | [PR #359](https://github.com/cdcavell/RCDS/pull/359) |

The merges followed AI-assisted review. That is not independent review.

PR #360 records the R4 [recommendation](https://github.com/cdcavell/RCDS/pull/360/commits/628860f2cd38b0cadd377d0d6176d6ec7cb29f69) and the subsequent [maintainer decision](https://github.com/cdcavell/RCDS/pull/360/commits/1bb078b2b77537918e5f90ab897df2367e814183) in separate commits on 2026-12-25.

### Acceptance items of #349

*Met* means that the planning record contains what was asked, not that an argument has been independently checked.

| Item | Status | Evidence and limits |
| --- | --- | --- |
| Every entry has a verdict, hypotheses, a locator or local argument, and an origin, or is marked open | **Met** | The two final tables, with the R1 to R3 tables behind them. Locators still wait for the maintainer's confirmation (RQ10 and the lists in R1 to R3) |
| Continuum and finite statements are never merged | **Met** | Separate tables; [Finite versus continuum](#finite-versus-continuum) |
| Each dropped hypothesis has a checked counterexample, a sourced one, or “not found” | **Met, with limits** | The [table above](#what-happens-when-a-hypothesis-is-dropped). “Checked” means by the drafting assistants. Three rows explicitly report **not found** without a search. They remain unexamined |
| A dated maintainer decision, recorded apart from the recommendation | **Met** | One precise target, RB5, selected on 2026-12-25 and not activated: [Maintainer decision](#maintainer-decision-on-354) |
| The RCDS-004 record, its packet and #187 are unchanged | **Met, with a note** | See below |

**Unchanged items.** Between the pin c28da75 and c14be43 the RCDS-004 record and its preparation record, which hold E1 to E6 and the #185 bridge, have no change. The review packet has one: [PR #355](https://github.com/cdcavell/RCDS/pull/355), made under #187 and not under this expansion, corrected who has checked the arguments and added a public copy of the 1987 letter. The commit to review named in the packet is the same. #187 is open, with its scope and tasks as they were.

### Answers to #354

| Requirement | Where |
| --- | --- |
| Finished map, continuum and finite, with origins | [Continuum](#final-property-map-continuum), [finite](#final-property-map-finite-orders) |
| Plain-language answer | [Short answer](#short-answer-in-plain-language) |
| Strongest counterexample, weakest step, unread sources | [Here](#strongest-counterexample-weakest-step-sources-not-read) |
| What is published | [Here](#what-is-already-published) |
| Textbook objection tested first; target test | [Objection](#testing-the-textbook-objection), [test](#target-test) |
| Recommendation and decision kept apart | [Recommendation](#recommendation), [decision](#maintainer-decision-on-354) |
| No automatic closure of #349, and no automatic review issue, site, preprint or laboratory change | None is made. #349 stays open until the maintainer closes it |

### Maintainer decision on #354

**Date:** 2026-12-25. After the recommendation above was drafted in [PR #360](https://github.com/cdcavell/RCDS/pull/360), the maintainer was offered C0, Revise/defer, or RB5 as the target. The maintainer did not follow the recommendation and wrote: “Select RB5 as the sole bounded target. Do not activate it. Require qualified independent human review and further literature verification before activation. Retain RB6 as a provisional, unselected counterexample. Make no novelty claim.”

**Selected statement.** RB5, as recorded in [Phase R2](#c-hypotheses-dropped): the regions $\{v>-u\}$ and $\{v>-u^3\}$ of $1+1$ Minkowski space, with the flat metric, are globally hyperbolic and have isomorphic causal orders, but no conformal isometry exists between them, whether or not it keeps the direction of time. Selection changes nothing in its argument or its class: it stays a local, provisional counterexample that is not independently reviewed.

| Item | State after the decision |
| --- | --- |
| RB5 | **Selected as the sole bounded target. Not activated** |
| Required before activation (1) | Qualified independent human review of RB5. None has taken place. AI review, CI and maintainer self-review do not count, as in #187 |
| Required before activation (2) | Further literature verification: a source for RB5, or a documented search that finds none (the open part of RQ14). Not started |
| Activation | Needs its own later maintainer decision and record change, also after both requirements are met. The conditions of #349 on reproduction and code still apply |
| RB6 | Retained as a **provisional, unselected** counterexample. RQ15 stays open, and the entries that rest on it stay provisional |
| Novelty | None is claimed, for RB5 or anything else here |
| #354 | Closed when PR #360 is merged |
| #349 | Open, until the maintainer closes it |
| RCDS-004, its packet, E1 to E6 and #187 | Unchanged. RB5 is not added to the scope of #187 |

This decision opens no review issue, approaches no reviewer and starts no literature search. Each needs a separate instruction.

## Closing review of parent issue #349

**Date:** 2026-12-25. **Planning only; not independently reviewed.** After [PR #360](https://github.com/cdcavell/RCDS/pull/360) merged, the maintainer asked for work on [#349](https://github.com/cdcavell/RCDS/issues/349). This section checks the parent issue against the merged record at [10f3653](https://github.com/cdcavell/RCDS/blob/10f36538bf2b87846255e9180ef6817e5aeb32d0/docs/rcds-004-expansion-preliminary-definitions.md). It adds no definition, argument, computation or source, and it changes no verdict. Earlier sections stand as recorded.

**Phases.** [#350](https://github.com/cdcavell/RCDS/issues/350) to [#354](https://github.com/cdcavell/RCDS/issues/354) are closed as completed, through PRs #356 to #360. The maintainer instructed each one separately.

### Acceptance items at closing

*Met* means that the record contains what was asked. It does not mean that an argument has been independently checked.

| Acceptance item of #349 | Result | Evidence and limits |
| --- | --- | --- |
| Every entry of the property map has a verdict, exact hypotheses, a locator or local argument, and an origin, or is marked open | **Met** | The final maps for the [continuum](#final-property-map-continuum) and for [finite orders](#final-property-map-finite-orders), with the full conditions in the R1 to R3 tables behind them. The maintainer has not yet confirmed the locators |
| Continuum and finite statements are never merged | **Met** | Two separate maps, and a [comparison](#finite-versus-continuum) that keeps them apart |
| Each dropped hypothesis has a checked counterexample, a sourced one, or an explicit “not found” | **Met, with limits** | The [R4 table](#what-happens-when-a-hypothesis-is-dropped). “Checked” means by the drafting assistants. Some “not found” entries had no search behind them; see the note below |
| A dated maintainer decision, recorded separately from the recommendation | **Met** | [RB5 selected, not activated](#maintainer-decision-on-354), 2026-12-25. The [recommendation](#recommendation) was Revise/defer |
| The RCDS-004 record, its packet and #187 are unchanged | **Met, with limits** | From the pin c28da75 to 10f3653 the record and its preparation record have no change. The expansion did not edit the packet. Two separate changes under #187 are detailed below. #187 is open and was last changed on 2026-12-22, before #349 was opened |

**Correction to the R4 packet history.** This supersedes the packet history in [R4](#acceptance-items-of-349). Between the pin and 10f3653, [PR #348](https://github.com/cdcavell/RCDS/commit/913887d10146d3659769edcc484a94619a7f051c) added the public copy link for the 1987 letter. [PR #355](https://github.com/cdcavell/RCDS/commit/9f319c99a14da6f2572b32b803eb70141350a85e) corrected the invitation to distinguish the maintainer's source checks from the AI assistants' mathematical checks. Neither changed the commit to review or the scope of #187.

**Note on “not found”.** The R4 closeout says that three rows report “not found” without a search. The count is low. Four rows of that table say so themselves: strong causality for $n=3$ or $n\ge5$, the order kept in one direction only, the volumes without the order, and equal dimension for the durations. A fifth row, dimension among causal spacetimes, does not say so, but [Phase R2, “Not found or not attempted”](#candidates-that-failed-or-fell-short) records that no such pair was looked for. These five rows document **not examined** cases. A “not found” label alone does not establish whether a search took place. None of these entries establishes that the hypothesis can be dropped. No verdict changes.

### Stop conditions of #349

| Condition | Finding |
| --- | --- |
| The question reduces to a known theorem and no bounded reproduction is worth doing | The [published answer](#what-is-already-published) covers the main reconstruction question. R4 rejected that lead. The expansion also asks what fails when hypotheses are dropped. The selected two-dimensional RB5 example addresses that question and remains provisional pending review and further source checks |
| A statement works only with a promise that was not declared | Not found. The levels that work because the answer is supplied are declared and [reported](#report-under-the-stop-condition-of-353) |
| No non-tautological bounded target remains | Does not apply while RB5 stands. A published counterpart or a refutation would change that |
| The needed primary sources cannot be read | Did not stop the work. The [unread sources](#strongest-counterexample-weakest-step-sources-not-read) are listed, and the rows left open for want of a proof are marked |

### What stays open after closing

No open issue tracks these items once #349 is closed. This record is where they are kept.

| Item | State |
| --- | --- |
| RB5, requirement 1: qualified independent human review | None has taken place. No review issue exists and no reviewer has been approached |
| RB5, requirement 2: further literature verification (rest of RQ14) | Not started |
| RB5, activation | Needs its own later maintainer decision and record change |
| Conditions of #349 on reproduction and code | They outlive the issue. The source audit is complete, with its open lookups recorded. A target is selected but not activated. The maintainer has not confirmed the [assessment](#target-test) that RB5 uses no RCDS-004 arguments. For any parts used, #187 must record review coverage or the maintainer must record an explicit exception |
| RB6 (RQ15) | Provisional and unselected. The rows that rest on it stay provisional |
| RB7 (RQ16) | Source pending. A specialist proof audit has priority over more literature search |
| Other lookups | RQ11 to RQ13 and RQ17 to RQ21, as recorded in the phases |
| Locators listed for the maintainer in R1 to R3 | Not confirmed |

**Answer to the question in #349.** The [short answer of R4](#short-answer-in-plain-language) stands, with its hypotheses. It is an account of known results together with a few local, unreviewed counterexamples. No novelty is claimed.

**Effect of closing.** Merging the pull request that adds this section closes #349. That is the maintainer's decision, and this review does not make it. Closing establishes no mathematical result, activates nothing and discharges neither RB5 requirement. RCDS-004 stays Active and open for independent review under [#187](https://github.com/cdcavell/RCDS/issues/187). No code, laboratory, site card, preprint, release or outreach follows. Further work on the expansion needs a new instruction.

## Revision and attribution

2026-12-25 — Phase R0 drafted with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request under #350, whose text Claude also drafted at the maintainer's request. This is not independent human review.

2026-12-25 — OpenAI Codex reviewed R0 against #350 and clarified the map quantifiers, sampling inputs, volume assumptions and source conditions. All property verdicts remain open. This is not independent review.

2026-12-25 — Phase R1 drafted with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request under #351, whose text Claude also drafted at the maintainer's request. Added the source audit, RA1 to RA6, the filled continuum table, the update note at the top and a pointer from the R0 table that it supersedes. No R0 definition, statement or verdict was changed. The two scans were read on page images and the arXiv papers in extracted text. No computation was run. This is not independent human review.

2026-12-25 — OpenAI Codex checked the supplied scans against their hashes, added A7 after the initial access failure, clarified the comparability guard in RA1 and corrected the procedure and given-map summaries. This is not independent review.

2026-12-25 — The maintainer supplied Minguzzi (2019). Claude read the passages listed for A7, kept the Codex corrections, and added Theorems 2.26, 4.60 and 4.66, the note on Remark 4.56, the answer to RQ9 and the leads for RQ11 and RQ13. No verdict changed. This is not independent human review.

2026-12-25 — The maintainer supplied Hawking (2014). Claude read the passages listed for A8 and changed one verdict before merge: the light-cone row for dimension 3 or more is split, and is positive for strongly causal spacetimes. The rest of that row stays open. This is not independent human review.

2026-12-25 — OpenAI Codex checked the supplied A8 checksum and the definitions and coordinate step on pp. 57 and 64–65. The verdict relies on the stated lemma. The proof coverage qualification in RQ11 is not independent review.

2026-12-25 — Phase R2 drafted with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request under #352, whose text Claude also drafted at the maintainer's request. Added RB1 to RB8, the witness table, the superseding property rows, the failed candidates and lookups RQ14 to RQ16, with pointers at the top and beside the R1 table. No R0 or R1 statement or verdict was edited. The arguments were worked by hand and no computation was run. This is not independent human review.

2026-12-25 — OpenAI Codex reviewed RB5–RB7, expanded the gluing, causality and topology arguments, checked the new page references, searched for related sources and corrected the procedure verdicts. These are AI-assisted planning arguments, not independent human review.

2026-12-25 — The maintainer supplied Kim (2015). Claude read it, confirmed the locator of Theorem 4.2 and added the passages on pp. 3, 8, 12 and 14 with the lead for RQ14. No verdict changed. This is not independent human review.

2026-12-25 — The maintainer supplied both versions of Bergman (2026). Claude read the cited passage, confirmed the locators and marked the RB8 part of RQ16 as answered. No verdict changed. This is not independent human review.

2026-12-25 — The maintainer supplied Kim (2008). Claude read it and recorded that Theorems 5.1 and 5.6 are stated more broadly than A2 and RB5 allow. No verdict changed. This is not independent human review.

2026-12-25 — The maintainer supplied Kim (2013). Claude read it and recorded what it gives for RB5. RQ14 is answered in part. No verdict changed. This is not independent human review.

2026-12-25 — OpenAI Codex checked the cited Kim passages against the supplied PDFs, clarified the hypotheses of the extension statement and added the local spacelike check. RQ14 remains partly open. No independent review or new property verdict is recorded.

2026-12-25 — At the maintainer's request Claude separated the sourced parts of RB6 from the local ones, using A2 and A3, and rechecked the local proof. No verdict changed. This is not independent human review.

2026-12-25 — The maintainer supplied Surya (2008), Johnston (2025) and Madsen (2026), and set the status of RQ15 and RQ16. Claude read the relevant parts, added Müller, Brightwell and Luczak, and Meyer (2026), recorded that the hosts of RB7 are not globally hyperbolic, and audited the RB7 gluing step by step. No verdict changed. This is not independent human review.

2026-12-25 — OpenAI Codex checked the revised RB6 and RB7 audit, clarified the convergence and embedding citations, and corrected the neighborhood and strip arguments. The specialist review remains outstanding.

2026-12-25 — A review generated with Microsoft Copilot and posted by the maintainer on PR 358 questioned whether the RB6 map is well defined on the overlap collars. Claude found that it is, because each event has one representative and collar points are lower events, but that the text did not say so. The map is now written out, with its reflected form in collar names and its discontinuity. No verdict changed. This is not independent human review.

2026-12-25 — OpenAI Codex checked the reflected collar formula and clarified the two directions of the order test in RB6. RQ15 and RQ16 remain open for RB6 and RB7.

2026-12-25 — At the maintainer's request Claude reviewed the whole of PR 358 and rechecked RB1 to RB8 by hand. No error was noticed in the arguments. The summaries now separate complete orders from finite observations, state the limits of the RB7 hosts, and mark the RB5 and RB6 rows as provisional, following the maintainer's corrected pull request description. No verdict changed. This is not independent human review.

2026-12-25 — Phase R3 drafted with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request under #353, whose text Claude also drafted at the maintainer's request. Added RC1 to RC10, the completed ledger, the finite property table, the finite and continuum comparison, the report under the stop condition and lookups RQ17 to RQ21, with a note at the top and a pointer beside the R0 finite table. No earlier statement or verdict was edited. The arguments were worked by hand and no computation was run. This is not independent human review.

2026-12-25 — A review generated with Microsoft Copilot and posted by the maintainer on PR 359 asked for more detail in RC3, RC4 and RC10. Claude wrote out the map and its measurability in RC4, marked the verdicts that rest on it as provisional, proved the recovery of the parameters in RC10 with multiplicities, and stated the box choices and the local-to-global step in RC3. RQ15, RQ17 and RQ20 stay open. No verdict was reversed. This is not independent human review.

2026-12-25 — OpenAI Codex checked the R3 page references against the pinned texts, corrected the A4 definition list, expanded RC3–RC5 and RC10, and narrowed the RC4 and sampling claims. This is not independent human review.

2026-12-25 — Claude read the Codex corrections to R3, found no problem in them, and matched the RC8 summary to the narrowed statement. This is not independent human review.

2026-12-25 — Phase R4 drafted with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request under #354, whose text Claude also drafted at the maintainer's request. Added the synthesis, the final property maps, the table of dropped hypotheses, the target test, a recommendation and the closeout tables, with a note at the top. A5, A7 and the 1987 letter were reopened in extracted text for the passages cited. No earlier statement or verdict was edited, no new argument was added and no computation was run. This is not independent human review.

2026-12-25 — The maintainer's selection of RB5, without activation, was recorded with AI assistance (Anthropic Claude). The recommendation, the target test and all verdicts are unchanged.

2026-12-25 — After a review of PR 360 supplied by the maintainer, Claude made the dependence on RB6 explicit in the final property map and corrected the description of RB4, which is itself not independently reviewed. No verdict or decision changed. This is not independent human review.

2026-12-25 — OpenAI Codex checked A7, p. 14 and A5, pp. 11–13, clarified the RB2 volume obstruction and the RB5 failure criteria, and distinguished unsearched cases from unsuccessful searches. The selection and activation conditions are unchanged. This is not independent human review.

2026-12-25 — Closing review of #349 drafted with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request. The acceptance items come from #349, whose text Claude also drafted at the maintainer's request. Added the check, a note that corrects the count of unsearched “not found” rows, the list of what stays open, and a note at the top. No earlier section, statement, verdict or decision was changed. This is not independent human review.

2026-12-25 — OpenAI Codex checked the closing review against the issue and Git history, corrected the packet history and the evidence link for the fifth unsearched case, and clarified the continuing conditions of #349. This is not independent human review.

**Review status:** not yet reviewed by the maintainer; not independently reviewed.
