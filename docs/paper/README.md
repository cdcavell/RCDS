# RCDS working paper

This folder holds the RCDS working paper: a manuscript written alongside the research and revised as investigations produce results, counterexamples or dead ends. Its current form is the **[living preprint](preprint.md)**, *Recursive Causal Differentiable Structure (RCDS): A Living Mathematical Preprint*, published at the canonical URL <https://cdcavell.github.io/RCDS/docs/paper/preprint.html>.

The paper is a synthesis, not the research record. Derivations, failed attempts, counterexamples and open steps belong in the [investigation records](../investigations/README.md); the paper presents what those records support and links back to them.

## Living preprint decision (2026-12-17)

Until 2026-12-17 this folder held rules and no manuscript text, and the working paper was deferred until accepted findings existed. On 2026-12-17 the maintainer asked, under [issue #130](https://github.com/cdcavell/RCDS/issues/130), for a **living, provisional public manuscript** instead, and chose the canonical URL above. The decision is recorded in the [current priority](../../RESEARCH_STATUS.md#current-priority). It fixes:

- **Source format.** One versioned Markdown source, [`preprint.md`](preprint.md), in the [writing format](#writing-format) below, rendered by the existing site builder. No second manuscript, site framework or workflow is added.
- **Canonical URL.** `docs/paper/preprint.md` is published at <https://cdcavell.github.io/RCDS/docs/paper/preprint.html>. If the path ever has to change, record the change here and keep the old URL working where possible.
- **Visible status.** The page opens with the disclaimer and status convention under [rules for manuscript text](#rules-for-manuscript-text).
- **Publication gate.** The maintainer's merge of the pull request that changes the preprint is the approval for that revision of the living page. It does not authorize a finalized PDF, a release, a tag or a Zenodo deposit.
- **Scope.** The preprint may summarize provisional material with explicit labels. It does not satisfy or bypass [issue #23](https://github.com/cdcavell/RCDS/issues/23) (integration of *accepted* RCDS-005 findings, which depends on [#21](https://github.com/cdcavell/RCDS/issues/21) and [#22](https://github.com/cdcavell/RCDS/issues/22); since 2026-12-30 it proceeds [without independent review](#rcds-005-exception-2026-12-30)), discharge a proof obligation, or close a review issue. Seven investigations are active, and all await independent mathematical review; RCDS-008–011 remain Planned with separate literature and methodology review gates (#232, #250, #266, #276), RCDS-012 remains Planned under C0, with independent literature and methodology review open under [#312](https://github.com/cdcavell/RCDS/issues/312), and RCDS-013 remains Planned under Revise/defer with independent literature and methodology review open under [#315](https://github.com/cdcavell/RCDS/issues/315). The separate RCDS-013 expansion is planning only under C0, with no review issue. Their planning dispositions may be summarized as such, not as findings; no investigation, proof claim, framework, recurring workflow, release mechanism or archival process is authorized by the preprint.

## Manuscript layers

| Layer | Where | Changes when | Authority |
| --- | --- | --- | --- |
| 1. Investigation records | [`docs/investigations/`](../investigations/README.md) | Through the proof and review process of each record | Authoritative. Proofs, classifications and history live here. |
| 2. Living synthesis | [`preprint.md`](preprint.md) | After the records change, by ordinary pull request | Provisional and visibly labelled. Points to the exact record section and claim; never the proof record. |
| 3. Accepted findings | Marked in the records and then in the preprint | Only after independent human review and a maintainer acceptance decision; for RCDS-005 only, a maintainer decision [without that review](#rcds-005-exception-2026-12-30) ([#23](https://github.com/cdcavell/RCDS/issues/23)) | RCDS-005 only, accepted by the maintainer and not independently reviewed. No other finding has been accepted. |
| 4. Finalized paper | A fixed, versioned PDF | Never; a new edition is a new file | Deferred ([#134](https://github.com/cdcavell/RCDS/issues/134)); needs its own review and publication approval. None exists. |

Each layer is no stronger than the one before it. A claim moves to a later layer only through the earlier ones.

### RCDS-005 exception (2026-12-30)

No independent review of RCDS-005 was received, and the maintainer [accepted its results without one](../investigations/RCDS-005.md#maintainer-decision-acceptance-without-independent-review-2026-12-30). Preprint §6 therefore presents them as **accepted by the maintainer, not independently reviewed**, always with both halves of that label. The recorded classifications are unchanged, and P1, P2 and P4 stay provisional reproductions. The exception covers RCDS-005 only. Its independent review [stays open](../investigations/RCDS-005.md#maintainer-decision-review-stays-open-2026-12-30) on [#21](https://github.com/cdcavell/RCDS/issues/21).

## Rules for manuscript text

- **Every claim names its source.** Each claim cites its primary literature or the investigation record that supports it, and carries the classification from the [research methodology](../research-methodology.md#claim-classification): established result, reproduction, conjecture, computational finding and so on.
- **Status matches the register.** A claim's status in the paper never runs ahead of its investigation's status in [RESEARCH_STATUS.md](../../RESEARCH_STATUS.md).
- **Provisional unless stated otherwise.** The preprint opens with this disclaimer, verbatim: "Living research preprint. Unless expressly identified otherwise, mathematical arguments and findings are provisional and have not undergone independent human mathematical review. Versioned revisions may change conclusions. Finite computations illustrate and do not prove general mathematical claims." A claim is labelled as independently reviewed or accepted only when its record says so. AI review, maintainer source verification, passing tests and closed execution issues are not independent review.
- **Computation is not proof.** A computational finding is reported with its inputs, procedure, software version and limitations, and is never presented as a general proof.
- **Negative results stay in.** Failed reproductions, counterexamples and abandoned approaches are reported where they bear on a section.
- **Interpretation is kept apart.** Philosophical or physical interpretation goes in clearly marked discussion, separate from mathematical findings. Cross-investigation material is phrased as questions, not as equivalence or unification.
- **No novelty without review.** No result is called new without the prior-art review and independent check the methodology requires.
- **Attribution follows the [attribution policy](../attribution-policy.md).** Each revision discloses the AI assistance used to draft it.

## Living preprint revision lifecycle

[Revision 28](preprint.md#18-planning-summary-rcds-004-expansion) summarizes the [RCDS-004 expansion](../rcds-004-expansion-preliminary-definitions.md#closing-review-of-parent-issue-349) as planning only. Its evidence pin is separate from the reproduction in §9.

[Revision 29](preprint.md#19-planning-summary-rcds-006-expansion) summarizes the [RCDS-006 expansion](../rcds-006-expansion-preliminary-definitions.md#closing-review-of-parent-issue-372) as planning only. Its evidence pin is separate from the reproduction in §7.

[Revision 30](preprint.md#20-retired-unregistered-proposals-rcds-014-and-015) records the RCDS-014 and RCDS-015 closeouts separately from the investigation register. Both are retired unregistered under C0; no claims or review gates change.

[Revision 31](preprint.md#21-retired-unregistered-proposal-rcds-016) records the RCDS-016 closeout in the same way: retired unregistered under C0, outside the investigation register. No claims or review gates change.

[Revision 32](preprint.md#22-retired-unregistered-proposal-rcds-017) records the RCDS-017 closeout in the same way: retired unregistered under C0, outside the investigation register. No claims or review gates change.

[Revision 33](preprint.md#23-retired-unregistered-proposal-rcds-018) records the RCDS-018 closeout in the same way: retired unregistered under C0, outside the investigation register. No claims or review gates change.

[Revision 34](preprint.md#24-retired-unregistered-proposal-rcds-019) records the RCDS-019 closeout in the same way: retired unregistered under C0, outside the investigation register. No claims or review gates change.

[Revision 35](preprint.md#25-retired-unregistered-proposal-rcds-020) records the RCDS-020 closeout in the same way: retired unregistered under C0, outside the investigation register. No claims or review gates change.

[Revision 36](preprint.md#26-four-record-synthesis-of-rcds-006-011-012-and-013) summarizes the [four-record synthesis](../rcds-observation-and-transformation-synthesis.md#phase-s5-public-presentation-and-closeout-issue-503) as planning only. Its evidence pin applies to §26 alone. No claims or review gates change.

[Revision 37](preprint.md#6-unfolding-a-sequence-space-rcds-005) integrates the RCDS-005 results that the maintainer accepted [without independent review](#rcds-005-exception-2026-12-30) (#23). No claim classification changes, and the other twelve review gates are unchanged.

Revision 38 records that the RCDS-005 review [stays open](../investigations/RCDS-005.md#maintainer-decision-review-stays-open-2026-12-30) (#21 reopened). The acceptance and every classification are unchanged.

Revision 39 records the [RCDS-021](preprint.md#27-retired-unregistered-proposal-rcds-021) and [RCDS-022](preprint.md#28-retired-unregistered-proposal-rcds-022) closeouts in the same way as revision 35: both retired unregistered under C0, outside the investigation register. No claims or review gates change.

Revision 40 records the [RCDS-023](preprint.md#29-retired-unregistered-proposal-rcds-023) closeout in the same way as revision 39: retired unregistered under C0, outside the investigation register. No claims or review gates change.

Revision 41 records the [RCDS-024](preprint.md#30-retired-unregistered-proposal-rcds-024) closeout in the same way as revision 40: retired unregistered under C0, outside the investigation register. No claims or review gates change.

### Citation identity

A revision is identified by title, author, revision number, the date of the last substantive revision, the canonical URL, and the immutable Git commit that holds it. The page shows the date of the last substantive revision, not the build time. For a main-branch GitHub Actions build, the preprint footer links to the exact manuscript source at the build commit; local previews link to the current repository source instead. The pinned evidence commit identifies the underlying records and is not the manuscript's commit. The preprint has no DOI. The Zenodo DOIs of the repository's software releases identify software snapshots and are not presented as manuscript DOIs. The preprint's [How to cite this revision](preprint.md#how-to-cite-this-revision) section gives the citation form.

### Revisions

- A **substantive revision** changes what the preprint says about a result, a classification, a status, a review outcome or the scope. It increments the revision number, updates the date, pins the record commit it reflects and adds a row to the preprint's revision history: date, changed sections, the record commit and issue, the reason, any classification before and after, affected conclusions and review status.
- An **editorial change** (typography, a broken link, wording that does not change a claim) keeps the revision number. Git history records it.
- Git history keeps every earlier text. To recover a revision, open the commit permalink from the [file history](https://github.com/cdcavell/RCDS/commits/main/docs/paper/preprint.md).

### Order of changes

1. A material mathematical change (a correction, a new counterexample, a changed classification) is made first in the investigation record, through that record's proof and review process. The record never loses a negative finding or its history.
2. The preprint is then reconciled in a separate or the same pull request, with a revision row that names the record commit.
3. Status wording is kept in step with [RESEARCH_STATUS.md](../../RESEARCH_STATUS.md). If the two disagree, the register governs and the preprint is corrected.

### Corrections and superseded claims

A corrected, superseded, unresolved or refuted claim is not deleted from the preprint without trace. It is marked in place ("Corrected in revision N", "Refuted in revision N" and so on) with a link to the authoritative record entry, and the revision history row says what changed. The record keeps the full history.

### Claim-evidence crosswalk

The preprint's appendix maps each manuscript claim to its record anchor, its source edition and locator, its recorded classification, its explicit obligation-level independent-review outcome (pending or the outcome actually recorded, with reviewed commit when available) and its review issue. It is copied from the records and holds no parallel mathematical data. When a record anchor, locator, classification or independent-review outcome changes, the crosswalk row changes in the same revision. One-obligation reviews are recorded with their exact scope; a partial favorable review does not close an investigation-wide review issue. The [independent-review page](../independent-review.md#current-review-packets) lists the commit-pinned packet for each active investigation; those packets do not change the living preprint's evidence snapshot.

### Independent review

Reviewer identity and qualifications, independence, the exact reviewed commit, sources and obligations, the date and the outcome are recorded in the investigation record, through its review issue ([#21](https://github.com/cdcavell/RCDS/issues/21), [#89](https://github.com/cdcavell/RCDS/issues/89), [#104](https://github.com/cdcavell/RCDS/issues/104), [#122](https://github.com/cdcavell/RCDS/issues/122), [#141](https://github.com/cdcavell/RCDS/issues/141), [#187](https://github.com/cdcavell/RCDS/issues/187), [#204](https://github.com/cdcavell/RCDS/issues/204)). Only then are the corresponding preprint claims updated, and only those claims. A review covers the text it reviewed: if a reviewed claim later changes materially, the preprint marks it *pending recheck* until the record shows a new review. The mathematical review issues stay separate. The four planning reviews (#232, #250, #266, #276) are recorded through dated planning-record supplements, not the mathematical claim-evidence crosswalk. Their dispositions do not authorize activation.

### Maintenance triggers

The preprint is updated in the pull request that causes the change, not by a periodic task. Triggers:

- a new or changed investigation record, or a newly activated investigation;
- a counterexample, correction or changed classification;
- a change of scope or priority by the maintainer;
- a review disposition on #21, #89, #104, #122, #141, #187 or #204, or an acceptance decision such as #23;
- publication of a finalized paper (#134).

### Maintainer review checklist

Before merging a substantive revision, the maintainer checks that:

- each changed claim matches its record at the pinned commit, with the same classification and status;
- nothing is labelled reviewed, accepted, validated, peer reviewed or new unless its record says so;
- negative findings and limitations that bear on a changed section are still reported;
- the revision number, date, evidence commit, revision history row and crosswalk are updated;
- the site build and its tests pass, and the rendered page shows the disclaimer, math and citations correctly;
- AI assistance is disclosed.

### Snapshots and archival

Immutable Git commits are the snapshots. A manuscript-specific release or Zenodo deposit needs a separate maintainer decision; ongoing revisions of the living page are not new publications.

### Worked scenario (hypothetical)

This scenario is invented to show the procedure. It describes no actual review, finding or error.

Suppose an independent reviewer under #104 found a gap in the RCDS-003 P5 argument that the Cantor-pairing fixed point is not terminal. The reviewer's finding, identity, independence and reviewed commit go into the RCDS-003 review log first. The record then marks the P5 non-terminality claim as having a gap, keeping the original argument and adding the corrected one or the open step, and its classification changes only if the record says so. RCDS-003 stays *Active: open for independent review* unless the maintainer decides otherwise in the register. In the preprint, the next revision marks the P5 bullet and the P5 crosswalk row as "Corrected in revision N" (or "Gap found in revision N; open"), checks whether the "invertibility is not universality" finding and the P6 conclusion depend on it (P6 does not, according to its record), records the record commit, the classification before and after and the affected sections in the revision history, and leaves every other investigation's text unchanged. Issue #104 stays open until its own disposition.

## Writing format

Sections are Markdown files in this folder, written in the subset of Pandoc Markdown that the site builder renders, so that the same sources can later be typeset by Pandoc or Quarto without rewriting:

- Inline math as `$...$` and display math as `$$...$$`, in TeX notation. Use `\$` for a literal dollar sign.
- Citations as `[@key]`, `[@key, p. 12]`, `[@a; @b]`, or `[-@key]` for the year only, where each key is an entry in [`literature/bibliography.bib`](../../literature/bibliography.bib).
- A line containing only `[TOC]` is rendered as a table of contents by the site builder. Heading text sets each section's anchor, so a heading is renamed only in a substantive revision that also fixes the links to it.

The project site renders math as MathML and links citations to the [references](../../literature/bibliography.bib) page. A build fails on math that cannot be converted or on a citation key that is not in the bibliography, so pull requests that break either are caught before merge.

## Licence

The manuscript text is documentation, licensed under [CC BY 4.0](../../LICENSE-CC-BY-4.0.txt); code in the repository is under the [MIT License](../../LICENSE.txt). See the [License section of the README](../../README.md#license).

## Finalized paper and archival (deferred)

- **PDF output.** No finalized PDF exists. A fixed, versioned PDF, and the pinned toolchain that produces it, are tracked under [issue #134](https://github.com/cdcavell/RCDS/issues/134). It needs its own readiness review and a separate maintainer approval of the exact file before publication. Until then the preprint states that no finalized paper is available and has no download link or placeholder.
- **Archival.** The repository is archived on Zenodo as software. Whether the paper receives its own archival record and DOI will be decided separately when a finalized paper is ready.
