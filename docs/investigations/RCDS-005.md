# RCDS-005: Ordered Hilbert-space unfolding

| Field | Value |
| --- | --- |
| Status | Active |
| Classification | None. No claim has been made or checked. |
| Contributors | Christopher D. Cavell |
| Review | Definitions (PR #28) and prior literature (PR #30) reviewed, not verified: AI-assisted maintainer self-reviews (2026-12-12); rest not reviewed |

RCDS-005 is the project's current priority and the gatekeeper for the wider programme; see the [current priority](../../RESEARCH_STATUS.md#current-priority) in the research status. This record follows the [traceability chain](../research-methodology.md#traceability-chain). Nothing below has been verified.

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
| D5 | Orders and order isomorphism | Local convention (orders); standard definition (order isomorphism) | Locator pending (P7): not located in a checked source | P5 |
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

This is a choice. Other product norms exist, for example $\|y\| + \|z\|$ or $\max(\|y\|, \|z\|)$, and are not used here. P2 is stated relative to this norm: whether $u$ preserves norms under any other product norm is a different statement and is not claimed. P1 is a statement of set membership and P3 consists of algebraic identities between maps on the sets $\ell^2$ and $\ell^2 \times \ell^2$, so neither involves the norm placed on $\ell^2 \times \ell^2$. P2 and P4 use the norm, P4 through the topology and the Fréchet derivative. How the other product norms affect P2 and P4 is not recorded here; it is listed under [limitations](#limitations-and-open-steps).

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

*Comparison.* Observation $\mathrm{ob}_2$ is *at least as fine as* $\mathrm{ob}_1$, written $\mathrm{ob}_1 \preceq \mathrm{ob}_2$, if there is a function $g$ from the image of $\mathrm{ob}_2$ to the codomain of $\mathrm{ob}_1$ with $\mathrm{ob}_1 = g \circ \mathrm{ob}_2$. No continuity or linearity is required of $g$. An observation *distinguishes* $x$ and $y$ if $\mathrm{ob}(x) \ne \mathrm{ob}(y)$. P6 is read as: determine which of the relations $\preceq$ and $\succeq$ hold between $\pi_n$ and $\mathrm{id}$, and between $\pi_n$ and $P$, for each $n$, and between $\mathrm{id}$ and $P$; and record which pairs of points each observation fails to distinguish. A stricter comparison (requiring $g$ to be continuous or linear) is a different question and is not part of P6 unless added here.

### D8. Finite truncations

For computational artifacts only. For $N \in \mathbb{N}$, $\mathbb{R}^N$ has the Euclidean inner product, and the truncated map is

$$
u_N \colon \mathbb{R}^N \to \mathbb{R}^{\lceil N/2 \rceil} \times \mathbb{R}^{\lfloor N/2 \rfloor}, \qquad u_N(x) = ((x_0, x_2, \dots),\ (x_1, x_3, \dots)),
$$

with interleaving $J_N$ defined by the formulas of D4, the product inner product and norm of D3, and the orders of D5 restricted to finite vectors. When $N$ is odd the first (even) component is one entry longer. An artifact built on $u_N$ can illustrate an obligation or exhibit a candidate counterexample, which counts as a counterexample only if the tested instance satisfies the obligation's hypotheses; it does not discharge any of P1 to P6. How $u_N$ relates to $u$ (for example on sequences that vanish from index $N$ onwards) is itself a statement to be checked with the artifact, not assumed.

## Prior literature

### Checked sources

**[@dieudonne1960foundations], checked 2026-12-12.** Version consulted: the fourth printing (1963) of the 1960 Academic Press edition. **All page numbers in this record refer to that printing**; pagination in other printings has not been compared. The printing was read in a digital scan. Each locator was matched to its printed page header by the AI agent that drafted this entry (Claude), working from the scan's OCR text, and an AI-assisted review (comment 7662147380 on PR #30) reported that four of them agree with the book. No person has yet checked the locators against the book. The scan's redistribution status was not established, so the record cites the printed edition only and not the scan. No text from it is reproduced here beyond short phrases.

| Locator | Page | What it states (paraphrase) | Bears on |
| --- | --- | --- | --- |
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
- Dieudonné defines derivatives for continuous maps between *Banach* spaces; D6 states the definition for normed spaces. The spaces in P4 are complete only if D2 and D3 give Banach spaces. (6.4) and §6.5 address this for $\ell^2$. Completeness of $\ell^2 \times \ell^2$ with the D3 norm is not stated in the source; it is assigned to the P4 work (#18).
- Dieudonné's "indefinitely differentiable" is phrased through repeated differentiability, not through continuity of each $D^k f$ as in D6. Whether the two coincide here is to be checked in #18.
- The Hilbert sum in §6.4 is of a *sequence* of spaces. Using it for two summands (as for $\ell^2 \oplus \ell^2$) means padding with zero spaces or a separate finite-sum argument; this is not stated in the source.
- The example after (5.6.1) states the three product norms are equivalent without proof.

### Not located in a checked source

- **Order structure (P5):** no checked source yet covers the coordinatewise or product order on $\ell^2$, Banach-lattice structure on sequence spaces, or order isomorphisms between them. Dieudonné has no chapter on ordered spaces. Candidate texts found in the Internet Archive catalogue on 2026-12-12 are lending-restricted, and their text was not read: Schaefer, *Banach Lattices and Positive Operators* (Springer, 1974); Luxemburg and Zaanen, *Riesz Spaces* (North-Holland, 1971); Lindenstrauss and Tzafriri, *Classical Banach Spaces* (Springer, 1973 and 1977). Aliprantis and Burkinshaw, *Positive Operators*, was not found there. None is cited.
- **The even/odd splitting itself:** no checked source names this particular map. The checked sources supply general results ((5.3.5), (5.3.6), (6.4.2)) from which its properties may follow; that application is proof work (#17, #18), not a citation.
- Other Hilbert-space texts found but lending-restricted and not read: Halmos, *Introduction to Hilbert Space and the Theory of Spectral Multiplicity* (Chelsea, 1957); Conway, *A Course in Functional Analysis* (Springer; the catalogue record gives 2010, edition not shown).

### Status by obligation

| ID | Located in a checked source? | Note |
| --- | --- | --- |
| P1 | Ingredients located: (5.3.5); also via (6.4.2) | Applying (5.3.5) to the family $(x_n^2)$ and its even and odd subfamilies is left to #17. |
| P2 | Ingredients located: (5.3.6), §6.2, (6.4.2) | Norm preservation for the D3 norm is not stated for this map; application left to #17. |
| P3 | Not located | No checked source states the inverse identities for this map; (6.4.2) gives the structural context only. Issue #16 asks, for each of P1 to P5, whether it is already known with a source, and an *established result* needs a primary reference ([claim classification](../research-methodology.md#claim-classification)). Without one, P3 can still be proved (#17), but not classified as an established result. |
| P4 | Fact (a): equivalence of the three product norms stated, not proved, after (5.6.1), with its proof assigned to #18; the §8.1 remark (p. 143) states that tangency is unchanged under equivalent norms. Fact (b): (8.1.3) gives the derivative of a continuous linear map; (8.1.2) and §8.12 support the higher-derivative argument | Applies once $u$ and $J$ are shown continuous linear (P1, P2, P3) and the deviations above are settled; left to #18. |
| P5 | Not located | No checked source; see above. |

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
| P1 | Square summability: both components of $u(x)$ lie in $\ell^2$ for every $x$ in $\ell^2$. | Open | None yet |
| P2 | Norm preservation: $u$ preserves the norm under the chosen product norm. | Open | None yet |
| P3 | Inverse identities: the interleaving map is a two-sided inverse of $u$. | Open | None yet |
| P4 | Smoothness of $u$ and of its inverse under the chosen notion of smoothness. | Open | None yet |
| P5 | Order preservation in both directions under the chosen orders, and how the result depends on that choice. | Open | None yet |
| P6 | Observation: how finite coordinate projections compare with the identity observation and with the full family of coordinate projections. | Open | None yet |
| P7 | Prior art: whether the construction, or each of P1 to P5, is already established in the literature. | In progress | [Prior literature](#prior-literature): ingredients for P1, P2 and P4 located in a checked source; P3 and P5 not located; the map itself not named in a checked source |

## Computational artifacts

None yet. Any finite computational check will be recorded here with the obligation it relates to, and is kept separate from the infinite-dimensional argument: it can illustrate an obligation or find a counterexample, but it cannot discharge any of P1 to P6.

## Results

None yet.

## Counterexamples and failed approaches

None yet.

## Limitations and open steps

- The definitions are fixed as stated. D2 and D6 have checked locators for related definitions, with the deviations recorded under [prior literature](#prior-literature). Still awaiting a checked source: D3 (the source treats sums of sequences of spaces, not the two-summand case) and the order-isomorphism definition in D5.
- Assigned to the P4 work (#18): completeness of $\ell^2 \times \ell^2$ under the D3 norm, and a proof of the norm equivalence stated without proof after (5.6.1).
- P2 and P4 are stated relative to the D3 norm, and their results hold for that norm only. For P4, the other product norms named in D3 are expected to be settled by standard results on equivalent norms and Fréchet differentiability. The ingredients are now located in a checked source ([@dieudonne1960foundations, example after (5.6.1), p. 102; §8.1, p. 143]; see [prior literature](#prior-literature)). Applying them to $u$ and $J$ is proof work for #18, so the question stays open until then. P2 is a separate statement for each norm. P1 and P3 do not depend on the choice of product norm.
- Scope question for P6: as worded, it concerns observations on $\ell^2$. Whether to also compare observations taken after $u$, such as $\pi_m \times \pi_k$ on $\ell^2 \times \ell^2$, is undecided and would need a new obligation.
- To examine under P7: whether $u$ coincides with the map induced by a bijection between $\mathbb{N}$ and two disjoint copies of $\mathbb{N}$, which may locate the construction in standard literature. This is a lead, not a claim.
- Complete prior literature (P7) before any contribution is claimed: order structure for P5 is not yet located in a checked source.
- Once the obligations are settled, state what the construction demonstrates and what it does not, and decide whether it informs RCDS-003, RCDS-006 or RCDS-007.

## Review status

| Part | Reviewer | Date | Outcome |
| --- | --- | --- | --- |
| Definitions and assumptions (D1 to D8) and the obligation mapping | Maintainer self-review, AI-assisted (see below) | 2026-12-12 | Addressed or deferred in PR #28 (see below). No obligation reviewed. |
| Prior literature (PR #30) | Maintainer self-review, AI-assisted (see below) | 2026-12-12 | Addressed or assigned to #18 (see below). |
| Rest of the record | None | | Not reviewed |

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

Locator check: comment 7662147380 reported that (5.3.5), (5.3.6), (5.6.1) and (6.4.2) agree with the book's text. None of the other comments listed above reported checking the book. Both the matching and this check were done with AI tools; no person has checked the locators against the book.

Findings: stale limitations wording and P3 status (7662147380); provenance of the copy, printing versus citation key, D2 and D6 source wording, D3 pending, unproved norm equivalence, completeness ownership, the rule behind the P3 status, Conway's bibliographic details, missing review log (7662182390, with overlap in 7662197436); P4 sources split between facts (a) and (b) (7662242727); header, comment ids, findings list, revision history and "addressed" wording (7662274539); AI-only locator check, disclosure in the revision history, time-bound wording, review-log coverage (7662370561). Comments 7662294341 and 7662355683 found no remaining issues. Addressed in PR #30, except two items assigned to #18: a proof of the norm equivalence stated after (5.6.1), and completeness of $\ell^2 \times \ell^2$ under the D3 norm.

## Manuscript sections

None.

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
