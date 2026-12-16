# RCDS-003: Endofunctor fixed points

| Field | Value |
| --- | --- |
| Status | Active: bounded reproduction ([Issue #103](https://github.com/cdcavell/RCDS/issues/103)) |
| Classification | None: all mathematical obligations open |
| Contributors | Christopher D. Cavell (maintainer and activation authority); Microsoft 365 Copilot (AI-assisted initial record drafting); Anthropic Claude (AI-assisted status synchronization and record corrections, PR #109); OpenAI ChatGPT (AI-assisted activation-record and synchronization review, PR #109) |
| Review | Not independently mathematically reviewed; see [issue #104](https://github.com/cdcavell/RCDS/issues/104) |

## Question

For the category **Set** of sets and functions and the specified endofunctor $P(X)=X\times X$, which fixed points have initial-algebra or terminal-coalgebra universal properties, and does a canonical fixed point exist under the locally adopted definition? A negative result is acceptable. This is one bounded mathematical reproduction, not a model of causality, spacetime, emergent time or the whole RCDS programme.

The maintainer [explicitly authorized activation on **2026-12-16**](https://github.com/cdcavell/RCDS/issues/102#issuecomment-7777527552), adopted **Definition 4.3** of Adámek, Milius and Moss as the **local** canonical-fixed-point convention for RCDS-003, and requested this record. The source and proposed target are documented in the [issue #101 preparation record](../rcds-003-preliminary-definitions.md#issue-101-preparation-record-2026-12-16), merged through [PR #106](https://github.com/cdcavell/RCDS/pull/106). [Issue #102](https://github.com/cdcavell/RCDS/issues/102) tracks the activation change; [issue #103](https://github.com/cdcavell/RCDS/issues/103) tracks mathematical reproduction; [issue #104](https://github.com/cdcavell/RCDS/issues/104) tracks independent review.

## Definitions and assumptions

**Chosen setting.** $\mathbf{Set}$ has sets (not proper classes) as objects and functions with specified domain and codomain as arrows; equality of functions requires agreement on all inputs and the same source and target. Composition and identities are ordinary function composition and identity functions. Use the Cartesian product $X\times X$ with ordered pairs and projections. The proposed product universal property is an explicit verification target: for any $u,v:Z\to X$, the map $z\mapsto(u(z),v(z))$ is the unique map with the specified projections.

**Candidate endofunctor.** $P(X)=X\times X$ and $P(f)=f\times f$, where $(f\times f)(x,y)=(f(x),f(y))$. Identity and composition preservation are **open** obligations, not assumed results.

**Fixed point.** A specified set $D$ and a specified bijection $\delta:D\to P(D)$; equivalently an isomorphism in $\mathbf{Set}$. It supplies a coalgebra $(D,\delta)$ and inverse algebra $(D,\delta^{-1})$. This does not alone establish either universal property.

**Algebra and coalgebra.** A $P$-algebra is $(A,a)$ with $a:P(A)\to A$; a $P$-coalgebra is $(B,b)$ with $b:B\to P(B)$. An algebra morphism from $(A,a)$ to $(A',a')$ is a function $h:A\to A'$ with $h\circ a=a'\circ P(h)$; a coalgebra morphism from $(B,b)$ to $(B',b')$ is a function $k:B\to B'$ with $b'\circ k=P(k)\circ b$. Initiality and terminality quantify over **all** corresponding algebras and coalgebras, not merely fixed points or finite examples.

**Canonical fixed point (adopted local convention).** Following [@adamek2018fixedpoints, Definition 4.3, p. 18 in the authors' preprint], an initial algebra whose inverse structure map is a terminal coalgebra. This is the operative convention **for this RCDS-003 target only**, not a definition imposed on RCDS-001, -002, -004, -005, -006 or -007. Its existence for $P$ is an open question, not a presupposition.

Write $0=\varnothing$, $1=\{*\}$ and $\mathbb N=\{0,1,2,\ldots\}$. For the witness in P5, retain the exact candidate from the preparation record: the Cantor pairing $q:P(\mathbb N)\to\mathbb N$, $q(m,n)=\tfrac{1}{2}(m+n)(m+n+1)+n$. Its proposed inverse is $c:\mathbb N\to P(\mathbb N)$; bijectivity and both inverse identities must be established under P5 before relying on them. All proposed maps must be typed in the chosen category. No choice principle or classification of all infinite fixed-point carriers is assumed.

## Prior literature

- [@adamek2018fixedpoints], *Fixed Points of Functors*, authors' preprint dated 24 October 2017: §2 pp. 3–4 (fixed points, initial algebras and terminal coalgebras), Theorem 2.10 p. 8 (existence context for set functors), Theorem 3.5 and Example 3.6 p. 10 (context only), Definition 4.3 p. 18 (locally adopted canonical fixed point), and reference [43] p. 78. **The journal version was not read**; these are preprint page numbers, not journal pages.
- [@lambek1968fixpoint], *A Fixpoint Theorem for Complete Categories* (1968), §2 Lemma 2.2, printed p. 153 and proof p. 154, in the GDZ scan: a terminal coalgebra has an invertible structure map; this does not assert the converse. The survey cites Lambek for the initial-algebra counterpart.

The sources anchor the definitions and general results. The six statements below are **local reproduction obligations**, not attributed as a worked theorem about this exact product functor in those sources. The maintainer recorded source-locator verification in [PR #106](https://github.com/cdcavell/RCDS/pull/106#issuecomment-7775401356). This is not independent review of the mathematical derivations. Preserve the [preparation search record and limitations](../rcds-003-preliminary-definitions.md#search-record-and-stopping-point).

## Proof obligations

Every obligation is **Open** at activation. The proposed statements must be proved, corrected or refuted in [issue #103](https://github.com/cdcavell/RCDS/issues/103); no outcome is inferred from the planning record.

| ID | Proposed statement to prove or refute | Status | Evidence / required checks |
| --- | --- | --- | --- |
| P1 | $P$ is an endofunctor on $\mathbf{Set}$. | Open | Type $P(f)$; verify Cartesian-product mediating property, $P(\mathrm{id})=\mathrm{id}$ and $P(g\circ f)=P(g)\circ P(f)$. |
| P2 | $(\varnothing,e)$ with $e:P(\varnothing)\to\varnothing$ is an initial $P$-algebra. | Open | Prove existence and uniqueness of the algebra morphism to **every** $P$-algebra, including the compatibility equation and empty conventions. |
| P3 | $(1,t)$ with $t:1\to P(1)$ and $t(*)=(*,*)$ is a terminal $P$-coalgebra. | Open | Prove existence and uniqueness of the coalgebra morphism from **every** $P$-coalgebra; check compatibility and relate the invertible map to Lambek's Lemma without asserting its converse. |
| P4 | A finite set admits a bijection $X\to P(X)$ exactly when $\lvert X\rvert$ is 0 or 1. | Open | Establish the finite cardinality condition and both boundary cases. |
| P5 | The inverse of the specified Cantor pairing is a bijective $c:\mathbb N\to P(\mathbb N)$; $(\mathbb N,c^{-1})$ is not initial and $(\mathbb N,c)$ is not terminal. | Open | Prove pairing bijectivity or verify a checked source; show non-universality via appropriate uniqueness of initial/terminal structures, not simply by invertibility. |
| P6 | $P$ has no canonical fixed point **under the adopted Definition 4.3**. | Open | Derive from P2, P3 and uniqueness up to compatible isomorphism; verify the incompatible carriers and state the definition's scope. |

**Planned validation and negative outcomes.** Check the empty and singleton cases and a two-element set for P4; check the specified natural-number witness and both inverse identities for P5; distinguish the universal properties in P2 and P3 from invertibility, including non-invertible structure maps in the quantified classes; and test P6 against the adopted definition, not against an assumed coincidence of carriers. These are planned checks, not mathematical results. If a proposed statement fails, retain its formulation and record the precise failed hypothesis, counterexample or source-locator gap in the record rather than changing the category or functor to force a positive outcome.

**Stop rule:** Stop after disposition of P1–P6 and exact examples/counterexamples, or upon a recorded failure. A new category, functor, theorem, interpretation or computational artifact requires a separate maintainer scope decision.

## Computational artifacts

None authorized or produced at activation. Any later finite illustration requires separate authorization, must follow the repository's C# engine policy, and cannot establish universal quantifiers by bounded enumeration. [Interactive Laboratory issue #105](https://github.com/cdcavell/RCDS/issues/105) is downstream of the mathematical work and has its own gate.

## Results

None yet. No mathematical proof, classification, original theorem, accepted conclusion or independent validation is claimed by creating this record.

## Counterexamples and failed approaches

None yet. Preserve any failures and counterexamples with hypotheses, witnesses and revision history; do not silently replace a failed claim.

## Limitations and open steps

- The scope is **Set** and the single product functor $P$, not all categories, all fixed points or the RCDS programme as a whole.
- The general classification of infinite carriers, choice-dependent cardinal arithmetic, recursive chains, limits, colimits and additional functors are excluded.
- Initiality, terminality and canonicality cannot be inferred from a mere object-level bijection or invertible structure map.
- No RCDS-005 result is imported. Its even/odd unfolding is motivation only and remains provisional pending [#21](https://github.com/cdcavell/RCDS/issues/21). RCDS-006 independent review [#89](https://github.com/cdcavell/RCDS/issues/89) is separate.
- No causal, temporal, cosmological, philosophical or physical inference is authorized.
- Independent mathematical review is outstanding under [#104](https://github.com/cdcavell/RCDS/issues/104).

## Review status

| Part | Reviewer | Date | Outcome |
| --- | --- | --- | --- |
| Primary-source locator preparation | Christopher D. Cavell (maintainer), with AI-assisted preparation | 2026-12-16 | Maintainer recorded locator verification on PR #106; not an independent mathematical review. |
| Activation decision and initial record | Christopher D. Cavell (authorization); Microsoft 365 Copilot (AI-assisted drafting) | 2026-12-16 | Scope authorized; P1–P6 open; no proof reviewed. |
| Activation record and synchronization review (PR #109) | OpenAI ChatGPT (AI-assisted review) | 2026-12-16 | Checked scope and source/authorization traceability; clarified typing, the existing witness and validation plan. No proof or independent mathematical review. |
| Independent mathematical review | Not assigned; tracked in #104 | Not started | Pending. |

## Manuscript sections

None. No working-paper integration authorized by activation.

## Revision history

| Date | Change |
| --- | --- |
| 2026-12-16 | Maintainer authorized activation and adopted Adámek–Milius–Moss Definition 4.3 as the local canonical-fixed-point convention. Initial authoritative record drafted with Microsoft 365 Copilot assistance, based on merged PR #106 and issue #101. All obligations remain open; activation takes effect in the register upon merge of the activation PR. |
| 2026-12-16 | Status synchronization before merge of PR #109, with AI assistance (Anthropic Claude) at the maintainer's request: the Status field now gives the register wording *Active: bounded reproduction (issue #103)*; issue and pull-request links that pointed to a placeholder domain now point to github.com; the cardinality bars in P4 are written as `\lvert X\rvert` so that the Markdown table row is not split. No definition, source, scope, obligation statement or status, or review outcome changed. |
| 2026-12-16 | PR #109 follow-up with OpenAI ChatGPT assistance at the maintainer's request: linked the explicit authorization, made the already selected Cantor-pairing witness and types explicit, and recorded the planned edge cases and negative-outcome criteria. All six obligations remain open; no scope, definition of canonicality, mathematical result or independent review outcome changed. |
| 2026-12-16 | Activation took effect: the maintainer merged PR #109 into `main` on 2026-12-16 (squash commit `ec9435e`), so the register entry *Active: bounded reproduction (issue #103)* now applies. This entry, written with AI assistance (Anthropic Claude) at the maintainer's request, records the merge and completes activation gate [issue #102](https://github.com/cdcavell/RCDS/issues/102). No definition, scope, obligation statement or status, or review outcome changed; P1–P6 remain open. |
