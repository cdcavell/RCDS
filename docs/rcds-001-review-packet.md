# RCDS-001 independent mathematical review packet

> **Invitation:** check one or more bounded parts of the RCDS-001 reproduction of one guarded feedback loop on streams in the category of sets, following Basold and Ralaivaosaona (CALCO 2023). Supported, corrected, unresolved and refuted outcomes are equally welcome. This is an invitation for technically informed independent human review under [issue #122](https://github.com/cdcavell/RCDS/issues/122), not a claim of peer review or validation. The arguments were drafted and checked with AI assistance; the maintainer confirmed source links, locators, transcriptions and the adopted reading A1, not the mathematical arguments independently.

## Exact snapshot

- **Commit to review:** [`22d081370aa14358bfd7f8542fbb06445638f960`](https://github.com/cdcavell/RCDS/commit/22d081370aa14358bfd7f8542fbb06445638f960), tag [`v0.0.0-alpha-5`](https://github.com/cdcavell/RCDS/tree/v0.0.0-alpha-5). All review targets below are immutable permalinks into the [RCDS-001 record at that commit](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md). The [current record](investigations/RCDS-001.md) may change later; review the pinned text.
- **Same commit as the alpha-5 packet.** This is the commit of the [alpha-5 review packet](alpha-5-review-packet.md) and of the maintainer's earlier comment on #122, so a review begun from either packet reviews the same text. The record, the RCDS-001 planning document, the C# checks in `src/RCDS.Core/Rcds001/` and their tests are byte-identical at this commit and at `main` commit `d192fc6bc5caca62eef6f4abf3267c786510ea1a` (2026-12-18), the commit this packet was prepared from; the Q1–Q6 argument text is unchanged since [`5dfa394`](https://github.com/cdcavell/RCDS/blob/5dfa394de7af63785561e9cb5af84720bd3bb65a/docs/investigations/RCDS-001.md#results) (PR #127). Later record changes made only status, laboratory and manuscript pointers.
- **Source edition.** Henning Basold and Tanjona Ralaivaosaona, *Composition and Recursion for Causal Structures*, 10th Conference on Algebra and Coalgebra in Computer Science (CALCO 2023), LIPIcs 270, paper 18, pp. 18:1–18:17, [doi:10.4230/LIPIcs.CALCO.2023.18](https://doi.org/10.4230/LIPIcs.CALCO.2023.18) ([published PDF](https://drops.dagstuhl.de/storage/00lipics/lipics-vol270-calco2023/LIPIcs.CALCO.2023.18/LIPIcs.CALCO.2023.18.pdf)). Every Basold–Ralaivaosaona page locator is a printed page of the published edition (18:N). The maintainer-supplied copy used for every transcription has 17 pages, PDF creation date 25 August 2023 and SHA-256 `d1503e9672c799106c5d98150c771448d4fcfa985d49a2145d50bf04575c21e5`. The authors' copy (18:1–18:21, with a proof appendix) is not used for any locator; its numbering differs after Theorem 16.
- **What the maintainer has confirmed.** The source links and all 12 evidence-table locators (issue #118), the transcriptions of lookups L1, L2 and L3 (pp. 18:3–18:6, 18:9–18:11, 18:14, 18:15), and the single-guard reading A1, all on 2026-12-17. That covers placement, transcription and one reading of an ambiguous definition, not mathematics. See the [source-link confirmation (PR #123)](https://github.com/cdcavell/RCDS/pull/123#issuecomment-7811455562), [12-locator attestation (PR #124)](https://github.com/cdcavell/RCDS/pull/124#issuecomment-7812039916), [L1 and A1 (PR #125)](https://github.com/cdcavell/RCDS/pull/125#issuecomment-7813624057), [L2 (PR #126)](https://github.com/cdcavell/RCDS/pull/126#issuecomment-7815017249) and [L3 (PR #127)](https://github.com/cdcavell/RCDS/pull/127#issuecomment-7815370924).
- **Review issue:** [#122](https://github.com/cdcavell/RCDS/issues/122). At the pinned commit no part of RCDS-001 has had independent human review.

## Source locator map

This map collects the already recorded locators from the [pinned primary-source audit](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/rcds-001-preliminary-definitions.md#issue-118-primary-source-audit-2026-12-17), [prior literature](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#prior-literature), [definitions](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#definitions-and-assumptions) and [bibliography](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/literature/bibliography.bib). It is a navigation aid, not a fresh source audit. The main published PDF is the edition identified above; the supporting publications have their own page numbering.

| Basold–Ralaivaosaona, published edition | Locator | Relevance to the bounded review |
| --- | --- | --- |
| Ambient assumptions | §2.2, p. 18:5 | Setting for Q1–Q5 |
| Final chain and later modality | Lemma 2 and §2.1, pp. 18:3–18:4 | C3–C4, Q1; contractiveness and existence boundary for Q4 |
| Causal morphism | Definition 3, p. 18:5 | Q2 and Q5 |
| Chain map correspondence | Theorem 4, pp. 18:5–18:6 | Q2; section hypothesis, failed approach and direct alternative |
| Stream example | Example 5, p. 18:6 | Q1–Q2; printed inverse typing and inhabited-alphabet condition |
| Metric presentation | Definition 7, Theorem 8, p. 18:7 | Locator verified in #118; **excluded**, unresolved metric transcription is not a dependency |
| Enriched SMC and specialization | Theorem 10, pp. 18:8–18:9; $P_\sigma$, p. 18:9 | Context for composition and chosen instance; no general monoidal-category theorem reproduced |
| Initial value | Definition 11, Proposition 12, p. 18:9 | Q3; typed product comparison |
| Feedback morphism and solution | Definition 13, Equation (1), p. 18:10 | A1, Q4; separate raw and guarded maps |
| Relative trace | Theorem 16, Equation (2), p. 18:11; Remark 17, p. 18:12; Corollary 18, p. 18:13 | A1 and Q5 use the trace expression; general trace axioms, remark and corollary excluded |
| Linear stream specialization | Definition 19, Theorem 20, p. 18:14; §5.1, pp. 18:14–18:15 | Context; initial value and next-map transcriptions L2/L3 and A1 use the explicit stream formulas, not the linear theorem |
| Probabilistic incompatibility | §5.2, p. 18:15 | Locator verified in #118; excluded |

For Q2's index conventions and definition comparison, consult these two supporting publications, already recorded in Prior literature and bibliography:

| Supporting source | Edition and locators | Use |
| --- | --- | --- |
| Hansen, Kupke and Rutten, *Stream Differential Equations: Specification Formats and Solution Methods* ([DOI](https://doi.org/10.23638/LMCS-13(1:3)2017)) | [arXiv 1609.08367v2](https://arxiv.org/pdf/1609.08367v2), LMCS 13(1:3), 2017; §8.3, p. 35; Propositions 8.11–8.12 and Theorem 8.14, p. 36; §8.4, Equation (8.18), p. 37. [Published LMCS PDF](https://lmcs.episciences.org/3118/pdf) was also checked in PR #125. | Position agreement through index $n$ (inclusive) in Q2; p. 36 and p. 37 are context, not reproduced results. |
| Pous and Rot, *Companions, Codensity and Causality* ([DOI](https://doi.org/10.23638/LMCS-15(3:14)2019)) | arXiv 1712.08526, LMCS-header copy (15(3), 2019); Definition 8.1 and Example 8.2, printed p. 14:18. [Published LMCS PDF](https://lmcs.episciences.org/5680/pdf) was also checked in PR #125. | Prefix agreement of length $i$ (strictly earlier indices) and arity comparison; the record uses the endomorphism specialization, not the full heterogeneous definition. |

The maintainer located the supporting passages and supplied page images on 2026-12-17; AI-assisted checks of the published LMCS PDFs are recorded in the bibliography. These are distinct from the main paper's twelve-locator attestation. Independent source and mathematical scrutiny remains pending; the excluded items do not expand the review.

## What is being reviewed

The question is whether, in $\mathbf{Set}$, for streams over an inhabited set $R$, one feedback loop closed with the source's relative trace has exactly one solution, and whether the resulting traced map is causal in the source's categorical sense (Definition 3, p. 18:5). The record reproduces this for one instance by direct arguments. The result is expected to be standard; no originality is claimed.

- **Instance:** $\mathcal C=\mathbf{Set}$, $\alpha=\omega$, the stream functor $S(X)=R\times X$ of Example 5 (p. 18:6) for a fixed inhabited $R$, no parameter chains ($\tau,\gamma$ terminal), $n=m=1$, one feedback wire ($k=1$) and the initial value $i^r$ from a fixed letter $r\in R$ ([definitions](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#definitions-and-assumptions)).
- **Final chain:** $\sigma_i=R^i$ with truncation; $(\blacktriangleright\sigma)_0=1$, $(\blacktriangleright\sigma)_{i+1}=\sigma_i$; $\mathrm{next}_\sigma$ truncates by one letter.
- **Feedback morphism:** a pair of chain maps $f_{\mathrm{out}},h:\sigma\times\sigma\to\sigma$, where $h$ is the **raw** feedback component.
- **Reading A1:** Definition 13 (p. 18:10) prints the raw and the guarded feedback with the same symbol. The record applies the guard $i^r\circ\mathrm{next}_\sigma$ **once**, to the raw $h$, supported by the proof of Theorem 16 (p. 18:11) and the stream specialization at the end of §5.1 (p. 18:15). The twice-guarded reading is not adopted; it would delay the feedback by two positions and change Q6. A reviewer who thinks the source intends the other reading should say so: that is a finding, and the record would restate Q4–Q6 rather than repair them silently.
- **Claim reviewed:** Equation (1) has exactly one solution $s(h)$, a chain map with $s(h)_{j+1}(x)=r\cdot h_j(x{\restriction}j,s(h)_j(x{\restriction}j))$ (Q4), and the traced map $\mathrm{Tr}(f)=f_{\mathrm{out}}\circ\langle\mathrm{id}_\sigma,s(h)\rangle$ is causal (Q5). Q1–Q3 establish the instance; Q6 and the failure checks illustrate it. "Causal" is always the source's categorical property, read on streams as "output prefix of length $i$ depends only on input prefixes of length $i$"; stream positions are indices, not physical time.

## Suggested dependency-focused route

For a reviewer checking the main inference chain rather than one isolated row, a useful order is: **Q2(d) direct prefix-extension correspondence**, including padding independence, naturality and both inverse identities; **Q2(e)–(f) section obstruction**, kept separate as a failure of a sufficient hypothesis rather than of the direct correspondence; **Q4**, including the single-guard reading A1 and separate existence and uniqueness arguments; then **Q5**, which uses only Q2(c)'s forward direction and Q4, not a section. This route is orientation only: it does not replace the remaining rows, change their status or record a review outcome.

## Choose an obligation

A reviewer may take any row, inspect its prerequisites to the extent needed, and report only the scope actually checked. A review of some rows is recorded as partial coverage; issue #122 stays open until the reviews together cover every row. No software is needed: the arguments are written out in the record.

### Transcriptions and the instance

| Part | Pinned target | What to check | Depends on | Classification / review status at the pinned commit |
| --- | --- | --- | --- | --- |
| Source definitions and A1 | [Definitions and assumptions](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#definitions-and-assumptions); [proof obligations, lookups L1–L3](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#proof-obligations) | That the paraphrases of §2.1, §2.2, Definition 3, Theorem 4, Example 5, Definitions 11 and 13, Proposition 12, Equation (1) and Theorem 16 state the source's hypotheses and conclusions correctly; the recorded notation caveats (Example 5's index offset, the direction of the comparison in Definition 11, the overloaded symbol in Definition 13, the symbol $f_1$ in the proof of Theorem 16); whether A1 is the source's intended reading; that p. 18:4 gives existence only for contractive morphisms | Published edition above, pp. 18:3–18:6, 18:9–18:11, 18:14–18:15 | Transcriptions confirmed by the maintainer (placement and wording, not mathematics); A1 adopted by maintainer decision; AI source checks recorded separately |

### Source reproduction (issue #120)

| Part | Pinned target | What to check | Depends on | Classification / review status at the pinned commit |
| --- | --- | --- | --- | --- |
| Local premises C1–C4 | [Draft derivations for Q1 and Q2](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#draft-derivations-for-q1-and-q2-issue-120-2026-12-17) | C1–C2: equality, words, prefixes and concatenation including the empty-word convention; C3: a family is a chain map once the one-step equations hold; C4: the description of limits of $\omega^{\mathrm{op}}$-chains in $\mathbf{Set}$, of chains with a greatest index and of the empty diagram, and that the counit components are the limit projections | p. 18:3 (lookup L2) | C3 transcribed in L2; C1, C2 and C4 are local premises (C4 checked directly); used by Q1–Q5 |
| Q1 | [Q1. The final chain of the stream functor](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q1-the-final-chain-of-the-stream-functor) | Stages $R^i$ with truncation; the limit $\nu S\cong R^\omega$ with prefix projections; $\blacktriangleright\sigma$ and $\mathrm{next}$; finality of the chain as a $\blacktriangleright\circ\overleftarrow S$-coalgebra and, separately, of the head–tail stream coalgebra on $R^\omega$; limit preservation | Example 5, p. 18:6; Lemma 2 and §2.1, pp. 18:3–18:4; p. 18:15; C1–C4 | Provisional reproduction |
| Q2 | [Q2. Chain maps and causal stream functions](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q2-chain-maps-and-causal-stream-functions) | (a) index conventions ($<$ versus $\le$); (b) reduction of Definition 3 to global elements; (c) forward map $g\mapsto Lg$; (d) the prefix-extension inverse, its independence of the padding and its naturality, and that the two maps are mutually inverse; (g) the typed reading of the printed formula $\chi(f)_{n+1}(u)=f(u:s)$; the empty-alphabet boundary | Definition 3 and Theorem 4, p. 18:5; Example 5, p. 18:6; Hansen, Kupke and Rutten §8.3; Pous and Rot Example 8.2; Q1 | $n=m=1$: provisional reproduction of the p. 18:6 equivalence, by a direct argument that does not use Theorem 4's section; $n,m\ge1$ and the global-element reduction: derived from local definitions |
| Q2 section obstruction | [Q2 (e) and (f)](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q2-chain-maps-and-causal-stream-functions); [failed approach](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#failed-approach-reading-p-186-as-supplying-theorem-4s-section) | That every chain map $T\to K(R^\omega)$ is constant, so a section of $\epsilon_{\Phi S}$ **in the chain category** exists only for $\lvert R\rvert=1$; that the pointwise splittings of the projections are not natural for $\lvert R\rvert\ge2$; that this is correctly recorded as failure of Theorem 4's sufficient hypothesis in this instance, and **not** as a refutation of Theorem 4 or of the p. 18:6 conclusion (which Q2 (d) obtains directly); whether the reading of "section in $\overleftarrow{\mathcal C}$" is the source's | Theorem 4 and p. 18:6; C3, C4; Q1 | Counterexample (provisional) to the p. 18:6 inference in this instance |
| Q3 | [Q3. The initial value from a fixed letter](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q3-the-initial-value-from-a-fixed-letter) | $i^r$ is a chain map $\blacktriangleright\sigma\to\sigma$, including the stage-0 boundary; it equals the initial value of Proposition 12 for the point $\eta_X(x)=(r,x)$; it matches the text after Definition 11 and the §5.1 stream initial value (source $i_n$ = record $i^r_{n+1}$) | Definition 11 and Proposition 12, p. 18:9; p. 18:14 (lookup L3); Q1 | Provisional reproduction |
| Q4 | [Q4. Exactly one guarded solution](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q4-exactly-one-guarded-solution) | The stage-0 base; the inductive construction and that the solution is a chain map; uniqueness proved separately from existence; the single guard (A1); the stream form; how uniqueness is obtained here compared with the source's "the unique morphism" (p. 18:10), whose justification is not stated on the pages read | Equation (1), p. 18:10; p. 18:4; Q1, Q3 | Provisional reproduction of Equation (1) and its uniqueness claim for this instance; stream form derived from local definitions |
| Q5 | [Q5. The traced map is causal](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q5-the-traced-map-is-causal) | Typing of $\mathrm{Tr}(f)$ as a chain map; causality of its limit through the forward direction of Q2 (no section needed); that no general trace axiom is used or claimed | Theorem 16 and Equation (2), p. 18:11; p. 18:15; Q2 (c), Q4 | Provisional reproduction |
| Q6 | [Q6. Running sums](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q6-running-sums) | For $R=\mathbb Z$, $r=0$, $f_{\mathrm{out}}=h=$ position-wise addition: $s(h)(x)_k=\sum_{j<k}x_j$ and $\mathrm{Tr}(f)(x)_k=\sum_{j\le k}x_j$ by induction; the exact eight-letter prefix; that no ring or module structure from §5.1 is imported | Q4, Q5 | Derived from local definitions; exact finite prefix checked |
| Failure checks | [Failure checks without the guard](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#failure-checks-without-the-guard) | Without the guard, $h(x,y)=y$ has many solutions and $h(x,y)=y+1$ has none, on $\mathbb Z$; the guarded counterparts given by Q4; that neither $h$ is contractive, so neither conflicts with p. 18:4 | Q4; p. 18:4 | Counterexamples (provisional) to unguarded existence and uniqueness in this instance; not attributed to the source |
| Validation cases | [Exact validation cases for Q1 and Q2](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#exact-validation-cases-for-q1-and-q2-issue-120) | The two-letter and singleton alphabet section cases; the delay map is causal and the left shift is not, with the stated witness | Q2 | Provisional symbolic checks with explicit witnesses |
| Conclusion and classifications | [Draft conclusion for Q1–Q6](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#draft-conclusion-for-q1q6); classification field at the top of the record | That the conclusion states no more than Q1–Q6 support; that each part is correctly classified as a provisional reproduction, derived from local definitions, or a counterexample; the [limitations and exclusions](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#limitations-and-open-steps) | Q1–Q6, failure checks | Provisional |

## Questions for the reviewer

These follow the review tasks of issue #122. For each part checked, please address whichever apply:

1. **Source fidelity.** Are the source's causal definitions, hypotheses, admissible morphisms, composition and recursion semantics stated correctly, with the right locators? Is A1 the source's intended reading?
2. **Typing.** Is every map typed with the right domain and codomain, including stage indices, the stage-0 boundary and the index offset between the source's $i_n$ and the record's $i^r_{n+1}$?
3. **Inferences.** Does each construction step follow? Is existence proved separately from uniqueness, and is each claimed inverse two-sided?
4. **Necessity and sufficiency.** Is the section obstruction correctly kept apart from the direct correspondence, and failure of a sufficient hypothesis kept apart from failure of a conclusion?
5. **Boundary cases.** Singleton and empty alphabets, depth zero, non-contractive feedback.
6. **Category errors.** Does any step confuse categorical causality with computational, relational or physical causality, stream indices with time, one feedback loop with the general trace axioms, or a finite truncation with the $\omega$-chain? No temporal, physical or novelty implication should follow from the record.

## How to submit a review

Post on [issue #122](https://github.com/cdcavell/RCDS/issues/122), or contact the maintainer privately if identity or qualifications need a private arrangement. The submission and independence requirements are those of the [alpha-5 packet](alpha-5-review-packet.md#how-to-submit-a-review), with this issue in place of the general list. In summary, include:

- Reviewer name or attributable identity, relevant expertise, date, and independence from the production of the arguments; disclose any AI assistance and distinguish your own assessment from generated output.
- Reviewed commit (`22d081370aa14358bfd7f8542fbb06445638f960`), the parts checked from the tables above, the source edition and pages consulted, and what was not checked.
- For each part: **supported as written**, **supported with corrections**, **unresolved** or **refuted**, with reasons, and any error, gap or counterexample; for a classification, whether you agree with it and why.

The maintainer records each response in the [current record's review status](investigations/RCDS-001.md#review-status) (the [pinned baseline review status](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#review-status) remains immutable) and revision history, with corrections, material rechecks, changed classifications and limitations; corrected text is marked for recheck, and the register and living preprint follow the record. A favorable review is recorded as independently reviewed, not as validated original research: acceptance needs a separate, explicit maintainer decision, and working-paper integration is tracked separately. Nothing here claims formal peer review, and no review outcome has been invented.

## Coverage and evidence reconciliation

The existing review tables are the scope, not a record of completed reviews. As of 2026-12-18 no independent reviewer is assigned and all twelve parts remain pending: source definitions/A1; C1–C4; Q1; Q2; Q2 section obstruction; Q3; Q4; Q5; Q6; both failure checks; validation cases; conclusion/classifications and limitations. The main source edition and existing locators have been pinned, which completes the *preparation* item in #122, not the independent-review tasks.

Reviewers may copy this report template for any part (repeat the last seven fields for each part):

~~~text
Reviewer / background:
Independence from producing the argument:
Date:
Exact evidence commit:
AI assistance, if any:
Part(s) and precise claim reviewed:
Dependencies actually checked:
Source edition(s) and locator(s) actually checked:
Verdict for this part:
Reasoning, witnesses or detected discrepancy:
Omissions and remaining questions:
Correction requested / material recheck needed:
~~~

A partial report does not mark dependencies as reviewed unless the reviewer expressly checks them. The maintainer should link the report, identify the exact reviewed revision, record the review type and per-part verdict, retain the previous wording if a correction is needed, and seek independent recheck of materially changed arguments. Distinguish review of an unchanged pinned result from review of corrected text at a different commit. No review-status row or claim classification should be promoted on the strength of CI, source-locator attestations or AI output alone. Update the register and manuscript only after reconciling the authoritative record; keep #122 open until independent coverage of the full scope is documented.

## Excluded from this review

- Categories other than $\mathbf{Set}$, ordinals other than $\omega$, functors other than $S$, nontrivial parameter chains, $k>1$ and $n,m>1$ in the feedback.
- The general trace axioms of Theorem 16 (naturality, dinaturality, vanishing, superposing, yanking), Lemmas 14 and 15, Remark 17 and Corollary 18; the metric presentation (Definition 7, Theorem 8); linear stream operators (§5.1) beyond Q6; probabilistic computations (§5.2); the authors' copy.
- Where the source obtains uniqueness of $s(h)$ in general (not stated on the pages read; Q4 proves it for this instance only).
- Physical, temporal or spacetime interpretations of any kind, and any connection to other RCDS investigations: RCDS-001 uses nothing from RCDS-005, and the RCDS-002, RCDS-003, RCDS-005 and RCDS-006 reviews (#141, #104, #21, #89) are separate.
- Code review of the C# finite checks and the laboratory explorer: finite results illustrate or can expose a discrepancy, but code review alone does not count towards #122.

## Optional finite illustrations

The finite checks live in [`src/RCDS.Core/Rcds001/`](https://github.com/cdcavell/RCDS/tree/22d081370aa14358bfd7f8542fbb06445638f960/src/RCDS.Core/Rcds001) with tests in [`tests/RCDS.Core.Tests/Rcds001/`](https://github.com/cdcavell/RCDS/tree/22d081370aa14358bfd7f8542fbb06445638f960/tests/RCDS.Core.Tests/Rcds001). They work on truncated chains $1\leftarrow R\leftarrow\cdots\leftarrow R^N$ over small finite alphabets, whose limit is the last stage, not $R^\omega$. With .NET SDK 10.0.404, from a clone checked out at the pinned commit:

```bash
git checkout 22d081370aa14358bfd7f8542fbb06445638f960
dotnet test --project tests/RCDS.Core.Tests --filter "FullyQualifiedName~Rcds001"
```

These are optional. They are not part of any proof and are not a substitute for review.

## Attribution

Prepared with AI assistance (Anthropic Claude) at Christopher D. Cavell's request under [issue #122](https://github.com/cdcavell/RCDS/issues/122), from the pinned RCDS-001 record. It adds no derivation, changes no classification and records no review. The record and the [attribution policy](attribution-policy.md) govern wherever this packet differs from them. Source-locator map and coverage reconciliation added with OpenAI ChatGPT assistance at the maintainer's request on 2026-12-18; the earlier packet was merged via PR #169. The dependency-focused route was added with OpenAI Codex assistance after evaluating a supplied cross-project AI assessment; the assessment is not independent review and the route changes no argument or status. The new additions await maintainer review; no mathematical or independent review is claimed.
