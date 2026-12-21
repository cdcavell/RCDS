# RCDS-008: Internal vantage, accessible regions and induced order (planning only)

> **Planning proposal only.** This document records a possible next investigation after RCDS-007. It does not activate RCDS-008, select a reproduction target, create proof obligations or report a finding. The alpha-8 evidence does not support the hypothesis below. A separate maintainer decision and an authoritative investigation record are required before execution.

## Motivation and hypothesis

RCDS-007 found, provisionally and in one declared Page–Wootters instance, that the conditional identity holds while the clock readings are cyclic and generically nonorthogonal. The parameter order, orientation, clock/rest split, Hamiltonians, clock and zero state are supplied. That result does **not** show that recursion or a horizon produces time.

The proposed hypothesis is narrower than that interpretation:

> **Candidate hypothesis, not evidence:** the whole structure supplies a family of accessible regions; an internal choice selects a view of that family; and a non-stabilizing chain of strictly nested accessible regions can carry a non-cyclic mathematical order. Whether an internal clock can read that order, and whether any temporal interpretation is justified, are separate questions.

The phrase *non-closing horizon* is motivational shorthand only. Until a source-backed physical definition is selected, the mathematical object below is an **accessible region** and its set-theoretic boundary, not a black-hole, cosmological, causal or thermodynamic horizon.

## Candidate question

For a declared class of recursively generated or self-embedded structures with no order relation included in the base data:

1. can an accessible-region assignment $A$ be defined from incidence, algebraic or observational data without temporal language;
2. do the regions selected by some internal vantages contain an infinite strict chain under proper inclusion;
3. is the chain forced by the declared structure rather than selected, and does its construction avoid importing an ordered level, update or growth parameter;
4. can a declared internal clock or reference object distinguish positions on that chain; and
5. when different internal choices produce orders, what order-theoretic information, if any, is invariant between them?

A positive mathematical answer would not by itself establish physical time, duration, an arrow of time or a physical horizon. A negative answer, a cyclic or stabilizing chain, incompatible choice-relative orders, or a circular definition is an acceptable outcome.

## Provisional mathematical vocabulary

These are local planning conventions, not adopted definitions.

| Term | Candidate meaning | Non-circularity condition |
| --- | --- | --- |
| Whole structure | A declared carrier $X$ with specified incidence, algebraic, recursive or observational operations, but no order relation or temporal parameter in the base data. | Every primitive must be listed. A directed self-map, root, level function or oriented edge may already encode direction and must not be hidden. |
| Internal vantage | A declared element, subobject, factor, observable algebra or reference subsystem used to define what is accessible. | The choice is an input. The investigation must compare at least two admissible choices before claiming choice independence. |
| Accessible region | A subset or subobject $A(v)\subseteq X$ determined by the whole structure and vantage $v$. | Its definition may not use *earlier*, *later*, *growth*, a time parameter, a causal future/past or an already ordered recursion depth. |
| Accessible-region boundary | A boundary derived from the declared mathematical structure. | It is not called a physical horizon without a separately selected physical theory and checked source definition. |
| Induced inclusion order | $v\prec_A w$ when $A(v)\subsetneq A(w)$, restricted to a declared family of vantages. | Proper inclusion supplies a strict partial order once the regions exist; this does not make the relation temporal. The work must account for how the family and orientation are selected. |
| Non-closing chain | A chain $A(v_0)\subsetneq A(v_1)\subsetneq\cdots$ that does not stabilize or repeat. | Writing the chain with natural-number indices is notation, not a derivation. Its existence must follow from the declared structure rather than from an ordered stage variable supplied as data. |
| Internal reading | A map from vantages or regions to declared clock/reference readings. | Injectivity, monotonicity, orientation and compatibility with $\prec_A$ are obligations, not assumptions. |

## Preliminary literature audit

This is a relevance audit, not a novelty search and not a complete literature review. It identifies neighboring questions that a later Phase 0 audit must check in pinned primary-source copies with full locators.

