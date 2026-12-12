# RCDS-005: Ordered Hilbert-space unfolding

| Field | Value |
| --- | --- |
| Status | Proposed specimen |
| Classification | None. No claim has been made or checked. |
| Contributors | Christopher D. Cavell |
| Review | Not reviewed |

RCDS-005 is the project's current priority and the gatekeeper for the wider programme; see the [current priority](../../RESEARCH_STATUS.md#current-priority) in the research status. This record follows the [traceability chain](../research-methodology.md#traceability-chain). Nothing below has been verified.

## Question

Is the even/odd coordinate splitting of real square-summable sequences a smooth order isomorphism, and which of its properties survive in finite computational tests? This restates the entry in the [research status register](../../RESEARCH_STATUS.md). A complete answer may be negative, or may show that the construction is a standard, already-known isomorphism; either outcome is acceptable and will be recorded.

## Definitions and assumptions

The candidate map, as a definition to be examined rather than a result:

$$
u \colon \ell^2 \to \ell^2 \times \ell^2, \qquad u(x) = \bigl((x_0, x_2, x_4, \dots),\ (x_1, x_3, x_5, \dots)\bigr)
$$

where $\ell^2$ is the real Hilbert space of square-summable sequences. The binary product and the coordinatewise order are example choices, not universal axioms.

Still to be fixed before any obligation can be discharged:

- the norm and inner product on $\ell^2 \times \ell^2$;
- the order on $\ell^2$ and on $\ell^2 \times \ell^2$ (for example coordinatewise in each factor);
- the notion of smoothness (for example Fréchet differentiability of all orders).

## Prior literature

None recorded yet. Relevant prior literature must be located before any contribution is claimed, including standard treatments of $\ell^2$ as a Hilbert space, isometric isomorphisms between $\ell^2$ and $\ell^2 \oplus \ell^2$, and ordered (Banach lattice) structure on sequence spaces.

## Proof obligations

The validation targets from the register, listed separately. Each will be proved, refuted or shown to be already known with a source locator.

| ID | Statement to examine | Status | Evidence |
| --- | --- | --- | --- |
| P1 | Square summability: both components of $u(x)$ lie in $\ell^2$ for every $x$ in $\ell^2$. | Open | None yet |
| P2 | Norm preservation: $u$ preserves the norm under the chosen product norm. | Open | None yet |
| P3 | Inverse identities: the interleaving map is a two-sided inverse of $u$. | Open | None yet |
| P4 | Smoothness of $u$ and of its inverse under the chosen notion of smoothness. | Open | None yet |
| P5 | Order preservation in both directions under the chosen orders, and how the result depends on that choice. | Open | None yet |
| P6 | Observation: how finite coordinate projections compare with the identity observation and with the full family of coordinate projections. | Open | None yet |
| P7 | Prior art: whether the construction, or each of P1 to P5, is already established in the literature. | Open | None yet |

## Computational artifacts

None yet. Any finite computational check will be recorded here with the obligation it relates to, and is kept separate from the infinite-dimensional argument: it can illustrate an obligation or find a counterexample, but it cannot discharge P1 to P5.

## Results

None yet.

## Counterexamples and failed approaches

None yet.

## Limitations and open steps

- Fix the norm, order and notion of smoothness listed under definitions.
- Locate prior literature (P7) before any contribution is claimed.
- Once the obligations are settled, state what the construction demonstrates and what it does not, and decide whether it informs RCDS-003, RCDS-006 or RCDS-007.

## Review status

| Part | Reviewer | Date | Outcome |
| --- | --- | --- | --- |
| Whole record | None | | Not reviewed |

## Manuscript sections

None.

## Revision history

| Date | Change |
| --- | --- |
| 2026-12-11 | Record created from the register entry. |
| 2026-12-12 | Restructured to follow the traceability chain; validation targets listed as proof obligations P1 to P7; marked as the current priority. No verification performed. |
