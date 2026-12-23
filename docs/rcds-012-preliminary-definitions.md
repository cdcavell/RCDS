# RCDS-012 — When is a structural description sufficient?

**Phase 0A definitions and provisional target — 2026-12-23.** Lifecycle: **Planned**. Review: **not independently reviewed**. Parent [#280](https://github.com/cdcavell/RCDS/issues/280); this phase [#281](https://github.com/cdcavell/RCDS/issues/281). The maintainer instructed Phase 0A on 2026-12-23, in parallel with the outstanding independent reviews; that overrides the scheduling preference in #280, not any review requirement. This is a planning record, not an authoritative investigation record or a mathematical finding.

**Current checkpoint:** the maintainer [confirmed the definitions and the pilot](#maintainer-confirmation-and-freeze) on 2026-12-23 and chose to send the pilot to [#282](https://github.com/cdcavell/RCDS/issues/282). The pilot is well typed but elementary, and it meets two of its own disqualification criteria; that concern is carried to the #282 hard gate. #282 has not started and needs a separate instruction.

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

## Revision and attribution

- 2026-12-23: Phase 0A packet. The definitions, the pilot and the stop rules come from #280 and #281, which were drafted with AI assistance (OpenAI ChatGPT) at the maintainer's request. The exact typing, controls, disqualification check and recommendation were drafted with AI assistance (Anthropic Claude) at the maintainer's request.
- 2026-12-23: Review follow-up in PR #287, before merge. Clarified what the maintainer's confirmation covers, stated the label conventions and added control K9. Suggested by an AI-assisted review (Meta AI) supplied by the maintainer; checked and applied with AI assistance (Anthropic Claude). K1 to K8, the disqualification check and the decision are unchanged. A second pass of that review led to the explicit statement of what K9 does and does not show.

**Review status:** not independently reviewed. The maintainer confirmed the definitions and pilot as planning conventions, which is not a mathematical review. The hand controls were checked by the drafting assistant only.
