# RCDS-007 independent mathematical and source review packet

> **Invitation:** review one bounded part of the Page–Wootters conditional-clock reproduction, not relational time or quantum gravity generally. Supported, corrected, unresolved and refuted outcomes are equally welcome. This is an invitation for technically informed independent human review under [issue #204](https://github.com/cdcavell/RCDS/issues/204), not a claim of peer review or validation. The arguments were drafted with AI assistance and have not received qualifying independent human review.

## Exact snapshot

- **Commit to review:** [`bac8439f53dc884d872e35a0141e6954aefebb09`](https://github.com/cdcavell/RCDS/commit/bac8439f53dc884d872e35a0141e6954aefebb09) on `main` (squash merge of PR #213, 2026-12-20).
- **Authoritative record:** [RCDS-007 at the pinned commit](https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/investigations/RCDS-007.md). The [current record](investigations/RCDS-007.md) may later change; review the pinned mathematical text.
- **Execution issue:** [#203](https://github.com/cdcavell/RCDS/issues/203), closed as completed after every O1–O5 obligation received a provisional disposition. All required PR #213 CI checks passed for the content merged as snapshot `bac8439`.
- **Review issue:** [#204](https://github.com/cdcavell/RCDS/issues/204). Its scopes A–D, independence requirement and report format govern. At the pinned commit no part has qualifying independent human review.
- **Draft outcome:** **mixed** (provisional). The declared finite instance reproduces Eqs. (25)–(29) exactly, while its clock-reading projectors are cyclic and generically nonorthogonal and do not construct a global linear temporal order.

The record is authoritative. This packet only organizes its existing material and adds no argument, classification, correction or review outcome.

## Source edition and locator map

The load-bearing source is D. N. Page and W. K. Wootters, *Evolution without evolution: Dynamics described by stationary observables*, *Physical Review D* 27 (1983) 2885–2892, DOI [10.1103/PhysRevD.27.2885](https://doi.org/10.1103/PhysRevD.27.2885). The checked copy is the maintainer-supplied eight-page publisher PDF, SHA-256 `320bca34918426b2d0e736baadba25e06999cf7feeb3138d5b94597b97b7df62`.

| Source part | Locator | Use in the record |
| --- | --- | --- |
| Finite spin clock | §II, printed pp. 2886–2888, Eqs. (1)–(17) | Non-interacting spin model, particle 1 as clock, $J_{1x}$ reading and finite precision |
| Coordinate-time average | §III, printed pp. 2889–2890, Eqs. (23)–(24) | Supplied coordinate-time parameter and stationarity context |
| Conditional expectation | §III, printed p. 2890, Eqs. (25)–(29) | The reproduced identity and the definitions of $P_\tau$, $A_r(\tau)$ and $\rho_r$ |
| Source-text tension | §III, printed p. 2890, paragraph immediately before Eq. (25) | “Stationary observable” wording compared with the nontrivial displayed derivation |

The maintainer confirmed copy identity, placement and transcription on rendered page images on 2026-12-20. That is traceability, not verification of the mathematics or independent review. The [issue #201 source audit](https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/rcds-007-preliminary-definitions.md#page-and-wootters-1983-original-read-2026-12-20) records the reading history and later comparison sources. Höhn–Smith–Lock, Isham, Woods, Foti et al. and Mendes et al. are context only; none is authority for O1–O5. Unread interacting-clock and criticism dependencies are not load-bearing and may not be imported to rescue the target.

## What is being reviewed

The selected target is one explicitly declared $n=2$, $j=\tfrac12$ instance of the original finite spin model. Particle 1 is the non-interacting clock, particle 2 is the rest subsystem, the state is a fixed zero-energy entangled state, the zero reading is the §II $J_{1x}=j$ state, the rest observable is $J_{2x}$ and the tested reading is $\tau_\ast=\pi/(2\omega)$. The bounded question is whether the declared hypotheses yield the §III conditional expectation and what the finite clock readings permit one to conclude.

This is a conditional construction with a supplied clock/rest split, Hamiltonians, stationary constraint, zero state, flow parameter and orientation. It is not an order-free derivation of time, temporal order, duration or an arrow.

## Choose a part

Partial reports are welcome. Each report must identify what it checked and left unchecked. Issue #204 remains open until independent coverage collectively addresses scopes A–D or the remaining gaps are recorded precisely.

| Scope / part | Pinned target | What to check | Classification at the pinned commit |
| --- | --- | --- | --- |
| A — source fidelity | [Checked source](https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/investigations/RCDS-007.md#checked-source-and-locator-authority), [source definitions](https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/investigations/RCDS-007.md#source-definitions-and-declared-inputs), [prior literature](https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/investigations/RCDS-007.md#prior-literature) | Exact edition and locators; hypotheses and caveats; non-interaction; coordinate time; denominator; whether the p. 2890 “stationary observable” wording conflicts with Eqs. (26)–(28); that later and unread sources are not presented as support | Source paraphrases and one textual tension; independent check pending |
| B — declarations and O1 | [Conventions](https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/investigations/RCDS-007.md#local-conventions-fixed-before-execution), [declared instance](https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/investigations/RCDS-007.md#declared-finite-instance-for-issue-203), [O1](https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/investigations/RCDS-007.md#o1-instance-hypotheses-types-and-denominator) | Hilbert spaces, tensor factors, state normalization and stationarity, $\mathcal H/\hbar$ convention, partial-trace typing, zero projector and the exact denominator $D(\tau)=1/2$ | Derived from local definitions; provisional |
| B — O2 | [Exact reconstruction](https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/investigations/RCDS-007.md#o2-exact-reproduction-of-eqs-25-29) | Every trace-cyclicity and commutation step; stationarity and non-interaction hypotheses; sign conventions; $\rho_r$; $A_r(\tau)$; $E(J_{2x}\mid\tau)=\tfrac12\sin(\omega\tau)$ and the value $1/2$ at $\tau_\ast$; whether any missing hypothesis is hidden by the source-text tension | Provisional reproduction (independent check pending) |
| B — O4 | [Readings and recurrence](https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/investigations/RCDS-007.md#o4-readings-resolution-and-recurrence) | Overlap $\cos^2(\omega\Delta\tau/2)$, orthogonality cases, vector and projector periods, quotient by $2\pi/\omega$, non-injectivity and local-versus-global scope | Derived from local definitions; provisional |
| B — O5 and controls | [Negative controls and outcome](https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/investigations/RCDS-007.md#o5-negative-controls-and-draft-outcome), [failed approaches](https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/investigations/RCDS-007.md#counterexamples-and-failed-approaches) | Zero-probability boundary without changing C1; zero-state phase shift; clock/rest swap with the rest observable changed correspondingly; origin and sign dependence; recurrence; that no rejected route silently changes the target | Local controls and mixed outcome; provisional |
| C — non-circularity and interpretation | [A1–A8 map](https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/investigations/RCDS-007.md#target-relative-a1a8-map), [O3](https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/investigations/RCDS-007.md#o3-a2-and-the-status-of-order) | Audit the complete route and auxiliary choices; whether $\tau$ is only a supplied flow label; A2 “not derived”; formal parameter versus reading, ordering variable and temporal order; orientation; no global extension or physical interpretation without another premise | Provisional interpretation |
| D — classifications, outcome and limits | [Classifications and stop](https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/investigations/RCDS-007.md#claim-classification-and-stopping-point), [limitations](https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/investigations/RCDS-007.md#limitations-and-open-steps), [review status](https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/investigations/RCDS-007.md#review-status) | Reproduction versus local deduction versus interpretation; whether *mixed* states no more than O1–O5; retained negative and unresolved material; exclusions; no novelty, empirical, global-time, duration, arrow, quantum-gravity or RCDS-wide claim | All classifications provisional; no accepted finding |

## Questions for the reviewer

1. Does the source actually assume exactly the stationarity, factorization, non-interaction and nonzero-conditioning premises used in the reconstruction?
2. Is every state, operator, tensor factor, trace and unit convention typed consistently, including the distinction between the energy Hamiltonian and its angular-frequency generator?
3. Does O2 derive Eqs. (25)–(29) without assuming $[A,H]=0$, and is the p. 2890 wording tension characterized fairly rather than silently repaired?
4. Are the finite-spin expectation, projector overlap, periods and both choice controls algebraically correct, including their signs?
5. Does the A1–A8 audit expose every supplied temporal or dynamical structure, especially the order and orientation of $\tau$?
6. Is A2 correctly classified as **not derived**, and does any sentence overstate a formal parameter or cyclic reading as temporal order?
7. Is **mixed** the right bounded outcome, with the exact identity and the ordering limitation stated separately?
8. Are all classifications, exclusions, failed approaches and unread dependencies recorded without a novelty, generality or physical-validation claim?

## How to submit a review

Post on [issue #204](https://github.com/cdcavell/RCDS/issues/204), or arrange a private submission with the maintainer if identity or qualifications require it. Do not post private contact information. Include:

- attributable identity, relevant background, date and a declaration that the reviewer did not produce the argument;
- exact reviewed commit, scopes and obligations checked, source edition and locators personally consulted;
- for every part: **supported as written**, **supported with correction**, **unresolved** or **refuted**, with reasoning and boundary cases;
- A1–A8 dispositions, hidden assumptions, material left unchecked and whether a correction needs independent recheck;
- disclosure of any AI assistance, distinguishing the reviewer's own assessment from generated material.

Only technically informed independent human coverage satisfies #204. Maintainer self-review, AI assessment, locator confirmation, CI and reproduction by the original drafter do not count. The maintainer reconciles review evidence first in the authoritative record, preserving superseded results, failures and unresolved limitations.

## Excluded from this review

- Any second relational-time route, interacting or ideal clock, later reconstruction, compact-clock follow-up or different finite model.
- Kuchař's criticism or claimed resolutions, the conditional-probability rule as a fundamental postulate, and unread dependencies.
- General quantum gravity, cosmology, global time, duration, entropy or arrow-of-time claims.
- Novelty, empirical or physical validation, ontology, consciousness, or a connection to another RCDS investigation.
- Preprint synthesis, computation, laboratory work, publication, release or archival decisions.

## Computation

None was used or authorized for the bounded reproduction. A numerical or symbolic recheck may help a reviewer find an error, but it does not replace the source, formal, interpretation and classification coverage required by #204 and does not establish the finite-dimensional identities generally.

## Attribution

Prepared with OpenAI Codex assistance at Christopher D. Cavell's request under [issue #204](https://github.com/cdcavell/RCDS/issues/204), from the pinned authoritative record and the issue's existing scopes A–D. Navigation and review preparation only: no proof, source claim, classification, scope or independent-review outcome is added. The investigation record and [attribution policy](attribution-policy.md) govern wherever this packet differs from them. The maintainer reviewed the packet's scope and routing on 2026-12-20; that review is not independent mathematical or source review.
