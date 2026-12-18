# Version roadmap

The milestones after the current release are proposals, not commitments. The research itself decides how and when they progress: a milestone may be split, merged, reordered or dropped as investigations produce results, counterexamples or dead ends. Released versions and their contents are recorded in the [changelog](../CHANGELOG.md).

| Version | Milestone | Status |
| --- | --- | --- |
| 0.0.0-alpha-0 | Pristine software initialization | Released |
| 0.0.0-alpha-1 | Research infrastructure, governance and archival foundation | Released |
| 0.0.0-alpha-2 | Initial mathematical abstractions and domain modeling | Released |
| 0.0.0-alpha-3 | Initial computational implementation | Released |
| 0.0.0-alpha-4 | Initial simulation and experimental capabilities | Released |
| 0.0.0-alpha-5 | RCDS-001 causal morphisms and recursion | Milestone complete |
| 0.0.0-alpha-6 | RCDS-002 self-similarity and reversible composition | In progress: activated 2026-12-18; bounded draft reproduction (#138) complete; open for independent review (#141) |
| 0.1.0-alpha | First integrated experimental research framework | Proposed |

The [working paper](paper/README.md) grows alongside these milestones. Since 2026-12-17 it is a [living preprint](paper/preprint.md) that summarizes the active investigation records, labelled as provisional, and is revised as the records change. Its sections follow the research rather than the version numbers; a revision of the living preprint is not a release, and a finalized PDF ([#134](https://github.com/cdcavell/RCDS/issues/134)) is a separate, deferred deliverable.

Under the [current priority](../RESEARCH_STATUS.md#current-priority), progress is measured by research work (independent reviews of RCDS-005 and the completed bounded RCDS-006, RCDS-003, RCDS-001 and RCDS-002 draft reproductions) rather than by releases: no new infrastructure is added unless a research need exposes a gap, and the next milestone is reached through research work, not tooling.

The alpha-5 software milestone is complete and its [GitHub milestone](https://github.com/cdcavell/RCDS/milestone/4) is closed; release publication is a separate step. The four alpha-5 independent human review issues ([#21](https://github.com/cdcavell/RCDS/issues/21), [#89](https://github.com/cdcavell/RCDS/issues/89), [#104](https://github.com/cdcavell/RCDS/issues/104), [#122](https://github.com/cdcavell/RCDS/issues/122)) remain open; the working-paper issue ([#23](https://github.com/cdcavell/RCDS/issues/23)) remains deferred until accepted RCDS-005 findings suitable for publication are identified, and the finalized PDF ([#134](https://github.com/cdcavell/RCDS/issues/134)) remains deferred. All six have been carried forward to the [0.0.0-alpha-6 GitHub milestone](https://github.com/cdcavell/RCDS/milestone/5), alongside the seven RCDS-002 work packages ([#136](https://github.com/cdcavell/RCDS/issues/136)–[#142](https://github.com/cdcavell/RCDS/issues/142); checked 2026-12-17). Alpha-6 is in progress, not a release commitment. The maintainer completed source verification and closed [#136](https://github.com/cdcavell/RCDS/issues/136) on 2026-12-18, approved arXiv v2 as the authoritative locator edition, and selected C1 under [#137](https://github.com/cdcavell/RCDS/issues/137). RCDS-002 completed its bounded draft reproduction ([#138](https://github.com/cdcavell/RCDS/issues/138)) and both authorized comparisons (#139, #163); the separate [review packet](rcds-002-review-packet.md) is available and independent review remains pending under [#141](https://github.com/cdcavell/RCDS/issues/141). The milestone itself does not activate the investigation. By the maintainer's 2026-12-17 [alpha-6 review-gate decision](../RESEARCH_STATUS.md#current-priority), source verification and separately approved bounded activation may proceed in parallel with the four open independent-review issues. The [alpha-5 review packet](alpha-5-review-packet.md) makes one-obligation contributions possible without weakening full-investigation coverage. Software tags use the `v` prefix (e.g. `v0.0.0-alpha-5`); GitHub milestones and software versions omit it (e.g. `0.0.0-alpha-6`). Release publication and archival status are tracked on [GitHub Releases](https://github.com/cdcavell/RCDS/releases); milestone completion alone does not publish a release, and the next milestone is not authorization to expand research scope.

A milestone describes the state of the software and its supporting infrastructure. Reaching one does not imply that any research claim has been established; see [RESEARCH_STATUS.md](../RESEARCH_STATUS.md).

## Release procedure

1. Complete the release's changes on a branch and record them under `[Unreleased]` in the changelog.
2. Move the `[Unreleased]` entries under a new version heading, and update `VersionSuffix` (or `VersionPrefix`) in `Directory.Build.props`. Project references in `packages.lock.json` files carry the version, so update them in the same change.
3. Run the Release build and the full test suite.
4. Merge the branch into `main` through a pull request.
5. Create an annotated tag `vX.Y.Z[-suffix]` on the resulting `main` commit and push it.
6. Publish the GitHub release from that tag (as a pre-release while the version has a suffix) and confirm that Zenodo archived it and minted a DOI.
7. Delete the completed release branch.
