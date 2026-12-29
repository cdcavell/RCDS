# RCDS-018 — Overlap check and typing of the binary linear rule model

Phase 0A, 2026-12-29, for [#474](https://github.com/cdcavell/RCDS/issues/474) under [#473](https://github.com/cdcavell/RCDS/issues/473). **Proposed, unregistered, planning only; not independently reviewed.** Freezing a candidate for screening is not selecting or activating a research target.

**Closed out on merge of [PR #479](https://github.com/cdcavell/RCDS/pull/479).** The maintainer accepted C0 and separately authorized retirement without registration on 2026-12-29; retirement takes effect on merge; see the [closeout](#closeout-c0-no-suitable-bounded-target-issue-477). The text between this line and that section is the Phase 0A note as merged and is kept as history, including its original recommendation.

**Recommendation: C0 (no suitable bounded target), subject to maintainer decision.** The candidate is well typed and holds in full. The supplied description always admits a rule, never fixes which one, and leaves exactly two inequivalent kinds, of algebraic orders 3 and 4. But the whole argument is a short piece of finite linear algebra, and no material question is left for a hand-check or a source audit.

## Frozen model and candidate

**Input.** A pair $(V,K)$: a vector space $V$ of dimension three over the two-element field $\mathbb F_2$, and a one-dimensional linear subspace $K$. Every such $K$ is admitted. It follows from the dimensions, and is not an observed count, that $V$ has eight vectors and $K$ has two: zero and one nonzero vector, written $k$.

**Unknown.** An invertible linear map $T:V\to V$, called a *governing rule* in this mathematical sense only.

| Object | Definition |
| --- | --- |
| Fixed-state set | $\mathrm{Fix}(T)=\{v\in V:T(v)=v\}$, a linear subspace of $V$ |
| Compatible rules | $R(V,K)=\{T\in GL(V):\mathrm{Fix}(T)=K\}$, possibly empty as far as the definition goes |
| Exactness convention | $\mathrm{Fix}(T)=K$, not only $K\subseteq\mathrm{Fix}(T)$. The identity map fixes every vector of $K$ but is not compatible, because it fixes all of $V$ |
| Literal equality | $T=U$ as maps on the same $V$ |
| Equivalence | $T\sim U$ if and only if $U=PTP^{-1}$ for some invertible linear $P$ with $P(K)=K$ |
| Comparison of inputs | A linear isomorphism $h:V\to V'$ with $h(K)=K'$ carries $T$ to $hTh^{-1}$ |
| Algebraic order | The least $m\geq1$ with $T^m=\mathrm{id}$. It is not elapsed time |

**L18 (candidate, as posed in #473).** For every $(V,K)$: (i) $R(V,K)$ is nonempty; (ii) it is not a single class under $\sim$; (iii) its quotient $R(V,K)/{\sim}$ consists of exactly two classes, one of maps of order 3 and one of maps of order 4.

## Input ledger

| Status | Items |
| --- | --- |
| Supplied | The field, the dimension and the vector operations; the distinguished subspace $K$; the exact-fixed-state convention that any admissible rule must have $\mathrm{Fix}(T)=K$ (no prior existence promise); the restriction to invertible linear maps; the equivalence |
| Derived | The counts eight and two; whether $R(V,K)$ is empty; its classes; the orders 3 and 4 |
| Unknown | The rule $T$, including what it does to the six states outside $K$ |
| Bookkeeping | Any basis, matrix, reference vector or representative of a coset. The argument chooses them; the input does not contain them |
| Excluded | Transitions outside $K$, trajectories, a preferred rule, a clock, time, history, labels, an observer, probability or physical meaning |

The input is not only a set of eight states with two marked. The linear structure and the rule class carry most of the content. Other rule classes were not examined.

## Typing check

**Setup.** Let $T\in R(V,K)$ and $N=T-\mathrm{id}$, so that $Nv=0$ exactly when $v\in K$. $N$ commutes with $T$. Since $T$ fixes $K$ pointwise, it induces an invertible linear map $\bar T$ on the quotient $Q=V/K$. $Q$ has dimension two, so it has exactly three nonzero vectors, and the sum of any two of them is the third. $\bar T$ permutes these three. A permutation of three things fixes all of them, exactly one, or none.

**Case 1, all fixed: impossible.** Then $Nv\in K=\{0,k\}$ for every $v$. Choose $x,y$ so that $k,x,y$ is a basis. If $Nx=0$ or $Ny=0$, a vector outside $K$ is fixed. Otherwise $Nx=Ny=k$, so $N(x+y)=k+k=0$, and $x+y$ is fixed and outside $K$. Either way $\mathrm{Fix}(T)\neq K$.

**Case 2, none fixed.** Choose any $x\notin K$ and put $w=Nx$.

- $w\notin K$, because $\bar T\bar x\neq\bar x$.
- Let $M=\mathrm{id}+T+T^2$. A permutation of three things that fixes none is a cycle, so $\bar x,\bar T\bar x,\bar T^2\bar x$ are the three nonzero vectors of $Q$, and their sum is zero. So $Mx\in K$, and $Mw=MNx=NMx=0$. This gives $T^2w=w+Tw$.
- The images of $w$ and $Tw$ in $Q$ are distinct and nonzero, so $k,w,Tw$ is a basis of $V$. In it, $T$ acts by $k\mapsto k$, $w\mapsto Tw$, $Tw\mapsto w+Tw$.

**Case 3, exactly one fixed.** Let $x\notin K$ be a vector whose image $\bar x$ is moved, and put $u=Nx$.

- $\bar x$ and $\bar T\bar x$ are exchanged, so their sum, the third nonzero vector of $Q$, is the fixed one. That sum is $\bar u$, so $u\notin K$ and $Nu\in K$.
- $Nu\neq0$, because $u\notin K$ and only vectors of $K$ are fixed. So $Nu=k$.
- $\bar u\neq\bar x$, so $k,u,x$ is a basis of $V$. In it, $T$ acts by $k\mapsto k$, $u\mapsto u+k$, $x\mapsto x+u$.

**Both cases occur.** For any $K$, choose a basis $e_1,e_2,e_3$ of $V$ with $e_1=k$. These are the two witnesses proposed in #473, checked here only as far as L18 needs.

| | Rule A (case 2) | Rule B (case 3) |
| --- | --- | --- |
| Definition | $e_1\mapsto e_1$, $e_2\mapsto e_3$, $e_3\mapsto e_2+e_3$ | $e_1\mapsto e_1$, $e_2\mapsto e_2+e_1$, $e_3\mapsto e_3+e_2$ |
| Image of $ae_1+be_2+ce_3$ | $ae_1+ce_2+(b+c)e_3$ | $(a+b)e_1+(b+c)e_2+ce_3$ |
| Fixed exactly when | $b=c$ and $c=b+c$, so $b=c=0$ | $b=0$ and $c=0$ |
| Fixed-state set | $K$ | $K$ |
| Order | 3: $e_2\mapsto e_3\mapsto e_2+e_3\mapsto e_2$, and the same cycle returns $e_3$ | 4: with $N=B-\mathrm{id}$, $N^2e_3=e_1\neq0$ and $N^3=0$. Over $\mathbb F_2$, $B^2=\mathrm{id}+N^2\neq\mathrm{id}$ and $B^4=\mathrm{id}+N^4=\mathrm{id}$ |

A linear self-map of this finite space with only the zero vector sent to zero is injective (equal images give a zero difference in its kernel) and therefore bijective. A sends $ae_1+be_2+ce_3$ to zero only if $a=c=b+c=0$, and B only if $c=b+c=a+b=0$. So both are in $R(V,K)$, which proves (i).

**Exactly two classes.** Cases 2 and 3 show that every compatible rule acts as A or as B in some basis whose first vector is $k$. If two rules both act as A, the linear map $P$ taking one basis to the other has $P(k)=k$, so $P(K)=K$, and it conjugates one rule to the other. The same holds for B. So there are at most two classes. Conjugate maps have the same order, since $(PTP^{-1})^m=PT^mP^{-1}$, and 3 is not 4. So there are exactly two, which proves (ii) and (iii).

**The equivalence is not doing hidden work.** If $T,U\in R(V,K)$ and $U=PTP^{-1}$ for *any* invertible linear $P$, then $P(\mathrm{Fix}(T))=\mathrm{Fix}(U)$, so $P(K)=K$ holds automatically. On $R(V,K)$ the declared equivalence is therefore the same as ordinary conjugacy in $GL(V)$.

## What the description determines

| Question | Answer in this model |
| --- | --- |
| Does a compatible rule exist? | Always |
| Is it literally unique? | Never |
| Is it unique up to equivalence? | Never. There are exactly two classes |
| Are the two classes only two descriptions of one rule? | No. The order is unchanged by every change of coordinates |
| Does adding the class identify the rule? | No, in either class. For any compatible $T$, $\mathrm{Fix}(T^{-1})=\mathrm{Fix}(T)=K$ (apply $T$ or $T^{-1}$ to the fixed-state equation). The inverse has the same order as $T$, hence lies in the same class by L18. Since either order is greater than two, $T^{-1}\neq T$ |

**Shared by every compatible rule.** By definition, each vector of $K$ stays fixed and each of the other six moves. As a consequence, $\bar T$ is not the identity, $T$ has order 3 or 4, and $T^{12}=\mathrm{id}$. This is not offered as a complete list of shared properties.

**Not shared.** Whether some nonzero vector of $V/K$ is fixed by $\bar T$: no for A, yes for B. This one fact about the rule separates the classes. It is information about $T$, not part of $(V,K)$.

**Kinds of non-identifiability.** Literal ambiguity alone could have been a matter of coordinates. L18 (ii) is stronger, because no change of coordinates removes it. The two should not be reported as one finding.

## Overlap with earlier records

| Earlier record | Bearing on L18 |
| --- | --- |
| RCDS-001: [Q4](investigations/RCDS-001.md#q4-exactly-one-guarded-solution), [failure checks](investigations/RCDS-001.md#failure-checks-without-the-guard) | The map $h$ and the guard are supplied, and the unknown is the solution $s$. Uniqueness of a solution for a given rule does not say that a solution set has only one rule. The unguarded check with many solutions is about solutions too |
| RCDS-003: [question](investigations/RCDS-003.md#question), [P5](investigations/RCDS-003.md#p5-the-cantor-pairing-fixed-point-on-the-natural-numbers), [P6](investigations/RCDS-003.md#p6-no-canonical-fixed-point-under-definition-43) | A fixed point there is a set $D$ with a bijection $D\to P(D)$ for a supplied functor $P$. Here it is a vector with $T(v)=v$ for an unknown map. The shared word does not carry a result across |
| RCDS-006: [P1](investigations/RCDS-006.md#p1-product-linearity-and-joint-injectivity) | **Related in form.** $\mathrm{Fix}(T)$ is the kernel of $T-\mathrm{id}$, and P1 says which inputs a *supplied* linear map can tell apart from its kernel. L18 starts from the kernel and asks for the map. P1 is stated over the real numbers and is not used here |
| RCDS-006 expansion: [definitions](rcds-006-expansion-preliminary-definitions.md#definitions), [quantifiers](rcds-006-expansion-preliminary-definitions.md#quantifiers) | The update $F$ is part of the instance and is fixed before any pair of inputs is compared. The unknown is an input or a reading, never $F$ |
| RCDS-012: [determination](rcds-012-preliminary-definitions.md#baseline-definitions), [Criterion (L)](rcds-012-preliminary-definitions.md#what-an-extra-datum-is) | **Closest overlap.** Take the triples $(V,K,T)$ with $T\in R(V,K)$ as full models, $(V,K)$ as the baseline and the class of $T$ as the target (or hold $V$ fixed and use $K$). A and B have equal baselines and different targets, which is exactly the refutation that the definition of determination asks for. Criterion (L) then says that an extra datum determines the class exactly when no two distinct rule classes over the same baseline also share that datum. This does not by itself identify the literal map. Only existence and the exact count are specific to this model |
| RCDS-013: [recovery propositions](rcds-013-preliminary-definitions.md#recovery-propositions), M1 and M3; [expansion access](rcds-013-expansion-preliminary-definitions.md#common-definitions), TD8 | The transformation rule is supplied to the decoder, and the unknown is the original, the outcome or the history. L18 has no result of a step and no history |
| [RCDS-014](rcds-014-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-445), [RCDS-015](rcds-015-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-452), [RCDS-016](rcds-016-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-460), [RCDS-017](rcds-017-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-468) | The unknowns are missing information, a whole graph, a direction along a path and an assignment. In RCDS-017 the constraints are supplied and an assignment is sought; here fixed states are supplied and a rule is sought. RCDS-016 has a comparable outcome, a criterion that leaves two candidates, but there reversal interchanges the two candidate output tuples (whether or not an automorphism realizes it); here conjugacy cannot interchange the two rule classes |

**One further passage.** #474 does not name RCDS-011, but its [identifiability criterion](rcds-011-preliminary-definitions.md#structural-equivalence-determination-and-reconstruction-local-planning-vocabulary) has the same form: a property is identifiable when it is constant on the models that share a reading.

**Limits of this check.** Only the linked passages were compared. They do not state L18. That is an observation about them, not a claim of novelty, and asking for a rule instead of a state is a change of target, not evidence of a contribution.

## Classification and contribution

| Item | Status |
| --- | --- |
| L18 (i) to (iii) | Elementary consequence, *derived from local definitions*. The steps use the vector space operations, bases, the quotient $V/K$ and the permutations of three things, all written out above. No normal-form or conjugacy-class theorem is applied. A planning argument, not a reproduction or a discharged proof obligation |
| Attributed reproduction | None. No external source was searched or opened |
| Attribution | Unresolved. Normal forms of linear maps and the conjugacy classes of $GL(3,2)$ are where L18 is expected to be known. That is an expectation, not a checked attribution |
| Candidate novelty | None claimed |

What could still be done does not justify a later phase:

- **Hand controls (#475).** The two witnesses and the exclusion of further classes are settled above. The remaining listed controls, a shear and a change of coordinates, would only illustrate the exactness convention and the equivalence.
- **Source check (#476).** It could supply an attribution for a classification that is already argued here. No material source-comparison question has been identified.
- **Other settings.** Another dimension, field, rule class or kind of supplied information would be a new proposal, not a repair of this one. #473 excludes them.

There is also a methodological reason for caution. The description supplies precisely which states the rule fixes and intentionally omits its action elsewhere. That restriction is legitimate for this inverse problem: non-identifiability does not follow merely from omitting the action, and the two inequivalent witnesses are necessary to establish it. The concern in [RCDS-012](rcds-012-preliminary-definitions.md#disqualification-check-on-the-pilot) about arbitrarily omitted input would apply if the ambiguity were read as evidence for a further fundamental ingredient. This note does not read it that way. The exact classification into two equivalence classes follows in three short cases, and no materially distinct research question remains within this model.

The model is neither ill typed nor blocked, so Revise/defer does not fit. C0 would record that this bounded target is unsuitable. It would not say that L18 is false.

**Answer to the motivating question, in this model only.** The structure constrains its rule without determining it. Two genuinely different rules can have exactly the same fixed states. This depends on the supplied rule class and on what the description leaves out. It does not show that structures in general cannot determine their rules, and it says nothing about physical laws, time or causation.

## Review priority and next step

Public GitHub status checked 2026-12-29. Private reports would not be visible.

| Issue | Public status |
| --- | --- |
| [#104](https://github.com/cdcavell/RCDS/issues/104), RCDS-003 | Open; two preparation comments, no independent human report found |
| [#122](https://github.com/cdcavell/RCDS/issues/122), RCDS-001 | Open; one preparation comment, no independent human report found |
| [#89](https://github.com/cdcavell/RCDS/issues/89), RCDS-006 | Open; three comments on scope and preparation, no independent human report found |
| [#312](https://github.com/cdcavell/RCDS/issues/312), RCDS-012 Phase 0 | Open; no comments |
| [#315](https://github.com/cdcavell/RCDS/issues/315), RCDS-013 Phases 0A–0H | Open; no comments |
| [#207](https://github.com/cdcavell/RCDS/issues/207), coordination | Open; no comments. It coordinates these reviews and is not itself one |

These reviews come before optional RCDS-018 work. No review scope changes and no outreach is made.

If the maintainer accepts C0, the next step is the closeout [#477](https://github.com/cdcavell/RCDS/issues/477) on separate instruction, with [#475](https://github.com/cdcavell/RCDS/issues/475) and [#476](https://github.com/cdcavell/RCDS/issues/476) left unstarted. Whether RCDS-018 is then retired unregistered is a separate decision. This note enacts neither, and it changes no register entry, investigation record, research status, site page, preprint, laboratory, code or earlier disposition.

Prepared with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request. The issue text it answers was drafted with OpenAI ChatGPT. OpenAI ChatGPT reviewed the hand argument and clarified the exactness convention, class-versus-literal ambiguity, and limits of the inverse problem. An AI-assisted review by Microsoft Copilot, posted on [PR #478](https://github.com/cdcavell/RCDS/pull/478), found no error in the argument and led to one wording change. That review also ran a throwaway enumeration of its own. It is not in the repository and is not evidence here. No research computation was performed for this note. This is not independent human review.

## Closeout: C0, no suitable bounded target (issue #477)

**Decision date:** 2026-12-29. **Disposition:** C0, accepted by Christopher D. Cavell. **Lifecycle on merge of this closeout:** retired unregistered, by the same maintainer's separate instruction; until then RCDS-018 remains proposed and unregistered. **Review:** not independently reviewed. **Work done:** Phase 0A and this closeout only.

After merging [PR #478](https://github.com/cdcavell/RCDS/pull/478), the maintainer wrote “I agree with C0, please retire RCDS-018 unregistered, and do the closeout in #477”, and asked that #475 and #476 be closed as not planned. The evidence is the Phase 0A note above, reviewed through commit [`69c2104`](https://github.com/cdcavell/RCDS/commit/69c2104d37ceb3c94605764af081c92e5461ba76) and merged in [`a64fbe9`](https://github.com/cdcavell/RCDS/commit/a64fbe9f215d0a286048cef5d479e6d8fa890bbe) with an identical tree.

**Two decisions.** C0 says that no suitable bounded target was found. Retirement ends the proposal without a register entry. The second does not follow from the first; here the maintainer stated both.

### Plain-language answer

- **What was supplied?** Eight states with their binary vector-space operations, the two states designated as the exact fixed-state set, and the kind of rule allowed: reversible and linear. The exactness condition was a requirement on any compatible rule, not a promise that one existed. Only the rule itself was unknown.
- **Does some rule fit?** Yes, always.
- **Is it the only one?** Never. Two genuinely different kinds of rule leave exactly the same two states fixed. The least positive number of repeated applications that returns every state to its start is three for one kind and four for the other.
- **Could they be one rule written in two ways?** No. That least common return count (the algebraic order of the rule) does not change when the coordinates change.
- **Is there a third kind?** No. Every rule that fits is one of these two kinds. Knowing the kind still does not give the exact rule, because a rule and its inverse are of the same kind and differ.
- **Do the fixed states say how the other six move?** They say that each of the six moves, not where it goes. “Same fixed states” is not “same behavior on all states”.

These return counts refer to repeated composition of a map on the entire carrier, not to the return count of each individual state or to elapsed time.

### What the stop rests on

| Item | State | Classification |
| --- | --- | --- |
| Supplied and unknown | See the [input ledger](#input-ledger) | Local definitions |
| Existence, ambiguity and class count | L18 holds: $R(V,K)$ is nonempty and has exactly two classes, of orders 3 and 4. See the [typing check](#typing-check) | Derived from local definitions; a planning argument, not a reproduction or a discharged proof obligation |
| Literal ambiguity | Present within each class as well. See [What the description determines](#what-the-description-determines) | Derived from local definitions |
| Controls | Rules A and B were used as the two witnesses, and the identity map to show the exactness convention. The control programme of #475 was not run | Hand illustration |
| Overlap | [RCDS-012](rcds-012-preliminary-definitions.md#baseline-definitions) is closest: L18 (ii) is an instance of its test for when a baseline fails to determine a target. See the [comparison](#overlap-with-earlier-records) | Comparison of the linked passages only |
| Sources | None searched or opened. L18 is expected to be known material on normal forms and conjugacy classes, but that is unchecked | Attribution unresolved; no novelty claimed |
| Contribution | No material question remains in this bounded model | Planning judgment |

C0 is an administrative decision, not a theorem and not a refutation of L18, which holds in this model. The result depends on the field, the dimension, the exact fixed-state convention, the reversible linear rule class and the declared equivalence. Other choices were not examined. It does not show whether structures in general determine their rules, and it says nothing about physical laws, time, causality, the origin of reality, observers or consciousness.

### Phase and parent disposition

| Issue | Outcome | Reason |
| --- | --- | --- |
| [#474](https://github.com/cdcavell/RCDS/issues/474), 0A | Completed; PR #478 merged | Frozen model, input ledger, typing and overlap check |
| [#475](https://github.com/cdcavell/RCDS/issues/475), 0B | Unstarted; close as not planned | Early stop at 0A; no class or witness question remained |
| [#476](https://github.com/cdcavell/RCDS/issues/476), 0C | Unstarted; close as not planned | No material source-comparison question was identified |
| [#477](https://github.com/cdcavell/RCDS/issues/477), 0D | Completed by this entry on merge | Maintainer instruction |
| [#473](https://github.com/cdcavell/RCDS/issues/473), parent | Completed on merge | Planning acceptance met through the permitted early stop |

Merging PR #479 closes #473 and #477 as completed. #475 and #476 are then closed separately as not planned, each with a link to this closeout.

No target is selected and formal activation is deferred. There is no register entry, investigation record, proof obligation, computation, site page, preprint or laboratory change, release, outreach or new review gate. No further RCDS-018 work is planned, and any future proposal needs separate maintainer instruction.

### Review priority after closeout

Public status was rechecked on 2026-12-29 and matches the [table above](#review-priority-and-next-step): #104, #122, #89, #312 and #315 remain open under #207, with no public independent human report found. They keep their priority and their scopes. All earlier dispositions are unchanged.

Prepared with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request; OpenAI ChatGPT reviewed and clarified the lifecycle timing and plain-language mathematical scope. This is not independent human review.
