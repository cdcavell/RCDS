# RCDS-012 — When is a structural description sufficient?

**Phase 0A definitions and provisional target — 2026-12-23.** Lifecycle: **Planned**. Review: **not independently reviewed**. Parent [#280](https://github.com/cdcavell/RCDS/issues/280); this phase [#281](https://github.com/cdcavell/RCDS/issues/281). The maintainer instructed Phase 0A on 2026-12-23, in parallel with the outstanding independent reviews; that overrides the scheduling preference in #280, not any review requirement. This is a planning record, not an authoritative investigation record or a mathematical finding.

**Current checkpoint:** the maintainer [confirmed the definitions and the pilot](#maintainer-confirmation-and-freeze) on 2026-12-23 and chose to send the pilot to [#282](https://github.com/cdcavell/RCDS/issues/282). The pilot is well typed but elementary, and it meets two of its own disqualification criteria; that concern was carried to the #282 hard gate. [Phase 0B](#phase-0b-source-and-sufficiency-audit-issue-282) (#282, dated 2026-12-23) reports the audit: on the frozen labeled class the baseline does not determine the target (K1), and the gap is exactly the omitted realized successor. The 0B hard gate found no eligible target and recommended stopping. The maintainer then expressly instructed #283; [Phase 0C](#phase-0c-additional-information-controls-and-synthesis-issue-283) (dated 2026-12-23) works through extra-information controls, marks observation not applicable and leaves the recommendation unchanged. The maintainer then selected [C0, no suitable bounded target](#maintainer-decision-c0-no-suitable-bounded-target-issue-286), under [#286](https://github.com/cdcavell/RCDS/issues/286); bounded planning is complete. The sections before Phase 0B are the Phase 0A record as merged; its decision and early-stop concern are unchanged.

## Question and limits

In one declared class of models and for one independently specified target, do Structure, Perspective and Choice determine the target? An answer is relative to the declared description, class and target. It cannot show that reality has, or lacks, a further ingredient. No fourth ingredient is assumed, and neither is the claim that exactly three are fundamental.

**Evidence boundary.** The baseline is release alpha-11 at commit [148c803](https://github.com/cdcavell/RCDS/tree/148c8037be8b0f47291a132e87aee9affb12276c). No literature was searched or opened in this phase, and no bibliography entry was added. The arguments below are local, elementary and derived from the definitions stated here; they claim no novelty and were not computed by the engine.

**Boundaries kept from earlier records.** Nothing below changes or reopens these.

| Record | Status carried forward | Not imported here |
| --- | --- | --- |
| [RCDS-007](investigations/RCDS-007.md) | Provisional, *mixed*; conditional clock readings, not emergence of temporal order; review #204 open | No clock, reading or flow parameter |
| [RCDS-008](rcds-008-preliminary-definitions.md), [RCDS-009](rcds-009-preliminary-definitions.md), [RCDS-010](rcds-010-preliminary-definitions.md) | C0 within their audited routes; not impossibility results; reviews #232, #250 and #266 open | No region assignment, polarity or primitive time |
| [RCDS-011](rcds-011-preliminary-definitions.md) | Revise/defer; candidate unactivated; review #276 open | No graph-view premise or observation audit |

## Baseline definitions

These are local conventions taken from #281, not conclusions from research. Each is a choice; what depends on it is stated with it.

**Structure ($S$).** A declared carrier with specified relations, operations or laws that supply the admissible configurations. Its contents are listed exactly. It is not “everything that exists”, and it may not contain the target property merely to guarantee sufficiency.

**Perspective ($V$).** A specified admissible vantage or mark, together with any declared access or identification convention. The mark is specified from outside. It is not the description accessible from that vantage ($O$), and it is not a represented or self-inclusive observer.

**Choice ($C$).** One specified selected admissible alternative under declared semantics. It is not the set of allowed alternatives. No agency, free will, time or unique realization is assumed.

Seven items are easily confused with the selected alternative. The pilot treats them as follows.

| Item | In the pilot | Part of the baseline? |
| --- | --- | --- |
| Option set | Labels enabled at the marked vertex | Derivable from $S$ and $V$ |
| Eligibility rule | A label is eligible when it has at least one successor there | Fixed by the class definition |
| Selection rule | None declared; how the label came to be selected is not modeled | No |
| Selected token | The label $a$ | Yes: this is $C$ |
| Realized outcome | The successor $w$ | No: it belongs to the full model only |
| Probability law | None declared | No |
| Seed or resolution rule | None declared | No |

**Determination.** Let $M$ be a class of full models, $B=(S,V,C)$ the baseline read from a model, and $P$ a target property. $B$ *determines* $P$ on $M$ when any two models in $M$ with equal baselines have equal values of $P$. One pair in $M$ with equal baselines and different values refutes this. Examples that agree do not establish it.

$O$-determination is the same condition with an accessible description $O$ in place of $B$. The two are different questions: a baseline can settle a target that an internal reading does not. No $O$ is declared in this phase, because the pilot supplies no narrow, independent definition of one.

## Provisional pilot, stated exactly

A full model is $m=(Q,A,R,v,a,w)$, where:

- $Q$ is a finite nonempty set of vertices and $A$ a finite nonempty set of labels;
- $R\subseteq Q\times A\times Q$ is the complete admissible transition relation;
- $v\in Q$ is the marked vertex and $a\in A$ the selected label;
- $w\in Q$ is the realized successor, with $(v,a,w)\in R$.

The class $M_0$ contains all such models. The baseline is $S=(Q,A,R)$, $V=v$, $C=a$. The target $P(m)$ is “$w$ is terminal”: no $(w,b,x)$ is in $R$ for any label $b$ and vertex $x$.

**Comparison.** Baselines are compared by equality, or by a bijection of vertices that preserves and reflects every labeled transition, keeps each label fixed and carries mark to mark. Relabeling is not allowed. $P$ is invariant under such a bijection when it also carries $w$ to $w$. The two comparisons give the same determination question on any class closed under these bijections, because one model can be transported onto the other's baseline.

**Conventions that make the pilot more exact than #281.** Each is a choice or a consequence of the typing, not a finding.

- *Finite label set.* #281 says the transition structure is finite and nonempty; this record reads that as covering $A$ as well as $Q$. No argument below uses the finiteness of $A$.
- *Nonempty label set.* This excludes no model. A full model contains a label $a\in A$ and a vertex $v\in Q$, so neither set can be empty. It is stated only to keep the class visibly non-vacuous.
- *Single label.* When $A$ has one element, $C$ adds nothing to $S$ and $V$: this is the trivial-choice boundary case. The pilot can still be undetermined there, because K1 uses only one label.
- *Labels fixed.* Models are compared as labeled models, not up to a permutation of labels. $P$ quantifies over every label, so it is well typed with or without this convention, and renaming the labels in $R$ and $a$ together does not change it (K9). The convention fixes what counts as the same baseline; it does not affect the answers below. Under it, both relabeled versions of K4 are different labeled models with different baselines, so K9 is a typing and scope control. It is not an equal-baseline pair and does not bear on sufficiency.

**Time.** $R$ records which transitions are admissible. “Successor” and “terminal” are names for positions in $R$; no duration, before-and-after or physical dynamics is supplied or derived.

## What the pilot settles by hand

Write $R_a(v)$ for the set of $x$ with $(v,a,x)\in R$. It is nonempty on $M_0$.

**Observation.** Fix a baseline. The models in $M_0$ over it correspond exactly to the elements of $R_a(v)$, one for each possible $w$. So $P$ is constant over that baseline exactly when the elements of $R_a(v)$ are all terminal or all nonterminal. This only unfolds the definitions. Classification: derived from local definitions.

**Controls.** Labels are $a$ and $b$; only the listed transitions are admissible. “Full set” means all successors permitted by the baseline.

| Control | Admissible transitions | Baseline and outcome | Result |
| --- | --- | --- | --- |
| K1, insufficiency | $(0,a,1)$, $(0,a,2)$, $(2,a,1)$ | $v=0$, label $a$; $w=1$ or $w=2$ | $1$ is terminal, $2$ is not: $B$ does not determine $P$ on $M_0$ |
| K2, unique successor | (i) $(0,a,1)$; (ii) $(0,a,1)$, $(1,a,0)$ | $v=0$, label $a$; $w=1$ | Determined; terminal in (i), nonterminal in (ii), so $P$ is not constant on the unique-successor class |
| K3, uniform successors | (i) $(0,a,1)$, $(0,a,2)$; (ii) those with $(1,a,0)$, $(2,a,0)$ | $v=0$, label $a$; full set $1,2$ | $P$ is determined although $w$ is not |
| K4, Choice matters | $(0,a,1)$, $(0,b,2)$, $(2,a,1)$ | $v=0$; label $a$ gives $w=1$, label $b$ gives $w=2$ | Same $S$ and $V$, different $P$ |
| K5, Perspective matters | $(0,a,1)$, $(1,a,2)$ | label $a$; $v=0$ gives $w=1$, $v=1$ gives $w=2$ | Same $S$ and $C$, different $P$ |
| K6, outcome supplied | Any | $w$ added to $B$ | Determined at once, because $P$ is a function of $R$ and $w$ |
| K7, resolution rule supplied | Any | A rule giving $w$ from $(S,v,a)$ is imposed | Determined; the rule supplies the outcome |
| K8, target encoded | Any | $P$ added to $B$ | Determined vacuously; excluded as an explanation |
| K9, relabeling | K4 with $a$ and $b$ exchanged: $(0,b,1)$, $(0,a,2)$, $(2,b,1)$ | $v=0$; exchanged in $R$ and $C$: label $b$ gives $w=1$; exchanged in $R$ only: label $a$ gives $w=2$ | From K4 with label $a$: exchanging both keeps $P$ (terminal); exchanging in $R$ only changes the baseline and here changes $P$ |

K1 and K2 show that neither answer is vacuous. K4 and K5 show that Perspective and Choice are not idle. K6 and K7 close the gap with ordinary outcome information, which is no evidence of a new primitive. A declared probability law would fix how likely each value of $P$ is, but not the individual outcome when both values have positive probability.

**Class restrictions.** Consider restrictions that depend only on the baseline.

- On the *unique-successor* class, $R_a(v)$ has one element and $B$ determines $P$. The restriction makes $w$ derivable from $B$.
- The largest such class on which $B$ determines $P$ is the one where successors are uniform, as in K3. Adopting it as a premise would assume the conclusion.
- A restriction on $w$ itself is different in kind. It is a resolution rule, as in K7, and not a condition on the baseline.

**An explicit description is already available.** On any class restricted only through the baseline and on which $B$ determines $P$, the target holds exactly when *some* $a$-successor of $v$ is terminal. This is written directly in terms of $R$, $v$ and $a$: $\exists u\,(R(v,a,u)\wedge\forall b\,\forall x\,\neg R(u,b,x))$. The formula follows from the observation above; no source was used. The pilot therefore leaves no gap between “determined by the baseline” and “definable from the baseline” for a definability theorem to close.

## Criteria for a usable target

These are the criteria the pilot, or any approved replacement, must meet. They are stated so that later controls cannot change them.

| Criterion | Requirement |
| --- | --- |
| Sufficiency | A class-wide argument that equal baselines force equal $P$; agreeing examples are not enough |
| Insufficiency | One explicit pair in the frozen class with equal baselines and different $P$ |
| Non-vacuity | The class is nonempty, $P$ takes both values, and some baseline admits more than one full model |
| Class restrictions | Stated before evaluation, justified independently of the desired answer |
| Anti-encoding | $P$, or data that fixes $P$ by definition, is not placed in the baseline |
| Informativeness | The answer does not follow merely from leaving out the object that $P$ describes |

## Disqualification check on the pilot

| Would disqualify the target | Pilot | Reason |
| --- | --- | --- |
| Trivial | **Met** | The answer over every baseline follows by inspecting $R_a(v)$ |
| Circular | Not met | $P$ is defined from $R$ and $w$, and $B$ contains neither $w$ nor $P$ |
| Already addressed by RCDS-011 | Partly | The class and the external baseline are new; the form of the test is not (see below) |
| Ill typed | Not met | Class, baseline, target and comparison are fully specified |
| Arbitrarily omitted input | **Met** | $P$ is a property of $w$, and $w$ is the item the baseline leaves out |

**Relation to RCDS-011.** Both ask whether equal data force equal values of a property. RCDS-011 asked it of an observation; here it is asked of an external baseline. RCDS-011's [Table 3](rcds-011-preliminary-definitions.md#table-3-compatible-configurations-and-identifiable-properties) already shows the pattern: a reading that returns one bit leaves properties of the other bit undetermined. K1 repeats that pattern with $w$ as the missing item. No RCDS-011 result is used or changed.

## Recommendation, decision and rejected alternatives

**Drafting recommendation: early stop, routed to #286.** #281 states that a pilot found elementary must be rejected for target selection, not inflated into a result or replaced by a broad search. The drafting assistant recommended a stop on that ground.

**Maintainer decision: send the pilot to #282 unchanged.** The maintainer chose this on 2026-12-23 with the recommendation and its reason in view. The two criteria marked *met* above stay on record as an open concern for the #282 hard gate, which can still stop the programme. This records a decision to audit the pilot. It does not select a target for reproduction. It is not a finding that the pilot is non-elementary or eligible, that Structure, Perspective and Choice are sufficient or insufficient in general, or that the baseline lacks anything beyond the realized successor it omits.

| Alternative | Disposition |
| --- | --- |
| Stop now and route to #286 | Recommended by the drafting assistant; not chosen by the maintainer |
| Add $w$ or a resolution rule to the baseline | Rejected: supplies the outcome (K6, K7) |
| Restrict to uniform successors | Rejected as a premise: assumes the conclusion |
| Take the selected transition $(v,a,w)$ as Choice | Rejected: places the realized outcome in the baseline |
| Substitute a different target | Not attempted: requires a recorded maintainer-approved refinement before any source search |

**Question for #282.** For the frozen class $M_0$ and target $P$, does a checked primary source state a determination or definability result whose hypotheses this class meets, and does it say anything beyond the explicit formula above? If not, the hard gate in #282 routes to #286. Beth's 1953 definability theorem stays an **unchecked lead**: its statement, its hypotheses, its behavior on finite models and its relevance here are not asserted.

**Reopening.** A replacement target would need a baseline justified independently of the target, a target that is not simply a property of the omitted item, and an answer not visible by inspection.

## Maintainer confirmation and freeze

| Item | State |
| --- | --- |
| Phase 0A execution | Instructed by the maintainer, 2026-12-23 |
| Definitions of $S$, $V$ and $C$, as written in #281 and restated above | **Confirmed** by the maintainer, 2026-12-23 |
| Pilot class, baseline, target and comparison, as written in #281 | **Confirmed** as they stand by the maintainer, 2026-12-23 |
| Disposition | **Send the pilot to #282**, with the triviality concern on record |
| Freeze | The baseline, class, target and comparison are frozen for #282 |

The confirmation was given on the wording of #281. The exact typing above was drafted from that wording; where it is more specific (the [stated conventions](#provisional-pilot-stated-exactly): a finite nonempty label set, and labels held fixed under comparison), the maintainer accepts it by merging this packet. Confirmation covers planning conventions and the decision to audit, not eligibility. If the two are ever found to differ, #281 governs until a correction is recorded.

A change to a frozen item needs a separately documented stop or revision. #282 begins only after this packet is merged and the maintainer separately instructs it. #283 and #286 are not authorized.

No target is selected for reproduction, no investigation activated and no proof obligation created. The seven mathematical reviews (#21, #89, #104, #122, #141, #187, #204), the four methodology reviews (#232, #250, #266, #276), their coordination under #207 and the deferred publication steps (#23, #134) are unchanged.

## Phase 0B: source and sufficiency audit (issue #282)

**Date:** 2026-12-23. **Planning only; not independently reviewed.** The maintainer instructed Phase 0B on 2026-12-23, after [PR #287](https://github.com/cdcavell/RCDS/pull/287) merged. The Phase 0A text above is pinned at [a91dccc](https://github.com/cdcavell/RCDS/blob/a91dccc740290c23a406bd28018d3d09aca7e543/docs/rcds-012-preliminary-definitions.md) and kept as history; this supplement adds to it and changes no frozen item.

**Result in brief.** On the frozen class $M_0$ the baseline does **not** determine the target; K1 is a complete counterexample. The gap is exactly the omitted realized successor. This is ordinary missing outcome data, not evidence for a further ingredient. No checked source supplies an informative result about this target, and no definability theorem helps: the target is not implicitly defined on this class. The audit finds **no eligible target** and recommends that the hard gate **stop** and route to [#286](https://github.com/cdcavell/RCDS/issues/286), without #283.

### Lock check

| Item required by #282 | State |
| --- | --- |
| Baseline, class, target and comparison recorded | Yes: [pilot](#provisional-pilot-stated-exactly) |
| Maintainer confirmation recorded | Yes: [confirmation and freeze](#maintainer-confirmation-and-freeze), 2026-12-23 |
| Choice separated from outcome | Yes: $C$ is the label $a$; the successor $w$ is in the full model only |
| External baseline $B$ separated from an accessible description $O$ | Yes: no $O$ is declared, and none is introduced here |

The audit could therefore proceed.

### Source register

The cap is three routes with one version each. All three were used on 2026-12-23 and the budget is spent. **S** marks what a source states; **L** marks local reasoning in this record.

| Route and version | Checked passages | Limits and disposition |
| --- | --- | --- |
| B-1, Beth lead: E. W. Beth, “On Padoa's Method in the Theory of Definition”, 1953, pp. 330–339, DOI 10.1016/S1385-7258(53)50042-3 | **None.** Only the Crossref metadata record was read | **Inaccessible.** The publisher page offered no free full text in one automated reading and showed a human-verification page in another; that check was not attempted. The Dutch academy's digital library lists other papers by Beth but not this one. Beth's own language, hypotheses and wording remain unchecked, so no bibliography entry is added. This route is **spent**, not left open to retry |
| B-2, finite models: Gurevich (1984) [@gurevich1984tailored], [author-hosted copy](https://web.eecs.umich.edu/~gurevich/Opera/60.pdf) | §1: statement of the Beth Definability Theorem, p. 180; Weak Definability Theorem, pp. 180–181; Theorem 1 and its Lemma, p. 181; proof of Theorem 1, p. 182; Historical Remarks, p. 185 | Read as page images. The copy is a re-typeset file with printed page numbers 175–216; it was not compared with the Springer edition. The Ehrenfeucht-game step in the Lemma is a sketch in the source and was not reconstructed. Other sections were not audited |
| B-3, the fixed target: Plotkin [@plotkin1981structural], [course-hosted copy](https://people.csail.mit.edu/feser/pld-s23/plotkin81structural.pdf) | Definition 1.2.1, p. 4; Definition 1.2.2, p. 5; Definition 1.4, p. 9; labeled terminal systems, p. 10 | Read as page images. The title page gives neither a date nor a report number; the 1981 Aarhus report identification comes from secondary listings. Not compared with the original report or later reprint. Used for definitions only |

**Search record.** The queries combined Beth, the paper title and the publisher or academy archive; Gurevich, Beth and finite structures; Keller, “Formal Verification of Parallel Programs”; and Plotkin, transition system and terminal configurations. Keller's paper was not read; Plotkin (p. 10) says only that the idea of labels seems to originate with Keller. A search result opened while looking for Beth's paper was K. L. de Bouvère's 1959 dissertation; only an automated listing of its contents was seen and nothing is taken from it. Search summaries were used to find sources, not as evidence.

### What the sources say

**Definability in the classical setting (S, B-2 p. 180).** A sentence $\varphi(P)$ defines an $l$-ary relation $P$ *implicitly* when $\varphi(P)$ and $\varphi(P')$, for a new symbol $P'$, together imply that $P$ and $P'$ agree. The theorem then gives an *explicit* first-order formula $\theta$ in the vocabulary of $\varphi(P)$ without $P$, such that $\varphi(P)$ implies that $P$ and $\theta$ agree. Implication ranges over all structures, finite or infinite. This is Gurevich's statement of the theorem, not a check of Beth's paper.

**Finite structures (S, B-2 pp. 181–182).** Theorem 1 states that the Craig, Beth and Weak definability theorems fail in the finite case. The refuting example is a unary relation: the even-numbered elements of a finite linear order. A first-order sentence fixes that relation, but by part (iii) of the Lemma no first-order formula in the order alone defines it. Part (ii) says that no first-order sentence in the order alone holds exactly in the finite linear orders of even size. Gurevich disclaims priority for the failure and gives no earlier reference (p. 185).

**Transition systems (S, B-3).** A labeled transition system is a set of configurations, a set of labels and a relation contained in configurations × labels × configurations (Definition 1.4). Forgetting $v$, $a$ and $w$, each pilot model is a finite example. In a *terminal* transition system the set $T$ of final configurations is an extra component, required only to contain no configuration with an outgoing transition (Definition 1.2.2, unlabeled; p. 10 carries the idea to labeled systems). The pilot's “terminal” is defined from $R$ instead: it is the largest set $T$ that this condition allows. The passages checked give definitions and no determination theorem.

### Does the definability distinction apply?

**Determination is not the same as implicit definability (L, using S).** Determination, as defined above, places no condition on how the class or the target is described. Implicit definability, as B-2 states it, needs a first-order sentence. They can differ: on finite linear orders, let the baseline be the order and the target be “the number of elements is even”. The baseline determines the target, since equal orders have equal size. No first-order sentence fixes this yes/no target: replacing $P$ by “true” in such a sentence would give a sentence true exactly in the even orders, against part (ii) of the Lemma. So the equivalence that #282 asked about must not be assumed.

**The pilot can be written in that form (L).** Encode vertices and labels by two disjoint unary predicates, with $R$, $v$ and $a$ as symbols, and let $P$ be a yes/no (0-ary) symbol. Up to typing conditions, the baseline–target pairs arising from $M_0$ are the finite models of

$$\varphi(P):\quad \exists w\,\bigl(R(v,a,w)\wedge(P\leftrightarrow\tau(w))\bigr),\qquad \tau(w):=\forall b\,\forall x\,\neg R(w,b,x).$$

On this pilot, “$B$ determines $P$” therefore does coincide with “$\varphi(P)$ defines $P$ implicitly”, over finite structures. The restriction to finite structures is imposed from outside; $\varphi$ does not express it. No claim is made that other classes or targets can be written this way.

**No definability theorem helps here (L).** Point 1 settles the pilot. Points 2 and 3 are conditional and do not apply to $M_0$ itself:

1. *The hypothesis fails on $M_0$.* K1 gives one baseline with both values of $P$, so $P$ is not implicitly defined. No explicit definition of $P$ from the baseline exists there either, because an explicit definition would give equal baselines equal values. K1 is finite, so both statements hold over finite structures and over all structures alike.
2. *If a single sentence implicitly defined a yes/no target, the conclusion would be immediate.* Suppose a sentence $\varphi(P)$ with 0-ary $P$ defines $P$ implicitly over some class of structures for the remaining symbols. Then $\varphi(\text{true})$, the sentence obtained by replacing $P$ with “true”, is an explicit definition relative to $\varphi(P)$. If $\varphi(P)$ and $P$ hold, then $\varphi(\text{true})$ holds. If $\varphi(P)$ and $\varphi(\text{true})$ hold, both the given value and the value “true” satisfy $\varphi$, so by uniqueness $P$ is true. This uses nothing about finiteness and does not use Beth's theorem. It covers one sentence only, not implicit definition by an infinite set of sentences or by a class alone. The even-order example shows the difference: over finite orders, an infinite set of sentences, one for each size, fixes that target, but no single sentence does.
3. *On subclasses where $B$ does determine $P$, the formula is the one already found.* For the pilot, $\varphi(\text{true})$ is $\exists w\,(R(v,a,w)\wedge\tau(w))$, which is the [Phase 0A formula](#what-the-pilot-settles-by-hand) with its bound vertex renamed. If the subclass is given by a first-order condition on the baseline, that condition is an additional conjunct and is already true there. On $M_0$ the formula says only that *some* permitted successor is terminal; it does not define $P$.

Consequently the finite failure, as stated in Gurevich's Theorem 1 in the copy consulted, is a real limit on transferring the classical theorem, but it does not affect this pilot. Its example is a unary relation, and by point 2 no yes/no target implicitly defined by one sentence can fail in that way. Beth's paper was not read, so nothing here is attributed to it. This is an elementary local argument. No novelty is claimed and no search for earlier statements of it was made.

### Baseline sufficiency

**Counterexample on the frozen class.** Take $Q=\{0,1,2\}$, $A=\{a\}$, $R=\{(0,a,1),(0,a,2),(2,a,1)\}$ and $v=0$. This is K1. The models with $w=1$ and $w=2$ are both admissible, because $(0,a,1)$ and $(0,a,2)$ are in $R$. Their baselines are equal. Vertex $1$ has no outgoing transition, so $P$ holds in the first; $(2,a,1)$ is in $R$, so $P$ fails in the second. One such pair is enough: $B$ does not determine $P$ on $M_0$.

**Where the baseline is sufficient.** On a class restricted only through the baseline, sufficiency holds exactly when, for every admitted baseline, the $a$-successors of $v$ are all terminal or all nonterminal. The class-wide argument is the Phase 0A observation: the models over a baseline correspond to those successors. Unique successors are a special case. These are different, restricted classes; they do not make $B$ sufficient on $M_0$.

| Check required by #282 | Outcome |
| --- | --- |
| Non-vacuity | Holds: $M_0$ is nonempty, $P$ takes both values, and K1's baseline has two full models |
| Deliberate omission | **Present:** $P$ is a property of $w$, and $w$ is the only component of the full model that $B$ omits |
| Direct encoding of $P$ | Absent from $B$; adding $P$ settles it vacuously (K8) |
| Ordinary outcome or resolution-rule information | Closes the gap completely (K6, K7). This is missing ordinary data, not evidence of a further ingredient |
| Class restrictions | Uniform successors assume the conclusion; unique successors make $w$ derivable |
| Redundancy | None in general: K4 and K5 show that $C$ and $V$ matter |
| Reduction to RCDS-011 or an elementary control | **Yes in form:** K1 has the pattern of RCDS-011's Table 3, a known part leaving a property of the omitted part open. No RCDS-011 result is used or changed |

**Are $B$ and $P$ meaningful independently?** Each is. Labeled transition systems, a marked configuration and terminal configurations are ordinary notions (B-3), and $P$ is not named in $B$. That makes the question well posed. It does not make it informative, because the answer depends only on whether the allowed successors disagree.

**What can be inferred.** For this class and target, the marked vertex, the label and the full relation leave the terminality of the successor open whenever permitted successors differ in it. Nothing follows about Structure, Perspective and Choice in other classes, about other targets, or about what reality contains. The possibility that such a baseline suffices for some other independently justified target remains open.

### Gates

| Gate | Disposition |
| --- | --- |
| G1 Frozen class | Met: unchanged from Phase 0A |
| G2 Anti-encoding | Met: $B$ contains neither $w$ nor $P$ |
| G3 Baseline sufficiency | Resolved: insufficient on $M_0$, by one explicit pair |
| G4 Potential extension relevance | Resolved without an extension study: $w$, or a rule that fixes it, determines $P$. No question remains for #283 |
| G5 Observational relevance | Not applicable: no $O$ is declared and none is needed to answer the question |
| G6 Choice provenance | Declared: $a$ is supplied. No selection rule, agency or probability is modeled |
| G7 Scope and no ontology | Kept: the result is relative to $M_0$, $B$ and $P$ |
| G8 Sources and bounded eligibility | **Not met:** B-1 is unread, B-2 does not apply to the pilot, and B-3 gives definitions only. No source-backed informative candidate results |

The verdict does not depend on Beth's paper. Points 1 to 3 and the counterexample are local arguments.

### Decision packet for #286

These are the parts #286 needs, so that the disposition can be made without reopening the audit.

| Part | Where it is recorded |
| --- | --- |
| Pinned Phase 0A evidence | Commit [a91dccc](https://github.com/cdcavell/RCDS/blob/a91dccc740290c23a406bd28018d3d09aca7e543/docs/rcds-012-preliminary-definitions.md) |
| Class, baseline, target and comparison | [Pilot](#provisional-pilot-stated-exactly) and [freeze](#maintainer-confirmation-and-freeze) |
| Control matrix K1–K9 | [Phase 0A controls](#what-the-pilot-settles-by-hand), reused unchanged; K1 is worked in full under [Baseline sufficiency](#baseline-sufficiency) |
| Sources, locators and access limits | [Source register](#source-register); the three-route cap is spent, including the inaccessible Beth route |
| Gate dispositions G1–G8 | [Gates](#gates) |
| RCDS-011 compatibility | Compatible and not transferred: the form of K1 matches RCDS-011's Table 3, but its graph views, observation map and acyclicity candidate are not used, and its Revise/defer disposition is unchanged |
| Limits | No independent review; no computation; the result is relative to $M_0$, $B$ and $P$ |

Closing #282 records that this audit is finished. It does not close #283 as not planned, retire or complete RCDS-012, or settle #280. Those steps belong to #286.

### Hard gate: recommendation and next action

**Outcome: insufficient on the frozen class, and no eligible target.** The target is independently specified, non-circular and non-vacuous, but it is not mathematically informative. The Phase 0A triviality concern is confirmed by the audit.

**Recommendation: stop substantive planning and route directly to #286.** For the disposition there, the drafting assistant recommends **C0, no suitable bounded target**, limited to this pilot and these three routes. It would not be an impossibility result. Revise/defer is the alternative if the maintainer wants to keep the question open for a replacement pilot. The decision belongs to the maintainer and is **not** made here.

| Alternative | Disposition |
| --- | --- |
| Proceed to #283 | Not recommended: no unresolved extension or observation question was identified |
| Replace the target, or make it a relation so that a definability theorem has content | Not attempted: #282 forbids a new target search |
| Treat K1 as a result about Structure, Perspective and Choice | Rejected: it reflects only the omitted successor |
| Treat the finite failure in B-2 as applying to the pilot | Rejected: it concerns a different kind of target |

**Added to the Phase 0A reopening conditions.** If a later proposal relies on a definability theorem, its target should be a relation on the structure, not one yes/no fact. It should also state whether infinite structures are included.

**Unresolved.** Beth's original text; comparison of B-2 and B-3 with their original printings; independent human review. #283 and #286 are not authorized by this supplement. No target is selected for reproduction, no investigation is activated and no proof obligation is created. The seven mathematical reviews, the four methodology reviews, #207 and the deferred publication steps listed above are unchanged.

## Phase 0C: additional-information controls and synthesis (issue #283)

**Date:** 2026-12-23. **Planning only; not independently reviewed.** The Phase 0B text above is pinned at [80dbda2](https://github.com/cdcavell/RCDS/blob/80dbda232381e03503c059db34dcfc81e85061c2/docs/rcds-012-preliminary-definitions.md), the merge of [PR #288](https://github.com/cdcavell/RCDS/pull/288), and kept as history. No frozen item changes. No source was opened, no bibliography entry was added and nothing was computed by the engine.

**Authorization, stated exactly.** The Phase 0B gate recommended skipping this phase, and #283 asks for a maintainer go decision that names a specific unanswered question. On 2026-12-23, after PR #288 merged, the maintainer expressly instructed work on #283 together with #286. The instruction did not name a question. This supplement therefore takes only the question #283 itself poses for the frozen pilot, and it does not claim that Phase 0B had left one open.

**Why this follows a gate that recommended stopping.** The hard gate was a recommendation, and going further was reserved to the maintainer, who gave that instruction. The gate result is not reversed. This phase was limited to the frozen pilot: no source search, no target search, no change to a frozen item and no reopening of the spent three-route cap. It comes after the Phase 0B recommendation and is not offered as its justification; that recommendation stands on Phase 0B alone.

**Question.** For the frozen $M_0$, $B$ and $P$, which kinds of extra datum $E$ make $B$ together with $E$ determine $P$, and does any of them amount to more than ordinary missing information?

**Result in brief.** An extra datum is enough exactly when, over each baseline, it separates the terminal permitted successors from the nonterminal ones. Any datum that does so already yields $P$ once $B$ is known, so $P$ itself is the least such datum. The realized successor is sufficient, but it is neither necessary nor unique. The observation part is **not applicable**. No eligible target results. This confirms the Phase 0B recommendation to stop.

### What an extra datum is

An *extra datum* $E$ is a function on the full models of $M_0$, with values in a declared set or in the model's own vertices. It must respect the frozen comparison: a bijection that carries one full model to another also carries the value of $E$.

- **Expansion:** the baseline $B$ becomes $(B,E)$.
- **Reduct:** forgetting $E$ returns $B$.
- **Projection:** a full model $m$ is sent to $(B(m),E(m))$, and determination is tested on that pair as in [Phase 0A](#baseline-definitions).

The *models over a baseline* are the full models with that baseline. They correspond to the permitted successors $R_a(v)$.

**Criterion (L).** $(B,E)$ determines $P$ on $M_0$ exactly when, over every baseline, no terminal and nonterminal permitted successor share a value of $E$. Equivalently, $P$ is constant on every fiber of the pair $(B,E)$, that is, on every set of full models sharing one value of $B$ and one of $E$. In particular a sufficient $E$ must separate the two K1 models; separating that one pair is necessary, not enough. This unfolds the definition of determination, as the Phase 0A observation did. Three consequences follow directly:

1. *A function of $B$ never helps.* If $E=f(B)$, it is constant over each baseline and separates nothing.
2. *$P$ is the least sufficient datum.* If $(B,E)$ determines $P$, then $P=g(B,E)$ for some function $g$. So every sufficient $E$ contains the answer relative to $B$, and supplying $P$ itself is always enough.
3. *No particular datum is necessary.* What is necessary is the separation, and different data can provide it.

### Control matrix

Unless a row says otherwise, use this one baseline: $Q=\{0,1,2,3,4\}$, $A=\{a,b\}$, $v=0$, selected label $a$, and exactly the transitions $(0,a,1)$, $(0,a,2)$, $(0,a,3)$, $(0,a,4)$, $(2,a,1)$, $(4,a,1)$, $(0,b,3)$, $(0,b,4)$. The permitted successors are $1,2,3,4$; $1$ and $3$ are terminal, $2$ and $4$ are not.

| Control | Extra datum $E$ | Function of $B$? | Varies over the baseline? | $(B,E)$ determines $P$ on $M_0$? | Eligible as an informative extension? |
| --- | --- | --- | --- | --- | --- |
| X1, redundant | The number of $a$-successors of $v$ | Yes | No, always $4$ | No | No: $E=f(B)$ adds nothing |
| X2, varies but irrelevant | Whether $(v,b,w)\in R$ | No | Yes: false for $1,2$; true for $3,4$ | No: each value covers a terminal and a nonterminal successor | No: nonredundant, yet irrelevant to $P$ here |
| X3, relevant but insufficient | Whether $w=v$, on the baseline with $(0,a,0)$, $(0,a,1)$, $(0,a,2)$, $(2,a,1)$ | No | Yes: true for $0$; false for $1,2$ | No: “true” forces nonterminal, “false” leaves $1$ and $2$ open | No: relevance is not sufficiency |
| X4, omitted outcome | The realized successor $w$ | No | Yes | Yes, by definition: $P$ is a property of $w$ | No: ordinary outcome information (K6) |
| X5, omitted rule | A rule $\rho$ giving a permitted successor for each baseline, with $w=\rho(B)$ required | One imposed rule adds no datum but changes the class; a rule that may differ between models is not a function of $B$ | Only if different rules are admitted | Yes, once the rule is imposed or supplied | No: ordinary rule information (K7); see below |
| X6, target encoded | $P$ | No | Yes | Yes, vacuously | No: excluded as an explanation (K8) |
| X7, changed class | None; only baselines with uniform successors are admitted | Not applicable | Not applicable | Not a question about $M_0$; on the smaller class $B$ alone does | No: the class changed, not the information (K2, K3) |
| X8, alternative datum | The number of transitions leaving $w$ | No | Yes: $0,1,0,1$ for $1,2,3,4$ | Yes: $P$ holds exactly when it is $0$ | No: it carries $P$ by definition, without identifying $w$, since $1$ and $3$ agree |

“Eligible” means: could the datum support an informative bounded target under the Phase 0A [criteria](#criteria-for-a-usable-target)? None can.

**On X5.** One fixed rule for the whole class restricts the class to the models that obey it, and then $B$ alone determines $w$. If the rule may differ between models, it is a further component of the full model and must be supplied. A single rule on all of $M_0$ also cannot respect the frozen comparison. With only $(0,a,1)$ and $(0,a,2)$ admissible and $v=0$, exchanging $1$ and $2$ preserves the baseline but moves either choice. Such a rule therefore needs information beyond the baseline. This is a typing limit on rules, not a finding about Choice.

### Distinctions kept apart

| Notion | Status for the pilot |
| --- | --- |
| Variation over a baseline | Shown for X2, X3, X4, X6 and X8 |
| Scoped relevance | Shown for X3, X4, X6 and X8: some value of $E$ settles $P$ over a baseline that leaves it open |
| Scoped sufficiency | Shown for X4, X6 and X8 on $M_0$; X5 needs its rule imposed or supplied |
| Necessity | Not a property of any listed datum: X4 and X8 are each sufficient, and X8 does not determine $w$ |
| Uniqueness and minimality | $w$ is neither unique nor minimal; the least sufficient datum, relative to $B$, is $P$ itself |
| Definability | With $w$ supplied, $P$ is the formula $\tau(w)$ of [Phase 0B](#does-the-definability-distinction-apply); without it, no baseline definition exists on $M_0$ |
| Independence of axioms | Not assessed: no axiom system for the three baseline notions was fixed |
| Ontology | Nothing follows |

**Why this gives no fourth ingredient.** Each sufficient row supplies the outcome, a rule for the outcome, or a property of the outcome. By consequence 2, the search for the least extra datum returns the target that was asked about. The pilot therefore cannot single out an independent further ingredient, whatever it is called.

### Observation: not applicable

#283 allows an observation control only if it is well typed and useful for the same target. The frozen pilot defines no observation channel: no accessible reading $O$, specified independently of $B$, was declared in Phase 0A or 0B. No claim about $O$-determination is therefore made either way, and neither $B$ nor $P$ is assumed to be available to an observer. This does not say that observation is irrelevant in general. Adding a channel now would not help this target:

- A reading that depends only on $B$ cannot settle $P$ where $B$ does not (consequence 1).
- A reading that also depends on $w$ is an extra datum in the sense above, so the criterion and the X controls already cover it.
- Full access to the model settles $P$ at once and tests nothing.

Choosing a reading now would add a modeling choice without a question for it to answer. The portion is marked **not applicable** and stops here. It was not run; this is not a negative observational finding. Equal $B$ and equal $O$ remain different comparisons. No RCDS-011 view, root or reading is used.

### Synthesis

| Part | State |
| --- | --- |
| Pinned evidence | Phase 0A at [a91dccc](https://github.com/cdcavell/RCDS/blob/a91dccc740290c23a406bd28018d3d09aca7e543/docs/rcds-012-preliminary-definitions.md); Phase 0B at [80dbda2](https://github.com/cdcavell/RCDS/blob/80dbda232381e03503c059db34dcfc81e85061c2/docs/rcds-012-preliminary-definitions.md) |
| Class, baseline, target, comparison | Frozen in Phase 0A and unchanged |
| Baseline sufficiency | Insufficient on $M_0$ (K1); sufficient on the uniform-successor classes, which are different classes |
| Extension | Redundant (X1), irrelevant (X2), relevant but insufficient (X3) and scoped sufficient (X4, X8) data all exist; every sufficient one carries $P$ relative to $B$ |
| Observation | Not applicable; not run |
| Sources and access | Unchanged from the [source register](#source-register): Beth (1953) unread, Gurevich (1984) and Plotkin (1981) checked in part; the three-route cap is spent |
| Provenance of Choice | The label is supplied; no selection rule, agency or probability is modeled |
| Gates | As in the [Phase 0B gates](#gates). G4 is now worked out by the X controls with the same answer, G5 stays not applicable and G8 stays **not met** |
| RCDS-011 | Compatible and not transferred; its Revise/defer disposition is unchanged |
| Bounded source-backed candidate | **None** |
| Limits | Local elementary arguments checked by the drafting assistant only; no independent review; no novelty claimed and no search made for earlier statements |

**Rejected alternatives.** Treating $w$, or a rule for it, as a fourth primitive; treating X8 as an explanation, because it carries $P$ by definition; inventing a reading $O$ to fill the observation portion; replacing the target.

**Recommendation.** Unchanged from Phase 0B: **C0, no suitable bounded target**, limited to this pilot and the three routes, and not an impossibility result. Revise/defer remains the alternative if the maintainer wants to keep the question open for a replacement pilot. The disposition is made separately under [#286](https://github.com/cdcavell/RCDS/issues/286), not by this supplement. The [reopening conditions](#recommendation-decision-and-rejected-alternatives) of Phase 0A and the Phase 0B addition stand. Consequence 2 gives a practical test for a later proposal: name an extra datum whose sufficiency is informative although it must carry $P$ relative to $B$.

No target is selected for reproduction, no investigation is activated and no proof obligation is created. The seven mathematical reviews, the four methodology reviews, #207 and the deferred publication steps listed above are unchanged.

## Maintainer decision: C0, no suitable bounded target (issue #286)

**Decision date:** 2026-12-23. **Lifecycle:** Planned. **Review:** not independently reviewed. **Phase 0:** complete, as a bounded, access-limited planning audit only.

Christopher D. Cavell expressly selected **C0, no suitable bounded target**, for [#286](https://github.com/cdcavell/RCDS/issues/286). The selection answered a direct question that offered C0, Revise/defer and Retire. The fourth option in #286, proposing a source-backed target, was not offered because no candidate exists. The question recommended C0 and gave the Phase 0B audit as the reason. It was asked before the Phase 0C supplement was drafted, so the decision rests on the merged Phase 0B packet; Phase 0C agrees with it but was not its stated basis. The decision was not inferred from the recommendation or from a merge. The “awaiting” wording above is kept as history.

C0 is an administrative disposition: no reproduction target is selected. It is not a proof that no such target exists. It does not show that Structure, Perspective and Choice are complete or incomplete, and it is not evidence for or against a further ingredient.

### Decision basis

| Part | State | Where |
| --- | --- | --- |
| Definitions and target | Confirmed and frozen in Phase 0A | [PR #287](https://github.com/cdcavell/RCDS/pull/287), commit [a91dccc](https://github.com/cdcavell/RCDS/blob/a91dccc740290c23a406bd28018d3d09aca7e543/docs/rcds-012-preliminary-definitions.md) |
| Baseline sufficiency | Insufficient on $M_0$, by K1; the gap is exactly the omitted realized successor | [Decision packet](#decision-packet-for-286), [PR #288](https://github.com/cdcavell/RCDS/pull/288), commit [80dbda2](https://github.com/cdcavell/RCDS/blob/80dbda232381e03503c059db34dcfc81e85061c2/docs/rcds-012-preliminary-definitions.md#decision-packet-for-286) |
| Extension relevance | Ordinary outcome information closes the gap; every sufficient extra datum carries $P$ relative to $B$ | Gate G4 in Phase 0B; worked out in [Phase 0C](#phase-0c-additional-information-controls-and-synthesis-issue-283) |
| Observation | Not applicable and **not run**; not a negative finding | [Phase 0C](#observation-not-applicable) |
| Sources | Beth (1953) unread; Gurevich (1984) and Plotkin (1981) checked in part, in copies not compared with their original printings; route cap spent | [Source register](#source-register) |
| RCDS-011 overlap | Same form of test as its Table 3; nothing transferred and its Revise/defer disposition unchanged | [Phase 0A](#disqualification-check-on-the-pilot), [Phase 0B](#decision-packet-for-286) |

Phase 0C is added in the same pull request as this entry, on the maintainer's instruction to work #283 and #286 together. #283 was therefore executed and is not marked “not planned”. #284 and #285 were superseded by administrative consolidation; they were never executed.

### Rationale

- The pilot is well posed but not informative: its target is a property of the one item the baseline omits.
- No checked source supplies an informative result about it, and gate G8 is not met.
- Phase 0C gives no reason to change that. The least extra datum that settles the target is the target itself.

### Alternatives considered

The question gave one line on each option. The maintainer selected C0 without stating reasons. The reasons below were added afterwards, from the review the maintainer supplied for PR #289, and are not presented as the maintainer's own words at the time of selection.

| Alternative | Disposition | Reason on record |
| --- | --- | --- |
| Revise/defer | Offered, not selected | It would keep planning open with no named candidate and no concrete next check |
| Retire | Offered, not selected | It would claim more than this bounded audit established |
| Propose a source-backed bounded target | Not offered | No candidate exists: G8 is not met |

### Stop rule and reopening

Phase 0 ends here. No further source, target or phase is authorized. RCDS-012 is not retired. It may be reconsidered only through a separate maintainer authorization and a new bounded proposal that has:

1. a baseline justified independently of the target;
2. a target that is not simply a property of the omitted item, with an answer not visible by inspection;
3. if it relies on a definability theorem, a target that is a relation on the structure rather than one yes/no fact, and a statement of whether infinite structures are included;
4. a checked source with exact locators, and a stop rule.

The first three come from the Phase 0A and 0B [reopening conditions](#recommendation-decision-and-rejected-alternatives); the fourth restates the source requirement of gate G8. Activation would need its own express decision, an authoritative investigation record and agreed proof obligations.

### Independent review assessment (proposal only)

A methodology review could usefully check K1 to K9, the Phase 0B definability argument for one sentence with a yes/no target, the reading of the two consulted sources, and the Phase 0C criterion with X1 to X8. This is a possible scope only. No review issue or packet is created and no outreach is made. A substantive independent mathematical review under [#207](https://github.com/cdcavell/RCDS/issues/207) stays the priority.

### Provenance of the recommendation and the decision

| Step | Source |
| --- | --- |
| C0 first recommended | Anthropic Claude, in the first commit of PR #288 ([c0eb2a5](https://github.com/cdcavell/RCDS/commit/c0eb2a5)), before that pull request was reviewed |
| Review of PR #288 | Meta AI, supplied by the maintainer; it left the C0 recommendation unchanged |
| Question offering C0, Revise/defer and Retire | Anthropic Claude, recommending C0 |
| Selection of C0 | Christopher D. Cavell, expressly, 2026-12-23 |
| Review of PR #289 | Meta AI, supplied by the maintainer after the selection; it supports C0 and led to the clarifications listed in the revision log |
| Text of this entry | Anthropic Claude |

### Closure and boundaries

| Issue | State when this entry was drafted | On merge |
| --- | --- | --- |
| [#281](https://github.com/cdcavell/RCDS/issues/281), [#282](https://github.com/cdcavell/RCDS/issues/282) | Closed as completed (Phases 0A and 0B) | Unchanged |
| [#283](https://github.com/cdcavell/RCDS/issues/283) | Open | Closes: Phase 0C carried out |
| [#284](https://github.com/cdcavell/RCDS/issues/284), [#285](https://github.com/cdcavell/RCDS/issues/285) | Closed as not planned on 2026-12-22, superseded by consolidation into #282 and #283 | Unchanged; never executed |
| [#286](https://github.com/cdcavell/RCDS/issues/286) | Open | Closes: decision recorded |
| [#280](https://github.com/cdcavell/RCDS/issues/280), parent | Open | Closes only through the merge that puts this entry in the record |

[#283](https://github.com/cdcavell/RCDS/issues/283), [#286](https://github.com/cdcavell/RCDS/issues/286) and the parent [#280](https://github.com/cdcavell/RCDS/issues/280) close together when the pull request with this entry merges. Closure completes the bounded planning only. It is not validation, target selection or activation.

There is no authoritative investigation record, proof obligation, computation, engine or laboratory change, finding, novelty claim, preprint revision, release or project creation. The seven mathematical reviews (#21, #89, #104, #122, #141, #187, #204), the four methodology reviews (#232, #250, #266, #276), #207 and the deferred publication steps (#23, #134) are unchanged.

## Review-packet preparation supplement

**Date:** 2026-12-23. After the C0 decision and the Site, Preprint and Laboratory reconciliation, the maintainer authorized preparation of an [RCDS-012 Phase 0 literature and methodology review packet](rcds-012-phase-0-review-packet.md) while expressly leaving the independent-review gate unopened.

This adds review scope and navigation only. It does not alter Phase 0A–0C, the source register, K1–K9, X1–X8, G1–G8, the C0 disposition or the four reopening conditions. The statement in the decision entry that no packet had been created records the state when that decision was drafted; this later supplement supersedes only that administrative fact. No review issue exists, no review is being solicited, no outreach is authorized and the review status remains **not independently reviewed**.

The packet is pinned to the merged decision record at `ce44f16a32cc41ca000a6f9ede1bd3eb8aead309` and separately identifies the presentation checkpoint at `976d1c2e8cd49bbe8689072328cb19c2e779e307`. Packet preparation opened no source, ran no mathematical computation and established no finding.

## Revision and attribution

- 2026-12-23: Phase 0A packet. The definitions, the pilot and the stop rules come from #280 and #281, which were drafted with AI assistance (OpenAI ChatGPT) at the maintainer's request. The exact typing, controls, disqualification check and recommendation were drafted with AI assistance (Anthropic Claude) at the maintainer's request.
- 2026-12-23: Review follow-up in PR #287, before merge. Clarified what the maintainer's confirmation covers, stated the label conventions and added control K9. Suggested by an AI-assisted review (Meta AI) supplied by the maintainer; checked and applied with AI assistance (Anthropic Claude). K1 to K8, the disqualification check and the decision are unchanged. A second pass of that review led to the explicit statement of what K9 does and does not show.

- 2026-12-23: Phase 0B supplement. Source search, page reading, sufficiency audit, gate dispositions and recommendation prepared with AI assistance (Anthropic Claude) at the maintainer's request under #282. The Phase 0A sections are unchanged except for the current-checkpoint paragraph.
- 2026-12-23: Review follow-up in PR #288, before merge. Limited the definability argument to one sentence with a yes/no target, stated that the pilot target is neither implicitly nor explicitly defined on $M_0$, tied the finite failure to the copy of Gurevich consulted, recorded the Beth route as spent and added the decision packet for #286. Suggested by an AI-assisted review (Meta AI) supplied by the maintainer; checked and applied with AI assistance (Anthropic Claude). The counterexample, gate dispositions and recommendation are unchanged.
- 2026-12-23: Phase 0C supplement. Extra-datum definitions, controls X1 to X8, the not-applicable observation finding and the synthesis prepared with AI assistance (Anthropic Claude) at the maintainer's request under #283. The Phase 0A and 0B sections are unchanged except for the current-checkpoint paragraph.
- 2026-12-23: Maintainer decision under #286. Decision made by Christopher D. Cavell; entry drafted with AI assistance (Anthropic Claude) at the maintainer's request. The Phase 0A to 0C sections are unchanged except for the current-checkpoint paragraph. The decision completes the planning phase; it is not independent review or mathematical validation.
- 2026-12-23: Review follow-up in PR #289, before merge. Stated why Phase 0C follows a gate that recommended stopping and what it was limited to; gave the fiber form of the criterion; added the function-of-$B$ and eligibility columns to the X matrix; explained the not-applicable observation finding; recorded the alternatives, provenance and issue closure in the decision entry. Suggested by an AI-assisted review (Meta AI) supplied by the maintainer; checked and applied with AI assistance (Anthropic Claude). The review described the C0 selection as following a Meta AI recommendation; the record instead gives the order found in the pull request history. No control result, recommendation or decision changed.
- 2026-12-23: Review-packet preparation supplement. Added the bounded A–D review scope and reconciled links across Site, Preprint and Laboratory while retaining C0 and leaving the independent-review gate unopened. Prepared with AI assistance (OpenAI Codex) at the maintainer's request. No source was opened, no review issue or outreach was created and no independent review occurred.

**Review status:** not independently reviewed. The maintainer confirmed the definitions and pilot as planning conventions, which is not a mathematical review. The hand controls and the Phase 0B and 0C arguments were checked by the drafting assistant only.
