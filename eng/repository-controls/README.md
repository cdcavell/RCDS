# Repository controls

This folder holds exports of the GitHub rulesets that protect the RCDS repository, together with the branch model they enforce. The JSON files are records of the live configuration, not its source: GitHub does not read them. When a ruleset changes in GitHub, export it again (see [Re-exporting a ruleset](#re-exporting-a-ruleset)).

## Branch model

| Ref | Contents | Purpose |
| --- | --- | --- |
| `main` | RCDS: the research lab, its documentation and its software | All development and all quality gates |
| `ncat-baseline` | Only pristine, unmodified [NetCoreApplicationTemplate](https://github.com/AsiBackbone/NetCoreApplicationTemplate) (NCAT) releases | Immutable reference copy of the upstream scaffold |
| `ncat/vX.Y.Z` tags | One tag per NCAT release imported to `ncat-baseline` (currently `ncat/v2.11.19`) | Fixed pointer to each imported release |

`ncat-baseline` is a vendor branch. Nothing written for RCDS is ever committed there, and NCAT releases are never edited there. Its only job is to record exactly what each upstream release contained, so that RCDS changes can always be compared against an untouched baseline.

## Maintenance flow

1. **Import a release.** Replace the contents of `ncat-baseline` with the new, unmodified NCAT release through a pull request to `ncat-baseline`, then tag the result `ncat/vX.Y.Z`.
2. **Bring it into RCDS.** Open a pull request to `main` that applies the upstream change. The default is to cherry-pick the tagged baseline commit onto a working branch. A three-way merge of `ncat-baseline` into a working branch is the fallback when a cherry-pick cannot resolve cleanly; because `main` accepts only squash merges, that merge's ancestry is not kept, so it gives no head start to the next refresh. Resolve conflicts in favor of RCDS changes where they intentionally diverge from NCAT.
3. **Validate on `main`.** The pull request to `main` runs every required check listed below. That is where the imported code is built, tested and scanned.

The [refresh run sheet](refresh-ncat-baseline.md) gives the exact commands for each step, the RCDS generation inputs and the conflict-resolution rules.

Dependabot targets `main` only (the default branch; `.github/dependabot.yml` sets no `target-branch`). Dependency updates are never applied to `ncat-baseline`, because that would stop it being a pristine copy of the release.

## Rulesets

### Main branch security baseline (`main-branch-ruleset.json`)

Applies to `refs/heads/main`. This is the quality gate for everything that reaches RCDS, including code brought in from `ncat-baseline`.

- Blocks deletion and force pushes, and requires linear history.
- Requires a pull request, with conversation resolution, and allows **squash merges only**.
- Requires these status checks, with the branch up to date before merging:
  - `Build and test`
  - `Analyze (csharp)` (CodeQL)
  - `Analyze dependencies with OWASP Dependency-Check`
  - `Analyze workflows with zizmor`
  - `Validate workflows with actionlint`
  - `Validate dependency-check suppressions`
- Requires CodeQL code scanning results: security alerts of medium or higher and other alerts of error or warning block the merge.
- Requests Copilot code review on each push to a non-draft pull request.
- Has no bypass actors.

### NCAT baseline integrity (`ncat-branch-ruleset.json`)

Applies to `refs/heads/ncat-baseline`. This ruleset is an **integrity lock only**.

- Blocks deletion and force pushes, and requires linear history.
- Restricts updates to pull requests (with conversation resolution, squash merges only), so the branch cannot be changed by a direct push.
- Requests Copilot code review on each push to a non-draft pull request.
- Has no bypass actors.

It deliberately has **no required status checks and no CodeQL code scanning rule**. The branch holds upstream releases exactly as published, so a failing check could only be fixed by modifying the release, which would defeat the purpose of the branch. All build, test, and security validation happens when the release is brought into `main`, where the main-branch ruleset applies in full.

### NCAT version tag protection (`ncat-tag-ruleset.json`)

Applies to `refs/tags/ncat/v*`. Blocks deletion, force updates and any other update of NCAT release tags, so that each `ncat/vX.Y.Z` tag keeps pointing at the release it was created for. Has no bypass actors.

## Re-exporting a ruleset

```sh
gh api repos/cdcavell/RCDS/rulesets                 # list ids
gh api repos/cdcavell/RCDS/rulesets/<id>            # fetch one
```

Remove the response fields that change on their own or depend on who asks (`node_id`, `created_at`, `updated_at`, `current_user_can_bypass`, `_links`), and save the rest as the matching JSON file. Keep the ids in the files equal to the live ruleset ids; if a ruleset is deleted and recreated, the file must be re-exported with the new id.
