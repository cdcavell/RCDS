# Recursive Causal Differentiable Structure (RCDS): A Living Mathematical Preprint

> **Living research preprint.** Unless expressly identified otherwise, mathematical arguments and findings are provisional and have not undergone independent human mathematical review. Versioned revisions may change conclusions. Finite computations illustrate and do not prove general mathematical claims.

| Field | Value |
| --- | --- |
| Author | Christopher D. Cavell (maintainer) |
| Revision | Revision 4, 2026-12-18 (last substantive revision) |
| Manuscript status | Living synthesis; RCDS findings provisional; not peer reviewed; not independently reviewed |
| Evidence snapshot | Investigation records and register at commit [`b6be09a`](https://github.com/cdcavell/RCDS/tree/b6be09a3744fd536ec92417aa2f8cc82b24db254); RCDS-002 record with provisional draft arguments for G1–G6 at commit [`0a4a9ef`](https://github.com/cdcavell/RCDS/tree/0a4a9ef0d3c86264186939e1559152b4c5d05117) ([issue #138](https://github.com/cdcavell/RCDS/issues/138)); RCDS-002 record with the provisional bounded comparison with RCDS-005 at commit [`9d3f252`](https://github.com/cdcavell/RCDS/tree/9d3f2527e2d8078611dd76b9fa7c472739a047de) ([issue #139](https://github.com/cdcavell/RCDS/issues/139)) |
| Canonical page | <https://cdcavell.github.io/RCDS/docs/paper/preprint.html> |
| Source and history | [`docs/paper/preprint.md`](https://github.com/cdcavell/RCDS/blob/main/docs/paper/preprint.md) ([revision history on GitHub](https://github.com/cdcavell/RCDS/commits/main/docs/paper/preprint.md)) |
| Finalized paper | None available; see [Finalized research paper](#finalized-research-paper) |
| Licence | [CC BY 4.0](../../LICENSE-CC-BY-4.0.txt) |

[TOC]

## Abstract

RCDS (Recursive Causal Differentiable Structure) is a research programme that asks which structures can contain or unfold copies of themselves, and what is preserved or lost when such structures are observed. The programme is a motivation, not a theory: its conceptual unity is not evidence for any result. Five bounded investigations are active, each with an authoritative investigation record. RCDS-002, activated on 2026-12-18, reproduces one theorem of Leinster [-@leinster2011selfsimilarity]: the draft arguments find that, in the category of sets, the unit interval with its endpoints and the doubling map is the universal solution (a terminal coalgebra) of Freyd's interval system, and that a fixed point alone, such as the empty or the dyadic interval, is not; the theorem collapses without its injectivity and disjointness hypothesis. RCDS-001 studies one guarded feedback loop on streams in the category of sets, following Basold and Ralaivaosaona [-@basold2023causal]: the draft arguments find exactly one solution and a causal traced map, show that existence or uniqueness can fail without the guard, and record that the section hypothesis of the source's Theorem 4 holds in this instance only for a one-letter alphabet. RCDS-003 studies the product functor $X\mapsto X\times X$ on sets: it has an initial algebra and a terminal coalgebra with different carriers, an infinite fixed point that is neither, and therefore no canonical fixed point under the adopted definition. RCDS-005 studies the even/odd splitting $\ell^2\to\ell^2\times\ell^2$: it is a smooth linear bijection preserving the Hilbert direct-sum norm and an order isomorphism for the coordinatewise/product orders, but not for the lexicographic orders. RCDS-006 studies joint linear observations on a finite-dimensional real space: a family jointly separates states exactly when its common kernel is zero, and a finite subfamily of bounded size always preserves the common kernel. Every one of these statements is a provisional draft result awaiting independent human review. None is claimed to be new; several are standard in character. This page synthesizes the records and points to them; it does not replace them.

## 1. Introduction and scope

### 1.1 Motivation

The programme's working motto is recorded in the [research status](../../RESEARCH_STATUS.md):

> Recursivity is a property of the structure. The horizon is a property of our relationship with it.

This sentence motivates the choice of questions. It is not a proved statement, it is not used as a premise anywhere below, and no result in this preprint is evidence for it. The seven planned investigations (RCDS-001 to RCDS-007) were chosen because each isolates one ingredient of that motto: recursion and feedback, self-similarity, fixed points of functors, causal orders, unfolding of a space into copies of itself, observation and loss of distinctions, and relational time. Whether those ingredients belong together is an open question for the programme, not a finding.

### 1.2 What this text is

This is a **living synthesis** of the active investigation records. It is revised as the records change, and each revision is identified by date and recoverable from Git history (see [How to cite this revision](#how-to-cite-this-revision)). It is written for a mathematically literate reader who wants the current state of the programme in one place.

It is **not** the research record. Definitions, derivations, failed approaches, counterexamples and review logs live in the [investigation records](../investigations/README.md), which are authoritative. Where this text and a record differ, the record governs and this text is to be corrected. It is not a finalized paper, not peer reviewed and not independently reviewed, and it reports no accepted findings.

### 1.3 Scope of this revision

Revision 1 covers the four active investigations, RCDS-001, RCDS-003, RCDS-005 and RCDS-006, as their records stood at commit [`b6be09a`](https://github.com/cdcavell/RCDS/tree/b6be09a3744fd536ec92417aa2f8cc82b24db254). RCDS-002, RCDS-004 and RCDS-007 were then at the planning stage. Revision 2 (2026-12-18) records only the activation of RCDS-002 for one bounded reproduction under [issue #137](https://github.com/cdcavell/RCDS/issues/137), in [§3](#3-status-of-the-investigations) and [§9](#9-limitations-and-open-investigations); its record has no results, and the other four records are unchanged from revision 1. Revision 3 (2026-12-18) records the provisional draft arguments for RCDS-002 under [issue #138](https://github.com/cdcavell/RCDS/issues/138), in the abstract, [§3](#3-status-of-the-investigations), [§9](#9-limitations-and-open-investigations) and [Appendix A](#appendix-a-claim-evidence-crosswalk); the other four records are unchanged from revision 1, and a full RCDS-002 section is left to [issue #142](https://github.com/cdcavell/RCDS/issues/142). Revision 4 (2026-12-18) records the provisional outcome of the bounded comparison of RCDS-002 with RCDS-005 under [issue #139](https://github.com/cdcavell/RCDS/issues/139), in [§8](#8-cross-investigation-questions), [§9](#9-limitations-and-open-investigations) and [Appendix A](#appendix-a-claim-evidence-crosswalk); the comparison is made in the RCDS-002 record, and the RCDS-005 record is unchanged. RCDS-004 and RCDS-007 remain at the planning stage. No original mathematical result, scope extension or interpretation is introduced here.

## 2. Method

The programme follows the [research methodology](../research-methodology.md). Three of its rules shape how the results below should be read.

**Traceability.** Every active investigation records an explicit chain from its question through definitions, prior literature, proof obligations, computational artifacts and results to limitations, review status and manuscript text ([traceability chain](../research-methodology.md#traceability-chain)). Each claim in this preprint names its record section, and [Appendix A](#appendix-a-claim-evidence-crosswalk) collects them.

**Claim classification.** Every mathematical claim carries one class from the [claim classification](../research-methodology.md#claim-classification). The classes used below are:

- *established result*: a primary reference with its hypotheses, used and not reproduced;
- *reproduction*: a source locator and a written derivation, which also requires an independent check; until that check, the class is marked *provisional*;
- *derived from local definitions*: obtained only by unfolding conventions chosen within the investigation, with no literature or originality claim;
- *proved, source not located*: a complete local argument and a completed, bounded literature lookup that did not locate the statement; no originality is inferred;
- *counterexample*: a concrete construction that satisfies the relevant hypotheses;
- *computational finding*: reproducible inputs, procedure and output, which illustrates and never proves a general statement.

**Review.** Each record's review log distinguishes AI-assisted drafting and review, maintainer verification of source locators and transcriptions, and independent human mathematical review. Only the last satisfies the methodology's independent check, and **none has yet taken place for any investigation**. Passing tests, closed execution issues, maintainer source verification and AI review are not independent review.

**Negative results.** Failed approaches and counterexamples are results. They are reported below where they bear on a section, and they are never removed from a record.

## 3. Status of the investigations

| ID | Bounded target | Draft outcome | Review status | Record |
| --- | --- | --- | --- | --- |
| RCDS-001 | One guarded feedback loop on streams over an inhabited set, in $\mathbf{Set}$ | Q1–Q6 and two failure checks drafted; none refuted; Theorem 4 section obstruction recorded | Independent review pending ([#122](https://github.com/cdcavell/RCDS/issues/122)) | [RCDS-001](../investigations/RCDS-001.md) |
| RCDS-002 | Freyd's interval system on $\mathbf{Set}$: is the unit interval with endpoints and doubling its universal solution (Leinster, Theorem 2.1)? | G1–G6 drafted; none refuted; Theorem 2.1 reproduced (provisional) by a direct argument; collapse without the hypothesis recorded | Draft under [#138](https://github.com/cdcavell/RCDS/issues/138); independent review pending ([#141](https://github.com/cdcavell/RCDS/issues/141)) | [RCDS-002](../investigations/RCDS-002.md) |
| RCDS-003 | The product functor $P(X)=X\times X$ on $\mathbf{Set}$ | P1–P6 drafted; none refuted; no canonical fixed point under the adopted definition | Independent review pending ([#104](https://github.com/cdcavell/RCDS/issues/104)) | [RCDS-003](../investigations/RCDS-003.md) |
| RCDS-005 | Even/odd splitting of real square-summable sequences | P1–P6 drafted; lexicographic order claim refuted; finite recovery refuted | Independent review pending ([#21](https://github.com/cdcavell/RCDS/issues/21)); record frozen | [RCDS-005](../investigations/RCDS-005.md) |
| RCDS-006 | Joint linear observations on a finite-dimensional real space | P1–P3 drafted; none refuted; six validation groups | Independent review pending ([#89](https://github.com/cdcavell/RCDS/issues/89)) | [RCDS-006](../investigations/RCDS-006.md) |

The register in [RESEARCH_STATUS.md](../../RESEARCH_STATUS.md#investigation-register) sets the status of each investigation; this table restates it and never runs ahead of it. No finding of any investigation has been validated by an independent reviewer.

## 4. Feedback and recursion: RCDS-001

### 4.1 Question and setting

The [RCDS-001 record](../investigations/RCDS-001.md#question) asks whether one feedback loop, closed with the relative trace of Basold and Ralaivaosaona [-@basold2023causal], has exactly one solution and yields a causal map, in one instance: the category $\mathbf{Set}$, streams $R^\omega$ over a fixed inhabited set $R$, the indexing ordinal $\omega$, one feedback wire, and an initial value given by a fixed letter $r\in R$. *Causal* here is the source's categorical property [@basold2023causal, Definition 3, p. 18:5]: on streams, output position $k$ depends only on input positions up to $k$. Stream positions are indices, not physical time, and the trace is not a physical causal loop.

The record adopts one reading of an overloaded symbol in the source's Definition 13 (ambiguity A1): the guard $\hat\imath\circ\mathrm{next}$ is applied once, to the raw feedback component. The maintainer confirmed that reading and the source transcriptions; that confirmation covers transcription, not mathematics ([record, A1](../investigations/RCDS-001.md#definitions-and-assumptions)).

### 4.2 Draft results

- **Q1, the final chain.** For $S(X)=R\times X$, the final chain $\sigma$ has stages $R^i$ with truncation, its limit is $R^\omega$ with prefix projections, and the later modality shifts stages by one. Provisional *reproduction* of the source's Example 5 [@basold2023causal, p. 18:6] ([Q1](../investigations/RCDS-001.md#q1-the-final-chain-of-the-stream-functor)).
- **Q2, chain maps and causal maps.** For $n,m\ge1$, chain maps $\sigma^n\to\sigma^m$ correspond bijectively to stream functions $(R^\omega)^n\to(R^\omega)^m$ whose length-$i$ output prefixes depend only on the length-$i$ input prefixes. For one input and one output this is the source's equivalence of chain and causal maps in $\mathbf{Set}$ [@basold2023causal, p. 18:6], as a provisional *reproduction*; the finite-tuple extension and reduction of Definition 3 to ordinary elements in $\mathbf{Set}$ are *derived from local definitions*. For multiple inputs and one output, the prefix condition agrees with the causal-operation convention cited in the record [@hansen2017streamde, §8.3, p. 35]; Definition 3 itself is stated for endomorphisms. The argument builds the inverse directly by extending prefixes with the fixed letter and does not use the section hypothesis of the source's Theorem 4 ([Q2](../investigations/RCDS-001.md#q2-chain-maps-and-causal-stream-functions)).
- **Q3, the initial value.** The map that prepends $r$ is a chain map and is the initial value that the source's Proposition 12 gives for the point $X\to R\times X$, $x\mapsto(r,x)$. Provisional *reproduction* [@basold2023causal, Proposition 12, p. 18:9; @basold2023causal, §5.1, p. 18:14] ([Q3](../investigations/RCDS-001.md#q3-the-initial-value-from-a-fixed-letter)).
- **Q4, exactly one guarded solution.** For every chain map $h:\sigma\times\sigma\to\sigma$, the draft induction establishes exactly one chain-map solution $s(h):\sigma\to\sigma$, starting with the unique stage-zero map $R^0\to R^0$ and continuing for $x\in R^{j+1}$ by
  $$s(h)_{j+1}(x)=r\cdot h_j\bigl(x{\restriction}j,\;s(h)_j(x{\restriction}j)\bigr),$$
  where $r\cdot u$ prepends the fixed letter and $x{\restriction}j$ is the prefix of length $j$. With $H=Lh$, the corresponding equation $y=r\cdot H(x,y)$ has exactly one solution among all streams for each input stream $x$. Provisional *reproduction* of Equation (1) and its uniqueness claim [@basold2023causal, p. 18:10]; the stream form is *derived from local definitions* ([Q4](../investigations/RCDS-001.md#q4-exactly-one-guarded-solution)).
- **Q5, the traced map is causal.** For a chain map $f_{\mathrm{out}}:\sigma\times\sigma\to\sigma$, the traced map $f_{\mathrm{out}}\circ\langle\mathrm{id},s(h)\rangle$ is a chain map, so its limit is a causal stream function. Provisional *reproduction* [@basold2023causal, p. 18:15] ([Q5](../investigations/RCDS-001.md#q5-the-traced-map-is-causal)).
- **Q6, running sums.** For $R=\mathbb Z$, $r=0$ and position-wise addition, the guarded solution is the strict running sum and the traced map the running sum $\sum_{m\le k}x_m$, with an exact eight-letter prefix check. *Derived from local definitions* ([Q6](../investigations/RCDS-001.md#q6-running-sums)).

### 4.3 Negative findings

- **Without the guard, both existence and uniqueness can fail.** On $\mathbb Z$, every chain map solves $y=y$, and no chain map solves $y=y+1$. Neither equation is contractive, so neither conflicts with the source's existence statement for contractive morphisms [@basold2023causal, §2.1, p. 18:4]. *Counterexamples* (provisional), local and not attributed to the source ([failure checks](../investigations/RCDS-001.md#failure-checks-without-the-guard)).
- **The section hypothesis of Theorem 4 fails for alphabets with two or more letters.** Theorem 4 assumes a section of the counit $\epsilon_{\Phi S}$ in the category of chains, and the source remarks that in $\mathbf{Set}$ the split limit projections generally supply it [@basold2023causal, Theorem 4, pp. 18:5–18:6]. In this instance every chain map from the final chain into a constant chain has all components constant with one common value, so such a section exists exactly when $\lvert R\rvert=1$; the pointwise splittings exist but are not natural. This is recorded as a provisional *counterexample* to the inference from split projections to the section, in this instance only. It is **not** a counterexample to Theorem 4, whose hypothesis simply fails here, and not to its conclusion, which Q2 proves directly in this instance. Whether the direct argument repairs the theorem in general is outside scope and is not claimed ([Q2 (e)–(f)](../investigations/RCDS-001.md#q2-chain-maps-and-causal-stream-functions); [failed approach](../investigations/RCDS-001.md#failed-approach-reading-p-186-as-supplying-theorem-4s-section)).

### 4.4 Limits

Excluded: other categories, ordinals and functors; parameter chains; more than one feedback wire; the general trace axioms of the source's Theorem 16; the metric presentation; linear stream operators beyond the Q6 example; and probabilistic computations. One loop does not establish the trace axioms. No novelty is claimed; the instance is expected to be standard. Finite C# checks and a laboratory specimen illustrate truncated chains only ([computational artifacts](../investigations/RCDS-001.md#computational-artifacts); [limitations](../investigations/RCDS-001.md#limitations-and-open-steps)).

## 5. Fixed points of a functor: RCDS-003

### 5.1 Question and setting

The [RCDS-003 record](../investigations/RCDS-003.md#question) asks which fixed points of the product endofunctor $P(X)=X\times X$, $P(f)=f\times f$, on $\mathbf{Set}$ carry initial-algebra or terminal-coalgebra universal properties, and whether a canonical fixed point exists. A fixed point is a set $D$ with a bijection $D\to P(D)$. *Canonical* follows the locally adopted convention of Adámek, Milius and Moss [@adamek2018fixedpoints, Definition 4.3, p. 18 in the authors' preprint]: an initial algebra whose inverse structure map is a terminal coalgebra. This convention is adopted for this target only.

### 5.2 Draft results

- **P1.** $P$ is an endofunctor on $\mathbf{Set}$. *Derived from local definitions* ([P1](../investigations/RCDS-003.md#p1-the-product-functor-is-an-endofunctor)).
- **P2.** The empty set, with the unique map $\varnothing\times\varnothing\to\varnothing$, is an initial $P$-algebra. *Derived from local definitions* ([P2](../investigations/RCDS-003.md#p2-the-empty-algebra-is-initial)).
- **P3.** The one-point set, with $\ast\mapsto(\ast,\ast)$, is a terminal $P$-coalgebra. *Derived from local definitions* ([P3](../investigations/RCDS-003.md#p3-the-one-point-coalgebra-is-terminal)).
- **P4.** A finite set admits a bijection $X\to X\times X$ exactly when $\lvert X\rvert$ is 0 or 1. The boundary cases are *derived from local definitions*; the direction $\lvert X\rvert\ge2$ is a deduction from two finite-counting facts, which are provisional *reproductions* [@hammack2018bookofproof, §12.3, p. 233; @hammack2018bookofproof, §3.2, Fact 3.1, p. 69] ([P4](../investigations/RCDS-003.md#p4-finite-fixed-points)).
- **P5.** The inverse of the Cantor pairing $q(m,n)=\tfrac12(m+n)(m+n+1)+n$ is a bijection $\mathbb N\to\mathbb N\times\mathbb N$, so $\mathbb N$ is an infinite fixed point. Bijectivity is a provisional *reproduction* [@gallierquaintance2025computation, §4.1, Definition 4.1, p. 124; @gallierquaintance2025computation, Theorem 4.1, p. 125], with a coordinate swap recorded. This fixed point is neither initial nor terminal (*counterexample* witnesses) ([P5](../investigations/RCDS-003.md#p5-the-cantor-pairing-fixed-point-on-the-natural-numbers)).
- **P6.** $P$ has no canonical fixed point under the adopted Definition 4.3, because initiality forces an empty carrier (there is an algebra morphism into the empty algebra) while terminality forces an inhabited one (there is a coalgebra morphism from the one-point coalgebra). *Derived from local definitions* ([P6](../investigations/RCDS-003.md#p6-no-canonical-fixed-point-under-definition-43)).

### 5.3 Negative findings

- **Invertibility is not universality.** The fixed points on $\mathbb N$, on the one-point set and on the empty set all have invertible structure maps, yet each fails at least one universal property. For $P$ this is a counterexample to the converse of Lambek's lemma [@lambek1968fixpoint, Lemma 2.2, p. 153], not to the lemma ([validation cases](../investigations/RCDS-003.md#exact-validation-cases-issue-103)).
- **Failed approach.** Testing terminality of the $\mathbb N$ fixed point against the one-point coalgebra alone finds exactly one morphism and so refutes nothing; terminality quantifies over all coalgebras ([failed approach](../investigations/RCDS-003.md#failed-approach-testing-terminality-against-the-one-point-coalgebra-alone)).
- **The result is negative for canonicality** under the adopted definition, and standard in character.

### 5.4 Limits

Only $\mathbf{Set}$ and the single functor $P$. The classification of infinite carriers, choice-dependent cardinal arithmetic, other functors and categories, and any causal, temporal or physical reading are excluded. Finite C# specimens (carriers of size at most 4) illustrate the definitions and prove nothing about infinite carriers ([limitations](../investigations/RCDS-003.md#limitations-and-open-steps)).

## 6. Unfolding a sequence space: RCDS-005

### 6.1 Question and setting

The [RCDS-005 record](../investigations/RCDS-005.md#question) asks whether the even/odd coordinate splitting of real square-summable sequences is a smooth order isomorphism, and which of its properties survive in finite computational tests. On $\ell^2$, indexed from 0, the map is
$$u(x)=\bigl((x_0,x_2,x_4,\dots),\,(x_1,x_3,x_5,\dots)\bigr),$$
with the interleaving map $J$ as candidate inverse. The product $\ell^2\times\ell^2$ carries the Hilbert direct-sum norm; two pairs of orders are compared, coordinatewise/product and lexicographic. These are recorded choices, not axioms ([definitions](../investigations/RCDS-005.md#definitions-and-assumptions)).

### 6.2 Draft results

- **P1.** Both components of $u(x)$ are square-summable. Provisional *reproduction* of (5.3.5) in Dieudonné [@dieudonne1960foundations, p. 95] ([P1](../investigations/RCDS-005.md#p1-square-summability)).
- **P2.** $u$ preserves the direct-sum norm and inner product. *Proved, source not located*; no originality inferred ([P2](../investigations/RCDS-005.md#p2-norm-preservation)).
- **P3.** $J$ is a two-sided inverse of $u$. *Proved, source not located* ([P3](../investigations/RCDS-005.md#p3-inverse-identities)).
- **P4.** $u$ and $J$ are bounded linear and Fréchet $C^\infty$, with derivative equal to the map itself and all higher derivatives zero, for the direct-sum norm and the two other named product norms. Provisional *reproduction* [@dieudonne1960foundations, (8.1.3), p. 144; @dieudonne1960foundations, §8.12, pp. 174–178] ([P4](../investigations/RCDS-005.md#p4-smoothness)).
- **P5.** For the coordinatewise order on $\ell^2$ and the product order on $\ell^2\times\ell^2$, $u$ is an order isomorphism. *Proved, source not located* ([P5](../investigations/RCDS-005.md#p5-order)).
- **P6.** Under a set-theoretic comparison of observations, each finite coordinate projection is strictly coarser than the identity and than the full family of coordinate projections; the identity and the full family recover each other. The positive factorizations are *derived from local definitions* ([P6](../investigations/RCDS-005.md#p6-observation-comparison)).

### 6.3 Negative findings

- **Norm dependence.** $u$ does not preserve the max or sum product norms; $x=(1,1,0,\dots)$ is a witness. *Counterexample* ([counterexamples](../investigations/RCDS-005.md#counterexamples-and-failed-approaches)).
- **Order dependence.** For the lexicographic orders, $u$ neither preserves nor reflects order; $x=(0,0,1,0,\dots)$ and $x'=(0,1,0,0,\dots)$ are witnesses. *Counterexample*. The answer to the record's question therefore depends on the chosen order.
- **No finite recovery.** For every finite set $F$ of coordinates and every $j\notin F$, the sequences $0$ and $e_j$ agree on $F$. No finite coordinate subfamily recovers every element, although the finite prefixes taken together do. *Counterexample*.
- **Literature status.** A bounded search did not locate statements of P2, P3 or P5 for this map; that absence is not evidence of novelty, and the construction is elementary and standard in character ([prior literature](../investigations/RCDS-005.md#prior-literature)).

### 6.4 Limits and gate

Excluded: other orders, norms, notions of smoothness, index sets and splittings; iterates of $u$ or any unfolding chain; continuity, computability or stability of recovery; and any physical, causal or temporal reading. The finite checks agree with P1–P3, P5 and P6 on $\{-1,0,1\}^N$ for $N\le6$ and reproduce the counterexamples; they illustrate and prove nothing. The record is frozen except for review outcomes and corrections ([draft conclusions](../investigations/RCDS-005.md#draft-conclusions-issue-22-provisional); [maintainer decision](../investigations/RCDS-005.md#maintainer-decision-after-issue-22-2026-12-15)).

This section is a provisional summary. It is **not** the integration of accepted RCDS-005 findings tracked by [issue #23](https://github.com/cdcavell/RCDS/issues/23), which still depends on independent review ([#21](https://github.com/cdcavell/RCDS/issues/21)) and the closure decision ([#22](https://github.com/cdcavell/RCDS/issues/22)).

## 7. Joint observation: RCDS-006

### 7.1 Question and setting

The [RCDS-006 record](../investigations/RCDS-006.md#question) asks when a family of linear maps $T_i:V\to W_i$ on a finite-dimensional real vector space $V$, with $n=\dim V$, jointly distinguishes all states even if no single map does, and when a finite subfamily retains exactly the common kernel. The index set may be empty or infinite, and the codomains need not be finite-dimensional. Write $T_J$ for the joint map into the algebraic product and $K_J=\bigcap_{i\in J}\ker T_i$, with $K_\varnothing=V$ ([definitions](../investigations/RCDS-006.md#definitions-and-assumptions)). *Observation* and *horizon* are programme vocabulary; no observer, measurement or horizon is modelled.

### 7.2 Draft results

- **P1.** Each joint map $T_J$ is linear with kernel $K_J$; in particular the whole family separates states exactly when $K_I=\{0\}$. The product calculations are *derived from local definitions*; the zero-kernel criterion is a provisional *reproduction* of Axler 3.15 [@axler2024linear, 3.15], and the kernel subspace fact an *established result* used [@axler2024linear, 3.13] ([P1](../investigations/RCDS-006.md#p1-product-linearity-and-joint-injectivity)).
- **P2.** There is a finite $J\subseteq I$ with $K_J=K_I$ and $\lvert J\rvert\le n-\dim K_I$; if $K_I=\{0\}$, the selected joint map is injective and $\lvert J\rvert\le n$. The construction adds one map at a time while the dimension of the intersection strictly drops. Provisional *reproduction* of the dual of Birkhoff's finite-chain construction [@birkhoff1948lattice, Ch. II, §1, p. 16], using Axler 2.37 and 2.39 [@axler2024linear, 2.37 and 2.39]; the explicit bound alone is *proved, source not located* ([P2](../investigations/RCDS-006.md#p2-finite-reduction-preserving-the-common-kernel)).
- **P3.** On $\mathbb R^2$ the two coordinate maps are each non-injective but jointly injective. *Derived from local definitions* ([P3](../investigations/RCDS-006.md#p3-individually-non-injective-observations-may-jointly-separate)).

### 7.3 Negative findings and boundaries

The six validation groups in the record are symbolic arguments with explicit witnesses ([validation cases](../investigations/RCDS-006.md#exact-validation-cases-issue-82)). Among them:

- **Redundant nonseparation.** A family whose common kernel is nonzero has no separating subfamily; preserving the common kernel is not the same as separating states. *Counterexample* to unconditional finite separation.
- **Sharpness.** The $n$ coordinate maps on $\mathbb R^n$ need all $n$ members; no uniform bound smaller than $n$ holds in the injective case. *Counterexample*.
- **Finite dimension matters.** On the space of finitely supported real sequences, the coordinate maps jointly separate, but no finite subfamily does. *Counterexample* to dropping finite dimension; it lies outside the target's hypotheses and is a boundary test only.

### 7.4 Limits

Exact algebraic separation only. Set-theoretic and nonlinear observations, recovery as a separate target, approximate or stable recovery, operational observation, causal boundaries and physical horizons are excluded. No RCDS-005 statement is imported. Exact-rational C# checks illustrate finite cases only ([limitations](../investigations/RCDS-006.md#limitations-and-open-steps)).

## 8. Cross-investigation questions

Items 1–4 name questions suggested by reading the four original active records together; item 5 summarizes a separately authorized bounded comparison recorded in RCDS-002. **This section establishes no new result, equivalence or unification**, and nothing here is evidence for the programme as a whole. Further work on these questions needs a maintainer decision, its own definitions and its own proof obligations.

1. **Unfolding and fixed points.** RCDS-005 gives a linear isometric bijection $\ell^2\to\ell^2\times\ell^2$, and RCDS-003 studies bijections $D\to D\times D$ in $\mathbf{Set}$. The RCDS-005 record classifies RCDS-005 as *motivation only* for RCDS-003 until a category, a functor and the role of norm and order are fixed ([programme comparison](../investigations/RCDS-005.md#draft-conclusions-issue-22-provisional)). The question is which category, if any, makes the unfolding a fixed-point structure whose universal properties can be examined as RCDS-003 does for sets. It is not answered here.
2. **Finite and infinite observation.** RCDS-005 P6 (set-theoretic observations of $\ell^2$, arbitrary recovery functions) shows that no finite family of coordinate projections recovers every element. RCDS-006 P2 (linear observations of a finite-dimensional space) always finds a finite subfamily preserving the common kernel, and its finitely-supported-sequence boundary case fails without finite dimension. The two results have different hypotheses and different notions of recovery, and the RCDS-006 record treats RCDS-005 as related motivation only. Whether a single framework states both, with which hypotheses, is an open question.
3. **Guarded recursion and universality.** RCDS-001 obtains a unique solution from a guard, and RCDS-003 shows that an invertible structure map alone does not give initiality or terminality. These are different uniqueness questions: the first concerns solutions of a guarded equation for each input, while the second concerns universal properties of algebras and coalgebras. Whether a common formulation is useful is a question, not a claim.
4. **Two meanings of "causal".** RCDS-001's *causal* is the categorical prefix property of stream maps. RCDS-004 (causal orders and spacetime) is planned and would concern a different notion. Any later comparison must keep them separate.
5. **Gluing and splitting.** One bounded comparison has been made in a record, not here: the RCDS-002 record compares Freyd's interval system with the RCDS-005 splitting under [issue #139](https://github.com/cdcavell/RCDS/issues/139) and records a *partial analogy* (provisional) ([comparison](../investigations/RCDS-002.md#bounded-comparison-with-rcds-005-issue-139-2026-12-18)). Both exhibit an isomorphism from a carrier onto a composite of two copies of itself, with two injective underlying-set copy maps whose images meet in one point. This is a weak analogy of selected structural properties, not of the composition operations or universal properties. The correspondence fails under the current definitions because RCDS-005 specifies no category, endofunctor or coalgebra structure suitable for this correspondence (additional definitions and obligations would be needed), and because the interval is the one-point gluing of its two halves while $\ell^2$ is not the set-level union of its even and odd copies: $(1,1,0,0,\dots)$ lies in neither, and the copies combine by addition. RCDS-005 is therefore not shown to be self-similar in the source's sense, and this is not a negative finding about it. Whether a comparison with RCDS-003, or in another category, would say more is a question for a separate maintainer decision.

## 9. Limitations and open investigations

- **No independent review.** The RCDS draft arguments, derived findings and counterexamples above are provisional; this does not change the status of cited established results used under their stated hypotheses. Independent human review is requested under [#122](https://github.com/cdcavell/RCDS/issues/122) (RCDS-001), [#104](https://github.com/cdcavell/RCDS/issues/104) (RCDS-003), [#21](https://github.com/cdcavell/RCDS/issues/21) (RCDS-005) and [#89](https://github.com/cdcavell/RCDS/issues/89) (RCDS-006), and [#141](https://github.com/cdcavell/RCDS/issues/141) will cover RCDS-002; none has started. The [independent mathematical review](../independent-review.md) page is the entry point for reviewers.
- **No novelty.** No result is claimed to be new. Several are expected to be standard, and a failed literature lookup is not evidence of originality.
- **Computation.** The finite C# checks and the local interactive laboratory illustrate truncated or finite cases. They prove no general statement ([software laboratory](../software-laboratory.md#interactive-laboratory-issue-93)).
- **Interpretation.** No physical, causal, temporal, cosmological or philosophical conclusion follows from any result here.
- **Newly active investigation.** RCDS-002 (self-similarity and reversible composition) was activated on 2026-12-18 for one bounded reproduction: Freyd's interval system in the category of sets ([record](../investigations/RCDS-002.md)). Its obligations G1–G6 have provisional draft arguments (issue #138): the gluing functor is naturally isomorphic to the source's $M\otimes-$, the unit interval with doubling is a terminal coalgebra, and the empty and dyadic fixed points are not terminal. The restatement in the source's Definition 2.9 relies on the statement of its Theorem 4.11, whose proof was not checked, and no independent review has occurred. *Self-similar* there means only *universal solution* in the source's sense, not a mere isomorphism, bijection, product or finite truncation. The final, reviewed outcome will be reconciled here under [issue #142](https://github.com/cdcavell/RCDS/issues/142). A bounded comparison with RCDS-005 (issue #139) records a provisional *partial analogy* only ([§8](#8-cross-investigation-questions), item 5); it imports nothing into G1–G6 or the RCDS-005 derivations and depends on the pending reviews #141 and #21.
- **Planned investigations.** RCDS-004 (causal orders and spacetime) and RCDS-007 (relational time) have [preliminary planning documents](../../RESEARCH_STATUS.md#investigation-planning) only: no record, no proof obligations and no findings. Activating either requires a separate maintainer decision.

## Finalized research paper

No finalized research paper is available. A fixed, versioned PDF is a separate future deliverable, tracked under [issue #134](https://github.com/cdcavell/RCDS/issues/134), and requires its own review and the maintainer's separate publication approval. This living page will link to it only after a real PDF is published, and that PDF will not change when this page is revised.

## How to cite this revision

Cite the author, title, revision and date, the canonical page, and the immutable commit that holds the revision you read:

> Cavell, Christopher D. *Recursive Causal Differentiable Structure (RCDS): A Living Mathematical Preprint.* Revision 4, 2026-12-18. <https://cdcavell.github.io/RCDS/docs/paper/preprint.html>. Source: `docs/paper/preprint.md` at commit *(the commit you read)* in <https://github.com/cdcavell/RCDS>.

The canonical page shows the latest deployed revision. In a main-branch GitHub Actions build, the generated page footer links to the immutable source commit for that build; use that commit when citing the displayed text. For local previews or earlier revisions, use the matching commit permalink from the [file history](https://github.com/cdcavell/RCDS/commits/main/docs/paper/preprint.md). The evidence snapshot above pins the underlying records, not the manuscript itself. This preprint has no DOI of its own. The Zenodo DOIs of the repository's software releases identify software snapshots, not this manuscript. The revision rules are in the [working-paper guide](README.md#living-preprint-revision-lifecycle).

## Revision history

| Revision | Date | Sections | Evidence | Change | Review status |
| --- | --- | --- | --- | --- | --- |
| 1 | 2026-12-17 | All | Records at [`b6be09a`](https://github.com/cdcavell/RCDS/tree/b6be09a3744fd536ec92417aa2f8cc82b24db254); [#130](https://github.com/cdcavell/RCDS/issues/130), [#131](https://github.com/cdcavell/RCDS/issues/131) | Initial living synthesis of RCDS-001, RCDS-003, RCDS-005 and RCDS-006. No classification changed. | No independent review of any investigation |
| 2 | 2026-12-18 | Abstract, §1.3, §3, §9, Appendix A note | RCDS-002 activation record ([#137](https://github.com/cdcavell/RCDS/issues/137)); other records unchanged at `b6be09a` | RCDS-002 activated for one bounded reproduction (Freyd's interval system in sets); status only, no result, no classification changed | No independent review of any investigation |
| 3 | 2026-12-18 | Header, abstract, §1.3, §3, §9, Appendix A | RCDS-002 record at `0a4a9ef` ([#138](https://github.com/cdcavell/RCDS/issues/138)); other records unchanged at `b6be09a` | RCDS-002 draft arguments for G1–G6: classifications go from none to provisional reproductions (G1–G4, G5(i), G5(iii)), derived from local definitions (G2 transport, G5(ii), Example 6.4 connecting maps), a provisional counterexample (G5(iii), hypothesis dropped) and a computational finding (G6); register status unchanged | No independent review of any investigation |
| 4 | 2026-12-18 | Header, §1.3, §8, §9, Appendix A, citation | RCDS-002 record at `9d3f252` ([#139](https://github.com/cdcavell/RCDS/issues/139)); other records unchanged at `b6be09a` | Bounded comparison of RCDS-002 with RCDS-005: one target, conditions K1–K9, failure witness for set-level covering; outcome *partial analogy* (provisional). No obligation status or classification of any investigation changed; the RCDS-005 record is unchanged | No independent review of any investigation |

## Appendix A. Claim-evidence crosswalk

Each manuscript claim, the record section that supports it, its source locator where one exists, its recorded classification, independent-review outcome and its review issue. The records at commit [`b6be09a`](https://github.com/cdcavell/RCDS/tree/b6be09a3744fd536ec92417aa2f8cc82b24db254) are the evidence for revision 1, and are unchanged in revisions 2 to 4. Revision 3 adds the RCDS-002 rows, whose evidence is the [RCDS-002 record at commit `0a4a9ef`](https://github.com/cdcavell/RCDS/blob/0a4a9ef0d3c86264186939e1559152b4c5d05117/docs/investigations/RCDS-002.md). Revision 4 adds the comparison row, whose evidence is the [RCDS-002 record at commit `9d3f252`](https://github.com/cdcavell/RCDS/blob/9d3f2527e2d8078611dd76b9fa7c472739a047de/docs/investigations/RCDS-002.md). The relative record links in the table lead to the current records; for the pinned versions use [RCDS-001](https://github.com/cdcavell/RCDS/blob/b6be09a3744fd536ec92417aa2f8cc82b24db254/docs/investigations/RCDS-001.md), [RCDS-003](https://github.com/cdcavell/RCDS/blob/b6be09a3744fd536ec92417aa2f8cc82b24db254/docs/investigations/RCDS-003.md), [RCDS-005](https://github.com/cdcavell/RCDS/blob/b6be09a3744fd536ec92417aa2f8cc82b24db254/docs/investigations/RCDS-005.md) and [RCDS-006](https://github.com/cdcavell/RCDS/blob/b6be09a3744fd536ec92417aa2f8cc82b24db254/docs/investigations/RCDS-006.md). *Prov.* marks a provisional reproduction whose independent check is pending.

| Claim | Record anchor | Source locator | Classification | Independent-review outcome | Review issue |
| --- | --- | --- | --- | --- | --- |
| 001-Q1 final chain | [Q1](../investigations/RCDS-001.md#q1-the-final-chain-of-the-stream-functor) | Basold and Ralaivaosaona, Example 5, p. 18:6; §2.1, p. 18:4 | Reproduction (prov.) | Pending (no independent outcome) | [#122](https://github.com/cdcavell/RCDS/issues/122) |
| 001-Q2 chain maps and causal maps | [Q2](../investigations/RCDS-001.md#q2-chain-maps-and-causal-stream-functions) | p. 18:6; Hansen, Kupke and Rutten, §8.3, p. 35 | Reproduction (prov.) for one input and output; derived from local definitions in general | Pending (no independent outcome) | [#122](https://github.com/cdcavell/RCDS/issues/122) |
| 001-Q2 generalized elements | [Q2 (b)](../investigations/RCDS-001.md#q2-chain-maps-and-causal-stream-functions) | Definition 3, p. 18:5 | Derived from local definitions | Pending (no independent outcome) | [#122](https://github.com/cdcavell/RCDS/issues/122) |
| 001-Q2 section obstruction | [Q2 (e)–(f)](../investigations/RCDS-001.md#q2-chain-maps-and-causal-stream-functions) | Theorem 4, pp. 18:5–18:6 | Counterexample (provisional), to the p. 18:6 inference in this instance | Pending (no independent outcome) | [#122](https://github.com/cdcavell/RCDS/issues/122) |
| 001-Q3 initial value | [Q3](../investigations/RCDS-001.md#q3-the-initial-value-from-a-fixed-letter) | Proposition 12, p. 18:9; p. 18:14 | Reproduction (prov.) | Pending (no independent outcome) | [#122](https://github.com/cdcavell/RCDS/issues/122) |
| 001-Q4 unique guarded solution | [Q4](../investigations/RCDS-001.md#q4-exactly-one-guarded-solution) | Equation (1), p. 18:10 | Reproduction (prov.); stream form derived from local definitions | Pending (no independent outcome) | [#122](https://github.com/cdcavell/RCDS/issues/122) |
| 001-Q5 causal trace | [Q5](../investigations/RCDS-001.md#q5-the-traced-map-is-causal) | p. 18:15 | Reproduction (prov.) | Pending (no independent outcome) | [#122](https://github.com/cdcavell/RCDS/issues/122) |
| 001-Q6 running sums | [Q6](../investigations/RCDS-001.md#q6-running-sums) | None (local example) | Derived from local definitions | Pending (no independent outcome) | [#122](https://github.com/cdcavell/RCDS/issues/122) |
| 001 unguarded failures | [Failure checks](../investigations/RCDS-001.md#failure-checks-without-the-guard) | None (local) | Counterexamples (provisional) | Pending (no independent outcome) | [#122](https://github.com/cdcavell/RCDS/issues/122) |
| 003-P1 functor | [P1](../investigations/RCDS-003.md#p1-the-product-functor-is-an-endofunctor) | None | Derived from local definitions | Pending (no independent outcome) | [#104](https://github.com/cdcavell/RCDS/issues/104) |
| 003-P2 initial algebra | [P2](../investigations/RCDS-003.md#p2-the-empty-algebra-is-initial) | None | Derived from local definitions | Pending (no independent outcome) | [#104](https://github.com/cdcavell/RCDS/issues/104) |
| 003-P3 terminal coalgebra | [P3](../investigations/RCDS-003.md#p3-the-one-point-coalgebra-is-terminal) | None | Derived from local definitions | Pending (no independent outcome) | [#104](https://github.com/cdcavell/RCDS/issues/104) |
| 003-P4 finite fixed points | [P4](../investigations/RCDS-003.md#p4-finite-fixed-points) | Hammack, §12.3, p. 233; §3.2, Fact 3.1, p. 69 | Boundary cases derived from local definitions; counting facts reproduction (prov.) | Pending (no independent outcome) | [#104](https://github.com/cdcavell/RCDS/issues/104) |
| 003-P5 Cantor-pairing fixed point | [P5](../investigations/RCDS-003.md#p5-the-cantor-pairing-fixed-point-on-the-natural-numbers) | Gallier and Quaintance, §4.1, Definition 4.1, p. 124; Theorem 4.1, p. 125 | Bijectivity reproduction (prov.); non-universality counterexample | Pending (no independent outcome) | [#104](https://github.com/cdcavell/RCDS/issues/104) |
| 003-P6 no canonical fixed point | [P6](../investigations/RCDS-003.md#p6-no-canonical-fixed-point-under-definition-43) | Adámek, Milius and Moss, Definition 4.3, p. 18 (preprint) for the definition | Derived from local definitions | Pending (no independent outcome) | [#104](https://github.com/cdcavell/RCDS/issues/104) |
| 003 converse of Lambek's lemma | [Validation cases](../investigations/RCDS-003.md#exact-validation-cases-issue-103) | Lambek, Lemma 2.2, p. 153 for the lemma | Counterexample | Pending (no independent outcome) | [#104](https://github.com/cdcavell/RCDS/issues/104) |
| 005-P1 square summability | [P1](../investigations/RCDS-005.md#p1-square-summability) | Dieudonné, (5.3.5), p. 95 | Reproduction (prov.) | Pending (no independent outcome) | [#21](https://github.com/cdcavell/RCDS/issues/21) |
| 005-P2 norm preservation | [P2](../investigations/RCDS-005.md#p2-norm-preservation) | Not located (bounded search) | Proved, source not located | Pending (no independent outcome) | [#21](https://github.com/cdcavell/RCDS/issues/21) |
| 005-P2 alternative product norms | [Counterexamples](../investigations/RCDS-005.md#counterexamples-and-failed-approaches) | None | Counterexample | Pending (no independent outcome) | [#21](https://github.com/cdcavell/RCDS/issues/21) |
| 005-P3 inverse identities | [P3](../investigations/RCDS-005.md#p3-inverse-identities) | Not located (bounded search) | Proved, source not located | Pending (no independent outcome) | [#21](https://github.com/cdcavell/RCDS/issues/21) |
| 005-P4 smoothness | [P4](../investigations/RCDS-005.md#p4-smoothness) | Dieudonné, (8.1.3), p. 144; §8.12, pp. 174–178 | Reproduction (prov.) | Pending (no independent outcome) | [#21](https://github.com/cdcavell/RCDS/issues/21) |
| 005-P5 coordinatewise order | [P5](../investigations/RCDS-005.md#p5-order) | Definitions: Birkhoff, pp. 3, 7, 9; statement not located | Proved, source not located | Pending (no independent outcome) | [#21](https://github.com/cdcavell/RCDS/issues/21) |
| 005-P5 lexicographic order | [Counterexamples](../investigations/RCDS-005.md#counterexamples-and-failed-approaches) | None | Counterexample | Pending (no independent outcome) | [#21](https://github.com/cdcavell/RCDS/issues/21) |
| 005-P6 observation comparison | [P6](../investigations/RCDS-005.md#p6-observation-comparison) | None | Derived from local definitions (positive); counterexamples (finite recovery) | Pending (no independent outcome) | [#21](https://github.com/cdcavell/RCDS/issues/21) |
| 006-P1 joint injectivity | [P1](../investigations/RCDS-006.md#p1-product-linearity-and-joint-injectivity) | Axler 3.13, 3.15 | Derived from local definitions; reproduction (prov.) of 3.15; 3.13 established result used | Pending (no independent outcome) | [#89](https://github.com/cdcavell/RCDS/issues/89) |
| 006-P2 finite reduction | [P2](../investigations/RCDS-006.md#p2-finite-reduction-preserving-the-common-kernel) | Birkhoff, Ch. II, §1, p. 16; Axler 2.37, 2.39 | Reproduction (prov.); bound proved, source not located | Pending (no independent outcome) | [#89](https://github.com/cdcavell/RCDS/issues/89) |
| 006-P3 complementary loss | [P3](../investigations/RCDS-006.md#p3-individually-non-injective-observations-may-jointly-separate) | None | Derived from local definitions | Pending (no independent outcome) | [#89](https://github.com/cdcavell/RCDS/issues/89) |
| 006 validation boundaries | [Validation cases](../investigations/RCDS-006.md#exact-validation-cases-issue-82) | None | Counterexamples | Pending (no independent outcome) | [#89](https://github.com/cdcavell/RCDS/issues/89) |
| 002-G1 equational system | [G1](../investigations/RCDS-002.md#g1-freyds-module-is-an-equational-system) | Leinster, Example 2.4, p. 16; Definitions 2.6–2.8, p. 17; Example 4.2, p. 21 | Reproduction (prov.), nondegeneracy conditional on the statement of Theorem 4.11 | Pending (no independent outcome) | [#141](https://github.com/cdcavell/RCDS/issues/141) |
| 002-G2 tensor equals gluing | [G2](../investigations/RCDS-002.md#g2-the-tensor-endofunctor-is-naturally-isomorphic-to-g) | p. 16 (not a numbered result); Appendix A, p. 70 | Reproduction (prov.) as a natural isomorphism; coalgebra transport derived from local definitions | Pending (no independent outcome) | [#141](https://github.com/cdcavell/RCDS/issues/141) |
| 002-G3 fixed point | [G3](../investigations/RCDS-002.md#g3-the-interval-coalgebra-is-a-fixed-point) | p. 12, pictures (10)–(11) | Reproduction (prov.) | Pending (no independent outcome) | [#141](https://github.com/cdcavell/RCDS/issues/141) |
| 002-G4 universal solution | [G4](../investigations/RCDS-002.md#g4-terminality-theorem-21) | Theorem 2.1, p. 12; Definition 2.9, p. 18 | Reproduction (prov.) by the direct route | Pending (no independent outcome) | [#141](https://github.com/cdcavell/RCDS/issues/141) |
| 002-G5 controls | [G5](../investigations/RCDS-002.md#g5-controls) | pp. 12, 56 for (i) and (iii); (ii) local | Reproduction (prov.) of (i), (iii); (ii) derived from local definitions; counterexample (provisional) without the hypothesis | Pending (no independent outcome) | [#141](https://github.com/cdcavell/RCDS/issues/141) |
| 002-G6 validation cases | [G6](../investigations/RCDS-002.md#g6-exact-validation-cases) | Example 6.4, pp. 37–38 | Computational finding (illustration); connecting maps derived from local definitions | Pending (no independent outcome) | [#141](https://github.com/cdcavell/RCDS/issues/141) |
| 002 comparison with RCDS-005 | [Bounded comparison](../investigations/RCDS-002.md#bounded-comparison-with-rcds-005-issue-139-2026-12-18) | Leinster, Definition 2.9, p. 18; Theorem 2.1, p. 12; RCDS-005 D2–D5, P2, P3, P5 | Partial analogy (prov.), conditional on Lemma P and G3 and on RCDS-005 P2, P3, P5 | Pending (no independent outcome) | [#141](https://github.com/cdcavell/RCDS/issues/141); RCDS-005 inputs [#21](https://github.com/cdcavell/RCDS/issues/21) |

For a one-obligation review of the immutable alpha-5 release, use the [review packet and typed construction cards](../alpha-5-review-packet.md). The pending outcome column records no independent human outcome at revision 4, not a negative or favorable review; the status of each row changes only when the corresponding authoritative record does. Partial coverage does not close an entire review issue. Full bibliographic entries are on the [references](../../literature/bibliography.bib) page.

## Attribution

Author: Christopher D. Cavell (maintainer). Revision 1 was drafted with AI assistance (Anthropic Claude) and reviewed and editorially corrected with AI assistance (OpenAI ChatGPT) at the maintainer's request, from the investigation records; the records themselves credit the AI assistance used in each derivation and review. The obligation-level review-outcome column and alpha-5 packet link were added editorially with AI assistance (OpenAI ChatGPT) on 2026-12-17, with no change to evidence, classifications, scope or review outcomes. Revisions 2 (the RCDS-002 activation), 3 (the RCDS-002 draft arguments), and 4 (the RCDS-002 comparison with RCDS-005) were drafted with AI assistance (Anthropic Claude) at the maintainer's request. The maintainer is responsible for the text. See the [attribution policy](../attribution-policy.md).

Editorial follow-up to revision 3 (2026-12-18, OpenAI ChatGPT, AI assistance): the RCDS-002 evidence snapshot was re-pinned after PR #160's finite-check hardening and notation clarification. No mathematical claim, classification or independent-review outcome changed.

Editorial follow-up to revision 4 (2026-12-18, OpenAI ChatGPT, AI assistance): corrected attribution, clarified that the property-level analogy does not identify the composition operations, and re-pinned the comparison evidence. No mathematical claim, classification, scope or independent-review outcome changed.