| Source checked for this proposal | Exact locator checked | What it bears on | What it does not establish here |
| --- | --- | --- | --- |
| Albrecht and Iglesias, *The clock ambiguity and the emergence of physical laws* [@albrecht2008clockambiguity] | arXiv v2, abstract and §II.A, especially Eq. (1) and the discussion immediately following it | Selecting an internal clock can change the recovered description; clock choice is therefore a premise to audit, not a neutral step. | It does not define the proposed accessible regions or show that recursion removes clock ambiguity. |
| Zanardi, *Virtual Quantum Subsystems* [@zanardi2001virtual] | arXiv v2, abstract and *Compoundness and tensor products*, pp. 1–2 | The subsystem decomposition can be relative to an algebra of operationally relevant observables. | It does not select a clock, horizon or induced temporal order. |
| Carroll and Singh, *Quantum Mereology* [@carroll2021quantummereology] | arXiv text, abstract, §II and §V.3 | Different factorizations are candidate structures, and the paper proposes a Hamiltonian-dependent criterion for a quasi-classical factorization. | Its Hamiltonian and time evolution are supplied; it is not an order-free construction and is not a source for the RCDS-008 hypothesis. |
| Giacomini, Castro-Ruiz and Brukner, *Quantum mechanics and the covariance of physical laws in quantum reference frames* [@giacomini2019quantumframes] | Publisher PDF, abstract, *Dynamics and symmetries from a quantum reference frame* and *Discussion* | State, dynamics and measurement descriptions can change with the selected quantum reference frame. | It assumes quantum dynamics and does not derive the proposed accessible-region order. |
| Höhn, Smith and Lock, *Trinity of Relational Quantum Dynamics* [@hoehn2021trinity] | Existing RCDS-007 audit: arXiv v3, §§IV.A and V.A.1, Eqs. (23)–(26), (35)–(39) | A checked reference for changing temporal reference systems and relational quantum dynamics under its stated hypotheses. | It does not cover the finite RCDS-007 target or establish a non-closing structural horizon. |
| Rideout and Sorkin, *A Classical Sequential Growth Dynamics for Causal Sets* [@rideout2000sequential] | arXiv v3, §3, *The condition of internal temporality* and *The condition of discrete general covariance* | A control: sequential causal-set growth requires each birth to respect the intrinsic causal order, while covariance removes dependence on arbitrary birth labels. | It does not derive order from an order-free base; internal temporality is built into the growth process. |
| Viro, *Sets*, §2′7 [@viro2015sets]; Hrbacek and Jech, *Introduction to Set Theory* [@hrbacekjech1999settheory]; Moschovakis, *Notes on Set Theory* [@moschovakis2006notes] | Viro, Theorem 2.G and proof, p. 17; Hrbacek and Jech, Chapter 5, §1, Exercises 1.8–1.11, p. 97; Moschovakis, Theorem 9.1, Corollary 9.2 and the note following Theorem 9.1, pp. 121–122 | An injective non-surjective self-map is the standard Dedekind-infinite criterion, and iterating the map gives a countable subset. In ZF this implies infinity; the converse requires an additional choice principle, and countable choice suffices. | The criterion does not canonically select the self-map, remove the iterate count or turn the resulting sequence into temporal order. Any choice principle is supplied structure under Gate 3. C1 is therefore a control, not a candidate novelty claim. |
| Bekenstein, *Black Holes and Entropy* [@bekenstein1973entropy] | Publisher abstract | A physical horizon can be tied to inaccessible information and a generalized entropy law in a specified gravitational setting. | It does not license identifying an arbitrary observation boundary or nested subset with a black-hole horizon. |
| Gibbons and Hawking, *Cosmological Event Horizons, Thermodynamics, and Particle Creation* [@gibbons1977cosmological] | Publisher abstract | Cosmological event horizons, area/entropy and temperature are defined in a specified spacetime setting. | It does not define a general structural horizon or support an order-from-recursion claim. |

The audit already rules out three shortcuts. Clock or subsystem dependence is not itself new; causal-set growth is not an order-free construction; and physical horizon entropy cannot be imported into a set-theoretic accessible-region model by analogy. No novelty claim is made. The search must be expanded before target selection to work on filtrations and nested information structures, relational/quantum clocks, clock changes, causal boundaries, sequential growth and any existing theorem that connects non-stabilizing recursion with an induced order.

## Non-circularity gates

Any future target must answer each gate before activation.

1. **Base-data gate.** List every primitive. If a root, directed embedding, successor map, ordered level, filtration parameter, causal relation or orientation is supplied, state which part of the target it already provides.
2. **Static-definition gate.** Define $A(v)$ without *change*, *growth*, *next*, *earlier* or *later*. A family that varies with an external time parameter fails this gate.
3. **Structural-determination gate.** Derive, rather than assume or merely select, a strict non-stabilizing chain of accessible regions. The chain must be determined by the declared structure itself--for example, definable from it or invariant under its declared symmetries--and not obtained only by choosing and numbering members of an infinite family. Any self-map, iterate count or choice principle used to generate the chain is supplied structure and must be recorded.
4. **Order gate.** Separate the mathematical order inherited from proper inclusion from any temporal interpretation. Proper inclusion is an ordering ingredient, even when no temporal order was primitive.
5. **Choice gate.** Compare admissible vantages. Record whether their induced orders agree, embed into one another, share only an invariant suborder or conflict.
6. **Clock gate.** If a clock is added, declare its state space, reading map, orientation and recurrence. Show whether it is injective or monotone on the induced chain; do not infer this from the word *clock*.
7. **Horizon gate.** Keep accessible-region boundaries, causal boundaries, black-hole horizons and cosmological horizons distinct. A physical bridge needs its own model and checked sources.
8. **Novelty gate.** Complete a targeted primary-source search and external expert check before claiming that any definition, theorem or connection is new.

