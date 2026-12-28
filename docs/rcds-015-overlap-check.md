# RCDS-015 — Overlap check and frozen single-card model

Phase 0A, 2026-12-28, for [#449](https://github.com/cdcavell/RCDS/issues/449) under [#448](https://github.com/cdcavell/RCDS/issues/448). **Proposed, unregistered, planning only; not independently reviewed.** Freezing a candidate for screening is not selecting or activating a research target.

**Closed out on merge of [PR #454](https://github.com/cdcavell/RCDS/pull/454).** The maintainer accepted C0 on 2026-12-28; see the [closeout](#closeout-c0-no-suitable-bounded-target-issue-452). The text between this line and that section is the Phase 0A note as merged and is kept as history, including its original recommendation.

**Recommendation: C0 (no suitable bounded target), subject to maintainer decision.** The candidate is well typed and has a positive answer, but that answer follows directly from degree bookkeeping under the supplied assumptions. It is a useful example of constrained local recovery, not a material remaining research question in this frozen model.

## Overlap

| Earlier record | Difference from L15 (stated under [Frozen model](#frozen-model-and-input-ledger)) |
| --- | --- |
| [RCDS-002, G4](investigations/RCDS-002.md#g4-terminality-theorem-21) and [G5 controls](investigations/RCDS-002.md#g5-controls) | The terminality argument and reversible fixed-point controls are not recovery from a proper induced subgraph. |
| [RCDS-003, P5](investigations/RCDS-003.md#p5-the-cantor-pairing-fixed-point-on-the-natural-numbers) and [P6](investigations/RCDS-003.md#p6-no-canonical-fixed-point-under-definition-43) | Pairing fixed points and the absence of a canonical fixed point under the stated definition do not assert that each proper part recovers its whole. |
| [RCDS-005, P3](investigations/RCDS-005.md#p3-inverse-identities), [P6](investigations/RCDS-005.md#p6-observation-comparison) (maps defined in D4 under [Definitions and assumptions](investigations/RCDS-005.md#definitions-and-assumptions)) | The combined even/odd inverse and mutual recovery of the observation families do not give recovery from each single projection independently. |
| [RCDS-006, P1](investigations/RCDS-006.md#p1-product-linearity-and-joint-injectivity) and [P3](investigations/RCDS-006.md#p3-individually-non-injective-observations-may-jointly-separate) | Joint injectivity can separate what individual readings cannot. L15 asks for each designated card to suffice independently. |
| [RCDS-011, Phase 1](rcds-011-preliminary-definitions.md#decision-on-the-meaning-of-from-within), [Phase 2](rcds-011-preliminary-definitions.md#individual-joint-and-full-information), [Phase 3](rcds-011-preliminary-definitions.md#restricted-full-and-additional-information-controls) | The pointed reading is not a represented reading or a self-inclusive model. Complete-view collisions and the prism versus $K_{3,3}$ control concern the stated observation rule, not the adjacency of a whole vertex-deleted induced subgraph. |
| [RCDS-014 closeout](rcds-014-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-445) | The unrestricted auxiliary datum may encode distinctions missing in a reading. L15 supplies no per-instance auxiliary datum; the fixed class and deletion promise constrain the possible extensions of the card. |

The rows are the records that #449 names for this check. RCDS-012, RCDS-013 and the RCDS-006 expansion were not separately checked here, so no conclusion about overlap with them is drawn. The first four records are provisional reproductions; RCDS-011 is planning work and RCDS-014 was retired unregistered with C0. These links identify relevant local passages, not verified priority or independent validation. No direct duplicate of L15 was identified in these passages. The material difference in the question does not by itself establish a material contribution.

## Frozen model and input ledger

Let $\mathcal G$ contain all finite connected simple undirected regular graphs $G$ on $3\leq n\leq6$ vertices, allowing every possible degree. Read $\mathcal G$ through representatives, for example graphs with vertex set $\{1,\ldots,n\}$; only isomorphism types enter L15. For each vertex $v$, the designated proper induced part is $H_v=G[V(G)\setminus\{v\}]$. Both whole and card types use ordinary unmarked graph isomorphism, with no inherited labels, distinguished vertices or ordering. Let $\mathcal H$ be the isomorphism types of all attained cards.

**L15 (candidate, frozen exactly as in #448):** there exists one decoder $R:\mathcal H\to\mathcal G/\cong$ such that $R([H_v])=[G]$ for every $G\in\mathcal G$ and every $v\in V(G)$.

| Available | Not available |
| --- | --- |
| Fixed family (including connectedness, simplicity, regularity and order bound); exactly one vertex has been deleted | Actual whole degree as an input (the decoder derives it from the card), missing adjacency, identities of original or omitted vertices, full graph type or target tag |
| One unmarked induced card: its vertex count and adjacency, and degrees or other isomorphism-invariant functions derived from them | Other cards, aggregation, root, index, history, event record or per-instance metadata |
| Original order $n=\lvert V(H_v)\rvert+1$, inferred using the supplied one-deletion guarantee | Any independently supplied instance-specific size parameter |

This is a literal induced subgraph furnished to a mathematical decoder. It is neither a physical observer nor an internally stored measurement report. It does not implement the stronger self-inclusive model excluded by RCDS-011. Only designated vertex-deleted parts are in scope, not all proper subgraphs, recursion or repeated deletion.

## Typing check and contribution risk

Write $d$ for the regular degree of the unknown whole. In its card, every remaining vertex has degree $d-1$ if it was adjacent to the omitted vertex and $d$ otherwise.

- If the card is complete, all retained vertices have the same degree. Regularity therefore forces either all or none to be adjacent to the omitted vertex. None is impossible: the omitted vertex would have degree 0, while each of the $n-1\geq2$ retained vertices has degree $n-2\geq1$, so the whole would not be regular. The decoder adds a vertex adjacent to every retained vertex, giving the complete whole.
- Otherwise the card is not complete. If the omitted vertex were adjacent to every retained vertex, its degree would be $n-1$; by regularity every vertex would have degree $n-1$, so the whole and the card would be complete. Hence the omitted vertex has a retained nonneighbor, and the maximum degree in the card is $d$. The decoder adds one vertex adjacent to precisely the vertices whose card degree is one below this maximum; all other adjacencies are kept.

These branches use only the card and the shared assumptions. Neither uses connectedness, which stays part of the frozen family but is not what makes recovery work; simplicity, regularity, the lower bound $n\geq3$ and the one-deletion guarantee are. Simplicity is what makes each adjacency to the omitted vertex lower a retained degree by exactly one and caps degrees at $n-1$. The bound $n\leq6$ is likewise unused: the same argument applies for every $n\geq3$. A card isomorphism preserves degrees and completeness, and extends to an isomorphism of the reconstructed graphs by matching the two new vertices. Hence equal card types have a common reconstruction, and the rule is a single well-defined decoder on attained types. In each branch the reconstruction is isomorphic to the original whole, so it lies in the frozen family. No labels or copied answer are needed.

The target is nonconstant even with order and degree fixed: the triangular prism and $K_{3,3}$ are both connected cubic graphs on six vertices, but only the prism has triangles. Removing any vertex of the prism retains the opposite triangle; removing any vertex of $K_{3,3}$ gives the triangle-free $K_{2,3}$. Thus the available adjacency distinguishes these whole types; order and degree alone do not. Regularity is consequential: without it the three-vertex path would be admitted, and deleting a leaf from that path or any vertex from the triangle, which is in the family, yields the same single edge.

This is a local definition-based planning argument, not a selected reproduction or the full hand-check of #450. It answers the narrow candidate positively without identifying original vertex identities, a rooted whole, a universal fixed point, a history or a recursive process. Recovery is conditional on the family and exact deletion guarantee; it is not unconditional self-knowledge. The completion uses no new information beyond that input.

Single-card reconstruction of a regular graph is likely standard graph-reconstruction material; this is an expectation, not a checked attribution. No external source audit has been performed, no novelty or priority is asserted, and no formal proof obligations have been opened. Within the frozen family the rule already determines the entire answer; a larger enumeration or separate proof programme would add no identified material question. This is why C0 is recommended, not because recovery fails.

## Review priority and next step

Public GitHub status checked 2026-12-28 (private reports are not visible):

| Issue | Public status |
| --- | --- |
| [#89](https://github.com/cdcavell/RCDS/issues/89), RCDS-006 | Open; three comments about scope and review preparation, no independent human report found. |
| [#315](https://github.com/cdcavell/RCDS/issues/315), RCDS-013 Phases 0A–0H | Open; no comments or independent human report found. |
| [#207](https://github.com/cdcavell/RCDS/issues/207), coordination | Open; no comments. Coordinates these review gates; not itself an independent review. |

Prioritize existing independent review, particularly P2 of #89 or Phase 0D of #315, ahead of optional RCDS-015 work. No outreach, scope change or new review gate is authorized.

Recommend proceeding directly to [#452](https://github.com/cdcavell/RCDS/issues/452) on separate instruction if the maintainer accepts C0; #450 and #451 remain unstarted. C0 and retirement without registration are distinct decisions. Neither is enacted by this note. No authoritative record, site, preprint, laboratory, register, research status, code, or previous investigation disposition is changed.

Prepared with OpenAI ChatGPT assistance at the maintainer's request. Reviewed and adjusted with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request in [PR #453](https://github.com/cdcavell/RCDS/pull/453): the complete-card step now rests on regularity, connectedness is recorded as unused, the path and triangle control is worded precisely, and the D4 link now also resolves on the site. After an AI-assisted review by Microsoft Copilot, posted on the same PR, the ledger formula was fixed so its table row renders, the unused order bound was recorded, and the attribution caveat was strengthened. After a further AI-assisted review by Meta AI, the non-complete branch now states its regularity step, simplicity is named as used, and the representatives and the scope of the overlap check are stated. An AI-assisted review by Grok (xAI) requested no changes. This is not independent human review.

## Closeout: C0, no suitable bounded target (issue #452)

**Decision date:** 2026-12-28. **Disposition:** C0, accepted by Christopher D. Cavell. **Lifecycle on acceptance of this closeout:** retired unregistered. **Review:** not independently reviewed. **Work done:** Phase 0A and this closeout only.

The maintainer explicitly accepted C0 and instructed work on [#452](https://github.com/cdcavell/RCDS/issues/452) and parent [#448](https://github.com/cdcavell/RCDS/issues/448), asking to close out RCDS-015 after successful build and testing. The evidence is the Phase 0A note in [PR #453](https://github.com/cdcavell/RCDS/pull/453), reviewed and corrected through commit [`2c1db52`](https://github.com/cdcavell/RCDS/commit/2c1db52a802a8fea1e88dfd4eefe69af141848dd). PR #453 merged on 2026-12-28 in [`114797d`](https://github.com/cdcavell/RCDS/commit/114797d2728084fa7505f4e8a4e34e4644e2104b), whose tree matches the reviewed head. As with the [RCDS-014 closeout](rcds-014-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-445), “retired unregistered” is the reading of the instruction to close out the investigation drafted here, not a consequence of C0. Merging [PR #454](https://github.com/cdcavell/RCDS/pull/454) accepts that separate lifecycle decision as well as recording C0. If the maintainer instead wants the proposal retained, this entry is to be amended before merge; until the merge, RCDS-015 remains proposed and unregistered.

**In plain language.** Yes, in the one frozen model, each designated part determines the whole's unmarked graph type. The part preserves the connections among all surviving vertices. If the card is complete, the whole must be complete. Otherwise the card's largest degree gives the regular degree of the whole, and the vertices missing one connection identify the neighbors of the missing vertex. Adding that vertex and exactly those connections restores the whole up to isomorphism. The reader knows the common regular-graph class and that exactly one vertex is missing; the latter also determines the original order from the card's size. No instance-specific external answer is supplied.

### What the stop rests on

| Item | State | Classification |
| --- | --- | --- |
| Frozen candidate L15 | One connected simple undirected regular-graph family on 3–6 vertices, one unmarked vertex-deleted induced card, one whole-isomorphism-type target, one decoder across the family. See [frozen model and input ledger](#frozen-model-and-input-ledger). | Local definitions |
| Recovery | The complete-card and degree-deficit branches in the [typing check](#typing-check-and-contribution-risk) establish the positive answer as a local planning argument. Isomorphisms of cards extend to the reconstructed graph. Simplicity, regularity, the lower order bound and the exact single-deletion promise are used; connectedness and the upper order bound are retained but unused by the argument. | Derived from local definitions; not a selected reproduction or formal proof obligation |
| Nonconstant target and weakened-assumption control | The triangular prism and $K_{3,3}$ have the same order and degree but distinct card types (the prism retains a triangle); without regularity, the three-vertex path and triangle can give the same edge card. These are the Phase 0A controls, not execution of #450 or an exhaustive check of its controls. | Hand illustrations derived from local definitions |
| Limit | The decoder recovers a type, not original identities, the original omitted vertex identity, a rooted whole, history or time. Arbitrary smaller parts, repeated deletions, internally represented observers and recursive self-definition are outside the model. The conditional recovery does not settle the stronger motivational question or establish anything physical. | Scope limitation |
| Contribution and sources | The elementary rule leaves no identified material reproduction question in this bounded model. Standard graph reconstruction is an attribution risk, not an established citation. No external source search or audit was performed; #451 is unstarted, and no priority, novelty or source attribution is claimed. | Planning judgment; attribution unresolved |

C0 is an administrative no-fit decision: it selects no target for reproduction or activation. It is not an impossibility theorem, a refutation of L15, or a claim that no stronger or different question could merit study. The positive example illustrates how a relational part can suffice given declared structural constraints, not how the whole or those constraints originate.

### Phase and parent disposition

| Issue | Outcome | Reason |
| --- | --- | --- |
| [#449](https://github.com/cdcavell/RCDS/issues/449), 0A | Completed; PR #453 merged | Bounded overlap, input ledger and positive typing check |
| [#450](https://github.com/cdcavell/RCDS/issues/450), 0B | Unstarted; close as not planned | Approved early stop at 0A |
| [#451](https://github.com/cdcavell/RCDS/issues/451), 0C | Unstarted; close as not planned | No identified material attribution/reproduction question survives; source audit skipped |
| [#452](https://github.com/cdcavell/RCDS/issues/452), 0D | Completed by this entry on acceptance on `main` | Explicit maintainer instruction |
| [#448](https://github.com/cdcavell/RCDS/issues/448), parent | Completed on acceptance on `main` | Bounded planning acceptance met through the permitted early stop |

**Issue disposition after merge.** Merging PR #454 closes #448 and #452 as completed. #450 and #451 are then to be closed separately as not planned, each with a link to this closeout. No formal activation, new proof obligations, register or investigation record, site navigation, preprint, laboratory, implementation, release, publication or independent-review gate is authorized. No further RCDS-015 work is planned.

### Review priority and unchanged scope

Public status was rechecked on 2026-12-28: [#89](https://github.com/cdcavell/RCDS/issues/89) remains open with three preparation comments, [#315](https://github.com/cdcavell/RCDS/issues/315) remains open without comments, and [#207](https://github.com/cdcavell/RCDS/issues/207) remains open without comments as their coordination issue. No public independent human report is recorded in the checked gates; private review submissions are not visible. The priority established in Phase 0A (especially #89 and #315) and all existing review scopes and previous investigation dispositions, including RCDS-014's C0 retirement unregistered, are unchanged. Any future proposal requires separate maintainer instruction.

Prepared with OpenAI ChatGPT assistance at the maintainer's request. Reviewed and adjusted with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request in PR #454: the status and issue-disposition wording now stays accurate after merge, with no change to the disposition or the mathematics. This is not independent human review.
