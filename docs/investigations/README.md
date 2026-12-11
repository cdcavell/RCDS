# Investigation records

One record per investigation in the [research status register](../../RESEARCH_STATUS.md), named after its identifier (for example `RCDS-005.md`). The register gives each investigation's current status; its record holds the detail: sources, assumptions, derivations, experiments, counterexamples, limitations and revision history, including approaches that failed.

Records follow the [investigation lifecycle](../research-methodology.md#investigation-lifecycle) and [claim classification](../research-methodology.md#claim-classification) in the research methodology. A record is started when an investigation becomes active and is never rewritten to hide a failed path: superseded material is marked as such and kept. The [working paper](../paper/README.md) cites these records.

## Records

| ID | Record |
| --- | --- |
| RCDS-005 | [Ordered Hilbert-space unfolding](RCDS-005.md) |

## Record template

````markdown
# RCDS-NNN: Title

| Field | Value |
| --- | --- |
| Status | Same as the register |
| Classification | Highest claim classification reached so far, or "none" |
| Contributors | Names |
| Review | Not reviewed / reviewer and date |

## Question

The precise question, its scope and what would count as an answer.

## Sources

Primary references with exact locators (theorem, section, page), e.g. [@key, Thm. 2.1]. Later literature, corrections and known solutions checked.

## Definitions and assumptions

Which definitions come from sources and which are local conventions.

## Work

Derivations, reproductions and experiments, each with its classification. For experiments: environment, exact commands, inputs, tolerances and output artifacts.

## Counterexamples and failed approaches

## Limitations and open steps

## Revision history

| Date | Change |
| --- | --- |
````
