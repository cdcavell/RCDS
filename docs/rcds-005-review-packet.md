# RCDS-005 independent mathematical review packet

> **Open for review (note added 2026-12-30).** After this packet was published, the maintainer [accepted the RCDS-005 results for the working paper without independent review](investigations/RCDS-005.md#maintainer-decision-acceptance-without-independent-review-2026-12-30). Review [stays open](investigations/RCDS-005.md#maintainer-decision-review-stays-open-2026-12-30) on [#21](https://github.com/cdcavell/RCDS/issues/21), and the invitation and instructions below still apply.

> **Invitation:** review one bounded part of the even/odd splitting argument, not the entire research programme. Positive, negative, corrected and inconclusive outcomes are equally welcome. This is an invitation for technically informed independent human review, not a claim of peer review or validation.

## Exact snapshot

- Authoritative record: [RCDS-005 at commit `6898e1a`](https://github.com/cdcavell/RCDS/blob/6898e1a9fe427b349c65379e41293facbf99bb98/docs/investigations/RCDS-005.md).
- Full commit: [`6898e1a9fe427b349c65379e41293facbf99bb98`](https://github.com/cdcavell/RCDS/commit/6898e1a9fe427b349c65379e41293facbf99bb98), merged 2026-12-18 through PR #171.
- Review issue: [#21](https://github.com/cdcavell/RCDS/issues/21). The issue remains open pending qualifying independent human review.
- This snapshot includes the maintainer's verification of all 17 existing source locators and the finite-partition remark following Dieudonné (5.3.6), printed p. 96 of the fourth printing (1963). That verification establishes source traceability, not the correctness of the derivations.
- The earlier [alpha-5 packet](alpha-5-review-packet.md#choose-one-obligation) remains an immutable release packet. Use this dedicated packet for the current P2 classification and identify the actual commit reviewed.

The investigation record is authoritative. This packet selects and organizes its existing material; it adds no argument, classification or review outcome.

## Sources and locator boundary

The principal checked sources are:

- Jean Dieudonné, *Foundations of Modern Analysis*, Academic Press, 1960, fourth printing (1963): (5.3.4)–(5.3.6), pp. 95–96; the finite-partition remark immediately following (5.3.6), p. 96; §5.4, pp. 98–99; (5.6.1) and the following example, p. 102; §6.2, p. 114; §6.4–§6.5, pp. 117–120; (6.6.2), p. 124; §8.1, pp. 143–144; and §8.12, pp. 174–178.
- Garrett Birkhoff, *Lattice Theory*, revised edition, AMS Colloquium Publications XXV, 1948: Ch. I §3 p. 3, §7 pp. 7–8, §8 p. 9, and Ch. XV §2 p. 239.

The [prior-literature record](https://github.com/cdcavell/RCDS/blob/6898e1a9fe427b349c65379e41293facbf99bb98/docs/investigations/RCDS-005.md#prior-literature) gives the exact source mapping, deviations, failed and inaccessible leads, bounded search scope and stopping point. The [maintainer disposition](https://github.com/cdcavell/RCDS/blob/6898e1a9fe427b349c65379e41293facbf99bb98/docs/investigations/RCDS-005.md#maintainer-locator-verification-and-p2-disposition-2026-12-18) records the later P2 classification. Reviewers should distinguish source-location verification from independent checking of the mathematical specialization and derivation.

## What is being reviewed

Fix real sequences indexed by $\mathbb N=\{0,1,2,\ldots\}$ and the Hilbert space $\ell^2$. The map

$$
u(x)=((x_0,x_2,x_4,\ldots),(x_1,x_3,x_5,\ldots))
$$

splits even and odd coordinates, and $J$ interleaves two sequences. The record asks whether these maps give a smooth order isomorphism under the stated norm, smoothness and order conventions; it separately compares finite-coordinate observations with the identity and the full coordinate family. The choices in [D1–D8](https://github.com/cdcavell/RCDS/blob/6898e1a9fe427b349c65379e41293facbf99bb98/docs/investigations/RCDS-005.md#definitions-and-assumptions) are part of the hypotheses, not conclusions.

## Choose a part

Partial reports are welcome. A report must name what it checked and what it left unchecked. Full closure of #21 requires collectively adequate independent coverage of the definitions, P1–P7, classifications, limitations and record integrity.

| Part | Pinned target | What to check | Dependencies | Classification at the pinned commit |
| --- | --- | --- | --- | --- |
| Definitions | [D1–D8](https://github.com/cdcavell/RCDS/blob/6898e1a9fe427b349c65379e41293facbf99bb98/docs/investigations/RCDS-005.md#definitions-and-assumptions) | Domains and codomains of $E,O,u,J$; the Hilbert direct-sum norm versus the sum and max norms; coordinatewise/product and lexicographic orders; Fréchet smoothness; observation preorder; finite truncations | Checked source definitions and local conventions | Definitions and choices only |
| P1 | [Square summability](https://github.com/cdcavell/RCDS/blob/6898e1a9fe427b349c65379e41293facbf99bb98/docs/investigations/RCDS-005.md#p1-square-summability) | Partial-sum bounds and passage to the even and odd subseries; exact relation to Dieudonné (5.3.5) | D1, D2, D4 | Reproduction (provisional; independent check pending) |
| P2 | [Norm preservation](https://github.com/cdcavell/RCDS/blob/6898e1a9fe427b349c65379e41293facbf99bb98/docs/investigations/RCDS-005.md#p2-norm-preservation) and [source disposition](https://github.com/cdcavell/RCDS/blob/6898e1a9fe427b349c65379e41293facbf99bb98/docs/investigations/RCDS-005.md#maintainer-locator-verification-and-p2-disposition-2026-12-18) | The partial-sum argument; specialization of the verified finite-partition remark; equality under the D3 norm; failure under the sum and max norms; preservation of the superseded lookup history | P1; D2–D4; Dieudonné (5.3.6) and following remark | Positive D3 result: reproduction (provisional); alternative-norm failures: counterexamples |
| P3 | [Inverse identities](https://github.com/cdcavell/RCDS/blob/6898e1a9fe427b349c65379e41293facbf99bb98/docs/investigations/RCDS-005.md#p3-inverse-identities) | $J$ maps $\ell^2\times\ell^2$ into $\ell^2$; both coordinatewise inverse identities; no source or novelty inference beyond the bounded search | P1; D1, D2, D4 | Proved, source not located; no originality inferred |
| P4 | [Smoothness](https://github.com/cdcavell/RCDS/blob/6898e1a9fe427b349c65379e41293facbf99bb98/docs/investigations/RCDS-005.md#p4-smoothness) | Bounded linearity of $u$ and $J$; derivatives and higher derivatives; why equivalent product norms preserve the smoothness conclusion although only D3 preserves the norm | P1–P3; D3, D4, D6; Dieudonné §5.6, §8.1, §8.12 | Reproduction (provisional; independent check pending) |
| P5 | [Order](https://github.com/cdcavell/RCDS/blob/6898e1a9fe427b349c65379e41293facbf99bb98/docs/investigations/RCDS-005.md#p5-order) | Coordinatewise preservation and reflection; the two explicit lexicographic witnesses; keep the order pairs distinct and check that every witness lies in $\ell^2$ | P1, P3; D4, D5; Birkhoff definitions | Coordinatewise result: proved, source not located; lexicographic failures: counterexamples |
| P6 | [Observation comparison](https://github.com/cdcavell/RCDS/blob/6898e1a9fe427b349c65379e41293facbf99bb98/docs/investigations/RCDS-005.md#p6-observation-comparison) | Factorization direction; collisions for every finite prefix and finite coordinate subfamily; exact recovery from the full coordinate family and from all finite prefixes jointly; no topology, stability or observer claim | D1, D2, D7 | Positive factorizations: derived from local definitions; failures: counterexamples |
| P7 | [Prior literature](https://github.com/cdcavell/RCDS/blob/6898e1a9fe427b349c65379e41293facbf99bb98/docs/investigations/RCDS-005.md#prior-literature), including the [final search pass](https://github.com/cdcavell/RCDS/blob/6898e1a9fe427b349c65379e41293facbf99bb98/docs/investigations/RCDS-005.md#final-search-pass-2026-12-13) | Source editions and locators; the acceptance rule, access limits and stopping point; the 2026-12-18 P2 update; whether each source supports only what the record attributes to it | P1–P5 and the methodology's classification rules | Bounded lookup completed; no novelty claim |
| Outcome and limits | [Draft conclusions](https://github.com/cdcavell/RCDS/blob/6898e1a9fe427b349c65379e41293facbf99bb98/docs/investigations/RCDS-005.md#draft-conclusions-issue-22-provisional), [limitations](https://github.com/cdcavell/RCDS/blob/6898e1a9fe427b349c65379e41293facbf99bb98/docs/investigations/RCDS-005.md#limitations-and-open-steps) and [review status](https://github.com/cdcavell/RCDS/blob/6898e1a9fe427b349c65379e41293facbf99bb98/docs/investigations/RCDS-005.md#review-status) | That the summary follows only from the checked parts; that finite checks are illustrations; that iterates, other norms/orders, functorial structure, time, causality and physical interpretation are not claimed | Parts actually reviewed | Provisional; independent review pending |

## Questions for the reviewer

1. Are every map, norm, order and observation comparison typed consistently under D1–D8?
2. Does each inference in P1–P6 follow under the stated hypotheses, including convergence steps, boundary cases and both inverse directions?
3. Does the verified finite-partition remark actually specialize to the positive P2 statement as recorded, without also establishing more than the record claims?
4. Are the negative examples valid counterexamples to precisely the stronger statements named?
5. Do the source mappings and claim classifications match the evidence, including the bounded P7 stopping point and the absence of any novelty inference?
6. Do the draft conclusions and manuscript summary stay within the reviewed obligations and limitations?

## How to submit a review

Post on [issue #21](https://github.com/cdcavell/RCDS/issues/21), or arrange a private submission with the maintainer if identity or qualifications require it. Include:

- Attributable identity, relevant technical background, date, declaration of independence from producing the argument and any AI assistance, distinguishing the person's own assessment from generated output.
- Exact reviewed commit, rows and scopes checked, source editions and locators consulted, dependencies, access limitations and omissions.
- For each part: **supported as written**, **supported with correction**, **unresolved**, or **refuted**, with reasoning, counterexamples or proposed corrections.
- What remains unchecked and whether any correction needs independent recheck.

Only technically informed independent human review satisfies #21. Partial coverage is useful but does not by itself close the full issue. AI review, maintainer self-review, source-locator verification, popularity metrics and passing software checks do not substitute for independent mathematical scrutiny. The maintainer reconciles reports in the authoritative record while preserving superseded entries and failures.

## Excluded from this review

- Novelty, unless a separate checked literature result with an exact locator is supplied; the completed bounded search is not a novelty claim.
- Iterates of $u$, unfolding chains, limits or colimits, other sequence spaces or index sets, complex scalars, other norms, orders or smoothness notions.
- A common endofunctor, initial or terminal object, causal structure, physical observation, spacetime, horizons, emergence of time or empirical interpretation.
- Acceptance of RCDS-002 or RCDS-004 comparisons that cite RCDS-005; those remain under their own records and review issues.
- Code review alone. Finite computation may expose a discrepancy but cannot establish the infinite-dimensional statements.

## Optional finite illustrations

The C# checks at the pinned commit live in [`src/RCDS.Core/Rcds005/`](https://github.com/cdcavell/RCDS/tree/6898e1a9fe427b349c65379e41293facbf99bb98/src/RCDS.Core/Rcds005) with tests in [`tests/RCDS.Core.Tests/Rcds005/`](https://github.com/cdcavell/RCDS/tree/6898e1a9fe427b349c65379e41293facbf99bb98/tests/RCDS.Core.Tests/Rcds005). With the SDK pinned by `global.json`:

```bash
git checkout 6898e1a9fe427b349c65379e41293facbf99bb98
dotnet test --project tests/RCDS.Core.Tests --filter "FullyQualifiedName~Rcds005"
```

These finite checks are optional illustrations and regression tests. They do not prove P1–P6 or satisfy #21.

## Attribution

Prepared with OpenAI Codex assistance at Christopher D. Cavell's request under [issue #21](https://github.com/cdcavell/RCDS/issues/21), from the pinned authoritative record. Navigation and review preparation only: no proof, source claim, classification, scope or independent review outcome is added. The investigation record and [attribution policy](attribution-policy.md) govern wherever this packet differs from them. Maintainer review of this packet is pending.
