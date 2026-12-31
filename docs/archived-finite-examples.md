# Archived finite examples: no installation needed

> **Archived examples, not a calculator.** Each example below is the exact output that the RCDS laboratory printed for one fixed input at tag `v0.0.0-alpha-5`, copied verbatim. Nothing on this page computes anything. It is not a computation on inputs of your choice, not an independent reproduction by you, and not a proof. A finite example illustrates or refutes; it never discharges a statement about infinite objects. The investigation records and their claim classifications govern, and the RCDS draft arguments at this snapshot remain provisional pending independent human review (#122, #104, #21, #89). The archived status lines describe the alpha-5 snapshot, not a later review disposition.

These eight examples let you inspect a representative input, its exact output and a failure or boundary case for each of RCDS-001, RCDS-003, RCDS-005 and RCDS-006 in an ordinary browser, without cloning the repository or installing .NET. To compute your own inputs, open the [live Laboratory](https://rcds-laboratory.azurewebsites.net/Laboratory) or run the [local laboratory](software-laboratory.md#interactive-laboratory-issue-93). To review the mathematics, start from the commit-pinned [alpha-5 review packet](alpha-5-review-packet.md), whose obligations need no software at all.

## Snapshot

| Item | Value |
| --- | --- |
| Tag | [`v0.0.0-alpha-5`](https://github.com/cdcavell/RCDS/tree/v0.0.0-alpha-5) |
| Commit | [`22d081370aa14358bfd7f8542fbb06445638f960`](https://github.com/cdcavell/RCDS/commit/22d081370aa14358bfd7f8542fbb06445638f960) |
| .NET SDK | 10.0.404 (as pinned by `global.json` at the tag) |
| Command | After the locked-mode Release build below, `dotnet run --project src/RCDS.Web --configuration Release --no-build --launch-profile http`, then open `http://localhost:5195` followed by the example's request path |
| Output | The laboratory's *Reproducibility details* text for that request, unedited; its last line names the engine version and commit |
| Arithmetic | Exact integers and rationals from the C# engine in `RCDS.Core`; no floating point is shown |
| Randomness | None. Every example is deterministic, so no seed applies |
| Generated | 2026-12-18, from a Release build of the tag |

The inputs are existing presets of the laboratory, each taken from a case named in its investigation record. No new specimen was introduced for this page.

## Overview

| Investigation | Example | Kind | Obligation (pinned) | Exact result |
| --- | --- | --- | --- | --- |
| RCDS-001 | [Running sums](#rcds-001-running-sums) | Representative | [Q6](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q6-running-sums), using [Q4](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q4-exactly-one-guarded-solution) | $s = (0, 3, 2, 6, 7, 2, 11, 9)$, $\mathrm{Tr} = (3, 2, 6, 7, 2, 11, 9, 15)$ |
| RCDS-001 | [Successor feedback without the guard](#rcds-001-successor-feedback-without-the-guard) | Failure check | [Failure checks without the guard](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#failure-checks-without-the-guard) | guarded solution $(0, 1, 2, 3)$; unguarded solutions in the census: 0 |
| RCDS-003 | [The empty algebra into a non-injective algebra](#rcds-003-the-empty-algebra-into-a-non-injective-algebra) | Representative (boundary carrier) | [P2](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p2-the-empty-algebra-is-initial), validation case 3 | exactly 1 morphism, the empty function |
| RCDS-003 | [No bijection from a two-element set](#rcds-003-no-bijection-from-a-two-element-set) | Failure (negative) | [P4](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p4-finite-fixed-points), validation case 1 | 16 functions, 0 bijections |
| RCDS-005 | [Norm split of one vector](#rcds-005-norm-split-of-one-vector) | Representative | [P2](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#p2-norm-preservation) (finite truncation) | $169 = 9 + 160$ |
| RCDS-005 | [The lexicographic order reverses](#rcds-005-the-lexicographic-order-reverses) | Counterexample | [P5](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#p5-order) (finite truncation) | $x < y$ but $u(y) < u(x)$ |
| RCDS-006 | [Two lossy maps that separate jointly](#rcds-006-two-lossy-maps-that-separate-jointly) | Representative | [P3](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-006.md#p3-individually-non-injective-observations-may-jointly-separate), [P2](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-006.md#p2-finite-reduction-preserving-the-common-kernel), validation case 1 | joint rank 2, $J = \{0, 1\}$ |
| RCDS-006 | [Redundant maps that cannot separate](#rcds-006-redundant-maps-that-cannot-separate) | Counterexample | [P2](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-006.md#p2-finite-reduction-preserving-the-common-kernel), validation case 2 | joint rank 1, $v \ne w$ collide |

## RCDS-001: guarded feedback on finite prefixes

The laboratory closes one feedback loop on an integer input prefix with the single guard of the record and prints each stage. Indices and letters are as in the [record](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#definitions-and-assumptions); the census at the end uses the finite alphabet $\{0, \ldots, a-1\}$ with $h$ taken modulo $a$, as the record's computational artifacts do.

### RCDS-001: running sums

**Shows.** For the record's own prefix $x = (3, -1, 4, 1, -5, 9, -2, 6)$ with $r = 0$ and addition feedback, the guarded solution is the strict running sum and the traced output is the running sum, matching the exact prefix check in [Q6](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q6-running-sums). The supplied candidate equals the guarded solution and fails the unguarded equation.

**Does not show.** Anything about infinite streams, other feedback maps or the general trace axioms. The census covers one alphabet and depth.

Request path: `/Laboratory/Rcds001/Feedback?x=3,-1,4,1,-5,9,-2,6&r=0&h=sum&out=sum&alphabet=2&depth=2&y=0,3,2,6,7,2,11,9`

```text
RCDS interactive laboratory, RCDS-001 finite guarded-feedback demonstration (Set, streams over R, one feedback loop). Independent human review pending (issue #122). Not a proof; finite prefixes and truncated chains do not establish statements about streams, the infinite chain or every causal map.
Demonstration: Guarded feedback (Q3-Q6 and the failure checks)
x = (3, -1, 4, 1, -5, 9, -2, 6); r = 0; h(x, y) = x + y; f_out(x, y) = x + y (position-wise, exact integers)
stage 0: x|0 = (); s = (); Equation (1): yes; truncation: yes; Tr = ()
stage 1: x|1 = (3); s = (0); Equation (1): yes; truncation: yes; Tr = (3)
stage 2: x|2 = (3, -1); s = (0, 3); Equation (1): yes; truncation: yes; Tr = (3, 2)
stage 3: x|3 = (3, -1, 4); s = (0, 3, 2); Equation (1): yes; truncation: yes; Tr = (3, 2, 6)
stage 4: x|4 = (3, -1, 4, 1); s = (0, 3, 2, 6); Equation (1): yes; truncation: yes; Tr = (3, 2, 6, 7)
stage 5: x|5 = (3, -1, 4, 1, -5); s = (0, 3, 2, 6, 7); Equation (1): yes; truncation: yes; Tr = (3, 2, 6, 7, 2)
stage 6: x|6 = (3, -1, 4, 1, -5, 9); s = (0, 3, 2, 6, 7, 2); Equation (1): yes; truncation: yes; Tr = (3, 2, 6, 7, 2, 11)
stage 7: x|7 = (3, -1, 4, 1, -5, 9, -2); s = (0, 3, 2, 6, 7, 2, 11); Equation (1): yes; truncation: yes; Tr = (3, 2, 6, 7, 2, 11, 9)
stage 8: x|8 = (3, -1, 4, 1, -5, 9, -2, 6); s = (0, 3, 2, 6, 7, 2, 11, 9); Equation (1): yes; truncation: yes; Tr = (3, 2, 6, 7, 2, 11, 9, 15)
every stage satisfies Equation (1) and truncation: yes
traced prefix from RCDS.Core equals the last stage: yes
guarded solution also satisfies the unguarded equation y = h(x, y) at stage 8: no
candidate y = (0, 3, 2, 6, 7, 2, 11, 9): guarded equation: yes; unguarded equation: no; equals the guarded solution: yes; differs at positions: none
census on R = {0, 1}, depth N = 2, h taken mod 2, r mod 2 = 0: chain maps 64; guarded solutions 1; unguarded solutions 0
Request: /Laboratory/Rcds001/Feedback?x=3,-1,4,1,-5,9,-2,6&r=0&h=sum&out=sum&alphabet=2&depth=2&y=0,3,2,6,7,2,11,9
RCDS.Core version: 0.0.0-alpha-5+22d081370aa14358bfd7f8542fbb06445638f960
```

### RCDS-001: successor feedback without the guard

**Shows.** For $h(x, y) = y + 1$, the recorded four-position input with $r=0$ gives the guarded solution $(0, 1, 2, 3)$ (the feedback does not depend on the input letters), while the census on $\{0, 1, 2\}$ at depth 1 finds no chain map that solves the unguarded equation. This is the record's [failure check](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#failure-checks-without-the-guard): in this instance the guard is what gives existence.

**Does not show.** The symbolic impossibility on $\mathbb Z$, which the record argues directly; the census uses $y + 1$ modulo 3 on a truncated chain.

Request path: `/Laboratory/Rcds001/Feedback?x=5,5,5,5&r=0&h=successor&out=feedback&alphabet=3&depth=1&y=0,1,2,3`

```text
RCDS interactive laboratory, RCDS-001 finite guarded-feedback demonstration (Set, streams over R, one feedback loop). Independent human review pending (issue #122). Not a proof; finite prefixes and truncated chains do not establish statements about streams, the infinite chain or every causal map.
Demonstration: Guarded feedback (Q3-Q6 and the failure checks)
x = (5, 5, 5, 5); r = 0; h(x, y) = y + 1; f_out(x, y) = y (position-wise, exact integers)
stage 0: x|0 = (); s = (); Equation (1): yes; truncation: yes; Tr = ()
stage 1: x|1 = (5); s = (0); Equation (1): yes; truncation: yes; Tr = (0)
stage 2: x|2 = (5, 5); s = (0, 1); Equation (1): yes; truncation: yes; Tr = (0, 1)
stage 3: x|3 = (5, 5, 5); s = (0, 1, 2); Equation (1): yes; truncation: yes; Tr = (0, 1, 2)
stage 4: x|4 = (5, 5, 5, 5); s = (0, 1, 2, 3); Equation (1): yes; truncation: yes; Tr = (0, 1, 2, 3)
every stage satisfies Equation (1) and truncation: yes
traced prefix from RCDS.Core equals the last stage: yes
guarded solution also satisfies the unguarded equation y = h(x, y) at stage 4: no
candidate y = (0, 1, 2, 3): guarded equation: yes; unguarded equation: no; equals the guarded solution: yes; differs at positions: none
census on R = {0, 1, 2}, depth N = 1, h taken mod 3, r mod 3 = 0: chain maps 27; guarded solutions 1; unguarded solutions 0
Request: /Laboratory/Rcds001/Feedback?x=5,5,5,5&r=0&h=successor&out=feedback&alphabet=3&depth=1&y=0,1,2,3
RCDS.Core version: 0.0.0-alpha-5+22d081370aa14358bfd7f8542fbb06445638f960
```

## RCDS-003: finite structures for the product functor

Here $P(X) = X \times X$ on finite sets $\{0, \ldots, n-1\}$. The record's validation cases are symbolic arguments; the laboratory executes their finite analogues by enumeration.

### RCDS-003: the empty algebra into a non-injective algebra

**Shows.** From the empty algebra $(\varnothing, e)$ to $(\{0, 1\}, \pi_1)$, whose structure map is not injective, enumeration finds exactly one function and it is a morphism: the empty function. This is the finite instance in validation case 3 of [P2](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p2-the-empty-algebra-is-initial), with an empty source carrier as the boundary.

**Does not show.** Initiality. P2 quantifies over every algebra; one target checked here is not that statement.

Request path: `/Laboratory/Rcds003/Morphisms?kind=algebra&s=0&t=2&sa=&ta=0,0,1,1&h=`

```text
RCDS interactive laboratory, RCDS-003 finite fixed-point demonstration (Set, P(X) = X x X). Independent human review pending (issue #104). Not a proof; finite checks do not establish initiality, terminality, canonicality or bijectivity on N.
Demonstration: Algebra and coalgebra morphisms (P2, P3, P6; validation cases 3 and 4)
kind = algebra; source carrier size 0; target carrier size 2; equation h o a = a' o P(h)
source structure: empty function; invertible: yes
target structure: (0, 0) -> 0; (0, 1) -> 0; (1, 0) -> 1; (1, 1) -> 1; invertible: no
functions enumerated: 1; morphisms: 1
  []: morphism
candidate []: morphism: yes
Request: /Laboratory/Rcds003/Morphisms?kind=algebra&s=0&t=2&sa=&ta=0,0,1,1&h=
RCDS.Core version: 0.0.0-alpha-5+22d081370aa14358bfd7f8542fbb06445638f960
```

### RCDS-003: no bijection from a two-element set

**Shows.** All 16 functions $X \to P(X)$ for $|X| = 2$ are enumerated and none is a bijection; the supplied candidate is injective but misses two of the four pairs. This is validation case 1 of [P4](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p4-finite-fixed-points).

**Does not show.** The case $|X| \ge 3$, which rests on the record's pigeonhole and product-rule lemmas, or anything about infinite carriers (P5).

Request path: `/Laboratory/Rcds003/FixedPoints?size=2&delta=(0,1),(1,0)`

```text
RCDS interactive laboratory, RCDS-003 finite fixed-point demonstration (Set, P(X) = X x X). Independent human review pending (issue #104). Not a proof; finite checks do not establish initiality, terminality, canonicality or bijectivity on N.
Demonstration: Finite fixed points (P4; validation case 1)
|X| = 2; |P(X)| = 4
functions X -> P(X) enumerated: 16; bijections: 0
candidate delta: 0 -> (0, 1); 1 -> (1, 0)
injective: yes; surjective: no; bijection: no
pairs hit more than once: none
pairs missed: (0, 0), (1, 1)
Request: /Laboratory/Rcds003/FixedPoints?size=2&delta=(0,1),(1,0)
RCDS.Core version: 0.0.0-alpha-5+22d081370aa14358bfd7f8542fbb06445638f960
```

## RCDS-005: finite truncations of the even/odd splitting

These are finite truncations (record [D8](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#d8-finite-truncations)) of statements about the sequence space $\ell^2$. RCDS-005 is frozen and provisional pending #21.

### RCDS-005: norm split of one vector

**Shows.** For $x = (3, 4, 0, 12)$ the squared norm $169$ equals $\|E(x)\|^2 + \|O(x)\|^2 = 9 + 160$ exactly, the finite form of the identity in [P2](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#p2-norm-preservation).

**Does not show.** Norm preservation on $\ell^2$, which needs the record's partial-sum argument, or the behaviour of the other product norms that P2 discusses.

Request path: `/Laboratory/Rcds005/Norm?x=3,4,0,12`

```text
RCDS interactive laboratory, RCDS-005 finite-dimensional computational demonstration. Independent human review pending (issue #21). Not a proof.
Demonstration: Squared norm decomposition (D3, D8; P2)
x = (3, 4, 0, 12)
squares x_i^2 = (9, 16, 0, 144)
||x||^2 = 169
||E(x)||^2 = 9
||O(x)||^2 = 160
||x||^2 = ||E(x)||^2 + ||O(x)||^2 exactly: yes
Request: /Laboratory/Rcds005/Norm?x=3,4,0,12
RCDS.Core version: 0.0.0-alpha-5+22d081370aa14358bfd7f8542fbb06445638f960
```

### RCDS-005: the lexicographic order reverses

**Shows.** For $x = (0, 0, 1, 0)$ and $y = (0, 1, 0, 0)$, the coordinatewise and product relations agree (both incomparable), but the lexicographic relation reverses under splitting: $x < y$ while $u(y) < u(x)$. This is the truncated form of the counterexample recorded in [P5](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#p5-order).

**Does not show.** That the coordinatewise order is preserved in general; one agreeing pair is not a proof, and the record argues that case separately.

Request path: `/Laboratory/Rcds005/Order?x=0,0,1,0&y=0,1,0,0`

```text
RCDS interactive laboratory, RCDS-005 finite-dimensional computational demonstration. Independent human review pending (issue #21). Not a proof.
Demonstration: Order (D5, D8; P5)
x = (0, 0, 1, 0), u(x) = ((0, 1), (0, 0))
y = (0, 1, 0, 0), u(y) = ((0, 0), (1, 0))
coordinatewise: x and y are incomparable; product: u(x) and u(y) are incomparable; agree: yes
lexicographic: x < y; first-factor-first: u(y) < u(x); agree: no
Request: /Laboratory/Rcds005/Order?x=0,0,1,0&y=0,1,0,0
RCDS.Core version: 0.0.0-alpha-5+22d081370aa14358bfd7f8542fbb06445638f960
```

## RCDS-006: finite families of linear observations

Maps are integer matrices on $\mathbb R^n$ with exact rational arithmetic. The laboratory numbers maps from 0 ($T_0, T_1, \ldots$), where the record's validation cases start at 1.

### RCDS-006: two lossy maps that separate jointly

**Shows.** $T_0 = x$ and $T_1 = y$ on $\mathbb R^2$ each have a nonzero kernel, yet together they have joint rank 2 and common kernel $\{0\}$, so the joint map is injective. The finite reduction selects both maps and attains the bound $n - \dim K_I = 2$. This is validation case 1, the [P3](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-006.md#p3-individually-non-injective-observations-may-jointly-separate) witness, with the reduction trace of [P2](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-006.md#p2-finite-reduction-preserving-the-common-kernel).

**Does not show.** That joint injectivity holds for other families, or anything outside finite dimension (validation case 5 of the record).

Request path: `/Laboratory/Rcds006/Family?n=2&family=1,0;0,1&v=3,5`

```text
RCDS interactive laboratory, RCDS-006 finite-dimensional exact linear demonstration. Independent human review pending (issue #89). Not a proof.
Demonstration: Finite family (D1-D5; P1-P3)
n = 2; family size = 2
T0 = [1, 0] : R^2 -> R^1
T1 = [0, 1] : R^2 -> R^1
v = (3, 5)
T0(v) = (3); rank 1; dim ker 1; ker = span{(0, 1)}; injective: no
T1(v) = (5); rank 1; dim ker 1; ker = span{(1, 0)}; injective: no
T_I(v) = (3, 5)
joint rank = 2; dim K_I = 0; K_I = {0}; jointly injective: yes
selected J (original indices, selection order) = (0, 1) = {T0, T1}; dim K_J by stage = (2, 1, 0)
|J| = 2 <= n - dim K_I = 2: yes; K_J = K_I: yes
T_J(v) = (3, 5); reduction consistent: yes
Step 1: add index 0 (T0); rank 0 -> 1; dim K_J 2 -> 1
  K_J before = span{(1, 0), (0, 1)}
  T0 on previous basis (in order) = (1); (0)
  K_J after = span{(0, 1)}
Step 2: add index 1 (T1); rank 1 -> 2; dim K_J 1 -> 0
  K_J before = span{(0, 1)}
  T1 on previous basis (in order) = (1)
  K_J after = {0}
Request: /Laboratory/Rcds006/Family?n=2&family=1,0;0,1&v=3,5
RCDS.Core version: 0.0.0-alpha-5+22d081370aa14358bfd7f8542fbb06445638f960
```

### RCDS-006: redundant maps that cannot separate

**Shows.** The maps $x, -2x, 3x, x$ on $\mathbb R^2$ share the common kernel spanned by $(0, 1)$, so no subfamily separates states that differ in $y$: the certificate shows $0$ and $(0, 1)$ with equal outputs, and $v = (3, 5)$ and $w = (3, 9)$ collide. One map already preserves the common kernel, attaining the bound $2 - 1 = 1$. This is validation case 2, a counterexample to finite separation without joint injectivity.

**Does not show.** Anything about families whose common kernel is zero, or about infinite families beyond the record's own cases.

Request path: `/Laboratory/Rcds006/Family?n=2&family=1,0;-2,0;3,0;1,0&v=3,5&w=3,9`

```text
RCDS interactive laboratory, RCDS-006 finite-dimensional exact linear demonstration. Independent human review pending (issue #89). Not a proof.
Demonstration: Finite family (D1-D5; P1-P3)
n = 2; family size = 4
T0 = [1, 0] : R^2 -> R^1
T1 = [-2, 0] : R^2 -> R^1
T2 = [3, 0] : R^2 -> R^1
T3 = [1, 0] : R^2 -> R^1
v = (3, 5)
T0(v) = (3); rank 1; dim ker 1; ker = span{(0, 1)}; injective: no
T1(v) = (-6); rank 1; dim ker 1; ker = span{(0, 1)}; injective: no
T2(v) = (9); rank 1; dim ker 1; ker = span{(0, 1)}; injective: no
T3(v) = (3); rank 1; dim ker 1; ker = span{(0, 1)}; injective: no
T_I(v) = (3, -6, 9, 3)
joint rank = 1; dim K_I = 1; K_I = span{(0, 1)}; jointly injective: no
collision certificate: T_I(0) = (0, 0, 0, 0) = T_I((0, 1)) = (0, 0, 0, 0)
collision outputs equal: yes
selected J (original indices, selection order) = (0) = {T0}; dim K_J by stage = (2, 1)
|J| = 1 <= n - dim K_I = 1: yes; K_J = K_I: yes
T_J(v) = (3); reduction consistent: yes
Step 1: add index 0 (T0); rank 0 -> 1; dim K_J 2 -> 1
  K_J before = span{(1, 0), (0, 1)}
  T0 on previous basis (in order) = (1); (0)
  K_J after = span{(0, 1)}
w = (3, 9); T_I(w) = (3, -6, 9, 3); T_I(v) = T_I(w): yes; v - w in K_I: yes; T_J(v) = T_J(w): yes
v - w = (0, -4); v = w: no; T_J(w) = (3); pair collision: yes
Request: /Laboratory/Rcds006/Family?n=2&family=1,0;-2,0;3,0;1,0&v=3,5&w=3,9
RCDS.Core version: 0.0.0-alpha-5+22d081370aa14358bfd7f8542fbb06445638f960
```

## Regenerate and check

**At the snapshot.** Follow [Reproduce the tagged software](alpha-5-review-packet.md#reproduce-the-tagged-software) through its locked-mode restore, Release build and tests at the exact tagged commit. Use SDK 10.0.404 for the recorded environment (the SDK policy permits later patches, which should be identified if used). Instead of the packet's final launch command, start that Release build with `dotnet run --project src/RCDS.Web --configuration Release --no-build --launch-profile http`, and open `http://localhost:5195` followed by an example's request path. The *Reproducibility details* box should match the block above line for line, including the last line `RCDS.Core version: 0.0.0-alpha-5+22d081370aa14358bfd7f8542fbb06445638f960`.

**On a later commit.** The test class `ArchivedFiniteExamplesTests` in `tests/RCDS.Web.Tests` reads this page, requests every request path above from the laboratory in process, and fails unless the laboratory's output equals the archived block line for line. Only the final version line, which names the build's own commit, is left out of the comparison. The test also checks that the request path printed above each block matches the archived request, and that every archived version line identifies alpha-5. It runs with the normal test command, or alone with:

```bash
dotnet test -c Release --filter "FullyQualifiedName~ArchivedFiniteExamples"
```

If the engine or the laboratory output changes, that test fails. Investigate the discrepancy first; a genuine regression should be fixed in the implementation. For an intentional change (including a review-status or presentation change), retain the alpha-5 blocks and their original commit provenance. Record and review the difference, then revise the current-output consistency check explicitly as appropriate; if a newer archived snapshot is wanted, generate it from the existing C# laboratory at a separately approved tagged commit, preserve the alpha-5 snapshot and identify the new one distinctly. Do not edit archived numbers or status lines by hand, silently replace the historical snapshot, or require a premature release to restore CI. No downloadable JSON or CSV is offered: it would need a separate generator, and the blocks above are already plain text that can be copied.

## Limitations

- These are eight fixed inputs. They are not a sample of every case, and agreement on them establishes nothing general.
- Each output comes from the same C# engine that the laboratory and the tests use. Viewing it here is not an independent reproduction; an independent reproduction would rerun the commands above, or recompute the values by hand.
- The examples are presentation only. They change no investigation record, claim classification, review gate or the frozen RCDS-005 record, and they do not replace the independent human reviews (#21, #89, #104, #122) or the accepted-findings gate (#23).

## Attribution

Prepared under issue #149 with AI assistance (Anthropic Claude) at Christopher D. Cavell's request on 2026-12-18. The example blocks were produced by running the laboratory built from tag `v0.0.0-alpha-5` and copied without editing; the descriptions were written from the pinned investigation records. The reproduction command, snapshot-status qualifications and consistency-check maintenance instructions were clarified with AI assistance (OpenAI ChatGPT) during PR #155 review; none of the archived output blocks was edited. This page is not an independent review; the records and the [attribution policy](attribution-policy.md) govern.
