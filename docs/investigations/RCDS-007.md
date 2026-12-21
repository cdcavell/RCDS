# RCDS-007: Relational time

| Field | Value |
| --- | --- |
| Status | Active: bounded draft reproduction completed under [issue #203](https://github.com/cdcavell/RCDS/issues/203); open for independent human review under [issue #204](https://github.com/cdcavell/RCDS/issues/204); draft outcome *mixed* (provisional) |
| Classification | Draft arguments for O1–O5, all provisional; no independently validated finding. O2 is a *provisional reproduction (independent check pending)* of Page and Wootters (1983), §III, Eqs. (25)–(29), with the source's “stationary observable” wording recorded as a textual tension. O3 is a provisional *interpretation*. O1, O4 and the local controls in O5 are *derived from local definitions*. Overall draft outcome: **mixed**—the exact conditional identity holds in the declared instance, while the finite clock reading is cyclic and supplies no global linear temporal order. |
| Contributors | Christopher D. Cavell (maintainer and activation authority); OpenAI Codex (AI-assisted activation record under issue #202 and draft derivation under issue #203) |
| Review | Not independently reviewed. The maintainer confirmed the relied-on Page–Wootters pages, equations and passages on 2026-12-20; this covers copy identity, placement and transcription, not the derivation or interpretation. The issue #203 arguments were drafted with OpenAI Codex assistance and completed by maintainer decision on 2026-12-20. The [commit-pinned review packet](../rcds-007-review-packet.md) opens the independent human review route under [issue #204](https://github.com/cdcavell/RCDS/issues/204). |

## Question

For one explicitly declared finite instance of the spin model in Page and Wootters (1983), §II, do the stationary-state and non-interacting-clock assumptions yield the §III conditional expectation

$$
E(A\mid\tau)=\operatorname{tr}_r\!\left[A_r(\tau)\rho_r\right],
$$

with $A_r(\tau)=e^{iH_r\tau}A_re^{-iH_r\tau}$ and $\rho_r=\operatorname{tr}_c(P_0\rho)/\operatorname{tr}(P_0\rho)$, as stated in Eqs. (25)–(29)? What do the finite clock's available readings, precision, recurrence and the choices of factorization, clock and zero state permit one to conclude about conditional dynamics relative to that reading?

The target type is a **local clock reading used as an ordering variable for conditional dynamics**. This is the candidate **T2** from the [issue #201 decision packet](../rcds-007-preliminary-definitions.md#t2-pagewootters-conditional-expectation-in-clock-time-non-interacting-clock), selected by the maintainer under issue #202. It is a conditional construction, the question labelled M3 in the [planning matrix](../rcds-007-preliminary-definitions.md#candidate-question-matrix), not an order-free derivation. The factorization into clock and rest, the clock Hamiltonian flow parameter $\tau$, the coordinate-time parameter $t$ used for stationarity and averaging, the stationary constraint, the non-interaction assumption, the clock choice and the zero state are declared inputs. The investigation does not claim to derive temporal order, duration, global time or an arrow of time.

A positive, negative, mixed or inconclusive outcome is acceptable. Activation established no result, and every obligation below started **Open**. **Current status (supersedes the activation note above):** issue #203 supplied provisional draft dispositions for O1–O5 and is complete; issue #204 is open for independent review. No disposition is independently reviewed or accepted.

### Authorization and boundary

On 2026-12-20 the maintainer selected T2 under [issue #202](https://github.com/cdcavell/RCDS/issues/202), after [issue #201](https://github.com/cdcavell/RCDS/issues/201) and its [decision-packet supplement](../rcds-007-preliminary-definitions.md#candidate-bounded-targets-for-issue-202) were merged. The selection rule was: one checked source, one explicit model, a failure criterion that can fail, no load-bearing unread dependency, and target naming no broader than the construction. T2 was selected over the formal modular-flow candidate T1, the distinguished-parametrization candidate T3 and the no-fit disposition. Selection is not acceptance of the source claim.

The reproduction is limited to Page and Wootters (1983), §III, Eqs. (25)–(29), in one declared instance of its §II finite spin model. [Issue #203](https://github.com/cdcavell/RCDS/issues/203) controlled the completed execution. [Issue #204](https://github.com/cdcavell/RCDS/issues/204) controls independent human review. No computational artifact is authorized by this record.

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

### Declared finite instance for issue #203

The following is the single instance fixed before evaluating the target. It is a local specialization of the checked §II spin model and the §III hypotheses, not a claim that the source selects this state.

- Set $n=2$, $j=\tfrac12$, $\hbar=1$ and $\omega>0$. The clock is particle 1 and the rest is particle 2. Both Hilbert spaces are $\mathcal H_c=\mathcal H_r=\mathbb C^2$, with ordered basis $\lvert\uparrow\rangle,\lvert\downarrow\rangle$.
- On either factor,
  $$
  J_z=\frac12\begin{pmatrix}1&0\\0&-1\end{pmatrix},\quad
  J_x=\frac12\begin{pmatrix}0&1\\1&0\end{pmatrix},\quad
  J_y=\frac12\begin{pmatrix}0&-i\\i&0\end{pmatrix}.
  $$
  Take $H_c=\omega J_z$, $H_r=\omega J_z$ and $H=H_c\otimes I_r+I_c\otimes H_r$. Thus the energy Hamiltonian is $\mathcal H=\hbar H$ and no clock–rest interaction is present.
- Take the pure stationary state $\rho=\lvert\Psi\rangle\langle\Psi\rvert$, where
  $$
  \lvert\Psi\rangle=\frac{\lvert\uparrow\rangle_c\lvert\downarrow\rangle_r+i\lvert\downarrow\rangle_c\lvert\uparrow\rangle_r}{\sqrt2}.
  $$
  Both summands have total $J_z$ eigenvalue zero, so $H\lvert\Psi\rangle=0$ and $[H,\rho]=0$ exactly.
- The source's “12 o'clock” state for $j=\tfrac12$ is
  $$
  \lvert\psi_c(0)\rangle=\lvert{+x}\rangle=\frac{\lvert\uparrow\rangle+\lvert\downarrow\rangle}{\sqrt2},
  $$
  the $J_{1x}=\tfrac12$ eigenstate. Define $\lvert\psi_c(\tau)\rangle=e^{-iH_c\tau}\lvert{+x}\rangle$ and $P_\tau=\lvert\psi_c(\tau)\rangle\langle\psi_c(\tau)\rvert\otimes I_r$.
- Take $A=I_c\otimes A_r$ with $A_r=J_{2x}$. The declared reading for the point evaluation is $\tau_\ast=\pi/(2\omega)$. The derivation is kept for all real $\tau$ so that recurrence and origin-choice controls can be stated exactly.
- The partial trace convention is $\operatorname{tr}_c(\lvert a\rangle\langle b\rvert\otimes X)=\langle b\mid a\rangle X$. All equalities below are finite-dimensional and exact; no numerical approximation or computational artifact is used.

### Target-relative A1–A8 map

This table carries forward the complete [original route-1 audit](../rcds-007-preliminary-definitions.md#route-1-original-page-and-wootters-1983). The statuses are audit dispositions about inputs and semantics, not results of the reproduction.

| Item | Status for T2 | Role and consequence |
| --- | --- | --- |
| A1: pre-existing parameter | **Used** | $\tau$ parametrizes the clock Hamiltonian flow; coordinate time $t$ remains in stationarity and averaging. Both are declared inputs. |
| A2: pre-existing order | **Resolved for this target: not derived** | “Zero”, “12 o'clock” and a sequence of readings do not by themselves establish a before/after relation. O3 finds that the identity is indexed by the supplied real parameter $\tau$ and its sign convention; it does not construct an order on clock readings. |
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
| O1 | Declare one finite §II spin instance satisfying the exact §III factorization, stationarity and non-interaction assumptions; type every state, operator and partial trace; state the clock/rest split, clock, observable and tested reading; identify $\psi_c(0)$ with the §II “12 o'clock” $J_{1x}=j$ eigenstate and $P_0$ with the corresponding clock projector; apply C1's $\mathcal H/\hbar$ generator convention; and determine whether the conditioning denominator is nonzero. | Supported in draft; derived from the declared instance | [O1](#o1-instance-hypotheses-types-and-denominator): $n=2$, $j=\tfrac12$, exact zero-energy state, $\operatorname{tr}(P_\tau\rho)=\tfrac12$ for every $\tau$ |
| O2 | Starting from the declared instance and the checked definitions only, reproduce or refute Eqs. (25)–(29), including the conditional expectation, $A_r(\tau)$ and $\rho_r$. Record any undeclared input, approximation or source mismatch. | Supported in draft; provisional reproduction | [O2](#o2-exact-reproduction-of-eqs-25-29): exact trace derivation and point value $E(J_{2x}\mid\tau_\ast)=\tfrac12$; textual tension on “stationary observable” retained |
| O3 | Resolve A2 for this target: state precisely whether the source or the reproduced identity claims any before/after relation, and distinguish a clock label, an ordering variable for conditional dynamics, a formal parameter and temporal order. No relation may be inferred merely from the words *clock* or *evolution*. | Resolved in draft; provisional interpretation | [O3](#o3-a2-and-the-status-of-order): $\tau$ is a supplied flow label and may index conditional dynamics; no before/after relation on readings is constructed |
| O4 | Determine the available readings, resolution, orthogonality or nonorthogonality, and exact recurrence or projective recurrence of the declared finite clock projectors. State whether equal or repeated readings prevent a global linear ordering by $\tau$. | Supported in draft; derived from local definitions | [O4](#o4-readings-resolution-and-recurrence): overlap $\cos^2(\omega\Delta\tau/2)$ and projector period $2\pi/\omega$; no global injective reading map |
| O5 | Apply the declared negative controls without changing the target: zero-probability conditioning, dependence on the clock/rest split and zero state, and any failure of the exact identity or uniqueness of the reading. Record whether the outcome is positive, negative, mixed or inconclusive and stop under the fixed rule below. | Supported in draft; mixed outcome | [O5](#o5-negative-controls-and-draft-outcome): denominator control does not fire; origin and clock choice change the conditional phase/sign; global reading uniqueness fails by recurrence |

### Expected outcomes and stop rule

- **Positive:** in the one declared finite spin instance and at a reading of nonzero probability, Eqs. (25)–(29) are well defined and give the stated conditional Heisenberg evolution, while all reading, precision, recurrence and choice limitations remain explicit.
- **Negative:** the conditional expression is undefined, the identity fails, an interaction, ideal-clock limit, approximation or other undeclared input is required, or the reading supports only a cyclic or non-unique ordering where a linear ordering was claimed.
- **Mixed:** the exact conditional identity holds but one or more proposed ordering readings fail or are only local/cyclic. Each part is recorded separately.
- **Inconclusive:** the selected reading has zero probability; the exact finite instance cannot distinguish the identity without another convention or approximation; or a checked premise is insufficient. Inconclusiveness does not license a different model or source.

**Stop rule:** stop after O1–O5 have a proof, correction, counterexample or explicit unresolved disposition for the one declared instance. Do not switch to an ideal or continuous-spectrum clock, an interacting clock, the Mendes et al. model, the Höhn–Smith–Lock reconstruction, another source or another temporal interpretation to rescue the result. Do not broaden a cyclic or locally indexed result into global order.

This is one bounded target because one checked original, one finite spin instance and one conditional-expectation identity are tested. Criticisms, alternative clocks, later formalisms and broader interpretations are exclusions, not a survey programme.

## Results

These are provisional draft arguments under issue #203. They have had AI-assisted checking only and are not an independent reproduction or an accepted finding.

### O1: instance, hypotheses, types and denominator

Write $\theta=\omega\tau$. From the declared clock state,

$$
\lvert\psi_c(\tau)\rangle
=\frac{e^{-i\theta/2}\lvert\uparrow\rangle+e^{i\theta/2}\lvert\downarrow\rangle}{\sqrt2}.
$$

The clock reduction of the declared entangled state is maximally mixed:

$$
\operatorname{tr}_r\rho=\frac12 I_c.
$$

Therefore every projector in the declared clock orbit has the same nonzero probability,

$$
D(\tau)=\operatorname{tr}(P_\tau\rho)
=\operatorname{tr}_c\!\left(\lvert\psi_c(\tau)\rangle\langle\psi_c(\tau)\rvert\frac{I_c}{2}\right)
=\frac12.
$$

In particular $D(\tau_\ast)=\tfrac12$, so the selected conditional expectation and Eq. (29) are defined. The Hilbert spaces, state, Hamiltonians, projectors, observable, partial trace and units are all fixed in the declared-instance subsection. No interaction, approximation or external RCDS result is used. **O1 is supported in draft**, derived directly from the declared finite instance.

### O2: exact reproduction of Eqs. (25)-(29)

Let $U(\tau)=e^{-iH\tau}=e^{-iH_c\tau}\otimes e^{-iH_r\tau}$. Since $P_0$ is the identity on the rest factor,

$$
P_\tau=U(\tau)P_0U(\tau)^\dagger.
$$

Stationarity gives $[\rho,U(\tau)]=0$. For any rest operator $A_r$ and $A=I_c\otimes A_r$, cyclicity of the finite-dimensional trace then gives

$$
\begin{aligned}
\operatorname{tr}(AP_\tau\rho)
&=\operatorname{tr}\!\left(AU P_0U^\dagger\rho\right)\\
&=\operatorname{tr}\!\left(U^\dagger A U P_0\rho\right)\\
&=\operatorname{tr}\!\left[(I_c\otimes A_r(\tau))P_0\rho\right]\\
&=\operatorname{tr}_r\!\left[A_r(\tau)\operatorname{tr}_c(P_0\rho)\right],
\end{aligned}
$$

where

$$
A_r(\tau)=e^{iH_r\tau}A_re^{-iH_r\tau}.
$$

Taking $A=I_c\otimes I_r$ in the same calculation gives $\operatorname{tr}(P_\tau\rho)=\operatorname{tr}(P_0\rho)=D(0)$. Because $D(0)\ne0$, define

$$
\rho_r=\frac{\operatorname{tr}_c(P_0\rho)}{\operatorname{tr}(P_0\rho)}.
$$

Dividing the numerator by the denominator yields exactly

$$
E(A\mid\tau)=\operatorname{tr}_r[A_r(\tau)\rho_r],
$$

which is Eqs. (25)-(29) in the declared finite setting.

For the selected state,

$$
\langle\psi_c(\tau)\mid\Psi\rangle
=\frac{i e^{-i\theta/2}\lvert\uparrow\rangle+e^{i\theta/2}\lvert\downarrow\rangle}{2}
=\frac{e^{-iH_r\tau}\lvert r_0\rangle}{\sqrt2},
\qquad
\lvert r_0\rangle=\frac{i\lvert\uparrow\rangle+\lvert\downarrow\rangle}{\sqrt2}.
$$

Thus $\rho_r=\lvert r_0\rangle\langle r_0\rvert$, with $\langle J_x\rangle_{\rho_r}=0$ and $\langle J_y\rangle_{\rho_r}=-\tfrac12$. Direct matrix multiplication gives

$$
A_r(\tau)=J_x\cos\theta-J_y\sin\theta,
\qquad
E(J_{2x}\mid\tau)=\frac12\sin\theta.
$$

At the declared reading $\tau_\ast=\pi/(2\omega)$, the exact value is

$$
E(J_{2x}\mid\tau_\ast)=\frac12.
$$

There is one source-text tension to retain. Immediately before Eq. (25), p. 2890 calls $A=I_c\otimes A_r$ stationary and the parenthetical also describes $A$ and $P_\tau$ as stationary. Read literally, $A_r=J_x$ is not stationary under $H_r=\omega J_z$, and $P_\tau$ is not stationary under $H_c$. The displayed derivation (26) instead uses stationarity of $\rho$, commutation of $A$ with clock-factor operators and the non-interacting factorization; it does not use $[A,H]=0$. The draft reproduction follows the displayed algebra and records, rather than silently repairs, this wording conflict. **O2 is supported in draft as a provisional reproduction, independent check pending.**

### O3: A2 and the status of order

The source describes sequences of clock readings and corresponding states as evolution (§II, p. 2888) and says the expectation evolves in clock time (§III, p. 2890). The formal construction used here supplies $\tau\in\mathbb R$, the sign in $e^{-iH_c\tau}$ and the Hamiltonians before the conditional identity is evaluated. It proves covariance of conditional expectations along that supplied flow.

The identity does not define a binary before/after relation on projectors or readings, prove that the reading map is injective, select an orientation, or construct temporal order from an order-free base. In this target:

- $\tau$ is a **formal flow parameter** supplied with $H_c$;
- $P_\tau$ is a **clock-reading projector**;
- $\tau$ may be used as an **ordering variable for conditional dynamics** only by retaining its already supplied real-line order and orientation;
- no **temporal order** is derived from the clock projectors themselves.

Accordingly A2 is resolved as **not derived**. Treating the supplied parameter order as physical before/after would be an additional interpretation, not a consequence of Eqs. (25)-(29). **O3 is resolved in draft as a provisional interpretation.**

### O4: readings, resolution and recurrence

For two labels $\tau,\tau'$, the declared clock states obey

$$
\left|\langle\psi_c(\tau)\mid\psi_c(\tau')\rangle\right|^2
=\cos^2\!\left(\frac{\omega(\tau'-\tau)}2\right).
$$

Hence generic distinct labels give nonorthogonal, not perfectly distinguishable, readings. Orthogonality occurs only when $\omega(\tau'-\tau)=(2k+1)\pi$. Since the clock Hilbert space is two-dimensional, no set of more than two of these rank-one readings can be mutually orthogonal.

The state vector changes sign after $2\pi/\omega$ and returns exactly after $4\pi/\omega$, while its projector has the shorter exact period

$$
P_{\tau+2\pi/\omega}=P_\tau.
$$

Within this declared instance, the exact recurrence follows from the two-level clock Hamiltonian's single energy gap. No claim is made about which global structures or clock models would avoid recurrence.

Thus the available projector-valued reading map factors through the circle $\mathbb R/(2\pi/\omega)\mathbb Z$. It is injective only after choosing a restricted interval shorter than one projector period, and even there generic readings remain nonorthogonal. Equal projectors at labels separated by a period prevent the readings themselves from carrying a global linear order. Any local order inherited from a chosen interval still comes from the supplied $\tau$ coordinate and its orientation. **O4 is supported in draft, derived from the declared matrices and clock orbit.**

### O5: negative controls and draft outcome

The controls are applied without changing the declared target:

1. **Zero-probability boundary.** It does not occur in this instance: $D(\tau)=\tfrac12$ for every clock-orbit projector. Eqs. (25) and (29) would be undefined if $D(\tau)=0$, but changing $\rho$ to manufacture that event would violate C1 and is not used as a rescue or counterexample.
2. **Zero-state choice.** If the zero state is shifted within the same orbit to $\lvert\psi_c^{(\delta)}(0)\rangle=\lvert\psi_c(\delta)\rangle$, then the normalized relative state is $e^{-iH_r\delta}\rho_r e^{iH_r\delta}$ and
   $$
   E_\delta(J_{2x}\mid\tau)=\frac12\sin\!\left(\omega(\tau+\delta)\right).
   $$
   The origin of the conditional phase is therefore chosen, not derived.
3. **Clock/rest choice.** If particle 2 is chosen as clock with the same $\lvert+x\rangle$ zero state, the tested rest observable correspondingly changes from $J_{2x}$ to $J_{1x}$. The conditional zero state of particle 1 is $\lvert s_0\rangle=(\lvert\uparrow\rangle+i\lvert\downarrow\rangle)/\sqrt2$, so
   $$
   E_{2\text{ as clock}}(J_{1x}\mid\tau)=-\frac12\sin(\omega\tau).
   $$
   At $\tau_\ast$ this is $-\tfrac12$, whereas the declared clock choice gives $+\tfrac12$. This control changes both the clock subsystem and the rest observable; the opposite sign follows from the relative phase $i$ in the declared state, not from clock selection alone. The conditional prediction depends on the clock/rest split.
4. **Reading uniqueness.** $P_{\tau+2\pi/\omega}=P_\tau$, and the conditional expectation has the same period. The formula is consistent, but the physical reading does not uniquely recover a real label or a global position in a linear sequence.
5. **Exact-identity failure.** No failure, interaction, approximation or ideal-clock limit is required in the declared instance. The source-wording tension recorded under O2 remains a review question; it does not enter the displayed algebra.

The provisional draft outcome is **mixed**. The positive part is an exact finite reproduction of Eqs. (25)-(29) at a nonzero-probability reading. The negative part is that the finite clock projectors are nonorthogonal and cyclic, so they do not provide a unique global linear ordering, and the phase and even its sign depend on the zero-state and clock choices. This is not a refutation of the source's conditional identity. It is a boundary on interpreting that identity as a derivation of temporal order. **O5 is supported in draft; independent review and any later acceptance remain pending.**

### Claim classification and stopping point

- O2 is a *provisional reproduction (independent check pending)* of the checked source's Eqs. (25)-(29), with the exact source-text tension retained.
- O3 is a provisional *interpretation* of what the formal identity does and does not construct.
- O1, O4 and the local calculations in O5 are *derived from local definitions*: the declared finite matrices, state, projector orbit, partial-trace convention and exact substitution are all written above, and no external theorem is applied to those steps.
- No novelty is claimed. No computation, empirical claim, general quantum-clock theorem, global-time result, duration or arrow-of-time claim is made.

The fixed stop rule is reached at the draft level: every O1–O5 obligation has an explicit disposition for the one declared instance, and no alternative clock model, interaction, source or temporal interpretation is introduced. **Superseded status note:** the maintainer closed issue #203 as completed on 2026-12-20 after PR #213 merged; that completion opens, but does not satisfy, independent review under issue #204.

## Computational artifacts

**Historical issue #203 status (superseded for later artifacts, unchanged for the reproduction):** issue #203 authorized no computational artifact. The draft arguments were exact finite-dimensional algebra written in this record; no script, numerical evaluation or C# implementation was used to discharge them.

**[Later maintainer authorization](https://github.com/cdcavell/RCDS/pull/215#issuecomment-7891273485), 2026-12-20:** after issue #203 was completed and the issue #204 review packet was merged, the maintainer separately requested that RCDS-007 be included in the local Interactive Laboratory. That authorization adds `src/RCDS.Core/Rcds007/` and `/Laboratory/Rcds007` as a bounded educational specimen. It samples exact quarter turns $\omega\tau=k\pi/2$ in the already declared two-spin instance and reports the O1 denominator, O2 conditional expectation, O4 overlap and recurrence, and O5 zero-point and clock-swap controls. It does not retroactively discharge O1–O5, alter the draft outcome or classifications, add a source, validate physics or count as independent review. The continuous identity remains an argument in this record, not a conclusion of the finite grid.

## Counterexamples and failed approaches

No counterexample to Eqs. (25)-(29) was found in the declared instance. The recurrence result is not a refutation of the conditional identity; it is a counterexample to the stronger, excluded reading that distinct real labels always give distinct physical clock projectors or a global linear clock order.

The following routes were rejected and retained:

- Replacing $\rho$ to manufacture a zero denominator would change the C1 instance, so it was not used. The zero-denominator case remains a formula boundary, while the declared event has probability $\tfrac12$.
- Treating the order and orientation of $\tau\in\mathbb R$ as constructed by the projectors would assume A1–A3. O3 instead records those structures as supplied.
- Switching to particle 2 as clock does not rescue a preferred prediction: the O5 control changes the sign of the selected expectation. The declared particle-1 clock remains the target.
- Enforcing the source's “stationary observable” phrase literally would require $[A_r,H_r]=0$ and make Eq. (28) trivial for that observable. The draft follows the nontrivial displayed derivation (26)-(28) and flags the wording conflict for review rather than silently adding or deleting a hypothesis.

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

The declared $n=2$, $j=\tfrac12$ state is a local stationary instance inside the source's finite spin model; the source does not single it out. The two-dimensional clock has a continuous orbit of labels but only two mutually orthogonal states, so it is not an ideal clock and gives no perfect global reading. The model omits the interaction needed to read a realistic clock, exactly as required by the selected source hypothesis. The result is therefore conditional on the chosen factorization, Hamiltonians, phase in $\lvert\Psi\rangle$, zero state, observable and supplied parameter. It is neither an empirical clock model nor a conclusion about interacting clocks.

### Open execution and review gates

1. **Superseded 2026-12-20:** the maintainer decided that the bounded issue #203 execution is complete. This is a completion and review-routing decision, not acceptance of the draft outcome or classifications.
2. Keep every source-based classification provisional. Obtain independent human source, formal, non-circularity and classification review under issue #204 using the [commit-pinned packet](../rcds-007-review-packet.md).
3. The p. 2890 “stationary observable” wording conflict requires particular source and formal review; it is not resolved by relabelling the operator.
4. **Superseded authorization status:** no computation was authorized or needed for the issue #203 draft. The maintainer [separately authorized the later bounded laboratory specimen](https://github.com/cdcavell/RCDS/pull/215#issuecomment-7891273485) on 2026-12-20; it is illustrative and does not change the draft.
5. **Superseded 2026-12-20:** living-preprint revision 19 was the activation-only snapshot. Revision 20 now synthesizes this draft outcome under the boundary recorded in [Manuscript sections](#manuscript-sections).

## Review status

| Part | Reviewer | Date | Outcome |
| --- | --- | --- | --- |
| Source locator placement and transcription | Christopher D. Cavell (maintainer; not independent review) | 2026-12-20 | Confirmed for the relied-on Page–Wootters copy and locators |
| Activation target and scope authorization | Christopher D. Cavell (maintainer; not independent review) | 2026-12-20 | Selected T2 and authorized the bounded activation under issue #202; this is scope approval, not mathematical review |
| Obligation design | None | — | Not reviewed |
| Mathematical reproduction O1–O5 | None | — | Draft only (AI-assisted, issue #203); bounded execution completed by maintainer decision on 2026-12-20; not independently reviewed |
| Independent human review | None | — | Requested under [issue #204](https://github.com/cdcavell/RCDS/issues/204); use the [review packet](../rcds-007-review-packet.md) pinned to `bac8439f53dc884d872e35a0141e6954aefebb09`; no qualifying review yet |

## Manuscript sections

Living-preprint [§10, *Relational time: RCDS-007*](../paper/preprint.md#10-relational-time-rcds-007), revision 20, reconciles the completed issue #203 draft from this record. It preserves the provisional classifications, *mixed* outcome, supplied-order boundary, recurrence and choice controls, source-wording tension, exclusions and independent-review gate. The preprint is a synthesis; this record remains authoritative.

## Revision history

| Date | Change |
| --- | --- |
| 2026-12-20 | Created with AI assistance (OpenAI Codex) at the maintainer's request after the maintainer selected T2 under issue #202. The record transcribes the merged issue #201 packet, declares the conditional-construction boundary, assigns O1–O5 as Open and records no finding. |
| 2026-12-20 | Revised with AI assistance (OpenAI Codex) after review of an evaluation supplied by the maintainer. C1 now fixes the $\mathcal H/\hbar$ units convention, C5 attributes the recurrence suggestion as AI-assisted and non-evidentiary, O1 identifies the §II zero-clock state and projector, and the review table separates maintainer scope authorization from unreviewed obligation design. The supplied evaluation is not independent review; no obligation status, target, finding or classification changed. |
| 2026-12-20 | Issue #203 draft execution, prepared with OpenAI Codex assistance at the maintainer's request. Declares one $n=2$, $j=\tfrac12$ zero-energy instance; gives exact draft dispositions for O1–O5; reproduces Eqs. (25)-(29) with $E(J_{2x}\mid\pi/(2\omega))=\tfrac12$; resolves A2 as not derived; derives the clock overlap and projector recurrence; and records zero-event, origin, clock-choice and uniqueness controls. Draft outcome *mixed*: the identity holds, while the readings are cyclic, nonorthogonal and do not supply global linear temporal order. The p. 2890 “stationary observable” wording is retained as a source-text tension. All classifications are provisional; maintainer completion and independent review remain pending; no computation or preprint synthesis is added. |
| 2026-12-20 | Issue #204 review preparation, added with OpenAI Codex assistance at the maintainer's request after #203 closed as completed and PR #213 merged at `bac8439f`. Adds the commit-pinned review packet and opens the four required independent-review scopes. No argument, classification, outcome, preprint text or independent-review result changes. |
| 2026-12-20 | After PR #214 merged the issue #204 review preparation, the maintainer [separately authorized an RCDS-007 Interactive Laboratory specimen](https://github.com/cdcavell/RCDS/pull/215#issuecomment-7891273485). Added with OpenAI Codex assistance: exact bounded quarter-turn calculations for O1, O2, O4 and O5, with the supplied-order boundary and independent-review gate explicit. The earlier issue #203 no-computation statement remains historical; no argument, classification, outcome, source disposition or review result changes. |
| 2026-12-20 | Living-preprint revision 20 reconciliation, prepared with OpenAI Codex assistance at the maintainer's request. Adds the concise RCDS-007 synthesis, O1–O5 claim-evidence rows, provisional *mixed* outcome, supplied-order boundary, recurrence and choice controls, source-wording tension, exact bounded laboratory illustration and limits. Follow-up review repaired stale manuscript and decision-packet anchors and made explicit that the declared recurrence follows from the two-level clock's single energy gap without generalizing to other global structures or clock models. No argument, classification, outcome or review status changes; this record remains authoritative and independent review #204 remains open. |
