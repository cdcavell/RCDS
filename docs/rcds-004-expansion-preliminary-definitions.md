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

**Continuum: all events of a spacetime, reading RL0**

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

## Revision and attribution

2026-12-25 — Phase R0 drafted with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request under #350, whose text Claude also drafted at the maintainer's request. This is not independent human review.

2026-12-25 — OpenAI Codex reviewed R0 against #350 and clarified the map quantifiers, sampling inputs, volume assumptions and source conditions. All property verdicts remain open. This is not independent review.

**Review status:** not yet reviewed by the maintainer; not independently reviewed.
