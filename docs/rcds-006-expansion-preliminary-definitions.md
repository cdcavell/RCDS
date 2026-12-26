# RCDS-006 expansion — A fixed observation and one permitted update

**Phase A planning record — 2026-12-26.** Parent [#372](https://github.com/cdcavell/RCDS/issues/372); this phase [#373](https://github.com/cdcavell/RCDS/issues/373). The maintainer instructed this phase on 2026-12-26. **Not independently reviewed.** This is a planning record beside the [RCDS-006 investigation record](investigations/RCDS-006.md), not part of it, and not a mathematical finding.

**Question, from #372.** Two inputs give the same reading. Can the same observation rule distinguish their successors after the same permitted update? Conversely, can a visible difference disappear, and if so, did the successors coincide or did the reading hide a surviving difference?

**Outcome in brief.**

- The question can be typed with RCDS-006 D1–D5, one added mathematical object, a known linear map $F:V\to V$, and the local conventions defined below. It needs no hidden label, no change of observation rule and no choice of successor, so the stop condition of #373 is not met.
- Every pair of inputs falls in exactly one of [four cases](#the-four-cases). When the later readings agree, the definitions keep apart *merged* successors and *masked* ones, which still differ.
- Statements about one pair and guarantees for every pair are kept apart. Each guarantee in US2 says that certain kinds of pair do not occur.
- **Overlap with the RCDS-006 record, reproduced under #82.** Keeping both readings is itself a joint observation of the kind RCDS-006 already covers.
- **Overlap with Phase E5, #324.** The recovery criterion and the comparison of finer with coarser readings are the same in form. Sorting pairs of inputs under one fixed update was not found in the Phase E5 record read at the pinned commit.
- **Concern for #374.** By linearity the whole classification depends only on the difference of the two inputs. The question may therefore reduce to standard linear algebra.

No witness for distinct inputs is given and no case with distinct inputs is claimed to occur. UC1 and merged successors for equal inputs are forced by the definitions and are not evidence that a distinction appears or disappears. No target is selected, nothing is activated, and #374 to #377 are not authorized.

**Phase B update, 2026-12-26.** At the maintainer's instruction, the [prior-work audit for #374](#phase-b-prior-work-audit-and-selection-gate-issue-374) finds that every claim below is a duplicate, an established result or a direct consequence of textbook linear algebra. It recommended C0, no suitable bounded target, for this expansion, and the maintainer [chose C0](#maintainer-decision-c0-for-the-rcds-006-expansion-issue-374). The condition on the [source locators](#locators-to-verify) was discharged the same day, when the maintainer accepted an AI reviewer's check of them.

**Phase E update, 2026-12-26.** At the maintainer's instruction, the [evidence is reconciled for #377](#phase-e-evidence-reconciliation-and-final-disposition-issue-377). The expansion ends at C0. The condition on the [source locators](#locators-to-verify) was discharged the same day, when the maintainer accepted an AI reviewer's check of them. #375 is closed as inapplicable, and #376 is retained but not authorized. No example with distinct inputs was recorded.

**Phase D update, 2026-12-26.** At the maintainer's instruction, [one RCDS-013 example was compared for #376](#phase-d-one-rcds-013-example-under-the-fixed-reading-question-issue-376). The outcome is a partial analogy. On three elements the finite step makes a distinction appear and none disappear, which cannot happen in the linear class. This is the first example with distinct inputs in this record. It is finite; no linear example is recorded. C0 is unchanged.

**Closing review, 2026-12-26.** The [closing review of #372](#closing-review-of-parent-issue-372) answers the parent question, records every phase and lists what stays open. It supersedes the statements in Phase E that #376 and #372 are open, and the statement that no example with distinct inputs was recorded, which now holds for linear examples only.

**What stays unchanged.** The RCDS-006 record, its [review packet](rcds-006-review-packet.md), P1–P3 and review [#89](https://github.com/cdcavell/RCDS/issues/89) with its original scope. RCDS-006 stays Active and open for independent review. C0 for the RCDS-013 expansion stands.

**Labels.** Phases A to E are issues #373 to #377. They are not the review scopes A–D of #89. New labels are UD (definitions), UC (cases), US (local statements) and UA (access settings). Later phases add UR (sources), UL (audit statements), UT (the target considered) and UF (statements on the finite example). D1–D5 and P1–P3 are those of the RCDS-006 record. RCDS-013 items are cited as 013-D7 and so on. IR1 and Q4 are Phase E5 labels, RH2 is a Phase E3 label quoted in Phase E5, and X6 is a Phase 0E label.

**Evidence boundary.** Repository records used for the comparisons are read at commit [1e47dd2](https://github.com/cdcavell/RCDS/tree/1e47dd2d37afa36eda94a83b841dc06c52a378e6). The issue texts of #372 to #374 supply the question, acceptance items, stop conditions and literature prompt. No external literature source was searched or opened, and no computation was run. The arguments are elementary and were worked by hand. No novelty is claimed.

## Definitions

Each definition is a choice made for this record. The admissible class is fixed here, before any witness is chosen.

| ID | Object | Definition | Origin |
| --- | --- | --- | --- |
| UD1 | Input space | $V$, a finite-dimensional real vector space, with $V=\{0\}$ allowed | [D1](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/investigations/RCDS-006.md?plain=1#L22) |
| UD2 | Observation | $O=T_I:V\to W$ with $W=\prod_{i\in I}W_i$, the joint map of the **whole** given family $(T_i)_{i\in I}$. $I$ is an index set, possibly empty or infinite, and each $T_i:V\to W_i$ is a total linear map into a real vector space $W_i$ | [D2, D3](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/investigations/RCDS-006.md?plain=1#L23-L24) |
| UD3 | Update | $F:V\to V$, one total linear map. It need not be invertible, and no relation between $F$ and $O$ is assumed | New |
| UD4 | Instance and admissible class | An instance is $M=(V,(T_i)_{i\in I},F)$. The class $\mathcal A$ contains **every** instance allowed by UD1 to UD3. A pair is any $(x,y)\in V\times V$, with $x=y$ allowed | New |
| UD5 | Readings and successor | The *successor* of $x$ is $F(x)$. The *earlier reading* is $O(x)$. The *later reading* is $O(F(x))$ | New |
| UD6 | Equality of readings | Equality in $W$, that is, in every component, as in [D5](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/investigations/RCDS-006.md?plain=1#L26). It is exact, with no tolerance | D3, D5 |
| UD7 | Merged and masked | Let $O(F(x))=O(F(y))$. The successors are *merged* when $F(x)=F(y)$ and *masked* when $F(x)\ne F(y)$ | New |
| UD8 | Recovery | A target $q:V\to Q$ is *recoverable* from a reading $\rho:V\to R$ when, for all $x,y\in V$, $\rho(x)=\rho(y)$ implies $q(x)=q(y)$. Equivalently, $q=g\circ\rho$ for some function $g:\rho(V)\to Q$ | The [refinement convention](rcds-006-preliminary-definitions.md#proposed-glossary-and-dependencies) of the preparation record; same form as 013-D7 |

**Both stages use one rule.** $F$ maps $V$ to itself, so $O$ applies to $x$ and to $F(x)$ without change, and both readings lie in the same set $W$. As a function of the input, the later reading is the composite $O\circ F$. This function on $V$ can coincide with $O$. In either case the observation rule remains $O$.

**The class includes the boundary cases.** Identity, zero and invertible updates, an empty family, a jointly separating family and $V=\{0\}$ all belong to $\mathcal A$. Their behavior is a task of #375 and is not worked out here.

**Local choices.** The results below depend on them only where stated.

| Choice | What depends on it |
| --- | --- |
| $O$ and $F$ are linear | US5, the match with D2 in US4, and the remarks that a constant map is zero. US1 to US3 use only that $O$ and $F$ are functions |
| $O$ is the whole family, not a selected subfamily | The meaning of “the reading”. A subfamily is a different observation |
| Recovery means that some function $g$ exists | Every recovery statement. Nothing is said about computing $g$, or about its stability |
| “Earlier” and “later” name positions before and after $F$ | Wording only. No physical time, observer or awareness is assumed |

## The four cases

For one instance and one pair $(x,y)$, exactly one row applies.

| Case | Earlier readings | Later readings | In words | What the definitions already force |
| --- | --- | --- | --- | --- |
| **UC1** | $O(x)=O(y)$ | $O(F(x))=O(F(y))$ | Not distinguished at either stage | Nothing. The inputs may be equal, and the successors may be merged or masked |
| **UC2** | $O(x)=O(y)$ | $O(F(x))\ne O(F(y))$ | A distinction **appears** | $x\ne y$ and $F(x)\ne F(y)$ |
| **UC3** | $O(x)\ne O(y)$ | $O(F(x))=O(F(y))$ | A distinction **disappears** | $x\ne y$. The successors may be merged or masked |
| **UC4** | $O(x)\ne O(y)$ | $O(F(x))\ne O(F(y))$ | Distinguished at both stages | $x\ne y$ and $F(x)\ne F(y)$ |

“May be” means only that the definitions do not exclude it. Equal inputs always give UC1 with merged successors. Which cases occur for distinct inputs, and for which instances, is left to #375.

**US1, what the definitions force.** Equal inputs are always in UC1. Equal successors always give equal later readings. So the entries in the last column hold.

*Argument.* $O$ and $F$ are functions. If $x=y$, all four readings agree in pairs. If $F(x)=F(y)$, then $O(F(x))=O(F(y))$. In UC2 and UC4 the later readings differ, so the successors differ, and then the inputs differ. In UC3 the earlier readings differ, so the inputs differ. ∎

In UC2 the difference between the inputs was there from the start. $F$ carries it to a place where $O$ registers it. The later reading does not show that a difference was created.

## Four notions kept apart

| Notion | For one pair | As a guarantee for every pair in one instance |
| --- | --- | --- |
| Equality of successors | $F(x)=F(y)$ | $F$ is constant, hence $F=0$. A separate guarantee is injectivity of $F$, meaning that only equal inputs merge |
| Equality of readings | $O(x)=O(y)$, or $O(F(x))=O(F(y))$ | $O$ is constant, hence $O=0$; or $O\circ F$ is constant, hence $O\circ F=0$ |
| Recovery of the earlier reading from the later reading (UA1) | Not defined for one pair. A pair in UC3 refutes it | $O$ is recoverable from $O\circ F$ |
| Recovery of the input from a named supplied reading (UA1 or UA2) | Not defined for one pair. Two distinct inputs with equal supplied readings refute it | The identity on $V$ is recoverable from the named reading |

A single pair can refute a recovery claim. By itself, without exhaustiveness or other information about the instance, it cannot establish one. UA1 and UA2 are the access settings defined under [What is retained](#what-is-retained).

**US2, guarantees as missing cases.** Fix an instance.

1. The later reading is recoverable from the earlier one exactly when no pair is in UC2 (earlier-only converse guarantee; not a decoder setting in this phase).
2. The earlier reading is recoverable from the later one exactly when no pair is in UC3 (UA1).
3. The input is recoverable from the later reading alone exactly when every pair with $x\ne y$ is in UC2 or UC4 (UA1).
4. The input is recoverable from both readings together exactly when every pair with $x\ne y$ is outside UC1 (UA2).
5. The successor is recoverable from the later reading alone exactly when no pair is masked (UA1).

*Argument.* Each line is UD8 with the target and the reading written out. For line 3, equal later readings must force $x=y$, and pairs with equal later readings are those in UC1 and UC3. For line 4, both readings agree exactly in UC1. For line 5, a pair with equal later readings and different successors is a masked pair by UD7. ∎

**US3, order of strength.** If the input is recoverable from a named reading, so is every function of the input, including its successor and its earlier reading. If the input is recoverable from the later reading alone (UA1), $F$ is injective, because merged successors have equal later readings. The converses are not claimed here.

### Quantifiers

| Statement | Form | Refuted by |
| --- | --- | --- |
| Outcome for a pair | For the given $M,x,y$: the case is UC*k* | Computing the four readings |
| A case occurs in an instance | For the given $M$, there are $x,y$ in UC*k* | An argument about all pairs in $M$ |
| Guarantee for an instance | For the given $M$, no pair is in UC*k* | One pair in $M$ |
| Guarantee for the class | For every $M\in\mathcal A$, no pair is in UC*k* | One instance with one pair |

$M$ is always fixed before the pair. Choosing $F$ or $O$ after seeing the pair, or using one update for $x$ and another for $y$, would answer a different question.

## What is retained

Two access settings are declared. They are never mixed within one claim.

- **UA1, later only.** The decoder receives $O(F(x))$ for one unknown input $x$.
- **UA2, both retained.** The decoder receives the ordered pair $(O(x),O(F(x)))$ for one unknown input $x$.

Every decoder claim must name its setting. US2, part 1, is the one recovery statement here that is not a decoder claim: its source is the earlier reading. The four cases are sorted by the analyst, who compares two inputs and sees all four readings.

| Item | Analyst | UA1, later only | UA2, both retained |
| --- | --- | --- | --- |
| $V$, the family $(T_i)$ with its index set and codomains, and $F$ | Supplied | Supplied | Supplied |
| Input $x$ | Supplied, for both inputs | **Not retained** | **Not retained** |
| Successor $F(x)$ | Derived | **Not retained** | **Not retained** |
| Earlier reading $O(x)$ | Derived | **Not retained** | Retained |
| Later reading $O(F(x))$ | Derived | Available | Available |
| Which stage a reading belongs to | Known | Supplied | Supplied |
| That both readings come from one input | Known | Not applicable | Supplied |
| That $F$ was applied exactly once | Known | Supplied | Supplied |
| Readings for inputs outside the pair | Not supplied | **Not supplied** | **Not supplied** |
| A name, event record or choice of branch | None exists in the model | None | None |

*Recovery of the earlier reading* is a question only under UA1. Under UA2 the answer is supplied. *Not retained* says what is handed over. It does not say that the item cannot be inferred.

Index labels $i\in I$ are part of $O$ and are the same at both stages. They name components of a reading, not inputs, so they carry nothing about which input was chosen.

## Comparison with earlier work

### RCDS-006 record and reproduction #82

**US4, keeping both readings is already an RCDS-006 family.** Take the maps $T_i$ and $T_i\circ F$ for all $i\in I$, indexed by two disjoint copies of $I$. All are total linear maps on $V$, so D2 holds. Their joint map sends $x$ to the two readings of UA2, up to the canonical identification of the product over two disjoint copies of $I$ with $W\times W$. Two inputs agree under it exactly when they are in UC1. The maps $T_i\circ F$ alone form a second such family, whose joint map is the reading of UA1.

*Argument.* A composite of linear maps is linear. Equality in a product is componentwise. ∎

So [P1](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/investigations/RCDS-006.md?plain=1#L132), which is provisional and under review #89, already gives the criterion for recovering the input in both settings, because input recovery from a reading is equivalent to that reading being injective, by UD8. That part of the question is a duplicate. What that record and reproduction do not contain is a comparison of two such families, one before and one after $F$, or the distinction between merged and masked successors.

### RCDS-013 Phase E5, #324

| Item in this record | What [Phase E5](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L977) or its definitions already have | Verdict |
| --- | --- | --- |
| Recovery means that equal readings force equal targets (UD8) | [013-D7](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/rcds-013-preliminary-definitions.md?plain=1#L51), used throughout E5 | **Duplicate** in form |
| UA2 answers whatever UA1 answers, by composing a UA1 decoder with projection to the later reading | [IR1, part 1](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L1014): a finer reading answers what a coarser one does | **Duplicate** in form |
| Declared readings before and after (UA2) | [Matrix of readings before and after](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L1151) | Same kind of access, **different target**. E5 asks whether a step occurred, how many, which and in what order. Here $F$ and its single use are supplied, so those questions do not arise |
| Recovering the input | E5 question Q4, recovering the start | Same target. In E5 the event or history is generally unknown; here the update is known |
| Equal later readings from merged successors | [RH2 of Phase E3, quoted in Phase E5](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L1026): one rewiring token takes two different orders to one result | **Overlap.** Merging under one fixed token is already displayed there for finite orders |
| Equal readings from different states | The same matrix: for a view from one marked element, different orders can look alike | **Overlap** in form |
| Four cases for two inputs under one fixed update | Not found in E5. Its matrix compares histories using paired readings, without requiring one common update across the histories | **Not a duplicate**, as far as this reading shows |
| Guarantees that no pair is in UC2 or in UC3 | Not found in E5 | **Not a duplicate**, as far as this reading shows |

**One history against two inputs.** “The reading changed” compares $O(x)$ with $O(F(x))$ for one input. “The distinction changed” compares whether two inputs are told apart, before and after. E5 uses the first comparison to detect steps, among other questions. Its Q4 also compares possible starts with identical paired readings, including two histories with no steps. This record is about the second. No implication between these comparisons is claimed here.

**Nearby, outside #324.** [Phase 0E](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/rcds-013-preliminary-definitions.md?plain=1#L896) (#297) contains, in its witness X6, two orders with the same token, equal views before and after, and one common result. In the terms used here that has the pattern of UC1 with merged successors. It was presented there for another purpose.

**What does not transfer.** The states of RCDS-013 are finite orders without addition, and its step for a fixed token is [defined only on some orders](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/rcds-013-preliminary-definitions.md?plain=1#L979), whereas $F$ is total. No result is carried in either direction. Whether one RCDS-013 example can be lined up with this question belongs to #376.

## Stop conditions of #373

| Condition | Finding |
| --- | --- |
| Hidden labels required | **Not met.** Every map uses only what the [table above](#what-is-retained) lists as supplied |
| Changed observation rule required | **Not met.** $F$ maps $V$ into $V$, so the same $O$ applies at both stages. An update into a different space would need a second observation and is not admissible |
| Unspecified choice of successor required | **Not met.** $F$ is a total function, so each input has exactly one successor. Partial, random or many-valued updates are not admissible |

## Concerns passed on to #374

**US5, only the difference matters.** For a pair in an instance, put $d=x-y$. The earlier readings agree exactly when $O(d)=0$. The later readings agree exactly when $O(F(d))=0$. The successors are merged exactly when $F(d)=0$.

*Argument.* $O$, $F$ and $O\circ F$ are linear, so each difference of values is the value at $d$. ∎

1. **The question may be standard.** By US5 the four cases depend only on whether $d$ lies in $\ker O$ and in $\ker(O\circ F)$. The two guarantees in US2, parts 1 and 2, may then become statements about one kernel being contained in the other. That formulation is not argued here. Whether it is right, and whether it is already textbook linear algebra, is for #374 to check. No source was opened here.
2. **One update may be a fragment of a known theory.** $O$ and $O\circ F$ are the first two terms of the sequence $O,\ O\circ F,\ O\circ F\circ F,\ldots$. #374 already names linear observability as literature to check.
3. **Part of the question is already covered by the RCDS-006 record** (US4).

These are reasons to expect that #374 may recommend stopping. No disposition is drawn from them here.

## Falsifiers

- The typing fails if defining the readings for the analyst needs an item beyond the instance and pair, or if a decoder claim uses an item marked not retained or not supplied.
- US1 to US5 fail if one instance in $\mathcal A$ contradicts them.
- The comparison with #324 fails if E5 is shown to sort pairs of inputs under one fixed update. The two rows marked “not a duplicate” would then be corrected.

## Claims and classification

| Claim | Class | Limit |
| --- | --- | --- |
| US1 to US5 | Derived from local definitions | Elementary; not independently reviewed; no source searched |
| The four cases cover every pair, without overlap | Derived from local definitions | Two yes-or-no questions; says nothing about which cases occur |
| The comparison with the RCDS-006 record (#82) and Phase E5 (#324) | Reading of repository records at the pinned commit | Not a literature search, and no evidence of novelty |
| Any case with distinct inputs occurs, or a guarantee holds for a named instance or the class | **Not claimed** | Belongs to #375, apart from forced equal-input UC1 |

## Acceptance items of #373

| Item | Answer |
| --- | --- |
| Bounded model with $V$, $O$ and one known, total linear $F$; $O$ and $F$ identical across the pair | UD1 to UD5, [Quantifiers](#quantifiers) |
| Admissible class specified before witnesses | UD4. No witness for distinct inputs is selected in this phase |
| Definitions table | [Definitions](#definitions) |
| Four-case table | [The four cases](#the-four-cases) |
| Pairwise outcomes apart from guarantees for every pair | US2, [Quantifiers](#quantifiers) |
| Successor equality, equality of readings, recovery of the earlier reading and of the input | [Four notions kept apart](#four-notions-kept-apart) |
| What is retained, including whether both readings are available | [What is retained](#what-is-retained): both settings declared, UA1 and UA2 |
| Comparison with #324 identifies any duplication | [RCDS-013 Phase E5](#rcds-013-phase-e5-324) |
| Stop conditions | [Stop conditions](#stop-conditions-of-373): none met |

## State after this phase

The definitions are proposed for the maintainer's review. #374 depends on them, or on an explicit decision to skip this phase, and is not started. Parent #372 and #374 to #377 stay open and need separate instruction. No proof obligation, code, laboratory, preprint, release or outreach follows from this record.

## Phase B: prior-work audit and selection gate (issue #374)

**Date:** 2026-12-26. **Planning only; not independently reviewed.** The maintainer merged Phase A in [PR #378](https://github.com/cdcavell/RCDS/pull/378) and then instructed work on [#374](https://github.com/cdcavell/RCDS/issues/374). UD1 to UD8, UC1 to UC4, US1 to US5, UA1 and UA2 are used as written. Above this section only a dated update note was added. New labels are UR (sources), UL (local audit statements) and UT (the one target considered).

**Result in brief.**

- **The concern of Phase A is confirmed.** With $K=\ker O$ and $L=\ker(O\circ F)$, the four cases, the merged and masked successors and all five guarantees of US2 are statements about $K$, $L$ and $\ker F$. Each follows in a few lines from textbook linear algebra ([UL1 to UL4](#why-the-claims-are-direct-consequences)).
- **“No distinction appears” is invariance.** It holds exactly when $F(K)\subseteq K$. That is the textbook notion of an invariant subspace, and the condition under which $F$ acts on readings.
- **“No distinction disappears” is stronger than it looks.** In the admissible class it forces $K=L$, so nothing appears either. Hence, if one pair gains a distinction, some other pair loses one. This is a dimension count (UL3). The sentence itself was not found in the passages checked.
- **One update against sequences.** Observability compares readings accumulated over several updates, so there a distinction is never lost. The later reading alone is the special case of sampling the output once.
- **No unverified candidate remains among US1 to US5 as classified here.** Each is a duplicate, an established result under a change of notation, or a direct consequence. UL1 to UL4 are direct consequences too. Which kernel relations occur was not examined, the statement of UL3 was not located, and several original papers were not opened.
- **Recommendation: C0, no suitable bounded target, for this expansion.** The maintainer has since [chosen C0](#maintainer-decision-c0-for-the-rcds-006-expansion-issue-374).

### Repository records checked first

Read at commit [1e47dd2](https://github.com/cdcavell/RCDS/tree/1e47dd2d37afa36eda94a83b841dc06c52a378e6). The only file under `docs/` that has changed since is this record.

| Record | What it already settles | What it leaves |
| --- | --- | --- |
| [RCDS-006 P1](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/investigations/RCDS-006.md?plain=1#L132) (#82), provisional | For one joint map, equal readings mean that the difference lies in its kernel, and the input is recoverable exactly when the kernel is zero. Applied to $O$, to $O\circ F$ and to the pair of both, this gives US5 for readings and parts 3 and 4 of US2 | It does not compare the kernels of two families |
| [RCDS-006 preparation record](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/rcds-006-preliminary-definitions.md?plain=1#L189), *Recovery* | If a subfamily has the common kernel of the whole family, the whole joint map factors through the subfamily, and the factor is linear on the image | The same device for an arbitrary pair of maps. It was excluded from #82 as a possible corollary |
| [RCDS-013 Phase E5](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L977) (#324) | The recovery criterion, and that a finer reading answers whatever a coarser one does. The section was read again in full for this audit | It has no kernels and no comparison of two inputs under one fixed update. The two rows marked “not a duplicate” in [Phase A](#rcds-013-phase-e5-324) stand |

So neither record contains the whole question. The parts they leave are covered by the sources below.

### Search log

The search was bounded to the three routes named in #374. All of it was done on 2026-12-26. Search results were used to find sources, not as evidence.

| Route | Queries, summarized | Outcome |
| --- | --- | --- |
| 1. Linear observability | Sontag's textbook with *indistinguishable*, *final state observability* and *largest invariant subspace in the kernel*; Kalman 1963 with *unobservable*; recovering a past output from a later one, with *kernel inclusion* and *one step* | UR1 to UR3 opened. Kalman (1963) and course notes seen only as tool summaries |
| 2. Invariant subspaces and quotient maps | Exact lumping of linear systems with *kernel* and *invariant*; Hartmanis and Stearns with *partition pair* and *substitution property* (two queries) | UR4 to UR7 opened |
| 3. Recovery by factorization | No web query. The book already used by RCDS-006 was searched for null-space inclusion and factorization | UR4, exercises of Section 3B |
| arXiv listing | One listing for *unobservable subspace*, read for titles. Four narrower listings returned nothing | UR3 came from the first. The empty listings were not investigated and support no conclusion |

*Direct* means that the drafting assistant read the page, either as a rendered page or in text extracted from the PDF. No proof in a source was audited unless stated.

| ID | Source and version | Checked here | Reading and limits |
| --- | --- | --- | --- |
| UR1 | Sontag, *Mathematical Control Theory*, 2nd ed. [@sontag1998control], [author-distributed copy](https://sontaglab.org/FTPDIR/sontag_mathematical_control_theory_springer98.pdf) | Definition 6.1.1, p. 262; Lemma 6.1.5 and Corollary 6.1.6, p. 264; $I^t$ and Lemma 6.2.1, p. 269; Corollary 6.2.4 and (6.6), p. 271 | Direct, rendered pages 262, 264 and 268–271, first in a course-hosted copy; the cited statements on pp. 262, 264, 269 and 271 found again in the author-distributed copy. Only the proof of Lemma 6.2.1 was also read |
| UR2 | Krauss, Lopez and Müller [@krauss2025samplebased], [arXiv:2506.23744v1](https://arxiv.org/abs/2506.23744v1) | (1), Definitions 1 and 2, p. 2; Definitions 3 and 4, conditions (i) to (iii) and Theorem 2, p. 3 | Direct, extracted text. Pages are those of the arXiv PDF, not of the journal, whose printing was not compared |
| UR3 | Fernando [@fernando2026functional], [arXiv:2609.37992v3](https://arxiv.org/abs/2609.37992v3) | §II-B, p. 2: functional observability as a kernel inclusion | Direct, extracted text and rendered page 2. Preprint; it reports the criterion from earlier work, which was not opened |
| UR4 | Axler, *Linear Algebra Done Right*, 4th ed. [@axler2024linear], author's PDF dated 21 December 2026 | Exercises 21, 23 and 25 of Section 3B, p. 67; quotient operator in Exercise 38 of Section 5A, p. 142. 3.21, p. 62. Definition of an invariant subspace, 5.2, p. 133, read in the PDF dated 13 December 2025 | Direct. All on rendered pages except p. 133, which was read in extracted text. The exercises are stated without solutions |
| UR5 | Ovchinnikov, Pérez Verona, Pogudin and Tribastone [@ovchinnikov2021clue], [arXiv:2004.11961v2](https://arxiv.org/abs/2004.11961v2) | Definition 1, p. 3; the criterion attributed to Li and Rabitz (1989), p. 4; Proposition II.1, p. 20 of the PDF, printed as p. 6 of the supplement | Direct, extracted text and rendered pages. Differential equations, not a discrete update |
| UR6 | Horstmeyer and Atay [@horstmeyer2016lumpability], [arXiv:1607.01237v2](https://arxiv.org/abs/1607.01237v2) | §1, pp. 2–3: history, linear difference equations, link to observability | Direct, extracted text. Secondary for the works it reports |
| UR7 | Novanský [@novansky1967partition], [DML-CZ record](http://hdl.handle.net/10338.dmlcz/124624), [publisher PDF](https://www.kybernetika.cz/content/1967/4/377/paper.pdf) | §3, pp. 379–380: Definition 2 of a partition pair, attributed there to Stearns and Hartmanis | Direct, rendered pages. Secondary for the original definition |

**Leads that supply no evidence here.** Kalman, “Mathematical description of linear dynamical systems” (1963), and the MIT 6.241J notes, chapter 24, were seen only through a fetching tool. Hartmanis and Stearns, “Pair algebra and its application to automata theory” (1964), and Li and Rabitz (1989 and 1991) were not opened. Wonham's geometric theory, works on reconstructibility, and Coxson's work, reported by UR6 as linking lumping with observability, were not searched for.

### What the sources state

Here $A$, $C$ stand for $F$, $O$ in matrix form and inputs to the system are zero.

| Source | Statement, in summary | In the terms of this record | Difference |
| --- | --- | --- | --- |
| UR1, Definition 6.1.1 and Lemma 6.1.5 | States can be distinguished *instantaneously* or *in time at most* $T$. In a linear system, two states are indistinguishable exactly when their difference is indistinguishable from $0$ | US5 for readings. Time $0$ is the earlier reading. Indistinguishable in time $1$ is UC1 | Readings accumulate. The later reading alone has no name there |
| UR1, Lemma 6.2.1 | $I^t$ is the set of pairs not distinguished in time $t$. If $I^S=I^{S+T}$ for some $T>0$, then $I^S$ is already the set of pairs never distinguished | With $S=0$, $T=1$: if one update makes no distinction appear, no number of updates does | None beyond notation, for the discrete-time linear case without input |
| UR1, Corollary 6.2.4(a) | In discrete time with $n\ge 1$, readings through update $n-1$ decide indistinguishability | The cumulative indistinguishability relation stabilizes. For $n=0$ (UD1), there is only one state and no update is needed | The bound $n-1$ exceeds one update when $n\ge3$ |
| UR2, Definitions 1 and 2 | Observability from outputs at chosen times $t_1<\dots<t_k$ only, in discrete time a rank condition on the blocks $CA^{t_i}$ | Times $\{1\}$: recovery of the input under UA1. Times $\{0,1\}$: recovery of the input under UA2 | Finitely many real outputs |
| UR2, condition (iii) | Adding the rows of a matrix $F'$ to the sampled matrix does not raise its rank. The source calls this target matrix $F$. It is renamed here because $F$ is the update in this record | With $F'=C$ and times $\{1\}$: $L\subseteq K$, no pair in UC3 | The source shows that (iii) is necessary, not sufficient, for *its* notion, which asks for the function over a whole time interval. UD8 asks for the earlier reading only |
| UR3, §II-B | A linear function $Gx$ can be recovered from the output over time exactly when the unobservable subspace lies in $\ker G$. The source writes $L$ for this matrix. It is renamed here because $L$ is a kernel in this record | The same kernel criterion as US2, for a sequence instead of one reading | Continuous time; full output record |
| UR4, Exercise 25 of 3B | For $S,T:V\to W$ with $W$ finite-dimensional, $\ker S\subseteq\ker T$ exactly when $T=E\circ S$ for some linear $E$ on $W$ | US2, parts 1 and 2, with a linear decoder | UD2 allows an infinite-dimensional $W$. See UL2 |
| UR4, Exercises 21 and 23 of 3B | $\dim\{v:Tv\in U\}=\dim\ker T+\dim(U\cap\operatorname{range}T)$, and $\dim\operatorname{range}ST\le\min\{\dim\operatorname{range}S,\dim\operatorname{range}T\}$ | UL4 for the first. The second is auxiliary: it also bounds $\dim O(F(V))$ by $\dim O(V)$, but UL3 does not use it | The second is stated for finite-dimensional $U$ and $V$ only |
| UR4, Exercise 38 of 5A | For $V$ finite-dimensional and $U$ invariant under $T$, the quotient operator $T/U$ on $V/U$ is well defined, and invariance is what makes it so | No pair in UC2, with $U=K$: $F$ acts on earlier readings | None beyond notation. $V$ is finite-dimensional here too (UD1) |
| UR5, p. 4 and Proposition II.1 | For $\dot x=f(x)$ with polynomial $f$ and Jacobian matrix $J(x)$, a matrix $M$ of full row rank (Definition 1) gives an exact reduction exactly when the row space of $MJ(x)$ lies in the row space of $M$ for all $x$. The source writes $L$ for $M$ | For $J=A$ and $M=C$: the row space of $CA$ lies in the row space of $C$, equivalently $K\subseteq L$. That equivalence does not need full row rank | Differential equation instead of one update. UR6, p. 2, says that most of the lumpability conditions known for Markov chains carry over to linear difference and differential equations. It does not name this condition |
| UR7, Definition 2 | $(\pi,\pi')$ is a partition pair when states in one block of $\pi$ always have successors in one block of $\pi'$ | With both partitions given by equal readings, and one input letter: no pair in UC2 | Finite machines, no linearity. The case $\pi=\pi'$ is the *substitution property* |

### Why the claims are direct consequences

These lines show only that nothing is left to prove by new means. They are elementary, *derived from local definitions* with the cited textbook facts, and not independently reviewed. They discharge no obligation of #375, which has not been started, and they give no witness.

Write $K=\ker O$ and $L=\ker(O\circ F)$, and let $d=x-y$.

**UL1, the cases in kernel form.** The pair is in UC1 when $d\in K\cap L$, in UC2 when $d\in K\setminus L$, in UC3 when $d\in L\setminus K$, and in UC4 otherwise. The successors are merged when $d\in\ker F$ and masked when $d\in L\setminus\ker F$.

*Argument.* This is US5 with names for the two kernels. Always $\ker F\subseteq L$. ∎

**UL2, the guarantees.** No pair is in UC2 exactly when $K\subseteq L$, and exactly when $F(K)\subseteq K$. No pair is in UC3 exactly when $L\subseteq K$. In each case the decoder can be chosen linear.

*Argument.* Every vector is the difference of some pair, so UL1 gives both inclusions. $K\subseteq L$ says that $O(F(k))=0$ for all $k\in K$, which is $F(K)\subseteq K$. For the decoder, $O(F(V))\subseteq O(V)$ and $O(V)$ is finite-dimensional because $V$ is. So Exercise 25 applies with $O(V)$ in place of $W$, whatever the dimension of $W$, and both maps are viewed as maps into $O(V)$. If no pair is in UC2, take $S=O$ and $T=O\circ F$. This gives a linear $E:O(V)\to O(V)$ with $O\circ F=E\circ O$. If no pair is in UC3, take $S=O\circ F$ and $T=O$. This gives a linear $E:O(V)\to O(V)$ with $O=E\circ(O\circ F)$. If a decoder must be defined on all of $W$, choose a complement of $O(V)$ in $W$ and extend $E$ by zero on it. ∎

**UL3, no loss implies no gain.** If no pair is in UC3, then $K=L$ and no pair is in UC2. Equivalently, if some pair is in UC2, some other pair is in UC3.

*Argument.* $O(F(V))\subseteq O(V)$, so $\dim O(F(V))\le\dim O(V)$. By the fundamental theorem of linear maps (3.21), $\dim L\ge\dim K$. If also $L\subseteq K$, the two subspaces have equal finite dimension and are equal. ∎

So of the four relations between $K$ and $L$ that #375 lists, $L\subsetneq K$ cannot occur in $\mathcal A$. The converse of UL3 is not claimed. Under UA1 the consequence is plain: a later reading from which the earlier one is always recoverable tells no more than the earlier one did. The argument uses that $V$ is finite-dimensional.

**UL4, merged and masked.** $\dim L=\dim\ker F+\dim(K\cap F(V))$. No pair is masked exactly when $K\cap F(V)=\{0\}$.

*Argument.* $L=\{v:F(v)\in K\}$, so Exercise 21 applies with $T=F$ and $U=K$. By UL1, and because $\ker F\subseteq L$, no pair is masked exactly when $L=\ker F$. By the formula, this holds exactly when $\dim(K\cap F(V))=0$, that is, when $K\cap F(V)=\{0\}$. ∎

**Linearity is not essential to UL3.** Let $O:X\to R$ and $F:X\to X$ be any functions with $O(X)$ finite. If the earlier reading is a function $g$ of the later one, then $g$ maps $O(F(X))\subseteq O(X)$ onto $O(X)$. A finite set has no proper subset that maps onto it, so $g$ is a bijection of $O(X)$, and equal earlier readings give equal later ones. This lies outside $\mathcal A$. It is recorded because #376 concerns finite objects, and the argument uses $O(F(X))\subseteq O(X)$. For a partial step with admissible domain $D\subseteq X$, the corresponding inclusion to check is $O(F(D))\subseteq O(D)$. More generally, the surjection onto $O(D)$ is bijective whenever the number of later readings is at most the number of earlier readings. Containment suffices for this bound.

### Claim-by-claim table

*Reproduction* means that a source states it, up to notation. *Direct consequence* means a few lines from a stated result. *Unverified candidate* would mean a claim with no source and no such short argument.

| Claim | Classification | Source and locator | Hypotheses there | Difference or gap |
| --- | --- | --- | --- | --- |
| US1, what equal inputs and equal successors force | Direct consequence | None needed: both maps are functions | None | None |
| US5 for readings, only the difference matters | Reproduction | UR1, Lemma 6.1.5, p. 264; also RCDS-006 P1 | Linear system | Source is cumulative over a time interval; the step for one reading is the same |
| US5 for successors | Direct consequence | Linearity of $F$ | None | None |
| US2.1, no distinction appears | Reproduction for the condition; direct consequence for the wording | UR4, Exercise 25, p. 67, and Exercise 38, p. 142; UR5, p. 4; UR7, Definition 2, p. 380 | $W$ finite-dimensional (Exercise 25); $V$ finite-dimensional (Exercise 38); differential equations; finite machines | UL2 closes the gap for infinite-dimensional $W$ |
| US2.2, the earlier reading is recoverable from the later one | Direct consequence | UR4, Exercise 25, p. 67; same condition as UR2 (iii), p. 3 | $W$ finite-dimensional | As above. No checked source discusses recovering an *earlier output* from one *later output* as a question of its own |
| US2.3 and US2.4, recovery of the input | Reproduction | RCDS-006 P1; UR2, Definition 2, p. 2, with times $\{1\}$ and $\{0,1\}$ | Finitely many real outputs in UR2 | P1 has no such limit |
| US2.5, recovery of the successor | Direct consequence | UR4, Exercise 21, p. 67 (UL4) | $V$ finite-dimensional | None |
| US3, order of strength | Direct consequence | Composition of functions; Phase E5, IR1 | None | None |
| US4, both readings as one family | Duplicate | RCDS-006 D2 and D3 | None | None |
| UL3, no loss implies no gain | Direct consequence | UR4, 3.21, p. 62 | $V$ finite-dimensional | Statement not located in the passages checked. This is no evidence of novelty |
| Merged against masked successors | Direct consequence | UR4, Exercise 21, p. 67 (UL4) | $V$ finite-dimensional | The two words are local. The split of $L$ is the textbook one |
| One update against sequences | Reproduction | UR1, Lemma 6.2.1, p. 269, and Corollary 6.2.4(a), p. 271 | Discrete-time linear system | A disappearing distinction has no counterpart there, because readings accumulate |
| Which of the remaining kernel relations occur | Not examined | None | None | Belongs to #375. $L\subsetneq K$ is ruled out by UL3. By UL1 the cases for distinct inputs depend only on the two kernels |

UR3 and UR6 are supporting context and are not used for any classification. UR3 shows the same kernel criterion for a sequence of readings. UR6 supports only the remark that most lumpability conditions for Markov chains carry over to linear difference and differential equations.

**Unresolved gaps.** The original papers behind UR3, UR5, UR6 and UR7 were not opened. No source was found that treats the four cases together or asks about loss under a later reading alone. The passages checked are few, so this says nothing about whether such a source exists. No priority is assigned to anyone for UL3. The locators were checked by an AI reviewer and that check was accepted by the maintainer, who did not report opening the sources; see [Locators to verify](#locators-to-verify).

### Selection gate

One target was considered.

**UT1, kernel comparison under one update.** For every instance in $\mathcal A$: state UL1 to UL4 with full proofs, and give exact witnesses for each relation between $K$ and $L$ that occurs.

| Test | Finding |
| --- | --- |
| Is it bounded and exact? | Yes |
| Is it already covered? | Mostly. Each part is a duplicate, a textbook fact or a few lines from one |
| Would a proof attempt settle anything open? | No. The arguments above already show the route, and none is in doubt |
| Would review add something? | Little. A reviewer would be checking textbook exercises, while [#89](https://github.com/cdcavell/RCDS/issues/89) still waits for its first review |
| What value would a separate reproduction have? | Expository. UL3 corrects a natural expectation: an update cannot make some distinctions visible without hiding others. Worked witnesses would make that easy to teach |

If the maintainer nevertheless selects UT1, these are its obligations and what would refute them.

| Obligation | Refuted or stopped by |
| --- | --- |
| O1. UL1 and UL2 for every instance, including an empty or infinite family and infinite-dimensional codomains | An instance and pair whose case differs from UL1, or an invariant $K$ with a pair in UC2 |
| O2. UL3 for every instance | One instance with $L\subsetneq K$, or with a pair in UC2 and none in UC3 |
| O3. UL4 for every instance | One instance where the dimensions differ, or a masked pair with $K\cap F(V)=\{0\}$ |
| O4. Exact hand witnesses for $K=L$, $K\subsetneq L$ and incomparable kernels, or a proof that one cannot occur | A witness whose four readings, computed directly, do not give the claimed case |
| O5. Source mapping, with the originals behind UR5 and UR7 opened | A source that states the whole comparison. UT1 would then be a plain reproduction of it |

### Recommendation of Phase B

**C0, no suitable bounded target, for the RCDS-006 expansion.** The question of #372 is well posed, and the audit answers it in outline by standard means. Reasons:

1. No unverified candidate is left among US1 to US5 as classified here. #375 would write out textbook arguments.
2. The strongest statement, UL3, takes three sentences and depends on nothing specific to RCDS.
3. The part shared with RCDS-006 is already under review #89, which this work should not compete with.

This is a recommendation by the drafting assistant, not a decision. It does not say that the question is worthless or that the claims are false, and an unsuccessful search shows nothing about novelty.

*Alternatives.* **Revise/defer** keeps the expansion open for a changed question, for example updates that are only partly defined, or observations with a tolerance, where UL3 may fail or need new hypotheses. Neither was examined. **Select UT1** would authorize the expository reproduction above as the target of #375, without activating it.

### Maintainer decision: C0 for the RCDS-006 expansion (issue #374)

**Decision, 2026-12-26.** Asked to choose between C0, Revise/defer and UT1, the maintainer chose **“C0: no suitable target”**. The choice was made on a decision card in the project thread, whose wording the drafting assistant wrote. It is recorded here apart from the recommendation.

Later the same day the maintainer gave these dispositions, quoted in full:

> - #374: Record C0, subject to verification of the source locators.
> - #375: Close as inapplicable following the C0 decision.
> - #376: Retain for a separately authorized, bounded comparison with RCDS-013, if it can establish a meaningful correspondence or limitation.
> - #377: Complete the evidence reconciliation and record the final disposition.

| Item | Disposition |
| --- | --- |
| The expansion proposed in [#372](https://github.com/cdcavell/RCDS/issues/372) | C0. The condition on the [source locators](#locators-to-verify) is discharged: no target selected, nothing activated |
| UT1 | Considered and not selected |
| US1 to US5 and UL1 to UL4 | Local planning arguments; not independently reviewed and not accepted results |
| [#375](https://github.com/cdcavell/RCDS/issues/375) | Inapplicable, because it needs a selected target. Closed at the maintainer's instruction |
| [#376](https://github.com/cdcavell/RCDS/issues/376) | Retained, not started. It needs separate authorization |
| [#377](https://github.com/cdcavell/RCDS/issues/377) | Instructed; see [Phase E](#phase-e-evidence-reconciliation-and-final-disposition-issue-377) |
| RCDS-006 | Unchanged: Active, open for independent review under [#89](https://github.com/cdcavell/RCDS/issues/89) with its original scope |

C0 applies to the question, class and sources considered here. It does not show that no target exists. Reopening needs the maintainer's instruction.

### Locators to verify

C0 was subject to this check. **State on 2026-12-26: every row is confirmed by an AI reviewer, and the maintainer has accepted that check as enough.** Asked on a decision card, whose wording the drafting assistant wrote, whether to accept Meta AI's locator check as enough to finalize C0, the maintainer chose “Accept the AI check”. No personal inspection of the sources by the maintainer is recorded. This table is the only place that records the status.

- *Drafting assistant's check* is by Anthropic Claude, which wrote the audit, and was partly repeated after the decision.
- *Reviewer check* is by Meta AI at the maintainer's request, posted by the maintainer in the project thread.
- *Maintainer acceptance* says whether the maintainer takes the checks as discharging the condition on C0, or has inspected the sources in person.

Neither of the first two is a personal inspection by the maintainer or an independent human review. Both concern where statements stand, not whether the arguments here are right.

| Source | Locators | Drafting assistant's check | Reviewer check | Maintainer acceptance |
| --- | --- | --- | --- | --- |
| UR1 | Definition 6.1.1, p. 262; Lemma 6.1.5 and Corollary 6.1.6, p. 264; Lemma 6.2.1, p. 269; Corollary 6.2.4 and (6.6), p. 271 | Found on the rendered pages. The proof of Lemma 6.2.1, pp. 269–270, was also read in full. The cited statements were found again in the author-distributed copy | Confirmed 2026-12-26 | Accepted 2026-12-26 |
| UR2 | arXiv PDF pages: Definitions 1 and 2, p. 2; Definitions 3 and 4, conditions (i) to (iii), Theorem 2, p. 3 | Found in extracted text | Confirmed 2026-12-26 | Accepted 2026-12-26 |
| UR3 | §II-B, p. 2 of arXiv v3, left column, the sentence with $N_\infty\subseteq\ker L$ in the source's notation | Found in extracted text and on the rendered page | Confirmed 2026-12-26 | Accepted 2026-12-26 |
| UR4 | 3.21, p. 62; Exercises 21 and 25 of 3B, p. 67, and the auxiliary Exercise 23 there; Exercise 38 of 5A, p. 142; definition of an invariant subspace, 5.2, p. 133 | Found on rendered pages dated 21 December 2026, except p. 133, found in extracted text dated 13 December 2025 | Confirmed 2026-12-26 | Accepted 2026-12-26 |
| UR5 | Definition 1, p. 3; criterion attributed to Li and Rabitz, p. 4; Proposition II.1, PDF p. 20, printed p. 6 of the supplement | Found in extracted text and on the rendered pages | Confirmed 2026-12-26 | Accepted 2026-12-26 |
| UR6 | §1, p. 2 on linear difference and differential equations; p. 3 on observability | Found in extracted text and on the rendered pages | Confirmed 2026-12-26 | Accepted 2026-12-26 |
| UR7 | §3, p. 379 for the attribution; Definition 2, p. 380 | Found on the rendered pages | Confirmed 2026-12-26 | Accepted 2026-12-26 |

**UR1.** The reviewer wrote: “UR1 locator set is exact for Sontag, Mathematical Control Theory, 2nd edition. No page correction is needed.” The message lists each item with its page and content.

**UR2.** The reviewer wrote: “UR2 locator set is exact for arXiv:2506.23744v1. These are arXiv PDF pages 2 and 3, not journal pages”. Two notes came with it. Lemma 1, also on p. 3, is not in the locator list; it stays out because no claim here uses it. The source's $F$ is the target and not the update, and [What the sources state](#what-the-sources-state) now says so.

**UR3.** The reviewer first confirmed the page and the sentence and proposed §III-A instead of §II-B. The assistant then rendered page 2 of the pinned v3 file. The sentence stands in the left column under “B. Problem Formulation”, and the heading of Section III follows near the foot of the right column. In v1 and v2 the sentence was not found in extracted text. The reviewer looked again and wrote: “So the UR3 locator should remain §II-B, p. 2, optionally with ‘left column’ added. My earlier §III-A correction was wrong.”

**UR4.** The reviewer wrote: “All of the UR4 locators check out. No page or exercise-number correction is needed.” Two notes were taken over: the invariant subspace definition is item 5.2, and Exercise 38 assumes that $V$ is finite-dimensional, as this record does.

**UR5.** The reviewer wrote: “UR5 checks out in arXiv:2004.11961v2”, and pointed out that the source is not uniform about the origin of the criterion. Page 4 and the heading of supplementary Section II name Li and Rabitz (1989). The opening sentence of that section, PDF p. 19, says that Lemma II.1 and Proposition II.1 reprove the criterion of Li and Rabitz (1991, Section 2). This record reports both and settles nothing, because neither paper was opened.

**UR6.** The reviewer wrote: “UR6 checks out in arXiv:1607.01237v2”, and described the remark on p. 2. The passage on observability, p. 3, was confirmed in a second message: “UR6 - p. 3 confirmed”. The summary of the p. 2 remark was narrowed to what the source says, which is about conditions for Markov chains.

**UR7.** The reviewer wrote: “UR7 checks out in Novanský”, and described both items. The message adds that the attribution is repeated at the top of p. 380.

If a locator later turns out to be wrong, it is corrected here and the rows of the [claim table](#claim-by-claim-table) that use it are looked at again. UL1 to UL4 rest on their own short arguments, UR4 and Phase A, so an error in UR4 matters most.

**If verification fails** for a locator on which C0 depends, C0 and the closure of #375 are revisited before the expansion is treated as closed.

**If verification succeeds,** that is, once the maintainer accepts the checks or confirms the sources in person, the last column, the updates at the top of this record, the decision and Phase E sections, `RESEARCH_STATUS.md` and `CHANGELOG.md` are updated together to remove the condition. This was done on 2026-12-26.

### Acceptance items of #374

| Item | Answer |
| --- | --- |
| Audit against #82 and #324 | [Repository records checked first](#repository-records-checked-first) |
| Primary literature on linear observability, invariant subspaces, quotient maps and recovery by factorization | Bounded literature audit through the three named routes: [search log](#search-log), UR1 to UR7. UR1 and UR4 are textbooks and UR2 is a research paper. UR3 is a preprint reporting an earlier criterion. UR5, UR6 and UR7 are secondary for some older results. The originals behind UR3, UR5, UR6 and UR7 were not opened |
| One update compared with observation sequences | [What the sources state](#what-the-sources-state), rows UR1 and UR2 |
| Whether the claims follow immediately from existing results | Yes: [UL1 to UL4](#why-the-claims-are-direct-consequences) |
| Search log and claim-by-claim table with editions, locators, hypotheses, differences and gaps | [Search log](#search-log), [Claim-by-claim table](#claim-by-claim-table) |
| Reproduction, direct consequence and unverified candidate kept apart | Same table; no unverified candidate among US1 to US5 as classified there |
| Reasoned recommendation, with obligations and falsifiers for a target | [Selection gate](#selection-gate), [Recommendation](#recommendation-of-phase-b) |
| Value of a separate reproduction, or closure | [Selection gate](#selection-gate): expository value only; closure recommended |
| Stop before derivation pending a recorded decision | Met. No obligation is discharged, no witness is given and #375 is not started. The [decision](#maintainer-decision-c0-for-the-rcds-006-expansion-issue-374) is recorded |

### State after Phase B

RCDS-006 stays **Active** and open for independent review. Its record, its review packet, P1 to P3 and review #89 with its original scope are unchanged, and so is C0 for the RCDS-013 expansion. No target is selected, nothing is activated, and there is no code apart from a site regression test, no computation, no publication and no outreach. The later state of #372 and #375 to #377 is in [Phase E](#phase-e-evidence-reconciliation-and-final-disposition-issue-377).

## Phase E: evidence reconciliation and final disposition (issue #377)

**Date:** 2026-12-26. **Planning only; not independently reviewed.** The maintainer instructed work on [#377](https://github.com/cdcavell/RCDS/issues/377) together with the [dispositions of #374 to #376](#maintainer-decision-c0-for-the-rcds-006-expansion-issue-374). This section adds no definition, argument, witness, source or computation.

**Result in brief.**

- The expansion ends at **C0, no suitable bounded target**. The condition on the [source locators](#locators-to-verify) was discharged the same day, when the maintainer accepted an AI reviewer's check of them.
- The conditions for a distinction to appear or disappear are stated and follow from textbook linear algebra. **No example with distinct inputs was recorded**, because that belonged to #375, which is closed.
- One phase is retained: [#376](https://github.com/cdcavell/RCDS/issues/376), a possible comparison with RCDS-013. It is not authorized or started, so parent [#372](https://github.com/cdcavell/RCDS/issues/372) stays open.

### Phases

| Phase | Disposition | Evidence or reason |
| --- | --- | --- |
| A, [#373](https://github.com/cdcavell/RCDS/issues/373) | Completed | [Definitions](#definitions), [four cases](#the-four-cases); merged in [PR #378](https://github.com/cdcavell/RCDS/pull/378) |
| B, [#374](https://github.com/cdcavell/RCDS/issues/374) | Completed with C0 | [Phase B](#phase-b-prior-work-audit-and-selection-gate-issue-374) and the [decision](#maintainer-decision-c0-for-the-rcds-006-expansion-issue-374) |
| C, [#375](https://github.com/cdcavell/RCDS/issues/375) | Closed as inapplicable, not carried out | It needs a selected target, and C0 leaves none |
| D, [#376](https://github.com/cdcavell/RCDS/issues/376) | Deferred and retained | Needs a separate authorization; see [What #376 would have to show](#what-376-would-have-to-show) |
| E, [#377](https://github.com/cdcavell/RCDS/issues/377) | This section | [Acceptance items](#acceptance-items-of-377) |

### Evidence table

All rows assume UD1 to UD8: $V$ finite-dimensional, one linear $O$ used at both stages, and one known, total linear $F$. $K=\ker O$, $L=\ker(O\circ F)$ and $d=x-y$. No row has been independently reviewed, and no counterexample was found or recorded.

| Question | Answer | Argument | Source | Remaining gap |
| --- | --- | --- | --- | --- |
| When does an update make two inputs with equal readings distinguishable? | When $d\in K\setminus L$ (UC2) | US5, UL1 | UR1, Lemma 6.1.5; RCDS-006 P1 | No example recorded |
| When does a visible difference disappear? | When $d\in L\setminus K$ (UC3) | US5, UL1 | None checked for loss under a later reading alone | No example recorded |
| If it disappears, did the successors coincide or did the reading hide a difference? | They coincide when $d\in\ker F$. Otherwise the reading hides a difference | UD7, UL1, UL4 | UR4, Exercise 21 of 3B | No example recorded |
| When does no distinction appear, for any pair, after one update? | Exactly when $F(K)\subseteq K$ | US2.1, UL2 | UR4, Exercises 25 of 3B and 38 of 5A; UR5; UR7 | None beyond review |
| When does no distinction disappear, for any pair, after one update? | Exactly when $L\subseteq K$. Then $K=L$ | US2.2, UL2, UL3 | UR4, 3.21 and Exercise 25 of 3B; condition (iii) of UR2 | The statement of UL3 was not located in the passages checked |
| Can later updates distinguish a pair that agreed initially? | No, if the first update preserves every initial equality. This concerns cumulative readings, not recovery from the last reading alone | None made here | UR1, Lemma 6.2.1 | Quoted for the linear case without input |
| Is this already in Phase E5 (#324)? | In part: the recovery criterion and the comparison of finer with coarser readings | [Phase A comparison](#rcds-013-phase-e5-324) | Repository records | A worked correspondence would belong to #376 |

### One pair against uniform recovery

| What is known | What it shows about the pair | What it shows for every input |
| --- | --- | --- |
| Equal earlier and different later readings (UC2) | The inputs differ, and their difference was there from the start | The later reading is not a function of the earlier one. The input is not recoverable from the earlier reading |
| Different earlier and equal later readings (UC3) | The inputs differ. Whether the successors do is not shown by the readings | Neither the earlier reading nor the input is recoverable from the later one alone |
| Different later readings for one pair | The inputs and the successors differ | Nothing about recovery. One good pair establishes no guarantee |
| $K\cap L=\{0\}$ | Every pair of distinct inputs is told apart at some stage | The input is recoverable from both readings together (UA2). This row alone does not settle recovery from the later reading alone; no witness is recorded |
| $L=\{0\}$ | Every pair of distinct inputs is told apart by the later reading | The input is recoverable from the later reading alone (UA1) |

### What depended on the conventions

| Convention | What depends on it |
| --- | --- |
| The same $O$ before and after, and $F$ from $V$ to $V$ | The question itself, and UL3, which uses $O(F(V))\subseteq O(V)$. The argument for UL3 does not carry over to a second observation rule; no counterexample is recorded here |
| $O$ is the whole family | Which differences count as visible |
| Exact equality of readings | All four cases. Nothing is said about readings that are close |
| $O$ and $F$ linear | The kernel form. US1 to US3 need only functions |
| $V$ finite-dimensional | UL3, UL4 and the linear decoder in UL2, as argued here |
| $F$ total and known | The four cases. A partial or unknown update would need new definitions |
| Later reading only, or both readings (UA1, UA2) | Every recovery statement about the input |

“Earlier” and “later” name positions before and after $F$. No physical time, observer or awareness follows.

### What #376 would have to show

The maintainer retained #376 for a bounded comparison with RCDS-013, to be authorized separately, *if it can establish a meaningful correspondence or limitation*. From the evidence so far, these points would decide that. None was examined here.

- Two starting orders must admit the **same** token under one existing rule, with one existing summary defined before and after. The step for a fixed token is not total, so the admissible pairs would have to be stated first.
- The result must say more than Phase E5 already does, for example by checking whether the [finite counting argument](#why-the-claims-are-direct-consequences) applies on the admissible domain. Failure of containment alone would not refute the implication.
- If either requirement fails, the outcome is a documented mismatch, which #376 accepts. No linear result may be carried over without its own argument.

### Recommendation of Phase E

Close the expansion at C0 once the condition on the locators is discharged, which has since happened. No separate review is recommended: the arguments are short and textbook, and review [#89](https://github.com/cdcavell/RCDS/issues/89) has priority. Parent #372 can close when #376 is either carried out or dropped.

### Final disposition by the maintainer

On 2026-12-26 the maintainer [gave the dispositions](#maintainer-decision-c0-for-the-rcds-006-expansion-issue-374) quoted under Phase B. In short: C0 subject to verification of the source locators, #375 closed, #376 retained, and #377 to record the result. The maintainer then accepted the AI reviewer's locator check as enough to finalize C0. No decision on closing #372 has been given.

| Item | Final state |
| --- | --- |
| RCDS-006 expansion | **C0.** Locators checked by an AI reviewer, accepted by the maintainer on 2026-12-26. No target selected, nothing activated, no accepted finding |
| RCDS-006 | Unchanged: Active. Its record, review packet and review #89 with its original scope are untouched |
| RCDS-013 and its expansion | Unchanged: Revise/defer, and C0 for its expansion. Review [#315](https://github.com/cdcavell/RCDS/issues/315) stays open and pinned to its packet |
| [#374](https://github.com/cdcavell/RCDS/issues/374) and [#377](https://github.com/cdcavell/RCDS/issues/377) | Close when [PR #379](https://github.com/cdcavell/RCDS/pull/379) merges |
| [#375](https://github.com/cdcavell/RCDS/issues/375) | Closed on 2026-12-26 as not planned |
| Still open | #376; #372 |

### Acceptance items of #377

| Item | Answer |
| --- | --- |
| Dispositions of A to D, including skipped phases | [Phases](#phases) |
| Table linking questions to assumptions, sources, arguments, counterexamples, gaps and review status | [Evidence table](#evidence-table) |
| What a later reading reveals about a pair apart from uniform recovery | [One pair against uniform recovery](#one-pair-against-uniform-recovery) |
| What depended on the observation convention | [What depended on the conventions](#what-depended-on-the-conventions) |
| Recommendation apart from the maintainer's decision | [Recommendation](#recommendation-of-phase-e), [Final disposition](#final-disposition-by-the-maintainer) |
| Status references reconciled within scope; history, #89 and #315 preserved | `RESEARCH_STATUS.md` and `CHANGELOG.md` only. The site homepage, README, preprint and laboratory do not mention this expansion and were not changed |
| Every phase has evidence or a reason; no claim outruns its classification | [Phases](#phases); the [claim table](#claim-by-claim-table) of Phase B keeps its classifications |

## Phase D: one RCDS-013 example under the fixed-reading question (issue #376)

**Date:** 2026-12-26. **Planning only; not independently reviewed.** After [PR #379](https://github.com/cdcavell/RCDS/pull/379) merged, the maintainer instructed work on [#376](https://github.com/cdcavell/RCDS/issues/376) and on parent [#372](https://github.com/cdcavell/RCDS/issues/372). This is the separate authorization that #376 needed. #375 was closed as inapplicable, so there is no linear result of that phase to use. This section stands after Phase E because it was written later. New labels are UF.

**Result in brief.**

- **Partial analogy.** One rule and one summary of RCDS-013 can be lined up with the question of #372 without a new encoding. The four cases, the words merged and masked, and the recovery criterion keep their meaning. The linear part does not carry over.
- **The main limitation.** In the linear class, if no distinction disappears, then none appears (UL3). In the finite example on three elements, a distinction appears and none disappears. The conclusion of UL3 therefore fails there.
- **Why this is no contradiction.** The step is defined on some orders only, and it leads out of them. Phase B had already said that its finite argument needs a further check for such a step. Here that check fails.
- **From four elements on**, some pair gains a distinction and a different pair loses one. A lost distinction is always masked and never merged.
- **Effect.** C0 stands for both expansions. It says that no target is selected. A partial analogy is the outcome of a comparison and not a selected target, so it gives no reason to change C0. No novelty is claimed.

### Selection

Phase E5 and the revision notes that correct it were read in full at commit [1e47dd2](https://github.com/cdcavell/RCDS/tree/1e47dd2d37afa36eda94a83b841dc06c52a378e6). The corrections to E5 are its two later [revision notes](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L1546). The [E6 revision note](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L1550) says that no earlier statement was changed, and its [table of failures](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L1378) reports no contradiction. The RCDS-013 expansion record has not changed since.

| Choice | Selected | Where RCDS-013 defines it |
| --- | --- | --- |
| Model | RD, deletion of one related pair without closure | [RD](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L80) |
| Summary | $J$, the number of covering pairs | [Phase E5 conventions](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L996) |
| Token | One fixed pair $p=(a,b)$, supplied | [TD3](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L43) |

**How the choice was made.** It was made with knowledge of its outcome. While drafting, the assistant first worked through CD with the number of related pairs on three elements, where a distinction disappears and none appears. It then took RD with the number of covering pairs because that case tests UL3. The example is one witness. The recorded comparison uses one model and one summary. The CD calculation is mentioned only to disclose how the choice was made, and no claim rests on it. The example is not a survey of the other rules and summaries, and it does not say how common the behavior is.

An order is written here as its full set of related pairs, as in TD1, with $ab$ for $a\prec b$. So $\{ab,bc,ac\}$ is the chain $a\prec b\prec c$. Phase E5 lists covering pairs only.

### Which inputs are admissible

Let $U$ be a finite set with $n\ge2$ elements, $\Sigma$ the set of orders on $U$, and $p=(a,b)$ a fixed pair of distinct elements. The admissible inputs are

$$D_p=\{S\in\Sigma: p\text{ is a covering pair of }S\},\qquad F_p:D_p\to\Sigma,\quad F_p(S)=S\setminus\{p\}.$$

A related pair is an admissible RD token exactly when it is covering. The summary $J$ is defined on every order, so $J(S)$ and $J(F_p(S))$ are both defined for each $S\in D_p$, by one unchanged rule. All starts that admit $p$ are allowed. Renaming takes any pair to any other, so the choice of $p$ does not matter.

### Correspondence

| Item | This record | RD with $J$ and fixed $p$ | Verdict |
| --- | --- | --- | --- |
| Inputs | Pairs in a vector space $V$ | Pairs in the finite set $D_p$ | **Match** as a set of inputs. There is no addition |
| Rule | One known linear $F:V\to V$, total | One known map $F_p:D_p\to\Sigma$, the same for both inputs | **Partial.** The same rule acts on both inputs, but it is defined on $D_p$ only and its results lie outside $D_p$ (UF1) |
| Accessible information | $O$, the same before and after | $J$, the same before and after, with $p$ supplied | **Match** |
| What is not supplied | Input and successor | Start and result, the age of elements, event records, and any branch choice beyond $p$ | **Match.** RD stores no such record, and none is added. The elements of $U$ and the two ends of $p$ are supplied, as $V$ and $F$ are |
| Equivalence of inputs | $O(x)=O(y)$ | $J(S)=J(T)$ | **Match.** It is equality of a number, and not isomorphism of orders |
| Recovery target | Earlier reading, input or successor (UD8) | Earlier count, labeled start or labeled result | **Match** in form |
| Difference of two inputs | $d=x-y$ decides everything (US5) | None | **Mismatch.** US5 and UL1 to UL4 are not used here |

The decoder knows $U$ and the fixed token $p$. It receives only the count or counts specified by the access setting. Equality of starts and results means equality of labeled relations on $U$. The count ignores labels. The two readings are the functions $J|_{D_p}$ (earlier) and $J\circ F_p$ (later), both with domain $D_p$, even though the results lie outside it. US1 and US2 use only that the readings are functions on one domain, so they apply. UF2 uses US2, part 2, in this form.

### The four readings by hand

Take $n=3$ and $U=\{a,b,c\}$. Let $ab$ be covering, and check how $c$ is related to $a$ and to $b$.

- *$c$ above $b$.* By transitivity $c$ is above $a$ too: above both.
- *$c$ below $a$.* By transitivity $c$ is below $b$ too: below both.
- *Neither.* Then $c$ is above $a$ or unrelated to it, and below $b$ or unrelated to it. Both $a\prec c$ and $c\prec b$ would put $c$ between $a$ and $b$, which covering excludes. This leaves $c$ above $a$ only, below $b$ only, or unrelated to both.

$c$ cannot be above $b$ and below $a$ at once, because $a\prec b\prec c\prec a$ is a cycle. So $D_p$ has exactly five orders.

| Start $S$ | Earlier reading $J(S)$ | Result $F_p(S)$ | Later reading $J(F_p(S))$ |
| --- | --- | --- | --- |
| $S_1=\{ab\}$ | 1 | $\{\}$ | 0 |
| $S_2=\{ab,ac\}$ | 2 | $\{ac\}$ | 1 |
| $S_3=\{ab,cb\}$ | 2 | $\{cb\}$ | 1 |
| $S_4=\{ab,bc,ac\}$ | 2 | $\{ac,bc\}$ | 2 |
| $S_5=\{ca,ab,cb\}$ | 2 | $\{ca,cb\}$ | 2 |

In $S_4$ the pair $ac$ is not covering, because $b$ lies between. After $ab$ is deleted it is covering, so the count stays at 2. $S_5$ is the same with $cb$.

**The selected pair is $S_2$ and $S_4$.** The four readings are $J(S_2)=2$, $J(S_4)=2$, $J(F_p(S_2))=1$ and $J(F_p(S_4))=2$. This is UC2: equal before, different after.

The table counts each unordered pair of distinct starts once. Swapping the starts preserves the case, so these ten pairs cover all twenty ordered pairs of distinct starts in UD4. Equal starts give UC1 with equal results.

| Case | Pairs of distinct starts on three elements |
| --- | --- |
| UC1, never distinguished | $S_2,S_3$ and $S_4,S_5$. The successors are masked |
| UC2, a distinction appears | $S_2$ or $S_3$ with $S_4$ or $S_5$: four pairs |
| UC3, a distinction disappears | None |
| UC4, distinguished twice | $S_1$ with each of the others: four pairs |

### Local statements

These are *derived from local definitions*, elementary and not independently reviewed. No novelty is claimed.

**UF1, the step leaves its domain and never merges distinct starts.** $F_p$ is injective, and $F_p(D_p)\cap D_p=\varnothing$.

*Argument.* $S=F_p(S)\cup\{p\}$, so the result fixes the start. The result does not contain $p$, so $p$ is not one of its covering pairs. ∎

So two distinct starts with equal later readings are always masked. The same token can also never be applied twice. The sequence $O,\ O\circ F,\ O\circ F\circ F,\ldots$ of linear observability has no counterpart for a fixed $p$.

**UF2, gain without loss on three elements.** For $n=3$, some pair is in UC2 and no pair is in UC3.

*Argument.* The table lists all of $D_p$. $S_2$ and $S_4$ are in UC2. The later reading determines the earlier one: $0$ gives $1$, and $1$ and $2$ both give $2$. By US2, part 2, no pair is in UC3. ∎

**UF3, all four cases from four elements on.** For every $n\ge4$, each of the four cases occurs for some pair of distinct starts. In particular some pair is in UC2 and a different pair is in UC3. For $n=2$ there is one admissible start.

*Argument.* Elements unrelated to everything change no covering pair. So $S_1$ to $S_4$, with $n-3$ such elements added, keep their readings and give UC1, UC2 and UC4. For UC3 take $\{ab,ac,ad\}$, whose reading goes from 3 to 2, and $S_4$ with $d$ unrelated, whose reading goes from 2 to 2. For $n>4$ add unrelated elements to both. For $n=2$ the only order that contains $ab$ is $\{ab\}$. ∎

**UF4, where the finite counting argument stops.** Phase B noted that no loss implies no gain when the later readings are at most as many as the earlier ones, and that $O(F(D))\subseteq O(D)$ is enough for this. For $n=3$ the earlier readings are $\{1,2\}$ and the later ones $\{0,1,2\}$. Both conditions fail, and by UF2 so does the conclusion.

*Argument.* Every start in $D_p$ has at least the covering pair $p$, so the reading 0 is never an earlier one. It is the later reading of $S_1$, so containment fails. The [table](#the-four-readings-by-hand) gives the exact sets for $n=3$: $\{1,2\}$ earlier and $\{0,1,2\}$ later. ∎

For a step that maps its domain into itself, containment holds, and the argument of Phase B applies when the readings are finitely many. So the partial step matters here, and not only the lack of linearity. The step could be made total by letting $p$ do nothing where it is inadmissible. That is a different rule, which [TD3](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L43) excludes for RD. It was not examined, because #376 excludes an altered model.

### Recovery in this example

The token $p$ is supplied throughout. UA1 supplies the later reading, and UA2 both.

| Target | $n=3$ | $n\ge4$ |
| --- | --- | --- |
| Earlier reading, from the later one (UA1) | Yes (UF2) | No: the UC3 pair in UF3 |
| Later reading, from the earlier one | No: $S_2,S_4$ | No: the same pair with unrelated elements |
| Start, from the later reading (UA1) or from both (UA2) | No: $S_2,S_3$ | No: the same pair |
| Result, from the later reading (UA1) | No: $S_2,S_3$ are masked | No: the same pair |

For example, the results $\{ac\}$ and $\{cb\}$ from $S_2,S_3$ are distinct labeled relations but are isomorphic. Their equal counts rule out recovery of the labeled result, without settling recovery of its isomorphism type. For $n=2$ the single admissible start fixes every target in the table.

On three elements the later reading therefore tells strictly more than the earlier one: it fixes the earlier reading and also separates starts that the earlier one does not. UL3 excludes this in the linear class.

### What #324 already answers

| Point | In Phase E5 or its definitions | New here |
| --- | --- | --- |
| How $J$ can move in one RD step | [IR4 table](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L1056): “Any direction” | Nothing. The table above shows falls and unchanged values only |
| The start, from the labeled result and the last token | [TS3](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L152), used in E5: they fix the immediate predecessor | Nothing. UF1 repeats it for one fixed token |
| A finer reading answers what a coarser one does | [IR1, part 1](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L1014) | Nothing |
| Different events from one kind of start | [IR6](https://github.com/cdcavell/RCDS/blob/1e47dd2d37afa36eda94a83b841dc06c52a378e6/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L1093): total orders, the event unknown | Here the event is fixed and the starts vary |
| Two starts under one fixed token, sorted by equal or different summaries | Not found in E5 | The tables above |
| Gain without loss | Not found in E5 | UF2 and UF4 |

“Not found” reports a reading of the repository record. No literature was searched for this phase, so it says nothing about whether the example is known.

**One history against two inputs.** Along the history from $S_4$ the reading stays at 2, although a step occurred. Along the history from $S_2$ it falls from 2 to 1. Each is a statement about one history, and E5 covers this kind. That the later readings tell $S_2$ and $S_4$ apart, while the earlier ones did not, is a statement about two inputs. Neither “the value changed” nor “the value did not change”, for one history, says which case a pair is in: $S_2$ changes in the UC1 pair $S_2,S_3$ and in the UC2 pair $S_2,S_4$, and $S_4$ does not change in the UC1 pair $S_4,S_5$ or in that UC2 pair.

### Outcome, stop condition and falsifiers

**Recommended outcome: partial analogy.** The question can be typed for this rule and summary, and the finite answer differs from the linear one. The example adds no evidence about linear observations. It changes neither UL3, which is about $\mathcal A$, nor any statement of RCDS-013.

| Point that [Phase E](#what-376-would-have-to-show) left to #376 | Finding |
| --- | --- |
| Two starts admit the same token, with one summary before and after | Yes, on $D_p$ |
| The result says more than Phase E5 | Yes, but little: UF2 to UF4 |
| Does the finite counting argument apply on the admissible domain? | Not on three elements. Containment fails, there are more later readings than earlier ones, and the conclusion is false |

The stop condition of #376, a new encoding or an altered model, was not met. $J$, RD and its tokens are used as recorded.

The section fails if a sixth order on three elements has $ab$ as a covering pair, if a count in the table is wrong, if two starts have the same result, or if a pair in UF3 does not give the stated case. The correspondence fails if RD, $J$ or TD3 is not defined as cited. The rows marked “not found in E5” fail if E5 already sorts two starts under one fixed token or states a gain without a loss.

**Drafting check, not evidence.** The assistant ran a throwaway C# program on small sets to look for errors and found none. It is not in the repository, its output is not recorded here, and no statement rests on it.

### Acceptance items of #376

| Item | Answer |
| --- | --- |
| Use the disposition of #375 | Closed as inapplicable; nothing is taken from it |
| At most one model and one summary | RD and the number of covering pairs. The CD calculation is a [selection disclosure](#selection) only |
| Two admissible inputs, one rule, summary defined at both stages | [Which inputs are admissible](#which-inputs-are-admissible) |
| Correspondence table | [Correspondence](#correspondence) |
| Four readings by hand | [The four readings by hand](#the-four-readings-by-hand) |
| What #324 already answers | [What #324 already answers](#what-324-already-answers) |
| Changed value along one history apart from changed distinguishability | The same section |
| No extra records, labels or branch choices | No age, event record or branch choice beyond $p$ is used. The elements and the fixed token are supplied, as $V$ and $F$ are in Phase A |
| Explicit match, partial analogy or documented mismatch | Partial analogy |
| No transfer of linear results without justification; RCDS-013 not reopened | US1 and US2 are reused because they need only functions. C0 for the RCDS-013 expansion and review [#315](https://github.com/cdcavell/RCDS/issues/315) are unchanged |

## Closing review of parent issue #372

**Date:** 2026-12-26. **Planning only; not independently reviewed.** The maintainer asked for work on #372 together with #376. This section checks the parent issue against this record. It adds no definition, argument, source or computation. Where [Phase E](#final-disposition-by-the-maintainer) says that #376 and #372 are still open and that no decision on closing #372 was given, this section is the later state.

### Answers to the question

| Question of #372 | In the linear class $\mathcal A$ | In the one finite example |
| --- | --- | --- |
| Equal readings: can the same rule tell the successors apart? | Exactly when $d\in K\setminus L$ (UL1). No example recorded | Yes: $S_2,S_4$ (UF2) |
| Can a visible difference disappear? | Exactly when $d\in L\setminus K$ (UL1). No example recorded | Not on three elements; yes from four on (UF2, UF3) |
| If it does, did the successors coincide? | They coincide when $d\in\ker F$. Otherwise the reading hides a difference | Never. The difference is always hidden (UF1) |
| Does gaining a distinction for one pair force a loss for another? | Yes (UL3) | No on three elements (UF2) |

The linear answers are textbook consequences, and the finite ones are short local arguments. None is an accepted finding.

### Phases and their dispositions

| Phase | Final disposition | Evidence |
| --- | --- | --- |
| Phase A, #373 | Completed | [Definitions](#definitions), [four cases](#the-four-cases); PR #378 |
| Phase B, #374 | Completed with C0 | [Audit](#phase-b-prior-work-audit-and-selection-gate-issue-374), [decision](#maintainer-decision-c0-for-the-rcds-006-expansion-issue-374); PR #379 |
| Phase C, #375 | Closed as inapplicable, never started | C0 left no target. No linear example with distinct inputs is recorded |
| Phase D, #376 | Completed: partial analogy | [Phase D](#phase-d-one-rcds-013-example-under-the-fixed-reading-question-issue-376) |
| Phase E, #377 | Completed | [Phase E](#phase-e-evidence-reconciliation-and-final-disposition-issue-377); PR #379 |

### Conditions of #372

*Met* means that the record contains what was asked. It does not mean that an argument has been independently checked.

| Condition | Result | Evidence and limits |
| --- | --- | --- |
| Start with D1 to D5 and keep the reproduction and its review separate | **Met** | UD1 to UD6. The RCDS-006 record and its review packet have no change between 1e47dd2 and this phase. [#89](https://github.com/cdcavell/RCDS/issues/89) is open with its original scope |
| Compare with #324, including its paired readings, before selecting a target | **Met** | [Phase A](#rcds-013-phase-e5-324) and [Phase B](#repository-records-checked-first). No target was selected |
| C0 for the RCDS-013 expansion stands | **Met** | Not reopened. #315 is open and unchanged |
| Work in the order #373 to #377 | **Met, with a deviation** | At the maintainer's instruction #377 was done before #376. This review adds the result of #376 to that reconciliation |
| Definitions, source and duplication audit, conditional mathematics, comparison, decision | **Met** | The conditional mathematical work was not done, because its condition, a selected target, was not fulfilled |
| Each phase stops for the maintainer's direction | **Met** | Each phase names its instruction |
| No physical time, awareness or observer | **Met** | Stated in Phases A and E. “Earlier” and “later” are positions before and after one map |
| Close with links to the evidence and dispositions for unstarted phases | **Met** | The tables above; #375 is the only unstarted phase |

### What stays open after closing

No open issue tracks these items once #372 is closed. This record is where they are kept.

- **Independent review.** US1 to US5, UL1 to UL4 and UF1 to UF4 have had none. No separate review is recommended, since the arguments are short and #89 has priority.
- **Sources.** The originals behind UR3, UR5, UR6 and UR7 were not opened. No source was sought for the finite example.
- **Not examined.** Linear examples with distinct inputs, updates that are only partly defined in the linear setting, observations with a tolerance, a second observation rule, and a systematic comparison of other RCDS-013 rules or summaries. The [selection note](#selection) records an exploratory CD calculation. Only RD with the covering-pair count was selected for the correspondence.

**Recommendation.** Close #372 at C0. The question is answered in outline: by textbook linear algebra in the linear class, and by one example that marks where the linear answer stops. The items above do not call for a further phase.

**Maintainer decision, taken by merging.** This paragraph was written before the merge and takes effect only when the maintainer merges [PR #380](https://github.com/cdcavell/RCDS/pull/380), which adds this section. By that merge the maintainer accepts partial analogy as the outcome of Phase D and closes #376 and #372. C0 remains the target-selection disposition for both expansions. Before the merge, the text above is a recommendation only.

**Effect of closing.** Closing establishes no mathematical result, selects no target and activates nothing. RCDS-006 stays Active under #89, and RCDS-013 stays Planned under Revise/defer. No research code, laboratory, preprint, site card, release or outreach follows.

## Revision and attribution

2026-12-26 — Phase A drafted with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request under #373, whose text OpenAI Codex drafted at the maintainer's request. The arguments were worked by hand and no computation was run. This is not independent human review.

2026-12-26 — A review of PR 378 prepared with Meta AI and posted by the maintainer asked for corrections, which Claude checked against #373 and the pinned files and applied. Occurrence claims are limited to distinct inputs, because equal inputs force UC1. Recovery statements name their setting, UD2 states its codomains, and the provenance of the comparisons is explicit. Two points differ from the review: RH2 is labeled as a Phase E3 item, and the kernel formulation is left to #374 instead of being argued. No statement US1 to US5, scope boundary or status was changed beyond this wording. This is not independent human review.

2026-12-26 — OpenAI Codex (AI) reviewed PR #378 and corrected the composite-map wording, the distinction between constant and injective updates, the inputs supplied to the analyst and the comparison with E5 Q4. This supersedes the earlier wording and withdraws the zero-update example from Phase A to keep distinct-input cases with #375. No change to US1–US5 or review scope.

2026-12-26 — Phase B drafted with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request under #374, whose text OpenAI Codex drafted at the maintainer's request. Sources were read as marked in the register, the arguments were worked by hand and no computation was run. No text of Phase A was changed. This is not independent human review.

2026-12-26 — The maintainer's choice of C0 was recorded with AI assistance (Anthropic Claude, Claude Code). The audit and the recommendation were not changed. This is not independent human review.

2026-12-26 — The maintainer's dispositions of #374 to #377 were recorded and Phase E was drafted with AI assistance (Anthropic Claude, Claude Code). Part of the source locators were read a second time, and the register entries for UR1 and UR4 were updated to match. This is neither the maintainer's verification nor independent human review.

2026-12-26 — An AI review of PR 379 posted by the maintainer asked for precision and provenance corrections. Claude checked them against the sources and applied them. UL2 names the maps, UL4 gives its last step, and UL3 no longer cites Exercise 23. Two Phase E statements without a recorded witness were narrowed. The audit's coverage, the roles of UR3 and UR6, and what follows from the locator check are stated. UR1 now links the author-distributed copy, and the journal data of UR5, which had pointed to the erratum, are those of the article. No statement UL1 to UL4, classification, recommendation or decision changed. This is neither the maintainer's locator verification nor independent human review.

2026-12-26 — Meta AI, at the maintainer's request, checked the locators of UR1 to UR7, and the maintainer posted the results. Claude recorded them and checked each remark against the source. UR3 kept its section label after a proposed change was withdrawn, the matrices that UR2 and UR3 call $F$ and $L$ were renamed in the summaries, the UR6 remark was narrowed, and item numbers, hypotheses and printed pages were added. **Correction:** earlier commits of PR 379 called these checks the maintainer's own confirmation and removed the condition on C0. That was wrong. The provenance is corrected and the condition is restored.

2026-12-26 — A second Meta AI review of PR 379, posted by the maintainer, asked for that correction and for precision fixes. Applied: the domain of the decoder in UL2, the hypotheses of UR5, the scope of “no unverified candidate”, “after one update” in Phase E, the persistent record for UR7 and the closing state of each issue. Its points on the UR5 journal data, UL3 and the UR1 link had been met already. No classification, recommendation or decision changed. This is not independent human review.

2026-12-26 — The maintainer accepted the Meta AI locator check as enough to finalize C0. The condition was removed with AI assistance (Anthropic Claude, Claude Code). The acceptance concerns locations only. It is not a review of the arguments and not independent human review.

2026-12-26 — OpenAI Codex (AI) reviewed PR #379. This supersedes the earlier wording about the zero-dimensional case, cumulative readings and partial steps. Containment of the attainable readings suffices for the finite counting argument. No comparison under #376 was performed. The C0 decision is unchanged.

2026-12-26 — Phase D (#376) and the closing review of #372 drafted with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request. Both issue texts were drafted by OpenAI Codex at the maintainer's request. Added UF1 to UF4, two update notes at the top and this entry. The arguments were worked by hand, and a throwaway program was run as a drafting check. No earlier section, statement, classification or decision was changed. This is not independent human review.

2026-12-26 — OpenAI Codex (AI) reviewed PR #380. This clarification supersedes the unqualified recovery targets, pair counts and description of unexplored alternatives in the draft. It distinguishes labeled results from isomorphism types and records the scope of the CD check. The UF statements and C0 dispositions are unchanged. This is not independent human review.

2026-12-26 — A review of PR 380 posted by the maintainer, whose author is not stated, asked for changes to decision wording, the drafting check and precision. Claude checked each point and applied them. The maintainer's decision is stated as taking effect on merge. The program's counts were removed, the enumeration of $D_p$ is written out, the E6 locator and further falsifiers were added, and the top notes now cover the finite example. UF1 to UF4 and C0 are unchanged in substance. This is not independent human review.

**Review status:** source locators UR1 to UR7 checked by an AI reviewer and accepted by the maintainer; arguments not yet reviewed by the maintainer; not independently reviewed.
