# Version roadmap

The milestones after the current release are proposals, not commitments. The research itself decides how and when they progress: a milestone may be split, merged, reordered or dropped as investigations produce results, counterexamples or dead ends. Released versions and their contents are recorded in the [changelog](../CHANGELOG.md).

| Version | Milestone | Status |
| --- | --- | --- |
| 0.0.0-alpha-0 | Pristine software initialization | Released |
| 0.0.0-alpha-1 | Research infrastructure, governance and archival foundation | Released |
| 0.0.0-alpha-2 | Initial mathematical abstractions and domain modeling | Released |
| 0.0.0-alpha-3 | Initial computational implementation | Released |
| 0.0.0-alpha-4 | Initial simulation and experimental capabilities | Released |
| 0.0.0-alpha-5 | RCDS-001 causal morphisms and recursion | Released |
| 0.0.0-alpha-6 | RCDS-002 self-similarity and reversible composition | Released; open for independent review (#141) |
| 0.0.0-alpha-7 | RCDS-004 causal orders and spacetime | Released; open for independent review (#187) |
| 0.0.0-alpha-8 | RCDS-007 relational time | Released; bounded Page–Wootters draft reproduction #203 completed with outcome *mixed*; independent review open under #204 |
| 0.0.0-alpha-9 | RCDS-008 Phase 0 literature and definition audit | Release preparation; C0 (no suitable target within the bounded audit), Planned, not independently reviewed; separate Phase 0 review open under #232 |
| 0.1.0-alpha | First integrated experimental research framework | Proposed |

The [working paper](paper/README.md) grows alongside these milestones. Since 2026-12-17 it is a [living preprint](paper/preprint.md) that summarizes the active investigation records, labelled as provisional, and is revised as the records change. Its sections follow the research rather than the version numbers; a revision of the living preprint is not a release, and a finalized PDF ([#134](https://github.com/cdcavell/RCDS/issues/134)) is a separate, deferred deliverable.

Under the [current priority](../RESEARCH_STATUS.md#current-priority), progress is measured by research work (the seven open independent-review gates and the completed bounded reproductions) rather than by releases: no new infrastructure is added unless a research need exposes a gap, and the next milestone is reached through research work, not tooling. RCDS-007 remains Active for T2 only; its O1–O5 draft is complete with outcome *mixed*, and independent review is open under #204.

The alpha-5 software release was published on 2026-12-17 and its [GitHub milestone](https://github.com/cdcavell/RCDS/milestone/4) is closed. The [alpha-6 GitHub milestone](https://github.com/cdcavell/RCDS/milestone/5) was closed on 2026-12-19 after its RCDS-002 bounded work and release preparation were completed; its remaining open review, publication and site work moved to alpha-7 without changing any gate. Preparing or publishing a software release does not close carried issues, change their gates or establish a mathematical result. Software tags use the `v` prefix (for example `v0.0.0-alpha-6`); GitHub milestones and software versions omit it. Release publication and archival status are tracked on [GitHub Releases](https://github.com/cdcavell/RCDS/releases); milestone completion alone does not publish a release or authorize additional research scope.

The [alpha-7 GitHub milestone](https://github.com/cdcavell/RCDS/milestone/6) covered RCDS-004. After the maintainer confirmed the issue #182 source audit, selected candidate K1 under [#183](https://github.com/cdcavell/RCDS/issues/183) and completed the bounded reproduction under [#184](https://github.com/cdcavell/RCDS/issues/184), the bridge (#185), laboratory specimen (#186), review packet (#187) and living-preprint reconciliation (#188) were completed as preparation or provisional work. RCDS-004 remains open for independent review under [#187](https://github.com/cdcavell/RCDS/issues/187); no human review has occurred. The milestone was closed on 2026-12-20, and all open work was moved to alpha-8 without changing any research, review, publication or release gate. Release preparation sets the repository version to `0.0.0-alpha-7`; it does not create the `v0.0.0-alpha-7` tag, publish a GitHub Release or authorize archival.

The [alpha-8 GitHub milestone](https://github.com/cdcavell/RCDS/milestone/7) started with RCDS-007's bounded primary-source audit and route comparison ([#201](https://github.com/cdcavell/RCDS/issues/201)). After that packet and its supplement merged, the maintainer selected T2 and activated RCDS-007 under [#202](https://github.com/cdcavell/RCDS/issues/202): one finite instance of the Page–Wootters (1983) §II spin model, testing the §III conditional-expectation identity. The [authoritative record](investigations/RCDS-007.md) has provisional draft arguments for O1–O5 and draft outcome *mixed*; [#203](https://github.com/cdcavell/RCDS/issues/203) is completed and independent review is open under [#204](https://github.com/cdcavell/RCDS/issues/204) using the [commit-pinned packet](rcds-007-review-packet.md). The separately authorized local laboratory specimen evaluates that declared instance on an exact bounded quarter-turn grid; it illustrates the record and does not prove the continuous identity. Alpha-8 carries all seven open investigation-wide independent reviews (#21, #89, #104, #122, #141, #187 and #204), accepted-findings and finalized-PDF work (#23 and #134), and reviewer discovery #151. Release preparation sets the repository version to `0.0.0-alpha-8` while leaving those open gates unchanged; it does not create the `v0.0.0-alpha-8` tag, publish a GitHub Release, authorize archival or establish a mathematical or physical result.

Alpha-8 was [published](https://github.com/cdcavell/RCDS/releases/tag/v0.0.0-alpha-8) on 2026-12-20. Alpha-9 records the completed RCDS-008 planning proposal and Phase 0 audits (#220, #221, #222 and #226), synthesis (#223), and the [maintainer-approved C0 disposition](rcds-008-preliminary-definitions.md#maintainer-decision-c0-no-suitable-target-issue-224) (#224), with the [specialized independent Phase 0 review packet](rcds-008-phase-0-review-packet.md) (#232). C1 remains a control and C2 unresolved; RCDS-008 remains Planned, not independently reviewed, with no selected target, activation or authoritative investigation record. The seven active-investigation review gates remain open, as do review coordination (#207), reviewer discovery (#151), accepted findings (#23) and the deferred finalized PDF (#134). Release preparation sets the software version to `0.0.0-alpha-9`; it does not publish a tag or release, authorize Zenodo archival, change GitHub milestones, or establish any mathematical or physical result.

A milestone describes the state of the software and its supporting infrastructure. Reaching one does not imply that any research claim has been established; see [RESEARCH_STATUS.md](../RESEARCH_STATUS.md).

## Release procedure

1. Complete the release's changes on a branch and record them under `[Unreleased]` in the changelog.
2. Move the `[Unreleased]` entries under a new version heading, and update `VersionSuffix` (or `VersionPrefix`) in `Directory.Build.props`. Project references in `packages.lock.json` files carry the version, so update them in the same change.
3. Run the Release build and the full test suite.
4. Merge the branch into `main` through a pull request.
5. Create an annotated tag `vX.Y.Z[-suffix]` on the resulting `main` commit and push it.
6. Publish the GitHub release from that tag (as a pre-release while the version has a suffix) and confirm that Zenodo archived it and minted a DOI.
7. Delete the completed release branch.
