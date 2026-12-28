# RCDS-014 — Overlap check and review priority

This Phase 0A note compares the proposed RCDS-014 lemma with earlier RCDS work and checks existing independent reviews. Planning only.

Dated 2026-12-28, for [#439](https://github.com/cdcavell/RCDS/issues/439) under parent [#438](https://github.com/cdcavell/RCDS/issues/438). **Lifecycle:** proposed in #438 only. RCDS-014 is not in the register, and this note adds no register, research-status, navigation or homepage entry. **Review:** not independently reviewed. Nothing is selected or activated.

**Closed out on merge of [PR #447](https://github.com/cdcavell/RCDS/pull/447).** The maintainer approved C0 on 2026-12-28; see the [closeout](#closeout-c0-no-suitable-bounded-target-issue-445). The text between this line and that section is the Phase 0A note as merged and is kept as history.

**Recommendation: stop here with C0, no suitable bounded target.** The proposed lemma L adds one count to what earlier phases already argue, and the count supplies no material reason to pursue this bounded target. C0 covers only the unrestricted lemma and specimen stated below. The decision is the maintainer's.

**Lemma L, as screened.** Let $H$ be a nonempty finite set of histories, with a reading $B:H\to Y$ and a target $T:H\to Z$. Consider auxiliary maps $E:H\to A$ into a finite alphabet for which some decoder $D$ gives $T=D\circ(B,E)$. The least possible size of $A$ is $m=\max_b\lvert T(B^{-1}(b))\rvert$ over the attained readings $b$: the largest number of target values sharing one reading.

**Specimen.** A history is a strict partial order on three elements together with the order left after deleting no pair or one covering pair, without closure (rule RD). $B$ is the final cover count and $T$ is the isomorphism type of the start.

**Not screened.** $E$ may be any function of the history. As in #438, nothing requires it to be computable, natural, accessible from within or available from the final order. A restricted $E$ may need more values or may not exist.

## Overlap

| Part of #438 | Already recorded |
| --- | --- |
| Recovery needs exactly the separation of target values that share a reading; $E=f(B)$ adds no separation beyond $B$ | [RCDS-012 Phase 0C](rcds-012-preliminary-definitions.md#what-an-extra-datum-is), Criterion (L) and consequence 1. That label is unrelated to lemma L |
| An unrestricted $E$ may use the history and target, so sufficiency alone does not show accessible recovery. An optimal $E$ need not encode $T$ by itself; $(B,E)$ jointly determines $T$ | The same section, consequence 2, and [control X6](rcds-012-preliminary-definitions.md#control-matrix). [RCDS-013 Phase 0A](rcds-013-preliminary-definitions.md#revised-bounded-target) says that asking for the least datum without restriction “only returns the answer” |
| Which starts fit a final reading after deletions | [RCDS-013 Phase E5](rcds-013-expansion-preliminary-definitions.md#five-questions-and-how-they-are-related), question Q4. It promises at least one step and allows several; #438 allows at most one |
| The specimen: three elements, deletion rule RD, cover count | [RCDS-006 Phase D](rcds-006-expansion-preliminary-definitions.md#the-four-readings-by-hand) tabulates the counts before and after for all five labeled starts in which $(a,b)$ is a covering pair, the only starts that admit its deletion |

P2 of the [RCDS-006 reproduction](investigations/RCDS-006.md#p2-finite-reduction-preserving-the-common-kernel) (#82) shows that some subfamily of at most $\dim V-\dim K$ linear observations keeps the common kernel $K$. That is an upper bound on a number of observations, not the number of values one extra datum must take. It does not contain L.

**One distinction.** The passages above do not state $m$. This is a statement about those passages, not a claim of novelty. L appears to be a special case of the zero-error side-information problem of Witsenhausen, “The zero-error side information problem and chromatic numbers (Corresp.)”, *IEEE Transactions on Information Theory* 22(5), 1976, pp. 592–593. There the least number of codewords is the chromatic number of a graph that joins source values the decoder could confuse. Take the attained pairs $(B,T)$ as source values. The encoder sees the pair and the decoder has $B$, so recovering the pair is the same as recovering $T$. Two pairs are confusable exactly when they share a reading and differ in the target. The graph is a disjoint union of complete graphs, one per reading, and its chromatic number is $m$. So an optimal $E$ can depend on $(B,T)$ alone, although L allows the full history.

**What was checked.** The pages match the [Crossref record](https://doi.org/10.1109/TIT.1976.1055607). The result is described here from a later paper, Tripathy and Ramamoorthy, “Zero-error Function Computation on a Directed Acyclic Network”, [arXiv:1805.03730v1](https://arxiv.org/abs/1805.03730v1), §I, p. 1. Witsenhausen's paper was not opened, so no bibliography entry is added. This was one lookup, not a literature survey or the attribution gate of #442.

**Why it is not material.** Over one reading $b$, a sufficient $E$ needs distinct values for distinct target values. Numbering the targets separately over each attained $b$, with one common alphabet, attains the largest such count. This is a worst-case alphabet size, not an entropy or a creation of information. It is a planning argument **derived from local definitions**, not a selected reproduction.

For the specimen, renaming takes any deleted pair to $(a,b)$ and preserves the start type and the final cover count. Each genuine deletion therefore matches some row of the Phase D table, not always the same one. Adding the zero-step histories of all five types gives:

| Final cover count | Possible start types | Number |
| --- | --- | --- |
| 0 | Empty, one pair | 2 |
| 1 | One pair, common minimum, common maximum | 3 |
| 2 | Common minimum, common maximum, total | 3 |

So $m=3$ under the unrestricted auxiliary-map assumption. Every final cover count is ambiguous; the maximum of three start types occurs at counts 1 and 2. This local count supports the C0 recommendation; it combines the Phase D table with the zero-step histories and is not a separate execution of #441.

## Review status and priority

Checked on GitHub on 2026-12-28. Privately submitted reports would not be visible there.

| Issue | State | Independent human review found |
| --- | --- | --- |
| [#89](https://github.com/cdcavell/RCDS/issues/89), RCDS-006 | Open; three preparation comments | None. The [record](investigations/RCDS-006.md#review-status) lists only AI-assisted and maintainer checks |
| [#315](https://github.com/cdcavell/RCDS/issues/315), RCDS-013 Phases 0A–0H | Open; no comments | None |
| [#207](https://github.com/cdcavell/RCDS/issues/207), coordination | Open; no comments | Not a review itself. It coordinates these two and eleven other gates, all still open; their review evidence was not examined here |

Independent review should come before optional RCDS-014 work. Among the two routes checked here, which #438 names, the first choice is P2 of #89, the packet's suggested starting point. The alternative is the [Phase 0D](rcds-013-preliminary-definitions.md#recovery-propositions) part of #315: M2, and in M4 the implication from source-type recovery to cover-pair symmetry. This sets no order among the other gates. Missing review is not evidence against either argument. No review scope changes here.

## Next step

If the maintainer agrees, go to the closeout [#445](https://github.com/cdcavell/RCDS/issues/445) on separate instruction and leave #440 to #444 unstarted. C0 answers only whether this bounded target is suitable; it does not settle the lifecycle, as [RCDS-012](rcds-012-preliminary-definitions.md#maintainer-decision-c0-no-suitable-bounded-target-issue-286) shows by staying Planned after C0. The closeout should therefore also record the maintainer's choice between two outcomes:

- **Retire unregistered.** RCDS-014 ends with this note.
- **Retain as Planned under Revise/defer.** This needs a register entry and suits a material open question, definition or source gap.

This note identifies no such gap, so it suggests the first. C0 would not show that recovery is impossible, or that L is false or new.

Prepared with AI assistance (Anthropic Claude), with clarification and review by OpenAI ChatGPT and review comments prepared with Grok and Meta AI, at the maintainer's request. None of this is independent human review.

## Closeout: C0, no suitable bounded target (issue #445)

**Decision date:** 2026-12-28 (C0). **Lifecycle on acceptance of this closeout:** retired unregistered. **Review:** not independently reviewed. **Work done:** Phase 0A and this closeout only.

Christopher D. Cavell approved the **C0** disposition after [PR #446](https://github.com/cdcavell/RCDS/pull/446) merged at commit [d53ccae](https://github.com/cdcavell/RCDS/commit/d53ccae77b60dacd9d82209e60775f59db5b5a06), and gave the instruction to “close out RCDS-014” under [#445](https://github.com/cdcavell/RCDS/issues/445). C0 was approved in those terms. The lifecycle outcome was not named: “retired unregistered” is the reading of “close out” drafted here, following the suggestion under [Next step](#next-step). Retirement without registration is a distinct lifecycle decision; merging PR #447 accepts it as well as recording C0. If the maintainer instead wants RCDS-014 retained as Planned under Revise/defer, this entry is to be amended before merge. Until then, the C0 disposition stands and the lifecycle remains proposed/unregistered.

**In plain language.** The question was how much extra information is needed to recover a fact about a starting structure from an incomplete reading of the final one. The extra information must distinguish different answers sharing the same reading. If we may assign an auxiliary value using the full history, the smallest possible number of distinct auxiliary values is the largest number of answers sharing one reading. In the three-element example that number is three. This is a worst-case alphabet size, not an entropy, and it does not establish that the final order provides the auxiliary information. This is a short count on top of what RCDS had already recorded, so there is no reason to pursue it as a separate target.

### What the stop rests on

| Item | State | Classification |
| --- | --- | --- |
| Model and target | Strict partial orders on three elements, zero or one deletion of a covering pair without closure; $B$ is the final cover count and $T$ the isomorphism type of the start. As stated in #438 and screened above; #440 did not verify or freeze it | Local definitions |
| Ambiguity | Final cover count 1 fits three start types: one pair with nothing deleted, or a common minimum or common maximum with one pair deleted. Count 2 also fits three: a common minimum or common maximum with nothing deleted, or a total order with or without a deletion. Count 0 fits two: the empty order, or one pair with that pair deleted. So $B$ alone does not recover $T$, and the maximum of three is reached at counts 1 and 2 | Hand count, derived from local definitions |
| Additional data | An unrestricted $E$ with three values suffices and two do not. One such $E$ numbers the possible start types separately within each count: $(B,E)$ jointly identifies the start type. It supplies the missing distinction relative to $B$ instead of finding it in the final order. Whether an $E$ determined by an explicitly specified final-state or internal access rule could do the same was not examined | Derived from local definitions |
| Lemma L | Supported above by a short planning argument for finite histories and unrestricted $E$. Not written up as a formal proof, not a selected reproduction and not independently reviewed | Derived from local definitions |
| Value beyond earlier work | The separation criterion is already in [RCDS-012 Phase 0C](rcds-012-preliminary-definitions.md#what-an-extra-datum-is) (#283). [RCDS-013 Phase E5](rcds-013-expansion-preliminary-definitions.md#five-questions-and-how-they-are-related) (#324) and [RCDS-006 Phase D](rcds-006-expansion-preliminary-definitions.md#the-four-readings-by-hand) (#376) cover the related readings and deletions. Only the count $m$ is added, and it is judged not material | Planning judgment |
| Sources | The source audit of #442 was **not performed**. The limited Phase 0A lookup above checked Witsenhausen (1976) publication metadata and a later paper describing the result, not the original paper. This is a possible attribution lead, not a checked primary-source reproduction or a completed source audit. No originality is claimed | Source gap, left open |

The useful negative evidence is the ambiguity in this one model. C0 is separate: it is an administrative decision that no bounded target is selected. It does not show that recovery is impossible in general, that L is false or new, or that no restricted version is worth studying.

### Phases

| Issue | Outcome | Reason |
| --- | --- | --- |
| [#439](https://github.com/cdcavell/RCDS/issues/439), 0A | Completed | Merged in PR #446 |
| [#440](https://github.com/cdcavell/RCDS/issues/440), 0B | Unstarted | Early stop at 0A |
| [#441](https://github.com/cdcavell/RCDS/issues/441), 0C | Unstarted | Early stop at 0A. The count above supports the recommendation and does not execute this phase |
| [#442](https://github.com/cdcavell/RCDS/issues/442), 0D | Unstarted | Needed a specific material basis after #441; none was identified |
| [#443](https://github.com/cdcavell/RCDS/issues/443), 0E | Inapplicable | Needed selection in #442 and a separate activation |
| [#444](https://github.com/cdcavell/RCDS/issues/444), 0F | Inapplicable | No computation is needed for five finite types, and no code was authorized |
| [#445](https://github.com/cdcavell/RCDS/issues/445), 0G | Completed by this entry on merge | Maintainer instruction |

**Issue disposition after merge.** Merging PR #447 closes #445 as completed. The other issues are then to be closed separately, each with a link to this closeout: #440 to #442 as not planned (unstarted after the early stop), #443 and #444 as not planned (inapplicable), and parent [#438](https://github.com/cdcavell/RCDS/issues/438) as completed.

### What stays the same

Under the proposed retirement on acceptance, RCDS-014 gets no register entry, investigation record, preprint section, laboratory page or review gate. Earlier RCDS results and dispositions are unchanged. As checked on 2026-12-28, #89 and #315 remain open with no independent human review found in the public records checked; #207 remains open as the coordination issue, not itself an independent review. No other review evidence was examined in this closeout. Their scopes and the priority given above are unchanged. No further RCDS-014 work is recommended. A later question about an $E$ determined by an explicitly specified final-state or internal access rule would need its own proposal and a separate maintainer decision. It would also need the source audit that #442 left undone before any reproduction or originality claim.

This closeout was prepared with AI assistance (Anthropic Claude), with clarification and review by OpenAI ChatGPT and review comments prepared with Microsoft Copilot and Meta AI, at the maintainer's request. None of this is independent human review.
