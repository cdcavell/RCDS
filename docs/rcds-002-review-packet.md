# RCDS-002 independent mathematical review packet

> **Invitation:** check one or more bounded parts of the RCDS-002 reproduction of Freyd's interval theorem in the category of sets, or one of its two bounded comparisons. Supported, corrected, unresolved and refuted outcomes are equally welcome. This is an invitation for technically informed independent human review under [issue #141](https://github.com/cdcavell/RCDS/issues/141), not a claim of peer review or validation. Every argument below was drafted with AI assistance and has so far been checked only by AI assistants and the maintainer.

## Exact snapshot

- **Reviewed commit:** [`f4b8594c9d176745653d5eb707d5103fb7f588cd`](https://github.com/cdcavell/RCDS/commit/f4b8594c9d176745653d5eb707d5103fb7f588cd) on `main` (merge of PR #165, 2026-12-18). All review targets below are immutable permalinks into the [RCDS-002 record at that commit](https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md). The [current record](investigations/RCDS-002.md) may change later; review the pinned text.
- **Earlier evidence pins in issue #141.** The pinned record carries the same text as the earlier pins for every part under review: the derivations G1–G6 are unchanged since [`ceb7784`](https://github.com/cdcavell/RCDS/blob/ceb7784242b9650463ad43c975c0760d9152e2cb/docs/investigations/RCDS-002.md#results) (PR #160), the RCDS-005 comparison K1–K9 since [`719a5cd`](https://github.com/cdcavell/RCDS/blob/719a5cd626dd9b9c5ea8a2fbc50ce0e29951a640/docs/investigations/RCDS-002.md#bounded-comparison-with-rcds-005-issue-139-2026-12-18) (PR #162; one later sentence only points to the RCDS-003 comparison), and the RCDS-003 comparison V1–V11 since [`0249efe`](https://github.com/cdcavell/RCDS/blob/0249efed150e2987520e8b161c730fca85330486/docs/investigations/RCDS-002.md#bounded-comparison-with-rcds-003-issue-163-2026-12-18) (PR #164). The only later record change is the laboratory pointer of PR #165, which changes no argument.
- **Source edition.** Leinster, *A general theory of self-similarity*, read as arXiv:1010.4474v2 (9 November 2010, 81 pages, SHA-256 `d2386c714e0d2a17cf1bcd7b5c0fc84363672b104d64be1655794c3807c08647`). Every page locator is a printed page of that edition, which equals its PDF page; locators do not transfer to the published version (Adv. Math. 226 (2011), [doi:10.1016/j.aim.2010.10.009](https://doi.org/10.1016/j.aim.2010.10.009)). The maintainer confirmed the transcriptions of pp. 11, 12, 16, 37, 38 and 63 (lookup L1) and the locators (lookup L2) on 2026-12-18; that covers transcription and placement, not mathematics.
- **Review issue:** [#141](https://github.com/cdcavell/RCDS/issues/141). At the pinned commit no part of RCDS-002 has had independent human review.

## What is being reviewed

The question is whether, in $\mathbf{Set}$, the unit interval with its two endpoints and the doubling map is the universal solution of Freyd's interval system, in the sense of Leinster's Definition 2.9: a terminal coalgebra for $M\otimes-$ on the category $\mathcal C=\langle\mathbb A,\mathbf{Set}\rangle$ of pairs of sets with two injective endpoint maps with disjoint images (Theorem 2.1, p. 12, attributed there to Freyd). The record reproduces it by a direct argument. The result is expected to be standard; no originality is claimed.

- **Category:** $\mathbb A$ has objects $0,1$ and two parallel arrows $\sigma,\tau:0\to1$. $\mathcal C$ has objects $X_0\rightrightarrows X_1$ ($u=X\sigma$, $v=X\tau$ injective with disjoint images) and maps commuting with both ([definitions](https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md#definitions-and-assumptions)).
- **Endofunctor:** $G(X)_0=X_0$ and $G(X)_1$ is the pushout of two copies of $X_1$ gluing the $v$-end of the first to the $u$-end of the second (Lemma P); G2 identifies $M\otimes-$ with $G$ by a natural isomorphism $\eta$.
- **Candidate:** $I=(\{\star\}\rightrightarrows[0,1])$ with $u(\star)=0$, $v(\star)=1$, and $\iota$ the identity on $\{\star\}$ and $t\mapsto2t$ into $G(I)_1\cong[0,2]$.
- **Claim reviewed:** $(I,\iota)$ is a fixed point (G3) and is terminal among all $G$-coalgebras in $\mathcal C$ (G4), hence, through $\eta$, a universal solution in the sense of Definition 2.9. A fixed point alone is not the claim: the controls in G5 are fixed points that are not terminal.

## Choose an obligation

A reviewer may take any row, inspect its prerequisites to the extent needed, and report only the scope actually checked. A review of some rows is recorded as partial coverage; issue #141 stays open until the reviews together cover every row. No software is needed: the arguments are written out in the record.

### Source reproduction (issue #138)

| Part | Pinned target | What to check | Depends on | Classification at the pinned commit |
| --- | --- | --- | --- | --- |
| Lemma P | [Lemma P. The pushout](https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md#lemma-p-the-pushout) | The quotient description of $G(X)_1$; functoriality of $G$ on all diagrams; P1 (injective copy maps), P2 (overlap exactly the glued pairs) and P3 (no endpoint in the overlap), with where injectivity and disjointness are used; $G(X)\in\mathcal C$; the count $2\vert X_1\vert-\vert X_0\vert$ | Standard pushouts of sets | Used by every later step; uses the standard construction of pushouts without a source locator |
| G1 | [G1. Freyd's module is an equational system](https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md#g1-freyds-module-is-an-equational-system) | Module laws for diagram (20) (typing, identity, composition, vacuous interchange); finiteness (Definition 2.6); nondegeneracy via the Example 4.2 characterization, and the identification $\mathcal C=\langle\mathbb A,\mathbf{Set}\rangle$ | Example 2.4 and diagram (20), p. 16; Definitions 2.6–2.8, p. 17; Example 4.2, p. 21 | Provisional reproduction; nondegeneracy conditional on the statement of Theorem 4.11 (its proof was not read) |
| G2 | [G2. The tensor endofunctor is naturally isomorphic to G](https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md#g2-the-tensor-endofunctor-is-naturally-isomorphic-to-g) | The coend computation of $(M\otimes X)_0$ and $(M\otimes X)_1$; that the generating identifications glue exactly the $v$-end of the first copy to the $u$-end of the second; well-definedness, bijectivity and naturality of $\eta$; the transport of coalgebras $(X,\xi)\mapsto(X,\eta_X\circ\xi)$ as an isomorphism of coalgebra categories | p. 16 (not a numbered result); Appendix A, pp. 70–71; Lemma P | Provisional reproduction (natural isomorphism; ambiguity A1 resolved); transport derived from local definitions |
| G3 | [G3. The interval coalgebra is a fixed point](https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md#g3-the-interval-coalgebra-is-a-fixed-point) | $I\in\mathcal C$; the identification $\kappa:G(I)_1\to[0,2]$ (convention C-2) is well defined and bijective; both squares at $u$ and $v$; $\iota$ is an isomorphism in $\mathcal C$ | p. 12, pictures (10)–(11); Lemma P (P2) | Provisional reproduction |
| G4 | [G4. Terminality (Theorem 2.1)](https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md#g4-terminality-theorem-21) | Reduction of the coalgebra square to condition (S); existence of choice sequences; Lemma A (forced digits at the endpoints) and Lemma B (two choice sequences differ only by the tails $0,1,1,\dots$ and $1,0,0,\dots$); existence by the digit series; uniqueness by the telescoping bound and the Archimedean property; the hypotheses used; transport to $M$-coalgebras | Theorem 2.1 and its sketch, p. 12; Definition 2.9, p. 18; Lemma P; G2 | Provisional reproduction by the direct route; the source route (Example 10.5, Corollary 9.7, Proposition 5.9, Theorem B.1) was not used and is unchecked |
| G5 | [G5. Controls](https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md#g5-controls) | (i) the empty object is a fixed point and not terminal; (ii) the dyadic interval $J$ is a fixed point, and the argument through $1/3$ that it is not terminal; (iii) on all diagrams (injectivity and disjointness dropped) $T=(\{\star\}\rightrightarrows\{\star\})$ is the terminal $G$-coalgebra; that none of these contradicts Theorem 2.1 | pp. 10, 12, 56; G4 uniqueness argument for (ii) | (i), (iii) provisional reproductions of source remarks; (ii) derived from local definitions; (iii) a provisional counterexample to the statement with the hypothesis removed |
| G6 | [G6. Exact validation cases](https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md#g6-exact-validation-cases) | That the predicted values were derived from the transcribed source and conventions, not from the code; the typed sector sequences of Example 6.4 for $7/16$, $2/3$ and the families (29)–(33); the connecting maps; that no limit object is inferred from truncations (Warning 6.2) | Example 6.4, pp. 37–38 | Computational finding (illustration only); proves none of G1–G5 |
| Conclusion | [Draft conclusion for G1–G6](https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md#draft-conclusion-for-g1g6) | That the conclusion states no more than G1–G5 support, including the fixed-point/universal-solution and truncation/limit distinctions and the listed dependencies | G1–G6 | Provisional |

### Bounded comparison with RCDS-005 (issue #139)

| Part | Pinned target | What to check | Depends on | Classification at the pinned commit |
| --- | --- | --- | --- | --- |
| Correspondence and K1–K9 | [Bounded comparison with RCDS-005](https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md#bounded-comparison-with-rcds-005-issue-139-2026-12-18), [condition table](https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md#condition-by-condition-table) | The declared correspondence ($I\leftrightarrow\ell^2$, $\iota\leftrightarrow u_5$, copy maps $c_L,c_R\leftrightarrow a,b$); the derived copy maps $c_L(s)=s/2$, $c_R(s)=(s+1)/2$; each status K1–K9; the K5 failure witness $w=(1,1,0,\dots)$; whether K1, K2, K6 and K7 are typed correctly as failures of the declared data rather than impossibility claims | Lemma P, G3, G4; RCDS-005 D2–D5, P2, P3, P5 at `ceb7784` | Comparison inputs AI-drafted; no independent review |
| Outcome | [Outcome](https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md#outcome) | Whether K3 and K4 (an isomorphism onto a two-copy composite; two injective copy maps meeting in one point) justify *partial analogy*, or are too generic, which would move the outcome to *no material connection*; that no outcome is called a counterexample or instance | K1–K9 | Partial analogy (provisional); RCDS-005 inputs separately pending under [#21](https://github.com/cdcavell/RCDS/issues/21) (acceptance gate [#23](https://github.com/cdcavell/RCDS/issues/23) separate) |

### Bounded comparison with RCDS-003 (issue #163)

| Part | Pinned target | What to check | Depends on | Classification at the pinned commit |
| --- | --- | --- | --- | --- |
| Correspondence | [Declared correspondence](https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md#declared-correspondence-1) | The comparison of coalgebras through a pair $(F,\lambda)$ with $\lambda:F\circ G\Rightarrow P\circ F$, its typing and direction, and the restriction to the evaluation functors $\mathrm{ev}_0$, $\mathrm{ev}_1$ | Definition 1.1, p. 7; RCDS-003 definitions | AI-drafted; no independent review |
| Lemmas N, Z, F | [Supporting derivations](https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md#supporting-derivations) | N: the only natural endomap of $\mathrm{ev}_a$ is the identity, so the only $\mathrm{ev}_a\Rightarrow P\circ\mathrm{ev}_a$ is the diagonal; Z: $\mathcal C$ has no terminal object; F: the only finite fixed point of $G$ in $\mathcal C$ is the empty object | Lemma P; test objects $Y_0$, $Y_1$ | Derived from local definitions; local to the comparison |
| V1–V11 | [Condition table](https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md#condition-by-condition-table-1) | V5: no natural $\lambda$ through $\mathrm{ev}_1$ (witness $i_L(1)=i_R(0)$); V6: the $\mathrm{ev}_0$ comparison sends $J$ and $I$ to the same singleton, so it does not reflect terminality, and $\Delta$ is not a natural isomorphism; V7: the diagonal-image obstruction; V9: the excluded collapse case $T$ and the shared terminal-object argument; the distinction between failed correspondences and counterexamples to theorems | Lemmas N, Z, F; Lemma P, G3–G5; RCDS-003 003-P1 to 003-P6 at `719a5cd` | AI-drafted; no independent review |
| Outcome | [Outcome](https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md#outcome-1) | Whether *no material connection* or *partial analogy* fits the declared correspondence, given V4, V6, V7, V9 and V10; other functors and categories were not investigated | V1–V11 | No material connection (provisional); RCDS-003 inputs separately pending under [#104](https://github.com/cdcavell/RCDS/issues/104) |

A comparison reviewer judges the comparison as declared. The RCDS-005 and RCDS-003 statements it cites are inputs with their own review issues; a comparison review does not review them, and they are not reviewed here.

## Questions for the reviewer

For each part checked, please address whichever apply:

1. **Source and typing.** Is the source definition or condition stated correctly, with its hypotheses, and is every map typed with the right domain and codomain?
2. **Compatibility and existence.** Do the squares commute as claimed; is each construction well defined?
3. **Uniqueness and reversibility.** Is uniqueness proved separately from existence; is each claimed inverse two-sided?
4. **Boundary cases.** Empty objects, singletons, the overlap point $\tfrac12$, and the collapse case $T$.
5. **Category errors.** Is any step confusing a fixed point with a terminal coalgebra, a bijection of underlying sets with an isomorphism in $\mathcal C$, a truncation with a limit, or a failed correspondence with a counterexample?
6. **Comparisons.** Are the comparison maps typed and natural as claimed; is terminality preserved or reflected as claimed; do the shared properties justify the recorded materiality judgment?

## How to submit a review

Post on [issue #141](https://github.com/cdcavell/RCDS/issues/141), or contact the maintainer privately if identity or qualifications need a private arrangement. The submission and independence requirements are those of the [alpha-5 packet](alpha-5-review-packet.md#how-to-submit-a-review), with this commit and issue in place of the alpha-5 ones. In summary, include:

- Reviewer name or attributable identity, relevant expertise, date, and independence from the production of the arguments; disclose any AI assistance and distinguish your own assessment from generated output.
- Reviewed commit (`f4b8594c9d176745653d5eb707d5103fb7f588cd`), the parts checked from the tables above, the source edition and pages consulted, and what was not checked.
- For each part: **supported as written**, **supported with corrections**, **unresolved** or **refuted**, with reasons, and any error, gap or counterexample; for a comparison outcome, whether you agree with the recorded classification and why.

The maintainer records each response in the record's [review status](https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md#review-status) and revision history; corrected text is marked for recheck, and the register and living preprint follow the record (issue [#142](https://github.com/cdcavell/RCDS/issues/142)). A favorable review is recorded as independently reviewed, not as an accepted finding: acceptance needs a separate, explicit maintainer decision. Nothing here claims formal peer review, and no review outcome has been invented.

## Excluded from this review

- The topological Theorem 2.2 and the source route to Theorem 2.1 (Example 10.5, Corollary 9.7, Proposition 5.9, Theorem B.1), condition S, and the proof of Theorem 4.11.
- General equational systems, the variants $M^{(k)}$ for $k\ge3$, the circle and other §10 examples, Julia sets, products and subdivisions of systems, and the discrete Cantor system (candidate C0).
- Metric, embedding and topological structure; recoverability of components; reversibility at every depth.
- Whether Theorem 2.1 survives dropping injectivity while keeping disjoint images (not investigated).
- The RCDS-005 and RCDS-003 records themselves (their own review issues #21 and #104), other functors or categories for either comparison, and the RCDS-001 and RCDS-006 reviews (#122, #89).
- The C# finite checks and the laboratory explorer as evidence: they illustrate and can refute a transcription, but no review of the code is needed or counts towards #141.

## Optional finite illustrations

The finite checks live in [`src/RCDS.Core/Rcds002/`](https://github.com/cdcavell/RCDS/tree/f4b8594c9d176745653d5eb707d5103fb7f588cd/src/RCDS.Core/Rcds002) with tests in [`tests/RCDS.Core.Tests/Rcds002/`](https://github.com/cdcavell/RCDS/tree/f4b8594c9d176745653d5eb707d5103fb7f588cd/tests/RCDS.Core.Tests/Rcds002). With .NET SDK 10.0.404, from a clone checked out at the pinned commit:

```bash
git checkout f4b8594c9d176745653d5eb707d5103fb7f588cd
dotnet test --project tests/RCDS.Core.Tests --filter "FullyQualifiedName~Rcds002"
```

These are optional. They are not part of any proof and are not a substitute for review.

## Attribution

Prepared with AI assistance (Anthropic Claude) at Christopher D. Cavell's request under [issue #141](https://github.com/cdcavell/RCDS/issues/141), from the pinned RCDS-002 record. It adds no derivation, changes no classification and records no review. The record and the [attribution policy](attribution-policy.md) govern wherever this packet differs from them. **Review status:** not yet reviewed by the maintainer.
