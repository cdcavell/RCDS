# Alpha-5 independent mathematical review packet

> **Invitation:** review one bounded proof obligation, not the entire research programme. Positive, negative, corrected and inconclusive outcomes are equally welcome. This is an invitation for technically informed independent human review, not a claim of peer review or validation.

## Exact snapshot

- Software tag: [`v0.0.0-alpha-5`](https://github.com/cdcavell/RCDS/tree/v0.0.0-alpha-5).
- Exact tagged commit: [`22d081370aa14358bfd7f8542fbb06445638f960`](https://github.com/cdcavell/RCDS/commit/22d081370aa14358bfd7f8542fbb06445638f960). The alpha-5 review targets below are immutable commit permalinks, not moving branch links.
- [Alpha-5 manuscript at the tag](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/paper/preprint.md) and its Appendix A evidence/claim mapping; the [living preprint](paper/preprint.md) may subsequently change.
- The manuscript's own earlier evidence snapshot is `b6be09a3744fd536ec92417aa2f8cc82b24db254`; it identifies the records used for revision 1, not the release commit. Use the release commit above for a review of alpha-5.
- Review issues: [RCDS-001 #122](https://github.com/cdcavell/RCDS/issues/122), [RCDS-003 #104](https://github.com/cdcavell/RCDS/issues/104), [RCDS-005 #21](https://github.com/cdcavell/RCDS/issues/21), [RCDS-006 #89](https://github.com/cdcavell/RCDS/issues/89). At the tagged snapshot all are pending independent human review.

**RCDS-005 navigation note (2026-12-30).** RCDS-005 is no longer open for review: the maintainer [accepted its results without independent review](investigations/RCDS-005.md#maintainer-decision-acceptance-without-independent-review-2026-12-30), and #21 is closed as not planned. The RCDS-005 obligations below are kept as release history; the RCDS-001, RCDS-003 and RCDS-006 routes stay open.

**Post-alpha-5 navigation note (2026-12-18, RCDS-005 P2).** The [maintainer-approved source disposition](https://github.com/cdcavell/RCDS/blob/64cf1a347702a2b2930ec61d076d1ad20b46c0d3/docs/investigations/RCDS-005.md#maintainer-locator-verification-and-p2-disposition-2026-12-18) (merged PR #171, following PR #170) confirms all 17 original evidence-table locators and the finite-partition remark after Dieudonné (5.3.6), printed p. 96 of the fourth printing (1963). The positive P2 D3 norm identity is now classified as *reproduction (provisional)*; the proof, negative norm controls and P3 classification are unchanged. For a review of the current P2 classification, consult that exact later record in addition to the alpha-5 proof below and identify both commits in the report. The alpha-5 table, diagram caption and historical evidence remain as they were at the release, and #21 still requires independent human review.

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

Each card is followed by a small diagram added after the release as a recognition aid (issue #148). A diagram, its caption and its text equivalent restate the pinned record and add nothing to it: where they differ, the record governs. Arrows show the direction of each typed map; no square is labelled commutative, and an equation shown with a square is the condition the record states or proves, not a property of the drawing. Line style and labels, not colour, carry the meaning. Select a diagram to open it at full size.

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

#### Diagram: RCDS-001 guarded feedback loop

[![String diagram of one guarded feedback loop: the input x and the fed-back value s(x) enter the raw feedback map h; its output passes through exactly one guard, next then the initial value i^r, and becomes s(x); x and s(x) enter f_out, whose output is Tr(f)(x).](../site/assets/diagrams/rcds-001-guarded-feedback.svg)](../site/assets/diagrams/rcds-001-guarded-feedback.svg)

**Caption.** The selected instance of the [RCDS-001 definitions](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#definitions-and-assumptions): $\mathbf{Set}$, $\alpha=\omega$, streams over a fixed inhabited set $R$ and a fixed letter $r\in R$. Wires carry the final chain $\sigma$, with stages $R^j$ and truncation ($1\leftarrow R\leftarrow R^2\leftarrow\cdots$); boxes are chain maps $h,f_{\mathrm{out}}:\sigma\times\sigma\to\sigma$, $\mathrm{next}_\sigma:\sigma\to\blacktriangleright\sigma$ and $i^r:\blacktriangleright\sigma\to\sigma$. The first input of $h$ and of $f_{\mathrm{out}}$ is $x$ and the second is $s(x)$. $h$ is the **raw** feedback component, and the dashed box is the **one** guard of reading A1; the reading in which the guard is applied twice is not adopted. Equation (1), $s=i^r\circ\mathrm{next}_\sigma\circ h\circ\langle\mathrm{id}_\sigma,s\rangle$, reads stage by stage as $s_{j+1}(x)=r\cdot h_j(x{\restriction}j,s_j(x{\restriction}j))$. [Q4](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q4-exactly-one-guarded-solution) drafts that it has exactly one solution, and [Q5](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q5-the-traced-map-is-causal) that $\mathrm{Tr}(f)=f_{\mathrm{out}}\circ\langle\mathrm{id}_\sigma,s\rangle:\sigma\to\sigma$ is causal. Without the guard a solution can fail to exist or fail to be unique ([failure checks](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#failure-checks-without-the-guard)). *Causal* is the source's categorical property of stream maps, not physical causality, and the loop is not a statement about time. One feedback wire, one guard, this instance only; no general trace axioms. Provisional draft; independent review pending in [issue #122](https://github.com/cdcavell/RCDS/issues/122).

**Text equivalent.** The input $x$ is copied. One copy goes into the first input of $h$. The output of $h$ goes through $\mathrm{next}_\sigma$ and then $i^r$, both inside one dashed box marked as the one guard; the result is $s(x)$. A copy of $s(x)$ goes back into the second input of $h$. The other copies of $x$ and $s(x)$ go into $f_{\mathrm{out}}$, whose output is $\mathrm{Tr}(f)(x)$.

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

#### Diagram: RCDS-003 arrow action and morphism conditions

[![Three panels: P(f) = f x f applies f to each coordinate of a pair; the algebra morphism condition h after a equals a' after P(h); the coalgebra morphism condition b' after k equals P(k) after b, with structure maps pointing into P.](../site/assets/diagrams/rcds-003-product-functor.svg)](../site/assets/diagrams/rcds-003-product-functor.svg)

**Caption.** In $\mathbf{Set}$ with all functions, empty sets included ([RCDS-003 definitions](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#definitions-and-assumptions)). (a) For $f:X\to Y$, $P(f)=f\times f:X\times X\to Y\times Y$ sends $(x,y)$ to $(f(x),f(y))$; [P1](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p1-the-product-functor-is-an-endofunctor) drafts that this preserves identities and composition. (b) An algebra $(A,a)$ has $a:P(A)\to A$, and a function $h:A\to A'$ is an algebra morphism exactly when $h\circ a=a'\circ P(h)$. (c) A coalgebra $(B,b)$ has $b:B\to P(B)$, in the opposite direction, and $k:B\to B'$ is a coalgebra morphism exactly when $b'\circ k=P(k)\circ b$. Squares (b) and (c) display these defining conditions; they are not claimed to hold for arbitrary $h$ or $k$. In [P2](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p2-the-empty-algebra-is-initial) the condition holds for the only function $\varnothing\to A$, because both paths are functions out of $\varnothing$, so $(\varnothing,\mathrm{id}_\varnothing)$ is initial; in [P3](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p3-the-one-point-coalgebra-is-terminal) it holds for the only function $B\to1$, so $(1,t)$ is terminal. An invertible structure map alone is not universal: the Cantor-pairing fixed point on $\mathbb N$ is neither initial nor terminal ([P5](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p5-the-cantor-pairing-fixed-point-on-the-natural-numbers)), and there is no canonical fixed point under the adopted Definition 4.3 ([P6](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p6-no-canonical-fixed-point-under-definition-43)). Finite carrier censuses illustrate and prove nothing. Provisional draft; independent review pending in [issue #104](https://github.com/cdcavell/RCDS/issues/104).

**Text equivalent.** Panel (a): arrows labelled $f$ go from $x$ to $f(x)$ and from $y$ to $f(y)$, turning $(x,y)\in X\times X$ into $(f(x),f(y))\in Y\times Y$. Panel (b): a square with $a$ from $P(A)$ to $A$ along the top, $a'$ from $P(A')$ to $A'$ along the bottom, $P(h)$ down the left and $h$ down the right, captioned with the required equation. Panel (c): a square with $b$ from $B$ to $P(B)$ along the top, $b'$ from $B'$ to $P(B')$ along the bottom, $k$ down the left and $P(k)$ down the right, captioned with the required equation. Two lines below restate P2 and P3.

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

#### Diagram: RCDS-005 splitting and interleaving

[![The first six positions of a sequence x: solid arrows send the even positions x0, x2, x4 to y = E(x) and dashed arrows send the odd positions x1, x3, x5 to z = O(x). Below, u maps ℓ² to ℓ² × ℓ² with the direct-sum norm and J maps back.](../site/assets/diagrams/rcds-005-even-odd-splitting.svg)](../site/assets/diagrams/rcds-005-even-odd-splitting.svg)

**Caption.** Real sequences indexed from $0$ ([RCDS-005 definitions](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#definitions-and-assumptions)): $u(x)=(E(x),O(x))$ with $E(x)_k=x_{2k}$ and $O(x)_k=x_{2k+1}$, and $J(y,z)_{2k}=y_k$, $J(y,z)_{2k+1}=z_k$. D4 types $u$ into $\mathbb R^{\mathbb N}\times\mathbb R^{\mathbb N}$ and $J$ on $\mathbb R^{\mathbb N}\times\mathbb R^{\mathbb N}$; the diagram draws them between $\ell^2$ and $\ell^2\times\ell^2$, as read once [P1](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#p1-square-summability) ($u$ lands in $\ell^2\times\ell^2$) and [P3](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#p3-inverse-identities) (a) ($J$ maps $\ell^2\times\ell^2$ into $\ell^2$) hold. The two arrows are a pair of maps whose composites P3 checks separately: $J\circ u=\mathrm{id}_{\ell^2}$ and $u\circ J=\mathrm{id}_{\ell^2\times\ell^2}$. [P2](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#p2-norm-preservation) states $\lVert u(x)\rVert=\lVert x\rVert$ for the Hilbert direct-sum norm of D3, $\lVert(y,z)\rVert=\sqrt{\lVert y\rVert^2+\lVert z\rVert^2}$, only; the statement fails for the max and sum norms ([recorded](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#counterexamples-and-failed-approaches)). The picture shows six positions; the sequences are infinite, and a finite truncation proves nothing about them. No endofunctor, categorical product or universal property is asserted. Provisional at the alpha-5 snapshot: P2 and P3 are *proved, source not located*, with no originality inferred, and independent review is pending in [issue #21](https://github.com/cdcavell/RCDS/issues/21); the record is frozen.

**Text equivalent.** A row of cells $x_0,\dots,x_5$ followed by an ellipsis. Solid arrows go from $x_0,x_2,x_4$ to a left row $y=E(x)$; dashed arrows go from $x_1,x_3,x_5$ to a right row $z=O(x)$. Below, a box $\ell^2$ and a box $\ell^2\times\ell^2$ (marked *direct-sum norm*) are joined by an arrow $u$ to the right and an arrow $J$ to the left. Three lines below state the P3 identities, the P2 norm identity, and that P2 fails for the max and sum norms.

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

#### Diagram: RCDS-006 common kernel and finite reduction

[![Panel a: linear maps T_1, T_2, ..., T_i from a finite-dimensional space V to spaces W_i, with the common kernel K_I drawn as a dashed region inside V. Panel b: when K_I is a proper subspace of V, a strictly descending chain of common kernels from V down to K_I, one index at a time; when K_I equals V, no step is needed.](../site/assets/diagrams/rcds-006-joint-observation.svg)](../site/assets/diagrams/rcds-006-joint-observation.svg)

**Caption.** $V$ is a finite-dimensional real vector space with $n=\dim V$ (including $n=0$); the index set $I$ may be empty or infinite; each $T_i:V\to W_i$ is linear, and the $W_i$ need not be finite-dimensional ([RCDS-006 definitions](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-006.md#definitions-and-assumptions)). (a) The joint map $T_I:V\to\prod_{i\in I}W_i$, $v\mapsto(T_i(v))_{i\in I}$, goes into the algebraic product, and $\ker T_I=K_I=\bigcap_{i\in I}\ker T_i$, with $K_\varnothing=V$ ([P1](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-006.md#p1-product-linearity-and-joint-injectivity)). $T_I$ is injective exactly when $K_I=\{0\}$. The drawing does not assume that it is: for a **nonempty** family $T_i(x,y)=a_ix$ with every $a_i\ne0$, $K_I$ is the $y$-axis ([validation case 2](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-006.md#exact-validation-cases-issue-82)). (b) When $K_I\subsetneq V$, [P2](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-006.md#p2-finite-reduction-preserving-the-common-kernel) adds one original index at a time, giving a strictly descending chain that stops at a finite $J\subseteq I$ with $K_J=K_I$ and $\lvert J\rvert\le n-\dim K_I$. If $K_I=V$, including an empty family or a family of zero maps, it stops before the first selection: $J=\varnothing$ and no strict step occurs. The selected family keeps exactly the full family's distinctions; it is jointly injective only when $K_I=\{0\}$. P2 is an existence argument, not a minimal or unique selection or a search procedure, and it does not extend to infinite-dimensional $V$ (validation case 5). Individually non-injective maps can be jointly injective ([P3](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-006.md#p3-individually-non-injective-observations-may-jointly-separate)). No observer, measurement or physical horizon is modelled, and no endofunctor is asserted. Provisional draft; independent review pending in [issue #89](https://github.com/cdcavell/RCDS/issues/89).

**Text equivalent.** Panel (a): a box $V$ (with $\dim V=n$) containing a dashed region $K_I=\bigcap\ker T_i$; arrows labelled $T_1$, $T_2$ and $T_i$ go to boxes $W_1$, $W_2$ and $W_i$, with a vertical ellipsis for further indices $i\in I$ of any number. Three lines state the joint map and its kernel, the injectivity criterion and the nonempty redundant-family example. Panel (b): when $K_I\subsetneq V$, boxes $K_\varnothing=V$, $K_{J_1}$, an ellipsis and $K_J=K_I$ decrease in size and are separated by $\supsetneq$, with the dimension bound below. A final line states the zero-step boundary: if $K_I=V$, then $J=\varnothing$ and no strict step occurs.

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

Prepared with AI assistance (OpenAI ChatGPT) at Christopher D. Cavell's request from the tagged investigation records. Checked against the tagged records, and its reproduction commands run at the tag, with AI assistance (Anthropic Claude) on 2026-12-17; that check is not independent review. No new derivation or independent review is asserted. The launch-profile clarification was prepared with AI assistance (OpenAI ChatGPT) at the maintainer's request on 2026-12-17, checked against the tagged launch settings (not a new execution of the laboratory). The four construction diagrams, their captions and text equivalents were added after the release under issue #148 with AI assistance (Anthropic Claude) at the maintainer's request on 2026-12-18, drawn from the pinned records; they are presentation only, change no record, classification or review gate, and await the maintainer's check of their mathematical typing. The records and [attribution policy](attribution-policy.md) govern. This packet is a post-alpha-5 editorial aid: it does not modify the tag, archive, research classification or frozen RCDS-005 record.
