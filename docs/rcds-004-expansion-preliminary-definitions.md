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

**Finite: the induced order on finitely many events, reading RL0**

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

## Revision and attribution

2026-12-25 — Phase R0 drafted with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request under #350, whose text Claude also drafted at the maintainer's request. This is not independent human review.

2026-12-25 — OpenAI Codex reviewed R0 against #350 and clarified the map quantifiers, sampling inputs, volume assumptions and source conditions. All property verdicts remain open. This is not independent review.

2026-12-25 — Phase R1 drafted with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request under #351, whose text Claude also drafted at the maintainer's request. Added the source audit, RA1 to RA6, the filled continuum table, the update note at the top and a pointer from the R0 table that it supersedes. No R0 definition, statement or verdict was changed. The two scans were read on page images and the arXiv papers in extracted text. No computation was run. This is not independent human review.

2026-12-25 — OpenAI Codex checked the supplied scans against their hashes, added A7 after the initial access failure, clarified the comparability guard in RA1 and corrected the procedure and given-map summaries. This is not independent review.

2026-12-25 — The maintainer supplied Minguzzi (2019). Claude read the passages listed for A7, kept the Codex corrections, and added Theorems 2.26, 4.60 and 4.66, the note on Remark 4.56, the answer to RQ9 and the leads for RQ11 and RQ13. No verdict changed. This is not independent human review.

2026-12-25 — The maintainer supplied Hawking (2014). Claude read the passages listed for A8 and changed one verdict before merge: the light-cone row for dimension 3 or more is split, and is positive for strongly causal spacetimes. The rest of that row stays open. This is not independent human review.

2026-12-25 — OpenAI Codex checked the supplied A8 checksum and the definitions and coordinate step on pp. 57 and 64–65. The verdict relies on the stated lemma. The proof coverage qualification in RQ11 is not independent review.

**Review status:** not yet reviewed by the maintainer; not independently reviewed.
