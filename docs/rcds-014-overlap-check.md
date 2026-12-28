# RCDS-014 — Overlap check and review priority

This Phase 0A note compares the proposed RCDS-014 lemma with earlier RCDS work and checks existing independent reviews. Planning only; not independently reviewed.

Dated 2026-12-28, for [#439](https://github.com/cdcavell/RCDS/issues/439) under parent [#438](https://github.com/cdcavell/RCDS/issues/438). Nothing is selected or activated.

**Recommendation: stop here with C0, no suitable bounded target.** The proposed lemma L adds one count to what earlier phases already argue, and that count leaves no material question open. The decision is the maintainer's.

## Overlap

| Part of #438 | Already recorded |
| --- | --- |
| Recovery needs exactly the separation of target values that share a reading; $E=f(B)$ cannot help | [RCDS-012 Phase 0C](rcds-012-preliminary-definitions.md#what-an-extra-datum-is), Criterion (L) and consequence 1. That label is unrelated to lemma L |
| The best $E$ may encode the answer | The same section, consequence 2, and [control X6](rcds-012-preliminary-definitions.md#control-matrix). [RCDS-013 Phase 0A](rcds-013-preliminary-definitions.md#revised-bounded-target) says that asking for the least datum without restriction “only returns the answer” |
| Which starts fit a final reading after deletions | [RCDS-013 Phase E5](rcds-013-expansion-preliminary-definitions.md#five-questions-and-how-they-are-related), question Q4, under other promises |
| The specimen: three elements, deletion rule RD, cover count | [RCDS-006 Phase D](rcds-006-expansion-preliminary-definitions.md#the-four-readings-by-hand) tabulates the counts before and after for every deletion, up to renaming |

The [RCDS-006 reproduction](investigations/RCDS-006.md#p2-finite-reduction-preserving-the-common-kernel) (#82) bounds how many linear observations are needed, not how many values one extra datum must take. It does not contain L.

**One distinction.** The passages above do not state the minimum number of auxiliary values, $m$, for a general finite target. This is a statement about those passages, not a claim of novelty; no literature was searched.

**Why it is not material.** Over one reading $b$, a sufficient $E$ needs a different value for each target value, so it needs at least as many values as there are targets over $b$. Numbering the targets over each $b$ attains the largest such number, $m$. This is a short count on top of the Phase 0C criterion.

The specimen leaves no open question either. Adding the zero-step histories to the Phase D table gives these possible start types:

| Final cover count | Possible start types | Number |
| --- | --- | --- |
| 0 | Empty, one pair | 2 |
| 1 | One pair, common minimum, common maximum | 3 |
| 2 | Common minimum, common maximum, total | 3 |

So $m=3$. This is read off the earlier table and is not the separate hand check planned in #441.

## Review status and priority

Checked on GitHub on 2026-12-28. Privately submitted reports would not be visible there.

| Issue | State | Independent human review found |
| --- | --- | --- |
| [#89](https://github.com/cdcavell/RCDS/issues/89), RCDS-006 | Open; three preparation comments | None. The [record](investigations/RCDS-006.md#review-status) lists only AI-assisted and maintainer checks |
| [#315](https://github.com/cdcavell/RCDS/issues/315), RCDS-013 Phases 0A–0H | Open; no comments | None |
| [#207](https://github.com/cdcavell/RCDS/issues/207), coordination | Open; no comments | None |

Independent review should come before optional RCDS-014 work. The first choice is P2 of #89, the packet's suggested starting point. The alternative is the [Phase 0D](rcds-013-preliminary-definitions.md#recovery-propositions) part of #315: M2 and one direction of M4. Missing review is not evidence against either argument. No review scope changes here.

## Next step

If the maintainer agrees, go to the closeout [#445](https://github.com/cdcavell/RCDS/issues/445) on separate instruction and leave #440 to #444 unstarted. Revise/defer fits only if a new question is supplied. C0 would not show that recovery is impossible, or that L is false or new.

Prepared with AI assistance (Anthropic Claude) at the maintainer's request.
