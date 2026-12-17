# Alpha-5 independent mathematical review packet

> **Invitation:** review one bounded proof obligation, not the entire research programme. Positive, negative, corrected and inconclusive outcomes are equally welcome. This is an invitation for technically informed independent human review, not a claim of peer review or validation.

## Exact snapshot

- Software tag: [`v0.0.0-alpha-5`](https://github.com/cdcavell/RCDS/tree/v0.0.0-alpha-5).
- Exact tagged commit: [`22d081370aa14358bfd7f8542fbb06445638f960`](https://github.com/cdcavell/RCDS/commit/22d081370aa14358bfd7f8542fbb06445638f960). All review targets below are immutable commit permalinks, not moving branch links.
- [Alpha-5 manuscript at the tag](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/paper/preprint.md) and its Appendix A evidence/claim mapping; the [living preprint](paper/preprint.md) may subsequently change.
- The manuscript's own earlier evidence snapshot is `b6be09a3744fd536ec92417aa2f8cc82b24db254`; it identifies the records used for revision 1, not the release commit. Use the release commit above for a review of alpha-5.
- Review issues: [RCDS-001 #122](https://github.com/cdcavell/RCDS/issues/122), [RCDS-003 #104](https://github.com/cdcavell/RCDS/issues/104), [RCDS-005 #21](https://github.com/cdcavell/RCDS/issues/21), [RCDS-006 #89](https://github.com/cdcavell/RCDS/issues/89). At the tagged snapshot all are pending independent human review.

## Choose one obligation

A suggested starting point is RCDS-001 Q4 (guarded recursion), RCDS-003 P2 (initiality), RCDS-005 P2 (norm preservation), or RCDS-006 P2 (finite reduction). A reviewer may choose any obligation below. Inspect its prerequisite definitions and arguments to the extent needed, identify dependencies explicitly, and report only the scope actually checked. Each full investigation issue retains its existing coverage requirement: a one-obligation review is recorded as partial coverage, not automatic closure or acceptance of the investigation.

| Investigation | Obligation at alpha-5 | Suggested bounded review scope |
| --- | --- | --- |
| RCDS-001 | [Q1](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q1-the-final-chain-of-the-stream-functor) | Check final-chain stages, limit and later modality/next; verify the coalgebra isomorphism in the inhabited stream instance. |
| RCDS-001 | [Q2](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q2-chain-maps-and-causal-stream-functions) | Check both prefix-correspondence directions, tuple extension and the counit-section obstruction; distinguish theorem hypothesis from conclusion. |
| RCDS-001 | [Q3](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q3-the-initial-value-from-a-fixed-letter) | Check naturality of prepending the fixed letter and match Proposition 12. |
| RCDS-001 | [Q4](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q4-exactly-one-guarded-solution) | Check stage-zero base, inductive construction/naturality, uniqueness, and the single guard (A1), including stream-level solution. |
| RCDS-001 | [Q5](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q5-the-traced-map-is-causal) | Check chain-map typing and limit causality under the single-guard reading; no general trace axioms. |
| RCDS-001 | [Q6](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q6-running-sums) | Check local integer running-sum argument and its finite validation; no general linear operator result. |
| RCDS-003 | [P1](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p1-the-product-functor-is-an-endofunctor) | Check product arrow action, identities, composition and empty carrier conventions. |
| RCDS-003 | [P2](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p2-the-empty-algebra-is-initial) | Check existence and uniqueness of morphisms out of the empty algebra to every algebra. |
| RCDS-003 | [P3](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p3-the-one-point-coalgebra-is-terminal) | Check existence and uniqueness of morphisms into the singleton coalgebra from every coalgebra. |
| RCDS-003 | [P4](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p4-finite-fixed-points) | Check finite counting and both zero/one boundary cases, including source locators. |
| RCDS-003 | [P5](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p5-the-cantor-pairing-fixed-point-on-the-natural-numbers) | Check Cantor pairing inverse identities and the explicit non-universality witnesses. |
| RCDS-003 | [P6](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p6-no-canonical-fixed-point-under-definition-43) | Check the adopted definition, argument from incompatible carriers, and limits of the claim. |
| RCDS-005 | [P1](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#p1-square-summability) | Check square summability of both subsequences, including source (5.3.5). |
| RCDS-005 | [P2](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#p2-norm-preservation) | Check partial-sum argument under the direct-sum norm, inner-product auxiliary argument, and alternative-norm counterexample; no originality asserted. |
| RCDS-005 | [P3](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#p3-inverse-identities) | Check both interleaving inverse identities, well-definedness and domains. |
| RCDS-005 | [P4](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#p4-smoothness) | Check bounded linearity of each map and its Fréchet derivatives under the named product norms and cited sources. |
| RCDS-005 | [P5](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#p5-order) | Check coordinatewise preservation/reflection and lexicographic witnesses, keeping the two order pairs distinct. |
| RCDS-005 | [P6](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#p6-observation-comparison) | Check factorization/recovery direction, finite-coordinate collisions and full-family recovery; not a topology or stability claim. |
| RCDS-006 | [P1](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-006.md#p1-product-linearity-and-joint-injectivity) | Check joint linearity, arbitrary-index kernel equality and zero-kernel criterion, including empty family. |
| RCDS-006 | [P2](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-006.md#p2-finite-reduction-preserving-the-common-kernel) | Check finite dimension descent, termination, exact common kernel and bound; test sharpness/boundary case. |
| RCDS-006 | [P3](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-006.md#p3-individually-non-injective-observations-may-jointly-separate) | Check complementary coordinate example and joint injectivity; explicitly not a prerequisite for P2. |

## How to submit a review

Post on the linked investigation review issue (or contact the maintainer if identity/qualifications require a private arrangement). Include:

- Reviewer name or attributable identity, relevant qualifications/expertise, date, and independence from production of the argument; disclose any AI assistance.
- Reviewed commit (`22d081370aa14358bfd7f8542fbb06445638f960` if reviewing this packet) and precise obligation(s), definitions/dependencies, exclusions, sources/edition/locators checked, and exact text or section reviewed.
- Outcome for each reviewed obligation: **supported as written**, **supported with corrections**, **unresolved**, or **refuted**; reasoning, error or counterexample where applicable, not merely agreement. Record what remains unchecked.
- Any suggested correction and whether it requires a material recheck. A correction or gap is a useful research result.

The maintainer reconciles the response in the investigation's authoritative review log, obligation status and claim classification; changed text is marked pending recheck as appropriate. The living preprint then follows those records. Independent review does not imply formal peer review, novelty, acceptance of other obligations, or a completed investigation. No external review outcome has been invented here.

## Typed construction cards

The notation $F_{\mathcal C}$ is a **card heading**, not a common functor assumed across RCDS. The cards summarize the exact bounded release records and distinguish a genuine endofunctor from a local map or a family of maps. No new categorical structure, universal property or claim is asserted. Open the pinned record for the full definitions and proof obligations.

### RCDS-001: stream endofunctor and guarded feedback

| Field | Alpha-5 scope |
| --- | --- |
| Source | [RCDS-001 definitions](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#definitions-and-assumptions); Basold and Ralaivaosaona, published CALCO 2023, Example 5 and §2.1. |
| Category | $\mathbf{Set}$ (sets/functions); also the category of descending $\omega$-chains and natural transformations used for the selected construction. |
| Object rule | $F_{\mathbf{Set}}=S$, $S(X)=R\times X$ for fixed inhabited set $R$; the final chain $\sigma$ has stages $R^i$. |
| Arrow rule | $S(f)=\mathrm{id}_R\times f$ for $f:X\to Y$; chain arrows are natural transformations commuting with truncation. |
| Conventions | $R^0=1$, prefixes of length $i$, $\alpha=\omega$, fixed $r\in R$, one raw feedback wire and exactly one guard (A1). |
| Isomorphism witness | Q1 identifies $\nu S\cong R^\omega$ via prefix projections; the stream coalgebra splits head and tail, with prefixing its inverse. Q2 gives a direct bijection of chain maps and prefix-causal functions in the bounded instance. |
| Universal property | Q1 drafts finality of the chain $(T,\mathrm{obs})$ as a $\blacktriangleright\circ\overleftarrow S$-coalgebra and, separately, of the head-tail stream coalgebra on $R^\omega$; Q4 drafts unique guarded solution. Neither claims general trace axioms or a canonical fixed point in arbitrary categories. Q2 records failure of Theorem 4's section hypothesis for alphabets with at least two letters; not a refutation of the theorem. |
| Finite-truncation boundary | Finite chain $1\leftarrow R\leftarrow\cdots\leftarrow R^N$ has last-stage limit $R^N$, not the infinite stream limit; depth zero and finite alphabet cases do not establish the infinite claim. |

### RCDS-003: product endofunctor

| Field | Alpha-5 scope |
| --- | --- |
| Source | [RCDS-003 definitions](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#definitions-and-assumptions); local product construction and adopted definition of canonical fixed point. |
| Category | $\mathbf{Set}$ with all functions, including empty sets. |
| Object rule | $F_{\mathbf{Set}}=P$, $P(X)=X\times X$. |
| Arrow rule | $P(f)=f\times f$, acting on each coordinate. |
| Conventions | Initial algebra structure $P(X)\to X$; coalgebra structure $X\to P(X)$; canonical fixed point means the adopted Definition 4.3, not mere bijection. |
| Isomorphism witness | Empty and singleton fixed points and the inverse Cantor pairing $\mathbb N\to\mathbb N\times\mathbb N$; the latter is neither initial nor terminal. |
| Universal property | Draft P2: empty initial algebra; P3: singleton terminal coalgebra; P6: no canonical fixed point under the adopted definition. Invertibility alone is not universality. |
| Finite-truncation boundary | Finite carrier sizes 0–4 for censuses, separate bounded Cantor-pairing examples; no finite enumeration proves uniqueness for all sets or the infinite pairing. |

### RCDS-005: even/odd splitting, not an asserted endofunctor

| Field | Alpha-5 scope |
| --- | --- |
| Source | [RCDS-005 definitions](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#definitions-and-assumptions); the frozen record remains authoritative. |
| Category | Real square-summable sequences with declared linear, norm, differentiable and order structures. No ambient category and morphism class supporting an endofunctor are selected in this investigation. |
| Object rule | Specific map from $\ell^2$ to $\ell^2\times\ell^2$ with Hilbert direct-sum norm. No functorial object assignment claimed. |
| Arrow rule | Even/odd extraction $u(x)=((x_{2k})_k,(x_{2k+1})_k)$ and interleaving $J$; no action on arbitrary arrows claimed. |
| Conventions | Real sequences indexed from zero, direct-sum norm contrasted with max/sum norms, coordinatewise/product versus lexicographic orders. |
| Isomorphism witness | Draft P3 inverse identities $Ju=\mathrm{id}$ and $uJ=\mathrm{id}$; P2 isometry under the specified norm, P4 smoothness, P5 coordinatewise/product order isomorphism (not lexicographic). |
| Universal property | None claimed; no categorical product, universal solution, iteration or fixed-point identification inferred. |
| Finite-truncation boundary | Matched finite split on $\mathbb R^N$, exhaustive vectors from $\{-1,0,1\}^N$ for $0\le N\le6$, plus the recorded bounded generated cases. Finite recovery can differ from infinite coordinate recovery. |

### RCDS-006: joint linear observation, not an asserted endofunctor

| Field | Alpha-5 scope |
| --- | --- |
| Source | [RCDS-006 definitions](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-006.md#definitions-and-assumptions); exact algebraic observations only. |
| Category | Finite-dimensional real vector space $V$ as domain, linear maps to real vector spaces $W_i$; no category-wide endofunctor selected. |
| Object rule | Observation family indexed by $I$, with joint codomain $\prod_{i\in J} W_i$ for $J\subseteq I$. No functorial object assignment claimed. |
| Arrow rule | $T_i:V\to W_i$, joint linear map $T_J$ and common kernel $K_J=\bigcap_{i\in J}\ker T_i$. |
| Conventions | Empty product is the zero space, $K_\varnothing=V$; index sets may be empty or infinite; $V$ finite-dimensional, no finite-dimensional assumption on all $W_i$. |
| Isomorphism witness | No whole-to-composite isomorphism asserted. Joint injectivity iff $K_I=\{0\}$ does not imply surjectivity onto the product. |
| Universal property | No universal fixed-point claim; P2 is a finite kernel-preserving reduction, not reversible reconstruction in a specified category. |
| Finite-truncation boundary | Integer matrices with exact rational row reduction; grids $\{-1,0,1\}^n$ for $n\le4$ (pairs $n\le3$), subfamilies up to ten maps, sampled infinite-family example. These do not prove the finite-dimensional theorem or extend it to infinite-dimensional domains. |

## Reproduce the tagged software

Requirements: .NET SDK **10.0.404** (the pinned [global.json](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/global.json) permits latest patch roll-forward). From an existing local clone:

```bash
git fetch --tags
git checkout --detach v0.0.0-alpha-5
git rev-parse HEAD
dotnet --version
dotnet restore ./RCDS.slnx --locked-mode
dotnet build ./RCDS.slnx --configuration Release --no-restore -warnaserror
dotnet test --solution ./RCDS.slnx --configuration Release --no-build
dotnet run --project src/RCDS.Web --launch-profile https
```

Confirm the HEAD equals the pinned SHA above; once the application is listening, open `https://localhost:7209/Laboratory`. The `https` launch profile also binds `http://localhost:5195` by default. On Windows or macOS, if the HTTPS development certificate is not trusted, run `dotnet dev-certs https --trust` and restart. For HTTP-only startup use `dotnet run --project src/RCDS.Web --launch-profile http` and open `http://localhost:5195/Laboratory`; without an explicit profile the first (`http`) profile normally runs. Use the actual listening address if local configuration overrides the defaults. The [laboratory guide at the tag](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/software-laboratory.md) explains usage; GitHub Pages hosts documentation, not the executable calculators.

The RCDS-001 core and laboratory tests may be selected with the filter recorded in the [computational artifacts](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#computational-artifacts) section: `dotnet test -c Release --filter "FullyQualifiedName~Rcds001"`. At the tag, with SDK 10.0.404, this filter selects 137 tests (all pass) and the full command above runs 1,148 tests (all pass); the full command is the release verification path.

### New RCDS-001 finite cases

Here $a$ is alphabet size ($R=\{0,\ldots,a-1\}$), $N$ is depth.

| Check | Explicit tested domains from the record |
| --- | --- |
| Chain-map/prefix correspondence | $(a,N)=(1,0),(1,4),(2,1),(2,2),(3,1)$; every candidate stage family and last-stage function. |
| Counit-section search | $(0,0),(0,1),(1,3),(2,0),(2,1),(2,2),(3,1)$; naturality and pointwise splitting checked separately. |
| Guarded feedback census | $(1,4),(2,2),(3,1)$ for four position-wise feedback maps and each initial letter; unguarded identity/successor checks on $(2,2),(3,1)$. |
| Integer sample | $(3,-1,4,1,-5,9,-2,6)$, $r=0$, addition feedback, plus identity and successor variants; finite exact C# long arithmetic within range. |
| Core enumeration limits | $10^6$ candidates, maximum depth 64 with preflight bounds; not all alphabet/depth combinations are supported. |
| Local UI limits | Input/candidate prefix length 12, absolute letter/initial magnitude 1,000; alphabet sizes 1–4, max depths 4, 2, 1, 1 respectively. |

Source: [tagged core tests](https://github.com/cdcavell/RCDS/tree/22d081370aa14358bfd7f8542fbb06445638f960/tests/RCDS.Core.Tests/Rcds001), [tagged UI limits](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/src/RCDS.Web/Laboratory/Rcds001Limits.cs), and [RCDS-001 computation record](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#computational-artifacts). These are checked inputs and implementation limits, not proof of claims on streams or of a general trace theorem.

## Attribution

Prepared with AI assistance (OpenAI ChatGPT) at Christopher D. Cavell's request from the tagged investigation records. Checked against the tagged records, and its reproduction commands run at the tag, with AI assistance (Anthropic Claude) on 2026-12-17; that check is not independent review. No new derivation or independent review is asserted. The launch-profile clarification was prepared with AI assistance (OpenAI ChatGPT) at the maintainer's request on 2026-12-17, checked against the tagged launch settings (not a new execution of the laboratory). The records and [attribution policy](attribution-policy.md) govern. This packet is a post-alpha-5 editorial aid: it does not modify the tag, archive, research classification or frozen RCDS-005 record.
