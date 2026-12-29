# RCDS observation and transformation synthesis

Phase S0, 2026-12-29, for [#498](https://github.com/cdcavell/RCDS/issues/498) under [#497](https://github.com/cdcavell/RCDS/issues/497). **Planning only; not independently reviewed.** This record compares RCDS-006, RCDS-011, RCDS-012 and RCDS-013 as they stand. It is not RCDS-021, an investigation record, a new model or a finding, and it changes no earlier disposition or review.

**Overarching question, from #497.** Under what conditions can a structure's internal relationships determine what can be observed, what can occur, and how those possibilities change as the structure transforms?

**This phase** pins the evidence, checks which comparisons already exist and says whether a four-record comparison would add anything. It does not answer the overarching question.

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

## Revision and attribution

- 2026-12-29: Phase S0. Prepared with AI assistance (Anthropic Claude, Claude Code) at the maintainer's request. The text of #497 and #498 was drafted with OpenAI ChatGPT. This is not independent human review.

- 2026-12-29: OpenAI ChatGPT reviewed the pinned passages, link ranges and public review scopes in PR #504; clarified model-relative determination, common-kernel preservation, the class-wide update comparison, the transformed-state distinction, the S1 stopping condition and review-coverage dependencies. Documentation-only correction; no classification, disposition, scope or mathematical argument changed. Not independent human review.
