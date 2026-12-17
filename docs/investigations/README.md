# Investigation records

One record per investigation in the [research status register](../../RESEARCH_STATUS.md), named after its identifier (for example `RCDS-005.md`). The register gives each investigation's current status; its record holds the detail: sources, assumptions, derivations, experiments, counterexamples, limitations and revision history, including approaches that failed.

Records follow the [investigation lifecycle](../research-methodology.md#investigation-lifecycle), the [traceability chain](../research-methodology.md#traceability-chain) and the [claim classification](../research-methodology.md#claim-classification) in the research methodology. A record is started when an investigation becomes active and is never rewritten to hide a failed path: superseded material is marked as such and kept. The [working paper](../paper/README.md) cites these records.

## Records

| ID | Record |
| --- | --- |
| RCDS-001 | [Causal morphisms and recursion](RCDS-001.md) |
| RCDS-003 | [Endofunctor fixed points](RCDS-003.md) |
| RCDS-005 | [Ordered Hilbert-space unfolding](RCDS-005.md) |
| RCDS-006 | [Observation and horizons](RCDS-006.md) |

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
