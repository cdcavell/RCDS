# RCDS-013 — Internal realization, structural transformation, and recoverable traces

**Phase 0A definitions and proposed target — 2026-12-23.** Lifecycle: **Planned**. Review: **not independently reviewed**. Parent [#292](https://github.com/cdcavell/RCDS/issues/292); this phase [#293](https://github.com/cdcavell/RCDS/issues/293). Packet version 1. The maintainer instructed this phase on 2026-12-23. This is a planning record, not an authoritative investigation record or a mathematical finding.

**Current checkpoint:** one bounded target is proposed and [awaits a maintainer decision](#decision-gate). It is well typed and not circular, but short hand arguments already seem to settle it. That concern is recorded, not hidden. [#294](https://github.com/cdcavell/RCDS/issues/294) has not started and needs a separate instruction.

## Question and limits

**Frozen question.** Under a specified internally admissible realization rule, when does a realized outcome change the causal structure, and what information about its cause or history is invariant, lost or recoverable from the resulting structure or a declared observational horizon?

The question comes from #293. It combines the maintainer's nine motivating formulations, whose individual wording is not reproduced in #292 or #293. This packet therefore works from the six themes that #292 lists and gives each one a typed test.

| Theme in #292 | Typed form in this record | Where it is examined |
| --- | --- | --- |
| Structural change | Is $T(S,r)$ equal to $S$, isomorphic to $S$, or neither? | Target part 1; [#295](https://github.com/cdcavell/RCDS/issues/295) |
| Outcome identifiability | Does the result fix the token $r$? | Target part 2; [#296](https://github.com/cdcavell/RCDS/issues/296) |
| Invariants | Which declared properties do $S$ and $T(S,r)$ share? | #295 and #296 |
| History and order | Does the result fix the sequence of tokens? | [#298](https://github.com/cdcavell/RCDS/issues/298) |
| Observational access | Does $O_h$ of the result differ from $O_h$ of the original? | [#297](https://github.com/cdcavell/RCDS/issues/297) |
| Surviving traces | Is a quantity constant on each set of realizations with the same result? | #296 and #297 |

**Not assumed.** A realized outcome need not change the structure, leave a trace or induce time. An answer is relative to the declared class, rule and access. Nothing here is about consciousness, quantum collapse, physical spacetime or agency. *Realization*, *outcome* and *trace* are names for the typed objects below, not physical primitives.

**Evidence boundary.** The baseline is commit [5d8ee48](https://github.com/cdcavell/RCDS/tree/5d8ee482a8680d5fc5a028712a0c468498ceaaeb). No literature was searched or opened, no bibliography entry was added and nothing was computed. The arguments are local, elementary and derived from the definitions stated here. No novelty is claimed.

## Definitions

Each definition is a choice made for this investigation.

**D1, structure.** $S=(U,\prec)$, where $U$ is a finite nonempty set and $\prec$ is a strict partial order on $U$ (irreflexive and transitive). Write $u\preceq v$ for “$u\prec v$ or $u=v$”, $\mathord{\downarrow}x=\{u:u\preceq x\}$ and $\mathord{\uparrow}y=\{v:y\preceq v\}$. Two distinct elements are *incomparable* when neither precedes the other. The class $\mathcal S$ contains all such $S$. The relation is called causal by convention: it is supplied, and no spacetime, duration or dynamics is attached to it.

**D2, outcome token.** A token for $S$ is an ordered pair $r=(x,y)\in U\times U$. It reads “$x$ is realized as preceding $y$”.

**D3, admissibility.** $\mathrm{Adm}(S,(x,y))$ holds when $x\neq y$ and not $y\prec x$. The pair may already be related, so identity transformations are allowed. On a one-element carrier no token is admissible.

**D4, realization operator.** $T$ takes an admissible pair to a structure on the same carrier:

$$T:\{(S,r):S\in\mathcal S,\ \mathrm{Adm}(S,r)\}\to\mathcal S,\qquad T\bigl((U,\prec),(x,y)\bigr)=\bigl(U,\ \prec\cup\,(\mathord{\downarrow}x\times\mathord{\uparrow}y)\bigr).$$

*The result is in $\mathcal S$.* If some added pair were $(u,u)$, then $y\preceq u\preceq x$, which D3 excludes. For transitivity, an added pair followed or preceded by an old pair is again in $\mathord{\downarrow}x\times\mathord{\uparrow}y$. Two added pairs $(u,v),(v,w)$ would need $y\preceq v\preceq x$, again excluded. Every added pair is forced by transitivity once $x$ precedes $y$, so $T(S,r)$ is the smallest strict order that contains $\prec$ and $(x,y)$.

**D5, comparison.** Two standards are kept apart.

- *Named:* the carrier is fixed and structures or tokens are compared by equality.
- *Unnamed:* structures are compared by order isomorphism. Two structure-token pairs $(S,r)$ and $(S',r')$ are compared by an order isomorphism $\phi:S\to S'$ satisfying $\phi r=r'$ (acting on both entries of the ordered pair).

**D6, internal.** A rule is *internal* when it is defined from $S$ and $r$ alone and commutes with renaming: for every bijection $\phi$ of the carrier, $\mathrm{Adm}(\phi S,\phi r)$ holds exactly when $\mathrm{Adm}(S,r)$ does, and $T(\phi S,\phi r)=\phi T(S,r)$. D3 and D4 satisfy this, because they mention only $\prec$ and the two entries of $r$. So an internal rule uses no clock, event number, preferred element or outside label. *Internal* describes the rule. It does not say that the structure selects $r$: which admissible token is realized is supplied and is not modeled.

**D7, decoder and recovery.** A decoder receives the value of a declared access map $\alpha(S,r)$. It always knows D1 to D6. A quantity $q(S,r)$ is *recoverable* from $\alpha$ on a stated domain when equal values of $\alpha$ force equal values of $q$ under the stated comparison. One pair with equal $\alpha$ and different $q$ refutes recovery.

**D8, observational horizon (provisional, for #297 only).** For a marked element $h\in U$, $O_h(S)$ is the set $\mathord{\downarrow}h$ with the order it inherits and the mark $h$. The mark is supplied from outside. This is modeled access, not a claim about what $h$ knows, and not a Cauchy or event horizon.

## What counts as change

| Level | Meaning | Under $T$ |
| --- | --- | --- |
| Identity | $T(S,r)=S$ | Possible: exactly when $x\prec y$ already ([H1](#hand-observations)) |
| Decoration | The structure is the same; an added state, mark or label differs | Cannot occur: D1 has no decoration (control N1) |
| Causal relation | Same carrier, different $\prec$ | Possible |
| Carrier | $U$ itself differs | Cannot occur (control N3) |
| Isomorphism type | The result is not isomorphic to the original | Occurs whenever the relation changes (H1); not true of every rule (control N4) |
| Allowed morphisms | The declared notion of comparison map changes | Cannot occur: D5 is fixed. The order-preserving maps between particular structures may change as a consequence of the relation |
| Class | The result is no longer a finite strict order | Cannot occur, by D4 |

## What the decoder is given

Every recovery claim must name one of these rows.

| Access | Supplied | Not supplied |
| --- | --- | --- |
| A1, unnamed result | $T(S,r)$ up to isomorphism | Element names, $S$, $r$, whether anything changed |
| A2, named result | $T(S,r)$ on the fixed carrier | $S$, $r$, whether anything changed |
| A3, known original | $T(S,r)$ and $S$, named | $r$ |
| A4, known outcome | $T(S,r)$ and $r$, named | $S$ |
| A5, horizon | $O_h(T(S,r))$ for a declared $h$ | Everything outside $\mathord{\downarrow}h$ |
| A6, event log | $T(S,r)$ and a record of $r$ | Control only: the answer is supplied |

Restricting attention to realizations that changed the structure is itself extra information. A claim that uses it must say so. Element names that encode a time of creation, an event number or the token count as A6.

## Proposed bounded target

**Target $P_{13}$.** For $\mathcal S$ and $T$ as in D1 to D4, with named comparison:

1. *Change.* $T(S,(x,y))\neq S$ exactly when $x$ and $y$ are incomparable in $S$.
2. *Recovery.* Given access A2 and the information that the structure changed, the possible tokens are exactly the covering pairs of the result. A pair $x\prec y$ is *covering* when no $z$ satisfies $x\prec z\prec y$. So the token is recoverable for a given result exactly when that result has a single covering pair.

**What would refute it.** Part 1: an admissible incomparable pair that changes nothing, or a comparable one that changes something. Part 2: a structure-changing token that is not a covering pair of its result, or a covering pair that no structure-changing realization produces.

**Motivation independent of the answer.** Inserting a single admissible relation and its forced consequences gives the smallest strict-order extension containing that specified relation while keeping the carrier. Both the identity case and genuine change occur. The rule was not chosen to preserve or erase a trace.

**Alternatives considered.**

| Candidate rule | Disposition |
| --- | --- |
| Insert one relation (D4) | **Proposed** |
| Add a new maximal element above a chosen down-closed set | Not proposed: the carrier changes every time, so the first half of the question is automatic. Kept as control N3 |
| Move to a permitted successor in a transition system | Rejected: the structure never changes, which repeats the RCDS-012 pilot (control N2) |
| General graph rewriting | Rejected here: too broad to freeze a class, a rule and a comparison |

## Examples

The carrier is $\{a,b,c\}$. Only the listed relations hold, and *chain* means $a\prec b\prec c$ with $a\prec c$.

| Example | Original and token | Result | Shows |
| --- | --- | --- | --- |
| E1, identity | $a\prec b$; $r=(a,b)$ | $a\prec b$ | A realized outcome can change nothing |
| E2, change | $a\prec b$; $r=(b,c)$ | Chain | One token can add two relations, here $b\prec c$ and $a\prec c$ |
| E3, outcome collision | $b\prec c$; $r=(a,b)$ | Chain | With E2: same result, different tokens, named or unnamed |
| E4, original collision | $a\prec b$ and $a\prec c$; $r=(b,c)$ | Chain | With E2: same result and same token, originals not isomorphic. A4 does not recover $S$ |
| E5, recovery | No relations; $r=(a,b)$ | $a\prec b$ | One covering pair. Given that the structure changed, both $r$ and $S$ are fixed |
| E6, change not visible | E1 against E5 | $a\prec b$ in both | A2 does not reveal whether the structure changed |
| E7, two steps | No relations; $(a,b)$ then $(b,c)$, or the reverse | Chain | Same endpoint, so the order of the steps is lost |
| E8, horizon | No relations; $r=(a,b)$ | $a\prec b$ | $O_b$ changes, $O_c$ does not |

## Negative controls

| Control | Rule | Why it is a control |
| --- | --- | --- |
| N1, decoration only | $S\mapsto(S,\text{mark }r)$ | The structure is unchanged and $r$ is read from the mark: hidden answer encoding |
| N2, omitted outcome | $(S,w)\mapsto S$ | The result carries nothing about $w$. This is the RCDS-012 situation: every permitted outcome stays possible |
| N3, new element | $U$ gains one element | Change is automatic. A name such as “element 7” would also encode the event order |
| N4, renaming | Exchange $a$ and $b$ in $a\prec b$ | The result differs from the original but is isomorphic to it, so inequality is not a change of type |
| N5, erasure | Every admissible $(S,r)$ goes to the order with no relations | The structure can change while nothing about $r$ survives beyond the carrier. Change does not imply a trace |
| N6, event log | $(S,r)\mapsto(T(S,r),r)$ | Recovery is immediate because the answer is supplied |
| N7, inadmissible | $a\prec b$ with $r=(b,a)$ | Excluded by D3. It is not an identity transformation |

## Hand observations

These are short arguments from D1 to D8, included so that the difficulty of the target can be judged before a source audit. They are *derived from local definitions*, checked by the drafting assistant only, and are not accepted results. They do not replace #295 to #298.

- **H1, change.** If $x\prec y$ already, every pair in $\mathord{\downarrow}x\times\mathord{\uparrow}y$ is already related, so nothing changes. If $x$ and $y$ are incomparable, $(x,y)$ is new. In that case the finite number of related pairs grows, so the result is not isomorphic to $S$.
- **H2, a structure-changing token is a covering pair of the result.** Write $\prec'$ for the new order and suppose $x\prec'z\prec'y$. The pair $(x,z)$ is not new, since that needs $y\preceq z$, against $z\prec'y$. The pair $(z,y)$ is not new, since that needs $z\preceq x$, against $x\prec'z$. So $x\prec z\prec y$ held already, and nothing changed.
- **H3, every covering pair is possible.** Remove one covering pair $(x,y)$ from $\prec'$ and nothing else. The rest is still transitive, because only an element strictly between $x$ and $y$ could force the pair back. In this smaller order $x$ and $y$ are incomparable, and realizing $(x,y)$ returns $\prec'$.
- **H4, consequences.** A finite order is generated by its covering pairs. So a unique covering pair means that the result has exactly one related pair, as in E5. Named recovery of a structure-changing token from the result alone therefore fails for every result with two or more related pairs. Under unnamed comparison, the token is fixed up to isomorphism exactly when the symmetries of the result carry any covering pair to any other. Two separate two-element chains show the difference. If the structure is not known to have changed, every related pair of the result is a possible token.
- **H5, known original.** Under A3, if the result differs from $S$, the token is recoverable. Suppose $(x,y)$ and $(x',y')$ both give the result. Each is a new pair, so $x'\preceq x$ and $y\preceq y'$, and also $x\preceq x'$ and $y'\preceq y$. Hence they are equal. If the result equals $S$, any related pair of $S$ could have been the token.
- **H6, horizon.** For $r$ that changes $S$, $O_h$ changes exactly when $y\preceq h$ in $S$. If $y\preceq h$, then $x$ and $y$ are both in the new $\mathord{\downarrow}h$, and their relation is new. If not, no added pair has its second entry in $\mathord{\downarrow}h$, so nothing in it changes.
- **H7, order of steps.** If two tokens can be realized in one order, they can be realized in the other, with the same result. After both, the result is the smallest strict order containing $\prec$ and both pairs. Every intermediate order inside it leaves each token admissible. Thus for two distinct tokens the named endpoint cannot distinguish their two orders, even when $S$ and the unordered pair of tokens are known, on the domain of histories allowing identity steps. Repeating the same token gives no distinct permutation. Requiring every step to change the order is an additional restriction for which this argument does not suffice: starting with $a\prec b$ and $c$ incomparable to both, realizing $(a,c)$ then $(b,c)$ changes the order twice, whereas realizing $(b,c)$ first forces $a\prec c$ and makes the second step an identity.

## Is the target usable?

| Would disqualify the target | State | Reason |
| --- | --- | --- |
| Ill typed | Not met | Class, token, rule, comparison and access are all specified |
| Circular | Not met | $T$ and $\mathrm{Adm}$ do not mention recovery, covering pairs or traces |
| Hidden encoding | Not met | A1 and A2 supply no token, label or event number |
| Merely an omitted variable | Not met, with a limit | Any recovery question asks about something not supplied. In N2 the result leaves every permitted outcome open. Here the result restricts the tokens to its covering pairs, and that restriction depends on the structure |
| Rewriting of RCDS-012 | Not met | There the outcome leaves the structure unchanged and the target is a property of the omitted item. Here the outcome acts on the structure. N2 is where the two would coincide |
| Trivial | **Open concern** | H1 to H4 settle both parts in a few lines. The answer is not visible by unfolding a definition, but it is elementary and may well be standard |

## Overlap with earlier investigations

No result is imported, and no earlier disposition or review gate changes.

| Record | Shared form | Kept separate |
| --- | --- | --- |
| [RCDS-004](investigations/RCDS-004.md) | Finite partial orders as causal relations | No spacetime, embedding or causality condition is used; review #187 stays open |
| [RCDS-006](investigations/RCDS-006.md) | Recovery fails when two inputs share an observation | RCDS-006 concerns linear maps and kernels. $O_h$ is not linear, and set-theoretic observation is outside that record; review #89 stays open |
| [RCDS-011](rcds-011-preliminary-definitions.md) | A property is identifiable when equal readings force equal values | Its graph views, admissible roots and acyclicity candidate are not used; Revise/defer and review #276 are unchanged |
| [RCDS-012](rcds-012-preliminary-definitions.md) | Equal data with different values refute determination | Its class, baseline and pilot are not used. C0 is unchanged, and its warning about omitted outcomes is applied above |

## Stop criteria

Work stops, with C0 or Revise/defer as a legitimate outcome, if any of these holds:

1. The maintainer does not approve the target.
2. #294 finds no checkable primary source that bears on the frozen class and rule. The three-route limit used for RCDS-012 is suggested as a cap.
3. #294 finds that the target is only an exercise with nothing informative left for #295 to #298. H1 to H7 make this a real possibility.
4. The target can be kept only by changing D1 to D7, supplying the original, the token or a log without counting it, or adding a decoration that stores the answer.
5. A counterexample to H1 to H4 is found. It is recorded, and the target is not repaired silently.
6. The argument needs a physical, temporal or agency premise.

**Unchecked leads for #294.** These come from general knowledge. No source was opened, and no statement is attributed to them: growth of finite causal sets by adding elements; covering relations and one-relation changes in the theory of finite orders; algebraic graph rewriting.

## Decision gate

| Item | State |
| --- | --- |
| Phase 0A work | Instructed by the maintainer, 2026-12-23 |
| Question and D1 to D7 | Proposed; frozen as packet version 1 when this record is merged |
| D8 | Provisional; #297 may refine it in a recorded revision |
| Target $P_{13}$ | **Proposed; maintainer decision pending** |
| #294 | Not started; needs the target decision and a separate instruction |

**Drafting recommendation:** send $P_{13}$ to #294 unchanged, with the triviality concern on record. #294 is where #292 places the check for an identifiable nontrivial target, and it can still stop the programme. The alternatives are to revise the target before any source search, or to record C0 now.

Merging this packet does not approve the target. Approval would allow a source audit only. It would not select a target for reproduction, activate RCDS-013 or accept H1 to H7. A later change to a frozen item needs a dated revision that keeps the old text.

No target is selected for reproduction, no investigation is activated and no proof obligation is created. The seven mathematical reviews (#21, #89, #104, #122, #141, #187, #204), the four methodology reviews (#232, #250, #266, #276), their coordination under #207 and the deferred publication steps (#23, #134) are unchanged.

## Revision and attribution

- 2026-12-23: Packet version 1. The question, boundary and task list come from #292 and #293. The definitions, target, examples, controls, hand observations and recommendation were drafted with AI assistance (Anthropic Claude) at the maintainer's request.
- 2026-12-23: Pre-merge review (OpenAI Codex) clarified D5's token transport, the minimal-extension motivation, and H7's domain of histories including identity steps. The final qualification records why reversal alone cannot establish non-recoverability on histories restricted to genuine changes. The proposed target and decision gate are unchanged.

**Review status:** not independently reviewed. The hand arguments were checked by the drafting and reviewing AI assistants.
