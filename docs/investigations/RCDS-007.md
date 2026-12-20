# RCDS-007: Relational time

| Field | Value |
| --- | --- |
| Status | Active: one bounded Page–Wootters reproduction authorized under [issue #202](https://github.com/cdcavell/RCDS/issues/202); all obligations open; execution gated by [issue #203](https://github.com/cdcavell/RCDS/issues/203) |
| Classification | None. Activation establishes no result. |
| Contributors | Christopher D. Cavell (maintainer and activation authority); OpenAI Codex (AI-assisted activation record, issue #202) |
| Review | Not reviewed. The maintainer confirmed the relied-on Page–Wootters pages, equations and passages on 2026-12-20; this covers copy identity, placement and transcription, not the derivation or interpretation. Independent human review is conditional under [issue #204](https://github.com/cdcavell/RCDS/issues/204). |

## Question

For one explicitly declared finite instance of the spin model in Page and Wootters (1983), §II, do the stationary-state and non-interacting-clock assumptions yield the §III conditional expectation

$$
E(A\mid\tau)=\operatorname{tr}_r\!\left[A_r(\tau)\rho_r\right],
$$

with $A_r(\tau)=e^{iH_r\tau}A_re^{-iH_r\tau}$ and $\rho_r=\operatorname{tr}_c(P_0\rho)/\operatorname{tr}(P_0\rho)$, as stated in Eqs. (25)–(29)? What do the finite clock's available readings, precision, recurrence and the choices of factorization, clock and zero state permit one to conclude about conditional dynamics relative to that reading?

The target type is a **local clock reading used as an ordering variable for conditional dynamics**. This is the candidate **T2** from the [issue #201 decision packet](../rcds-007-preliminary-definitions.md#t2-pagewootters-conditional-expectation-in-clock-time-non-interacting-clock), selected by the maintainer under issue #202. It is a conditional construction, the question labelled M3 in the [planning matrix](../rcds-007-preliminary-definitions.md#candidate-question-matrix), not an order-free derivation. The factorization into clock and rest, the clock Hamiltonian flow parameter $\tau$, the coordinate-time parameter $t$ used for stationarity and averaging, the stationary constraint, the non-interaction assumption, the clock choice and the zero state are declared inputs. The investigation does not claim to derive temporal order, duration, global time or an arrow of time.

A positive, negative, mixed or inconclusive outcome is acceptable. Activation establishes no result, and every obligation below starts **Open**.

### Authorization and boundary

On 2026-12-20 the maintainer selected T2 under [issue #202](https://github.com/cdcavell/RCDS/issues/202), after [issue #201](https://github.com/cdcavell/RCDS/issues/201) and its [decision-packet supplement](../rcds-007-preliminary-definitions.md#candidate-bounded-targets-for-issue-202) were merged. The selection rule was: one checked source, one explicit model, a failure criterion that can fail, no load-bearing unread dependency, and target naming no broader than the construction. T2 was selected over the formal modular-flow candidate T1, the distinguished-parametrization candidate T3 and the no-fit disposition. Selection is not acceptance of the source claim.

The reproduction is limited to Page and Wootters (1983), §III, Eqs. (25)–(29), in one declared instance of its §II finite spin model. [Issue #203](https://github.com/cdcavell/RCDS/issues/203) controls execution after this activation change is merged. [Issue #204](https://github.com/cdcavell/RCDS/issues/204) controls any later independent human review. No computational artifact is authorized by this record.

## Definitions and assumptions

### Checked source and locator authority

D. N. Page and W. K. Wootters, *Evolution without evolution: Dynamics described by stationary observables*, *Physical Review D* 27 (12), 2885–2892 (1983), DOI [10.1103/PhysRevD.27.2885](https://doi.org/10.1103/PhysRevD.27.2885) [@page1983evolution]. The checked copy is the maintainer-supplied publisher PDF, 8 pages, SHA-256 `320bca34918426b2d0e736baadba25e06999cf7feeb3138d5b94597b97b7df62`. The source, exact copy, reading method and locator confirmation are recorded in the [issue #201 audit](../rcds-007-preliminary-definitions.md#page-and-wootters-1983-original-read-2026-12-20). Printed pages, sections and equation numbers are used below. The maintainer confirmed the relied-on locators on rendered page images on 2026-12-20. That confirmation is not verification of the mathematics and is not independent review.

### Source definitions and declared inputs

The following are careful paraphrases of the checked source, not established findings of this investigation.

- **Finite spin model (§II, pp. 2886–2888, Eqs. (1)–(17)).** There are $n$ spin-$j$ particles at fixed positions, with $H=\hbar\omega J_z$ and no coupling between particles. A stationary surrounding laboratory supplies the reference frame. Particle 1 is chosen as the clock; a reading such as “12 o'clock” is defined by a value of $J_{1x}$. The source states that a reading does not determine coordinate time precisely.
- **Stationarity (§III, p. 2890).** The closed system has density operator $\rho$ with $[\rho,H]=0$.
- **Clock/rest factorization and non-interaction (§III, p. 2890).** The Hilbert space is split into clock and rest factors and
  $$H=H_c\otimes I_r+I_c\otimes H_r.$$
  The absence of a clock–rest interaction is a stated assumption. The source remarks that realistic readable clocks interact but does not analyse that case.
- **Clock value and zero state (§III, p. 2890).** A chosen clock state $\psi_c(0)$ marks zero, and $\psi_c(\tau)=e^{-iH_c\tau}\psi_c(0)$ labels the value $\tau$. The projector used in Eq. (25) is
  $$P_\tau=\lvert\psi_c(\tau)\rangle\langle\psi_c(\tau)\rvert\otimes I_r.$$
- **Conditional expectation (§III, p. 2890, Eqs. (25)–(29)).** Under stationarity and non-interaction, the source derives the displayed target identity. The denominator defining $\rho_r$ must be nonzero for the selected reading.
- **Coordinate time $t$ (§II–III, pp. 2886, 2889–2890).** The source calls $t$ unobservable, but it remains the parameter used to define stationarity and in the averaging operation of Eq. (23). This investigation records it as a supplied formal input; it does not treat it as eliminated or derived.

### Local conventions fixed before execution

- **C1 (one finite instance and units).** Issue #203 must declare one finite choice of $n$, $j$, the clock particle, the remaining subsystem, $H_c$, $H_r$, $\rho$, $\psi_c(0)$, $A_r$ and the tested clock reading before evaluating the identity. It must also make the source's units convention explicit. This record distinguishes the §II energy Hamiltonian $\mathcal H=\hbar\omega J_z$ from the angular-frequency generator $H=\mathcal H/\hbar=\omega J_z$ used in the §III exponents; equivalently, the §III formulas use $\hbar=1$. Thus $\tau$ has time units and $\omega\tau$ is dimensionless. The declared instance and units convention may not be changed to rescue an outcome.
- **C2 (equality).** Operator and scalar equalities are exact. If exact evaluation is not possible in the declared instance without an approximation, the applicable obligation is inconclusive; numerical agreement is not substituted.
- **C3 (nonzero conditioning event).** A positive reproduction requires the selected conditioning denominator to be nonzero. A zero denominator is a negative or inconclusive boundary disposition according to the reason it vanishes; another clock or reading is not substituted.
- **C4 (reading structure).** “Before”, “after”, a linear order and a global time are not built into the word *reading*. Whether the selected finite readings support any such relation is an open question under O3 and O4.
- **C5 (recurrence).** An AI-assisted evaluation supplied by the maintainer during the issue #202 decision observed that finite spin precession may repeat. That evaluation is not a source, not independent review and not a finding. This record adopts recurrence only as a local control: O4 must derive, refute or leave unresolved the exact recurrence or projective recurrence of the declared clock projectors and state its consequence for the scope of $\tau$.

### Target-relative A1–A8 map

This table carries forward the complete [original route-1 audit](../rcds-007-preliminary-definitions.md#route-1-original-page-and-wootters-1983). The statuses are audit dispositions about inputs and semantics, not results of the reproduction.

| Item | Status for T2 | Role and consequence |
| --- | --- | --- |
| A1: pre-existing parameter | **Used** | $\tau$ parametrizes the clock Hamiltonian flow; coordinate time $t$ remains in stationarity and averaging. Both are declared inputs. |
| A2: pre-existing order | **Unclear** | “Zero”, “12 o'clock” and a sequence of readings do not by themselves establish a before/after relation. O3 must decide what, if anything, is claimed. |
| A3: pre-existing orientation | **Used** | The sign in $e^{-iH_c\tau}$ fixes a convention. It is not derived. |
| A4: pre-existing dynamics | **Used** | $H_c$, $H_r$, stationarity and non-interaction supply the dynamics re-expressed by the conditional identity. |
| A5: pre-existing foliation/succession | **Not used as an input** | The source describes a sequence of clock readings and corresponding states as an evolution; whether the finite instance supports that wording is bounded by O3–O4. |
| A6: pre-existing record/memory | **Not used** | Repeated measurements and histories are outside the target. |
| A7: causal precedence | **Not used** | No causal relation is constructed or interpreted. |
| A8: temporal asymmetry | **Not used** | The source's arrow-of-time discussion is excluded. |
| Other | **Used** | Clock/rest split, choice of clock and zero state, stationary reference laboratory and the source's asymptotic-flatness premise remain visible. The finite instance must state which enter its calculation. |

## Prior literature

The target rests only on the checked Page–Wootters original above. The preparation record checked the following material for comparison but it is not authority for this reproduction:

- Höhn, Smith and Lock, *The Trinity of Relational Quantum Dynamics*, arXiv:1912.00033 v3, §§IV.A and V.A.1, uses different continuous-spectrum clock hypotheses and is excluded from any rescue of T2 [@hoehn2021trinity].
- Isham, *Canonical quantum gravity and the problem of time*, arXiv:gr-qc/9210011 v1, §6.2.3, records criticisms. Its general interaction description does not match the original's non-interacting derivation, and its intended scope is unresolved [@isham1992problemoftime].
- Woods (2019), Foti et al. (2021) and Mendes et al. (2021) were checked as later descriptions. They do not replace the original; Mendes et al.'s non-ideal clock is expressly excluded [@woods2019pagewootters; @foti2021pagewootters; @mendes2021pagewootters].

Smith and Ahmadi's interacting formulation, Kuchař's criticism, the claimed Höhn–Smith–Lock resolutions and the compact-clock follow-up cited as “in preparation” were not read for the issue #201 packet. None is load-bearing here, and none may be used under issue #203.

## Proof obligations

| ID | Statement | Status | Evidence |
| --- | --- | --- | --- |
| O1 | Declare one finite §II spin instance satisfying the exact §III factorization, stationarity and non-interaction assumptions; type every state, operator and partial trace; state the clock/rest split, clock, observable and tested reading; identify $\psi_c(0)$ with the §II “12 o'clock” $J_{1x}=j$ eigenstate and $P_0$ with the corresponding clock projector; apply C1's $\mathcal H/\hbar$ generator convention; and determine whether the conditioning denominator is nonzero. | Open | Not started; issue #203 |
| O2 | Starting from the declared instance and the checked definitions only, reproduce or refute Eqs. (25)–(29), including the conditional expectation, $A_r(\tau)$ and $\rho_r$. Record any undeclared input, approximation or source mismatch. | Open | Not started; issue #203 |
| O3 | Resolve A2 for this target: state precisely whether the source or the reproduced identity claims any before/after relation, and distinguish a clock label, an ordering variable for conditional dynamics, a formal parameter and temporal order. No relation may be inferred merely from the words *clock* or *evolution*. | Open | Not started; issue #203 |
| O4 | Determine the available readings, resolution, orthogonality or nonorthogonality, and exact recurrence or projective recurrence of the declared finite clock projectors. State whether equal or repeated readings prevent a global linear ordering by $\tau$. | Open | Not started; issue #203 |
| O5 | Apply the declared negative controls without changing the target: zero-probability conditioning, dependence on the clock/rest split and zero state, and any failure of the exact identity or uniqueness of the reading. Record whether the outcome is positive, negative, mixed or inconclusive and stop under the fixed rule below. | Open | Not started; issue #203 |

### Expected outcomes and stop rule

- **Positive:** in the one declared finite spin instance and at a reading of nonzero probability, Eqs. (25)–(29) are well defined and give the stated conditional Heisenberg evolution, while all reading, precision, recurrence and choice limitations remain explicit.
- **Negative:** the conditional expression is undefined, the identity fails, an interaction, ideal-clock limit, approximation or other undeclared input is required, or the reading supports only a cyclic or non-unique ordering where a linear ordering was claimed.
- **Mixed:** the exact conditional identity holds but one or more proposed ordering readings fail or are only local/cyclic. Each part is recorded separately.
- **Inconclusive:** the selected reading has zero probability; the exact finite instance cannot distinguish the identity without another convention or approximation; or a checked premise is insufficient. Inconclusiveness does not license a different model or source.

**Stop rule:** stop after O1–O5 have a proof, correction, counterexample or explicit unresolved disposition for the one declared instance. Do not switch to an ideal or continuous-spectrum clock, an interacting clock, the Mendes et al. model, the Höhn–Smith–Lock reconstruction, another source or another temporal interpretation to rescue the result. Do not broaden a cyclic or locally indexed result into global order.

This is one bounded target because one checked original, one finite spin instance and one conditional-expectation identity are tested. Criticisms, alternative clocks, later formalisms and broader interpretations are exclusions, not a survey programme.

## Computational artifacts

None. Issue #202 authorizes only the activation record. Issue #203 authorizes no computational artifact; if execution exposes a specific finite computational need, it requires a separate maintainer decision and must follow the repository's C# engine rules.

## Results

None yet. Activation establishes no result, reproduction, claim class or finding.

## Counterexamples and failed approaches

None yet. O5 requires negative controls and failed approaches to be retained once execution begins.

## Limitations and open steps

### Exclusions

The following are outside the authorized target and may not be introduced to rescue it:

- interacting clocks, which the original remarks on but does not analyse;
- the Mendes et al. §III non-ideal clock;
- any ideal-clock, continuous-reading or perfect-precision conclusion from the original's finite spin example;
- the conditional-probability rule as a fundamental postulate;
- Kuchař's criticisms or their claimed resolution;
- the Höhn–Smith–Lock reconstruction and compact-clock follow-up;
- quantum-gravity applications;
- an arrow of time, duration in general, temporal order in general or global time;
- cosmology, ontology, consciousness, novelty and any connection to another RCDS investigation.

The stationary reference laboratory and asymptotic-flatness premise are source premises recorded under *Other*; they are not promoted to a general physical interpretation. No result from another RCDS record is imported, so dependencies on other RCDS investigations are **none**.

### Open execution and review gates

1. Merge this activation record before issue #203 begins.
2. Execute O1–O5 under issue #203 without changing the target.
3. Keep every source-based classification provisional if issue #203 reaches one.
4. If and only if issue #203 is completed, obtain independent human source, formal, non-circularity and classification review under issue #204.
5. Make no preprint result claim from activation. Any later synthesis requires its own reconciliation step.

## Review status

| Part | Reviewer | Date | Outcome |
| --- | --- | --- | --- |
| Source locator placement and transcription | Christopher D. Cavell (maintainer; not independent review) | 2026-12-20 | Confirmed for the relied-on Page–Wootters copy and locators |
| Activation target and scope authorization | Christopher D. Cavell (maintainer; not independent review) | 2026-12-20 | Selected T2 and authorized the bounded activation under issue #202; this is scope approval, not mathematical review |
| Obligation design | None | — | Not reviewed |
| Mathematical reproduction O1–O5 | None | — | Not started |
| Independent human review | None | — | Conditional under issue #204 |

## Manuscript sections

None. The living preprint may record activation status only; this record establishes no result for synthesis.

## Revision history

| Date | Change |
| --- | --- |
| 2026-12-20 | Created with AI assistance (OpenAI Codex) at the maintainer's request after the maintainer selected T2 under issue #202. The record transcribes the merged issue #201 packet, declares the conditional-construction boundary, assigns O1–O5 as Open and records no finding. |
| 2026-12-20 | Revised with AI assistance (OpenAI Codex) after review of an evaluation supplied by the maintainer. C1 now fixes the $\mathcal H/\hbar$ units convention, C5 attributes the recurrence suggestion as AI-assisted and non-evidentiary, O1 identifies the §II zero-clock state and projector, and the review table separates maintainer scope authorization from unreviewed obligation design. The supplied evaluation is not independent review; no obligation status, target, finding or classification changed. |
