# Investigation records

One authoritative record per active investigation in the [research status register](../../RESEARCH_STATUS.md), named after its identifier (for example `RCDS-005.md`). The register gives each investigation's current status; its record holds the detail: sources, assumptions, derivations, experiments, counterexamples, limitations and revision history, including approaches that failed.

Records follow the [investigation lifecycle](../research-methodology.md#investigation-lifecycle), the [traceability chain](../research-methodology.md#traceability-chain) and the [claim classification](../research-methodology.md#claim-classification) in the research methodology. A record is started when an investigation becomes active and is never rewritten to hide a failed path: superseded material is marked as such and kept. The [working paper](../paper/README.md) cites these records.

## Records

For a review of one proof obligation at the immutable alpha-5 release commit, see the [independent mathematical review packet](../alpha-5-review-packet.md); the [independent mathematical review](../independent-review.md) page is the stable entry point and groups the obligations by background. The packet's typed construction cards summarize each record's category, object and arrow rules (or absence of an asserted endofunctor), conventions, witnesses, universal-property limits and finite boundaries. The authoritative records, including the frozen RCDS-005 record, are unchanged by these summaries.

| ID | Record | Alpha-5 typed construction card |
| --- | --- | --- |
| RCDS-001 | [Causal morphisms and recursion](RCDS-001.md) | [Card](../alpha-5-review-packet.md#rcds-001-stream-endofunctor-and-guarded-feedback). See also the [RCDS-001 review packet](../rcds-001-review-packet.md) (same commit, full review scope) |
| RCDS-002 | [Self-similarity and reversible composition](RCDS-002.md) | None (activated after alpha-5; not in the packet). See the separate [RCDS-002 review packet](../rcds-002-review-packet.md) |
| RCDS-003 | [Endofunctor fixed points](RCDS-003.md) | [Card](../alpha-5-review-packet.md#rcds-003-product-endofunctor). See also the [RCDS-003 review packet](../rcds-003-review-packet.md) (same commit, full review scope) |
| RCDS-004 | [Causal orders and spacetime](RCDS-004.md) · [Expansion planning](../rcds-004-expansion-preliminary-definitions.md#maintainer-decision-on-354) (RB5 selected but not activated) | None (activated after alpha-5; not in the packet). See the separate [RCDS-004 review packet](../rcds-004-review-packet.md) (#187) |
| RCDS-005 | [Ordered Hilbert-space unfolding](RCDS-005.md) | [Card](../alpha-5-review-packet.md#rcds-005-evenodd-splitting-not-an-asserted-endofunctor). Accepted by the maintainer without independent review (#21 closed as not planned); [historical review packet](../rcds-005-review-packet.md) |
| RCDS-006 | [Observation and horizons](RCDS-006.md) · [Expansion planning](../rcds-006-expansion-preliminary-definitions.md#closing-review-of-parent-issue-372) (C0, no target selected) | [Card](../alpha-5-review-packet.md#rcds-006-joint-linear-observation-not-an-asserted-endofunctor). See the current [RCDS-006 review packet](../rcds-006-review-packet.md) (#89) |
| RCDS-007 | [Relational time](RCDS-007.md) | [RCDS-007 review packet](../rcds-007-review-packet.md) (#204; bounded draft reproduction completed under #203; draft outcome *mixed*, provisional) |

## Planning-only investigations

[RCDS-008](../rcds-008-preliminary-definitions.md), [RCDS-009](../rcds-009-preliminary-definitions.md) and [RCDS-010](../rcds-010-preliminary-definitions.md) are Planned and not independently reviewed; none has an authoritative investigation record or selected target. [RCDS-011 Phases 0–5 planning](../rcds-011-preliminary-definitions.md) is also Planned and not independently reviewed, with the six-phase planning packet complete, temporal comparison not applicable in the fixed model, Revise/defer approved by the maintainer and one acyclicity reproduction candidate retained unactivated. The title is retained and [independent methodology review #276](https://github.com/cdcavell/RCDS/issues/276) is open; no C0 decision or activation. [RCDS-012 Phases 0A to 0C](../rcds-012-preliminary-definitions.md) (#281, #282, #283) are also planning-only and not independently reviewed: on the frozen labeled class the baseline does not determine the pilot target (control K1), and the gap is exactly the realized successor the baseline omits, which is ordinary missing outcome data and not evidence for a further ingredient. No eligible target was found. The 0B hard gate recommended stopping. The maintainer then expressly instructed #283; its [controls](../rcds-012-preliminary-definitions.md#phase-0c-additional-information-controls-and-synthesis-issue-283) show that any extra datum sufficient for the target already carries the target relative to the baseline, that observation is not applicable, and that no eligible target results. The [maintainer disposition is C0, no suitable bounded target](../rcds-012-preliminary-definitions.md#maintainer-decision-c0-no-suitable-bounded-target-issue-286) (#286), which is not an impossibility result; bounded planning is complete and nothing is activated. The [Phase 0 review packet](../rcds-012-phase-0-review-packet.md) routes independent literature and methodology review through [#312](https://github.com/cdcavell/RCDS/issues/312) under #207. No target is selected for reproduction. [RCDS-013 Phase 0A](../rcds-013-preliminary-definitions.md) (#293) is also planning-only and not independently reviewed: the maintainer chose to revise the first target, judged too elementary, before any source search. The revised target asks when distinct realization histories on finite strict orders share the same endpoints, and which structural information (step count, retained stages) tells them apart. The [Phase 0B audit](../rcds-013-preliminary-definitions.md#phase-0b-source-audit-and-target-recommendation-issue-294) (#294) used three sources and then, on the maintainer's initiative, Dean and Keller (1968) and Avann (1972). Bouc (2013) covers the exact class of orders, but parts 1 to 4 of the revised target were not found in the passages checked, and no novelty is claimed. It recommended one bounded part of Bouc's paper as the reproduction target, with its elementary character as an open concern. The maintainer chose [Revise/defer](../rcds-013-preliminary-definitions.md#maintainer-decision-revisedefer-issue-294): no target is selected for reproduction and nothing is activated. On the maintainer's later instruction, [Phase 0C](../rcds-013-preliminary-definitions.md#phase-0c-outcome-induced-structural-change-issue-295) (#295) works out, for planning only, when a realized outcome changes the structure: exactly when it relates two incomparable elements, and the result is then never isomorphic to the original. The statement is elementary, holds for finite carriers and add-only rules, and is not independently reviewed. [Phase 0D](../rcds-013-preliminary-definitions.md#phase-0d-recovery-of-the-original-the-outcome-and-their-traces-issue-296) (#296) then asks, on the same planning-only basis, what the result alone recovers: never the original and never whether anything changed; if a change is known, the original and the outcome exactly when the result has a single related pair. Some relations of the original can be certain even when the event is not recoverable. These arguments are elementary, claim no memory or novelty, and are not independently reviewed. [Phase 0E](../rcds-013-preliminary-definitions.md#phase-0e-access-to-surviving-traces-from-an-observational-horizon-issue-297) (#297) then asks, on the same planning-only basis, what a marked element sees of the result. A genuine change is visible exactly to the elements at or after the second element of the realized pair. In a structure of three or more elements no single horizon recovers the outcome or the original, even with change known, although the full result sometimes does. If the reading from before the step is also kept and differs, the outcome is recovered, but that reading is side information. These arguments are elementary, claim no memory or novelty, and are not independently reviewed. [Phase 0F](../rcds-013-preliminary-definitions.md#phase-0f-reconstructing-event-order-and-path-issue-298) (#298) then asks, on the same planning-only basis, whether the order and path of several steps can be recovered. Under the declared rule the order never affects the result. It is partly recoverable only when the starting structure and the outcomes are known and every step is promised to have changed the structure: one outcome then certainly came before another exactly when the later one alone would already have forced it. From the result alone, no such precedence is certain. That promise is side information, and no emergence of time is claimed. These arguments are elementary, claim no novelty, and are not independently reviewed. [Phase 0G](../rcds-013-preliminary-definitions.md#phase-0g-bounded-c-specimen-and-synthesis-issue-299) (#299) adds, on the maintainer's choice, a bounded C# specimen without activation: direct enumeration on one to five elements for single steps, and one to four for histories, agrees with the statements it compares. That is a computational finding on small carriers, not a proof or a review. [Phase 0H](../rcds-013-preliminary-definitions.md#phase-0h-final-rectification-of-the-site-preprint-and-laboratory-issue-300) (#300) then aligned the site, the living preprint and the laboratory with this outcome: summaries that state Revise/defer and the same limits, a consistency matrix in the packet and, on the maintainer's choice, a planning-only laboratory explorer that runs the specimen within its tested cutoffs. The target and activation that these phases depend on are still missing. The separate [RCDS-013 expansion](../rcds-013-expansion-preliminary-definitions.md) (parent #318, Phases E0 to E7, #319 to #326) asks whether an order can keep evidence of its own change when relations are deleted or rewired. Its source audit found the recommended deletion rule already published, and the maintainer chose [C0, no suitable bounded target](../rcds-013-expansion-preliminary-definitions.md#maintainer-decision-c0-for-the-expansion-issue-320), for the expansion. The later phases are planning only under C0, with a bounded [C# specimen](../rcds-013-expansion-preliminary-definitions.md#phase-e6-bounded-c-specimen-and-synthesis-issue-325) (#325) and [read-only public summaries](../rcds-013-expansion-preliminary-definitions.md#phase-e7-presentation-on-the-site-preprint-and-laboratory-issue-326) (#326). They are elementary, not independently reviewed and not covered by review #315. The original RCDS-013 planning stays under Revise/defer. RCDS-010's planning deliverables are complete through Phase 0E (vocabulary, ledger, audits and a synthesis packet only, not mathematical validation); the maintainer disposition is C0, no suitable bounded target (issue #259), which is not an impossibility result. See the [research status register](../../RESEARCH_STATUS.md) for their current dispositions.

## Record template

The sections follow the [traceability chain](../research-methodology.md#traceability-chain): question, definitions, prior literature, proof obligations, computational artifacts, results, limitations, review status and manuscript sections. Keep every section; write "None yet" or "Not started" for a link that has not been reached.

````markdown
# RCDS-NNN: Title

| Field | Value |
| --- | --- |
| Status | Same as the register |
| Classification | Highest claim classification reached so far, or "none" |
| Contributors | Names |
| Review | Not reviewed / reviewer and date |

## Question

The precise question, its scope and what would count as an answer, including a negative one.

## Definitions and assumptions

Which definitions come from sources and which are local conventions.

## Prior literature

Primary references with exact locators (theorem, section, page), e.g. [@key, Thm. 2.1]. Later literature, corrections and known solutions checked. What is already established.

## Proof obligations

| ID | Statement | Status | Evidence |
| --- | --- | --- | --- |
| P1 | Statement to prove or refute | Open / proved / refuted / known | Link to derivation, source or counterexample |

## Computational artifacts

Code, notebooks or data that illustrate or check finite cases, with the proof obligations they relate to. Environment, exact commands, inputs, tolerances and outputs. An artifact never discharges an infinite-dimensional obligation.

## Results

What was established, each with its claim classification.

## Counterexamples and failed approaches

## Limitations and open steps

What the results do not show and the assumptions they depend on.

## Review status

| Part | Reviewer | Date | Outcome |
| --- | --- | --- | --- |

## Manuscript sections

Working-paper sections that cite this record, or "None".

## Revision history

| Date | Change |
| --- | --- |
````
