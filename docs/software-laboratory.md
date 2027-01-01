# Software laboratory

## Public Azure Laboratory

**2026-12-31 · [Open the seven explorers](https://rcds-laboratory.azurewebsites.net/Laboratory).**
The maintainer subsequently authorized direct public deployment of RCDS-001
through RCDS-007, superseding the restricted-only decision and disposable
trial requirement below. This changes distribution only. Independent review
and research status are unchanged. No additional paid services were selected.
The $8 monthly target includes fees and taxes and is not a guaranteed cap.

The original deployment was built separately from `73aa393` with local
changes (ZIP SHA-256 `c441eaf0694acbff927cc2b037e40b843ff92e085a0d363d42cd95ebea3a7ce2`).
This integration isolates that behavior behind a build option. A rebuild
has a different binary identity. Merging does not deploy or update Azure.

### Build and verify locally

From the repository root with PowerShell 7.4+, Python 3 and the .NET 10 SDK,
choose a new directory outside the checkout.

```powershell
$out = Join-Path ([IO.Path]::GetTempPath()) ("rcds-public-" + [guid]::NewGuid())
./eng/laboratory/Publish-PublicLaboratory.ps1 -OutputDirectory $out
python eng/laboratory/verify_public_lab.py (Join-Path $out 'publish')
```

The [packager](../eng/laboratory/Publish-PublicLaboratory.ps1) uses isolated
build outputs and locked restore. It produces a framework-dependent
`laboratory.zip` with the DLL at its root. The [smoke test](../eng/laboratory/verify_public_lab.py)
starts Kestrel on loopback with the expected Host. It checks the index,
27 explorer routes, CSS, health, forbidden paths, query limit and host filter.
Ordinary builds retain local MVC and the earlier single-explorer trial option.

### Deploy from GitHub Actions

The maintainer authorized this workflow for the existing public site.
Push a new release tag, for example `v0.0.0-alpha-18`, on a commit in main's
history that contains this workflow,
or select **Actions → Publish MVC Laboratory → Run workflow** on `main`.
The [workflow](../.github/workflows/publish-laboratory.yml) tests the solution
and checks the public package before a separate deployment job signs in.
Manual runs deploy the selected main revision. Merging alone does not deploy.

The GitHub environment `azure-laboratory` permits branch `main` and tags
`v*.*.*`. The managed identity `id-rcds-laboratory-github` uses a
federated credential with issuer `https://token.actions.githubusercontent.com`,
subject `repo:cdcavell@28095137/RCDS@1492747611:environment:azure-laboratory` and audience
`api://AzureADTokenExchange`. The subject includes GitHub's immutable owner
and repository IDs. The identity requires Website Contributor scoped
to `rcds-laboratory` in `rg-rcds-laboratory`. Set environment variables
`AZURE_CLIENT_ID`, `AZURE_TENANT_ID` and `AZURE_SUBSCRIPTION_ID` to the
corresponding Azure IDs. No publish profile is used.

The workflow reads the runner IPv4 address from the denied SCM response,
temporarily allows that address on SCM only, then removes the rule even
after a failed upload. If a runner is lost or cleanup fails, remove the
matching `gha-<run ID>-<attempt>` rule from SCM access restrictions and
verify HTTP 403 from outside before retrying. A failed public check after
upload does not roll back the site. Prepared with OpenAI Codex.

### Public operating settings

Use only the existing West Central US Linux F1 site with one worker,
`DOTNETCORE|10.0`, startup `dotnet RCDS.Web.dll`, Production and
`rcds-laboratory.azurewebsites.net`. Keep HTTPS Only enabled, minimum TLS
1.2, Always On off, FTP disabled, both basic publishing policies disabled
and automatic forwarding off. The worker relies on Azure for HTTPS redirects.
Do not expose its HTTP listener directly. Leave SCM default-deny independent
of the public site. The initial Entra ZIP upload used a temporary single-IP
SCM exception, removed after deployment. Verify SCM returns 403 afterwards.

The public build serves anonymous read-only requests with no application
database, audit tables, external login or persistent keys. Restart invalidates
protected state. It ignores forwarded identity and shares 60 permits per
minute across visitors to rate-limited routes. One visitor can exhaust the
shared budget. The fixed loopback address is not a client identity. Console
logging remains, with request logging and telemetry disabled. Planning records
on the index remain readable. The RCDS-013 calculator stays local.

Prepared by OpenAI Codex from the maintainer-authorized deployment.

> **Provenance.** This document is the consumer-oriented README of the [NetCoreApplicationTemplate](https://github.com/AsiBackbone/NetCoreApplicationTemplate) (NCAT) v2.11.19 scaffold from which RCDS was generated. It describes inherited application infrastructure, not RCDS research. It was moved here from the repository [README](../README.md) so that the README can lead with the research; apart from this note, the introduction below, the interactive laboratory section, the [inherited scaffold and RCDS work](#inherited-scaffold-and-rcds-work) section (moved from the README) and the closing sections, its text is unchanged from the scaffold. The scaffold text remains available under the [MIT License](../LICENSE.txt).

RCDS is hosted in an ASP.NET Core application created from the `netcoreapp-template` template. The application is the host of the RCDS [interactive laboratory](#interactive-laboratory-issue-93). It implements no RCDS mathematics itself: its laboratory pages present calculations made by the `RCDS.Core` C# library (see [research status](../RESEARCH_STATUS.md)). [Why the repository contains an ASP.NET Core application](#why-the-repository-contains-an-aspnet-core-application) below explains why it is here and which parts of the repository are inherited.

The generated solution includes a production-oriented baseline for common web application infrastructure concerns:

- ASP.NET Core web application structure.
- Centralized middleware organization.
- Structured Serilog logging.
- Security headers.
- Forwarded headers and reverse proxy support.
- Rate limiting.
- Centralized exception and status-code handling.
- Problem Details responses.
- Cookie authentication and authenticated-by-default routed endpoints in the default scaffold.
- Persistent ASP.NET Core Data Protection keys for authentication cookies and antiforgery tokens.
- Named role and permission policies for policy-based authorization.
- EF Core-ready data access structure.
- Health checks.
- Docker and Docker Compose support.
- Baseline automated tests.

## Interactive laboratory (issue #93)

*RCDS addition, not scaffold text.* The interactive laboratory in `RCDS.Web` presents bounded exact computations from RCDS-001 through RCDS-007. Stage 1 ([issue #93](https://github.com/cdcavell/RCDS/issues/93)) provides the shared landing page and RCDS-005 finite unfolding explorer; Stage 2 ([issue #91](https://github.com/cdcavell/RCDS/issues/91)) delivers the shared RCDS-006 computational artifact, Stage 3 ([issue #94](https://github.com/cdcavell/RCDS/issues/94)) integrates the [RCDS-006 joint observation explorer](#rcds-006-joint-observation-explorer-issue-94), and Stage 4 ([issue #105](https://github.com/cdcavell/RCDS/issues/105)) adds the [RCDS-003 fixed-point explorer](#rcds-003-fixed-point-explorer-issue-105). The RCDS-001 specimen ([issue #121](https://github.com/cdcavell/RCDS/issues/121)) adds the [RCDS-001 guarded feedback explorer](#rcds-001-guarded-feedback-explorer-issue-121), the RCDS-002 specimen ([issue #140](https://github.com/cdcavell/RCDS/issues/140)) adds the [RCDS-002 Freyd interval explorer](#rcds-002-freyd-interval-explorer-issue-140), the RCDS-004 specimen ([issue #186](https://github.com/cdcavell/RCDS/issues/186)) adds the [RCDS-004 causal-order explorer](#rcds-004-causal-order-explorer-issue-186), and the maintainer separately authorized the [RCDS-007 relational-clock explorer](#rcds-007-relational-clock-explorer). These educational interfaces do not change the mathematical claims or review status; all seven independent-review issues remain open. The pages display their respective provisional finite-demonstration labels.

**Planning-only navigation.** The laboratory landing page also lists RCDS-008–013 with status summaries and links to their planning decisions and, for RCDS-008–012, their review packets. RCDS-008–010 and RCDS-012 have bounded C0 dispositions; RCDS-011 and RCDS-013 are Revise/defer, with no candidate activated. The page also shows three hand-worked RCDS-011 Boolean tables, the RCDS-012 matrix of extra-information controls, two recorded RCDS-013 tables, and a read-only card with one recorded table for the separate [RCDS-013 expansion](rcds-013-expansion-preliminary-definitions.md#phase-e7-presentation-on-the-site-preprint-and-laboratory-issue-326) (C0, issue #326). These tables are transcriptions, not calculators. Of the planning-only investigations, only RCDS-013 has a [planning explorer](#rcds-013-planning-explorer-issue-300). No target, calculation, proof obligation or independent review is authorized by displaying them. The separate methodology reviews of RCDS-008–011 (#232, #250, #266, #276) remain pending. The [RCDS-012 Phase 0 review packet](rcds-012-phase-0-review-packet.md) routes independent literature and methodology review through [#312](https://github.com/cdcavell/RCDS/issues/312). C0 remains in place. The RCDS-013 literature and methodology review is open under [#315](https://github.com/cdcavell/RCDS/issues/315), which pins the planning record and the explorer presentation.

**Retired proposal navigation.** The landing page also preserves read-only closeout summaries for [RCDS-014](rcds-014-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-445), [RCDS-015](rcds-015-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-452), [RCDS-016](rcds-016-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-460), [RCDS-017](rcds-017-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-468), [RCDS-018](rcds-018-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-477), [RCDS-019](rcds-019-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-485), [RCDS-020](rcds-020-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-493), [RCDS-021](rcds-021-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-537), [RCDS-022](rcds-022-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-543), [RCDS-023](rcds-023-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-552) and [RCDS-024](rcds-024-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-557). All eleven are retired unregistered under C0, not Planned or Active; none has a calculator, engine, authoritative investigation record or independent-review gate.

**Cross-record synthesis.** The landing page also shows one read-only card for the planning-only [four-record synthesis](rcds-observation-and-transformation-synthesis.md#phase-s5-public-presentation-and-closeout-issue-503) of RCDS-006, RCDS-011, RCDS-012 and RCDS-013 (#503). It has no calculator, engine or independent-review gate, and it is not an investigation.

**Without installing anything.** The [archived finite examples](archived-finite-examples.md) (issue [#149](https://github.com/cdcavell/RCDS/issues/149)) show the exact *Reproducibility details* output of eight laboratory presets at tag `v0.0.0-alpha-5`, two for each of the four specimens that existed then (the RCDS-002 explorer came later and has no archived examples), with the snapshot, request paths and regeneration steps. `ArchivedFiniteExamplesTests` in `tests/RCDS.Web.Tests` fails if the laboratory's output for any of those requests no longer equals the archived text (the engine version line excepted). The page is presentation only; it computes nothing. Whether to add a browser-executable laboratory (GitHub Codespaces or a Blazor WebAssembly build of the same C# engine) was assessed under issue [#150](https://github.com/cdcavell/RCDS/issues/150); see the [browser-executable laboratory assessment](browser-laboratory-assessment.md). That assessment added nothing. The later backlog [#382](https://github.com/cdcavell/RCDS/issues/382) added a [standalone browser client](#standalone-browser-client-issue-386) with the [RCDS-007 calculator](#rcds-007-in-the-browser-client-issue-387). That client has since been [retired](#standalone-client-retirement). Use the local MVC application for interactive calculations.

**Run it locally.** The [project site laboratory guide](https://cdcavell.github.io/RCDS/#laboratory) is informational. GitHub Pages serves only static files and does not host the ASP.NET Core calculators. The [live Laboratory](https://rcds-laboratory.azurewebsites.net/Laboratory) hosts the RCDS-001 to RCDS-007 explorers separately on Azure ([details](#public-azure-laboratory)); the RCDS-013 planning explorer runs only locally. From the repository root:

```powershell
dotnet restore --locked-mode
dotnet run --project src/RCDS.Web --launch-profile https
```

Once the application is listening, open `https://localhost:7209/Laboratory`. The explicit `https` profile binds HTTPS port 7209 and HTTP port 5195 by default. On Windows or macOS, if the HTTPS development certificate is not trusted, run `dotnet dev-certs https --trust` and restart the application. For HTTP-only startup, stop the application and run:

```powershell
dotnet run --project src/RCDS.Web --launch-profile http
```

Then open `http://localhost:5195/Laboratory`. Running without a launch profile normally selects the first profile (`http`), so the HTTPS port may refuse connections. If local configuration overrides these defaults, use the actual listening address with `/Laboratory`. The laboratory routes are reachable without signing in; the application landing page and sign-in page link to the laboratory. Other routes keep their existing scaffold access policies.

### RCDS-001 guarded feedback explorer (issue #121)

[Open the live RCDS-001 explorer](https://rcds-laboratory.azurewebsites.net/Laboratory/Rcds001).

[Issue #121](https://github.com/cdcavell/RCDS/issues/121) made an RCDS-001 specimen conditional on a written evaluation and on maintainer approval of its scope. On 2026-12-17 the maintainer approved two pages, a guarded feedback page and a chain explorer, that reuse the existing `RCDS.Core.Rcds001` checks of [issue #120](https://github.com/cdcavell/RCDS/issues/120) with no new framework, workflow or persistence, and with the causality-witness diagnostic factored into the shared core. The explorer illustrates the one authorized instance of the [RCDS-001 record](investigations/RCDS-001.md): **Set**, streams over an inhabited R, one feedback loop closed with the guard i<sup>r</sup> ∘ next. It is an educational interface, not a proof, an independent verification or a second research target; definitions, arguments, classifications and review status are untouched, and independent review remains open ([issue #122](https://github.com/cdcavell/RCDS/issues/122)). Every RCDS-001 page is labelled *finite guarded-feedback demonstration; independent human review pending (#122)*.

| Route | Demonstration | Record |
| --- | --- | --- |
| `/Laboratory/Rcds001` | Explorer overview: Q1–Q6 and the failure checks as stated in the record, conventions, and what finite checks cannot establish | Definitions; Q1–Q6 |
| `/Laboratory/Rcds001/Feedback` | An integer input prefix x (at most 12 letters), a letter r and position-wise operations h and f<sub>out</sub> from a fixed menu (x + y, y, y + 1, x): the guarded solution s<sub>j</sub>(x↾j) and the traced output Tr<sub>j</sub>(x↾j) at every stage, with Equation (1) and truncation checked letter by letter, a cross-check against `TracedPrefix`, an optional candidate y checked against the guarded and the unguarded equation, and a census of every chain map on a truncated chain over {0, …, a − 1} that satisfies the guarded or the unguarded equation (h and r taken mod a) | Q3–Q6; failure checks |
| `/Laboratory/Rcds001/Chains` | A truncated chain 1 ← R ← ⋯ ← R<sup>N</sup>: every stage family and every function R<sup>N</sup> → R<sup>N</sup> enumerated, chain maps and prefix-causal functions counted and the round trips checked; every family R<sup>i</sup> → R<sup>N</sup> searched for a section of the counit; naturality of the padding splitting; and an optional function f checked for prefix-causality, with a witness pair when it fails and its prefix-extension family X(f) | Q2; validation cases; failed approach |

**How it works.**

- All evaluation is in the dependency-free component `src/RCDS.Core/Rcds001/`: `GuardedFeedbackChecks` (stage formula, Equation (1), the unguarded equation, the traced prefix and the solution census) and `TruncatedPrefixChecks` (word encoding, chain maps, prefix-causality, the prefix-extension inverse and the correspondence and section censuses). `TruncatedPrefixChecks.FindPrefixCausalityWitness` supplies the witness pair and is also used by `IsPrefixCausal`; `RCDS.Web/Laboratory/Rcds001Laboratory.cs` arranges those results for display without duplicating that search. The controller and views make no mathematical decision, and the pages contain no JavaScript.
- Input syntax: an integer prefix is comma-separated integers, first letter first; a word over {0, …, a − 1} is its letters without separators, such as `01`; a function R<sup>N</sup> → R<sup>N</sup> is its values at the inputs in lexicographic order, such as `00, 00, 01, 01` for a = N = 2. Bounds (`Rcds001Limits.cs`), checked while parsing and before any calculation: at most 12 input letters, letters and r within ±1,000, alphabets of 1 to 4 letters, and census depths of at most 4 for a = 1, 2 for a = 2 and 1 for a = 3 or 4, so that no census exceeds 16,384 candidates (the core's bound is 10⁶). The empty alphabet is outside the record's hypothesis and is rejected. Mistyped candidates, unknown operations, letters outside the alphabet, a function at depth 0 and repeated or over-long fields are rejected with a message per field.
- What is a finite check and what is proved: the stage table evaluates the Q4 formula and then checks Equation (1), so it confirms arithmetic and consistency, not the derivation; the census, which does not use the formula, is the independent finite check. Exactly one guarded solution in every tried case is consistent with Q4, and equal counts of chain maps and causal functions are consistent with Q2, but neither proves the statement for streams, the ω-chain or every chain map h; the record argues those by induction on the stage. A census count other than one, or a failed round trip, is a diagnostic to investigate: verify the implementation and witness before treating it as a mathematical counterexample. Position-wise operations are only some chain maps σ × σ → σ.

**Reproduce.** From the repository root, `dotnet test -c Release --filter "FullyQualifiedName~Rcds001"` runs the core checks (`tests/RCDS.Core.Tests/Rcds001/`) and the laboratory tests (`tests/RCDS.Web.Tests/Laboratory/Rcds001InputParserTests.cs`, `Rcds001LaboratoryTests.cs` and `Rcds001EndpointTests.cs`: the Q6 running sums, an invalid candidate, both unguarded failure checks, the Q2 counts and section obstruction, causal and non-causal candidates, invalid input, status labels and anonymous access). Every page prints a plain-text reproducibility record with the request URL and the `RCDS.Core` version.

### RCDS-002 Freyd interval explorer (issue #140)

[Open the live RCDS-002 explorer](https://rcds-laboratory.azurewebsites.net/Laboratory/Rcds002).

[Issue #140](https://github.com/cdcavell/RCDS/issues/140) made an RCDS-002 specimen conditional on a written proposal and on maintainer approval of its scope. On 2026-12-18 the maintainer approved all four proposed areas (A interval gluing, B sector complexes, C fixed points and boundary cases, D structural comparisons). The explorer illustrates the one authorized target of the [RCDS-002 record](investigations/RCDS-002.md): Freyd's interval system in **Set**, the gluing endofunctor G on C = ⟨A, Set⟩ and the terminal coalgebra (I, ι) of Theorem 2.1, with the two separately authorized comparisons. It is an educational interface, not a proof, an independent verification or a new comparison target; definitions, arguments, classifications, comparison outcomes and review status are untouched, and independent review remains open ([issue #141](https://github.com/cdcavell/RCDS/issues/141)). Every RCDS-002 page is labelled *finite set-level self-similarity demonstration; independent human review pending (#141)*.

| Route | Demonstration | Record |
| --- | --- | --- |
| `/Laboratory/Rcds002` | Explorer overview: Lemma P, G1–G6 and the two comparison outcomes as stated in the record, conventions, and what finite checks cannot establish | Definitions; Results |
| `/Laboratory/Rcds002/Gluing` | **A.** A finite diagram X<sub>0</sub> ⇉ X<sub>1</sub> (\|X<sub>0</sub>\| ≤ 3, \|X<sub>1</sub>\| ≤ 6): membership in C with every violated condition named, ND1 and ND2, the pushout G(X)<sub>1</sub> with its copy maps, overlap and identified pairs v(a)<sub>L</sub> ≈ u(a)<sub>R</sub>, the size law 2\|X<sub>1</sub>\| − \|X<sub>0</sub>\|, the coend M ⊗ X computed independently, η<sub>X</sub>, and η-naturality at every endomap when at most 50,000 candidates | Lemma P; G2; G6 |
| `/Laboratory/Rcds002/Sectors` | **B.** A complex entered as sectors with a repeating group, such as `[0,1/2] [1/2,1] [1/2,1] 1/2 (id)`: typing at every index, the exact dyadic enclosure at depths 1 to n (n ≤ 32), and, for an optional target complex and arrows, both sides of each square m′<sub>k</sub> · f<sub>k</sub> = f<sub>k−1</sub> · m<sub>k</sub> | G6; Example 6.4 (29)–(33) |
| `/Laboratory/Rcds002/Digits` | **C.** A rational t ∈ [0, 1] (denominator ≤ 1,000): its digits under ι with both overlap choices, their exact values, and the dyadic control for doubling and halving | G4; G5(ii) |
| `/Laboratory/Rcds002/Coalgebras` | **C.** A finite coalgebra with ξ<sub>1</sub> entered by copy (`L2`, `R0`): the endpoint equations, the digit map with both choices and its morphism check, and whether ξ is invertible; carriers outside C, including the collapse T, are shown as excluded with the violated condition | G4; G5(i), (iii) |
| `/Laboratory/Rcds002/Comparisons` | **D.** The RCDS-005 even/odd split of a finite vector with the K5 witness (1, 1, 0, 0) in neither copy image; the RCDS-003 witness at Y<sub>0</sub> (3 glued points against 4 pairs, i<sub>L</sub>(1) = i<sub>R</sub>(0)); the PR #164 census (49 objects, 5,047 coalgebras, only E invertible, no candidate terminal object) and the RCDS-003 fixed-point sizes 0 and 1; V6 and V9 in words | #139 K4–K6; #163 V3, V5, V6, V9; Lemmas F and Z |

**How it works.**

- All evaluation is in `src/RCDS.Core/Rcds002/`. The specimen added three small helpers there, each tested against the predicate it refines (`LaboratorySupportTests`): `IntervalDiagram.ConstraintViolations` (empty exactly when `IsInC`), `FiniteCoalgebra.IsInvertible` and `SectorComplexes.ComplexMapSquares` (which `CheckComplexMap` now uses). `RCDS.Web/Laboratory/Rcds002Laboratory.cs` arranges results for display; the comparison page also calls `RCDS.Core.Unfolding` (RCDS-005) and `RCDS.Core.Rcds003.FiniteFixedPoints`. The census is recomputed once per process with the existing enumerators. The pages contain no JavaScript.
- Input bounds (`Rcds002Limits.cs`) are checked while parsing and before any calculation. Malformed input (values outside a set, wrong counts, unknown sector or arrow names, an unclosed or missing repeating group, a rational outside [0, 1]) is rejected with a message per field. A well-formed diagram outside C is not malformed: it is calculated and labelled *excluded*.
- What is a finite check and what is argued: the size law, η and the digit-map checks illustrate Lemma P, G2 and G4 on one finite case; a commuting square check covers only the first n squares; an enclosure describes a truncation and never identifies a complex or its connected component (Warning 6.2). The comparison witnesses refute the declared correspondences at one point; they do not rule out other functors or categories, and both comparison outcomes stay provisional.

**Reproduce.** From the repository root, `dotnet test -c Release --filter "FullyQualifiedName~Rcds002"` runs the core checks (`tests/RCDS.Core.Tests/Rcds002/`) and the laboratory tests (`tests/RCDS.Web.Tests/Laboratory/Rcds002InputParserTests.cs` and `Rcds002EndpointTests.cs`: the record presets for each area, excluded and malformed input, status labels and anonymous access). Every page prints a plain-text reproducibility record with the request URL and the `RCDS.Core` version.

### RCDS-003 fixed-point explorer (issue #105)

[Open the live RCDS-003 explorer](https://rcds-laboratory.azurewebsites.net/Laboratory/Rcds003).

Stage 4 ([issue #105](https://github.com/cdcavell/RCDS/issues/105)) adds an RCDS-003 explorer to the same laboratory, after activation ([issue #102](https://github.com/cdcavell/RCDS/issues/102)) and the bounded reproduction of P1–P6 ([issue #103](https://github.com/cdcavell/RCDS/issues/103)). It illustrates the one authorized target of the [RCDS-003 record](investigations/RCDS-003.md): the category **Set** and the endofunctor P(X) = X × X, P(f) = f × f. It is an educational interface, not a proof, an independent verification or a second research target, and the record’s Computational artifacts section links to the explorer; definitions, arguments, classifications and review status are untouched, and independent review remains open ([issue #104](https://github.com/cdcavell/RCDS/issues/104)). Every RCDS-003 page is labelled *finite categorical demonstration; independent human review pending (#104)*.

| Route | Demonstration | Record |
| --- | --- | --- |
| `/Laboratory/Rcds003` | Explorer overview: P1–P6 as stated in the record, conventions, and what finite checks cannot establish | Definitions; P1–P6 |
| `/Laboratory/Rcds003/Functor` | Finite f : X → Y and g : Y → Z: P(f) as a table of pairs, P(g ∘ f) against P(g) ∘ P(f), P(id) = id, and the projection equations | P1 |
| `/Laboratory/Rcds003/Morphisms` | Two finite algebras or coalgebras: every function between the carriers checked against h ∘ a = a′ ∘ P(h) or b′ ∘ k = P(k) ∘ b, with an optional candidate checked input by input. Presets: (∅, e) → ({0, 1}, π₁), ({0, 1}, d) → (1, t), (∅, !) → (1, t), and the P6 ingredients (1, t⁻¹) → (∅, e) and (1, t) → (∅, e⁻¹) with no morphism | P2, P3, P6; cases 3, 4 |
| `/Laboratory/Rcds003/FixedPoints` | Every function X → P(X) for \|X\| ≤ 4 enumerated and the bijections counted (1, 1, 0, 0, 0 for sizes 0 to 4), plus a candidate δ with its collisions and missed pairs | P4; case 1 |
| `/Laboratory/Rcds003/Pairing` | Decode N with Lemma C, encode (m, n), tabulate c(0), …, c(K), check both sides of c ∘ h = P(h) ∘ c for h = id and h = 0, and the failed approach (only N = 0 solves q(N, N) = N) | P5; case 2; failed approach |

**How it works.**

- All categorical evaluation is in the dependency-free component `src/RCDS.Core/Rcds003/`: `FiniteFunction` (typed value tables on {0, …, n − 1}, equality by source, target and values), `ProductFunctor` (P on objects and arrows, pairs in lexicographic order), `FunctorLaws`, `Algebras` (algebra and coalgebra morphism checks and the exhaustive census), `FiniteFixedPoints` and `CantorPairing` (exact `BigInteger` arithmetic; the diagonal is an exact integer square root, confirmed by T(s) ≤ N < T(s + 1)). `RCDS.Web/Laboratory/Rcds003Laboratory.cs` only arranges those results for display; the views and controller make no categorical decision, and the pages contain no JavaScript.
- Input syntax: a finite set of size n is {0, …, n − 1}; a function is its values at 0, 1, 2, … comma-separated (blank only for an empty source); a function into P(X) is a list of pairs such as `(0, 1), (1, 1)`. Bounds (`Rcds003Limits.cs`), checked while parsing and before any enumeration: carriers of size 0 to 4 (at most 256 functions per morphism census and 65,536 per fixed-point census), N ≤ 10¹², m, n ≤ 10⁶, K ≤ 30, and 100 characters per field. Mistyped tables (wrong length, a value outside the target, any value into ∅), malformed pairs, unknown kinds and repeated or over-long fields are rejected with a message per field.
- Each page says what its finite check cannot establish. Initiality and terminality quantify over all algebras or coalgebras, so a census with exactly one morphism is only consistent with P2 or P3, while a census with zero or several morphisms is a complete counterexample to that one universal property. The fixed-point census covers sizes up to 4 only; P4 for every size rests on F1–F2. The Cantor pages evaluate finitely many inputs; bijectivity on ℕ rests on Lemma C. Nothing concerns other categories or functors, canonicality beyond the adopted Definition 4.3, causality, spacetime, emergent time or physical interpretation.

Tests: `tests/RCDS.Core.Tests/Rcds003/` (functor laws over every composable pair on sets of size at most 2, morphism censuses for every algebra and coalgebra on carriers of size at most 2, the fixed-point census for sizes 0 to 4, the record's Cantor values, witnesses and failed approach, and rejected inputs) and `tests/RCDS.Web.Tests/Laboratory/Rcds003InputParserTests.cs`, `Rcds003LaboratoryTests.cs` and `Rcds003EndpointTests.cs` (record presets, invalid input, status labels and anonymous access).

### RCDS-007 relational-clock explorer

[Open the live RCDS-007 explorer](https://rcds-laboratory.azurewebsites.net/Laboratory/Rcds007).

By separate maintainer authorization after issue #203 closed, `/Laboratory/Rcds007` samples exact quarter turns in the declared two-spin instance. It displays the nonzero denominator, conditional expectation, projector overlap and recurrence, zero-point shift and clock/rest swap from `RCDS.Core.Rcds007`. The supplied clock parameter and its order remain inputs. The page is an educational illustration, not proof of the continuous identity, physical validation, a temporal-order derivation or independent review; issue #204 remains open.

### RCDS-013 planning explorer (issue #300)

RCDS-013 is planning only: Revise/defer, no selected target, not activated and not independently reviewed. On 2026-12-23 the maintainer chose to retain that disposition and to add a bounded explorer that runs the existing [C# planning specimen](rcds-013-preliminary-definitions.md#the-specimen) (`RCDS.Core.Rcds013`, issue #299). No core code or mathematical model was added.

| Route | Purpose | Bounds |
| --- | --- | --- |
| `/Laboratory/Rcds013` | Overview: model, method and limits | None |
| `/Laboratory/Rcds013/Realization` | One outcome: result, shape, a marked element's readings, and the originals and outcomes left open | 1 to 5 elements |
| `/Laboratory/Rcds013/History` | A sequence of outcomes: stages, and the starts, lengths, outcomes and orders left open | 1 to 4 elements, at most 6 outcomes; with a step that changes nothing, at most 3 on four elements and 5 on fewer |

The bounds are the cutoffs up to which the tests of issue #299 enumerated the cases. Elements are letters from `a`, and a pair is two letters, so `ab bc` means a ≺ b and b ≺ c. Pairs forced by transitivity are added and reported. Cycles, inadmissible outcomes and larger inputs are rejected before any calculation. The complete list of single steps for a carrier size is built once per process and holds no user input.

The pages illustrate the planning statements on small orders. They prove none of them, are not independent review, and support no claim about time, memory, observers, physical causation or spacetime. The [planning packet](rcds-013-preliminary-definitions.md#phase-0h-final-rectification-of-the-site-preprint-and-laboratory-issue-300) governs.

The explorer covers the original rule, which only adds relations. The deletion and rewiring rules of the [expansion](rcds-013-expansion-preliminary-definitions.md) have a C# specimen (issue #325) and no explorer.

### RCDS-004 causal-order explorer (issue #186)

[Open the live RCDS-004 explorer](https://rcds-laboratory.azurewebsites.net/Laboratory/Rcds004).

The [expansion](rcds-004-expansion-preliminary-definitions.md#final-property-map-continuum) is planning only. On the RCDS-004 page, **Same order, different durations** opens Explorer B with two two-event chains, the E5(iii) control of the original record. The supplied metric gives squared intervals −1 and −4. No explorer reconstructs the continuum or tests RB5. See [preprint §18](paper/preprint.md#18-planning-summary-rcds-004-expansion).

[Issue #186](https://github.com/cdcavell/RCDS/issues/186) made an RCDS-004 specimen conditional on a written proposal and on maintainer approval of its scope. On 2026-12-20 the maintainer approved both proposed routes (finite causal sets and order isomorphism); the other options were the causal-set route only or no specimen. The explorer illustrates the one authorized target of the [RCDS-004 record](investigations/RCDS-004.md) (K1: a finite set of events with the relation induced by the causal past, as a causal set satisfying condition (1)) in $1+1$ Minkowski space, and the [bounded bridge to RCDS-005](investigations/RCDS-004.md#bounded-bridge-to-rcds-005-issue-185). It is an educational interface, not a proof, an independent verification or a new comparison target; definitions, arguments, classifications, outcomes and review status are untouched, and independent review remains open ([issue #187](https://github.com/cdcavell/RCDS/issues/187)). Every RCDS-004 page is labelled *finite causal-order demonstration; independent human review pending (#187)*.

| Route | Demonstration | Record |
| --- | --- | --- |
| `/Laboratory/Rcds004` | Explorer overview: E1–E6, the draft outcome *agrees* and the bridge outcome *instance* as stated in the record, conventions C-2 and C-5, and what finite checks cannot establish | Definitions; Results; bridge |
| `/Laboratory/Rcds004/CausalSet` | Up to 8 distinct events (t, x) with exact rational coordinates: the induced relation as a matrix, the first failure witness (if any) for reflexivity, transitivity and noncircularity, the Alexandroff sets A(x, y), condition (1) against an optional claimed order with the first failing pair, the images ψ(t, x) = (t − x, t + x, 0, …), the coordinatewise relation of the images, lexicographic mismatches, and for each pair dt, dx, the separation, the squared interval and the ℓ² squared distance of the images. Presets: the E6 chain, antichain, diamond (with and without a claimed extra relation) and null boundary, BC-4 and BC-5, and one rejected input | E1–E4; E6; B-1 to B-3; BC-4; BC-5 |
| `/Laboratory/Rcds004/Isomorphism` | Two sets of at most 8 events each: an order isomorphism between the induced orders (exhaustive search) or *none*, with the sorted squared intervals of each set, so the E5(iii) control (isomorphic orders, different intervals) can be seen directly | E5(iii) |

**How it works.**

- All evaluation is in `src/RCDS.Core/Rcds004/` (`MinkowskiCausalOrder`, `FiniteRelation`, `NullCoordinateBridge`, `ExactRational`). The specimen adds `MinkowskiCausalOrder.ClassifySeparation` so the displayed timelike/null/spacelike decision remains in the single engine; `RCDS.Web/Laboratory/Rcds004Laboratory.cs` only arranges core results for display. The pages contain no JavaScript.
- Input syntax: events separated by `;` or new lines, each `t, x` with coordinates written as an integer `p` or a fraction `p/q`. A claimed order is n rows of n digits 0 or 1, row i column j meaning i ≼ j. Bounds (`Rcds004Limits.cs`), checked while parsing and before any calculation: 1 to 8 events, \|p\| ≤ 10,000, 1 ≤ q ≤ 1,000, and 240 characters for an event field. Repeated events (F is a set; `2/2` equals `1`), malformed coordinates, a zero denominator, wrong matrix shapes and repeated or over-long fields are rejected with a message per field.
- What is a finite check and what is argued: the relation is computed from the coordinate condition of L1, so every page is conditional on that derivation. Order-axiom and condition-(1) checks cover one finite set; E1–E4 for every finite set in every causal spacetime rest on the record's arguments. A claimed order that fails condition (1) is a property of that claim, not a counterexample to E4. The ψ images illustrate B-1 on finitely many points; the ℓ² distances and squared intervals illustrate BC-4, not a metric statement. Nothing concerns curved or $1+2$-dimensional spacetimes, the torus control, faithful embeddings (conditions (2) and (3)), sprinkling, geometry recovery or any physical claim.

**Reproduce.** From the repository root, `dotnet test -c Release --filter "FullyQualifiedName~Rcds004"` runs the core checks (`tests/RCDS.Core.Tests/Rcds004/`) and the laboratory tests (`tests/RCDS.Web.Tests/Laboratory/Rcds004InputParserTests.cs`, `Rcds004LaboratoryTests.cs` and `Rcds004EndpointTests.cs`: the record presets, condition-(1) failures, the null boundary, BC-4 and BC-5, E5(iii), invalid input, status labels and anonymous access). Every page prints a plain-text reproducibility record with the request URL and the `RCDS.Core` version.

### RCDS-005 finite unfolding explorer (issue #93)

[Open the live RCDS-005 explorer](https://rcds-laboratory.azurewebsites.net/Laboratory/Rcds005).

| Route | Demonstration | Record |
| --- | --- | --- |
| `/Laboratory` | Shared landing page for all explorers | |
| `/Laboratory/Rcds005` | Explorer overview: definitions, conventions, limits | D4, D8 |
| `/Laboratory/Rcds005/Unfold` | Split x into E(x), O(x), recompose with J, compare every component | D4, D8; P1–P3 |
| `/Laboratory/Rcds005/Norm` | Exact squared-norm decomposition, for example x = (3, 4, 0, 12): 169 = 9 + 160 | D3, D8; P2 |
| `/Laboratory/Rcds005/Linearity` | u(a x + b y) against a u(x) + b u(y) | D8 |
| `/Laboratory/Rcds005/Order` | Coordinatewise/product and lexicographic/first-factor-first comparison, including the P5 counterexample x = (0, 0, 1, 0), y = (0, 1, 0, 0) | D5, D8; P5 |
| `/Laboratory/Rcds005/Observation` | Prefix observation and collisions, for example (1, 2, 3, 4) and (1, 2, 9, 4) under the first two coordinates | D7, D8; P6 |

**How it works.**

- Calculations run only in C#. `RCDS.Web/Laboratory/Rcds005Laboratory.cs` calls `EvenOddUnfolding` (split, interleave, squared norm) and `FiniteVectors` (D5 orders, D7 coordinate observations) in `RCDS.Core`, plus one small helper added for this issue, `FiniteLinearCombination` (a x + b y), with its own tests. There is no second engine, and the pages contain no JavaScript.
- Input uses the equal-factor specialization of D8: even source lengths 0, 2, 4, 6 or 8, integer components from −1000 to 1000 and integer scalars from −100 to 100. Each field is limited to 100 characters before parsing. Odd lengths are rejected with an explanation, since D8's general odd-length truncation is not offered. Malformed, repeated, mismatched and over-limit input is rejected with a message per field; nothing is rounded, truncated or replaced. With these bounds every intermediate value fits in a 64-bit integer, and the core operations use checked arithmetic anyway.
- Pages are stateless `GET` forms, so each result has a reproducible URL, shown with the inputs, exact outputs and the `RCDS.Core` version in a copyable *reproducibility details* block. The laboratory does not save calculations, set a cookie or collect inputs as research evidence. Responses specify `Cache-Control: no-store`, but query values may still be retained in browser history or host/proxy/request logs (the application disables query-string logging by default). Enter example numbers, not sensitive data. The scaffold's security headers, rate limiting and error handling apply unchanged.
- Each page links to the record sections it illustrates and states its limits: a finite example proves nothing about ℓ², is not empirical validation, and the observation page is not a physical horizon or causal boundary.

Tests: `tests/RCDS.Core.Tests/Rcds005/FiniteLinearCombinationTests.cs` and `tests/RCDS.Web.Tests/Laboratory/` (parser, known outputs, and endpoint checks for anonymous access, validation, encoding and headers).

### RCDS-006 joint observation explorer (issue #94)

[Open the live RCDS-006 explorer](https://rcds-laboratory.azurewebsites.net/Laboratory/Rcds006).

The [expansion](rcds-006-expansion-preliminary-definitions.md#closing-review-of-parent-issue-372) is planning only and ended at C0. On the RCDS-006 page, **One known step, two inputs** shows a read-only transcription of its one finite example, a partial analogy. No explorer applies an update or computes that table. See [preprint §19](paper/preprint.md#19-planning-summary-rcds-006-expansion).

Stage 3 ([issue #94](https://github.com/cdcavell/RCDS/issues/94)) adds an RCDS-006 explorer to the same laboratory. It is an educational interface to the finite C# artifact of [issue #91](https://github.com/cdcavell/RCDS/issues/91) (`src/RCDS.Core/Rcds006/`, through its `ObservationFamily.Analyze` contract), not an independent verification or a mathematical finding, and it changes nothing in the [RCDS-006 record](investigations/RCDS-006.md): its arguments, conclusions, classifications and review status are untouched, and independent review remains open ([issue #89](https://github.com/cdcavell/RCDS/issues/89)). Every RCDS-006 page is labelled *finite-dimensional exact linear demonstration; independent human review pending (#89)*; the RCDS-005 pages keep their own label.

| Route | Demonstration | Record |
| --- | --- | --- |
| `/Laboratory/Rcds006` | Explorer overview: P1–P3 as stated in the record, conventions, the fixed selection rule, and why validation case 5 cannot be computed | D1–D5; P1–P3 |
| `/Laboratory/Rcds006/Pair` | Two scalar maps T₁(x, y) = a x + b y, T₂(x, y) = c x + d y on ℝ². For (3, 5): T₁ = x, T₂ = y gives (3, 5) and joint rank 2; T₁ = x, T₂ = 2x gives (3, 6), joint rank 1 and the computed witness (0, 1); T₁ = x + y, T₂ = x − y gives (8, −2) and joint rank 2 | D1–D5; P1–P3 |
| `/Laboratory/Rcds006/Family` | A finite family of integer matrices on ℝⁿ with a state v and an optional second state w: component and joint outputs, ranks, exact kernels, collision certificate, the P2 reduction trace and bound, and presets for validation cases 1, 2, 3 (finite sample of x + ty only), 4 and 6 | D1–D5; P1–P3; cases 1–4, 6 |

**How it works.**

- `RCDS.Web/Laboratory/Rcds006Laboratory.cs` builds `LinearObservation` and `ObservationFamily` objects and calls `Analyze`, `CommonKernel`, `JointApply`, `Subspace.Contains` and `Subspace.IsSameSubspaceAs`. It contains no rank, kernel or selection logic of its own, and no change was made to `RCDS.Core`. For each reduction step it shows the computed basis of the previous common kernel and the added observation's exact value on each basis vector, so a nonzero value certifies the strict dimension drop. Both the display and its copyable record include the successive ranks, kernel dimensions, bases and observation outputs, along with any comparison and the computed consistency verdicts.
- Family syntax: observations separated by `;` or line breaks, in original zero-based index order; the rows of one matrix separated by `|`; entries by commas. `[]` is a map to the zero space ℝ⁰, `()` a row with no entries (only for n = 0), and a blank field the empty family. For the optional comparison state, blank skips the comparison; enter `()` to compare the unique state in dimension zero. A blank observation (an extra separator or blank line, also at either end of the field) is rejected, not skipped.
- Bounds (`Rcds006Limits.cs`), checked while parsing and before any calculation: 0 ≤ n ≤ 6, at most 8 observations, at most 6 rows per observation and 16 rows in total, matrix entries and pair coefficients within ±100, state coordinates within ±1000, 300 characters for the family field and 100 for the others. Every row must have exactly n entries and every state exactly n coordinates; anything else is rejected with a message per field. Ranks and kernels use exact rational arithmetic (`BigInteger`); nothing is rounded.
- The selected subfamily J is one deterministic choice of the implementation; the pages say that P2 asserts existence within the bound, not a minimal or unique subfamily, and that for a non-injective family J preserves the failures as well as the distinctions. Validation case 5 (infinite-dimensional domain) is explained on the overview page and is not computed.

Tests: `tests/RCDS.Web.Tests/Laboratory/Rcds006InputParserTests.cs`, `Rcds006LaboratoryTests.cs` (each validation-case preset against the values in the record and the #91 checks table) and new endpoint checks in `LaboratoryEndpointTests.cs`.

### Standalone client retirement

The maintainer retired the standalone Blazor WebAssembly client and its test project after the [Pages trial closeout](#pages-trial-closeout-issue-411). This decision supersedes the standalone support recorded in #391 and #409. The earlier public trial deferral did not itself retire local support.

**Current launch instructions.** From the repository root with the SDK selected by `global.json`, run:

```powershell
dotnet restore RCDS.slnx --locked-mode
dotnet run --project src/RCDS.Web --launch-profile http
```

Open `http://localhost:5195/Laboratory/Rcds007` or use the listening address printed by the host. The MVC Laboratory retains all explorers, shared validation and the RCDS-007 operation in `RCDS.Laboratory.Shared`, the C# engine in `RCDS.Core` and the 71 fixed MVC cases. No research result, review status or public deployment changes.

The [last pre-retirement tree](https://github.com/cdcavell/RCDS/tree/a5a8d23bccca7356ea0a46bb47ef2f628e0cfd75) preserves the removed projects, dependency pins and browser tools alongside their original instructions. The [closeout evidence](https://github.com/cdcavell/RCDS/blob/main/eng/laboratory/closeout-411.md) and measurement reports remain in the repository, including the failed runs. Earlier browser builds are unsupported and may contain local paths in debug data.

Prepared with OpenAI Codex (AI) assistance at the maintainer's request.

### Two supported ways to run RCDS-007 and closeout record (issue #391)

**Historical record.** At #391 both local options used the same C# validation and engine. Only [MVC](#standalone-client-retirement) remains supported. Neither is deployed, and neither is a proof or an independent review; review [#204](https://github.com/cdcavell/RCDS/issues/204) is still pending.

| | MVC laboratory (`RCDS.Web`) | Browser client (`RCDS.WebAssembly`) |
| --- | --- | --- |
| Explorers | All: RCDS-001 to RCDS-007 and the RCDS-013 planning explorer | RCDS-007 only |
| Where it calculates | In the ASP.NET Core application | In the browser |
| To build and start it | The .NET SDK of `global.json` | The same SDK, and Python 3 for the preview script. No workload |
| To use the running page | A browser. JavaScript is not needed | A current browser with JavaScript and WebAssembly. No .NET and no calculation server |
| Checked in | Chromium and Firefox (RCDS-007) | Chromium, Firefox, Edge on Windows 11 and Chrome on one Android phone |
| Start | `dotnet run --project src/RCDS.Web --launch-profile http` | Publish, then `python eng/laboratory/preview.py` |
| RCDS-007 address | `http://localhost:5195/Laboratory/Rcds007` | `http://127.0.0.1:5196/RCDS/Laboratory/Rcds007/` |

There is no public copy of the client, so someone has to build it or hand over the published files. The files need a web server, because the page does not work when opened as a file.

**Clean build and start.** From the repository root of a new clone:

```powershell
dotnet restore RCDS.slnx --locked-mode
dotnet build RCDS.slnx --configuration Release --no-restore -warnaserror
dotnet test --solution RCDS.slnx --configuration Release --no-build
dotnet publish src/RCDS.WebAssembly --configuration Release --no-restore --output artifacts/RCDS.WebAssembly
python eng/laboratory/preview.py
```

For the MVC laboratory, the restore and the start command in the table are enough. Each application starts without the other. To reproduce a result, copy the query starting at `?` from the record and append it to either RCDS-007 address above using the same revision. Keep the trailing slash on the browser client address. For example, `?reading=1&zero=0&compare=5&clock=2` gives a conditional expectation of −1/2. The browser checks are described under [#388](#automated-parity-with-mvc-issue-388), [#389](#accessibility-and-device-checks-issue-389) and [#390](#startup-edits-and-static-delivery-issue-390).

**Troubleshooting.**

| Symptom | What to do |
| --- | --- |
| The restore fails in locked mode | Use the SDK of `global.json` and an unmodified checkout. Do not regenerate the lock files to get past it |
| Publishing suggests the `wasm-tools` workload | Ignore it. It is not needed |
| The page stays on the loading message or reports a failure | Open it through the preview address, not as a file. Delete `artifacts/RCDS.WebAssembly`, publish again and reload. Until then, use the MVC page |
| The preview or the application cannot use its port | Another copy is probably running. Stop it, or give the preview another `--port` |
| `https://localhost:7209` is refused or not trusted | Use the `http` profile, or see [Run it locally](#interactive-laboratory-issue-93) |
| `/` asks for a sign-in | Open `/Laboratory`, which needs none |
| Many `RCDS.Web.Tests` fail on Linux with an inotify limit | Set `DOTNET_USE_POLLING_FILE_WATCHER=1` for the test run |

#### Evidence

Checked on 2026-12-27 from a new clone of [704139c](https://github.com/cdcavell/RCDS/commit/704139c744c9e05970b4e08396bf20ab9a7c9090) with an empty package cache. After the correction of [#400](https://github.com/cdcavell/RCDS/pull/400), the restore, build, .NET tests, publish and three browser scripts were repeated at [8567f0b](https://github.com/cdcavell/RCDS/commit/8567f0b), with the same results. Linux x64 container, SDK 10.0.404, Python 3.13.18, Playwright 1.66.1, Chromium 161.0.8219.4 and Firefox 162.0.1.

| Check | Result |
| --- | --- |
| Locked restore, then Release build with warnings as errors | Passed, 0 warnings. Lock files unchanged |
| All .NET tests | 2,181 passed, 0 failed |
| MVC started alone, `http` and `https` profiles | Started. With `http`, the landing page and all 30 explorer pages returned 200 without sign-in, and `/` leads to the sign-in page. With `https`, the landing page and the RCDS-007 page were checked |
| Site tests and site build | 183 passed, 50 pages |
| Client published and opened without MVC running, by preview and by `dotnet run` | The clock 2 result appeared in both browsers |
| `parity.py` | 600 checks, 0 failed |
| `accessibility.py --axe` in Chromium | 96 checks, 0 failed |
| `delivery.py check` | 50 checks in each browser, 0 failed |
| Client and its tests removed from a scratch copy | Locked restore and build passed; the other 2,063 tests passed |

The speed measurement was not repeated. The figures below are those of #390.

**Subsequent verification.** The clean checkout above predates [#400](https://github.com/cdcavell/RCDS/pull/400). That merged change keeps keyboard focus on *Try again* after a failed refresh. In Test 21 on the Release publish of `922018f`, the maintainer heard Windows Narrator announce both failures in Edge, then pressed Space without moving focus and recovered the clock 2 result. This check covered a missing loader. The speech settings were not recorded.

| Gate | State | Evidence |
| --- | --- | --- |
| MVC regression | Passed | The tests and page requests above; the baseline of [#383](#mvc-baseline-and-proposed-shared-boundary-issue-383) |
| Exact parity | Passed in Chromium and Firefox | 71 fixed cases and 600 browser checks, [#388](#automated-parity-with-mvc-issue-388) |
| Signed speech | Passed by the maintainer with Narrator and TalkBack at 1064a85. Later client changes touched only *Try again*. Speech settings were not recorded | [#389](#accessibility-and-device-checks-issue-389) |
| Physical device, use | Passed by the maintainer on one Android phone | [#389](#accessibility-and-device-checks-issue-389) |
| Physical device, speed | **Unverified** | Steps in [#390](#startup-edits-and-static-delivery-issue-390) |
| Speed with gzip or Brotli | Passed on one computer: constrained median cold start 7.6 s and 6.4 s, target 10 s | [#390](#startup-edits-and-static-delivery-issue-390) |
| Speed without compression | **Failed**: 14.9 s. The local preview serves uncompressed files over loopback without the simulated network limits | [#390](#startup-edits-and-static-delivery-issue-390) |
| Delivery by a public host | **Unverified** | No host was tested |
| Fallback | Passed for the tested faults. Firefox can reload and repeat the initial error after a truncated response | [#390](#startup-edits-and-static-delivery-issue-390) |
| Privacy | Passed locally: own origin only, no referrer, no request after an edit. The query stays in the address and the browser history | [#388](#automated-parity-with-mvc-issue-388), [#390](#startup-edits-and-static-delivery-issue-390) |
| Dependency audit | No known vulnerable package reported by NuGet in any project. **The .NET runtime for the browser is outside this audit** | `dotnet list RCDS.slnx package --vulnerable --include-transitive` |

**Open risks and known limits.**

- At #391 the browser runtime was 10.0.15 with SDK 10.0.404. The later [#404 servicing review](https://github.com/cdcavell/RCDS/issues/404) updated both for the [December security release](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.16/10.0.16.md). The package audit alone cannot establish browser runtime coverage. Recheck servicing before any public trial.
- At maximum phone font size the closed clock selector clipped part of its description. The particle number stayed visible. See the [device results](#accessibility-and-device-checks-issue-389).
- Safari, iOS and the speed of the current client on Windows were not checked. The parity, accessibility and delivery scripts are run by hand and not in CI, so a later change can break what they check without a failing build.

| Step | Pull request |
| --- | --- |
| [#383](https://github.com/cdcavell/RCDS/issues/383) MVC baseline | [#392](https://github.com/cdcavell/RCDS/pull/392) |
| [#384](https://github.com/cdcavell/RCDS/issues/384) Shared validation | [#393](https://github.com/cdcavell/RCDS/pull/393) |
| [#385](https://github.com/cdcavell/RCDS/issues/385) Shared RCDS-007 operation | [#394](https://github.com/cdcavell/RCDS/pull/394) |
| [#386](https://github.com/cdcavell/RCDS/issues/386) Standalone client | [#395](https://github.com/cdcavell/RCDS/pull/395) |
| [#387](https://github.com/cdcavell/RCDS/issues/387) RCDS-007 in the client | [#396](https://github.com/cdcavell/RCDS/pull/396) |
| [#388](https://github.com/cdcavell/RCDS/issues/388) Parity | [#397](https://github.com/cdcavell/RCDS/pull/397) |
| [#389](https://github.com/cdcavell/RCDS/issues/389) Accessibility and devices | [#398](https://github.com/cdcavell/RCDS/pull/398) |
| [#390](https://github.com/cdcavell/RCDS/issues/390) Speed and delivery | [#399](https://github.com/cdcavell/RCDS/pull/399), follow-up [#400](https://github.com/cdcavell/RCDS/pull/400) |
| [#391](https://github.com/cdcavell/RCDS/issues/391) Local support decision | [#401](https://github.com/cdcavell/RCDS/pull/401) |

#### Recommendation

Prepared by Anthropic Claude (AI): support the client for local use only. The local gates passed. A public trial is not recommended, because delivery by a public host and speed on a physical phone are unverified.

#### Maintainer decision

On 2026-12-27 the maintainer chose **local use only**, from four options: local use only, further correction first, deferral, or proposing a separate limited Pages trial. The browser client is supported on the user's own computer next to the MVC laboratory. The unverified checks above stay unverified.

This decision authorizes no deployment, other explorer, workflow or release. Each needs a separate decision. The earlier decisions in the [assessment for #150](browser-laboratory-assessment.md) and in [#368](https://github.com/cdcavell/RCDS/issues/368), [#369](https://github.com/cdcavell/RCDS/issues/369) and [#370](https://github.com/cdcavell/RCDS/issues/370) stand as recorded. No investigation record, classification or review status changes.

**When to withdraw the client.** Any of these is a reason to stop supporting it until it is corrected:

- a result, error or record that differs from the MVC page or from the fixed cases;
- a sign that a screen reader drops or doubles;
- a form or result shown after a failed start, or no way back to the MVC instructions;
- a request to another origin, or an input sent anywhere other than with the page address;
- a known vulnerability that affects the client and cannot be updated.

To withdraw it, mark it as unsupported here and in the README, or revert its projects. The MVC laboratory does not reference the client and stays available at the same addresses, as the check with the client removed shows.

Prepared with AI assistance (Anthropic Claude and OpenAI Codex) for [#391](https://github.com/cdcavell/RCDS/issues/391).

#### Pages trial closeout (issue #411)

On 2026-12-27 the maintainer [deferred the proposed public trial](https://github.com/cdcavell/RCDS/issues/409) under [#402](https://github.com/cdcavell/RCDS/issues/402). Both procedures remained supported at closeout. The [later retirement](#standalone-client-retirement) ended standalone support. No public probe or calculator was deployed, and the live trial step (#410) was skipped. GitHub Pages continues to host documentation and [archived examples](archived-finite-examples.md).

The later [staged measurements](https://github.com/cdcavell/RCDS/blob/main/eng/laboratory/performance-407.md) supplement the historical #390 and #391 records. All 15 first edits on constrained Chromium exceeded 500 ms. The physical phone used USB loopback. One Brotli run failed for an unresolved reason. [Read-only Pages checks](https://github.com/cdcavell/RCDS/blob/main/eng/laboratory/pages-408.md) could not establish delivery of the browser runtime. No tested mode qualified.

Keep local publishes private. The default build can embed local checkout paths in debug data. The [closeout record](https://github.com/cdcavell/RCDS/blob/main/eng/laboratory/closeout-411.md) links the candidate, limitations and verification. Any future public proposal requires a separate decision.

Prepared with OpenAI Codex (AI) assistance for [#411](https://github.com/cdcavell/RCDS/issues/411).

### MVC baseline and proposed shared boundary (issue #383)

This inventory describes [main at 679e93a](https://github.com/cdcavell/RCDS/tree/679e93a4825d10e275ccd549ffb08783eb915add) before any extraction. [#382](https://github.com/cdcavell/RCDS/issues/382) proposes a second presentation of RCDS-007. The earlier assessment and studies #368–370 remain historical evidence. MVC remains the supported application. No browser client ships in this baseline.

#### Ownership by file

Paths below are relative to `src/RCDS.Web` unless otherwise marked. Shared means the proposed `RCDS.Laboratory.Shared` library. Split files by responsibility rather than linking MVC source into a browser build.

| File | Keep in MVC | Candidate for Shared |
| --- | --- | --- |
| `Controllers/LaboratoryController.cs` | Anonymous GET routes, query adapter, PathBase, HTTP encoding, response and view selection, all other actions | RCDS-007 field order, validation, evaluation dispatch and result or error state |
| `Models/LaboratoryPageViewModel.cs`, `Models/LaboratoryFieldModel.cs` | View binding, hints, field IDs and display attributes | Only host-independent submitted values, defaults and field errors |
| `Laboratory/LaboratoryForm.cs` | Adapt `IQueryCollection` and keep non-pilot parsing paths | Submission detection, bounded single values, ordered errors, integer and choice validation |
| `Laboratory/LaboratoryInputParser.cs`, `Laboratory/LaboratoryLimits.cs` | Vector, scalar and prefix behavior outside the pilot | Common field length, multiplicity and integer token checks. Adapt `StringValues` without joining repeated values |
| `Laboratory/LaboratoryFormat.cs` | Non-pilot vectors, matrices, indices and relations | Invariant pilot formatting and the informational version of the actual Core assembly |
| `Laboratory/LaboratoryLinks.cs` | Other specimens and host navigation | RCDS-007 record, sections, source, authorization and review references |
| `Laboratory/Rcds007Limits.cs`, `Laboratory/Rcds007Reproducibility.cs` | Supply the encoded MVC request | Bounds and plain-text record construction |
| `Views/Laboratory/Rcds007.cshtml` | Razor markup, controls, links and accessible rendering | Preset values, result labels, observable formatting and scope text where common |
| `Views/Shared/_Laboratory{Layout,Status,Field,Errors,Reproducibility}.cshtml` | All five partial/layout files and their HTTP and accessibility behavior | No markup |
| `Views/Laboratory/{_ViewImports,_ViewStart,Index,_Rcds002Complex,_Rcds006FamilyResult}.cshtml` | All five files, including planning navigation and recorded tables | None |
| `wwwroot/css/laboratory.css` | The stylesheet, linked with a version query by `_LaboratoryLayout.cshtml` | None. A browser client needs its own copy or a separate decision on sharing styles |
| `Pages/Index.cshtml`, `Views/Account/Login.cshtml` | The landing and sign-in page links to the laboratory | None |

The engine stays in `src/RCDS.Core`, including `Rcds007/Rcds007RelationalClock.cs`, `Rcds007ClockResult.cs` and `Rcds007Fraction.cs` in that directory. Keep all mathematical behavior and its C# tests there and in `tests/RCDS.Core.Tests`. Neither host should reimplement it.

#### MVC route and file inventory

Under `/Laboratory`, the empty route renders `Index.cshtml`. Each prefix below has its own same-named view. Suffixes name both routes and views unless noted. All views remain under `Views/Laboratory`. The last column expands each suffix into a file under `Laboratory`, for example `Rcds001Results.cs`. All non-pilot files stay in MVC.

| Prefix | GET suffixes | C# file suffixes |
| --- | --- | --- |
| Rcds001 | Feedback, Chains | InputParser, Laboratory, Limits, Reproducibility, Results |
| Rcds002 | Gluing, Sectors, Digits, Coalgebras, Comparisons | InputParser, Laboratory, Limits, Reproducibility, Results |
| Rcds003 | Functor, Morphisms, FixedPoints, Pairing | InputParser, Laboratory, Limits, Reproducibility, Results |
| Rcds004 | CausalSet, Isomorphism | InputParser, Laboratory, Limits, Reproducibility, Results |
| Rcds005 | Unfold, Norm, Linearity, Order, Observation | Laboratory, Reproducibility, Results |
| Rcds006 | Pair, Family | InputParser, Laboratory, Limits, Reproducibility, Results |
| Rcds007 | Directly on the prefix | Limits, Reproducibility |
| Rcds013 | Realization (RealizationStep view), History (RealizationSequence view) | InputParser, Laboratory, Limits, Reproducibility, Results |

Keep the RCDS-004 and RCDS-006 expansion summaries read-only. Preserve the landing page's RCDS-008–013 planning entries, including the RCDS-011, 012, 013 and 013 expansion transcriptions. The two RCDS-013 forms remain planning specimens. The explorer sections above describe their individual controls and presets.

#### Behavior to preserve

- Anonymous GETs render HTML with HTTP 200, including field validation failures. Keep the existing stateless, no-store behavior, security headers and protected routes outside the laboratory. A POST is not a calculation path.
- On RCDS-007 no recognized key means no submission. Defaults in reading, zero, compare, clock order are (1, 0, 5, 1). Presets use that tuple or change just comparison to 3, zero to 1 or clock to 2. Reset returns to the bare route.
- Any recognized key submits the form. Key names match without regard to case. Preserve missing, empty, repeated and overlong fields as distinct cases. A bare key such as `?reading` counts as empty, not missing. Keep the 100-character single-value bound, trimmed optional sign and one to nine ASCII digits for the three indices, inclusive range −16 to 16, and clock choices 1 and 2. Keep accepted single raw values for redisplay even if numeric validation fails. After a submission, missing, repeated and overlong fields redisplay as empty, not as the default. Show linked errors in field order regardless of query order. No result or record on failure. The three index fields also show their error inline with `aria-invalid`. The clock selector does not: its error appears only in the linked summary.
- For valid inputs preserve all seven descriptions, the signed clock-2 expectation, O1–O5 links, authorization and pending review #204. The copyable record includes the declared model, inputs, exact outputs, relations, request and Core version. The request uses PathBase and path with recognized fields encoded in validation order. Unknown keys do not enter the record. `Rcds007Reproducibility` ends its lines with the platform newline (CRLF on Windows, LF elsewhere), so compare records after normalizing line endings.

#### Regression checks and constraints

From the repository root run `dotnet restore RCDS.slnx --locked-mode`, `dotnet build RCDS.slnx -c Release --no-restore -warnaserror` and `dotnet test --solution RCDS.slnx -c Release --no-build`. With the existing site requirements installed, run `python -m unittest discover -s eng/site -p test_build_site.py` and `python eng/site/build_site.py --out` followed by a fresh output directory outside the checkout.

Keep HTTP tests in `tests/RCDS.Web.Tests/Laboratory`. `LaboratoryEndpointTests.cs` covers navigation, planning tables, RCDS-005/006 and HTTP safeguards. `Rcds001EndpointTests.cs` through `Rcds004EndpointTests.cs`, `Rcds007EndpointTests.cs` and `Rcds013EndpointTests.cs` cover the other pages. `ArchivedFiniteExamplesTests.cs` checks historical records. Keep `LaboratoryInputParserTests.cs`, the Rcds001/002/003/004/006 input parser tests and the Rcds001/003/004/005/006 laboratory tests passing. RCDS-013 input parsing has no separate parser test file; `Rcds013EndpointTests.cs` covers it through the pages. Only portable behavior tests should follow extracted code. Keep `eng/site/test_build_site.py` separate from MVC execution.

The MVC project references Core and Infrastructure. Shared should reference dependency-free Core without pulling in MVC, Infrastructure or a server framework. Keep host adapters separate and verify trimming preserves Core version metadata and exact locale-independent records in published output. Use the pinned SDK, central package policy and locked dependencies. Preserve separate publish paths and test nested static URLs and missing assets before considering hosting. The spoken range failure and unverified physical-device checks in #370 remain outside this baseline.

No repository-control exception is needed for these tests or for ordinary application projects using the existing build and controls. Check solution and packaging assumptions before adding projects. If a new workflow, release mechanism or other frozen infrastructure becomes necessary, stop for a separate maintainer decision. No deployment or change to the NCAT baseline is included.

Prepared with OpenAI Codex assistance for [#383](https://github.com/cdcavell/RCDS/issues/383). Reviewed and corrected with AI assistance (Anthropic Claude).

### Shared validation library (issue #384)

[#384](https://github.com/cdcavell/RCDS/issues/384) extracts the common input handling described above into [`src/RCDS.Laboratory.Shared`](../src/RCDS.Laboratory.Shared/). The inventory above still describes the state before this step. Routes, pages, messages and calculations are unchanged. That step added no browser client.

| Type | Responsibility |
| --- | --- |
| `LaboratorySubmission` | The declared fields of one form: submission detection, names matched without regard to case, kept values, ordered errors, integer, choice and generic parser fields |
| `LaboratoryFieldParser` | Missing, empty, repeated and over-long values of one field, and the invariant integer syntax and range |
| `LaboratoryFieldLimits`, `LaboratoryFieldError`, `LaboratoryParser<T>` | The common 100-character bound, one field error, and the signature of a specimen parser |

`LaboratoryForm` in `RCDS.Web` is now a subclass of `LaboratorySubmission`. It adapts `IQueryCollection`, passing every occurrence of a repeated key on as a list, and keeps the field types that only the MVC explorers use. Vector, scalar and prefix parsing and the investigation-specific parsers stay in MVC. The RCDS-007 operation, its bounds, record and links followed in [#385](#shared-rcds-007-operation-issue-385).

The library references `RCDS.Core` and nothing else: no package, ASP.NET Core, Blazor or JavaScript dependency. It declares the browser as a supported platform, so the build reports APIs that .NET marks as unavailable there. This is a compile-time check, not evidence of a working browser build. `RCDS.Core` is unchanged.

Host-independent tests are in `tests/RCDS.Laboratory.Shared.Tests`, which has no web host and also checks the dependency boundary. `LaboratoryFormTests.cs` in `tests/RCDS.Web.Tests/Laboratory` covers the adapter with real query strings.

Prepared with AI assistance (Anthropic Claude) for [#384](https://github.com/cdcavell/RCDS/issues/384).

### Shared RCDS-007 operation (issue #385)

[#385](https://github.com/cdcavell/RCDS/issues/385) moves the RCDS-007 use case into `src/RCDS.Laboratory.Shared`. The MVC action reads the query string, runs the shared operation and selects the view. The route, content, exact outputs and pending review #204 are unchanged.

| Type | Responsibility |
| --- | --- |
| `Rcds007Operation`, `Rcds007Outcome`, `Rcds007Evaluation` | Read the four fields in order and call `Rcds007RelationalClock.Evaluate` only when all are accepted. The outcome is untouched, rejected or evaluated, and only an evaluated outcome has a result, descriptions and a record |
| `Rcds007Fields`, `Rcds007Limits`, `Rcds007Presets` | Field names, labels, defaults, clock choices, the index bound and its hint, and the four recorded controls as field values |
| `Rcds007Descriptions`, `LaboratoryTextRun` | The seven result descriptions as unencoded text, with subscripts and superscripts marked so that each host chooses its own markup |
| `Rcds007Scope`, `Rcds007Links` | The interpretation boundary and limitations, and the links to the record, sections O1 to O5, review, reproduction, source and authorization |
| `Rcds007Reproducibility`, `LaboratoryCoreVersion` | The plain-text record, and the informational version of the loaded `RCDS.Core` assembly. `LaboratoryFormat.CoreVersion` in MVC returns the same value |

MVC keeps the HTML, HTTP responses, `PathBase`, query encoding and the page's introduction and clock hint. It passes the operation a function that builds the request text, which is called only after every field is accepted.

The record still ends its lines with the newline of the platform that builds it: CRLF on Windows, LF elsewhere. Nothing normalizes it, so normalize line endings before comparing records from different platforms.

`Rcds007Fraction.ToString` in `RCDS.Core` used the current culture's minus sign for fractions such as −1/2, so a server running under some cultures, for example Swedish, wrote a different character. It now always writes the ASCII hyphen-minus. Values and calculations are unchanged.

Tests: `Rcds007OperationTests.cs` in `tests/RCDS.Laboratory.Shared.Tests` covers the three states, both bounds and the values just outside them, malformed input, both clocks, recurrence, orthogonality, zero shift, the descriptions, the complete record and culture independence. `Rcds007EndpointTests.cs` in `tests/RCDS.Web.Tests/Laboratory` still covers the page.

Prepared with AI assistance (Anthropic Claude) for [#385](https://github.com/cdcavell/RCDS/issues/385).

### Standalone browser client (issue #386)

> Historical record. These instructions refer to the retired client. See [current MVC instructions](#standalone-client-retirement).

[#386](https://github.com/cdcavell/RCDS/issues/386) adds [`src/RCDS.WebAssembly`](https://github.com/cdcavell/RCDS/tree/a5a8d23bccca7356ea0a46bb47ef2f628e0cfd75/src/RCDS.WebAssembly/), a standalone Blazor WebAssembly project that builds to static files. This section covers the project, its build and its start page. The calculator followed in [#387](#rcds-007-in-the-browser-client-issue-387). The MVC laboratory stays supported, and nothing is deployed. The client is supported for local use since the [decision of #391](#maintainer-decision).

**Requirements.** The .NET SDK of `global.json` (10.0.405, or a later 10.0.4xx patch) and no workload. Publishing suggests the optional `wasm-tools` workload. It is not needed, and output built with it was not checked. The preview needs Python 3, with no packages.

For #404 the client pins the browser runtime and SDK-supplied packs to 10.0.16. Update `global.json`, `BrowserPackVersion` and the corresponding package lock together. Verify a new publish and replace old local output. Installing an SDK alone does not service files already published.

**Build and publish.** From the repository root:

```powershell
dotnet restore RCDS.slnx --locked-mode
dotnet publish src/RCDS.WebAssembly --configuration Release --no-restore --output artifacts/RCDS.WebAssembly
```

`artifacts/` is not tracked by Git. Delete `artifacts/RCDS.WebAssembly` before publishing again, because publishing does not remove old files. The static site is `artifacts/RCDS.WebAssembly/wwwroot`, and the client is in `RCDS/Laboratory/Rcds007` below it. The files outside `wwwroot` are not part of the site. The output is trimmed, which is the Release default for Blazor WebAssembly.

**Preview on this computer.**

```powershell
python eng/laboratory/preview.py
```

Open `http://127.0.0.1:5196/RCDS/Laboratory/Rcds007/`. The script serves the published files on the loopback address only; `--port` and `--directory` change the defaults. The page does not work when opened as a file. For development, `dotnet run --project src/RCDS.WebAssembly` serves an unpublished build at `http://localhost:5197/RCDS/Laboratory/Rcds007/`.

**Address.** The client is built for the path `/RCDS/Laboratory/Rcds007/`. The path is set in two places, `StaticWebAssetBasePath` in the project file and `<base href>` in `wwwroot/index.html`, and a test compares them. The address without the trailing slash also works, whether the host redirects it, as the preview does, or serves the page there. Query strings and fragments stay in the address when the page is opened directly or refreshed.

**Startup and failure.** `wwwroot/index.html` shows a loading message and the MVC instructions before any script runs. `wwwroot/js/startup.js` starts Blazor and shows a message with a *Try again* button when WebAssembly is missing or a runtime file does not load. Blazor shows the same message after an unhandled error. If `startup.js` itself does not load, or JavaScript is off, the loading message and the MVC instructions remain.

**Network.** Use public specimen data only. The address can appear in browser history and is sent to the server on navigation. The loopback preview omits the query from its access log. The page requests no referrer so that asset requests do not repeat the query in their headers. The page loads files from its own origin only. Its Content Security Policy blocks every other origin and all inline script and style, and links to GitHub load nothing until they are followed. File names carry no fingerprint, because fingerprinted names need an inline import map. A real host should therefore make browsers ask before they reuse a file; see [#390](#startup-edits-and-static-delivery-issue-390).

**Dependencies.** The client references `RCDS.Laboratory.Shared`, and through it `RCDS.Core`. `RCDS.Web` and the client do not reference each other. The new packages are `Microsoft.AspNetCore.Components.WebAssembly` and, for `dotnet run` only, its development server. The project file also pins the .NET runtime and build packs for the browser to the patch version of the pinned SDK. Without that pin, a later SDK patch would fail the locked restore. When `global.json` changes, update `BrowserPackVersion` and regenerate the lock file with `dotnet restore RCDS.slnx --force-evaluate`. NuGet's vulnerability audit does not cover the browser runtime pack, which is downloaded outside the package graph.

The `Dockerfile`, workflows and project site are unchanged. The existing Build and test workflow now also builds and tests the client. The container image still publishes only `RCDS.Web`, and the site builder does not read `src/`.

Tests: `tests/RCDS.WebAssembly.Tests` checks the static page, its policy and paths, the rendered page and the dependency boundary. It runs no browser. The browser comparison with MVC followed in [#388](#automated-parity-with-mvc-issue-388).

Prepared with AI assistance (Anthropic Claude) and reviewed with OpenAI Codex assistance for [#386](https://github.com/cdcavell/RCDS/issues/386).

### RCDS-007 in the browser client (issue #387)

> Historical record. These instructions refer to the retired client. See [current MVC instructions](#standalone-client-retirement).

[#387](https://github.com/cdcavell/RCDS/issues/387) adds the RCDS-007 relational clock to the browser client. Calculations run in the browser with the same C# as the MVC page: `RCDS.Laboratory.Shared` validates the fields, calls `RCDS.Core` and builds the descriptions and the record. The client adds only the address mapping, the page and its styles. The MVC page is unchanged; its introduction and clock help text moved into Shared so that both pages use one copy. Nothing is deployed, and review #204 is still pending.

**Address.** The address holds the submission. *Calculate*, the recorded controls, *Reset*, Back and Forward change the address without loading the page again, and the page always shows the state of the current address. A deep link or refresh gives the same state. Submitting the same values again adds no history entry.

| Browser client | MVC page |
| --- | --- |
| `/RCDS/Laboratory/Rcds007/` | `/Laboratory/Rcds007` |
| `/RCDS/Laboratory/Rcds007/?reading=1&zero=0&compare=5&clock=2` | `/Laboratory/Rcds007?reading=1&zero=0&compare=5&clock=2` |

The query is the same on both. `Rcds007Address` reads it as ASP.NET Core does: repeated, bare and malformed values reach validation as supplied, and unknown keys are ignored. The record's request line names the MVC path on both pages, so the records are equal for the same build, apart from the line endings described under [#385](#shared-rcds-007-operation-issue-385).

**Focus and speech.** After a submission, a link or Back and Forward, the focus moves to the result heading, the error summary or, with nothing submitted, the form heading. While the page loads the focus stays where it is, and one status message says what is shown. Nothing is announced in both ways. Links in the error summary move the focus to the field.

[#370](https://github.com/cdcavell/RCDS/issues/370) found that Narrator dropped the minus sign of the index range. The help text of the index fields now says "minus sixteen to plus sixteen", before and after an error. Signed values and halves in results and errors keep their displayed text, and screen readers get words instead, such as "minus one half". The words are not displayed and not selectable, so copied results are unchanged. The record itself has no such words. Whether a screen reader speaks all this correctly is a check for a listener; see [#389](#accessibility-and-device-checks-issue-389).

**Differences from the MVC page.** Presentation only:

- The index range is in words, and the inputs do not ask for a numeric keyboard, because some phone keyboards of that kind have no minus key.
- The clock selector shows its error next to the field as well as in the summary.
- The status notice describes the browser client. The layout is simpler and follows the light or dark setting of the system.

Both pages validate the original query. Single-line fields omit carriage returns and line feeds and display a replacement character (U+FFFD) for NUL. Calculate submits the visible values. Until then, the record of an accepted link retains the submitted field values in the canonical MVC request.

Tests: `tests/RCDS.WebAssembly.Tests` renders the page for valid, rejected and changed addresses without a browser, and covers the address mapping and the spoken words. Typing, focus, history and copying need a browser and are checked by the comparison of [#388](#automated-parity-with-mvc-issue-388).

Prepared with AI assistance (Anthropic Claude) and reviewed with OpenAI Codex assistance for [#387](https://github.com/cdcavell/RCDS/issues/387).

### Automated parity with MVC (issue #388)

> Historical record. These instructions refer to the retired client. See [current MVC instructions](#standalone-client-retirement).

[#388](https://github.com/cdcavell/RCDS/issues/388) compares the MVC page and the published browser client, built from the same commit. Both use the same C# validation and engine, so they could agree and both be wrong. The expected content is therefore also written down as fixed cases, and the `RCDS.Core` tests stay in place. Agreement is evidence about the software only. It adds no mathematical claim, and review #204 is still pending.

| File | Use |
| --- | --- |
| `tests/Fixtures/Rcds007/cases.json` | 71 addresses with the field values, ordered errors, seven descriptions and complete record that both pages must show |
| `Rcds007EndpointTests.cs`, `AppTests.cs` | Check every case in C# without a browser, against the MVC response and the rendered client. They run with the solution's tests |
| `eng/laboratory/parity.py` | Opens both pages in Chromium and Firefox and compares them with each other and with the cases. It calculates nothing |

**Cases.** The expected values were written from the formulas in the [RCDS-007 record](investigations/RCDS-007.md) (O1, O2, O4 and O5) and the validation messages, not produced by the engine. The exact list of the 24 cases of [#369](https://github.com/cdcavell/RCDS/issues/369) and #370 was never published, so it is reconstructed: 16 cases marked `named` are described in #368 or #369, and 8 marked `inferred` fill in what those reports call bounds, both clocks, shifted zero, recurrence and non-recurrence. The 47 cases marked `added` are new. They include ±16 and ±17 in every field, blank, bare and repeated fields, key case, several errors at once, malformed escapes, and Unicode signs and digits.

A later comparison with the saved #370 inputs found 15 exact matches among the 24 reconstructed cases. The other nine original queries used a different nonorthogonal pair, two mixed-boundary combinations, the word `bad`, a repeated key at the end, padding on the reading alone, an encoded script tag, 101 sevens and a standalone encoded NUL. The suite covers these categories with different inputs.

**Run the comparison.** From the repository root, with Python 3 and the SDK of `global.json`:

```powershell
python -m pip install playwright==1.66.1
python -m playwright install chromium firefox
dotnet restore RCDS.slnx --locked-mode
dotnet build RCDS.slnx --configuration Release --no-restore
dotnet publish src/RCDS.WebAssembly --configuration Release --no-restore --output artifacts/RCDS.WebAssembly
python eng/laboratory/parity.py --report artifacts/parity.md
```

Delete `artifacts/RCDS.WebAssembly` before publishing again. The script starts both applications on free loopback ports and stops them at the end. It checks the Core version against the checkout commit. Rebuild both hosts after changing revisions. The version cannot identify uncommitted edits. It turns off the MVC rate limit for its own process, because it opens several hundred pages. The browsers run in sequence because keyboard tests can share the clipboard. Use a test session where replacing clipboard contents is safe. The script reports differences and exits with an error on failure. `--report` writes the outcome of every check, with the commit and the versions. The script does not run in CI: that would need a workflow change.

**What it checks.**

- **Deep links:** every case as a new page load in en-US.
- **In place:** every case without a fragment in one open tab, in en-US, fr-FR and ar-EG. Accepted and rejected cases alternate, so that anything left from the previous case shows.
- **Journey:** recorded controls, *Reset*, valid and invalid edits, submission by button and Enter, recovery, Back, Forward, refresh, links from errors to fields, three quick changes, and copying the record with the keyboard.
- **After each change in the client:** one navigation, the expected number of history entries, focus on the new content, and no request at all. While it loads, requests go only to the client's own folder, with no referrer and with the query only on the page itself.

Text is compared exactly, including signs, invisible characters and field labels, help and error links. Only these differences are allowed: the wording of the index range, and the clock selector's error, which MVC shows in the summary only. The other presentation differences [listed for #387](#rcds-007-in-the-browser-client-issue-387) are outside the comparison. So are the words for screen readers, which `SpokenWordsTests.cs` covers. On the MVC page a link from an error to its field adds a history entry; in the client it does not.

**Defect found.** After Back or Forward on the MVC page, Chromium put an earlier choice back into the clock selector, so the selector could disagree with the result shown. The text fields already had `autocomplete="off"`, and the selector now has it too. Selectors in the other explorers were not changed or checked.

**Not covered.** Safari and Edge, physical devices and actual speech, which belong to [#389](#accessibility-and-device-checks-issue-389), and startup time and delivery, which belong to [#390](#startup-edits-and-static-delivery-issue-390). The locales apply to the browser. MVC ran under the culture of its computer; `Rcds007OperationTests.cs` checks that the shared text does not depend on it.

Prepared with AI assistance (Anthropic Claude and OpenAI Codex) for [#388](https://github.com/cdcavell/RCDS/issues/388).

### Accessibility and device checks (issue #389)

> Historical record. These instructions refer to the retired client. See [current MVC instructions](#standalone-client-retirement).

[#389](https://github.com/cdcavell/RCDS/issues/389) retests the browser client against the failure in [#370](https://github.com/cdcavell/RCDS/issues/370), where Narrator dropped the minus sign of the index range. Automated checks and human observations are kept apart. The accessibility tree shows which words a screen reader receives, not what it says, and emulation says nothing about a real phone. This section claims no WCAG conformance.

**Human verification.** The maintainer completed all 20 manual scenarios on the Release publish of [1064a85](https://github.com/cdcavell/RCDS/commit/1064a85a4f7e7eca5b02859cd673a9b17717239c). The [12 phone tests](https://github.com/cdcavell/RCDS/issues/389#issuecomment-8120978647) used Chrome on a Samsung Galaxy S21 FE, including three with TalkBack. The [eight Windows tests](https://github.com/cdcavell/RCDS/issues/389#issuecomment-8121374905) used Windows 11 and Edge 159.0.4402.78, including four with Narrator. All passed on those configurations. The missing minus sign reported in [#370](https://github.com/cdcavell/RCDS/issues/370) did not recur.

| Gate | Automated checks | Maintainer observations |
| --- | --- | --- |
| 1. Signed bounds and error focus | Passed. Checked the accessible text and focus. | Passed. Narrator and TalkBack spoke both bounds and minus seventeen correctly. The error link returned focus to Reading without dropped or repeated signs. |
| 2. Both clocks at reading 1, zero 0, comparison 5 | Passed. Checked values, exact copy and reuse of the clock 2 query. | Passed. Both readers distinguished one half from minus one half. Probability stayed one half. The complete record copied into Notepad. On the phone, reusing the copied query reproduced the result. |
| 3. Keyboard operation | Passed. Back used a browser command. | Passed. All four presets, Reset, Back, Forward, refresh and error recovery worked by keyboard. Focus stayed visible and there were no traps. |
| 4. Layout and contrast | Passed after fixes. Checked 320 and 360 CSS pixels, enlarged text, text spacing, forced colors and long values. | Passed with the selector limitation below. Night sky preserved visible focus and readable errors. Edge at 200% and 400% zoom showed no clipping or unexpected horizontal scrolling. On the phone, the 100-digit error was readable at maximum font size and recovery worked. |
| 5. Physical phone | Emulated touch and rotation passed. | Passed. Touch and TalkBack supported independent operation. Rotation preserved the result and an unsubmitted edit. |

**Reproduction limits.** The installed Narrator file version was 10.0.26100.10075 at follow-up. The tester did not record Narrator language, voice, punctuation, verbosity or scan mode, or the Android, Chrome and TalkBack versions and TalkBack language, voice, punctuation and navigation settings. The exact speech configurations remain unknown.

**Run the automated checks.** Publish the client as for the [parity comparison](#automated-parity-with-mvc-issue-388), and install Playwright the same way. Then:

```powershell
npm pack axe-core@4.14.1
tar -xf axe-core-4.14.1.tgz package/axe.min.js
python eng/laboratory/accessibility.py --channel msedge --axe package/axe.min.js --report artifacts/accessibility.md
```

`--channel msedge` uses the installed Edge; without it, the script uses Playwright's Chromium. Without `--axe`, it skips the axe-core rules. Delete the two downloads afterward. The script replaces the clipboard contents. Run it in a test session where that is safe. It checks that the published Core version matches the checkout commit. Republish after switching revisions. It does not run in CI.

**Defects found and fixed.**

- The full stop after the spoken range was a separate piece of text, "plus sixteen .", which a screen reader may read out. It is now part of the spoken words. The displayed text is unchanged.
- With text at 200% on a 360-pixel screen, the heading *Reproducibility details* was wider than the page. Long words now wrap.
- The command block at the end scrolls sideways on a narrow screen, and not every browser lets the keyboard scroll it. It can now have the focus and has a name. The keyboard check tabs to the block and verifies that Right Arrow scrolls it when it overflows.

**Known limits.**

- At maximum phone font size the maintainer could still identify the particle number, although the closed selector clipped part of the description. The closed clock selector cuts off the end of its text at 320 pixels, and earlier with enlarged text. "particle 1" or "particle 2" stays visible, the open list shows the whole text, and the result names the rest observable.
- The record and the input fields hold exact text, so a screen reader gets their minus signs as characters, not as words. The maintainer found the record understandable with both readers.

**Checks by a person.** Obtain consent before using assistive technology or changing device settings. Record the starting settings and restore them afterward, including any features that were already enabled. Use public specimen values only. Publish the client and start `python eng/laboratory/preview.py`. Note the versions of Windows and Edge, and the language, voice, punctuation level and scan mode of Narrator, or the same facts for the phone. Write down the words heard. Post no recording and no device identifier.

1. **Narrator, range.** Press Ctrl+Windows+Enter to start Narrator; the same keys stop it. Open `http://127.0.0.1:5196/RCDS/Laboratory/Rcds007/` in Edge and press Tab until *Reading*. Expect "minus sixteen to plus sixteen". Narrator key+X repeats the last phrase and Narrator key+Ctrl+X copies it as text; the Narrator key is Caps Lock or Insert.
2. **Narrator, error.** Type `-17` with the keyboard hyphen and press Enter. Expect the error summary. Tab to the link and listen, then press Enter. Expect the focus in *Reading*, the range, and the reason, with every minus sign spoken and nothing doubled.
3. **Narrator, both clocks.** Type 1 and press Enter. Read the result with the Down arrow in scan mode. Expect "one half" for both probability and expectation. Set *Clock particle* to 2 and calculate. Expect "one half" for probability and "minus one half" for expectation. Tab to the record, copy it with Ctrl+A and Ctrl+C, and paste it into Notepad.
4. **Keyboard alone.** Without the mouse, use a recorded control, *Reset* and Alt+Left arrow. Reuse the copied request by adding its query to the page address. Restore the original Narrator state.
5. **Contrast theme.** Turn on a Windows contrast theme, check borders, focus and errors, and restore the earlier theme.
6. **Phone.** Connect it by USB with USB debugging on. In desktop Chrome, open `chrome://inspect/#devices`, choose *Port forwarding*, enter port 5196 and address `127.0.0.1:5196`, and enable it ([Chrome's instructions](https://developer.chrome.com/docs/devtools/remote-debugging/local-server)). This needs no tunnel service, firewall change or shared network. On the phone, open `http://localhost:5196/RCDS/Laboratory/Rcds007/` in Chrome. Repeat steps 1 to 3 by touch, first without and then with TalkBack. Check that the phone keyboard can type a minus sign, turn the phone with a result shown, and enlarge the text. Restore the original TalkBack, port forwarding, text size and USB debugging settings.

Prepared with AI assistance (Anthropic Claude and OpenAI Codex) for [#389](https://github.com/cdcavell/RCDS/issues/389).

### Startup, edits and static delivery (issue #390)

> Historical record. These instructions refer to the retired client. See [current MVC instructions](#standalone-client-retirement).

[#390](https://github.com/cdcavell/RCDS/issues/390) measures the published browser client and checks how it behaves when it is served as static files next to the project site. Everything ran on the loopback address of one computer. **No public host was tested**, so the compression, caching and headers of GitHub Pages remain unverified for this client. Nothing is deployed.

**Result.** With gzip or Brotli, both targets of [#369](https://github.com/cdcavell/RCDS/issues/369) and [#370](https://github.com/cdcavell/RCDS/issues/370) were met on the computer used. Without compression, all five constrained cold starts took longer than 10 seconds. Uncompressed delivery is therefore a blocker for a host that does not compress the `.wasm` files.

| Gate | Outcome |
| --- | --- |
| Constrained median cold start, at most 10 s | Passed with gzip and Brotli. **Failed without compression** |
| Constrained median valid edit, at most 500 ms | Passed with all three |
| No request after an edit | Passed: none after five edits in each of 45 contexts |
| Delivery, paths, caching and privacy | Passed locally in Chromium and Firefox |
| Failure and retry | Passed after one fix, described below |
| Parity after the fix | Passed: 600 checks in Chromium and Firefox |
| Physical phone, speed | **Unverified.** The phone tests of [#389](#accessibility-and-device-checks-issue-389) covered use, not time |
| Public host | **Unverified** |

**Measurements.** Commit [92ad934](https://github.com/cdcavell/RCDS/commit/92ad9347f7d6a27fcd8aac9d5c63e86392c37339), Release publish, Linux container with 4 processors (Intel Xeon, 2.30 GHz), Playwright 1.66.1, headless Chromium 161.0.8219.4 and Firefox 162.0.1. *Limited* is Chromium at 5 Mbps down, 1 Mbps up, 100 ms latency and 4× CPU slowdown. Five new contexts for each row, one at a time, with the order of delivery changed each round. Median and range:

| Profile | Delivery | Cold start, s | Over 10 s | Direct query, s | Reload, s | First edit, ms | Later edits, ms |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Limited | plain | 14.86 (14.69–15.37) | 5 of 5 | 2.60 (2.58–2.74) | 2.60 (2.44–2.68) | 349 (302–412) | 56 (50–80) |
| Limited | gzip | 7.56 (7.45–7.75) | 0 of 5 | 2.53 (2.37–2.63) | 2.54 (2.46–2.66) | 321 (300–353) | 50 (42–78) |
| Limited | Brotli | 6.42 (6.31–6.65) | 0 of 5 | 2.59 (2.26–2.97) | 2.49 (2.42–2.62) | 340 (304–343) | 52 (47–60) |
| Chromium | plain | 0.57 (0.54–0.59) | 0 of 5 | 0.36 (0.29–0.40) | 0.34 (0.30–0.42) | 60 (50–67) | 14 (8–17) |
| Chromium | gzip | 0.60 (0.54–0.64) | 0 of 5 | 0.37 (0.35–0.39) | 0.36 (0.35–0.39) | 56 (54–75) | 11 (8–17) |
| Chromium | Brotli | 0.55 (0.55–0.63) | 0 of 5 | 0.37 (0.34–0.47) | 0.37 (0.34–0.50) | 60 (52–92) | 11 (9–17) |
| Firefox | plain | 0.68 (0.59–0.74) | 0 of 5 | 0.73 (0.70–0.78) | 0.69 (0.66–0.81) | 88 (82–106) | 16 (14–19) |
| Firefox | gzip | 0.62 (0.57–0.68) | 0 of 5 | 0.69 (0.68–0.73) | 0.70 (0.67–0.81) | 95 (89–120) | 18 (14–21) |
| Firefox | Brotli | 0.62 (0.60–0.65) | 0 of 5 | 0.71 (0.68–0.75) | 0.67 (0.63–0.75) | 102 (85–104) | 17 (14–26) |

No run failed and no edit took longer than 500 ms. In the limited profile an invalid edit took 40 to 86 ms and the recovery from it 44 to 64 ms. The pull request for #390 lists every sample. Later commits changed only what *Try again* does and how the script checks and times out; the other checks were repeated after them.

- **Cold start and reload** end when the calculator can be used. **Direct query** ends when the result is drawn, in a context that has already loaded the client. **Edits** run from the click on *Calculate* to the first frame with the new result and the focus on it, without typing. The target is applied to the first edit after loading, which is the slowest.
- **Transfer.** A cold start sends 7,554,782 bytes plain, 3,042,663 with gzip and 2,466,380 with Brotli, in 45 requests and without counting headers. A reload that revalidates sends 45 requests and no file content.
- **`RCDS.Core` alone.** A scratch build with a stopwatch around the engine call, not in the repository, gave a median of 3.4 ms (3.0–5.5) for the first evaluation in the limited profile, 0.6 ms in Chromium and 1.0 ms in Firefox, with five contexts each. Later evaluations took less than 1 ms, close to the resolution of the clock.
- **Speech** is not part of any of these times.

**Compared with #370.** That study used another computer, an earlier client and a harness that also counted its own overhead, so the numbers are not pooled and the difference is not an improvement of the client. In the same limited profile it reported median cold starts of 17.7 s plain, 9.7 s with gzip and 9.7 s with Brotli, and valid edits of 366 to 378 ms. Both studies reach the same outcome for each delivery mode. Two of its five gzip starts and one of its five Brotli starts took longer than 10 seconds, so a slower computer has little margin.

**Delivery checks.** `delivery.py check` runs 50 checks in each browser:

- Every published file is sent plain, as gzip and as Brotli with the expected `Content-Encoding`, type and `Vary`, and the browser decodes it to the published content.
- The address without the last slash, direct queries, refresh, the site home and Back work. A path in another case, a missing file and a path below the client give 404. No other address is redirected to the client.
- The client contacts only its own host and sends no referrer, and only the page request carries the query, also when a start fails.
- Startup files that are blocked, missing or cut off, and WebAssembly and locale files with one changed bit, lead to the failure message and the MVC instructions, without a form or a result. *Try again* then works. If `startup.js` fails, the loading message stays and a reload works. If only the style sheet fails, the result is still correct.

**Defect found and fixed.** File names carry no fingerprint, so after an update a browser that may reuse files without asking can combine an old loader script with new files. Blazor compares the WebAssembly and locale files with the hashes in that script and refuses to start. That is safe, but *Try again* loaded the same old script again and kept failing until the cached copy expired. *Try again* now first fetches the scripts and the style sheet again. The first start after such an update can still fail once. If the refresh itself fails or times out, the page reports the failure without reloading, and the focus stays on *Try again* for another attempt. Firefox does not report a file that is cut off, so there the page reloads and shows the first failure message again. With the loader blocked or missing, the delivery check uses Tab to reach *Try again* and Enter to retry. It verifies that focus stays on the button after failure, restores the loader and presses Space without moving focus to recover the original query.

**What a host must do.** Compress `.wasm` files with gzip or Brotli. Preferably send `Cache-Control: no-cache`, so that browsers ask before they reuse a file; with that setting the update worked without a failure. Blazor does not compare its scripts with a hash, so an altered script would not be noticed.

**Run it.** Publish the client and install Playwright as for the [parity comparison](#automated-parity-with-mvc-issue-388). Building the site needs the packages of `eng/site/requirements.txt`. Then:

```powershell
python eng/site/build_site.py --out artifacts/site
python eng/laboratory/delivery.py check --report artifacts/delivery-check.md
python eng/laboratory/delivery.py measure --report artifacts/delivery-measure.md
```

The measurement takes about six minutes. Leave the computer idle, because other work changes the times. The script checks that the client was published from the checkout commit. It does not run in CI.

**Phone, by a person.** Start `python eng/laboratory/delivery.py serve --encoding br` and connect the phone as in step 6 of [#389](#accessibility-and-device-checks-issue-389), which uses the same port. In the desktop window that inspects the phone, open the *Performance* panel, record while reloading with the cache disabled, and read from the screenshots when the form appears. Record three to five runs, the phone model and the browser version. Files arrive over USB, so this measures the phone and not a mobile network.

Prepared with AI assistance (Anthropic Claude, Microsoft Copilot and OpenAI Codex) for [#390](https://github.com/cdcavell/RCDS/issues/390).

## Local MVC hosting baseline (#422)

At commit `21db1176dd96ab4f74a01b4c70c5ce7ffe4afa61` after #420, the Laboratory served local requests while the host failed database readiness. Unmodified Production also failed before listening. Keep local support unchanged and hold public deployment. This is software evidence for #421 only. No Azure or Linux run, research validation or change to the deferred Pages trial occurred.

### Reproduce the local comparison

Windows 10.0.26300, win-x64, SDK 10.0.405. From the checkout root in PowerShell, use a fresh temporary destination.

```powershell
dotnet restore --locked-mode
dotnet build -c Release --no-restore -warnaserror
$out = Join-Path ([IO.Path]::GetTempPath()) ([guid]::NewGuid().ToString())
dotnet publish src/RCDS.Web -c Release --no-build -o $out
dotnet test --solution RCDS.slnx -c Release --no-build
(Get-ChildItem $out -File -Recurse | Measure-Object Length -Sum).Sum
```

Locked restore and build passed with zero build warnings or errors. Core, Shared and Web suites passed all 2,064 tests with none skipped. The framework-dependent publish contained 143,499,227 bytes before startup, 4,096 more than the preliminary 143,495,131-byte observation. Comparing file lengths across the two Windows checkouts accounts for the difference in RCDS.Web.dll (+3,584) and RCDS.Infrastructure.dll (+512). The cause of the assembly size variation remains unverified. This is an uncompressed file sum, excluding runtime state.

Start each row below in a fresh child shell from a clean environment with the same published output path supplied as `$out`. Use a separate copy as the working directory to isolate logs, keys and database state. Stop each process before the next run. Substitute a free loopback port as needed.

```powershell
$run = Join-Path ([IO.Path]::GetTempPath()) ([guid]::NewGuid().ToString())
Copy-Item -LiteralPath $out -Destination $run -Recurse
Set-Location $run
$env:DOTNET_ENVIRONMENT = $env:ASPNETCORE_ENVIRONMENT = 'Production'
# Local row only: set both environment names to Development instead.
# Control row only: uncomment the following process-local override.
# $env:RCDS__ForwardedHeaders__KnownProxies__0 = '127.0.0.1'
dotnet RCDS.Web.dll --urls http://127.0.0.1:18422
```

| Environment | Startup | GET /Laboratory/Rcds007 | GET /health/live | GET /health/ready |
| --- | --- | --- | --- | --- |
| Production defaults | Process exited | No listener | No listener | No listener |
| Development defaults | Started | 200 | 200 | 503 |
| Production loopback control | Started | 200 | 200 | 503 |

Development uses the local launch profile's environment with the same published files and direct HTTP for comparison. For the control only, send `X-Forwarded-Proto: https` on every GET from loopback. For example, in a second shell run `curl.exe -i -H "X-Forwarded-Proto: https" http://127.0.0.1:18422/health/ready`. This simulates the forwarded scheme without testing TLS or establishing any Azure proxy identity.

* **Startup (#424).** `ForwardedHeadersTrustDiagnosticsHostedService.StartAsync` raised `InvalidOperationException` because forwarded headers and client-IP limiting were enabled without trusted proxies or networks. Development skips this check. Changing only loopback trust in Production allowed startup. Preserve the strict check.
* **Readiness (#425).** The log identified the unhealthy `application-database` check. The default SQLite source is relative (`application-dev.db`). No database file shipped or appeared at that path during the probes. `ApplicationDatabaseHealthCheck.IsMissingSqliteDatabase` returns failure before the connectivity attempt in this case. A successful calculation does not establish database or audit health. No schema or data was created to bypass the failure.

### Route and fixture inventory

Both running configurations returned HTTP 200 without redirects for all 31 direct GETs from `LaboratoryController`. Start with `/Laboratory`, then append each base below and each listed child separately, for example `/Laboratory/Rcds005/Norm`. This checks reachability only.

| Base | Children |
| --- | --- |
| Rcds001 | Feedback, Chains |
| Rcds002 | Gluing, Sectors, Digits, Coalgebras, Comparisons |
| Rcds003 | Functor, Morphisms, FixedPoints, Pairing |
| Rcds004 | CausalSet, Isomorphism |
| Rcds005 | Unfold, Norm, Linearity, Order, Observation |
| Rcds006 | Pair, Family |
| Rcds007 | Calculator on base page |
| Rcds013 | Realization, History |

`RCDS.Web` owns MVC binding, rendering and local adapters. It references Core, Infrastructure and Laboratory.Shared. Shared references Core and supplies field parsing, limits, errors, submission and version helpers plus the RCDS-007 operation, links and descriptions. Keep the single C# engine. Regression anchors include `tests/RCDS.Web.Tests/Laboratory` (forms, parsers, endpoints, dependency guards and archived finite examples), `tests/RCDS.Laboratory.Shared.Tests`, Core tests and the 71 cases in `tests/Fixtures/Rcds007/cases.json` with reader `Rcds007Cases.cs`.

On both running hosts, GET the following suffixes on `/Laboratory/Rcds007`. All three returned 200.

| Query | Observed result |
| --- | --- |
| `?reading=1&zero=0&compare=5&clock=1` | Probability 1/2, conditional expectation 1/2 |
| `?reading=1&zero=0&compare=5&clock=2` | Probability 1/2, conditional expectation -1/2 |
| `?reading=-17&zero=0&compare=5&clock=1` | Preserved -17, error linked to #reading, supported range -16 to 16, no reproduction textarea |

For each valid case, the decoded reproduction text contained the fixture record lines. Following its Request path reproduced the complete record including the pinned Core revision. An exploratory burst that repeatedly fetched queries per record line reached HTTP 429 in both environments. Discard that incomplete comparison. Fresh processes with the bounded requests above passed without changing limits. These probes do not claim a full live replay of all 71 cases.

Keep inherited account and external authentication, application information API, diagnostic errors, health and audit endpoints outside the proposed public Laboratory surface pending #426 review. Review anonymous probes, local audit storage, file logs and the startup warning about key persistence without an XML encryptor. Do not publish runtime files or reuse local keys. Prepared with OpenAI Codex.

## West Central US eligibility review (#516)

**Prefer West Central US for evaluation. Defer provisioning.** The maintainer selected this region
after the quota comparison below. This supersedes South Central US as the proposed app and plan
location in #423 and step 4 of #428. Keep the existing resource group in South Central US.
[Resource Manager, resource groups](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/overview)
allows resources in a different region from their group.

The [#515](https://github.com/cdcavell/RCDS/issues/515) review at `6f6a46f` considered one Linux Free F1
shared worker and one Code Web App for a bounded MVC experiment.
Prefer USD 0. Require **less than USD 10 per month in total**, including dependencies, usage,
overages and applicable taxes. This replaces the earlier cost target for evaluation only.
The [#429 decision](#f1-readiness-decision-429) still blocks deployment and spending.

### Regional offer recheck after #565

**2026-12-31 · [#516](https://github.com/cdcavell/RCDS/issues/516).**
The maintainer approved the configuration below for the restricted,
database-free MVC Laboratory. This updates the offer evidence behind
[the #524 decision](#hosting-reconsideration-524). Keep MVC local.
Configuration approval does not authorize provisioning, delivery,
traffic, a billing change or spending.

| Check | Read-only observation and disposition |
| --- | --- |
| Subscription and provider | **Verified.** RCDS was Active on Azure Plan. Resource providers returned Microsoft.Web as Registered. No further registration is needed for this check. |
| Scope | **Verified.** Existing `rg-rcds-laboratory` is in South Central US. The proposed plan and app location is West Central US. |
| Regional quota | **Blocked** in South Central US (0 used of 0). **Sufficient reported quota** in West Central US (0 used of 30). Usage + quotas, App Service (Public Preview), all regions and all usage, filtered to F1 VMs. These rows do not identify worker OS or reserve capacity. |
| Policy | **No visible restriction.** Policy Overview and Assignments showed no assignments at both RCDS subscription and target group scope. Group Exemptions also showed none. No visible assignment required an exception for location, resource type or SKU. **Unknown** whether all inherited or offer restrictions would allow the precise request. Refresh both scopes and inspect any applicable parameters, exclusions and exemptions before a future decision. See [Azure Policy, Assignment scopes](https://learn.microsoft.com/en-us/azure/governance/policy/concepts/scope#assignment-scopes). |
| Combined SKU listing | **Supported in the selector.** In the unsaved Web App Basics form for that subscription and group, Code, .NET 10 (LTS), Linux, West Central US and a new Free F1 plan were selectable together. The F1 entry showed 1 GB memory and an estimated USD 0.00/month. The initial Premium V3 P0V3 selection is excluded. Never accept a paid default or fallback. |
| Runtime and hostname | **Documented support.** Linux processes are 64-bit per [App Service plans, process architecture](https://learn.microsoft.com/en-us/azure/app-service/overview-hosting-plans). The [release channel table](https://azure.github.io/AppService/2026/05/06/platform-release-channel.html) lists DOTNETCORE 10. Record and retest the platform-managed patch if authorized. Use only the default [Azure-managed hostname and certificate](https://learn.microsoft.com/en-us/azure/app-service/overview-tls). Actual worker architecture, patch and HTTPS enforcement remain **unverified**. |

The operator can repeat the readback by selecting the group, Code,
runtime, Linux and region before opening the pricing list. Confirm the
region on the Linux plan and recheck all fields after selecting Free F1.
Discard the form. This review stopped before validation or submission.
No resource was created. No Azure CLI results are claimed. The combined
listing resolves the earlier catalog uncertainty only. Physical capacity,
request acceptance and actual runtime require separate evidence.

Use the [one-app limits](#limits-for-one-app-on-one-plan) below. The
[Free column](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/azure-subscription-service-limits#app-service-limits)
and [quota enforcement](https://learn.microsoft.com/en-us/azure/app-service/web-sites-monitor#quota-enforcement)
were rechecked. The estimate covers the plan alone. The
[#521 worksheet](#west-central-us-monthly-cost-review-521) still lacks
an enforceable bound for the whole bill. Preserve the $0 target, stop
on any charge and require at most $8 monthly including tax with $2
reserved. The subscription owner must reconcile effective policy and
offer restrictions before seeking another decision. Keep actual allocation
and host-only checks deferred. Prepared with OpenAI Codex from sanitized
portal observations and Microsoft documentation.

### Reassessment after PR #528

On 2026-12-30 the review against `2685f7c` retained **defer** for one West Central US
Linux F1 Code app. The [approved database-free trial](#database-free-trial-decision-517)
removes database hosting, database backups and SQLite locking from that candidate.
The existing resource group stays in South Central US. No alternate region or paid fallback
is authorized by these findings.

| Decision for the restricted app | Status | Basis and remaining evidence |
| --- | --- | --- |
| West Central US F1 VM quota | Maintainer verified | On 2026-12-30 the maintainer reconfirmed 0 used of 30, leaving 30 reported units. This meets the numerical requirement for one worker. Linux eligibility, allocation and the exact runtime combination remain unverified. |
| Regional .NET 10 x64 Code deployment and HTTPS | Unknown | Published platform support below covers separate features. Confirm their combination on the selected offer and record the actual managed patch during an authorized trial. |
| Database service and backup cost | Excluded | No database resource, account writes, audit tables or database backup jobs in this profile. Any additional service requires a fresh decision. |
| All other hosting costs | Unknown | Bound the plan, outbound traffic, key and certificate custody, logs, diagnostics, deployment storage and taxes together in #521. Carry missing evidence to #524. |

Rechecked Microsoft's [App Service limits, Free column](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/azure-subscription-service-limits#app-service-limits)
and [Quota enforcement](https://learn.microsoft.com/en-us/azure/app-service/web-sites-monitor#quota-enforcement).
The outbound allowance and stop behavior below still apply. Neither establishes the final bill.
Prepared with OpenAI Codex.

### Regional qualification before allocation (#571)

**2026-12-31 · Defer allocation.** This update to [#516](https://github.com/cdcavell/RCDS/issues/516)
under [#570](https://github.com/cdcavell/RCDS/issues/570) separates the
operator's permissions from Azure's acceptance of the request. Pass applies
only to the observation named in each row.

| Prerequisite | Read-only evidence and result |
| --- | --- |
| Registration and scope | **Pass.** RCDS → Resource providers returned Microsoft.Web Registered. Resource groups listed rg-rcds-laboratory in South Central US. Keep both proposed resources in West Central US. |
| Assignments and exemptions | **Pass for visible scopes.** In Policies, both Assignments and Exemptions returned empty lists separately at RCDS and RCDS/rg-rcds-laboratory. No visible assignment required a different SKU, location or add-on. There were no visible parameters or exceptions to apply. |
| Ancestor coverage | **Unknown.** The scope picker exposed subscription, group and resource levels. This review could not inspect the parent management group directly or independently establish completeness of inherited policy visibility. Obtain an administrator's effective assignment and exclusion review for the exact site and server farm before approval. See [assignment scopes](https://learn.microsoft.com/en-us/azure/governance/policy/concepts/scope#assignment-scopes). |
| Denies and locks | **Pass for observed controls.** Subscription IAM → Deny assignments returned no results. Group IAM → View my access showed zero deny assignments for the operator. Subscription Resource locks and group Locks each reported no locks. Recheck both scopes immediately before any approved action. |
| Operator rights | **Pass for role coverage.** My permissions showed [Owner](https://learn.microsoft.com/en-us/azure/role-based-access-control/built-in-roles/privileged#owner). Group access confirmed inheritance from the subscription. This covers plan and site creation, access restriction writes, site stop and site and plan deletion at the role level. **Unknown** whether a separate cleanup operator can perform these actions independently. Verify that identity and access path separately. No write was attempted. |
| Worker quota | **Pass for reported room.** Usage + quotas → App Service (Public Preview), all regions and usage, F1 VMs showed West Central US 0 of 30 used. South Central US **fails** at 0 of 0. **Unknown** Linux-specific availability. The rows omit OS and reserve no capacity. |
| Plan allowance | **Pass for the design.** The [Free column, App Service plan and scale rows](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/azure-subscription-service-limits#app-service-limits) allows ten plans per region and one shared instance per plan. The same-day [subscription inventory](#corrective-review-on-2026-12-31-521) showed no resources. Refresh the plan count independently of the VM quota before approval. |
| Combined offer | **Pass for selection only.** The [same-day selector evidence](#regional-offer-recheck-after-565) shows Code, Linux, .NET 10 LTS and Free F1 together for this group and region. This review reused that unsaved selection and rechecked the [DOTNETCORE 10 table](https://azure.github.io/AppService/2026/05/06/platform-release-channel.html). **Fail** the initial paid P0V3 default. **Unknown** whether offer conditions impose additional services on submission. |

Use exactly one shared worker and one database-free RCDS-007 Web App.
Retain the default hostname and platform TLS. Check the [single-app
allowances](#limits-for-one-app-on-one-plan) including 60 CPU minutes/day,
165 MB outbound/day and 1 GB filesystem space. Reject a database, paid
diagnostics, monitoring, storage, certificate purchase or automatic upgrade.
Require an offer review excluding forced extras and a [whole-bill bound](#corrective-review-on-2026-12-31-521)
of $8/month including taxes and fees, with $2 reserved and $0 trial cost.

Only a separately authorized allocation can demonstrate actual placement,
effective site defaults, worker runtime patch and successful removal.
Resolve policy coverage, offer conditions and independent withdrawal rights
first. If any prerequisite stays unknown, keep MVC local. No validation
request, registration, quota change or deployment was submitted.

### Regional evidence after deployment approval (#571)

**2026-12-31, 14:56–15:00 UTC · Read-only follow-up for [#516](https://github.com/cdcavell/RCDS/issues/516).**
The [#578 decision](#continuing-hosting-decision-578) supersedes the earlier
cost guarantee. Deployment approval stands. Track the USD 8 monthly target
including tax and fees, preserve the separate USD 2 reserve and require zero
incremental trial cost. No validation, creation, policy change or quota
request was submitted. Defer allocation on the remaining unknowns below.

| Check | Evidence and result |
| --- | --- |
| Inheritance | **Pass for hierarchy.** Resource Manager → Management groups showed one subscription in one group, RCDS under Tenant Root Group. **Unknown for effective root policy.** The policy scope picker offered subscription and resource group only. Seeing the parent did not establish access to its assignments. |
| Assignments and exemptions | **Pass for visible lists.** Resource Manager → Policy returned no assignments or exemptions at RCDS. The [earlier group review](#regional-qualification-before-allocation-571) found neither at rg-rcds-laboratory. Resolve inherited effects on both resource types below. |
| Denies, locks and rights | **Pass for the original operator at last read.** The same-day group and subscription checks above found no blocking deny or lock and inherited Owner rights for creation, restriction, stop and deletion. **Unknown for independent removal.** Recheck both operators at the group before creation under [#577](#withdrawal-review-577). |
| Provider and worker | **Pass for registration and reported quota.** Microsoft.Web still showed Registered. App Service (Public Preview), all regions and usage, returned F1 VMs 0 of 30 used in West Central US and 0 of 0 in South Central US (**fail** there). Filtering for Linux returned no data. Linux-specific quota remains **unknown**. No capacity is reserved. |
| Plan count | **Pass.** RCDS Resources showed 0 of 0 across all groups, types and locations. One new plan would use one of the ten regional Free plans in the [App Service limits table](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/azure-subscription-service-limits#app-service-limits). Count plans separately from workers. |
| Offer | **Pass for the [same-day combined selector](#regional-offer-recheck-after-565).** Retain one West Central US Linux Code .NET 10 LTS Web App on one Free F1 shared worker. **Fail** the paid P0V3 default. No forced add-on was established by selection. Submission requirements remain **unknown**. |

Keep the database-free RCDS-007 profile, platform hostname and TLS.
Use the [Free allowances](#limits-for-one-app-on-one-plan) of 60 CPU
minutes and 165 MB outbound per day with 1 GB filesystem space. Stop
on any required database, paid monitoring, storage, certificate or upgrade.

#### Read-only checks to resolve the gaps

Azure CLI was unavailable on the review machine. These are pending checks.
In an authenticated Azure CLI session verify the active subscription is
RCDS privately. The administrator can query inherited assignments directly
at the target group without relying on the portal's root picker.

```sh
az account show --query name -o tsv
```

Stop on a mismatch. Keep full output private.

```sh
az policy assignment list --resource-group rg-rcds-laboratory --disable-scope-strict-match true --filter 'atScope()'
az policy exemption list --resource-group rg-rcds-laboratory --disable-scope-strict-match true
az appservice list-locations --sku F1 --linux-workers-enabled
az webapp list-runtimes --os-type linux --runtime dotnet --query '[].config' -o tsv
```

For [assignments](https://learn.microsoft.com/en-us/cli/azure/policy/assignment#az-policy-assignment-list)
and [exemptions](https://learn.microsoft.com/en-us/cli/azure/policy/exemption#az-policy-exemption-list),
review every page, inherited initiatives, exclusions, parameters, enforcement
and exemption expiry for Microsoft.Web/serverfarms and Microsoft.Web/sites.
Record scope coverage and effects only. A denied, partial or ambiguous read
stays unknown. Reject a conflicting policy or forced paid dependency.

Require West Central US in the [Linux F1 locations](https://learn.microsoft.com/en-us/cli/azure/appservice#az-appservice-list-locations)
and .NET 10 in the [Linux runtime catalog](https://learn.microsoft.com/en-us/cli/azure/webapp#az-webapp-list-runtimes).
Neither list establishes subscription capacity. If the quota remains
OS-neutral, obtain subscription-specific confirmation from Azure before
allocation. Only allocation can verify placement, actual SKU and worker
count, effective defaults, installed patch and successful removal.

Prepared by OpenAI Codex.

Prepared by OpenAI Codex from redacted portal observations.

### West Central US implementation check (#599)

**2026-12-31, 19:04–19:08 UTC · Read-only RCDS portal review after #607.**
Keep [#599](https://github.com/cdcavell/RCDS/issues/599), [#516](https://github.com/cdcavell/RCDS/issues/516)
and [#571](https://github.com/cdcavell/RCDS/issues/571) open under the
[#595 implementation](https://github.com/cdcavell/RCDS/issues/595).
**Defer allocation.** The maintainer's approval stands. No validation,
creation, registration, policy, lock, quota or billing change was submitted.
No additional administrator or Microsoft confirmation was available.

| Check | Result and evidence |
| --- | --- |
| Subscription and provider | **Pass.** RCDS Overview showed Active, Azure Plan and Owner for the signed-in operator. Resource providers filtered to Microsoft.Web showed Registered. **Unknown** for a separate recovery identity. |
| Protected baseline | **Pass for visible inventory.** Resource groups showed one existing rg-rcds-laboratory in South Central US. Its overview and subscription Resources each showed 0 of 0. Preserve the group, subscription, registration, budgets, policies, standing access and anything outside the two future resource IDs. Refresh before execution. |
| Denies and locks | **Pass for visible lists.** Access control → Deny assignments returned no results and Locks showed none separately at subscription and group. This does not demonstrate recovery permissions. |
| Policies | **Pass for visible scopes.** Assignments and Exemptions each returned empty for RCDS and again for RCDS/rg-rcds-laboratory. No visible initiatives, parameters, exclusions or exemption expiries to evaluate. **Unknown** for Tenant Root Group. The picker exposed subscription, resource group and resource only. |
| Regional plan allowance | **Pass against published count.** All groups, types and locations returned zero resources, hence zero visible West Central US server farms of any SKU. One new plan would bring the visible Free count to 1 of 10 under [App Service limits, Free column](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/azure-subscription-service-limits). The same table permits Linux Code and one shared instance. **Unknown** for stricter offer limits. |
| Worker quota | **Pass for displayed count only.** Usage + quotas → App Service (Public Preview), all regions and usage, showed F1 VMs in West Central US at 0 of 30. Filtering for Linux returned no data. **Unknown** whether this pool admits a Linux F1 worker. It reserves no capacity. |
| Regional Linux offer and runtime | **Pass for selection only.** Reused the [same-day unsaved selector result](#regional-offer-recheck-after-565) for this subscription, group, Linux Code, West Central US, .NET 10 LTS and F1. The [runtime table](https://azure.github.io/AppService/2026/05/06/platform-release-channel.html) lists DOTNETCORE 10 and [process architecture](https://learn.microsoft.com/en-us/azure/app-service/overview-hosting-plans) specifies 64-bit Linux. **Unknown** for live Linux-filtered location and runtime output. Azure CLI and Az PowerShell were unavailable here. |
| Defaults and charges | **Fail** the observed P0V3 default. **Pass** for the earlier selectable F1 estimate of USD 0 for compute. **Unknown** whether submission would force a paid dependency or upgrade. Preserve the [#596 rules](#operating-rules-for-restricted-f1-596), $8 monthly subscription target including tax and fees, separate $2 reserve and $0 incremental trial cost. |

#### Allowed change and evidence still required

The actual change in this review was zero. For a future restricted run,
allow exactly two new top-level resources in the existing group, both in
West Central US. Record private IDs before creation and allow only the
reviewed site configuration and publishing restrictions beneath them.

1. One Microsoft.Web/serverfarms Linux plan, reserved Linux flag true,
   SKU F1, tier Free, capacity one shared instance. No autoscale, automatic
   tier change, additional plan or paid fallback.
2. One Microsoft.Web/sites Code app bound to that plan, Linux .NET 10
   x64, Always On off, HTTPS Only on, [platform hostname and default TLS certificate](https://learn.microsoft.com/en-us/azure/app-service/overview-tls).
   Start with public networking disabled, app and SCM denied, FTP disabled
   and both basic publishing policies disabled. Require [strict ingress](#restricted-ingress-implementation-597)
   and [anonymous trial settings](#anonymous-trial-key-lifecycle-598).
   No database, audit persistence, custom domain, storage account, PFX,
   monitoring add-on or other resource. Reject any unexpected change.

**Before creation** the tenant administrator must establish inherited
coverage for both types, including initiative members, exclusions,
enforcement, exemptions, denies and any modify or deploy effects. Request
redacted scope and results only. The subscription administrator must
complete the [Linux catalog reads](#read-only-checks-to-resolve-the-gaps)
and obtain provider confirmation of Linux quota applicability and any
mandatory extras. The #597 peer guarantee and initial isolation remain
unresolved. Never allocate to discover whether these prerequisites hold.

**Only on a separately qualified, denied host** compare actual placement,
SKU, worker count, runtime patch and architecture, hostname, TLS, network
and publishing defaults, effective settings and resulting inventory with
the recorded plan before upload. A snapshot cannot prove initial isolation.
Stop and follow [withdrawal](#withdrawal-conditions-for-a-future-authorized-trial)
on any discrepancy. No hosted checks ran.

Prepared by OpenAI Codex from redacted portal observations and Microsoft documentation.

### Subscription eligibility recheck (#599)

**2026-12-31, 20:53–20:56 UTC · Read-only after #614.** The RCDS
operator used Azure CLI 2.94.1 and Resource Manager GET requests. This
updates the [portal observations](#west-central-us-implementation-check-599)
for #516 and #571. The [#595 disposition](#restricted-f1-disposition-604)
stands. **Blocked before allocation.** No validation submission, resource
change, policy edit, registration, quota request or region change occurred.

| Prerequisite | Result |
| --- | --- |
| Scope and inventory | **Pass for visible resources.** Matched the expected enabled RCDS subscription. Microsoft.Web was Registered. The existing group remains in South Central US. Subscription and group resource lists were empty. Separate subscription-wide Microsoft.Web serverfarms and sites lists were also empty. Preserve the group, both budgets, registration, access and all baseline objects. |
| Regional plan allowance | **Pass for count.** Zero visible West Central US Free plans. One proposed plan would use 1 of 10, with one shared instance. See [Azure App Service limits, Free column](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/azure-subscription-service-limits#azure-app-service-limits). |
| Linux offer and runtime | **Pass for catalog.** The [Linux worker query](https://learn.microsoft.com/en-us/cli/azure/appservice#az-appservice-list-locations) with SKU F1 returned West Central US. The [Linux dotnet runtime query](https://learn.microsoft.com/en-us/cli/azure/webapp#az-webapp-list-runtimes) returned `DOTNETCORE:10.0`. No worker was reserved. |
| Worker quota | **Pass for reported usage, unknown for Linux applicability.** Microsoft.Web locations/westcentralus/usages (2024-11-01) returned 0 of 30 instances for F1 VMs and separately 0 of 30 for Total Regional VMs. Do not add them. Both report name, unit, current value and limit without OS. Linux catalog membership does not establish entitlement or available capacity. |
| Visible controls | **Pass for visible lists only.** Subscription and group lock and deny-assignment lists returned zero. Inherited policy reads returned two assignments and no exemptions at both scopes. The same assignments appear twice across the reads. |
| Defaults | **Fail** the earlier paid default. **Unknown** whether mandatory dependencies or automatic tier changes can be excluded on this subscription. No paid substitution. |

#### Correction to the portal policy observation

The empty portal tables did not establish an absence of inherited policy.
The [assignment query](https://learn.microsoft.com/en-us/cli/azure/policy/assignment#az-policy-assignment-list)
with `atScope()` and scope-strict matching disabled confirmed the two
Resource Manager results at group scope. Both came from Tenant Root Group
with Default enforcement, individual built-in definitions, no initiatives,
excluded scopes, selectors, overrides or supplied parameters. Review
applies to both Microsoft.Web/sites and Microsoft.Web/serverfarms.

- **Resources should not be created in West Europe** denies location
  `westeurope` in Indexed mode. West Central US does not match this rule.
- **Multi Factor Authentication Enforcement - Delete** uses All mode
  and defaults to DenyAction for delete. For a user identity the observed
  rule denies deletion when neither the MFA authentication-method claim
  nor the p1 authentication context is present. Empty deny-assignment
  lists do not remove this policy. **Recovery unverified.** Before any
  request, the independent recovery operator must demonstrate a qualifying
  session and effective removal rights for both IDs through the entire
  withdrawal window. No delete test ran.

Direct root reads of assignments, exemptions and deny assignments returned
`AuthorizationFailed`. **Unknown for complete ancestor coverage.** Obtain
redacted tenant administrator confirmation of effective controls including
any forced modifications or deployments. The subscription owner needs
Microsoft confirmation of Linux F1 quota applicability and exclusion of
mandatory extras. Neither visible rule supplies those guarantees.

Retain the [exact two-resource proposal and denied-host checks](#allowed-change-and-evidence-still-required).
Only a qualified, isolated host can confirm actual placement, SKU, worker
count, runtime patch, architecture, default hostname and TLS, effective
publishing settings and resulting inventory. Do not provision to discover
initial isolation or proxy trust. Preserve restricted deployment approval,
the $8 monthly subscription target including taxes and fees, separate $2
reserve and $0 incremental trial requirement. No public release.

Prepared by OpenAI Codex from redacted operator-session reads.

### Evidence and gaps

Microsoft references and the RCDS subscription were checked on 2026-12-30. The read-only Azure portal
review confirmed an active Azure Plan and a displayed current cost and forecast of 0.00 with no reported
resource usage. This is a baseline only. The initial check reproduced the
[#423 registration barrier](#azure-free-f1-eligibility-and-costs-423). With separate maintainer approval,
the operator registered only `Microsoft.Web` for RCDS and verified `Registered` in Resource providers.
No quota increase was requested. No plan or app was created and no endpoint was probed.

After registration, RCDS → Usage + quotas → App Service (Public Preview), all regions and all usage,
showed these **F1 VMs** values on 2026-12-30.

| Region | Used | Limit | Remaining | Decision for one worker |
| --- | ---: | ---: | ---: | --- |
| South Central US | 0 | 0 | 0 | Blocked by the observed quota |
| West Central US | 0 | 30 | 30 | Preferred candidate. Sufficient reported quota for one worker |

The portal row does not distinguish Linux workers. The 30 units are neither reserved capacity nor a
count of free plans. The [App Service limits, Free column](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/azure-subscription-service-limits#app-service-limits)
separately list ten plans per region and one shared instance per plan. Supported below means documented at the indicated scope.

| Requirement | Finding | Evidence needed before relying on it |
| --- | --- | --- |
| Offer and workload | **Supported** for experimentation under the published [Linux pricing, App Service Free Plan](https://azure.microsoft.com/en-us/pricing/details/app-service/linux/). **Blocked** for supported production use. F1 has no SLA. | The subscription showed Microsoft Azure Plan. Reconfirm current offer, F1 selection, exclusions and price with the subscription owner. Do not assume trial credits, a spending cap or free dependent services. |
| Provider and quota visibility | **Verified** for RCDS after registration. | Refresh the selected region’s F1 VM usage and limit before any decision. |
| Policy and allowed SKUs | **Unknown** for the exact SKU. At RCDS scope, Policy showed no assignments across all definition types, no compliance assignments and no exemptions. No location or SKU restriction was visible. | Confirm effective inherited restrictions and offer eligibility for West Central US, server farms, sites, Linux F1 and required settings. An empty policy view cannot grant SKU access. |
| Location and capacity | **Unknown** for the combined West Central US Linux F1 offer and physical allocation. | Check the Linux-specific listing and subscription offer. Neither a listing nor positive quota guarantees allocation. Never create a plan to check. |
| Linux Code and process architecture | **Supported** generally. The limits table includes Linux Code but lists 32-bit under Free. [App Service plans, process architecture](https://learn.microsoft.com/en-us/azure/app-service/overview-hosting-plans) specifically describes Linux processes as 64-bit. | Require confirmation of Linux x64 for the offered stack. Keep the exact regional combination **unknown** until verified. |
| Managed .NET 10 | **Supported** as a documented Linux stack. [Platform release channels, How channels move forward](https://azure.github.io/AppService/2026/05/06/platform-release-channel.html) lists DOTNETCORE 10. | Confirm the built-in Linux .NET 10 stack together with F1 and the region. Standard is the default channel. Patches advance under platform control. Record the actual runtime and repeat compatibility checks after changes. The WSL2 version cannot pin Azure. |
| Default HTTPS | **Supported** for the platform hostname. See the Free column, custom domains and SSL rows, and [App Service TLS, Azure-managed domains](https://learn.microsoft.com/en-us/azure/app-service/overview-tls). | Use the assigned azurewebsites.net hostname and included certificate. Exclude custom domains. HTTPS Only enforcement and trusted forwarding still require verification. |

### Limits for one app on one plan

Use the Free column above with [Monitor App Service, Quotas and Quota enforcement](https://learn.microsoft.com/en-us/azure/app-service/web-sites-monitor).
Microsoft describes the following enforcement for these meters. No automatic paid excess is assumed or approved.

| Supported allowance | Window or reset | At exhaustion |
| --- | --- | --- |
| 3 CPU minutes per app | Every 5 minutes | HTTP 403 until reset |
| 60 CPU minutes per app | Midnight UTC daily | HTTP 403 until reset |
| 165 MB outgoing per app | Midnight UTC daily | HTTP 403 until reset |
| 1,024 MB per plan | One-hour measure. Exact restart time unknown. | Temporary app stop |
| 1 GB file storage | Occupied capacity. No scheduled reset. | Writes fail, including logs. Restore headroom before resuming. |

**Total cost unknown.** These service limits cannot bound separately billed storage, backups, diagnostics,
egress outside the included allowance or other dependencies. The historical USD 1 annual budget does
not enforce the monthly ceiling. Require the [#521](https://github.com/cdcavell/RCDS/issues/521) worst-case
meter review before relying on affordability. Defer if the bound is missing or exceeds the approved USD 8 after reserve.

### Minimum next decision

These historical checks precede the [regional recheck](#regional-offer-recheck-after-565). The CLI commands remain optional cross-checks.

1. The maintainer reconfirmed the regional quota. Verify Linux eligibility, effective policy and offer details for the exact configuration before provisioning. The separate
   [provider registration](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/resource-providers-and-types)
   approval is fulfilled. It grants no permission to provision, change policy, increase quotas or spend.
2. With existing authorized access, compare the [Linux F1 locations](https://learn.microsoft.com/en-us/cli/azure/appservice?view=azure-cli-latest#az-appservice-list-locations)
   and [Linux runtime catalog](https://learn.microsoft.com/en-us/azure/app-service/configure-language-dotnetcore).
   Use these read-only checks in the verified RCDS context to reproduce the catalog evidence.

   ```sh
   az appservice list-locations --sku F1 --linux-workers-enabled
   az webapp list-runtimes --os linux
   ```

3. Require West Central US in the first result and .NET 10 in the second. Record dated, sanitized results and any access denial. Neither list verifies the combined offer.
   Carry unresolved eligibility and allocation risks to [#524](https://github.com/cdcavell/RCDS/issues/524).
   Keep local MVC and stop dependent implementation pending review. Prepared with OpenAI Codex.

## Azure Free F1 eligibility and costs (#423)

**Defer provisioning.** On 2026-12-27 the read-only review against `56a328b` found no confirmed Linux F1 allocation for RCDS. The target is USD 0 per month for a bounded MVC experiment. Pay-as-you-go billing still permits charges. Local MVC remains supported. No provider registration, resource creation, budget edit, deployment or public link was authorized by this check.

### What the subscription showed

* The active RCDS subscription contains `rg-rcds-laboratory` in South Central US. That location governs [resource group metadata](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/overview) and does not establish app placement.
* Under RCDS → Usage + quotas, App Service (Public Preview) with all regions and all usage reported a registration requirement. Resource providers showed `Microsoft.Web` as `NotRegistered`. South Central US Linux F1 eligibility, remaining worker quota and physical capacity are **unknown**. An empty result does not mean zero quota. Avoid testing by creation because Azure can [register providers automatically](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/resource-providers-and-types).
* The project targets net10.0. Microsoft's [Linux runtime channel example, “How channels move forward”](https://azure.github.io/AppService/2026/05/06/platform-release-channel.html) lists DOTNETCORE 10. The managed .NET 10 runtime for this subscription, region and SKU remains unconfirmed. The local SDK version does not determine the hosted runtime patch.

Before any trial, obtain a maintainer decision on registration and unresolved eligibility. With approved access, recheck provider status, regional App Service usage and remaining Free worker allowance for one Linux plan. In an authenticated CLI targeting RCDS, compare [az appservice list-locations](https://learn.microsoft.com/en-us/cli/azure/appservice?view=azure-cli-latest) using `--sku F1 --linux-workers-enabled` with [az webapp list-runtimes --os linux](https://learn.microsoft.com/en-us/azure/app-service/configure-language-dotnetcore). These are proposed catalogue checks. The CLI was unavailable for this review. Require South Central US and .NET 10 respectively, then verify the combination and zero price in the subscription. Record capacity requiring actual allocation as unknown until a separately approved trial. Escalate unavailable or ambiguous options to the maintainer. Never silently substitute another region, SKU or runtime.

### Published limits for a single trial app

Microsoft references checked 2026-12-27. [Linux pricing, App Service Free Plan](https://azure.microsoft.com/en-us/pricing/details/app-service/linux/) lists shared F1 for experimentation without an SLA or production support. The [Azure App Service limits table, Free column and note 5](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/azure-subscription-service-limits) lists Linux code hosting, one shared instance and a ceiling of ten Free plans per region. Use the following limits for offline comparisons in #427. [Quotas and quota enforcement](https://learn.microsoft.com/en-us/azure/app-service/web-sites-monitor) describe the consequences.

| Measure | F1 allowance | Operational consequence |
| --- | --- | --- |
| CPU | 3 CPU minutes per 5 minutes and 60 per UTC day | Exceeding either stops service with HTTP 403 until its reset. Include cold starts and all requests. |
| Outbound bandwidth | 165 MB per app per UTC day | Count HTML, scripts, styles, images, errors and repeated responses. Exhaustion yields 403 until midnight UTC. |
| Memory | 1,024 MB per plan in the one-hour row | Excess can temporarily stop the app. Measure peaks as well as sustained use. |
| File storage | 1 GB across plan content | Writes including logging fail at exhaustion. Include deployment files, logs, keys, SQLite journals and audit growth. The Windows publish size alone cannot establish headroom. |
| Idle behavior | Always On unavailable | After [20 minutes without requests](https://learn.microsoft.com/en-us/azure/app-service/configure-common) the app unloads. Expect a cold request and test recovery without keep-alive traffic. |

### Cost controls for a proposed trial

These are selection criteria. No hosted configuration has been tested. Reject any mandatory billable dependency, unknown meter or paid default pending review. Do not rely on introductory credits.

| Area | Proposed boundary |
| --- | --- |
| Compute and delivery | One F1 Linux code app only. No paid fallback, scaling, extra workers, deployment slots, container registry, paid build agents, Marketplace items or support upgrades. |
| Data, protection and recovery | No managed SQL, cache, storage account, external file share, metered key service, scheduled backup or replicated copy. Require safe persistence and recovery within included storage or defer. Keep security and audit requirements intact. |
| Logs and monitoring | Bound local logs and retention. Leave Application Insights, Log Analytics, external telemetry export, diagnostic sinks, paid Defender features, synthetic tests, custom alerts and automated actions off. Use included quota views and budget email. Check for policy-created resources. |
| Traffic and identity | Use the platform hostname and included HTTPS only. Exclude custom DNS, domain purchases, certificate orders, dedicated IP, private networking, gateways, CDN, cross-region transfers and paid identity services. Track all outbound use and reject separately metered traffic. |

### Budget evidence and response

The saved subscription budget named `RCDS-Monthly-Budget` is **USD 1 annually**, expiring 2027-12-27. The first saved summary showed only 10%. A subsequent private portal read confirmed one email recipient and actual-cost alerts at 10%, 50% and 100% (USD 0.10, 0.50 and 1.00). Delivery remains untested. Keep identifiers and addresses private. Retain the annual warning and propose a separate USD 1 monthly budget with the same thresholds and verified recipient. Check renewal before expiry.

[Microsoft's budget tutorial, evaluation timing and reset periods](https://learn.microsoft.com/en-us/azure/cost-management-billing/costs/tutorial-acm-create-budgets) describes typical cost reporting delays of 8–24 hours and daily evaluations. Alerts impose no spending cap. Before exposure, record baseline costs and inventory by resource and meter. During a trial the maintainer should check usage and costs daily, including subscription-wide charges outside the group. If data is stale, pause exposure and new activity until reconciled. For any unexpected charge, withdraw access immediately, identify the meter and obtain approval to remove billable trial resources. Stopping the app alone may leave charges. Preserve unrelated resources and review delayed usage through the next invoice before reporting a zero-cost result.

Prepared with OpenAI Codex. This assessment supplies evidence for #421 and leaves the trial decision to #429.

## West Central US monthly cost review (#521)

**Defer.** On 2026-12-30 at `5838b09`, the preferred outcome remains USD 0.
For #515 this worksheet supersedes the zero-only decision rule in #423.
Count the entire RCDS subscription including tax against USD 10 per calendar
month. The approved $2 reserve leaves at most $8 for all costs combined.
No credits, temporary offers, paid fallback, automatic upgrade or separately
priced alternative enter this review. Staying local adds $0 to Azure usage.
Existing subscription liabilities still need reconciliation.

### Monthly worksheet in USD

Assume one eligible Linux Code F1 shared worker in West Central US for the
restricted database-free .NET 10 MVC Laboratory. The resource group is in
South Central US. The reported 0 of 30 reading alone cannot establish
availability or a price. The [Linux pricing table, Free row](https://azure.microsoft.com/en-us/pricing/details/app-service/linux/)
gives $0 for F1 compute. Model even accidental full-month retention as
31 × 24 = 744 hours at $0. Shorter months use 24 times the day count.
This stress calculation grants no extension to the #428 trial window.

Daily inputs are illustrative totals including startup and retries, repeated
31 times. They are neither traffic predictions nor conversions from #520
local timings. U is the unresolved non-plan amount for each row.

| Scenario | CPU seconds/day | Outbound MB/day | Monthly CPU seconds / MB | Plan | Total | Remaining to $10 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Normal | 30 | 5 | 930 / 155 | $0 | $0 + U | $10 − U |
| Frequent cold starts | 300 | 20 | 9,300 / 620 | $0 | $0 + U | $10 − U |
| High traffic | 3,300 | 150 | 102,300 / 4,650 | $0 | $0 + U | $10 − U |
| Daily quota envelope | 3,600 | 165 | 111,600 / 5,115 | $0 | $0 + U | $10 − U |

The [Free column of App Service limits](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/azure-subscription-service-limits#app-service-limits)
and [quota enforcement rules](https://learn.microsoft.com/en-us/azure/app-service/web-sites-monitor#quota-enforcement)
also constrain bursts to 180 CPU seconds per five minutes. CPU or bandwidth
exhaustion returns 403 until reset (daily quotas reset at midnight UTC).
Unused daily capacity cannot carry forward. Memory exhaustion (1,024 MB
hourly quota) temporarily stops the app. At 1 GB filesystem capacity,
writes fail. These limits can interrupt service even on a normal day.
They do not cap separately metered services or establish a maximum bill.

Add each distinct charge once to U. Check these meter families in Cost
Analysis by resource, service and meter, then against invoice detail.

| Component | Assumption and evidence required |
| --- | --- |
| App Service and bandwidth | Verify exact regional F1 offer and zero plan charge. Check outbound transfer, inter-region traffic and any separately billed network paths. Daily app quota alone leaves their maximum unknown. |
| Storage and transactions | Count package, deployment history, temporary files, keys and logs against included space. Check storage capacity, reads, writes, lists and snapshots. External storage and backup copies need explicit quantity and price bounds. |
| Database and backups | $0 database, database operations and database backups by exclusion under #517. No SQL, retained audit store or managed backup purchase. Verify recovery requirements before assuming zero backup cost. |
| Logging and monitoring | Assume no paid diagnostics, export, Application Insights or Log Analytics. Verify ingestion, retention, queries, alert actions and platform defaults including deployment logs. |
| Certificates and keys | Assume platform hostname and HTTPS, no custom domain or certificate purchase. Verify #519 certificate custody, protected key storage, renewal and recovery costs including any vault operations. No free external key service assumed. |
| Other charges and taxes | Add existing and pending subscription usage, fixed commitments, support and Marketplace charges attributable to RCDS. Verify applicable taxes with billing records. No assumed tax rate or credit offset. |

No upper bound for U is established in any row. Total and headroom remain
unknown even at low traffic. Reject the current proposal for trial until
each item is excluded by enforceable configuration or bounded by a verified
rate and hard quantity limit or fixed price. The maintainer approved a $2 reserve, requiring
a worst case at or below $8 including taxes. This margin cannot cover an
unknown exposure. Any alternative needs separate approval and the same table.

### Billing evidence and withdrawal

Read-only portal baseline on 2026-12-30 for RCDS (Azure Plan) showed $0.00
current and forecast, no resources or emitted usage displayed and zero
evaluated budget spend. Recheck immediately before any authorized trial.
The unfiltered subscription budget `RCDS-Monthly-Budget` is **$1 annually**,
starting 2026-12-01 and expiring 2027-12-27. Next annual boundary inferred
as 2027-12-01 pending confirmation. Actual thresholds are 10%, 50% and
100% ($0.10, $0.50 and $1), one private email recipient confirmed by the
maintainer and no action groups. Cost alerts showed no entries. Receipt of
a budget notification remains unverified. The billing profile invoice view
opened with no invoices visible under current filters. Verify actual download
access using [Microsoft's billing profile invoice instructions](https://learn.microsoft.com/en-us/azure/cost-management-billing/understand/download-azure-invoice)
when available. Keep identifiers and billing records private.

Leave the annual budget unchanged. Replace the earlier monthly proposal
on paper with a separate $10 subscription budget resetting on the first
of each month. Propose actual alerts at $0.10, $5, $8 and $10 and forecast
at $8 to the subscription owner. Confirm delivery and review expiry before
renewal. [Azure budget evaluation](https://learn.microsoft.com/en-us/azure/cost-management-billing/costs/tutorial-acm-create-budgets)
runs daily with typically 8–24 hours of cost data lag. Alerts cannot stop
usage or enforce the ceiling.

The owner should capture opening quantities and accrued costs, check SKU,
quota and meter changes during operation and at teardown, then check daily
through settlement. Retain #428's earlier stop conditions. On unexpected
charges, lost visibility, paid SKU drift, uncertain overage or erosion of
the reserve, deny traffic immediately and follow the approved withdrawal
procedure. Stop the worker, remove authorized trial resources and verify
remaining billable dependencies. Stopping alone can leave charges running.
Reconcile the next invoice against opening balances, trial quantities,
late usage and tax. Investigate discrepancies before another run.

Carry to #524 the regional offer, enforceable meter bounds, key and recovery
costs, billing access, reset and delivery evidence, tax and invoice gaps.
No billing edit, purchase, trial or deployment occurred. Prepared with
OpenAI Codex using sanitized portal observations.

### Corrective review on 2026-12-31 (#521)

**Reject the current trial on cost grounds.** The #516 portal estimate
supports $0 for the selected West Central US Linux F1 plan. The maximum
subscription bill remains unknown. This review supersedes the earlier
headroom and proposed alerts above. It preserves the $2 reserve even if
withdrawal fails. No paid alternative, credit or automatic upgrade is assumed.

Read-only portal checks by OpenAI Codex found current cost and forecast
both $0.00, no resources reported on the subscription overview and no
deployments shown in the laboratory group. Cost alerts showed no entries.
The billing profile invoice list opened with no invoices displayed under
the last 12 months filter. This verifies list access only. The owner still
needs to verify [invoice download and usage detail](https://learn.microsoft.com/en-us/azure/cost-management-billing/understand/download-azure-invoice#download-an-mca-or-mpa-billing-profile-invoice)
when issued and reconcile subscription charges, adjustments and tax.

The subscription budget RCDS-Monthly-Budget still resets **annually**.
Its displayed start was 2026-12-01 and expiry 2027-12-27. The next
anniversary is 2027-12-01, inferred from the dates. The $1 actual-cost
thresholds of 10%, 50% and 100% imply $0.10, $0.50 and $1.00 before
display rounding. No action group was listed. The owner confirmed the
recipient address earlier. Receipt of a threshold message remains unverified.
No settings changed.

#### Apply the reserve to every scenario

For each affected month, including every rollover until deletion is
confirmed, sum conservative upper bounds in USD. Separate existing and
committed subscription costs, unposted usage from other activity, incremental
trial costs through failed cleanup, and all applicable taxes and fees.
Count each line once, including late trial usage in the trial subtotal.
Use the higher exposure if billing and calendar periods differ. Require
both a **zero incremental trial bill including tax** and a **whole
subscription total at most $8**. Unknown or stale inputs fail the check.

For normal, frequent cold starts, high traffic and daily quota use above,
the 744-hour plan subtotal stays $0. Each row therefore totals its own U,
with usable headroom **$8 − U**. All four headrooms remain unknown.
With no trial the incremental amount is zero, but existing liabilities
still need reconciliation. For example, $8 of unrelated all-in charges
leaves zero room, $8.01 fails, and even $0.01 from the trial fails with
no other charges.

| Exposure if the app survives the deadline | Evidence required to bound it |
| --- | --- |
| Plan and transfer | Keep one F1 worker and verify SKU enforcement. At 165 MB × 31 the modeled 5,115 MB fits within the [first 100 GB per month of internet egress](https://azure.microsoft.com/en-us/pricing/details/bandwidth/) only if that rate applies and sufficient allowance remains. Verify shared usage, metering boundaries, deployment traffic and regional transfers separately. A 403 on app traffic cannot bound those paths. |
| Storage and recovery | Verify included disk only, including package history, logs and key files. Confirm no separate capacity, transactions, snapshots, restore operations or backup retention after deletion. Database and audit persistence stay disabled. Require a priced maximum for any external recovery dependency. |
| Certificates and keys | Confirm default hostname TLS and zero additional cost for the required key protection, replacement and recovery. Exclude purchased certificates, vault operations and renewals. Missing custody evidence blocks this assumption. |
| Logs and monitoring | [Activity log default retention](https://learn.microsoft.com/en-us/azure/azure-monitor/essentials/activity-log) covers 90 days. Verify no paid export, ingestion, queries, extended retention, probes or notification actions. Check platform defaults and residual destinations after cleanup. |
| Other liabilities | Obtain the applicable price sheet, commitments, pending usage, tax treatment and maximum rounding or adjustment exposure from billing records. A zero forecast cannot supply those bounds. |

#### Owner checks before reconsideration

1. Refresh the inventory and export or inspect Cost Analysis by subscription,
   resource, service and meter. Record the UTC coverage cutoff, remaining
   allowances and maximum unreported amounts privately. Require enforceable
   exclusions or fixed upper bounds for every row even with no operator
   response. Azure [custom spending limits](https://learn.microsoft.com/en-us/azure/cost-management-billing/manage/spending-limit#custom-spending-limit)
   are unavailable.
2. Propose a separate calendar-month $8 subscription budget for the owner.
   Request actual alerts at 1.25%, 50%, 80% and 100% ($0.10, $4, $6.40
   and $8) and forecast at 80%. Verify supported precision, reset, expiry
   and timestamped delivery without generating spend. [Budget evaluation](https://learn.microsoft.com/en-us/azure/cost-management-billing/costs/tutorial-acm-create-budgets)
   runs daily and cost data typically lags 8–24 hours. Neither can meet
   the five-minute observation requirement.
3. Before any separately authorized run, demonstrate timely quota and
   meter visibility. Repeat checks before delivery, after probes, every
   five minutes and at shutdown. On any charge, missing reading, unexpected
   resource or half-quota trigger, withdraw immediately under #523. Begin
   withdrawal by minute 20 regardless. If deletion is unconfirmed by minute
   30, escalate to the owner and continue accounting across resets.
4. Recheck delayed usage daily through settlement and compare the next
   invoice and subsequent corrections with the baseline. Keep the trial
   blocked on any discrepancy. Record only redacted results.

Prepared by OpenAI Codex. No resources were provisioned.

### Monthly cost qualification (#574)

**Historical billing cadence.** The [#596 decision](#operating-rules-for-restricted-f1-596)
supersedes five-minute billing completeness and earlier monthly hard limits.
Use its separate operational and billing schedules for new runs.

**2026-12-31 · Reject the trial.** For [#521](https://github.com/cdcavell/RCDS/issues/521)
under #570, the subscription maximum and available margin remain unknown.
Neither a $0 incremental bill nor five-minute meter visibility is established.
No budget edit, paid service, deployment or test charge was made.

#### West Central US worksheet in USD

Use [#571's single Linux F1 worker](#regional-qualification-before-allocation-571)
with the database-free RCDS-007 profile. Keep [#572's ingress hold](#trusted-path-qualification-572)
and [#573's custody hold](#f1-isolation-and-custody-qualification-573).
For each month from partial creation through confirmed removal and settlement,
allow a full 31 × 24 = 744 plan hours even if the operator never returns.
Repeat the calculation across resets with that month's commitments, prices
and remaining allowances. Check both calendar and invoice windows and
require both to pass. No credits, automatic upgrades or assumed cleanup savings.

| Scenario repeated for 31 days | Daily CPU seconds / MB out | Monthly CPU seconds / MB out | F1 plan | Example transfer if allowance exhausted | Maximum total / margin |
| --- | ---: | ---: | ---: | ---: | --- |
| Normal | 30 / 5 | 930 / 155 | $0 | $0.014 | Unknown / unknown |
| Frequent cold starts | 300 / 20 | 9,300 / 620 | $0 | $0.054 | Unknown / unknown |
| High traffic | 3,300 / 150 | 102,300 / 4,650 | $0 | $0.405 | Unknown / unknown |
| Daily quota envelope | 3,600 / 165 | 111,600 / 5,115 | $0 | $0.446 | Unknown / unknown |

Reuse the [illustrative daily inputs](#monthly-worksheet-in-usd). The
[North America internet egress table, Microsoft Premium Global Network](https://azure.microsoft.com/en-us/pricing/details/bandwidth/)
lists 100 GB free monthly and $0.087/GB for the next 10 TB. For sensitivity
only, assume decimal MB, all modeled bytes billed on this path and zero
allowance left. Multiply monthly MB by 0.087/1,000 and round **up** to
$0.001 for display. With 5.115 GB available on that same tariff all four
examples cost $0 for this line. Neither case establishes the actual meter,
shared balance, invoice rounding or a maximum. Any positive trial charge
fails even if the total stays below $8.

#### Monthly maximum and evidence required

Use separate rows for unrelated activity and incremental trial activity.
Assign each charge to its service month and meter once. Replace estimates
with posted amounts as they arrive. Never add both a commitment and its
covered usage. Exclude tax from service lines and allocate it once below.

| Bill component | Bound or missing evidence |
| --- | --- |
| Existing subscription | **Unknown.** Reconcile posted nontrial charges, outstanding commitments, support, marketplace purchases and maximum unposted nontrial usage against contracts and detailed usage. Exclude future unrelated spend only with enforceable restrictions. |
| Trial compute and database | **$0 conditional** on the [Free offer](https://azure.microsoft.com/en-us/pricing/details/app-service/linux/) remaining enforced for one worker and [disabled persistence](#database-free-trial-decision-517) with no database or audit store. Require policy excluding paid SKUs and forced dependencies. Reject drift. |
| Transfer | **Unknown.** Verify remaining shared allowances, actual route and fixed maximum bytes for internet, regional, deployment and recovery traffic. Count those bytes only here. [App quotas](#limits-for-one-app-on-one-plan) cannot bound every path. |
| Storage and recovery | **Unknown.** Included filesystem only if sufficient. Inventory retained GB-months, reads, writes, snapshots, backup copies and restores through failed deletion. Require enforceable exclusion of external meters or a fixed zero price. |
| Certificates, keys and access | **Unknown.** Verify issuance, renewal, private delivery, custody, rotation and access controls at zero incremental cost. Count storage above. No paid vault, dedicated proxy or Basic upgrade. The [F1 review](#f1-isolation-and-custody-qualification-573) found no approved private delivery path. |
| Telemetry | **Unknown.** Standard [Activity Log retention](https://learn.microsoft.com/en-us/azure/azure-monitor/essentials/activity-log) is included. Verify deployment logs, monitoring, ingestion, queries, retention, alerts and exports against actual settings and rates. Reject additional paid sinks. |
| Taxes and fees | **Unknown.** Obtain applicable billing terms for taxes, fees, adjustments and rounding. Attribute each to trial or other activity, including delayed corrections. Do not assume an exemption. |

Sum each column's upper bounds including pending usage. For unrelated
maximum B and trial maximum T, total = B + T and margin = $8 − (B + T).
Keep the $2 reserve outside the calculation. Require T = $0 and margin
at least zero every month. For example, B = $7.99 and T = $0 leaves
$0.01. A delayed $0.02 unrelated fee makes the margin −$0.01. A missed
deletion deadline carries the resource inventory into the next month.
Any unknown input blocks approval even before the visibility check.

#### Billing readback and withdrawal

The 2026-12-31 subscription overview showed $0.00 current and forecast
with no active usage reported. December Cost Analysis displayed no data
or verified coverage cutoff. Excel and CSV choices were visible. The
last 12 months of billing profile invoices had no selectable invoice.
Neither [invoice download](https://learn.microsoft.com/en-us/azure/cost-management-billing/understand/download-azure-invoice)
nor [detailed usage retrieval](https://learn.microsoft.com/en-us/azure/cost-management-billing/understand/download-azure-daily-usage)
was demonstrated. Verify billing profile permissions and privately match
both files to the same period and subscription when available.

The saved $1 subscription budget still resets annually from 2026-12-01
and expires 2027-12-27. The next inferred reset is 2027-12-01. Actual
alerts remain 10%, 50% and 100%, with no action group or displayed cost
alerts. Recipient confirmation does not establish delivery. Keep the
[separate $8 proposal](#owner-checks-before-reconsideration) with the
subscription owner, resetting on the first of each month. Expiry is unset
in the proposal. Require an explicit end date, renewal owner and timestamped
receipt before relying on notifications. No threshold was triggered here.

Before delivery, after probes, every five minutes from creation and at
shutdown, compare UTC check time with the provider's complete-through
timestamp for **each** meter. Require continuous coverage since baseline.
Treat absent, future, regressing, incomplete or over-five-minute-old
coverage as stale. A refresh time or empty chart cannot establish coverage.
[Budget data typically lags 8–24 hours](https://learn.microsoft.com/en-us/azure/cost-management-billing/costs/tutorial-acm-create-budgets)
and [custom spending limits are unavailable](https://learn.microsoft.com/en-us/azure/cost-management-billing/manage/spending-limit#custom-spending-limit).
No qualifying feed was verified. Block launch or immediately invoke
[#523 withdrawal](#operator-only-withdrawal-rehearsal-523) on stale data,
unexpected meters, any charge or lost controls. Continue daily checks
after removal. Match quantities, rates, taxes and corrections through the
next invoice against the baseline and deletion times. Escalate discrepancies
to the billing owner and withhold a zero-cost claim until settled.

Prepared by OpenAI Codex from redacted observations.

#### Monthly worksheet after deployment approval (#574)

**2026-12-31 · West Central US · USD · [#521](https://github.com/cdcavell/RCDS/issues/521).**
The [maintainer decision](#continuing-hosting-decision-578) supersedes the
earlier requirement for a guaranteed maximum. Keep $8 as the entire
subscription's monthly target including tax and fees. Keep $2 outside
the target. No credits, paid fallback or automatic upgrades. A restricted
trial still requires zero incremental cost. [No trial started](#withdrawal-review-577),
so this review has no trial invoice to reconcile.

**Transfer sensitivity.** Reuse the [four daily workloads and meter inventory](#west-central-us-worksheet-in-usd)
for one database-free Linux Code F1 worker over 744 hours. Compute is
conditionally $0 on F1. The [bandwidth table, North America via Microsoft Premium Global Network](https://azure.microsoft.com/en-us/pricing/details/bandwidth/)
lists 100 GB monthly free and $0.087/GB in the following 10 TB band.
Use decimal GB and only the allowance still available to this traffic.
The route, shared usage and actual billing unit remain unverified.
Each transfer column is an alternative for the same bytes.

| 31-day scenario | CPU seconds | GB out | At least 5.115 GB left | 1 GB left | None left | Room for all other charges if none left |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Normal | 930 | 0.155 | 0 | 0 | 0.013485 | 7.986515 |
| Cold starts | 9,300 | 0.620 | 0 | 0 | 0.053940 | 7.946060 |
| High traffic | 102,300 | 4.650 | 0 | 0.317550 | 0.404550 | 7.595450 |
| Daily quota | 111,600 | 5.115 | 0 | 0.358005 | 0.445005 | 7.554995 |

Transfer = max(0, GB out − remaining GB) × 0.087. The final column is
$8 less that transfer alone, before billing rounding. Any positive trial
transfer charge fails the trial rule even when the monthly target holds.
Quota rejection can interrupt service and does not cap other meters.

**Monthly reconciliation.** For each calendar month and invoice period,
including partial creation and every month of failed removal, repeat the
744-hour stress case with fresh prices, shared allowance and commitments.
Keep the two reporting windows separate. For example, two such quota
months with no allowance yield $0.445005 each, $0.890010 combined before
rounding and tax. Compare each month separately with $8.

1. Start with posted pretax subscription costs. Include existing commitments
   and marketplace charges once. Replace pending estimates as charges post.
2. Add only uncovered amounts from the inventory above, including pending
   usage, transfer on all routes, storage operations and recovery copies,
   certificates and keys, access, telemetry and retention. Replace the
   modeled transfer with actual usage. Do not add it to an existing meter.
3. Reconcile invoice-only items separately. Microsoft's [Cost Management
   inclusion table](https://learn.microsoft.com/en-us/azure/cost-management-billing/costs/understand-cost-mgt-data)
   excludes support and tax. Include applicable fees, taxes and adjustments
   exactly once. For example, $7.60 visible plus $0.50 tax alone gives
   $8.10 and a negative $0.10 margin without an $8 alert.
4. Report $8 less the all-in total, separately tracking incremental trial
   charges. Maximum total and minimum margin remain **unknown** for every
   scenario. Escalate forecast or actual overruns to the billing owner.
   A missing bound alone no longer vetoes the approved configuration.

**Evidence status.** The [same-day billing readback](#billing-readback-and-withdrawal)
and 14:19 UTC review showed $0 current and forecast, no selectable invoice
and no verified meter cutoff. No download or alert delivery was demonstrated.
For a Microsoft Customer Agreement the [usage download procedure](https://learn.microsoft.com/en-us/azure/cost-management-billing/understand/download-azure-daily-usage#download-usage-for-your-microsoft-customer-agreement)
allows a separate billing profile check through **Download usage and prices**.
Verify the profile role and file coverage privately, then match the next
available invoice, taxes and later corrections. Subscription ownership
alone does not demonstrate file access.

Retain the $1 annual budget (next inferred reset 2027-12-01, expiry
2027-12-27). The [monthly $8 proposal](#owner-checks-before-reconsideration)
remains unsaved. Proposed owner is the subscription billing owner, with a
first-of-month reset and expiry after twelve complete months from activation.
Confirm exact dates, supported thresholds and timestamped receipt before
relying on notifications. No edits or test charges were made.

At each five-minute check apply the coverage rules above to every meter.
At 12:10 UTC a continuous cutoff of 12:05 meets the age test, while 12:04,
a missing cutoff or a refresh timestamp alone fails. [Daily budget evaluation](https://learn.microsoft.com/en-us/azure/cost-management-billing/costs/tutorial-acm-create-budgets)
cannot supply this evidence. The trial visibility check remains **failed**.
Do not start a trial without coverage. Withdraw on lost visibility or
unexpected charges and continue daily reconciliation through settlement.

Prepared by OpenAI Codex.

### Subscription monitoring and owner checks (#600)

**2026-12-31, 19:25–19:31 UTC · [#595](https://github.com/cdcavell/RCDS/issues/595)
handoff for [#521](https://github.com/cdcavell/RCDS/issues/521) and
[#574](https://github.com/cdcavell/RCDS/issues/574).** The billing profile
was active with billing profile owner access and matched the active RCDS
subscription. All billing subscriptions showed USD 0.00 month to date.
Download usage and prices showed No Usage for all 13 periods including
December 1–31. No file was available to verify download or meter coverage.
Invoices showed no items. The timestamp records observation only. Pending
usage, support, tax, fees and the all-in margin remain unknown until the
profile owner reconciles the first real file and invoice. No trial started,
so there is no trial charge to reconcile. No synthetic charges were made.

With specific maintainer authorization the operator created and reopened
`RCDS-F1-Monthly-2027` at the unfiltered subscription scope. Verified USD 8,
monthly from January 1 through December 31, 2027, resetting on the first,
and the confirmed owner address. Actual thresholds were 1.25%, 50%, 80%
and 100% ($0.10, $4, $6.40 and $8), forecast 80% ($6.40). The details
view rounds dollar labels. The percentages matched the editor. The separate
$1 annual budget remains. Billing owner to review renewal by December 1,
2027. No notification receipt has been established. Record UTC receipt
privately when available and investigate missing mail without inducing spend.
Alerts do not cap spending or include every invoice item. Preserve $2 outside
the $8 target. No paid monitoring, credits dependency or automatic upgrades.

#### Billing readback after #615

**2026-12-31, 21:08–21:10 UTC · Read-only follow-up for #600, #521
and #574.** Azure CLI confirmed the enabled RCDS subscription and matched
its billing property to an active USD profile. The profile invoice list
(Microsoft.Billing 2024-04-01) and subscription usage details
(Microsoft.Consumption 2024-08-01) returned zero rows for December 1–31.
The unfiltered usage read also returned zero rows. Reads succeeded, but
there was no real usage file or invoice to download and reconcile.
The requested dates are not a provider cutoff. This observation predates
month end. Pending usage, support, fees, taxes, actual total and margin
remain unknown. No trial began and no trial reconciliation is due.

Subscription budget readback returned two unfiltered USD budgets, each
showing $0 evaluated spend. All eight enabled notifications matched the
confirmed owner address. Each uses strict `GreaterThan`.

| Amount and reset | Returned dates (UTC) | Actual thresholds | Forecast |
| --- | --- | --- | --- |
| $1 annual | 2026-12-01 to 2027-12-27 | 10%, 50%, 100% | None |
| $8 monthly, first of month | 2027-01-01 to 2027-12-31 | 1.25%, 50%, 80%, 100% | 80% |

The monthly window had not yet started. The subscription Cost Management
alerts list returned no rows. **Delivery pending.** Verify a genuine alert
against private mailbox receipt and UTC time. Do not generate charges.
The billing owner must reconcile the first available usage export against
the matching invoice, including adjustments and outstanding liabilities.
Keep coverage and email unverified until supported. No budget edits, paid
services or resource changes were made. The [#604 stop](#restricted-f1-disposition-604)
and separate $2 reserve stand.

Prepared by OpenAI Codex from redacted subscription reads.

#### Attended checks

Run [f1_monitor.py](../eng/laboratory/f1_monitor.py) from the repository
root with Python 3. Feed a private JSON file on standard input, for example
`python eng/laboratory/f1_monitor.py < sample.json` in Bash. The tool evaluates
one reading. It neither polls Azure nor stops resources. The operator and
observer must set independent timers and apply the
[#596 stop procedure](#operating-rules-for-restricted-f1-596) immediately
on nonzero exit, missing evidence, missed checks or tool failure. The
following synthetic example deliberately stops on unverified email.

```json
{
  "mode":"trial", "oldest":"2027-01-01T12:00:00Z",
  "cpu5":20, "cpuDay":120, "outboundMB":4, "memoryMB":190, "diskMB":150,
  "errors":0, "controlsOK":true, "review":"2027-01-01T10:00:00Z",
  "coverageKnown":true, "unexpectedMeter":false, "emailOK":false,
  "posted":0, "pending":0, "support":0, "fees":0, "tax":null,
  "recovery":0, "keys":0, "telemetry":0, "trialDelta":0, "forecast":0
}
```

- Trial operator checks baseline, pre-delivery, after probes, every five
  minutes from creation and at shutdown. Record the oldest UTC signal,
  maximum of actual and projected five-minute and daily CPU seconds, daily
  outbound MB, memory and disk MB (decimal), and unexpected error count.
  Confirm SKU, access, inventory, staffing, privacy, probes and withdrawal
  readiness in controlsOK. Stop on half quota even at equality.
- Billing owner runs mode `daily` without operational fields before start
  and every 24 hours through settlement. Carry the last review into trial
  samples. Record source cutoff and gaps privately. Set coverageKnown false
  on unavailable or indeterminate coverage. Known posting lag permits an
  on-time review with null uncovered amounts. Null means unknown, never
  settled. Enter disjoint USD amounts for the whole subscription, replacing
  pending estimates as posted. Include existing commitments and transfer
  once. Forecast is the all-in projection. Trial delta is the incremental
  subset already counted. Escalate any trial charge or actual or projected
  overrun. After removal keep reconciling outstanding items and corrections.

#### Monthly sensitivity

Run mode `model` separately for every affected calendar month, including
each month of failed removal. Example input
`{"mode":"model","month":"2027-01","remainingGB":0,"base":0,"trial":0}`.
Use the [worksheet assumptions](#monthly-worksheet-after-deployment-approval-574)
only while applicable. Base includes all non-modeled amounts including
support, recovery, keys, telemetry, fees and tax exactly once. Trial is
the corresponding subset. Use only remaining shared GB. Each alternative
attributes modeled transfer to the trial. Replace estimates with actuals
for reconciliation. Model output is sensitivity only and never clears a run.
Use 0–100 remaining GB for the [North American internet egress assumption](https://azure.microsoft.com/en-us/pricing/details/bandwidth/).
The model reports all five cases and exits 1 if any case exceeds $8 or
adds trial cost, even with positive margin. Exit 0 means no modeled
violation. Invalid evidence exits 2. Earlier versions printed ESCALATE
but returned 0. Daily and trial reports now separate forecast margin from
actual margin and withhold the latter on stale or unverified coverage.

With zero base and no free allowance, January normal, cold, high and quota
transfer deltas are $0.013485, $0.053940, $0.404550 and $0.445005.
Failed removal at full quota yields January $0.445005 ($7.554995 left)
and February 2027 $0.401940 ($7.598060 left) before additional costs.
Each positive trial delta violates the zero incremental rule even with
positive monthly margin. No upper bound or live trial is implied.

Prepared by OpenAI Codex from redacted portal observations and synthetic tests.

## Linux F1 ingress decision (#518)

**Keep ingress closed.** On 2026-12-30 the maintainer approved Azure Linux F1 deployment.
West Central US remains preferred under [#516](#west-central-us-eligibility-review-516).
The [database-free trial](#database-free-trial-decision-517) removes the SQLite durability
requirement for this restricted route. Its readiness check verifies storage configuration only.
Neither that check nor the West Central US quota identifies the immediate proxy. Exclusive
ingress, key custody and an all-in bill below USD 10 per month remain unverified.
No Azure resource was created or probed. Continue local MVC and carry these blockers to
[#524](https://github.com/cdcavell/RCDS/issues/524). The earlier #424 and #429 entries retain their historical context.

### Documented path and required trust

Microsoft references rechecked 2026-12-30. The arrows describe logical boundaries.
The number of internal platform hops and the worker's immediate peer remain unknown.

```text
Client -> default app endpoint -> App Service front end (external TLS terminates)
                                      |
                                      v
                            worker -> MVC peer check -> forwarding -> HTTPS / limiter
Other local or direct path ---------^  must be excluded independently
Operator -> SCM / Kudu endpoint        separate access rules
Private endpoint, if introduced        separate network path outside this design
```

* [Detect HTTPS session](https://learn.microsoft.com/en-us/azure/app-service/configure-language-dotnetcore)
  describes forwarding the original scheme and client. [End-to-end TLS encryption](https://learn.microsoft.com/en-us/azure/app-service/overview-tls)
  distinguishes public TLS from the default unencrypted worker leg. Do not assume end-to-end TLS on F1.
* [Forward the scheme for Linux and non-IIS reverse proxies](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/proxy-load-balancer?view=aspnetcore-10.0)
  gives no universal App Service peer address. No reviewed source establishes exclusive use of one stable
  peer, replacement of caller headers or exactly one forwarded value per field for this plan.
* [Access restrictions, site access and advanced tools](https://learn.microsoft.com/en-us/azure/app-service/overview-access-restrictions)
  distinguish the app and SCM rule sets. Private endpoint traffic would require separate controls.
  Filtering public clients alone cannot establish the identity of a worker-side caller.

### Local controls and counterexample

After #558 the opt-in single-proxy profile accepts only `X-Forwarded-For` and
`X-Forwarded-Proto` in the forwarded header family. It rejects `Forwarded`, other
`X-Forwarded-*` fields and incoming `X-Original-*` fields before middleware runs.
ASP.NET Core can generate original-value fields during processing, as described in
[Forwarded Headers Middleware](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/proxy-load-balancer?view=aspnetcore-10.0#forwarded-headers).
Rejecting preexisting fields is a local policy choice. A platform that adds any of
these fields may fail this profile even for legitimate traffic. Keep it closed if so.
The default local MVC configuration is unchanged.

[SingleProxyTests](../tests/RCDS.Web.Tests/SingleProxyTests.cs) runs an HTTP proxy and the MVC worker
on separate ephemeral IPv4 loopback sockets. The proxy sends a fixed Laboratory query with a fixed
authority and synthetic client, discards caller headers and selects the simulated external scheme
by test route. Redirect following and system proxies are disabled. No external TLS connection is made.

| Control | Observed result |
| --- | --- |
| Forged client, host and HTTPS assertions on the plain route | One 307 to the expected HTTPS authority with the complete query. The secure route returned 200 without another redirect. |
| One permit, then a different forged address | 429. A direct check with the proxy's synthetic client also returned 429, confirming the charged identity. |
| Direct caller with the same socket address as the proxy, claiming another client | **200**. This is a failed isolation scenario. The worker cannot tell which process supplied a well-formed pair from the trusted address. |
| TestServer controls with injected peers | Unknown peer returned 403. Either missing field, identical repeated fields, comma lists, invalid host or forwarded host/prefix returned 400 without a redirect. |
| Restricted trial with competing metadata | Seven cases covered Forwarded, port, SSL and original client, scheme, host and prefix. Each returned empty 400 without redirect, followed by a clean 200 without a cookie and then 429 for the same client under a one-permit limit. |
| Published Release, Production settings on Windows loopback | With the database-free trial and one synthetic peer, Forwarded, X-Original-Proto and X-Forwarded-Port each returned 400. Both health probes, CSS and both clock fixtures returned 200 with the expected clock values. The index, login and audit integrity returned empty 404s. This used simulated HTTPS and a temporary key protection certificate. |
| Additional TestServer controls | Secure and HttpOnly host cookie, HSTS, client separation and same-client port changes passed. Unsafe profiles and unconfigured Production trust still failed startup. |

### TLS and isolation recheck after #566

**2026-12-31 · Keep Azure ingress closed.** The approved regional
configuration establishes a selectable offer. It supplies no worker
identity. Rechecking Microsoft's [Detect HTTPS session](https://learn.microsoft.com/en-us/azure/app-service/configure-language-dotnetcore)
and [end-to-end TLS](https://learn.microsoft.com/en-us/azure/app-service/overview-tls)
guidance confirmed the distinction between the client connection and
the worker connection. Neither establishes exclusive access from a
stable peer or replacement of untrusted inputs for this subscription.
The [#524 decision](#hosting-reconsideration-524) remains in force.

The new `RestrictedEdge_VerifiesTlsRedirectAndClientSeparationAcrossWorkerStarts`
test uses two successive fresh pairs of Kestrel edge and database-free
MVC worker. It connects only to ephemeral IPv4 loopback listeners. The
browser follows the asserted redirect explicitly, with certificate trust
limited to the test client. The edge derives the scheme from the transport,
assigns synthetic client addresses and sends a new header pair on a fixed
HTTP request to the worker. No public DNS lookup, installed trust anchor,
production override or Azure request is required. On Windows, the Release
build passed with warnings as errors. All 2,126 .NET tests passed and
all 42 SingleProxyTests cases passed again in isolation, with zero skips.

| Question | Local observation | Evidence still required before admission |
| --- | --- | --- |
| Who controls the scheme? | A caller asserting HTTPS over HTTP received one 307 with the canonical authority and full query. Negotiated TLS returned 200 without a further redirect. | Verify the platform certificate, HTTPS Only, redirect issuer and actual scheme at the worker. |
| Who controls the client? | Client A claimed B's address. Removing the claim still gave A a 429 after one successful request. B independently got 200. | Establish that the edge replaces caller metadata and supplies exactly one trusted pair for two controlled callers. |
| Does trust survive replacement? | Both fresh pairs produced the same sequence using configured loopback trust. | Obtain the supported peer identity and path guarantee first. Compare pre-middleware peer, address family, field counts and outcomes before and after authorized restart and worker replacement. |
| Can another sender impersonate the edge? | The separate direct-worker counterexample above still succeeds from the trusted socket address. | Require independent exclusion of all alternate paths. No header-only test or observed IP proves exclusivity. |

Treat missing proof as a stop. If the provider cannot establish this
boundary, return the design for review. Preserve the peer check
and exclude paid ingress. The restricted operating window does not
authorize extra diagnostic traffic. Any service verification requires
a separately reviewed scope. Prepared with OpenAI Codex.

### Trusted path qualification (#572)

**2026-12-31 · Reject the current ingress proposal.** For [#518](https://github.com/cdcavell/RCDS/issues/518)
under #570, the path [mapped above](#documented-path-and-required-trust)
is a proposal. The actual Linux F1 transport peer and hop count remain
unknown. The [regional selector](#regional-qualification-before-allocation-571)
cannot establish them. No Azure endpoint was created or contacted for this check.

#### Required before allocation

Obtain a supported platform guarantee for the exact West Central US Linux
Code F1 path. Record its scope, date, source and restart behavior privately.
Stop if any row remains unknown.

| Question | Source checked and missing guarantee |
| --- | --- |
| Which peer reaches Kestrel? | [Inbound and outbound IP addresses, deployment units](https://learn.microsoft.com/en-us/azure/app-service/overview-inbound-outbound-ips) describes shared virtual addresses. Neither public ingress nor outbound addresses identify the immediate socket peer. Require one documented address and address family stable across restart, recycle and worker replacement. |
| Can any other sender reach the listener? | [Access restrictions, app access and SCM](https://learn.microsoft.com/en-us/azure/app-service/overview-access-restrictions) describe endpoint controls. Require independent exclusion of direct, local, administrative and alternate paths able to send as that peer. The direct-worker counterexample in the local tests makes this essential. |
| Who writes the fields? | [Detect HTTPS session](https://learn.microsoft.com/en-us/azure/app-service/configure-language-dotnetcore) describes forwarding. [End-to-end TLS](https://learn.microsoft.com/en-us/azure/app-service/overview-tls) distinguishes client TLS from the worker connection. Neither source guarantees removal of caller data and generation of exactly one transport-derived pair before MVC. Require that guarantee, including for repeated fields. |

Use the [one-hop profile](#candidate-configuration-for-one-verified-hop)
without automatic forwarding. Check the socket peer **before** the single
forwarding pass. The [worker guard](../src/RCDS.Web/Extensions/ForwardedHeadersExtensions.cs)
requires an exact IP match (403 otherwise), the configured bare DNS Host
case-insensitively, one lowercase `http` or `https` X-Forwarded-Proto and
one canonical IPv4 or IPv6 X-Forwarded-For literal, optionally with a source
port. Reject lists, malformed fields, `Forwarded`, `X-Original-*` and all other
`X-Forwarded-*` fields with 400. A well-formed false pair from the trusted
peer is indistinguishable from a real pair. Never learn trust from traffic.

#### Conditional operator verification

Only after separate written authorization, start with both endpoints denied.
Read back the exact default hostname, [HTTPS Only under General settings](https://learn.microsoft.com/en-us/azure/app-service/configure-common),
independent denial rules and effective worker settings. Require a reviewed
private way to compare pre-forwarding peer, family, field counts and
effective scheme and client. If unavailable, withdraw. Never add a public
diagnostic route. Only the subsequent approved operator window permits
application requests. Keep SCM closed during those requests.

| [SingleProxyTests](../tests/RCDS.Web.Tests/SingleProxyTests.cs) evidence | Required operator result |
| --- | --- |
| ProductionStillRequiresExplicitTrust, RejectsAutomaticForwarding, UnsafeProfileFailsStartup | Compare effective configuration with the pinned profile before admission. Keep invalid-startup tests offline. |
| RestrictedEdge_VerifiesTlsRedirectAndClientSeparationAcrossWorkerStarts, RedirectPreservesQueryAndTerminatesAtSecureMvcPage | Use normal certificate chain, validity and hostname checks. Disable automatic redirect following. For the approved clock query, require one HTTP upgrade to the same HTTPS host, path and full query, then 200 with no further redirect or cookie. Record the issuer and status. Local 307 does not predict the platform code. |
| RateLimitUsesForwardedClientAddress, TrialRejectsCompetingHeadersBeforeChargingClient, RequiresExactlyOneOfEachField | Use two controlled clients with distinct observed egress addresses. Compare A claiming B and a false scheme against clean A and B. Require replacement, never append. A stays in its own bucket across source ports and B remains independent. Local one-permit results are 200, 429, 200. Do not change hosted limits or exhaust quotas to reproduce them. Require equivalent private attribution evidence within the approved request budget. |
| UnknownPeerCannotAssertHttps, TrialRestart_RejectsPeerDriftBeforeChargingClient | Repeat the approved comparisons after restart and independently after replacement. Local fresh-host cases reject a changed IP and an IPv4-mapped IPv6 representation with empty 403, no redirect or cookie, then allow the original peer once before 429. An ordinary restart alone cannot attest to placement on another worker. |

Preserve only redacted match results, counts, status codes and UTC times.
Withdraw on mismatch, missing evidence, unexplained redirects or any #523
stop condition. Return unresolved cases to #518. No paid intermediary,
broader trust, extra time or public traffic is approved. Keep the $0 trial
requirement and $8 monthly subscription ceiling including taxes and fees.
Prepared by OpenAI Codex.

#### Trusted peer review after deployment approval (#572)

**2026-12-31 · [#518](https://github.com/cdcavell/RCDS/issues/518) remains open.**
The [deployment decision](#continuing-hosting-decision-578) accepts cost
uncertainty. The ingress decision still depends on the following facts.
No hosted endpoint was created or probed.

The proposed path is client → App Service TLS front end → Linux Code
worker → Kestrel → one forwarding pass → MVC. Microsoft places
[access restrictions at the front end](https://learn.microsoft.com/en-us/azure/app-service/app-service-ip-restrictions)
in the introductory description of the worker boundary. Its
[ASP.NET Core forwarding example](https://learn.microsoft.com/en-us/azure/app-service/configure-language-dotnetcore)
configures For and Proto processing. These establish neither the number of
internal proxies nor their identities. Treat the worker segment as unknown.

Before allocation, obtain a written platform answer for **West Central US,
Linux Code, Free F1, .NET 10**. Keep identifiers private. Record the dated
source and answer to each question in #518.

| Question for the platform owner | Required answer for this profile | Current finding |
| --- | --- | --- |
| What connects directly to Kestrel on start, recycle, scale-unit maintenance and worker replacement? | One fixed socket IP and family across all four events, with one authoritative forwarding hop. | Unknown. Do not substitute a public VIP, DNS result or observed first connection. |
| Which senders can open that listener, including from inside the worker environment? | Only the identified proxy, with no bypass even during startup. | Unknown. Front-end filtering alone cannot answer this. |
| How does that proxy handle repeated, mixed-case and comma-joined caller headers? | Strip caller forwarding metadata, emit exactly one transport-derived For and Proto pair, preserve the bare configured Host and emit no competing fields. | Unknown. Appending to a chain or retaining a caller pair fails. |

**Local correction.** The [single-peer startup guard](../src/RCDS.Web/Extensions/ForwardedHeadersExtensions.cs)
now requires the configured IP to round-trip through the .NET address
formatter ignoring case. It excludes interface scopes and unspecified
addresses, including mapped zero. Six new
[UnsafeProfileFailsStartup cases](../tests/RCDS.Web.Tests/SingleProxyTests.cs)
failed before this change. ExplicitTransportPeerAcceptsMatchingSocket
checks IPv4, IPv6 and mapped IPv6 as distinct configured socket forms.
A valid literal alone gives no evidence of Azure ownership or stability.

If all three answers are established, use the [operator matrix](#conditional-operator-verification)
on a denied site. Check the configured peer against the private socket
readback before admitting traffic. During the restricted window compare
clean A, A claiming B and clean B, then repeat after restart and separately
on confirmed worker replacement. Require unchanged peer family, correct
client attribution and one query-preserving HTTPS upgrade. Withdraw on
missing evidence, drift, spoof acceptance or redirect failure. Never widen
trust to accommodate the result.

Prepared by OpenAI Codex.

### Restricted ingress implementation (#597)

**2026-12-31 · Local implementation only.** Keep #518 and #572 open.
The [App Service ASP.NET Core guide](https://learn.microsoft.com/en-us/azure/app-service/configure-language-dotnetcore)
describes TLS termination at the load balancer, HTTP to the app and
forwarding For and Proto. [General settings](https://learn.microsoft.com/en-us/azure/app-service/configure-common)
describes HTTPS Only as an HTTP redirect. Neither establishes an exclusive
Kestrel peer on Linux Code F1, a fixed address family after replacement,
preservation of the exact Host or removal of caller-supplied identities.
The [three platform questions](#trusted-peer-review-after-deployment-approval-572)
remain unanswered. No F1 endpoint was observed. **Do not allocate or
deliver this profile on the strength of the local tests.**

**Alternative evaluated and rejected.** Ignoring all forwarding fields
and matching Host still leaves an HTTP worker connection. Redirecting
that connection can loop on an already secure request. Forcing HTTPS
would mislabel any direct request. The socket address would charge both
clients to the same proxy bucket and identify the proxy in any address
logs. An aggregate quota cannot demonstrate independent client limits.
Caller headers cannot repair this. Keep the existing trust assumptions.
Require explicit security review before changing them.

Use the [conditional settings](#candidate-configuration-for-one-verified-hop)
only with verified values. Check the required flag independently in the
deployment manifest and effective settings before traffic and after restart.
Without it, ordinary local configuration remains possible. With it, startup
requires an exact matching host allowlist, the strict proxy profile and
global limiting. Reject unspecified client IPs including mapped zero.
Leave request IP and query logging off. Collect only private, redacted
pass/fail results. Do not expose a diagnostic route.

For a later restricted run, verify the platform certificate against the
exact configured DNS name with SNI, normal chain validation and validity
dates. A mismatched name must fail. From approved sources only, require
one HTTP upgrade retaining the path and query, followed by HTTPS 200
without another redirect. Use the [operator matrix](#conditional-operator-verification)
for spoofing, independent client budgets and restart. Repeat after worker
replacement. Reject any peer drift before forwarding. Missing evidence or
a failed check triggers the [#596 stop procedure](#operating-rules-for-restricted-f1-596).

Prepared by OpenAI Codex.

### Forwarding alternative results (#597)

**2026-12-31 · Corrective review after #613.** Keep the
[restricted F1 decision](#restricted-f1-disposition-604) in force. No
provider endpoint was created or probed. No change to production code,
the [pinned candidate](#linux-release-evidence) or the trust assumptions.

Microsoft's [Detect HTTPS session](https://learn.microsoft.com/en-us/azure/app-service/configure-language-dotnetcore#detect-https-session)
describes TLS termination at the load balancer and forwarding scheme and
client information over HTTP. Its private-range example cannot establish
one exclusive socket peer. The [end-to-end TLS tier list](https://learn.microsoft.com/en-us/azure/app-service/overview-tls#end-to-end-tls-encryption)
includes Basic, Standard, Premium and Isolated, omitting Free F1. The
[inbound IP](https://learn.microsoft.com/en-us/azure/app-service/overview-inbound-outbound-ips#when-inbound-ip-changes)
is the address clients contact. Do not copy it into KnownProxies as
evidence of the worker's immediate peer.

Two [SingleProxyTests](../tests/RCDS.Web.Tests/SingleProxyTests.cs)
exercise the existing MVC pipeline with forwarding disabled in the test
host only. Both retain the exact host allowlist and global limiter.

| Local experiment | Observed outcome |
| --- | --- |
| Model HTTP to the worker before and after a browser upgrades to HTTPS. Preserve the RCDS-007 query and change the forwarded protocol. | Both responses were 307 to the same HTTPS URL. Repeating the second request would loop. |
| Give the worker an HTTPS request directly as a hypothetical stronger transport. Send two distinct forwarded client addresses through one peer with one permit, then change only the peer relative to the first request. | 200, 429, 200. Even this transport leaves clients sharing the peer's permit. Address logging would attribute traffic to the peer. Keep IP and query logging off. |

**Handoff to #518 and #572.** The network owner needs a supported Linux
Code F1 contract identifying the exclusive last hop, whether a direct
worker path exists, the exact Host delivered, and how the edge replaces
caller-supplied For and Proto values. Require the same guarantees across
restart and replacement, including peer address family. A sample request
cannot establish exclusivity. Reject the alternative and keep allocation
blocked. No wider trust range, paid tier or public diagnostic is authorized.
Only after those guarantees are established apply the
[one-hop settings](#candidate-configuration-for-one-verified-hop) and repeat
the [restricted checks](#conditional-operator-verification), including
certificate name, chain, expiry, redirect, spoof rejection and independent
client limits before and after restart.

Prepared by OpenAI Codex.

### Operator checks before admitting traffic

1. Retain the [one-hop settings](#candidate-configuration-for-one-verified-hop) below only if the operator
   can prove an exclusive immediate peer. Require one exact DNS authority, HTTPS Only, one explicit peer,
   symmetric For and Proto, limit one and a single forwarding pass. Never substitute loopback, a broad
   network, automatic forwarding or an observed public IP for verified trust.
2. Before delivering the app, require documented isolation of worker and administrative paths, default
   denial for app and SCM, and a tested withdrawal route. If unavailable on the chosen offer, stop.
   Do not enable public access for discovery or add a paid proxy.
3. Only after the other hosting gates pass, use restricted operator traffic to confirm the transport peer
   before middleware, address family and header counts across restart and replacement. Compare effective
   scheme and client with two controlled callers. Require stripping and replacement of supplied values.
   Check for competing metadata before forwarding. Record field names and counts only.
   Require the [database-free settings](#database-free-trial-decision-517), healthy probes,
   a successful anonymous clock request with no cookie and empty 404s for login and audit integrity.
   A forged identity must never change the charged client. Deny direct routes independently.
4. Verify external HTTP upgrades once to the canonical HTTPS query without looping, cookies remain secure,
   and rate limits separate clients. Record whether the platform or MVC issued the redirect. Retain only
   sanitized outcomes. Stop on peer drift, extra hops, header ambiguity, any bypass or missing evidence.
   No production trust settings changed. Prepared with OpenAI Codex.

## Single-proxy rehearsal (#424)

**Keep the profile off in Azure.** The #423 quota blocker remains. Microsoft's [Detect HTTPS session](https://learn.microsoft.com/en-us/azure/app-service/configure-language-dotnetcore) describes TLS termination before the Linux app and the use of X-Forwarded-For and X-Forwarded-Proto. The ASP.NET Core 10 guidance on [forwarding the scheme for Linux](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/proxy-load-balancer?view=aspnetcore-10.0) confirms there is no universal App Service proxy address or CIDR. Neither source establishes an exclusive, stable peer or the exact forwarding chain for this subscription. Do not infer trust from an inbound site address, an outbound IP list, one observed connection or a private network range.

### Candidate configuration for one verified hop

Leave `SingleProxyHost` absent for local MVC. The following environment settings describe a conditional profile for a separate host. The angle-bracket values are deliberately invalid placeholders. Never copy the loopback control from #422 or the test addresses to a live host.

```text
ASPNETCORE_ENVIRONMENT=Production
AllowedHosts=<verified-public-dns-name>
RCDS__ForwardedHeaders__RequireSingleProxy=true
RCDS__ForwardedHeaders__SingleProxyHost=<same-verified-public-dns-name>
RCDS__ForwardedHeaders__Enabled=true
RCDS__ForwardedHeaders__RequireExplicitProxyTrust=true
RCDS__ForwardedHeaders__ClearKnownNetworksAndProxies=true
RCDS__ForwardedHeaders__KnownProxies__0=<verified-immediate-peer-ip>
RCDS__ForwardedHeaders__ForwardLimit=1
RCDS__ForwardedHeaders__RequireHeaderSymmetry=true
RCDS__ForwardedHeaders__Headers__0=XForwardedFor
RCDS__ForwardedHeaders__Headers__1=XForwardedProto
RCDS__RateLimiting__Enabled=true
RCDS__RateLimiting__UseGlobalLimiter=true
RCDS__RequestLogging__IncludeRemoteIpAddress=false
RCDS__RequestLogging__IncludeQueryString=false
```

Use the bare DNS name without a port. Leave KnownNetworks empty and remove any extra array entries from all configuration sources. Keep automatic forwarding (`ASPNETCORE_FORWARDEDHEADERS_ENABLED`) unset. An earlier forwarding pass could replace the socket peer before validation. Require HTTPS Only at the platform and preserve the original Host. Do not enable forwarded host or prefix processing.

At startup, `ForwardedHeadersTrustDiagnosticsHostedService` rejects missing explicit trust outside Development with the shipped forwarding and rate limits. The candidate adds options validation and fixes the external redirect port at 443. In `PipelineExtensions`, the profile checks the transport peer first (403 on mismatch), then the authority and header shape (400 on mismatch). Accept one canonical IP literal with optional port and one lowercase http or https scheme. Reject lists, missing values and forwarded host or prefix overrides. ASP.NET Core then applies the forwarded client and scheme before request logging, error handling, HSTS, security headers and HTTPS redirection. Static files precede routing. Routed requests reach the limiter before authentication and authorization. Early rejections and static files therefore need separate traffic accounting.

### Evidence and remaining checks

`SingleProxyTests` uses TestServer with synthetic peers and an HTTP connection to MVC. Production defaults failed startup as expected. An initial redirect test returned 200 when the port decision preceded final configuration binding. Resolving it from bound options produced one 307 preserving the query, followed by 200 with HSTS, a relative reset link and the Clock 2 replay path. A test-only sign-in issued a Secure, HttpOnly host cookie. With one permit, changing the same client's source port yielded 429 with Retry-After while another client behind the same peer received 200. These tests isolate forwarding and do not establish database readiness, live TLS or Azure behavior.

Before any exposure, require separate authorization and evidence that only the intended front end can reach the app, the peer identity remains valid across restarts and the edge discards caller-supplied forwarding values before writing exactly one client and scheme. A syntactically valid forged value relayed by a trusted peer cannot be detected by this profile. Verify the actual Host, address family, header counts and formatting, HTTPS enforcement, redirects, secure links and client separation using controlled clients. Retain only sanitized outcomes. If identities rotate, headers differ, the platform inserts another forwarding pass or evidence is missing, defer and review the topology. Never relax trust to make the test pass.

Prepared with OpenAI Codex. No hosting or database changes were made in this rehearsal.

## MVC database readiness and recovery (#425)

**Defer F1 deployment.** The anonymous Laboratory controllers can compute through Shared and Core without database queries. The MVC host still registers application data access in `DataAccessServiceExtensions`. External sign-in uses `EfCoreExternalLoginAccountResolver` for durable account links. The save interceptor and pipeline use the local audit store, with completion outbox and reconciliation history in the same SQLite database. Dropping the provider, using memory or disabling audits or readiness would lose required behavior. Startup logs configuration and leaves schema upgrades to the operator.

### Offline initialization on local disk

Stop all writers. Use a private writable directory outside the publish tree on a durable local filesystem with working SQLite locks. Restrict access to the operator and app identity. Preserve existing data and key rings. For an upgrade, take a verified offline backup first and rehearse on a copy. For a **new disposable rehearsal**, run in a fresh PowerShell session from the repository root with .NET 10 and dotnet-ef 10 available.

```powershell
$state = [IO.Directory]::CreateTempSubdirectory('rcds-rehearsal-').FullName
$db = Join-Path $state 'application.db'
$env:DOTNET_ENVIRONMENT = $env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:ConnectionStrings__ApplicationDatabase = "Data Source=$db;Pooling=False"
dotnet restore --locked-mode
if ($LASTEXITCODE) { throw 'Restore failed' }
dotnet build --configuration Release --no-restore
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet ef database update --project src/RCDS.Infrastructure --startup-project src/RCDS.Web --context ApplicationDbContext --configuration Release --no-build
if ($LASTEXITCODE) { throw 'Migration failed' }
$env:ConnectionStrings__ApplicationDatabase = "Data Source=$db;Mode=ReadWrite;Pooling=False"
$env:RCDS__DataProtection__KeyRingPath = Join-Path $state 'keys'
$env:Serilog__WriteTo__1__Args__path = Join-Path $state 'logs/application-.log'
dotnet run --project src/RCDS.Web --configuration Release --no-build --no-launch-profile --urls http://127.0.0.1:5195
```

Use the same absolute path on restart. Repeat only the offline update against that file for subsequent versions, with one migrator. Never run the temporary directory step to recover an existing installation. Keep Development confined to loopback. For persistent use substitute an approved durable path and retain the key ring separately from deployment files. Keep both runtime and migration settings out of source control.

Check `/health/live` for process availability and `/health/ready` for a 200 before admitting traffic. File readiness uses a new noncreating read-write connection, checks effective access, exact migration history and mapped tables. It does not issue a test mutation, guarantee future disk space or verify every column. A 503 calls for checking the path, identity, directory permissions for journal files, free space, locks and migration version. Stop traffic on write or audit errors even if reads succeed.

On failure stop the app, preserve the failed database and any WAL, SHM and journal alongside it, and investigate incomplete audit work. Never copy just the main file from a running WAL database. Restore a consistent backup into a separate directory with compatible binaries and keys. Verify SQLite integrity, account links, audit records, outstanding completions and reconciliation state before switching paths. Reconcile changes since backup or stay offline if any are unaccounted for. Investigate abandoned migration locks only after ruling out active migrations ([EF Core SQLite limitations, Concurrent migrations protection](https://learn.microsoft.com/en-us/ef/core/providers/sqlite/limitations#concurrent-migrations-protection)).

### Evidence and storage decision

Local Windows Release rehearsal with isolated files and synthetic forwarded HTTPS under the Production configuration returned live/ready 200/503 with no database and created no file. Seven migrations produced a 139,264-byte database in WAL mode. Live/ready became 200/200. Two overlapping Laboratory requests and two readiness requests returned 200. Removing the closed file returned readiness to 503 with liveness 200. Restoring it recovered readiness without restart. Restart gave 200/200 and read-only mode gave 200/503. A second immediate writer was locked while a reader succeeded. The automated test upgrades from migration six, checks account and audit persistence after repeated update and reopening, and rejects a missing audit table. These checks cover neither sustained load nor crash recovery on Azure.

[App Service Linux FAQ, custom container SMB mount question](https://learn.microsoft.com/en-us/troubleshoot/azure/app-service/faqs-app-service-linux-new) describes a shared `/home/` option for custom containers. That example cannot certify locking on the proposed built-in Linux code host. [SQLite WAL §§1 and 2.2](https://sqlite.org/wal.html) requires same-host shared memory and rules out network filesystems. Switching journal modes alone leaves [network locking and sync risks, Channel Reliability](https://sqlite.org/useovernet.html). A single instance does not establish safe storage. Temporary local space cannot meet restart and replacement durability requirements. No supported durable local path with verified locks and recovery has been demonstrated here. No Azure resources or paid alternatives were provisioned.

Illustrative planning within the 1 GB allowance above, in decimal MB: 200 publish, 150 rolled logs (14 × 10 MiB plus margin), 100 database including 80 for audit, outbox and reconciliation, 100 WAL/SHM or journal, 200 migration and recovery staging, 50 keys and other files, 200 reserve. These are estimates, not enforced limits. Measure actual bytes including sidecars before upgrades and during load. Long readers can delay checkpoints and audit retention can exhaust space. Stop intake before any allocation is exhausted and defer if verified recovery copies or growth cannot fit. Never prune audit history to fit. Prepared with OpenAI Codex.

## SQLite storage decision (#517)

**Current scope after #528.** Use the [database-free decision](#database-free-trial-decision-517)
for the restricted trial. The following SQLite assessment and the #425 recovery procedure
remain applicable to the full application and any proposed stateful host.

**Defer the West Central US F1 trial.** Keep local MVC and its existing SQLite account and audit store.
The [regional quota](#west-central-us-eligibility-review-516) and [WSL2 rehearsal](#linux-offline-results)
cannot establish durable local storage on a replacement App Service worker. This follow-up to
[#425](#mvc-database-readiness-and-recovery-425) records a blocker for [#524](https://github.com/cdcavell/RCDS/issues/524).
No cloud resources, database settings or application behavior changed.

### Required storage contract

Sources checked 2026-12-30. Microsoft's [App Service settings, HOME and APP_SVC_RUN_FROM_COPY](https://learn.microsoft.com/en-us/azure/app-service/reference-app-settings)
describe shared storage and a local copy of application code. Neither establishes a durable local
database mount with SQLite locking and sync guarantees for built-in Linux Code. The precise filesystem
and mount options for this offer remain unknown. The paths below are design requirements only.

| Location | Contents and constraints |
| --- | --- |
| `/home/site/wwwroot` | Shared deployment content. Keep replaceable and read-only to the app. Never put private state under the web root. |
| `/home/rcds/state/application.db` | Reject this shared candidate. [SQLite WAL §§1 and 2.2](https://sqlite.org/wal.html) excludes network filesystems. One worker cannot change the backing filesystem. |
| `<durable-local>/state/application.db` | Required but no qualifying F1 path identified. One database holds migrations, external links, audit records, completion outbox, findings and remediations. Require crash-safe flushes, exclusive writer coordination and survival across recycle, redeployment and worker replacement. |
| Same directory, suffixes `-wal`, `-shm`, `-journal` | Keep WAL, shared-memory index and any rollback journal beside the database. Require reliable byte-range locks, shared memory and directory create, rename and delete rights. Never redirect sidecars to temporary space. |
| `/tmp/rcds-<run>/` | Disposable private scratch only. Verify the effective SQLite temporary directory, spill behavior and local quota before use. Assume loss on replacement. Clean only owned scratch after all users exit. |
| `<independent-private>/backup/<generation>/application.db` | Require an encrypted, access-controlled recovery copy outside the worker failure domain. No destination or price approved. Stage restores in a fresh private directory on a qualified local volume. |

Use owner-only directories and files (0700 and 0600 or verified equivalents), restricted to the service
and authorized recovery operator. Check actual identity, ownership, denied access and permissions on new
sidecars. See [SQLite temporary files §§2.1–2.3 and 5](https://sqlite.org/tempfiles.html).

### Local interruption and growth evidence

On 2026-12-30 a disposable C# process used the application services at `d2897c7` on Windows NTFS,
Release .NET 10, with pooling off, a fresh migrated database and synthetic identities. The first
standalone helper restore warned about a transitive package. Repeating with the repository's
Microsoft.Bcl.Cryptography 10.0.16 pin produced a warning-free build and the same byte counts.
For this measurement only, disable automatic checkpoints on one open test connection and save
one new external account per transaction. These are sampled file lengths, not maximum disk use.

| Sample | Database bytes | WAL bytes | SHM bytes |
| --- | ---: | ---: | ---: |
| After migration and close | 139,264 | 0 | 0 |
| First commit | 139,264 | 49,472 | 32,768 |
| 25 commits | 139,264 | 1,264,872 | 32,768 |
| After abrupt exit, before reopen | 139,264 | 1,264,872 | 32,768 |
| After recovery, one further commit and successful truncate checkpoint | 163,840 | 0 | 32,768 |
| Final close | 163,840 | 0 | 0 |

The helper saved the 25 account and 25 audit IDs, then staged another account inside an open transaction.
A second immediate writer returned SQLITE_BUSY after a one-second timeout. Its reader saw 25 accounts.
The helper terminated itself without disposal. A fresh process verified integrity and exact committed ID
sets, then committed another account, reaching 26 accounts and 26 audits. This run had an empty outbox.

A separate run staged one synthetic pending completion after the 25 commits and took an online backup
before interrupting the next transaction. The WAL reached 1,314,312 bytes. The recovered database and
backup each contained one matching outbox ID, status and idempotency key. The additional outbox save
also left one more audit record than in the first run. Delivery, power loss, disk exhaustion and Azure
worker replacement remain untested.

The [readiness tests](../tests/RCDS.Web.Tests/ApplicationDatabaseHealthCheckTests.cs) cover missing and
read-only storage, migration and missing audit schema. The online backup test opens a live WAL database,
takes a snapshot, commits a later audited account and restores into an empty directory. It checks
readiness, integrity, the original identity and the exact earlier audit IDs. The later write is outside
the recovery point. A healthy restored copy alone cannot establish continuity.

### Stop, recover and reconsider

1. Retain the #425 planning bounds within 1 GB shared plan storage. Stop intake before the database
   reaches 100 MB, journals and sidecars reach 100 MB, staging reaches 200 MB or the reserve falls below 200 MB.
   Account separately for scratch, backups, logs and keys. These are operator thresholds without automated
   enforcement. The 25-commit WAL grew by 1,215,400 bytes after the first commit. Do not extrapolate a safe lifetime.
2. Drain writes and readers. Preserve failed state and sidecars together. On a healthy source use the
   [online backup API](https://sqlite.org/backup.html) and verify the closed snapshot before rotating copies.
   Keep the last verified generation until its replacement passes restore. If space is insufficient, stay offline.
   For planned cleanup on a verified healthy database check [wal_checkpoint(TRUNCATE)](https://sqlite.org/pragma.html#pragma_wal_checkpoint)
   for busy or error and confirm zero WAL length. Never unlink live sidecars or prune audit history to reclaim space.
3. Restore to a new path with matching binaries and keys. Check integrity, migrations, identity mappings,
   audit IDs, pending completions and reconciliation against the recovery manifest. Account for every
   post-snapshot write before switching. Require healthy readiness and a controlled audited write.
   On any gap retain both generations, deny traffic and investigate. Keep readiness enabled.
4. Reject ephemeral primary storage and network WAL. A rollback journal still needs
   [reliable network locking and write ordering](https://sqlite.org/useovernet.html). A server database
   would require separate approval, provider and migration work, transaction and audit parity, backup drills
   and bounded pricing. A stateless design would need a separate decision on identity and audit obligations.
   Neither is an approved fallback.
5. Before reconsideration require documented mount guarantees, a bounded retention and recovery plan,
   and [#521](https://github.com/cdcavell/RCDS/issues/521) evidence for all charges including backups,
   transfer and taxes within USD 10 monthly, preferably zero. Reserve mount inspection, contention,
   replacement, low-space and recovery trials for a separately approved isolated service test.
   If preconditions cannot be met, remain local. Prepared with OpenAI Codex.

### Database-free trial decision (#517)

The maintainer selected database-free hosting for the anonymous MVC trial and declined
audit-table retention for that application. This supersedes the database prerequisite
for that trial only. The SQLite finding above still applies to any stateful deployment.
No SQL Server implementation, database service, migration, data copy or purge is required.
Existing local accounts, audit history, backups and retention duties stay with their original store.

Set all three values **before process startup** and restart after any change.

```text
RCDS__LaboratoryTrial=true
RCDS__DataAccess__Provider=None
RCDS__DataAccess__Auditing__Enabled=false
```

Omit database credentials and connection overrides. Leave readiness enabled. Trial startup
rejects a persistent provider or enabled auditing. The existing disabled provider skips EF,
account mapping, audit storage and the database probe. There is no database, WAL, shared memory
sidecar, outbox, database backup or migration scratch space to mount or recover in this profile.
The trial registers a dedicated `laboratory-storage` readiness check. It re-reads the three
settings on each probe. If the trial switch ceases to be true, the provider ceases to be
disabled or auditing ceases to be explicitly false, readiness reports unhealthy.
The check opens no connection and never switches providers. Liveness stays independent.
On failure withdraw traffic, restore the reviewed settings and restart. Verify the restricted
routes separately on every start. A missing switch at initial startup selects the ordinary
application and cannot be detected by a trial-only check.
Reject a missing switch before opening ingress. Never switch it off as a recovery step.

On Windows loopback, two starts of the published Release app with Production settings, a temporary PFX and synthetic forwarded HTTPS returned healthy probes, CSS and clock expectations +1/2 and −1/2. The index, login and audit probe returned empty 404 responses. Both starts logged disabled EF registration and no database file appeared. An earlier start without a trusted peer was refused. This exercise used no Azure services.

Use the #426 path restrictions and #428 restart checks. Require the disabled-provider startup
message, no database files, both clock results and an identical replay after process replacement.
Stop on unexpected writes, account access or scope drift. Roll back only to a tested database-free
package with matching settings and compatible encrypted keys, otherwise withdraw. Reintroducing
accounts or durable audit writes requires a new storage and recovery decision.

This removes the database charge from the design. Keep deployment deferred until the full
monthly cost including tax is verified below USD 10, preferably zero. Proxy trust, key custody,
bounded logs, Linux verification of this profile and service eligibility remain separate checks.
Prepared with OpenAI Codex.

## MVC trial exposure review (#426)

**Keep public exposure blocked.** The proposed exercise is the bounded RCDS-007 relational clock with synthetic inputs. Set `RCDS__LaboratoryTrial=true` only for an isolated rehearsal with the settings below. The switch restricts the app at startup. It does not provision a host or certify deployment. Verify the switch and negative routes after every restart before opening ingress. An absent switch preserves the full local application.

| Surface | Trial decision |
| --- | --- |
| LaboratoryController | Anonymous GET `/Laboratory/Rcds007` only. Local index, other specimens and alternate spellings remain outside the trial. Shared navigation still links to excluded pages, which return 404. |
| Static files | GET `/css/laboratory.css` only, including its version query. Deny favicon, landing stylesheet and any new asset by default. |
| Health | GET `/health/live` and `/health/ready` return aggregate status only. Deny combined health and audit integrity. Restrict probes to operators upstream if possible. |
| AccountController and ExternalController | Deny login, logout, access denied, external challenge and provider callbacks. No admin controller was found. Deny admin, metrics and unknown paths. |
| Index Razor Page, HomeController and ApplicationInformationController | Deny root, error diagnostics and both versioned and unversioned information APIs. |

The gate compares the parsed path before static files, redirects and authentication. Denied requests receive empty 404 responses. Declared bodies on allowed GETs receive 400. Queries over 256 characters including the question mark receive 414. This is an application bound, not an upstream byte limit. Require HTTPS, host validation, bounded headers and request lines, trusted forwarding and traffic limits at ingress. Recheck #424 before trusting client identity. Do not use Development or expose detailed exceptions. Existing routing and MVC rate limits remain downstream. Static and rejected traffic still consume resources.

The clock validates fields and rejects duplicate or out-of-range readings before evaluation. Validation can echo encoded input. Never enter secrets or personal data in URLs, browser history or reproduction records. No unsafe verbs are admitted. Global MVC antiforgery validation remains in place for local unsafe actions. Existing authentication and fallback authorization stay registered. Production auth cookies use Secure, HttpOnly and SameSite Lax. Use a dedicated origin and fresh client without credentials. The trial needs no sign-in or cookie issuance.

### Anonymous trial key lifecycle (#598)

**2026-12-31 UTC · Maintainer-approved option for the restricted trial.**
Only this profile may replace the persistent ring and its encryption
certificate with [worker-local Data Protection](https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/implementation/key-storage-ephemeral?view=aspnetcore-10.0).
This exception supersedes the ring and PFX steps below for this option
alone. HTTPS, platform certificate validation, #597 ingress requirements,
isolation, withdrawal and the [#596 operating rules](#operating-rules-for-restricted-f1-596)
remain in force. No paid key service or trial charge is authorized.

| Consumer | Restricted behavior and restart impact |
| --- | --- |
| RCDS-007 MVC | The GET form sends bounded query inputs. Both the result and validation errors render in the request. Recompute after restart. No session, TempData handoff or protected result is required. |
| Antiforgery | The global MVC filter remains. The GET form needs no token. The trial rejects POST before MVC. |
| Authentication and cookies | Cookie ticket services remain registered. Authentication is off, sign-in and callbacks are denied and the four reads need no identity. A new worker cannot decrypt an old ticket. Never restore that ticket or reissue it on failure. |
| CSS, live and ready checks | Static content and health responses need no client state. Database and auditing are disabled. No EF context, migration or audit table is needed. |
| Middleware and denials | The trial skips application request logging and telemetry export. The route guard rejects other paths and methods before authentication. Forwarding, security headers and in-process limits require no persisted Data Protection payload. Restart can reset rate counters. Keep independent quota monitoring. |

Set these values together before startup. The final line assigns an
**empty string** to override the shipped directory. Remove both
`KeyEncryptionCertificatePath` and `KeyEncryptionCertificatePassword`
from every source. Do not mount a ring or provision a PFX.

```text
RCDS__LaboratoryTrial=true
RCDS__DataAccess__Provider=None
RCDS__DataAccess__Auditing__Enabled=false
RCDS__Authentication__Enabled=false
RCDS__Authorization__RequireAuthenticatedUserByDefault=false
RCDS__DataProtection__EphemeralTrial=true
RCDS__DataProtection__KeyRingPath=
```

Every fresh provider invalidates previous payloads. Discard the worker
on failure and restart with reviewed settings. There is no key backup,
rotation file or revocation archive to restore. If a host drops the empty
override, startup must fail. Never fall back to plaintext persistence.
Reassess before adding any write, login, session or cross-worker payload.

The [worker test](../tests/RCDS.Web.Tests/Laboratory/AnonymousWorkerTests.cs)
checks the actual provider and missing EF context on two local starts,
including stale credentials, validation recovery, cookies and denied routes.
[Service tests](../tests/RCDS.Web.Tests/DataProtectionServiceExtensionsTests.cs)
check mixed settings, empty temporary storage after protection and the
existing certificate lifecycle. These local checks cannot establish F1
behavior. During a separately qualified run verify effective settings,
no key or database files, no unexpected cookies or sensitive logs, and
repeat the reads after replacement. Withdraw on drift. Keep #519 and
#573 open for the remaining platform and isolation checks under #595.

Prepared by OpenAI Codex.

### Key custody and rotation

The following instructions apply to the persistent profile. For the
[anonymous memory-only trial](#anonymous-trial-key-lifecycle-598) omit
the persistent ring and its certificate.

The warning about missing XML encryption means file persistence alone can leave key material readable. The trial requires absolute `RCDS__DataProtection__KeyRingPath` and `RCDS__DataProtection__KeyEncryptionCertificatePath` settings. Use a fresh application name and ring outside content and web roots on durable private storage. Provision a private-key PFX separately with `RCDS__DataProtection__KeyEncryptionCertificatePassword` supplied through protected configuration. Never commit, print or publish credentials. Permit the worker to read the certificate and read/write only its ring, with no public or other tenant access. Verify permissions, certificate validity, encrypted XML, backup protection and decryption after restart. Reject plaintext rings. Enabling protection does not rewrite old keys.

Preserve old keys for outstanding payloads. The current loader supplies one certificate. Before expiry, rehearse an offline cutover with protected backups. For the isolated trial drain traffic, invalidate outstanding cookies and tokens, start with a fresh certificate and ring, verify a restart and retain protected rollback material only through the approved recovery window. If continuity is required, block rotation until overlapping decryptors have been implemented and tested. See [ASP.NET Core Data Protection configuration, ProtectKeysWithCertificate and UnprotectKeysWithAnyCertificate](https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/configuration/overview?view=aspnetcore-10.0). No approved free durable secret store or rollover procedure on F1 has been verified.

### Logs and evidence

Trial mode skips the Serilog request middleware, including caller correlation IDs, and application OpenTelemetry registration including OTLP. Console and rotating file diagnostics remain. Keep Microsoft logging at Warning or higher. Do not enable sensitive EF logging, platform request capture, agents or external sinks. Use a private log path outside the publish tree. For a rehearsal set `Serilog__WriteTo__1__Args__retainedFileCountLimit=2` and `Serilog__WriteTo__1__Args__fileSizeLimitBytes=1048576` with size and daily rolling enabled. Allow 2 MiB plus rollover margin within #425. Stop on unexpected growth. Purge diagnostic files and console captures after verification within 24 hours. File count alone cannot enforce age. Verify host retention separately.

Local request logging omits query, user and remote IP by default but can include paths and correlation IDs. Mutation auditing is separate. The audit context can identify an authenticated subject or use a remote IP for an anonymous actor, alongside trace identifiers. Treat account, audit, completion, reconciliation and backup data as restricted. Keep audit requirements intact. Admit only synthetic reads and stop on unexpected writes. Require an approved retention and disposal decision before collecting real records.

Windows Release rehearsal on loopback with Production configuration, simulated forwarding and a disposable certificate found no runtime keys, database or logs in the publish output. Two launches used one encrypted ring without the XML warning. Live returned 200 Healthy and missing storage returned 503 Unhealthy. A denied path returned an empty 404. Console and file captures omitted synthetic path, query, cookie, correlation and forwarded IP markers. This sample and exporter review cannot rule out platform logs, injected agents or every exception path. Verify those controls and the unresolved storage and proxy requirements before exposure. No Azure changes. Prepared with OpenAI Codex.

## Restricted trial security review (#519)

**Defer upload and admission.** This 2026-12-30 review applies to the
[database-free profile](#database-free-trial-decision-517) and the
[one-hop boundary](#linux-f1-ingress-decision-518). No Azure endpoint was probed.
Carry the open controls below to [#524](https://github.com/cdcavell/RCDS/issues/524).

### Access before delivery

The [App Service limits, Access restrictions row](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/azure-subscription-service-limits#app-service-limits)
list 512 rules per app on Free. The [unmatched rule and advanced tools site](https://learn.microsoft.com/en-us/azure/app-service/overview-access-restrictions)
support separate default actions. Explicit deny on both sites is the documented design.
Effective enforcement on the selected subscription, SKU and region remains unverified.

1. In a separately authorized isolated exercise, before uploading code or secrets, the subscription
   owner must read back both rule sets, unmatched actions, inheritance, alternate endpoints and
   role assignments. Deny unmatched requests on both sites. Keep SCM independent. Disable basic
   publishing credentials and FTP. Stop if any control is unavailable.
2. Admit only the approved operator source to the app and only the temporary deployment source
   to SCM. Use named, time-limited identities scoped to the app. Separate read-only inspection,
   publishing and access administration. Give the worker no Azure management rights.
   From an excluded source require platform denial on both hosts. From the approved source
   verify the empty app and require authenticated, authorized SCM access. A login prompt from
   an excluded source or an MVC 404 cannot demonstrate platform denial.
3. Withdraw SCM access immediately after delivery. Verify the route table below before any
   wider admission and after replacement. On drift, remove allows on both sites, disable public
   access, stop the worker, revoke publishing access and recheck all paths from outside.
   Keep management recovery independent of SCM. Preserve sanitized evidence and escalate
   any surviving access. Never open a path to diagnose failed isolation.

| Threat and surface | Control and local evidence | Residual risk and owner |
| --- | --- | --- |
| Anonymous input or cookies | GET only on /Laboratory/Rcds007 and /css/laboratory.css. Trial tests require no Set-Cookie. Separate proxy tests check Secure and HttpOnly on the normal cookie path. | Application maintainer must check actual TLS, cookies and exclusive forwarding. |
| Operator information leakage | Restrict /health/live and /health/ready upstream to operators. These are anonymous aggregate GETs at MVC. Deny combined health and audit integrity. | Network owner must verify path isolation. Site-wide source rules alone cannot separate probes. Keep the entire app operator-only otherwise. |
| Administrative access | Deny account, sign-in, callbacks, admin, APIs, errors and key/log paths. Application tests include deployment-like paths and DebugConsole. | Subscription owner must verify real SCM, deployment APIs, console and log stream separately. MVC never guards the SCM host. |
| Key theft or replacement | Separate private ring, PFX and password. Verify encrypted XML and restore as below. | Security owner must verify persistent storage, write isolation, access records and loss response on replacement. |
| Disclosure through logs or exports | Suppress request logging and application telemetry in trial mode. Keep synthetic data only. | Operations owner must verify platform capture, destinations, volume and deletion. Billing owner must bound all dependencies in #521. |
| Broken audit history | No EF registration or account mutations in trial mode. Preserve existing SQLite records and backups offline. | Data owner must reconcile the original account and audit history before any stateful use. No hosted audit continuity is claimed. |

### Key recovery evidence

Use private absolute paths outside content, for example separate protected mounts at
`/private/rcds/ring` and `/private/rcds/cert/trial.pfx`. These are requirements, not provisioned
paths. Require worker-only ring access (0700 directory, 0600 files or equivalent), a read-only
PFX and separately controlled password. Before traffic inspect every key for encryption, reject
unknown or plaintext material and verify a synthetic canary. Back up the ring with revocations
and application name after each change, separately from protected certificate recovery material.
Restrict restore rights to the recovery operator. Test recovery offline before switching.

The [key lifecycle test](../tests/RCDS.Web.Tests/DataProtectionServiceExtensionsTests.cs)
used a disposable certificate and synthetic subject. Fresh providers recovered the original
payload after restart and a new Data Protection key under the same certificate. Both XML keys
were encrypted. An empty replacement ring failed to decrypt the new payload. Restoring the
isolated directory recovered it. After revoking the old key and reopening, only the new
payload succeeded. This tests directory recovery, not independent media or PFX rollover.

On loss, deny access and quarantine replacement files. Restore a consistent ring, revocations
and matching certificate into a clean location. Never undo revocation by restoring a stale copy.
On compromise revoke affected keys, invalidate sessions, restart all workers and verify rejection
before resuming. [Key management, expiration and revocation](https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/implementation/key-management?view=aspnetcore-10.0)
describes delayed cache refresh. The single-certificate limitation above remains. Stop if old
payloads require overlapping PFX access. Readiness does not detect ring loss.

### Diagnostic retention evidence

Two local Windows Production starts with synthetic forwarding, an isolated ring and a private
log directory used a 512-byte test threshold and two-file retention. The surviving files were
610 and 723 bytes. Reserve space beyond the rolling threshold. Neither retained file nor
either console capture contained the synthetic path, query, cookie, correlation marker or client
address. This sample excludes discarded files and does not establish exception redaction.
Both health probes and clock fixtures passed. Login and audit integrity returned empty 404s.

Keep private diagnostics outside the package and ring, for example at `/private/rcds/logs`.
Apply the #426 two-file, 1 MiB rolling settings and verify purge within 24 hours. Inventory
[App Service diagnostics, deployment logs and log streaming](https://learn.microsoft.com/en-us/azure/app-service/troubleshoot-diagnostic-logs)
including console, container logs, `/home/LogFiles`, deployment history and downloaded archives.
Deployment logging is automatic. Verify actual quotas, retention days, access and purge
separately. Exclude request traces, dumps, injected agents, Insights, OTLP, diagnostic exports
to storage, workspaces or event hubs and unreviewed sinks. The
[Azure Activity Log](https://learn.microsoft.com/en-us/azure/azure-monitor/essentials/activity-log)
retains control-plane events for 90 days by default. The local purge rule cannot shorten that.
Check existing exports and downstream copies independently.

No incremental database service is planned. Certificate issuance, renewal, secret custody,
storage, backups, recovery transfer, logs and taxes remain unpriced. Prefer zero and require
a verified all-in bound of at most USD 8 monthly including taxes after the approved reserve. Prepared with OpenAI Codex.

### Access and certificate recovery recheck after #567

**2026-12-31 · Keep the trial closed.** The approved West Central US Linux
F1 listing and the local TLS exercise do not establish management isolation.
This review uses synthetic local material only. No Azure request, policy
change, certificate purchase or deployment was made for this exercise.

#### Initial denial and withdrawal

The [Microsoft.Web/sites schema, SiteProperties and SiteConfig](https://learn.microsoft.com/en-us/azure/templates/microsoft.web/sites)
exposes these controls together on the site resource. Use the following
as a review checklist for the proposed initial state and the emergency
denial state. A property supported by the schema still requires evidence
of enforcement on this SKU from the first instant of allocation.

| Property under the site's properties | Required closed state |
| --- | --- |
| `publicNetworkAccess` | Explicit `Disabled`. Reject omission or conflicting configuration. No private endpoints or alternative ingress. |
| `httpsOnly` and `siteConfig.ftpsState` | `true` and `Disabled`. Separately require both FTP and SCM basic publishing credentials disabled. |
| `siteConfig.ipSecurityRestrictionsDefaultAction` | `Deny` with no app allow rules. |
| `siteConfig.scmIpSecurityRestrictionsUseMain` | `false`. Never inherit a temporary application exception. |
| `siteConfig.scmIpSecurityRestrictionsDefaultAction` | `Deny` with no SCM allow rules. |

The [access restriction evaluation order, unmatched rule and advanced tools site](https://learn.microsoft.com/en-us/azure/app-service/overview-access-restrictions)
matter during transitions. An empty list alone can allow traffic. The
public access switch gates the default endpoint before individual rules.
If the initial controls require a second operation that leaves either
surface open, reject the offer. The subscription owner must establish
an independent management path for denial, grant revocation and removal
before authorizing any allocation.

If separately authorized, read back both sets of rules and test denial
before any upload. To admit a deployment source, stage only its narrow
SCM rule behind the closed switch. Enabling public access on Linux
restarts the app. Repeat both negative checks after the transition and
verify the temporary publisher identity separately. Keep app traffic
denied throughout delivery. Close the switch and revoke the SCM grant
and exception before considering operator-only app admission. Recheck
both hosts after every restart and withdrawal. A failed transition
triggers the [withdrawal procedure](#operator-only-withdrawal-rehearsal-523).
If those transitions and verification cannot fit the existing window,
remain local.

**Audit gap.** Microsoft's [IP security audit log description](https://learn.microsoft.com/en-us/azure/app-service/overview-access-restrictions)
excludes the unmatched rule. Absence of events cannot prove rejection.
The security owner must correlate timestamped excluded-source outcomes
for both hosts with configuration readback and management events. Record
only the test role, surface, expected and actual disposition and UTC time.
Account for [automatic deployment logs](https://learn.microsoft.com/en-us/azure/app-service/troubleshoot-diagnostic-logs)
and [90-day Activity Log retention](https://learn.microsoft.com/en-us/azure/azure-monitor/essentials/activity-log)
separately from local diagnostic retention. No new export is approved.

#### F1 isolation and custody qualification (#573)

**2026-12-31 · Block allocation and delivery.** This [#519](https://github.com/cdcavell/RCDS/issues/519)
follow-up for #570 covers one database-free Linux Code F1 app in West
Central US. It does not clear the [proxy decision](#trusted-path-qualification-572).
No Azure configuration, access grant, upload or network probe was made.

| Before allocation | Evidence and decision |
| --- | --- |
| Initial network state | **Design only.** Require the [initial denial settings](#initial-denial-and-withdrawal) in the first site request. Explicitly disable public networking and FTP, require HTTPS Only, deny unmatched app and SCM traffic independently with no allows or SCM inheritance. Exclude private endpoints and alternate routes. |
| Publishing credentials | **Documented default.** Microsoft [disables basic authentication for new apps by default](https://learn.microsoft.com/en-us/azure/app-service/deploy-configure-credentials#basic-authentication-requirement). The [2025-03-01 child schema](https://learn.microsoft.com/en-us/azure/templates/microsoft.web/sites/basicpublishingcredentialspolicies) defines separate ftp and scm children. Require `properties.allow=false` for each. [Deployment authentication controls](https://learn.microsoft.com/en-us/azure/app-service/configure-basic-auth-disable) distinguish both flags. Disabling the FTP listener alone cannot attest to either. |
| Operation gap | **Blocked.** A site can exist before child operations finish. One template and subsequent readbacks cannot prove the intermediate state. Require provider evidence that both policies start disabled and the site controls apply before either endpoint can serve, including on partial failure. Reject a sequence dependent on later correction. Do not allocate to discover defaults. |
| Independent withdrawal | **Unknown.** [#571](#regional-qualification-before-allocation-571) established inherited Owner coverage for one operator. Identify a separate cleanup principal and verify effective rights, locks and denies for site configuration, publisher grant removal, stop and site and plan deletion. Require a management session independent of the worker, SCM, publisher and its credentials. Rehearse the loss of publisher access under #523 before approval. |

**Conditional delivery sequence.** Only after the above evidence and a
separate written decision, use the following checks within the existing
30-minute limit. Start the clock at the first creation request.

1. While closed, compare actual site properties, both policy children and
   effective grants with the approved record. Require excluded-source
   platform denial on both hosts. A login page, application denial or
   missing audit event is insufficient. Stop before uploading on any gap.
2. With public access still disabled, stage a single SCM source address
   for a named publisher, distinct from the operator. Require a site-scoped,
   time-limited grant for [Entra ZIP delivery](https://learn.microsoft.com/en-us/azure/app-service/deploy-zip)
   expiring by minute 20. Verify expiry enforcement in advance. Do not
   rely on token expiry alone. Keep app rules empty with default deny.
   Only open the network switch behind verified rules. After the Linux
   restart, verify both external denials and publisher-only SCM access
   before sending the pinned #522 ZIP. Never include credentials or keys.
3. Immediately close the switch, remove the SCM exception and revoke the
   grant. Confirm effective removal and denial even with the previous
   publisher session. Verify both surfaces again after restart. Only then
   consider a distinct operator-only app rule with SCM denied throughout.
   Never overlap the two exceptions. Retain UTC outcomes and roles only.
4. On drift, missing evidence, unexpected access or charge, invoke
   [withdrawal](#operator-only-withdrawal-rehearsal-523) immediately through
   the independent session. Begin by minute 20 regardless. Verify removal
   by minute 30 or escalate and continue tracking residual access and cost.

**Certificate custody.** The platform's default HTTPS certificate serves
the front end. The [trial loader](../src/RCDS.Web/Extensions/DataProtectionServiceExtensions.cs)
requires absolute ring and private certificate paths. Microsoft's
[certificate access guidance, prerequisites and file loading](https://learn.microsoft.com/en-us/azure/app-service/configure-ssl-certificate-in-code)
requires Basic or higher for App Service certificate integration. **Fail
that delivery option on F1.** File loading remains possible in principle.
Repository or package inclusion violates secret separation and FTPS is
disabled. No approved private file delivery and persistence path was
established. Never substitute plaintext keys or enable a higher tier.

The security owner must name separate certificate and password custodians.
Limit the worker to read-only PFX access and a private writable ring outside
the package, isolated from publisher and log readers. The recovery operator
must verify durable permissions after replacement, restore a current
encrypted backup with revocations and validate canaries before admission.
All ten local Data Protection tests passed again, including [cutover and
recovery](#offline-certificate-replacement-and-recovery). They exercise
fresh local providers. Independent media, Azure access separation and
replacement survival remain unknown. On compromise deny traffic, revoke
affected keys, replace the certificate and ring, restart and check retired
payload rejection. At teardown revoke access, destroy trial secrets and
backup copies under the approved retention schedule and verify disposal.

| Evidence inventory | Required owner checks before approval and after withdrawal |
| --- | --- |
| MVC and application logs | Application owner verifies disabled data access and auditing, no retained audit tables and no database backup. Repeat the [redaction sample](#diagnostic-retention-evidence) including errors. Restrict files to worker and authorized operations, two rolling files at 1 MiB each with overshoot allowance. Verify deletion within 24 hours. |
| SCM deployment history and archives | [Deployment logging is automatic](https://learn.microsoft.com/en-us/azure/app-service/troubleshoot-diagnostic-logs). Operations must establish who can read, download or delete each copy, retention and deletion after removal. Keep secrets out of commands and output. Reject unknown purge behavior. |
| Platform output | Inventory console, container, log stream, filesystem and IP security events. Verify readers, retention and deletion for each. Check synthetic markers for paths, queries, client addresses, cookies, headers and secrets. Exclude dumps, request traces, telemetry agents and exports. Missing events cannot prove isolation. |
| Management events | The [Activity Log](https://learn.microsoft.com/en-us/azure/azure-monitor/essentials/activity-log) retains events for 90 days before deletion. Security must approve this residual retention, verify reader scope and exclude downstream copies. Removing the site does not fulfill this check. |

Keep raw evidence private. Unverified controls, extra paid dependencies
or inability to meet the $0 trial requirement and $8 monthly subscription
ceiling including taxes and fees keep the trial blocked. Preserve the $2
reserve. Prepared by OpenAI Codex.

#### Isolation and key custody after approval (#573)

**2026-12-31 · [#519](https://github.com/cdcavell/RCDS/issues/519) remains open.**
The [deployment approval](#continuing-hosting-decision-578) accepts uncertainty
around the USD 8 monthly target including taxes and fees. Preserve the separate
USD 2 reserve and zero incremental trial cost. No provision, grant, upload
or probe was performed. The following checks supplement the
[earlier evidence inventory](#f1-isolation-and-custody-qualification-573).

| Boundary | Finding and required evidence |
| --- | --- |
| First site operation | **Unknown.** The [deployment credentials guide](https://learn.microsoft.com/en-us/azure/app-service/deploy-configure-credentials#basic-authentication-requirement) distinguishes a disabled authentication method from the existence of app credentials. Require a provider guarantee covering the interval before the FTP and SCM child policies complete, including failed writes. Public networking and FTP must start disabled, HTTPS Only enabled, and both rule sets independently deny by default without exceptions. Later snapshots cannot establish this ordering. |
| Publisher | **Reject Website Contributor for delivery.** Its [Actions table](https://learn.microsoft.com/en-us/azure/role-based-access-control/built-in-roles/web-and-mobile#website-contributor) includes `Microsoft.Web/sites/*`. Site scope alone still permits management of the target. Require a reviewed temporary Entra publishing grant without rule changes, credential retrieval, role management or deletion rights. Check inherited rights as well. No such grant or enforced expiry was verified. |
| Withdrawal | **Unknown.** Before allocation the independent operator must demonstrate an authenticated management path with the publisher unavailable. Check both rule sets, network disable, grant revocation, worker stop and deletion of site and plan separately. Record effective rights and blocking conditions privately under [#577](#withdrawal-review-577). A site grant alone cannot establish plan removal rights. |
| Key custody | **Fail integrated certificate upload.** The [certificate prerequisites](https://learn.microsoft.com/en-us/azure/app-service/configure-ssl-certificate#prerequisites) exclude Free. **Unknown** for a separate protected file path. Require custodian evidence that the publisher cannot replace code to extract secrets. Filesystem permissions alone cannot isolate a secret from code running as its authorized reader. Reject any separately billed dependency. |

**Trial startup correction.** The [loader](../src/RCDS.Web/Extensions/DataProtectionServiceExtensions.cs)
previously accepted both expired and future-dated private certificates.
[Two regression cases](../tests/RCDS.Web.Tests/DataProtectionServiceExtensionsTests.cs)
reproduced this locally. Trial registration now checks the UTC validity
window before use, disposes a rejected certificate and reports neither
path nor password. This check runs at startup only. It does not establish
chain trust, revocation status or renewal during operation. The certificate
custodian must schedule replacement before expiry and the recovery operator
must repeat the [cutover checks](#offline-certificate-replacement-and-recovery)
after worker replacement with current revocations and independent backups.

**Conditional readbacks.** Only after the prerequisites above, follow the
temporary delivery sequence in the earlier review. Linux network changes
[restart the app](https://learn.microsoft.com/en-us/azure/app-service/overview-access-restrictions#app-access).
At every transition verify the effective app and SCM defaults and exceptions
again after restart. End publisher access by minute 20 at the latest.
Require denial with the previous session before operator admission.
Check the database-free profile and absence of audit tables. Account for
[automatic deployment logs](https://learn.microsoft.com/en-us/azure/app-service/troubleshoot-diagnostic-logs#overview-of-logging-types)
even when app logging is off. Reconcile each log class above with its
reader list, redacted sample, retention and verified disposal or approved
residual retention. Withdraw immediately on drift, evidence loss or
unexpected access. Keep raw evidence private.

Prepared by OpenAI Codex.

#### Offline certificate replacement and recovery

[DataProtectionServiceExtensionsTests](../tests/RCDS.Web.Tests/DataProtectionServiceExtensionsTests.cs)
now exercises the discontinuous cutover described in #426. With the
application name and purpose held fixed, fresh providers use a second
disposable PFX and a fresh ring. The retired payload must fail. A new
canary must survive restart. After revoking its key, generate a current
canary and copy the complete XML set, including revocations. Restore
into a different directory with a separately copied replacement PFX.
The old PFX against the replacement ring must fail to read the current
canary. The restored provider must accept only the current payload and
reject both retired and revoked payloads. All these checks passed in the
Windows Release suite (2,127 passed, zero skipped). The ten Data Protection
tests also passed in a separate run.

Use this procedure only where explicit invalidation is acceptable.
Never restore a stale ring to recover a revoked session. The test uses
one temporary filesystem and cannot verify independent backup media,
production secret custody or continuity across overlapping certificates.
No change to the single-certificate loader is implied.

**Remaining evidence.** The security owner must establish atomic denial,
scoped access and reliable withdrawal. The recovery operator must verify
private durable paths, independent certificate and password custody,
backup freshness and restoration after worker replacement. Operations
must verify redaction, retention, access and purge at every platform sink.
The subscription owner must bound all costs including recovery and tax
within $8 monthly with $2 reserved and retain the any-charge stop.
These remain prerequisites under [#524](#hosting-reconsideration-524).
Prepared by OpenAI Codex.

## Offline publication rehearsal (#427)

The [Linux follow-up](#linux-offline-results) supplies the local execution evidence missing from the original Windows assessment below. The [hosting decision](#f1-readiness-decision-429) remains deferred.

### Original Windows assessment

**Defer the Linux F1 trial.** The available Windows x64 workstation had no installed WSL distribution or usable Docker, Podman or local Linux VM runner. The following Windows control establishes a comparison point for Linux. Linux execution, permissions, case-sensitive behavior and service capacity remain unverified. No public traffic, provisioning, paid fallback or deployment was used.

### Artifact and reproduction

Source `404aa864c7b576518ef558e84112ab772ccb4db6` (#434), SDK 10.0.405, local .NET and ASP.NET Core 10.0.16. Use a fresh output directory outside the checkout. The portable framework-dependent output targets both shared frameworks at 10.0.0 and includes the Linux x64 native SQLite library. Start with `dotnet RCDS.Web.dll` from the output directory.

```powershell
$out = [IO.Directory]::CreateTempSubdirectory('rcds-publish-').FullName
dotnet restore --locked-mode -v:q &&
    dotnet build -c Release --no-restore -warnaserror -v:q &&
    dotnet publish src/RCDS.Web -c Release --no-build --self-contained false -p:UseAppHost=false -o $out -v:q &&
    dotnet test --solution RCDS.slnx -c Release --no-build
```

The build passed with 2,097 tests and no skips. The publish contained 138 files totaling 143,343,897 bytes. SHA-256 of `RCDS.Web.dll` was `8b09b9a3125d5aa18f45fe7be84348d8de706a481daca1b236042cfd8c719ce8`. SHA-256 of the UTF-8 inventory was `f10e0951e17a25763b5b0b9625aa96cfb5c112ac7fe3caec7dae9cf44bf617de` (sort relative paths ordinally, use forward slashes, write lowercase file SHA-256, two spaces, path and LF per file). All names were distinct after lowercasing. The DLL lacked the read-only attribute and a lowercase lookup succeeded. This can hide casing mistakes.

Use disposable state separate from the output. Apply the seven migrations as in #425, then use ReadWrite mode without pooling, a dedicated log directory, an encrypted ring and a temporary test certificate as in #426. Start three consecutive Production processes sharing this state. For #424's single-proxy profile use only loopback as the trusted peer, clear inherited trust, require symmetry and set both allowed and single-proxy host to `lab.example`. A separate local HTTP proxy bound to IPv4 loopback opened a fresh backend connection per GET, set that Host and replaced forwarding headers with HTTPS and one fixed documentation address. TLS and App Service were absent. Never use this synthetic trust configuration on a public listener.

### Bounded workload and results

For each process time launch through the first complete #422 clock 1 target response, polling TCP readiness every 25 ms. Repeat that GET ten times serially through the proxy, then request live and ready. On the unrestricted local control also GET the 31 #422 routes once each. In each restricted process request the excluded Laboratory index once. In all three runs compare both #422 clock targets against the corresponding shared fixture record lines, then replay each decoded Request URL and compare the complete reproduction text. All 31 routes returned 200 and both signs and replays matched. The remaining fixture coverage comes from the automated suite.

In trial mode Chromium loaded the invalid -17 reading, retained it without a reproduction record, and followed the focused error link with Enter. Focus reached the reading field. Selecting its contents, typing 1 and pressing Enter restored the record. After five quiet seconds the operator harness stopped the process and started another. This simulates recycling only. On restart both health checks passed. Moving the closed database aside produced readiness 503 while liveness stayed 200. Restoring it recovered readiness without restarting. One key file remained across launches.

| Windows process | GETs | Cold ms | Warm min / median / max ms | CPU seconds | Peak working set bytes | Response body bytes | Cumulative state bytes (logs) |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Full MVC | 48 | 1994 | 4.39 / 9.55 / 28.38 | 4.234 | 155992064 | 690011 | 161492 (16273) |
| Trial including browser | 22 | 1935 | 4.44 / 4.82 / 24.39 | 4.531 | 119967744 | 278152 | 162549 (17330) |
| Trial restart | 21 | 1948 | 4.63 / 5.25 / 34.08 | 3.078 | 116948992 | 230516 | 164014 (18795) |

The only non-200 responses were two expected empty 404s and the induced 503. CPU is worker user plus system time sampled before termination. Peak memory excludes the proxy, browser and platform. State includes database, key material, test certificate and logs at sample time. Temporary journals and recovery copies can increase the peak. Bytes count backend bodies once, excluding headers, TLS and platform accounting.

Against #423 using decimal MB, the 91 responses totaled 1,198,679 bytes (about 0.73% of 165 MB). The workers used about 11.84 CPU seconds combined (6.6% of 180 seconds if grouped in five minutes and 0.33% of 3,600 daily). Peak working set was about 15.2% of 1,024 MB. Publish plus final state used about 14.4% of 1 GB. These ratios leave nominal room in this small sample only. They cannot establish daily traffic limits, sustained memory, log growth or F1 throughput.

### Outstanding gates

1. Repeat on isolated Linux x64 with the matching shared frameworks. Verify the inventory, actual loaded runtime, native dependencies and exact asset casing. Run as an unprivileged identity with read-only content and private writable state. Record ownership and modes, exercise denied writes and restore, and repeat the same parity and resource measurements. Stop on differences.
2. Retain the #423–#426 blockers. Only a separately approved service test could verify regional free capacity, real forwarding and TLS, durable locks, key custody, platform logging and metering, and first-request recovery after a genuine 20-minute idle unload without probes. Do not extrapolate a zero-cost deployment from the workstation.

Prepared with OpenAI Codex.

### Linux offline results

The maintainer ran `Test-RCDS-Linux.sh` on Ubuntu x64 under WSL2 at 2026-12-29 11:59:20 UTC.
The sanitized report records a clean checkout of [003cfaa](https://github.com/cdcavell/RCDS/commit/003cfaa08fb52d168c721269ae7153305a7c58f1).
This confirms local Linux execution for that revision only. Later MVC views, tests and dependency locks changed by
[`a96ce54`](https://github.com/cdcavell/RCDS/compare/003cfaa...a96ce54). Repeat the rehearsal on the proposed deployment revision before reconsideration.

**Build and artifact.** SDK 10.0.405, .NET and ASP.NET Core 10.0.16, EF tools 10.0.16.
Locked restore, Release build with warnings as errors, framework-dependent publish and site build passed.
All 2,098 .NET tests passed with zero skips, and 185 site tests passed. An earlier default-watcher run at
`2a22f71` failed 136 Web tests with file-watcher exhaustion. The harness used
`DOTNET_USE_POLLING_FILE_WATCHER=1` for tests only. The original limit remains unresolved.

The case-sensitive publish contained 138 files (143,341,782 bytes). The publish directory and DLL were read-only
(`0500` and `0400`). Writable state used `0700` and the database used `0600`. SQLite passed integrity checks in WAL mode with seven migrations.

| Artifact | SHA-256 from the report |
| --- | --- |
| Publish tree | `351ff4240c3904ba74843967ad1e748b91c01f79f2a523246f3f7c64e459e2c2` |
| RCDS.Web.dll | `e656979ffb1f2b91e3948c642142d0f7cfcc8fff25405f85c78cfb197be4db97` |
| Offline package | `cf1a7169df57a9f3f236b287812127d35ab48c164de2a8886cc4c145ca8de4d6` |

**Parity and recovery.** A loopback HTTP proxy simulated HTTPS forwarding. The full run exercised all 31 MVC routes.
Each launch passed liveness, readiness and exact replay for both RCDS-007 clock signs. Published HTTP replay sampled
two shared fixtures out of 71. Chromium verified invalid input, linked focus and keyboard recovery.
After five quiet seconds the harness recycled the process. It exercised dependency loss and restoration,
confirmed that damaged runtime configuration prevented startup and restored the clean package.
Database and encrypted key-ring hashes stayed stable across runs. This does not establish key recovery.

Each cold measurement runs from launch through the first target response. Each warm sample comprises ten serial GETs.

| Run | GETs | Expected errors | Cold ms | Warm min / median / max ms | Worker CPU s |
| --- | ---: | --- | ---: | --- | ---: |
| Full | 48 | None | 1025.9 | 3.69 / 4.36 / 12.94 | 2.40 |
| Trial | 22 | 404 | 932.7 | 3.26 / 3.84 / 16.06 | 1.88 |
| Restart | 21 | 404, 503 | 891.8 | 3.24 / 3.95 / 16.07 | 1.61 |
| Rollback | 18 | 404 | 5782.4 | 6.56 / 6.79 / 34.34 | 7.52 |

Rollback succeeded but took 5.78 seconds cold, compared with 1.18 seconds in the earlier run at `2a22f71`.
The cause is unknown. Retain this observation for repeat testing.

**Offline comparison with [#423](https://github.com/cdcavell/RCDS/issues/423).** Across 109 GETs the harness grouped all sampled worker CPU into one five-minute window.
The daily comparison uses the same sample without extrapolation. Response bodies exclude protocol overhead.
Storage includes 19,788 final log bytes and excludes staging and backups.

| Measure | Observed | Reference | Nominal remaining |
| --- | ---: | ---: | ---: |
| Five-minute CPU seconds | 13.410 | 180 | 92.55% |
| Daily CPU seconds | 13.410 | 3,600 | 99.63% |
| Backend body bytes | 1,461,856 | 165,000,000 | 99.11% |
| Peak worker RSS bytes | 193,232,896 | 1,024,000,000 | 81.13% |
| Deployment and state bytes | 143,507,070 | 1,000,000,000 | 85.65% |

Azure capacity, zero-cost eligibility, trusted ingress, TLS, platform idle eviction, storage durability,
key custody and recovery remain unverified. No deployment occurred. The historical #429 assessment below
predates this run. The maintainer's request for corrective work still stands. Harness and summary prepared with OpenAI Codex.

### Watcher and rollback follow-up (#520)

**Watcher failure reproduced and mitigated on WSL2.** Preserve the 136 default-watcher Web failures and the
5.78 s versus 1.18 s cold observations above. The observations involve different runs.
Neither a persistent leak nor an extraction delay follows from them. The Windows review
host lacked WSL. The maintainer supplied a secondary-laptop report and four test logs.
No system limits or production watcher settings changed.

#### Secondary laptop baseline, 2026-12-30

Clean `8d822fe6ef2588d8862b3963196fe43ca7ce600b`, SDK 10.0.405, kernel
`6.18.58.1-microsoft-standard-WSL2`, eight CPUs in affinity, default runner parallelism.
Soft/hard open files 10,240/1,048,576. Inotify limits were 128 instances, 524,288 watches
and 16,384 queued events. The harness exited unsuccessfully after recording both experiments.

| Sequence | Passed / 2,124 | Failed | Peak group descriptors | Peak inotify references |
| --- | ---: | ---: | ---: | ---: |
| Default 1 | 1,867 | 257 | 889 | 120 |
| Polling 2 | 2,124 | 0 | 815 | 0 |
| Polling 3 | 2,124 | 0 | 817 | 0 |
| Default 4 | 1,867 | 257 | 885 | 120 |

No skips. All 257 failures in each default run included the inotify diagnostic.
Stacks implicated JSON configuration during host construction and Razor file versioning.
Each group peaked at one Web command line and returned to zero on all three measures.
User totals returned to 1,131 descriptors with zero inotify references and Web processes.
The comparison supports within-process watcher pressure. It cannot attribute ownership
to a specific provider or exclude transient peaks between samples.

The test factory now releases tracked physical providers after host shutdown. A separate
nonparallel test warms one host and renders through eight fresh factories. On Linux it
allows at most one extra inotify descriptor after disposal. The comparison below uses
the same four-run sequence on the changed commit. Polling remains a diagnostic control.

| Metric, minimum / median / maximum | Normal | Restored |
| --- | --- | --- |
| Extraction ms | N/A | 775.548 / 798.615 / 857.511 |
| Cold ms | 873.297 / 875.983 / 923.398 | 868.704 / 897.148 / 898.153 |
| Warm median ms | 2.069 / 2.150 / 2.206 | 2.061 / 2.093 / 2.229 |
| Worker CPU seconds | 0.94 / 0.95 / 0.96 | 0.93 / 0.94 / 0.95 |
| Peak KiB | 133644 / 134064 / 134172 | 133732 / 134052 / 134184 |
| One-minute load | 2.000 / 2.087 / 2.285 | 1.920 / 2.087 / 2.182 |

All ten launches completed without a request or integrity failure. Neither group exceeded
twice its median. Restored median startup was 21.165 ms higher with overlapping ranges.
The earlier delay did not recur. Five pairs cannot exclude rare contention or isolate its
cause. The encrypted ring stayed unchanged and the separate SQLite fixture passed integrity
with seven migrations. This is local evidence only.

- ZIP SHA-256 `035ac5e0fc76f0f4d836a5f1c92b547678fd6c2bbea9d460709cfc0dcb018a18`
- DLL SHA-256 `6cf332f38a4d1e62bcdc5c090a4a8eba1e77414f780827fd5aef60f984fe640d`

#### Secondary laptop verification, 2026-12-30

The maintainer supplied a second report and all four test logs for clean
`4fe57243b6e13a79d079b8fbc530a49012f88daf`. SDK, kernel, affinity, limits and runner
defaults matched the baseline. The build recorded zero warnings and errors. All four
runs passed 2,125 tests each, including the new host lifetime regression, with no skips.

| Run | Seconds | Peak group descriptors | Peak inotify references |
| --- | ---: | ---: | ---: |
| Default 1 | 57.950 | 825 | 34 |
| Polling 2 | 52.134 | 819 | 0 |
| Polling 3 | 54.016 | 819 | 0 |
| Default 4 | 55.466 | 821 | 34 |

Each group peaked at one Web command line and returned to zero on all three measures.
User totals were 1,141 descriptors and zero watcher references and Web processes before
and after each run. Default sampled peaks fell from 120 to 34. Keep the test factory
cleanup and use default watchers. This comparison cannot isolate which provider accounted
for each reference or guarantee the same headroom under different parallelism.

| Five launches each, minimum / median / maximum | Normal | Restored |
| --- | --- | --- |
| Extraction ms | N/A | 747.026 / 801.127 / 932.184 |
| Cold ms | 871.522 / 897.139 / 1089.816 | 876.312 / 970.184 / 989.436 |
| Warm median ms | 2.090 / 2.282 / 2.817 | 2.086 / 2.318 / 2.591 |
| Worker CPU seconds | 0.94 / 0.96 / 1.20 | 0.97 / 1.02 / 1.06 |
| Peak KiB | 133816 / 133968 / 133976 | 133780 / 134100 / 134280 |
| One-minute load | 2.221 / 2.356 / 2.387 | 2.221 / 2.327 / 2.387 |

All ten launches passed. Restored median startup was 73.045 ms higher excluding extraction.
Ranges overlapped and no cold sample exceeded twice its mode median. The earlier 5.78 s
delay remains unexplained and did not recur. Keep extraction separate in future timings.
The seven-migration SQLite fixture passed integrity and the encrypted ring stayed unchanged.
Carry uncertainty about real worker replacement and idle startup to #524.

- ZIP SHA-256 `2631b288b807d006b5a550ea3da29ae8c09e916ab425c06393531e97fd6e3de4`
- DLL SHA-256 `ba2943e8d2f0b1731afb4b98759a3533266171eb0722f0b54a380bea9d71d6e1`

#### Reproduce the comparison

Run [linux-520.py](../eng/laboratory/linux-520.py) as a regular Ubuntu user with Python
3.11+, Git, OpenSSL, the #427 .NET SDK and dotnet-ef under the user profile. Use a trusted
local clone containing the reviewed SHA. Allow space for six publish trees and the build.
The script uses a new temporary clone and local disposable state. Locked restore needs
the package cache or configured NuGet sources. Keep raw logs private. Inspect the printed
report locally and share only sanitized results.

```sh
cd ~/GitHub/RCDS
python3 eng/laboratory/linux-520.py "$PWD" 8d822fe6ef2588d8862b3963196fe43ca7ce600b
python3 eng/laboratory/linux-520.py "$PWD" 4fe57243b6e13a79d079b8fbc530a49012f88daf
```

1. The fixed default, polling, polling, default sequence compares the same Release build
   without retrying failed tests. Polling applies only to the two indicated commands.
   Record CPU affinity, SDK, kernel, file limits and inotify limits. Keep the solution
   runner and xUnit defaults. At 250 ms intervals sample process-group descriptors,
   inotify references and Web test command lines. Compare group peaks and one-second
   survivors with visible user totals before and after each run. These are sampled
   references, not unique kernel instances or proof of individual host disposal.
   Inspect private failures by test class and isolate any repeated growth before proposing
   a scoped regression fix. Escalate surviving hosts. Never raise global limits.
2. Independently initialize an encrypted ring once. Alternate pair order over five pairs
   of process starts from the original publish and fresh extractions of one ZIP.
   Check archive and tree identity outside the startup timer. Measure extraction separately.
   Cold spans process creation through the first clock response, including socket detection.
   Warm is the median of ten exact replays. Record worker CPU, peak RSS and preceding
   one-minute host load. Report min, median and max across five observations per mode.
   Flag cold values over twice their mode median for inspection without excluding samples.
   No cache flush, platform idle eviction or real proxy is simulated.
3. The current restricted app has no database dependency. Keep a migrated SQLite fixture
   outside the package, verify its bytes and integrity, and compare encrypted ring hashes
   after each launch. This checks preservation during package replacement only.
   Retain #519 for payload recovery and #517 for stateful recovery. Stop on integrity,
   key, launch or verification failures. Missing completion, failed tests or unexplained
   timing remain open for #524. The offline unit controls use simulated workers.

Prepared with OpenAI Codex.

### Corrected candidate rehearsal (#522)

Candidate [787e740](https://github.com/cdcavell/RCDS/commit/787e740188702fe8e44ec43903caa311c5779ace)
includes the merged corrections through #521. This entry supplements the
[earlier Linux run](https://github.com/cdcavell/RCDS/pull/514). Prepared by
OpenAI Codex from repository comparisons and local test evidence.

**Parity inventory.** Compared with [003cfaa](https://github.com/cdcavell/RCDS/compare/003cfaa...787e740),
the Laboratory controller, static source assets and shared fixtures are
unchanged. The #422 GET inventory still totals 31 under `/Laboratory`.

| Group | Routes including each group root |
| --- | ---: |
| Index | 1 |
| Rcds001, Rcds002, Rcds003, Rcds004 | 3, 6, 5, 3 |
| Rcds005, Rcds006, Rcds007, Rcds013 | 6, 3, 1, 3 |

The index, layout, status text and RCDS-005 record header changed. Other
changes include dependency locks, forwarded-header validation, trial data
access checks and test host lifetime. Route parity alone cannot establish
identical responses. The Windows locked restore and Release build with
warnings as errors passed. All 2,125 .NET tests passed without skips.

**Suite coverage.** `Rcds007EndpointTests.ExpectedCase_IsShownCompletely`
uses all 71 shared cases in a test host. `SingleProxyTests` checks replacement
of caller headers and the exposed-worker limitation. The encrypted-ring test
in `DataProtectionServiceExtensionsTests` exercises restart, rollover, loss,
restore and revocation with synthetic payloads. The audit accountability
tests exercise grouped mutations and receipts in isolated contexts.
The #517 trial intentionally has no persistent audit stream or database.
SQLite checks belong to the unrestricted control only.

**First Linux attempt, 2026-12-31 03:11:52 UTC.** The maintainer ran
`Test-RCDS-522.sh` (SHA-256
`9751fe29c2e00ab809cddb672fffa0d642c6890b56881b6874821c5c0db79b64`)
on Linux x86_64, kernel `6.18.58.1-microsoft-standard-WSL2`, SDK 10.0.405,
.NET and ASP.NET Core 10.0.16. Locked restore, Release build with warnings
as errors, default-watcher tests (2,125 passed, zero failed or skipped),
framework-dependent publish, 194 site tests and site build passed.
Playwright reported 1.66.1. The EF version field was blank. The x64
`dotnet-ef` launcher exited 131 before migration because the user-local
runtime was outside its search path. No published HTTP or rollback evidence
came from this attempt. The revised harness exports `DOTNET_ROOT` and
`DOTNET_ROOT_X64` for the process tree and requires EF version discovery
before restore. No runtime installation or machine-wide change was needed.

**Corrected run, 2026-12-31 03:19:27 UTC.** The maintainer's report
confirms the same candidate, kernel, SDK, runtimes and Playwright version
with EF 10.0.16. The harness cloned a local Git bundle, checked out the
pinned SHA detached and verified HEAD and a clean working tree at exit.
Locked restore, Release build with warnings as errors, all 2,125 .NET
tests (zero failures or skips, 55.464 s), framework-dependent publish
without apphost, 194 site tests (112.991 s) and a 61-page build passed.
Compared with #514 this adds 27 .NET and nine site tests. No polling
override was needed. The unrestricted SQLite control migrated successfully.

| Review artifact | SHA-256 reported on Linux |
| --- | --- |
| Corrected Test-RCDS-522.sh | `5199dfa6e87dd0dc12f148cce8b4827eed455601877a6f932e8d21be57422a0d` |
| Sorted publish manifest | `eebdd34ae76819a73bccc33dbf230f574de6eafda3605803f9fd74a4395d623d` |
| RCDS.Web.dll | `f400a7e9bf038269635fd5f90e636bf4b46e3e90c7896c82c9b34713fc29f288` |
| Retained release.zip | `87ec5d6901eebf244eeaac78592078f53b02e5c2abed170db56b5b4f448b2a78` |

Review only that ZIP in the private Linux run directory. Recheck its
digest before use. The harness checked the archive before extraction and
compared relative paths and file digests after restoration. The original
publish retained 138 files and grew by 39,936 bytes to 143,381,718.
Directory and DLL modes were `0500` and `0400`, state and database
`0700` and `0600`. Lowercase `rcds.web.dll` was absent. Assets included
`wwwroot/css/laboratory.css`, `wwwroot/css/landing.css` and
`wwwroot/favicon.ico`. The restricted app served `/css/laboratory.css`.

**Published HTTP sample.** A loopback proxy supplied synthetic HTTPS and
client headers. Both unrestricted launches rendered all 31 routes. Each
restricted launch denied the index with 404. All five returned healthy live
and ready responses and matched the two clock records (reading 1, zero 0,
compare 5, clocks 1 and 2 giving +1/2 and −1/2). Each record replayed
exactly. This sampled two of 71 cases. Chromium checked invalid reading
−17, absence of a result, linked keyboard focus and correction to 1.
The operator simulated recycling after five quiet seconds.

SQLite passed integrity checks in WAL mode with seven migrations. With
the database removed, readiness returned 503 while liveness stayed
healthy. Restoration recovered readiness. The database and encrypted
ring hashes remained stable through all five launches. This checks
preservation of the control files only. No published audit writes were
exercised. Missing certificate startup failed as expected and restart
with the original PFX succeeded. A deliberately malformed runtime config
failed before rollback to the pinned ZIP. Payload recovery was checked
in the suite. No Azure key recovery was attempted.

Cold time includes launch through the first clock response. Warm times
cover ten subsequent serial requests per launch. Counts include expected
negative responses. There were no unexpected HTTP failures.

| Launch | GETs | Cold ms | Warm min / median / max ms | CPU s | Peak RSS bytes | Body bytes |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Full | 48 | 1003.2 | 3.74 / 3.91 / 12.68 | 2.330 | 193556480 | 756717 |
| Dependency | 51 | 1043.8 | 3.40 / 3.96 / 13.12 | 2.440 | 193753088 | 756740 |
| Trial | 23 | 924.4 | 3.18 / 3.35 / 18.52 | 1.350 | 141246464 | 305349 |
| Restart | 19 | 896.8 | 3.20 / 3.51 / 18.49 | 1.000 | 137781248 | 255560 |
| Rollback | 19 | 896.8 | 3.09 / 3.56 / 26.40 | 1.000 | 137351168 | 255560 |

The earlier 5,782.4 ms rollback did not recur in this single rollback
sample. Its cause remains unknown. The workload changed from 109 to 160
GETs with a separate dependency run. Against #423, grouping sampled
worker CPU into five minutes leaves 95.49% of 180 seconds and 99.77%
of 3,600 daily seconds (8.120 seconds used). Backend bodies total
2,329,926 bytes excluding protocol overhead (98.59% remaining).
Peak RSS leaves 81.08% nominally. Publish and state total 143,563,104
bytes including 35,886 log bytes and excluding staging and backups
(85.64% remaining). None reached the half-quota stop point. These
samples exclude failed startup processes and platform overhead.

**Decision for #524.** Defer. Stay local at $0 incremental Azure cost.
The #521 ceiling remains $8 all-in including tax with $2 reserved. Local
measurements cannot bound metered usage, show real ingress isolation,
verify certificate custody or establish F1 availability, idle recycling
or recovery. Repeat affected checks for any candidate or artifact change.
No deployment, cloud changes or research decisions are part of this run.

## Manual F1 trial and withdrawal (#428)

### Operating rules for restricted F1 (#596)

**2026-12-31 UTC · Maintainer decision for [#595](https://github.com/cdcavell/RCDS/issues/595).**
Apply this checklist wherever older instructions conflict, including the
[monthly worksheet](#monthly-worksheet-after-deployment-approval-574) and
[withdrawal preflight](#withdrawal-preflight-after-592). Keep the
[deployment approval](#corrective-review-after-593) and the existing isolation,
proxy, key custody and removal checks. No live window has been scheduled.

| Mode | Authorized scope and exit |
| --- | --- |
| Disposable trial | One West Central US Linux Code .NET 10 x64 Free F1 worker and one restricted, anonymous, database-free MVC RCDS-007 app. No retained audit tables. Remove both resources even on success. |
| Restricted continuing service | The same scope is approved in principle. After the trial, record a separate decision on persistent resources, operating coverage and shutdown ownership in #604. Never extend the trial or reuse its grants. Suspend access on a stop and invoke the service withdrawal plan. |
| Public release | Keep public access denied. Opening access requires separate written approval. Local MVC and Pages remain unchanged. |

#### Staff and time the disposable trial

1. Before scheduling, name the publisher, an independent recovery operator
   and a separate observer. The maintainer retained both independent roles.
   A second authenticated maintainer session can survive a closed browser
   but shares account revocation, device loss, MFA failure and lockout risks.
   Require the recovery operator to demonstrate separate credentials, device,
   MFA and effective removal rights with the publisher unavailable. The
   observer independently tracks alarms, witnesses results and escalates.
   Confirm billing coverage and reachable contacts. Cancel if anyone is absent.
2. Record the scheduled UTC start and expiry privately in #602's operator
   record. Set independent alarms. T is the first creation request, including
   a timeout. Start withdrawal by T+20 minutes and verify removal by T+30
   minutes. Respect any earlier scheduled deadlines. For a 12:00 UTC start
   and 12:30 UTC expiry, withdraw by 12:20 UTC even if setup is incomplete.
   A late start never moves expiry. Cancel if the full window is unavailable.
3. On a stop, end probes immediately and follow the
   [ordered removal procedure](#withdrawal-conditions-for-a-future-authorized-trial).
   Deny app and SCM traffic, revoke temporary access while preserving recovery
   rights, stop the worker and remove only the recorded app and plan.
   Independently verify both absent and reconcile residual grants and assets.
   Escalate loss of control, uncertain deletion or a missed deadline immediately.
   Continue containment past expiry without reopening or retrying creation.

#### Observe operations and reconcile billing separately

**2026-12-31 UTC · Accepted monitoring change.** The maintainer replaced
five-minute billing completeness with the two checks below and accepted
delayed charge risk. Demonstrate both procedures before execution.

- **Operator and observer** — Capture a UTC baseline, check before delivery,
  after probes, at least every five minutes from T and at shutdown. Check
  SKU, inventory, access, grants, CPU, memory, disk, outbound bytes, errors
  and remaining quota. Require current evidence for each applicable signal
  (at most five minutes old). Missing, stale or contradictory readings,
  participant loss, unexpected meters, scope drift, privacy or security
  failures, failed probes, throttling or half a trial quota used or forecast
  mean cancel before T or withdraw immediately. Billing data cannot fill a gap.
- **Billing owner** — Before T record the whole subscription baseline,
  reporting cutoff and next UTC review. Compare available charges and usage
  at least every 24 hours through settlement, including deleted IDs, pending
  usage, corrections, taxes, fees and month boundaries. Track uncovered
  intervals as unknown. Normal posting lag alone does not fail an on-time
  review. If the source is inaccessible, coverage cannot be assessed or a
  review is overdue, cancel or withdraw immediately. After removal escalate,
  continue daily checks and block further runs until resolved. Never infer
  zero from an empty chart. Confirm settlement against the invoice.

Use **$8 USD per month for the whole subscription including taxes and fees**
as the target. Keep the $2 reserve outside it. Aim for $0 and exclude paid
fallbacks. A projected overrun triggers immediate escalation and suspension
of new activity. Withdraw active hosting on a projected or actual overrun.
Investigate actual charges as soon as observed. **Any trial charge** triggers
immediate withdrawal even below $8. If already removed, escalate and reconcile
before another run. For continuing service, count expected charges against
the target and stop on unexpected charges. Report unknown totals and pending
exposure separately to the billing owner. Withhold any claim of remaining
margin until supported. The maintainer accepts uncertainty in the final bill.

Prepared by OpenAI Codex from the maintainer's decisions. No Azure changes.

#### Historical trial procedure

**Superseded database steps.** For the database-free trial use the
[updated settings](#database-free-trial-decision-517) instead of every SQLite, account
and audit persistence step below. The historical stateful procedure cannot be used as written.

**Blocked. No Azure action is authorized by this runbook or its merge.** Use local MVC with `dotnet run --project src/RCDS.Web --launch-profile http` and open `http://localhost:5195/Laboratory`. Keep that path available throughout. Do not change Pages, DNS, repository settings or workflows.

### Operator-only withdrawal rehearsal (#523)

**Planning only. Defer creation.** This revision governs the #428 procedure
below wherever they differ. Neither merge nor earlier approval opens access.
The local alternative remains available. No Azure calls, external probes,
billing edits or live trial were part of the 2026-12-31 tabletop.

#### Private change record required before any decision

| Field | Proposed scope |
| --- | --- |
| Accountable person | Repository maintainer `cdcavell`, proposed hosting operator and RCDS subscription owner. Confirm both roles, a named alternate with independent management access, an attended UTC window and private incident contacts in writing. No implicit delegation. |
| Protected baseline | RCDS subscription, existing South Central US group `rg-rcds-laboratory`, budget, roles, policies, registrations, existing resources and every unrelated dependency. Capture their IDs and relationships before creation. Never delete the group. |
| Only proposed additions | One new single-worker Linux Free F1 plan and one new Code Web App in West Central US. Built-in .NET 10 x64, framework-dependent `dotnet RCDS.Web.dll`, default hostname only. No paid fallback or extra services. Apply every exclusion below. |
| Candidate | [#522 rehearsal](#corrected-candidate-rehearsal-522) at `787e740188702fe8e44ec43903caa311c5779ace`. Only the retained ZIP with SHA-256 `87ec5d6901eebf244eeaac78592078f53b02e5c2abed170db56b5b4f448b2a78` is proposed. Rehash privately and match the #522 manifest and reviewed settings. A rebuild is a new candidate requiring requalification. |
| Authority and expiry | Before creation obtain fresh written permission for these two exact planned IDs, containment, removal and revocation of trial-only grants. Record owner, purpose, dependencies, timestamps and observed creation IDs. Start T at first creation request, including partial failure. Begin withdrawal by T+20 minutes and finish by T+30. Expiry ends testing even during recovery. Emergency containment and cleanup authority must survive expiry. |

**Cost gate.** Apply the [current operating rules](#operating-rules-for-restricted-f1-596).
The $8 monthly target grants no trial spending allowance. Before T, require
a zero incremental upper bound even during failed cleanup. Exclude paid
meters through enforceable restrictions and verify fixed prices or hard
limits including transfer, storage, key custody, logging and residual
resources. Include pending liabilities in the subscription forecast.
Neither elapsed time, stopping the worker nor delayed alerts enforce this.
The bounds and timely visibility remain unverified. Cancel before T.

#### Ordered checks for a future authorized operator

1. **Before T.** Require the #516 offer, quota, policy and runtime evidence,
   tested management denial and removal rights, rollback compatibility,
   current meter visibility and invoice access. Verify independently that
   application and SCM unmatched traffic can both be denied atomically at
   creation, including alternate paths. A permissive interval followed by
   lockdown fails. Keep both closed if either check fails.
2. **Before delivery.** Reconcile actual IDs, region, SKU and dependencies.
   Verify denial separately on both hosts from a sanctioned excluded source
   before any package transfer. Disable FTP and basic publishing. Allow
   only the named operator source and temporary scoped Entra identity on
   SCM during transfer. Keep application ingress closed. Use the Production
   settings below with #517 data access disabled, no connection strings,
   no database or application audit retention. Require #519 private ring,
   recoverable encryption certificate, rotation and restricted redacted
   logs outside content. Confirm platform audit visibility and retention
   separately. Reject missing custody, unexpected export or any database
   access. Verify deployed hashes and runtime patch, revoke temporary
   access and verify SCM denial again.
3. **Operator only.** After separate access approval allow one operator
   source on the app. Verify HTTPS Only, certificate chain and hostname,
   HTTP refusal or safe HTTPS redirect, security headers and #518's
   explicit single trusted peer. Require sanitized evidence of header
   replacement, symmetric client and scheme fields and no direct worker
   bypass. Never infer trust from one observed IP or relax the allowlist.
4. **Bounded smoke test.** At most two serial passes, one before and one
   after one controlled restart. Per pass GET each health and excluded
   route in the attended checklist below once, plus the index (empty
   404), CSS (200) and each of the three #422 queries once. Replay each
   valid record once. Require identical records, both signs, preserved
   invalid input and keyboard focus on the linked field. Check ring
   continuity and effective settings across restart. No retries, public
   load, background pings or real user data. A five-second local recycle
   exercises process recovery. It cannot demonstrate platform idle
   eviction, which requires independently observed inactivity and unload.
   Do not extend this window to measure it.

Record timestamped inventory, SKU, costs, meter freshness, errors and
usage at T, before delivery, after each probe sequence, every five minutes
through removal and at shutdown. Apply the immediate stops below to
observed or projected use at **half** any #423 limit (90 CPU seconds per
five minutes, 1,800 per day, 82.5 MB daily outbound, 512 MB memory or
0.5 GB disk). Also stop on lost operator coverage, stale evidence,
unexpected meters, access drift, parity or probe failure, security concern
or insufficient time to remove everything. Never wait for the next sample.

#### Mock inventory and incident decisions

The local exercise used an in-memory protected group and existing resource,
plus mock plan and app IDs. It checked removal order and residual sets
only. Actions below are operator decisions, not service observations.

| Scenario | Decision and mock result |
| --- | --- |
| Upfront denial unavailable | Cancel. Nothing added or removed. |
| Partial creation | Reconcile the operation record. Only the confirmed empty new plan was removed. |
| Bad package | Deny both hosts, halt probes and stop the app. With no separately verified compatible predecessor, return to local MVC. Remove app then empty plan. |
| Unexpected plan attachment | Remove verified trial app only. Preserve shared plan and escalate. |
| Locked app | Both resources remain. Escalate immediately without removing locks or widening rights. |
| Unrecognized inventory | Remove verified independent app and empty plan only. Preserve and investigate the unknown ID. |
| Delayed charge | Remove both in order. Keep billing incident open even with zero residual IDs. |
| Stale readings | Withdraw immediately. Remove both in order and suspend further trials. |

All eight cases preserved both baseline entries. For any stop, first deny
both surfaces, revoke temporary grants, halt delivery and traffic, stop the
worker and secure evidence. Rotate exposed secrets. A privately rehearsed
restore of the pinned package after corruption requires matching settings,
keys and manifest behind denial. It never resets T or authorizes reopening.
If identity, ownership or dependencies are uncertain, preserve the disputed
resource. Names or tags alone cannot establish ownership.

The operator compares fresh subscription and group inventories with the
baseline, including child resources, grants, deployments, storage, logs
and meters. Verify app absence and no other attachments before removing
the dedicated plan. Repeat after deletion settles. If access fails, the
alternate takes containment and the subscription owner immediately
escalates to Azure support through the approved channel. Record residual
IDs, ongoing exposure and handoff privately. Keep the incident open until
removal and billing are verified. The owner checks daily through the next
invoice, matching opening balances, usage, late postings and tax by meter.
Investigate every difference before claiming zero incremental cost.

**Open evidence for #524.** Require preallocation proof of restrictive
creation, enforceable cost bounds, timely monitoring and guaranteed
withdrawal before reconsideration. Only an allocated service could confirm
actual placement and patch, live TLS and proxy behavior, SCM isolation,
storage and key survival, platform audit and quota behavior, deletion
completion and eventual billing. This exercise authorizes none of those
checks. Prepared by OpenAI Codex.

### Before creation

1. Record a named maintainer as operator, a backup contact, an attended UTC window and a private evidence location. The operator owns containment, removal and invoice follow-up. Obtain written approval for the exact subscription, group, artifact, operator-only audience, time limit, USD 0 target and emergency withdrawal authority. Require separate approval for provider registration. No public release is included.
2. Resolve #423–#427 first. Require Linux x64 parity and rollback with the selected build, verified proxy identity, the database-free trial settings and restart checks, protected key storage and rotation, restricted ingress and logging. Identify how to check each meter, including delayed charges, and verify access to the next invoice. If rollback, deletion rights or charge verification is incomplete, stop before creation.
3. In the portal confirm the intended directory, active **RCDS** subscription and existing **rg-rcds-laboratory**. Compare private identifiers, roles, locks, inherited policy and provider status. Repeat the read-only quota and runtime checks in #423. Capture a timestamped inventory of existing resources, dependencies, costs, meters and budget delivery status across the subscription. Preserve this baseline. Never treat an empty cost view as zero.
4. Prepare a private change list with exact resource IDs when available, owner, creation time, purpose, expiry, dependencies and removal authority. Allow only a dedicated single-worker **Linux Free F1** plan and one **Web App**, Code, West Central US (preferred under [#516](#west-central-us-eligibility-review-516), replacing South Central US), supported built-in .NET 10 x64, platform hostname and HTTPS Only. Require the verified runtime and region together. Reject an existing shared plan, paid upgrade, alternate region, container, extra instance, slots, Always On, storage or database add-ons, backups, private endpoints, domains, certificate purchases, Application Insights, Log Analytics, paid Defender, diagnostic exports, continuous deployment and policy-added services. Apply all #423 exclusions.
5. **Final cost gate.** On Review + create compare every proposed resource and meter against the list. Require an explicit zero price, available quota, sufficient storage for deployment and recovery, and a documented way to keep both app and deployment access closed by default. A budget alert cannot cap charges. If any price or dependency is unclear, cancel. Record a fresh maintainer go/no-go before selecting Create. Reconcile actual resources and SKU immediately, including partial failures. Withdraw on drift.

### Restricted delivery after approval

Keep the app isolated from general traffic from creation onward. Verify explicit unmatched **Deny** separately for [main and SCM site access](https://learn.microsoft.com/en-us/azure/app-service/overview-access-restrictions), including alternate hostnames. Permit only the approved operator source for probes and open SCM only to the deployment operator during transfer. If unavailable on this tier, defer. Disable FTP and basic publishing credentials. Require HTTPS on the platform hostname, valid TLS and a verified single forwarding hop. Do not bypass trust checks.

Apply settings only to this app before launch. Use the complete #424 block with verified host and peer, the #517 database-free profile, and #426 log limits and key controls. The following placeholders must be replaced privately. Keep health checks and rate limits enabled.

```text
DOTNET_ENVIRONMENT=Production
ASPNETCORE_ENVIRONMENT=Production
RCDS__LaboratoryTrial=true
RCDS__OpenTelemetry__Enabled=false
RCDS__OpenTelemetry__Otlp__Enabled=false
RCDS__DataAccess__Provider=None
RCDS__DataAccess__Auditing__Enabled=false
RCDS__DataProtection__ApplicationName=<isolated-trial-name>
RCDS__DataProtection__KeyRingPath=<private-absolute-directory>
RCDS__DataProtection__KeyEncryptionCertificatePath=<private-absolute-pfx>
Serilog__WriteTo__1__Args__path=<private-absolute-log-directory>/trial-.log
SCM_DO_BUILD_DURING_DEPLOYMENT=false
```

Supply the certificate password only through the approved protected channel in #426. Keep secrets out of ZIPs, command history, screenshots and evidence. Never reuse workstation data or keys. Reject writable state inside published content. Verify effective settings after restart without dumping values.

Use the pinned #522 ZIP. Verify the DLL at ZIP root and exclude runtime state, development secrets and source. If the ZIP is unavailable, defer and repeat #522 before reviewing a replacement. Retain SHA-256, manifest, matching configuration revision and known-good package privately. Obtain delivery approval for those hashes. Use a temporary Microsoft Entra identity grant limited to required publish operations on this app. Keep creation and removal privileges separate. With basic authentication disabled use a supported [Azure CLI with Entra authentication](https://learn.microsoft.com/en-us/azure/app-service/deploy-authentication-types) and [manual ZIP deployment](https://learn.microsoft.com/en-us/azure/app-service/deploy-zip). Confirm the subscription and destination again. The following is a future operator example only.

```text
az webapp deploy --subscription <verified-id> --resource-group rg-rcds-laboratory --name <trial-app> --src-path <verified-local-zip> --type zip
```

Reject demands for broad roles, publish profiles, public staging URLs or alternate paid delivery. Verify deployment status, runtime patch, entry point `dotnet RCDS.Web.dll` and deployed manifest. Close SCM and revoke temporary grants. Require a separate operator-access decision before probes.

### Attended trial and immediate stop

Limit the reservation to **30 minutes from first creation**, including setup. Begin withdrawal by minute 20 or earlier on failure. No unattended extension. Record UTC times and sanitized results. At startup and after one controlled restart, check HTTPS and security headers, anonymous `/health/live` and `/health/ready` (200 Healthy), `/Account/Login` and `/health/audit-integrity` (empty 404), then the three #422 RCDS-007 queries. Require probability 1/2, expectations +1/2 and −1/2 respectively, exact replay and linked validation for −17. Verify no cookie issuance or sensitive error details. Use synthetic inputs only. No public traffic tests or keep-alive loop.

Apply the [operational checks and daily billing review](#observe-operations-and-reconcile-billing-separately). Stop immediately on incorrect results or unexpected database access.

### Containment, rollback and removal

1. Immediately deny traffic, halt probes and stop the app. Record the incident and preserve restricted evidence. Revoke deployment access and rotate any exposed credentials. Do not reopen automatically.
2. **Code recovery** applies only within an approved window. Check database-free configuration and key compatibility before restoring a verified known-good ZIP and matching settings through the same restricted path. Verify the manifest behind restrictions. Recovery does not grant additional probes or reopening. Never enable the database or replace the ring to force success. With no compatible predecessor, failed recovery or expired approval, keep the app offline and withdraw.
3. **Resource withdrawal** is mandatory even after successful recovery. Compare current inventory with the baseline and approved change list. Secure required operational and recovery records first. Verify exact ownership and deletion authority, then remove the trial app. Recheck dependencies and [remove the dedicated plan](https://learn.microsoft.com/en-us/azure/app-service/app-service-plan-manage) only if it remains and is empty. Reconcile trial-only grants, credentials, temporary artifacts and policy-created resources individually. Escalate ambiguous or shared items immediately. Never delete the group, subscription, shared data or unrelated resources. Verify resource absence, closed access and restored baseline. Stopping alone is insufficient.
4. **Billing closure** stays open after deletion. Compare subscription-wide and per-resource costs by meter and usage date with baseline at removal, after 24 and 48 hours, daily until usage settles and against the next invoice. Include deleted IDs and charges outside the group. Preserve timestamps and reporting freshness. Escalate any discrepancy to the maintainer and billing support, identify the source and verify remediation. Report USD 0 only after invoice reconciliation. Block another trial while any charge or resource remains unexplained.

### Offline rollback evidence

Windows x64, source `a3553763cbf86c136c0daa26bbc59a271efc59dc`, framework-dependent Release, isolated migrated database, encrypted ring and #427 loopback proxy. The 138-file ZIP was 55,993,257 bytes with SHA-256 `3ac801ca06af82cb35e5e09e32b422cb0e2fa43a87f647302fee7fe838a5c00d`. Each extraction was compared file by file with the publish output. After stopping the healthy process, deliberately malformed runtime JSON in a separate disposable extraction prevented startup. A fresh extraction from the verified original ZIP restored both health responses and both clock fixture records with HTTP 200. Login remained an empty 404. Database and ring file hashes matched before and after. This tested local package recovery only. Linux rollback, platform withdrawal and charge reconciliation remain unverified. Prepared with OpenAI Codex.

## F1 readiness decision (#429)

**Maintainer decision for [#421](https://github.com/cdcavell/RCDS/issues/421) — “Request corrective work before reconsideration”.** The maintainer supplied this written choice during [#429](https://github.com/cdcavell/RCDS/issues/429). Keep deployment blocked. The evidence does not establish a safe Linux F1 trial at USD 0 per month. Continue using local MVC. No provider registration, provisioning, trial, paid fallback, public link or Pages change is approved.

### Evidence and corrective work

Review baseline [e62a7b8](https://github.com/cdcavell/RCDS/commit/e62a7b8db18d64269849974016ab88dcb07e164e) includes the runbook through #436. The linked records identify the earlier builds actually exercised. Pass and fail describe the stated checks only. Unverified means evidence is still required. Issue states below reflect the decision review.

| Child and evidence | Result | Responsible follow-up before reconsideration |
| --- | --- | --- |
| [#422](https://github.com/cdcavell/RCDS/issues/422) closed · [baseline](#local-mvc-hosting-baseline-422) | **Pass** for 31 local MVC routes and sampled fixture replay at `21db117`. **Fail** for default Production startup without trusted forwarding and readiness with missing storage. | The application maintainer must retain those failure checks and repeat the baseline on the proposed artifact. |
| [#423](https://github.com/cdcavell/RCDS/issues/423) closed · [eligibility and budget](#azure-free-f1-eligibility-and-costs-423) | **Pass** for confirming an annual USD 1 budget and actual-cost thresholds of 10%, 50% and 100%. **Unverified** alert delivery, regional Linux F1 quota, managed .NET 10 availability and total cost. Alerts cannot cap spending. | The subscription owner must refresh provider, quota, runtime, policy and meter evidence, verify alerts and invoice access, and show that all dependencies fit included allowances. Seek separate permission for registration. |
| [#424](https://github.com/cdcavell/RCDS/issues/424) closed · [proxy](#single-proxy-rehearsal-424) | **Pass** for synthetic one-hop redirects, cookies and client separation. **Unverified** actual peer stability, header replacement and TLS. | The hosting operator must establish an exclusive trusted path and demonstrate rejection of forged forwarding data without weakening the checks. |
| [#425](https://github.com/cdcavell/RCDS/issues/425) closed · [database](#mvc-database-readiness-and-recovery-425) | **Pass** for local migration, audit persistence, recovery and independent live/ready responses. **Unverified** durable local locking, journal growth and recovery on F1. | The application maintainer and operator must demonstrate supported storage, capacity and restore with accounts and audit history intact. Do not use network WAL or disable readiness. |
| [#426](https://github.com/cdcavell/RCDS/issues/426) closed · [security](#mvc-trial-exposure-review-426) | **Pass** for restricted local routes, encrypted restart and sampled log redaction. **Unverified** host isolation, key custody, rotation and platform retention. | The operator must verify default-deny app and SCM access, private permissions, certificate rollover, audit retention and absence of unintended exports. |
| [#427](https://github.com/cdcavell/RCDS/issues/427) open · [publication](#offline-publication-rehearsal-427) | **Pass** for Windows parity, keyboard recovery and bounded measurements at `404aa86`. **Unverified** Linux execution because no runner was available. A short recycle cannot establish idle unloading or daily capacity. | The application maintainer should resume here first. Rehearse on isolated Linux x64 .NET 10 with a hashed artifact, case-sensitive assets, unprivileged permissions, full parity, restart, failure recovery and measured resource use. |
| [#428](https://github.com/cdcavell/RCDS/issues/428) closed · [withdrawal](#manual-f1-trial-and-withdrawal-428) | **Pass** for restoring the verified Windows package at `a355376` after startup failure. **Unverified** Linux rollback, actual resource removal and delayed billing. | The operator must repeat rollback on Linux, demonstrate removal authority and reconcile the proposed inventory with the subscription owner’s billing baseline. |

### Reconsideration and closure

The maintainer should review a new evidence revision identifying the commit, package digest, runtime, failed checks and residual risks. Require a new written decision before any trial. Separate checks that need an allocated service (actual capacity, edge behavior, idle unload, metering and withdrawal) from offline prerequisites. If a critical safeguard cannot be established before exposure, keep access closed. Never create resources merely to discover eligibility.

If separately authorized, apply #428’s operator-only window of at most 30 minutes from creation, starting withdrawal by minute 20. Check usage before delivery, after probes, every five minutes and at shutdown. Deny traffic and stop on any charge, unexpected meter, stale visibility, half-quota threshold, incorrect result, failed probe, privacy or audit concern, or expiry. Remove only verified trial resources and reconcile delayed costs through the next invoice before claiming USD 0.

This decision addresses #429 when reviewed and merged. Keep #421 open through that review. After merge, reconcile the merged revision and all child dispositions on #421, explicitly carrying the stopped Linux work forward under #427. Parent closure records the assessment only. The [Pages deferral](https://github.com/cdcavell/RCDS/issues/409), [WebAssembly retirement](https://github.com/cdcavell/RCDS/pull/420), public URLs, research classifications and independent review requirements remain unchanged. Prepared with OpenAI Codex.

## Hosting reconsideration (#524)

**2026-12-31 · [#524](https://github.com/cdcavell/RCDS/issues/524) under [#515](https://github.com/cdcavell/RCDS/issues/515).**
**Written maintainer decision, 2026-12-31.** “Request further corrective work before reconsideration”
Continue local MVC and retain the #429 deferral. The corrective request
covers the unresolved controls below. It grants no cloud access or spending.
No new authorization follows from this review or merge.

The [2026-12-27 decision](#f1-readiness-decision-429) in
[#437](https://github.com/cdcavell/RCDS/pull/437) requested corrections.
The series through `5dfbd33` answers that request and retains the hold on
creation, upload, paid services and public access. No operator, spending
authority, trial window or expiry is activated. Keep the existing local
MVC Laboratory, Shared and C# Core, Pages and research status unchanged.

### Candidate and evidence ledger

Only the restricted, database-free RCDS-007 profile was considered for one
Linux Free F1 worker and one Code Web App in West Central US. The full
local application retains its SQLite and audit behavior. The #522 package
came from `787e740188702fe8e44ec43903caa311c5779ace` with SDK 10.0.405
and .NET and ASP.NET Core 10.0.16 on Linux x64. Its reported ZIP SHA-256 is
`87ec5d6901eebf244eeaac78592078f53b02e5c2abed170db56b5b4f448b2a78`.
The evidence and runbook merges did not requalify a new binary.
Check the retained bytes, manifest and settings before any future decision.
Repeat affected checks after change or loss of the artifact.

Dates identify reviewed records. **Passed** applies only to the stated
scope. **Failed** records a negative result or unmet gate. **Unknown**
requires evidence. **Deferred** denotes work deliberately withheld.

| Child and accountable role | Dated evidence and reviewed PRs | Outcome and remaining work |
| --- | --- | --- |
| [#516](https://github.com/cdcavell/RCDS/issues/516) · subscription owner | [2026-12-30 eligibility](#west-central-us-eligibility-review-516) · [#525](https://github.com/cdcavell/RCDS/pull/525) `d2897c7`, [#558](https://github.com/cdcavell/RCDS/pull/558) `7b06b60` | **Passed** registration readback, allowance inventory and numerical quota check (0 of 30 used). **Unknown** effective policy, simultaneous Linux F1, managed .NET 10 x64 and HTTPS availability and actual placement. |
| [#517](https://github.com/cdcavell/RCDS/issues/517) · application and storage maintainers | [2026-12-30 storage](#sqlite-storage-decision-517) and [restricted profile](#database-free-trial-decision-517) · [#526](https://github.com/cdcavell/RCDS/pull/526) `ae32c5c`, [#528](https://github.com/cdcavell/RCDS/pull/528) `acd4c44`, [#558](https://github.com/cdcavell/RCDS/pull/558) `7b06b60` | **Passed** local migration and recovery checks and restricted readiness without database access or retained audit tables. **Failed** stateful hosting gate given unsupported network WAL and no verified durable local volume. **Deferred** hosted database recovery outside the restricted scope. |
| [#518](https://github.com/cdcavell/RCDS/issues/518) · application maintainer | [2026-12-30 ingress](#linux-f1-ingress-decision-518) · [#527](https://github.com/cdcavell/RCDS/pull/527) `70b2aff`, [#559](https://github.com/cdcavell/RCDS/pull/559) `d380e87` | **Passed** loopback header rejection, redirects, secure cookie and client separation checks. **Unknown** exclusive edge path, peer stability, header replacement, host and TLS enforcement on Azure. |
| [#519](https://github.com/cdcavell/RCDS/issues/519) · security and application maintainers | [2026-12-30 security](#restricted-trial-security-review-519) · [#560](https://github.com/cdcavell/RCDS/pull/560) `8d822fe` | **Passed** route restrictions, synthetic key rollover and restoration, sampled log redaction and rotation. **Unknown** default denial on app and SCM from creation, private writable space, certificate custody, platform audit continuity, export and retention. |
| [#520](https://github.com/cdcavell/RCDS/issues/520) · test maintainer | [2026-12-30 diagnostics](#watcher-and-rollback-follow-up-520) · [#561](https://github.com/cdcavell/RCDS/pull/561) `5838b09` | **Failed** earlier default watcher runs. **Passed** four post-cleanup runs and five normal/restored launch pairs. **Unknown** original slow rollback cause and headroom at different concurrency. |
| [#521](https://github.com/cdcavell/RCDS/issues/521) · subscription owner | [2026-12-30 worksheet](#west-central-us-monthly-cost-review-521) · [#562](https://github.com/cdcavell/RCDS/pull/562) `787e740` | **Passed** four scenarios, baseline and annual budget readback. **Failed** affordability gate. **Unknown** hard total, alert delivery, exact reset and invoice download. **Deferred** billing changes and reconciliation of any future trial. |
| [#522](https://github.com/cdcavell/RCDS/issues/522) · application maintainer | [2026-12-31 rehearsal](#corrected-candidate-rehearsal-522) · [#563](https://github.com/cdcavell/RCDS/pull/563) `ed1b055` | **Failed** initial EF discovery. **Passed** corrected clean Linux build, 2,125 .NET and 194 site tests, site build, publish, 31 routes, two published clock fixtures out of 71 suite cases, keyboard recovery, health, dependency loss, restart, rollback and sampled margins. **Unknown** service capacity and idle eviction. |
| [#523](https://github.com/cdcavell/RCDS/issues/523) · operator and owner | [2026-12-31 withdrawal](#operator-only-withdrawal-rehearsal-523) · [#564](https://github.com/cdcavell/RCDS/pull/564) `5dfbd33` | **Passed** eight mock inventory cases, including preserved resources and escalation. **Unknown** timely monitoring, actual removal rights and cleanup guarantees. **Deferred** all live steps. |
| [#524](https://github.com/cdcavell/RCDS/issues/524) · maintainer | 2026-12-31 · this decision record | **Passed** written choice recorded. **Deferred** final reconciliation until review and merge. No service checks inferred from closure. |

### Monthly comparison and decision boundaries

All figures are USD. Prefer $0. The approved $2 reserve within $10 leaves
**$8 including taxes** for the entire subscription. No priced alternative
was approved for this comparison. Exclude credits and automatic upgrades.

| Option | Recurring and worst-case monthly cost | Margin and disposition |
| --- | --- | --- |
| Continue local MVC on existing hardware | $0 recurring and $0 worst-case incremental Azure hosting with no Azure use. Existing hardware, power and connectivity are outside the Azure bill. | All $8 remains before unrelated charges. Existing or pending subscription liabilities are unknown, so exact subscription headroom is unknown. Local use can continue. |
| Restricted F1 | Conditional $0 compute for up to 744 hours. Expected and worst-case totals remain unknown even for normal traffic. Include existing charges, egress, transactions, storage, monitoring, key and certificate custody, recovery and taxes. | $8 less total charges is unknown. A zero snapshot, quota rejection or delayed annual budget alert cannot guarantee the reserve. **Deferred**. |

Before reconsideration, the owners above must resolve policy and offer
eligibility, prove enforceable cost limits even during cleanup, verify
billing visibility and provide a way to deny both surfaces at creation,
protect keys and logs, and withdraw independently of deployment access.
If any prerequisite cannot be established before allocation, stay local.
Only a separately approved isolated allocation could establish actual
runtime, ingress, persistence and teardown behavior. Require verified isolation before any operator probes and reconcile
actual removal after withdrawal. A service-only gap never
justifies opening traffic to collect evidence.

Retain #523's operator-only restrictions for any future proposal. Start
withdrawal by minute 20 and finish within 30 minutes of first creation
request. Stop immediately on any charge, unrecognized meter, stale data,
half quota, drift, failed probe, parity or security concern. A future
trial and a public release each require their own written decision.

After review and merge, reconcile each open child against this ledger
before closing #515 as a decision record. Preserve unknowns and failed
gates in the disposition even if the assessment closes. Prepared by
OpenAI Codex.

## Trial readiness review (#575)

**2026-12-31 · Configuration approved. Allocation blocked.** The maintainer
responded in writing, “I approve and authorize configuration”. This applies
to the proposed configuration below. The readiness assessment under
[#570](https://github.com/cdcavell/RCDS/issues/570) remains a no-go under the
[#575 stop rule](https://github.com/cdcavell/RCDS/issues/575). The maintainer
requested review and merge before #576. Neither the response nor a merge
waives prerequisites or starts a trial window. The [#524 record](#hosting-reconsideration-524)
remains historical. No resources, grants, traffic or spending were initiated.

Scope is one West Central US Linux Code .NET 10 x64 Free F1 worker and
one app in the existing laboratory group. Use the pinned framework-dependent
package, default hostname and operator-only, database-free RCDS-007 profile.
Keep the local MVC Laboratory intact. Require $0 incremental trial cost,
a whole-subscription maximum of $8 per month including taxes and fees,
and the separate $2 reserve. No paid fallback or public access.

### Evidence required before allocation

Reviewed through [28e45d6](https://github.com/cdcavell/RCDS/commit/28e45d63e76d3dd6d5c183a41f58f69270f45dbc).
Pass covers only the specified check. Fail and unknown both block launch.

| Owner and evidence | Pass | Fail or unknown |
| --- | --- | --- |
| Subscription owner · [#571](#regional-qualification-before-allocation-571) | Registered provider, combined offer listing, 0 of 30 reported F1 VMs and inherited Owner access. | **Unknown** ancestor coverage, forced extras and independent removal rights. **Fail** paid default. |
| Application maintainer · [#572](#trusted-path-qualification-572) | Local forwarding, redirect, client separation and peer drift tests. | **Unknown** exclusive stable peer and replacement of caller headers. Reject ambiguous ingress. |
| Security and recovery owners · [#573](#f1-isolation-and-custody-qualification-573) | Local encrypted ring recovery and revocation. | **Fail** integrated certificate option on F1. **Unknown** private delivery, persistent custody, log disposal and denial of app and SCM from creation. |
| Billing owner · [#574](#monthly-cost-qualification-574) | Worksheet and reported zero baseline. | **Fail** five-minute visibility with existing evidence. **Unknown** invoice access, alert delivery, maximum bill and margin through failed cleanup. |
| Release operator · [#520](#watcher-and-rollback-follow-up-520) and [#522](#corrected-candidate-rehearsal-522) | Prior Linux rehearsal and matching source and report records. | **Unknown** retained bytes and effective settings. The private archive was unavailable for this review. |
| Withdrawal operator and observer · [#523](#operator-only-withdrawal-rehearsal-523) | Offline inventory decisions repeated below. | **Fail** operational readiness. Independent access, staffing and the timed change record remain unconfirmed. |

### Candidate comparison

The source bundle HEAD matches the [pinned commit](https://github.com/cdcavell/RCDS/commit/787e740188702fe8e44ec43903caa311c5779ace).
The corrected harness SHA-256 matched #522. The 03:19:27 UTC report
agrees with [the recorded digests](#corrected-candidate-rehearsal-522)
for the 138-file manifest (143,381,718 bytes), DLL and ZIP. Expected ZIP
SHA-256 is `87ec5d6901eebf244eeaac78592078f53b02e5c2abed170db56b5b4f448b2a78`.
The report lists SDK 10.0.405 and .NET and ASP.NET Core 10.0.16 on Linux
x64. The harness used Production, synthetic host and proxy values, trial
enabled, provider None, auditing disabled and no application database
connection for the restricted run. Never reuse synthetic trust settings.

Since that source revision, the diff through the reviewed baseline covers
documentation, bibliography, changelog and two web test files. Production
source and build inputs are unchanged. The additional proxy and certificate
tests require Linux confirmation. The maintainer confirmed archive
unavailability for this review. Loss is unconfirmed. No ZIP was rehashed,
rebuilt or substituted and no new Linux run is claimed.

Before reconsideration, privately hash the original bytes, compare the
sorted relative paths and file hashes, DLL, runtime and sanitized effective
settings, then repeat affected tests. If lost, changed or rebuilt, pin a
new candidate and repeat the full locked Linux Release suite, default and
polling watcher comparison, startup and rollback measurements, 31-route
local parity, restricted fixtures, denial, health, restart and recovery
checks. Keep failures and distinguish local parity from restricted access.

### Withdrawal rehearsal and disposition

An in-memory replay of [the eight inventory cases](#mock-inventory-and-incident-decisions)
preserved the group and baseline resource every time. Missing denial
prevented creation. Partial creation removed only the empty plan. Bad
package, late charge and stale readings removed app then empty plan.
An unexpected attachment preserved the plan, a lock preserved both
resources and an unknown resource survived cleanup. Escalate residuals
and delayed charges even when the trial inventory is empty.

The checklist is available but cannot be activated. The private record
still needs named primary and independent alternate operators, a separate
observer, verified emergency contacts, UTC start and expiry, exact planned
IDs, a fresh protected inventory and demonstrated independent denial,
revocation, stop and deletion authority surviving publisher loss and expiry.
Rehearse with those people before approval. Time from the first creation
request includes partial failure. Deny both hosts, revoke grants and stop
on any #523 trigger. Start removal by minute 20 and verify absence by
minute 30. Escalate immediately on failure and reconcile through settlement.

Only placement and runtime readback, confirmation of pre-established
denial on the closed site, and resulting inventory require initial allocation.
Operator probes, restart checks and actual withdrawal require their own
authorized stages. Never discover isolation or trust by opening traffic.
Withhold #576. Record the blocked outcome for final disposition under
#578 unless the missing evidence is supplied and a new scoped, expiring
trial decision covers the verified artifact and cleanup authority.

Prepared by OpenAI Codex from the maintainer response and redacted evidence.

### Candidate review after production changes (#575)

**2026-12-31 · Defer the restricted trial.** The maintainer
[approved F1 deployment and accepted cost uncertainty](#continuing-hosting-decision-578).
That decision stands. This review for [#570](https://github.com/cdcavell/RCDS/issues/570)
covers one West Central US Free F1 Linux Code .NET 10 x64 worker and one
database-free RCDS-007 app. No trial clock, Azure operation or public
release was initiated. No repeat configuration approval is needed.

#### Candidate identity and scope

**Fail reuse of the #522 package.** The [source comparison](https://github.com/cdcavell/RCDS/compare/787e740188702fe8e44ec43903caa311c5779ace...3d367a316954f78612895555a84ec48feec68e82)
shows two production changes. [#588](https://github.com/cdcavell/RCDS/pull/588)
tightened peer validation and [#589](https://github.com/cdcavell/RCDS/pull/589)
added trial certificate date checks. An exact match to the old archive
would still omit both changes. Do not use it for deployment or rollback.
The [#522 report](#corrected-candidate-rehearsal-522) remains historical.
No retained ZIP was found on the shared drive.

The release operator verified the replacement source bundle and a detached
checkout of `3d367a316954f78612895555a84ec48feec68e82`. Locked restore,
Release build and 2,140 Windows tests passed. The rehearsal harness
derives from the hash-checked #522 script and adds polling and default
watcher runs in separate processes. Compare with [#520](#watcher-and-rollback-follow-up-520)
without changing machine limits. Keep both watcher outcomes, even on failure.
No polling override belongs in the hosted settings.

#### Replacement package and Linux rehearsal

**Pass locally.** The secondary laptop's 2026-12-31 15:56:31 UTC run
reported the pinned source above and the staged script digest below.
Linux x64 WSL2 used SDK 10.0.405, EF 10.0.16 and .NET and ASP.NET Core
10.0.16, matching #522. Both polling and then default watchers passed
2,140 tests each without skips. The 194 site tests and 61-page build
passed. This pair does not erase the earlier watcher failures.

| Item | SHA-256 from the rehearsal |
| --- | --- |
| Harness | `44269f235db3c23bf2cc5c06bd542fc2a59bc19be1c0f3e17b03700543da4531` |
| Sorted publish manifest | `a439b5917bee85c337fb7288e67d73d2ac6d1a69ea3580c7020c4658943c8270` |
| RCDS.Web.dll | `01a809ec1423b9dcec2caf405709d025f763fa03e175303740ea79d6bc2e1743` |
| Framework-dependent release.zip | `60438962d4592e695af15f68f4d5138278c436f501b8f79bd310a6d8648e6e26` |

The publish inventory retained 138 files and grew by 1,024 bytes to
143,382,742. Manifest, DLL and ZIP digests all changed from #522.
The harness rechecked the archive and restored manifest locally. The
release operator must independently hash the retained copy before use.
Never substitute a new build on the strength of a matching source ID.

Both full MVC runs passed 31 routes. Dependency loss produced the expected
503 and recovery passed. The restricted Production runs retained the #522
synthetic host and proxy, provider None, disabled auditing and no application
database connection. They returned 404 for the excluded Laboratory index,
passed health and both clock fixtures with exact replay, and preserved the
separate control database and encrypted ring. Invalid input and keyboard
recovery passed. Missing certificate and damaged runtime configuration
prevented startup as expected.

| Loopback observation | Cold ms | Median of ten warm GETs, ms |
| --- | ---: | ---: |
| Restricted | 872.1 | 3.63 |
| Restart with original certificate | 943.6 | 3.44 |
| Rollback to clean replacement ZIP | 898.5 | 3.51 |

Rollback restored the same candidate. These measurements exclude Azure
placement, network denial and independent recovery.

#### Decision matrix for the replacement

| Owner and evidence | Pass | Fail or unknown before allocation |
| --- | --- | --- |
| Subscription administrator · [#571](#regional-evidence-after-deployment-approval-571) | Registered provider, empty visible inventory and reported F1 quota. | **Unknown** inherited policy coverage, Linux-specific quota and forced dependencies. **Fail** paid default. |
| Application maintainer · [#572](#trusted-peer-review-after-deployment-approval-572) | Local startup, redirect and peer tests. | **Unknown** stable exclusive peer and caller-header replacement. Never discover trust by admission. |
| Security and recovery owners · [#573](#isolation-and-key-custody-after-approval-573) | Local certificate validity, rollover and recovery checks. | **Fail** integrated certificate delivery and broad publishing role. **Unknown** initial denial on app and SCM, private custody, grant expiry and log disposal. |
| Billing owner · [#574](#monthly-worksheet-after-deployment-approval-574) | Model checked against the accepted $8 all-in target with $2 outside it. | **Fail** five-minute coverage. **Unknown** alert delivery, billing file access and zero incremental trial cost. The uncertain monthly maximum alone no longer blocks deployment. |
| Independent operator and observer · [#523](#mock-inventory-and-incident-decisions) | Replayed eight synthetic inventory cases. | **Fail** readiness. The [private change record](#private-change-record-required-before-any-decision) and independent management access remain unverified. |

The offline replay preserved the group and baseline in every case. Missing
denial prevented creation. Partial creation removed only the empty plan.
Bad package, late charge and stale readings removed app then plan. A
shared plan survived, a lock retained both resources and an unrecognized
ID was preserved. This exercised inventory decisions only.

Before any timed trial, privately confirm named operators, an independent
observer, emergency contacts, a fresh inventory and exact allowed IDs.
Rehearse loss of publisher access with the alternate operator able to
deny both endpoints, revoke grants, stop and delete independently.
Record the exact ZIP, roles, UTC start and expiry in the scoped decision.
Start withdrawal on any stop or by minute 20 from the first creation
request and verify removal by minute 30. No extension or paid fallback.

Only placement, actual runtime patch, effective defaults, closed-site
denial readback and resulting inventory may wait for a denied host.
Keep operator traffic, restart and live withdrawal outside this review.
The unresolved prerequisites retain the no-go for a timed trial under
[#575](https://github.com/cdcavell/RCDS/issues/575).

Prepared by OpenAI Codex.

### Implementation candidate (#602)

**2026-12-31 · Blocked before allocation.** This supersedes the package
selection in the [private change procedure](#private-change-record-required-before-any-decision).
Keep the maintainer's continuing F1 approval. No live request, automatic
retry, scheduled deployment, public access or paid fallback.

#### Release inputs

The [production comparison](https://github.com/cdcavell/RCDS/compare/3d367a316954f78612895555a84ec48feec68e82...719f01203da90f42df920d1f1e411b4b78a07d48)
changes six Web files. DataAccess, DataProtection, ForwardedHeaders and
StartupSecurityPosture extensions and the two corresponding protection and
forwarding options changed. Projects, dependency locks, SDK selection,
build properties and shipped settings are unchanged. Reject both #522 and
the [previous replacement](#replacement-package-and-linux-rehearsal)
even if their retained bytes still match. Neither contains this implementation.

Windows SDK 10.0.405 passed locked restore, Release build with zero warnings
and all 2,162 tests without skips at `719f01203da90f42df920d1f1e411b4b78a07d48`.
The isolated Linux input is a Git bundle verified by cloning and resolving
that commit. Rehearsal script SHA-256
`fa8b96ec254d403aeb641ab8e276c1fb9d41cec88b29b0c211b4278156b9a882`.
Only the retained Linux ZIP from a successful run can be considered.
Rehash the ZIP and its root DLL, then hash UTF-8 lines of lowercase SHA-256,
two spaces, relative POSIX path and LF, sorted by path components. Reject
duplicate entries, secret indicators, runtime state or any mismatch.

#### Linux release evidence

The secondary laptop's WSL2 x64 run at 2026-12-31 19:59:40 UTC passed
locked restore and Release build with SDK 10.0.405. Polling and then
default watchers each passed 2,162 tests without skips. The site build
and 194 site tests passed. The retained #575 ZIP, DLL and manifest matched
the previous three hashes. Pin only this new framework-dependent package
(138 files, 143,386,210 unpacked bytes).

| Item | SHA-256 |
| --- | --- |
| release.zip | `414dcd71dccb9fe977c946e8b7e230c3872b2f4ea1c9bb9b449a20bff4bfec4e` |
| RCDS.Web.dll | `d4ebc2baacf1024ba51a3e502a012d38b56ae9bfce424112ea36fea39e1d1049` |
| Sorted publish manifest | `9aafcd61840ac800a7910d984ed263a40c8f13d572fedcf5a57cfc09cf7d8771` |

Archive inventory and rollback comparison passed. Filename and text
checks found no runtime files or recognized secret indicators. This
limited scan cannot exclude every embedded secret. Independently verify
the retained copy before use.

Both full-profile runs passed 31 MVC routes. Dependency loss produced
503 and recovery passed. Separately, restricted startup, restart and
rollback behind a synthetic loopback proxy passed liveness, readiness,
both clock fixtures, exact replay and expected 404 exclusion. Invalid
input and keyboard recovery passed. The worker refused conflicting PFX
settings and damaged runtime configuration. The full-profile database
and encrypted ring stayed unchanged during memory-only runs. These local
checks establish no Azure peer identity or isolation guarantee.

#### Private change decision

The local record binds the package, source and harness to two proposed full IDs
in the existing group. Names are unreserved. Protect the group, both
budgets, registrations, policies, grants and all pre-existing resources.
Refresh independent inventory before any future decision.

- One West Central US Linux F1 worker, Code .NET 10 x64, Production,
  framework-dependent `dotnet RCDS.Web.dll`. Apply the
  [strict proxy settings](#restricted-ingress-implementation-597) and
  [memory-only settings](#anonymous-trial-key-lifecycle-598). The anonymous
  RCDS-007 trial has no database, audit persistence, key ring or PFX.
  Full MVC, SQLite and encrypted disk keys are local controls only.
- Maintainer approval is recorded. No permitted sources, verified host,
  trusted peer, assigned publisher, independent recovery operator or
  observer on record for this window. No UTC start or expiry is booked.
  Require contacts, effective rights and trial-specific withdrawal authority
  before scheduling. The live deletion list is empty.
- For #575 and #576, stop on unresolved ingress, [regional policy and
  eligibility](#west-central-us-implementation-check-599), [billing evidence](#subscription-monitoring-and-owner-checks-600)
  or [containment](#containment-rehearsal-601). For #577 no cleanup is due.
  If separately cleared, T begins at first creation request including timeout.
  Follow [#596](#operating-rules-for-restricted-f1-596) and withdraw on any
  gap or by T+20 minutes. Verify removal by T+30. Preserve the plan during
  app removal and independently recheck ownership and attachments.

Return this hold to #595 for disposition. Retain the $8 monthly subscription
target including taxes and fees, $2 separate reserve and $0 incremental trial cost.

Prepared by OpenAI Codex.

### Disposable trial outcome (#603)

**2026-12-31 20:09 UTC · Stopped before the first request.** The
[merged #602 decision](#implementation-candidate-602) blocks allocation.
The private record confirmed no UTC window, permitted sources, designated
publisher, independent recovery operator or observer. The deletion list
was empty. The maintainer's continuing F1 approval stands. The review
time above is not a trial start.

No Azure creation request was sent, including partial or timed-out
requests. We made no access changes, uploads or endpoint probes.
The changes from the rehearsed source `719f012` through `b369d35` were
confined to this document and the changelog. The Linux rehearsal remains
local evidence only.

#### Evidence for #595 and earlier issues

| Issue | Reason for stopping and outstanding live checks |
| --- | --- |
| #516 | [Regional eligibility](#west-central-us-implementation-check-599) and inherited policy remain unresolved. No immediate inventory, identity, access, clock or meter refresh. West Central US Linux F1 allocation, one worker, .NET 10 patch and dependencies remain untested. |
| #518 | [Peer trust](#restricted-ingress-implementation-597) remains unverified. No hosted TLS, single query-preserving redirect, two-client separation or spoof rejection checks ran. |
| #519 | [Initial isolation and recovery](#containment-rehearsal-601) remain unproven. No excluded-source app or SCM denial, temporary publishing, revocation or post-restart denial test ran. Hosted memory-only key handling and residual log retention remain unverified. Never probe to discover initial protection. |
| #576 | No operator admission or hosted health, exact clock fixtures, invalid input, keyboard recovery, restart, route denial or database and audit write checks ran. |
| #521 | [Billing evidence](#subscription-monitoring-and-owner-checks-600) remains incomplete. No delivery, probe, five-minute or shutdown samples exist. No live stop response was demonstrated. |
| #577 | No trial clock started. The minute-20 containment and minute-30 independent removal checks never became due. No trial grants or resources require withdrawal. Preserve the existing group and both budgets. |

No trial reconciliation period opened. This makes no claim about current
subscription charges. Retain the $8 monthly whole-subscription target
including taxes and fees, $2 separate reserve and $0 incremental trial
cost requirement. Return this outcome to [#595](https://github.com/cdcavell/RCDS/issues/595)
for disposition without automatic retry, paid fallback, public testing
or conversion to continuing service.

Prepared by OpenAI Codex.

## Restricted trial preflight (#576)

**Stopped before creation at the 2026-12-31 14:08 UTC review.**
The [written decision on #570](https://github.com/cdcavell/RCDS/issues/570#issuecomment-8256039580)
and [merged #575 review](#trial-readiness-review-575) approve the configuration
and retain the allocation hold. No later scoped trial decision was recorded
on the parent at review. The operator could not establish a start time,
expiry, independent removal access or concurrent withdrawal coverage.
No creation request was sent, even for a plan alone. The 30-minute clock
never started. No delivery, grant, probe, restart, billing change or
withdrawal was attempted. No trial resources were created by this review.

### Preflight evidence

| Required before the first request | Result |
| --- | --- |
| Approved window and recovery team | **Blocked.** The [private change record](#private-change-record-required-before-any-decision) lacks confirmed staffing, independent denial and removal authority, emergency contacts and a UTC window. Remaining time cannot be computed. |
| Protected inventory and billing baseline | **Unverified.** The [regional readback](#regional-qualification-before-allocation-571) and [billing review](#monthly-cost-qualification-574) are historical. No fresh precreation inventory or complete five-minute meter baseline was obtained. The prior zero forecast cannot establish $0 trial exposure or the $8 monthly subscription limit including taxes and fees. Preserve the $2 reserve. |
| Pinned package | **Unverified.** The shared drive search found no release.zip. The [#522 digest record](#corrected-candidate-rehearsal-522) cannot verify retained bytes. The diff from the pinned source through [#583](https://github.com/cdcavell/RCDS/commit/d0fc83aeecc804f4dfcfcbdb510dc01190a2a6bd) covers documentation, bibliography, changelog and two web test files. No substitute package was built for delivery. |
| Initial isolation and trust | **Blocked.** [#573](#f1-isolation-and-custody-qualification-573) leaves initial denial and private certificate custody unresolved. [#572](#trusted-path-qualification-572) lacks an exclusive stable forwarding peer and guaranteed caller-header replacement. Do not create a site to discover these properties. |

### Local control and unexecuted Azure checks

On Windows the focused [restricted MVC test](../tests/RCDS.Web.Tests/Laboratory/LaboratoryTrialTests.cs)
passed in Release. The test host returned 200 for RCDS-007, its stylesheet
and both health routes without issuing cookies. It checked empty 404s for
excluded paths, rejection of request bodies and oversized queries, and
validation of an out-of-range clock reading. These results apply only to
the local test host.

| Hosted checkpoint | Status and evidence still needed |
| --- | --- |
| [#516](https://github.com/cdcavell/RCDS/issues/516) allocation | **Untested.** Actual West Central US placement, one Linux F1 worker, SKU, runtime patch and effective defaults. |
| [#519](https://github.com/cdcavell/RCDS/issues/519) admission and delivery | **Untested.** Independent platform denial on app and SCM from excluded sources, temporary publisher-only SCM access, verified ZIP delivery, grant revocation and repeated denial before operator access. |
| [#518](https://github.com/cdcavell/RCDS/issues/518) operator traffic | **Untested.** HTTPS certificate and redirect, two-client separation, forwarding integrity, liveness, readiness, both clock fixtures, invalid input, keyboard recovery, dependency recovery and restart. |
| [#521](https://github.com/cdcavell/RCDS/issues/521) observations | **No samples.** No before-delivery, post-probe, five-minute or shutdown UTC observations exist. Leave usage and charge deltas unknown. |

Do not retry automatically. Reopen the [ordered checklist](#ordered-checks-for-a-future-authorized-operator)
only with cleared prerequisites, verified bytes, explicit time-limited
authorization and concurrent withdrawal readiness. For any future run,
count partial creation from the first request. Withdraw immediately on a
stop condition, begin by minute 20 and finish by minute 30 without extension.
Keep [#576](https://github.com/cdcavell/RCDS/issues/576) blocked pending
disposition. Prepared by OpenAI Codex.

### Restricted trial recheck after #591

**2026-12-31, 16:10 UTC · Stop before creation.** The
[maintainer's continuing F1 approval](#continuing-hosting-decision-578)
stands, including acceptance of an uncertain $8 monthly total with tax
and fees. Preserve the separate $2 reserve and zero incremental trial
cost. The [replacement review](#candidate-review-after-production-changes-575)
still defers a timed trial. No verified UTC window, independent removal
session, observer or concurrent withdrawal coverage was available.
Remaining authorized time could not be established. No creation request
was sent, so neither the 20-minute withdrawal deadline nor the 30-minute
expiry started.

**Retained package verified.** This supersedes the earlier missing ZIP
finding for the replacement only. The release check read the retained
archive without executing it. Its companion report matched the shared
Linux report byte for byte. Independent SHA-256 checks of the ZIP, web DLL
and sorted per-file manifest matched the [three recorded digests](#replacement-package-and-linux-rehearsal).
All 138 entries were distinct ignoring case and totaled 143,382,742
uncompressed bytes. The runtime configuration requests Microsoft.NETCore.App
and Microsoft.AspNetCore.App 10.0.0. The Linux report records patch 10.0.16.
Neither establishes the installed Azure patch. The [merge comparison](https://github.com/cdcavell/RCDS/compare/3d367a316954f78612895555a84ec48feec68e82...017a28fa0cee1b9257576574e7f8f63ea7adb460)
contains only documentation and changelog changes. Keep the verified bytes
pinned and repeat the digest comparison immediately before any delivery.

**Local regression coverage.** The [restricted MVC test](../tests/RCDS.Web.Tests/Laboratory/LaboratoryTrialTests.cs)
uses two fresh database-free test hosts with auditing disabled. On each
it submits an out-of-range reading, requires no reproduction record, then
checks exactly one complete record against each fixed clock fixture with
no error carried forward or cookie issued. A fresh test host does not
exercise an App Service recycle.

| Owner | Hosted evidence still absent |
| --- | --- |
| [#516](#regional-evidence-after-deployment-approval-571) | No fresh allocation baseline. Inherited policy and Linux quota remain unresolved. Placement, SKU, worker count and runtime are untested. |
| [#519](#isolation-and-key-custody-after-approval-573) | Initial app and SCM denial, custody and independent removal remain unverified. No authorized-source probe, publisher grant, upload, revocation or repeated denial took place. |
| [#518](#trusted-peer-review-after-deployment-approval-572) | No trusted path was established. Hosted HTTPS, client separation, health, both fixtures, invalid input, recovery and restart remain untested. |
| [#521](#monthly-worksheet-after-deployment-approval-574) | No fresh complete meter baseline or five-minute coverage. No pre-upload, post-probe, periodic or shutdown readings exist. No trial ran to reconcile. |

Keep [#576](https://github.com/cdcavell/RCDS/issues/576) open. Do not retry
automatically. Any future scoped run must track partial creation from the
first request and withdraw immediately on failed checks, drift, exposure,
any charge, unexpected meters, stale readings, half quota or expiry.
Never extend the window.

Prepared by OpenAI Codex.

## Withdrawal review (#577)

**2026-12-31, 14:19 UTC · No withdrawal or trial reconciliation required.**
The [#576 preflight](#restricted-trial-preflight-576)
stopped at 14:08 UTC before the first creation request. The trial ledger
therefore has no resource IDs, grants, upload or worker to withdraw.
Neither deadline started. No Azure changes were made during this review.
Keep [#577](https://github.com/cdcavell/RCDS/issues/577) open for independent
operator readiness before any future trial.

| Read-only portal observation | Limit of the evidence |
| --- | --- |
| RCDS subscription Resources showed 0 of 0 across all groups, types and locations. The existing South Central US group view showed no deployments and 0 of 0 resources. | Consistent with no allocation. Both views used the same session. There was no independent operator or exact trial ID to check. |
| Subscription Activity log showed no events in the last six hours, including the preflight. | No trial access or secrets were issued by this run. The log alone cannot establish absence of inherited access, retained secrets or external paid destinations. |
| Overview displayed current cost and forecast of USD 0.00 with no active resource reporting usage. Cost alerts showed none. Billing profile invoices showed none in the last 12 months. | No settled quantities, tax breakdown or coverage through month end were available. |

### Withdrawal conditions for a future authorized trial

Apply the [#523 rehearsal](#operator-only-withdrawal-rehearsal-523) before
any request. The current deletion allowlist is empty. Privately record the
baseline and exact intended IDs for one West Central US Linux F1 plan and
one Code app. Exclude the existing group, registration, budget, policies,
standing assignments and unrelated assets. Require a second operator to
verify effective denial, revocation, stop and deletion rights, check locks
and acknowledge independent UTC alarms and a reachable escalation contact.
Those checks remain outstanding.

1. Start both alarms on the first creation request, even on timeout. For
   partial creation, reconcile pending operations and exact IDs against
   the baseline. A plan alone still needs removal. A failed upload still
   requires containment. Never retry creation or infer ownership from names.
2. On any stop or by minute 20, deny app and SCM access, revoke temporary
   publisher and operator grants, verify denial and stop the worker.
   Remove the verified trial app, then its dedicated empty plan and any
   confirmed trial-only dependencies. Preserve anything of uncertain ownership.
3. By minute 30, have the independent operator compare a fresh subscription
   inventory with direct management reads for every recorded ID. Check
   pending operations, access rules, role grants, credentials, retained
   packages, logs and paid sinks. Record UTC outcomes privately. A denied
   read, stale listing or pending deletion leaves absence unresolved.
   Escalate immediately to the maintainer and billing owner for unexpected
   assets, failed containment, unresolved deletion, missed deadlines or
   cost discrepancies. Continue containment and reconciliation across
   month boundaries without extending the trial.

### Billing handoff to [#521](https://github.com/cdcavell/RCDS/issues/521)

**Trial delta and settlement are not applicable.** No creation request
means no trial interval, daily follow-up or invoice to await for this run.
The subscription-wide margin remains a separate preflight question under
[#574](#monthly-cost-qualification-574).

Only if a future trial starts, the billing owner must reconcile daily
meter quantities and rates against the baseline, separate unrelated usage,
and include fees, taxes and later corrections through settlement and the
next invoice. Record coverage dates and report USD 8 less the entire
subscription total and the separately attributable trial change to #521.
Preserve USD 2 of headroom and require USD 0 incremental cost for every
affected month. No paid fallback or public access.

Prepared by OpenAI Codex.

### Withdrawal preflight after #592

**2026-12-31, 16:20 UTC · Inactive.** The [#576 recheck](#restricted-trial-recheck-after-591)
verified the replacement ZIP and stopped before creation. The live deletion
allowlist remains empty. No withdrawal deadlines, trial usage period or
trial invoice reconciliation apply. No Azure action was taken. Keep
[#577](https://github.com/cdcavell/RCDS/issues/577) open for independent
operator verification. The [deployment approval](#continuing-hosting-decision-578)
stands.

#### Protect the plan during app removal

This corrects the app-then-plan sequence in the [#523 rehearsal](#mock-inventory-and-incident-decisions)
and the [withdrawal checklist](#withdrawal-conditions-for-a-future-authorized-trial).
The [Web Apps Delete API, 2025-05-01, URI parameters](https://learn.microsoft.com/en-us/rest/api/appservice/web-apps/delete?view=rest-appservice-2025-05-01)
can remove an empty plan as part of deleting the app. **Require an explicit
`deleteEmptyServerFarm=false`** on any future app deletion through this API.
Reject tooling that cannot demonstrate equivalent preservation before the
trial starts. Do not infer plan ownership from the app association.

1. Before creation, privately bind the approved site and plan IDs to the
   operation record. Exclude the existing group, all baseline IDs, roles,
   policies, provider registration and budget. Freeze unrelated changes
   during cleanup. Start independent alarms on the first request, even
   when the response times out.
2. On a stop or by minute 20, deny app and SCM, remove exceptions and
   revoke trial-only grants. Verify denial with the prior sessions and
   stop the worker. A failed upload still requires these steps. Escalate
   any failure immediately and continue safe containment.
3. Remove only the confirmed trial app with plan preservation. Wait for
   pending operations to settle. If only the plan was created, skip the
   app operation once absence is established. A timeout or denied read
   cannot establish absence.
4. Independently reread the exact plan and its attachments across groups.
   Compare its creation record with the baseline and confirm no concurrent
   changes. Only a verified, new, empty trial plan qualifies for the
   [separate plan operation](https://learn.microsoft.com/en-us/rest/api/appservice/app-service-plans/delete?view=rest-appservice-2025-05-01).
   Preserve and escalate any ambiguous or shared plan. Never delete the group.
5. By minute 30 compare fresh independent inventory and authorized reads
   of each ID. Require completed operations, absent trial IDs, unchanged
   protected assets and no outstanding grants, credentials, secrets,
   archives, paid destinations or unexpected resources. Apply the
   [log retention review](#isolation-and-key-custody-after-approval-573)
   separately. Escalate discrepancies or missed deadlines immediately.
   Continue cleanup across month boundaries without extending the trial.

#### Independent operator evidence

Use the [Microsoft.Web operations table](https://learn.microsoft.com/en-us/azure/role-based-access-control/permissions/web-and-mobile)
and [Microsoft.Authorization operations table](https://learn.microsoft.com/en-us/azure/role-based-access-control/permissions/management-and-governance)
as checks on existing effective permissions. These are not role grants.

| Scope | Private evidence required with publisher access unavailable |
| --- | --- |
| App and SCM | Verify Microsoft.Web site and site configuration read/write permissions for network denial and both rule sets, plus `sites/stop/Action` and `sites/Delete`. |
| Trial grant | For temporary Azure RBAC assignments verify `Microsoft.Authorization/roleAssignments/delete` at the assignment scope and a separate readback of effective revocation. |
| Plan and inventory | Verify `Microsoft.Web/serverfarms/Read` and `Microsoft.Web/serverfarms/Delete`, complete attachment visibility, independent inventory reads, applicable locks and denies. |

**Unknown for all three scopes.** The original operator's Owner role does
not establish alternate access. Record named operators, separate observer,
reachable escalation contacts, UTC alarms and evidence of access surviving
publisher expiry in the [private record](#private-change-record-required-before-any-decision).
No live deletion rehearsal was performed.

**Offline check.** Nine synthetic decisions covered an inactive run,
three eligible plan reviews (settled partial creation, failed upload after
containment and minute-20 withdrawal) and five holds (unsettled request,
missing preservation control, baseline plan, late attachment and lock).
Eligibility assumes verified ownership, empty inventory of attachments
and effective removal rights. No case establishes actual service behavior.

For any future trial the billing owner must use the
[updated #574 worksheet](#monthly-worksheet-after-deployment-approval-574)
daily through settlement, the next invoice and later corrections. Report
the trial delta and $8 less the whole subscription total including tax and
fees to [#521](https://github.com/cdcavell/RCDS/issues/521) for each affected
month. Preserve $2 outside the target. Escalate any trial charge, forecast
overrun or discrepancy immediately. Leave incomplete totals unknown.

Prepared by OpenAI Codex.

### Containment rehearsal (#601)

**2026-12-31 · Hold allocation.** For [#595](https://github.com/cdcavell/RCDS/issues/595),
the maintainer's F1 approval stands. This offline review grants no access.
The live deletion list is empty. Keep the [#596 scope and clock](#operating-rules-for-restricted-f1-596),
the $8 whole-subscription monthly target including taxes and fees, $2 outside
it and $0 incremental trial cost. No public release or paid fallback.

#### Creation contract for review

One West Central US Linux F1 plan and one Linux Code .NET 10 x64 site in
the existing group. Use the database-free anonymous MVC RCDS-007 profile
with explicit memory-only keys. Require these values from first visibility
through retries, timeouts and failed child writes.

| Site or child | Required initial state |
| --- | --- |
| Site properties | `publicNetworkAccess=Disabled`, `httpsOnly=true`, exact new plan ID |
| siteConfig | `ftpsState=Disabled`, empty app and SCM restriction lists, `ipSecurityRestrictionsDefaultAction=Deny`, `scmIpSecurityRestrictionsDefaultAction=Deny`, `scmIpSecurityRestrictionsUseMain=false` |
| basicPublishingCredentialsPolicies | Both `ftp` and `scm` children have `allow=false` |

Microsoft documents [app access and unmatched rules](https://learn.microsoft.com/en-us/azure/app-service/overview-access-restrictions#site-access)
and [separate basic publishing policies](https://learn.microsoft.com/en-us/azure/app-service/configure-basic-auth-disable).
Neither establishes atomic protection through child failure. A successful
final read cannot exclude earlier exposure. For #519 and #573 require a
provider guarantee covering every transition before creation. Reject
create-then-harden and any unknown default.

#### Exclusive access windows

Keep networking disabled while staging a single approved fixed source
on SCM only. Require independently enforced UTC expiry of both the source
exception and site-scoped Entra publishing permission, even if the publisher
disconnects. Expire before T+20. No enforcement mechanism or effective
permission test has been verified. Keep both windows closed.

Before any future opening, verify app denial and SCM denial from another
source, then repeat after enabling the restricted endpoint. Permit only the
reviewed ZIP via [Kudu bearer upload](https://learn.microsoft.com/en-us/azure/app-service/deploy-zip#deploy-a-zip-package).
Check effective and inherited access for the publisher, including denial of
configuration changes, credentials retrieval, role assignment and deletion.
Reject broader access. Disable networking, remove the rule and grant,
and replay the old session against a harmless protected read previously
allowed. Require explicit denial and independent rights readback. A timeout
is inconclusive. Only then consider a separate expiring app-only operator
source with SCM denied. Never reopen after failed upload or expiry.

#### Independent recovery and evidence

Use the [corrected procedure](#withdrawal-preflight-after-592) and its
rights matrix. Privately record the publisher, independent recovery operator
and separate observer, contacts, distinct devices and authentication,
UTC alarms and acknowledgements before T. Demonstrate recovery without
publisher or worker access, including inherited denies, locks, both surface
controls, grant revocation, stop and exact removal rights. No personnel
record, independent demonstration or observer attestation was available.
Start T on first creation request even on timeout. Stop immediately on any
gap, begin withdrawal by T+20 and verify removal by T+30. Escalate failed
containment immediately while continuing safe actions.

Run `python -m unittest discover -s eng/laboratory -p test_f1_containment.py -v`.
The [synthetic rehearsal](../eng/laboratory/test_f1_containment.py) assumes
successful containment for removal cases. It checks settled plan-only
creation, failed upload, expiry, child failure, unresolved timeout, locks,
unknown IDs and a late cross-group attachment. Preserve the group, both
budgets and all baseline assets. Require `deleteEmptyServerFarm=false`
and a fresh ownership and attachment check before separate plan removal.
For #523 and #577 these are simulated decisions only. Real denial, race
exclusion and elapsed cleanup time remain untested.

| Material and copies | Proposed readers and disposal |
| --- | --- |
| App output, requests, platform diagnostics and crash files | Operator only. Disable optional capture and exports. Keep counts and status only. Verify platform access and residual copies. |
| Deployment history, ZIP, extracted files and local staging | Publisher and recovery operator. Remove temporary copies on withdrawal, retain only reviewed digest and outcome. Check service-side history separately. |
| Memory keys, bearer tokens and session caches | Worker or issuing principal only. No key export, dumps or token transcripts. Stop worker, revoke grants, clear caches and verify denial. |
| Management activity, billing and observer notes | Authorized administrators, billing owner and observer by duty. Redact identifiers, addresses, headers and payloads before sharing. Keep minimal private evidence through settlement and corrections, then dispose subject to required retention. |

Provider records may outlive removal. Actual readers, retention periods,
copies and disposal remain unverified. Require independent inventory of
diagnostic settings, inherited exports, workspaces, storage, monitoring
and billing before and after the window. No paid sink is permitted and
absence is unproven. Keep #601 open alongside the unresolved proxy,
eligibility and billing checks in #597–#600.

Prepared by OpenAI Codex.

#### Recovery and isolation recheck (#601)

**2026-12-31 UTC after #616.** The maintainer confirmed an independent
recovery operator and separate observer. **Recovery access is untested.**
This updates the staffing observation above. Keep contacts, identities,
UTC alarms and acknowledgements private. No grant, provisioning, endpoint
probe, deletion or change to the restricted approval occurred.

| Acceptance item | Corrective work and remaining evidence |
| --- | --- |
| Initial isolation | The [offline tests](../eng/laboratory/test_f1_containment.py) now reject missing settings, unsafe intermediate states and a failed publishing policy child even when a later snapshot passes. The [site API](https://learn.microsoft.com/en-us/rest/api/appservice/web-apps/create-or-update?view=rest-appservice-2025-05-01) exposes configuration fields. It supplies no verified guarantee here of atomic denial across the two child policies. Require provider evidence before creation. |
| Temporary publication | The model rejects unknown revocation and non-Boolean evidence for expiry enforcement and old-session denial. [Kudu permissions](https://learn.microsoft.com/en-us/azure/app-service/resources-kudu) identify Microsoft.Web/sites/publish/Action for Entra access. That action alone cannot demonstrate ZIP-only privilege, source expiry or revocation. The publisher must verify effective scope, enforced expiry and denial of the previous session before operator access. |
| Recovery | For the [inherited delete control](#correction-to-the-portal-policy-observation), the independent operator must demonstrate qualifying authentication and effective rights for both planned IDs. The observer records separate results for denial, revocation, stop and removal. Confirm the session survives publisher loss. A role name or empty lock list is insufficient. |
| Withdrawal | Offline tests hold app removal on absent policy evidence while still modeling a worker stop. Require fresh plan-specific evidence after the app operation or plan-only creation. A lost observer, unknown lock or app-only evidence blocks plan removal. Retain the [plan preservation and attachment checks](#withdrawal-preflight-after-592). Real timing and rights remain untested. |
| Retention and sinks | At 21:19 UTC, subscription GETs returned zero diagnostic settings (2021-05-01-preview), legacy log profiles (2016-03-01) and visible resources. Subscription and group lock lists were empty. This establishes the visible baseline only. Future resource exports, inherited changes, actual readers and costs remain unverified. |

Microsoft documents [90 days of default Activity Log retention](https://learn.microsoft.com/en-us/azure/azure-monitor/fundamentals/activity-log)
without an entry charge. Treat those events as residual after removal.
[Resource Manager deployment history](https://learn.microsoft.com/en-us/azure/azure-resource-manager/templates/deployment-history-deletions)
is separate from Kudu deployment copies. Count-based pruning supplies no
disposal date. Do not put credentials in deployment outputs or publish
raw logs. Recheck destinations and retention before any authorized window.

For #519, #573 and #577, retain the [#604 stop](#restricted-f1-disposition-604).
No paid sink, public release or automatic retry. The $8 monthly target
includes taxes and fees, with $2 separate and $0 incremental trial cost.

Prepared by OpenAI Codex from maintainer confirmation, read-only checks
and synthetic rehearsals.

## Continuing hosting decision (#578)

**2026-12-31 · Maintainer decision for continuing hosting**

“I approve and authorize the F1 configuration for continuing hosting.”

The maintainer subsequently **approved deployment of the F1 configuration**
and explicitly accepted that the USD 8 monthly target including tax cannot
be guaranteed. This extends the [configuration approval](#trial-readiness-review-575)
and supersedes the requirement to guarantee the cost ceiling before deployment.
Keep tracking actual costs and escalate any forecast or actual overrun.
The remaining [#578 stop conditions](https://github.com/cdcavell/RCDS/issues/578)
on isolation, key custody and independent cleanup still apply. Resolve them
before execution. The [#576 preflight](#restricted-trial-preflight-576) stopped before
creation at 14:08 UTC. The operator skipped the hosted trial. No hosted
result exists even for the proposed database-free RCDS-007 profile.
This decision under [#570](https://github.com/cdcavell/RCDS/issues/570)
does not extend to other explorers. Local MVC, persistence, Pages and
research status remain unchanged.

### Evidence and outstanding work on 2026-12-31

Keep each issue open. The owners below must resolve prerequisites before
allocation and reserve host observations for a separately authorized trial.

| Issue and owner | Evidence and decision | Deferred hosted checks |
| --- | --- | --- |
| [#516](https://github.com/cdcavell/RCDS/issues/516) · Subscription administrator | [#571](#regional-qualification-before-allocation-571) confirmed Microsoft.Web registration and no visible policy assignments at subscription and group scopes. Defer until inherited policy coverage and West Central US Linux F1 capacity are verified. | Check placement, effective SKU, one worker, runtime patch and included allowances. |
| [#518](https://github.com/cdcavell/RCDS/issues/518) · Network and application owners | [#572](#trusted-path-qualification-572) rejected the proposed trust boundary. Establish an exclusive stable peer, hop count and replacement of caller-supplied forwarding headers. | Verify TLS, redirects and distinct client identities through the actual proxy. |
| [#519](https://github.com/cdcavell/RCDS/issues/519) · Security and recovery owners | [#573](#f1-isolation-and-custody-qualification-573) found the integrated certificate option unsuitable for F1. Local key recovery cannot establish hosted custody. Resolve initial app and SCM denial, private delivery, renewal and log disposal. | Verify excluded-client denial, publisher revocation, access separation and recovery after restart. |
| [#521](https://github.com/cdcavell/RCDS/issues/521) · Billing owner | [#574](#monthly-cost-qualification-574) lacked five-minute visibility. Estimate exposure through failed cleanup and verify alert delivery. The maintainer accepts the uncertain maximum. | Measure subscription usage against a fresh baseline and reconcile any actual trial through settlement. |

The local Windows MVC test passed route, health, input and exclusion
checks. The release owner still needs to verify the retained [#522 ZIP](#corrected-candidate-rehearsal-522)
against its recorded digest or qualify a replacement. The independent
cleanup operator must confirm effective removal rights, staffing, alarms
and escalation before a timed run.

At 14:19 UTC the [#577 review](#withdrawal-review-577) found zero listed
resources. Withdrawal, incremental trial charges and trial tax reconciliation
were **inapplicable**. Independent deletion remains untested. The portal's
USD 0.00 snapshot leaves the monthly maximum, subscription tax and fees,
and remaining margin (USD 8 less all charges) **unknown**. Keep USD 2
in reserve outside the target and require zero incremental trial cost.

### Consequences of continuing operation

Sustained traffic could exhaust shared quotas and interrupt service or
increase transfer costs. Suspend access on quota or cost risk without
paid fallback. Expired certificates or lost keys could prevent recovery.
Require tested renewal, revocation and restoration before service resumes.
Failed withdrawal could prolong exposure and charges across billing periods.
Escalate immediately and continue containment and billing checks until
resolved. A short successful trial could not establish these long-term bounds.

The written approval above covers continuing operation of the specified
F1 resources only. Public release requires separate written authorization.
Closing #570 grants no additional rights.

Prepared by OpenAI Codex.

### Corrective review after #593

**2026-12-31, 16:32 UTC · Deployment approved, execution deferred.**
The [maintainer decision](#continuing-hosting-decision-578) stands. The
[closed parent #570](https://github.com/cdcavell/RCDS/issues/570) records
approval for continuing operation of one West Central US Linux Code
.NET 10 Free F1 worker and one database-free RCDS-007 app. The maintainer
accepted the risk of exceeding the $8 monthly target including tax and fees.
Public release still requires separate written approval. This follow-up to
[#578](https://github.com/cdcavell/RCDS/issues/578) updates the evidence
through [#593](https://github.com/cdcavell/RCDS/pull/593) without reopening
either decision.

**Package verification resolved.** The [#575 Linux rehearsal](#replacement-package-and-linux-rehearsal)
replaced the obsolete #522 candidate. This review independently repeated
the [#576 archive checks](#restricted-trial-recheck-after-591). The retained
ZIP, DLL and 138-file manifest matched. The [diff from the pinned source](https://github.com/cdcavell/RCDS/compare/3d367a316954f78612895555a84ec48feec68e82...2aa98a1660f7b6016450a815852f808784805082)
contains only tests and documentation. The release operator should verify
those same bytes at delivery. The 31-route rehearsal covered local MVC
parity only. The restricted checks covered RCDS-007 only. Neither supplies
hosted evidence for any explorer.

| Open issue and owner | Evidence from 2026-12-31 | Required before execution |
| --- | --- | --- |
| [#516](https://github.com/cdcavell/RCDS/issues/516) · Subscription administrator | [#571 portal review](#regional-evidence-after-deployment-approval-571) confirmed registration and 0 of 30 F1 workers used. The Linux filter returned no data. | Confirm effective inherited policy, Linux-specific availability and absence of forced paid dependencies. The quota display reserves no capacity. |
| [#518](https://github.com/cdcavell/RCDS/issues/518) · Network and application owners | [#572 local tests](#trusted-peer-review-after-deployment-approval-572) now reject ambiguous peer addresses. | Establish the stable proxy identity, exclusive worker path and replacement of caller headers before admitting traffic. |
| [#519](https://github.com/cdcavell/RCDS/issues/519) · Security and recovery owners | [#573 startup tests](#isolation-and-key-custody-after-approval-573) reject expired and future certificates. Integrated certificate upload fails the F1 requirement and Website Contributor grants too much access. | Establish app and SCM denial from creation, narrow publishing rights, protected key delivery, renewal, recovery and verified log disposal. |
| [#521](https://github.com/cdcavell/RCDS/issues/521) · Billing owner | [#574 worksheet](#monthly-worksheet-after-deployment-approval-574) covers transfer and delayed removal. Five-minute visibility failed. | Verify billing file access and alert delivery. For a timed trial require fresh meter coverage and zero incremental cost. Preserve $2 outside the target. No paid fallback. |

**Trial disposition.** The [#575 review](#candidate-review-after-production-changes-575)
deferred the timed trial. At 16:10 UTC [#576](https://github.com/cdcavell/RCDS/issues/576)
stopped before creation. At 16:20 UTC [#577](#withdrawal-preflight-after-592)
recorded an empty deletion allowlist. The independent operator and observer
still need to verify access during publisher loss, plan preservation,
emergency contacts and a staffed UTC window. Nine offline decisions
cannot demonstrate actual removal. No trial cleanup, incremental trial
charges or trial tax reconciliation apply. Whole-subscription maximum,
actual tax and fees, and remaining margin are unknown.

After prerequisites are met, verify placement, runtime and denial on the
closed host before delivery. During a scoped window check revocation,
HTTPS, client separation, fixtures, health, restart and meters. Continuous
traffic could exhaust quota or raise transfer charges. Suspend access
on drift, test recovery before certificate expiry and escalate failed
withdrawal immediately across billing periods. Local MVC, persistence,
Pages and research status remain unchanged.

Prepared by OpenAI Codex.

## Restricted F1 disposition (#604)

**2026-12-31 UTC · Keep MVC local.** The [#603 stop](#disposable-trial-outcome-603)
occurred before any creation request. No cleanup is outstanding, and no
removal was demonstrated. The successful trial and confirmed removal
required for persistent operation never occurred. No deployment, retry,
new qualification cycle or paid substitute is scheduled.

The [#570 decision record](https://github.com/cdcavell/RCDS/issues/570)
and [#578 approval](#continuing-hosting-decision-578) stand. The maintainer
accepted cost uncertainty for continuing restricted F1 hosting. Scope remains
one West Central US Linux F1 worker, .NET 10 x64 and anonymous database-free
MVC RCDS-007 only. The [pinned #602 package and hashes](#linux-release-evidence)
passed local Linux tests. They establish nothing about Azure execution,
other explorers or research status. Public access requires separate written
authorization.

### Original acceptance results

Columns follow the four checkboxes of each original issue in order.
The links below give the evidence and the remaining owner responsibilities
for [#595](https://github.com/cdcavell/RCDS/issues/595).

| Issue | 1 | 2 | 3 | 4 |
| --- | --- | --- | --- | --- |
| [#516](https://github.com/cdcavell/RCDS/issues/516) | Registration confirmed, inherited policy and Linux quota unknown. | Linux Code .NET 10 listed, installed patch and default HTTPS untested. | Limits documented, effective placement unknown. | Hold for offer and policy evidence. |
| [#518](https://github.com/cdcavell/RCDS/issues/518) | Edge path modeled, peer exclusivity unknown. | Synthetic proxy tests passed. | Local checks only, hosted redirect, cookie and client separation untested. | Conditional settings documented, real values missing. |
| [#519](https://github.com/cdcavell/RCDS/issues/519) | Surface map available, initial denial unproven. | #598 replaces persistent keys only for the anonymous trial. | Local route checks passed, hosted cookies and log handling unknown. Database audit retention excluded by decision. | Residual risks assigned below. |
| [#521](https://github.com/cdcavell/RCDS/issues/521) | Scenarios documented, total unknown. | Quota limits do not establish a bill ceiling. #596 replaces the guarantee with a target. | Budget readback passed, delivery and invoice evidence missing. | Monitoring procedure ready, no trial baseline or settlement due. |
| [#571](https://github.com/cdcavell/RCDS/issues/571) | Root policy, denies, locks and effective rights incomplete. | Registered, 0 of 30 is OS-neutral. Linux and separate plan capacity unknown. | Offer documented, reject paid defaults. Forced dependencies unknown. | #516 remains blocked. |
| [#572](https://github.com/cdcavell/RCDS/issues/572) | Authoritative peer and header contract missing. | Strict single-hop configuration tested locally. | Two-client and spoof checks pending on a restricted host. | Establish trust before allocation, verify actual routing only afterwards. |
| [#573](https://github.com/cdcavell/RCDS/issues/573) | No guarantee of denial during partial creation. | Entra ZIP sequence documented, expiry and revocation unproven. | Memory-only trial tested, platform TLS and continuing custody unresolved. | Inventory drafted, actual readers, residual retention and sink costs unknown. |
| [#574](https://github.com/cdcavell/RCDS/issues/574) | Monthly scenarios including failed removal documented. | Maximum and margin unknown. #596 supersedes hard-cap requirement. | Five-minute operations and daily billing replace five-minute billing completeness. Delivery and coverage unverified. | Worksheet and reconciliation procedure available to #521. |
| [#575](https://github.com/cdcavell/RCDS/issues/575) | Preconditions fail as recorded below. | #602 supersedes both old packages after drift and successful local retesting. | Independent rehearsal and staffed window missing. | Continuing approval stands, #602 recorded a blocked trial without an expiry or live authority. |
| [#576](https://github.com/cdcavell/RCDS/issues/576) | Readiness failed before creation. | No deployed SKU, denial or upload checks. | No operator traffic or hosted MVC checks. | No live monitoring window. #603 recorded the stop. |
| [#577](https://github.com/cdcavell/RCDS/issues/577) | Offline withdrawal tested, independent rights and staffing unverified. | No containment deadline started. | No removal due or demonstrated. | No trial charges to reconcile. Subscription billing follow-up remains separate. |

### Evidence and operating responsibilities

These are role assignments for follow-up. No staffed window is implied.

- **Subscription owner (#516, #571, #599).** The [offer review](#west-central-us-implementation-check-599)
  distinguishes catalog support from effective eligibility. Obtain inherited
  policy, exemptions, locks, permissions and West Central US Linux F1
  capacity evidence. Confirm included dependencies before any request.
- **Network owner (#518, #572, #597).** Obtain a supported exclusive
  immediate peer and authoritative header replacement contract. Without
  it the app cannot trust client identity. Use the [exact proxy settings](#candidate-configuration-for-one-verified-hop)
  only with verified values. Hosted TLS, denial and redirect tests cannot
  substitute for this prerequisite.
- **Security owner and publisher (#519, #573, #598, #601).** Documented
  [access controls and publishing policies](#creation-contract-for-review)
  describe configurable states. Require provider evidence covering failed
  child writes, enforceable expiry, least privilege and session revocation.
  The [trial key profile](#anonymous-trial-key-lifecycle-598) discards
  protected data on restart. Never recover it from disk. Before continuing
  service establish key recovery or explicitly approve stateless restart,
  assign TLS renewal and verify redaction, readers, retention, disposal
  and absence of paid exports.
- **Billing owner (#521, #574, #600).** The [saved budget review](#subscription-monitoring-and-owner-checks-600)
  observed $0 posted month to date without a usage file or invoice.
  The [worksheet](#monthly-worksheet-after-deployment-approval-574) cannot
  establish maximum or actual all-in cost. **Margin unknown** until $8
  less the whole subscription total including taxes and fees can be
  calculated. Keep $2 separate and require $0 incremental trial cost.
  Verify delivery, renew the monthly budget before end-2027 and preserve
  the annual one. Check costs daily during operation and through settlement
  after withdrawal. Reconcile monthly invoices, taxes and later corrections.
  Escalate stale coverage, discrepancies or projected overruns immediately.
- **Maintainer, operator, independent recovery operator and observer
  (#575–#577, #596, #602, #603).** Require named contacts, UTC alarms,
  approved sources, independent effective rights and a demonstrated
  [shutdown procedure](#withdrawal-preflight-after-592). The operator
  monitors quotas and errors every five minutes under [#596](#operating-rules-for-restricted-f1-596).
  On a stop the operator ends access, recovery handles containment and
  the observer independently verifies denial and inventory. The trial's
  T+20 withdrawal and T+30 removal deadlines never began. Continuing
  service still needs its own tested shutdown plan and repeated delivery,
  isolation, denial and health checks.

Prepared by OpenAI Codex.

## Inherited scaffold and RCDS work

Most of the code in this repository is not research. This section says where it came from and how to tell it apart from RCDS work. It was moved here from the repository README, which keeps a short summary.

### Why the repository contains an ASP.NET Core application

RCDS was generated from the [NetCoreApplicationTemplate](https://github.com/AsiBackbone/NetCoreApplicationTemplate) (NCAT) v2.11.19 scaffold, an ASP.NET Core application template with logging, security headers, authentication, data access, health checks, Docker support and tests. It gives the project a tested, secure host for future computational work, such as numerical specimens, experiments and an interface for exploring them, without building that infrastructure from scratch.

The interactive laboratory (issues #93, #94, #105 and #121) is the first such use. Its pages present calculations made by `RCDS.Core`; the application itself still implements no RCDS mathematics. If the research does not come to need it, the application will be explicitly reduced to supporting infrastructure rather than presented as part of the research.

### What is inherited and what is RCDS work

| Category | Where | Notes |
| --- | --- | --- |
| **Inherited NCAT code** | `src/RCDS.Web`, `src/RCDS.Infrastructure`, `tests/RCDS.Web.Tests`, `RCDS.slnx` (the solution file, which also lists the RCDS projects), `Dockerfile`, `docker-compose.yml`, `.env.example`, `ASSETS-LICENSES.md`, this document | Generated by the scaffold under the RCDS name. Since then changed by dependency updates (package versions, lock files, container image digests) and by the laboratory pages of issues #93 and #94 (`Controllers/LaboratoryController.cs`, `Laboratory/`, `Views/Laboratory/`, the `_Laboratory*` shared views, `wwwroot/css/laboratory.css` and `tests/RCDS.Web.Tests/Laboratory/`; links from the landing and sign-in pages, Web project reference and Docker restore inputs), which present `RCDS.Core` results. Not research. The pristine scaffold is kept on the `ncat-baseline` branch and the `ncat/v2.11.19` tag. |
| **RCDS-modified infrastructure** | `.github/`, `eng/`, `.editorconfig` (header comment only), `Directory.Build.props`, `Directory.Packages.props`, `global.json`, `CITATION.cff`, `.zenodo.json`, [`SECURITY.md`](../SECURITY.md) | Added or changed by RCDS for CI, security scanning, the security reporting policy, repository controls, versioning, archival metadata and the site builder. Supports the research; produces no findings. |
| **RCDS laboratory support** | [`src/RCDS.Laboratory.Shared`](../src/RCDS.Laboratory.Shared/) and [`tests/RCDS.Laboratory.Shared.Tests`](../tests/RCDS.Laboratory.Shared.Tests/) | Host-independent validation and the RCDS-007 operation used by MVC (issues #384 and #385). The mathematics remains in `RCDS.Core`. |
| **RCDS research code** | [`src/RCDS.Core`](../src/RCDS.Core/) (dependency-free library), [`src/RCDS.Rcds005.FiniteChecks`](../src/RCDS.Rcds005.FiniteChecks/) and [`src/RCDS.Rcds006.FiniteChecks`](../src/RCDS.Rcds006.FiniteChecks/) (runners) and [`tests/RCDS.Core.Tests`](../tests/RCDS.Core.Tests/) | Written in C#. Holds finite checks for RCDS-005 (issue #46), RCDS-006 (issue #91), RCDS-003 (issue #105) and RCDS-001 (issue #120); see *Computational artifacts* in the [RCDS-005](investigations/RCDS-005.md#computational-artifacts), [RCDS-006](investigations/RCDS-006.md#computational-artifacts), [RCDS-003](investigations/RCDS-003.md#computational-artifacts) and [RCDS-001](investigations/RCDS-001.md#computational-artifacts) records for how to run them. A finite check is a computational finding, never a proof. |
| **Research documents** | [`RESEARCH_STATUS.md`](../RESEARCH_STATUS.md), [`docs/`](research-methodology.md) (methodology, attribution policy, investigation records, working paper, roadmap), [`literature/bibliography.bib`](../literature/bibliography.bib) | The authoritative research record. |
| **Generated publication output** | The [project site](https://cdcavell.github.io/RCDS/), built from `site/` and the research documents by `eng/site/build_site.py` | Derived at deploy time and never committed. The source documents stay authoritative. |

Directory-level notes in [`src/`](../src/README.md), [`tests/`](../tests/README.md) and [`eng/`](../eng/README.md) repeat this distinction where the code lives.

## Prerequisites

- .NET SDK 10.0 or later.
- Docker Desktop or a compatible container runtime, only if you plan to use Docker Compose.

The generated project includes `global.json` so SDK selection is consistent across local development and CI validation. The same file explicitly selects Microsoft.Testing.Platform for `dotnet test`, and the generated test project uses the standard `xunit.v3` package.

## Template Options Used

This project was generated from the `netcoreapp-template` template.

The template supports these scaffold options:

| Option | Default | Supported values | Description |
|:---|:---|:---|:---|
| `--authProvider` | `cookie` | `cookie`, `none` | Selects either the default cookie-authentication and authenticated-fallback posture or the explicit authentication-disabled opt-out. |
| `--dbProvider` | `sqlite` | `sqlite`, `sqlserver`, `none` | Selects the generated data access mode. |
| `--skipRestore` | `false` | `true`, `false` | Skips the post-create NuGet restore action when set to `true`. |

Both authentication variants retain the template's infrastructure controls, including structured logging, centralized error handling, health checks, security headers, and rate limiting. Endpoint access differs materially between the variants and must be reviewed explicitly.

### Default scaffold

The default scaffold enables local cookie authentication, requires authenticated access for routed endpoints through the fallback authorization policy, and uses SQLite development data access:

```powershell
dotnet new netcoreapp-template --name RCDS
```

Equivalent explicit options:

```powershell
dotnet new netcoreapp-template `
  --name RCDS `
  --authProvider cookie `
  --dbProvider sqlite
```

### Authentication-disabled SQL Server scaffold

A common non-default scaffold explicitly opts out of application authentication and selects SQL Server configuration:

```powershell
dotnet new netcoreapp-template `
  --name RCDS `
  --authProvider none `
  --dbProvider sqlserver
```

When `--authProvider none` is used, application authentication, cookie authentication, and the authenticated fallback policy are disabled in the generated `appsettings.json`.

This means unannotated routed endpoints are public until the consuming application adds another authentication mechanism and authorization posture. Choose this variant only as a deliberate architectural decision, not as a neutral equivalent of the default scaffold.

Authentication and authorization tests that intentionally exercise protected endpoints may need to enable test authentication through in-memory test configuration.

When `--dbProvider sqlserver` is used, the generated data access configuration selects `SqlServer` and `ApplicationSqlServer`. The generated `ConnectionStrings:ApplicationSqlServer` value is a local development example and should be replaced through environment-specific configuration before production use.

EF Core migrations are provider-specific. SQL Server scaffolds therefore omit the template's SQLite `Data/Migrations` history and its SQLite migration-specific tests. Generate a fresh SQL Server migration before applying database updates:

```powershell
dotnet ef migrations add InitialCreate `
  --project src/RCDS.Infrastructure `
  --startup-project src/RCDS.Web `
  --context ApplicationDbContext `
  --output-dir Data/Migrations
```

If an existing generated application is switched from SQLite to SQL Server before deployment, delete its SQLite migration folder and regenerate the migration history for SQL Server. Do not delete or replace migrations that have already been applied to a shared or production database without an explicit migration and data-preservation plan.

When `--dbProvider none` is used, the generated data access configuration selects `None`. EF Core application data access services are not registered, and no data access connection string is required unless the consuming application adds its own persistence strategy.

## Restore

```powershell
dotnet restore --locked-mode
```

Each project includes a checked-in `packages.lock.json`. Locked mode restores the exact dependency graph recorded in those files and fails when project dependencies and lock files no longer agree. After intentionally changing package dependencies, run `dotnet restore --force-evaluate`, review the lock-file changes, and commit them with the dependency update.

## Build

```powershell
dotnet build --configuration Release
```

## Test

```powershell
dotnet test --configuration Release
```

## Run Locally

```powershell
dotnet run --project src/RCDS.Web --launch-profile https
```

The explicit `https` profile binds `https://localhost:7209` and `http://localhost:5195` by default; see [Run it locally](#interactive-laboratory-issue-93) above for development certificate setup and the HTTP-only alternative. Docker Compose uses the fixed local port documented below.

## Run with Docker Compose

```powershell
docker compose up --build
```

The Docker-hosted application is available at:

```text
http://localhost:8080
```

Health endpoints are available at:

```text
http://localhost:8080/health
http://localhost:8080/health/ready
http://localhost:8080/health/live
```

## Docker Environment Overrides

The generated scaffold includes `.env.example` for optional local Docker Compose overrides.

To customize local Compose values:

```powershell
Copy-Item .env.example .env
```

Do not commit `.env` files that contain local or production environment-specific values.

## Configuration Notes

The generated `appsettings.json` includes baseline configuration for:

- Data Protection key persistence and application isolation.
- Forwarded headers.
- Security headers.
- Rate limiting.
- Request logging.
- OpenTelemetry.
- Authentication and external provider placeholders.
- Claims transformation.
- Authorization.
- Data access.
- API versioning.

### Authentication and authorization terminology

- **Authentication** establishes the caller's identity.
- **Authorization** determines whether that identity may access an endpoint or operation.
- The **default authorization policy** is used when authorization is requested without a named policy.
- The **fallback authorization policy** applies to routed endpoints that contain no authorization metadata.
- **Explicit anonymous access** uses `[AllowAnonymous]`, `.AllowAnonymous()`, or equivalent metadata to exempt a route from the fallback policy.
- **Policy-based authorization** adds role, permission, claim, or custom requirements beyond the authenticated-user baseline.

### Authentication

The default scaffold enables application authentication with local cookie authentication. External providers such as OpenID Connect, SAML2, Microsoft, Google, and GitHub are present as disabled placeholders.

Enable external providers intentionally and store provider-specific values outside committed configuration. Authentication establishes identity; it does not by itself grant endpoint access.

ASP.NET Core Data Protection keys default to `DataProtection-Keys` under the application content root. Keep this directory durable and access-restricted. All replicas of the same application must share the key ring and use the same `RCDS:DataProtection:ApplicationName`; changing either invalidates existing authentication cookies and antiforgery tokens. The generated Docker Compose file supplies a persistent named volume for the container key-ring path.

### Endpoint access contract

The default authenticated scaffold requires an authenticated user for routed endpoints unless the endpoint is deliberately marked anonymous.

The intentionally anonymous routed endpoint categories are:

- `GET /Account/Login` for entering the authentication flow.
- `GET /External/Challenge` for starting a configured external-provider challenge.
- `GET /Account/AccessDenied` and `GET /Home/Error/{statusCode?}` so failure handling cannot redirect recursively.
- `/health`, `/health/live`, and `/health/ready` for infrastructure probes.
- `GET /Laboratory` and the `GET /Laboratory/Rcds001`, `GET /Laboratory/Rcds003`, `GET /Laboratory/Rcds005` and `GET /Laboratory/Rcds006` routes and their explorer subroutes, the stateless interactive laboratory pages (RCDS addition, issues #93, #94, #105 and #121; see [above](#interactive-laboratory-issue-93)). They are anonymous by design because the calculations are read-only and the laboratory has no persistence. GET query values may still be recorded by browser history or host/proxy/request logs.

`POST /Account/Logout` explicitly requires an authenticated user and a valid anti-forgery token. The starter Razor Page, sample API, and newly added routed endpoints inherit authenticated access unless an explicit public-access decision is made.

External-provider callback paths are handled by their authentication middleware rather than application controller authorization. Static files are served by static-file middleware before routing; do not place sensitive content under `wwwroot`.

Health endpoints are anonymous at the application layer so deployment probes do not depend on browser authentication. Restrict production reachability through ingress, firewall, reverse-proxy, load-balancer, or service-mesh policy as appropriate.

### Forwarded headers and client-IP rate limiting

Outside Development, startup fails when forwarded client-IP processing and rate limiting are enabled without a configured `KnownProxies` or `KnownNetworks` trust boundary. Configure the narrow proxy addresses or ingress CIDR used by the deployment, or disable forwarded headers when the application is reached directly. This prevents all clients behind an untrusted proxy from silently sharing the proxy's rate-limit partition.

### Data access

The default scaffold selects SQLite with `ConnectionStrings:ApplicationDatabase`.

SQL Server scaffolds select `ConnectionStrings:ApplicationSqlServer`.

SQL Server scaffolds intentionally start without migrations. Generate the initial migration after setting the real SQL Server connection string and reviewing the model. SQLite scaffolds retain the template's checked-in SQLite migration history.

The scaffold does not include a pre-generated SQL migration script. Generate and review SQL from the current migrations in the application so the script matches its selected provider, application version, and intended database state.

The EF Core model includes baseline optimistic concurrency support for entities that inherit from the shared data entity base type. Concurrency conflicts are surfaced through EF Core rather than silently overwriting stale updates.

The scaffold does not run EF Core migrations automatically during startup. Apply migrations intentionally as part of local setup or deployment.

When data access is disabled with `--dbProvider none`, EF Core services are not registered and migration commands are not applicable unless the consuming application adds its own persistence layer.

### Health checks

Use `/health/live` for process liveness and `/health/ready` for dependency-aware deployment readiness.

The baseline readiness endpoint intentionally includes only checks explicitly tagged for readiness. Add database, cache, or external dependency checks only when they should remove the instance from normal traffic rotation.

## Generated Content

This scaffold intentionally includes:

- Solution and project files.
- Source projects under `src/`.
- Baseline tests under `tests/`.
- Docker support files.
- Local configuration examples.
- `LICENSE.txt`.
- `ASSETS-LICENSES.md`.
- A consumer-oriented `README.md` (its text is now this document).

This scaffold intentionally excludes repository-maintainer files such as GitHub issue templates, release workflows, DocFX documentation source, ADRs, contribution policy, security policy, package README, changelog, release-management instructions, and repository badges.

RCDS has since added some of these for its own research use, such as a changelog, contribution guidelines and workflows. [What is inherited and what is RCDS work](#what-is-inherited-and-what-is-rcds-work) lists which parts of the repository are inherited and which are RCDS work.

## Upstream References

The upstream template package and documentation can be used for deeper implementation guidance:

- NuGet package: `NetCoreApplicationTemplate`
- GitHub repository: `AsiBackbone/NetCoreApplicationTemplate`
- Published documentation: `https://asibackbone.github.io/NetCoreApplicationTemplate/`

The pristine scaffold is preserved on the `ncat-baseline` branch and the `ncat/v2.11.19` tag; see [repository controls](../eng/repository-controls/README.md) for how upstream releases are brought into `main`.
