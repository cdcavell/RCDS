# Run sheet: refresh `ncat-baseline` and bring it into `main`

This run sheet is the step-by-step version of the [maintenance flow](README.md#maintenance-flow) for RCDS. Use it when a new [NetCoreApplicationTemplate](https://github.com/AsiBackbone/NetCoreApplicationTemplate) (NCAT) release should replace the inherited scaffold. It is adapted from the ReferenceApplication walkthrough [Supplemental: Refresh NCAT Baseline](https://asibackbone.github.io/ReferenceApplication/walkthrough/refresh-ncat-baseline.html), with the RCDS branch names, tag names, rulesets and divergences from the scaffold.

The refresh produces two pull requests, reviewed separately:

1. **Baseline PR into `ncat-baseline`.** Only the raw difference between two clean NCAT scaffolds. Merged, then tagged `ncat/v<new>`.
2. **Integration PR into `main`.** That tagged commit cherry-picked onto `main`, with conflicts resolved in favor of intentional RCDS changes, validated by every required check.

Keeping them apart lets a reviewer tell the upstream NCAT change from the choices RCDS made about it.

## RCDS facts this run sheet relies on

| Item | Value |
| --- | --- |
| Current baseline | `ncat/v2.11.19` (annotated tag) on `ncat-baseline` commit `ab8f458` |
| Template package | `NetCoreApplicationTemplate`, short name `netcoreapp-template` |
| Generation inputs | `--name RCDS --authProvider cookie --dbProvider sqlite --skipRestore true` (the template defaults for both options) |
| `ncat-baseline` ruleset | Pull request only, squash merge only, linear history, Copilot review, **no required checks** |
| `ncat/v*` tag ruleset | Tags cannot be deleted, moved or updated once pushed, and there is no bypass |
| `main` ruleset | Squash merge only, linear history, branch up to date, the required checks listed in the [README](README.md#main-branch-security-baseline-main-branch-rulesetjson), Copilot review |
| Dependabot | Targets `main` only, so `main` usually carries newer package versions and image digests than the baseline |

The generation inputs were checked on 2026-12-26: generating NCAT 2.11.19 with the inputs above, twice, gave byte-identical output, and mirroring it onto `ncat/v2.11.19` staged no changes. On that date 2.11.19 was also the newest NCAT release on NuGet.org.

Never pass `--force` to `dotnet new` over a checkout of `main`. It would overwrite RCDS files and leave no record of what the release changed.

## 0. Before you start

- Check for a newer release. The NuGet.org versions list is at `https://api.nuget.org/v3-flatcontainer/netcoreapplicationtemplate/index.json`; read the NCAT release notes for the new version.
- Make sure no other `ncat-baseline` pull request is open.
- Have a clean clone with tags fetched, the .NET SDK that `global.json` names (or a later patch), Git, and PowerShell 7 on Windows. The mirroring step uses `robocopy`, which ships with Windows; a POSIX equivalent is given below it.
- Expect the template install commands to change which NCAT version is installed on the machine. The procedure leaves the new one installed.

The commands run in one PowerShell session, because later steps use the variables set in step 1.

## 1. Set the versions and generate the scaffolds

Run from a folder **outside** the repository, for example `D:\GitHub`:

```powershell
$Old = '2.11.19'
$New = '<new NCAT version>'
$Repo = 'D:\GitHub\RCDS'
$BaselineBranch = "ncat/refresh-$New"          # PR into ncat-baseline
$IntegrationBranch = "chore/adopt-ncat-$New"   # PR into main
$Scratch = Join-Path (Get-Location) "ncat-refresh-$($New -replace '\.', '')"
$OldArgs = @('--name', 'RCDS', '--authProvider', 'cookie', '--dbProvider', 'sqlite', '--skipRestore', 'true')
$NewArgs = $OldArgs   # change only if step 1 finds a new option or default

New-Item -ItemType Directory -Path $Scratch | Out-Null
Set-Location $Scratch
```

Branch names are free to choose, but must not start with `ncat/v`, which the tag ruleset reserves for tags.

Generate the old scaffold, then the new one twice:

```powershell
dotnet new uninstall NetCoreApplicationTemplate   # an error here just means it was not installed
dotnet new install "NetCoreApplicationTemplate@$Old"
dotnet new netcoreapp-template --help > "options-$Old.txt"
dotnet new netcoreapp-template @OldArgs --output old

dotnet new uninstall NetCoreApplicationTemplate
dotnet new install "NetCoreApplicationTemplate@$New"
dotnet new netcoreapp-template --help > "options-$New.txt"
dotnet new netcoreapp-template @NewArgs --output new
dotnet new netcoreapp-template @NewArgs --output new-repeat
```

### Check the options

```powershell
git diff --no-index -- "options-$Old.txt" "options-$New.txt"
```

`old` must always be generated with the historical inputs (`$OldArgs`), because step 2 compares it with the immutable `ncat/v$Old` tag, and the old template cannot accept an option it does not have. If the new release adds an option or changes a default, decide the value RCDS uses, set `$NewArgs` to pass it explicitly, and regenerate both `new` and `new-repeat` with it. Say in the baseline PR that the delta includes this input change, and update the generation inputs in the table above in the integration PR.

### Check that generation is deterministic

```powershell
git diff --no-index --stat -- new new-repeat
```

This must print nothing. Any difference (GUIDs, ports, timestamps) would show up as noise in every refresh; stop and decide how to handle those files first.

## 2. Confirm the current baseline and prepare a worktree

```powershell
Set-Location $Repo
git switch main
git pull --ff-only
git fetch origin --tags

$tagCommit = git rev-list -n 1 "ncat/v$Old"
$baselineCommit = git rev-list -n 1 origin/ncat-baseline
if (-not $tagCommit) { throw "Tag ncat/v$Old not found." }
if ($tagCommit -ne $baselineCommit) { throw "origin/ncat-baseline has moved since ncat/v$Old. Investigate first." }

git worktree add "..\RCDS-ncat-$New" -b $BaselineBranch origin/ncat-baseline
Set-Location "..\RCDS-ncat-$New"
```

Define the helper that replaces the worktree contents with a scaffold and stages it. Staging through Git normalizes line endings with the baseline's own `.gitattributes` and records additions and deletions, which is why the delta is mirrored rather than applied as a patch:

```powershell
function Sync-Scaffold {
  param([Parameter(Mandatory)][string] $Source)
  robocopy $Source . /MIR /XD .git /XF .git /NFL /NDL /NJH /NJS /NP | Out-Null
  if ($LASTEXITCODE -ge 8) { throw "robocopy failed with exit code $LASTEXITCODE." }
  git add --all
  git add --renormalize .
}
```

On Linux or macOS, the same mirror is `find . -mindepth 1 -maxdepth 1 ! -name .git -exec rm -rf {} +` followed by `cp -a "$Source/." .` and the two `git add` commands.

### Verify the baseline still equals the old scaffold

```powershell
Sync-Scaffold "$Scratch\old"
git diff --cached --quiet
if ($LASTEXITCODE -ne 0) { git diff --cached --stat; throw "ncat-baseline does not match a fresh NCAT $Old scaffold." }
```

Nothing may be staged. If something is, the baseline was edited after generation or was generated with other inputs. Do not continue, and do not fix it by hand.

## 3. Stage, review and open the baseline PR

```powershell
Sync-Scaffold "$Scratch\new"
git diff --cached --check
git diff --cached --stat
git diff --cached
```

The staged diff must contain only files the scaffold generates. Look for anything RCDS-specific (`docs/`, `eng/`, `site/`, `literature/`, `.github/`, `CHANGELOG.md`, `RESEARCH_STATUS.md`, `CITATION.cff`, `.zenodo.json`, `LICENSE-CC-BY-4.0.txt`); none of these exist on `ncat-baseline` and none may appear. Review a change to `.gitattributes` with extra care, because it changes how every other file is normalized. Optionally save the delta for the PR:

```powershell
git diff --cached --binary --output="$Scratch\ncat-$Old-to-$New.patch"
```

Optionally validate the raw scaffold locally:

```powershell
dotnet restore RCDS.slnx --locked-mode
dotnet build RCDS.slnx --configuration Release --no-restore
dotnet test --solution RCDS.slnx --configuration Release --no-build
```

`ncat-baseline` has no required checks on purpose. A failure here is recorded in the PR description, not fixed: fixing it would modify the release. It gets fixed on the integration branch.

Commit, push and open the PR **against `ncat-baseline`**:

```powershell
git commit -m "chore(baseline): refresh NCAT baseline to $New"
git push -u origin $BaselineBranch
```

In the description, give the old and new versions, the generation inputs, the results of the option and determinism checks, and the `--stat` of the staged diff. Copilot review is requested automatically. Answer its findings in the conversation and resolve them, but do not change generated files to satisfy them; anything worth fixing is fixed in the integration PR. Squash-merge, keeping the commit title above.

## 4. Tag the new baseline

The tag cannot be moved or deleted once pushed, so check the commit before pushing it:

```powershell
Set-Location $Repo
git fetch origin
git log origin/ncat-baseline -1 --oneline     # must be the squash commit of the baseline PR

git tag -a "ncat/v$New" origin/ncat-baseline -m "Pristine NCAT v$New baseline for RCDS"

# Before pushing: the tagged tree must equal the reviewed branch (pull it in its worktree first if the PR got later pushes),
# and the tag must sit directly on ncat/v$Old.
git diff --quiet $BaselineBranch "ncat/v$New"
if ($LASTEXITCODE -ne 0) { git tag -d "ncat/v$New"; throw "ncat-baseline differs from the reviewed branch $BaselineBranch." }
if ((git rev-parse "ncat/v$New^") -ne (git rev-list -n 1 "ncat/v$Old")) { git tag -d "ncat/v$New"; throw "The tagged commit's parent is not ncat/v$Old." }
git diff --stat "ncat/v$Old" "ncat/v$New"     # must match the delta reviewed in step 3

git push origin "ncat/v$New"
```

A local tag can still be deleted (`git tag -d`); only the pushed tag is protected.

## 5. Bring it into `main`

```powershell
git switch --create $IntegrationBranch origin/main
git cherry-pick -x "ncat/v$New"
```

Cherry-pick is the default. `main` descends from `ff4b92b`, so `git merge "ncat/v$New"` on the working branch also works and is the fallback when a cherry-pick produces conflicts that need full three-way context. But `main` only accepts squash merges, so the merge parent is lost and every later refresh again computes its merge base from `ff4b92b`. A single cherry-picked commit is one reviewable change, and `git diff ncat/v<old> ncat/v<new>` always reproduces what a refresh brought in.

### Resolve conflicts

RCDS diverges from the scaffold in a small, known set of files. Resolve them as follows:

| File | Rule |
| --- | --- |
| `Directory.Build.props` | Keep the RCDS `VersionPrefix`, `VersionSuffix`, `AssemblyVersion`, `FileVersion`, `RepositoryUrl` and `PackageProjectUrl`. The RCDS version is independent of the NCAT version, which only the tags record. Adopt every other NCAT change. |
| `Directory.Packages.props` | Stay on the package major line compatible with the current target framework and inherited NCAT release; within that major line, keep the **higher** of the `main` and NCAT versions because Dependabot may have moved `main` ahead. Never adopt a higher major solely because its version is numerically greater; that requires a separately reviewed framework or dependency-major migration. Keep pins RCDS added (such as `Microsoft.Bcl.Cryptography` and the two `Microsoft.AspNetCore.Components.WebAssembly` packages) unless the release makes them redundant. Adopt new packages and removals from NCAT. |
| `global.json` | Keep the higher SDK version. When it changes, update `BrowserPackVersion` in `src/RCDS.WebAssembly/RCDS.WebAssembly.csproj` to the .NET runtime version of that SDK. |
| `Dockerfile` | Keep the newer image tags and digests (Dependabot-managed). Preserve the `RCDS.Core` and `RCDS.Laboratory.Shared` project and lock-file COPY steps before locked restore, since `RCDS.Web` references both (issues #93 and #384). Adopt other NCAT changes. |
| `README.md` | Keep the RCDS README. The NCAT README moved to [`docs/software-laboratory.md`](../../docs/software-laboratory.md), so port the README hunks from `git diff ncat/v$Old ncat/v$New -- README.md` into that file by hand, leaving its provenance note and closing sections intact. |
| `.editorconfig` | Keep the RCDS header comment. Adopt every NCAT rule change. |
| `.gitignore` | Adopt NCAT's changes and keep the RCDS block at the end (site output and `.venv`). |
| `RCDS.slnx` | Adopt NCAT's changes and keep the `LICENSE-CC-BY-4.0.txt` entry and the RCDS projects (`RCDS.Core`, `RCDS.Laboratory.Shared`, `RCDS.Rcds005.FiniteChecks`, `RCDS.Rcds006.FiniteChecks`, `RCDS.WebAssembly`, `RCDS.Core.Tests`, `RCDS.Laboratory.Shared.Tests`, `RCDS.WebAssembly.Tests`). |
| `**/packages.lock.json` | Never hand-merge. Take the `main` side, then regenerate (below). |
| RCDS projects (`src/RCDS.Core`, `src/RCDS.Laboratory.Shared`, `src/RCDS.Rcds005.FiniteChecks`, `src/RCDS.Rcds006.FiniteChecks`, `src/RCDS.WebAssembly`, `tests/RCDS.Core.Tests`, `tests/RCDS.Laboratory.Shared.Tests`, `tests/RCDS.WebAssembly.Tests`) | Not part of the scaffold. NCAT has no files there, so they should not conflict; keep them as they are on `main`. |
| `src/RCDS.Web/RCDS.Web.csproj` | Preserve the project references to `RCDS.Core` and `RCDS.Laboratory.Shared` for the Interactive Laboratory. Adopt other NCAT changes. |
| `src/RCDS.Web/Controllers/LaboratoryController.cs`, `Laboratory/`, laboratory view models and views, `wwwroot/css/laboratory.css`, `tests/RCDS.Web.Tests/Laboratory/`, `tests/Fixtures/Rcds007/` | Keep these RCDS-specific presentation and test files on `main`; do not move them to `ncat-baseline`. Preserve the laboratory links in the inherited `Pages/Index.cshtml` and `Views/Account/Login.cshtml` while applying upstream changes. |
| Everything else in `src/` and `tests/` | NCAT's version should apply cleanly where RCDS has not changed inherited code. A conflict here means RCDS has changed inherited code since the last refresh; stop and review it. Keep EF Core migrations exactly as NCAT generated them. |

Clear conflicted lock files and regenerate them from the resolved `Directory.Packages.props`:

```powershell
git diff --name-only --diff-filter=U -- '*packages.lock.json' | ForEach-Object { git checkout --ours -- $_ }
dotnet restore RCDS.slnx --force-evaluate
git add --all
git cherry-pick --continue
```

During a cherry-pick, `--ours` is the `main` side.

After regenerating, check that the `RCDS.Core` and `RCDS.Laboratory.Shared` project references remain present in the Web project and regenerated Web/Web.Tests lock files. Check that the `RCDS.Infrastructure` project reference in `tests/RCDS.Web.Tests/packages.lock.json` still carries the RCDS version from `Directory.Build.props` (for example `[0.0.0-alpha-1, )`), not the NCAT version. The NCAT lock file records the NCAT version, so the cherry-pick can bring it in.

### Update what records the NCAT version

Replace `2.11.19` (or the previous version) with the new one in:

- `README.md` (the "Why the repository contains an ASP.NET Core application" section and the provenance table)
- `src/README.md` and `tests/README.md` (provenance notes)
- `docs/software-laboratory.md` (provenance note and closing section)
- `eng/repository-controls/README.md` (branch model table) and the facts table in this run sheet
- `.zenodo.json`: the `isDerivedFrom` related identifier is the DOI of the NCAT release, so replace it with the DOI of the new release

Search for leftovers with `git grep -n "$Old" -- ':!*packages.lock.json' ':!CHANGELOG.md'`. Earlier CHANGELOG entries stay as they are.

Add a CHANGELOG entry under `## [Unreleased]`, in `### Changed`, for example: "Inherited scaffold refreshed from NCAT v2.11.19 to v<new> (baseline tag `ncat/v<new>`)", with any package changes under `### Dependencies`.

### Validate and open the integration PR

```powershell
dotnet restore RCDS.slnx --force-evaluate
dotnet restore RCDS.slnx --locked-mode
dotnet build RCDS.slnx --configuration Release --no-restore
dotnet format RCDS.slnx --verify-no-changes --no-restore
dotnet test --solution RCDS.slnx --configuration Release --no-build
```

The first restore can change lock files even after a clean cherry-pick; commit those changes. Also run the site build tests if a Markdown file under `docs/` changed (see [`site/README.md`](../../site/README.md)).

Push and open the PR **against `main`**. Link the baseline PR and the `ncat/v<new>` tag, and list each conflict and how it was resolved. All required checks must pass and the branch must be up to date. Fix Copilot findings on this branch. When squash-merging, keep the `(cherry picked from commit …)` line in the commit message so `main` records which baseline commit it adopted.

## 6. Clean up

After both PRs are merged:

```powershell
Set-Location $Repo
git switch main
git worktree remove "..\RCDS-ncat-$New"
git branch -D $BaselineBranch $IntegrationBranch
Remove-Item -Recurse -Force $Scratch
```

`git branch -D` is needed because squash merges do not make the local branches ancestors of their targets. Delete the remote branches too if GitHub did not do it on merge.

## If something goes wrong

- **The baseline check in step 2 fails.** `ncat-baseline` is not what NCAT `$Old` generates. Find out why before refreshing; restore it through a PR to `ncat-baseline`, never by a direct edit.
- **A tag was pushed to the wrong commit.** The tag ruleset blocks moving or deleting it, with no bypass. Correcting it means the repository owner temporarily disabling the ruleset in the repository settings, then re-enabling it unchanged. Avoid this by checking the commit in step 4.
- **The integration PR fails a required check because of the release itself.** Fix it on the integration branch and describe the fix in the PR. Do not change `ncat-baseline`.
