# Invitation drafts (not sent)

> **Status: nothing sent.** This file holds two groups of drafts. The wording of the [five priority and general drafts](#priority-and-general-invitations-issue-512) was approved on 2026-12-30 under [#512](https://github.com/cdcavell/RCDS/issues/512). The [earlier drafts](#earlier-drafts-and-what-was-approved) were approved on 2026-12-21 under [#151](https://github.com/cdcavell/RCDS/issues/151), except the revised RCDS-004 wording. Actual outreach requires separate maintainer authorization.

See the [outreach plan](README.md) for the ground rules and candidate channels. Keep the AI-assistance and no-validation statements if you edit a draft. Do not use these AI-drafted texts on channels that prohibit them, including Mathematics Stack Exchange. Before posting, check every link and the channel's current rules. The evidence pins are the review snapshots listed in the [outreach plan](README.md), not the latest release commit. The [independent review page](../independent-review.md) is the stable address to share, and [#207](https://github.com/cdcavell/RCDS/issues/207) coordinates the seven mathematical and six literature and methodology reviews.

## Priority and general invitations (issue #512)

**Status: wording approved 2026-12-30; not sent.** Christopher D. Cavell approved the wording of all five drafts on 2026-12-30, as they stood at [commit `0b36745`](https://github.com/cdcavell/RCDS/blob/0b36745b9bd5f07927946b876467c9d93430491b/docs/_reviewer-outreach/invitations.md) in [PR #532](https://github.com/cdcavell/RCDS/pull/532).

**Limits of the approval.** It covers preparation only. It does not authorize distribution or contact with any individual. All independent-review requirements and closure conditions stay as they are. The revised RCDS-004 wording is not part of it. A later change to the wording of any of the five needs a new approval.

The order of the four targeted drafts follows the [reviewer-discovery priorities](../independent-review.md#current-reviewer-discovery-priorities) in [#207](https://github.com/cdcavell/RCDS/issues/207). It is an attention order only: all thirteen gates are open in parallel.

| Draft | Audience | Gate and type | Evidence commit | Suggested first part |
| --- | --- | --- | --- | --- |
| [1. RCDS-006](#invitation-1-rcds-006-joint-linear-observation) | Linear algebra, functional analysis, observation models | [#89](https://github.com/cdcavell/RCDS/issues/89), mathematical | `c46a77a7cb664f6d3b7689704c5af1d448680dc0` | P2 (scope B) |
| [2. RCDS-013](#invitation-2-rcds-013-transformation-and-recoverable-traces) | Order and graph theory, recoverability | [#315](https://github.com/cdcavell/RCDS/issues/315), literature and methodology | `11d29507de153d353753781d97884f6803e8be90`; presentation `a390672e4c4191f76169939d59eb40ff4edae425` | V2 (scope B), or Y3 with Y5, or L9(3) (scope C) |
| [3. RCDS-011](#invitation-3-rcds-011-internal-observability) | Graph theory, distributed computing, logic | [#276](https://github.com/cdcavell/RCDS/issues/276), literature and methodology | `88bf7aab35df78aa94be72f29a6d1d95b478110e` | Reversal-free-walk argument (scope C), or D1–D5 (scope B) |
| [4. RCDS-012](#invitation-4-rcds-012-structural-sufficiency) | Logic, finite models, definability | [#312](https://github.com/cdcavell/RCDS/issues/312), literature and methodology | `ce44f16a32cc41ca000a6f9ede1bd3eb8aead309` | K1 and baseline sufficiency (scope B), or the fiber criterion with X1–X8 (scope C) |
| [5. General](#invitation-5-general-invitation) | Known colleagues, seminars, reading groups | All thirteen, through [#207](https://github.com/cdcavell/RCDS/issues/207) | Each gate's own pin | Reader's choice |

A review of a named part is partial coverage. It does not replace a gate's full review obligations, and no draft changes a gate, a disposition or a review status.

### Invitation 1: RCDS-006, joint linear observation

**Wording approved 2026-12-30 (#512) — not sent.** Replaces the [2026-12-21 linear algebra draft](#linear-algebra).

> **Subject:** Would you check one short linear algebra argument? (common kernels of linear maps)
>
> I maintain RCDS (Recursive Causal Differentiable Structure), an open research repository, and I am seeking a technically informed independent human reviewer who did not help produce the argument, to check one bounded part.
>
> **The question.** Several linear maps are applied to the same unknown vector. Which vectors can the results tell apart, and how many of the maps are really needed? Two vectors give the same results exactly when their difference lies in the common kernel K.
>
> **The part to check: P2 (scope B).** Let V be a finite-dimensional real vector space with any indexed family of linear maps out of it, possibly infinite. P2 argues that at most dim V − dim K of those maps already have the same common kernel K. Does each step hold, including the empty family, K = V and dim V = 0? The bound is met by coordinate maps, and the finite conclusion can fail in infinite dimensions; those examples are listed separately under "Exact validation cases".
>
> - P2 at the reviewed commit: <https://github.com/cdcavell/RCDS/blob/c46a77a7cb664f6d3b7689704c5af1d448680dc0/docs/investigations/RCDS-006.md#p2-finite-reduction-preserving-the-common-kernel>
> - Examples and edge cases: <https://github.com/cdcavell/RCDS/blob/c46a77a7cb664f6d3b7689704c5af1d448680dc0/docs/investigations/RCDS-006.md#exact-validation-cases-issue-82>
> - Review packet, with P1, P3 and the other parts if you prefer one of those: <https://cdcavell.github.io/RCDS/docs/rcds-006-review-packet.html>
>
> **Background:** kernels, subspaces and dimension; quotient spaces, functional analysis or observation models also fit.
>
> **Limits.** This is a mathematical review of one part, not of the whole investigation. Exact linear maps only: no noise, physical measurement or observer is modeled. The result is provisional. It is also the formal observation example in a wider comparison of four RCDS records, but confirming P2 would not validate the full investigation or that comparison. The arguments were prepared with AI assistance, and earlier AI and maintainer checks are not independent review. **No finding has been independently validated**, and none is claimed to be new.
>
> **How to respond.** Post publicly on <https://github.com/cdcavell/RCDS/issues/89>, or use the form at <https://github.com/cdcavell/RCDS/issues/new?template=review-verdict.yml> and select #89. Both need a GitHub account and publish what you submit; the form creates a separate verdict issue. For private review, see <https://cdcavell.github.io/RCDS/docs/independent-review.html#submit-a-review-verdict>. No private form is available. A GitHub request to arrange a private channel is itself public: omit the review and private identity, qualification and contact details until a private route is agreed. Publication of any private summary and attribution requires your permission.
>
> For either reporting route, please give your name or another attributable identity, relevant expertise, independence and any conflicts, the date, the commit (`c46a77a7cb664f6d3b7689704c5af1d448680dc0`), the part and review scope you checked, the source versions and locators you personally consulted, your reasoning, evidence link, what you did not check, follow-up needs, and any AI assistance (tool and role). Your own judgment is what counts; an AI-generated assessment alone does not. Choose one: **supported as written**, **supported with correction**, **unresolved** or **refuted**. Corrections, counterexamples and refutations are as useful as support.
>
> **Effort.** About fifteen minutes to get oriented. A careful review takes longer. No software is needed; any programs in the repository are optional illustrations, not proof.
>
> Thank you for considering it. *(This message was drafted with AI assistance.)*

### Invitation 2: RCDS-013, transformation and recoverable traces

**Wording approved 2026-12-30 (#512) — not sent.** New draft; there was no earlier RCDS-013 invitation.

> **Subject:** Would you check one short argument about finite orders and lost history?
>
> I maintain RCDS (Recursive Causal Differentiable Structure), an open research repository, and I am seeking a technically informed independent human reviewer who did not help produce the record, to check one bounded part of a planning study.
>
> **The question.** Take a strict partial order on a fixed finite carrier. An admissible step adds a chosen ordered pair and its transitive consequences; it may leave the order unchanged. What evidence of the step survives in the result, what has to be supplied from outside, and what stays ambiguous about the past?
>
> **The part to check.** Please choose any one:
>
> 1. **V2 (scope B; suggested start).** For an allowed step, the order changes exactly when the two elements were unrelated, and a changed order is never isomorphic to the original. <https://github.com/cdcavell/RCDS/blob/11d29507de153d353753781d97884f6803e8be90/docs/rcds-013-preliminary-definitions.md#propositions>
> 2. **Y3 and Y5 (scope C).** What the elements at or below chosen marks reveal about a step. The marks and the full set of elements are supplied, and Y3 separates the cases where it is also known that a change happened. Y5 adds a reading kept from before the step. Is the supplied information counted correctly? <https://github.com/cdcavell/RCDS/blob/11d29507de153d353753781d97884f6803e8be90/docs/rcds-013-preliminary-definitions.md#horizon-propositions>
> 3. **L9, part 3 (scope C).** For a known nonempty history of genuine changes, only the labeled final order and the number of steps are supplied. The starting order and token set are recovered exactly when the positive step count equals the number of related pairs. The total order of the tokens is recovered only when there is a single related pair. <https://github.com/cdcavell/RCDS/blob/11d29507de153d353753781d97884f6803e8be90/docs/rcds-013-preliminary-definitions.md#composition-propositions>
>
> - Whole planning record at the reviewed commit: <https://github.com/cdcavell/RCDS/blob/11d29507de153d353753781d97884f6803e8be90/docs/rcds-013-preliminary-definitions.md>
> - How it was later presented on the site (separate commit): <https://github.com/cdcavell/RCDS/blob/a390672e4c4191f76169939d59eb40ff4edae425/docs/rcds-013-preliminary-definitions.md#phase-0h-final-rectification-of-the-site-preprint-and-laboratory-issue-300>
> - All review scopes: <https://cdcavell.github.io/RCDS/docs/independent-review.html#rcds-013-literature-and-methodology-review>
>
> **Background:** finite order or graph theory, structural transformation, or questions of recoverability and access to information. If you know a source that already covers one of these statements, that is especially useful.
>
> **Limits.** This is a literature and methodology review of Phases 0A–0H. RCDS-013 is still only **planned**, with the decision **Revise/defer**: no target has been selected or activated, and a favorable review would not approve one. "Step" and "history" describe order operations, not physical time. The later RCDS-013 expansion (#318) and its separate bounded C0 decision are outside this review. The arguments were prepared with AI assistance. **No finding has been independently validated**, and none is claimed to be new.
>
> **How to respond.** Post publicly on <https://github.com/cdcavell/RCDS/issues/315>, or use the form at <https://github.com/cdcavell/RCDS/issues/new?template=review-verdict.yml> and select #315. Both need a GitHub account and publish what you submit; the form creates a separate verdict issue. For private review, see <https://cdcavell.github.io/RCDS/docs/independent-review.html#submit-a-review-verdict>. No private form is available. A GitHub request to arrange a private channel is itself public: omit the review and private identity, qualification and contact details until a private route is agreed. Publication of any private summary and attribution requires your permission.
>
> For either reporting route, please give your name or another attributable identity, relevant expertise, independence and any conflicts, the date, the commit (`11d29507de153d353753781d97884f6803e8be90`), the part and review scope you checked, the source versions and locators you personally consulted, your reasoning, evidence link, what you did not check, follow-up needs, and any AI assistance (tool and role). Your own judgment is what counts; an AI-generated assessment alone does not. Choose one: **supported as written**, **supported with correction**, **unresolved** or **disagrees**. Corrections, counterexamples and disagreements are as useful as support.
>
> **Effort.** About fifteen minutes to get oriented. A careful review takes longer. No software is needed; any programs in the repository are optional illustrations, not proof.
>
> Thank you for considering it. *(This message was drafted with AI assistance.)*

### Invitation 3: RCDS-011, internal observability

**Wording approved 2026-12-30 (#512) — not sent.** New draft; there was no earlier RCDS-011 invitation.

> **Subject:** Would you check one argument about what a graph looks like from inside?
>
> I maintain RCDS (Recursive Causal Differentiable Structure), an open research repository, and I am seeking a technically informed independent human reviewer who did not help produce the record, to check one bounded part of a planning study.
>
> **The question.** A structure and what can be told about it from one place inside it are different things. Here the structure is a finite, connected, simple undirected graph with at least two vertices and locally numbered edge ends. The view is the port-labeled tree of all walks from a chosen root, without vertex identifiers or a supplied size bound. Which properties does that view settle, and which can it never settle?
>
> **The part to check.** Please choose either:
>
> 1. **The reversal-free-walk argument (scope C; suggested start).** In the declared class, the complete view settles whether the graph has a cycle. Every tree admits a sufficient finite-depth view for confirming acyclicity, but no finite-depth view of a cyclic graph can establish cyclicity across that class. Are both directions right? <https://github.com/cdcavell/RCDS/blob/88bf7aab35df78aa94be72f29a6d1d95b478110e/docs/rcds-011-preliminary-definitions.md#restricted-full-and-additional-information-controls>
> 2. **The model, D1–D5 (scope B).** Are the graph, the view, the comparison of views and the allowed access stated consistently, with nothing extra assumed to be visible? A 4-cycle and a 5-cycle with matching edge numbers give the same complete view, so size is not settled. <https://github.com/cdcavell/RCDS/blob/88bf7aab35df78aa94be72f29a6d1d95b478110e/docs/rcds-011-preliminary-definitions.md#declared-model-and-observation-signature-l-unless-marked-s>
>
> - Whole planning record at the reviewed commit: <https://github.com/cdcavell/RCDS/blob/88bf7aab35df78aa94be72f29a6d1d95b478110e/docs/rcds-011-preliminary-definitions.md>
> - Review packet, with all scopes and sources: <https://cdcavell.github.io/RCDS/docs/rcds-011-planning-review-packet.html>
>
> **Background:** graph theory, logic, distributed computing (anonymous networks), observational equivalence or finite-depth views.
>
> **Limits.** This is a literature and methodology review of Phases 0–5. RCDS-011 is still only **planned**, with the decision **Revise/defer** (recorded after the reviewed commit; the packet links it): no reproduction has been activated. The arguments hold only for the declared model. A depth limit is a limit on the view; it does not show that the structure has no overall boundary, and nothing physical is claimed. The arguments were prepared with AI assistance. **No finding has been independently validated**, and none is claimed to be new.
>
> **How to respond.** Post publicly on <https://github.com/cdcavell/RCDS/issues/276>, or use the form at <https://github.com/cdcavell/RCDS/issues/new?template=review-verdict.yml> and select #276. Both need a GitHub account and publish what you submit; the form creates a separate verdict issue. For private review, see <https://cdcavell.github.io/RCDS/docs/independent-review.html#submit-a-review-verdict>. No private form is available. A GitHub request to arrange a private channel is itself public: omit the review and private identity, qualification and contact details until a private route is agreed. Publication of any private summary and attribution requires your permission.
>
> For either reporting route, please give your name or another attributable identity, relevant expertise, independence and any conflicts, the date, the commit (`88bf7aab35df78aa94be72f29a6d1d95b478110e`), the part and review scope you checked, the source versions and locators you personally consulted, your reasoning, evidence link, what you did not check, follow-up needs, and any AI assistance (tool and role). Your own judgment is what counts; an AI-generated assessment alone does not. Choose one: **supported as written**, **supported with correction**, **unresolved** or **disagrees**. Corrections, counterexamples and disagreements are as useful as support.
>
> **Effort.** About fifteen minutes to get oriented. A careful review takes longer. No software is needed; any programs in the repository are optional illustrations, not proof.
>
> Thank you for considering it. *(This message was drafted with AI assistance.)*

### Invitation 4: RCDS-012, structural sufficiency

**Wording approved 2026-12-30 (#512) — not sent.** New draft; there was no earlier RCDS-012 invitation.

> **Subject:** Would you check one small question about when a description is enough?
>
> I maintain RCDS (Recursive Causal Differentiable Structure), an open research repository, and I am seeking a technically informed independent human reviewer who did not help produce the record, to critique one bounded part of a planning study.
>
> **The question.** A finite system lists its permitted labeled moves, a current state and a chosen label. Is that enough to settle whether the state actually reached is a dead end? The study says no in general, because several outcomes may be permitted and only one is realized. It then asks what extra information would close the gap.
>
> **The part to check.** Please choose either:
>
> 1. **K1 and baseline sufficiency (scope B; suggested start).** Is the two-outcome counterexample correct, and is the condition for when the description is enough stated correctly? <https://github.com/cdcavell/RCDS/blob/ce44f16a32cc41ca000a6f9ede1bd3eb8aead309/docs/rcds-012-preliminary-definitions.md#baseline-sufficiency> (all controls K1–K9: <https://github.com/cdcavell/RCDS/blob/ce44f16a32cc41ca000a6f9ede1bd3eb8aead309/docs/rcds-012-preliminary-definitions.md#what-the-pilot-settles-by-hand>)
> 2. **Extra information (scope C).** Is the criterion for a sufficient extra datum right <https://github.com/cdcavell/RCDS/blob/ce44f16a32cc41ca000a6f9ede1bd3eb8aead309/docs/rcds-012-preliminary-definitions.md#what-an-extra-datum-is>, and do controls X1–X8 apply it correctly, including the difference between imposing a rule and supplying data? <https://github.com/cdcavell/RCDS/blob/ce44f16a32cc41ca000a6f9ede1bd3eb8aead309/docs/rcds-012-preliminary-definitions.md#control-matrix>
>
> A related question for logicians: does the record keep "determined by the description" apart from "implicitly definable"? <https://github.com/cdcavell/RCDS/blob/ce44f16a32cc41ca000a6f9ede1bd3eb8aead309/docs/rcds-012-preliminary-definitions.md#does-the-definability-distinction-apply>
>
> - Whole planning record at the reviewed commit: <https://github.com/cdcavell/RCDS/blob/ce44f16a32cc41ca000a6f9ede1bd3eb8aead309/docs/rcds-012-preliminary-definitions.md>
> - Review packet, with all scopes and sources: <https://cdcavell.github.io/RCDS/docs/rcds-012-phase-0-review-packet.html>
>
> **Background:** mathematical logic, definability, finite models, transition systems or information sufficiency.
>
> **Limits.** This is a literature and methodology review of Phase 0. RCDS-012 is still only **planned**, with the decision **C0**: no suitable bounded target was found within the audit. I am asking for a critique of the method and that decision, not for verification of an activated result. The study declares no observation channel, so it makes no claim about what an observer could see. The arguments were prepared with AI assistance. **No finding has been independently validated**, and none is claimed to be new.
>
> **How to respond.** Post publicly on <https://github.com/cdcavell/RCDS/issues/312>, or use the form at <https://github.com/cdcavell/RCDS/issues/new?template=review-verdict.yml> and select #312. Both need a GitHub account and publish what you submit; the form creates a separate verdict issue. For private review, see <https://cdcavell.github.io/RCDS/docs/independent-review.html#submit-a-review-verdict>. No private form is available. A GitHub request to arrange a private channel is itself public: omit the review and private identity, qualification and contact details until a private route is agreed. Publication of any private summary and attribution requires your permission.
>
> For either reporting route, please give your name or another attributable identity, relevant expertise, independence and any conflicts, the date, the commit (`ce44f16a32cc41ca000a6f9ede1bd3eb8aead309`), the part and review scope you checked, the source versions and locators you personally consulted, your reasoning, evidence link, what you did not check, follow-up needs, and any AI assistance (tool and role). Your own judgment is what counts; an AI-generated assessment alone does not. Choose one: **supported as written**, **supported with correction**, **unresolved** or **disagrees**. Corrections, counterexamples and disagreements are as useful as support.
>
> **Effort.** About fifteen minutes to get oriented. A careful review takes longer. No software is needed; any programs in the repository are optional illustrations, not proof.
>
> Thank you for considering it. *(This message was drafted with AI assistance.)*

### Invitation 5: general invitation

**Wording approved 2026-12-30 (#512) — not sent.** Replaces the [2026-12-21 general version](#general-version). For people the maintainer already knows, a seminar or reading group the maintainer belongs to, or another separately approved audience.

> **Subject:** Would you check one small part of an open research project?
>
> I maintain RCDS (Recursive Causal Differentiable Structure), an open repository of small, bounded studies in mathematics and its foundations. I am seeking technically informed independent human reviewers who did not help produce the material they review, to check one part each. You do not need to know the project.
>
> **What is open.** There are thirteen separate reviews, and you can start with any of them:
>
> - **Seven mathematical reviews (RCDS-001 to 007):** recursion on streams, self-similarity of the interval, fixed points of a functor, causal order on finite sets of events, splitting square-summable sequences, common kernels of linear maps, and a finite quantum clock model.
> - **Six literature and methodology reviews (RCDS-008 to 013):** planning studies on accessible regions and order, duality, declared time, views from inside a graph, when a description is enough, and what survives a structural change. None has an activated target.
>
> **Where help is most useful now:** RCDS-006 (linear algebra), RCDS-013 (finite orders), RCDS-011 (graphs seen from inside) and RCDS-012 (logic and finite models). This is where I am looking for reviewers first, not a ranking or a required order.
>
> **Why those four.** A recent comparison put them side by side and asked what observations made inside a structure can distinguish, what further information may be needed, and what traces survive when the structure changes. It is provisional and limited to those records. It found no formal bridge between them, and it has not been independently validated.
>
> **Please be aware.** The studies and this message were prepared with AI assistance. **No finding has been independently validated**, including RCDS-005, which I accepted for the working paper without independent review and which is still open for one. Nothing is claimed to be new, peer reviewed or confirmed by experiment.
>
> **How to take part.** Choose a part, by background, at <https://cdcavell.github.io/RCDS/docs/independent-review.html>. The full list of reviews is at <https://github.com/cdcavell/RCDS/issues/207>. Expect about fifteen minutes to get oriented; a careful review takes longer. No software is needed; any programs in the repository are optional illustrations, not proof. One checked part is partial coverage of its review, and that is welcome.
>
> Post publicly on the review's own issue, or use the form at <https://github.com/cdcavell/RCDS/issues/new?template=review-verdict.yml>. Both need a GitHub account and publish what you submit; the form creates a separate verdict issue. For private review, see <https://cdcavell.github.io/RCDS/docs/independent-review.html#submit-a-review-verdict>. No private form is available. A GitHub request to arrange a private channel is itself public: omit the review and private identity, qualification and contact details until a private route is agreed. Publication of any private summary and attribution requires your permission.
>
> For either reporting route, please give your name or another attributable identity, relevant expertise, independence and any conflicts, the date, the exact commit named by that review, the part and review scope you checked, the source versions and locators you personally consulted, your reasoning, evidence link, what you did not check, follow-up needs, and any AI assistance (tool and role). Your own judgment is what counts; an AI-generated assessment alone does not. The outcomes are **supported as written**, **supported with correction**, **unresolved**, and **refuted** for a mathematical review or **disagrees** for a methodology review. "This step is wrong" is as useful as "this step is right".
>
> Thank you for considering it, or for passing it to someone who might. *(This message was drafted with AI assistance.)*

## Earlier drafts and what was approved

> **Status: invitation drafts approved, nothing sent.** This applies to the drafts in this part only, with the RCDS-004 and Discussion #89 exceptions in the table.

The maintainer's 2026-12-21 approval under [#151](https://github.com/cdcavell/RCDS/issues/151) covers the wording in the [approved version of this file, commit `21c671b`](https://github.com/cdcavell/RCDS/blob/21c671b46828bbe93b61b6cc660fcbbf01d03a05/docs/_reviewer-outreach/invitations.md). It covers preparation, not distribution. The sections below keep those drafts.

| Draft below | Covered by the 2026-12-21 approval? |
| --- | --- |
| Category theory and coalgebra (RCDS-001, RCDS-003); Functional analysis (RCDS-005); RCDS-002; RCDS-007; RCDS-008 | Yes; wording unchanged |
| Linear algebra (RCDS-006); General version | Yes; wording unchanged. Replaced on 2026-12-30 by invitations 1 and 5 above, and kept as history |
| RCDS-004 | Only the earlier wording, in the approved version linked above. The 2026-12-25 revision below still needs approval |
| Update comment for AsiBackbone Discussion #89 | Approved, then withdrawn on 2026-12-30; do not send |

RCDS-009 and RCDS-010 have no targeted draft; the general invitation above covers them.

Common facts used in the earlier drafts:

- Review page: <https://cdcavell.github.io/RCDS/docs/independent-review.html>
- Submission and independence requirements: use the applicable dedicated packet, including its private alternative.
- Orientation estimate: about fifteen minutes to choose a bounded part and start reading it; not an estimate of review time. No software is needed to review the written mathematics or planning audit.

## Category theory and coalgebra

> **Subject:** Request for independent review of one bounded proof obligation (stream coalgebras / endofunctor fixed points)
>
> I maintain RCDS (Recursive Causal Differentiable Structure), an open research repository. Two investigations concern bounded category-theoretic constructions, and I am looking for someone independent to check a single proof obligation from either of them:
>
> - **RCDS-001:** one guarded feedback loop on streams over an inhabited set in **Set**, using the relative trace of Basold and Ralaivaosaona (CALCO 2023). Suggested start: Q4, exactly one guarded solution: <https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md#q4-exactly-one-guarded-solution> (review issue <https://github.com/cdcavell/RCDS/issues/122>; dedicated packet: <https://cdcavell.github.io/RCDS/docs/rcds-001-review-packet.html>).
> - **RCDS-003:** fixed points of the product endofunctor X ↦ X × X on **Set**. Suggested start: P2, the empty algebra is initial: <https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-003.md#p2-the-empty-algebra-is-initial> (review issue <https://github.com/cdcavell/RCDS/issues/104>; dedicated packet <https://cdcavell.github.io/RCDS/docs/rcds-003-review-packet.html>).
>
> **Background expected:** functors, natural transformations, algebras and coalgebras for an endofunctor, initial and final objects; for RCDS-001 also descending chains of sets and stream coalgebras. **Effort:** about fifteen minutes to orient yourself; the 15-minute route for it lists what to read first: <https://cdcavell.github.io/RCDS/#review-in-15-minutes>. No software is needed.
>
> **Please be aware:** the draft arguments were prepared with AI assistance and so far have been checked only by AI-assisted reviews and by me, so **no finding is independently validated**. I do not claim the results are new; several are standard in character. A review that finds an error, a gap or a missing hypothesis is as useful as one that supports the argument, and an inconclusive review is welcome too.
>
> **How to respond:** a review is a short scoped disposition (supported as written, supported with corrections, unresolved or refuted) posted on the review issue, with your qualifications, independence and what you did not check. The requirements, including a private alternative to posting publicly, are here: <https://cdcavell.github.io/RCDS/docs/rcds-001-review-packet.html#how-to-submit-a-review> or <https://cdcavell.github.io/RCDS/docs/rcds-003-review-packet.html#how-to-submit-a-review>. All obligations, grouped by background: <https://cdcavell.github.io/RCDS/docs/independent-review.html#category-theory-and-coalgebra>.
>
> Thank you for considering it. *(This message was drafted with AI assistance.)*

## Functional analysis

> **Subject:** Request for independent review of one bounded proof obligation (even/odd splitting of ℓ²)
>
> I maintain RCDS (Recursive Causal Differentiable Structure), an open research repository. One investigation, RCDS-005, studies the even/odd splitting of real square-summable sequences, u(x) = ((x₀, x₂, …), (x₁, x₃, …)), from ℓ² to ℓ² × ℓ², with interleaving as the proposed inverse in the draft argument. I am looking for someone independent to check one of its six proof obligations.
>
> - Suggested start: P2, norm preservation under the Hilbert direct-sum norm (and failure for the max and sum product norms); positive P2 is a provisional reproduction, with the post-alpha-5 source disposition recorded in the dedicated packet: <https://github.com/cdcavell/RCDS/blob/6898e1a9fe427b349c65379e41293facbf99bb98/docs/investigations/RCDS-005.md#p2-norm-preservation>
> - The others cover square summability, the inverse identities, Fréchet smoothness, preservation and reflection of coordinatewise order and failure for lexicographic order and recovery from coordinate observations: <https://cdcavell.github.io/RCDS/docs/rcds-005-review-packet.html#choose-a-part>
> - Review issue: <https://github.com/cdcavell/RCDS/issues/21>
>
> **Background expected:** ℓ², convergent series, Hilbert direct sums, bounded linear maps and Fréchet derivatives; order theory for P5. **Effort:** about fifteen minutes to orient yourself; the 15-minute route for it lists what to read first: <https://cdcavell.github.io/RCDS/#review-in-15-minutes>. No software is needed.
>
> **Please be aware:** the draft arguments were prepared with AI assistance and so far have been checked only by AI-assisted reviews and by me, so **no finding is independently validated**. No originality is claimed; much of this is expected to be standard. Corrections, refutations and inconclusive reviews are all welcome and are recorded as results.
>
> **How to respond:** post a short scoped disposition (supported as written, supported with corrections, unresolved or refuted) on the review issue, with your qualifications, independence and what you did not check. The requirements, including a private alternative, are here: <https://cdcavell.github.io/RCDS/docs/rcds-005-review-packet.html#how-to-submit-a-review>.
>
> Thank you for considering it. *(This message was drafted with AI assistance.)*

## Linear algebra

Approved 2026-12-21 and kept as history. Use [invitation 1](#invitation-1-rcds-006-joint-linear-observation) instead.

> **Subject:** Request for independent review of one bounded proof obligation (common kernels of linear maps)
>
> I maintain RCDS (Recursive Causal Differentiable Structure), an open research repository. One investigation, RCDS-006, studies a family of linear maps Tᵢ : V → Wᵢ on a finite-dimensional real vector space V and their common kernel K. I am looking for someone independent to check one of three proof obligations.
>
> - Suggested start: P2, a finite subfamily of at most dim V − dim K maps has exactly the same common kernel: <https://github.com/cdcavell/RCDS/blob/c46a77a7cb664f6d3b7689704c5af1d448680dc0/docs/investigations/RCDS-006.md#p2-finite-reduction-preserving-the-common-kernel>
> - P1 (joint injectivity iff zero common kernel) and P3 (individually non-injective maps that jointly separate): <https://cdcavell.github.io/RCDS/docs/rcds-006-review-packet.html#choose-a-part>
> - Review issue: <https://github.com/cdcavell/RCDS/issues/89>
>
> **Background expected:** subspaces, kernels and dimension; the obligation cites Axler 2.37 and 2.39. **Effort:** about fifteen minutes to orient yourself. No software is needed.
>
> **Please be aware:** the draft arguments were prepared with AI assistance and so far have been checked only by AI-assisted reviews and by me, so **no finding is independently validated**. No originality is claimed. Checking the boundary cases (empty family, K = V) and the sharpness of the bound is particularly useful, and a review that finds a problem is as welcome as one that does not.
>
> **How to respond:** post a short scoped disposition (supported as written, supported with corrections, unresolved or refuted) on the review issue, with your qualifications, independence and what you did not check. The requirements, including a private alternative, are here: <https://cdcavell.github.io/RCDS/docs/rcds-006-review-packet.html#how-to-submit-a-review>.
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
> **How to respond:** a short scoped disposition (supported as written, supported with corrections, unresolved or refuted) on the review issue, with your qualifications, independence and what you did not check; <https://cdcavell.github.io/RCDS/docs/rcds-002-review-packet.html#how-to-submit-a-review> has the details, including a private alternative.
>
> Thank you for considering it. *(This message was drafted with AI assistance.)*

## RCDS-004 (Lorentzian causal structure)

Not sent. Revised 2026-12-25 as a message to one causal-set or Lorentzian-causality specialist; the maintainer chooses the recipient and authorizes each message separately. Fill in the two bracketed fields before sending. The three argument links point to commit `887d3e4a0b06b5c1dedd89297f54abad530c3e09`. OpenAI Codex clarified the C-3 question and the submission requirements during review.

> **Subject:** Would you check one short causal-set argument?
>
> Dear [name],
>
> [One sentence on why you are writing to this person, for example a paper of theirs you have read.]
>
> I maintain RCDS (Recursive Causal Differentiable Structure), an open research repository, and I am looking for an independent specialist to check a small piece of it. RCDS-004 starts from the definitions in Bombelli, Lee, Meyer and Sorkin, *Space-time as a causal set* (PRL 59, 1987). It argues that a finite set of events in a causal spacetime, ordered by the causal past, is a causal set, and that its inclusion in the spacetime satisfies their embedding condition (1). It claims no faithful embedding, no recovery of geometry from order and no new result.
>
> Any one of these would help:
>
> 1. **A question of reading.** The letter assumes a metric "free of closed timelike or null curves". The record reads that as a causal spacetime in the sense of Minguzzi and Sánchez, which excludes causal loops, including loops that do not close smoothly. The remaining question is whether a spacetime can have a timelike loop yet no closed timelike or null curve under these definitions. Can you point to an argument or reference that settles this? It affects how much of the letter’s setting we cover. E3 and E4 assume causality throughout. See the "Convention C-3, narrowed" item here: <https://github.com/cdcavell/RCDS/blob/887d3e4a0b06b5c1dedd89297f54abad530c3e09/docs/investigations/RCDS-004.md#limitations-and-open-steps>
> 2. **The main argument.** Are E3 (the induced relation is noncircular) and E4 (causal set and condition (1)) correct as written? <https://github.com/cdcavell/RCDS/blob/887d3e4a0b06b5c1dedd89297f54abad530c3e09/docs/investigations/RCDS-004.md#e3-noncircularity>
> 3. **The limit on geometry.** Control E5(iii) gives two pairs of events in 1+1 Minkowski space with the same causal order but proper-time separations 1 and 2, and argues that no isometry relates them. Is it correct, and does the record claim no more than it shows? <https://github.com/cdcavell/RCDS/blob/887d3e4a0b06b5c1dedd89297f54abad530c3e09/docs/investigations/RCDS-004.md#e5-controls>
>
> The argument is close to a direct consequence of the definitions. If you think it is too slight to count as a reproduction, that is a useful answer and I will record it.
>
> **Please be aware:** the arguments were drafted with AI assistance and their mathematics has been checked only by AI tools. I confirmed the page references for the two main sources, not the proofs. **Nothing here is independently validated.** Corrections, refutations and "unresolved" are as welcome as support.
>
> **If you are willing:** say which part you checked, whether it is supported as written, supported with corrections, unresolved or refuted, and why. Please include your name or attributable identity, relevant expertise, review date, commit (887d3e4a0b06b5c1dedd89297f54abad530c3e09), source editions and pages consulted, and any gaps in coverage. Please state your independence from producing the arguments and distinguish your own assessment from any AI assistance. You can post on <https://github.com/cdcavell/RCDS/issues/187>, or reply to me first if you would prefer a private arrangement. No software is needed. A copy of the 1987 letter is on co-author David Meyer's site: <https://mathweb.ucsd.edu/~dmeyer/research/publications/SpacetimeCausalSet/SpacetimeCausalSet.pdf> (publisher's version: <https://doi.org/10.1103/PhysRevLett.59.521>).
>
> The review packet lists every part, the sources and what is excluded: <https://cdcavell.github.io/RCDS/docs/rcds-004-review-packet.html>. The submission requirements are at <https://cdcavell.github.io/RCDS/docs/rcds-004-review-packet.html#how-to-submit-a-review>.
>
> If this is not for you, no reply is needed, though I would be glad of a suggestion of someone better placed.
>
> Thank you for considering it.
>
> Christopher D. Cavell
>
> *(This message was drafted with AI assistance.)*

**Notes for the maintainer (not part of the message).**

- An answer to one numbered item is partial coverage. Issue #187 stays open until its own coverage requirement is met.
- The message does not mention any possible later work on what causal order leaves undetermined about geometry. That question is outside the #187 scope, and no such target is active. If it is raised with the same person later, do it in a separate message after their review is recorded, whatever the review concludes, so that a further invitation never depends on a favorable outcome.

## RCDS-007 (quantum foundations and relational clocks)

> **Subject:** Independent review requested: a finite Page–Wootters conditional-clock reproduction
>
> I maintain RCDS (Recursive Causal Differentiable Structure), an open research repository. RCDS-007 provisionally reproduces the conditional-expectation identity in Page and Wootters (1983), §III, Eqs. (25)–(29), in one declared two-spin instance. The draft outcome is mixed: the identity holds in the draft, but the supplied clock parameter and cyclic, generally nonorthogonal readings do not derive global linear temporal order. I invite an independent check of one obligation or one source/interpretation slice.
>
> - Suggested start: [O2, exact reconstruction of Eqs. (25)–(29)](https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/investigations/RCDS-007.md#o2-exact-reproduction-of-eqs-25-29).
> - Complete review packet including O1–O5, scopes A–D and the A1–A8 non-circularity audit: <https://cdcavell.github.io/RCDS/docs/rcds-007-review-packet.html>.
> - Review issue: <https://github.com/cdcavell/RCDS/issues/204>.
>
> **Background:** finite-dimensional quantum mechanics, density operators, tensor products, partial traces and conditional expectations. About fifteen minutes to orient; no software is required. Check only the declared instance, not a general theory of time or physical validation.
>
> Draft arguments were prepared with AI assistance; no finding is independently validated and no novelty is claimed. Corrections, counterexamples, refutations and unresolved assessments are as welcome as support. Submit on #204 or privately as described at <https://cdcavell.github.io/RCDS/docs/rcds-007-review-packet.html#how-to-submit-a-review>, identifying the reviewed pin, independence, qualifications, reasoning, limits and any AI assistance.
>
> *(Drafted with AI assistance.)*

## RCDS-008 (Phase 0 literature and methodology)

> **Subject:** Independent review requested: a bounded audit of accessible regions and induced order
>
> I maintain RCDS (Recursive Causal Differentiable Structure). RCDS-008 is Planned, not independently reviewed; its completed Phase 0 audit reached C0, no suitable target within the audited scope. This is a literature and methodology review, not a proof obligation, mathematical finding or impossibility theorem. I invite a technically informed independent assessment of one source, route or methodological question.
>
> - Suggested start for a set/order theorist: S1–S4 and the distinction between an ordered family of accessible regions and the additional choice needed to lift it to vantage representatives, in the [pinned exact planning vocabulary](https://github.com/cdcavell/RCDS/blob/131e3d175e08502beea2452bdb2ab2673feeb322/docs/rcds-008-preliminary-definitions.md#exact-planning-vocabulary-and-provenance).
> - Other scopes: nested information structures (S5–S11), quantum clock/reference sources (B1–B4), and causal structure/gravitation (H1–H3), or review the gate dispositions and bounded C0 decision after checking the relevant evidence.
> - Specialized packet (scopes A–D, source locators, route IDs and G1–G8): <https://cdcavell.github.io/RCDS/docs/rcds-008-phase-0-review-packet.html>.
> - Separate review issue: <https://github.com/cdcavell/RCDS/issues/232>.
>
> **Background:** choose one of set/order theory, algebra/information structures, quantum foundations or causal structure and gravitation. About fifteen minutes to orient; a careful source audit takes longer. No software is required.
>
> The audit was prepared with AI assistance; it has not been independently reviewed. No finding or novelty is claimed. Report **supported as written**, **supported with correction**, **unresolved** or **disagrees**, with personally checked editions, exact locators, relevant routes/gates, reasons and limits, and implications for C0. A sourced alternative is a review lead only, not selection or activation. Follow <https://cdcavell.github.io/RCDS/docs/rcds-008-phase-0-review-packet.html#how-to-submit-a-review> for independence, disclosure and public/private submission. Evidence belongs in a dated planning-record supplement, not a proof record.
>
> *(Drafted with AI assistance.)*

## General version

Approved 2026-12-21, before the RCDS-009 to RCDS-013 reviews opened, so its description of the programme is out of date. Kept as history; use [invitation 5](#invitation-5-general-invitation) instead.

For people the maintainer already knows, or a seminar or reading-group list the maintainer belongs to.

> I maintain RCDS (Recursive Causal Differentiable Structure), an open research repository with seven small, bounded investigations open for review: guarded recursion on streams, Freyd's interval system and fixed points of the product functor in **Set** (category theory), the even/odd splitting of ℓ² (functional analysis), common kernels of arbitrary indexed families of linear maps on finite-dimensional real vector spaces (linear algebra), and the causal order induced on finite sets of events in a causal spacetime (Lorentzian causal structure), and a finite Page–Wootters conditional-clock construction (quantum foundations). There is also a separate planning-methodology review of RCDS-008, not a proof obligation or mathematical finding. The draft arguments were prepared with AI assistance and **none has been independently checked by a person**, which is the next step the project needs. No novelty is claimed.
>
> Would you, or someone you know, be willing to check just one proof obligation or one planning-review question? Allow about fifteen minutes to orient (not to complete a review); no software is needed. Any outcome is useful, including "this step is wrong". The appropriate packet governs submission, including a private alternative. Everything is here, grouped by background: <https://cdcavell.github.io/RCDS/docs/independent-review.html>
>
> *(Drafted with AI assistance.)*

## Update comment for AsiBackbone Discussion #89

**Withdrawn 2026-12-30; do not send.** The maintainer deleted that discussion, and RCDS-005 review now runs only on [#21](https://github.com/cdcavell/RCDS/issues/21). The draft is kept as history.

A comment for the maintainer to post, if approved, on the existing RCDS-005 request (AsiBackbone organization Discussion #89), so that it points to the current dedicated review packet without opening a duplicate request.

> **Update (date of approved posting):** The current RCDS-005 dedicated review packet pins the investigation record to commit `6898e1a9fe427b349c65379e41293facbf99bb98`: <https://cdcavell.github.io/RCDS/docs/rcds-005-review-packet.html>. It consolidates the six mathematical obligations, P7 literature/classification audit, and the post-alpha-5 P2 source disposition. The original scopes A to D remain valid for snapshot `c8e53ee` and the later alpha-5 packet remains valid for `22d0813`; a new review should use the dedicated packet. At `c8e53ee` the finite artifact was a Python script; it has since been replaced by C# checks, which do not prove the general claims. Requirements for a review, including a private alternative, are at <https://cdcavell.github.io/RCDS/docs/rcds-005-review-packet.html#how-to-submit-a-review>; findings should be linked from <https://github.com/cdcavell/RCDS/issues/21>. No independent human review of RCDS-005 has been recorded; prior AI-assisted comments remain identified as such. For other current scopes see <https://cdcavell.github.io/RCDS/docs/independent-review.html>.
>
> *(Drafted with AI assistance (Anthropic Claude) at the maintainer's request.)*

---

Drafted by Anthropic Claude (AI) at the maintainer's request for issue [#151](https://github.com/cdcavell/RCDS/issues/151); the RCDS-004 draft was added by Anthropic Claude (AI) under issue [#187](https://github.com/cdcavell/RCDS/issues/187). **Original draft status:** not yet reviewed by the maintainer (superseded by the approval below).

2026-12-21: refreshed the invitations for the alpha-9 review programme with AI assistance (OpenAI ChatGPT) at the maintainer's request. At that preparation stage all drafts remained unsent and required approval.

2026-12-21 approval reconciliation (AI assistance: OpenAI ChatGPT): the plan and invitations are approved under #151, but each distribution action and channel still requires separate authorization. No messages were sent.

2026-12-25: RCDS-004 invitation revised with AI assistance (Anthropic Claude) at the maintainer's request, after considering three AI assessments the maintainer supplied. They are not independent reviews. The earlier wording said the arguments had been checked by the maintainer; the record says no human has checked the mathematics, so the message now says that. No message was sent, no recipient was chosen and no argument, status or review scope changed. **Review status:** revised wording not yet reviewed by the maintainer.

2026-12-30: added the five proposed drafts and the approval table with AI assistance (Anthropic Claude) at the maintainer's request for issue [#512](https://github.com/cdcavell/RCDS/issues/512). The wording of the earlier drafts is unchanged. **Review status:** proposed drafts not yet approved by the maintainer; nothing sent and no recipient or channel chosen.

2026-12-30: reviewed and refined the five still-unapproved #512 drafts with AI assistance (OpenAI ChatGPT) at the maintainer's request. Clarified named scopes, model assumptions, the separate RCDS-013 expansion and public/private intake and reporting requirements. Historical draft wording and approval provenance are unchanged; no distribution, approval or independent review is recorded.

2026-12-30 approval record (AI assistance: Anthropic Claude, at the maintainer's request): the maintainer approved the wording of the five #512 drafts at `0b36745`, for preparation only. This supersedes the earlier 2026-12-30 notes that call them proposed or unapproved. The invitation texts were not changed when the approval was recorded. No message was sent and no recipient or channel was chosen.
