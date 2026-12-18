# RCDS-003: Endofunctor fixed points

| Field | Value |
| --- | --- |
| Status | Active: open for independent review ([Issue #104](https://github.com/cdcavell/RCDS/issues/104)); bounded draft reproduction completed ([Issue #103](https://github.com/cdcavell/RCDS/issues/103)) |
| Classification | Draft arguments for P1–P6 and the planned validation cases, all provisional; no independently validated finding. By part (details in [Results](#results)): *Derived from local definitions*: P1, P2, P3, P6 and the P4 boundary cases. *Provisional reproductions (independent check pending)*: finite-counting lemmas F1–F2 and Cantor-pairing bijectivity in P5; the $n\ge2$ direction of P4 is a deduction using F1–F2. Lookup L1 located sources, and the maintainer verified the L1 locators and their applicability on 2026-12-16 ([issue #103 disposition](https://github.com/cdcavell/RCDS/issues/103#issuecomment-7780050118)); independent scrutiny remains pending under [issue #104](https://github.com/cdcavell/RCDS/issues/104). *Counterexample*: the P5 witnesses that $(\mathbb N,q)$ is not initial and $(\mathbb N,c)$ is not terminal, which also refute the converse of Lambek's lemma for $P$. |
| Contributors | Christopher D. Cavell (maintainer and activation authority); Microsoft 365 Copilot (AI-assisted initial record drafting); Anthropic Claude (AI-assisted status synchronization and record corrections, PR #109; issue #103 draft derivations, validation cases and argument check; recording the maintainer's L1 verification, PR #112); OpenAI ChatGPT (AI-assisted activation-record and synchronization review, PR #109; draft argument review and source lookup L1, PR #111; verification-record review and traceability corrections, PR #112) |
| Review | Issue #103 draft derivations written and AI-checked; not independently mathematically reviewed; independent review requested under [issue #104](https://github.com/cdcavell/RCDS/issues/104); draft execution issue #103 closed as completed on 2026-12-16 |

## Question

For the category **Set** of sets and functions and the specified endofunctor $P(X)=X\times X$, which fixed points have initial-algebra or terminal-coalgebra universal properties, and does a canonical fixed point exist under the locally adopted definition? A negative result is acceptable. This is one bounded mathematical reproduction, not a model of causality, spacetime, emergent time or the whole RCDS programme.

The maintainer [explicitly authorized activation on **2026-12-16**](https://github.com/cdcavell/RCDS/issues/102#issuecomment-7777527552), adopted **Definition 4.3** of Adámek, Milius and Moss as the **local** canonical-fixed-point convention for RCDS-003, and requested this record. The source and proposed target are documented in the [issue #101 preparation record](../rcds-003-preliminary-definitions.md#issue-101-preparation-record-2026-12-16), merged through [PR #106](https://github.com/cdcavell/RCDS/pull/106). [Issue #102](https://github.com/cdcavell/RCDS/issues/102) tracks the activation change; [issue #103](https://github.com/cdcavell/RCDS/issues/103) tracks mathematical reproduction; [issue #104](https://github.com/cdcavell/RCDS/issues/104) tracks independent review.

## Definitions and assumptions

**Chosen setting.** $\mathbf{Set}$ has sets (not proper classes) as objects and functions with specified domain and codomain as arrows; equality of functions requires agreement on all inputs and the same source and target. Composition and identities are ordinary function composition and identity functions. Use the Cartesian product $X\times X$ with ordered pairs and projections. The proposed product universal property is an explicit verification target: for any $u,v:Z\to X$, the map $z\mapsto(u(z),v(z))$ is the unique map with the specified projections.

**Candidate endofunctor.** $P(X)=X\times X$ and $P(f)=f\times f$, where $(f\times f)(x,y)=(f(x),f(y))$. Identity and composition preservation were open obligations at activation, not assumptions; see the provisional [P1 derivation](#p1-the-product-functor-is-an-endofunctor).

**Fixed point.** A specified set $D$ and a specified bijection $\delta:D\to P(D)$; equivalently an isomorphism in $\mathbf{Set}$. It supplies a coalgebra $(D,\delta)$ and inverse algebra $(D,\delta^{-1})$. This does not alone establish either universal property.

**Algebra and coalgebra.** A $P$-algebra is $(A,a)$ with $a:P(A)\to A$; a $P$-coalgebra is $(B,b)$ with $b:B\to P(B)$. An algebra morphism from $(A,a)$ to $(A',a')$ is a function $h:A\to A'$ with $h\circ a=a'\circ P(h)$; a coalgebra morphism from $(B,b)$ to $(B',b')$ is a function $k:B\to B'$ with $b'\circ k=P(k)\circ b$. Initiality and terminality quantify over **all** corresponding algebras and coalgebras, not merely fixed points or finite examples.

**Canonical fixed point (adopted local convention).** Following [@adamek2018fixedpoints, Definition 4.3, p. 18 in the authors' preprint], an initial algebra whose inverse structure map is a terminal coalgebra. This is the operative convention **for this RCDS-003 target only**, not a definition imposed on RCDS-001, -002, -004, -005, -006 or -007. Its existence for $P$ was an open obligation at activation, not a presupposition; see the provisional [P6 derivation](#p6-no-canonical-fixed-point-under-definition-43).

Write $0=\varnothing$, $1=\{*\}$ and $\mathbb N=\{0,1,2,\ldots\}$. For the witness in P5, retain the exact candidate from the preparation record: the Cantor pairing $q:P(\mathbb N)\to\mathbb N$, $q(m,n)=\tfrac{1}{2}(m+n)(m+n+1)+n$. Its proposed inverse is $c:\mathbb N\to P(\mathbb N)$; bijectivity and both inverse identities must be established under P5 before relying on them. All proposed maps must be typed in the chosen category. No choice principle or classification of all infinite fixed-point carriers is assumed.

## Prior literature

- [@adamek2018fixedpoints], *Fixed Points of Functors*, authors' preprint dated 24 October 2017: §2 pp. 3–4 (fixed points, initial algebras and terminal coalgebras), Theorem 2.10 p. 8 (existence context for set functors), Theorem 3.5 and Example 3.6 p. 10 (context only), Definition 4.3 p. 18 (locally adopted canonical fixed point), and reference [43] p. 78. **The journal version was not read**; these are preprint page numbers, not journal pages.
- [@lambek1968fixpoint], *A Fixpoint Theorem for Complete Categories* (1968), §2 Lemma 2.2, printed p. 153 and proof p. 154, in the GDZ scan: a terminal coalgebra has an invertible structure map; this does not assert the converse. The survey cites Lambek for the initial-algebra counterpart.

- [@hammack2018bookofproof], *Book of Proof*, third edition, revision 3.4 (copyright 2018): §12.3, p. 233, function form of the pigeonhole principle (F1); §3.2, Fact 3.1, p. 69, multiplication principle applied to two independent coordinates (F2, with the empty case handled separately). The author's PDF text was checked for lookup L1 on 2026-12-16.
- [@gallierquaintance2025computation], *Introduction to the Theory of Computation*, notes dated 9 April 2025: §4.1, Definition 4.1, p. 124 and Theorem 4.1, p. 125 (Cantor pairing and its bijectivity). Their convention is $J(x,y)=T(x+y)+x$, so the chosen $q(m,n)=J(n,m)$ uses the coordinate swap, itself a bijection. Their proof sketch uses a different inverse derivation; the local diagonal/remainder proof is retained. The authors' PDF text was checked for lookup L1 on 2026-12-16; these are secondary expository references, not a historical priority investigation.

The maintainer verified these L1 locators and their applicability to F1, F2 and Cantor-pairing bijectivity on 2026-12-16, including the coordinate swap $q(m,n)=J(n,m)$ ([issue #103 reference comment](https://github.com/cdcavell/RCDS/issues/103#issuecomment-7779855558); [disposition](https://github.com/cdcavell/RCDS/issues/103#issuecomment-7780050118)). This is maintainer source verification, not independent review of the derivations.

The sources anchor the definitions and general results. The six statements below are **local reproduction obligations**, not attributed as a worked theorem about this exact product functor in those sources. The maintainer recorded source-locator verification in [PR #106](https://github.com/cdcavell/RCDS/pull/106#issuecomment-7775401356). This is not independent review of the mathematical derivations. Preserve the [preparation search record and limitations](../rcds-003-preliminary-definitions.md#search-record-and-stopping-point).

## Proof obligations

At activation every obligation was **Open** and no proof was included; the statements were to be proved, corrected or refuted in [issue #103](https://github.com/cdcavell/RCDS/issues/103). Issue #103 adds draft arguments and exact validation cases in [Results](#results); independent review remains outstanding under [issue #104](https://github.com/cdcavell/RCDS/issues/104).

| ID | Proposed statement to prove or refute | Status | Evidence / required checks |
| --- | --- | --- | --- |
| P1 | $P$ is an endofunctor on $\mathbf{Set}$. | Argument drafted; independent review pending | [P1 derivation](#p1-the-product-functor-is-an-endofunctor). Planned check at activation: Type $P(f)$; verify Cartesian-product mediating property, $P(\mathrm{id})=\mathrm{id}$ and $P(g\circ f)=P(g)\circ P(f)$. |
| P2 | $(\varnothing,e)$ with $e:P(\varnothing)\to\varnothing$ is an initial $P$-algebra. | Argument drafted; independent review pending | [P2 derivation](#p2-the-empty-algebra-is-initial). Planned check at activation: Prove existence and uniqueness of the algebra morphism to **every** $P$-algebra, including the compatibility equation and empty conventions. |
| P3 | $(1,t)$ with $t:1\to P(1)$ and $t(*)=(*,*)$ is a terminal $P$-coalgebra. | Argument drafted; independent review pending | [P3 derivation](#p3-the-one-point-coalgebra-is-terminal). Planned check at activation: Prove existence and uniqueness of the coalgebra morphism from **every** $P$-coalgebra; check compatibility and relate the invertible map to Lambek's Lemma without asserting its converse. |
| P4 | A finite set admits a bijection $X\to P(X)$ exactly when $\lvert X\rvert$ is 0 or 1. | Argument drafted; independent review pending | [P4 derivation](#p4-finite-fixed-points). Planned check at activation: Establish the finite cardinality condition and both boundary cases. F1–F2 source locators recorded under L1 and verified by the maintainer; independent check pending. |
| P5 | The inverse of the specified Cantor pairing is a bijective $c:\mathbb N\to P(\mathbb N)$; $(\mathbb N,c^{-1})$ is not initial and $(\mathbb N,c)$ is not terminal. | Argument drafted; independent review pending | [P5 derivation](#p5-the-cantor-pairing-fixed-point-on-the-natural-numbers). Planned check at activation: Prove pairing bijectivity or verify a checked source; show non-universality via appropriate uniqueness of initial/terminal structures, not simply by invertibility. Pairing bijectivity source located under L1 and verified by the maintainer; independent check pending. |
| P6 | $P$ has no canonical fixed point **under the adopted Definition 4.3**. | Argument drafted; independent review pending | [P6 derivation](#p6-no-canonical-fixed-point-under-definition-43). Planned check at activation: Derive from P2, P3 and uniqueness up to compatible isomorphism; verify the incompatible carriers and state the definition's scope. |

**Planned validation and negative outcomes.** Check the empty and singleton cases and a two-element set for P4; check the specified natural-number witness and both inverse identities for P5; distinguish the universal properties in P2 and P3 from invertibility, including non-invertible structure maps in the quantified classes; and test P6 against the adopted definition, not against an assumed coincidence of carriers. These were the planned checks at activation; their provisional dispositions are recorded below. If a proposed statement fails, retain its formulation and record the precise failed hypothesis, counterexample or source-locator gap in the record rather than changing the category or functor to force a positive outcome.

**Stop rule:** Stop after disposition of P1–P6 and exact examples/counterexamples, or upon a recorded failure. A new category, functor, theorem, interpretation or computational artifact requires a separate maintainer scope decision.

## Computational artifacts

None authorized or produced at activation, and none produced by issue #103; all derivations are symbolic. Any later finite illustration requires separate authorization, must follow the repository's C# engine policy, and cannot establish universal quantifiers by bounded enumeration. [Interactive Laboratory issue #105](https://github.com/cdcavell/RCDS/issues/105) is downstream of the mathematical work and has its own gate.

Stage 4 ([PR #114](https://github.com/cdcavell/RCDS/pull/114)) provides the separately authorized educational illustration under #105: the [RCDS-003 fixed-point explorer](../software-laboratory.md#rcds-003-fixed-point-explorer-issue-105), with its [C# computational component](../../src/RCDS.Core/Rcds003/) and [core tests](../../tests/RCDS.Core.Tests/Rcds003/). It checks finite function tables, morphism equations, fixed-point censuses on carriers of size 0–4, and selected Cantor-pairing values (N ≤ 10¹², m and n ≤ 10⁶, K ≤ 30). These computations illustrate the existing arguments and validation cases; they do not establish universal quantifiers, replace symbolic proofs, or constitute independent mathematical review under [#104](https://github.com/cdcavell/RCDS/issues/104).

## Results

### Draft derivations (issue #103, 2026-12-16)

The arguments below are the output of the authorized reproduction. They were written and checked for logical consistency by Anthropic Claude (AI) at the maintainer's request. They are provisional, not independently reviewed and not accepted research findings. The activation record contained only proposed statements; its original open status is kept in the revision history.

**Local premises used throughout.** Besides the definitions above, the derivations use only the following conventions of the chosen setting, each recorded as a choice.

- **C1 (ordered pairs).** $(a,b)=(a',b')$ exactly when $a=a'$ and $b=b'$; $X\times X$ is the set of all ordered pairs of elements of $X$, with projections $\pi_1(x,y)=x$ and $\pi_2(x,y)=y$.
- **C2 (functions).** A function $f:X\to Y$ assigns to each element of $X$ exactly one element of $Y$; two functions with the same source and target are equal when they agree on every input (the record's definition of $\mathbf{Set}$).
- **C3 (finite size).** A set $X$ has size $n\in\mathbb N$ when there is a bijection $[n]\to X$, where $[n]=\{1,\ldots,n\}$ and $[0]=\varnothing$. This convention is introduced here for P4; the activation record did not define finiteness.
- Ordinary arithmetic and induction on $\mathbb N$.

Three consequences of C2 are used repeatedly. **(E1)** For every set $A$ there is exactly one function $\varnothing\to A$, the empty function $!_A$: it exists because the condition on inputs is vacuous, and any two such functions agree on all (no) inputs. **(E2)** If $A$ is nonempty there is no function $A\to\varnothing$, because an element of $A$ would need a value in $\varnothing$. **(E3)** For every set $B$ there is exactly one function $B\to1$, the constant map $!^B$, because $*$ is the only available value. In particular, any two functions with the same source and a one-element target are equal.

### P1. The product functor is an endofunctor

*Product property.* Let $u,v:Z\to X$ and put $\langle u,v\rangle(z)=(u(z),v(z))$. This is a function $Z\to X\times X$, and $\pi_1\circ\langle u,v\rangle=u$, $\pi_2\circ\langle u,v\rangle=v$ by evaluation. If $h:Z\to X\times X$ also satisfies $\pi_1\circ h=u$ and $\pi_2\circ h=v$, then for each $z$ the pair $h(z)$ has first component $u(z)$ and second component $v(z)$, so $h(z)=(u(z),v(z))$ by C1, and $h=\langle u,v\rangle$ by C2.

*Typing.* For $f:X\to Y$, $P(f)=f\times f$ sends $(x,y)\in X\times X$ to $(f(x),f(y))\in Y\times Y$, so $P(f):P(X)\to P(Y)$. Equivalently $P(f)=\langle f\circ\pi_1,f\circ\pi_2\rangle$, the unique map with those projections.

*Identities.* $P(\mathrm{id}_X)(x,y)=(x,y)$ for every pair, so $P(\mathrm{id}_X)=\mathrm{id}_{P(X)}$ by C2.

*Composition.* For $f:X\to Y$ and $g:Y\to Z$,
$$
P(g\circ f)(x,y)=(g(f(x)),g(f(y)))=P(g)(f(x),f(y))=\bigl(P(g)\circ P(f)\bigr)(x,y),
$$
so $P(g\circ f)=P(g)\circ P(f)$, with both sides typed $X\times X\to Z\times Z$.

Consequence used later: $P$ sends bijections to bijections, because $P(f^{-1})\circ P(f)=P(\mathrm{id})=\mathrm{id}$ and likewise in the other order.

Classification: *derived from local definitions* C1, C2 and the record's definition of $\mathbf{Set}$, by evaluation and equality only. No external theorem is applied. No novelty is claimed.

### P2. The empty algebra is initial

By C1, $P(\varnothing)=\varnothing\times\varnothing=\varnothing$, since a pair needs a first component. So $e:P(\varnothing)\to\varnothing$ is a function $\varnothing\to\varnothing$; by E1 it exists and is unique, and $e=\mathrm{id}_\varnothing$, so it is invertible with $e^{-1}=\mathrm{id}_\varnothing$.

Let $(A,a)$ be **any** $P$-algebra, $a:A\times A\to A$, with no condition on $a$ (it need not be injective, surjective or invertible, and $A$ may be empty). An algebra morphism $(\varnothing,e)\to(A,a)$ is a function $h:\varnothing\to A$ with $h\circ e=a\circ P(h)$. Both sides are functions $\varnothing\to A$: on the left $e:\varnothing\to\varnothing$ and $h:\varnothing\to A$; on the right $P(h):\varnothing\to A\times A$ and $a:A\times A\to A$. By E1 they are equal, so $h=!_A$ satisfies the equation. By E1 again, $!_A$ is the only function $\varnothing\to A$ at all, so the morphism is unique. Hence $(\varnothing,e)$ is initial.

Classification: *derived from local definitions* (C1, C2 through E1, and the definitions of algebra and morphism). No external theorem is applied; in particular Lambek's lemma is not used. No novelty is claimed.

### P3. The one-point coalgebra is terminal

$P(1)=\{(*,*)\}$ has exactly one element, so $t(*)=(*,*)$ is the only function $1\to P(1)$, and it is a bijection with inverse $(*,*)\mapsto*$.

Let $(B,b)$ be **any** $P$-coalgebra, $b:B\to B\times B$, again with no condition on $b$ and $B$ possibly empty. A coalgebra morphism $(B,b)\to(1,t)$ is a function $k:B\to1$ with $t\circ k=P(k)\circ b$. Both sides are functions $B\to P(1)$, a one-element set, so they are equal by E3 applied to $P(1)$. Hence $k=!^B$ is a morphism, and it is the only function $B\to1$ by E3, so the morphism is unique. Hence $(1,t)$ is terminal.

*Relation to Lambek.* [@lambek1968fixpoint, Lemma 2.2, p. 153] says that the structure map of a terminal coalgebra is invertible. Here $t$ is invertible, as that lemma requires; the invertibility was checked directly above and the lemma was not used to prove terminality. The converse (an invertible structure map makes a coalgebra terminal) is not asserted; P5 shows it fails for $P$.

Classification: *derived from local definitions* (C1, C2 through E3, and the definitions of coalgebra and morphism). The comparison with Lambek's lemma is a consistency remark, not part of the proof. No novelty is claimed.

### P4. Finite fixed points

**Lemma F1 (no injection from a larger finite set).** If $m>n$ there is no injection $[m]\to[n]$. *Proof by induction on $n$.* For $n=0$, $[m]$ is nonempty and E2 gives no function at all. Assume the claim for $n$ and let $f:[m]\to[n+1]$ be injective with $m>n+1$. If $n+1$ is not a value of $f$, then $f$ is an injection $[m]\to[n]$ with $m>n$, contrary to the hypothesis. Otherwise $f(k)=n+1$ for exactly one $k$ (injectivity); composing $f$ with the permutation of $[m]$ swapping $k$ and $m$ (the identity when $k=m$) gives an injection $f'$ with $f'(m)=n+1$, and its restriction to $[m-1]$ takes values in $[n]$ and is injective, again with $m-1>n$. Contradiction.

**Lemma F2 (size of $X\times X$).** If $X$ has size $n$ then $X\times X$ has size $n^2$. *Proof.* If $n=0$ then $X=\varnothing$ and $X\times X=\varnothing$, which has size $0$. If $n\ge1$, the map $[n]\times[n]\to[n^2]$, $(i,j)\mapsto(i-1)n+j$, has inverse $k\mapsto\bigl(\lfloor (k-1)/n\rfloor+1,\ ((k-1)\bmod n)+1\bigr)$ by division with remainder of $k-1$ by $n$, so it is a bijection. If $\beta:[n]\to X$ is a bijection, then $P(\beta):[n]\times[n]\to X\times X$ is a bijection by P1, and composing gives a bijection $[n^2]\to X\times X$.

**P4.** Let $X$ have size $n$. If $n=0$, $P(\varnothing)=\varnothing$ and $\mathrm{id}_\varnothing$ is a bijection $X\to P(X)$. If $n=1$, say $X=\{x\}$, then $P(X)=\{(x,x)\}$ and $x\mapsto(x,x)$ is a bijection. If $n\ge2$, suppose $\delta:X\to X\times X$ were a bijection. With the bijections of C3 and F2 it would give a bijection $[n]\to[n^2]$, whose inverse is an injection $[n^2]\to[n]$ with $n^2>n$ (since $n^2-n=n(n-1)>0$), contrary to F1. So a finite set admits a bijection $X\to P(X)$ exactly when its size is 0 or 1, as proposed.

*Two-element check.* For $X=\{x,y\}$ with $x\ne y$, $P(X)$ has the four distinct elements $(x,x),(x,y),(y,x),(y,y)$ by C1, and any function $X\to P(X)$ has at most two values, so none is surjective. This agrees with the general argument and does not depend on F1.

Classification: the boundary cases $n=0$, $n=1$ and the two-element check are *derived from local definitions*. F1 is the pigeonhole principle and F2 is the product rule for finite sets, both standard named results. Their arguments are written out completely above, but under the [claim classification](../research-methodology.md#claim-classification) a standard named property is not *derived from local definitions*. Lookup L1 located the function form of the pigeonhole principle ([@hammack2018bookofproof, §12.3, p. 233]) and the multiplication principle ([@hammack2018bookofproof, §3.2, Fact 3.1, p. 69]). The maintainer verified these locators and their applicability on 2026-12-16 ([#103 disposition](https://github.com/cdcavell/RCDS/issues/103#issuecomment-7780050118)). F1 and F2 are thus *provisional reproductions*, pending the independent check required by the methodology; F2 specializes the multiplication principle to ordered pairs and includes a separate empty case. The $n\ge2$ direction of P4 is a deduction using these source-bearing lemmas, not an independently validated reproduction of a fixed-point theorem. No originality is claimed.

### P5. The Cantor-pairing fixed point on the natural numbers

**Bijectivity.** Write $T(s)=s(s+1)/2$. It is a natural number because one of $s$ and $s+1$ is even. $T(0)=0$ and $T(s+1)=T(s)+s+1$, so $T$ is strictly increasing and $T(s)\ge s$ for all $s$ (induction). The specified pairing is $q(m,n)=T(m+n)+n$.

*Lemma C (unique diagonal).* For each $N\in\mathbb N$ there is exactly one $s\in\mathbb N$ with $T(s)\le N<T(s+1)$. Existence: $T(0)=0\le N$, and $T(s)\le N$ forces $s\le N$, so there is a largest $s$ with $T(s)\le N$, and then $N<T(s+1)$. Uniqueness: if $s<s'$ both qualify, then $T(s+1)\le T(s')\le N<T(s+1)$, a contradiction.

Define $c(N)=(s-r,\ r)$, where $s$ is given by Lemma C and $r=N-T(s)$. Since $N<T(s)+s+1$, $r\le s$, so $s-r\in\mathbb N$ and $c:\mathbb N\to\mathbb N\times\mathbb N=P(\mathbb N)$ is a function.

- $q\circ c=\mathrm{id}_{\mathbb N}$: $q(s-r,r)=T(s)+r=N$.
- $c\circ q=\mathrm{id}_{P(\mathbb N)}$: given $(m,n)$, put $s=m+n$ and $N=T(s)+n$. Since $0\le n\le s$, $T(s)\le N\le T(s)+s<T(s+1)$, so Lemma C returns this $s$, $r=n$ and $c(N)=(s-n,n)=(m,n)$.

So $c$ is a bijection with inverse $q$, and $(\mathbb N,c)$ is a fixed point of $P$, with coalgebra $(\mathbb N,c)$ and algebra $(\mathbb N,q)$, $q=c^{-1}$. First values: $c(0)=(0,0)$, $c(1)=(1,0)$, $c(2)=(0,1)$, $c(3)=(2,0)$, $c(4)=(1,1)$, $c(5)=(0,2)$; each satisfies $q(c(N))=N$ by direct substitution.

**$(\mathbb N,q)$ is not an initial algebra.** Initiality requires an algebra morphism from $(\mathbb N,q)$ to every algebra, in particular to $(\varnothing,e)$. That would be a function $\mathbb N\to\varnothing$, which E2 rules out because $0\in\mathbb N$. This uses an explicit target algebra, not the uniqueness of initial algebras up to isomorphism.

**$(\mathbb N,c)$ is not a terminal coalgebra.** Terminality requires that from every coalgebra there be **exactly one** morphism into $(\mathbb N,c)$. Take the source $(\mathbb N,c)$ itself. The identity is a morphism, since $c\circ\mathrm{id}=c=P(\mathrm{id})\circ c$ by P1. The constant map $z(N)=0$ is also a morphism: $c(z(N))=c(0)=(0,0)$ and $P(z)(c(N))=(z(m),z(n))=(0,0)$ where $c(N)=(m,n)$. Since $\mathrm{id}(1)=1\ne0=z(1)$, there are two distinct morphisms, and uniqueness fails. This uses an explicit witness pair, not the uniqueness of terminal coalgebras up to isomorphism.

*Bearing on Lambek's lemma.* $c$ is invertible but $(\mathbb N,c)$ is not terminal, and $q$ is invertible but $(\mathbb N,q)$ is not initial. So for $P$ on $\mathbf{Set}$, an invertible structure map does not imply either universal property. This is consistent with [@lambek1968fixpoint, Lemma 2.2], which asserts only the forward direction.

Classification: the bijectivity of the Cantor pairing is a standard named result. Lookup L1 located [@gallierquaintance2025computation, Definition 4.1, p. 124 and Theorem 4.1, p. 125], whose pairing uses the swapped coordinate, $q(m,n)=J(n,m)$; the maintainer verified this locator and the convention adjustment on 2026-12-16 ([#103 disposition](https://github.com/cdcavell/RCDS/issues/103#issuecomment-7780050118)). The proof above is a *provisional reproduction* of bijectivity after this explicit convention adjustment, pending independent check, not *derived from local definitions*. Given bijectivity, the two non-universality arguments are *counterexamples* built from explicit witnesses ($(\varnothing,e)$; the pair $\mathrm{id}$, $z$), using only E2, C1, C2 and P1. No originality is claimed.

### P6. No canonical fixed point under Definition 4.3

Under the local convention, a canonical fixed point is an algebra $(A,a)$ that is initial, whose structure map is invertible, and whose inverse coalgebra $(A,a^{-1})$ is terminal. Suppose $(A,a)$ were one.

- Initiality gives an algebra morphism $(A,a)\to(\varnothing,e)$, in particular a function $A\to\varnothing$, so $A=\varnothing$ by E2.
- Terminality gives a coalgebra morphism $(1,t)\to(A,a^{-1})$, in particular a function $1\to A$, so $A$ has an element.

These conclusions contradict each other, so $P$ has no canonical fixed point in this sense. The argument needs only the existence of the test objects $(\varnothing,e)$ and $(1,t)$; it does not need P2 and P3, and it does not use the uniqueness of initial or terminal objects up to isomorphism. P2 and P3 explain the situation: the initial algebra and the terminal coalgebra both exist, but on the carriers $\varnothing$ and $1$, which admit no bijection. In particular $(1,t^{-1})$ is not an initial algebra (no function $1\to\varnothing$) and $(\varnothing,e^{-1})$ is not a terminal coalgebra (no function $1\to\varnothing$).

*Scope of the conclusion.* The result depends on the adopted convention. It says nothing about other notions of canonical fixed point, other categories (for example ones where the empty set is excluded or where initial algebras and terminal coalgebras are known to coincide) or other functors. The wording of Definition 4.3 is taken from this record and the maintainer-verified locator; this derivation did not re-read the preprint.

Classification: *derived from local definitions* (the adopted convention, the definitions of algebra, coalgebra and morphism, and E2). No external theorem is applied. No novelty is claimed.

## Counterexamples and failed approaches

### Exact validation cases (issue #103)

These are symbolic checks with explicit witnesses, not executions of finite tests or computational evidence. All are provisional pending independent review. They are the cases planned at activation; no new target is introduced.

1. **Empty, singleton and two-element sets (P4).** $\varnothing$ and $\{x\}$ admit bijections to $P(X)$; $\{x,y\}$ does not (two values cannot cover four pairs).
2. **Natural-number witness (P5).** Both inverse identities $q\circ c=\mathrm{id}_{\mathbb N}$ and $c\circ q=\mathrm{id}_{P(\mathbb N)}$ are proved, and the first six values are listed. $(\mathbb N,c)$ is an infinite fixed point, so the finiteness hypothesis in P4 matters: without it, carriers other than $\varnothing$ and $1$ occur.
3. **Non-invertible structure maps in the quantified classes (P2, P3).** The universal properties were proved for arbitrary structure maps, not only for fixed points. Examples: for distinct $x,y$, the algebra $(\{x,y\},\pi_1)$ with $\pi_1(u,v)=u$ is not injective, and the empty function is still its unique morphism from $(\varnothing,e)$; the coalgebra $(\{x,y\},d)$ with $d(u)=(u,u)$ is not surjective, and the constant map is still its unique morphism to $(1,t)$. The empty coalgebra $(\varnothing,!)$ is included, with unique morphism $!_1$ to $(1,t)$.
4. **Invertibility without universality (P5, P6).** $(\mathbb N,c)$, $(\mathbb N,q)$, $(1,t^{-1})$ and $(\varnothing,e^{-1})$ all have invertible structure maps, but neither $(\mathbb N,q)$ nor $(1,t^{-1})$ is initial, and neither $(\mathbb N,c)$ nor $(\varnothing,e^{-1})$ is terminal. Invertibility is therefore not a substitute for initiality or terminality for this functor; this is a counterexample to the converse of Lambek's lemma for $P$, not to the lemma.

### Failed approach: testing terminality against the one-point coalgebra alone

A first attempt to refute terminality of $(\mathbb N,c)$ counted the morphisms from $(1,t)$. A morphism $k:1\to\mathbb N$ must satisfy $c(k(*))=(k(*),k(*))$, that is $q(N,N)=N$ for $N=k(*)$. Since $q(N,N)=T(2N)+N$, this means $T(2N)=0$, so $N=0$. There is **exactly one** such morphism, so this test does not refute terminality. Terminality quantifies over all coalgebras, and the refutation above uses the source $(\mathbb N,c)$ instead. The failed test is kept because it shows that checking a single convenient coalgebra is not enough.

### Draft conclusion and stopping point

Within the authorized scope the six proposed statements are supported by the draft arguments, with no statement corrected or refuted: $P$ is an endofunctor on $\mathbf{Set}$; $(\varnothing,e)$ is an initial algebra and $(1,t)$ a terminal coalgebra; the finite fixed-point carriers are exactly those of size 0 and 1; the Cantor-pairing fixed point on $\mathbb N$ is neither initial nor terminal; and $P$ has no canonical fixed point under the adopted Definition 4.3. The result is negative for canonicality and standard in character. The finite-counting lemmas and Cantor-pairing bijectivity now have source locators from lookup L1, verified by the maintainer; their reproduction classifications remain provisional until independent scrutiny.

The AI-assisted check covered typing of every map, the empty conventions, the direction of every structure map and compatibility equation, the universal quantifiers of initiality and terminality, both inverse identities and every witness. No discrepancy requiring a changed hypothesis, category or functor was found. This is not independent mathematical review. Stop here; the maintainer has verified the L1 source locators under #103, and [issue #103](https://github.com/cdcavell/RCDS/issues/103), which tracked the bounded draft execution, was reconciled with this record and [closed as completed](https://github.com/cdcavell/RCDS/issues/103#issuecomment-7780396082) on 2026-12-16; independent scrutiny continues under [issue #104](https://github.com/cdcavell/RCDS/issues/104), not a second target.

## Limitations and open steps

- The scope is **Set** and the single product functor $P$, not all categories, all fixed points or the RCDS programme as a whole.
- The general classification of infinite carriers, choice-dependent cardinal arithmetic, recursive chains, limits, colimits and additional functors are excluded.
- Initiality, terminality and canonicality cannot be inferred from a mere object-level bijection or invertible structure map; P5 and the validation cases record this explicitly for $P$.
- **Lookup L1 (issue #103): source-location step completed by AI; maintainer verification recorded 2026-12-16.** Historical attempts on 2026-12-16: Halmos, *Naive Set Theory* (1960), on the Internet Archive, where the item was access-restricted and the download host was unreachable from the drafting assistant's environment; and Hammack, *Book of Proof*, third edition, whose download was not permitted in that environment. Neither was read during those attempts. In the PR #111 follow-up, OpenAI ChatGPT retrieved text from the [author's Hammack PDF](https://richardhammack.github.io/BookOfProof/Main.pdf) (revision 3.4, §12.3 p. 233 and §3.2 Fact 3.1 p. 69) and the [Gallier–Quaintance university-hosted notes](https://www.cis.upenn.edu/~cis5110/notes/tcbook-comp.pdf) (9 April 2025, §4.1 Definition 4.1 p. 124 and Theorem 4.1 p. 125). The three named results were located and matched as described in [Prior literature](#prior-literature); stop the bounded source-location pass here. No claim of historical priority or independent validation is made. On 2026-12-16 the maintainer verified these locators and their applicability, including the coordinate swap $q(m,n)=J(n,m)$ ([reference comment](https://github.com/cdcavell/RCDS/issues/103#issuecomment-7779855558); [disposition](https://github.com/cdcavell/RCDS/issues/103#issuecomment-7780050118)). This is source verification, not independent mathematical review: the independent reviewer still needs to check the arguments and classifications, and #104 remains open.
- No RCDS-005 result is imported. Its even/odd unfolding is motivation only and remains provisional pending [#21](https://github.com/cdcavell/RCDS/issues/21). RCDS-006 independent review [#89](https://github.com/cdcavell/RCDS/issues/89) is separate.
- No causal, temporal, cosmological, philosophical or physical inference is authorized.
- Independent mathematical review of P1–P6, the validation cases and their classifications is outstanding under [#104](https://github.com/cdcavell/RCDS/issues/104). Do not treat AI review as satisfying independent scrutiny.

## Review status

| Part | Reviewer | Date | Outcome |
| --- | --- | --- | --- |
| Primary-source locator preparation | Christopher D. Cavell (maintainer), with AI-assisted preparation | 2026-12-16 | Maintainer recorded locator verification on PR #106; not an independent mathematical review. |
| Activation decision and initial record | Christopher D. Cavell (authorization); Microsoft 365 Copilot (AI-assisted drafting) | 2026-12-16 | Scope authorized; P1–P6 open; no proof reviewed. |
| Activation record and synchronization review (PR #109) | OpenAI ChatGPT (AI-assisted review) | 2026-12-16 | Checked scope and source/authorization traceability; clarified typing, the existing witness and validation plan. No proof or independent mathematical review. |
| P1–P6, validation cases, claim classifications (issue #103) | Anthropic Claude | 2026-12-16 | AI-assisted drafting and argument check. The [draft derivations](#results), witnesses, failed approach and classifications were written and rechecked by the same assistant; no gap found. A Microsoft 365 Copilot review of PR #111 found the second coordinate of the F2 inverse ambiguously grouped; it now reads $((k-1)\bmod n)+1$. Not an independent check. |
| Draft arguments and L1 source lookup (PR #111) | OpenAI ChatGPT (AI-assisted review) | 2026-12-16 | Checked all six arguments, both inverse identities, F2 grouping, universal-property witnesses and scope. Located the named finite-counting and pairing results in the cited expository sources (PDF text, not page images); clarified the source mapping, historical status and validation wording. No mathematical statement changed; not independent human review. |
| L1 source locators (issue #103) | Christopher D. Cavell (maintainer) | 2026-12-16 | Verified the Hammack (§12.3 p. 233; §3.2 Fact 3.1 p. 69) and Gallier–Quaintance (§4.1 Definition 4.1 p. 124; Theorem 4.1 p. 125) locators and their applicability to F1, F2 and Cantor-pairing bijectivity, with the coordinate swap $q(m,n)=J(n,m)$ ([reference comment](https://github.com/cdcavell/RCDS/issues/103#issuecomment-7779855558); [disposition](https://github.com/cdcavell/RCDS/issues/103#issuecomment-7780050118)). Source verification only; not independent mathematical review of P1–P6. |
| L1 verification-record review (PR #112) | OpenAI ChatGPT (AI-assisted review) | 2026-12-16 | Compared the recorded locators, coordinate convention and maintainer verification against the reference and disposition comments on #103; clarified direct links and the remaining administrative step. Not independent mathematical review. |
| Independent mathematical review | Not assigned; tracked in #104 | Not started | Pending. Requested for P1–P6, the validation cases, the claim classifications and lookup L1. The [RCDS-003 review packet](../rcds-003-review-packet.md) identifies the exact alpha-5 snapshot and the full A–D review scope. |

**Review-gap note (2026-12-18, issue #104).** As of this date no independent human reviewer has reported under [issue #104](https://github.com/cdcavell/RCDS/issues/104); independent coverage remains pending and the gap is recorded as the issue's acceptance criteria require. No outcome, obligation, classification, status or review gate changes. Recorded with AI assistance (OpenAI ChatGPT) at the maintainer's request.

## Manuscript sections

- [Living preprint, §5](../paper/preprint.md#5-fixed-points-of-a-functor-rcds-003) and the matching rows of its [claim-evidence crosswalk](../paper/preprint.md#appendix-a-claim-evidence-crosswalk), revision 1 (2026-12-17, issue #131). The preprint is a provisional synthesis that cites this record; this record remains authoritative, and nothing in the preprint changes a definition, argument, classification, obligation status or review outcome here.

**Superseded 2026-12-17:** this entry read "None. No working-paper integration authorized by activation."

## Revision history

| Date | Change |
| --- | --- |
| 2026-12-16 | Maintainer authorized activation and adopted Adámek–Milius–Moss Definition 4.3 as the local canonical-fixed-point convention. Initial authoritative record drafted with Microsoft 365 Copilot assistance, based on merged PR #106 and issue #101. All obligations remain open; activation takes effect in the register upon merge of the activation PR. |
| 2026-12-16 | Status synchronization before merge of PR #109, with AI assistance (Anthropic Claude) at the maintainer's request: the Status field now gives the register wording *Active: bounded reproduction (issue #103)*; issue and pull-request links that pointed to a placeholder domain now point to github.com; the cardinality bars in P4 are written as `\lvert X\rvert` so that the Markdown table row is not split. No definition, source, scope, obligation statement or status, or review outcome changed. |
| 2026-12-16 | PR #109 follow-up with OpenAI ChatGPT assistance at the maintainer's request: linked the explicit authorization, made the already selected Cantor-pairing witness and types explicit, and recorded the planned edge cases and negative-outcome criteria. All six obligations remain open; no scope, definition of canonicality, mathematical result or independent review outcome changed. |
| 2026-12-16 | Activation took effect: the maintainer merged PR #109 into `main` on 2026-12-16 (squash commit `ec9435e`), so the register entry *Active: bounded reproduction (issue #103)* now applies. This entry, written with AI assistance (Anthropic Claude) at the maintainer's request, records the merge and completes activation gate [issue #102](https://github.com/cdcavell/RCDS/issues/102). No definition, scope, obligation statement or status, or review outcome changed; P1–P6 remain open. |
| 2026-12-16 | Issue #103 draft reproduction, written with AI assistance (Anthropic Claude) at the maintainer's request: added draft derivations for P1–P6, local premises C1–C3, exact validation cases, a recorded failed approach (testing terminality against $(1,t)$ alone), a draft conclusion and provisional classifications; opened lookup L1 for the finite-counting lemmas and Cantor-pairing bijectivity. Obligation statuses changed from *Open* to *Argument drafted; independent review pending*; the activation-time statements, definitions, scope and adopted convention are unchanged, and no statement was corrected or refuted. Independent review under #104 is outstanding. |
| 2026-12-16 | PR #111 follow-up with OpenAI ChatGPT assistance at the maintainer's request: checked the draft arguments and located sources for F1, F2 and Cantor-pairing bijectivity under L1; recorded provisional reproduction classifications with independent check outstanding, preserved failed retrieval attempts, clarified historical status and explicit validation witnesses, and synchronized status summaries. No proof obligation, definition, scope or mathematical conclusion changed. Maintainer disposition and independent review remain pending. |
| 2026-12-16 | PR #112, written with AI assistance (Anthropic Claude) at the maintainer's request: recorded the maintainer's verification of the L1 source locators and their applicability ([issue #103 disposition](https://github.com/cdcavell/RCDS/issues/103#issuecomment-7780050118)) in the classification summary, prior literature, P4/P5 statuses and classifications, draft conclusion, limitations and review status; removed only the superseded *maintainer verification pending* wording. F1, F2 and Cantor-pairing bijectivity remain *provisional reproductions*; P1–P6 remain provisional; independent review under #104 is outstanding. No proof obligation, definition, scope or mathematical statement changed, and no peer review is claimed. |
| 2026-12-16 | PR #112 follow-up with OpenAI ChatGPT assistance at the maintainer's request: linked the explicit L1 verification disposition where source verification is asserted and distinguished administrative closure of #103 after merge from independent mathematical review under #104. No mathematical statement, scope, classification or review outcome changed. |
| 2026-12-16 | Status after closure of issue #103, written with AI assistance (Anthropic Claude) at the maintainer's request. After the maintainer merged PR #112 (`2100b95`), the issue #103 execution disposition was reconciled with this record, no discrepancy was found, and #103 was [closed as completed](https://github.com/cdcavell/RCDS/issues/103#issuecomment-7780396082). At the maintainer's choice the Status field now reads *Active: open for independent review (issue #104); bounded draft reproduction completed (issue #103)*, as was done for RCDS-006; the Review field and stopping point note the closure. *Active* stays the register status. No definition, argument, validation case, classification, obligation status, scope or review outcome changed; #104 stays open, no reviewer is assigned and no independent review is claimed. |
| 2026-12-16 | PR #114 follow-up with OpenAI ChatGPT assistance at the maintainer's request: linked the separately authorized Stage 4 laboratory artifact under #105, its tests and finite limits. No definition, argument, scope, classification, obligation status or review outcome changed; #104 remains open. |
| 2026-12-17 | Living preprint (issues #130 and #131), with AI assistance (Anthropic Claude) at the maintainer's request: the [Manuscript sections](#manuscript-sections) entry now points to the preprint section that summarizes this record; the earlier entry is kept as superseded. Navigation only: no definition, argument, scope, classification, obligation status or review outcome changed. |
| 2026-12-18 | Issue #104 review preparation with AI assistance (OpenAI ChatGPT) at the maintainer's request: added the [RCDS-003 review packet](../rcds-003-review-packet.md), pinning the unchanged mathematical record to alpha-5 commit `22d0813` and collecting the previously verified source editions, obligations, dependencies, validation cases, failed approach and review instructions. Navigation only; no definition, derivation, source verification, classification, obligation status or review outcome changed. |
