# RCDS-014 — Overlap check and review priority

This Phase 0A note compares the proposed RCDS-014 lemma with earlier RCDS work and checks existing independent reviews. Planning only; not independently reviewed.

Dated 2026-12-28, for [#439](https://github.com/cdcavell/RCDS/issues/439) under parent [#438](https://github.com/cdcavell/RCDS/issues/438). Nothing is selected or activated.

**Recommendation: stop here with C0, no suitable bounded target.** The proposed lemma L adds one count to what earlier phases already argue, and the count supplies no material reason to pursue this bounded target. The decision is the maintainer's.

## Overlap

| Part of #438 | Already recorded |
| --- | --- |
| Recovery needs exactly the separation of target values that share a reading; $E=f(B)$ cannot help | [RCDS-012 Phase 0C](rcds-012-preliminary-definitions.md#what-an-extra-datum-is), Criterion (L) and consequence 1. That label is unrelated to lemma L |
| The best $E$ may encode the answer | The same section, consequence 2, and [control X6](rcds-012-preliminary-definitions.md#control-matrix). [RCDS-013 Phase 0A](rcds-013-preliminary-definitions.md#revised-bounded-target) says that asking for the least datum without restriction “only returns the answer” |
| Which starts fit a final reading after deletions | [RCDS-013 Phase E5](rcds-013-expansion-preliminary-definitions.md#five-questions-and-how-they-are-related), question Q4, under other promises |
| The specimen: three elements, deletion rule RD, cover count | [RCDS-006 Phase D](rcds-006-expansion-preliminary-definitions.md#the-four-readings-by-hand) tabulates the counts before and after for the fixed deletion token $(a,b)$ |

The [RCDS-006 reproduction](investigations/RCDS-006.md#p2-finite-reduction-preserving-the-common-kernel) (#82) bounds how many linear observations are needed, not how many values one extra datum must take. It does not contain L.

**One distinction.** The passages above do not state the minimum number of auxiliary values, $m$, for a general finite target. This is a statement about those passages, not a claim of novelty; no literature was searched.

**Why it is not material.** In #438's finite history class, over one reading $b$, a sufficient $E$ needs distinct values for distinct target values. Numbering the targets separately over each attainable $b$ and reusing a common alphabet of size $m$ attains the largest such count. This assumes that the auxiliary map may use the full history, including the reading and target. It does not establish that $E$ is accessible from the final state: a function of the reading alone cannot separate a collision. The minimum is a worst-case alphabet cardinality, not an entropy or an assertion of information creation. This is a planning argument **derived from local definitions**, not a selected reproduction or a literature-status claim.

For the fixed specimen, every genuine deletion is equivalent by renaming its token to $(a,b)$, which preserves the start type and final cover count. Adding the zero-step histories of all five types to the Phase D table gives these possible start types:

| Final cover count | Possible start types | Number |
| --- | --- | --- |
| 0 | Empty, one pair | 2 |
| 1 | One pair, common minimum, common maximum | 3 |
| 2 | Common minimum, common maximum, total | 3 |

So $m=3$ under the unrestricted auxiliary-map assumption, with an explicit ambiguity at cover count 1 or 2. This local count supports the C0 recommendation; it is read off the earlier table and is not a separate execution of #441.

## Review status and priority

Checked on GitHub on 2026-12-28. Privately submitted reports would not be visible there.

| Issue | State | Independent human review found |
| --- | --- | --- |
| [#89](https://github.com/cdcavell/RCDS/issues/89), RCDS-006 | Open; three preparation comments | None. The [record](investigations/RCDS-006.md#review-status) lists only AI-assisted and maintainer checks |
| [#315](https://github.com/cdcavell/RCDS/issues/315), RCDS-013 Phases 0A–0H | Open; no comments | None |
| [#207](https://github.com/cdcavell/RCDS/issues/207), coordination | Open; no comments | None |

Independent review should come before optional RCDS-014 work. The first choice is P2 of #89, the packet's suggested starting point. The alternative is the [Phase 0D](rcds-013-preliminary-definitions.md#recovery-propositions) part of #315: M2 and one direction of M4. Missing review is not evidence against either argument. No review scope changes here.

## Next step

If the maintainer agrees, go to the closeout [#445](https://github.com/cdcavell/RCDS/issues/445) on separate instruction and leave #440 to #444 unstarted. Revise/defer remains available if the maintainer identifies a material unresolved question, definition or source gap. C0 would not show that recovery is impossible, or that L is false or new.

Prepared with AI assistance (Anthropic Claude), with clarification and review by OpenAI ChatGPT at the maintainer's request. Neither constitutes independent human review.
