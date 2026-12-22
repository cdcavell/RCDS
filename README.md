# RCDS — Recursive Causal Differentiable Structure

> Recursivity is a property of the structure. The horizon is a property of our relationship with it.

RCDS is an open mathematical and computational research laboratory. It investigates existing and emerging research on recursive structures, causality, differentiability, structural invariance, observational horizons and relational time. The guiding line above is a research motivation, not a proved universal statement, and the name RCDS is a working designation, not a claim of an established theory.

**Current status.** Seven investigations are active, all are open for independent human review, and **no findings are independently validated**. RCDS-007 completed its bounded O1–O5 draft under issue #203 with draft outcome *mixed* and is open for independent review under issue #204. Every mathematical outcome summarized below is provisional: **the required independent human mathematical review remains outstanding**, and the finite computations illustrate cases without proving anything. [RESEARCH_STATUS.md](RESEARCH_STATUS.md) is the authoritative statement of where each investigation stands, and each investigation record wins over any summary here.

[Project site](https://cdcavell.github.io/RCDS/) · [Research status](RESEARCH_STATUS.md) · [Independent mathematical review](docs/independent-review.md) · [Alpha-5 review packet](docs/alpha-5-review-packet.md) · [RCDS-001 review packet](docs/rcds-001-review-packet.md) · [RCDS-002 review packet](docs/rcds-002-review-packet.md) · [RCDS-003 review packet](docs/rcds-003-review-packet.md) · [RCDS-004 review packet](docs/rcds-004-review-packet.md) · [RCDS-005 review packet](docs/rcds-005-review-packet.md) · [RCDS-006 review packet](docs/rcds-006-review-packet.md) · [RCDS-007 review packet](docs/rcds-007-review-packet.md) · [RCDS-008 Phase 0 review packet](docs/rcds-008-phase-0-review-packet.md) · [RCDS-009 Phase 0 review packet](docs/rcds-009-phase-0-review-packet.md) · [RCDS-010 Phase 0 review packet](docs/rcds-010-phase-0-review-packet.md) · [Living preprint](docs/paper/preprint.md) · [Interactive Laboratory](#rcds-interactive-laboratory) · [Cite](CITATION.cff)

## Review one obligation in 15 minutes

You do not need to read the whole programme, install anything or run any software to start an independent mathematical review. The original four routes below are bounded proof obligations in the commit-pinned [alpha-5 review packet](docs/alpha-5-review-packet.md) (snapshot [`22d0813`](https://github.com/cdcavell/RCDS/commit/22d081370aa14358bfd7f8542fbb06445638f960), tag [`v0.0.0-alpha-5`](https://github.com/cdcavell/RCDS/tree/v0.0.0-alpha-5)); the obligation links are immutable permalinks to that commit. Each active investigation also has a dedicated packet. In particular, use the [RCDS-005 packet](docs/rcds-005-review-packet.md) for the current post-alpha-5 P2 source disposition, the [RCDS-006 packet](docs/rcds-006-review-packet.md) for issue #89's complete A–D scope and the [RCDS-007 packet](docs/rcds-007-review-packet.md) for issue #204's source, formal, non-circularity and classification scopes.

| Route | Background needed | Read first | Check | Review issue |
| --- | --- | --- | --- | --- |
| [RCDS-001 Q4: guarded stream recursion](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q4-exactly-one-guarded-solution) | Elementary category theory: natural transformations between descending chains of sets (chain maps); stream coalgebras; proof by induction | [RCDS-001 definitions](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#definitions-and-assumptions) (the chain with stages $R^i$, truncation, the guard A1), then [Q1](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q1-the-final-chain-of-the-stream-functor) (`next`), [Q2](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q2-chain-maps-and-causal-stream-functions) (chain maps as prefix-causal stream functions) and [Q3](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q3-the-initial-value-from-a-fixed-letter) (the typed initial-value map used in Q4) | Stage-zero base, inductive construction and naturality, uniqueness, the single guard (A1), and the stream-level solution. Not the general trace axioms | [#122](https://github.com/cdcavell/RCDS/issues/122) |
| [RCDS-003 P2: initial algebra](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p2-the-empty-algebra-is-initial) | Elementary category theory: algebras for an endofunctor, initial objects; empty-set and empty-function conventions | [RCDS-003 definitions](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#definitions-and-assumptions) (the candidate endofunctor, algebra and algebra morphism), then the local premises C1, C2 and E1 immediately above [P1](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p1-the-product-functor-is-an-endofunctor) and P1's endofunctor typing | Existence and uniqueness of a morphism from the empty algebra to every algebra, including an empty carrier | [#104](https://github.com/cdcavell/RCDS/issues/104) |
| [RCDS-005 P2: norm preservation](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#p2-norm-preservation) | Functional analysis: the sequence space $\ell^2$, convergent series and subsequences, Hilbert direct sums | [RCDS-005 definitions](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#definitions-and-assumptions) (D2 to D4, background B2), then [P1](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#p1-square-summability) (square summability) | Partial-sum argument under the direct-sum norm, the auxiliary inner-product argument, and the counterexample for the other product norms. No originality is asserted | [#21](https://github.com/cdcavell/RCDS/issues/21) |
| [RCDS-006 P2: finite common-kernel reduction](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-006.md#p2-finite-reduction-preserving-the-common-kernel) | Finite-dimensional linear algebra: subspaces, kernels, dimension | [RCDS-006 definitions](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-006.md#definitions-and-assumptions) (D1 to D4), then [P1](https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-006.md#p1-product-linearity-and-joint-injectivity) (joint injectivity) and the cited Axler 2.37 and 2.39 | Strict dimension descent, termination, exact common kernel and the bound $\dim V-\dim K$; boundary cases (empty family, $K=V$) and sharpness | [#89](https://github.com/cdcavell/RCDS/issues/89) |

**RCDS-002 G3: the interval fixed point.** Background: elementary category theory, pushouts of sets, isomorphisms and commuting endpoint squares. Read [definitions](https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md#definitions-and-assumptions) and [Lemma P](https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md#lemma-p-the-pushout), then check [G3](https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md#g3-the-interval-coalgebra-is-a-fixed-point): the doubling map and its inverse, both endpoint squares, and the distinction between a fixed point and terminality. See the [RCDS-002 packet](docs/rcds-002-review-packet.md#choose-an-obligation) and [#141](https://github.com/cdcavell/RCDS/issues/141).

**RCDS-007 O2: the Page–Wootters conditional identity.** Background: finite-dimensional quantum mechanics, density operators, tensor products, partial traces and spin-$\tfrac12$ systems. Read the [declared instance](https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/investigations/RCDS-007.md#declared-finite-instance-for-issue-203) and [O1](https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/investigations/RCDS-007.md#o1-instance-hypotheses-types-and-denominator), then check [O2 at the pinned commit](https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/investigations/RCDS-007.md#o2-exact-reproduction-of-eqs-25-29): every trace and commutation step, the stationarity and non-interaction hypotheses, signs, and whether the p. 2890 source-text tension hides a missing premise. See the [RCDS-007 packet](docs/rcds-007-review-packet.md#choose-a-part) and [#204](https://github.com/cdcavell/RCDS/issues/204).

**Steps.**

1. Pick one obligation: a route above or any row of the applicable packet.
2. Read only the definitions, earlier obligations and source locators that it cites. Nothing else in the programme is needed.
3. Inspect the argument: hypotheses, each step, boundary cases and the limits it states.
4. Post a scoped disposition on the review issue, as the applicable dedicated packet's *How to submit a review* section describes: reviewed commit and obligation, your qualifications and independence, outcome with reasoning, limitations and what you left unchecked, and disclosure of any AI assistance. For the immutable release route, use the [alpha-5 submission instructions](docs/alpha-5-review-packet.md#how-to-submit-a-review). The [independent review page](docs/independent-review.md#current-review-packets) lists every packet and issue.

**About the estimate.** Fifteen minutes is an orientation estimate for choosing an obligation and starting to read it. It is not a promise that a review can be completed, or would be adequate, in that time. Proof-reading needs no software; reproduce the finite checks only if they help (see the packet). Posting on an issue needs a GitHub account; the packet says how to arrange a review privately instead.

**What a review counts as.** A one-obligation review is recorded as partial coverage. It does not close or accept the investigation, and all seven full review gates stay open. Supported, corrected, unresolved and refuted outcomes are equally welcome: a correction, a gap or a refutation is a useful research result.

## Start here: the current mathematical result

The working question is whether a structure can be described by reversible recursive unfolding and composition, with no absolute origin, terminal level or external time ordering, and what mathematics already says about such structures. The [investigation register](RESEARCH_STATUS.md#investigation-register) breaks it into seven bounded investigations. All seven are active, each on one small construction chosen in its record; RCDS-007 completed its bounded draft reproduction under [issue #203](https://github.com/cdcavell/RCDS/issues/203), has draft outcome *mixed* and is open for independent review under [#204](https://github.com/cdcavell/RCDS/issues/204); RCDS-004 completed its bounded reproduction ([issue #184](https://github.com/cdcavell/RCDS/issues/184)) with provisional draft arguments and is open for independent review ([#187](https://github.com/cdcavell/RCDS/issues/187)), but is not summarized below; RCDS-002, activated on 2026-12-18, now has provisional draft arguments for all its obligations ([issue #138](https://github.com/cdcavell/RCDS/issues/138)) and is open for independent review ([#141](https://github.com/cdcavell/RCDS/issues/141)). **The seven constructions are separate**: they do not share one functor, none is presented as an instance of the working formulation $D \cong F(D)$, and that formulation is a motivation, not an established result. Whether the topics connect is itself an open question; the broader unification is not evidence for anything.

### RCDS-001: one guarded feedback loop on streams

- **Construction.** In the category of sets and functions, streams over a fixed inhabited set $R$, the stream functor $S(X) = R \times X$, and one feedback loop closed with the relative trace of Basold and Ralaivaosaona (2023), with one guard on the raw feedback component. *Causal* here is the source's categorical property of stream maps (output position $k$ depends only on input positions up to $k$), not physical causality.
- **Provisional draft outcome.** The guarded loop has exactly one solution and the traced map is causal (Q1–Q6). Without the guard a solution can fail to exist or fail to be unique (counterexamples). The section hypothesis of the source's Theorem 4 fails in this instance for alphabets with two or more letters, while the theorem's conclusion still holds here by a direct argument; this is not a counterexample to the theorem.
- **Not shown.** Other categories, ordinals or functors, more than one feedback wire, the general trace axioms, and any physical or temporal reading. No novelty is claimed.
- **Record and review.** [RCDS-001 record](docs/investigations/RCDS-001.md) · [review packet](docs/rcds-001-review-packet.md) · independent review open in [issue #122](https://github.com/cdcavell/RCDS/issues/122) · [construction diagram](docs/alpha-5-review-packet.md#diagram-rcds-001-guarded-feedback-loop)

### RCDS-002: Freyd's interval system

- **Construction.** Pairs of sets with two injective endpoint maps with disjoint images; the functor $G$ glues two copies of the interval component at the indicated endpoints. The candidate is the unit interval with its two marked points and doubling into the glued interval.
- **Provisional draft outcome.** The record drafts the natural isomorphism with the source's tensor functor and a direct terminality argument (G1–G4). G5 distinguishes nonterminal fixed points and the excluded collapse case; G6 illustrates finite cases. Both bounded comparison outcomes remain provisional.
- **Not shown.** General equational systems, topology, iterated reversibility, any unification or physical reading.
- **Record and review.** [RCDS-002 record](docs/investigations/RCDS-002.md) · [review packet](docs/rcds-002-review-packet.md) · [issue #141](https://github.com/cdcavell/RCDS/issues/141)

### RCDS-003: fixed points of the product functor

- **Construction.** In the category of sets and functions, the product endofunctor $P(X) = X \times X$, $P(f) = f \times f$; *canonical fixed point* follows Adámek, Milius and Moss (2018), Definition 4.3, adopted as the local convention for this target only.
- **Provisional draft outcome.** The empty set is an initial algebra and the one-point set a terminal coalgebra (P1–P3); a finite set is a fixed point exactly when it has 0 or 1 elements (P4); the Cantor pairing makes $\mathbb N$ a fixed point that is neither initial nor terminal (P5); so $P$ has no canonical fixed point under the adopted definition (P6). Invertibility alone is not universality.
- **Not shown.** Other functors or categories, a classification of infinite fixed points, and any causal, temporal or physical reading. The outcome is negative for canonicality and standard in character. No RCDS-005 or RCDS-006 result is imported.
- **Record and review.** [RCDS-003 record](docs/investigations/RCDS-003.md) · [review packet](docs/rcds-003-review-packet.md) · independent review open in [issue #104](https://github.com/cdcavell/RCDS/issues/104) · [construction diagram](docs/alpha-5-review-packet.md#diagram-rcds-003-arrow-action-and-morphism-conditions)

### RCDS-005: even/odd splitting of a sequence space

- **Construction.** On real square-summable sequences $\ell^2$, the splitting $u(x) = ((x_0, x_2, \dots), (x_1, x_3, \dots))$ with the interleaving map $J$ as candidate inverse, the Hilbert direct-sum norm on $\ell^2 \times \ell^2$, and two pairs of orders compared: coordinatewise/product and lexicographic. These are recorded choices, not axioms. No endofunctor is asserted.
- **Provisional draft outcome.** $u$ is a linear bijection with inverse $J$, preserves the direct-sum norm but not the max or sum product norms (counterexample), is Fréchet $C^\infty$ with a $C^\infty$ inverse, and is an order isomorphism for the coordinatewise/product orders but neither preserves nor reflects the lexicographic orders (counterexample). No finite family of coordinate projections recovers every sequence (counterexample).
- **Not shown.** Novelty, iterates of $u$, other orders, norms or index sets, and any physical, causal or temporal reading. The record is frozen except for review outcomes and corrections. More detail is in [RCDS-005 in detail](#rcds-005-in-detail) below.
- **Record and review.** [RCDS-005 record](docs/investigations/RCDS-005.md) · [review packet](docs/rcds-005-review-packet.md) · independent review open in [issue #21](https://github.com/cdcavell/RCDS/issues/21) · [construction diagram](docs/alpha-5-review-packet.md#diagram-rcds-005-splitting-and-interleaving)

### RCDS-006: joint linear observation

- **Construction.** A family of linear maps $T_i : V \to W_i$ on a finite-dimensional real vector space $V$, its joint map into the product and its common kernel $K = \bigcap_i \ker T_i$. *Observation* and *horizon* are programme vocabulary; no observer, measurement or physical horizon is modelled. No endofunctor is asserted.
- **Provisional draft outcome.** The family separates all states exactly when its common kernel is zero (P1); a finite subfamily of at most $\dim V - \dim K$ maps keeps exactly the same common kernel (P2); maps that are each non-injective can be jointly injective (P3). A nonzero common kernel means no subfamily separates states, and the finite-dimension hypothesis cannot be dropped (counterexamples).
- **Not shown.** Set-theoretic or nonlinear observation, recovery as a separate target, approximate or stable recovery, operational observation, causal boundaries or physical horizons. No RCDS-005 result is imported.
- **Record and review.** [RCDS-006 record](docs/investigations/RCDS-006.md) · [review packet](docs/rcds-006-review-packet.md) · independent review open in [issue #89](https://github.com/cdcavell/RCDS/issues/89) · [construction diagram](docs/alpha-5-review-packet.md#diagram-rcds-006-common-kernel-and-finite-reduction)

### RCDS-007: one finite relational clock

- **Construction.** One declared two-spin instance of Page and Wootters (1983): particle 1 is a non-interacting clock, particle 2 is the rest subsystem, and the conditional expectation is tested at one clock reading. The clock/rest split, Hamiltonians, stationary state, zero state, parameter and orientation are supplied inputs.
- **Provisional draft outcome.** *Mixed.* The conditional identity in Eqs. (25)–(29) holds exactly in the declared instance. The clock-reading projectors are cyclic and generically nonorthogonal, so they do not construct a global linear temporal order; A2 is not derived.
- **Not shown.** An interacting or ideal clock, an order-free derivation, global time, duration, an arrow of time, quantum gravity, physical validation or novelty. No computation or result from another RCDS investigation is imported.
- **Record and review.** [RCDS-007 record](docs/investigations/RCDS-007.md) · [review packet](docs/rcds-007-review-packet.md) · independent review open in [issue #204](https://github.com/cdcavell/RCDS/issues/204)

### Review route

Independent review is the current priority. Start with [Review one obligation in 15 minutes](#review-one-obligation-in-15-minutes) above, or choose any obligation from a dedicated commit-pinned packet. The [alpha-5 review packet](docs/alpha-5-review-packet.md) remains the immutable release packet and includes typed construction cards and reproduction commands. The [independent mathematical review](docs/independent-review.md) page is the stable address to share: it points to eight mathematical review packets, seven active-investigation review issues and the obligations grouped by background, plus the two separate Phase 0 literature and methodology review packets and issues. Errors can be reported as issues; see [contributing](CONTRIBUTING.md). To run the finite checks, see [Development environment](#development-environment).

## Status, gates and what is not claimed

| ID | Investigation | Status |
| --- | --- | --- |
| RCDS-001 | [Causal morphisms and recursion](docs/investigations/RCDS-001.md) | Active: open for independent review ([#122](https://github.com/cdcavell/RCDS/issues/122)); bounded draft reproduction completed |
| RCDS-002 | [Self-similarity and reversible composition](docs/investigations/RCDS-002.md) | Active: open for independent review ([#141](https://github.com/cdcavell/RCDS/issues/141)); G1–G6 drafted, provisional |
| RCDS-003 | [Endofunctor fixed points](docs/investigations/RCDS-003.md) | Active: open for independent review ([#104](https://github.com/cdcavell/RCDS/issues/104)); bounded draft reproduction completed |
| RCDS-004 | [Causal orders and spacetime](docs/investigations/RCDS-004.md) | Active: open for independent review ([#187](https://github.com/cdcavell/RCDS/issues/187)); bounded reproduction completed ([#184](https://github.com/cdcavell/RCDS/issues/184)); E1–E6 drafted, provisional |
| RCDS-005 | [Ordered Hilbert-space unfolding](docs/investigations/RCDS-005.md) | Active: open for independent review ([#21](https://github.com/cdcavell/RCDS/issues/21)) |
| RCDS-006 | [Observation and horizons](docs/investigations/RCDS-006.md) | Active: open for independent review ([#89](https://github.com/cdcavell/RCDS/issues/89)); bounded draft reproduction completed |
| RCDS-007 | [Relational time](docs/investigations/RCDS-007.md) | Active: open for independent review ([#204](https://github.com/cdcavell/RCDS/issues/204)); bounded draft reproduction completed ([#203](https://github.com/cdcavell/RCDS/issues/203)); draft outcome *mixed* (provisional) |

The [register](RESEARCH_STATUS.md#investigation-register) sets these statuses and lists sources and next steps. [Investigation planning](RESEARCH_STATUS.md#investigation-planning) links all seven active records and the planning-only [RCDS-008](docs/rcds-008-preliminary-definitions.md), [RCDS-009](docs/rcds-009-preliminary-definitions.md) and [RCDS-010 planning record (Phase 0 complete, C0: no suitable bounded target)](docs/rcds-010-preliminary-definitions.md). The [RCDS-001](docs/rcds-001-preliminary-definitions.md), [RCDS-002](docs/rcds-002-preliminary-definitions.md), [RCDS-003](docs/rcds-003-preliminary-definitions.md), [RCDS-004](docs/rcds-004-preliminary-definitions.md), [RCDS-006](docs/rcds-006-preliminary-definitions.md) and [RCDS-007](docs/rcds-007-preliminary-definitions.md) preparation documents are retained as historical scope and source-check provenance. RCDS-008, RCDS-009 and RCDS-010 are Planned and not independently reviewed; no target or activation is authorized.

**Gates.** All seven investigations keep their independent human review gates (#122, #141, #104, #187, #21, #89 and #204). Accepted findings reach the working paper only through a separate integration step (for RCDS-005, issue #23). RCDS-002, activated by the maintainer on 2026-12-18 for one bounded reproduction (#138), completed its draft arguments and is open for independent review under #141, with its own [review packet](docs/rcds-002-review-packet.md). RCDS-004's bounded reproduction, approved by the maintainer on 2026-12-19 (#184), was completed the same day and is open for independent review (#187). RCDS-007 completed its bounded draft under #203 with outcome *mixed* and is open for independent review under #204 using its [review packet](docs/rcds-007-review-packet.md); no review or acceptance gate is waived. Infrastructure stays frozen unless an active research need exposes a gap. The decisions behind each gate, including activation dates, verified source locators and what each investigation imports, are in the [current priority](RESEARCH_STATUS.md#current-priority).

**What is not claimed.** At present the repository records:

- **No validated findings.**
- **No original theorem**, and no claim that any project question is open in the wider literature.
- **No physical prediction.** Mathematical consistency alone is not empirical confirmation.
- **No independently validated reproduction** of a published result.
- **No independently validated computational implementation.** The C# research code in `src/RCDS.Core` implements bounded finite checks for all seven active investigations. The RCDS-007 component was separately authorized after its no-computation reproduction closed and samples only exact quarter turns in the declared two-spin instance. These checks illustrate finite cases and do not prove the general statements. The local Interactive Laboratory presents the same seven. The ASP.NET Core application implements no RCDS mathematics itself; it hosts local pages that present `RCDS.Core` calculations (see [what is inherited](#what-is-inherited-and-what-is-rcds-work)).

Version `0.0.0-alpha-10` marks completion of the bounded, access-limited RCDS-009 Phase 0 planning audit of intrinsic duality and emergent relational order: Phases 0A–0E ([#236–#240](docs/rcds-009-preliminary-definitions.md#phase-sequence-and-boundaries)), the maintainer-approved C0 disposition ([#241](https://github.com/cdcavell/RCDS/issues/241)), and the [specialized independent literature and methodology review packet](docs/rcds-009-phase-0-review-packet.md) ([#250](https://github.com/cdcavell/RCDS/issues/250)). C0 is no suitable bounded target among the thirteen audited routes under the declared criteria and source-access limitations, not an impossibility theorem. Ganter–Wille book access remains unresolved in both editions. RCDS-008 and RCDS-009 remain Planned (lifecycle), not independently reviewed (review status), with no selected target, activation or mathematical finding. The seven active investigations retain provisional outcomes and open independent mathematical reviews; the two separate Phase 0 reviews ([#232](https://github.com/cdcavell/RCDS/issues/232) and #250) are also open, coordinated under [#207](https://github.com/cdcavell/RCDS/issues/207). Reviewer-discovery preparation #151 is complete; actual outreach requires separate authorization. RCDS-007 retains its provisional *mixed* outcome; no order-free derivation, global time, arrow of time or physical validation is claimed. A version number describes the state of the software and documentation, not of the research. See [GitHub Releases](https://github.com/cdcavell/RCDS/releases) and the [changelog](CHANGELOG.md).

## RCDS-005 in detail

This section restates the [RCDS-005 record](docs/investigations/RCDS-005.md) as of 2026-12-15 for readers who want the mathematics first. The record is authoritative and wins on any difference. Everything below is provisional: **no person other than those who produced the arguments has checked them.**

- **Question.** Is the even/odd coordinate splitting of real square-summable sequences a smooth order isomorphism, and which of its properties survive in finite computational tests? ([Question](docs/investigations/RCDS-005.md#question))
- **Construction.** On $\ell^2$ (real sequences indexed from $0$), $u(x) = ((x_0, x_2, x_4, \dots), (x_1, x_3, x_5, \dots))$, with the interleaving map $J$ as candidate inverse. $\ell^2 \times \ell^2$ carries the Hilbert direct-sum norm $\sqrt{\|y\|^2 + \|z\|^2}$. Two pairs of orders are compared: coordinatewise/product (primary) and lexicographic. These are recorded choices, not axioms. ([Definitions D1 to D8](docs/investigations/RCDS-005.md#definitions-and-assumptions))
- **Provisional result, if the arguments are correct.** $u$ is a linear bijection onto $\ell^2 \times \ell^2$ with inverse $J$; it preserves the direct-sum norm and inner product but not the max or sum product norms (counterexample); $u$ and $J$ are Fréchet $C^\infty$; $u$ is an order isomorphism for the coordinatewise/product orders and neither preserves nor reflects the lexicographic orders (counterexample). No finite family of coordinate projections recovers every $x$, while all finite prefixes together do. ([Draft conclusions](docs/investigations/RCDS-005.md#draft-conclusions-issue-22-provisional))
- **How each claim is classified.** P1, P2 (direct-sum norm only) and P4 are provisional reproductions of results in Dieudonné; P2 was reclassified on 2026-12-18 after the maintainer confirmed the finite-partition remark following (5.3.6), p. 96 of the cited fourth printing (1963); P3 and the coordinatewise part of P5 are *proved, source not located*, with no originality inferred; the positive part of P6 is *derived from local definitions*; the failures are counterexamples. Here *source not located* records the outcome of the bounded search, not a suggestion that the elementary construction is absent from the literature. None is put forward as new. ([Proof obligations](docs/investigations/RCDS-005.md#proof-obligations), [claim classification](docs/research-methodology.md#claim-classification))
- **What remains unverified.** Reviews so far are maintainer self-reviews and AI reviews; independent review by a person ([issue #21](https://github.com/cdcavell/RCDS/issues/21)) is open. The maintainer personally verified the 17 evidence-table locators and supplementary P2 remark on 2026-12-18; this establishes source traceability, not independent mathematical review. The finite checks (exhaustive on $\{-1, 0, 1\}^N$ for $N \le 6$, targeted boundary tests, and 1,000 fixed-seed generated cases per property for even lengths up to 64) illustrate the results and prove none of them. ([Review status](docs/investigations/RCDS-005.md#review-status))
- **What would overturn it.** An error in any argument found on review, a sequence in $\ell^2$ whose even or odd part is not square-summable, or a pair $x \le x'$ for which $u(x) \le u(x')$ fails (or the converse) under the coordinatewise/product orders. A source that already states a result would change its classification to *reproduction*, not its truth. A negative, modest or already-known outcome is recorded as a valid completion.
- **What it does not show.** Novelty; anything about iterating $u$ or about orders, norms or index sets the record did not choose; and any physical, causal, temporal or philosophical claim. The coordinatewise order is a partial order on sequences, not a causal order.
- **Why it matters to the programme.** The maintainer accepted the draft's bounded programme comparison on 2026-12-15: RCDS-005 offers motivation only for RCDS-003 until new categorical obligations exist, supplies RCDS-006 with a mathematical example only, and has no material connection to RCDS-007. RCDS-005 remains provisional pending independent review; any later use must say so.

**Why a possibly already-known construction is a useful first specimen.** RCDS-005 is small and concrete. It runs the whole research process end to end on one map: fixed definitions, a bounded literature search, written proofs, counterexamples, finite checks and review. It also separates properties that are easy to run together, such as norm preservation, smoothness and order preservation, and shows that the order result depends on which order is chosen. If the construction turns out to be textbook material, the specimen has still tested whether the process records that honestly, and it gives later investigations a baseline whose status is recorded instead of assumed. None of this is a claim that RCDS-005 is a mathematical contribution.

To check it yourself: read the [question](docs/investigations/RCDS-005.md#question) and [definitions](docs/investigations/RCDS-005.md#definitions-and-assumptions), then the [results](docs/investigations/RCDS-005.md#results) and [counterexamples](docs/investigations/RCDS-005.md#counterexamples-and-failed-approaches), and run the finite checks with `dotnet run --project src/RCDS.Rcds005.FiniteChecks --configuration Release`. Errors are welcome as issues; see [contributing](CONTRIBUTING.md).

## RCDS Interactive Laboratory

Explore bounded computational examples from RCDS-001 through RCDS-007 using your own inputs. The explorers are educational interfaces to the shared, exact C# engine in `RCDS.Core`, with editable inputs, presets and copyable reproducibility details.

| Explorer | What you can calculate | Research record |
| --- | --- | --- |
| RCDS-001 — Guarded feedback on streams (`/Laboratory/Rcds001`) | The guarded solution and traced output of one feedback loop on an integer input prefix, stage by stage, with a check of your own candidate; censuses of guarded and unguarded solutions, of chain maps and prefix-causal functions, and of sections on small truncated chains. Finite checks; they do not establish statements about streams. | [RCDS-001](docs/investigations/RCDS-001.md) · [Independent review #122](https://github.com/cdcavell/RCDS/issues/122) |
| RCDS-002 — Freyd's self-similar interval (`/Laboratory/Rcds002`) | The gluing G(X) of a finite diagram with its copy maps and identified pairs, compared with the coend M ⊗ X; typed sector complexes with exact dyadic enclosures and connecting-map squares; binary digits of finite coalgebras and rational points with both overlap choices; and the finite witnesses behind the RCDS-005 and RCDS-003 comparisons. Finite checks; they do not establish terminality or identify infinite complexes. | [RCDS-002](docs/investigations/RCDS-002.md) · [Independent review #141](https://github.com/cdcavell/RCDS/issues/141) |
| RCDS-003 — Fixed points of P(X) = X × X (`/Laboratory/Rcds003`) | The product functor on finite functions, algebra and coalgebra morphism censuses between finite structures, every map X → X × X for small X, and the Cantor-pairing fixed point on ℕ with its two witness morphisms. Finite checks; they do not establish initiality, terminality or canonicality. | [RCDS-003](docs/investigations/RCDS-003.md) · [Independent review #104](https://github.com/cdcavell/RCDS/issues/104) |
| RCDS-004 — Finite causal sets in 1+1 Minkowski space (`/Laboratory/Rcds004`) | The causal relation induced on up to eight events with exact rational coordinates, its order-axiom witnesses and Alexandroff sets, condition (1) against your own claimed order, the null-coordinate images in ℓ² with their coordinatewise and lexicographic orders, and an order-isomorphism search between two event sets. Finite checks; they do not establish E1–E4 in general, a faithful embedding or any geometric or physical claim. | [RCDS-004](docs/investigations/RCDS-004.md) · [Independent review #187](https://github.com/cdcavell/RCDS/issues/187) |
| RCDS-005 — Finite unfolding (`/Laboratory/Rcds005`) | Even/odd splitting and recomposition, squared-norm decomposition, linearity, coordinatewise and lexicographic order, and prefix observation collisions. | [RCDS-005](docs/investigations/RCDS-005.md) · [Independent review #21](https://github.com/cdcavell/RCDS/issues/21) |
| RCDS-006 — Joint observation (`/Laboratory/Rcds006`) | Individual and joint outputs of finite families of integer matrices, exact ranks and common kernels, collision witnesses, and a finite subfamily preserving the common kernel. | [RCDS-006](docs/investigations/RCDS-006.md) · [Independent review #89](https://github.com/cdcavell/RCDS/issues/89) |
| RCDS-007 — Relational clock (`/Laboratory/Rcds007`) | Exact quarter-turn values in the declared two-spin instance: conditioning probability, conditional expectation, clock overlap and recurrence, zero-state shift and clock/rest swap. The supplied clock parameter and order are not derived. | [RCDS-007](docs/investigations/RCDS-007.md) · [Independent review #204](https://github.com/cdcavell/RCDS/issues/204) |

**No installation?** The [archived finite examples](docs/archived-finite-examples.md) show eight exact laboratory outputs, a representative case and a failure or boundary case for each of the four investigations, recorded at tag `v0.0.0-alpha-5`. They are archived outputs for fixed inputs, not a calculator and not a proof, and a C# test keeps them equal to what the laboratory prints.

**Run the laboratory locally** from the repository root with the SDK specified in `global.json`:

```powershell
dotnet restore --locked-mode
dotnet run --project src/RCDS.Web --launch-profile https
```

Open `https://localhost:7209/Laboratory` once the application is listening (the `https` profile also binds `http://localhost:5195`). For HTTP-only startup use `dotnet run --project src/RCDS.Web --launch-profile http` and open `http://localhost:5195/Laboratory`. On Windows or macOS, if the HTTPS development certificate is not trusted, run `dotnet dev-certs https --trust` and restart the application. Use the actual listening address if your local configuration overrides the default. No sign-in is required for the laboratory pages. See the [software laboratory guide](docs/software-laboratory.md#interactive-laboratory-issue-93) for example routes, input limits and configuration.

**Scope and availability.** These are bounded, exact finite-dimensional mathematical demonstrations, not proofs of infinite-dimensional statements, independent mathematical review, empirical validation or physical models. The NCAT-derived ASP.NET Core application on `main` hosts the calculators locally; GitHub Pages provides documentation only. No public calculator is deployed.

## Further reading

After [Start here](#start-here-the-current-mathematical-result):

1. [Research status](RESEARCH_STATUS.md): the investigation register, the current priority and what is not claimed.
2. [Research methodology](docs/research-methodology.md): the investigation lifecycle, the traceability chain from question to manuscript, and claim classification.
3. [RCDS-005 record](docs/investigations/RCDS-005.md): the full record, including prior literature, the arguments, revision history and review log.
4. [Bibliography](literature/bibliography.bib) and [attribution policy](docs/attribution-policy.md).
5. [Living preprint](docs/paper/preprint.md) (canonical URL <https://cdcavell.github.io/RCDS/docs/paper/preprint.html>): a provisional synthesis of the active investigation records, revised as they change; not peer reviewed or independently reviewed, and no finalized paper exists yet. Its rules and revision lifecycle are in the [working paper guide](docs/paper/README.md).
6. [Contributing](CONTRIBUTING.md) and [roadmap](docs/roadmap.md).

## Development environment

Everything needs the .NET SDK selected in `global.json` (10.0 or later). To reproduce the research code only:

```powershell
dotnet restore --locked-mode
dotnet run --project src/RCDS.Rcds005.FiniteChecks --configuration Release
dotnet run --project src/RCDS.Rcds006.FiniteChecks --configuration Release
dotnet test --project tests/RCDS.Core.Tests --configuration Release
```

To build and test everything, including the inherited application, and run that application (Docker is needed only for Docker Compose):

```powershell
dotnet build --configuration Release
dotnet test --configuration Release
dotnet run --project src/RCDS.Web --launch-profile https
```

With the application running, open `https://localhost:7209/Laboratory` (or the actual listening address) for the [RCDS Interactive Laboratory](#rcds-interactive-laboratory).

The [software laboratory](docs/software-laboratory.md) document covers the inherited scaffold in full: template options, authentication and endpoint access, data access and migrations, Docker Compose, configuration and health checks. The [project site README](site/README.md) explains how to build the site locally, and [repository controls](eng/repository-controls/README.md) cover the branch model and rulesets.

### Implementation language

RCDS uses C# and .NET for all engine functionality and engine tests. Other languages may support repository operations and presentation. See the [contribution guidelines](CONTRIBUTING.md#implementation-language-policy) for details.

## What is inherited and what is RCDS work

Most of the code in this repository is not research. RCDS was generated from the [NetCoreApplicationTemplate](https://github.com/AsiBackbone/NetCoreApplicationTemplate) (NCAT) v2.11.17 ASP.NET Core scaffold, whose application now hosts the local laboratory pages but implements no RCDS mathematics. The RCDS research code is [`src/RCDS.Core`](src/RCDS.Core/), the finite-check runners and [`tests/RCDS.Core.Tests`](tests/RCDS.Core.Tests/); the research record is `RESEARCH_STATUS.md`, `docs/` and the bibliography. The pristine scaffold is kept on the `ncat-baseline` branch and the `ncat/v2.11.17` tag.

The full provenance table, why the application is here and what happens to it if the research does not need it are in the [software laboratory guide](docs/software-laboratory.md#inherited-scaffold-and-rcds-work); the projects are listed in [`src/`](src/README.md) and [`tests/`](tests/README.md).

## About the name

In this repository RCDS means *Recursive Causal Differentiable Structure*. It is unrelated to robust conjugate direction search (RCDS), an online optimization method used in accelerator tuning ([Huang, Corbett, Safranek and Wu, IPAC 2013](https://proceedings.jacow.org/IPAC2013/papers/tupwo064.pdf)), and to Recursive Causal Discovery, a causal-discovery method whose Python package is named `rcd` ([Mokhtarian, Elahi, Akbari and Kiyavash, JMLR 26, 2025](https://jmlr.org/papers/v26/24-0384.html)). Both are listed in the [bibliography](literature/bibliography.bib). When citing this project, use the full name. The word *causal* in the name describes the wider programme. RCDS-001 uses a categorical notion of causality, expressed on streams by prefix dependence; RCDS-003, RCDS-005 and RCDS-006 do not use a notion of causality in their current mathematical scopes. None establishes a physical causal or spacetime claim.

## License

Copyright (c) 2026 Christopher D. Cavell. RCDS is dual-licensed by content type:

| Content | License |
| --- | --- |
| **Code:** source code, tests, build and configuration files, scripts, workflows, the site builder in `eng/site/` and the static site files in `site/`, and anything not listed as documentation | [MIT License](LICENSE.txt) |
| **Documentation:** everything under `docs/` (including the working paper and investigation records), `README.md`, `RESEARCH_STATUS.md`, `CHANGELOG.md`, `CONTRIBUTING.md`, the other Markdown documentation in the repository, `literature/bibliography.bib` as compiled, and the pages generated from these on the [project site](https://cdcavell.github.io/RCDS/) | [Creative Commons Attribution 4.0 International (CC BY 4.0)](LICENSE-CC-BY-4.0.txt) |

Exceptions:

- Code examples and snippets in the documentation are also available under the MIT License, so they can be used in code.
- [`docs/software-laboratory.md`](docs/software-laboratory.md) and the development instructions in this README come from the NetCoreApplicationTemplate scaffold, which is MIT-licensed; that text also remains available under the MIT License.
- Third-party packages and assets keep their own licenses; see [`ASSETS-LICENSES.md`](ASSETS-LICENSES.md), which is not covered by CC BY 4.0. Works cited in the bibliography belong to their authors; the license covers only the bibliography as compiled.

To reuse documentation, credit it as, for example: "RCDS documentation by Christopher D. Cavell (https://github.com/cdcavell/RCDS), licensed under CC BY 4.0", link to the license, and indicate any changes.
