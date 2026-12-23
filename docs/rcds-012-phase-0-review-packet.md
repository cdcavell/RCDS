# RCDS-012 Phase 0 literature and methodology review packet

> **Prepared packet; independent-review gate not opened.** RCDS-012 remains **Planned**, **not independently reviewed**, with the maintainer-selected disposition **C0, no suitable bounded target**. This packet fixes a possible future review scope. It is not a review invitation, creates no review issue, solicits no submission and authorizes no outreach. Opening a gate requires a separate maintainer decision.

## Exact snapshot and status

- **Evidence to review:** [`ce44f16a32cc41ca000a6f9ede1bd3eb8aead309`](https://github.com/cdcavell/RCDS/commit/ce44f16a32cc41ca000a6f9ede1bd3eb8aead309), the squash merge of [PR #289](https://github.com/cdcavell/RCDS/pull/289). Use the [pinned planning record](https://github.com/cdcavell/RCDS/blob/ce44f16a32cc41ca000a6f9ede1bd3eb8aead309/docs/rcds-012-preliminary-definitions.md), not a later moving copy, for the Phase 0 evidence and decision.
- **Presentation checkpoint:** [`976d1c2e8cd49bbe8689072328cb19c2e779e307`](https://github.com/cdcavell/RCDS/commit/976d1c2e8cd49bbe8689072328cb19c2e779e307), the merge of [PR #290](https://github.com/cdcavell/RCDS/pull/290), reconciled the Site, living preprint revision 24 and local Interactive Laboratory with that evidence. The current pages add navigation to this packet but do not change the planning evidence.
- **Decision:** Christopher D. Cavell expressly selected [C0 under #286](https://github.com/cdcavell/RCDS/blob/ce44f16a32cc41ca000a6f9ede1bd3eb8aead309/docs/rcds-012-preliminary-definitions.md#maintainer-decision-c0-no-suitable-bounded-target-issue-286) on 2026-12-23. C0 is an administrative bounded no-fit disposition, not a proof that no suitable target exists.
- **What does not exist:** no selected reproduction target, activation, authoritative investigation record, proof obligation, accepted finding, RCDS-012 engine or calculator, methodology-review issue, independent-review outcome or outreach authorization.

Preparing this packet involved no new source search, source reading, proof execution, computation or independent review. The original C0 decision is retained.

## Question and recorded outcome

The frozen pilot asks whether a baseline $B=(Q,A,R,v,a)$ determines the target $P$, “the realized successor $w$ is terminal”, on the class $M_0$ of finite labeled-transition models $(Q,A,R,v,a,w)$ with $(v,a,w)\in R$.

The [K1 equal-baseline pair](https://github.com/cdcavell/RCDS/blob/ce44f16a32cc41ca000a6f9ede1bd3eb8aead309/docs/rcds-012-preliminary-definitions.md#baseline-sufficiency) has the same $Q,A,R,v,a$ and two permitted successors, one terminal and one nonterminal. Thus $B$ does not determine $P$ on $M_0$. The gap is exactly the realized successor omitted by $B$: ordinary missing outcome data, not evidence for a further ingredient.

The [Phase 0C criterion and X1–X8 controls](https://github.com/cdcavell/RCDS/blob/ce44f16a32cc41ca000a6f9ede1bd3eb8aead309/docs/rcds-012-preliminary-definitions.md#control-matrix) record that $(B,E)$ determines $P$ exactly when $E$ separates terminal from nonterminal permitted successors over every baseline. Every sufficient $E$ therefore carries $P$ relative to $B$; $P$ itself is the least sufficient datum. Observation was not applicable and was not run. No eligible source-backed target resulted.

## Source and access map

These entries carry forward the pinned record. They were not reopened for this packet.

| Route | Personally checked material recorded in Phase 0B | Limits a future reviewer must retain |
| --- | --- | --- |
| B-1 — Beth, “On Padoa's Method in the Theory of Definition” (1953) | None; Crossref metadata only | Full text was inaccessible within the bounded search. Beth's language, hypotheses and argument remain unread. The route was spent, no bibliography entry was added and no RCDS-012 conclusion relies on the paper. |
| B-2 — Gurevich (1984) [@gurevich1984tailored] | Author-hosted re-typeset copy: §1, pp. 180–182; historical remarks, p. 185 | Not compared with the Springer edition. The Ehrenfeucht-game step was not reconstructed and other sections were not audited. The finite-model result concerns a unary relation; its transfer to the pilot's one-sentence yes/no target is expressly rejected. |
| B-3 — Plotkin [@plotkin1981structural] | Course-hosted copy: Definitions 1.2.1 and 1.2.2, pp. 4–5; Definition 1.4, p. 9; labeled terminal systems, p. 10 | Not compared with the original report or a later reprint; the date/report identification came from secondary listings. Used for transition-system definitions only, not a determination theorem. |

The three-route cap is spent. Keller and de Bouvère were search leads only and were not read as evidence. A future review may report a precise material source correction, but packet preparation does not reopen the search or authorize a new route.

## Choose a bounded part

The possible future gate should require collective coverage of A–D. Partial assessments could cover one named part, but packet publication itself is not a request for them.

| Scope | Material to assess |
| --- | --- |
| A — Source fidelity and limits | Check the exact B-2 and B-3 copies, passages, transcriptions and hypotheses; confirm that B-1 is treated as unread and that no claim is attributed to it. Check the search/route cap and every stated access limit. |
| B — Frozen model, controls and insufficiency | Check the typing of $M_0$, $B$ and $P$; the comparison under relabeling; K1–K9; non-vacuity; the distinction between selected label and realized outcome; and the class-wide criterion for when a baseline is sufficient. Determine whether K1 proves only insufficiency on the frozen class and target. |
| C — Definability and extra information | Check the separation between determination and implicit definability, the one-sentence/yes-no limitation, the even-order control, and the use and non-use of Gurevich. Check the fiber criterion, X1–X8 cell by cell, the rule analysis for X5, and the conclusion that any sufficient datum carries $P$ relative to $B$. Check why observation is not applicable and was not run, rather than recording a negative observational result. |
| D — Synthesis, C0 and boundaries | Check G1–G8, the RCDS-011 overlap without transfer, the no-eligible-target synthesis, and whether C0 is warranted only as a bounded administrative disposition. Check the four reopening conditions and whether any correction would affect C0. Do not treat a sourced alternative as selected or activated. |

Suggested backgrounds are finite model theory or logic for A and C; transition systems or theoretical computer science for A and B; and research methodology or philosophy of mathematics for D. No software is required. The hand controls are not engine results.

## Site, Preprint and Laboratory reconciliation

All three public presentations must retain the same status and point back to the pinned record. They summarize; they do not become parallel authorities.

| Surface | What it presents | Required boundary |
| --- | --- | --- |
| [Site](../index.html#planning-laboratory) | Planning card, K1 summary, C0 decision and links to the record, preprint and this packet | Planned; C0 retained; not independently reviewed; packet prepared but gate unopened |
| [Living preprint §15](paper/preprint.md#15-completed-planning-rcds-012) | Provisional synthesis, K1, source/definability limits, X1–X8 and decision provenance | Administrative planning outcome, no manuscript finding; no review issue |
| [Interactive Laboratory source](https://github.com/cdcavell/RCDS/blob/976d1c2e8cd49bbe8689072328cb19c2e779e307/src/RCDS.Web/Views/Laboratory/Index.cshtml#L145-L154) | Read-only K1 and X1–X8 transcription; no `/Laboratory/Rcds012` calculator | Hand-worked planning controls, not computation or proof; gate unopened |

If a summary differs from the pinned planning record, the record governs. A later correction must preserve the historical decision and add a dated supplement; it must not silently rewrite the recorded result.

## Gate-opening and later submission requirements

There is currently nowhere to submit an RCDS-012 independent review. If the maintainer later opens a gate, that separate decision should:

1. create or name the dedicated methodology-review issue and link it from this packet and the review navigation;
2. retain the exact evidence commit above, or explicitly identify and justify a replacement snapshot;
3. require attributable, technically informed human coverage of A–D, with expertise, independence from producing the preparation, date, exact sources/locators personally checked, unchecked material, reasoning, corrections or counterexamples, implications for C0, and disclosed AI assistance;
4. use **supported as written**, **supported with correction**, **unresolved** or **disagrees** for each assessed part; and
5. reconcile qualifying reports in a dated planning-record supplement before any separate maintainer decision changes C0 or review status.

AI assessment, maintainer approval, CI, source-location confirmation alone, packet creation and a passing build do not constitute independent review. Opening the gate would not authorize a target, activation, further research, outreach, a preprint finding, a release or archival action.

## Attribution

Prepared with AI assistance (OpenAI Codex) at Christopher D. Cavell's request from the merged RCDS-012 planning record and presentation checkpoint. No source was newly opened and no independent review was performed.
