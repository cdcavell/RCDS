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
| 0.0.0-alpha-6 | RCDS-002 self-similarity and reversible composition | Milestone complete; open for independent review (#141) |
| 0.0.0-alpha-7 | RCDS-004 causal orders and spacetime | In progress: RCDS-004 bounded reproduction completed (#184, draft outcome agrees, provisional); open for independent review (#187) |
| 0.1.0-alpha | First integrated experimental research framework | Proposed |

The [working paper](paper/README.md) grows alongside these milestones. Since 2026-12-17 it is a [living preprint](paper/preprint.md) that summarizes the active investigation records, labelled as provisional, and is revised as the records change. Its sections follow the research rather than the version numbers; a revision of the living preprint is not a release, and a finalized PDF ([#134](https://github.com/cdcavell/RCDS/issues/134)) is a separate, deferred deliverable.

Under the [current priority](../RESEARCH_STATUS.md#current-priority), progress is measured by research work (independent reviews of RCDS-005 and the completed bounded RCDS-006, RCDS-003, RCDS-001 and RCDS-002 draft reproductions, and the bounded RCDS-004 reproduction activated on 2026-12-19) rather than by releases: no new infrastructure is added unless a research need exposes a gap, and the next milestone is reached through research work, not tooling.

The alpha-5 software release was published on 2026-12-17 and its [GitHub milestone](https://github.com/cdcavell/RCDS/milestone/4) is closed. The alpha-6 software milestone is complete for release preparation: the maintainer verified the RCDS-002 source audit and selected C1 on 2026-12-18, the bounded draft reproduction ([#138](https://github.com/cdcavell/RCDS/issues/138)), two authorized comparisons (#139, #163), laboratory specimen (#140), review packet and living-preprint reconciliation are complete. Independent review remains pending under [#141](https://github.com/cdcavell/RCDS/issues/141). The live [alpha-6 GitHub milestone](https://github.com/cdcavell/RCDS/milestone/5) still has eight open issues (checked 2026-12-19): five independent reviews ([#21](https://github.com/cdcavell/RCDS/issues/21), [#89](https://github.com/cdcavell/RCDS/issues/89), [#104](https://github.com/cdcavell/RCDS/issues/104), [#122](https://github.com/cdcavell/RCDS/issues/122), [#141](https://github.com/cdcavell/RCDS/issues/141)), the deferred accepted-findings and finalized-PDF work ([#23](https://github.com/cdcavell/RCDS/issues/23), [#134](https://github.com/cdcavell/RCDS/issues/134)), and the site-navigation follow-up [#168](https://github.com/cdcavell/RCDS/issues/168). Preparing or publishing the software release does not close them, change their gates or establish a mathematical result. Software tags use the `v` prefix (for example `v0.0.0-alpha-6`); GitHub milestones and software versions omit it. Release publication and archival status are tracked on [GitHub Releases](https://github.com/cdcavell/RCDS/releases); milestone completion alone does not publish a release or authorize additional research scope.

The [alpha-7 GitHub milestone](https://github.com/cdcavell/RCDS/milestone/6) covers RCDS-004. After the maintainer confirmed the issue #182 source audit, the maintainer selected candidate K1 on 2026-12-19 under [#183](https://github.com/cdcavell/RCDS/issues/183), and RCDS-004's bounded reproduction ([#184](https://github.com/cdcavell/RCDS/issues/184)) was completed by maintainer decision on 2026-12-19, with provisional draft arguments, finite checks and the draft outcome *agrees* (provisional); the record is open for independent review ([#187](https://github.com/cdcavell/RCDS/issues/187)), and no human review has occurred. The bridge to an RCDS example (#185), a conditional laboratory specimen (#186), independent review (#187) and living-preprint reconciliation (#188) follow; activation establishes no result.

A milestone describes the state of the software and its supporting infrastructure. Reaching one does not imply that any research claim has been established; see [RESEARCH_STATUS.md](../RESEARCH_STATUS.md).

## Release procedure

1. Complete the release's changes on a branch and record them under `[Unreleased]` in the changelog.
2. Move the `[Unreleased]` entries under a new version heading, and update `VersionSuffix` (or `VersionPrefix`) in `Directory.Build.props`. Project references in `packages.lock.json` files carry the version, so update them in the same change.
3. Run the Release build and the full test suite.
4. Merge the branch into `main` through a pull request.
5. Create an annotated tag `vX.Y.Z[-suffix]` on the resulting `main` commit and push it.
6. Publish the GitHub release from that tag (as a pre-release while the version has a suffix) and confirm that Zenodo archived it and minted a DOI.
7. Delete the completed release branch.
