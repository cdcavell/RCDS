# Contributing to RCDS

RCDS welcomes mathematical investigations, reproductions, alternative proofs, counterexamples, computational experiments and constructive criticism. Agreement with the Eden Hypothesis is not a condition of participation.

## Shared rules

The rules in [AGENTS.md](AGENTS.md) apply to every contributor, human or AI. In particular:

- Make no assumptions and never force a fit; if something does not work, record that it does not.
- Record each convention, such as a chosen order or norm, as a choice and state what depends on it.
- Never edit a recorded result to improve it after the fact; add a new entry and mark the old one as superseded.
- Say what you verified and what you inferred.
- Follow the [current priority](RESEARCH_STATUS.md#current-priority): RCDS-005 remains active and was accepted by the maintainer without independent review on 2026-12-30 (issue #21 closed as not planned), RCDS-006 is active and open for independent review (issue #89) after completion of the bounded draft reproduction (issue #82), RCDS-003 is active and open for independent review (issue #104) after completion of its bounded draft reproduction (issue #103), RCDS-001 is active and open for independent review (issue #122) after completion of its bounded draft reproduction (issue #120), RCDS-002 is active and open for independent review (issue #141) after completion of the bounded draft reproduction (issue #138), RCDS-004 is active and open for independent review (issue #187) after completion of the bounded draft reproduction (issue #184), RCDS-007 is active and open for independent review (issue #204) after completion of the bounded Page–Wootters draft reproduction (issue #203), and new infrastructure is frozen unless a research need exposes a gap.
- Ask the maintainer before any outward-facing or irreversible action, such as tags, releases, Zenodo archival or ruleset changes.
- Any comment, review, issue, pull request description or commit message that an AI posted, drafted or wrote must say so in the text itself, even when a human requested it, edited it or posts it.

## Implementation language policy

Implement the RCDS engine, computational experiments and associated automated tests in C# using .NET. Contributions that introduce a second engine implementation or delegate RCDS computation to another language will not be accepted.

Other languages may support repository operations, documentation, presentation and visualization as long as they do not implement or duplicate engine behavior.

See [Implementation language](AGENTS.md#implementation-language) for the full policy, including guidance on native dependencies.

## Proposing work

Open an issue describing the research question, primary sources, relevant definitions and assumptions, expected deliverables, and how the result can be checked. Identify whether the work reproduces a published result, investigates an open question, or proposes an extension. Do not describe a question as open in the literature without checking its current status.

## Preparing a contribution

- Use a focused branch and pull request; keep unrelated changes separate.
- Target `main`. The `ncat-baseline` branch holds only pristine NetCoreApplicationTemplate releases and never receives RCDS changes; see [repository controls](eng/repository-controls/README.md) for the branch model, rulesets and upstream maintenance flow.
- Follow the [research methodology](docs/research-methodology.md) and [attribution policy](docs/attribution-policy.md).
- Cite primary sources using stable identifiers and add missing entries to the [bibliography](literature/bibliography.bib).
- State assumptions, definitions, domains, and the precise claim being investigated. Distinguish proofs from numerical evidence and interpretations.
- For software, provide dependencies, execution instructions, test cases, seeds where relevant, and known limitations. Do not present finite tests as proofs of infinite statements.
- Disclose substantive AI assistance and independently check generated citations, derivations and code. Contributors remain responsible for their submissions.
- Include negative results and counterexamples when relevant; do not suppress findings because they conflict with expectations.

## Review

For independent human mathematical or literature/methodology review, start with the [current reviewer-discovery priorities](docs/independent-review.md#current-reviewer-discovery-priorities) coordinated by [#207](https://github.com/cdcavell/RCDS/issues/207). The twelve open gates remain required and open to parallel review; the RCDS-005 gate (#21) was closed as not planned on 2026-12-30. Choose one named part of the applicable commit-pinned evidence and report directly on the gate or via the optional [public review verdict form](https://github.com/cdcavell/RCDS/issues/new?template=review-verdict.yml). Follow the [submission and privacy instructions](docs/independent-review.md#submit-a-review-verdict): both routes are public and require a GitHub account, so do not enter personal contact details or private information. A dedicated private form is deferred; arrange a separate channel with the maintainer before sending private evidence. The form does not verify identity, satisfy a review gate by itself, or change a research status.

A pull request should summarize the research question, sources, contribution type, changes, validation performed, and unresolved limitations. Reviewers should check mathematical assumptions, attribution, reproducibility and whether conclusions follow from the evidence. A merged contribution is not necessarily a peer-reviewed theorem. Unverified claims must remain explicitly labeled.

Respect other contributors and critique arguments rather than individuals. Report errors through issues or focused corrective pull requests; preserve the correction history.

## Rights and licensing

Submit only material you have permission to contribute under the repository's applicable license: contributions to code are made under the [MIT License](LICENSE.txt) and contributions to documentation under [CC BY 4.0](LICENSE-CC-BY-4.0.txt), as set out in the [License section of the README](README.md#license). Third-party material retains its own rights and licensing conditions; citation does not grant permission to redistribute it. Identify any separately licensed material before inclusion. Do not upload copyrighted papers or restricted datasets without permission.
