# RCDS observation and transformation synthesis

Phase S0, 2026-12-29, for [#498](https://github.com/cdcavell/RCDS/issues/498) under [#497](https://github.com/cdcavell/RCDS/issues/497). **Planning only; not independently reviewed.** This record compares RCDS-006, RCDS-011, RCDS-012 and RCDS-013 as they stand. It is not RCDS-021, an investigation record, a new model or a finding, and it changes no earlier disposition or review.

**Current checkpoint:** [Phase S1](#phase-s1-vocabulary-and-access-ledger-issue-499) ([#499](https://github.com/cdcavell/RCDS/issues/499), 2026-12-29) adds a typed vocabulary and an access ledger for the four records, and finds that a side-by-side comparison of definitions survives, narrowly. [Phase S2](#phase-s2-distinguishability-recovery-and-sufficiency-issue-500) ([#500](https://github.com/cdcavell/RCDS/issues/500), 2026-12-29) sets out what each declared description determines, and finds different conditions and no connection beyond the shared test. The sections before Phase S1 are the Phase S0 record. S3 to S5 are not started.

**Overarching question, from #497.** Under what conditions can a structure's internal relationships determine what can be observed, what can occur, and how those possibilities change as the structure transforms?

**Phase S0** pins the evidence, checks which comparisons already exist and says whether a four-record comparison would add anything. It does not answer the overarching question.

## Result in brief

- **The shared test is already recorded.** All four records ask, in their own terms, whether equal specified information forces equal values of a target. Earlier comparisons say so for several pairs. Restating it for four records would be redundant.
- **One comparison was not found.** No passage checked here follows all four records through the same sequence: what is supplied, what can be read, what may occur, what does occur, whether and how the state changes, what may occur next and what can be recovered. The proposed [synthesis question](#proposed-synthesis-question) asks where that sequence breaks in each record.
- **The case for going on is modest.** The records are very different models. The likely result is a table of what is comparable and what is not, and it may contain no mathematical connection. #497 accepts that outcome.
- **Recommendation:** continue to S1 ([#499](https://github.com/cdcavell/RCDS/issues/499)) as documentation only, when the maintainer chooses, with a [stop condition](#stop-condition-for-s1). The independent reviews keep priority. See [scheduling](#scheduling-and-review-priority).

## Evidence baseline

Everything is read at commit [`7a25655`](https://github.com/cdcavell/RCDS/tree/7a25655db3513ac49aabce4323bdefd9017d2b5e), the baseline of #497. It was still the head of `main` when this phase was prepared. Line numbers below refer to that commit.

**What “read” means here.** The passages were read in the repository. No external source was opened, so every source locator is carried forward from its record and was not checked again. No argument was re-derived and no recorded computation was re-examined.

| Record | Kind of document | Lifecycle and disposition | Independent review |
| --- | --- | --- | --- |
| [RCDS-006](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md) | **Authoritative investigation record** | Active; P1–P3 provisional | Open, [#89](https://github.com/cdcavell/RCDS/issues/89) |
| [RCDS-011](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md) | Planning packet | Planned; Revise/defer | Open, [#276](https://github.com/cdcavell/RCDS/issues/276) |
| [RCDS-012](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md) | Planning packet | Planned; C0 | Open, [#312](https://github.com/cdcavell/RCDS/issues/312) |
| [RCDS-013](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md) | Planning packet | Planned; Revise/defer | Open, [#315](https://github.com/cdcavell/RCDS/issues/315) |
| [RCDS-006 expansion](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-006-expansion-preliminary-definitions.md) | Planning record, overlap control only | C0 | None opened |
| [RCDS-011 expansion](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-expansion-preliminary-definitions.md) | Planning record, overlap control only | C0 | None opened |
| [RCDS-013 expansion](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-expansion-preliminary-definitions.md) | Planning record, overlap control only | C0 | None opened |
| [RCDS-020 overlap check](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-020-overlap-check.md) | Retired proposal, motivation and duplicate screen only | C0; retired unregistered | None opened |

RCDS-011, RCDS-012 and RCDS-013 have no authoritative investigation record, because none was activated. Their statements are planning arguments and must not be quoted as findings.

### Pinned passages: RCDS-006

| Part | Lines | Classification in the record |
| --- | --- | --- |
| Definitions D1–D5 | [18–28](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L18-L28) | Local choices, with cited dimension and kernel facts |
| Source readings | [30–39](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L30-L39) | Birkhoff (1948) and Axler (4th ed.); locators verified by the maintainer, 2026-12-15 |
| P1, equal joint outputs and the common kernel | [132–152](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L132-L152) | Derived from local definitions; the zero-kernel criterion is a provisional reproduction; the null-space subspace fact is an established result |
| P2, finite reduction | [154–176](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L154-L176) | Provisional reproduction; the explicit bound is *proved, source not located* |
| P3, joint separation without single separation | [178–182](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L178-L182) | Derived from local definitions |
| Six exact cases, with the counterexamples | [184–208](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L184-L208) | Counterexample, where a case refutes a stated generalization |
| Finite C# checks | [53–124](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L53-L124) | Computational finding |
| Limitations | [216–222](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L216-L222) | – |

### Pinned passages: RCDS-011

| Phase | Lines | Used here for |
| --- | --- | --- |
| 0 | [1–155](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L1-L155) | Boolean controls; [Table 3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L120-L133), compatible configurations |
| 1 | [157–232](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L157-L232) | [Model and reading, D1–D5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L179-L189); [sources](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L161-L171) |
| 2 | [234–353](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L234-L353) | [Determination](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L240-L251); [hand controls](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L291-L304); [unselected candidate](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L306-L334) |
| 3 | [355–448](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L355-L448) | [Access controls](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L380-L411); [comparison with RCDS-006](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L417-L427) |
| 4 | [450–535](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L450-L535) | [Selection](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L454-L475); [changing the root or the depth](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L477-L500) |
| 5 | [537–648](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L537-L648) | [Time not applicable](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L541-L556); [what is supported](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L571-L587) |
| Decision | [650–661](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L650-L661) | Revise/defer |

### Pinned passages: RCDS-012

| Phase | Lines | Used here for |
| --- | --- | --- |
| 0A | [1–156](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L1-L156) | [Definitions](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L21-L45); [pilot](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L47-L67); [controls K1–K9](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L69-L97) |
| 0B | [158–279](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L158-L279) | [Sources](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L175-L193); [sufficiency](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L213-L231) |
| 0C | [281–373](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L281-L373) | [Criterion (L)](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L293-L307); [controls X1–X8](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L309-L326); [observation not applicable](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L343-L351) |
| Decision | [375–450](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L375-L450) | C0; [reopening conditions](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L412-L421) |

### Pinned passages: RCDS-013

| Phase | Lines | Used here for |
| --- | --- | --- |
| 0A | [9–270](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L9-L270) | [Definitions D1–D8](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L28-L53); [access levels](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L67-L80) |
| 0B and decision | [272–467](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L272-L467) | [Sources](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L285-L303); [claim crosswalk](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L368-L383); [Revise/defer](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L452-L467) |
| 0C | [469–594](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L469-L594) | [V1–V5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L496-L542), when a step changes the order |
| 0D | [596–775](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L596-L775) | [M1–M6](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L640-L699), recovery from the result |
| 0E | [777–960](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L777-L960) | [Y1–Y5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L821-L871), readings from marked elements; [overlap audit](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L913-L933) |
| 0F | [962–1155](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L962-L1155) | [L3–L10](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L994-L1060), order of events |
| 0G | [1157–1299](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L1157-L1299) | [Specimen](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L1171-L1208); [not computed](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L1236-L1245); [what is supported](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L1255-L1265) |
| 0H | [1301–1364](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L1301-L1364) | Presentation only |

### Pinned passages: expansions

| Record | Passages used as overlap controls |
| --- | --- |
| RCDS-006 expansion | [Definitions](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-006-expansion-preliminary-definitions.md?plain=1#L32-L58); [four cases](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-006-expansion-preliminary-definitions.md?plain=1#L60-L77); [comparison with earlier work](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-006-expansion-preliminary-definitions.md?plain=1#L139-L166); [evidence table](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-006-expansion-preliminary-definitions.md?plain=1#L476-L488); [Phase D, #376](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-006-expansion-preliminary-definitions.md?plain=1#L551-L713); [closing review of #372](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-006-expansion-preliminary-definitions.md?plain=1#L715-L767) |
| RCDS-011 expansion | [Definitions](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-expansion-preliminary-definitions.md?plain=1#L75-L135); [what is new](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-expansion-preliminary-definitions.md?plain=1#L65-L73); [failed implications](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-expansion-preliminary-definitions.md?plain=1#L376-L388); [closeout](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-expansion-preliminary-definitions.md?plain=1#L685-L811) |
| RCDS-013 expansion | [Definitions](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L35-L68); [models](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L70-L123); [statements](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L144-L175); [state rules and stored history](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L767-L975); [Phase E5, #324](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L977-L1249); [synthesis](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L1386-L1395); [closing review of #318](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L1478-L1514) |

### Corrections and later changes

- **After the baseline:** none. No later commit to `main` existed when this phase was prepared.
- **Between each review pin and the baseline:** the pinned mathematics is unchanged. This was checked by comparing the files.

| Record | Review pin | Added or changed since the pin |
| --- | --- | --- |
| RCDS-006 | `65f81dc` in #89; `c46a77a` in the packet | Status, contributor and review lines, the C# section and the revision history. Definitions, P1–P3 and the six cases are the same |
| RCDS-011 | `88bf7aa` | The Revise/defer decision and the checkpoint line that mentions it |
| RCDS-012 | `ce44f16` | A supplement about the review packet, and one attribution line |
| RCDS-013 | `11d2950`; presentation `a390672` | Checkpoint and review-route lines, Phase 0H and revision notes |

- **Superseded text kept inside the records.** Do not quote these as current: the [first RCDS-013 target](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L155-L175); the RCDS-006 expansion's Phase E statements that its [closing review replaces](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-006-expansion-preliminary-definitions.md?plain=1#L24); and the wording replaced by the [RCDS-013 expansion's revision notes](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L1516-L1566). The passages pinned above are the corrected versions.

## Evidence inventory

### Models and assumptions

| | RCDS-006 | RCDS-011 | RCDS-012 | RCDS-013 |
| --- | --- | --- | --- | --- |
| **Domain** | Vectors in a finite-dimensional real space | Finite connected simple graphs, at least two vertices, with port numbers and a marked root | Finite labeled transition systems with a marked vertex, a chosen label and a realized successor | Strict partial orders on a fixed finite set |
| **Supplied from outside** | The space and the family of linear maps | The graph, the ports and the root | The carrier, label set, transition relation, mark and selected label; the successor is separate realization data supplied only in the full model | The order and update rule; the realized token and any mark are separate supplied data |
| **What is read** | The joint output of the maps | The complete walk view from the root, reversals included | Nothing. There is a baseline, but no reading | The result, or the part at or below marked elements, or listed extra data |
| **Test used** | Do equal outputs force equal inputs? | Is a property constant on all models with the same view? | Do equal baselines force an equal target? | Do equal accessible values force an equal target? |
| **What may occur** | Not in the model | Not in the model | Enabled labels at the mark; for the selected label, its admissible successors | The admissible pairs |
| **What does occur** | Not in the model | Not in the model | One successor, supplied | One admissible pair, supplied |
| **Transformed state** | Not in the record | None; time is recorded as not applicable | A successor vertex is selected, but there is no update of the underlying transition structure and no temporal dynamics | A new order, by adding the pair and closing |
| **Comparison** | Equality of vectors and outputs | Isomorphism of views and of rooted graphs | Equality, or relabeling of vertices | Equality of named orders; isomorphism as a separate case |

The RCDS-006 expansion adds one linear update, and the RCDS-013 expansion adds deletion and rewiring rules. Neither belongs to the primary record beside it. In RCDS-012, the selected label is not the realized successor, and the baseline excludes the latter.

### Results, counterexamples and computations

| Record | Statements a synthesis could use | Explicit counterexamples or failures | Computation and its limits |
| --- | --- | --- | --- |
| RCDS-006 | P1: two inputs look alike exactly when their difference lies in the common kernel. P2: a finite subfamily retains exactly the full family's common kernel, with a dimension bound; it need not distinguish all states. P3: maps that each lose something can separate jointly | Redundant maps still fail to separate; no smaller uniform bound; finite reduction fails without finite dimension; individual loss does not imply joint loss | [Exact checks](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L53-L124): integer matrices, dimension at most 4, up to 7 maps, 1,000 seeded random families besides the named cases. No counterexample. The infinite-dimensional case was not computed |
| RCDS-011 | Acyclicity can be determined from the complete view (elementary argument); compatible unrooted graphs are the same from every root | The four- and five-cycle look alike, so size is not determined; no fixed depth settles acyclicity for all graphs; no symmetric rule can pick one vertex on a symmetric cycle; what a fixed depth determines can vary with the root | None. Hand controls only |
| RCDS-012 | The baseline determines the terminality target exactly when the successors allowed for the selected label agree on it, at every baseline; extra data suffice exactly when they separate successors with different target values within a baseline | K1: same baseline, different target. K4 and K5: changing the choice or the mark changes the target. X2 and X3: extra data can vary or be relevant and still not suffice | None. Hand controls only |
| RCDS-013 | V2: a step changes the order exactly when it relates two incomparable elements. V5: which steps can change it. M1–M5: what the result reveals. Y1–Y5: what marked elements reveal. L3–L10: what is known about the order of steps | An actual single-step result alone never fixes the original or shows that a change occurred; an unchanged reading does not show that nothing happened; newly visible is not newly created; several histories share their endpoints | [Exhaustive enumeration](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L1171-L1208): single steps on 1–5 elements, histories on 1–4. No counterexample. It proves no statement |

All of these are provisional. RCDS-011 and RCDS-012 class their local arguments as *derived from local definitions* or as hand controls. In RCDS-013 most statements are *derived from local definitions*, V1's insertion formula and part 2 of V3 are *established results*, and V2 is *proved, source not located* ([0C](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L565-L582), [0D](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L749-L763), [0E](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L935-L948) and [0F](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L1128-L1142) claim tables).

### Source references already checked

These are the locators each record says it checked. None was reopened here.

| Record | Checked in the record | Stated gaps |
| --- | --- | --- |
| RCDS-006 | Birkhoff (1948), Ch. I §3 Theorem 2, p. 3; Ch. II §1, p. 16; Ch. IV §2 Theorem 4, p. 51. Axler (4th ed.), 2.37, 2.39, 3.13, 3.15 | The exact P2 bound was not located |
| RCDS-011 | Yamashita and Kameda, author's manuscript, §§2–3 and §5.1; Malament (1977) and Breuer for context | Theorem 6 of Yamashita and Kameda was not reproduced. The search is closed |
| RCDS-012 | Gurevich (1984), §1; Plotkin, Definitions 1.2.1, 1.2.2 and 1.4 | Beth (1953) was not read. The three-route cap is spent |
| RCDS-013 | Bouc, arXiv:1311.2219v1; Rideout and Sorkin, arXiv:gr-qc/9904062v3; Ardila and Maneva, arXiv:0706.3750v4. Later, on instruction: Dean and Keller (1968), in part, and Avann (1972) | Phases 0D, 0E and 0F made no source search of their own |

## Earlier comparisons and overlap

| Comparison | State | Records compared | What it settled | What it did not compare |
| --- | --- | --- | --- | --- |
| [#269](https://github.com/cdcavell/RCDS/issues/269), [Phase 3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L417-L427) | Closed, completed | 006 with 011; Phase 0 also tabulates 17 statements from RCDS-001 to RCDS-010 | The shared idea is reasoning from equal observations. No kernel, dimension bound or theorem carries over | Outcomes and change |
| [#324](https://github.com/cdcavell/RCDS/issues/324), [Phase E5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L977-L1249) | Closed, completed | 013 expansion with 006 and with the add-only packet | Five separate recovery questions, with and without an earlier reading. Recovery fails when two inputs give one output; nothing else is shared with 006 | 011 and 012 |
| [#337](https://github.com/cdcavell/RCDS/issues/337), [what is new](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-expansion-preliminary-definitions.md?plain=1#L65-L73), [closeout](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-expansion-preliminary-definitions.md?plain=1#L685-L811) | Closed, completed | 011 with 013, and with 006 | Two readings of one structure share only constant answers unless a promise supplies the link. Both complete readings together can still miss a direction | 012; any change of the structure |
| [#372](https://github.com/cdcavell/RCDS/issues/372), [closing review](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-006-expansion-preliminary-definitions.md?plain=1#L715-L767) | Closed, completed | 006 with an added linear update, and 013 | When a distinction appears or disappears after one known update. It separates merged successors from hidden ones | 011 and 012; more than one allowed outcome |
| [#376](https://github.com/cdcavell/RCDS/issues/376), [Phase D](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-006-expansion-preliminary-definitions.md?plain=1#L551-L713) | Closed, completed | 006 expansion with one 013-expansion example | Partial analogy. In the finite-dimensional linear model, if no pair loses a distinction, no pair gains one (a class-wide implication, not an assertion about each pair). The finite partial-update example has a gaining pair and no losing pair, so that implication does not transfer | As #372 |
| [RCDS-013 Phase 0E audit](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L913-L933) | Part of #297 | 013 with each of 006, 011 and 012 | **The nearest existing four-record comparison.** It lists which 006 notions fit horizon readings, and what must not be imported from 011 and 012 | It asks what may be used in Phase 0E. It does not compare 006, 011 and 012 with one another |
| [#493](https://github.com/cdcavell/RCDS/issues/493), [RCDS-020 overlap table](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-020-overlap-check.md?plain=1#L100-L115), [closeout](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-020-overlap-check.md?plain=1#L166-L215) | Closed, completed | The edge-slide model with all four and their expansions | In that model a vertex's own links can stay the same while its possible next partners change. It points to 012 for the logic and to the 013 expansion for the rule and the reading | It compares each record with RCDS-020, not with one another |

The other retired proposals, [RCDS-014](rcds-014-overlap-check.md#overlap) to [RCDS-019](rcds-019-overlap-check.md), also compare their own models with some of these records. Only their overlap tables were looked at. They are not used as evidence.

### Overlap table

*Already answered* means answered in the named model, provisionally. *Not examined* means not found in the passages pinned here. That is a statement about these passages and not a sign of novelty: the answer may be known, trivial or recorded elsewhere.

| Question | Status | Where, and what differs |
| --- | --- | --- |
| Is there a common test, “equal data force equal values”? | **Already answered** | [011 determination](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L240-L251); [012 determination](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L43-L45); [013 recovery, D7](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L51); 006 P1 for the identity target. RCDS-011, 012, 013 and 020 each note a likeness |
| Do the theorems of RCDS-006 carry over to graphs or orders? | **Already answered: not by these comparisons** | [011 Phase 3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L417-L427); [013 Phase 0E](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L913-L927); [006 Phase D](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-006-expansion-preliminary-definitions.md?plain=1#L585-L597). Each names the missing structure |
| Can several weak readings do what none does alone? | **Already answered** in 006 and 013 | [P3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L178-L182); [witness X2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L887-L900). Similar in form only, as 013 says |
| Can a distinction appear or vanish after a known update? | **Already answered** for the linear class and one finite example | [#372](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-006-expansion-preliminary-definitions.md?plain=1#L719-L728); [#376](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-006-expansion-preliminary-definitions.md?plain=1#L630-L652) |
| Do the allowed outcomes fix the one that occurs? | **Already answered** in 012: no in general, yes when there is only one | [012 observation and controls](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L69-L97). In 013 the outcome is [supplied](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L49) and not selected |
| Can a step change which subsequent operations are admissible, or which partners a vertex could gain next? | **Already answered** in the specified 020 and 013 expansion models | [020 witness](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-020-overlap-check.md?plain=1#L80-L96); [RH3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L631-L645). In the add-only 013 record, V5 gives the changing steps of each order, but the before-and-after question is not posed there |
| Can one current order allow different next steps? | **Already answered** for rules that store history | [SH1–SH3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L797-L831). For rules that read only the current order, no |
| What does a supplied extra datum contribute? | **Related but different** | 012 asks when it [settles a target](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L293-L307); 013 asks what a [kept reading](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L862-L871) or an [event count](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L1062-L1077) reveals about the past. 013 counts these as side information in the sense of 012 |
| What does changing the vantage change? | **Related but different** | 011 moves the [root](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L477-L500); 012 moves the [mark in the baseline](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L75-L89), not a reading; 013 moves the [marked elements](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L821-L871) |
| How does 006 relate to 012 directly? | **Not examined** | 012 does not mention 006. 013 and 020 compare each with their own model only. The common test covers part of it |
| Does what a marked element can read fix which steps may occur, before or after a change? | **Not examined** as a systematic question for orders | 020 gives a counterexample to determination of a vertex's next potential partners from its direct links under its own slide rule; that is not determination of the whole allowed-step set. The 013 expansion has a [close example](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L813), where one view fits orders with different next deletions, but uses it for a different purpose |
| Can retaining a sequence of horizon readings improve recovery beyond the separately studied final and pre/post readings? | **Not examined** | [Left open by 013 itself](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L1121-L1126) |
| Does an observation settle the RCDS-012 target? | **Not applicable** | 012 [declares no reading](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L343-L351) and did not run this part |
| How does observation change over steps in RCDS-011? | **Not applicable** | 011 has [no transition](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L541-L556) |
| Which dependencies among structure, reading, allowed outcomes, realized outcome, transformed state, later outcomes and recovery are defined, and where do they fail, across all four? | **Not examined** as one comparison | The pieces are spread over the rows above |

## Proposed synthesis question

> In each of the four records, which of the following items and dependencies are defined, what has to be supplied for each, and where is the available data insufficient to determine a specified target: supplied structure, accessible reading, permitted outcomes, realized outcome, transformed state, later permitted outcomes, recoverable information?

**Why it is not only the shared test again.** The shared test is one yes-or-no question about one pair of data and target. This asks which dependencies each record actually defines, and whether limits arise for the same or different reasons. The ordered list is a comparison checklist, not a chain of functions: readings are not assumed to determine eligible outcomes, and a rule, state and realization may jointly determine a successor even where the successor differs from the original. The existing passages already show different reasons:

| Limitation or distinction | Recorded evidence | Reason in that model |
| --- | --- | --- |
| Reading to input state (006) or whole pointed graph (011) | [006 P1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L132-L152); [011 cycle pair](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L204-L211) | A nonzero common kernel; graphs of different size with one view |
| Permitted outcomes to realized outcome | [012 K1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L75-L89) | Two allowed successors, and nothing in the baseline selects one |
| A realized admissible outcome need not genuinely change the state | [013 V2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L502-L513) | The pair was already related; with the starting order and token supplied, the update is still determined |
| Result to its past | [013 M1 and M3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L642-L656) | Several starts and outcomes give one result |
| Surviving relation to visible relation | [013 X4](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L887-L900) | The relation remains, but outside the view |

**What it cannot show.** No record covers the whole sequence. RCDS-006 and RCDS-011 stop at the reading. RCDS-012 has no observation and no update of the underlying transition structure; the realized successor vertex is not a derived transformation of that structure. RCDS-013 comes nearest, but its outcome is supplied and it does not ask what a reading says about later outcomes. Joining pieces from different records into one chain would be a forced fit. The comparison has to stay side by side.

**What would show that the question is not worth pursuing.** Either of these: every row of the comparison reduces to the shared test with no difference that matters, or an existing passage missed here already makes the comparison.

**Alternative considered: stop now as redundant.** The argument for it is real. The shared test is known, the direct transfers failed, and RCDS-020 ended at C0 on a nearby question. It is not recommended, because #497 asks for a plain-language account that keeps supplied structure, accessible information, permitted and realized outcomes, the transformed state and subsequent possibilities, and recovery apart, and no single record does that. If the maintainer prefers to stop, the route is S4 ([#502](https://github.com/cdcavell/RCDS/issues/502)) with maintainer approval.

### Stop condition for S1

S1 would define a comparison vocabulary and an access ledger from the pinned passages. It should mark individual unsupported terms not applicable or unresolved, as #499 requires. Stop and refer to S4 only if no meaningful typed comparison survives without importing unsupported definitions, or if the ledger shows only the shared test. The two *not examined* rows about orders would be new mathematics. They stay listed as gaps and are not S1 to S3 tasks.

## Review scopes and dependencies

Public GitHub state checked on 2026-12-29. **Reports sent privately to the maintainer would not be visible, so “none found” means none found in public.**

| Issue | Public state | Scope | Outside the scope |
| --- | --- | --- | --- |
| [#89](https://github.com/cdcavell/RCDS/issues/89), RCDS-006 | Open; three comments on scope and preparation; no independent report found | A: D1–D5 and P1. B: P2. C: P3 and the cases. D: literature, classification and integrity | The later C# checks themselves (not part of scopes A–D, per the 2026-12-16 scope comment); nonlinear and set-theoretic observation; the RCDS-006 expansion, which is later than both pins |
| [#276](https://github.com/cdcavell/RCDS/issues/276), RCDS-011 Phases 0–5 | Open; no comments | A: sources and Boolean controls. B: model and comparisons. C: local arguments and choice. D: gates and disposition | The RCDS-011 expansion, as [its closeout states](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-expansion-preliminary-definitions.md?plain=1#L781-L791) |
| [#312](https://github.com/cdcavell/RCDS/issues/312), RCDS-012 Phases 0A–0C | Open; no comments | A: sources. B: model and K1–K9. C: definability, criterion (L) and X1–X8. D: synthesis and C0 | Any replacement target |
| [#315](https://github.com/cdcavell/RCDS/issues/315), RCDS-013 Phases 0A–0H | Open; no comments | A: sources and disposition. B: V2, M2, part of M4, J3, J4, J6, L6, L7 and $Q_{13}$. C: Y3, Y5 and part 3 of L9. D: specimen and presentation | The RCDS-013 expansion, as [its closing records state](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L1457-L1459) |
| [#207](https://github.com/cdcavell/RCDS/issues/207), coordination | Open; no comments | Coordinates these and other gates. It is not a review | – |

**A coverage limitation to carry forward.** #315 names particular statements in scopes B and C. Among the additional statements used here or by S2/S3, V1, V3–V5, M1, M3, M5–M6, Y1–Y2, Y4, L3–L5, L8 and L10 are not individually named; only specified parts of M4 and L9 are named. This is an illustrative inventory, not a claim that these statements are excluded from all review activity: they may receive indirect or additional coverage, and scope D checks specimen fidelity rather than each general argument. A completed #315 would therefore not by itself establish individual coverage of them. Later phases must check the actual report for each dependency; do not change the review scope.

### What each later phase would rest on

| Phase | Passages it would rest on | Review it depends on | If the review finds an error |
| --- | --- | --- | --- |
| S1, [#499](https://github.com/cdcavell/RCDS/issues/499), vocabulary and access | Definitions and access tables of all four | Typing parts: #89 A, #276 B, #312 B, #315 C | Correct the ledger. Few conclusions rest on it |
| S2, [#500](https://github.com/cdcavell/RCDS/issues/500), distinguishability and sufficiency | 006 P1–P3; 011 Phases 2–4 and relevant paired-description expansion; 012 K1–K9 and criterion (L); 013 Y1 and Y3 | #89 A–C; #276 B and C; #312 B and C; #315 C (Y1 not individually named); 011 expansion has no independent review gate | The affected rows must be redone |
| S3, [#501](https://github.com/cdcavell/RCDS/issues/501), outcomes, change and traces | 012 K1 and X4–X8; 013 V2, V5, M1–M5, Y2–Y5 and L3–L10; 006 expansion #372/#376 and 013 expansion E2–E5 | #312 B and C; #315 B and C, with the coverage limitation above; 006 and 013 expansions have no independent review gates | The affected rows must be redone |
| S4, [#502](https://github.com/cdcavell/RCDS/issues/502), decision gate | S1–S3, or an approved early stop | All of the above | The maintainer decides |
| S5, [#503](https://github.com/cdcavell/RCDS/issues/503), presentation | A separate maintainer disposition | – | – |

Anything taken from an expansion has no independent review open at all and must be marked so.

## Scheduling and review priority

**Recommendation of the drafting assistant.** The maintainer decides.

1. **Independent review comes first.** Where reviewer or maintainer time has to be divided, #89, #276, #312 and #315 go before any synthesis phase. No scope, pin or gate changes because of this record.
2. **S1 need not wait for the reviews.** It copies definitions and access conditions and draws no mathematical conclusion.
3. **S2 and S3 are better after review, and possible before it.** If the maintainer starts them earlier, every row should carry its provisional status, and the record should be rechecked when a review reports.
4. **S4 should not treat an open review as passed.** If the reviews are still open then, “defer pending reviews” should be one of the options offered.

None of S1 to S5 is started or authorized by this record.

## Acceptance items of #498

| Item | Answer |
| --- | --- |
| Records and comparisons pinned, with status, source locators, review dependency and exclusions | [Evidence baseline](#evidence-baseline), [source references](#source-references-already-checked), [earlier comparisons](#earlier-comparisons-and-overlap), [review scopes](#review-scopes-and-dependencies) |
| Overlap table: already answered, related but different, not examined; no novelty inferred | [Overlap table](#overlap-table) |
| A meaningful cross-record question, or a recommendation to stop | [Proposed synthesis question](#proposed-synthesis-question), with the case for stopping |
| Recommendation on scheduling; no gate changes | [Scheduling and review priority](#scheduling-and-review-priority) |

**Not done, by the boundary of #498.** No source search, proof, computation, expansion or activation. The README, research status, site pages, preprint and laboratory are unchanged, because presentation belongs to S5.

**Limits.** Only the passages pinned above were compared, by an AI assistant. The *not examined* rows depend on that reading and can be wrong. The inventory summarizes the records in plain words; where a summary and a record differ, the record governs. Nothing here concerns physical time, physical horizons, causation, consciousness or the origin of laws.

## Phase S1: vocabulary and access ledger (issue #499)

**Date:** 2026-12-29, for [#499](https://github.com/cdcavell/RCDS/issues/499). **Planning only; not independently reviewed.** The maintainer approved this phase on 2026-12-29 as a bounded documentary synthesis. It restates definitions that the four records already contain. It adds no definition to any record, proves nothing, computes nothing and opens no source. The four records are unchanged since the [evidence baseline](#evidence-baseline), so the same pinned commit is used.

### S1 result in brief

- **A side-by-side vocabulary is possible, with many empty places.** RCDS-006 and RCDS-011 define no outcomes and no change. RCDS-012 defines no reading. RCDS-013 comes nearest to filling every row, but its outcome is supplied and it has no separate choice.
- **One exact match of schematic form, not a typed cross-model correspondence:** the test “equal data force equal values”. No model, map or theorem carries over with it.
- **Four differences survive that are more than that test.** They are listed under the [gate](#s1-gate-does-a-meaningful-comparison-survive): what a mark does, what the members of an equal-data class are, how many stages an outcome has, and what “later alternatives” refers to.
- **No mathematical bridge was found.** The gate is met narrowly, for a comparison of definitions. The [stop condition](#stop-condition-for-s1) does not apply because the distinctions give a concrete documentary basis for S2/S3, not a new research target.

### Schematic notation

The letters below name **roles**, not shared objects. A record number as subscript says whose object is meant, so $O_{11}$ and $O_{13}$ are different functions on different domains. No formula below combines letters with different record numbers. Letters without a record number are local to the record being described; the comparison test uses its own explicitly declared schematic variables.

| Role | Meaning | The same letter means something else in |
| --- | --- | --- |
| $S_n$ | Supplied state or structure | – |
| $v_n$ | Marked vantage | RCDS-006, where $v$ is an input vector |
| $O_n$ | Declared reading | – |
| $A_n$ | Admissible alternatives | RCDS-012, where $A$ is the label set; RCDS-011, where $A(D)$ is a set of views |
| $r_n$ | Realized outcome | – |
| $T_n$ | Update of the state | RCDS-006, where $T_i$ and $T_J$ are **observation** maps; RCDS-011, where $T(D,v)$ is the walk tree |
| $Q_n$ | Target to be determined | RCDS-012, where $Q$ is the vertex set; RCDS-011, where $Q(t)$ is a quotient of a reading |

Three further letters also change meaning between records. $R$ is the transition relation in RCDS-012 and the result of a step in RCDS-013. $V$ is a vector space in RCDS-006 and the Perspective in RCDS-012. $P$ is acyclicity in RCDS-011 and terminality in RCDS-012.

**Typed maps, record by record.** A role that is missing from a line is not defined in that record.

- **RCDS-006.** Fix a space $V$ and a family $(T_i)_{i\in I}$. For a chosen $J\subseteq I$ the reading is $O_6=T_J:V\to\prod_{i\in J}W_i$. The state $S_6$ is an input $v\in V$. ([D1–D4](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L22-L25))
- **RCDS-011.** On the class $\mathcal M$ of pointed graphs $(D,v)$, the reading is $O_{11}=\mathcal O:\mathcal M\to\mathcal T$, where $\mathcal T$ holds rooted port-labeled trees up to isomorphism. The state $S_{11}$ is $D=(U,E,f)$ and the vantage $v_{11}$ is the root. ([D1–D4](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L181-L187))
- **RCDS-012.** On the class $M_0$ of full models $m=(Q,A,R,v,a,w)$, the baseline is the map $m\mapsto B=(S,V,C)$ with $S=(Q,A,R)$, $V=v$ and $C=a$. The baseline is **not** a reading, so $O_{12}$ is undefined. The realized outcome $r_{12}$ is $w$. ([pilot](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L49-L56))
- **RCDS-013.** On a fixed carrier $U$, the update is $T_{13}=T:\{(S,r):\mathrm{Adm}(S,r)\}\to\mathcal S$. For fixed $U$ and $H$, a reading is $O_H$ from orders on $U$ to marked suborders, applied to the result, or (in A7) to both original and result. The realized outcome $r_{13}$ is the token $r=(x,y)$. ([D1–D4](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L32-L42), [D11](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L794-L803))

### Typed vocabulary

*Not defined* means that the record has no such object. It is not a negative finding, and it does not say that the notion is impossible in that setting.

| Item | RCDS-006 | RCDS-011 | RCDS-012 | RCDS-013 |
| --- | --- | --- | --- | --- |
| **Model and carrier** | A finite-dimensional real space $V$ ([D1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L22)) | A finite connected simple graph on $U=\{1,\ldots,n\}$, $n\ge2$ ([D1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L181)) | Finite nonempty vertex and label sets $Q$, $A$ ([pilot](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L49-L56)) | A finite nonempty set $U$ ([D1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L32)) |
| **Relation or map** | Linear maps $T_i:V\to W_i$ ([D2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L23)) | Adjacency $E$ and port bijections $f_u$ ([D1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L181)) | Transitions $R\subseteq Q\times A\times Q$ ([pilot](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L52)) | A strict partial order $\prec$ ([D1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L32)) |
| **Declared vantage** | Not defined. The index set $J$ picks maps; it is not a place in $V$ | A root $v\in U$; every vertex is admissible ([D2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L183)) | A marked vertex $v$, called Perspective ([definition](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L27)) | None for the full result; otherwise a nonempty family $H\subseteq U$, fixed before the step ([D11](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L794)) |
| **Reading** | The joint output $T_J(v)$ ([D3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L24)) | The complete walk view $\mathcal O(D,v)$ ([D3, D4](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L185-L187)) | **Not defined.** $B$ is a baseline ([no reading](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L343-L351)) | One declared access row, such as the named result (A2) or $O_H$ of the result (A5) ([rows](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L622-L638), [D11](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L794-L819)) |
| **Indistinguishability** | $T_J(v)=T_J(w)$; equivalently $v-w\in K_J$ ([P1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L146-L152)) | Equal views, $x\sim_{\mathcal O}y$; not the same as isomorphic pointed graphs, $x\cong_{\mathcal M}y$ ([definition](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L242-L247)) | Equal baselines. This compares specified data, not readings ([determination](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L43)) | Equal values of the declared access map $\alpha$ ([D7](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L51)) |
| **Admissible alternatives** | Not defined | Not defined as outcomes. $V_D$ lists admissible roots, not events ([selection](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L454-L469)) | Two levels: labels enabled at $v$, and successors $R_a(v)$ for the chosen label ([items](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L31-L41), [$R_a(v)$](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L71-L73)) | One level: tokens $r$ with $\mathrm{Adm}(S,r)$ ([D3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L36)) |
| **Chosen token** | Not defined | Not defined as an outcome. A root is specified from outside; no selector is supplied ([selection](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L454-L475)) | The label $a$, called Choice ([definition](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L29)) | No separate item. The token is both the alternative taken and the outcome |
| **Realized outcome** | Not defined | Not defined | A successor $w\in R_a(v)$, present in the full model only ([pilot](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L54)) | The token $r$, supplied; what selects it is not modeled ([D6](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L49)) |
| **Successor state** | Not defined in the primary record | Not defined; no transition ([time](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L541-L556)) | The vertex $w$. The structure $(Q,A,R)$ is not updated | The successor order $T(S,r)$ on the same carrier, possibly equal to $S$ ([D4](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L38-L42)) |
| **Later alternatives** | Not defined | Not defined | The target asks whether any transition leaves $w$; X8 separately supplies their count as extra data ([target](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L56), [X8](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L322)). No second step is modeled | The tokens admissible for $T(S,r)$. A second token is tested on the new order ([D12](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L979)) |
| **Target under test (not necessarily recoverable)** | Input separation (only if jointly injective), or preservation of distinctions made by the full family ([P1, P2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L146-L176)). Reconstruction is excluded ([limits](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L216-L222)) | A declared property invariant under $\cong_{\mathcal M}$, for example acyclicity; the property need not be identifiable ([definition](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L249), [candidate](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L306-L318)) | Whether $w$ is terminal ([target](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L56)) | Any stated quantity $q(S,r)$: the original, the token, whether a change occurred, or a single relation ([D7](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L51)) |
| **Permitted decoder data** | No decoder is defined. For the comparison: the output of the named map, with the family fixed and known | One complete view at one root, its truncations, the class and the meaning of the reading ([D5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L189)) | No decoder is defined. Determination is relative to $B$ only | D1–D6 always, plus exactly what the chosen row lists ([D7](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L51), [rows](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L622-L638)) |

For genuine-history recovery, RCDS-013 has a separate ladder B1–B4: the decoder knows named endpoints and the promise that every step changed the order; the listed additional information depends on the row. This is not a promise for arbitrary D12 histories, which may include identity steps ([D9, D10](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L88-L99)).

### Ledgers

Each entry is **supplied** (put in from outside), **derived** (fixed by supplied items), **realized** (an outcome), **bookkeeping** (a naming or proof device) or **excluded** (named by the record as not used). The third column says whether the item is available in the declared access. “Supplied” never implies “available”.

**RCDS-006**

| Class | Item | Available? | Where |
| --- | --- | --- | --- |
| Supplied | $V$, $I$, $W_i$, $T_i$ | Fixed for the whole comparison; not part of an output | [D1, D2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L22-L23) |
| Supplied | The input vector | Not directly supplied in the comparison. The output may determine the input for an injective map | [D5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L26) |
| Supplied | The subfamily $J$ | Named with the map. P2 shows that a suitable $J$ exists and supplies no effective or unique choice of it | [P2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L154-L176) |
| Derived | The output $T_J(v)$ | Yes; this is the reading | [D3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L24) |
| Derived | $K_J$ and its dimension | From the family, not from any one output | [D4](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L25) |
| Realized | None | – | – |
| Bookkeeping | The stages $J_0,J_1,\ldots$ in the P2 argument | No. They are proof steps, not a history | [P2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L154-L176) |
| Excluded | An observer, state reconstruction, simultaneous observation, effective selection of $J$, resources, physical horizons | No | [limits](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L216-L222) |

**RCDS-011**

| Class | Item | Available? | Where |
| --- | --- | --- | --- |
| Supplied | $U$, $E$ and the size $n$ | No | [ledger](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L191-L202) |
| Supplied | The class: finite, connected, simple, $n\ge2$ | Yes, as a known premise and not as something read | [D2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L183) |
| Supplied | The ports $f_u$ | Only as edge labels in the view | [ledger](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L191-L202) |
| Supplied | The root $v$ | As the root of the view, without its name in $U$ | [D2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L183) |
| Derived | The complete view, every truncation $\mathcal O_k$, the quotient $Q(t)$ | Yes; each is a function of the one reading | [D5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L189), [quotient](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L281-L289) |
| Derived | The set $A(D)$ of distinct views from all roots | Yes, by inference from one view. This is not access to other roots | [comparisons](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L253-L265) |
| Realized | None | – | [time](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L541-L556) |
| Bookkeeping | Integer vertex names; the walk tuples and their endpoints; depth $k$ as a length | Names and endpoints no; depth is a choice of truncation, not a time | [D3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L185), [D5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L189) |
| Excluded | An endpoint-equality oracle, a second root, the multiset of views, the full graph, a represented observer, time | No | [D5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L189), [ledger](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L191-L202) |

**RCDS-012.** With no reading declared, “available” here means “part of the baseline $B$”.

| Class | Item | Available? | Where |
| --- | --- | --- | --- |
| Supplied | $(Q,A,R)$, the mark $v$, the label $a$ | Yes; together they are $B$ | [pilot](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L49-L56) |
| Derived | The labels enabled at $v$, the successors $R_a(v)$, and which vertices are terminal | Yes, as functions of $B$ | [items](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L31-L41) |
| Realized | The successor $w$ | **No.** It belongs to the full model only | [items](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L31-L41) |
| Derived | The target “$w$ is terminal” | Not in general. It needs $w$ as well as $R$ | [observation](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L73) |
| Bookkeeping | Vertex names, up to a bijection that keeps every label fixed | Label names are not bookkeeping: they stay fixed in the comparison | [comparison](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L58) |
| Excluded | A selection rule, a probability law, a seed, a reading, agency, time | No | [items](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L31-L41), [no reading](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L343-L351) |

**RCDS-013**

| Class | Item | Available? | Where |
| --- | --- | --- | --- |
| Supplied | The carrier $U$ | Yes in the named rows. In the unnamed row A1 only the result's type is given, which fixes its size | [inventory](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L622-L624) |
| Supplied | The original order $S$, for a single step | No, except in A3; in A7 only its reading $O_H(S)$ | [rows](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L67-L78), [A7](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L818-L819) |
| Supplied | The rules $\mathrm{Adm}$ and $T$ | Yes, always | [D7](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L51) |
| Supplied | The marks $H$ | Yes, where a reading is used. They may not depend on $S$, $r$ or the result | [D11](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L794) |
| Realized | The token $r$ | No, except where the row supplies it: A4, and A6 as a control | [rows](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L67-L78) |
| Derived | The result $T(S,r)$ | A1 supplies its isomorphism type only; A2–A4 and A6 supply the named result. A5 and A7 supply its reading | [rows](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L67-L78) |
| Derived | The fibre, meaning all pairs with the same result | As a set, from the named result and the rule. Which member is actual is not given | [forward map](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L610-L620) |
| Supplied | Exactly one admissible realization took place; optionally “the structure changed” | The first is always known for single-step recovery; the second only where explicitly supplied as side information | [inventory](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L622-L638) |
| Bookkeeping | The position of a step in a history | Not supplied by B1–B4. It has no duration or date, and supplying positions of retained stages is event-log information | [D12](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L979-L983), [D10](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L90-L99) |
| Excluded | A selector from the primary realization rule, a built-in event record, physical time, and an outcome-dependent mark | No under the primary rule/access; separately supplied selector or retained information is a declared control, not intrinsic memory | [D6](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L49), [X8](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L898) |

### Distinctions the ledgers must keep

| Do not confuse | With | Recorded example |
| --- | --- | --- |
| A direct reading | Full access | RCDS-011 separates the view from the control $\mathcal O_{\mathrm{full}}$ ([controls](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L204-L211)). In RCDS-013 even the full result is not full access: for an actual single-step result, the named result alone never fixes the original, and it fixes the named token exactly when it contains one related pair (unnamed recovery uses M4) ([M3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L654-L656)) |
| A joint observation | An observer | $T_J$ is a tuple of outputs, with no observer model ([D5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L26)). $O_H$ is given to a decoder; no marked element is said to know it ([D11](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L805-L810)) |
| Equality | Equivalence up to symmetry | In RCDS-013 two separate named readings combine, but unnamed ones need not ([X9](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L899)). In RCDS-011 equal views do not imply isomorphic graphs ([determination](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L242-L247)) |
| Permission | Selection | In general $R_a(v)$ does not fix $w$ ([K1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L79)). $\mathrm{Adm}$ does not select $r$ ([D6](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L49)). Allowing every root selects none ([selection](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L471-L475)) |
| Information kept from before | Information in the later state | Only RCDS-013 has both. The kept reading $O_H(S)$ is an extra assumption, not something the rule provides ([retention](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L902-L911)) |

### Distinct kinds of variation

These are different comparisons. None can stand in for another.

| What varies | RCDS-006 | RCDS-011 | RCDS-012 | RCDS-013 |
| --- | --- | --- | --- | --- |
| **Only the input, under a fixed observation rule** | Two vectors, one $T_J$ | Two pointed graphs, one $\mathcal O$ ([cycles](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L204-L211)) | No reading. The parallel is two full models with one baseline ([K1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L79)) | Two pairs $(S,r)$, one access row |
| **The vantage** | Not defined | Another root of one graph ([Phase 4](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L477-L500)) | Another mark, same $S$ and $C$ ([K5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L83)) | Another mark on the same results ([X1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L891)) |
| **The structure** | Not varied; $V$ and the family are fixed | A different graph, supplied by the modeler | A different $(Q,A,R)$, supplied by the modeler ([K2, K3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L80-L81)) | Either a different supplied order, or the **same** model carried from $S$ to $T(S,r)$ |
| **The update or selection rule** | No update or selection rule defined | No update rule; a hypothetical root selector is discussed and not adopted ([selection](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L471-L475)) | A resolution rule for $w$ is imposed ([X5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L319-L326)) | Another update, such as one that removes or reverses pairs ([W4, W5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L553-L554)) |
| **The access map or signature** | Another subfamily $J$ changes the joint map | A truncation, the unmarked quotient or a control signature ([controls](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L380-L389)) | An extra datum: $B$ becomes $(B,E)$ ([definition](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L293-L299)) | Another access row |
| **The value of a fixed reading** | Outputs can agree or differ on distinct inputs for one fixed $T_J$ ([P1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L146-L152)) | Views can agree or differ across pointed models with fixed $\mathcal O$ ([controls](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L204-L211)) | Not applicable: no reading; baseline values can differ ([K4–K5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L82-L83)) | A fixed $O_H$ may give equal or different readings before and after one realization ([A7, Y5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L818-L819)) |

**Why they are not interchangeable.**

- *Vantage is not structure.* Moving the root of a fixed graph can change the reading while the graph stays the same ([audit](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L359-L370)).
- *Structure is not reading.* In RCDS-013 the order can change while a reading stays the same ([X6](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L896)), and a relation can become visible without being new ([X5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L895)). A changed *value* of one readout is not a changed readout.
- *Rule is not information.* Imposing a rule on RCDS-012 shrinks the class of models. It does not add a datum to the original class ([X5, X7](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L319-L326)).
- *One rule's facts are not another's.* In RCDS-013, “a changed result is never isomorphic to the original” holds for the add-only rule and fails for others ([W4, W5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L553-L554)).
- *Readout is not vantage.* Changing $J$ in RCDS-006 replaces the map on one fixed domain. No position in the space is involved.

**Why a mark or a reading is not a self-inclusive observer.** Where defined, a mark is externally specified as part of an input or a reading convention, and a reading is a value of a declared map. The models do not represent an observer subsystem that stores that value as its own state. RCDS-006 has no mark and RCDS-012 has no observation map. RCDS-011 says that a self-inclusive model would need a part of the structure that encodes a reading, and typed relations between the states of the whole and of the observer. It has neither ([decision](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L173-L177)). RCDS-012 calls its mark external and not a represented observer ([Perspective](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L27)). RCDS-013 uses “observer” for a marked element and nothing more ([D11](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L805-L810)). RCDS-006 has no observer model at all ([D5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L26)). Giving more access does not change this, because a larger reading is still only a value. This is a limit of these four models. It does not say that self-inclusive models are impossible.

### Comparison test

This is local comparison vocabulary. It is the common form of tests the records already state. It is not a theorem and not evidence that the models coincide.

Fix one record, a class $X$ of admissible inputs, an access map $\alpha$ on $X$, a target $q$ on $X$, and a stated comparison for the values of each.

- **Refuted.** Two inputs in $X$ with equal $\alpha$ and different $q$ show that $\alpha$ does not determine $q$ on $X$.
- **Identifiable.** $q$ is identifiable on $X$ when it is constant on every reading class, that is, on every set of inputs in $X$ with one value of $\alpha$. Constancy on a single nonempty class establishes determination for that data value, not class-wide determination by itself.

One agreeing pair establishes nothing. Changing $X$, $\alpha$, $q$ or a comparison gives a different question.

| | RCDS-006 | RCDS-011 | RCDS-012 | RCDS-013 |
| --- | --- | --- | --- | --- |
| $X$ | $V=\mathbb R^2$, with the two coordinate maps | $\mathcal M$ | $M_0$ | Admissible pairs $(S,r)$ on a fixed $U$ |
| $\alpha$ | The first coordinate $T_1$ | The complete view | The baseline $B$ | The named result (A2) |
| Comparison for $\alpha$ | Equality | Rooted label-preserving isomorphism | Equality, or a label-fixing bijection | Equality |
| $q$ | The input vector | Number of vertices | “$w$ is terminal” | The original $S$ |
| Refuting pair | $(0,0)$ and $(0,1)$ ([P3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L178-L182)) | The four- and five-cycle with cyclic ports ([control](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L204-L211)) | $w=1$ and $w=2$ in K1 ([K1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L79)) | One relation $a\prec b$, reached from itself or from no relations ([Z1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L721)) |
| What is determined instead | The input, from both maps together ([P3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L178-L182)) | Acyclicity, from the same view, by an elementary argument ([argument](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L380-L411)) | The same target on the unique-successor class, which is a **different** $X$ ([restrictions](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L91-L95)) | Whether a change occurred, once $S$ is also supplied; this is a **different** $\alpha$ ([A3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L632)) |

**Checks against leakage.** These apply to every use of the test in S2 and S3.

1. State $\alpha$ before $q$, and list everything in it. A promise such as “finite”, “connected” or “the structure changed” is part of the question: it restricts $X$ or adds to $\alpha$.
2. If $q$ is itself a component of $\alpha$, is encoded by a selected mark, or is supplied by construction merely to guarantee determination, record an answer-encoding control rather than an explanatory result. Legitimately supplied side information is not automatically leakage; state its provenance and scope. The records' own controls of this kind are $\mathcal O_{\mathrm{full}}$ ([011](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L204-L211)), K8 and X6 ([012](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L86), [012](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L320)) and A6 and X8 ([013](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L78), [013](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L898)).
3. In RCDS-012 any sufficient extra datum already fixes the target once $B$ is known ([consequence 2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L306)). Sufficiency alone is therefore not an explanation.
4. Use a target that respects the comparison. A vertex name is not a target in RCDS-011. An element name is not one in the unnamed rows of RCDS-013.

In the refuting-pair rows above, none of the access maps directly supplies its target. The separate positive-control row can change the target, data map or class; these are different questions. In RCDS-012, $q$ is a property of the one item that $B$ omits. That record says so itself ([omission](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L213-L231)).

### Purported correspondences

A typed correspondence is called *exact* only if types, quantifiers, information and equivalences all match. C1 is exact solely at the schematic level of the test, not an exception that establishes a typed correspondence. *Partial analogy* means that some match and the mismatch is named. *Incompatible* means that identifying the two would contradict a definition. *Not applicable* means that one side has no such object.

| # | Correspondence | Verdict | Types | Quantifiers | Information | Equivalences |
| --- | --- | --- | --- | --- | --- | --- |
| C1 | The test “equal data force equal values” in all four ([006](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L26), [011](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L249), [012](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L43), [013](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L51)) | **Exact schematic form only (not a typed correspondence).** Already recorded in S0. It carries no theorem | A set, a data map and a target map each time | All pairs in the declared class | Whatever that record declares | Whatever that record declares |
| C2 | Joint output $T_J$ (006) and joint named reading $O_H$ (013) ([D3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L24), [Y1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L825-L832)) | **Partial analogy.** No kernel or dimension bound transfers ([audit](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L913-L927)) | Families of maps on one domain; linear in 006 only | Fixed family in both | In 013 the part shown depends on the order | Equality in both; fails for unnamed readings ([X9](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L899)) |
| C3 | An index $i$ (006) and a root $v$ (011) ([D2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L23), [D2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L183)) | **Incompatible** | $i$ picks a map; $v$ is part of the input | One input under several maps, against several inputs under one map | Several outputs may be joined; a second root is not allowed | No common index of roots, since names are not visible |
| C4 | The view from a root (011) and the reading from a mark (013) ([D3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L185), [D11](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L794-L803)) | **Partial analogy** | Pointed structure to a derived description | All admissible marks in both | The view covers all walks from the root; $O_h$ stops at the past of $h$ | Isomorphism in 011; equality of named readings in 013 |
| C5 | The marks of 011, 012 and 013 ([011](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L183), [012](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L27), [013](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L794)) | **Partial analogy.** Admissibility in 013 does not mention the mark | Elements of the carrier; one in 011 and 012, a set in 013 | Any element or nonempty family allowed | In 011 and 013 the structure together with the mark determines what is read; in 012 the transition structure and mark determine enabled labels, and the selected label further restricts successors | Carried along by renaming |
| C6 | Permitted successors (012) and admissible tokens (013) ([012](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L71-L73), [013](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L36)) | **Partial analogy.** 012 first fixes a label; 013 has one stage | A set of vertices; a set of ordered pairs | Never empty on $M_0$; can be empty in 013, on a one-element carrier | Neither says which one occurs | Both transported by renaming |
| C7 | The label $a$ (012) and the token $r$ (013) ([012](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L29), [013](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L34-L42)) | **Incompatible.** Choice in 012 is not the realization in 013 | A label; a pair of elements | $(S,v,a)$ can leave several successors; $(S,r)$ gives exactly one result | $a$ is in the baseline; $r$ is hidden in most rows | – |
| C8 | The successor $w$ (012) and the token $r$ (013) ([012](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L54), [013](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L49)) | **Partial analogy.** $w$ leaves the transition structure unchanged; $r$ specifies the input to the order-update rule, which may genuinely change the order or act as the identity. 013 names the rule that would make them alike, and excludes it ([N2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L197)) | A vertex; a pair | One per full model in both | Both supplied by the modeler and left out of the main data | Both transported by renaming |
| C9 | The successor $w$ (012) and the new order $T(S,r)$ (013) ([012](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L54), [013](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L38-L42)) | **Incompatible** as successor states | A vertex of an unchanged transition structure; a successor order on the same carrier (possibly unchanged) | – | – | – |
| C10 | Later alternatives in 012 and in 013 ([target](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L56), [D12](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L979)) | **Partial analogy.** The same relation inspected at $w$, against the same rule applied to the successor order | Transitions leaving $w$; tokens admissible for $T(S,r)$ | The terminality test is evaluated at $w$; no second transition is taken. In 013, any finite admissible composition | In 012 the target is only whether the set of outgoing transitions is empty (X8 separately supplies its count), not the full allowed set; 013 does not study recovery of the later allowed set from a pointed reading | – |
| C11 | The members of an equal-data class ([006](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L146-L152), [011](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L247), [012](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L73), [013](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L610-L620)) | **Partial analogy.** The classes have the same form and different meanings | Inputs (006); pointed graphs (011); permitted outcomes (012); possible pasts (013, from a result) | All members of one class | The class alone never says which member is actual, unless it has only one | As in each record |
| C12 | An extra datum $E$ (012) and side information (013) ([012](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L293-L307), [013](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L622-L638)) | **Partial analogy**, as 013 itself notes ([audit](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L931)) | A function on full models; listed items for a pair $(S,r)$ | All of $M_0$; the stated row | Both must be counted | $E$ must respect relabeling; named rows use equality |
| C13 | The baseline (012) and a reading (006, 011, 013) | **Incompatible** beyond C1: 012 separates $B$ from any reading $O$ ([012](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L45)) | Both are maps on the inputs | – | $B$ is specified data that nobody is said to observe | – |
| C14 | Depth $k$ (011), stage of the P2 argument (006) and position in a history (013) ([011](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L189), [006](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L154-L176), [013](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L979-L983)) | **Incompatible.** None is a time, and they are not one another | Length of a walk; proof step; place in a composition | – | – | – |
| C15 | A kept earlier reading (013) and anything in 006, 011 or 012 ([A7](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L818-L819)) | **Not applicable.** The other three have no before and after | – | – | – | – |
| C16 | What a mark can read and which steps may come next, in any record | **Unresolved within the checked primary records.** 006 and 011 have no steps and 012 has no reading. For 013, the full state and supplied rule fix eligibility; determining the later allowed set from a pointed reading is [not examined as a systematic question in the checked passages](#overlap-table) and is not an S1 task | – | – | – | – |

### S1 gate: does a meaningful comparison survive?

**Yes, narrowly.** The stop condition asks whether the ledger shows only the shared test C1. Four typed differences remain, and C1 does not express them:

1. **What a mark does (C5).** Together with the supplied structure, it determines the reading in RCDS-011 and RCDS-013; in RCDS-012 it determines enabled labels relative to the structure, and the chosen label further restricts outcomes. “Perspective” is therefore not one notion across the records.
2. **What is left open (C11).** The same kind of ambiguity is about the input, the whole model, the outcome or the past, depending on the record.
3. **How an outcome arises (C6–C8).** RCDS-012 separates permission, choice and realization. RCDS-013 has permission and realization only. The word “choice” must not be carried from one to the other.
4. **What changes afterwards (C9, C10).** In RCDS-012 the transition structure stays as it is and the target concerns one of its vertices. In RCDS-013 the successor is itself an order and may be genuinely transformed or equal to the original.

These are differences between definitions. They are elementary, no novelty is claimed, and they are not findings about any wider structure.

**What did not survive.** The checked object-level comparisons are partial, incompatible or not applicable; none establishes a theorem transport. No primary record studies identification of the later allowed-step set from a pointed reading as a systematic target. The full named successor plus the declared rule in RCDS-013 does determine that set; the expansion comparisons and RCDS-020 examples in S0 remain separate. A single chain through all four records would be a forced fit, as [S0 already said](#proposed-synthesis-question).

**Consequences for later phases.** None is started or authorized here.

- S2 ([#500](https://github.com/cdcavell/RCDS/issues/500)) can use C1, C2, C4, C5, C11, C12 and the leakage checks. It must treat RCDS-012 as a case without a reading.
- S3 ([#501](https://github.com/cdcavell/RCDS/issues/501)) has outcomes in RCDS-012 and RCDS-013 only. Anything about change in RCDS-006 would come from its expansion, which has no independent review open.
- The [scheduling recommendation](#scheduling-and-review-priority) stands: S2 and S3 are better after the independent reviews, and possible before them if every row carries its provisional status.

### Acceptance items of #499

| Item | Answer |
| --- | --- |
| Typed vocabulary table and separate ledgers for all four records, with negative entries | [Typed vocabulary](#typed-vocabulary), [ledgers](#ledgers) |
| No target leakage, undefined term or hidden extra information | [Leakage checks](#comparison-test); promises and side information are listed in the ledgers. Checked by the drafting assistant only |
| Every symbol and analogy has a locator and a limitation | [Schematic notation](#schematic-notation), [purported correspondences](#purported-correspondences) |
| Stop and refer to S4 if nothing meaningful survives | [Gate](#s1-gate-does-a-meaningful-comparison-survive): not triggered, and the margin is stated |

**Review dependency.** The typing used here falls under #89 scope A, #276 scope B, #312 scope B and #315. As [S0 notes](#review-scopes-and-dependencies), #315 does not name every statement of RCDS-013 individually. Here that includes M1, M3 and Y1; coverage must be checked claim by claim, not inferred from closure. Scope D checks specimen typing/fidelity and does not constitute independent proof review for every D1–D12 argument. If a review corrects a definition, the matching entries must be corrected.

**Not done, by the boundary of #499.** No source search, proof, computation, expansion or activation. No disposition, review scope or gate changes. The README, research status, site pages, preprint and laboratory are unchanged, because presentation belongs to S5.

## Phase S2: distinguishability, recovery and sufficiency (issue #500)

**Date:** 2026-12-29, for [#500](https://github.com/cdcavell/RCDS/issues/500). **Planning only; not independently reviewed.** The maintainer instructed this phase on 2026-12-29. It collects conditions, examples and failures that the records already contain. It adds no example, proof, computation, source or target. The cited records are unchanged since the [evidence baseline](#evidence-baseline), so the same pinned commit is used. Terms are those of [Phase S1](#phase-s1-vocabulary-and-access-ledger-issue-499).

**Question for this phase.** What can be observed or determined from a declared internal description?

### S2 result in brief

- **There is no single answer across the records.** Each one gives a condition for its own class, data and target. The conditions have different content and none carries over.
- **A property can be settled while the whole is not.** This is recorded in all four, for four different reasons.
- **More information helps only if it separates the cases that matter.** Each record has an example where extra data help and one where they do not.
- **RCDS-012 is about specified data, not observation.** Its baseline fails to settle its target because the realized successor is left out. Putting it back answers the question by definition and discovers nothing.
- **Every row below keeps its provisional or planning status.** All four independent reviews are open.

### Condition matrix

The matrix is split into two tables per record so that it can be read. The heading names the model, and rows with the same number belong together. The first table gives the data, target, condition and witness. The second gives the input class, source, classification, review gate and transfer limitation.

The answers use these words. **Determined**: the target is constant on every equal-data class of the stated input class. **Not determined**: a recorded pair refutes that. **Conditional**: it holds exactly, or as far as recorded, under the stated condition. **Control**: the data contain or were given the answer. **Unresolved**: the record leaves it open. **Not applicable**: a needed object is missing. Some conditions concern one data value, for example one result; they settle the target there and not on the whole class.

#### RCDS-006: linear readings of a vector

| Row | Accessible data | Target | Answer and condition | Witness |
| --- | --- | --- | --- | --- |
| 6a | The joint output $T_J(v)$ | The input vector | **Conditional.** Determined exactly when the common kernel $K_J$ is zero | Holds: the two coordinate maps together. Fails: maps $a_ix$ with $a_i\ne0$ only, where $(0,0)$ and $(0,1)$ agree |
| 6b | The joint output of a subfamily, $T_J(v)$ | Every distinction the full family makes | **Conditional.** Determined when $K_J=K_I$. Some finite $J$ with at most $n-\dim K_I$ maps achieves this | In the infinite family $x+ty$, the maps for $t=0$ and $t=1$ suffice |
| 6c | One coordinate alone, then both | The input vector | **Not determined** by either alone; **determined** by both | $(0,0)$ with $(0,1)$ for the first; $(0,0)$ with $(1,0)$ for the second |
| 6d | Any finite set of coordinates of a finitely supported sequence | The sequence | **Not determined**, although all coordinates together determine it | A unit vector at a coordinate that was left out |

| Row | Input class | Source | Classification | Review gate | Why it does not transfer |
| --- | --- | --- | --- | --- | --- |
| 6a | Any real vector space with a fixed family of linear maps | [P1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L132-L152), [case 2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L192) | Output calculation derived from local definitions; zero-kernel criterion a provisional reproduction; the failure is a counterexample | #89 A; case #89 C | It needs subtraction and linear maps. Graphs, transition systems and orders have neither here |
| 6b | Finite-dimensional $V$, any family | [P2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L154-L176), [case 3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L194) | Provisional reproduction; the bound is *proved, source not located* | #89 B; case #89 C | It counts drops in dimension. The other records have no dimension |
| 6c | $V=\mathbb R^2$ | [P3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L178-L182) | Derived from local definitions | #89 C | It is an example in one space, not a rule about joint readings elsewhere |
| 6d | Infinite-dimensional; **outside** the class of RCDS-006 | [case 5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L198) | Counterexample to dropping finite dimension | #89 C | A boundary test. It does not refute 6b |

P2 shows that a suitable finite subfamily exists. It gives no effective way to find one, no unique choice and no smallest one in general ([P2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L154-L176)).

#### RCDS-011: one rooted view of a graph

| Row | Accessible data | Target | Answer and condition | Witness |
| --- | --- | --- | --- | --- |
| 11a | One complete walk view | Number of vertices; the whole pointed graph | **Not determined** | The four- and five-cycle with cyclic ports |
| 11b | One complete walk view | Whether the graph has a cycle | **Determined**, by an unreviewed elementary argument. Finiteness and connectedness must be supplied | Values differ on the two-vertex path and the four-cycle. Without either premise it fails: the infinite path; the path beside a separate cycle |
| 11c | One complete walk view | The same, by the direct quotient formula | **Unresolved.** This is the unselected candidate; the formula was not reproduced | The hand controls agree with it, which is not a proof |
| 11d | The view cut at one fixed depth $k$ | Whether the graph has a cycle | **Not determined** on the class. For a tree, the cut at its greatest distance from the root settles it. For a graph with a cycle, no finite depth does | For each $k$, a path with $2k+4$ edges and the four-cycle |
| 11e | All distinct views from every root | Number of vertices | **Not determined.** One complete view already gives this set | The same two cycles |
| 11f | All views with their multiplicities | Number of vertices; the unrooted graph | Size **determined** by counting; the graph **not determined** | $K_{3,3}$ and the triangular prism, six equal views each |
| 11g | The full pointed graph | Any invariant property | **Control.** Determined by definition | $\mathcal O_{\mathrm{full}}$ |
| 11h | The labeled graph without a root | One vertex, picked by a rule that respects symmetry | **Not possible** on the whole class | Rotation of the cyclic four-cycle moves every vertex |

| Row | Input class | Source | Classification | Review gate | Why it does not transfer |
| --- | --- | --- | --- | --- | --- |
| 11a | $\mathcal M$ | [control](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L204-L211), [determination](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L242-L251) | Hand control | #276 B and C | It rests on walks that cannot see when they return to a vertex |
| 11b | $\mathcal M$ | [argument](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L402), [premises](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L310-L313) | Local planning argument | #276 C | It uses walks that never reverse at once in a finite connected graph |
| 11c | $\mathcal M$ | [candidate](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L306-L334) | Source-supported candidate, not selected and not activated | #276 A and C | It is known graph mathematics about this one signature |
| 11d | $\mathcal M$ | [fixed depth](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L393-L400), [least depth](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L500) | Local planning argument with hand controls | #276 C | Depth is walk length. It is not a number of maps, steps or moments |
| 11e | $\mathcal M$ | [comparisons](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L253-L265), [controls](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L380-L391) | Hand control | #276 B and C | It uses connectedness: every other root is reached by some walk |
| 11f | $\mathcal M$, with **extra** access | [controls](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L390), [witness](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L404-L411) | Hand control | #276 C | The multiplicities are not in the declared access |
| 11g | $\mathcal M$, with **extra** access | [control](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L209-L210) | Observation-restating control | #276 B | It answers by supplying everything |
| 11h | All bases without a root | [symmetry](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L471-L475) | Hand obstruction | #276 C | It concerns a hypothetical selector on the whole class. Restricted classes or added data can allow one |

#### RCDS-011 expansion: two descriptions of one oriented tree

These rows come from a closed expansion with disposition C0. They are used as overlap controls. **No independent review is open for them.**

| Row | Accessible data | Target | Answer and condition | Witness |
| --- | --- | --- | --- | --- |
| 11i | The walk view of the tree | The undirected tree; the directions | The tree **determined**; the directions **not determined** | HW8 and HW9: one edge, two directions |
| 11j | The walk view alone | The number of edges coming into the mark | **Not determined** in general. **Conditional:** determined when exactly one edge is promised to leave the mark | Fails: HW8 and HW9. Holds under the promise: HW8, HW5 and HW10, with values 0, 1 and 2 |
| 11k | The walk view and the marked past, together | How many elements come after the mark | **Not determined**, even under the promise | HW11 and HW12 |

| Row | Input class | Source | Classification | Review gate | Why it does not transfer |
| --- | --- | --- | --- | --- | --- |
| 11i | Oriented finite trees $\mathcal W$ | [PS3, PS4](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-expansion-preliminary-definitions.md?plain=1#L149-L160), [HW8, HW9](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-expansion-preliminary-definitions.md?plain=1#L354-L355) | Derived from local definitions | None opened | It needs a tree. On all of $\mathcal M$ the view does not fix the graph (11a) |
| 11j | $\mathcal W$; then the promised class $\mathcal W_1$ | [implications](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-expansion-preliminary-definitions.md?plain=1#L376-L388), [HS2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-expansion-preliminary-definitions.md?plain=1#L419-L426) | Derived from local definitions; counterexample | None opened | The promise supplies the missing number. It is edge counting |
| 11k | $\mathcal W_1$ | [HW11, HW12](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-expansion-preliminary-definitions.md?plain=1#L357-L358), [closeout](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-expansion-preliminary-definitions.md?plain=1#L743) | Counterexample | None opened | It shows that two complete readings of these kinds can still miss something, not that all pairs of readings do |

#### RCDS-012: does the baseline settle the target?

“Accessible data” means specified data here. No reading is declared.

| Row | Accessible data | Target | Answer and condition | Witness |
| --- | --- | --- | --- | --- |
| 12a | The baseline $B$: transitions, mark, chosen label | Whether the realized successor $w$ is terminal | **Not determined** on $M_0$ | K1: one baseline, $w=1$ terminal and $w=2$ not |
| 12b | $B$ | The same | **Conditional.** Determined over a baseline exactly when its permitted successors are all terminal or all nonterminal | K3: the target is settled although $w$ is not. K2: one successor |
| 12c | $B$ and an extra datum $E$ | The same | **Conditional.** Determined exactly when, over every baseline, $E$ separates terminal from nonterminal permitted successors | Fails: X2 varies but is irrelevant; X3 is relevant but not enough. Holds: X8, the number of transitions leaving $w$ |
| 12d | $B$ and $w$ | The same | **Control.** The omitted outcome is supplied | X4, K6 |
| 12e | $B$ and the target itself | The same | **Control.** The answer is supplied | X6, K8 |
| 12f | A reading from the mark | The same | **Not applicable.** No reading was declared, and this part was not run | – |

| Row | Input class | Source | Classification | Review gate | Why it does not transfer |
| --- | --- | --- | --- | --- | --- |
| 12a | $M_0$ | [K1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L79), [sufficiency](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L213-L215) | Derived from local definitions; hand control | #312 B | The gap is one omitted component. In RCDS-006 and RCDS-011 no outcome is omitted |
| 12b | $M_0$, one baseline at a time; or the **smaller** classes of K2 and K3 | [observation](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L73), [K2, K3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L80-L81), [restrictions](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L91-L95) | Derived from local definitions; hand control | #312 B | Restricting the class changes the question. Uniform successors assume the answer |
| 12c | $M_0$ | [criterion](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L303-L307), [X2, X3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L316-L317), [X8](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L322) | Derived from local definitions; hand control | #312 C | Any sufficient $E$ fixes the target once $B$ is known, so sufficiency explains nothing |
| 12d | $M_0$ | [K6](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L84), [X4](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L318) | Hand control | #312 B and C | Ordinary outcome information |
| 12e | $M_0$ | [K8](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L86), [X6](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L320) | Hand control | #312 B and C | Answer encoding |
| 12f | $M_0$ | [observation](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L343-L351) | Not run; not a negative finding | #312 C | There is nothing to compare |

**Choice is not outcome.** In K1 the chosen label is $a$ in both models, and it is part of the baseline. The realized successor differs. Knowing which alternative was chosen is therefore not knowing what occurred ([definitions](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L29-L41)). Supplying $w$, or a rule that gives it, closes the gap because the target is a property of $w$. It is no discovery, and RCDS-012 draws no conclusion about a further ingredient from it ([synthesis](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L339-L341)).

#### RCDS-013: recovery after one step, as a bounded contrast

The step rule and the fact that exactly one realization took place are always known. $R$ is the result and $m\ge1$ is its number of related pairs. Named comparison is used. Only recovery that the record already states is listed; how the structure changes belongs to S3.

| Row | Accessible data | Target | Answer and condition | Witness |
| --- | --- | --- | --- | --- |
| 13a | The named result $R$ | The original; whether anything changed | **Not determined**, for every result | Z1: $a\prec b$, reached from itself or from no relations |
| 13b | $R$, and the information that it changed | The original and the token | **Conditional.** Both determined exactly when $m=1$ | Holds: Z4. Fails: the chain, from E2 or E3 |
| 13c | $R$ | Whether one related pair of $R$ was already in the original | **Conditional.** Certain exactly when no covering pair lies on every cover chain between its ends | Z6: one old relation is certain while the original and the token stay open |
| 13d | The reading $O_h(R)$ from **one** mark, with change known | The original and the token | **Not determined** for three or more elements | X2, from $b$ or from $c$ |
| 13e | The joint reading from $b$ and $c$, with change known | The same | **Determined** in this example | X2, from both marks |
| 13f | $O_h(R)$ | Whether one related pair of $R$ was already in the original | **Conditional.** As 13c for pairs whose later element is visible; never for the others | X4: the same trace is certain from $d$ and invisible from $b$ |
| 13g | Readings before and after, when they differ | The token; the original | Token **determined**. **Conditional** for the original: exactly when all of $U$ is visible afterwards | X5, where both are recovered |
| 13h | Readings before and after, when they are equal | Whether anything changed | **Conditional.** Settled exactly when all of $U$ is visible | X6: a change that $c$ does not see |
| 13i | $R$ and a record of the token | The token | **Control.** The answer is supplied | A6 |

| Row | Input class | Source | Classification | Review gate | Why it does not transfer |
| --- | --- | --- | --- | --- | --- |
| 13a | All admissible pairs $(S,r)$ on a fixed $U$ | [M3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L654-L656), [Z1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L721) | Derived from local definitions; counterexample | #315 (M3 not named individually) | It rests on steps that can change nothing |
| 13b | Pairs whose step changed the order | [M3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L654-L656), [E2, E3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L184-L185), [Z4](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L724) | Derived from local definitions; hand example | #315 (M3 not named individually) | “It changed” is counted as extra information |
| 13c | As 13a | [M5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L680-L682), [Z6](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L726) | Derived from local definitions; counterexample | #315 (M5 not named individually) | It uses covering pairs and an add-only rule |
| 13d | As 13b, one mark, $n\ge3$ | [Y3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L843-L853), [X2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L892) | Derived from local definitions; counterexample | #315 C | The reading is the past of a mark in an order |
| 13e | The one result of X2 | [X2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L892) | Positive control in one example | #315 C, through Y3 | It resembles 6c in form only. Y3 states when any family recovers |
| 13f | As 13a, one mark | [Y4](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L855-L860), [X4](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L894) | Derived from local definitions; counterexample | #315 (Y4 not named individually) | Survival, visibility and certainty are separate there |
| 13g | As 13a, with a kept reading | [Y5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L862-L871), [X5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L895) | Derived from local definitions; counterexample | #315 C | The kept reading is an added assumption |
| 13h | As 13a, with a kept reading | [Y5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L862-L871), [X6](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L896) | Derived from local definitions; counterexample | #315 C | As 13g |
| 13i | As 13a | [A6](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L78), [inventory](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L635) | Control | – | Answer encoding |

### A property without the whole

| Record | Settled | Still open | Reason in that model |
| --- | --- | --- | --- |
| RCDS-006 | All distinctions of the full family, from one map of a redundant family ([case 2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L192)) | The input vector | The full family has a nonzero common kernel, so there is less to preserve |
| RCDS-011 | Whether there is a cycle (11b) | The size and the graph (11a) | The walks show whether one can go on forever without reversing, not where one returns |
| RCDS-012 | Terminality, on a uniform baseline ([K3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L81)) or with X8 ([X8](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L322)) | Which successor occurred | Different successors share the property |
| RCDS-013 | That one relation was already there ([Z6](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L726)) | The original and the token | Every possible original contains that relation |

The common part is only that a coarser target can be constant where a finer one is not. The reasons differ, and none gives a rule for the other three.

### When information changes and the structure does not

In every row here the model is held fixed and only the data about it change. The target keeps its value. What changes is which other models remain compatible with the data.

| Record | Extra data that help | Extra data that do not |
| --- | --- | --- |
| RCDS-006 | The second coordinate (6c) | Another copy of the same map, or another multiple of it ([cases 2 and 6](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L192-L206)) |
| RCDS-011 | More depth, for a tree (11d). Multiplicities, for size (11f) | More depth or all distinct views, for the size of the two cycles (11a, 11e) |
| RCDS-011 expansion | The promise of one outgoing edge (11j) | Both complete readings together, for what comes after the mark (11k) |
| RCDS-012 | X8, or the successor itself (12c, 12d) | X1, a function of the baseline; X2; X3 ([X1–X3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L315-L317)) |
| RCDS-013 | A second mark (13e); a kept earlier reading that differs (13g); the fact of change when $m=1$ (13b) | Any reading of the result, when the result itself does not settle the question ([X10](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L900)) |

Four cautions follow from the records.

1. **Adding is not the same as replacing.** If one description is a function of another, the finer one settles everything the coarser one does ([011](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L479-L482)). Moving to a different root is not such a refinement. At a fixed depth it can gain or lose a property ([011](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L483), [011](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L498)).
2. **A promise is information.** Finite, connected, one edge leaving the mark, or “the structure changed” each narrows the class. The answer then holds for that class only.
3. **Restricting the class is not observing more.** RCDS-012 separates the two ([X7](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L321)).
4. **A change in what is known is not a change in the structure.** In RCDS-013 an equal reading can hide a real change, and a relation that has just become visible may be old ([X5, X6](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L895-L896)).

**A viewpoint is not a physical horizon.** RCDS-006 lists physical horizons among its exclusions ([limits](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L216-L222)). RCDS-011 describes its limit as loss of information relative to a class of models. It lies in the set of compatible models and not at a place in the graph, and a cut in depth is not a causal barrier ([011](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L413-L415)). RCDS-013 has no spacetime, signal or surface, and says that its marked past is not a Cauchy or event horizon ([013](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L933)). RCDS-012 has no reading at all.

### Audit of earlier comparisons

| Comparison | What was tried | What failed or stopped | How S2 treats it |
| --- | --- | --- | --- |
| [#269](https://github.com/cdcavell/RCDS/issues/269), [Phase 3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L417-L427) | RCDS-006 P1–P3 beside the graph views | No subtraction, kernel or common finite dimension on the class of graphs. No bound applies | Rows 6a–6d and 11a–11h stand apart. The transport is not tried again |
| [#337](https://github.com/cdcavell/RCDS/issues/337), [closeout](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-expansion-preliminary-definitions.md?plain=1#L685-L811) | A quantity that a graph view and a marked past each compute alone | Without a promise only constants are shared ([HS1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-expansion-preliminary-definitions.md?plain=1#L405-L409)). With it, the promise is the agreement ([QA1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-expansion-preliminary-definitions.md?plain=1#L553-L557)) | Used as a negative control (11i–11k). No new pair of descriptions is proposed |
| [#376](https://github.com/cdcavell/RCDS/issues/376), [Phase D](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-006-expansion-preliminary-definitions.md?plain=1#L551-L713) | A linear statement about gaining and losing distinctions, tested on one partial update of orders | The conclusion fails there, because the update leaves its own domain ([UF2, UF4](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-006-expansion-preliminary-definitions.md?plain=1#L630-L652)) | Not used in the matrix, because it concerns an update. It is left to S3 with its C0 and without a review gate |
| [RCDS-013 Phase 0E audit](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L913-L933) | Which notions of 006, 011 and 012 fit horizon readings | Only the general notions of separation and side information, not the theorems | Rows 13d–13h keep that limit |

Joint readings illustrate the point. Two readings settle the input in 6c and the outcome in 13e, and two complete readings fail in 11k. “Several views together suffice” is therefore not a general rule, and neither is its opposite.

### Supported, not determined and not applicable

| Status | Rows | Reason |
| --- | --- | --- |
| **Supported, provisionally, within the stated class** | 6a–6c, 11b, 11d (one-sided part), 11e, 11f (size), 11i (tree), 11j (with the promise), 12b, 12c, 13b, 13c, 13e, 13f, 13g, 13h | A recorded condition or example gives the answer. Independent review is outstanding, or was never opened for 11i and 11j |
| **Not determined** | 6c (one map), 6d, 11a, 11d (one depth for all), 11f (graph), 11h, 11i (directions), 11j (no promise), 11k, 12a, 13a, 13d | A recorded pair or argument refutes determination for that class, data and target |
| **Unresolved** | 11c | The quotient formula was never reproduced |
| **Control only** | 11g, 12d, 12e, 13i | The answer was supplied |
| **Not applicable** | 12f; a vantage in RCDS-006; an outcome in RCDS-006 and RCDS-011 | The record has no such object |

In 11e the supported statement is that one view gives the set of all distinct views; the size stays undetermined. In 11h “not determined” means that no such selector exists on the whole class.

**Model-relative and global statements.** Every row is about one class, one kind of data and one target. The rows do not support any of the following, and none is claimed:

- that an internal description always, or never, settles the whole;
- that there is a universal amount or number of readings that suffices;
- that Structure, Perspective and Choice are complete, or that a further ingredient exists. RCDS-012 says that its result does not bear on this ([inference](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L231));
- that the four conditions are cases of one theorem.

**Answer to the question of this phase.** What a declared description determines depends on the class of models, the data and the target together. In these records a target is settled exactly when every model that agrees on the data also agrees on the target, and that sentence is the shared test from [S0](#overlap-table) and nothing more. What S2 adds is the list of different conditions under which it happens, and the reasons it fails.

### Consequences for later phases

- S3 ([#501](https://github.com/cdcavell/RCDS/issues/501)) can take rows 12a–12e and 13a–13i as its starting point for outcomes and traces. RCDS-006 and RCDS-011 give it nothing on outcomes.
- **Evidence for S4.** S2 found no connection between the records beyond the shared test. S4 ([#502](https://github.com/cdcavell/RCDS/issues/502)) could weigh that as a negative result for unification; the maintainer decides.
- The [scheduling recommendation](#scheduling-and-review-priority) is unchanged. The independent reviews come first, and S3 is better after them. S3 to S5 are not started.

### Acceptance items of #500

| Item | Answer |
| --- | --- |
| At least one positive and one negative recorded control; nothing manufactured | Each record has both: 6a, 11b with 11a, 12b with 12a, 13b. Every witness is cited from its record |
| Model-relative conditions kept apart from global claims; no universal number of ingredients | [Supported, not determined and not applicable](#supported-not-determined-and-not-applicable) |
| What is supported, not determined and inapplicable, with a reason for every row | The same section, and the last column of the second table for each record |
| Original status and scope inherited; no new lookup or target | Classification and review columns. No source was opened and no target was selected |

**Review dependency.** RCDS-006 rows depend on #89 A–C, RCDS-011 rows on #276 A–C, RCDS-012 rows on #312 B and C, and RCDS-013 rows on #315. M3, M5 and Y4 are not named individually in #315, so a completed review must be checked for them. The expansion rows have no gate. If a review finds an error, the affected rows must be redone.

**Not done, by the boundary of #500.** No disposition, review scope or gate changes. The README, research status, site pages, preprint and laboratory are unchanged, because presentation belongs to S5. The rows were checked against the pinned text by the drafting assistant only.

## Revision and attribution

- 2026-12-29: Phase S0. Prepared with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request. The text of #497 and #498 was drafted with OpenAI ChatGPT. This is not independent human review.

- 2026-12-29: OpenAI ChatGPT reviewed the pinned passages, link ranges and public review scopes in PR #504; clarified model-relative determination, common-kernel preservation, the class-wide update comparison, the transformed-state distinction, the S1 stopping condition and review-coverage dependencies. Documentation-only correction; no classification, disposition, scope or mathematical argument changed. Not independent human review.

- 2026-12-29: Phase S1 for #499, at the maintainer's instruction. Prepared with AI assistance (Anthropic Claude, Claude Code). The text of #499 was drafted with OpenAI ChatGPT. The same change moves one sentence of the S0 paragraph below the models table, so that “Neither” again refers to the two expansions; its meaning is unchanged. This is not independent human review.

- 2026-12-29: OpenAI ChatGPT reviewed S1 against #499, the pinned records and S0. Clarified the schematic-only match, interpretation of the comparison test, the RCDS-013 identity-step and history-access boundaries, the RCDS-012 terminality target versus extra data, and the distinction between a full successor and a pointed reading. Planning documentation only; no mathematical argument, disposition or review scope changed. Not independent human review.

- 2026-12-29: Phase S2 for #500, at the maintainer's instruction. Prepared with AI assistance (Anthropic Claude, Claude Code). The text of #500 was drafted with OpenAI ChatGPT. This is not independent human review.
