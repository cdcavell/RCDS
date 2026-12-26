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

**What stays unchanged.** The RCDS-006 record, its [review packet](rcds-006-review-packet.md), P1–P3 and review [#89](https://github.com/cdcavell/RCDS/issues/89) with its original scope. RCDS-006 stays Active and open for independent review. C0 for the RCDS-013 expansion stands.

**Labels.** Phases A to E are issues #373 to #377. They are not the review scopes A–D of #89. New labels are UD (definitions), UC (cases), US (local statements) and UA (access settings). D1–D5 and P1–P3 are those of the RCDS-006 record. RCDS-013 items are cited as 013-D7 and so on. IR1 and Q4 are Phase E5 labels, RH2 is a Phase E3 label quoted in Phase E5, and X6 is a Phase 0E label.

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

## Revision and attribution

2026-12-26 — Phase A drafted with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request under #373, whose text OpenAI Codex drafted at the maintainer's request. The arguments were worked by hand and no computation was run. This is not independent human review.

2026-12-26 — A review of PR 378 prepared with Meta AI and posted by the maintainer asked for corrections, which Claude checked against #373 and the pinned files and applied. Occurrence claims are limited to distinct inputs, because equal inputs force UC1. Recovery statements name their setting, UD2 states its codomains, and the provenance of the comparisons is explicit. Two points differ from the review: RH2 is labeled as a Phase E3 item, and the kernel formulation is left to #374 instead of being argued. No statement US1 to US5, scope boundary or status was changed beyond this wording. This is not independent human review.

2026-12-26 — OpenAI Codex (AI) reviewed PR #378 and corrected the composite-map wording, the distinction between constant and injective updates, the inputs supplied to the analyst and the comparison with E5 Q4. This supersedes the earlier wording and withdraws the zero-update example from Phase A to keep distinct-input cases with #375. No change to US1–US5 or review scope.

**Review status:** not yet reviewed by the maintainer; not independently reviewed.
