# Draft invitations (not sent)

> **Status: drafts for the maintainer, nothing sent.** See the [outreach plan](README.md) for the ground rules and candidate channels. Each draft keeps its AI-assistance and no-validation statements; edit the wording freely but keep those, and do not use these AI-drafted texts on channels that prohibit them (including Mathematics Stack Exchange). Before posting, check every link and each channel's current rules. Links point to the alpha-5 commit `22d081370aa14358bfd7f8542fbb06445638f960`, the separate RCDS-002 commit `f4b8594c9d176745653d5eb707d5103fb7f588cd`, or the stable review page.

Common facts used below, all taken from the [alpha-5 review packet](../alpha-5-review-packet.md) and the [independent mathematical review](../independent-review.md) page:

- Review page: <https://cdcavell.github.io/RCDS/docs/independent-review.html>
- Submission and independence requirements: <https://cdcavell.github.io/RCDS/docs/alpha-5-review-packet.html#how-to-submit-a-review>
- Orientation estimate: about fifteen minutes to choose an obligation and start reading it; not an estimate of review time.

## Category theory and coalgebra

> **Subject:** Request for independent review of one bounded proof obligation (stream coalgebras / endofunctor fixed points)
>
> I maintain RCDS (Recursive Causal Differentiable Structure), an open research repository. Two investigations in its alpha-5 packet concern bounded category-theoretic constructions, and I am looking for someone independent to check a single proof obligation from either of them:
>
> - **RCDS-001:** one guarded feedback loop on streams over an inhabited set in **Set**, using the relative trace of Basold and Ralaivaosaona (CALCO 2023). Suggested start: Q4, exactly one guarded solution: <https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q4-exactly-one-guarded-solution> (review issue <https://github.com/cdcavell/RCDS/issues/122>; every reviewable part at the same commit: <https://cdcavell.github.io/RCDS/docs/rcds-001-review-packet.html>).
> - **RCDS-003:** fixed points of the product endofunctor X ↦ X × X on **Set**. Suggested start: P2, the empty algebra is initial: <https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p2-the-empty-algebra-is-initial> (review issue <https://github.com/cdcavell/RCDS/issues/104>).
>
> **Background expected:** functors, natural transformations, algebras and coalgebras for an endofunctor, initial and final objects; for RCDS-001 also descending chains of sets and stream coalgebras. **Effort:** about fifteen minutes to orient yourself; the 15-minute route for it lists what to read first: <https://cdcavell.github.io/RCDS/#review-in-15-minutes>. No software is needed.
>
> **Please be aware:** the draft arguments were prepared with AI assistance and so far have been checked only by AI-assisted reviews and by me, so **no finding is independently validated**. I do not claim the results are new; several are standard in character. A review that finds an error, a gap or a missing hypothesis is as useful as one that supports the argument, and an inconclusive review is welcome too.
>
> **How to respond:** a review is a short scoped disposition (supported as written, supported with corrections, unresolved or refuted) posted on the review issue, with your qualifications, independence and what you did not check. The requirements, including a private alternative to posting publicly, are here: <https://cdcavell.github.io/RCDS/docs/alpha-5-review-packet.html#how-to-submit-a-review>. All obligations, grouped by background: <https://cdcavell.github.io/RCDS/docs/independent-review.html#category-theory-and-coalgebra>.
>
> Thank you for considering it. *(This message was drafted with AI assistance.)*

## Functional analysis

> **Subject:** Request for independent review of one bounded proof obligation (even/odd splitting of ℓ²)
>
> I maintain RCDS (Recursive Causal Differentiable Structure), an open research repository. One investigation, RCDS-005, studies the even/odd splitting of real square-summable sequences, u(x) = ((x₀, x₂, …), (x₁, x₃, …)), from ℓ² to ℓ² × ℓ², with interleaving as the proposed inverse in the draft argument. I am looking for someone independent to check one of its six proof obligations.
>
> - Suggested start: P2, norm preservation under the Hilbert direct-sum norm (and failure for the max and sum product norms): <https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-005.md#p2-norm-preservation>
> - The others cover square summability, the inverse identities, Fréchet smoothness, preservation and reflection of coordinatewise order and failure for lexicographic order and recovery from coordinate observations: <https://cdcavell.github.io/RCDS/docs/independent-review.html#functional-analysis>
> - Review issue: <https://github.com/cdcavell/RCDS/issues/21>
>
> **Background expected:** ℓ², convergent series, Hilbert direct sums, bounded linear maps and Fréchet derivatives; order theory for P5. **Effort:** about fifteen minutes to orient yourself; the 15-minute route for it lists what to read first: <https://cdcavell.github.io/RCDS/#review-in-15-minutes>. No software is needed.
>
> **Please be aware:** the draft arguments were prepared with AI assistance and so far have been checked only by AI-assisted reviews and by me, so **no finding is independently validated**. No originality is claimed; much of this is expected to be standard. Corrections, refutations and inconclusive reviews are all welcome and are recorded as results.
>
> **How to respond:** post a short scoped disposition (supported as written, supported with corrections, unresolved or refuted) on the review issue, with your qualifications, independence and what you did not check. The requirements, including a private alternative, are here: <https://cdcavell.github.io/RCDS/docs/alpha-5-review-packet.html#how-to-submit-a-review>.
>
> Thank you for considering it. *(This message was drafted with AI assistance.)*

## Linear algebra

> **Subject:** Request for independent review of one bounded proof obligation (common kernels of linear maps)
>
> I maintain RCDS (Recursive Causal Differentiable Structure), an open research repository. One investigation, RCDS-006, studies a family of linear maps Tᵢ : V → Wᵢ on a finite-dimensional real vector space V and their common kernel K. I am looking for someone independent to check one of three proof obligations.
>
> - Suggested start: P2, a finite subfamily of at most dim V − dim K maps has exactly the same common kernel: <https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-006.md#p2-finite-reduction-preserving-the-common-kernel>
> - P1 (joint injectivity iff zero common kernel) and P3 (individually non-injective maps that jointly separate): <https://cdcavell.github.io/RCDS/docs/independent-review.html#linear-algebra>
> - Review issue: <https://github.com/cdcavell/RCDS/issues/89>
>
> **Background expected:** subspaces, kernels and dimension; the obligation cites Axler 2.37 and 2.39. **Effort:** about fifteen minutes to orient yourself. No software is needed.
>
> **Please be aware:** the draft arguments were prepared with AI assistance and so far have been checked only by AI-assisted reviews and by me, so **no finding is independently validated**. No originality is claimed. Checking the boundary cases (empty family, K = V) and the sharpness of the bound is particularly useful, and a review that finds a problem is as welcome as one that does not.
>
> **How to respond:** post a short scoped disposition (supported as written, supported with corrections, unresolved or refuted) on the review issue, with your qualifications, independence and what you did not check. The requirements, including a private alternative, are here: <https://cdcavell.github.io/RCDS/docs/alpha-5-review-packet.html#how-to-submit-a-review>.
>
> Thank you for considering it. *(This message was drafted with AI assistance.)*

## RCDS-002 (category theory and coalgebra)

Not sent; use only after the maintainer authorizes a channel. Links point to commit `f4b8594c9d176745653d5eb707d5103fb7f588cd`.

> **Subject:** Request for independent review of a reproduction of Freyd's interval theorem (terminal coalgebras in Set)
>
> I maintain RCDS (Recursive Causal Differentiable Structure), an open research repository. One investigation, RCDS-002, provisionally reproduces Theorem 2.1 of Leinster's *A general theory of self-similarity* (attributed there to Freyd): in the category of sets, the unit interval with its two endpoints and the doubling map is the terminal coalgebra for the gluing functor on pairs of sets with two disjoint injective endpoint maps. The record also contains two bounded comparisons with other RCDS constructions. I am looking for someone independent to check one or more parts.
>
> - Review packet, with every part as a pinned link, what to check and what is excluded: <https://cdcavell.github.io/RCDS/docs/rcds-002-review-packet.html>
> - Suggested start: G4, terminality by binary digits, with a separate uniqueness argument: <https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md#g4-terminality-theorem-21>
> - Review issue: <https://github.com/cdcavell/RCDS/issues/141>
>
> **Background expected:** functors, coalgebras and terminal objects, pushouts of sets, binary expansions. No software is needed.
>
> **Please be aware:** the draft arguments were prepared with AI assistance and so far have been checked only by AI-assisted reviews and by me, so **no finding is independently validated**. The result is expected to be standard; no originality is claimed. Corrections, refutations and inconclusive reviews are all welcome and are recorded as results.
>
> **How to respond:** a short scoped disposition (supported as written, supported with corrections, unresolved or refuted) on the review issue, with your qualifications, independence and what you did not check; the packet's *How to submit a review* section has the details, including a private alternative.
>
> Thank you for considering it. *(This message was drafted with AI assistance.)*

## RCDS-004 (Lorentzian causal structure)

Not sent; use only after the maintainer authorizes a channel. Links point to commit `887d3e4a0b06b5c1dedd89297f54abad530c3e09`.

> **Subject:** Request for independent review of a small causal-set reproduction (induced causal order on finite sets of events)
>
> I maintain RCDS (Recursive Causal Differentiable Structure), an open research repository. One investigation, RCDS-004, provisionally reproduces a construction from the definitions of Bombelli, Lee, Meyer and Sorkin, *Space-time as a causal set* (PRL 59, 1987): a finite set of events in a causal spacetime, with the relation induced by the causal past, is a causal set, and the inclusion satisfies their embedding condition (1). The record lists every hypothesis used, three controls (a totally vicious torus, the rational points of 1+1 Minkowski space, and order-isomorphic but non-isometric pairs) and one bounded comparison with another RCDS order. I am looking for someone independent to check one or more parts.
>
> - Review packet, with every part as a pinned link, what to check and what is excluded: <https://cdcavell.github.io/RCDS/docs/rcds-004-review-packet.html>
> - Suggested start: E3, noncircularity of the induced relation in a causal spacetime: <https://github.com/cdcavell/RCDS/blob/887d3e4a0b06b5c1dedd89297f54abad530c3e09/docs/investigations/RCDS-004.md#e3-noncircularity>
> - Review issue: <https://github.com/cdcavell/RCDS/issues/187>
>
> **Background expected:** causal curves, the relations ≤ and J±, causality conditions (as in Minguzzi and Sánchez, *The causal hierarchy of spacetimes*), and elementary order theory. No software is needed.
>
> **Please be aware:** the draft arguments were prepared with AI assistance and so far have been checked only by AI-assisted reviews and by me, so **no finding is independently validated**. The result is expected to be standard, possibly too slight to count as a reproduction, and no originality is claimed; saying so is a welcome outcome. Corrections, refutations and inconclusive reviews are all welcome and are recorded as results.
>
> **How to respond:** a short scoped disposition (supported as written, supported with corrections, unresolved or refuted) on the review issue, with your qualifications, independence and what you did not check; the packet's *How to submit a review* section has the details, including a private alternative.
>
> Thank you for considering it. *(This message was drafted with AI assistance.)*

## General version

For people the maintainer already knows, or a seminar or reading-group list the maintainer belongs to.

> I maintain RCDS (Recursive Causal Differentiable Structure), an open research repository with six small, bounded investigations open for review: guarded recursion on streams, Freyd's interval system and fixed points of the product functor in **Set** (category theory), the even/odd splitting of ℓ² (functional analysis), common kernels of arbitrary indexed families of linear maps on finite-dimensional real vector spaces (linear algebra), and the causal order induced on finite sets of events in a causal spacetime (Lorentzian causal structure). The draft arguments were prepared with AI assistance and **none has been independently checked by a person**, which is the next step the project needs. No novelty is claimed.
>
> Would you, or someone you know, be willing to check just one proof obligation? Each takes about fifteen minutes to orient to and needs no software. Any outcome is useful, including "this step is wrong". Everything is here, grouped by background: <https://cdcavell.github.io/RCDS/docs/independent-review.html>
>
> *(Drafted with AI assistance.)*

## Update comment for AsiBackbone Discussion #89

A comment for the maintainer to post, if approved, on the existing RCDS-005 request (<https://github.com/orgs/AsiBackbone/discussions/89>), so that it points to the current release without opening a duplicate request.

> **Update (2026-12-__):** RCDS has since published a commit-pinned review packet for release `v0.0.0-alpha-5` (commit `22d0813`) covering RCDS-005 and three other investigations: <https://cdcavell.github.io/RCDS/docs/independent-review.html>. Scopes A to D above remain valid for snapshot `c8e53ee`, but a new review is best done against the alpha-5 packet, where RCDS-005's obligations are P1 to P6 at <https://cdcavell.github.io/RCDS/docs/independent-review.html#functional-analysis>. At `c8e53ee` the finite artifact for scope C was a Python script; it has since been replaced by C# checks. Requirements for a review, including a private alternative, are at <https://cdcavell.github.io/RCDS/docs/alpha-5-review-packet.html#how-to-submit-a-review>, and findings should still be linked from <https://github.com/cdcavell/RCDS/issues/21>. No independent human review of RCDS-005 has been received so far; the two comments above are AI-assisted and are recorded as such.
>
> *(Drafted with AI assistance (Anthropic Claude) at the maintainer's request.)*

---

Drafted by Anthropic Claude (AI) at the maintainer's request for issue [#151](https://github.com/cdcavell/RCDS/issues/151); the RCDS-004 draft was added by Anthropic Claude (AI) under issue [#187](https://github.com/cdcavell/RCDS/issues/187). **Review status:** not yet reviewed by the maintainer.