## Candidate bounded targets, not selected

### C1. Self-embedding and a non-stabilizing image chain

Declare a set or structured carrier $X$ and an injective non-surjective self-embedding $j:X\to X$. Determine whether

$$
X\supsetneq j(X)\supsetneq j^2(X)\supsetneq\cdots
$$

is strict at every finite iterate, what structure is preserved, and which direction or orientation is already supplied by $j$. This is a mathematical control for non-stabilization, not yet an internal-vantage or clock construction. It may connect to RCDS-003 or RCDS-005 only after a separate bounded comparison is authorized.

For a bare set, the existence of such a map is the standard Dedekind-infinite criterion [@viro2015sets, Theorem 2.G and proof, p. 17]. In ZF, Dedekind-infinite implies infinite, but the converse from infinite to Dedekind-infinite is not provable without an additional choice principle; countable choice suffices [@hrbacekjech1999settheory, Chapter 5, §1, Exercises 1.8–1.11, p. 97; @moschovakis2006notes, Theorem 9.1, Corollary 9.2 and the note following Theorem 9.1, pp. 121–122]. That dependence is supplied structure recorded by Gate 3. C1 therefore does not propose a new equivalence. Selecting $j$ and iterating it already supplies a successor operation and the count $0,1,2,\ldots$; the control must identify that imported order rather than credit the image chain with deriving it.

### C2. Choice-relative accessible regions

Fix one structure and two or more admissible internal vantages. Define $A(v)$ without temporal language and compare the strict-inclusion orders on their accessible-region families. The bounded outcome is one of: the same order; order-isomorphic views; a common invariant suborder; incompatible orders; stabilization/cycling; or failure of the non-circularity gates.

### C0. No suitable target

If every candidate needs an ordered recursion depth, directed growth rule, causal order or external parameter to obtain the chain, record that no order-free target fits. RCDS-008 remains Planned or is revised; no model is changed to force a positive result.

## Proposed research sequence

Only the first row is proposed as RCDS-008 planning. The later rows are deferred branches, not allocated investigations.

| Stage | Question | Gate before proceeding |
| --- | --- | --- |
| RCDS-008 Phase 0 | Complete the source audit and choose exact meanings for whole structure, internal vantage, accessible region, non-closing and induced order. Include a set-theory source for the Dedekind-infinite control and audit RCDS-006 as the nearest existing RCDS work on observation and horizons, without assuming a connection. | Pinned primary copies, exact locators, conflicts and a novelty disposition; no activation. |
| RCDS-008 Phase 1 | Select at most one bounded mathematical target from C1, C2 or C0 and write target-relative dependency and failure audits. | Separate maintainer target decision and activation record. |
| Possible follow-on A | If two admissible choices produce orders, characterize translation, compatibility and invariant order-theoretic content. This is the clock/reference-choice branch. | RCDS-008 must first supply two precisely defined choices and orders; otherwise keep it inside C2 or defer it. |
| Possible follow-on B | Compare a proven mathematical accessible-region construction with one selected physical horizon or causal-growth model. | Separate physical theory, source audit and maintainer decision. No entropy or arrow-of-time claim is inherited from the mathematical model. |

Keeping the branches separate prevents the programme from treating three distinct claims as one: that the whole supplies mathematical structure, that an internal choice selects a view, and that a physical horizon or arrow follows.

RCDS-006 is the nearest existing RCDS investigation by title and theme because it studies observation and horizons through distinguishability. Phase 0 must compare definitions and scope before asserting any relationship; this planning note imports no RCDS-006 result and changes neither investigation.

## Status and stopping point

- RCDS-008 is **Planned: literature and definition audit only**.
- No candidate is selected and no authoritative investigation record exists.
- RCDS-007 remains unchanged and open for independent review under issue #204.
- Nothing here is evidence for RCDS, a contribution claim, a physical model or a conclusion of alpha-8.
- Stop after the Phase 0 source-and-definition packet. Target selection and activation require a separate maintainer decision.

## Attribution

Prepared on 2026-12-20 with AI assistance (OpenAI Codex) at Christopher D. Cavell's request, from the maintainer's proposed direction and a bounded primary-source relevance check. The maintainer remains responsible for the proposal. The source check is not independent review, and the hypothesis has not been established.
