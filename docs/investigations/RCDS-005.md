# RCDS-005: Ordered Hilbert-space unfolding

| Field | Value |
| --- | --- |
| Status | Active: open for independent review ([Issue #21](https://github.com/cdcavell/RCDS/issues/21)); results accepted by the maintainer without that review ([decision](#maintainer-decision-acceptance-without-independent-review-2026-12-30), [review stays open](#maintainer-decision-review-stays-open-2026-12-30), both 2026-12-30). **Superseded 2026-12-30:** this entry read “Active: accepted by the maintainer without independent review ([decision, 2026-12-30](#maintainer-decision-acceptance-without-independent-review-2026-12-30)); [Issue #21](https://github.com/cdcavell/RCDS/issues/21) closed as not planned”, and before that “Active: open for independent review ([Issue #21](https://github.com/cdcavell/RCDS/issues/21))” |
| Classification | Arguments for P1 to P6 drafted (2026-12-13), not checked by a person; P1, P2 (D3 norm only) and P4 provisional (reproduction); P3 and the coordinatewise P5 result proved, source not located (no originality inferred); the positive P6 factorizations derived from local definitions; P6 answered negatively for every finite coordinate family, and the lexicographic P5 claim refuted (counterexamples). |
| Contributors | Christopher D. Cavell |
| Review | Definitions (PR #28), prior literature (PR #30) and the P1 to P3 results (PR #32) reviewed, not verified: AI-assisted maintainer self-reviews (2026-12-12 and 2026-12-13) and an automated Copilot review of PR #32. P1 to P6 and record integrity reviewed by AI only on issue #21 (Grok and Microsoft Copilot, 2026-12-13). Maintainer personally verified the 17 existing evidence-table locators and the supplementary finite-partition remark on 2026-12-18; this is source traceability only. No independent review by a person; that review is open on issue #21 ([decision, 2026-12-30](#maintainer-decision-review-stays-open-2026-12-30)). **Superseded 2026-12-30:** the previous sentence read “No independent review by a person, and none is planned”. **Superseded 2026-12-13:** this entry ended “; P4 to P6 not reviewed” |

RCDS-005 remains Active. On 2026-12-30 the maintainer [accepted its results without independent review](#maintainer-decision-acceptance-without-independent-review-2026-12-30) and then decided that [review stays open](#maintainer-decision-review-stays-open-2026-12-30) on issue #21. The maintainer decision of 2026-12-15 had already removed it as the gatekeeper for bounded RCDS-006 preparation; see the [current priority](../../RESEARCH_STATUS.md#current-priority). (**Superseded 2026-12-30:** the opening of this paragraph read “RCDS-005 remains Active and open for independent review, but the maintainer decision of 2026-12-15 removed it as the gatekeeper for bounded RCDS-006 preparation”; a version later that day said the maintainer “ended the request for reviewers”.) This record follows the [traceability chain](../research-methodology.md#traceability-chain). Nothing below has been independently verified by a person.

## Question

Is the even/odd coordinate splitting of real square-summable sequences a smooth order isomorphism, and which of its properties survive in finite computational tests? This restates the entry in the [research status register](../../RESEARCH_STATUS.md). A complete answer may be negative, or may show that the construction is a standard, already-known isomorphism; either outcome is acceptable and will be recorded.

## Definitions and assumptions

This section fixes the conventions that the proof obligations are read against. It records choices and definitions only: nothing here is a result, and no obligation is discharged by it. Each item is marked as one of:

- **Standard definition:** a definition taken from the literature. Where a source has been checked, its exact locator is given; otherwise it carries "locator pending" until the [prior-literature](#prior-literature) link (P7) supplies one.
- **Local convention:** a choice made for this investigation. A different choice is possible, and what depends on it is stated.

| ID | Item | Kind | Source | What depends on it |
| --- | --- | --- | --- | --- |
| D1 | Index set and scalars | Local convention | Not applicable | Every formula below |
| D2 | The space $\ell^2$ | Standard definition | Related definition, with deviations: [@dieudonne1960foundations, §6.5, p. 120] (indexed from 1; see prior literature) | P1 to P6 |
| D3 | Inner product and norm on $\ell^2 \times \ell^2$ | Local convention (choice of norm); standard definition (direct sum) | Pending: [@dieudonne1960foundations, §6.4, pp. 117–120] treats Hilbert sums of sequences only; the two-summand case D3 needs is not stated there | P2, P4 |
| D4 | The maps $E$, $O$, $u$ and $J$ | Local convention | Not applicable | P1 and P3 directly; P2, P4 and P5 through $u$, and through $J$ once P3 holds |
| D5 | Orders and order isomorphism | Local convention (orders); standard definition (order isomorphism) | Related definitions, with deviations: [@birkhoff1948lattice, Ch. I, §3, p. 3] (isomorphism), §7, p. 7 (cardinal product), §8, p. 9 (ordinal product and power) | P5 |
| D6 | Smoothness | Standard definition | Related definition, with deviations: [@dieudonne1960foundations, §8.1, pp. 143–144; §8.12, pp. 174–178] (Banach spaces; repeated differentiability; see prior literature) | P4 |
| D7 | Observations and their comparison | Local convention | Not applicable | P6 |
| D8 | Finite truncations | Local convention | Not applicable | Computational artifacts only |

### D1. Index set and scalars

Sequences are indexed by $\mathbb{N} = \{0, 1, 2, \dots\}$, starting at $0$, which matches the formula for $u$ first written in this record. Scalars are real. $\mathbb{R}^{\mathbb{N}}$ denotes the set of all real sequences, square-summable or not.

### D2. The space $\ell^2$

$$
\ell^2 = \{ x = (x_n)_{n \in \mathbb{N}} \in \mathbb{R}^{\mathbb{N}} : \sum_{n=0}^{\infty} x_n^2 < \infty \}, \qquad \langle x, y \rangle = \sum_{n=0}^{\infty} x_n y_n, \qquad \|x\| = \sqrt{\langle x, x \rangle}.
$$

That this series converges for $x, y \in \ell^2$ and that $\ell^2$ is a real Hilbert space under this inner product is used as background. It is a standard result, shown in [@dieudonne1960foundations, §6.4, pp. 117–119] for Hilbert sums and applied to $\ell^2$ in §6.5, p. 120 (indexed from $1$ there); it is not an obligation of this investigation.

### D3. Inner product and norm on $\ell^2 \times \ell^2$

$\ell^2 \times \ell^2$ carries the Hilbert direct-sum structure, also written $\ell^2 \oplus \ell^2$:

$$
\langle (y, z), (y', z') \rangle = \langle y, y' \rangle + \langle z, z' \rangle, \qquad \|(y, z)\| = \sqrt{\|y\|^2 + \|z\|^2}.
$$

This is a choice. Other product norms exist, for example $\|y\| + \|z\|$ or $\max(\|y\|, \|z\|)$, and are not used here. P2 is stated relative to this norm: whether $u$ preserves norms under any other product norm is a different statement and is not claimed. P1 is a statement of set membership and P3 consists of algebraic identities between maps on the sets $\ell^2$ and $\ell^2 \times \ell^2$, so neither involves the norm placed on $\ell^2 \times \ell^2$. P2 and P4 use the norm, P4 through the topology and the Fréchet derivative. How the other product norms affect P2 and P4 is not recorded here; it is listed under [limitations](#limitations-and-open-steps). *Update (2026-12-13, after the Microsoft Copilot review on #21): now recorded. P2 fails for the other two product norms ([P2](#p2-norm-preservation)), and P4 holds for all three, which are equivalent ([P4](#p4-smoothness)).*

### D4. The maps $E$, $O$, $u$ and $J$

The map under investigation is written $u$ throughout; no other letter is used for it. It is defined from the even and odd coordinate maps $E, O \colon \ell^2 \to \mathbb{R}^{\mathbb{N}}$:

$$
E(x)_k = x_{2k}, \qquad O(x)_k = x_{2k+1}, \qquad k \in \mathbb{N},
$$

$$
u(x) = (E(x), O(x)) = ((x_0, x_2, x_4, \dots),\ (x_1, x_3, x_5, \dots)).
$$

The codomain is stated as $\mathbb{R}^{\mathbb{N}} \times \mathbb{R}^{\mathbb{N}}$ on purpose: that $u$ takes values in $\ell^2 \times \ell^2$ is obligation P1 and is not presupposed. The candidate inverse is the interleaving map $J \colon \mathbb{R}^{\mathbb{N}} \times \mathbb{R}^{\mathbb{N}} \to \mathbb{R}^{\mathbb{N}}$:

$$
J(y, z)_{2k} = y_k, \qquad J(y, z)_{2k+1} = z_k, \qquad k \in \mathbb{N}.
$$

P2, P4 and P5 treat $u$ as a map $\ell^2 \to \ell^2 \times \ell^2$, so each is read once P1 holds. Statements about $J$ on $\ell^2 \times \ell^2$ (in P4 and P5) are read once P3 holds.

P3 is read as: $J$ maps $\ell^2 \times \ell^2$ into $\ell^2$, $J(u(x)) = x$ for every $x \in \ell^2$, and $u(J(y, z)) = (y, z)$ for every $(y, z) \in \ell^2 \times \ell^2$.

### D5. Orders and order isomorphism

Two orders are fixed on each side, so that P5 can say how its outcome depends on the choice.

**Coordinatewise order (primary choice).** On $\ell^2$, $x \le y$ if and only if $x_n \le y_n$ for every $n \in \mathbb{N}$. On $\ell^2 \times \ell^2$, the product order: $(y, z) \le (y', z')$ if and only if $y \le y'$ and $z \le z'$.

**Lexicographic order (comparison choice).** On $\ell^2$, $x <_{\mathrm{lex}} y$ if and only if $x \ne y$ and $x_m < y_m$ at the least index $m$ with $x_m \ne y_m$; $x \le_{\mathrm{lex}} y$ means $x <_{\mathrm{lex}} y$ or $x = y$. On $\ell^2 \times \ell^2$, first factor first: $(y, z) <_{\mathrm{lex}} (y', z')$ if and only if $y <_{\mathrm{lex}} y'$, or $y = y'$ and $z <_{\mathrm{lex}} z'$.

Both are choices, not axioms, and neither is asserted to be the natural order for RCDS. Other orders (for example orders defined by other cones) are not examined unless added here.

**Order isomorphism (standard definition).** A bijection $f \colon A \to B$ between ordered sets is an order isomorphism if $a \le_A a'$ holds exactly when $f(a) \le_B f(a')$. P5 is read once P1 and P3 hold, so that $u \colon \ell^2 \to \ell^2 \times \ell^2$ is a bijection with inverse $J$. Under a stated pair of orders, P5 asks whether $x \le x' \Rightarrow u(x) \le u(x')$ (order preservation) and $u(x) \le u(x') \Rightarrow x \le x'$ (order reflection). Given P3, reflection for $u$ is the same statement as preservation for $J$, so $J$ needs no separate condition. P5 is examined separately for the coordinatewise pair and the lexicographic pair, and each outcome is recorded, whether positive or negative. Whether $u$ preserves lattice operations is not an obligation and is not examined.

### D6. Smoothness

Let $X$ and $Y$ be real normed spaces and $U \subseteq X$ open. A map $f \colon U \to Y$ is *Fréchet differentiable* at $a \in U$ if there is a bounded linear map $A \colon X \to Y$ with

$$
\lim_{h \to 0} \frac{\|f(a + h) - f(a) - A h\|_Y}{\|h\|_X} = 0,
$$

and then $Df(a) = A$. The map $f$ is $C^1$ if it is Fréchet differentiable at every point of $U$ and $Df \colon U \to \mathcal{L}(X, Y)$ is continuous for the operator norm. Higher derivatives are defined inductively, $D^k f \colon U \to \mathcal{L}^k(X; Y)$ (bounded $k$-linear maps), and $f$ is $C^\infty$ if it is $C^k$ for every $k$.

For P4, $u$ is examined as a map $\ell^2 \to \ell^2 \times \ell^2$ with $U = \ell^2$ and the norms of D2 and D3, and $J$ as a map $\ell^2 \times \ell^2 \to \ell^2$; the latter only makes sense once P1 and P3 are settled. Weaker notions (Gâteaux or Hadamard differentiability) are not used; adopting one would require a sourced definition and a new entry here.

### D7. Observations and their comparison

An *observation* on $\ell^2$ is a function $\mathrm{ob} \colon \ell^2 \to V$ into some set $V$. The observations named in P6 are:

- the *identity observation* $\mathrm{id} \colon \ell^2 \to \ell^2$;
- the *finite coordinate projection* $\pi_n \colon \ell^2 \to \mathbb{R}^n$, $\pi_n(x) = (x_0, \dots, x_{n-1})$, for $n \in \mathbb{N}$ ($\mathbb{R}^0$ is a one-point set);
- the *full family of coordinate projections* $p_m(x) = x_m$, $m \in \mathbb{N}$, taken jointly as $P \colon \ell^2 \to \mathbb{R}^{\mathbb{N}}$, $P(x) = (p_m(x))_{m \in \mathbb{N}}$.

*Comparison.* Observation $\mathrm{ob}_2$ is *at least as fine as* $\mathrm{ob}_1$, written $\mathrm{ob}_1 \preceq \mathrm{ob}_2$, if there is a function $g$ from the image of $\mathrm{ob}_2$ to the codomain of $\mathrm{ob}_1$ with $\mathrm{ob}_1 = g \circ \mathrm{ob}_2$. In that case $\mathrm{ob}_1$ is said to be *recoverable from* $\mathrm{ob}_2$; this is the meaning of "recover" in P6. No continuity, linearity, computability or stability is required of $g$. An observation *distinguishes* $x$ and $y$ if $\mathrm{ob}(x) \ne \mathrm{ob}(y)$. P6 is read as: determine which of the relations $\preceq$ and $\succeq$ hold between $\pi_n$ and $\mathrm{id}$, and between $\pi_n$ and $P$, for each $n$, and between $\mathrm{id}$ and $P$; and record which pairs of points each observation fails to distinguish. A stricter comparison is a different question and is not part of P6 unless added here.

### D8. Finite truncations

For computational artifacts only. For $N \in \mathbb{N}$, $\mathbb{R}^N$ has the Euclidean inner product, and the truncated map is

$$
u_N \colon \mathbb{R}^N \to \mathbb{R}^{\lceil N/2 \rceil} \times \mathbb{R}^{\lfloor N/2 \rfloor}, \qquad u_N(x) = ((x_0, x_2, \dots),\ (x_1, x_3, \dots)),
$$

with interleaving $J_N$ defined by the formulas of D4, the product inner product and norm of D3, and the orders of D5 restricted to finite vectors. When $N$ is odd the first (even) component is one entry longer. An artifact built on $u_N$ can illustrate an obligation or exhibit a candidate counterexample, which counts as a counterexample only if the tested instance satisfies the obligation's hypotheses; it does not discharge any of P1 to P6. How $u_N$ relates to $u$ (for example on sequences that vanish from index $N$ onwards) is itself a statement to be checked with the artifact, not assumed.

For the equal-factor property artifact of issue #74, restrict D8 to even dimensions. For $N\in\mathbb N$, define

$$
u_{2N}\colon\mathbb R^{2N}\longrightarrow\mathbb R^N\times\mathbb R^N,
\qquad u_{2N}(x)=((x_0,x_2,\ldots,x_{2N-2}),(x_1,x_3,\ldots,x_{2N-1})),
$$

and $v_N(a,b)=(a_0,b_0,\ldots,a_{N-1},b_{N-1})$. The finite product uses the direct-sum squared norm $\|(a,b)\|^2=\|a\|^2+\|b\|^2$ and the componentwise product of the coordinatewise orders. This specialization includes $N=0$. Its software contract rejects odd source lengths and unequal factor lengths because those inputs do not have the displayed $\mathbb R^{2N}\leftrightarrow\mathbb R^N\times\mathbb R^N$ shape; it does not invalidate or replace D8's more general unequal-factor convention for odd dimensions. The identities tested for this finite specialization are both inverse identities, exact squared-norm decomposition, coordinatewise-order preservation and reflection, and linearity. They are finite statements only and do not prove their infinite-dimensional analogues.

## Prior literature

### Checked sources

**[@dieudonne1960foundations], checked 2026-12-12.** Version consulted: the fourth printing (1963) of the 1960 Academic Press edition. **All page numbers in this record refer to that printing**; pagination in other printings has not been compared. The printing was read in a digital scan. Each locator was matched to its printed page header by the AI agent that drafted this entry (Claude), working from the scan's OCR text, and an AI-assisted review (comment 7662147380 on PR #30) reported that four of them agree with the book. At that date no person had checked the locators against the book. *Follow-up 2026-12-18:* the maintainer personally verified them (see [disposition](#maintainer-locator-verification-and-p2-disposition-2026-12-18)). The scan's redistribution status was not established, so the record cites the printed edition only and not the scan. No text from it is reproduced here beyond short phrases.

| Locator | Page | What it states (paraphrase) | Bears on |
| --- | --- | --- | --- |
| (5.3.4) | 95 | A denumerable family in a Banach space is absolutely summable if and only if its finite sums of norms are bounded. | P1 to P3 (background (B1)) |
| (5.3.5) | 95 | Every subfamily of an absolutely summable family in a Banach space is absolutely summable, and its sum of norms is at most that of the whole family. | P1 |
| (5.3.6) | 96 | Associativity: if an absolutely summable family is split into disjoint non-empty index sets, the partial sums can be summed separately and give the total. | P1, P2 |
| §5.4 | 98–99 | On a product $E_1 \times E_2$ of normed spaces, $\sup(\|x_1\|, \|x_2\|)$ is a norm defining the product topology; the natural injections are linear isometries onto closed subspaces. | D3, P4 |
| (5.6.1) and the example after it | 102 | Two norms are equivalent (define the same topology) if and only if each is bounded by a constant times the other. Example stated without proof: on $E_1 \times E_2$ the norms $\sup(\|x_1\|, \|x_2\|)$, $\|x_1\| + \|x_2\|$ and $\sqrt{\|x_1\|^2 + \|x_2\|^2}$ are equivalent. | D3, P4 (fact (a)) |
| §6.2 | 114 | Definition: an isomorphism of prehilbert spaces is a linear bijection preserving the scalar product; it is a linear isometry. | P2, P3 |
| §6.4, (6.4.2) | 117–120 | The Hilbert sum of a sequence of Hilbert spaces is a Hilbert space. (6.4.2): a Hilbert space $F$ with mutually orthogonal closed subspaces $F_n$ whose algebraic sum is dense is isomorphic to the Hilbert sum of the $F_n$, by a unique isomorphism extending the natural injections. | P1, P2, P3 |
| §6.5 | 120 | Definition of $\ell^2$ (real or complex) as the Hilbert sum of one-dimensional spaces: square-summable sequences with $(x \mid y) = \sum \xi_n \eta_n$. Indexed from $n = 1$. | D2 |
| (6.6.2) | 124 | Every separable Hilbert space is isomorphic to $\ell^2$; every separable prehilbert space to a dense subspace of $\ell^2$. | P7 lead |
| §8.1, before (8.1.1) | 143 | Derivative defined for continuous maps between Banach spaces via tangency. Remark: tangency depends only on the topologies, so it is unchanged under equivalent norms (citing §5.6). | P4 (norm independence) |
| (8.1.2), (8.1.3) | 144 | A constant map has derivative 0. A continuous linear map $u$ is differentiable at every point with $Du(x) = u$. | P4 (fact (b)) |
| §8.12 | 174–178 | Higher derivatives defined inductively; a map is *indefinitely differentiable* if it is $p$ times differentiable for every $p$ (p. 178). | D6, P4 |

**Deviations from this record's definitions, to be handled in the proofs, not assumed away:**

- Dieudonné indexes $\ell^2$ from $n = 1$; D1 indexes from $0$.
- Dieudonné defines derivatives for continuous maps between *Banach* spaces; D6 states the definition for normed spaces. The spaces in P4 are complete only if D2 and D3 give Banach spaces. (6.4) and §6.5 address this for $\ell^2$. Completeness of $\ell^2 \times \ell^2$ with the D3 norm is not stated in the source; it is assigned to the P4 work (#18). *Resolved (2026-12-13, after the Microsoft Copilot review on #21): completeness is proved in [Results, P4](#p4-smoothness).*
- Dieudonné's "indefinitely differentiable" is phrased through repeated differentiability, not through continuity of each $D^k f$ as in D6. Whether the two coincide here is to be checked in #18. *Resolved (2026-12-13, after the Microsoft Copilot review on #21): for $u$ and $J$ they coincide, because every derivative $D^k$ of a continuous linear map is constant; see [Results, P4](#p4-smoothness).*
- The Hilbert sum in §6.4 is of a *sequence* of spaces. Using it for two summands (as for $\ell^2 \oplus \ell^2$) means padding with zero spaces or a separate finite-sum argument; this is not stated in the source.
- The example after (5.6.1) states the three product norms are equivalent without proof.

**[@birkhoff1948lattice], checked 2026-12-13.** Version consulted: the revised edition (American Mathematical Society Colloquium Publications, vol. XXV, 1948), read in a digital scan from the Digital Library of India hosted by the Internet Archive. The scan's record marks it as copyright protected, so the record cites the printed edition only, not the scan, and reproduces no text beyond short phrases. Locators were found by the AI agent that drafted this entry (Claude) in the scan's OCR text. Each definition below was then compared with the rendered page image, and each page number was read from the page header. At that date no person had checked them. *Follow-up 2026-12-18:* the maintainer personally verified them (see [disposition](#maintainer-locator-verification-and-p2-disposition-2026-12-18)).

| Locator | Page | What it states (paraphrase) | Bears on |
| --- | --- | --- | --- |
| Ch. I, §3 | 3 | An isomorphism between partly ordered sets is a one-one correspondence $\theta$ with $x \ge y \Rightarrow \theta(x) \ge \theta(y)$ and $\theta(x) \ge \theta(y) \Rightarrow x \ge y$. | D5 (order isomorphism), P5 |
| Ch. I, §7, definition | 7 | Cardinal product $XY$: couples $(x, y)$ with $(x, y) \ge (x_1, y_1)$ when $x \ge x_1$ in $X$ and $y \ge y_1$ in $Y$. | D5 (product order), P5 |
| Ch. I, §7, (6) | 8 | Cardinal power $Y^X$: isotone functions $X \to Y$, ordered pointwise. Identity (6), proof omitted: $X^{Y+Z}$ is isomorphic to $X^Y X^Z$. | P5 (coordinatewise), as a related statement |
| Ch. I, §8, definition | 9 | Ordinal product $X \circ Y$: $(x, y) \le (x_1, y_1)$ when $x < x_1$, or $x = x_1$ and $y \le y_1$. Ordinal power ${}^X Y$: $f \le g$ when for every $x$ with $f(x) > g(x)$ there is $x_1 < x$ with $f(x_1) < g(x_1)$. | D5 (lexicographic orders), P5 |
| Ch. XV, §2 | 239 | The direct union of vector lattices is a vector lattice (proof left to the reader), so $R^d$ (all real sequences) is one. The set $(l^p)$ of sequences with $\sum_{k=1}^{\infty} \lvert x_k \rvert^p$ finite is a sublattice, and hence a vector lattice; this is stated, not proved. | D5, P5 (coordinatewise order on $\ell^2$) |

**Deviations from this record's definitions, to be handled in the P5 work (#18), not assumed away:**

- Birkhoff indexes sequences from $1$; D1 indexes from $0$. The orders match under the shift $n \mapsto n + 1$, which preserves the natural order of the index set.
- The ordinal power over the naturals gives D5's lexicographic order on $\mathbb{R}^{\mathbb{N}}$. That reading takes the exponent to be $\mathbb{N}$ in its natural order and the base to be $\mathbb{R}$; the source states the definition for arbitrary partly ordered sets. D5 restricts the order to $\ell^2$. The source does not discuss $\ell^2$ with this order.
- The orders on $(l^p)$ in Ch. XV are the ones inherited from $R^d$, which is the coordinatewise order of D5. The source states the sublattice property without proof.
- Identity (6) on p. 8 gives *some* isomorphism $X^{Y+Z} \cong X^Y X^Z$, without proof and without naming the map. Taking $X = \mathbb{R}$ and $Y$, $Z$ the even and odd indices as unordered sets suggests that restriction to the even and odd indices is such an isomorphism for the coordinatewise orders on $\mathbb{R}^{\mathbb{N}}$. That map, and its restriction to $\ell^2$, is $u$ only after P1 and P3; the source states neither.
- **Source discrepancy, not used:** the generalized *lexicographic product* on p. 9 is printed with $f(x_1) > g(x_1)$ in its condition (checked against the page image). Read literally over a well-ordered index set, that makes $f \le g$ equivalent to $f(x) \le g(x)$ for every $x$, which is the coordinatewise order, not a lexicographic one. It differs from the ordinal power on the same page, which has $f(x_1) < g(x_1)$. Whether this is a misprint is not established, so the record cites the ordinal power and the ordinal product only.
- Ch. I, §8, (9) relates an ordinal power over an ordinal sum of exponents to an ordinal product. The even/odd split of $\mathbb{N}$ is not an ordinal sum (evens and odds interleave), so (9) does not apply to $u$. This is recorded as a near miss, not as a source.

### Source-locator verification preparation (issue #21, 2026-12-18)

At the maintainer's request, OpenAI ChatGPT (AI) performed a bounded follow-up on the two already-cited books. This is preparation for the maintainer's personal locator check, not a reopening of P7 (#16), a new literature search, or an independent mathematical review. The earlier source tables and search history are retained.

**Access and edition boundary.** The available indexed text of Dieudonné's 1960 Academic Press edition has a copyright page listing printings through the sixth (1964); it is not the fourth printing (1963) cited above. The indexed text of Birkhoff identifies the revised 1948 AMS edition. Rendered page images could not be inspected in this follow-up; the corroboration is text-level only and cannot certify pagination, mathematical typography or printing differences. Neither scan is redistributed or linked here. The printed editions and page numbers in the existing tables remain authoritative for the requested personal check.

| Source | Existing printed-page locators to check | AI follow-up in available indexed text | Maintainer verification |
| --- | --- | --- | --- |
| Dieudonné | (5.3.4), (5.3.5), p. 95 | Bounded finite sums of norms; subfamilies | Pending |
| Dieudonné | (5.3.6), p. 96 | Infinite partition theorem; finite-partition remark immediately afterward (see below) | Pending |
| Dieudonné | §5.4, pp. 98–99; (5.6.1) and following example, p. 102 | Product norm and injections; norm equivalence and the three-norm example | Pending |
| Dieudonné | §6.2, p. 114; §6.4, including (6.4.2), pp. 117–120 | Isomorphism of prehilbert spaces; Hilbert sums and orthogonal closed subspaces | Pending |
| Dieudonné | §6.5, p. 120; (6.6.2), p. 124 | Sequence-space definition and separable-space result (qualifications below) | Pending |
| Dieudonné | §8.1 before (8.1.1), p. 143; (8.1.2), (8.1.3), p. 144; §8.12, pp. 174–178 | Tangency, constant and continuous linear maps, successive differentiability | Pending |
| Birkhoff | Ch. I, §3, p. 3 | Order isomorphism | Pending |
| Birkhoff | Ch. I, §7, p. 7; (6), p. 8 | Cardinal product, pointwise order and cardinal-power identity | Pending |
| Birkhoff | Ch. I, §8, p. 9 | Ordinal product and power; (9) and the separately recorded generalized lexicographic-product discrepancy | Pending |
| Birkhoff | Ch. XV, §2, p. 239 | Coordinatewise vector lattices and the sequence sublattice | Pending |

**Qualifications identified for the personal check:**

- Immediately after (5.3.6), the later printing also discusses a finite partition and the converse for absolute summability. The theorem itself is still stated for an infinite sequence of nonempty sets, as the P2 source note records. The following remark may supply a closer general source for P2: apply finite-partition additivity to the nonnegative real family $|x_n|^2$ on even and odd indices. Its converse is relevant to the summability step of P3, but does not by itself state the inverse maps or identities. Confirm the remark in the fourth printing (including whether it continues onto the next page), and then assess its specialization against the original P7 acceptance rule. Until that check and a recorded maintainer disposition, this is an additional source lead, not a change to P2 or P3's classifications or proofs.
- The earlier §6.5 paraphrase gives the real inner-product formula while also mentioning complex spaces. A complex inner product requires conjugation of one argument; the indexed text includes a conjugation, but verify its placement against the printed formula. D2 and all RCDS-005 results are real, so their formula is unchanged.
- For (6.6.2), the identification with the full infinite-dimensional $\ell^2$ (or with a dense subspace of it in the prehilbert case) requires infinite dimension as well as separability; finite-dimensional spaces are not isomorphic to that $\ell^2$. Check the contextual dimension assumptions in §6.6. This is a P7 lead, not a premise of any RCDS-005 argument.
- For Birkhoff p. 9, verify the inequalities in the ordinal-power definition separately from those in the generalized lexicographic-product definition. Text-level corroboration is not a substitute for the printed symbols. The latter remains an unused discrepancy, not an asserted correction to Birkhoff.

**Outstanding personal verification.** The maintainer should identify each copy by its title and copyright/printing pages, compare all of the existing evidence-table entries and the above qualifications against the printed pages, and record verified, discrepant or inaccessible locators in #21, with any correction or edition change explicitly identified. If the finite-partition remark is confirmed, record the classification decision separately under the P7 acceptance rule rather than silently changing a historical result. A personal locator check establishes source traceability only; independent human mathematical review of D1–D8 and P1–P7 remains outstanding. Issue #21 stays open. No argument, result, classification, obligation status, scope or freeze policy changes in this entry.

### Maintainer locator verification and P2 disposition (2026-12-18)

The preparation entry above preserves its pending state at the time of PR #170. On 2026-12-18 Christopher D. Cavell reported personal verification of all 17 existing evidence-table locators ([issue #21 comment](https://github.com/cdcavell/RCDS/issues/21#issuecomment-7852249710)), explicitly confirmed the supplementary finite-partition remark on printed p. 96 of the fourth printing (1963), and approved P2's provisional reclassification. This is maintainer self-review of source traceability, not an independent mathematical review. The AI's text-level corroboration was of a later printing; the maintainer's confirmation supplies the exact-printing check. No further assertion about the unused source discrepancies or additional qualifications is inferred.

| Supplementary locator (confirmed in cited printing) | Page | Paraphrase | Bears on |
| --- | --- | --- | --- |
| [@dieudonne1960foundations], remark immediately following (5.3.6) | 96 | The associativity result also holds for a finite partition; for such a partition absolute summability of each family implies that of the whole. | P2 (positive D3 norm preservation); P3(a) background only |

**Specialization under the original P7 acceptance rule.** Let $x\in\ell^2$ in D2 and take the Banach space $\mathbb R$ with the absolutely summable family $a_n=|x_n|^2$, indexed by D1. The two nonempty, disjoint sets $\{2k:k\in\mathbb N\}$ and $\{2k+1:k\in\mathbb N\}$ partition $\mathbb N$. The finite-partition remark therefore gives
$
\sum_{n=0}^{\infty}|x_n|^2=\sum_{k=0}^{\infty}|x_{2k}|^2+\sum_{k=0}^{\infty}|x_{2k+1}|^2.
$
By P1 and D3–D4 this is $\|x\|^2=\|u(x)\|^2$; nonnegative square roots give P2. The general result specializes to the stated norm equality without needing to name $u$ in the source. This supplements, rather than replaces, the original self-contained partial-sum argument. The finite-partition converse supports P3(a) but does not by itself establish both inverse identities; P3's classification is not changed.

**Decision.** The positive P2 statement for the Hilbert direct-sum norm is now a *reproduction (provisional)* of the finite-partition remark. The original 2026-12-13 *proved, source not located* classification is superseded for P2 only, and the prior bounded-search outcome is preserved. The inner-product and linearity observations are unchanged supporting calculations, not additional reclassified obligations. The counterexamples for the max and sum norms, other claim classes, scope, mathematical arguments and obligation statuses are unchanged. The maintainer approved this bounded freeze exception; no broad search is reopened. Issue #21 remains open pending independent human mathematical review. No originality or independent validation is claimed. Drafted with OpenAI ChatGPT assistance.

### Not located in a checked source

- **Order structure (P5), superseded 2026-12-13:** the entry made on 2026-12-12 read: no checked source covers the coordinatewise or product order on $\ell^2$, Banach-lattice structure on sequence spaces, or order isomorphisms between them; Dieudonné has no chapter on ordered spaces; Schaefer, *Banach Lattices and Positive Operators* (Springer, 1974), Luxemburg and Zaanen, *Riesz Spaces* (North-Holland, 1971), and Lindenstrauss and Tzafriri, *Classical Banach Spaces* (Springer, 1973 and 1977) were lending-restricted and not read; Aliprantis and Burkinshaw, *Positive Operators*, was not found. Order definitions and the coordinatewise vector-lattice statement are now located in Birkhoff (above); whether $u$ preserves either order is still not located (see the [final search pass](#final-search-pass-2026-12-13)).
- **Reindexing results (P2, P3; historical outcome, P2 superseded 2026-12-18):** no checked source states a reindexing, index-bijection or disjoint-union Hilbert-sum result that specializes to $u$ and $J$ (see the [final search pass](#final-search-pass-2026-12-13)).
- **The even/odd splitting itself (historical lookup):** no checked source names this particular map. The checked sources supply general results ((5.3.5), (5.3.6), (6.4.2)) from which its properties may follow; that application is proof work (#17, #18), not a citation.
- Other Hilbert-space texts found but lending-restricted and not read: Halmos, *Introduction to Hilbert Space and the Theory of Spectral Multiplicity* (Chelsea, 1957); Conway, *A Course in Functional Analysis* (Springer; the catalogue record gives 2010, edition not shown).

### Final search pass (2026-12-13)

This bounded pass was proposed in review on issue #16 (comments 7663022824 and 7663029109). It was run by the AI agent that drafted this record (Claude), and its stopping point is fixed below.

- **Acceptance rule:** a checked general result counts for P2, P3 or P5 if the record verifies that its hypotheses specialize to $u$ and $J$. It need not name the even/odd map.
- **Scope for P2 and P3:** coordinate permutations or unitaries on $\ell^2$, maps induced by index-set bijections, and Hilbert sums over disjoint unions.
- **Scope for P5:** coordinatewise or product orders, and lexicographic orders, reported separately.
- **Catalogue searched:** the Internet Archive catalogue (advanced search), by title and author. Queries covered lattice theory (Birkhoff); functional analysis (Riesz and Sz.-Nagy; Hille); *Théorie des opérations linéaires* (Banach); introductions to Hilbert space (Halmos; Berberian); linear operators (Dunford and Schwartz); partially ordered spaces; Riesz spaces; vector lattices; topological vector spaces (Schaefer); and openly readable items of the Digital Library of India with "Hilbert", "lattice", "functional analysis", "Banach" or "ordered" in the title.
- **Texts read:** Dieudonné (above, re-checked for $\ell^2$ over an arbitrary index set and for index-bijection results) and Birkhoff (above). Hille, *Functional Analysis and Semi-Groups* (AMS, 1948) was searched by keyword in its OCR text, not read in full. The keywords were permutation, isometric, unitary, direct sum, partially ordered and lattice. That search found no statement about reindexing $\ell^2$ or about ordered sequence spaces, so Hille is not cited.
- **Access limits:**
  - These items were lending-restricted and not read: Halmos (1951, 1957), Berberian (1961), Riesz and Sz.-Nagy (1955), Dunford and Schwartz (1958, 1963, 1988), Schaefer (1966), Vulikh, *Introduction to the Theory of Partially Ordered Spaces* (1967), Wong and Ng, *Partially Ordered Topological Vector Spaces* (1973), and Birkhoff's 1940 first edition and 1967 third edition.
  - The Digital Library of India copy of Banach (1932) checked had unusable OCR, and no page images were read. Another copy is on a host this environment does not reach.
  - An unpublished thesis (Kaushal, IIT Kanpur, 1992) defines coordinatewise orderings on generalized sequence spaces but is not a primary source, and is not cited.
- **Stopping point:** the sources listed in this subsection. No further search is planned under #16 unless the maintainer reopens it.

**Outcome:**

- **P2 and P3 (historical 2026-12-13 outcome; P2 superseded by the [2026-12-18 disposition](#maintainer-locator-verification-and-p2-disposition-2026-12-18)):** not located in the checked sources. No checked source states a reindexing or index-bijection result for $\ell^2$, or a Hilbert sum over a disjoint union, that specializes to $u$ and $J$. Dieudonné (6.4.2) still needs a reindexing step that the source does not state (see the deviations above). No novelty is inferred from this absence. By maintainer decision (2026-12-13), P2 and P3 are therefore classified *proved, source not located* (see [results](#results)).
- **P5, coordinatewise order:** definitions located ([@birkhoff1948lattice, Ch. I, §3, p. 3; §7, p. 7]), and $\ell^2$ with the coordinatewise order is stated to be a vector lattice (Ch. XV, §2, p. 239). A related isomorphism statement is located without proof ((6), p. 8). Its specialization to $u$ is not in the source and is proof work for #18.
- **P5, lexicographic order:** definitions located ([@birkhoff1948lattice, Ch. I, §8, p. 9]: ordinal power and ordinal product). No checked source states whether $u$ preserves or reflects these orders. Identity (9) on p. 9 does not apply because the even/odd split is not an ordinal sum.

### Status by obligation

| ID | Located in a checked source? | Note |
| --- | --- | --- |
| P1 | Ingredients located: (5.3.5); also via (6.4.2) | Applied in [Results, P1](#p1-square-summability) (#17). |
| P2 | Finite-partition remark after (5.3.6), p. 96, confirmed 2026-12-18; **superseded:** ingredients located: (5.3.6), §6.2, (6.4.2); statement not located (final pass 2026-12-13) | The confirmed remark specializes to P2 (see [disposition](#maintainer-locator-verification-and-p2-disposition-2026-12-18)); the original lookup had not located a general reindexing result. A self-contained argument is in [Results, P2](#p2-norm-preservation) (#17); neither (5.3.6) nor (6.4.2) applies word for word. |
| P3 | Not located (final pass 2026-12-13) | No checked source states the inverse identities for this map, or a general reindexing result that specializes to it; (6.4.2) gives the structural context only. Issue #16 asks, for each of P1 to P5, whether it is already known with a source, and an *established result* needs a primary reference ([claim classification](../research-methodology.md#claim-classification)). Without one, P3 can still be proved (#17), but not classified as an established result. |
| P4 | Fact (a): equivalence of the three product norms stated, not proved, after (5.6.1), with its proof assigned to #18; the §8.1 remark (p. 143) states that tangency is unchanged under equivalent norms. Fact (b): (8.1.3) gives the derivative of a continuous linear map; (8.1.2) and §8.12 support the higher-derivative argument | Applies once $u$ and $J$ are shown continuous linear (P1, P2, P3) and the deviations above are settled; left to #18. *Resolved (2026-12-13, after the Microsoft Copilot review on #21): both facts are proved in [Results, P4](#p4-smoothness).* |
| P5 | Definitions located [@birkhoff1948lattice, pp. 3, 7, 9]; coordinatewise vector-lattice structure of $\ell^2$ stated (p. 239); related isomorphism identity without proof ((6), p. 8); the statement for $u$ not located (final pass 2026-12-13) | Coordinatewise and lexicographic cases reported separately in the [final search pass](#final-search-pass-2026-12-13). Specialization to $u$ is proof work for #18. *Resolved (2026-12-13, after the Microsoft Copilot review on #21): done in [Results, P5](#p5-order).* |

### Superseded entry

The entry below was recorded before the source was checked. It is kept for the record and superseded by the checked entry above.

> Selected, not yet checked: [@dieudonne1960foundations]. Chosen by the maintainer on 2026-12-12 as the single source for the two facts the P4 norm question needs: (a) whether the product norms named in D3 are equivalent, and (b) whether a bounded linear map between normed spaces is Fréchet differentiable with derivative equal to itself. Its bibliographic details (Academic Press, New York, 1960) were checked against a contemporary review. The book's chapter on differential calculus (Chapter VIII) is expected to cover (b); where (a) is treated has not been located. No statement in this record relies on it until exact locators are checked against a copy. If it does not supply them, another source will be chosen and this entry kept as a failed lookup.
>
> *Outcome (2026-12-12): checked. Fact (b) is in Chapter VIII as expected. Fact (a) is in Chapter V (example after (5.6.1), p. 102), not Chapter VIII.*
>
> *Correction (2026-12-13): the "contemporary review" named above is the review by Lynn H. Loomis [@loomis1962dieudonne, pp. 77–78], whose heading gives "Academic Press Inc., New York, 1960, xiv + 361 pages". The entry did not identify or cite it at the time. The details were also checked against the title page and copyright page of the fourth printing (1963), which give Academic Press, New York and London, copyright 1960, with printings in 1960, 1961, 1962 and 1963. Both checks were made by the AI agent that drafted this note (Claude): the review from its Cambridge Core page and PDF, the printing from the scan's OCR text. No person has made either check yet.*

## Proof obligations

The validation targets from the register, listed separately. Each will be proved, refuted or shown to be already known with a source locator. Each is read against all of the [definitions](#definitions-and-assumptions) it uses:

- P1: D1, D2, D4.
- P2: D1, D2, D3, D4; read once P1 holds.
- P3: D1, D2, D4.
- P4: D1, D2, D3, D4, D6; read once P1 holds, and for $J$ once P3 holds.
- P5: D1, D2, D4, D5; read once P1 and P3 hold; for both the coordinatewise and the lexicographic pair of orders.
- P6: D1, D2, D7.

P7 (prior art) concerns P1 to P5 and so uses their definitions.

| ID | Statement to examine | Status | Evidence |
| --- | --- | --- | --- |
| P1 | Square summability: both components of $u(x)$ lie in $\ell^2$ for every $x$ in $\ell^2$. | Argument drafted; AI-assisted review found no gap; not checked by a person | [Results, P1](#p1-square-summability); provisional classification: reproduction of (5.3.5), independent check pending; [finite illustration](#finite-sanity-checks-issue-20) |
| P2 | Norm preservation: $u$ preserves the norm under the chosen product norm. | Argument drafted; AI-assisted review found no gap; not checked by a person | [Results, P2](#p2-norm-preservation), for the D3 norm; fails for the other two norms named in D3 ([counterexamples](#counterexamples-and-failed-approaches)); classification: reproduction (provisional; finite-partition remark after (5.3.6), p. 96; independent check pending); **superseded 2026-12-18:** proved, source not located (no originality inferred); [finite illustration](#finite-sanity-checks-issue-20) |
| P3 | Inverse identities: the interleaving map is a two-sided inverse of $u$. | Argument drafted; AI-assisted review found no gap; not checked by a person | [Results, P3](#p3-inverse-identities), both compositions checked separately; classification: proved, source not located (no originality inferred); [finite illustration](#finite-sanity-checks-issue-20) |
| P4 | Smoothness of $u$ and of its inverse under the chosen notion of smoothness. | Argument drafted; AI-assisted review found no gap (Grok and Microsoft Copilot on #21, 2026-12-13); not checked by a person. **Superseded 2026-12-13:** this entry read “Argument drafted; not reviewed”. | [Results, P4](#p4-smoothness): $u$ and $J$ are bounded linear and $C^\infty$ for the D3 norm; the same smoothness result holds for the other two equivalent product norms; provisional classification: reproduction, independent check pending |
| P5 | Order preservation in both directions under the chosen orders, and how the result depends on that choice. | Argument and counterexample drafted; AI-assisted review found no gap (Grok and Microsoft Copilot on #21, 2026-12-13); not checked by a person. **Superseded 2026-12-13:** this entry read “Argument and counterexample drafted; not reviewed”. | [Results, P5](#p5-order): order isomorphism for the coordinatewise/product orders (proved, source not located; no originality inferred); neither order preserving nor order reflecting for the lexicographic orders (counterexample); [finite illustration and counterexample search](#finite-sanity-checks-issue-20) |
| P6 | Observation: how finite coordinate projections compare with the identity observation and with the full family of coordinate projections. | Argument and counterexamples drafted; AI-assisted review found no gap (Grok and Microsoft Copilot on #21, 2026-12-13); not checked by a person. **Superseded 2026-12-13:** this entry read “Argument and counterexamples drafted; not reviewed”. | [Results, P6](#p6-observation-comparison): $\pi_n$ is strictly coarser than $\mathrm{id}$ and $P$ for every finite $n$; $\mathrm{id}$ and $P$ are mutually recoverable; no finite coordinate subfamily recovers either, while the full family and all finite prefixes jointly do; positive factorizations classified *derived from local definitions*, failures classified *counterexamples*; [finite illustration and boundary](#finite-sanity-checks-issue-20) |
| P7 | Prior art: whether the construction, or each of P1 to P5, is already established in the literature. | Completed 2026-12-13 (bounded search; stopping point recorded) | [Prior literature](#prior-literature): ingredients for P1, P2 and P4 and definitions for P5 located in checked sources; the statements of P2, P3 and P5 for $u$ not located in the [final search pass](#final-search-pass-2026-12-13); the map itself not named in a checked source; *follow-up 2026-12-18:* the verified finite-partition remark specializes to P2, which is now a provisional reproduction; the historical stopping point is unchanged |

## Computational artifacts

### Finite sanity checks (issue #20)

**Superseded for reproduction 2026-12-13:** the checks were ported to C# under issue #46 and the Python script was removed from the working tree; see the [C# port](#finite-sanity-checks-c-port-issue-46) below for current run instructions. This entry is kept unchanged as the record of the original run, except that the artifact link now points to the source pinned at the commit that was run.

**Artifact and classification.** [`RCDS-005-finite-checks.py`](https://github.com/cdcavell/RCDS/blob/66354de3156adbc3e234f148f45c4a11f00b33f0/docs/investigations/RCDS-005-finite-checks.py) (source at commit `66354de3156adbc3e234f148f45c4a11f00b33f0`) is a self-contained standard-library Python artifact. Classification: ***computational finding***. It exhaustively checks the fixed finite inputs below and exits unsuccessfully if an expected identity, order relation, collision or counterexample is absent. It illustrates P2, P3, P5 and P6; its P1 slicing-shape check is mathematically trivial and is retained only to show how D8 divides each finite dimension. It does not discharge, verify or change the status of an infinite-dimensional obligation.

**Environment, runner and command.** OpenAI Codex, not the maintainer, ran the corrected artifact at commit `66354de3156adbc3e234f148f45c4a11f00b33f0` on Windows 11 (`10.0.26300`) with CPython 3.13.17 from PowerShell 7.7.0. No third-party Python package is used. From the repository root, the exact command was:

```powershell
python docs/investigations/RCDS-005-finite-checks.py
```

The artifact is not run by an automated workflow. Under the infrastructure freeze, this PR does not add one; the output below is a one-time result pinned to the stated artifact commit. A later artifact change requires a manual rerun and a new record entry before its output can be treated as current.

**Inputs and arithmetic.** The JSON field `dimension_range_inclusive: [0, 6]` means every integer dimension from 0 through 6. For each of those dimensions, the input set is the exhaustive Cartesian power $\{-1,0,1\}^N$; no random input or seed is used. The artifact uses D8's matched finite map

$$
u_N\colon\mathbb R^N\longrightarrow
\mathbb R^{\lceil N/2\rceil}\times\mathbb R^{\lfloor N/2\rfloor},
$$

not a dimensionally false map from $\mathbb R^N$ to $\mathbb R^N\times\mathbb R^N$. All values and norm squares are integers, so the norm-squared identity and all coordinate, order, round-trip and observation comparisons use exact equality. No floating-point tolerance is used.

**Outputs by obligation.** The command returned `status: passed` and printed the following complete result counts and witnesses:

- **P1:** 1,093 finite vectors had the slicing shapes $\lceil N/2\rceil$ and $\lfloor N/2\rfloor$. This is a trivial check of Python slicing and D8's finite dimensions, not a meaningful counterexample search and not an illustration of square summability for an infinite sequence.
- **P2:** the D3 Euclidean direct-sum norm-squared identity held by exact integer equality in all 1,093 vector cases; the maximum exact difference was `0`, and no finite counterexample was found.
- **P3:** 1,093 domain round trips $J_N(u_N(x))=x$ and all 1,093 matched product round trips $u_N(J_N(y,z))=(y,z)$ passed exactly; no finite counterexample was found.
- **P5, coordinatewise/product orders:** the preservation-and-reflection equivalence held for all 597,871 ordered input pairs; no finite counterexample was found.
- **P5, lexicographic orders:** the exhaustive search found both failures already proved in the record. For preservation, $x=(-1,-1,0)<_{\mathrm{lex}}x'=(-1,0,-1)$, but $u_3(x)=((-1,0),(-1))>_{\mathrm{lex}}((-1,-1),(0))=u_3(x')$. Reversing the pair witnesses failure of reflection.
- **P6:** all 21 proper-prefix cases and all 120 proper coordinate-subfamily cases had an explicit collision between $0$ and a unit vector at an omitted coordinate. The full $N$-coordinate family was injective in each of the seven tested dimensions, $0\le N\le6$.

**Finite/infinite boundary.** The P6 full-family output is deliberately different from the infinite statement: in $\mathbb R^N$, the finite family of all $N$ coordinates recovers the vector. It does not exhibit any fixed finite family that recovers an element of $\ell^2$. More generally, passing the bounded exhaustive checks supplies no evidence beyond the stated finite input sets and cannot prove the arguments under [Results](#results).

### Finite sanity checks, C# port (issue #46)

**Artifact and classification.** The checks of the [issue #20 entry](#finite-sanity-checks-issue-20) were ported to C# under issue #46, as the [implementation-language policy](../../AGENTS.md#implementation-language) requires for RCDS computation. Classification: ***computational finding***, unchanged. The port adds no check and removes none, and it does not discharge, verify or change the status of an infinite-dimensional obligation.

- [`src/RCDS.Core/Rcds005/`](../../src/RCDS.Core/Rcds005/): the finite maps and orders (`FiniteVectors.cs`: enumeration, even/odd split $u_N$, interleaving $J_N$, squared norms, coordinatewise and lexicographic orders on both spaces, coordinate restrictions, unit vectors, coordinate subsets) and the checks and report (`FiniteChecks.cs`, `FiniteChecksReport.cs`, `OrderWitness.cs`). `RCDS.Core` has no package dependencies.
- [`src/RCDS.Rcds005.FiniteChecks/`](../../src/RCDS.Rcds005.FiniteChecks/): a console runner that prints the JSON report and exits with code 1 if a required identity, equivalence, collision or expected counterexample is missing.
- [`tests/RCDS.Core.Tests/Rcds005/`](../../tests/RCDS.Core.Tests/Rcds005/): unit tests named by obligation, regression tests that assert the issue #20 counts and witnesses, a determinism test, and a test that compares the parsed C# report with the Python reference output described below.

No Python, external process or other language runtime is invoked by the C# code.

**Inputs and arithmetic.** As in the issue #20 entry: every vector of $\{-1,0,1\}^N$ for each $N$ from 0 through 6, including the empty vector at $N=0$, enumerated exhaustively in the same deterministic order (last coordinate varying fastest), with the D8 component lengths $\lceil N/2\rceil$ and $\lfloor N/2\rfloor$. No random input or seed is used. Arithmetic is exact `int` integer arithmetic; the squared norm uses checked arithmetic, so an overflow would fail the run rather than wrap. No floating-point value or tolerance is used.

**Run instructions.** From the repository root, with the .NET SDK pinned in `global.json`:

```shell
dotnet run --project src/RCDS.Rcds005.FiniteChecks --configuration Release
```

The command prints the report to standard output. The checks also run as part of `dotnet test --solution ./RCDS.slnx`, so the existing build-and-test workflow runs them on every pull request; no workflow was added.

**Environment and runner.** Claude (Anthropic AI, Claude Code), not the maintainer, ran the port on 2026-12-13 in a cloud Linux container: Ubuntu 24.04.5 LTS, x86_64, .NET SDK 10.0.404, runtime Microsoft.NETCore.App 10.0.15. Source: branch commit `ccce3867e3424b757b01cd7e2403cb1846036659` of the pull request that adds this entry (merged by squash, so the commit on `main` has a different hash). Commands, from the repository root:

```shell
dotnet restore ./RCDS.slnx --locked-mode
dotnet build ./RCDS.slnx --configuration Release --no-restore -warnaserror
dotnet test --solution ./RCDS.slnx --configuration Release --no-build
dotnet run --project src/RCDS.Rcds005.FiniteChecks --configuration Release --no-build
```

The build had no warnings or errors and all tests passed. The runner exited with code 0 and printed `status: passed`.

**Outputs by obligation.** Identical to the issue #20 entry:

- **P1:** 1,093 vectors with the D8 component lengths (trivial shape check).
- **P2:** 1,093 exact squared-norm identities; maximum difference `0`; no counterexample.
- **P3:** 1,093 domain round trips $J_N(u_N(x))=x$ and 1,093 matched product round trips $u_N(J_N(y,z))=(y,z)$; no counterexample.
- **P5, coordinatewise/product orders:** preservation and reflection agree for all 597,871 ordered pairs; no counterexample.
- **P5, lexicographic orders:** the first preservation failure found is $x=(-1,-1,0)$, $x'=(-1,0,-1)$, with splits $((-1,0),(-1))$ and $((-1,-1),(0))$; the first reflection failure is the reversed pair.
- **P6:** collisions between $0$ and an omitted-coordinate unit vector for all 21 proper prefixes and all 120 proper coordinate subfamilies; the full $N$-coordinate family was injective in all seven dimensions $0\le N\le6$.

**Comparison with the Python artifact.** The reference output was captured from the Python source at commit `66354de3156adbc3e234f148f45c4a11f00b33f0` (SHA-256 `cae77f5da0f2ef3deb3b1de85012cb63f177e0a7a46de464fc61f322a36846d5`), extracted with `git show` into an otherwise empty directory and run in isolated mode, `python3 -I finite-checks.py`, with CPython 3.13.18 in the same container. It exited with code 0. The reference output is kept as the test fixture [`rcds-005-finite-checks.python-66354de.json`](../../tests/RCDS.Core.Tests/Rcds005/rcds-005-finite-checks.python-66354de.json).

- Parsed comparison of the complete output, ignoring formatting and key order: equal (checked by the `Json_EqualsPythonReferenceOutput_IgnoringFormattingAndKeyOrder` test and separately by Python's `json` module).
- Byte comparison: the C# output is byte-identical to the Python output; both have SHA-256 `54c65fe87a6bf1766edd54136f49ace0fea67afc3a3af5d67c65f32c785ffecf`. Byte identity is not required by issue #46 and is not asserted by a test.
- Determinism: two further C# runs gave the same bytes. One of them ran with `python` and `python3` replaced on `PATH` by a program that always fails, and still exited with code 0.
- As a check that the comparison test can fail, one count in the built copy of the fixture was changed by one (597,871 to 597,870); the comparison test then failed and the other tests passed. The fixture was restored afterwards.

No discrepancy between the C# and Python results was found, so no expected value was changed. The comparison establishes agreement between two implementations on the stated finite inputs only; it is not an independent check of the mathematics and adds nothing to the [Results](#results) or to the review in issue #21.

### Targeted finite tests (issue #72)

**Artifact and classification.** Issue #72 added focused unit tests beside the C# port, in [`tests/RCDS.Core.Tests/Rcds005/`](../../tests/RCDS.Core.Tests/Rcds005/): `SplitInterleaveBoundaryTests.cs`, `NormChoiceTests.cs`, `OrderBoundaryTests.cs` and `ObservationBoundaryTests.cs`, with small helper-contract checks (argument validation, combination counts, iterator output independence, witness copying) in `FiniteVectorsContractTests.cs`. Classification: ***computational finding***, unchanged. No production code, definition, result, claim classification or obligation status changed, and the finite-check report above is unaffected.

**What the tests check.** Each class states that its checks are finite and prove no infinite-dimensional claim. On finite integer vectors they check:

- split shapes and final-coordinate placement for $0\le N\le7$, signed unit vectors, the empty and zero vectors, and mixed-sign vectors against expected components written out independently of the split, including a restriction-based coordinate oracle;
- both matched product shapes round-tripping through $J_N$ and $u_N$, and every component-length pair up to 4 being accepted exactly when the shapes match, with no padding;
- the exact squared-norm and inner-product decompositions (including a negative inner product), finite additivity and scalar multiplication by $0$, $-1$ and $2$, and the `NormSquared` checked-arithmetic boundaries;
- the P2 witness $x=(1,1)$, a finite truncation of the record's $(1,1,0,\dots)$, with squared source norm $2$, squared max product norm $1$ and squared sum product norm $4$; and $(1,0)$ as a non-witness, since a zero component makes all three agree;
- coordinatewise preservation and reflection separately (explicit cases and exhaustively for $N\le4$), incomparable pairs, the direct lexicographic reflection witness $(-1,0,-1)$, $(-1,-1,0)$, and which split component decides the first-factor-first lexicographic order;
- reflexivity, antisymmetry and lexicographic totality for $N\le4$, transitivity for $N\le3$, and non-totality of the coordinatewise orders from $N=2$, for all four implemented relations;
- coordinate restrictions: full, permuted and repeated index lists, composition, the empty observation, and a collision between two distinct nonzero vectors that the full observation separates.

**Audit pair.** A pair proposed during an earlier audit of the issue, $x=(2,0,0,\dots)$ and $y=(1,5,0,\dots)$, is not a lexicographic counterexample under D5's first-factor-first product order: for truncations of length 2 to 4 the source and product orders agree in both orientations. A test records it as an agreement case.

**Environment and runner.** Claude (Anthropic AI, Claude Code), not the maintainer, wrote and ran the tests on 2026-12-14 in a cloud Linux container: Ubuntu 24.04.5 LTS, x86_64, .NET SDK 10.0.404, runtime Microsoft.NETCore.App 10.0.15. `dotnet build ./RCDS.slnx --configuration Release -warnaserror` had no warnings or errors; `dotnet test --solution ./RCDS.slnx --configuration Release --no-build` passed all tests, 153 of them in `RCDS.Core.Tests` (26 before this change). The first run had two failures in one new test, which expected `IndexOutOfRangeException` for an out-of-range `Restrict` index on an `int[]`; read through `IReadOnlyList<int>`, an array throws `ArgumentOutOfRangeException` instead. That expectation was the test author's error, not a mathematical discrepancy, and the test was corrected. No other expected value was changed.

These tests check the implementation on the stated finite inputs only. They add nothing to the [Results](#results), discharge no obligation and are not part of the review in issue #21.

### Equal-factor generic property checks (issue #74)

**Artifact and classification.** [`EvenOddUnfolding.cs`](../../src/RCDS.Core/Unfolding/EvenOddUnfolding.cs) implements the even-dimensional specialization of D8 displayed above with .NET generic math. [`EvenOddUnfoldingPropertyTests.cs`](../../tests/RCDS.Core.Tests/Rcds005/EvenOddUnfoldingPropertyTests.cs) checks both inverse identities, squared-norm decomposition, coordinatewise-order preservation and reflection, and linearity. Classification: ***computational finding***. The implementation and tests do not change a result, claim classification, obligation status or the independent-review requirement in issue #21.

**Inputs and arithmetic.** The primary group uses exact, unbounded `System.Numerics.BigInteger` arithmetic. A `System.Random` loop with seed `740005` runs 1,000 cases, so each of the six listed properties receives 1,000 generated cases. Factor lengths range from 0 through 32 (source lengths 0 through 64); signed coordinates are sampled from $[-10^9,10^9]$, non-negative order increments from $[0,10^6]$, and linearity scalars from $[-4,4]$. Named tests separately cover the empty input, length 2, zeros, negative and mixed signs, magnitudes beyond `long.MaxValue`, rejected odd and mismatched lengths, and an incomparable pair. No property-testing package or other dependency was added.

The secondary group uses non-integer `double` coordinates drawn uniformly from $[-10^6,10^6)$ and integer scalars from $[-4,4]$. Split, interleave, coordinatewise comparisons (including a constructed ordered pair) and the tested linear combinations use exact assertions; this is sound because the operations only move values, and each side of a linearity check evaluates the same floating-point expression on the same operands. Only squared-norm decomposition uses a relative tolerance, $10^{-12}\max(1,\|x\|^2)$, because squaring rounds and the source and split calculations sum the rounded squares in different orders. The test also asserts that at least one generated case has unequal squared norms, so the tolerance is actually exercised. This tolerance is a test convention for the bounded generated inputs, not a general floating-point error theorem.

**Environment and commands.** OpenAI Codex, not the maintainer, wrote and ran the artifact on 2026-12-14 on Windows x64 with the .NET SDK `10.0.404` pinned by `global.json`. Validated source commit: `545256053205819507daf0eebb4238887ce49ee9` (the later documentation-only commit that records this hash necessarily has a different hash). From the repository root, the validated commands were:

```shell
dotnet build ./RCDS.slnx --configuration Release --no-restore -warnaserror
dotnet test --solution ./RCDS.slnx --configuration Release --no-build
dotnet format ./RCDS.slnx --verify-no-changes --no-restore
```

The build had no warnings or errors, formatting was clean, and all 618 tests passed, including 163 in `RCDS.Core.Tests`. The first build attempt after adding the tests found only the repository's private-constant naming convention; the first formatting check found only line-ending and style normalization. Those implementation-format issues were corrected before the validated commit. No mathematical expected value or production assertion was changed, and no discrepancy with D8 or the results was found.

**Verification (issue #74, PR #75).** Anthropic Claude, not the maintainer, re-ran the three commands above on 2026-12-15 on Linux x64 with .NET SDK `10.0.404` and reproduced the result at the validated commit (618 passed, no warnings, formatting clean). Two weaknesses were found and corrected in the tests; no production code, expected value or mathematical statement was changed:

- *The `double` contrast did not exercise its tolerance.* The original inputs were integers of magnitude at most $10^6$ with at most 64 coordinates, so every square is an integer at most $10^{12}$ and every partial sum is an integer at most $6.4\times10^{13}<2^{53}$; all of these are exact in `double`, so the source and split squared norms were always bitwise equal and the stated rounding justification did not apply. The inputs are now non-integer, as described above. In an independent probe with non-integer inputs, 602 of 1,000 cases had unequal squared norms.
- *Order reflection was rarely tested with a true premise.* Independent random pairs are almost always incomparable: at the original seed, only 40 of 1,000 random pairs were ordered, 35 of them empty. Each case now also builds an ordered pair in the product and checks that its interleaving is ordered, and builds a near-ordered pair (an ordered pair with one coordinate lowered below $x$) and checks that the order fails in both the source and the product. A mutation that ignored the last coordinate in `LessOrEqual` was caught by the original tests too, so this strengthens the checks rather than repairing a detected miss.

After the corrections, the same three commands passed on Linux x64: no warnings or errors, formatting clean, 618 tests passed (163 in `RCDS.Core.Tests`; the test count is unchanged because the new checks are inside the two random-case tests). This verification is AI review, not the independent human review required by issue #21.

**Limitations.** These are bounded, pseudorandom finite checks without automatic shrinking and are not exhaustive. The `BigInteger` group removes rounding and overflow for its integer inputs but does not test arbitrary real scalars or establish generic behavior for every `INumber<T>` implementation. The `double` group uses a deliberately bounded, exactly representable input range; its tolerance is not evidence for inputs of every magnitude. Passing either group proves no statement about infinite support, membership or convergence in $\ell^2$, boundedness, continuity, differentiability or physical significance. The tests add nothing to the [Results](#results), discharge no obligation and are not independent review.

## Results

The arguments below are for P1 to P6 (issues #17 to #19). P1 to P3 were drafted with AI assistance (Claude); P4 to P6 were drafted with AI assistance (OpenAI Codex). They **have not been reviewed by a person**. P1, P2 (D3 norm only, reclassified 2026-12-18) and P4 are provisional reproductions; P3 and the positive part of P5 carry *proved, source not located* (P7 is complete); the positive part of P6 is *derived from local definitions*; and the negative parts of P5 and P6 are counterexamples. None is put forward as new.

**Background used.** Two facts from real analysis are used without proof. They are standard background, not obligations.

- (B1) A series of non-negative real numbers converges if and only if its partial sums are bounded. Its sum is then the supremum of the partial sums, and so is at most any bound on them. This follows from the completeness of $\mathbb{R}$. Dieudonné states it for denumerable families in a Banach space, here $\mathbb{R}$, as (5.3.4) [@dieudonne1960foundations, p. 95].
- (B2) If a real sequence converges, every subsequence converges to the same limit; the limit of a sum of convergent sequences is the sum of the limits.

**Division by 2.** Every $n \in \mathbb{N}$ equals exactly one of $2k$ or $2k+1$ for exactly one $k \in \mathbb{N}$. The P1 to P3 arguments and the coordinatewise part of P5 use this, and nothing else about the index set. The lexicographic part of P5 also uses the natural order of $\mathbb{N}$ (D5). (**Superseded 2026-12-13:** the second sentence of this note read “All three arguments use this, and nothing else about the index set.”, written when only P1 to P3 had arguments.)

### P1. Square summability

**Statement.** For every $x \in \ell^2$, $E(x) \in \ell^2$ and $O(x) \in \ell^2$. Hence $u(x) \in \ell^2 \times \ell^2$, and $u$ can be read as a map $\ell^2 \to \ell^2 \times \ell^2$.

**Argument.** Let $x \in \ell^2$ and $K \in \mathbb{N}$. The terms $x_0^2, x_2^2, \dots, x_{2K}^2$ are among the terms $x_0^2, x_1^2, \dots, x_{2K}^2$, and the omitted terms are non-negative, so

$$
\sum_{k=0}^{K} E(x)_k^2 = \sum_{k=0}^{K} x_{2k}^2 \le \sum_{n=0}^{2K} x_n^2 \le \sum_{n=0}^{\infty} x_n^2 = \|x\|^2.
$$

The last inequality holds because the partial sums of a convergent series of non-negative terms are at most its sum (B1). The partial sums of $\sum_k E(x)_k^2$ are therefore bounded by $\|x\|^2$, so the series converges (B1) and $E(x) \in \ell^2$, with $\|E(x)\|^2 \le \|x\|^2$. The same argument with $x_{2k+1}^2$ and the bound $\sum_{n=0}^{2K+1} x_n^2$ gives $O(x) \in \ell^2$ and $\|O(x)\|^2 \le \|x\|^2$.

**Source and provisional classification.** P1 is a special case of (5.3.5) [@dieudonne1960foundations, p. 95]: the subfamilies $(x_{2k}^2)_k$ and $(x_{2k+1}^2)_k$ of the absolutely summable family $(x_n^2)_n$ in $\mathbb{R}$ are absolutely summable. The argument above is self-contained and does not need Dieudonné's indexing (from $1$ in §6.5). Provisional classification: *reproduction*, since the source locator is given and the derivation is written out. That class also requires the derivation to be independently checked, and it has not been; until then the classification is incomplete.

### P2. Norm preservation

**Statement.** For every $x \in \ell^2$, $\|u(x)\| = \|x\|$, with the norm of D3 on $\ell^2 \times \ell^2$. Read once P1 holds, so that $\|u(x)\|$ is defined.

**Argument.** Let $x \in \ell^2$ and write $S_N = \sum_{n=0}^{N} x_n^2$. Splitting the terms of $S_{2K+1}$ by division by 2,

$$
S_{2K+1} = \sum_{k=0}^{K} x_{2k}^2 + \sum_{k=0}^{K} x_{2k+1}^2.
$$

As $K \to \infty$, the two sums on the right converge to $\|E(x)\|^2$ and $\|O(x)\|^2$ by P1, so the right side converges to $\|E(x)\|^2 + \|O(x)\|^2$ (B2). The left side is a subsequence of $(S_N)$, which converges to $\|x\|^2$, so it converges to $\|x\|^2$ (B2). Hence

$$
\|u(x)\|^2 = \|E(x)\|^2 + \|O(x)\|^2 = \|x\|^2,
$$

and, taking non-negative square roots, $\|u(x)\| = \|x\|$.

**Inner product.** The same argument with $x_n y_n$ in place of $x_n^2$ gives $\langle u(x), u(y) \rangle = \langle x, y \rangle$ for $x, y \in \ell^2$, using the D3 inner product. The series $\sum x_n y_n$ converges for $x, y \in \ell^2$ (background in D2), and so do $\sum_k x_{2k} y_{2k}$ and $\sum_k x_{2k+1} y_{2k+1}$, since by P1 they are the inner products $\langle E(x), E(y) \rangle$ and $\langle O(x), O(y) \rangle$ of elements of $\ell^2$. With those three convergences, the partial-sum argument goes through unchanged. This is recorded because P4 and P5 may use it. It is not part of P2 as worded.

**Linearity.** $E$ and $O$ are linear, because each coordinate of $E(x)$ and $O(x)$ is a coordinate of $x$. So $u$ is linear. This is not an obligation. It is recorded because #18 needs it, and it uses only D4.

**Source and classification (historical, superseded for P2 on 2026-12-18).** No checked source states norm preservation for this map. The ingredients are located: associativity (5.3.6) [@dieudonne1960foundations, p. 96] and the Hilbert sum (6.4.2) [@dieudonne1960foundations, pp. 119–120]. Neither applies word for word. (5.3.6) splits a family into an *infinite sequence* of non-empty index sets, not into two, and (6.4.2) is about sequences of summands (see the deviations under [prior literature](#prior-literature)). The argument above avoids both. *Follow-up (2026-12-18):* see the finite-partition remark in [source-locator verification preparation](#source-locator-verification-preparation-issue-21-2026-12-18), pending confirmation in the cited printing and maintainer disposition. Classification: ***proved, source not located*** (see [claim classification](../research-methodology.md#claim-classification); maintainer decision, 2026-12-13). The argument is complete. The lookup, P7 under issue #16, ended at the stopping point recorded in the [final search pass](#final-search-pass-2026-12-13) without locating a source that states P2 for this map and this norm, or a general result that specializes to it. **No originality is inferred from that absence.** P2 was carried as *unclassified: source pending* while the lookup was open.

When *unclassified: source pending* was assigned, no other class fitted the evidence. *Established result* and *reproduction* need a source locator for this statement; *alternative proof* needs an original theorem to attribute; *candidate original result* needs a completed prior-art review and would assert possible novelty; *conjecture*, *counterexample*, *computational finding* and *interpretation* do not describe a written argument for a positive statement.

**Current classification (2026-12-18).** *Reproduction (provisional)* of the finite-partition remark following (5.3.6) [@dieudonne1960foundations, p. 96], as explicitly specialized in the [maintainer disposition](#maintainer-locator-verification-and-p2-disposition-2026-12-18). The self-contained argument above is unchanged; independent checking under #21 remains pending.

**Other product norms.** P2 holds for the D3 norm only, as D3 states. For the two other product norms named in D3 it fails; see [counterexamples](#counterexamples-and-failed-approaches).

### P3. Inverse identities

**Statement.** As read in D4: (a) $J$ maps $\ell^2 \times \ell^2$ into $\ell^2$; (b) $J(u(x)) = x$ for every $x \in \ell^2$; (c) $u(J(y, z)) = (y, z)$ for every $(y, z) \in \ell^2 \times \ell^2$. The two compositions are checked separately, as asked on issue #17.

**(a) Argument.** Let $(y, z) \in \ell^2 \times \ell^2$, write $w = J(y, z)$, and let $N \in \mathbb{N}$. By division by 2, each term $w_n^2$ with $n \le N$ is $y_k^2$ (for $n = 2k$) or $z_k^2$ (for $n = 2k+1$), and distinct $n$ give distinct terms. So

$$
\sum_{n=0}^{N} w_n^2 \le \sum_{k=0}^{N} y_k^2 + \sum_{k=0}^{N} z_k^2 \le \|y\|^2 + \|z\|^2.
$$

The partial sums are bounded, so $w \in \ell^2$ (B1).

**(b) Argument.** Let $x \in \ell^2$. By P1, $u(x) = (E(x), O(x)) \in \ell^2 \times \ell^2$, so $J(u(x))$ is defined. For $n = 2k$, $J(E(x), O(x))_{2k} = E(x)_k = x_{2k}$. For $n = 2k+1$, $J(E(x), O(x))_{2k+1} = O(x)_k = x_{2k+1}$. By division by 2 this covers every $n$ exactly once, so $J(u(x)) = x$.

**(c) Argument.** Let $(y, z) \in \ell^2 \times \ell^2$. By (a), $J(y, z) \in \ell^2$, so $u(J(y, z))$ is defined (D4 defines $E$ and $O$ on $\ell^2$ only). For every $k$, $E(J(y, z))_k = J(y, z)_{2k} = y_k$ and $O(J(y, z))_k = J(y, z)_{2k+1} = z_k$. So $u(J(y, z)) = (y, z)$.

**Consequence.** By P1 and P3, $u \colon \ell^2 \to \ell^2 \times \ell^2$ is a bijection with inverse $J$ restricted to $\ell^2 \times \ell^2$. With P2 and linearity, $u$ is a linear bijection that preserves the inner product, which is an *isomorphism of prehilbert spaces* in the sense of §6.2 [@dieudonne1960foundations, p. 114]. That uses the fact that the D3 form is an inner product: it is symmetric and bilinear because the D2 inner product is, and $\langle (y, z), (y, z) \rangle = \|y\|^2 + \|z\|^2$ is positive unless $y = z = 0$. This identification is recorded as a consequence of P1 to P3 for later use; it is not a further obligation.

**Source and classification.** No checked source states these identities for this map (see the status table under [prior literature](#prior-literature)). Classification: ***proved, source not located***, because the original lookup did not locate a source for the inverse identities; the later finite-partition remark does not state both identities. The lookup, P7 under issue #16, ended without locating a source. **No originality is inferred from that absence.** P3 was carried as *unclassified: source pending* while the lookup was open.

### P4. Smoothness

**Statement.** With the D2 and D3 norms, $u \colon \ell^2 \to \ell^2 \times \ell^2$ and its inverse $J \colon \ell^2 \times \ell^2 \to \ell^2$ are Fréchet $C^\infty$. More precisely,

$$
Du(x) = u, \qquad DJ(y,z) = J,
$$

at every point, and every derivative of order at least two is zero.

**Completeness of the product.** This supplies the Banach-space hypothesis used in Dieudonné's treatment. Let $((y^{(m)},z^{(m)}))_m$ be Cauchy for the D3 norm. Since

$$
\|y^{(m)}-y^{(n)}\| \le \|(y^{(m)}-y^{(n)},z^{(m)}-z^{(n)})\|,
$$

and the analogous inequality holds for $z$, both component sequences are Cauchy in $\ell^2$. By the completeness of $\ell^2$ from D2, they converge to some $y,z \in \ell^2$. Then

$$
\|(y^{(m)}-y,z^{(m)}-z)\|^2
= \|y^{(m)}-y\|^2 + \|z^{(m)}-z\|^2 \longrightarrow 0.
$$

Thus $\ell^2 \times \ell^2$ is complete for the D3 norm.

**Bounded linearity.** Linearity of $u$ was recorded under P2. P2 also gives $\|u(x)\|=\|x\|$, so $u$ is bounded with operator norm $1$. The formulas in D4 show coordinatewise that $J$ is linear. For $(y,z) \in \ell^2 \times \ell^2$, P2 and P3 give

$$
\|J(y,z)\| = \|u(J(y,z))\| = \|(y,z)\|,
$$

so $J$ is also bounded with operator norm $1$.

**Derivatives.** Let $A$ denote either $u$ or $J$, with the appropriate domain and codomain. For every point $a$ and increment $h$,

$$
A(a+h)-A(a)-Ah = 0.
$$

The quotient in D6 is therefore identically zero, so $DA(a)=A$. The derivative map $a \mapsto A$ is constant and hence continuous in the operator norm. Its derivative is the zero bounded bilinear map, and induction gives $D^kA=0$ for every $k\ge2$; each derivative map is constant and continuous. Thus both maps are Fréchet $C^\infty$ under D6. Completeness is not needed for this direct calculation, but the preceding argument verifies that the spaces also satisfy the Banach-space setting of the checked source.

**Other product norms.** Put $a=\|y\|$ and $b=\|z\|$. The elementary inequalities

$$
\max(a,b) \le \sqrt{a^2+b^2} \le \sqrt{2}\max(a,b),
$$

and

$$
\sqrt{a^2+b^2} \le a+b \le \sqrt{2}\sqrt{a^2+b^2}
$$

show directly that the three product norms named in D3 are equivalent. The upper bound for the sum follows from $(a+b)^2\le2(a^2+b^2)$. Hence $u$ and $J$ remain bounded linear maps when either comparison norm is placed on the product. The exact derivative calculation above is unchanged, so P4 holds for all three norms, although P2's norm-preservation statement holds only for the D3 norm.

**Source and provisional classification.** Dieudonné states that a continuous linear map is differentiable with derivative equal to itself in (8.1.3) [@dieudonne1960foundations, p. 144], and defines repeated differentiability in §8.12, pp. 174–178. The argument above verifies the hypotheses for $u$ and $J$, proves the D3 product complete, bridges D6's requirement that every derivative map be continuous (for $u$ and $J$ Dieudonné's repeated differentiability and D6's continuity of each $D^k$ coincide, because every $D^k$ is constant), and proves the product-norm equivalence that the example after (5.6.1), p. 102 states without proof. Provisional classification: *reproduction*. An independent check of this derivation is still required for that class. No originality is claimed.

### P5. Order

**Coordinatewise/product orders.** Let $x,x'\in\ell^2$. If $x\le x'$ coordinatewise, then for every $k$,

$$
E(x)_k=x_{2k}\le x'_{2k}=E(x')_k, \qquad
O(x)_k=x_{2k+1}\le x'_{2k+1}=O(x')_k.
$$

Thus $u(x)\le u(x')$ in the product order. Conversely, if $u(x)\le u(x')$, the first component gives $x_{2k}\le x'_{2k}$ for every $k$ and the second gives $x_{2k+1}\le x'_{2k+1}$ for every $k$. Division by $2$ covers every index, so $x\le x'$. With the bijectivity from P3, $u$ is therefore an order isomorphism for the coordinatewise order on $\ell^2$ and the product order on $\ell^2\times\ell^2$; equivalently, its inverse $J$ is order preserving.

**Lexicographic orders.** The conclusion fails for the comparison choice in D5. Let

$$
x=(0,0,1,0,0,\dots), \qquad x'=(0,1,0,0,0,\dots).
$$

The first differing coordinate is $1$, where $x_1=0<1=x'_1$, so $x<_{\mathrm{lex}}x'$. But

$$
E(x)=(0,1,0,\dots)>_{\mathrm{lex}}(0,0,0,\dots)=E(x'),
$$

and the product lexicographic order compares the first factors before the second factors. Hence $u(x)>_{\mathrm{lex}}u(x')$: $u$ is not order preserving. Reversing the pair gives $u(x')<_{\mathrm{lex}}u(x)$ while $x'>_{\mathrm{lex}}x$, so $u$ is not order reflecting either. It is not an order isomorphism for the lexicographic choices.

**Distinctions.** Under the coordinatewise/product orders, $u$ is simultaneously an order isomorphism, a linear isometry for the D3 norm, a prehilbert-space isomorphism and a smooth diffeomorphism. These descriptions express different proved properties and are not interchangeable. Under the lexicographic orders the same map remains a linear isometry and smooth diffeomorphism, but it is not even order preserving.

**Source and classification.** Birkhoff supplies the related order definitions and coordinatewise vector-lattice setting recorded under [prior literature](#prior-literature), but the completed P7 search did not locate the statement for $u$. The coordinatewise/product result is classified ***proved, source not located***, with no originality inferred. Although its proof is elementary, P7 explicitly included this externally standardized order-isomorphism statement; under the methodology, *derived from local definitions* does not replace the outcome of that completed lookup. The two lexicographic failures are classified *counterexamples*: the displayed sequences lie in $\ell^2$ and satisfy the relevant hypotheses.

### P6. Observation comparison

For $j\in\mathbb{N}$, let $e_j\in\ell^2$ denote the sequence whose $j$th coordinate is $1$ and whose other coordinates are $0$.

**Finite projection versus identity.** For every $n\in\mathbb{N}$,

$$
\pi_n \preceq \mathrm{id}.
$$

The recovery function is $g=\pi_n$ on the image of $\mathrm{id}$, since $\pi_n=g\circ\mathrm{id}$. The reverse relation does not hold. Indeed, $0$ and $e_n$ are distinct elements of $\ell^2$ with

$$
\pi_n(0)=\pi_n(e_n),
$$

including when $n=0$, where $\pi_0$ has a one-point codomain. If $\mathrm{id}=g\circ\pi_n$ for some $g$, these equal projection values would imply $0=e_n$, a contradiction. Thus $\pi_n$ is strictly coarser than $\mathrm{id}$.

**Finite projection versus the full coordinate family.** For every $n$,

$$
\pi_n \preceq P.
$$

On $\operatorname{im}P=\ell^2\subset\mathbb{R}^{\mathbb{N}}$, let $r_n$ retain the first $n$ coordinates. Then $\pi_n=r_n\circ P$. The reverse relation fails because $P(0)\ne P(e_n)$ while $\pi_n(0)=\pi_n(e_n)$. Therefore $\pi_n$ is also strictly coarser than $P$.

**Identity versus the full coordinate family.** The two observations are mutually recoverable:

$$
P \preceq \mathrm{id} \qquad\text{and}\qquad \mathrm{id}\preceq P.
$$

The first factorization uses $P=P\circ\mathrm{id}$. For the second, define $s\colon\operatorname{im}P\to\ell^2$ by $s(P(x))=x$. This is well defined because equality of $P(x)$ and $P(y)$ means equality of every coordinate and hence $x=y$. Then $\mathrm{id}=s\circ P$. Thus $P$ and $\mathrm{id}$ carry the same information under D7's set-theoretic comparison, even though their codomains differ.

**Which pairs are distinguished.** For $x,y\in\ell^2$,

$$
\pi_n(x)=\pi_n(y)
\quad\Longleftrightarrow\quad
x_k=y_k\text{ for every }k<n.
$$

Equivalently, $\pi_n$ fails to distinguish exactly the distinct pairs with $x-y\in\ker\pi_n$, where

$$
\ker\pi_n=\{v\in\ell^2:v_0=\cdots=v_{n-1}=0\}.
$$

For $n=0$ the displayed condition has no coordinates and the kernel is all of $\ell^2$, so $\pi_0$ distinguishes no distinct pair. Both $P$ and $\mathrm{id}$ distinguish every pair of distinct points because both are injective.

**Combined observations.** Let $F\subset\mathbb{N}$ be finite and combine the coordinate observations with indices in $F$ into

$$
P_F(x)=(x_m)_{m\in F}.
$$

Choose $j\notin F$. Then $P_F(0)=P_F(e_j)$, so no finite coordinate subfamily is injective or recovers $P$ or $\mathrm{id}$. In particular, combining the first $n$ coordinate maps gives exactly $\pi_n$ and does not change the preceding conclusion.

The full family is different: its joint map is $P$, which is mutually recoverable with $\mathrm{id}$. The family of all finite prefixes is also sufficient when taken jointly. Define

$$
Q(x)=(\pi_n(x))_{n\in\mathbb{N}}.
$$

Each coordinate is recovered from the next long enough prefix by

$$
x_m=(\pi_{m+1}(x))_m.
$$

Hence $Q$ is injective, $Q\preceq\mathrm{id}$ by its definition, and $\mathrm{id}\preceq Q$ by the displayed coordinate-recovery rule on $\operatorname{im}Q$. This is exact set-theoretic recovery from the entire infinite family, not recovery from any one finite projection or finite subfamily.

**Classification.** By maintainer decision after the review of PR #39, the positive factorization and mutual-recovery statements are classified ***derived from local definitions***. D7 supplies the local factorization preorder; D1 supplies $\mathbb N$; and the displayed coordinate maps, restrictions and inverse-on-image maps are complete witnesses. The derivations use only substitution into D7's factorization equation, equality of functions and sequences coordinate by coordinate, and the fact from D1 that a finite subset of $\mathbb N$ omits an index. No external analytic, order-theoretic or topological theorem, standard named lemma or source-derived premise is applied. A literature lookup is therefore not required for this classification, and P7 was scoped to P1 through P5. The class makes no external literature or originality claim. The failures of $\mathrm{id}\preceq\pi_n$, $P\preceq\pi_n$, and recovery from any finite coordinate subfamily are classified *counterexamples*: the pairs $(0,e_n)$ and $(0,e_j)$ satisfy the stated hypotheses.

### Draft conclusions (issue #22), provisional

**Status of this subsection.** Drafted on 2026-12-13 under [issue #22](https://github.com/cdcavell/RCDS/issues/22) with AI assistance (Claude) for maintainer review. **It is provisional and has not been reviewed by a person.** It summarizes the results above. It adds no result and no claim class, and it changes no obligation status or classification. It rests on arguments that have not had the independent review that [issue #21](https://github.com/cdcavell/RCDS/issues/21) requires, and it will change if that review finds an error. It does not choose a closure outcome for RCDS-005, does not change the register status (*Active*) and does not close #22. Those steps wait on #21.

**What the construction demonstrates, if the arguments above are correct.** Under D1 to D8:

- $u$ maps $\ell^2$ into $\ell^2 \times \ell^2$ (P1). It is linear (see the linearity note under P2), and $J$ is its two-sided inverse (P3).
- $u$ preserves the D3 norm (P2) and the D3 inner product (the inner-product note under P2). It does not preserve the other two product norms named in D3 ([counterexample](#counterexamples-and-failed-approaches)).
- $u$ and $J$ are Fréchet $C^\infty$, with $Du = u$, $DJ = J$ and all higher derivatives zero (P4). This holds for the D3 norm and for the other two named product norms, which are equivalent to it.
- With the coordinatewise order on $\ell^2$ and the product order on $\ell^2 \times \ell^2$, $u$ is an order isomorphism (P5). With the lexicographic pair, $u$ neither preserves nor reflects the order ([counterexample](#counterexamples-and-failed-approaches)).
- For the record's [question](#question), the answer therefore depends on the order. For the coordinatewise/product pair with the D3 norm, $u$ is a linear bijection that preserves norm and inner product, is $C^\infty$ with a $C^\infty$ inverse, and is an order isomorphism. For the lexicographic pair, the order part of the answer is negative. These are distinct properties, and none is treated as interchangeable with another. Their proofs are not independent: P4 uses P2 for the boundedness of $u$, and P2 with P3 for the boundedness of $J$; P5 uses the bijectivity from P3.
- Under D7's set-theoretic comparison (P6), each finite coordinate projection $\pi_n$ is strictly coarser than $\mathrm{id}$ and $P$, and $\mathrm{id}$ and $P$ are mutually recoverable. No finite coordinate subfamily recovers every $x$, but the finite prefixes taken together do.
- The finite artifact ([issue #20](#finite-sanity-checks-issue-20), ported to C# under [issue #46](#finite-sanity-checks-c-port-issue-46) in [PR #48](https://github.com/cdcavell/RCDS/pull/48)) agrees with P1 to P3, P5 and P6 on $\{-1,0,1\}^N$ for $0 \le N \le 6$, and it reproduces the lexicographic counterexamples. It illustrates these results; it proves none of them.

The classifications are those recorded above: P1, P2 (D3 norm only, as reclassified 2026-12-18) and P4 are provisional *reproductions*; P3 and the coordinatewise part of P5 are *proved, source not located*; the positive part of P6 is *derived from local definitions*; and the negative parts of P5 and P6 are *counterexamples*. None is put forward as new.

**What it does not demonstrate.**

- That any argument is correct. The arguments have had maintainer self-review and AI-assisted review only. No person who did not produce them has checked them (issue #21). P1, P2 (D3 norm only) and P4 stay provisional reproductions until an independent check.
- Novelty. The original P7 search did not locate a source for P2, P3 or the P5 statements for $u$; later source verification reclassified P2 only, and no originality is inferred.
- Anything about choices the record did not make: orders other than the two pairs in D5 (for example, other cones), lattice operations, product norms other than the three named in D3, notions of smoothness other than D6, and any index set, scalar field, sequence space or splitting of $\mathbb{N}$ other than those fixed in D1, D2 and D4. None of these was examined.
- Anything about repeating the unfolding. Iterates of $u$, an unfolding chain, its limit or colimit, and a family extending in both directions were not examined. The [methodology](../research-methodology.md#initial-mathematical-distinctions) notes that a forward unfolding chain does not by itself establish a limit, colimit or bidirectional family.
- Anything about observations taken after $u$, or about the continuity, computability, stability or cost of recovery. P6 is set-theoretic only (see [limitations](#limitations-and-open-steps)).
- Any physical, causal, temporal or philosophical claim. The coordinatewise order is a partial order on sequences, not a causal order. P6 is a statement about functions on $\ell^2$, not about observers.
- That RCDS-001 to RCDS-007 form a unified programme. Under the [current priority](../../RESEARCH_STATUS.md#current-priority), that stays a motivation.
- Any infinite-dimensional statement from the finite checks.

**Bearing on RCDS-003, RCDS-006 and RCDS-007 (proposed; maintainer decision pending).** The categories are those of the maintainer's review recommendation on issue #22: creates a new obligation, supplies an example, supplies a counterexample, offers motivation only, or has no material connection. None of the three investigations has a record yet, so each comparison is with its [register entry](../../RESEARCH_STATUS.md#investigation-register) only. Nothing here opens or expands another investigation. **Superseded 2026-12-15 for RCDS-006 only:** RCDS-006 was activated with its own [investigation record](RCDS-006.md) in [PR #84](https://github.com/cdcavell/RCDS/pull/84), scoped to the bounded reproduction of [issue #82](https://github.com/cdcavell/RCDS/issues/82). The comparison above was made with the register entry and is not revised here. RCDS-003 and RCDS-007 still have no record. **Superseded 2026-12-16 for RCDS-003:** the maintainer authorized the bounded Set/product reproduction in [PR #109](https://github.com/cdcavell/RCDS/pull/109); see the separate [RCDS-003 record](RCDS-003.md) and [issue #103](https://github.com/cdcavell/RCDS/issues/103). The original comparison remains historical, and RCDS-005 is motivation only; no RCDS-005 result is imported and no review or obligation status is changed.

| Investigation | Proposed classification | Reasoning |
| --- | --- | --- |
| RCDS-003, endofunctor fixed points | Would create a new obligation; offers motivation only until that obligation exists | P1 to P4 give a linear, norm-preserving, $C^\infty$ bijection $\ell^2 \to \ell^2 \times \ell^2$. This suggests $\ell^2$ as a candidate fixed point, up to isomorphism, of an assignment $X \mapsto X \times X$. The record defines no category, functor or structure map, so it does not show a fixed point of an endofunctor in RCDS-003's sense. Stating one would need new definitions and obligations: the category of spaces and maps, functoriality, and whether the order belongs to the structure. Even then, the [methodology](../research-methodology.md#initial-mathematical-distinctions) notes that an invertible structure map is a fixed-point isomorphism, not automatically a final coalgebra, and the record examines neither initial algebras nor final coalgebras. The underlying splitting was within P7: the [final search pass](#final-search-pass-2026-12-13) looked for reindexing, index-bijection and disjoint-union Hilbert-sum results that specialize to $u$ and $J$, and located none (*proved, source not located*; no novelty inferred). Reading the isomorphism as a fixed point of an endofunctor was not part of P7, and nothing is asserted about it either way. |
| RCDS-006, observation and horizons | Supplies an example (mathematical only) | The register entry asks to compare finite coordinate projections and joint observations. P6 does this for observations on $\ell^2$ under D7: single finite projections, finite subfamilies and all finite prefixes taken jointly, with counterexamples for every finite subfamily. It does not touch causal boundaries or horizons. The [methodology](../research-methodology.md#initial-mathematical-distinctions) distinctions apply: a nontrivial kernel models information loss under that map, not a limit for every internal observer, and an observational equivalence relation is not a horizon. |
| RCDS-007, relational time | No material connection | Nothing in D1 to D8 or in P1 to P7 involves time or a temporal order. The only order on indices that is used is the natural order of $\mathbb{N}$, which D1 assumes and the lexicographic part of P5 uses. It is assumed, not derived, and the [methodology](../research-methodology.md#initial-mathematical-distinctions) notes that restricting an existing order does not derive emergent time. |

**Infrastructure freeze (draft for maintainer decision).** The [current priority](../../RESEARCH_STATUS.md#current-priority) freezes infrastructure "in the meantime", that is, while RCDS-005 is being completed. This record notes one research need that touched infrastructure: no automated workflow reran the issue #20 artifact. The C# port (issue #46, PR #48) moved the checks into the existing test suite, so the existing build-and-test workflow now runs them on every pull request, and no workflow was added. The record notes no other gap. The decision is the maintainer's, and none of these options is chosen here:

- keep the freeze until #22 closes, and revisit it in the change that closes #22;
- keep it after RCDS-005 closes, until a later investigation exposes a need; or
- end it when RCDS-005 closes.

The separate rule against opening or expanding other investigations ([AGENTS.md](../../AGENTS.md#scope)) applies until RCDS-005 is complete, which needs #21 and #22. This draft does not change it. **Superseded 2026-12-15:** the [maintainer decision](#maintainer-decision-after-issue-22-2026-12-15) below keeps the infrastructure freeze after the gate change, and the scope rule in AGENTS.md now allows bounded RCDS-006 preparation while #21 is open.

### Maintainer decision after issue #22 (2026-12-15)

The draft above is retained as the historical proposal. The maintainer accepts its summary and bounded programme comparison **provisionally, subject to correction if issue #21 finds an error**:

- RCDS-005 is an elementary standard construction in character. The formal evidence classes did not change on 2026-12-15 (P2 later superseded by the [2026-12-18 disposition](#maintainer-locator-verification-and-p2-disposition-2026-12-18)): P1 and P4 remain provisional *reproductions*; P2, P3 and the coordinatewise part of P5 remain *proved, source not located*; the positive P6 factorizations remain *derived from local definitions*; and the negative results remain *counterexamples*. In this record, *proved, source not located* means that the complete local argument survived the recorded AI-assisted checks, the exact result was not found within the completed bounded search, and no originality is claimed. It does not mean that the result is suspected to be absent from the literature. The unchecked textbook suggestions supplied during later discussion are leads only and are not added as citations.
- RCDS-005 remains **Active: open for independent review**. The preferred minimal closure route is one technically informed independent human check under issue #21. A formalization may be proposed separately, but no proof-assistant infrastructure is authorized by this decision. The investigation is otherwise frozen: add no more finite tests, computational artifacts or broad literature passes unless a review finding, defect or separately recorded research need requires them. A later checked source with an exact locator may refine a source-bearing classification.
- The programme comparison in the table above is accepted at its stated strength: RCDS-005 offers motivation only for RCDS-003 until new categorical obligations are defined; it supplies RCDS-006 with a mathematical example only; and it has no material connection to RCDS-007. None of these decisions imports an RCDS-005 result as independently verified.
- RCDS-005 no longer blocks bounded preparation of RCDS-006. RCDS-006 remains *Exploratory* until a separate maintainer-approved change selects checked primary literature, fixes a precise bounded question and creates its authoritative investigation record. Any statement that depends on RCDS-005 must name that dependency and inherits its provisional review status. **Superseded 2026-12-15:** that separate change was made in [PR #84](https://github.com/cdcavell/RCDS/pull/84); RCDS-006 is now *Active* for the bounded reproduction of [issue #82](https://github.com/cdcavell/RCDS/issues/82), with its own [investigation record](RCDS-006.md). The dependency and provisional-status rule above still applies.
- The infrastructure freeze stays in force after this gate change. Existing infrastructure may be maintained, but no new workflow, release mechanism, badge, governance document or documentation framework is added unless an active research need exposes a gap.

This is a programme-priority and interpretation decision, not an independent mathematical review. It does not close issue #21, change an obligation's truth status or strengthen a claim class.

**Superseded 2026-12-30:** the second bullet's “open for independent review” status and its closure route through one independent check, by the decision below. The rest of this decision stands.

### Maintainer decision: acceptance without independent review (2026-12-30)

**Background.** The public request for independent review opened on 2026-12-13 on [issue #21](https://github.com/cdcavell/RCDS/issues/21) and AsiBackbone organization Discussion #89, which the maintainer deleted on 2026-12-30. A check on 2026-12-27, 14 days later, found no review, comment or offer from anyone other than the maintainer; the only reviews posted were AI-assisted (Grok and Microsoft Copilot, 2026-12-13).

**Decision.** The maintainer decided to move forward without an independent review:

- The maintainer accepts the RCDS-005 results P1 to P6, including the counterexamples, for the working paper, each at its recorded classification and within its recorded hypotheses. Integration under [issue #23](https://github.com/cdcavell/RCDS/issues/23) no longer waits on #21.
- Issue #21 is closed as *not planned*, not as completed. Its closure requirement, one technically informed review by a person who did not produce the argument, **was not met**.
- RCDS-005 no longer asks for reviewers.

**Limitation.** No person who did not produce these arguments has checked them. *Accepted* here means accepted by the maintainer for the working paper. It does not mean independently reviewed, verified or validated.

**Unchanged.** No definition, argument, obligation status or claim class changes. P1, P2 (D3 norm only) and P4 stay *provisional* reproductions, because the [claim classification](../research-methodology.md#claim-classification) requires an independent check that has not happened. The freeze of 2026-12-15 stays as it was: corrections and separately justified research needs remain possible, so an error reported later is still corrected here. The decision covers RCDS-005 only: the other review gates stay required and open, and the comparisons with RCDS-005 in the [RCDS-002](RCDS-002.md) and [RCDS-004](RCDS-004.md) records stay provisional under #141 and #187, resting on RCDS-005 inputs that have not been independently reviewed.

Recorded with AI assistance (Anthropic Claude) at the maintainer's request.

**Superseded in part 2026-12-30:** the second and third bullets (closing #21 and no longer asking for reviewers), by the decision below. The acceptance, its limitation and the unchanged items stand.

### Maintainer decision: review stays open (2026-12-30)

Later the same day the maintainer decided that RCDS-005 must still be open to review:

- Issue #21 is reopened. Its closure requirement is the original one: one technically informed review by a person who did not produce the argument. It is still **not met**.
- RCDS-005 asks for reviewers again, in this repository only. The maintainer deleted the earlier request, AsiBackbone organization Discussion #89, and no longer wants the review tied to AsiBackbone discussions. Reports belong on #21 or the public review form. The [review packet](../rcds-005-review-packet.md) and the [independent review page](../independent-review.md) are the current routes.
- The acceptance above and the integration under [issue #23](https://github.com/cdcavell/RCDS/issues/23) stand and do not wait for the review. The results stay *accepted by the maintainer, not independently reviewed*. Any review outcome is recorded here and then reconciled in the preprint.

No definition, argument, obligation status or claim class changes. Recorded with AI assistance (Anthropic Claude) at the maintainer's request.

## Counterexamples and failed approaches

**Norm preservation under the other product norms named in D3 (2026-12-13).** This is not a counterexample to P2, which is stated for the D3 norm. It records that the statement fails for the other two norms. Take $x = (1, 1, 0, 0, \dots) \in \ell^2$, so $\|x\| = \sqrt{2}$, $E(x) = (1, 0, 0, \dots)$ and $O(x) = (1, 0, 0, \dots)$. Then:

- with $\max(\|y\|, \|z\|)$: $\max(\|E(x)\|, \|O(x)\|) = 1 \ne \sqrt{2}$;
- with $\|y\| + \|z\|$: $\|E(x)\| + \|O(x)\| = 2 \ne \sqrt{2}$.

So $u$ is not norm-preserving under either of those norms. Classification: *counterexample* for those two statements. The construction is concrete and satisfies their hypotheses ($x \in \ell^2$). Drafted with AI assistance (Claude); not reviewed by a person.

**Lexicographic order (P5, 2026-12-13).** The pair $x=(0,0,1,0,\dots)$ and $x'=(0,1,0,0,\dots)$ above gives $x<_{\mathrm{lex}}x'$ but $u(x)>_{\mathrm{lex}}u(x')$. It refutes order preservation; reversing the pair refutes order reflection. Classification: *counterexample*. Drafted with AI assistance (OpenAI Codex); not reviewed by a person.

**Finite observation recovery (P6, 2026-12-13).** For each $n$, the pair $(0,e_n)$ has the same $\pi_n$ value but different identity and full-family values. More generally, for every finite $F\subset\mathbb{N}$, choosing $j\notin F$ gives $P_F(0)=P_F(e_j)$ while $0\ne e_j$. These counterexamples refute injectivity and exact recovery from any finite coordinate subfamily. Drafted with AI assistance (OpenAI Codex); not reviewed by a person.

## Limitations and open steps

- **No independent review (2026-12-30).** The maintainer [accepted the results without an independent review](#maintainer-decision-acceptance-without-independent-review-2026-12-30) after none was received. No person who did not produce the arguments has checked them. That review [stays open](#maintainer-decision-review-stays-open-2026-12-30) on issue #21. **Superseded 2026-12-30:** this entry ended “Entries below that say independent review is deferred to, pending on or open in issue #21 describe the position before that decision.”
- The definitions are fixed as stated. D2 and D6 have checked locators for related definitions, with the deviations recorded under [prior literature](#prior-literature). D5 has checked locators for related definitions [@birkhoff1948lattice], with deviations recorded under [prior literature](#prior-literature). Still awaiting a checked source: D3 (the source treats sums of sequences of spaces, not the two-summand case).
- The P1 to P3 arguments (issue #17) have had an AI-assisted maintainer self-review but have not been checked by a person. P1 and P2 (D3 norm only, reclassified 2026-12-18) are provisional reproductions; P3 remains *proved, source not located*, with no originality inferred. The reproductions need independent checks of their derivations. Independent human review of the P1 to P3 arguments is deferred to issue #21; issue #17 does not include it. The arguments rely on background facts (B1) and (B2) from real analysis, stated in [results](#results) and not proved here.
- The P4 and P5 arguments (issue #18) have not been reviewed by a person. AI-assisted reviews on #21 (Grok and Microsoft Copilot, 2026-12-13) found no gap; they do not satisfy the independent check. (**Superseded 2026-12-13:** the first sentence of this entry read “The P4 and P5 arguments (issue #18) have not been reviewed.”) P4 is a provisional *reproduction* pending an independent check. The coordinatewise/product part of P5 is *proved, source not located*, with no originality inferred; the lexicographic part is refuted by counterexample. P5 remains source-status classified because the completed P7 lookup explicitly included the order-isomorphism statement; the later *derived from local definitions* class does not replace that lookup outcome.
- The D3 product is complete, and the three product norms named in D3 are equivalent by the inequalities proved under P4. P4 holds for all three norms because $u$ and $J$ remain bounded linear; P2 remains a separate statement and is norm preserving only for D3. P1 and P3 do not depend on the product norm.
- P5 depends essentially on the chosen orders: it holds for the coordinatewise/product pair and fails in both directions for the lexicographic pair. No other orders, cone structures or lattice-operation preservation claims were examined.
- P6 uses only D7's set-theoretic factorization preorder. Its recovery maps need not be continuous, computable, stable under noise or practically executable. It says nothing about approximation rates, finite precision, measurement cost or resource bounds.
- P6's positive factorization statements are classified *derived from local definitions* by maintainer decision recorded after PR #39. The classification paragraph inventories the local premises and elementary inferences and records why no external result is applied. It does not assert that a literature search was performed for P6 or that the result is original.
- Issue #19 is closed because its P6 drafting deliverables are recorded, not because the arguments received independent review. Independent review of P4 to P6 remains open in [issue #21](https://github.com/cdcavell/RCDS/issues/21).
- P6 concerns observations on $\ell^2$ only. Observations taken after $u$, such as $\pi_m\times\pi_k$ on $\ell^2\times\ell^2$, were not examined and would require a new obligation.
- P6 establishes mathematical distinguishability and exact recovery on the image of an observation. It does not establish a limitation or capability of any physical observer, and no philosophical or physical interpretation is inferred.
- The issue #20 artifact and its C# port (issue #46) are *computational findings* on $\{-1,0,1\}^N$ for $0\le N\le6$. Their passing cases do not discharge or independently review P1 to P3, P5 or P6, and their full-coordinate recovery in $\mathbb R^N$ is not a finite recovery result for $\ell^2$.
- **Superseded 2026-12-13:** To examine under P7: whether $u$ coincides with the map induced by a bijection between $\mathbb{N}$ and two disjoint copies of $\mathbb{N}$, which may locate the construction in standard literature. This is a lead, not a claim. The [final search pass](#final-search-pass-2026-12-13) covered index-set bijections and did not locate a qualifying source.
- Prior literature (P7) reached its stopping point in the [final search pass](#final-search-pass-2026-12-13): P2, P3 and the P5 statements for $u$ were not located in the checked sources. No novelty is inferred from that. P2 and P3 were classified *proved, source not located*. *Follow-up 2026-12-18:* the maintainer personally verified the Dieudonné and Birkhoff evidence-table locators and the supplementary finite-partition remark; P2 is now a provisional reproduction, P3 is unchanged. This does not reopen the search or satisfy independent review.
- **Superseded 2026-12-15:** Once the obligations are settled, state what the construction demonstrates and what it does not, and decide whether it informs RCDS-003, RCDS-006 or RCDS-007.
- **2026-12-13, superseded 2026-12-15:** A provisional draft of these statements, with a proposed connection for each of RCDS-003, RCDS-006 and RCDS-007, is under [draft conclusions](#draft-conclusions-issue-22-provisional). The [maintainer decision](#maintainer-decision-after-issue-22-2026-12-15) now accepts that bounded summary and comparison provisionally while independent review remains open; RCDS-005 is not closed.

## Review status

Review types follow issue #21: *automated or AI-assisted review*, *maintainer self-review*, *technically informed external review* and *formal peer review*. They are not equivalent, and a row names every type that applies. Only a technically informed external review or a formal peer review by a person who did not produce the argument satisfies the independent closure requirement of #21.

Before 2026-12-13 this table had no *Review type* column, and the Reviewer cells named the review type instead (for example “Maintainer self-review, AI-assisted”). Those cells were split into Reviewer and Review type without changing any outcome. Rows whose reviewer or outcome changed quote their earlier wording as superseded.

| Part | Reviewer | Date | Review type | Outcome |
| --- | --- | --- | --- | --- |
| Definitions and assumptions (D1 to D8) and the obligation mapping | Christopher D. Cavell, with OpenAI Codex, Microsoft Copilot and Grok (xAI); later the automated GitHub Copilot reviewer (see below) | 2026-12-12 | Maintainer self-review; automated or AI-assisted review | Addressed or deferred in PR #28 (see below). No obligation reviewed. |
| Prior literature (PR #30) | Christopher D. Cavell, with OpenAI Codex, Microsoft Copilot and Grok (xAI) (see below) | 2026-12-12 | Maintainer self-review; automated or AI-assisted review | Addressed or assigned to #18 (see below). |
| Results for P1 to P3 and the counterexample (issue #17) | Christopher D. Cavell, with OpenAI Codex; the automated GitHub Copilot reviewer (see below) | 2026-12-13 | Maintainer self-review; automated or AI-assisted review | No gap found in the arguments; classification finding addressed in a follow-up pull request. Not checked by a person. |
| Results for P4 and P5 (issue #18) | Grok (xAI) and Microsoft Copilot, on issue #21 (see below) | 2026-12-13 | Automated or AI-assisted review | No mathematical gap found. Not checked by a person. **Superseded 2026-12-13:** this row read “None” (reviewer) and “Not reviewed” (outcome). |
| Results for P6 (issue #19) | Grok (xAI) and Microsoft Copilot, on issue #21 (see below) | 2026-12-13 | Automated or AI-assisted review | No mathematical gap found under D7's set-theoretic preorder. Not checked by a person. **Superseded 2026-12-13:** this row read “None” (reviewer) and “Not reviewed” (outcome). |
| P6 classification and documentation follow-up (PR #39) | Christopher D. Cavell, with AI tools; the automated GitHub Copilot reviewer | 2026-12-13 | Maintainer self-review; automated or AI-assisted review | Methodology-governance, classification-boundary and review-tracking findings addressed in a follow-up; the late automated review reported no active issues. The P6 arguments remain not independently reviewed. |
| D1 to D4, P1 to P6 and record integrity (issue #21) | Grok (xAI), requested and posted by the maintainer | 2026-12-13 | Automated or AI-assisted review | No mathematical error or classification overstatement found within its scope. Does not satisfy the independent closure requirement. |
| P1 to P6, finite-artifact counts and record integrity (issue #21) | Microsoft Copilot, requested and posted by the maintainer | 2026-12-13 | Automated or AI-assisted review | No mathematical gap found; four editorial and traceability findings, all addressed (finding 1 in this table; findings 2 to 4 by annotations and wording, see below). Does not satisfy the independent closure requirement. |
| Independent mathematical review packet | OpenAI Codex | 2026-12-20 | AI-assisted review preparation | The commit-pinned [RCDS-005 packet](../rcds-005-review-packet.md) consolidates D1–D8, P1–P7, the 2026-12-18 P2 source disposition, counterexamples, classifications and limits for outside reviewers. It adds no review or finding; issue #21 remains open. |
| Rest of the record | Grok (xAI) and Microsoft Copilot, record integrity only, on issue #21 (rows above) | 2026-12-13 | Automated or AI-assisted review | Record integrity (claim classes, AI disclosure, review-type wording) reviewed by AI only; no other part beyond the rows above reviewed. Not checked by a person. **Superseded 2026-12-13:** this row read “None” (reviewer) and “Not reviewed” (outcome). |
| Source-locator verification preparation (issue #21) | OpenAI ChatGPT | 2026-12-18 | Automated or AI-assisted review | Text-level corroboration and qualifications recorded under [Source-locator verification preparation](#source-locator-verification-preparation-issue-21-2026-12-18). Exact printing and personal page verification pending; no independent review. |
| Source-locator verification and P2 disposition (issue #21) | Christopher D. Cavell | 2026-12-18 | Maintainer self-review | Personally verified all 17 existing evidence-table locators and the remark following (5.3.6), p. 96 of the fourth printing (1963); approved P2's positive D3 norm result as a provisional reproduction. No independent mathematical review. |
| Independent review (issue #21) | None | | | Open. No technically informed external review by a person has been received ([decision, 2026-12-30](#maintainer-decision-review-stays-open-2026-12-30)). **Superseded 2026-12-30:** for part of that day this row read “Not done. No technically informed external review by a person was received, and issue #21 is closed as not planned.” |

**Definitions review, PR #28 (2026-12-12).** The review comments were posted by Christopher D. Cavell, who is also this record's contributor, and were written with AI tools. It is a maintainer self-review, not an independent review. Tools by comment on [PR #28](https://github.com/cdcavell/RCDS/pull/28), as disclosed on the PR:

- OpenAI Codex: [7661020440](https://github.com/cdcavell/RCDS/pull/28#issuecomment-7661020440), [7661496323](https://github.com/cdcavell/RCDS/pull/28#issuecomment-7661496323), [7661638023](https://github.com/cdcavell/RCDS/pull/28#issuecomment-7661638023).
- Microsoft Copilot: [7661124081](https://github.com/cdcavell/RCDS/pull/28#issuecomment-7661124081), [7661601824](https://github.com/cdcavell/RCDS/pull/28#issuecomment-7661601824), [7661666549](https://github.com/cdcavell/RCDS/pull/28#issuecomment-7661666549).
- Grok (xAI): [7661644740](https://github.com/cdcavell/RCDS/pull/28#issuecomment-7661644740).
- AI-written, tool not disclosed when this entry was written: [7661091257](https://github.com/cdcavell/RCDS/pull/28#issuecomment-7661091257), [7661500092](https://github.com/cdcavell/RCDS/pull/28#issuecomment-7661500092).

Findings: norm dependence of P1 and P3 and an incomplete definition mapping (7661020440); norm wording and the D3 source column (7661091257); missing P1 and P3 prerequisites, D3 label, undefined and stale status wording, artifact scope (7661124081); AI disclosure and attribution of the review itself (7661496323, 7661638023); "All addressed" wording, header wording, the revision-history gap and the length of the review row (7661601824, 7661666549). A reported use of $\nu$ for $u$ in display math (7661500092, 7661644740) was checked against the source and not found. Deferred: the P4 norm question (open until sourced, see [limitations](#limitations-and-open-steps)) and definitions for the statuses Planned, Exploratory and Proposed specimen (maintainer's decision).

After the merge, an automated review by GitHub Copilot ([review 6316184835](https://github.com/cdcavell/RCDS/pull/28#pullrequestreview-6316184835), [comment 4901214159](https://github.com/cdcavell/RCDS/pull/28#discussion_r4901214159), 2026-12-12) found that the "contemporary review" used to check the Dieudonné bibliographic details was not identified or cited. Addressed in a follow-up pull request: the review is identified and cited as [@loomis1962dieudonne], and the details are also checked against the book's title and copyright pages (see the correction under [Superseded entry](#superseded-entry)).

**Prior-literature review, PR #30 (2026-12-12).** Review comments posted by Christopher D. Cavell, written with AI tools as disclosed on [PR #30](https://github.com/cdcavell/RCDS/pull/30). It is a maintainer self-review, not an independent review.

This list covers review comments up to and including 7662370561.

- OpenAI Codex: [7662147380](https://github.com/cdcavell/RCDS/pull/30#issuecomment-7662147380), [7662242727](https://github.com/cdcavell/RCDS/pull/30#issuecomment-7662242727), [7662355683](https://github.com/cdcavell/RCDS/pull/30#issuecomment-7662355683).
- Microsoft Copilot: [7662182390](https://github.com/cdcavell/RCDS/pull/30#issuecomment-7662182390), [7662274539](https://github.com/cdcavell/RCDS/pull/30#issuecomment-7662274539), [7662370561](https://github.com/cdcavell/RCDS/pull/30#issuecomment-7662370561).
- Grok (xAI): [7662197436](https://github.com/cdcavell/RCDS/pull/30#issuecomment-7662197436), [7662294341](https://github.com/cdcavell/RCDS/pull/30#issuecomment-7662294341).

Locator check: comment 7662147380 reported that (5.3.5), (5.3.6), (5.6.1) and (6.4.2) agree with the book's text. None of the other comments listed above reported checking the book. Both the matching and this check were done with AI tools; at that date no person had checked the locators against the book. *Follow-up 2026-12-18:* maintainer personally verified the locators; see [disposition](#maintainer-locator-verification-and-p2-disposition-2026-12-18).

Findings: stale limitations wording and P3 status (7662147380); provenance of the copy, printing versus citation key, D2 and D6 source wording, D3 pending, unproved norm equivalence, completeness ownership, the rule behind the P3 status, Conway's bibliographic details, missing review log (7662182390, with overlap in 7662197436); P4 sources split between facts (a) and (b) (7662242727); header, comment ids, findings list, revision history and "addressed" wording (7662274539); AI-only locator check, disclosure in the revision history, time-bound wording, review-log coverage (7662370561). Comments 7662294341 and 7662355683 found no remaining issues. Addressed in PR #30, except two items assigned to #18: a proof of the norm equivalence stated after (5.6.1), and completeness of $\ell^2 \times \ell^2$ under the D3 norm.

**Results review, PR #32 (2026-12-13).** The Codex-assisted comment on [PR #32](https://github.com/cdcavell/RCDS/pull/32) was posted by Christopher D. Cavell and is a maintainer self-review. The Copilot review was posted by the automated Copilot reviewer, not the maintainer. Neither constitutes independent human verification.

- OpenAI Codex: [7662779088](https://github.com/cdcavell/RCDS/pull/32#issuecomment-7662779088). It found no counterexample, circularity or convergence gap in P1 to P3, the inner-product argument or the counterexample. It did not inspect Dieudonné's text, so it does not confirm the locators or P1's *reproduction* class. Finding: P2 and P3 had "classification not assigned" where a classification is required. Addressed in a follow-up pull request: each class was checked against the evidence and none fitted, so the maintainer added the temporary class *unclassified: source pending* to the methodology (2026-12-13), and P2 and P3 now carry it, with #16 as the open lookup.
- GitHub Copilot: [review 6316432792](https://github.com/cdcavell/RCDS/pull/32#pullrequestreview-6316432792). No open issues. It noted that the (5.3.4) locator needs independent verification. That locator is now listed under [checked sources](#checked-sources), with the same AI-only caveat as the other locators.

**AI-assisted reviews on issue #21 (2026-12-13).** Both reviews were prepared by AI assistants at the maintainer's request and posted by Christopher D. Cavell on [issue #21](https://github.com/cdcavell/RCDS/issues/21). Both read this record on `main`, which already differed from the review snapshot `c8e53ee` named in the review request (AsiBackbone organization Discussion #89, deleted 2026-12-30) by the changes for PRs #42, #43 and #48. Neither checked locators against the books or re-ran the finite artifact. Neither satisfies the independent closure requirement, and #21 stays open.

- Grok (xAI): [7674059214](https://github.com/cdcavell/RCDS/issues/21#issuecomment-7674059214). Scope: D1 to D4, P1 to P6, and record integrity (claim classes, AI disclosure, review-type wording). Found P1 to P6 correct within that scope and no overstatement of novelty, verification, independence or finite-computation authority.
- Microsoft Copilot: [7674134865](https://github.com/cdcavell/RCDS/issues/21#issuecomment-7674134865). Scope: D1 to D8, P1 to P6, the finite-artifact counts (arithmetic only) and record integrity. Found no mathematical gap. Findings: (1) the review status table had no review-type column, which #21 requires, and mixed reviewer identity with review type; (2) stale forward references to #18 in the Dieudonné deviations, the P4 row of *Status by obligation* and the D3 sentence on other norms; (3) the D6 bridge in P4 should state that the two notions of smoothness coincide because every derivative of $u$ and $J$ is constant; (4) the remark that "all three arguments" use division by 2 now also applies to P5. It also observed that Birkhoff's identity (6), p. 8, is close to the coordinatewise P5 statement, and judged *proved, source not located* defensible. Finding 1 is addressed by the table above. Findings 2 to 4 are addressed by annotations and wording changes that leave the earlier text in place; no result or classification changed.

## Manuscript sections

- [Living preprint, §6](../paper/preprint.md#6-unfolding-a-sequence-space-rcds-005) and the RCDS-005 rows of its [claim-evidence crosswalk](../paper/preprint.md#appendix-a-claim-evidence-crosswalk), revision 37 (2026-12-30, [issue #23](https://github.com/cdcavell/RCDS/issues/23)): the results accepted by the maintainer [without independent review](#maintainer-decision-acceptance-without-independent-review-2026-12-30), at their recorded classifications. This record remains authoritative.
- **Superseded 2026-12-30:** [Living preprint, §6](../paper/preprint.md#6-unfolding-a-sequence-space-rcds-005) and the matching rows of its [claim-evidence crosswalk](../paper/preprint.md#appendix-a-claim-evidence-crosswalk), revision 1 (2026-12-17, issue #131). The preprint is a provisional synthesis that cites this record; this record remains authoritative, and nothing in the preprint changes a definition, argument, classification, obligation status or review outcome here. It is not the integration of accepted RCDS-005 findings, which remains with [issue #23](https://github.com/cdcavell/RCDS/issues/23).

**Superseded 2026-12-17:** this entry read "None."

## Revision history

| Date | Change |
| --- | --- |
| 2026-12-11 | Record created from the register entry. |
| 2026-12-12 | Restructured to follow the traceability chain; validation targets listed as proof obligations P1 to P7; marked as the current priority. No verification performed. |
| 2026-12-12 | Definitions and assumptions fixed as D1 to D8 (index set, $\ell^2$, product inner product and norm, the maps $E$, $O$, $u$, $J$, coordinatewise and lexicographic orders, Fréchet smoothness, observations, finite truncations), each marked as a standard definition with locator pending or as a local convention, with the definitions and prerequisites each of P1 to P6 is read against. Map notation standardized on $u$. Status set to Active. No obligation discharged. Drafted with AI assistance (Claude) for maintainer review. |
| 2026-12-12 | Revised after AI-assisted maintainer self-review on PR #28: norm dependence limited to P2 and P4; full definition mapping and P1 and P3 prerequisites for each obligation; D3 kind split; artifact scope widened to P1 to P6; review recorded as AI-assisted self-review. Related edits outside this record (defining *Active*, stage and status wording in `RESEARCH_STATUS.md`, the README and the landing page) are listed in the changelog. No obligation discharged. |
| 2026-12-12 | Prior literature: Dieudonné (1960) checked against a copy (fourth printing, 1963) with exact locators for P1, P2 and P4 ingredients, and deviations from D1, D3 and D6 recorded; the earlier "selected, not yet checked" entry kept and marked superseded. Order structure for P5 not located; lending-restricted candidates listed, not cited. Source columns for D2, D3 and D6 updated. P7 set to In progress. No obligation discharged. Drafted with AI assistance (Claude) for maintainer review. |
| 2026-12-12 | Revised after AI-assisted maintainer self-review on PR #30: page numbers tied to the 1963 printing; the scan no longer cited; D2 and D6 marked as related definitions with deviations, D3 marked pending; P3 marked not located, with the rule linked; P4 sources split between facts (a) and (b), fact (a) marked stated, not proved; norm-equivalence proof and completeness of $\ell^2 \times \ell^2$ assigned to #18; Conway details added; review logged under Review status. No obligation discharged. Drafted with AI assistance (Claude) for maintainer review. |
| 2026-12-13 | Correction after an AI-assisted review of PR #28 (GitHub Copilot): the "contemporary review" used to check the Dieudonné bibliographic details identified and cited (Loomis, *Canadian Mathematical Bulletin* 5(1), 1962), and the details also checked against the title and copyright pages of the fourth printing. No obligation discharged. Drafted with AI assistance (Claude) for maintainer review. |
| 2026-12-13 | Results for P1, P2 and P3 (issue #17): arguments drafted, with both compositions of P3 checked separately; inner-product preservation and linearity of $u$ recorded for later use; norm preservation shown to fail under the other two product norms named in D3 (counterexample). Obligation table, literature status table, header and limitations updated. Classifications provisional until P7; nothing reviewed by a person. Drafted with AI assistance (Claude) for maintainer review. |
| 2026-12-13 | After AI-assisted review of PR #32: P2 and P3 classified *unclassified: source pending*, a temporary class added to the methodology by maintainer decision after no existing class fitted, with #16 as the open lookup; (5.3.4), used for background (B1), added to the checked-sources table. Drafted with AI assistance (Claude) for maintainer review. |
| 2026-12-13 | Final bounded literature pass for #16: Birkhoff, *Lattice Theory* (rev. ed., 1948) checked, with locators for the order-isomorphism, product-order and lexicographic definitions and for the coordinatewise vector-lattice structure of $\ell^2$, deviations and one source discrepancy recorded; search scope, catalogue queries, access limits and stopping point recorded; P2, P3 and the P5 statements for $u$ not located, with no novelty inferred. D5 source column, status tables and limitations updated. Drafted with AI assistance (Claude) for maintainer review. |
| 2026-12-13 | After AI-assisted review of PR #35: P5 proof work pointed to #18 (it was wrongly given as #19, the P6 issue); independent human review of P1 to P3 recorded as deferred to #21. Drafted with AI assistance (Claude) for maintainer review. |
| 2026-12-13 | Literature lookup (P7, #16) closed as completed. By maintainer decision, an empty lookup no longer leads to novelty review: the methodology gains the durable class *proved, source not located*, and P2 and P3 move to it from *unclassified: source pending*, with no originality inferred. Drafted with AI assistance (Claude) for maintainer review. |
| 2026-12-13 | Results for P4 and P5 (issue #18): the D3 product proved complete; equivalence of the three named product norms proved; $u$ and $J$ proved Fréchet $C^\infty$ with first derivative equal to the map and higher derivatives zero; coordinatewise/product order isomorphism proved; lexicographic order preservation and reflection refuted by counterexample. Obligation table, limitations and classification summary updated. Drafted with AI assistance (OpenAI Codex) for maintainer review. |
| 2026-12-13 | Results for P6 (issue #19): finite projections proved strictly coarser than the identity and full coordinate family; identity and full family proved mutually recoverable; no finite coordinate subfamily recovers the sequence, while the full family and all finite prefixes jointly do. Exact distinguishability, counterexamples and non-physical limitations recorded. Drafted with AI assistance (OpenAI Codex) for maintainer review. |
| 2026-12-13 | Follow-up after review of PR #38: recorded that D7's added phrase “recoverable from” names the existing factorization relation and that the added computability and stability wording makes its set-theoretic scope explicit; added the methodology class *derived from local definitions* and applied it to P6's positive factorizations; corrected the header to state the finite-observation outcome rather than implying a previously advanced recovery claim. Drafted with AI assistance (OpenAI Codex) for maintainer review. |
| 2026-12-13 | Follow-up after AI-assisted maintainer review of PR #39: by maintainer decision, retained *derived from local definitions* as a methodology class and defined its boundary against source-bearing and source-pending classes; recorded why P6 applies no external result, why P5 retains its completed-lookup classification, the clean late automated review, and issue #21 as the open independent-review path. The P6 arguments remain not independently reviewed. Drafted with AI assistance (OpenAI Codex) for maintainer review. |
| 2026-12-13 | Finite computational sanity checks for issue #20: added a dependency-free Python artifact that exhaustively checks P1 to P3, P5 and P6 on $\{-1,0,1\}^N$ for $0\le N\le6$; recorded the environment, command, inputs, tolerance, outputs, lexicographic counterexamples and the finite/infinite boundary. Classified as a *computational finding*; no infinite-dimensional obligation discharged or reviewed. Drafted with AI assistance (OpenAI Codex) for maintainer review. |
| 2026-12-13 | Correction after AI-assisted maintainer review of PR #41: marked the P1 slicing check as trivial; replaced the unused floating-point tolerance with exact integer equality; named OpenAI Codex as the runner; pinned the corrected one-time output to artifact commit `66354de3156adbc3e234f148f45c4a11f00b33f0`; recorded that CI does not rerun it under the infrastructure freeze; and renamed the ambiguous JSON `dimensions` field to `dimension_range_inclusive`. No obligation status changed. Drafted with AI assistance (OpenAI Codex) for maintainer review. |
| 2026-12-13 | Corrected the PR #32 review attribution: review 6316432792 was posted by the automated Copilot reviewer, not the maintainer; only the Codex-assisted comment was a maintainer self-review. Neither independently verifies the arguments. Drafted with AI assistance (OpenAI) for maintainer review. |
| 2026-12-13 | Finite computational sanity checks ported to C# (issue #46): `src/RCDS.Core/Rcds005/`, runner `src/RCDS.Rcds005.FiniteChecks/` and tests `tests/RCDS.Core.Tests/Rcds005/`; complete output compared with the Python reference captured from commit `66354de3156adbc3e234f148f45c4a11f00b33f0` (parsed-equal and byte-identical, no discrepancy); Python script removed, the issue #20 entry kept with its artifact link pinned to that commit and marked superseded for reproduction. Still a *computational finding*; no obligation discharged or reviewed. Drafted with AI assistance (Claude) for maintainer review. |
| 2026-12-13 | Review status table: added a *Review type* column using the four types named in issue #21, separated reviewer identity from review type, and logged the two AI-assisted reviews posted on #21 (Grok and Microsoft Copilot) with their scopes and findings; header *Review* field updated. Copilot finding 1 addressed; findings 2 to 4 open. No result, classification or obligation status changed. Drafted with AI assistance (Claude) for maintainer review. |
| 2026-12-13 | Addressed Microsoft Copilot findings 2 to 4 from issue #21: annotated the stale #18 forward references (D3 note on other norms, the two Dieudonné deviations, the P4 and P5 rows of *Status by obligation*) as resolved, with links to the results and the original text kept; stated in the P4 source note why the two notions of smoothness coincide for $u$ and $J$; corrected the *Division by 2* note to cover P5. No result, classification or obligation status changed. Drafted with AI assistance (Claude) for maintainer review. |
| 2026-12-13 | Reconciled review statuses after the automated GitHub Copilot review of PR #50: the P4 to P6 rows of the obligation table and the P4/P5 limitations entry now record the AI-assisted reviews on #21, and keep that no person has checked them. No result or classification changed. Drafted with AI assistance (Claude) for maintainer review. |
| 2026-12-13 | By maintainer decision, the in-place edits made in PR #50 (P4 to P6 status cells, the P4/P5 limitations entry and the *Division by 2* note) now keep the earlier wording, quoted and marked superseded, beside the new text. The same applies to the header *Review* field and to the review status rows whose reviewer or outcome changed; the *Rest of the record* row, dropped in that PR, is restored. No result or classification changed. Drafted with AI assistance (Claude) for maintainer review. |
| 2026-12-13 | Provisional draft conclusions for issue #22 added at the end of *Results*: what the construction demonstrates and does not demonstrate, a proposed connection for each of RCDS-003, RCDS-006 and RCDS-007, and a draft note on the infrastructure freeze, with the decision left to the maintainer. Not reviewed by a person. No closure outcome chosen; no result, classification, obligation status or register status changed; waits on issue #21. Drafted with AI assistance (Claude) for maintainer review. |
| 2026-12-14 | Header *Status* field now reads *Active: open for independent review ([Issue #21](https://github.com/cdcavell/RCDS/issues/21))*, matching the register, README and project homepage. The register status stays *Active*; no result, classification, obligation status or review outcome changed. Drafted with AI assistance (Claude) for maintainer review. |
| 2026-12-14 | Targeted finite tests for issue #72 recorded under *Computational artifacts*: four new test classes in `tests/RCDS.Core.Tests/Rcds005/` covering split boundaries, norm choices, order axioms and witnesses, and coordinate observations, plus one class of helper-contract checks; the audit pair $(2,0,\dots)$, $(1,5,\dots)$ recorded as an agreement case, not a counterexample. Still a *computational finding*; no production code, result, classification or obligation status changed. Drafted with AI assistance (Claude) for maintainer review. |
| 2026-12-14 | Equal-factor generic finite unfolding and property checks added for issue #74: the even-dimensional D8 specialization was stated explicitly; dependency-free generic math supports `BigInteger` and `double`; seed `740005`, 1,000 generated cases per property, the $10^{-12}$ relative norm tolerance and its limitations, explicit edge cases, environment, commands and validated source commit were recorded. Still a *computational finding*; no infinite-dimensional result or obligation status changed. Drafted and run with AI assistance (OpenAI Codex) for maintainer review. |
| 2026-12-15 | Issue #74 artifact verified with AI assistance (Anthropic Claude): build, tests and formatting reproduced on Linux x64; the `double` group now uses non-integer inputs so its norm tolerance is exercised (integer inputs made the norm arithmetic exact), and the random-case tests add product-constructed ordered pairs and near-ordered pairs so order reflection is checked with both outcomes. No production code, expected value, result or obligation status changed. Not reviewed by a person. |
| 2026-12-15 | Maintainer decision after issue #22: accepted the draft conclusion summary and programme comparison provisionally; clarified that *proved, source not located* describes the bounded search outcome for an elementary standard construction and implies no originality; kept issue #21 open; froze further RCDS-005 test and broad-search expansion absent a finding or defect; removed RCDS-005 as the programme-wide gate; authorized bounded RCDS-006 preparation without activation; and retained the infrastructure freeze. Drafted with AI assistance (OpenAI Codex) at the maintainer's request; not an independent mathematical review. |
| 2026-12-15 | Dated *Superseded 2026-12-15* notes added beside two sentences that RCDS-006 activation ([PR #84](https://github.com/cdcavell/RCDS/pull/84)) made out of date: that RCDS-006 has no record (programme comparison) and that it remains *Exploratory* (maintainer decision). The original sentences are kept unchanged. No result, classification, obligation status or review status changed. Drafted with AI assistance (Anthropic Claude) at the maintainer's request. |
| 2026-12-16 | PR #109 synchronization: marked the historical RCDS-003 register-only comparison as superseded by its separate activation record; RCDS-005 remains motivation only and #21 remains open. No mathematical or review-status change. Revised with OpenAI ChatGPT assistance at the maintainer's request. |
| 2026-12-17 | Living preprint (issues #130 and #131), with AI assistance (Anthropic Claude) at the maintainer's request: the [Manuscript sections](#manuscript-sections) entry now points to the preprint section that summarizes this record; the earlier entry is kept as superseded. Navigation only: no definition, argument, scope, classification, obligation status or review outcome changed. The maintainer approved this edit as a one-time exception to the RCDS-005 freeze on 2026-12-17 (thaw for this edit, then refreeze); the freeze is otherwise unchanged. |
| 2026-12-18 | Issue #21, bounded source-locator verification preparation at the maintainer's request: recorded text-level corroboration of the existing Dieudonné and Birkhoff locators, a later-printing finite-partition lead, two mathematical qualifications and the outstanding personal page checks. No exact-printing verification by a person, independent mathematical review, proof, result, classification or scope change. Drafted with AI assistance (OpenAI ChatGPT). |
| 2026-12-18 | Maintainer personally verified all 17 existing evidence-table locators, confirmed the finite-partition remark following Dieudonné (5.3.6), p. 96 in the fourth printing (1963), and approved reclassification of positive P2 to provisional reproduction. Exact specialization and source/review history recorded; old P2 classification superseded, P3 and the remaining findings unchanged. No proof or independent-review outcome changed. Freeze exception limited to this disposition. Drafted with AI assistance (OpenAI ChatGPT) at the maintainer's request. |
| 2026-12-20 | Added a dedicated commit-pinned review packet for issue #21, consolidating the current source disposition and P1–P7 review route. Navigation only: no definition, argument, classification, scope, obligation status or review outcome changed. Prepared with OpenAI Codex assistance at the maintainer's request. |
| 2026-12-30 | Maintainer decision to move forward without independent review after none was received: results accepted for the working paper at their recorded classifications, issue #21 closed as not planned with its requirement unmet, and issue #23 unblocked. Header, limitations, review status and manuscript entries updated, with earlier wording quoted as superseded. No definition, argument, obligation status or claim class changed. Drafted with AI assistance (Anthropic Claude) at the maintainer's request. |
| 2026-12-30 | Maintainer decision that review stays open: issue #21 reopened with its original requirement and the request for reviewers restored, in this repository only; links to the deleted AsiBackbone Discussion #89 removed. The acceptance and issue #23 stand. Header, limitations and review status updated, with earlier wording quoted as superseded. No definition, argument, obligation status or claim class changed. Drafted with AI assistance (Anthropic Claude) at the maintainer's request. |
