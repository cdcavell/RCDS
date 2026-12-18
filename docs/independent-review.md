# Independent mathematical review

> **Invitation.** RCDS asks for independent human review of single, bounded proof obligations. **No RCDS finding has been independently validated**: the draft arguments were prepared with AI assistance and so far have been checked only by AI-assisted reviews and by the maintainer, none of which has supplied an attributable independent human assessment in the investigation records. Supported, corrected, unresolved and refuted outcomes are equally welcome. This is not a claim of peer review.

RCDS (Recursive Causal Differentiable Structure) invites specialists in functional analysis, category theory and coalgebra, or finite-dimensional linear algebra to check one bounded proof obligation from the four investigations with draft results in the alpha-5 review packet. RCDS-002, activated after alpha-5, is open for independent review under [#141](https://github.com/cdcavell/RCDS/issues/141) with its own commit-pinned packet; see [RCDS-002 review](#rcds-002-review) below. RCDS-001 also has a dedicated packet at the alpha-5 commit that lists every part of its review scope separately; see [RCDS-001 review](#rcds-001-review). RCDS-003 also has a dedicated packet at the alpha-5 commit; see [RCDS-003 review](#rcds-003-review). This page is the stable address for that request: it points to the four commit-pinned review packets and all five review issues, and is updated as the review status changes or a new packet replaces the current one.

## Current review packets

- **Packet:** [alpha-5 independent mathematical review packet](alpha-5-review-packet.md), pinned to tag [`v0.0.0-alpha-5`](https://github.com/cdcavell/RCDS/tree/v0.0.0-alpha-5), commit [`22d0813`](https://github.com/cdcavell/RCDS/commit/22d081370aa14358bfd7f8542fbb06445638f960). Its [obligation table](alpha-5-review-packet.md#choose-one-obligation) lists all 21 obligations as immutable commit permalinks, each with a suggested bounded scope.
- **RCDS-001 packet:** [RCDS-001 independent mathematical review packet](rcds-001-review-packet.md), pinned to the same alpha-5 commit [`22d0813`](https://github.com/cdcavell/RCDS/commit/22d081370aa14358bfd7f8542fbb06445638f960). It lists the transcriptions and reading A1, the local premises, Q1–Q6, the Q2 section obstruction, the failure checks, the validation cases and the classifications as separately reviewable parts.
- **RCDS-002 packet:** [RCDS-002 independent mathematical review packet](rcds-002-review-packet.md), pinned to [`f4b8594`](https://github.com/cdcavell/RCDS/commit/f4b8594c9d176745653d5eb707d5103fb7f588cd).
- **RCDS-003 packet:** [RCDS-003 independent mathematical review packet](rcds-003-review-packet.md), pinned to the same alpha-5 commit [`22d0813`](https://github.com/cdcavell/RCDS/commit/22d081370aa14358bfd7f8542fbb06445638f960), covering all A–D review scopes, source editions, P1–P6, validation and the failed approach.
- **Quickest start:** [Review one obligation in 15 minutes](https://cdcavell.github.io/RCDS/#review-in-15-minutes) on the project homepage gives five suggested routes, each with the background needed and what to read first.
- **How to respond:** the applicable packet's submission and independence requirements govern: [alpha-5](alpha-5-review-packet.md#how-to-submit-a-review), [RCDS-001](rcds-001-review-packet.md#how-to-submit-a-review), [RCDS-002](rcds-002-review-packet.md#how-to-submit-a-review) or [RCDS-003](rcds-003-review-packet.md#how-to-submit-a-review), including the private alternative to posting publicly.

## Review issues

Each investigation has one review issue. All five are open, and at their pinned snapshots no obligation has been independently reviewed.

| Investigation | Bounded construction | Obligations / review scope | Review issue |
| --- | --- | --- | --- |
| RCDS-001 | One guarded feedback loop on streams in the category of sets | Q1–Q6 | [#122](https://github.com/cdcavell/RCDS/issues/122) |
| RCDS-002 | Freyd's interval system and two bounded comparisons | Lemma P, G1–G6, K1–K9, V1–V11 and supporting lemmas | [#141](https://github.com/cdcavell/RCDS/issues/141) |
| RCDS-003 | Fixed points of the product endofunctor $X\mapsto X\times X$ on sets | P1–P6 | [#104](https://github.com/cdcavell/RCDS/issues/104) |
| RCDS-005 | Even/odd splitting of real square-summable sequences $\ell^2$ | P1–P6 | [#21](https://github.com/cdcavell/RCDS/issues/21) |
| RCDS-006 | Joint linear observation on a finite-dimensional real vector space | P1–P3 | [#89](https://github.com/cdcavell/RCDS/issues/89) |

## Choose by background

Each list below links the obligations at the pinned commit. The first one named is the suggested starting point from the [15-minute routes](https://cdcavell.github.io/RCDS/#review-in-15-minutes). Choosing an obligation and starting to read it is estimated at about fifteen minutes; that is an orientation estimate, not an estimate of how long a careful review takes. No software is needed to review an argument.

### Functional analysis

RCDS-005, review issue [#21](https://github.com/cdcavell/RCDS/issues/21). Background: the sequence space $\ell^2$, convergent series, Hilbert direct sums, bounded linear maps and Fréchet derivatives, order theory for P5.

[P2 norm preservation](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#p2-norm-preservation) · [P1](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#p1-square-summability) · [P3](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#p3-inverse-identities) · [P4](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#p4-smoothness) · [P5](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#p5-order) · [P6](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#p6-observation-comparison)

### Category theory and coalgebra

For RCDS-002, see the [separate review route](#rcds-002-review) below. For the full RCDS-001 review scope, see [RCDS-001 review](#rcds-001-review).

RCDS-001, review issue [#122](https://github.com/cdcavell/RCDS/issues/122), and RCDS-003, review issue [#104](https://github.com/cdcavell/RCDS/issues/104). Background: functors, natural transformations, algebras and coalgebras for an endofunctor, initial and final objects; for RCDS-001 also descending chains of sets and stream coalgebras.

- RCDS-001: [Q4 exactly one guarded solution](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q4-exactly-one-guarded-solution) · [Q1](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q1-the-final-chain-of-the-stream-functor) · [Q2](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q2-chain-maps-and-causal-stream-functions) · [Q3](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q3-the-initial-value-from-a-fixed-letter) · [Q5](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q5-the-traced-map-is-causal) · [Q6](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q6-running-sums)
- RCDS-003: [P2 the empty algebra is initial](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p2-the-empty-algebra-is-initial) · [P1](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p1-the-product-functor-is-an-endofunctor) · [P3](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p3-the-one-point-coalgebra-is-terminal) · [P4](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p4-finite-fixed-points) · [P5](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p5-the-cantor-pairing-fixed-point-on-the-natural-numbers) · [P6](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p6-no-canonical-fixed-point-under-definition-43)

### Linear algebra

RCDS-006, review issue [#89](https://github.com/cdcavell/RCDS/issues/89). Background: finite-dimensional real vector spaces, linear maps, kernels and dimension.

[P2 finite reduction preserving the common kernel](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-006.md#p2-finite-reduction-preserving-the-common-kernel) · [P1](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-006.md#p1-product-linearity-and-joint-injectivity) · [P3](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-006.md#p3-individually-non-injective-observations-may-jointly-separate)

## RCDS-001 review

RCDS-001 provisionally reproduces one guarded feedback loop on streams over an inhabited set in the category of sets, closed with the relative trace of Basold and Ralaivaosaona (CALCO 2023): the loop has exactly one solution and the traced map is causal in the source's categorical sense. The [RCDS-001 independent mathematical review packet](rcds-001-review-packet.md) is pinned to the alpha-5 commit [`22d0813`](https://github.com/cdcavell/RCDS/commit/22d081370aa14358bfd7f8542fbb06445638f960), whose mathematical text is unchanged in the current record; later review-packet pointers and revision-history entries are navigation only. It adds to the alpha-5 obligation table the source edition and its checksum, the transcriptions and reading A1, the local premises, the Q2 section obstruction, the failure checks, the validation cases and the classifications as separately reviewable parts, with questions from issue #122 and exclusions. See also the [source locator map](rcds-001-review-packet.md#source-locator-map) and [coverage and evidence reconciliation](rcds-001-review-packet.md#coverage-and-evidence-reconciliation). Suggested start: [Q4, exactly one guarded solution](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q4-exactly-one-guarded-solution). Review issue: [#122](https://github.com/cdcavell/RCDS/issues/122). Submission and independence requirements are the same as for the alpha-5 packet.

## RCDS-002 review

RCDS-002 provisionally reproduces Freyd's interval theorem in the category of sets: the unit interval with its endpoints and the doubling map is the universal solution (terminal coalgebra) of Freyd's interval system, Leinster (2011), Theorem 2.1. It came after the alpha-5 release, so it has its own packet: the [RCDS-002 independent mathematical review packet](rcds-002-review-packet.md), pinned to commit [`f4b8594`](https://github.com/cdcavell/RCDS/commit/f4b8594c9d176745653d5eb707d5103fb7f588cd). It lists Lemma P, G1–G6 and the two bounded comparisons (with RCDS-005 and RCDS-003) as separately reviewable parts, with exclusions and questions for the reviewer. Background: categories and functors, coalgebras and terminal objects, pushouts of sets, binary expansions of reals. Suggested start: [G3, the interval fixed point](https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md#g3-the-interval-coalgebra-is-a-fixed-point). Review issue: [#141](https://github.com/cdcavell/RCDS/issues/141). Submission and independence requirements are the same as for the alpha-5 packet.

## RCDS-003 review

The [RCDS-003 independent mathematical review packet](rcds-003-review-packet.md) uses the same alpha-5 evidence as the original route, with separately reviewable parts for definitions, P1–P6, source editions, symbolic validation, the failed singleton-source test and classification integrity. Suggested start: P2, the empty initial algebra. The full review must cover A–D in [#104](https://github.com/cdcavell/RCDS/issues/104); source verification by the maintainer is already recorded but does not independently verify the mathematics. No other investigation is imported, and the independent review remains pending.

## What a review counts as

- A one-obligation review is recorded as partial coverage. It does not close or accept an investigation; each review issue keeps its own coverage requirement.
- The maintainer reconciles each response in the investigation record's review log, as the packet describes. A correction, a gap or a refutation is a useful research result and is recorded as such.
- AI-generated assessments alone and maintainer self-review do not count as independent review. A qualified independent human reviewer may disclose AI support while distinguishing their own mathematical assessment from generated output, subject to the packet and the individual review issue's requirements. Page visits, stars, forks and watchers are not evidence of correctness, and no review issue is closed on such a basis.

## Earlier request for RCDS-005

The earlier public request for RCDS-005, [AsiBackbone organization Discussion #89](https://github.com/orgs/AsiBackbone/discussions/89) (2026-12-13), offers four scopes at an earlier snapshot, commit `c8e53ee`; at that snapshot the finite artifact was a Python script, since replaced by C# checks. It remains open and its scopes remain valid for that snapshot. Findings posted there should also be linked from [#21](https://github.com/cdcavell/RCDS/issues/21). For the mathematical arguments, the alpha-5 packet above is preferred because it pins that release. **Post-alpha-5 update (2026-12-18):** see the [maintainer-approved P2 source disposition](https://github.com/cdcavell/RCDS/blob/64cf1a347702a2b2930ec61d076d1ad20b46c0d3/docs/investigations/RCDS-005.md#maintainer-locator-verification-and-p2-disposition-2026-12-18) (PR #171) alongside the [alpha-5 packet](alpha-5-review-packet.md#exact-snapshot). The positive P2 Hilbert direct-sum norm identity is now a *reproduction (provisional)* of the finite-partition remark after Dieudonné (5.3.6), printed p. 96; the proof and negative controls are unchanged, as is P3's classification. Reviewers assessing the current source classification should record the later evidence commit as well as the alpha-5 proof commit. The historical release is unchanged; #21 remains open for independent human review.

---

Drafted with AI assistance (Anthropic Claude) at the maintainer's request, issue [#151](https://github.com/cdcavell/RCDS/issues/151). Follow-up editorial review with AI assistance (OpenAI ChatGPT). RCDS-001 packet pointers added with AI assistance (Anthropic Claude) under issue [#122](https://github.com/cdcavell/RCDS/issues/122). RCDS-003 packet pointers added with AI assistance (OpenAI ChatGPT) under issue [#104](https://github.com/cdcavell/RCDS/issues/104). The applicable packets and investigation records govern wherever this page differs from them.
