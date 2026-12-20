# RCDS-006: Observation and horizons

| Field | Value |
| --- | --- |
| Status | Active: open for independent review ([Issue #89](https://github.com/cdcavell/RCDS/issues/89)); bounded draft reproduction completed ([Issue #82](https://github.com/cdcavell/RCDS/issues/82)) |
| Classification | Draft arguments for P1–P3 and exact cases, all provisional; no independently validated finding. By part (details in [Results](#results)): *established result* used: Axler 2.37, 2.39 and 3.13. *Reproduction* (provisional): the Axler 3.15 zero-kernel criterion in P1 and the dual Birkhoff finite-meet construction in P2. *Proved, source not located* (provisional): the explicit P2 bound $\lvert J\rvert\le n-\dim K_I$ only. *Derived from local definitions*: the product-map calculations in P1 and the P3 example. *Counterexample*: the validation cases that refute a stated generalization. |
| Contributors | Christopher D. Cavell (maintainer); AI-assisted preparation and drafting (OpenAI ChatGPT, Anthropic Claude, xAI Grok, Microsoft 365 Copilot and OpenAI Codex as recorded in the preparation record); issue #82 derivations and argument check by OpenAI ChatGPT; PR #85 review revisions by Anthropic Claude; finite C# checks ([issue #91](https://github.com/cdcavell/RCDS/issues/91)) by Anthropic Claude |
| Review | Source locators verified by the maintainer on 2026-12-15; derivations and validation cases drafted and AI-checked; independent human review outstanding, requested under [issue #89](https://github.com/cdcavell/RCDS/issues/89) |

## Question

When does a family of linear observations on a finite-dimensional real vector space jointly distinguish all states, even if individual maps are not injective? Under what hypotheses does a single finite subfamily retain exactly the common kernel, and what bound can be obtained on its size?

This is the single target authorized by the maintainer after [issue #78](https://github.com/cdcavell/RCDS/issues/78), as proposed in [issue #82](https://github.com/cdcavell/RCDS/issues/82). The [preparation record](../rcds-006-preliminary-definitions.md#maintainer-disposition-2026-12-15) preserves the source verification, scope comparison, open choices and activation decision. This record is authoritative for the activated target.

A positive answer is a justified exact mathematical statement with its assumptions and source mapping; a failure requires a documented discrepancy, counterexample or unresolved argument. No originality is assumed. The term *horizons* is retained as programme motivation only, not an object or predicate in this target.

## Definitions and assumptions

| ID | Definition or assumption | Status / source |
| --- | --- | --- |
| D1 | Scalar field $\mathbb R$; a finite-dimensional real vector space $V$ with $n=\dim V$ (including $n=0$). | Local scope choice; finite-dimensional dimension facts from [@axler2024linear, 2.37 and 2.39]. |
| D2 | An index set $I$, possibly empty or infinite, with real vector spaces $W_i$ and total linear maps $T_i:V\to W_i$ for each $i\in I$. The codomains need not be finite-dimensional. | Local choice of observation family; no operational interpretation. Individual injectivity is not assumed. |
| D3 | For $J\subseteq I$, $T_J:V\to\prod_{i\in J}W_i$ is given by $T_J(v)=(T_i(v))_{i\in J}$. The product is algebraic, with componentwise operations, not a direct sum or normed product. The empty product is the zero vector space. | Local product-map convention; product linearity is to be justified in P1. |
| D4 | $K_J=\bigcap_{i\in J}\ker T_i$, with $K_\varnothing=V$. The kernel of a linear map is the preimage of the zero vector. | Local common-kernel notation and empty intersection convention; kernel subspace fact and injectivity criterion from [@axler2024linear, 3.13 and 3.15]. |
| D5 | Exact distinguishability means distinct inputs have different outputs under a named map; a jointly separating family is one for which the joint map is injective. | Local observation terminology and standard injectivity; no metric, resource or observer model. |

Distinguish the quantifiers: for each distinct pair there may exist a component separating that pair; one uniformly separating finite family must separate every pair at once. If the full family is not injective, preserving its common kernel preserves its distinctions but does not necessarily distinguish every state.

## Prior literature

The bounded source search and exact locators, alternative leads, edition discrepancies, source-access limitations and stopping point are documented in the [preparation record](../rcds-006-preliminary-definitions.md#issue-78-preparation-record-2026-12-15). The maintainer personally verified the following selected locators on 2026-12-15 ([PR #83 verification](https://github.com/cdcavell/RCDS/pull/83#issuecomment-7741507128)). Literature checking is not a check of a new derivation.

- [@birkhoff1948lattice, Ch. II, §1, p. 16]: finite-join chain construction. The meet version is a dual deduction using Ch. I, §3, Theorem 2, p. 3. Ch. IV, §2, Theorem 4 and its proof, p. 51, apply the complete-lattice statement to subspaces. The vector-space example is in the proof, not a separately labelled corollary. Partition examples on pp. 2–3 and 17 are formulation context for the deferred set-theoretic parallel only.
- [@axler2024linear, 2.37 and 2.39]: subspace dimension inequality and equality implying the entire space; together these justify strict dimension decrease for a proper inclusion, recorded explicitly in P2. [@axler2024linear, 3.13 and 3.15]: null spaces are subspaces and linear injectivity is equivalent to a zero null space. Consult the fourth edition and version notes in the preparation record; numbered locators agree across the checked versions.

P1 uses the product definition and Axler's kernel facts. P2 reproduces the dual finite-chain argument in the subspace lattice, with dimension-count termination and an explicit bound. The exact P2 statement and bound are a proposed specialization, not a theorem located verbatim in either book. P3 is an example-based statement using the preceding definitions; the witness and provisional classification are in Results.

The bounded lookup is complete for this target. Dieudonné was not relied on; the Kemper lead is unchecked and deferred. No historical-priority or novelty conclusion follows. No source passage is reproduced.

## Proof obligations

At activation all statements below were open and no proof was included. Issue #82 adds draft arguments and exact validation cases; the independent review requirement remains outstanding.

| ID | Statement to prove or refute | Status | Evidence / proposed route |
| --- | --- | --- | --- |
| P1 | For every $J\subseteq I$, $T_J$ is linear and $\ker T_J=K_J$; in particular $T_I$ is injective if and only if $K_I=\{0\}$. | Argument drafted; independent review pending | [P1 derivation](#p1-product-linearity-and-joint-injectivity); D1–D5; Axler 3.13 and 3.15. |
| P2 | There exists a finite $J\subseteq I$ with $K_J=K_I$ and $\lvert J\rvert\le n-\dim K_I$. If $K_I=\{0\}$, the selected joint map is injective and $\lvert J\rvert\le n$. | Argument drafted; independent review pending | [P2 derivation](#p2-finite-reduction-preserving-the-common-kernel); P1; dual Birkhoff finite-chain construction; Axler 2.37 and 2.39. |
| P3 | Individual non-injectivity of all components is compatible with joint injectivity in an admissible example; individual non-injectivity is not needed for P2. | Argument drafted; independent review pending | [P3 derivation](#p3-individually-non-injective-observations-may-jointly-separate); D1–D5 and complementary coordinate maps. |

P2 concerns a subfamily drawn from the given observations, not invented measurements or arbitrary linear combinations. Do not assert minimality, uniqueness, algorithmic selection, a stable inverse or universal finite separation without full-family injectivity.

## Computational artifacts

None. No computation was authorized or introduced in issue #82; symbolic validation cases are in the record. Any later finite illustration needs a specific justification and separate authorization, uses C# under [issue #45](https://github.com/cdcavell/RCDS/issues/45), and cannot discharge the obligations.

*Superseded 2026-12-15:* the paragraph above records the state after issue #82 and is kept unchanged. The maintainer then authorized finite C# checks of this reproduction to earn milestone 0.0.0-alpha-3 (*Initial computational implementation*); they are described in the next subsection. They do not discharge an obligation.

### Finite C# checks (issue #91)

**Artifact and classification.** Classification: ***computational finding***. The checks illustrate P1–P3 and validation cases 1–4 and 6 on finite families of integer matrices and test this implementation. They do not prove P1–P3, change a derivation, claim classification or obligation status, or count toward the independent review in [issue #89](https://github.com/cdcavell/RCDS/issues/89).

- [`src/RCDS.Core/Rcds006/`](../../src/RCDS.Core/Rcds006/): `LinearObservation` (a map $T:\mathbb R^n\to\mathbb R^k$ given by an integer matrix; $k=0$ is the map to the zero space), `ObservationFamily` (a finite indexed family with the joint map of D3, the common kernel $K_J$ of D4 with $K_\varnothing=\mathbb R^n$, and the P2 construction), `Subspace` (exact membership, inclusion and equality), exact row reduction over the rationals, the independent rank certificates (`IndependentRank.cs`), and the checks and report (`FiniteChecks.cs`, `FiniteChecksReport.cs`). `RCDS.Core` still has no package dependencies.
- [`src/RCDS.Rcds006.FiniteChecks/`](../../src/RCDS.Rcds006.FiniteChecks/): a console runner that prints the JSON report and exits with code 1 if an expectation fails.
- [`tests/RCDS.Core.Tests/Rcds006/`](../../tests/RCDS.Core.Tests/Rcds006/): unit tests named by obligation (`JointInjectivityTests.cs` for P1 and P3, `FiniteReductionTests.cs` for P2), tests of the analysis contract (`ObservationAnalysisTests.cs`), tests of the rank certificates and review-list edge cases (`IndependentRankTests.cs`), and regression tests on the report (`FiniteChecksTests.cs`).

No Python, external process or other language runtime is invoked.

**Arithmetic and the P2 construction.** Entries are integers; kernels are computed by exact row reduction over the rationals (`System.Numerics.BigInteger` numerators and denominators), so no floating-point value or tolerance is used. Each kernel basis vector is a rational solution scaled to coprime integers by clearing denominators; the checks multiply every scaled vector back through the matrices and require it to be nonzero with output zero. The P2 construction follows the [derivation](#p2-finite-reduction-preserving-the-common-kernel) with one fixed choice rule: start with $J=\varnothing$; while $K_J\ne K_I$, take the first computed basis vector of $K_J$ that is not in $K_I$ and add the smallest index $i$ with $T_i(v)\ne0$. The rule is a convention of the implementation, not part of P2, and it does not give a minimal or unique subfamily (see case 6 below). The selected indices are original indices, including for repeated maps, and the construction stops at $J=\varnothing$ when $K_\varnothing=K_I$. If $K_J\ne K_I$ after $n-\dim K_I$ steps, it stops with an error instead of continuing.

**What is checked for every family.**

- *Rank certificates (P1 and P2).* For $K_I$, for each component kernel and for $K_J$ at every stage of the construction (including the actual kernel returned by the reduction), the kernel is checked without the row reduction that computed it. Every basis vector is nonzero and has output zero under direct multiplication. A nonzero $d\times d$ minor of the basis shows that it is linearly independent. A nonzero $(n-d)\times(n-d)$ minor of the stacked matrix shows rank at least $n-d$. Both minors are integer determinants computed by fraction-free (Bareiss) elimination. Together they give rank exactly $n-d$ and $\dim\ker=d$ (rank–nullity), so the basis spans the kernel. $K_J=K_I$ is also checked this way: every basis vector of $K_I$ has $T_J$ output zero by direct multiplication, and the certified dimensions agree.
- *P1.* Each computed basis vector of $K_I$ is nonzero and has joint output zero under direct evaluation. As an independent finite sanity cross-check, not a proof: for $n\le4$, for every $v\in\{-1,0,1\}^n$ and for both $J=I$ and the selected $J$, $T_J(v)=0$ exactly when $v\in K_J$. For $n\le3$, for every ordered pair $v,w$ on that grid, $T_I(v)=T_I(w)$ exactly when $v-w\in K_I$, and the full family has no collision when $K_I=\{0\}$.
- *P2.* The selected indices are distinct original indices; the first stage is $\mathbb R^n$; each step lowers $\dim K_J$ strictly and never below $\dim K_I$; the final $K_J$ equals $K_I$; and $\lvert J\rvert\le n-\dim K_I$. As finite cross-checks, not proofs or implementations of P2: for $n\le3$, the selected $J$ makes exactly the distinctions the full family makes on the grid; and for families of at most ten maps (a cap separate from the reusable `Analyze` contract, which never enumerates subfamilies) every subfamily $S$ is enumerated: $K_I\subseteq K_S$, a subfamily with zero kernel occurs only when $K_I=\{0\}$, and the smallest kernel-preserving subfamily is no larger than the selected one.

**Validation cases.** Each family below also checks the expectations stated in [Exact validation cases](#exact-validation-cases-issue-82), including the explicit collision witnesses.

| Record case | Family checked | $\dim K_I$ | Bound | Selected $J$ | Smallest preserving subfamily |
| --- | --- | --- | --- | --- | --- |
| 1 (P3) | $x$, $y$ on $\mathbb R^2$ | 0 | 2 | $\{0,1\}$ | 2 |
| 2 | $x$, $-2x$, $3x$, $x$ on $\mathbb R^2$ | 1 | 1 | $\{0\}$ | 1 |
| 3 | $x+ty$ for $t=-3,\dots,3$ on $\mathbb R^2$ (a finite sample) | 0 | 2 | $t=-3,-2$ | 2 |
| 4 | the $n$ coordinate maps on $\mathbb R^n$, $2\le n\le6$ | 0 | $n$ | all $n$ | $n$ |
| 6, $V=\{0\}$ | empty family; maps to $\mathbb R^0$, $\mathbb R^1$, $\mathbb R^2$ | 0 | 0 | $\varnothing$ | 0 |
| 6, $I=\varnothing$ | $\mathbb R^n$, $1\le n\le4$ | $n$ | 0 | $\varnothing$ | 0 |
| 6, all zero | zero maps to $\mathbb R^1$, $\mathbb R^2$, $\mathbb R^0$ on $\mathbb R^n$, $1\le n\le4$ | $n$ | 0 | $\varnothing$ | 0 |
| 6, repeated map | $x+y$ three times; the zero map three times, on $\mathbb R^2$ | 1; 2 | 1; 0 | $\{0\}$; $\varnothing$ | 1; 0 |
| 6, one injective map | $x$, $\mathrm{id}$, $y$ on $\mathbb R^2$ | 0 | 2 | $\{0,1\}$ | 1 |

Case 3 checks that each sampled $T_t$ has $(-t,1)$ in its kernel, that every pair of distinct sampled $t$ separates, and that the record's indices $t=0,1$ suffice; it does not check the infinite family. In the last row the construction selects two maps although the identity alone suffices, which agrees with the record's statement that P2 gives existence within the bound, not minimality. Case 5 (an infinite-dimensional domain) cannot be represented and is not computed.

**Pseudorandom families.** `System.Random` with seed `6006` generates 1,000 families: $0\le n\le4$, at most 7 maps, codomain dimensions 0 to 2, and each entry $0$ with probability $1/2$, otherwise drawn from $\{-2,-1,1,2\}$, so that nonzero common kernels occur. All checks above run on each family. Of the 1,000 families, 359 have $K_I\ne\{0\}$ and 641 are jointly injective, 210 of them nonempty with no injective member (the P3 situation); the selection reaches the bound $n-\dim K_I$ in 748 families and is larger than the smallest preserving subfamily in 66.

**Totals (PR #107 audit, as reported before the review follow-up).** 6,624 rank certificates, 48,698 kernel-membership grid checks, 152,581 ordered-pair checks and 31,040 enumerated subfamilies; no counterexample and no failed expectation. The JSON report records each named case's input matrices, the seed and generator, the arithmetic, the run command, the environment and the limitations. The pseudorandom counts depend on the `System.Random` sequence for the fixed seed; the named cases do not.

**Run instructions.** From the repository root, with the .NET SDK pinned in `global.json`:

```shell
dotnet run --project src/RCDS.Rcds006.FiniteChecks --configuration Release
```

The tests also run as part of `dotnet test --solution ./RCDS.slnx`, so the existing build-and-test workflow runs them on every pull request; no workflow was added.

**Environment and runner (historical 2026-12-15 run).** Claude (Anthropic AI, Claude Code), not the maintainer, wrote and ran the checks on 2026-12-15 in a cloud Linux container: Ubuntu 24.04.5 LTS, x86_64, .NET SDK 10.0.404, runtime Microsoft.NETCore.App 10.0.15. Commands, from the repository root:

```shell
dotnet restore ./RCDS.slnx --locked-mode
dotnet build ./RCDS.slnx --configuration Release --no-restore -warnaserror
dotnet test --solution ./RCDS.slnx --configuration Release --no-build
dotnet run --project src/RCDS.Rcds006.FiniteChecks --configuration Release --no-build
```

The build had no warnings or errors; all tests passed, 200 of them in `RCDS.Core.Tests` (163 before this change; 206 once the six `ObservationAnalysisTests` added in the same pull request are included). The runner exited with code 0 and printed `status: passed`. The first test run had one failure: a unit test expected $(5,-1,8)$ as the joint output of $(1,2,0)$ and the two maps $[0,1,-1]$, $[4,0,0]$ at $(2,0,1)$, but the first component is $1\cdot2+2\cdot0+0\cdot1=2$. That was the test author's arithmetic error, not a discrepancy, and the expected value was corrected to $(2,-1,8)$. No other expected value was changed.

**Source revisions (historical 2026-12-15 run).** The checks, the report and the runner were first run at branch commit `1b69da74880562afb0085a8a45b7b890a2327f03` of the pull request that adds this entry (merged by squash, so the commit on `main` has a different hash). Later branch commits changed argument validation and exposed collections only, and merged the maintainer's `ObservationFamily.Analyze` contract (`351b244dd5f2299aef67240814eaacc5cc78ce64`); `FiniteChecks.cs`, `FiniteChecksReport.cs` and the runner did not change. The four commands above were re-run at `cfacc1b` (full hash below) with the same result, 662 tests passing (206 in `RCDS.Core.Tests`), and the runner's output had SHA-256 `c732fe3a3a37b47faf632ca8782648e417604306a4fffab8db32a65e65dfecbd` at both commits and at the intermediate commits `a6f1f3d` and `35141f1`; two runs at the same commit gave identical bytes. Full hash of the re-run commit: `cfacc1bfe8ccd2caa4fba1d356c8a9f3d3d275a8`. The documentation-only commit that records these hashes necessarily has a different hash. The fault injections below were made on the working tree that became `1b69da7`, one at a time, and reverted before that commit.

**2026-12-16 audit provenance.** The initial PR #107 audit at branch commit `bf4886d581426eee50fcf1803ace3d9ec3b6518c` reports 866 passing tests (223 in RCDS.Core), a warning-free Release build and the totals above. The earlier report hash belongs to the 2026-12-15 report, not the revised JSON schema. The report's fixed environment field describes requirements, not measured runtime metadata. The ChatGPT review follow-up strengthens certificate validation and adds regression tests; those changes have not been run locally, and the numerical totals must be verified by the current CI run. Neither AI audit is independent human review.

**2026-12-18 CI reconciliation (issue #89).** The pending execution check above is resolved: final PR #107 head `71a2947b5b1533ab2fb2075790582296b84c1725` passed [GitHub Actions Build and test](https://github.com/cdcavell/RCDS/actions/runs/49834395313) (restore, build and test); PR #107 was merged at `6c187e8d90d3a57ff7230eeccc4516fc0166fcb5`. The [tests at that head](https://github.com/cdcavell/RCDS/blob/71a2947b5b1533ab2fb2075790582296b84c1725/tests/RCDS.Core.Tests/Rcds006/FiniteChecksTests.cs) run `FiniteChecks.Run()` and assert the passing report, zero counterexamples, 6,624 rank certificates, 48,698 grid checks, 152,581 ordered-pair checks and 31,040 subfamilies. This records CI evidence for those exact assertions, not a separate local runner execution, new report hash, maintainer review of the later audit or independent mathematical review.

**Checks that the checks can fail (historical 2026-12-15 fault injections).** Three deliberate faults were introduced one at a time in a working copy and then reverted: dropping one basis vector from computed null spaces, letting the construction add an index that does not separate the chosen vector, and ignoring the last column in matrix-vector evaluation. The runner failed in each case (respectively *K_I is not contained in K_J*, *did not terminate within n steps*, and *no observation separates a vector outside the full common kernel*).

**Limitations.** The checks cover finite families of integer matrices on $\mathbb R^n$ only; P1–P3 also cover infinite index sets, arbitrary real codomains and real entries. Kernels, membership, the construction and the exhaustive minimum share one row-reduction routine. The 2026-12-16 audit adds rank certificates independent of that routine, using direct multiplication and integer minors; the grid checks against direct evaluation still cover $\{-1,0,1\}^n$ for small $n$ only. Exhaustive enumeration is a finite comparison using the same kernel solver, not another independent rank check. Passing these checks supplies no evidence beyond the stated inputs. They are AI-written and AI-run, not independent review.

## Results

### Draft derivations (issue #82, 2026-12-15)

The following arguments and exact examples are the output of the authorized reproduction. They were drafted and checked for logical consistency by OpenAI ChatGPT at the maintainer's request. They are provisional, not independently reviewed, and not accepted research findings. The activation record contained only proposed statements; its original open status is retained in the revision history.

### P1. Product linearity and joint injectivity

Let $J\subseteq I$ and use D1–D5. For $v,w\in V$ and $a,b\in\mathbb R$, the $i$-th component of $T_J(av+bw)$ is $T_i(av+bw)=aT_i(v)+bT_i(w)$ for every $i\in J$. Equality in the algebraic product is componentwise, so $T_J(av+bw)=aT_J(v)+bT_J(w)$. This also holds when $J=\varnothing$: the only output is the zero element of the empty product. Thus $T_J$ is linear without any restriction on the cardinality of $J$ or dimensions of the codomains.

The zero of the product is the tuple of component zeros. Hence

$$
v\in\ker T_J\iff T_J(v)=0\iff (\forall i\in J)\ T_i(v)=0\iff v\in K_J.
$$

For the empty family both sides are $V$: the unique map to the zero space sends every vector to zero, and the empty intersection is $V$ by D4. Axler's null-space subspace fact [@axler2024linear, 3.13] applies to each $T_i$ and to $T_J$; therefore $K_J$ is a linear subspace (also directly by intersection).

For any $v,w\in V$, linearity gives

$$
T_J(v)=T_J(w)\iff T_J(v-w)=0\iff v-w\in K_J.
$$

Consequently, if $K_J=K_I$, then $T_J(v)=T_J(w)$ exactly when $T_I(v)=T_I(w)$: the selected map preserves every distinction that the full map makes and loses none. It need not distinguish every pair of distinct inputs, because the full map may itself fail to do so when $K_I\ne\{0\}$. If $K_J=\{0\}$, equality of outputs implies $v=w$. Conversely, if $T_J$ is injective and $v\in K_J$, then $T_J(v)=T_J(0)$, so $v=0$. Since $0\in K_J$, the kernel is exactly zero. This is the criterion in [@axler2024linear, 3.15] applied to the product map, with its argument reconstructed. In particular, $T_I$ is injective exactly when $K_I=\{0\}$. Neither finite dimension nor individual injectivity was used in this argument.

Classification: the componentwise linearity, kernel identity and equality-of-outputs calculation are *derived from local definitions* D2–D5 (unfolding linearity, product operations, equality and the kernel convention; no external theorem is used in those calculations). The null-space subspace fact is an *established result* [@axler2024linear, 3.13] used by P1, not reconstructed here (the subspace property of $K_J$ also follows directly as an intersection of subspaces). The zero-kernel criterion, whose argument is reconstructed above for the product map, is a provisional *reproduction* of Axler 3.15; the independent check required for the reproduction class is outstanding. The criterion is not new.

### P2. Finite reduction preserving the common kernel

Use D1–D4 and P1. Write $K=K_I$ and $d=\dim K$. Every finite intersection $K_J$ is a subspace of $V$ containing $K$ (and $K_\varnothing=V$). In particular, $0\le d\le n$ by [@axler2024linear, 2.37]. If $U$ is a proper subspace of a finite-dimensional space $U'$, then $\dim U<\dim U'$: Axler 2.37 gives the weak inequality and 2.39 rules out equality. Since dimensions are nonnegative integers, the drop is at least one.

Start with $J_0=\varnothing$ and $K_{J_0}=V$. At a stage $m$ with $K_{J_m}\ne K$, choose a vector $v\in K_{J_m}$ not in $K$. By the definition of $K_I$, some $i\in I$ has $T_i(v)\ne0$. This index cannot be in $J_m$, because $v\in K_{J_m}$ would then imply $T_i(v)=0$. Put $J_{m+1}=J_m\cup\{i\}$. Then

$$
K_{J_{m+1}}=K_{J_m}\cap\ker T_i\subsetneq K_{J_m}.
$$

The inclusion is proper because the chosen $v$ is excluded from the new intersection. The new intersection still contains $K$. At every step one distinct index of the original family has been added, never a new measurement or linear combination of measurements. Consequently $\lvert J_m\rvert=m$ and $d\le\dim K_{J_m}\le n-m$ for every stage reached, by induction on $m$ using the strict dimension drop.

This process must reach equality in at most $n-d$ steps. Indeed, if it has not stopped earlier, at step $n-d$ the inequalities imply $\dim K_{J_{n-d}}=d=\dim K$. Since $K$ is a subspace of $K_{J_{n-d}}$, [@axler2024linear, 2.39] implies equality. Thus the terminating finite set $J$ satisfies

$$
K_J=K_I,\qquad \lvert J\rvert\le n-\dim K_I.
$$

No infinite sequence of choices is needed; the existence argument only requires finitely many selections of indices. If $K=V$, it stops before the first selection, with $J=\varnothing$. This includes $I=\varnothing$ (whether or not $V$ is zero) and $n=0$ (for any $I$). When the full family is injective, P1 gives $d=0$, and the selected joint map is injective because its kernel is zero. When the full family is not injective, P1 shows equality of its induced distinctions with those of the selected map, not injectivity. Conversely, if any subfamily is injective, the full common kernel is contained in that subfamily's zero kernel and is zero; a subfamily cannot separate pairs that the full family fails to separate.

**Source mapping and deviation.** Under inclusion the subspaces of $V$ form the complete lattice described in the proof of [@birkhoff1948lattice, Ch. IV, §2, Theorem 4, p. 51]; an intersection is the greatest subspace contained in each member, hence the meet. Birkhoff's finite-join chain construction [@birkhoff1948lattice, Ch. II, §1, p. 16] becomes a finite-meet construction by the duality principle [@birkhoff1948lattice, Ch. I, §3, Theorem 2, p. 3]. The strict intersections above are the descending-chain counterpart of that argument. Here the starting element is the ambient space (empty meet), the lower bound is the full common kernel, and Axler 2.37 and 2.39 give the explicit dimension count. This specializes the source argument, includes empty families explicitly and derives an additional numerical bound; neither source was located stating the exact observation-map theorem or this dimension-bound formulation verbatim.

Classification: finite-meet reduction is a provisional *reproduction* of the dual Birkhoff construction specialized to the lattice of subspaces; Axler supplies the established dimension facts. The explicit dimension-count bound in the stated formulation is *proved, source not located*: the complete bounded search in the preparation record located the underlying argument but not that exact bound as a stated result. No additional search is open and no originality is inferred. These classifications are provisional until the derivation is independently checked. The proof establishes existence, not an effective search or a minimal/unique selection.

### P3. Individually non-injective observations may jointly separate

Take $V=\mathbb R^2$, $I=\{1,2\}$ and $W_1=W_2=\mathbb R$. Let $T_1(x,y)=x$ and $T_2(x,y)=y$. Both maps are linear by coordinate operations. For $T_1$, the distinct inputs $(0,0)$ and $(0,1)$ have the same output; for $T_2$, $(0,0)$ and $(1,0)$ do. Their joint map sends $(x,y)$ to $(x,y)$ in the Cartesian product; equality of both output components implies equality of both input coordinates. Thus each component is non-injective but the joint map is injective. Equivalently, their kernels are the second and first coordinate axes, whose intersection is the zero vector alone.

Classification: *derived from local definitions* D1–D5 by explicit coordinate substitution, witnesses and equality; no external theorem is required for the example and it makes no novelty claim. The same example refutes the proposed implication that individual non-injectivity forces joint non-injectivity. P2 did not assume the individual maps were non-injective; the one-injective-map case below also checks that boundary.

## Counterexamples and failed approaches

### Exact validation cases (issue #82)

The following are symbolic arguments with explicit witnesses, not executions of finite tests or computational evidence. All are provisional pending independent review. The cases are those proposed at activation; no additional reproduction target is introduced.

1. **Complementary loss.** P3 supplies the required witnesses, with common kernel zero and both coordinates required for this family. The two-map joint identity illustrates the P2 bound $n=2$; selecting only the first or only the second fails by the corresponding P3 witness. Selecting neither also fails because the empty-map kernel is $V$.

2. **Redundant nonseparation.** On $\mathbb R^2$, let a nonempty family consist of $T_i(x,y)=a_i x$ for real $a_i\ne0$, allowing repetition. Each component is linear. Because $a_i\ne0$, its kernel consists precisely of $(0,y)$ for all real $y$. Their common kernel is that same one-dimensional axis (in particular $(0,1)$ is a nonzero common-kernel vector). No subfamily separates $(0,0)$ and $(0,1)$; any singleton preserves the common kernel, attaining the bound $2-1=1$. The empty subfamily has kernel $V$ and does not preserve it. This is a counterexample to unconditional finite separation without full-family injectivity.

3. **Infinite but finitely reducible family.** For $t\in\mathbb R$ put $T_t(x,y)=x+ty$. Each map is linear and has the nonzero kernel vector $(-t,1)$, so no singleton is injective. For distinct $s,t$, if both outputs vanish, subtraction gives $(t-s)y=0$, then $y=0$ and $x=0$. The pair therefore has zero common kernel, and the full family also has zero common kernel. In particular, the original indices $0$ and $1$ suffice. P2's bound $2$ is attained without requiring the whole infinite family.

4. **Sharpness.** For $n\ge2$, take the $n$ coordinate maps $T_i:\mathbb R^n\to\mathbb R$ for $i=1,\dots,n$. Each is linear and non-injective (any coordinate unit vector other than its own lies in its kernel). The full common kernel is zero since all coordinates must vanish. Any proper subfamily omits an index $k$; the unit vector $e_k$ is then a nonzero vector in that subfamily's common kernel. Thus no smaller subfamily preserves the full common kernel in this specimen; $n$ is required. This is a counterexample to a universal bound smaller than $n$ in the injective case, not a claim that every family attains the bound.

5. **Infinite-dimensional boundary.** Let $V=c_{00}(\mathbb N,\mathbb R)$ be the real vector space of sequences with finite support, with componentwise operations, and let $T_i$ be the $i$-th coordinate for $i\in\mathbb N$. Unit vectors are linearly independent: in any finite linear combination equal to zero, the corresponding coordinates give each coefficient zero. There are arbitrarily large such independent finite sets, so $V$ is not finite-dimensional. All maps are linear; each has a nonzero unit vector at a different coordinate in its kernel. If all coordinates vanish, the sequence is zero, so the full family separates. Every finite $J$ omits some $k$; $e_k$ is nonzero and lies in $K_J$ while not in $K_I=\{0\}$. This is a counterexample to dropping finite dimension without a replacement hypothesis; it is not a counterexample to P2 under D1. The coordinate constraints give a strictly descending sequence of finite intersections without a finite stage equal to the full intersection, exemplifying the chain alternative. No RCDS-005 assertion is used.

6. **Degenerate cases.**

    - $V=\{0\}$: every total linear map out of $V$ is injective because its domain has only one element; this includes zero maps and the joint map $T_I$. For any family, empty or nonempty, including a nonempty family of zero maps, $K_I=V=\{0\}$, $T_I$ is injective and $J=\varnothing$ realizes the bound $n-\dim K_I=0$. Individual non-injectivity is false for each actual component (vacuous if none).
    - $I=\varnothing$: $K_I=V$, $T_I$ is the unique map to the zero product, and $J=\varnothing$ preserves the kernel. It is injective exactly if $V=\{0\}$; if $V\ne\{0\}$, zero and any nonzero vector have equal outputs. The bound is zero.
    - All components zero: $K_I=V$ and $J=\varnothing$ suffices. For positive-dimensional $V$ every actual component and the full map fail to be injective; zero and a nonzero vector witness failure. For the zero domain, including a nonempty family of zero maps, the $V=\{0\}$ case above applies: each zero map and the full map are injective, and $J=\varnothing$ realizes the bound zero.
    - Repeated map: for a nonempty family with every $T_i$ a copy of the same linear map $S:V\to W$, $K_I=\ker S$ and any singleton has the same kernel. If $S$ is zero, select the empty family to attain the bound zero; otherwise some vector has nonzero output, so $\ker S$ is proper and the dimension bound is at least one. No new distinctions result from repetition.
    - One injective map: if a family contains $T_k=\operatorname{id}_V$ (or any injective member), the full common kernel is zero and $J=\{k\}$ suffices for positive dimension, for which $1\le n$. For zero dimension use the empty subfamily. This checks that P2 does not require every component to be non-injective.

Classification: the explicit coordinate equality and nonzero-vector witnesses are consequences of the named local definitions and operations; when used to refute a stated generalization they are *counterexamples* (redundant nonseparation, proposed smaller uniform bound, dropping finite dimension, or individual loss implying joint loss). Where dimension or the general kernel criterion is used, the source-bearing facts and P1–P2 derivations above supply the justification, rather than treating the whole argument as derived from local definitions. The infinite-dimensional specimen lies outside D1 and is used only as a boundary test.

### Draft conclusion and stopping point

The exact algebraic question has a positive provisional answer under D1–D5: joint injectivity is characterized by a zero common kernel; finite dimension supplies a finite subfamily preserving all joint distinctions with the stated dimension bound; and individual non-injectivity is compatible with joint injectivity. All six specified validation groups agree with the candidate statements. The negative cases above identify why full-family injectivity and the finite-dimensional hypothesis matter for the corresponding guarantees. The equality-of-outputs identity makes no reconstruction or physical-observation claim.

The argument audit checked the product and empty conventions, existence of each original index, distinctness of selected indices, strict integer dimension drop, termination and each witness. No discrepancy requiring changed hypotheses was identified in this AI-assisted check. This is not independent mathematical review, and the bounded lookup remains closed. Stop at these arguments, cases and classifications; the next step is technically informed independent scrutiny of the record and its source mapping, not a second target.

## Limitations and open steps

- Exact algebraic separation only. The set-theoretic parallel (including finite sets), nonlinear maps, recovery corollary, approximate or stable recovery, operational and resource-bounded observation, causality, causal boundaries, physical horizons and philosophical interpretations are excluded from this reproduction.
- No claim of simultaneous observation, effective finite selection, state reconstruction, physical information destruction or observer-independent limitation follows.
- No RCDS-005 statement is imported. Its [D7](RCDS-005.md#d7-observations-and-their-comparison) and [P6](RCDS-005.md#p6-observation-comparison) are related motivation only. A future comparison must name exact assumptions, classification, limitations and provisional status while [issue #21](https://github.com/cdcavell/RCDS/issues/21) remains open.
- The draft arguments, source mapping, classifications and validation cases are recorded above. Next: technically informed independent review of P1–P3, every case and their source-bearing classifications under the [methodology](../research-methodology.md#claim-classification), requested via [issue #89](https://github.com/cdcavell/RCDS/issues/89). Do not treat AI review as satisfying independent scrutiny.
- Stop when P1–P3 and the validation cases are written and checked, or when failure is recorded and disposition sought. Extensions require a new maintainer decision. No change to RCDS-005 or infrastructure is authorized.

## Review status

| Part | Reviewer | Date | Review type | Outcome |
| --- | --- | --- | --- | --- |
| Source selection and locator inspection | OpenAI ChatGPT; Anthropic Claude and other AI assistance as documented in preparation | 2026-12-15 | AI-assisted | Selected Birkhoff and Axler passages; version and locator corrections preserved in preparation record. |
| Source locators | Christopher D. Cavell | 2026-12-15 | Maintainer verification | Verified locators as recorded in [PR #83](https://github.com/cdcavell/RCDS/pull/83#issuecomment-7741507128); not an independent external review. |
| Scope and activation | Christopher D. Cavell | 2026-12-15 | Maintainer authorization | Accepted the bounded scope and directed closure of #78 and separate activation. This is scope acceptance, not review of a proof. |
| P1–P3, validation cases, claim classifications | OpenAI ChatGPT | 2026-12-15 | AI-assisted drafting and argument check | This record contains the [draft derivations](#results), case witnesses, classifications and limitations for [issue #82](https://github.com/cdcavell/RCDS/issues/82). No apparent gap identified by the drafting assistant; not an independent check. |
| P1–P3, validation cases, classifications (PR #85 review) | Anthropic Claude; GitHub Copilot automated review | 2026-12-15 | AI-assisted review | Rechecked each step and witness; no mathematical gap found. Corrected two wording and classification points raised by Copilot (equal kernels preserve every distinction the full map makes; Axler 3.13 is an established result used, not reproduced). Not an independent check. |
| Finite C# checks ([issue #91](https://github.com/cdcavell/RCDS/issues/91)) | Anthropic Claude (written and run); GitHub Copilot automated review of PR #92 | 2026-12-15 | AI-assisted implementation and computational check | Runner and tests pass with no counterexample and no failed expectation; see [Finite C# checks](#finite-c-checks-issue-91). A *computational finding* only: it does not discharge P1–P3, change a classification or count toward [issue #89](https://github.com/cdcavell/RCDS/issues/89). |
| Finite C# checks ([issue #91](https://github.com/cdcavell/RCDS/issues/91)) | Christopher D. Cavell | 2026-12-16 | Maintainer review | Reviewed by the maintainer, as confirmed by the maintainer on 2026-12-16. Maintainer self-review, not an independent external review; it does not discharge P1–P3, change a classification or count toward [issue #89](https://github.com/cdcavell/RCDS/issues/89). |
| Finite C# checks audit ([PR #107](https://github.com/cdcavell/RCDS/pull/107)) | Anthropic Claude; OpenAI ChatGPT | 2026-12-16 | AI-assisted audit and code review | Certificate checks and report limitations strengthened. The earlier maintainer review applies to the original checks, not this follow-up. No independent human review, proof obligation discharge or classification change. |
| Independent mathematical and source-mapping review | Requested under [issue #89](https://github.com/cdcavell/RCDS/issues/89) (scopes A–D); reviewer not yet identified | 2026-12-15 | Independent human review pending | No independent mathematical review or acceptance claimed. Review snapshot: commit `65f81dccb67f77d15cd076d92e571ab055fd0779`. No reviewer assigned and no public solicitation recorded at that date. **Follow-up 2026-12-18:** the public [independent review page](../independent-review.md#linear-algebra) and [alpha-5 packet](../alpha-5-review-packet.md#choose-one-obligation) offer P1–P3. **Follow-up 2026-12-20:** the dedicated [RCDS-006 packet](../rcds-006-review-packet.md) consolidates scopes A–D at commit `c46a77a`; #89's full coverage and report requirements remain in force. |

## Manuscript sections

- [Living preprint, §7](../paper/preprint.md#7-joint-observation-rcds-006) and the matching rows of its [claim-evidence crosswalk](../paper/preprint.md#appendix-a-claim-evidence-crosswalk), revision 1 (2026-12-17, issue #131). The preprint is a provisional synthesis that cites this record; this record remains authoritative, and nothing in the preprint changes a definition, argument, classification, obligation status or review outcome here.

**Superseded 2026-12-17:** this entry read "None."

## Revision history

| Date | Change |
| --- | --- |
| 2026-12-15 | Created the active record after the maintainer's explicit decision and closure of #78. Defined the single scope and open P1–P3 using #82 and the accepted preparation record. Retained source locator provenance, scope exclusions and stopping condition. Drafted with OpenAI ChatGPT assistance at the maintainer's request. No proof, result, classification, computational artifact, manuscript entry or independent mathematical review added. |
| 2026-12-15 | Issue #82 draft execution: P1–P3 reconstructed with exact locators; explicit bound, six validation groups, negative cases, provisional classifications and stopping point recorded. Prior open-status snapshot superseded by drafted arguments, not independently checked results. Drafted and checked by OpenAI ChatGPT at the maintainer's request. No code, manuscript, source-search expansion or independent review added. |
| 2026-12-15 | PR #85 review revisions: P1 now states that equal common kernels preserve every distinction the full map makes, and only the full map's own failures remain; Axler 3.13 reclassified as an established result used by P1, with the reproduction class kept for the reconstructed 3.15 criterion; header classification, contributors and review table updated; stale "to be recorded" wording in Prior literature corrected. No mathematical content, case, scope or source changed. Revised with AI assistance (Anthropic Claude) at the maintainer's request. |
| 2026-12-15 | Degenerate cases: the all-zero-components case pointed to the wrong case for the zero domain (the empty-family case instead of $V=\{0\}$); it now points to the $V=\{0\}$ case, which states explicitly that it covers empty and nonempty families, including nonempty families of zero maps, and that the joint map is injective. Raised by a GitHub Copilot review summary. No other mathematical content changed. Revised with AI assistance (Anthropic Claude) at the maintainer's request. |
| 2026-12-15 | Header classification row split by claim class, so that *proved, source not located* applies only to the explicit P2 bound and is not read as covering the local deductions or counterexamples. Raised by a GitHub Copilot review summary. No classification or mathematical content changed. Revised with AI assistance (Anthropic Claude) at the maintainer's request. |
| 2026-12-15 | Independent review request linked: the header *Status* field now reads *Active: open for independent review ([Issue #89](https://github.com/cdcavell/RCDS/issues/89)); bounded draft reproduction completed ([Issue #82](https://github.com/cdcavell/RCDS/issues/82))*, matching the register, README and project homepage; the header *Review* field, the next-step limitation and the pending independent-review row now name issue #89, its scopes A–D and the review snapshot commit. The register status stays *Active*. No definition, argument, case, classification, obligation status or review outcome changed; no reviewer is assigned and no independent review is claimed. Revised with AI assistance (Anthropic Claude and OpenAI ChatGPT) at the maintainer's request. |
| 2026-12-15 | Finite C# checks added under *Computational artifacts* ([issue #91](https://github.com/cdcavell/RCDS/issues/91)), at the maintainer's direction to earn milestone 0.0.0-alpha-3: `src/RCDS.Core/Rcds006/`, the runner `src/RCDS.Rcds006.FiniteChecks` and tests in `tests/RCDS.Core.Tests/Rcds006/`. The earlier *None* paragraph is kept with a dated superseded note. Classification *computational finding*; no definition, derivation, case, claim classification, obligation status or review outcome changed. Written and run by Anthropic Claude (AI) at the maintainer's request. |
| 2026-12-16 | Review status table: added two rows for the finite C# checks of [issue #91](https://github.com/cdcavell/RCDS/issues/91), which were recorded only under *Computational artifacts* and in this history: the AI-assisted implementation and check (2026-12-15), and the maintainer's review, confirmed by the maintainer on 2026-12-16. Both state that the checks are a *computational finding* that discharges no obligation and does not count toward issue #89. No definition, argument, case, classification, obligation status or independent review outcome changed. Revised with AI assistance (Anthropic Claude) at the maintainer's request. |
| 2026-12-16 | Finite C# checks audited against the maintainer's review list (exactness, reduction claims, edge cases, cross-checks, determinism). Added independent rank certificates (direct multiplication and nonzero minors by fraction-free elimination) for $K_I$, each component kernel and every stage of the P2 construction, and an independent check of $K_J=K_I$. The construction now stops with an error at the bound $n-\dim K_I$ instead of $n$. The grid checks and exhaustive enumeration are labelled as finite cross-checks. The report now records inputs, generator, run command and environment. Tests were added for scaled kernel witnesses, zero-row components, the already-equal case, one injective member among others, and repeated maps. No definition, derivation, case, claim classification, obligation status or review outcome changed. This does not count toward issue #89. Written and run by Anthropic Claude (AI) at the maintainer's request. |
| 2026-12-16 | PR #107 review follow-up: certify the actual returned final kernel, validate reduction stage count and matrix dimensions, reject non-exact determinant division, add determinant and shape regression tests, clarify shared-solver limitations and preserve historical run provenance. No definition, derivation, classification, obligation or independent review status changed. Revised with OpenAI ChatGPT assistance at the maintainer's request; current execution verification pending. |
| 2026-12-17 | Living preprint (issues #130 and #131), with AI assistance (Anthropic Claude) at the maintainer's request: the [Manuscript sections](#manuscript-sections) entry now points to the preprint section that summarizes this record; the earlier entry is kept as superseded. Navigation only: no definition, argument, scope, classification, obligation status or review outcome changed. |
| 2026-12-18 | Administrative review preparation (issue #89): record [successful PR #107 CI](https://github.com/cdcavell/RCDS/actions/runs/49834395313) and the exact test assertions above, resolving the historical pending execution-verification note; link the public review packet and retain the original review snapshot and scope. No new computation, derivation, classification, independent review or finding acceptance. Revised with AI assistance (OpenAI ChatGPT) at the maintainer's request. |
| 2026-12-20 | Added a dedicated commit-pinned review packet for issue #89, consolidating scopes A–D, P1–P3, all six validation groups, source mapping, classifications and limits. Navigation only: no definition, argument, classification, scope, obligation status or review outcome changed. Prepared with OpenAI Codex assistance at the maintainer's request. |
