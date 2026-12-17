# RCDS-001: Causal morphisms and recursion

| Field | Value |
| --- | --- |
| Status | Active: bounded reproduction ([Issue #120](https://github.com/cdcavell/RCDS/issues/120)) |
| Classification | none |
| Contributors | Christopher D. Cavell (maintainer and activation authority); Anthropic Claude (AI-assisted activation record, issue #119) |
| Review | Not reviewed. All obligations open. Independent review is tracked under [issue #122](https://github.com/cdcavell/RCDS/issues/122). |

## Question

In the category $\mathbf{Set}$, for streams over an inhabited set $R$, does one feedback loop closed with the relative trace of Basold and Ralaivaosaona (2023) have exactly one solution, and is the resulting traced map causal in the source's sense? A negative answer is acceptable: a failure of existence, uniqueness or causality in this instance, or a mismatch between this instance and the source's definitions, is a result to record, not a reason to change the setting.

This is one bounded reproduction of a source construction, the candidate labelled **K2** in the [issue #118 primary-source audit](../rcds-001-preliminary-definitions.md#shortlist-of-candidate-constructions-no-selection). It is not a model of physical causality, spacetime, temporal emergence or the RCDS programme. "Causal" below always means the source's categorical property (Definition 3), read on streams as "output position $k$ depends only on input positions up to $k$". Stream positions are indices, not physical time.

**Authorization.** On 2026-12-17 the maintainer accepted the recommended option, K2, from the issue #118 shortlist and asked for this activation under [issue #119](https://github.com/cdcavell/RCDS/issues/119). For the transcriptions in [Definitions and assumptions](#definitions-and-assumptions), the maintainer supplied rendered-page images of pp. 18:4, 18:5, 18:6, 18:9, 18:10 and 18:11 of the published edition. Activation takes effect in the register when the maintainer merges the activation pull request. [Issue #120](https://github.com/cdcavell/RCDS/issues/120) tracks the reproduction, [issue #121](https://github.com/cdcavell/RCDS/issues/121) a conditional laboratory specimen, and [issue #122](https://github.com/cdcavell/RCDS/issues/122) independent review.

## Definitions and assumptions

**Source.** [@basold2023causal], published LIPIcs edition, pp. 18:1–18:17. The source's ambient assumptions (§2.2, p. 18:5) are a Cartesian closed category $\mathcal C$, a limit ordinal $\alpha$, the required $\alpha^{\mathrm{op}}$-limits, and a strong endofunctor preserving them. This record instantiates them once:

- $\mathcal C=\mathbf{Set}$: sets, functions with stated domain and codomain, equality by agreement on every element; the Cartesian product with its projections; $1=\{\ast\}$.
- $\alpha=\omega$ and the stream functor $S(X)=R\times X$ of Example 5 (p. 18:6), for a fixed **inhabited** set $R$. No algebraic or real-number structure on $R$ is assumed, except where a validation case names one.
- Streams: $R^\omega$, the functions $\mathbb N\to R$. For $w\in R^\omega$ or $w\in R^j$ with $j\ge i$, write $w{\restriction}i\in R^i$ for its prefix of length $i$. For $r\in R$ and $u\in R^i$, write $r\cdot u\in R^{i+1}$ for the word with first letter $r$ followed by $u$.

**Transcribed source definitions.** The following were read by Anthropic Claude from the maintainer's rendered-page images and are paraphrased with the source's symbols. Lookup L1 asks the maintainer to check them against the page.

- *Later modality and solutions (§2.1, p. 18:4).* $(\blacktriangleright\sigma)_i=\lim_{j<i}\sigma_j$, with a natural transformation $\mathrm{next}:\mathrm{Id}\to\blacktriangleright$. For the indexing ordinal $\omega$, the page states that $(\blacktriangleright\sigma)_0\cong1$ and $(\blacktriangleright\sigma)_{n+1}\cong\sigma_n$ via a chain map. A *solution* of $h:\tau\times\gamma\to\gamma$ is $s:\tau\to\gamma$ with $s=h\circ\langle\mathrm{id}_\tau,s\rangle$. Such an $h$ is *contractive* if $h=g\circ(\mathrm{id}_\tau\times\mathrm{next}_\gamma)$ for some $g$. The page states that **any contractive morphism has a solution**; it does not state uniqueness there. Unique fixed points are stated for locally contractive functors, and Lemma 2 defines the final chain $\Phi F=\nu(\blacktriangleright\circ\overleftarrow F)$.
- *Assumptions (§2.2, p. 18:5)* are as summarized above. *Definition 3 (p. 18:5)*: $f:\nu F\to\nu F$ is causal if for every object $X$, all $e_1,e_2:X\to\nu F$ and every $i<\alpha$, $p_i\circ e_1=p_i\circ e_2$ implies $p_i\circ f\circ e_1=p_i\circ f\circ e_2$. §3 introduces this as an extension of $\omega$-causal operators from Rot and Pous [14, Def. 8.1].
- *Theorem 4 (p. 18:5; proof to p. 18:6).* There is a map $\lambda:\overleftarrow{\mathcal C}(\Phi F,\Phi F)\to\mathrm{Caus}(\nu F,\nu F)$ with $\lambda(g)=Lg$. If there is a section $s:\Phi F\to KL\Phi F$ of $\epsilon_{\Phi F}$ **in $\overleftarrow{\mathcal C}$** (so a chain map), then $\lambda$ is an isomorphism. Page 18:6 adds that in $\mathbf{Set}$ "we generally get the required section" because the limit projections split when the chains are non-empty, so chain and causal maps are equivalent in $\mathbf{Set}$.
- *Example 5 (p. 18:6).* $S(X)=R\times X$ for a set $R$; $R^\omega=[\mathbb N,R]$; with $\omega$ as indexing ordinal, $\Phi S$ is isomorphic to the chain $1\leftarrow R\leftarrow R^2\leftarrow R^3\leftarrow\cdots$, with $L\Phi S\cong R^\omega$ and $p_i$ giving the first $i$ elements of a stream. Citing Hansen, Kupke and Rutten [7], $f:R^\omega\to R^\omega$ is causal if and only if, for all $k$ and streams $s,t$, agreement at every $i\le k$ implies $f(s)(k)=f(t)(k)$. The inverse of Theorem 4 is given as: for $u\in R^n$, $\chi(f)_{n+1}(u)=f(u:s)$ for any stream $s\in R^\omega$, which "requires that $R$ is inhabited". As printed, $u$ has length $n$ while stage $n+1$ of $\Phi S$ is $R^{n+1}$, and the right-hand side is a stream rather than an element of $R^{n+1}$, so a projection or index shift is left implicit. *Correction:* an earlier reading of this formula, from an automated extraction in the issue #118 audit and from a page image, had an extra "$(n)$" at the end; the PDF text and the 200 dpi rendering do not.

- *Definition 11 (p. 18:9).* A morphism $i:\blacktriangleright\sigma\to\sigma$ in $\overleftarrow{\mathcal C}$ is an *initial value*. It induces $\hat\imath^k:\blacktriangleright(\sigma^k)\to\sigma^k$ as the composite of $\delta^{\blacktriangleright}:\blacktriangleright(\sigma^k)\to(\blacktriangleright\sigma)^k$ and $i^k$. A morphism $g:n\to m$ in $H_\sigma$ is *compatible with* $i$ if $\hat\imath^m\circ\blacktriangleright g=g\circ\hat\imath^n$. The text after Definition 11 says that for $\omega$-chains an initial value consists of $i_0:1\to\sigma_0$ and $i_{n+1}:\sigma_n\to\sigma_{n+1}$ compatible with the chain, and that for streams it picks out an element $i_1:1\to R$ that every $i_k:R^k\to R^{k+1}$ returns as its first element.
- *Proposition 12 (p. 18:9).* A pointed functor ($\eta:\mathrm{Id}\to F$) yields an initial value $\blacktriangleright\Phi F\to\Phi F$, the composite of $\blacktriangleright\eta_{\Phi F}$ and $\mathrm{fold}$.
- *Definition 13 (p. 18:10).* A $k$-feedback morphism $f\in P_\sigma((\tau,n)\otimes\underline k,(\gamma,m)\otimes\underline k)$ has the form $f=\langle f_{\mathrm{out}},f_{\mathrm{fb}}\rangle$, with $f_{\mathrm{out}}$ into $(\gamma,m)$ and $f_{\mathrm{fb}}$ into $\underline k$, where the feedback component is written $f_{\mathrm{fb}}=\hat\imath^k\circ\mathrm{next}_{\sigma^k}\circ f_{\mathrm{fb}}$. **The same symbol appears on both sides** of that equation in the image; see ambiguity A1.
- *Equation (1) (p. 18:10).* For $h:(\tau,n)\otimes\underline k\to\underline k$ in $P_\sigma$, the source denotes by $s(h):(\tau,n)\to\underline k$ "the unique morphism" with
  $$s(h)=\hat\imath^k\circ\mathrm{next}_{\sigma^k}\circ h\circ\langle\mathrm{id}_{(\tau,n)},s(h)\rangle,$$
  justified on the page by the contractiveness of $\hat\imath^k\circ\mathrm{next}_{\sigma^k}\circ h$. Page 18:4 gives existence for contractive morphisms; where uniqueness comes from is not stated on the pages read.
- *Theorem 16 (p. 18:11).* For $X,Y,\underline k$ in $P_\sigma$, $\mathrm{Tr}^k_{X,Y}:P_\sigma(X\otimes\underline k,Y\otimes\underline k)\to P_\sigma(X,Y)$ is defined by
  $$\mathrm{Tr}^k_{X,Y}(f)=f_{\mathrm{out}}\circ\langle\mathrm{id}_X,s(f_{\mathrm{fb}})\rangle\qquad(2)$$
  and is stated to satisfy the trace axioms, except that dinaturality is relative to $i$-compatible morphisms. In part 1 of the proof (p. 18:11), $s(f_{\mathrm{fb}})$ is called the fixed point of $\hat\imath^k\circ\mathrm{next}_{\sigma^k}\circ f_{\mathrm{fb}}$.

**Selected bounded instance (to be checked under Q1).** The final chain $\sigma=\Phi S$ is taken as $\sigma_i=R^i$ with truncation, $\nu S\cong R^\omega$ with $p_i(w)=w{\restriction}i$, $(\blacktriangleright\sigma)_0=1$, $(\blacktriangleright\sigma)_{i+1}=\sigma_i$, and $\mathrm{next}_\sigma$ truncation by one letter at each positive stage. Morphisms of chains are stage-wise families of functions commuting with truncation. $\tau$ and $\gamma$ are the terminal chain (no parameters), $n=m=1$ and $k=1$. A feedback morphism is then a pair of chain maps
$$f_{\mathrm{out}}:\sigma\times\sigma\to\sigma,\qquad h:\sigma\times\sigma\to\sigma,$$
where $h$ is the **raw** feedback component (before the guard). Fix $r\in R$. The proposed initial value $i^r:\blacktriangleright\sigma\to\sigma$ has $i^r_0$ the unique map $1\to R^0$ and $i^r_{j+1}(u)=r\cdot u$ for $u\in R^j$. The proposed solution $s=s(h):\sigma\to\sigma$ satisfies Equation (1) with these data, and the proposed traced map is
$$\mathrm{Tr}(f)=f_{\mathrm{out}}\circ\langle\mathrm{id}_\sigma,s(h)\rangle:\sigma\to\sigma.$$
This is Equation (2) of Theorem 16 for $X=Y=(1,1)$ and $\underline k=\underline 1$, with $s$ applied to the raw component, as A1 explains.

**Ambiguity A1 (reading adopted; confirmed by the maintainer on 2026-12-17, [maintainer confirmation on PR #125](https://github.com/cdcavell/RCDS/pull/125#issuecomment-7813624057)).** Definition 13 as printed names the raw and the guarded feedback with the same symbol, $f_{\mathrm{fb}}=\hat\imath^k\circ\mathrm{next}_{\sigma^k}\circ f_{\mathrm{fb}}$. Theorem 16 then applies $s$ to $f_{\mathrm{fb}}$, and its proof (part 1, p. 18:11) calls $s(f_{\mathrm{fb}})$ the fixed point of $\hat\imath^k\circ\mathrm{next}_{\sigma^k}\circ f_{\mathrm{fb}}$, then writes $s(f_{\mathrm{fb}})=\hat\imath^k\circ\mathrm{next}_{\sigma^k}\circ f_1\circ\langle\mathrm{id}_{(\tau,n)},s\rangle$ with a further symbol $f_1$. Read that way, the $f_{\mathrm{fb}}$ passed to $s$ is the **raw** component, and Equation (1) adds the guard once. This record adopts that reading: $h$ is raw, and $\hat\imath\circ\mathrm{next}\circ h$ is guarded. The alternative reading, in which $s$ receives an already guarded component and the guard is applied twice, is **not** adopted. It would delay the feedback by two positions and change the Q6 values. If review shows the source intends it, restate Q4–Q6 and record the change; do not repair it silently.

## Prior literature

- [@basold2023causal], published LIPIcs edition (DOI [10.4230/LIPIcs.CALCO.2023.18](https://doi.org/10.4230/LIPIcs.CALCO.2023.18)): §2.2 p. 18:5 (assumptions); Lemma 2 and §2.1 pp. 18:3–18:4 (final chain, later modality); Definition 3 p. 18:5 (causal morphism); Theorem 4 pp. 18:5–18:6 (causal maps and chain maps, with a section hypothesis); Example 5 p. 18:6 (streams); Theorem 10 pp. 18:8–18:9 and the $P_\sigma$ specialization p. 18:9; Definition 11 and Proposition 12 p. 18:9; Definition 13 and Equation (1) p. 18:10; Theorem 16 p. 18:11; Remark 17 p. 18:12; Corollary 18 p. 18:13. The maintainer verified these locators on 2026-12-17 ([attestation on PR #124](https://github.com/cdcavell/RCDS/pull/124#issuecomment-7812039916)); this covers placement, not the paraphrases or the correctness of any statement.
- [@hansen2017streamde], read as arXiv 1609.08367v2 with the LMCS header (vol. 13(1:3), 2017), which Basold and Ralaivaosaona cite as [7] on p. 18:6 without a locator. §8.3 *Causal stream operations* (p. 35): for streams $\sigma,\tau\in A^\omega$ and $n\in\mathbb N$, $\sigma\equiv_n\tau$ means $\sigma(j)=\tau(j)$ for all $j\le n$; a $k$-ary operation $f:(A^\omega)^k\to A^\omega$ is *causal* if $\sigma_i\equiv_n\tau_i$ for all $i\le k$ implies $f(\sigma_1,\dots,\sigma_k)\equiv_n f(\tau_1,\dots,\tau_k)$. This $k$-ary form is the stream reading that Q2 compares with chain maps $\sigma^n\to\sigma^1$. Proposition 8.11, Proposition 8.12 and Theorem 8.14 (p. 36) relate causality to stream GSOS definability; context only. §8.4 (p. 37) gives the stream differential equation $\sigma(0)=0$, $\sigma'=\mathrm{even}(\sigma)$ (8.18), which has several solutions; this is a published example of the kind of non-uniqueness the failure checks below look for, in a different format, and is not reproduced. Read by Anthropic Claude from the maintainer's page images on 2026-12-17; the maintainer located the passages.
- [@pous2019companions], read as arXiv 1712.08526 with the LMCS header (vol. 15(3), 2019, pp. 14:1–14:36), which Basold and Ralaivaosaona cite on p. 18:5 as the ω-causal operators [14, Def. 8.1] that Definition 3 extends. *Definition 8.1* (p. 14:18), for functors $A,B,F:\mathbf{Set}\to\mathbf{Set}$: a map $\alpha:FA_\omega\to B_\omega$ is an ($\omega$-)causal operation if, for every set $X$, all $f,g:X\to A_\omega$ and every $i<\omega$, $A_{\omega,i}\circ f=A_{\omega,i}\circ g$ implies $B_{\omega,i}\circ\alpha\circ Ff=B_{\omega,i}\circ\alpha\circ Fg$. Causal functions on $\lvert V\rvert$ arguments are the case $F=(-)^V$. *Example 8.2* (p. 14:18), for $BX=\mathbb R\times X$: with $\sigma\equiv_i\tau$ meaning $\sigma(k)=\tau(k)$ for all $k<i$, a function $(B_\omega)^n\to B_\omega$ is causal if and only if inputs that pairwise agree under $\equiv_i$ give outputs that agree under $\equiv_i$. So Definition 8.1 is stated in $\mathbf{Set}$ with an extra functor $F$ for arity; Basold and Ralaivaosaona's Definition 3 drops $F$ and replaces $\mathbf{Set}$ by a general category. **Index conventions differ:** Pous and Rot compare prefixes of length $i$ ($k<i$), as this record does; Hansen, Kupke and Rutten §8.3 compare positions $j\le n$; Example 5 of the source states the $\le$ form. The two agree after shifting the index by one; Q2 should state which form it uses. Read by Anthropic Claude from the maintainer's page image on 2026-12-17; the maintainer located the passage.
- Edition, authors' copy, search record and the remaining source-check questions: see the [issue #118 primary-source audit](../rcds-001-preliminary-definitions.md#issue-118-primary-source-audit-2026-12-17). The authors' copy, with its full proof of Theorem 16, is not cited for any locator.

The source states and proves its results for its general setting. Q1–Q6 below are **local reproduction obligations** for one instance; none is attributed to the source as a worked example. The source gives no worked feedback circuit (§5.1).

## Proof obligations

At activation every obligation is **Open**; nothing is proved here.

| ID | Proposed statement to prove or refute | Status | Source anchor / required checks |
| --- | --- | --- | --- |
| Q1 | For $\mathbf{Set}$, $S(X)=R\times X$ and $\alpha=\omega$, the final chain has stages $R^i$ with truncation, $\nu S\cong R^\omega$ with prefix projections, and $\blacktriangleright$, $\mathrm{next}$ are as stated in [Definitions and assumptions](#definitions-and-assumptions). | Open | Example 5, Lemma 2, §2.1. Check the identification against the source's construction, not only plausibility. |
| Q2 | Chain maps $\sigma^n\to\sigma^m$ correspond bijectively to functions $(R^\omega)^n\to(R^\omega)^m$ whose output prefix of length $i$ depends only on the input prefixes of length $i$, for every $i$; for $n=m=1$ these are exactly the causal morphisms of Definition 3. | Open | Definition 3, Theorem 4, Example 5. Uses $R$ inhabited. Construct the section of $\epsilon_{\Phi S}$ that Theorem 4 requires **as a chain map**, or record that p. 18:6's splitting argument does not supply one. Check that $\chi(f)$ is natural, and reconcile the printed formula ($u\in R^n$, $\chi(f)_{n+1}(u)=f(u:s)$) with a stage map; it leaves a projection and the index offset implicit. For Definition 3, check whether quantifying over all generalized elements reduces to global elements in $\mathbf{Set}$. |
| Q3 | For each $r\in R$, $i^r$ is a chain map $\blacktriangleright\sigma\to\sigma$, hence an initial value; it is the initial value Proposition 12 gives for the point $\eta_X(x)=(r,x)$; and it matches the text after Definition 11. | Open | Definition 11, Proposition 12, p. 18:9. |
| Q4 | For every chain map $h:\sigma\times\sigma\to\sigma$, Equation (1) with $\hat\imath=i^r$ has **exactly one** solution $s(h):\sigma\to\sigma$, given at stage 0 by the empty word and at stage $j+1$ by $s(h)_{j+1}(x)=r\cdot h_j\bigl(x{\restriction}j,\;s(h)_j(x{\restriction}j)\bigr)$ for $x\in R^{j+1}$. | Open | Equation (1), p. 18:10. Prove existence and uniqueness directly by induction on the stage, and check that the solution is itself a chain map. Page 18:4 gives existence only; record how uniqueness is obtained here and whether it agrees with the source's "unique morphism". |
| Q5 | $\mathrm{Tr}(f)=f_{\mathrm{out}}\circ\langle\mathrm{id},s(h)\rangle$ is a chain map $\sigma\to\sigma$, so by Q2 its limit is a causal stream function. | Open | Theorem 16, Equation (2), p. 18:11, under the A1 reading. |
| Q6 | Validation case: $R=\mathbb Z$, $r=0$, $f_{\mathrm{out}}(x,y)=h(x,y)=x+y$ position-wise. Then $s(h)(x)_k=\sum_{j<k}x_j$ and $\mathrm{Tr}(f)(x)_k=\sum_{j\le k}x_j$ (running sums). Check exactly on a stated finite input prefix. | Open | Local example. Addition on $\mathbb Z$ is used only as a function defining $h$; no linear structure from §5.1 is imported. A finite prefix check illustrates Q4–Q5 and does not prove them. |

**Planned failure checks (local, not attributed to the source).** Without the guard, the equation $y=h(x,y)$ need not have exactly one solution. Record one instance with many solutions ($h(x,y)=y$, where every stream solves it) and one with none ($R=\mathbb Z$, $h(x,y)=y+1$ position-wise). These show why the guard $\hat\imath\circ\mathrm{next}$ matters in this instance. They do not reproduce any source statement.

**Negative outcomes.** If any of Q1–Q6 fails as stated, keep its wording and record the failing step, counterexample or source mismatch (for example, a different reading of Definition 13 or Theorem 16, or a failure of the section hypothesis). Do not change the category, functor, initial value or feedback shape to force a positive result. If review of the transcriptions or of A1 shows the selected instance does not match the source's construction, stop and return to the maintainer for a scope decision.

**Stop rule.** Stop when Q1–Q6 and the failure checks are written up and checked, or when one fails and the failure is recorded. Anything else needs a new maintainer decision.

**Lookup L1 (closed 2026-12-17).** The transcriptions above, from pp. 18:4, 18:5, 18:6, 18:9, 18:10 and 18:11, were first made by an AI assistant from page images. On 2026-12-17 the maintainer supplied the published PDF (LIPIcs, created 25 August 2023, 17 pages). Anthropic Claude compared every transcription with its extracted text and, for Example 5 and Definition 13, with 200–250 dpi renderings. All matched except the Example 5 formula for $\chi(f)$, corrected above. The overloaded notation in Definition 13 and the symbol $f_1$ in the proof of Theorem 16 are as printed. On 2026-12-17 the maintainer confirmed the corrected transcriptions, including the documented notation and typing ambiguities ([maintainer confirmation on PR #125](https://github.com/cdcavell/RCDS/pull/125#issuecomment-7813624057)). This closes L1. It confirms the transcriptions, not any mathematics.

## Computational artifacts

None yet. A finite C# check of Q6 and the failure checks may be added under #120 in `RCDS.Core`. A laboratory specimen is conditional and tracked separately under #121. A finite computation illustrates; it never discharges Q1–Q5.

## Results

None yet.

## Counterexamples and failed approaches

None yet.

## Limitations and open steps

- **Excluded:**
  - categories other than $\mathbf{Set}$;
  - ordinals other than $\omega$;
  - functors other than $S$;
  - nontrivial parameter chains $\tau,\gamma$;
  - $k>1$ and $n,m>1$ in the feedback;
  - the general trace axioms of Theorem 16 (naturality, dinaturality, vanishing, superposing, yanking), Lemmas 14 and 15, Remark 17 and Corollary 18;
  - the metric presentation (Definition 7, Theorem 8);
  - linear stream operators (§5.1) beyond the Q6 example;
  - probabilistic computations (§5.2);
  - the authors' copy.

  One feedback loop does not establish the trace axioms.
- **Source-check questions from issue #118.** The metric before Definition 7 is not needed and stays open. The uniqueness of $s(h)$ (p. 18:4 states existence only) and the Theorem 4 section hypothesis (a section in $\overleftarrow{\mathcal C}$, which p. 18:6 says splitting projections generally supply in $\mathbf{Set}$) are taken up for this instance only, under Q4 and Q2.
- **No RCDS-005 dependency.** No statement, definition or computation from RCDS-005 is used; its review status (#21) is unaffected. RCDS-002, RCDS-003, RCDS-004, RCDS-006 and RCDS-007 are not expanded.
- **No physical or temporal interpretation.** Stream positions are indices. A trace is not a physical causal loop. No novelty is claimed; the instance is expected to be standard.

## Review status

| Part | Reviewer | Date | Outcome |
| --- | --- | --- | --- |
| Source locators (issue #118) | Christopher D. Cavell (maintainer) | 2026-12-17 | Source links and all 12 evidence-table locators verified ([PR #123 comment](https://github.com/cdcavell/RCDS/pull/123#issuecomment-7811455562); [PR #124 attestation](https://github.com/cdcavell/RCDS/pull/124#issuecomment-7812039916)). Placement only; not a review of paraphrases or mathematics. |
| Cited-source links (issue #119) | Christopher D. Cavell (maintainer) | 2026-12-17 | Links to Hansen, Kupke and Rutten [7], Pous and Rot [14] and Joyal, Street and Verity verified ([PR #125 comment](https://github.com/cdcavell/RCDS/pull/125#issuecomment-7813273918)). Joyal, Street and Verity was not read (publisher access only) and is not needed: the trace axioms are excluded. |
| Transcriptions (L1) and feedback reading (A1) | Christopher D. Cavell (maintainer) | 2026-12-17 | Corrected transcriptions confirmed and the single-guard reading of Definition 13 adopted ([maintainer confirmation on PR #125](https://github.com/cdcavell/RCDS/pull/125#issuecomment-7813624057)). Not a review of Q1–Q6. |
| Construction selection and activation (issue #119) | Christopher D. Cavell (selection and authorization); Anthropic Claude (AI-assisted drafting) | 2026-12-17 | K2 selected; Q1–Q6 open; no proof reviewed. |
| Independent mathematical review | Not assigned; tracked in #122 | Not started | Pending. |

## Manuscript sections

None. No working-paper integration is authorized by activation.

## Revision history

| Date | Change |
| --- | --- |
| 2026-12-17 | Initial record (issue #119), written with AI assistance (Anthropic Claude) at the maintainer's request after the maintainer selected K2. It transcribes the later modality and solutions (p. 18:4), the assumptions, Definition 3 and Theorem 4 (p. 18:5), Example 5 (p. 18:6), Definitions 11 and 13 and Proposition 12 (p. 18:9), Equation (1) (p. 18:10) and Theorem 16 with Equation (2) (p. 18:11) from the maintainer's rendered-page images, later checked against the maintainer-supplied PDF (one correction, to the Example 5 formula for $\chi(f)$); adopts the raw-feedback reading of the overloaded Definition 13 as A1; fixes one instance (Set, streams over an inhabited $R$, $\alpha=\omega$, one feedback wire, initial value from $r\in R$), and lists Q1–Q6, the failure checks and lookup L1 (maintainer check of the transcriptions, confirmed with A1 on 2026-12-17). Added the Hansen, Kupke and Rutten locators (§8.3 p. 35; p. 36; §8.4 p. 37) for the causal-stream definition cited by the source as [7], from maintainer-supplied page images, with a bibliography entry; and the Pous and Rot Definition 8.1 and Example 8.2 locators (p. 14:18) that the source cites as [14], with the index-convention difference noted. All obligations are open. Activation takes effect in the register when the maintainer merges the activation pull request. |
