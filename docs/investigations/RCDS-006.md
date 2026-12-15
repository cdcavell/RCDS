# RCDS-006: Observation and horizons

| Field | Value |
| --- | --- |
| Status | Active: bounded reproduction ([Issue #82](https://github.com/cdcavell/RCDS/issues/82)) |
| Classification | None; candidate statements only |
| Contributors | Christopher D. Cavell (maintainer); AI-assisted preparation and drafting (OpenAI ChatGPT, Anthropic Claude, xAI Grok, Microsoft 365 Copilot and OpenAI Codex as recorded in the preparation record) |
| Review | Source locators verified by the maintainer on 2026-12-15; no derivation has been written or independently reviewed |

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
- [@axler2024linear, 2.37 and 2.39]: subspace dimension inequality and equality implying the entire space; together these justify strict dimension decrease for a proper inclusion, to be recorded explicitly in the reproduction. [@axler2024linear, 3.13 and 3.15]: null spaces are subspaces and linear injectivity is equivalent to a zero null space. Consult the fourth edition and version notes in the preparation record; numbered locators agree across the checked versions.

P1 uses the product definition and Axler's kernel facts. P2 reproduces the dual finite-chain argument in the subspace lattice, with dimension-count termination and an explicit bound. The exact P2 statement and bound are a proposed specialization, not a theorem located verbatim in either book. P3 is a candidate example-based statement using the preceding definitions; its exact witness and classification are pending.

The bounded lookup is complete for this target. Dieudonné was not relied on; the Kemper lead is unchecked and deferred. No historical-priority or novelty conclusion follows. No source passage is reproduced.

## Proof obligations

All statements below are proposed and open at activation. No proof is included in the activation change.

| ID | Statement to prove or refute | Status | Evidence / proposed route |
| --- | --- | --- | --- |
| P1 | For every $J\subseteq I$, $T_J$ is linear and $\ker T_J=K_J$; in particular $T_I$ is injective if and only if $K_I=\{0\}$. | Open | D1–D5; product linearity, componentwise zero, Axler 3.13 and 3.15. Handle $J=\varnothing$. |
| P2 | There exists a finite $J\subseteq I$ with $K_J=K_I$ and $\lvert J\rvert\le n-\dim K_I$. If $K_I=\{0\}$, the selected joint map is injective and $\lvert J\rvert\le n$. | Open | P1; dual Birkhoff finite-chain construction; Axler 2.37 and 2.39. Justify existence of each strictly reducing original index, termination and dimension count; empty family and $n=0$ explicitly. |
| P3 | Individual non-injectivity of all components is compatible with joint injectivity in an admissible example; individual non-injectivity is not needed for P2. | Open | D1–D5; complementary coordinate maps and P2 hypotheses; exact witnesses to be recorded. |

P2 concerns a subfamily drawn from the given observations, not invented measurements or arbitrary linear combinations. Do not assert minimality, uniqueness, algorithmic selection, a stable inverse or universal finite separation without full-family injectivity.

## Computational artifacts

None. Computation is not authorized in this activation change. Any later finite illustration needs a specific justification and separate authorization, uses C# under [issue #45](https://github.com/cdcavell/RCDS/issues/45), and cannot discharge the obligations.

## Results

None yet. No proof, reproduction, counterexample or other claim classification has been accepted. Source locator verification is not an accepted RCDS result.

## Counterexamples and failed approaches

None recorded as investigation results yet. Candidate validation cases from #82 (expected properties are to be checked and justified after activation):

- Complementary coordinate maps on $\mathbb R^2$: individual loss with joint separation.
- Repeated scalar multiples of one coordinate: nonzero common kernel and no separating subfamily.
- Infinite family $T_t(x,y)=x+ty$ for real $t$: two distinct parameters as candidate finite witnesses.
- All coordinate maps on $\mathbb R^n$, $n\ge2$: candidate sharpness of the dimension bound.
- Finitely supported real sequences with all coordinate maps: candidate infinite-dimensional boundary; use an omitted coordinate unit vector for any finite subfamily. This is a separately formulated specimen, not an imported RCDS-005 finding.
- Zero-dimensional domain, empty $I$, zero maps, repeated maps and one injective map: respect empty product and intersection conventions, and check whether individual non-injectivity applies.

Record exact witnesses, failures and deviations separately; do not change assumptions to obtain a desired result.

## Limitations and open steps

- Exact algebraic separation only. The set-theoretic parallel (including finite sets), nonlinear maps, recovery corollary, approximate or stable recovery, operational and resource-bounded observation, causality, causal boundaries, physical horizons and philosophical interpretations are excluded from this reproduction.
- No claim of simultaneous observation, effective finite selection, state reconstruction, physical information destruction or observer-independent limitation follows.
- No RCDS-005 statement is imported. Its [D7](RCDS-005.md#d7-observations-and-their-comparison) and [P6](RCDS-005.md#p6-observation-comparison) are related motivation only. A future comparison must name exact assumptions, classification, limitations and provisional status while [issue #21](https://github.com/cdcavell/RCDS/issues/21) remains open.
- Next: reconstruct P1–P3 with the source mapping and explicit assumptions, check each validation case with exact witnesses, record discrepancies and classify each completed argument under the [methodology](../research-methodology.md#claim-classification), then request technically informed independent review.
- Stop when P1–P3 and the validation cases are written and checked, or when failure is recorded and disposition sought. Extensions require a new maintainer decision. No change to RCDS-005 or infrastructure is authorized.

## Review status

| Part | Reviewer | Date | Review type | Outcome |
| --- | --- | --- | --- | --- |
| Source selection and locator inspection | OpenAI ChatGPT; Anthropic Claude and other AI assistance as documented in preparation | 2026-12-15 | AI-assisted | Selected Birkhoff and Axler passages; version and locator corrections preserved in preparation record. |
| Source locators | Christopher D. Cavell | 2026-12-15 | Maintainer verification | Verified locators as recorded in [PR #83](https://github.com/cdcavell/RCDS/pull/83#issuecomment-7741507128); not an independent external review. |
| Scope and activation | Christopher D. Cavell | 2026-12-15 | Maintainer authorization | Accepted the bounded scope and directed closure of #78 and separate activation. This is scope acceptance, not review of a proof. |
| P1–P3, validation cases, claim classifications | None yet | — | Not started | No derivation or independent mathematical review claimed. |

## Manuscript sections

None.

## Revision history

| Date | Change |
| --- | --- |
| 2026-12-15 | Created the active record after the maintainer's explicit decision and closure of #78. Defined the single scope and open P1–P3 using #82 and the accepted preparation record. Retained source locator provenance, scope exclusions and stopping condition. Drafted with OpenAI ChatGPT assistance at the maintainer's request. No proof, result, classification, computational artifact, manuscript entry or independent mathematical review added. |
