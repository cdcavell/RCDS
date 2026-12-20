# RCDS-006 independent mathematical review packet

> **Invitation:** review one bounded part of the joint-observation argument, not the entire research programme. Positive, negative, corrected and inconclusive outcomes are equally welcome. This is an invitation for technically informed independent human review, not a claim of peer review or validation.

## Exact snapshot

- Authoritative record: [RCDS-006 at commit `c46a77a`](https://github.com/cdcavell/RCDS/blob/c46a77a7cb664f6d3b7689704c5af1d448680dc0/docs/investigations/RCDS-006.md).
- Full commit: [`c46a77a7cb664f6d3b7689704c5af1d448680dc0`](https://github.com/cdcavell/RCDS/commit/c46a77a7cb664f6d3b7689704c5af1d448680dc0), merged 2026-12-18 through PR #174.
- Original derivation snapshot: [`65f81dccb67f77d15cd076d92e571ab055fd0779`](https://github.com/cdcavell/RCDS/commit/65f81dccb67f77d15cd076d92e571ab055fd0779), merged through PR #85. The later pinned record preserves the derivations and adds the authorized C# checks, audit, provenance and public-review reconciliation.
- Review issue: [#89](https://github.com/cdcavell/RCDS/issues/89), whose scopes A–D and closure requirements govern. The issue remains open pending qualifying independent human review.
- The earlier [alpha-5 packet](alpha-5-review-packet.md#choose-one-obligation) remains an immutable release packet. Use this dedicated packet for the complete current review route and identify the actual commit reviewed.

The investigation record is authoritative. This packet selects and organizes its existing material; it adds no argument, classification or review outcome.

## Source editions and locators

- Garrett Birkhoff, *Lattice Theory*, revised edition, AMS Colloquium Publications XXV, 1948: Ch. II §1 p. 16 (finite-join chain construction), Ch. I §3 Theorem 2 p. 3 (duality), and Ch. IV §2 Theorem 4 and its proof p. 51 (subspaces in the proof).
- Sheldon Axler, *Linear Algebra Done Right*, fourth edition, Springer, 2024: 2.37 and 2.39 (dimension and full-dimensional subspaces), 3.13 (null spaces are subspaces), and 3.15 (injectivity and zero null space).

The [prior-literature section](https://github.com/cdcavell/RCDS/blob/c46a77a7cb664f6d3b7689704c5af1d448680dc0/docs/investigations/RCDS-006.md#prior-literature) and [preparation record](https://github.com/cdcavell/RCDS/blob/c46a77a7cb664f6d3b7689704c5af1d448680dc0/docs/rcds-006-preliminary-definitions.md#issue-78-preparation-record-2026-12-15) record editions, version discrepancies, source-access limits, unused leads and the search stopping point. The maintainer verified the selected locators on 2026-12-15; that is source traceability, not independent review of the derivations.

## What is being reviewed

Let $V$ be a finite-dimensional real vector space and $(T_i:V\to W_i)_{i\in I}$ an arbitrary indexed family of total linear maps. For $J\subseteq I$, let $T_J$ be the joint map into the algebraic Cartesian product and let $K_J=\bigcap_{i\in J}\ker T_i$, with $K_\varnothing=V$. The bounded target concerns exact algebraic separation and preservation of the full common kernel. It does not model approximate recovery, resources, an observer, causality or a physical horizon.

## Choose a part

Partial reports are welcome. Each must identify what it checked and what it left unchecked. Full closure of #89 requires collective independent coverage of scopes A–D.

| Scope / part | Pinned target | What to check | Dependencies | Classification at the pinned commit |
| --- | --- | --- | --- | --- |
| A — definitions | [D1–D5](https://github.com/cdcavell/RCDS/blob/c46a77a7cb664f6d3b7689704c5af1d448680dc0/docs/investigations/RCDS-006.md#definitions-and-assumptions) | Finite-dimensional real domain; arbitrary index set and codomains; algebraic Cartesian product, including the empty product; joint map; common-kernel and empty-intersection conventions; exact distinguishability | Birkhoff and Axler only as mapped in the record | Definitions and local terminology only |
| A — P1 | [Product linearity and joint injectivity](https://github.com/cdcavell/RCDS/blob/c46a77a7cb664f6d3b7689704c5af1d448680dc0/docs/investigations/RCDS-006.md#p1-product-linearity-and-joint-injectivity) | Componentwise linearity; $\ker T_J=K_J$ for arbitrary $J$; zero-kernel criterion; equality-of-output equivalence; empty family and zero domain | D1–D5; Axler 3.13, 3.15 | Established kernel facts used; local deductions and a reproduction of the injectivity criterion as classified in the record |
| B — P2 | [Finite reduction preserving the common kernel](https://github.com/cdcavell/RCDS/blob/c46a77a7cb664f6d3b7689704c5af1d448680dc0/docs/investigations/RCDS-006.md#p2-finite-reduction-preserving-the-common-kernel) | Choice of a vector outside $K_I$; existence of an original index excluding it; strict kernel and dimension descent; termination; distinct selected indices; equality $K_J=K_I$; bound $|J|\leq\dim V-\dim K_I$; $K_I=V$ and injective special cases | P1; Birkhoff finite-chain construction and duality; Axler 2.37, 2.39 | Underlying construction: reproduction (provisional); explicit bound: proved, source not located; no originality inferred |
| C — P3 | [Complementary non-injective observations](https://github.com/cdcavell/RCDS/blob/c46a77a7cb664f6d3b7689704c5af1d448680dc0/docs/investigations/RCDS-006.md#p3-individually-non-injective-observations-may-jointly-separate) | Kernels of the two coordinate projections on $\mathbb R^2$; individual non-injectivity and joint injectivity; why individual non-injectivity is not a premise of P2 | D1–D5; P1 | Counterexample to the stronger supposition that one component must be injective; local exact example |
| C — cases | [Exact validation cases](https://github.com/cdcavell/RCDS/blob/c46a77a7cb664f6d3b7689704c5af1d448680dc0/docs/investigations/RCDS-006.md#exact-validation-cases-issue-82) | All six groups: complementary loss, redundant nonseparation, infinite but finitely reducible family, sharp coordinate bound, infinite-dimensional boundary, and degenerate cases; verify every witness and hypothesis | P1–P3 as named per case | Exact witnesses and counterexamples; not computational proof |
| D — sources and classification | [Prior literature](https://github.com/cdcavell/RCDS/blob/c46a77a7cb664f6d3b7689704c5af1d448680dc0/docs/investigations/RCDS-006.md#prior-literature), [draft conclusion](https://github.com/cdcavell/RCDS/blob/c46a77a7cb664f6d3b7689704c5af1d448680dc0/docs/investigations/RCDS-006.md#draft-conclusion-and-stopping-point) and [review status](https://github.com/cdcavell/RCDS/blob/c46a77a7cb664f6d3b7689704c5af1d448680dc0/docs/investigations/RCDS-006.md#review-status) | Exact source support, deductions versus reproduced statements, completed lookup and classification boundary; contribution and review provenance; no import from RCDS-005 | Source editions above; methodology | Provisional and pending independent review |
| Limits | [Limitations and open steps](https://github.com/cdcavell/RCDS/blob/c46a77a7cb664f6d3b7689704c5af1d448680dc0/docs/investigations/RCDS-006.md#limitations-and-open-steps) | That the conclusion makes no recovery, stability, effective-selection, nonlinear, causal, observer or physical claim; finite dimension is essential to P2 | Parts actually reviewed | Scope boundary, not an additional result |

## Questions for the reviewer

1. Are the product, kernel and empty-family conventions consistent, and are the quantifiers over pairs, indices and subfamilies kept distinct?
2. Does P2 justify every selection and strict descent step and terminate with the exact common kernel and stated bound, including $V=\{0\}$ and $K_I=V$?
3. Do all six validation groups satisfy the hypotheses of the statement or generalization they support or refute?
4. Does the Birkhoff duality and subspace-lattice mapping support the reproduced construction, and do the Axler locators support exactly the dimension and kernel steps attributed to them?
5. Are the classifications correct, especially the boundary between the reproduced construction and the explicit bound whose exact statement was not located?
6. Do the conclusion, limitations and manuscript summary avoid recovery, operational-observation, causal and physical interpretations?

## How to submit a review

Post on [issue #89](https://github.com/cdcavell/RCDS/issues/89), or arrange a private submission with the maintainer if identity or qualifications require it. Include:

- Attributable identity, relevant linear-algebra or proof-checking background, date, declaration of independence from producing the argument and any AI assistance, distinguishing the person's own assessment from generated output.
- Exact reviewed commit, scopes and propositions checked, source editions and locators consulted, dependencies, access limitations and omissions.
- For each part: **supported as written**, **supported with correction**, **unresolved**, or **refuted**, with reasoning, counterexamples or proposed corrections.
- What remains unchecked and whether any correction needs independent recheck.

Only technically informed independent human coverage of scopes A–D satisfies #89's full closure requirement. Partial reports are useful but are not automatic closure. AI review, maintainer self-review, source-locator verification and CI do not count as independent mathematical review. The maintainer reconciles reports in the authoritative record, preserving superseded results, failures and unresolved limitations.

## Excluded from this review

- Set-theoretic and nonlinear observations, approximate or stable recovery, reconstruction algorithms, effective finite selection, resource-bounded or operational observation.
- Causal boundaries, physical horizons, spacetime, temporal or philosophical interpretation, and any empirical claim.
- Generalization to infinite-dimensional domains; the finitely supported sequence example is a boundary counterexample, not a second target.
- The unchecked Kemper lead and any novelty or historical-priority claim.
- RCDS-005 results or comparisons; #21 remains a separate review gate.
- Code review alone. Finite computation may expose a discrepancy but cannot establish P1–P3 for the stated general domains and index families.

## Optional finite illustrations

The exact C# checks at the pinned commit live in [`src/RCDS.Core/Rcds006/`](https://github.com/cdcavell/RCDS/tree/c46a77a7cb664f6d3b7689704c5af1d448680dc0/src/RCDS.Core/Rcds006) with tests in [`tests/RCDS.Core.Tests/Rcds006/`](https://github.com/cdcavell/RCDS/tree/c46a77a7cb664f6d3b7689704c5af1d448680dc0/tests/RCDS.Core.Tests/Rcds006). With the SDK pinned by `global.json`:

```bash
git checkout c46a77a7cb664f6d3b7689704c5af1d448680dc0
dotnet test --project tests/RCDS.Core.Tests --filter "FullyQualifiedName~Rcds006"
```

The record documents exact rational arithmetic, rank certificates, named cases, fixed seed `6006`, totals and limitations. These checks are optional computational findings and regression tests; they do not prove P1–P3 or satisfy #89.

## Attribution

Prepared with OpenAI Codex assistance at Christopher D. Cavell's request under [issue #89](https://github.com/cdcavell/RCDS/issues/89), from the pinned authoritative record and the issue's existing scopes A–D. Navigation and review preparation only: no proof, source claim, classification, scope or independent review outcome is added. The investigation record and [attribution policy](attribution-policy.md) govern wherever this packet differs from them. Maintainer review of this packet is pending.
