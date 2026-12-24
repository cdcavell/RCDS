# RCDS-013 — Internal realization, structural transformation, and recoverable traces

**Phase 0A definitions and target for audit — 2026-12-23.** Lifecycle: **Planned**. Review: **not independently reviewed**. Parent [#292](https://github.com/cdcavell/RCDS/issues/292); this phase [#293](https://github.com/cdcavell/RCDS/issues/293). Packet version 2. The maintainer instructed this phase on 2026-12-23. This is a planning record, not an authoritative investigation record or a mathematical finding.

**Current checkpoint:** the maintainer chose to revise the first target before any source search. The [revised target](#revised-bounded-target) asks when distinct realization histories share the same endpoints and which structural information tells them apart. The maintainer [approved it for the source audit](#decision-gate) in #294 on 2026-12-23. That is not a selection for reproduction or an activation. Draft arguments for it are recorded, and so is the concern that it may still be elementary. [Phase 0B](#phase-0b-source-audit-and-target-recommendation-issue-294) (#294, dated 2026-12-23) reports that audit: a checked source, Bouc (2013), covers the exact class, parts 1 to 4 of the revised target were not found in the passages checked, and a bounded part of Bouc's paper is recommended as the single reproduction target. The maintainer first had Dean and Keller (1968) and Avann (1972) read; the revised target was not found there either. The maintainer then chose [Revise/defer](#maintainer-decision-revisedefer-issue-294): no target is selected and nothing is activated. [Phase 0C](#phase-0c-outcome-induced-structural-change-issue-295) (#295, dated 2026-12-23) then works out, for planning only, when a realized outcome changes the structure; the target and activation that #295 depends on are still missing. [Phase 0D](#phase-0d-recovery-of-the-original-the-outcome-and-their-traces-issue-296) (#296, dated 2026-12-23) asks, on the same planning-only basis, what the result alone recovers about the original, the outcome and their traces. [Phase 0E](#phase-0e-access-to-surviving-traces-from-an-observational-horizon-issue-297) (#297, dated 2026-12-23) asks, again for planning only, which of those traces can be read from a marked element instead of the full result. [Phase 0F](#phase-0f-reconstructing-event-order-and-path-issue-298) (#298, dated 2026-12-23) asks, again for planning only, whether the order and path of several steps can be recovered. [Phase 0G](#phase-0g-bounded-c-specimen-and-synthesis-issue-299) (#299, dated 2026-12-23) adds a bounded C# specimen that compares these statements with direct enumeration on small carriers, on the maintainer's choice of a specimen without activation. [Phase 0H](#phase-0h-final-rectification-of-the-site-preprint-and-laboratory-issue-300) (#300, dated 2026-12-23) records how the site, preprint and laboratory state this outcome. The sections before Phase 0B are the Phase 0A record as merged.

**Independent review route.** Independent literature and methodology review of Phases 0A–0H is open under [#315](https://github.com/cdcavell/RCDS/issues/315), coordinated under [#207](https://github.com/cdcavell/RCDS/issues/207). RCDS-013 remains Planned under Revise/defer and awaits independent assessment. The issue pins the planning evidence and public presentation and gives the scope and submission instructions. Prepared with AI assistance (OpenAI Codex) at the maintainer's request.

## Question and limits

**Frozen question.** Under a specified internally admissible realization rule, when does a realized outcome change the causal structure, and what information about its cause or history is invariant, lost or recoverable from the resulting structure or a declared observational horizon?

The question comes from #293. It combines the maintainer's nine motivating formulations, whose individual wording is not reproduced in #292 or #293. This packet therefore works from the six themes that #292 lists and gives each one a typed test.

| Theme in #292 | Typed form in this record | Where it is examined |
| --- | --- | --- |
| Structural change | Is $T(S,r)$ equal to $S$, isomorphic to $S$, or neither? | H1; [#295](https://github.com/cdcavell/RCDS/issues/295) |
| Outcome identifiability | Does the result fix the token $r$? | H2 to H5; [#296](https://github.com/cdcavell/RCDS/issues/296) |
| Invariants | Which declared properties do $S$ and $T(S,r)$ share? | #295 and #296 |
| History and order | Does the result, with declared further information, fix the sequence of tokens? | Target $Q_{13}$; [#298](https://github.com/cdcavell/RCDS/issues/298) |
| Observational access | Does $O_h$ of the result differ from $O_h$ of the original? | [#297](https://github.com/cdcavell/RCDS/issues/297) |
| Surviving traces | Is a quantity constant on each set of realizations with the same result? | #296 and #297 |

**Not assumed.** A realized outcome need not change the structure, leave a trace or induce time. An answer is relative to the declared class, rule and access. Nothing here is about consciousness, quantum collapse, physical spacetime or agency. *Realization*, *outcome* and *trace* are names for the typed objects below, not physical primitives.

**Evidence boundary.** The baseline is commit [5d8ee48](https://github.com/cdcavell/RCDS/tree/5d8ee482a8680d5fc5a028712a0c468498ceaaeb). No literature was searched or opened, no bibliography entry was added and no computation was recorded; one throwaway [drafting check](#draft-arguments) is disclosed. The arguments are local, elementary and derived from the definitions stated here. No novelty is claimed.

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

Every single-step recovery claim must name one of these rows. History recovery uses the B1 to B4 ladder below.

| Access | Supplied | Not supplied |
| --- | --- | --- |
| A1, unnamed result | $T(S,r)$ up to isomorphism | Element names, $S$, $r$, whether anything changed |
| A2, named result | $T(S,r)$ on the fixed carrier | $S$, $r$, whether anything changed |
| A3, known original | $T(S,r)$ and $S$, named | $r$ |
| A4, known outcome | $T(S,r)$ and $r$, named | $S$ |
| A5, horizon | $O_h(T(S,r))$ for a declared $h$ | Everything outside $\mathord{\downarrow}h$ |
| A6, event log | $T(S,r)$ and a record of $r$ | Control only: the answer is supplied |

Restricting attention to realizations that changed the structure is itself extra information. A claim that uses it must say so. Element names that encode a time of creation, an event number or the token count as A6.

## Revised bounded target

**Maintainer instruction, 2026-12-23.** The maintainer reviewed the first target $P_{13}$ (packet version 1), judged it sound but too elementary, and chose to revise it before any source search. The finite strict-order model is kept. The question to investigate is, in the maintainer's words: “Under what conditions can distinct admissible realization histories produce indistinguishable final structures, and what minimal structural information is sufficient to distinguish them?” The revision must be tested for hidden answer encoding, omitted information and trivial recovery. $P_{13}$ is [kept below as superseded](#first-proposed-target-superseded).

**Place in the frozen question.** The revised target addresses the history part of the frozen question only. When a single outcome changes the structure is covered by H1, and access through a horizon stays with #297. The question was posed by the maintainer before any answer was worked out, and the [motivation for the insertion rule](#first-proposed-target-superseded) is unchanged.

**D9, genuine history.** A *genuine history* from $S$ to $R$ is a finite sequence of tokens $r_1,\ldots,r_n$, with $n\ge0$, each admissible when it is realized and each changing the structure, that turns $S$ into $R$. Its *stages* are $S=S_0,S_1,\ldots,S_n=R$. The empty history is allowed and has $S=R$. Identity steps are excluded. Otherwise any related pair could be repeated at will without altering the endpoints, and even knowing that all distinct stages are retained would not in general determine the history.

**D10, structural information.** The decoder knows $S$ and $R$, both named, and that the history is genuine. It may also receive items from this fixed ladder and nothing else.

| Access | Supplied in addition | Not supplied |
| --- | --- | --- |
| B1, endpoints | Nothing | Tokens, number of steps, stages |
| B2, count | The number of steps $n$ | Tokens, stages |
| B3, retained stages | A set of stages containing $S$ and $R$, without positions in the sequence and without saying whether any are missing | Tokens, $n$, positions |
| B4, stages and count | The set in B3 and $n$ | Tokens, positions |

A token list, a position number or a time stamp is an event log (A6) and is excluded from the ladder.

**Notation.** A related pair $x\prec y$ is *covering* when no $z$ satisfies $x\prec z\prec y$. For orders $S\subseteq R$ on one carrier, meaning that every pair related in $S$ is related in $R$, the *new pairs* $D(S,R)$ are those related in $R$ and not in $S$. The *essential pairs* $K(S,R)$ are the covering pairs of $R$ that are new. The new pairs are *nested* when, for any two of them, one $(u,v)$ and the other $(u',v')$ satisfy $u'\preceq u$ and $v\preceq v'$ in $S$, in one direction or the other.

**Target $Q_{13}$.** For genuine histories from $S$ to $R$, with named comparison:

1. *Endpoints.* The history is determined under B1 exactly when $R$ has at most one new pair.
2. *Count.* It is determined under B2 exactly when $n\le1$, or $n=\lvert D(S,R)\rvert$ and the new pairs are nested.
3. *Retained stages.* It is determined under B3 exactly when consecutive retained stages differ by exactly one pair.
4. *Stages and count.* It is determined under B4 exactly when every stage is retained, or every step adds exactly one pair and the new pairs between consecutive retained stages are nested.

“Determined” means that no other genuine history agrees with everything supplied. Retained stages are ordered by inclusion, so “consecutive” is meaningful without positions.

**What would refute it.** Two genuine histories that agree on the supplied item where a part says there is only one, or a single history where a part says there are several.

**What “minimal” means here.** Any information that fixes the history already carries the history once $S$ and $R$ are known. RCDS-012 found this for its own extra data, so asking for the least sufficient datum with no restriction only returns the answer. $Q_{13}$ therefore asks which items of the declared ladder suffice, and which retained stages can be dropped. It claims no minimality outside that ladder.

### Worked histories

The carrier is $\{a,b,c\}$, and *chain* means $a\prec b\prec c$ with $a\prec c$.

| Example | Endpoints | Genuine histories | Shows |
| --- | --- | --- | --- |
| F1, order lost | No relations to $a\prec c$, $b\prec c$ | $(a,c),(b,c)$ and the reverse | Two histories of equal length: neither endpoints nor count suffice |
| F2, length lost | $a\prec b$ to the chain | $(b,c)$ alone; or $(a,c),(b,c)$ | Endpoints do not fix even the number of steps |
| F3, count suffices | As F2, with $n=2$ | Only $(a,c),(b,c)$ | The order of two steps is recovered from structure and a count. The new pairs are nested |
| F4, count fails | No relations to the chain, with $n=2$ or $n=3$ | Two for $n=2$, four for $n=3$ | A count is not enough when two pairs are essential |
| F5, stages without a completeness claim | F2, one step $(b,c)$, both stages retained | Still two | All stages are present, but B3 does not say so. Adding the count fixes it |
| F6, unnamed comparison | F1 | One, up to exchanging $a$ and $b$ | Named and unnamed answers differ. Outside $Q_{13}$ |

### Draft arguments

These are *derived from local definitions*, provisional, and not independently reviewed. They use H2 and H5 below.

- **J1, essential pairs.** A covering pair of $R$ that is not in $S$ can only enter as a token, because a generated pair has an element strictly between its ends or is a token itself. So every history contains all of $K$. Conversely, $S$ and $K$ generate $R$. Any arrangement of $K$ alone is a genuine history, since no essential pair is implied by other pairs of $R$. By H2 the last token of a genuine history is essential.
- **J2, part 1.** With at most one new pair there is one history. With two or more, either $\lvert K\rvert\ge2$ and two arrangements of $K$ differ, or $K=\{k\}$ and both “$k$” and “$p$, then $k$” are genuine for any other new pair $p$.
- **J3, possible lengths.** Every length from $\lvert K\rvert$ to $\lvert D\rvert$ occurs, and no other. The bounds follow from J1 and from each step adding at least one pair. Induct on $\lvert D\rvert$, with the empty history as the base case. For nonempty $D$, choose any $k\in K$, and let $C_0$ be generated by $S$ and $K\setminus\{k\}$. These generators are covers of $R$, so each remains a cover of $C_0$; J1 implies no other new cover of $C_0$ is possible. Thus $K(S,C_0)=K\setminus\{k\}$. Every order between $C_0$ and $R\setminus\{k\}$ becomes $R$ when $k$ is realized. A chain of single-pair additions from $C_0$ to $R\setminus\{k\}$ exists: in the reverse direction, any strictly larger intermediate order has a covering pair outside $C_0$ (otherwise its covers would generate an order contained in $C_0$), which can be removed by H3. By induction the histories to $C_0$ have all lengths from $\lvert K\rvert-1$ to $\lvert D(S,C_0)\rvert$. Extending a longest such history along this chain supplies all further lengths through $\lvert D\rvert-1$. Appending $k$ gives all required lengths, each with last token $k$. Hence with $\lvert K\rvert\ge2$ every possible length has at least two histories.
- **J4, part 2.** Length 0 is clear and length 1 is H5. By J3 only $K=\{k\}$ remains for $n\ge2$. If $n<\lvert D\rvert$, take orders $C\subset C'$ inside $R\setminus\{k\}$ with $n-1$ and $n$ new pairs. A history of length $n-1$ reaches $C$. If $C'$ has one essential pair, another of length $n-1$ reaches $C'$ (J3). If it has several, removing two different ones gives two orders with $n-1$ new pairs. Either way, adding $k$ gives two histories. If $n=\lvert D\rvert$, every step adds one pair. Then $D\subseteq\mathord{\downarrow}x\times\mathord{\uparrow}y$ for $k=(x,y)$, no two new pairs compose, and a set of new pairs gives an order exactly when it contains, with each $(u,v)$, every new $(u',v')$ with $u'\preceq u$ and $v\preceq v'$. So the histories are the arrangements that respect this relation, and there is one exactly when the new pairs are nested. Nested new pairs have only one essential pair, so the criterion need not mention $K$.
- **J5, part 3.** Without a count the gaps between retained stages are independent, so J2 applies to each gap.
- **J6, part 4.** The gap lengths must add to $n$, each within the range of J3. If one gap could be longer and a distinct gap shorter, transferring one step gives a second history by J3. If uniqueness holds, either all gaps have their greatest length, all have their least length, or a single gap is strictly inside its range while every other gap has a fixed length. In the first case J4 gives the nested criterion for each gap. In the second, J1 forces one essential pair and one step in each nonempty gap for uniqueness, so every stage is retained. In the third, the interior length is at least two and less than its greatest length; J4 rules out uniqueness there. Conversely, when every stage is retained the count requires one step across each gap, with unique tokens by H5. When all steps add one pair and each gap has nested new pairs, the count forces every gap to have its greatest length and J4 gives its unique history. If $S=R$, the unique empty history satisfies the criterion vacuously.

**Consequences.** If some step of a history adds more than one pair, no set of its stages determines it under B3. A history that is determined under B3 stops being determined if any intermediate stage is dropped. Under B4 stages can be dropped only when every step adds a single pair and the new pairs in each remaining gap are nested.

**Drafting check, not evidence.** The drafting assistant ran a throwaway C# enumeration to look for errors. It covered every pair $S\subseteq R$ on up to five named elements for J3 and parts 1 and 2 (301,831 pairs at five elements), and every genuine history with every set of retained stages on up to four elements for parts 3 and 4. It found no counterexample. The code is not in the repository, is not a research artifact and proves nothing for larger carriers. A recorded computation belongs to [#299](https://github.com/cdcavell/RCDS/issues/299), after activation.

### Test against the RCDS-012 concerns

| Concern | Finding |
| --- | --- |
| Hidden answer encoding | No token, position or time stamp is supplied. Retained stages do carry order, but only because genuine steps enlarge the relation, so inclusion orders them. This is stated as part of B3, not presented as emergent time. With every stage and the count supplied, recovery reduces to H5 one step at a time, and that case is the control end of the ladder |
| Omitted information | The history is always omitted, as in any recovery question. Unlike the RCDS-012 pilot, the answer is not “undetermined whenever alternatives exist”. It depends on the new pairs, and a count alone can settle it (F3) or fail (F4) |
| Trivial recovery | Recovery is neither always possible nor never possible under B1 to B4, and each part has an exact boundary |
| Too elementary | **Reduced, not removed.** $Q_{13}$ needs an inductive argument and has no one-line answer, but J1 to J6 still look like a complete elementary proof. A source may already contain it |

**What stays open.** Unnamed comparison (F6), an unknown starting structure, and access through a horizon are not covered by $Q_{13}$, and no argument is offered for them. Each would need a recorded extension.

## First proposed target, superseded

*Superseded 2026-12-23 by $Q_{13}$, on the maintainer's instruction. The text is kept as history. H1 to H7 below remain in use as supporting observations.*

**Target $P_{13}$.** For $\mathcal S$ and $T$ as in D1 to D4, with named comparison:

1. *Change.* $T(S,(x,y))\neq S$ exactly when $x$ and $y$ are incomparable in $S$.
2. *Recovery.* Given access A2 and the information that the structure changed, the possible tokens are exactly the covering pairs of the result. A pair $x\prec y$ is *covering* when no $z$ satisfies $x\prec z\prec y$. So the token is recoverable for a given result exactly when that result has a single covering pair.

**What would refute it.** Part 1: an admissible incomparable pair that changes nothing, or a comparable one that changes something. Part 2: a structure-changing token that is not a covering pair of its result, or a covering pair that no structure-changing realization produces.

**Motivation independent of the answer.** Inserting a single admissible relation and its forced consequences gives the smallest strict-order extension containing that specified relation while keeping the carrier. Both the identity case and genuine change occur. The rule was not chosen to preserve or erase a trace.

**Alternatives considered.**

| Candidate rule | Disposition |
| --- | --- |
| Insert one relation (D4) | **Kept** as the rule for both targets |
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

These are short arguments from D1 to D8. They settle the superseded target $P_{13}$ and support $Q_{13}$. They are *derived from local definitions*, checked by the drafting and reviewing AI assistants, and are not accepted results. They do not replace #295 to #298.

- **H1, change.** If $x\prec y$ already, every pair in $\mathord{\downarrow}x\times\mathord{\uparrow}y$ is already related, so nothing changes. If $x$ and $y$ are incomparable, $(x,y)$ is new. In that case the finite number of related pairs grows, so the result is not isomorphic to $S$.
- **H2, a structure-changing token is a covering pair of the result.** Write $\prec'$ for the new order and suppose $x\prec'z\prec'y$. The pair $(x,z)$ is not new, since that needs $y\preceq z$, against $z\prec'y$. The pair $(z,y)$ is not new, since that needs $z\preceq x$, against $x\prec'z$. So $x\prec z\prec y$ held already, and nothing changed.
- **H3, every covering pair is possible.** Remove one covering pair $(x,y)$ from $\prec'$ and nothing else. The rest is still transitive, because only an element strictly between $x$ and $y$ could force the pair back. In this smaller order $x$ and $y$ are incomparable, and realizing $(x,y)$ returns $\prec'$.
- **H4, consequences.** A finite order is generated by its covering pairs. So a unique covering pair means that the result has exactly one related pair, as in E5. Named recovery of a structure-changing token from the result alone therefore fails for every result with two or more related pairs. Under unnamed comparison, the token is fixed up to isomorphism exactly when the symmetries of the result carry any covering pair to any other. Two separate two-element chains show the difference. If the structure is not known to have changed, every related pair of the result is a possible token.
- **H5, known original.** Under A3, if the result differs from $S$, the token is recoverable. Suppose $(x,y)$ and $(x',y')$ both give the result. Each is a new pair, so $x'\preceq x$ and $y\preceq y'$, and also $x\preceq x'$ and $y'\preceq y$. Hence they are equal. If the result equals $S$, any related pair of $S$ could have been the token.
- **H6, horizon.** For $r$ that changes $S$, $O_h$ changes exactly when $y\preceq h$ in $S$. If $y\preceq h$, then $x$ and $y$ are both in the new $\mathord{\downarrow}h$, and their relation is new. If not, no added pair has its second entry in $\mathord{\downarrow}h$, so nothing in it changes.
- **H7, order of steps.** If two tokens can be realized in one order, they can be realized in the other, with the same result. After both, the result is the smallest strict order containing $\prec$ and both pairs. Every intermediate order inside it leaves each token admissible. Thus for two distinct tokens the named endpoint cannot distinguish their two orders, even when $S$ and the unordered pair of tokens are known, on the domain of histories allowing identity steps. Repeating the same token gives no distinct permutation. Requiring every step to change the order is an additional restriction for which this argument does not suffice: starting with $a\prec b$ and $c$ incomparable to both, realizing $(a,c)$ then $(b,c)$ changes the order twice, whereas realizing $(b,c)$ first forces $a\prec c$ and makes the second step an identity.

## Is the target usable?

This check covers $Q_{13}$. The three RCDS-012 concerns are examined [above](#test-against-the-rcds-012-concerns).

| Would disqualify the target | State | Reason |
| --- | --- | --- |
| Ill typed | Not met | Class, rule, histories, comparison and the access ladder are all specified |
| Circular | Not met | $T$, $\mathrm{Adm}$ and genuine histories are defined without mentioning recovery, covering pairs or traces |
| Hidden encoding | Not met | B1 to B4 supply no token, position or time stamp; the order carried by inclusion of stages is declared |
| Merely an omitted variable | Not met, with a limit | Any recovery question asks about something not supplied. In N2 the result leaves every permitted outcome open. Here the endpoints restrict the histories, and what further information is needed depends on the new pairs |
| Rewriting of RCDS-012 | Not met | There the outcome leaves the structure unchanged and the target is a property of the omitted item. Here the outcome acts on the structure. N2 is where the two would coincide |
| Trivial | **Open concern, reduced** | $P_{13}$ was settled in a few lines. $Q_{13}$ needs J1 to J6, including an induction, but is still elementary finite combinatorics and may be standard |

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
3. #294 finds that the target is only an exercise with nothing informative left for #295 to #298. H1 to H7 and J1 to J6 make this a real possibility.
4. The target can be kept only by changing D1 to D7, D9 or D10, supplying a token, a position or a log without counting it, or adding a decoration that stores the answer.
5. A counterexample to H1 to H5 or J1 to J6 is found. It is recorded, and the target is not repaired silently.
6. The argument needs a physical, temporal or agency premise.

**Unchecked leads for #294.** These come from general knowledge. No source was opened, and no statement is attributed to them: growth of finite causal sets by adding elements; covering relations and one-relation changes in the theory of finite orders; chains in the set of all partial orders on a fixed finite set, ordered by inclusion; algebraic graph rewriting.

## Decision gate

| Item | State |
| --- | --- |
| Phase 0A work | Instructed by the maintainer, 2026-12-23 |
| Question and D1 to D7, D9 and D10 | Proposed; frozen as packet version 2 when this record is merged |
| D8 | Provisional; #297 may refine it in a recorded revision |
| First target $P_{13}$ | **Not approved.** The maintainer chose “Revise the target first”, 2026-12-23; superseded |
| Revised target $Q_{13}$ | **Approved for the #294 source audit** by the maintainer, 2026-12-23, with the concern about its elementary character on record |
| #294 | Not started; needs a separate instruction |

**Maintainer decision, 2026-12-23.** Asked whether the revised history target should go to the #294 audit, the maintainer chose “Approve it for the #294 audit” over extending it to unnamed structures and over C0.

**Drafting recommendation, as made before that decision:** send $Q_{13}$ to #294, with the remaining concern on record. The audit should ask first whether parts 1 to 4 are already known. The maintainer rated C0 premature on 2026-12-23 and would consider it only if a carefully bounded revision also fails. The alternatives are a further revision, for example to unnamed comparison, or C0.

The approval allows a source audit only. It does not select a target for reproduction, activate RCDS-013 or accept H1 to H7 or J1 to J6. #294 can still stop the programme. A later change to a frozen item needs a dated revision that keeps the old text.

No target is selected for reproduction, no investigation is activated and no proof obligation is created. The seven mathematical reviews (#21, #89, #104, #122, #141, #187, #204), the four methodology reviews (#232, #250, #266, #276), their coordination under #207 and the deferred publication steps (#23, #134) are unchanged.

## Phase 0B: source audit and target recommendation (issue #294)

**Date:** 2026-12-23. **Planning only; not independently reviewed.** The maintainer instructed Phase 0B on 2026-12-23, after [PR #303](https://github.com/cdcavell/RCDS/pull/303) merged. The Phase 0A text above is pinned at [bd80e2b](https://github.com/cdcavell/RCDS/blob/bd80e2b/docs/rcds-013-preliminary-definitions.md) and kept as history. This supplement adds to it and changes no frozen item.

**Result in brief.**

- The maintainer then chose to have Dean and Keller (1968) read before choosing a target. Its §1 has the insertion formula and the single-pair covers, but not $Q_{13}$; see the [follow-up](#follow-up-on-dean-and-keller).
- The maintainer then supplied Avann (1972), which was read in full. Its Theorem 1, together with the single-pair cover characterization, supplies the framework for L1 and implies the Boolean-interval conclusion of Bouc's Theorem 4.1(2) under its stated hypothesis. $Q_{13}$ was not found; see the [follow-up](#follow-up-on-avann).
- One checked source, Bouc (2013), studies exactly the frozen class: all partial orders on a fixed finite set, compared by inclusion. It proves the single-pair facts that Phase 0A derived by hand (H3, and H2 for steps that add one pair).
- Parts 1 to 4 of $Q_{13}$ were **not found** in the passages checked. That is a statement about the sources consulted, not a claim of novelty.
- $Q_{13}$ therefore cannot be a *reproduction* target: no checked source states it. A bounded part of Bouc's paper can.
- **Recommendation:** the target [$B_{13}$](#recommended-target) below, with $Q_{13}$ kept as a separate local proposal. The maintainer has since chosen [Revise/defer](#maintainer-decision-revisedefer-issue-294). Nothing is selected or activated here.

### Source register

The three-route cap suggested in the [stop criteria](#stop-criteria) was adopted, with one version each. It is spent. **S** marks what a source states; **L** marks local reasoning in this record.

| Route and version | Checked passages | Limits |
| --- | --- | --- |
| A, the frozen class: Bouc, “The poset of posets” [@bouc2013posetofposets], [arXiv:1311.2219v1](https://arxiv.org/abs/1311.2219v1) | §2, pp. 1–2; Notation 3.1 to 3.3, p. 3; Lemma 3.4 with proof, pp. 4–5; Definition 3.7 and Proposition 3.8, p. 5; Theorem 4.1 with proof, pp. 5–6; Corollary 4.2, p. 6 | Preprint. No published version was found in one web search and one Crossref query. Homotopy statements were read, not checked. §5 (upper intervals) was not audited |
| B, histories with the same endpoint: Rideout and Sorkin [@rideout2000growth], [arXiv:gr-qc/9904062v3](https://arxiv.org/abs/gr-qc/9904062v3) | §1.1, pp. 3–5, with footnotes 2 and 4; “The condition of discrete general covariance”, pp. 9–10 | Not compared with the Physical Review D printing. The probability results were not audited |
| C, adding or removing one item at a time: Ardila and Maneva [@ardila2009pruning], [arXiv:0706.3750v4](https://arxiv.org/abs/0706.3750v4) | §2.1, axioms (N1) to (N3) and extreme points, p. 3; §2.2, pp. 3–5; Theorem 2.2, p. 4; §2.4 and Proposition 2.5, p. 6 | Not compared with the Discrete Mathematics printing. Theorem 2.2 and Proposition 2.5 are quoted there from other works, which were not opened. The paper's own main theorem was not audited |

All three were read on 2026-12-23 as text extracted from the arXiv files; pages 4 and 5 of route A were also read as page images, because the extraction drops the bar that marks a transitive closure.

**Not accessible or not opened.** These are leads. Nothing is attributed to them.

| Lead | State |
| --- | --- |
| R. A. Dean and G. Keller, “Natural Partial Orders”, Canadian Journal of Mathematics 20 (1968), 535–554, DOI 10.4153/CJM-1968-055-7 | Not opened during the three-route audit. **Since read in part** on the maintainer's instruction; see the [follow-up](#follow-up-on-dean-and-keller) |
| P. H. Edelman and R. E. Jamison, “The theory of convex geometries”, Geometriae Dedicata 19 (1985), 247–270, DOI 10.1007/BF00149365 | Only the publisher's landing page was seen. Ardila and Maneva cite it as a principal treatment |
| Algebraic graph rewriting | Not searched. Phase 0A had [rejected that rule](#first-proposed-target-superseded) as too broad to freeze |

#### Follow-up on Dean and Keller

**Maintainer decision, 2026-12-23.** Asked to choose among $B_{13}$, reading Dean and Keller first, and C0, the maintainer chose “Read Dean and Keller first”. The disposition at that point was therefore **Revise/defer**: no target until the paper had been checked. This is a fourth source, beyond the three-route cap, on the maintainer's instruction.

**What was read.** Dean and Keller [@dean1968natural], [publisher PDF](https://doi.org/10.4153/CJM-1968-055-7), as page images in a browser on 2026-12-23: §1 in full, pp. 535–540. §§2 to 4 (matrix groups, “normal” orders and their number) were seen only through the paper's introduction and a tool-generated list of its statements, not read.

**Setting.** A partial order $P$ of the ordinals below $n$ is *natural* when $x\mathrel{P}y$ implies $x\le y$. These orders are compared by inclusion. The introduction notes, from Szpilrajn's theorem, that every partial order of a finite set is isomorphic to a natural one.

| Source result (S) | Relation to RCDS-013 | What it does not establish |
| --- | --- | --- |
| Lemma 1.2, p. 536 (proof p. 537): adding $(x,y)$ to $P$ relates $u\ne v$ exactly when $P$ did, or when $u\mathrel{P}x$ and $y\mathrel{P}v$ | This is D4's formula for a new pair, stated as a lemma in 1968 | Which pair was added |
| Lemma 1.3, p. 537: one order covers another exactly when they differ by one pair | The covering half of Bouc's Lemma 3.4(2). The printed statement has the difference as $P-Q$; its proof uses $Q-P$, which is the reading adopted here | That the pair is a covering pair of the larger order, which is Bouc's addition |
| Lemma 1.4 and the construction after it, pp. 537–538 | When adding a pair gives a cover, and how to find one. Compare Bouc's Lemma 3.4(3) | Anything about sequences |
| Theorem 1.2, p. 538: the lattice is lower semimodular | Consistent with L1 | L1 itself; convex geometries are not mentioned in §1 |

**Transfer to arbitrary fixed carriers (L).** For finite orders $S\subseteq R$, relabel the carrier by one linear extension of $R$. Every order between $S$ and $R$ is then natural, so these results apply to each interval that $Q_{13}$ considers. This is a single common relabeling of the interval and preserves named comparisons; it does not quotient histories by isomorphism or supply the decoder with additional information.

**Finding.** §1 contains no sequence of additions as an object, no step count, no retained stages, no recovery question and no counterpart of Theorem 4.1(2). **Parts 1 to 4 of $Q_{13}$ were not found there either.** The paper does show that the insertion formula and the single-pair covers were in print by 1968, so they should be credited to Dean and Keller as well as to Bouc.

**Effect on the recommendation.** $B_{13}$ is still recommended. Dean and Keller are earlier and were published in a journal, but their §1 lacks the condition in Theorem 4.1(2), which is the most informative part for histories. If $B_{13}$ is selected, their Lemmas 1.2 to 1.4 should be cited beside Bouc's Lemma 3.4.

**New lead, since read.** This reading located S. P. Avann's “The lattice of natural partial orders” (1972), whose publisher page offers only a subscription preview. The maintainer then supplied a library scan; see the next follow-up.

#### Follow-up on Avann

**Maintainer input, 2026-12-23.** Asked again to choose a target, the maintainer instead located and supplied the volume from the Göttingen digitization center. The disposition therefore stayed **Revise/defer** while it was read. This is a fifth source, on the maintainer's initiative.

**What was read.** Avann [@avann1972lattice], [Göttingen scan of the volume](http://resolver.sub.uni-goettingen.de/purl?PPN356261603_0008), as page images on 2026-12-23: the complete paper, pp. 95–102. The scan is not copied into this repository, because the library's terms do not allow redistribution.

**Setting.** The natural partial orders of $\{0,\ldots,n\}$ ordered by inclusion, that is, Dean and Keller's lattice with the index shifted by one. A finite lattice is *lower locally distributive* when, for every element $a$ with $d$ the meet of all elements that $a$ covers, the interval from $d$ to $a$ is a Boolean algebra generated by those elements (p. 95).

| Source result (S) | Relation to RCDS-013 | What it does not establish |
| --- | --- | --- |
| Theorem 1, p. 96: the lattice is lower locally distributive, meet is intersection, and the rank of an order counts its strict pairs | With the single-pair cover characterization and the two deductions below, this gives the framework for L1 and the order-theoretic content of Bouc's Theorem 4.1(2) | Anything about steps that add several pairs |
| Proof of Theorem 1, p. 96, and the definition of dual rank, p. 98: all maximal chains between two orders have the same length | One-pair-at-a-time histories from $S$ to $R$ all have $\lvert D\rvert$ steps. This is the upper end of J3 and the last step of L2 | The lengths of other genuine histories, or how many histories there are |
| Theorems 2 to 7, pp. 96–102: numbers of irreducible elements, and of orders by length, dual rank and rank | These count orders, not histories. Not used | Not needed here. Proof details for several of them are omitted in the source |

**Deductions (L).** Both use the [transfer to arbitrary fixed carriers](#follow-up-on-dean-and-keller) and are not independently reviewed.

1. *Theorem 4.1(2).* In reflexive form, the orders that $R$ covers are $R$ with one covering pair removed, so their meet is $\Phi(R)$ (for $R=\Delta$ the interval is the singleton). If $R$ has $k$ covering pairs, Theorem 1 makes the interval from $\Phi(R)$ to $R$ a Boolean algebra with $2^k$ elements. Only $2^k$ sets of pairs lie between them, so every one of those sets is an order. This holds in particular for the sets that contain $S$, whenever $\Phi(R)\subseteq S$. The hypothesis is a restriction on the chosen endpoints, not a consequence of lower local distributivity.
2. *L1.* An interval of a lower locally distributive lattice has the same property, because the elements that $a$ covers inside the interval are some of those it covers in the whole lattice; they belong to the Boolean interval below $a$, and the subinterval from their meet to $a$ is also Boolean. Ardila and Maneva (p. 6, quoting another work) identify these lattices as meet-distributive and as lattices of closed sets of convex geometries. This establishes the abstract lattice framework. For the particular representation of L1, with ground set $D(S,R)$, intersection is the meet and the upper endpoint is the full ground set. Each covering step has exactly one new pair by Dean and Keller's Lemma 1.3, so every proper intermediate order can be enlarged by one pair toward $R$. These facts give (N1)–(N3) on that specified ground set, as the direct argument in L1 also shows.

**A wording point in the source.** The proof of Theorem 1 says that the covers of an order $A$ arise by adding a pair $(r,s)$ with $r$ minimal and $s$ maximal in $A$. Read literally this is too narrow: with $0\prec1$ and $0\prec2$, adding $(1,2)$ gives a cover although $1$ is not minimal. Dean and Keller's Lemma 1.4 has the correct relative condition. The fact that the theorem needs, that each cover adds one pair, is unaffected. Theorem 1 also rests on Theorem 5.5 of an earlier paper by Avann, attributed there to Dilworth, which was not opened.

**Finding.** The paper has no genuine histories in the sense of D9, no tokens, no retained stages, no recovery question and no nested criterion. **Parts 1 to 4 of $Q_{13}$ were not found in Avann either.** It does show that the framework behind them, including L1, was available by 1972. L1 should be credited to Avann's Theorem 1 and not presented as a local observation with no source. L2's equivalence with the number of genuine histories was not found.

**Effect on the recommendation.** $B_{13}$ is still recommended, for a narrower reason than before. The Boolean-interval conclusion under the hypothesis of Theorem 4.1(2) follows from Avann and the covering-pair characterization in a few lines. Bouc remains the best text to *reproduce*: it states the implication directly for arbitrary fixed finite carriers, with complete proofs, while Avann's route depends on an unread theorem. If $B_{13}$ is selected, Dean and Keller's Lemmas 1.2 to 1.4 and Avann's Theorem 1 should be cited beside it. The concern that the target is elementary, and now long established, is stronger.

**Search record.** Queries combined: Edelman, Jamison, convex geometry and transitive closure; Dean, Keller and orders ordered by inclusion; sequences of added relations and maximal chains; Bouc and publication details; covering pairs with convex geometry or antimatroid; convex shelling and greedoids. The causal-set route was opened from the Phase 0A lead, without a query. Search summaries were used to find sources, not as evidence. Two further arXiv files were skimmed and rejected as not bearing on the target: 2405.12660 (bouquets of convex geometries) and 2511.11785v2 (linear extensions as convex sets of a graph).

### Notation crosswalk

Bouc's orders are reflexive and D1's are strict; adding or removing the diagonal $\Delta$ translates between them and changes no pair of distinct elements. Bouc writes $R\subseteq S$ for the smaller and larger order. **This record uses the letters the other way round:** $S$ is the start and $R$ the result. Everything below is in this record's letters.

| This record | Bouc |
| --- | --- |
| Covering pair of $R$ | *Adjacent* pair, Notation 3.1 |
| Orders between $S$ and $R$ | Closed interval $[S,R]_\Omega$, §3.2 |
| Non-covering pairs of $R$, with $\Delta$ | *Frattini subrelation* $\Phi(R)$, Definition 3.7 and Proposition 3.8 |
| Realization $T(S,(x,y))$ | Transitive closure of $S\sqcup\{(x,y)\}$, computed in the proof of Lemma 3.4(3) for a pair unrelated in $S$ |
| New pairs $D(S,R)$ | The difference of the two orders |
| Token, genuine history, step count, access B1 to B4 | **No counterpart** |

### Claim crosswalk

| Source result | Assumptions | Relation to RCDS-013 | What it does not establish |
| --- | --- | --- | --- |
| Bouc, Lemma 3.4(1), p. 4 (S) | Finite set; one adjacent pair removed | Same statement as the first half of H3 | Which token was realized |
| Bouc, Lemma 3.4(2), p. 4 (S) | No order lies strictly between the two | The orders differ by one pair, which is covering in the larger. This is H2 for steps that add one pair | H2 for steps that add several pairs |
| Bouc, Lemma 3.4(3), p. 4, and the closure formula in its proof, p. 5 (S) | Pair unrelated in the smaller order; for the lemma, minimal in the order $S^{(2)}$ of Notation 3.3 | The formula is D4. The lemma says when a realization adds exactly one pair | Anything about sequences |
| Bouc, Proposition 3.8, p. 5 (S) | Finite set | $\Phi(R)$ is what all maximal smaller orders share: $\Delta$ and the non-covering pairs | Any reading of $\Phi(R)$ as a trace |
| Bouc, Theorem 4.1(2), p. 5 (S) | $\Phi(R)\subseteq S\cup\Delta$ in the strict-order convention | Every set of pairs between $S$ and $R$ is then an order, so new pairs can be added in any order, one at a time (L2 below) | Counting or recovering histories |
| Bouc, Theorem 4.1(1) and Corollary 4.2, pp. 5–6 (S) | $\Phi(R)\not\subseteq S\cup\Delta$ for 4.1(1) in the strict-order convention | Topology and Möbius function of the interval. Not used | Not needed for any RCDS-013 question |
| Rideout and Sorkin, §1.1, pp. 3–4 (S) | Growth by birth of new elements; structures up to isomorphism | A natural labeling fixes a path to the final causal set. Different paths can reach the same one, and the authors treat the difference as “pure gauge” | Anything on a fixed carrier. Theirs is control N3, not D4 |
| Rideout and Sorkin, footnote 2, p. 3, and p. 5 (S) | As above | Natural labelings are linear extensions. The precursor of a transition is normally, but not always, fixed by parent and child up to automorphism | H5, which is for named structures and a different rule |
| Rideout and Sorkin, pp. 9–10 (S) | Probabilities on transitions | A *condition* that path probabilities do not depend on birth order | That histories are indistinguishable in general: it is imposed, not derived |
| Ardila and Maneva, (N1) to (N3) and extreme points, p. 3 (S) | Finite ground set | The orders between $S$ and $R$ satisfy these axioms (L1 below) | No example there concerns partial orders in this sense |
| Ardila and Maneva, §2.2, pp. 3–5, Theorem 2.2 (S) | Items removed one at a time | Single-pair histories, read backwards, are the removal sequences | Steps that add several pairs at once, which D4 allows |
| Ardila and Maneva, Proposition 2.5, p. 6 (S) | All rooted sets have two elements | Background for the nested case in J4, where new pairs form an order of precedence | The nested criterion itself |

### Is the target already known?

The Phase 0A packet asked this first. The answer has three parts.

**The model is known.** The class, its covering steps and the structure of the interval between two orders are in Bouc's paper; the insertion formula and the covering steps are already in Dean and Keller. The packet's H3, and H2 for single-pair steps, should be credited there and not presented as local observations with no source. H1, H4 to H7, and H2 for larger steps were not located in the passages checked.

**The general framework is known (L).** The next two arguments are elementary and not independently reviewed. They connect the sources to $Q_{13}$. They were written before Avann was read; L1 has since been found to follow from [Avann's Theorem 1](#follow-up-on-avann).

- **L1, convex geometry.** For orders $S\subseteq R$, take as closed sets the sets $C\setminus S$ for all orders $C$ with $S\subseteq C\subseteq R$, on the ground set $D(S,R)$. (N1) holds with $C=R$, and (N2) holds because an intersection of orders is an order. For (N3) let $C\ne R$ and choose $(x,y)\in R\setminus C$ minimal for $C^{(2)}$, meaning that no other pair $(u,v)\in R\setminus C$ has $u\preceq x$ and $y\preceq v$ in $C$. Any pair $(u,v)$ below it in that sense lies in $R$, so if $(u,v)$ is unrelated in $C$ it equals $(x,y)$. Also $(y,x)\notin C$, since $(x,y)\in R$. So Lemma 3.4(3) applies and $C\cup\{(x,y)\}$ is an order. Its extreme points are the new pairs whose removal from $R$ leaves an order, and by Lemma 3.4(1) and (2) these are the essential pairs $K(S,R)$. The source's statement that the extreme points form the unique minimal set with the given closure is then the core of J1.
- **L2, when the number of steps carries no information.** For orders $S\subseteq R$ these are equivalent: (a) $\Phi(R)\subseteq S\cup\Delta$, which is Bouc's hypothesis; (b) every new pair is essential, $D=K$; (c) all genuine histories from $S$ to $R$ have the same number of steps. When they hold there are exactly $\lvert D\rvert!$ genuine histories. *Argument.* (a) and (b) both say that no non-covering pair of $R$ is new. If (b) holds, every history contains all of $K=D$ by J1 and has no other or repeated token, and every arrangement of $K$ is a history; so the histories are the $\lvert D\rvert!$ arrangements, all of length $\lvert D\rvert$. If (c) holds, compare an arrangement of $K$, of length $\lvert K\rvert$, with a history that adds one pair at a time, of length $\lvert D\rvert$, which exists by (N3) in L1. Hence $\lvert K\rvert=\lvert D\rvert$.

*Check against the worked histories.* F1 has $D=K$ with two new pairs and two histories. F2 and F4 have the non-covering new pair $(a,c)$, and histories of different lengths. No computation was run for this supplement.

**Parts 1 to 4 were not found.** No passage checked defines a history whose steps may add several pairs, supplies the ladder B1 to B4, or states the nested criterion. Given L1 and L2 the parts look like modest consequences of known structure. They may be recorded elsewhere, in particular in the unread leads. **No novelty is claimed.**

### Boundaries with earlier investigations

| Record | Comparison | Effect |
| --- | --- | --- |
| [RCDS-006](investigations/RCDS-006.md) | Both ask when two inputs share an output. RCDS-006 settles it with kernels of linear maps; here the inputs are histories and there is no linear structure | No result transferred. Review #89 stays open |
| [RCDS-011](rcds-011-preliminary-definitions.md) | Its identifiability wording (equal readings force equal values) matches D7. Its graph views and acyclicity candidate play no part in $B_{13}$ | Revise/defer and review #276 unchanged |
| [RCDS-012](rcds-012-preliminary-definitions.md), C0 | There no source gave an informative result about the pilot, and the answer was only the omitted successor. Here route A treats the exact class, and L2 gives a condition on the two structures that decides whether step count matters | The C0 reason does not carry over. C0 there is unchanged |
| [RCDS-010](rcds-010-preliminary-definitions.md), C0 | Concerned fundamental time. Histories here are sequences of insertions; their order is not time, and no temporal reading of any source is adopted | C0 there is unchanged |

Rideout and Sorkin's text speaks of growth, passage of time and physical dynamics. None of that is imported. Nothing here models a physical process.

### Recommended target

**Target $B_{13}$ (reproduction).** From Bouc, arXiv:1311.2219v1, for a finite set $X$:

1. Lemma 3.4, all three assertions: what a smallest step between two orders is.
2. Proposition 3.8: $\Phi(R)$ consists of $\Delta$ and the non-covering pairs of $R$.
3. Theorem 4.1(2), order-theoretic part only: if $\Phi(R)\subseteq S\subseteq R$ in reflexive form, every subset of $R$ containing $S$ is an order, so the orders strictly between them correspond to the proper nonempty subsets of $R\setminus S$.

**Excluded:** all homotopy statements, Theorem 4.1(1), Corollary 4.2 and §5. **Would refute it:** an adjacent pair whose removal breaks transitivity; a smallest step that adds two pairs; or a relation between $S$ and $R$ that is not an order although $\Phi(R)\subseteq S$.

**Kept apart from it:** L1, L2 and $Q_{13}$ are local. If the maintainer wants them pursued, they would be local propositions under [#298](https://github.com/cdcavell/RCDS/issues/298), classified as derived from local definitions and never as reproduced from Bouc.

| Later phase | What $B_{13}$ would supply | What stays local or open |
| --- | --- | --- |
| [#295](https://github.com/cdcavell/RCDS/issues/295) change | Lemma 3.4: the smallest changes | H1 and steps that add several pairs |
| [#296](https://github.com/cdcavell/RCDS/issues/296) recovery | Lemma 3.4(1): each covering pair of the result is a possible last token when the original is unknown; if the initial order is fixed, only new covering pairs qualify (J1, J3) | H4, H5 and unnamed comparison |
| [#297](https://github.com/cdcavell/RCDS/issues/297) horizon | Nothing | H6. No route bears on D8 |
| [#298](https://github.com/cdcavell/RCDS/issues/298) history | Theorem 4.1(2): when new pairs can come in any order | L2 and $Q_{13}$ |

### Stop gate and recommendation

| Stop criterion of Phase 0A | Finding |
| --- | --- |
| 2. No checkable primary source on the frozen class and rule | **Not met.** Route A covers both the class and the closure formula |
| 3. Only an exercise, with nothing informative left | **Open concern.** $B_{13}$ is a short, elementary argument and H1 to H7 already settle much of #295 and #296. What remains informative is the boundary in Theorem 4.1(2) and its use in L2. After Avann the concern is stronger: that boundary follows from a 1972 theorem |
| 4. Kept only by changing frozen definitions or supplying the answer | Not met. D1 to D10 are unchanged |
| 5. Counterexample to H1 to H5 or J1 to J6 | None found. The J arguments were reread, not independently checked |
| 6. Needs a physical, temporal or agency premise | Not met |

**Recommendation: $B_{13}$ as the single reproduction target,** if the maintainer accepts its elementary character.

| Alternative | Disposition |
| --- | --- |
| $Q_{13}$ as the reproduction target | Not recommended: no checked source states it, so there is nothing to reproduce |
| Revise/defer | The maintainer's position while Dean and Keller, then Avann, were read. Still reasonable if $B_{13}$ is judged too elementary or too well established |
| C0, no suitable bounded target | Not recommended: a checkable source on the exact class exists |

**Decision requested, again, after both follow-ups** (answered [below](#maintainer-decision-revisedefer-issue-294))**.** Approving $B_{13}$ would select it as the target. Activation is a **separate** maintainer decision with its own record change, and #295 depends on it. Until then RCDS-013 stays Planned, no proof obligation is created, and #295 to #300 are not authorized. The *Not started* entry for #294 in the Phase 0A decision gate is historical.

**Unresolved.** Edelman and Jamison, unread; Theorem 5.5 of Avann's 1961 paper, on which Avann's Theorem 1 relies, unread; §§2 to 4 of Dean and Keller; comparison of routes B and C with their printed versions; whether Bouc's paper was published; independent human review of H1 to H7, J1 to J6, L1 and L2. All earlier dispositions, the seven mathematical and four methodology reviews, #207 and the deferred publication steps are unchanged.

## Maintainer decision: Revise/defer (issue #294)

**Date:** 2026-12-23. After both follow-ups, the maintainer was offered $B_{13}$, Revise/defer and C0, and chose **Revise/defer**. No reason was stated, and none is supplied here.

| Item | State |
| --- | --- |
| $B_{13}$ | Offered with a recommendation, **not selected**. Kept as a recorded candidate |
| $Q_{13}$ | Kept as a local proposal. Not found in the passages checked, not a reproduction target, not accepted as a result |
| C0, no suitable bounded target | Offered, not selected |
| Lifecycle and review | Planned; not independently reviewed; not activated |
| [#295](https://github.com/cdcavell/RCDS/issues/295) to [#300](https://github.com/cdcavell/RCDS/issues/300) | Not authorized. #295 depends on a selected target and a separate activation |
| Parent [#292](https://github.com/cdcavell/RCDS/issues/292) | Open |

This is not a finding that no suitable target exists. The recommendation above is kept as it was made before the decision.

**Reopening (suggested by the drafting assistant, not a maintainer condition).** The choice can be reopened on the maintainer's instruction, for example with a dated revision of the question that the checked sources do not already settle. Candidates already on record are unnamed comparison (F6), an unknown starting structure and access through a horizon (D8). None has been searched or argued for.

## Phase 0C: outcome-induced structural change (issue #295)

**Date:** 2026-12-23. **Planning only; not independently reviewed.** The maintainer instructed work on [#295](https://github.com/cdcavell/RCDS/issues/295) on 2026-12-23, after [PR #304](https://github.com/cdcavell/RCDS/pull/304) merged.

**Dependency not met.** #295 depends on a source-backed target and a separate activation. Neither exists: [Revise/defer](#maintainer-decision-revisedefer-issue-294) stands. The maintainer was offered three ways forward: planning only, selecting $B_{13}$ with activation, or holding #295. The drafting assistant first recommended planning only and, once the draft showed how little it adds, leaned towards holding. The maintainer chose **planning only** on 2026-12-23: the tasks of #295 are answered on the definitions already merged (D1 to D6), without a target selection or an activation. This section therefore creates no proof obligation, changes no frozen item and authorizes nothing in #296 to #300. $B_{13}$ and $Q_{13}$ stay unselected.

**Result in brief.**

- On the frozen class, a realized outcome $(x,y)$ changes the structure **exactly when $x$ and $y$ are incomparable**. The change is then always in the causal relation, and the result is never isomorphic to the original (V2).
- That second statement needs a finite carrier and a rule that only adds relations. It fails when either is dropped (W4, W7).
- The order axioms, the carrier and every earlier relation survive each step. Covering pairs, incomparability, height, width and the number of components need not (V4).
- These are short, elementary arguments. V2 mostly restates H1. The [concern that the topic is an exercise](#stop-gate-and-recommendation) is not reduced by this section.

**Notation.** $S=(U,\prec)$ is in the class $\mathcal S$ of D1, $r=(x,y)$ is a token, $S'=T(S,r)=(U,\prec')$, and $N(S,r)$ is the set of pairs related in $S'$ and not in $S$. As before, $u\preceq v$ includes $u=v$.

### The transformation rule

| Part | Statement for $T$ | Where shown |
| --- | --- | --- |
| Typing | Input: $S\in\mathcal S$ and an ordered pair of elements of its carrier. Output: a structure on the same carrier | D1, D2, D4 |
| Precondition | $x\ne y$ and not $y\prec x$ | D3; necessary by V1 |
| Closure | The output is in $\mathcal S$ and may serve as the input of another application with an admissible token. This guarantees neither another genuine change nor an admissible token on every member of $\mathcal S$ | V1, V5 |
| Postcondition 1 | $x\prec'y$, and $\prec$ is contained in $\prec'$ | D4 |
| Postcondition 2 | $\prec'$ is contained in every strict order that contains $\prec$ and $(x,y)$ | V1 |
| Postcondition 3 | $S'=S$ or $S'$ is not isomorphic to $S$ | V2 |
| Not part of the rule | Which admissible token is realized, and any time, cause or probability for it | D6 |

### Propositions

**V1, the precondition is exact.** For any $x,y\in U$, admissible or not, let $\prec'$ be the relation $\prec\cup\,(\mathord{\downarrow}x\times\mathord{\uparrow}y)$. Then $\prec'$ is a strict partial order if and only if $(x,y)$ is admissible. When it is, $\prec'$ is the smallest strict order containing $\prec$ and $(x,y)$. When it is not, no strict order contains both.

*Proof.* Let $(x,y)$ be admissible. If an added pair were $(u,u)$, then $y\preceq u\preceq x$, so $y=x$ or $y\prec x$, which is excluded. For transitivity take $u\prec'v\prec'w$. If both pairs are old, use $\prec$. If $(u,v)$ is old and $(v,w)$ added, then $u\prec v\preceq x$ and $y\preceq w$, so $(u,w)$ is added. If $(u,v)$ is added and $(v,w)$ old, then $u\preceq x$ and $y\preceq v\prec w$, so $(u,w)$ is added. If both are added, then $y\preceq v\preceq x$, excluded as before. A strict order containing $\prec$ and $(x,y)$ contains each added $(u,v)$ by transitivity from $u\preceq x$, $(x,y)$ and $y\preceq v$. This gives minimality. If $(x,y)$ is not admissible, either $x=y$ and $(x,x)$ would have to be related, or $y\prec x$ and transitivity with $(x,y)$ would again relate $x$ to itself. Both contradict irreflexivity. ∎

**V2, when a realization changes the structure.** Let $(x,y)$ be admissible for $S\in\mathcal S$. The following are equivalent:

1. $S'\ne S$;
2. $x$ and $y$ are incomparable in $S$;
3. $S'$ is not isomorphic to $S$;
4. $S'$ has more related pairs than $S$.

So for an admissible step under $T$, inequality of the named orders, proper inclusion of their relations, and non-isomorphism coincide.

*Proof.* (1 implies 2) If $x$ and $y$ are comparable, admissibility leaves only $x\prec y$. Every $(u,v)$ with $u\preceq x$ and $y\preceq v$ is then already related, so $S'=S$. (2 implies 4) $(x,y)$ is new, nothing is removed, and $U$ is finite. (4 implies 3) Isomorphic finite orders have equally many related pairs. (3 implies 1) Equal structures are isomorphic. ∎

*What the proof uses.* The step from 1 to 3 uses only that the rule never removes a related pair and that $U$ is finite. It therefore holds for every such rule on a fixed finite carrier. It is not a special feature of $T$, and it is not true of internal rules in general (W4, W5).

**V3, how much changes.** Let $x$ and $y$ be incomparable in $S$.

1. $N(S,r)$ consists of the pairs $(u,v)$ with $u\preceq x$, $y\preceq v$ and not $u\prec v$.
2. $N(S,r)=\{(x,y)\}$ if and only if every $u\prec x$ satisfies $u\prec y$ and every $v$ with $y\prec v$ satisfies $x\prec v$.
3. The strict past of $v$ changes if and only if $y\preceq v$ and not $x\prec v$. It then gains exactly those elements of $\mathord{\downarrow}x$ that were not already before $v$.

*Proof.* Part 1 is D4. For part 2, if the condition fails for some $u$, then $(u,y)$ is a second new pair; if it fails for some $v$, then $(x,v)$ is. If it holds, take any $(u,v)$ with $u\preceq x$, $y\preceq v$ and $(u,v)\ne(x,y)$. If $u\prec x$, then $u\prec y\preceq v$. If $u=x$, then $y\prec v$ and so $x\prec v$. Either way the pair is old. For part 3, an element $v$ gains predecessors only if $y\preceq v$, and then it gains the members of $\mathord{\downarrow}x$ that it lacked. If $x\prec v$, it lacked none. If not, it lacked $x$ itself. ∎

*Source.* Part 2 is the statement that the pair is minimal among unrelated pairs, which is the hypothesis of Bouc's Lemma 3.4(3) and corresponds to Dean and Keller's Lemma 1.4; see the [claim crosswalk](#claim-crosswalk). It is not a local discovery.

**V4, what is preserved.** For every admissible $(x,y)$:

1. *Always preserved:* the carrier; irreflexivity and transitivity, hence the absence of directed cycles; finiteness of the set strictly between any two elements; every pair related in $S$.
2. *Changed in one direction only:* the height (largest number of elements in a chain) never falls, and the width (largest number of pairwise incomparable elements) never rises.
3. *Changed in a determined way:* the minimal elements of $S'$ are those of $S$ except $y$, and the maximal elements are those of $S$ except $x$. In the undirected comparability graph (vertices are elements of $U$ and edges join distinct comparable elements), the number of connected components falls by one if $x$ and $y$ lie in different components, and is otherwise unchanged.
4. *Not preserved in general:* covering pairs, the number of covering pairs, incomparability, height, width and the number of components.

*Proof.* Part 1 is V1 with the finiteness of $U$. For part 2, a chain of $S$ is a chain of $S'$, and a set that is pairwise incomparable in $S'$ is so in $S$. For part 3, $v$ gains a predecessor only if $y\preceq v$. If $y\prec v$, it was not minimal before. If $v=y$, it has the predecessor $x$ afterwards. The maximal case is the same with the order reversed. In the comparability graph every new edge joins an element of $\mathord{\downarrow}x$, which lies in the component of $x$, to an element of $\mathord{\uparrow}y$, which lies in the component of $y$, and $(x,y)$ is an edge of the new graph. Part 4 is shown by the counterexamples below. ∎

| Counterexample | Original and token | What is lost |
| --- | --- | --- |
| Covering pair lost (E4) | $a\prec b$, $a\prec c$; $r=(b,c)$ | $(a,c)$ was covering and is not covering in the chain. The number of covering pairs stays at two |
| Number of covering pairs falls | $a,b$ both before $c,d$, nothing else; $r=(a,b)$ | Four covering pairs become three: $(a,b)$, $(b,c)$ and $(b,d)$ |
| Number of covering pairs rises (E2) | $a\prec b$ with $c$ unrelated; $r=(b,c)$ | One covering pair becomes two. Height rises from 2 to 3, width falls from 2 to 1, and two components become one |

**V5, when any change is possible.** The structure-changing tokens of $S$ are the ordered pairs of incomparable elements, two for each incomparable pair. Hence some admissible outcome changes $S$ if and only if $\prec$ is not a total order. On a total order every admissible outcome is an identity step, and on a one-element carrier there is no admissible outcome at all.

*Proof.* Incomparable elements are distinct and neither order of them is excluded by D3, so both ordered pairs are admissible. V2 gives the rest. ∎

### Control table

“Level” records the applicable structural comparison from [What counts as change](#what-counts-as-change), including whether the isomorphism type changes. W1 to W3 obey the frozen rule and class. W4 to W9 deliberately depart from its hypotheses or codomain; they are boundary controls, not additional realizations under D4.

| Control | Case | Level reached | What it shows | Classification |
| --- | --- | --- | --- | --- |
| W1, identity (E1) | $a\prec b$; $r=(a,b)$ | Identity | An outcome can be realized and change nothing | Counterexample to “every outcome changes the structure” |
| W2, change (E5) | No relations; $r=(a,b)$ | Causal relation and isomorphism type | V2 in the smallest case | Example, derived from local definitions |
| W3, no room to change | Chain on $\{a,b,c\}$, any admissible $r$ | Identity | V5: admissibility does not imply that change is possible | Example, derived from local definitions |
| W4, rule that removes pairs (N4) | Exchange $a$ and $b$ in $a\prec b$ | Causal relation, same isomorphism type | Inequality does not imply non-isomorphism without the add-only hypothesis | Counterexample to V2 for other rules |
| W5, internal rule that reverses | Keep D3 and let the output be $(U,\succ)$ for admissible $r$, ignoring the token in the transformation | Causal relation; same type for a two-element chain, different type for $a\prec b$, $a\prec c$ | Reversal commutes with renaming. The chain is isomorphic to its reversal, but the fork has one minimal and two maximal elements while its reversal has two minimal and one maximal element | Counterexample to “internal implies V2” |
| W6, decoration only (N1) | $S\mapsto(S,\text{mark }r)$ | Decoration | Two decorated structures can differ while the causal structure is identical. The mark also supplies the answer | Example, derived from local definitions |
| W7, infinite carrier | Infinitely many separate two-element chains and infinitely many unrelated elements (countably many of each); $r$ joins two of the unrelated elements | Causal relation, same isomorphism type | Both orders have countably infinitely many two-element chain components and singleton components. Bijections between the two families of components, preserving positions in each chain, give an order isomorphism despite a new pair | Counterexample to the non-isomorphism and strict pair-count implications of V2 outside $\mathcal S$ |
| W8, changed carrier (N3) | A new element is added | Carrier | The result is never equal or isomorphic to a finite original. The fact that a change occurred alone cannot distinguish different ways of adjoining the new element | Example, derived from local definitions |
| W9, no forced pairs | $a\prec b$; add only $(b,c)$ | Class | $a\prec b\prec c$ without $a\prec c$ is not transitive. The forced pairs in D4 cannot be dropped | Counterexample to closure of the shortened rule |

**Local finiteness outside the class.** Every structure in D1 is finite, so V4 says nothing informative about local finiteness, the property that only finitely many elements lie between any two. The same formula can be tested on an infinite carrier. This is a boundary check and does not extend D1.

- *One step preserves it.* Suppose $S$ is any locally finite strict partial order, with no finiteness assumption on the carrier, and $(x,y)$ satisfies D3. The proof of V1 does not use finiteness, so the formula still defines a strict partial order $S'$. Fix $u\prec'w$ and let $u\prec'v\prec'w$. If both pairs are old, $v$ is between $u$ and $w$ in $S$. If the first is old and the second added, then $u\prec v\preceq x$. If the first is added and the second old, then $y\preceq v\prec w$. Both cannot be added. Each of these three sets of possible $v$ is finite: the latter two are strict intervals with at most one endpoint added, or are empty when the necessary comparison does not hold. Their union is finite, establishing local finiteness of $S'$.
- *Infinitely many steps need not.* Start with unrelated elements $a$, $b$ and $c_1,c_2,\ldots$, and for $n=1,2,\ldots$ realize first $(a,c_n)$ and then $(c_n,b)$. All steps are admissible: the order with $a\prec c_n\prec b$ for all $n$ is a strict partial order containing the original and every inserted pair, so no intermediate stage can contain the reverse of the next token. After finitely many steps the order is locally finite. The union of the increasing stages is itself a strict partial order (any two composable pairs occur together at a sufficiently late finite stage), but it has infinitely many elements between $a$ and $b$. D9 allows only finite histories, so this limit is not a history in this record.

### Claims and classifications

Classes are those of the [research methodology](research-methodology.md#claim-classification). All are provisional.

| Claim | Class | Basis and limit |
| --- | --- | --- |
| V1, the insertion formula | Established result | Dean and Keller, Lemma 1.2; Bouc, proof of Lemma 3.4(3). The argument here is a local derivation, not a claimed reproduction |
| V1, precondition necessary and result smallest | Derived from local definitions | Unfolds D1, D3 and D4 |
| V2 | Proved, source not located | H1 was included in the Phase 0B audit and not located in the passages checked. The search is limited to that register. No originality is inferred |
| V3, parts 1 and 3 | Derived from local definitions | Unfolds D4 |
| V3, part 2 | Established result | Bouc, Lemma 3.4(3); Dean and Keller, Lemma 1.4. Local derivation, not a claimed reproduction |
| V4 and V5 | Derived from local definitions | Elementary consequences of D4 and V2. No separate source search was made; they are expected to be standard |
| W1, W4, W5, W7, W9 and the V4 examples | Counterexample | Each is stated in full. W7 lies outside $\mathcal S$ |
| One-step local finiteness and its failure in the limit | Derived from local definitions; counterexample | Outside $\mathcal S$ |

**Not claimed.** Nothing here is about spacetime, physical causation, time, memory or agency. “Causal relation” is the supplied order of D1. No result is stated for other rules beyond the two hypotheses named under V2. No novelty is claimed.

**Drafting check, not evidence.** The drafting assistant ran a throwaway C# enumeration of every strict order on one to five named elements (4,231 orders at five elements) with every ordered pair as token: 62,058 admissible cases, of which 36,748 changed the structure. It compared the precondition in V1, conditions 1 and 2 of V2, parts 2 and 3 of V3, parts 2 and 3 of V4 and the count in V5 with direct computation and found no disagreement. Isomorphism was not computed. The code is not in the repository, is not a research artifact and proves nothing for larger carriers. A recorded computation belongs to [#299](https://github.com/cdcavell/RCDS/issues/299).

### Answers to the tasks of #295

| Task | Answer |
| --- | --- |
| Rules, typing, preconditions, admissibility, closure, postconditions | Rule table and V1 |
| Identity, decoration, relation and carrier compared; inequality against non-isomorphism | V2, W1 to W9 |
| Preservation of order, acyclicity, local finiteness and defined invariants | V4 and the local finiteness check, with counterexamples |
| Necessity and sufficiency within fixed hypotheses | V1, V2, V3 part 2 and V5. The hypotheses of V2 are shown to matter by W4 and W7 |
| Reproduction | **None attempted.** No target is selected, so there is nothing to reproduce or to fail to reproduce |

**State after this section.** RCDS-013 stays Planned and not independently reviewed. No target is selected, nothing is activated, and #296 to #300 are not authorized. #295 is answered on this planning basis only; its dependency on a target and activation was not met. All earlier dispositions, the seven mathematical and four methodology reviews, #207 and the deferred publication steps are unchanged.

## Phase 0D: recovery of the original, the outcome and their traces (issue #296)

**Date:** 2026-12-23. **Planning only; not independently reviewed.** The maintainer instructed work on [#296](https://github.com/cdcavell/RCDS/issues/296) on 2026-12-23, after [PR #305](https://github.com/cdcavell/RCDS/pull/305) merged.

**Dependency not met.** #296 depends on the prior applicable phases, and no target has been selected or activated: [Revise/defer](#maintainer-decision-revisedefer-issue-294) stands. The maintainer had chosen planning only for #295. This section reads the instruction for #296 on the same basis and says so here because the choice was not restated. It uses D1 to D7 as merged, creates no proof obligation, selects neither $B_{13}$ nor $Q_{13}$ and authorizes nothing in #297 to #300.

**Result in brief.**

- **The result alone never identifies the original**, and never shows whether anything changed. Every result can also come from an identity step (M1, M3).
- If it is also known that the structure changed, the original and the outcome are recoverable **exactly when the result has a single related pair** (M3).
- Up to renaming, with change known, the type of the original, the outcome and the two together are recoverable under one and the same condition: **the symmetries of the result carry any covering pair to any other** (M4).
- Some facts about the original survive even when neither the original nor the outcome can be recovered (M5, M6). Recovering a property and recovering an event are different things.
- The arguments are short and elementary. M3 mostly completes H4 and H5, so the [concern that the topic is an exercise](#stop-gate-and-recommendation) is not reduced.

### The forward map and what recovery means

Fix the finite carrier $U$. The forward map is $T$ of D4 on its domain of admissible pairs $(S,r)$. Its *fibre* over $R$ is the set of admissible pairs with $T(S,r)=R$. A *source* of $R$ is the first entry of a member of its fibre. The *change part* of the fibre keeps the members with $S\ne R$.

By D7, a quantity $q$ is recoverable at $R$ when $q$ is constant, up to the stated comparison, on the part of the fibre that agrees with everything supplied. Reconstructing the whole pair is injectivity of $T$ up to that comparison. Three questions are kept apart:

1. *Knowing the result.* $R$ is given. This says nothing yet about $S$.
2. *Knowing the source.* All members of the fibre have the same $S$, or isomorphic ones.
3. *Knowing the event.* All members have the same token $r$, or tokens matched by a symmetry of $R$.

**Notation.** $m$ is the number of related pairs of $R$ and $K(R)$ is the set of its covering pairs. For $k\in K(R)$, let $G_k$ be the order generated by the other covering pairs, $K(R)\setminus\{k\}$. A *cover chain* from $u$ to $v$ is a sequence from $u$ to $v$ in which each step is a covering pair of $R$. A zero-step chain is allowed when $u=v$.

### Information-access inventory

Every decoder knows D1 to D6 and that exactly one admissible realization took place. The carrier is known under named comparison; under unnamed comparison only the result's isomorphism type (and hence its cardinality) is supplied, with no identification of its elements with named original elements. Anything else is side information and is counted. The conditions are for a result with $m\ge1$; by M1 no other result occurs.

| Access | Side information counted | Original $S$ | Outcome $r$ | Whether it changed |
| --- | --- | --- | --- | --- |
| A2, named result | None | Never | Exactly when $m=1$ | Never |
| A2 with change known | “The structure changed” | Exactly when $m=1$ | Exactly when $m=1$ | Supplied |
| A1, unnamed result | None | Never, even its type | Up to symmetry, exactly under the condition of M4 | Never |
| A1 with change known | “The structure changed” | Its type, exactly under the condition of M4 | Up to symmetry, under the same condition | Supplied |
| A3, known original | $S$ | Supplied | Exactly when $S\ne R$ or $m=1$ | Always |
| A4, known outcome | $r$ | Exactly when $r$ is not a covering pair of $R$; then $S=R$ | Supplied | Under the same condition |
| A4 with change known | $r$, then necessarily a covering pair, and “the structure changed” | Exactly when $G_r=R\setminus\{r\}$ | Supplied | Supplied |
| A6, event log | A record of $r$ | As in A4. A log of the token does not by itself give the original | Supplied | As in A4 |
| A5, horizon | A declared $h$ | Not examined; [#297](https://github.com/cdcavell/RCDS/issues/297) | Not examined | Not examined |

Not supplied in any row unless named there: an event number, a time, provenance, a mark, or element names that encode any of these. A promise about the original, for example that it had no relations, is also side information (Z8).

### Recovery propositions

**M1, the fibre.** A result $R$ occurs exactly when $m\ge1$. Its fibre consists of the $m$ identity members $(R,p)$, one for each related pair $p$ of $R$, and the change part. The change part is never empty, and its tokens are exactly the covering pairs of $R$. Restricted to steps that change the structure, $T$ is injective on a carrier of $n$ elements exactly when $n\le2$. Without that restriction it is injective only for $n=1$, where its domain is empty.

*Proof.* The result of a token contains that token, so $m\ge1$. If $p$ is related in $R$, then $T(R,p)=R$ by H1, and no unrelated token leaves $R$ unchanged. H2 and H3 give the tokens of the change part, and a finite order with a related pair has a covering pair. For $n=2$ the two genuine changes have different results, while E1 and E5 collide once identity steps are allowed. For $n\ge3$, E2 and E3 collide, with any further elements left unrelated. ∎

**M2, all sources for a given outcome.** Let $k=(x,y)\in K(R)$.

1. The sources $S\ne R$ with $T(S,k)=R$ are exactly the strict orders $S$ with $G_k\subseteq S\subseteq R\setminus\{k\}$. Both ends are such orders.
2. So $R$ and $k$, with change known, fix the source exactly when $G_k=R\setminus\{k\}$.
3. That holds exactly when every element covered by $x$ has a cover chain to $y$ that avoids $k$, and $x$ has a cover chain avoiding $k$ to every element that covers $y$. In particular it holds whenever no chain of $R$ has three elements.

*Proof.* Part 1: let $S\ne R$ and $T(S,k)=R$. Then $S\subseteq R$ and $k\notin S$. A covering pair of $R$ other than $k$ must already be in $S$: by D4 every new pair other than $k$ has an element strictly between its ends in $R$. So $S$ contains $G_k$. Conversely, let $S$ be an order between the two. Then $k$ is admissible, since $R$ does not relate $y$ to $x$. The result contains all of $K(R)$, so it contains $R$, and by V1 it is contained in $R$. The upper end is an order by H3, and the lower end by definition. Part 2 follows. For part 3, the condition is necessary because the pairs it names lie in $R\setminus\{k\}$. For sufficiency take $(u,v)\in R\setminus\{k\}$. If not both $u\preceq x$ and $y\preceq v$ in $R$, no cover chain from $u$ to $v$ uses $k$. Otherwise suppose $u\prec x$. Choose $u'$ covered by $x$ with $u\preceq u'$. Go from $u$ to $u'$, from $u'$ to $y$ by assumption, and from $y$ to $v$. The first and last parts avoid $k$, because all their elements lie strictly below $x$, or at or above $y$. If $u=x$, then $y\prec v$, and the argument is the same with an element that covers $y$. ∎

**M3, named recovery.** The A2, A3 and A4 rows of the inventory hold.

*Proof.* *A2.* By M1 both $R$ and some $R\setminus\{k\}$ are sources, so neither $S$ nor the fact of change is determined. The possible tokens are all $m$ related pairs. *A2 with change known.* If $m=1$, the only source is the order with no relations and the token is the one pair. If $m\ge2$, there are at least two covering pairs, because a single one generates only itself. Both are possible tokens, and $R\setminus\{k\}$ differs for different $k$. *A3.* If $S\ne R$, use H5. If $S=R$, every related pair is possible. *A4.* If $r$ is not covering in $R$, M1 leaves only $S=R$. If it is, both $R$ and $R\setminus\{r\}$ are sources. With change known, use M2. ∎

**M4, unnamed recovery.** Suppose the structure is known to have changed, and compare by isomorphism as in D5. The following are equivalent for a result $R$:

1. the isomorphism type of the original is recoverable;
2. the pair $(S,r)$ is recoverable up to isomorphism;
3. the symmetries of $R$ carry any covering pair of $R$ to any other.

When they hold, no chain of $R$ has three elements.

*Proof.* Write $d(v)$ for the number of elements before $v$ in $R$, and $e(v)$ for the number after it.

(1 implies 3) By M2 every $R\setminus\{k\}$ is a source, so these orders are all isomorphic. The argument has three steps.

*Step 1, the counts are constant.* Removing $k=(x,y)$ lowers $d(y)$ by one and changes no other value of $d$, so it lowers $\sum_v d(v)^2$ by $2d(y)-1$. Isomorphic orders have the same sum, so $d(y)$ has one value $d\ge1$ for all covering pairs $(x,y)$. Dually, $e(x)$ has one value $e\ge1$. If $u,x,y$ were successive elements of a cover chain, then $d(x)<d(y)$, although $(u,x)$ and $(x,y)$ are both covering. So no chain has three elements and every related pair is covering. Every element with a predecessor is therefore the upper end of a covering pair. Hence **every element of $R$ has either $0$ or exactly $d$ predecessors**, and dually either $0$ or exactly $e$ successors.

*Step 2, where the removed pair shows.* Let $\phi$ be an isomorphism from $R\setminus\{k\}$ to $R\setminus\{l\}$, with $l=(x',y')$. In $R\setminus\{k\}$ the element $y$ has $d-1$ predecessors, and by step 1 every other element has $0$ or $d$. If $d\ge2$, then $d-1$ is neither $0$ nor $d$, so $y$ is the only element with $d-1$ predecessors. The same holds for $y'$ in $R\setminus\{l\}$, and $\phi$ preserves the count, so $\phi(y)=y'$. If $d=1$, no uniqueness is claimed: $y$ has lost its only predecessor and has no successor, because no chain of $R$ has three elements, so it is unrelated to everything in $R\setminus\{k\}$. The same holds for $y'$ in $R\setminus\{l\}$. Dually, $\phi(x)=x'$ if $e\ge2$, and if $e=1$ then $x$ and $x'$ are unrelated to everything in their orders.

*Step 3, adjusting $\phi$.* Let $I_k$ and $I_l$ be the sets of elements unrelated to everything in $R\setminus\{k\}$ and in $R\setminus\{l\}$. Then $\phi$ maps $I_k$ onto $I_l$. Replacing $\phi$ on $I_k$ by any other bijection onto $I_l$ again gives an isomorphism, because these elements occur in no related pair. By step 2, $y\in I_k$ and $y'\in I_l$ when $d=1$, and $x\in I_k$ and $x'\in I_l$ when $e=1$. Since $x\ne y$ and $x'\ne y'$, one bijection can meet every requirement that applies: $y\mapsto y'$ if $d=1$ and $x\mapsto x'$ if $e=1$. An end with count at least two is not in $I_k$, so its image is unaffected. After this change $\phi(x)=x'$ and $\phi(y)=y'$ in all cases. So $\phi$ carries $R\setminus\{k\}$ onto $R\setminus\{l\}$ and $k$ to $l$. It therefore carries $R$ onto $R$, and it is a symmetry taking $k$ to $l$.

(3 implies 2) Symmetries preserve $d$, so $d(y)$ is again the same for every covering pair and, as above, no chain has three elements. By M2 the only source for $k$ is $R\setminus\{k\}$. A symmetry carrying $k$ to $l$ carries $(R\setminus\{k\},k)$ to $(R\setminus\{l\},l)$. (2 implies 1) is immediate. ∎

*The A1 rows.* Without knowing that a change occurred, the type of the original is never recoverable, because $R$ and $R\setminus\{k\}$ have different numbers of related pairs. The outcome is then recoverable up to a symmetry of $R$ exactly when the symmetries carry any related pair to any other. This is condition 3 again: symmetries carry covering pairs to covering pairs, and under condition 3 every related pair is covering.

**M5, relations that certainly survive from the original.** Let $u\prec v$ in $R$. Then $(u,v)$ is related in every source of $R$ if and only if no covering pair lies on every cover chain from $u$ to $v$. A covering pair is never certain. Conversely, a pair not related in $R$ is related in no source. If $m\ge2$, every related pair of $R$ is related in some source even when a change is known.

*Proof.* By M2 the pair is in every source exactly when it is in every $G_k$ (the source $R$ always contains it). It is in $G_k$ exactly when some cover chain from $u$ to $v$ avoids $k$. The only cover chain between the ends of a covering pair is the pair itself. Sources are contained in $R$. If $m\ge2$, choose a covering pair $k\ne(u,v)$; then $R\setminus\{k\}$ contains $(u,v)$. ∎

**M6, invariants read from the result.** For every source $S$ of $R$:

| Property of the original | What the result fixes | Status |
| --- | --- | --- |
| Carrier and number of elements | Its exact value | Preserved and recoverable |
| Unrelated pairs of $R$ | They were unrelated in $S$ | Recoverable |
| Pairs that satisfy M5 | They were related in $S$ | Recoverable |
| Whether a covering pair of $R$ was already related | Nothing without side information | Erased; with change known, fixed only when $m=1$ |
| Number of related pairs | From the smallest $\lvert G_k\rvert$ to $m$ inclusive. With change known the upper end is $m-1$ | Bounded; exactly recoverable with change known iff every $G_k$ has $m-1$ pairs |
| Height $h$ (as in V4) | $h(R)\le2h(S)$ and $h(S)\le h(R)$ | Bounded; the inequalities are sharp over the class |
| Width $w$ (as in V4) | $w(R)\le w(S)\le2w(R)$ | Bounded; the inequalities are sharp over the class |
| Components of the comparability graph | The number in $R$, or one more | Bounded; both occur on the class |
| Minimal elements | Those of $R$, with at most one more | Bounded; both occur on the class |
| Covering pairs of $S$ | Not fixed: a pair covering in $S$ may be non-covering in $R$ (V4) | Erased in general |

*Proof.* The first three rows are V4, D4 and M5. *Fourth row:* for a covering pair $k$, the sources $R$ and $R\setminus\{k\}$ disagree. With change known and $m\ge2$, M5 gives a changed source containing $k$, and $R\setminus\{k\}$ lacks it. *Related pairs:* M2 gives the bounds. Choose $k$ attaining the minimum and extend $G_k$ to $R\setminus\{k\}$ along a chain of single-pair additions, as in J3. Every intermediate order is a source by M2, so every integer between the change-only bounds occurs; the identity source supplies $m$. The change-only count is fixed exactly when the bounds coincide. *Height and width:* one direction is V4. Let $r=(x,y)$ and split any subset of $U$ into the part in $\mathord{\downarrow}x$ and the rest. No new pair has both ends in the same part: a new pair $(u,v)$ has $u\preceq x$, and $v\preceq x$ would give $y\preceq v\preceq x$. So a chain of $R$ splits into two chains of $S$, and an antichain of $S$ splits into two antichains of $R$. The identity source attains equality. For the other ends, a chain of $2j$ elements cut at its middle covering pair has the source $G_k$, two separate chains of $j$ elements. For width, let $u_1,\ldots,u_w$ lie before $x$, $x$ before $y$, and $y$ before $v_1,\ldots,v_w$, with everything this forces. The width is $w$, and for $k=(x,y)$ the source $G_k$ leaves all $u_i$ and $v_j$ pairwise unrelated. *Components and minimal elements:* V4, part 3; Table 1 shows both cases. The sharpness examples concern the entire class; a particular fixed result need not admit sources attaining both bounds. ∎

### Table 1: every way to reach the three-element chain

$R$ is the chain $a\prec b\prec c$ with $a\prec c$, so $m=3$ and $K(R)=\{(a,b),(b,c)\}$. By M1 and M2 its fibre has exactly seven members, which can be checked by hand from D4.

| Original $S$ | Outcome $r$ | Changed | Type of $S$ | Components of $S$ | Minimal elements of $S$ |
| --- | --- | --- | --- | --- | --- |
| Chain | $(a,b)$ | No | Chain | 1 | $a$ |
| Chain | $(b,c)$ | No | Chain | 1 | $a$ |
| Chain | $(a,c)$ | No | Chain | 1 | $a$ |
| $b\prec c$ | $(a,b)$ | Yes | One pair and a separate element | 2 | $a,b$ |
| $a\prec c$, $b\prec c$ | $(a,b)$ | Yes | Two elements before one | 1 | $a,b$ |
| $a\prec b$ | $(b,c)$ | Yes | One pair and a separate element | 2 | $a,c$ |
| $a\prec b$, $a\prec c$ | $(b,c)$ | Yes | One element before two | 1 | $a$ |

This one result has four original types, three possible outcomes, and both answers to “did it change?”. If the outcome $(a,c)$ is known, the original is recovered: it was the chain.

### Table 2: collisions and recovery controls

| Witness | Case | What it shows | Classification |
| --- | --- | --- | --- |
| Z1, change not visible | Result $a\prec b$, from itself or from no relations, both with $r=(a,b)$ | Same result and same outcome, different originals. The event is recoverable from $R$ and the original is not | Counterexample to “recovering the outcome recovers the original” |
| Z2, different outcomes | $a\prec b$ with $(b,c)$; $b\prec c$ with $(a,b)$ (E2, E3) | Same result. The originals are isomorphic, but no isomorphism matches the tokens | Counterexample to “equal results and isomorphic originals mean the same event” |
| Z3, different originals | $a\prec b$ with $(b,c)$; $a\prec b$, $a\prec c$ with $(b,c)$ (E2, E4) | Same result and outcome, change known, originals not isomorphic | Counterexample to recovery under A4 with change known |
| Z4, positive control | No relations with $(a,b)$, change known (E5) | $m=1$: original and outcome both recovered | Example, derived from local definitions |
| Z5, positive only up to symmetry | Result $a\prec b$, $c\prec d$, change known | The type of the original is certain (one pair and two separate elements), and the outcome is fixed up to symmetry. By name there are two answers for each | Example, derived from local definitions |
| Z6, property without event | Result $a\prec b\prec d$, $a\prec c\prec d$, with $a\prec d$ | By M5, $a\prec d$ certainly held in the original. All four covering pairs remain possible outcomes, and even the type of the original is open | Counterexample to “recovering a property of the original recovers the event” |
| Z7, symmetry fails | Result $a\prec b$ with $c\prec d$, $c\prec e$, change known | No chain has three elements, but removing $(a,b)$ or $(c,d)$ leaves different types. The last statement of M4 is not a sufficient condition | Counterexample to the converse of that statement |
| Z8, promise about the original | As Z1, with the promise that the original had no relations | Everything is recovered, because the promise supplies $S$. This is A3 in other words | Control for hidden side information |
| Z9, mark or log | N1 and N6 | The outcome is read from the mark, not from the structure | Control for hidden side information |

### Property recovery and event identity

| | Outcome recovered | Outcome not recovered |
| --- | --- | --- |
| Original recovered | Z4 | Identity step with $S=R$ known and $m\ge2$ (A3) |
| Original not recovered, but some of its relations certain | None under A1 or A2, with or without change known: when the result fixes the outcome, by name or up to symmetry, every related pair is covering, and M5 then makes none certain | Z6 |
| Original not recovered, no relation certain | Z1 | Two separate pairs by name (Z5) |

The table concerns result-based recovery (A1 and A2 with the indicated change information), except for the explicitly marked A3 control in the top right. If the outcome itself is supplied under A4 or A6, it is counted as side information and is not recovery from the result. By M3 the two always go together when only $R$ and the fact of change are known by name, and by M4 also up to renaming. They come apart when the fact of change is not known (Z1), or when only some property of the original is asked for (Z6).

**No memory claim.** That two results differ, or that a pair satisfies M5, is a statement about which inputs are compatible with an output under a known rule. It does not say that the structure stores, represents or has access to its past, and nothing here speaks of an internal observer. Access from a horizon belongs to #297 and the order of several steps to #298.

### Coordination with earlier records

- [RCDS-006](investigations/RCDS-006.md) also reads failure of recovery from two inputs with one output. Its linear maps and kernels are not used, and review #89 stays open.
- [RCDS-011](rcds-011-preliminary-definitions.md) uses the same wording for identifiability. Its views, roots and acyclicity candidate are not used.
- [RCDS-012](rcds-012-preliminary-definitions.md) warns that a datum sufficient for the answer may simply carry it. Supplying $r$ or $S$ is that case, and it is counted above. The fact of change alone is not sufficient when $m\ge2$. C0 there is unchanged.

### Claims of Phase 0D and their classification

All are provisional.

| Claim | Class | Basis and limit |
| --- | --- | --- |
| M1 and M3 | Derived from local definitions | Assemble H1 to H5. The covering-pair removal in H3 is Bouc's Lemma 3.4(1), an established result |
| M2 | Derived from local definitions | The closure formula is Dean and Keller, Lemma 1.2. The interval of sources was not located in the passages checked in Phase 0B, which were not searched again for it |
| M4 | Derived from local definitions | Finite carriers only. No source search was made. Similar questions about deleting one edge from a graph are likely to have a literature, and none was opened |
| M5 and M6 | Derived from local definitions | Elementary consequences of M2 and V4. No source search was made |
| Z1 to Z3, Z6, Z7 | Counterexample | Each is stated in full |

**Not claimed.** No novelty is claimed. Nothing here is about spacetime, physical causation, time, memory or agency. Infinite carriers and other rules are not covered.

**Drafting check, not evidence.** The drafting assistant ran a throwaway C# enumeration. On every strict order on one to five named elements (62,058 admissible cases) it compared the fibres in M1, the source intervals and the test in M2, the A2 rows of M3, the equivalence of 2 and 3 in M4, the certain pairs in M5 and the height, width and component bounds in M6 with direct computation. It also compared conditions 1 and 3 of M4 on every isomorphism type with two to eight elements (16,999 types at eight). It found no disagreement. The A3 and A4 rows, the A1 rows without knowledge of change and the minimal-element bound were not computed separately. The code is not in the repository, is not a research artifact and proves nothing for larger carriers. A recorded computation belongs to [#299](https://github.com/cdcavell/RCDS/issues/299).

### Answers to the tasks of #296

| Task | Answer |
| --- | --- |
| Forward map; reconstruction as injectivity up to equivalence; knowing the result against knowing the source | The forward map section, M1, M3 and M4 |
| Collision witnesses and positive controls | Tables 1 and 2 |
| Preserved, erased and conditionally recoverable invariants; side information counted | M5, M6 and the access inventory |
| Structural property against event identity | M4, Z1, Z5, Z6 and the comparison above |
| Reproduction | **None attempted.** No target is selected |

**State after Phase 0D.** RCDS-013 stays Planned and not independently reviewed. No target is selected, nothing is activated, and #297 to #300 are not authorized. #296 is answered on this planning basis only. All earlier dispositions, the seven mathematical and four methodology reviews, #207 and the deferred publication steps are unchanged.

## Phase 0E: access to surviving traces from an observational horizon (issue #297)

**Date:** 2026-12-23. **Planning only; not independently reviewed.** The maintainer instructed work on [#297](https://github.com/cdcavell/RCDS/issues/297) on 2026-12-23, after [PR #306](https://github.com/cdcavell/RCDS/pull/306) merged.

**Dependency not met.** #297 depends on the prior applicable phases, and no target has been selected or activated: [Revise/defer](#maintainer-decision-revisedefer-issue-294) stands. The maintainer chose planning only for #295. This section reads the instruction for #297 on the same basis, as Phase 0D did for #296, and says so here because the choice was not restated. It uses D1 to D8 as merged and adds one definition, D11. It creates no proof obligation, selects neither $B_{13}$ nor $Q_{13}$ and authorizes nothing in #298 to #300.

**Result in brief.**

- **A genuine change $(x,y)$ is visible exactly to the elements at or after $y$.** So $y$ always sees it and $x$ never does (Y2).
- **From a single horizon in a structure of three or more elements, the result alone never identifies the outcome or the original**, even when it is known that something changed (Y3). The full result sometimes does. A family of horizons can restore what each member loses (X2).
- Whether a visible relation certainly belonged to the original can be decided inside the horizon, with the same answer as from the full result. No relation outside the horizon is ever certain (Y4).
- **If the reading from before the step is also kept and the two readings differ, the outcome is recovered** (Y5). The kept reading is side information. The final structure does not supply it.
- A relation can become newly visible without being new. Accessibility and retention are different things (Y5, X5).
- The arguments are short and elementary. The [concern that the topic is an exercise](#stop-gate-and-recommendation) is not reduced.

### Observer locus and observation signatures

**D11, observer family and reading.** Fix the carrier $U$ with $n$ elements. An *observer locus* is a marked element $h\in U$, and an *observer family* is a nonempty set $H\subseteq U$ of marked elements. The family is declared before any realization and may not depend on $S$, $r$ or the result. Write $\mathord{\downarrow}H$ for the union of the sets $\mathord{\downarrow}h$ with $h\in H$. The *reading* $O_H(S)$ is the set $\mathord{\downarrow}H$ with the order inherited from $S$ and the marks $H$. For $H=\{h\}$ this is $O_h$ of D8, which is unchanged.

| Signature | Input | Output | Equality |
| --- | --- | --- | --- |
| $O_h$, single and named | A structure on $U$ | $\mathord{\downarrow}h$, its order and the mark | Same set, same order |
| $O_H$, joint and named | A structure on $U$ | $\mathord{\downarrow}H$, its order and the marks | Same set, same order |
| Unnamed single reading | A structure on $U$ | $O_h$ up to isomorphism | An order isomorphism that matches the marks |
| Separate unnamed readings | A structure on $U$ | One unnamed single reading for each $h\in H$ | Each reading matched on its own (X9) |

Two structures are *observationally equivalent* for $H$ when their readings are equal. Unless stated otherwise readings are named.

**What is internal here and what is not.**

- The reading commutes with renaming: $O_{\phi H}(\phi S)=\phi\,O_H(S)$. The reading therefore satisfies the analogue of D6's equivariance requirement, with the declared family transported along the renaming. The choice of mark is external: the structure does not select $h$, and D11 supplies it.
- “Observer” means a marked element and nothing more. No claim is made that $h$ knows, stores or computes its reading. Recovery statements are about a decoder that receives the reading.
- The decoder also knows $U$, by the named convention. That is information from outside the horizon. The reading does not show whether $\mathord{\downarrow}H$ is all of $U$, so an observer without $U$ could not tell whether it sees the whole structure. Statements that use $U$ are marked below.
- Reading the past set $\mathord{\downarrow}h$ is a choice. With $\mathord{\uparrow}h$ instead, reversing every order turns each statement into its mirror image: a change is then visible exactly when $h\preceq x$, so $x$ sees it and $y$ does not.

**Access rows.** These complete the row left open in the [Phase 0D inventory](#information-access-inventory).

| Access | Side information counted | Original $S$ | Outcome $r$ | Whether it changed |
| --- | --- | --- | --- | --- |
| A5, reading of the result | $H$ and $U$ | Never | Exactly in the two cases of Y3, part 2 (also without change known) | Never |
| A5 with change known | $H$, $U$ and “the structure changed” | Exactly in the two cases of Y3 | In the same two cases | Supplied |
| A7, readings before and after, different | $H$, $U$ and the kept reading $O_H(S)$ | On $\mathord{\downarrow}H$ of the result; all of $S$ exactly when that set is $U$ | Always | Always |
| A7, readings before and after, equal | As above | Y5, part 4 | Y5, part 4 | Only that nothing changed, exactly when $\mathord{\downarrow}H=U$ |

### Horizon propositions

**Notation.** $R=T(S,r)$ with $r=(x,y)$. For the reading $\omega=O_H(R)$, write $D=\mathord{\downarrow}H$ in $R$, $K(\omega)$ for the covering pairs of $\omega$, and $\overline D=U\setminus D$ for the elements outside. Since $D$ contains everything before each of its elements, a pair of $R$ is in $\omega$ exactly when its second entry is in $D$. Everything between two elements of $D$ is also in $D$, so $K(\omega)$ consists of the covering pairs of $R$ whose second entry is in $D$.

**Y1, equal structures and equal readings.** Let $R$ and $R'$ be structures on $U$.

1. $O_H(R)=O_H(R')$ exactly when every element of $\mathord{\downarrow}H$ in $R$ has the same predecessors in $R$ and in $R'$.
2. The joint named reading and the list of single named readings $O_h$, $h\in H$, determine each other.
3. $R$ is the only structure on $U$ with its reading exactly when $\mathord{\downarrow}H=U$ in $R$, that is, when $H$ contains every maximal element of $R$.
4. For $n\ge2$, $O_H$ separates all structures on $U$ exactly when $H=U$.

*Proof.* Part 1: equal readings give equal predecessors, because all predecessors of an element of $D$ are in $D$. Conversely, if the predecessors agree on $D$, then each $h\in H$ has the same past in both, so the two sets are equal and carry the same order. Part 2: a pair with second entry in $D$ has that entry in some $\mathord{\downarrow}h$, and then the pair is in $O_h$. Part 3: if $\overline D$ is empty, use part 1. If $g\in\overline D$, the order $\omega$ with nothing else related and the same order with every element of $\mathord{\downarrow}h$ placed before $g$, for one $h\in H$, have the same reading and differ. Every element lies at or before a maximal one, which gives the last form. Part 4: the order with no relations has every element maximal. ∎ Y1 concerns separation on all structures, not only those that can result from a single admissible realization. For example, with $U=\{h,g\}$, $H=\{h\}$ and $D=\{h\}$, the only possible single-step result with that reading is $h\prec g$ (the order with no relations is excluded by M1), although $D\ne U$.

**Y2, when a step changes the reading.** Let $(x,y)$ be admissible for $S$, and let $D_0=\mathord{\downarrow}H$ in $S$.

1. $O_H(R)\ne O_H(S)$ exactly when the step changes $S$ and $y\in D_0$. For one mark this is H6.
2. Then $D=D_0\cup\mathord{\downarrow}x$ in $S$. The set seen grows exactly when $x\notin D_0$. Otherwise only the order on it changes. It never shrinks.
3. Among single observers, those who see a genuine change are exactly the elements of $\mathord{\uparrow}y$ in $S$ (the same set in $R$, since no new pair can start at $y$). This includes $y$ and excludes $x$, so no genuine change is seen by every element or by none.
4. The same steps are visible in unnamed single readings.

*Proof.* Every new pair $(u,v)$ has $y\preceq v$. If $y\notin D_0$, no such $v$ is in $D_0$, so no element of $D_0$ gains a predecessor and Y1 applies. If $y\in D_0$ and the step changes $S$, then $x$ is a new predecessor of $y$. This proves part 1. For part 2, the elements that gain predecessors gain members of $\mathord{\downarrow}x$, and $y\in D_0$ gains all of them that it lacked. Part 3 is part 1 for $H=\{h\}$, with $x\notin\mathord{\uparrow}y$ by D3. For part 4, a visible change adds pairs to the reading and removes none, so the finite number of related pairs in it grows. ∎

**Y3, what the reading of the result says about the outcome.** Let $\omega$ be the reading of a result.

1. With change known, the possible tokens are exactly the pairs in $K(\omega)$ and all pairs $(u,v)$ with $v\in\overline D$ and $u\ne v$. There are $\lvert K(\omega)\rvert+\lvert\overline D\rvert(n-1)$ of them.
2. So with change known the outcome is recoverable exactly when either $\overline D$ is empty and $R$ has a single related pair, or $n=2$ and $\overline D$ is not empty. The original is recoverable in the same cases, and it is then the order with no relations.
3. For one mark both cases have $n=2$. Hence for $n\ge3$ no single horizon recovers the outcome or the original.
4. Without change known, the possible tokens are the related pairs of $\omega$ and all pairs $(u,v)$ with $v\in\overline D$ and $u\ne v$. Neither the original nor the fact of change is ever recoverable. The count is $\lvert\omega\rvert+\lvert\overline D\rvert(n-1)$, where $\lvert\omega\rvert$ counts related pairs. It equals one in exactly the two cases of part 2.
5. With change known, it is certain that the change was inside the horizon ($y\in D$, equivalently $y\in D_0$ by Y2) exactly when $\overline D$ is empty, and certain that it was not exactly when $\omega$ has no related pair.

*Proof.* *A construction.* For $v\in\overline D$ and $u\ne v$, let $R_{uv}$ consist of $\omega$ and the pairs $(w,v)$ with $w=u$ or $w\prec u$ in $\omega$. Nothing in $\omega$ involves $v$, so this is a strict order. No element of $D$ gains a predecessor, so its reading is $\omega$. The pair $(u,v)$ is covering in it, because every other predecessor of $v$ is before $u$.

*Part 1.* By H2 a token that changed the structure is a covering pair of some result with reading $\omega$. If its second entry is in $D$ it is in $K(\omega)$; otherwise it is of the second kind. Conversely, H3 applies to the order $\omega$ itself for a pair in $K(\omega)$, and to $R_{uv}$ for the others. *Part 2.* The count is one exactly when $\overline D$ is empty and $\lvert K(\omega)\rvert=1$, or when $\lvert\overline D\rvert(n-1)=1$ and $K(\omega)$ is empty. A single covering pair generates only itself, and for $n=2$ with $\overline D$ not empty, $D$ has one element. In both cases the only changed original has no relations. Otherwise there are two different originals. If $\overline D$ is empty, use M3. If $\overline D$ is not empty and $\omega$ has a covering pair $k$, then $\omega\setminus\{k\}$ is one, and $\omega$ itself is another, by the step $(u,v)$ with $v\in\overline D$ and $u$ minimal in $\omega$. If $\omega$ has no related pair and $n\ge3$, take $v\in\overline D$ and two further elements $u,w$. The order with only $(u,v)$ and $(w,v)$ has reading $\omega$, and removing either pair gives two different originals. *Part 3.* If $\overline D$ is empty for one mark $h$, every other element is before $h$, so a single related pair means $n=2$. *Part 4.* The identity steps on results with reading $\omega$ add exactly the related pairs of those results; those with second entry in $D$ are in $\omega$, and the others are of the second kind. For $R$ itself both an identity step and a genuine step are possible (M1), with different originals. *Part 5* follows from part 1, since $\omega$ has a covering pair exactly when it has a related pair. ∎

**Y4, certain relations of the original.** Let $\omega$ be the reading of a result, and let $u\ne v$.

1. $(u,v)$ was certainly related in the original exactly when it is in $\omega$ and no covering pair lies on every cover chain from $u$ to $v$. For pairs with $v\in D$ this is the same answer as M5 gives from the full result. For $v\in\overline D$ it is never certain, whatever the full result shows. Knowing that a change occurred does not alter this.
2. $(u,v)$ was certainly unrelated in that direction exactly when $v\in D$ and $(u,v)$ is not in $\omega$. With change known this also holds, except in the cases of Y3, part 2, where the original is known to have no relations.

*Proof.* Part 1: for $v\in D$, every cover chain from $u$ to $v$ lies in $D$, so all results with reading $\omega$ have the same ones, and M5 applies to each of them. If the condition fails, M5 for $R$ gives a source of $R$, and in its proof a changed one, without the pair. For $v\in\overline D$ take the order $\omega$ with nothing else related if $\omega$ has a related pair, and otherwise an order whose only pair is $(h,g)$ with $h\in D$ and $g\in\overline D$. It is a result with reading $\omega$. In the first case each of its sources lacks $(u,v)$, and one of them is changed. In the second its changed source has no relations. Part 2: a source is contained in its result, which settles $v\in D$ in one direction. If $(u,v)$ is in $\omega$ or $v\in\overline D$, some result with reading $\omega$ contains it, namely $R$ or $R_{uv}$, and an identity step has that result as its source. With change known, M5 gives a changed source containing the pair as soon as the result has two related pairs. If $(u,v)$ is the only pair of $\omega$ and $\overline D$ is not empty, any $R_{u'v'}$ with $v'\in\overline D$ has two. If $v\in\overline D$, $n\ge3$ and $R_{uv}$ has only one, add $(w,v)$ for a third element $w$. Then $\omega$ has no related pair and the enlarged relation is an order with reading $\omega$. If $\overline D$ is empty, $R$ is the only result, and the exception is a result with one pair. ∎

**Y5, the readings before and after.** Suppose the decoder has both $\omega_0=O_H(S)$ and $\omega=O_H(R)$, with $D_0$ and $D$ the sets they show.

1. *New to the view and new in the structure.* Let $(u,v)$ be in $\omega$ and not in $\omega_0$. If $v\in D_0$, the step created it. If $v\notin D_0$, it was already related in $S$ and has only become visible.
2. *Outcome.* If $\omega\ne\omega_0$, the token is recovered. It is the only created pair $(x,y)$ in $\omega$ for which every created pair $(u,v)$ in $\omega$ satisfies $u\preceq x$ and $y\preceq v$ in the order inherited by $\omega$.
3. *Original.* If $\omega\ne\omega_0$, the order of $S$ on $D$ is recovered by removing the created pairs from $\omega$. This includes elements of $D$ that were outside the horizon before. All of $S$ is recovered exactly when $D=U$.
4. *No visible difference.* If $\omega=\omega_0$, an identity step is always possible. A genuine change is possible exactly when $\overline D$ is not empty, and its possible tokens are then all pairs $(u,v)$ with $v\in\overline D$ and $u\ne v$. With a genuine change known, the outcome and the original are recoverable exactly when $n=2$. If $\overline D$ is empty, then $S=R$ and the token may be any related pair of $R$. If $\overline D$ is not empty and change is not known, the possible tokens are the related pairs of $\omega$ and all pairs $(u,v)$ with $v\in\overline D$ and $u\ne v$.

*Proof.* Part 1: $\omega_0$ shows all predecessors in $S$ of an element of $D_0$. If $v\in D\setminus D_0$, then $v\preceq x$ by Y2, and a created pair would need $y\preceq v\preceq x$, against D3. Part 2: by Y2, $y\in D_0$, so $(x,y)$ is created and in $\omega$. All created pairs are in $\mathord{\downarrow}x\times\mathord{\uparrow}y$. Since $S\subseteq R$, the actual token satisfies the stated inequalities in the final reading. If two created pairs satisfied the property in that reading, each would bound the other in the reflexive order of $R$, hence they would coincide by antisymmetry. Part 1 lets the decoder identify the created pairs, and the comparisons are all made in the supplied final reading. Part 3: a pair of $\omega$ is either created or in $S$, and the elements of $D$ have no other predecessors in $S$. If $g\in\overline D$, let $S'$ agree with $S$ on $D$ and have no other relations, and let $S''$ be $S'$ with $\mathord{\downarrow}h$ taken in $S'$ and placed before $g$, for one $h\in H$. The token is admissible for both. Both give the readings $\omega_0$ and $\omega$, because these depend only on the predecessors of elements of $D$. Part 4: if $\omega=\omega_0$, then $r$ is an identity step or has $y\notin D_0$, by Y2. If $\overline D$ is empty, $S=R$. Otherwise, for $v\in\overline D$ and $u\ne v$ the order $\omega_0$ with nothing else related admits $(u,v)$ as a genuine and invisible step. An identity step on $R$ is always possible by M1, and it leaves the reading as it is. The number of possible tokens is $\lvert\overline D\rvert(n-1)$, which is one only for $n=2$, and then a changed $S$ has no relations. The last two statements list the tokens of identity steps, as in Y3, part 4. For $n\ge3$ there are two originals. One is $\omega_0$ with nothing else related. The other is an order $R_{uv}$ built from $\omega_0$ with $v\in\overline D$ and $u$ minimal. It has the same reading, and any third element $w$ gives it a genuine invisible step. Since $u$ is the only predecessor of $v$ and $v$ precedes nothing, $w$ and $v$ are unrelated, and $(w,v)$ is such a step because $v\in\overline D$. ∎

*Which statements use the carrier.* Y4, part 1, for visible pairs and Y5, parts 1 to 3 except its last sentence, use only the readings. The count in Y3, every condition that $\overline D$ is empty, and Y5, part 4, also use $U$.

### Recoverable from the full result and recoverable from a horizon

The reading is a function of the full result. So with the same side information, whatever is recoverable from $O_H(R)$ is recoverable from $R$. There is no genuine converse: a horizon never adds information. X5 and X8 look like converses, and in each the extra information comes from elsewhere.

| Question about a result $R$ | From $R$ | From $O_h(R)$ | Do they differ? |
| --- | --- | --- | --- |
| Which original, or did it change? | Never (M3) | Never (Y3) | No |
| Outcome or original, change known | Exactly when $R$ has one related pair | For $n\ge3$, never | **Yes** (X2) |
| Was $(u,v)$ certainly in the original, $v\preceq h$? | M5 | The same test, inside the horizon | No |
| Was $(u,v)$ certainly in the original, not $v\preceq h$? | M5 | Never | **Yes** (X4) |
| Was $(u,v)$ certainly not in the original? | Exactly when it is not related in $R$ | Exactly when it is not related in $R$ and $v\preceq h$ | **Yes** (X1) |

The last row assumes that change is not supplied.

### Table 3: separation, non-separation and update witnesses

| Witness | Case | What it shows | Classification |
| --- | --- | --- | --- |
| X1, one horizon separates and another does not | Results $a\prec b$ with $c$ unrelated, and the chain $a\prec b\prec c$ | $O_b$ is equal for both and $O_c$ differs. $R\ne R'$ does not imply $O_b(R)\ne O_b(R')$. In the first result $(b,c)$ was certainly not in the original, and $b$ cannot tell | Counterexample to “different structures are different to every observer” |
| X2, recoverable in full, by neither horizon alone, jointly again | Result $a\prec b$ with $c$ unrelated, change known (E5) | From $R$: the outcome is $(a,b)$ and the original has no relations. From $b$, which sees the whole change: also $(a,c)$ and $(b,c)$ are possible outcomes. From $c$: four outcomes. From $H=\{b,c\}$: recovered | Counterexample to “recoverable from the result implies recoverable from a horizon”; positive control for a family |
| X3, a horizon that loses nothing | The chain, $h=c$ | $\mathord{\downarrow}c=U$, so the reading is the whole result. The outcome is still not recoverable, as in Table 1. The loss is in the result and not in the horizon | Example, derived from local definitions |
| X4, a certain trace out of reach | Result of Z6 with $a\prec d$ certain; $h=d$ and $h=b$ | $d$ can decide that $a\prec d$ was in the original. From $b$ nothing about $d$ is visible, so the same trace survives and is not accessible | Counterexample to “survival implies accessibility” |
| X5, newly visible and not new | $a\prec b$ with $r=(b,c)$, $h=c$ (E2) | Before: $c$ alone. After: the chain. $(a,c)$ and $(b,c)$ are created; $(a,b)$ was there and has only become visible. With both readings the outcome and the original are recovered, which the full result alone does not allow. The kept reading makes the difference | Counterexample to “newly accessible implies newly created”; control for hidden side information |
| X6, change without update | No relations with $(a,b)$, or $a\prec b$ with $(a,b)$; $h=c$ | $c$ reads $c$ alone before and after in both cases. An unchanged reading does not show that nothing happened | Counterexample to “no update implies no change” |
| X7, update without a larger horizon | $a\prec c$, $b\prec c$ with $r=(a,b)$, $h=c$ | The set seen stays $\{a,b,c\}$ and its order changes | Example, derived from local definitions |
| X8, mark chosen by the outcome | The chain, change known, with the mark declared to be the second entry of the token | The mark alone decides between $(a,b)$ and $(b,c)$, which the unmarked result leaves open. D11 excludes such marks | Control for hidden answer encoding |
| X9, separate unnamed readings do not combine | On $\{c,d,g,h\}$: $c\prec g$, $c\prec h$; or $c\prec g$, $d\prec h$; marks $g$ and $h$ | Each mark reads a two-element chain in both structures. The joint reading distinguishes them even up to isomorphism, since the first union has three elements and the second four. Y1, part 2, needs names | Counterexample to Y1, part 2, for unnamed readings |
| X10, no horizon helps | E2 and E3 | The result is the same, so every reading of it is the same for every $H$, and the outcomes differ | Example, derived from local definitions |

### Updates, accessibility and retention

Four statements about a related pair are kept apart.

1. *Survival:* it was in $S$ and is in $R$. In this class every pair of $S$ survives (V4). What is lost is the distinction between old and created pairs.
2. *Accessibility:* it is in $O_H(R)$.
3. *Certainty:* every original compatible with what is supplied contains it.
4. *Retention of a reading:* $O_H(S)$ itself is still available after the step. D4 does not provide this. It is an assumption of access A7.

A pair may survive and be inaccessible (X4), be accessible and not certain (any covering pair), or become accessible without any change to it (X5). An update is a comparison of two readings, so noticing one presupposes retention. The final reading alone never shows that an update took place (Y3, part 4). Nothing here shows that a structure or an observer has memory.

### Overlap audit

**RCDS-006.** That record concerns linear maps on a finite-dimensional real vector space. It excludes the set-theoretic parallel and does not use *horizon* as a mathematical term. The table says what carries over. Nothing is imported as a premise and nothing is added to that record.

| [RCDS-006](investigations/RCDS-006.md) item | Counterpart here | Compatible? |
| --- | --- | --- |
| D1, vector space $V$ | The finite set of strict orders on $U$ | No. It has no addition used here |
| D2, linear maps $T_i$ | $O_h$ for $h\in U$ | Only as a family of functions on one domain. Which pairs $O_h$ shows depends on the structure |
| D3, joint map $T_J$ | $O_H$ | Yes in form: equality is componentwise, by Y1, part 2, for named readings. $H$ is nonempty here |
| D4, common kernel | None | No. The sets of structures with equal readings are used directly |
| D5, exact distinguishability | Injectivity on a stated domain | Yes, as a general notion, restated locally |
| P1 and P2, kernel criterion and finite reduction | None | Not applicable. $U$ is finite, and by Y1, part 4, separating all structures needs every mark, so no smaller family suffices |
| P3, joint separation without single separation | X2 and Y1 show the same pattern | Similar in form only; shown here directly |

Review #89 stays open and does not bear on this section.

**RCDS-011.** Its readings are rooted views of port-labeled graphs, compared up to isomorphism, with no vertex names and no known size. Here names and carrier are supplied, which is much stronger access, and the relation is an order. Its warning that equal readings need not come from equal models applies in the same general form (Y1). Its views, classes, acyclicity candidate and choice of root are not used. Revise/defer and review #276 are unchanged.

**RCDS-012.** Its question was whether a baseline suffices and what an added datum carries. The kept reading in A7 is such a datum. By Y5, when it differs from the later reading, the two together fix the outcome. This is counted as side information and is not evidence for a further ingredient. C0 is unchanged, and its premises are not used.

**Not a physical horizon.** $\mathord{\downarrow}h$ is a set of elements of a finite order. There is no spacetime, signal, surface or initial data here, so it is not a Cauchy horizon, an event horizon or a model of either.

### Claims of Phase 0E and their classification

All are provisional.

| Claim | Class | Basis and limit |
| --- | --- | --- |
| Y1 and Y2 | Derived from local definitions | Unfold D4, D8 and D11. Y2, part 1, extends H6 to families |
| Y3 and Y4 | Derived from local definitions | Assemble M1, M3 and M5 with one construction. Named comparison only |
| Y5 | Derived from local definitions | Extends H5 from the full original to a reading of it. Needs the kept reading |
| X1, X2, X4 to X6, X9 | Counterexample | Each is stated in full |

**Not claimed.** No source search was made for this section, so nothing is said about whether these statements are known, and no novelty is claimed. Recovery from unnamed readings is not settled beyond Y2, part 4, and X9. Infinite carriers, other rules and other shapes of horizon are not covered, except for the mirror image noted under D11. Several steps belong to #298.

**Drafting check, not evidence.** The drafting assistant ran a throwaway C# enumeration of every admissible case on one to five named elements (62,058 cases, 36,748 of them genuine changes) with every observer family $H$. It compared Y1, part 3, Y2, parts 1 and 2 and the growth in part 4, Y3, parts 1, 2 and 4, Y4 and Y5 with direct computation and found no disagreement. The remaining parts and the unnamed comparison were not computed separately. The code is not in the repository, is not a research artifact and proves nothing for larger carriers. A recorded computation belongs to [#299](https://github.com/cdcavell/RCDS/issues/299).

### Answers to the tasks of #297

| Task | Answer |
| --- | --- |
| Observer locus, observation function, families and joint observations | D11 and the signature table |
| Equality of final structures against observational equivalence; full recovery without local recovery; converse controls | Y1, Y3, Y4, the comparison table, X1 to X4; converse controls X5 and X8 |
| RCDS-006 definitions only with a compatibility mapping; no global self-view; no Cauchy horizon | Overlap audit and the notes under D11 |
| Observational updates without equating accessibility with retention | Y2, Y5, X5 to X7 and the four statements above |
| Reproduction | **None attempted.** No target is selected |

**State after Phase 0E.** RCDS-013 stays Planned and not independently reviewed. No target is selected, nothing is activated, and #298 to #300 are not authorized. #297 is answered on this planning basis only. All earlier dispositions, the seven mathematical and four methodology reviews, #207 and the deferred publication steps are unchanged.

## Phase 0F: reconstructing event order and path (issue #298)

**Date:** 2026-12-23. **Planning only; not independently reviewed.** The maintainer instructed work on [#298](https://github.com/cdcavell/RCDS/issues/298) on 2026-12-23, after [PR #307](https://github.com/cdcavell/RCDS/pull/307) merged.

**Dependency not met.** #298 depends on the prior applicable phases, and no target has been selected or activated: [Revise/defer](#maintainer-decision-revisedefer-issue-294) stands. The maintainer chose planning only for #295. This section reads the instruction for #298 on the same basis, as Phases 0D and 0E did, and says so here because the choice was not restated. It uses D1 to D10 as merged and adds one definition, D12. It creates no proof obligation, selects neither $B_{13}$ nor $Q_{13}$ and authorizes nothing in #299 or #300. Its propositions continue the local series L1 and L2, which Phase 0B set aside for this issue.

**Result in brief.**

- **Under the rule $T$ the order of the steps never affects the result.** Eligibility and result depend only on which tokens occur (L3). If identity steps are allowed, no precedence between distinct tokens can be recovered, even from the start and the multiset of tokens without positions (L5).
- **Order becomes partly recoverable only through the promise that every step changed the structure.** With the start and the set of tokens known, $p$ certainly came before $q$ exactly when $q$ alone would already have forced $p$ (L7). That promise is side information. The result does not show it.
- From the two endpoints, the number of steps and the set of tokens are recoverable under the same condition, and the full order almost never is (L8).
- **From the result alone, no precedence between two tokens is ever certain** (L9).
- A known deterministic selection rule recovers the history from a known start, but not from the result alone (L10).
- The arguments are short and elementary. The [concern that the topic is an exercise](#stop-gate-and-recommendation) is not reduced. **Nothing here derives time or shows that time emerges.**

### Typed composition

**D12, step map and composition.** For an ordered pair $r$ of distinct elements of $U$, the *step map* $T_r$ is the partial map $S\mapsto T(S,r)$ on the orders on $U$. Its domain is the set of $S$ with $\mathrm{Adm}(S,r)$. The composition $T_{r_2}\circ T_{r_1}$ is defined at $S$ exactly when $\mathrm{Adm}(S,r_1)$ and $\mathrm{Adm}(T(S,r_1),r_2)$ both hold. So $r_2$ is tested on the intermediate structure and not on $S$. A *history* from $S$ is a finite sequence $r_1,\ldots,r_n$ whose composition is defined at $S$. It is *genuine* when every step changes the structure, as in D9. The empty sequence is allowed, with the identity map as its composition and result $S$.

*No clock.* The index $i$ is the position in the composition and nothing else. It has no duration, date or physical reading, and it is not part of any stage. “Before” and “after” for tokens mean a smaller or larger position.

**Four quantities to recover.** The total order determines the multiset of tokens, and the multiset determines the length.

| Quantity | Meaning |
| --- | --- |
| Length | The number $n$ of steps |
| Multiset of tokens | Which tokens occur and how often, without positions. In a genuine history no token repeats, because a realized pair stays related, so this is a set |
| Partial order | The precedences shared by all histories that agree with everything supplied |
| Total order | The full sequence |

The partial order is not a function of one history alone. It is what remains certain about the total order once the access is fixed. When the possible token sets vary, a stated precedence between $p$ and $q$ is conditional on both occurring, and is asserted only if at least one compatible history contains both. This is distinct from knowing that either token actually occurred.

### Composition propositions

**Notation.** For a set $A$ of ordered pairs, $S\cup A$ is *acyclic* when it has no directed cycle, counting a pair $(u,u)$ as a cycle. Then $S\vee A$ denotes its transitive closure, the smallest strict order that contains $S$ and $A$. For orders $S\subseteq R$, $D=D(S,R)$ and $K=K(S,R)$ are the new and essential pairs of $Q_{13}$, and $m$ is the number of related pairs of $R$. Comparison is named unless stated otherwise.

**L3, eligibility and result ignore order.** A sequence $r_1,\ldots,r_n$ is a history from $S$ if and only if $S\cup\{r_1,\ldots,r_n\}$ is acyclic, and its result is then $S\vee\{r_1,\ldots,r_n\}$. Hence every rearrangement of a history is a history with the same result, $T_r\circ T_s=T_s\circ T_r$ as partial maps, and $T_r\circ T_r=T_r$.

*Proof.* Induct on $n$. Let the stage after $n-1$ steps be $C=S\vee\{r_1,\ldots,r_{n-1}\}$. By V1, $r_n$ is admissible at $C$ exactly when some strict order contains $C$ and $r_n$, and the result is then the smallest one. A strict order contains $C$ and $r_n$ exactly when it contains $S$ and all $n$ tokens, and such an order exists exactly when $S\cup\{r_1,\ldots,r_n\}$ is acyclic. If an earlier step was not admissible, there is a cycle already. The condition and the result mention only the set of tokens. ∎ This extends H7 from two tokens to any number.

**L4, two genuine steps.** Let $r\ne s$ be unrelated pairs of $S$ with $S\cup\{r,s\}$ acyclic.

1. “$r$, then $s$” is genuine exactly when $s\notin T(S,r)$. At least one of the two orders is genuine.
2. If both are genuine they have the same result. So genuine steps can fail to commute only because one order is not genuine, never because the results differ.
3. No nonempty genuine history returns to its start, so no stage occurs twice.

*Proof.* Part 1: the second step changes the structure exactly when its pair is still unrelated. If $s\in T(S,r)$ and $r\in T(S,s)$, the argument of H5 gives $r=s$. Part 2 is L3. Part 3: every genuine step enlarges the finite relation. ∎

**L5, histories that may contain identity steps.** Let $S\subseteq R$ and let $R$ have at least one related pair.

1. The histories from $S$ to $R$ are exactly the sequences whose set of tokens contains $K$ and is contained in $R$.
2. From $S$ and $R$ the length is never recoverable: every $n\ge\lvert K\rvert$ occurs. The pairs that certainly occur as tokens are exactly those of $K$.
3. From $S$ and the multiset of tokens, every arrangement is possible. The order is recoverable exactly when at most one distinct token occurs.

*Proof.* Part 1: by L3 the tokens lie in $R$ and, with $S$, generate $R$. A set of pairs of $R$ generates $R$ together with $S$ exactly when it contains $K$, because a covering pair of $R$ must be in any generating set and the covering pairs generate $R$. Part 2: arrange $K$ and add any number of identity steps, using a related pair of $R$, after it. Part 3 is L3. ∎

**L6, which token sets occur.** Let $A$ be a set of pairs that are not related in $S$, with $S\cup A$ acyclic, and let $C=S\vee A$.

1. Some genuine history from $S$ has exactly the tokens $A$, each once. The possible last tokens of such histories are exactly the members of $K(S,C)$.
2. For orders $S\subseteq R$, the token sets of the genuine histories from $S$ to $R$ are exactly the sets $A$ with $K\subseteq A\subseteq D$. There are $2^{\lvert D\rvert-\lvert K\rvert}$ of them.

*Proof.* Part 1: induct on $\lvert A\rvert$. The empty case is clear. If $A$ is not empty then $C\ne S$, and $K(S,C)$ is not empty because the covering pairs of $C$ generate $C$. As in L5, $K(S,C)\subseteq A$. Take $k\in K(S,C)$. By H3, $C\setminus\{k\}$ is an order. It contains $S$ and $A\setminus\{k\}$, so $k\notin S\vee(A\setminus\{k\})$. By induction there is a genuine history with tokens $A\setminus\{k\}$, and $k$ can follow it. By H2 a last token is a covering pair of $C$, and it is not in $S$. Part 2: tokens of a genuine history are new pairs, and they contain $K$ by J1. Conversely, if $K\subseteq A\subseteq D$ then $S\vee A=R$, and part 1 applies. ∎

**L7, the forced order.** For distinct pairs $p,q$ not related in $S$, say that $q$ *forces* $p$ at $S$ when $p\in T(S,q)$, with $q$ admissible at $S$. For $p=(u,v)$ and $q=(x,y)$ this means $u\preceq x$ and $y\preceq v$ in $S$. On any set $A$ as in L6, the precedence relation defined by $p<_{F}q$ if $q$ forces $p$ is a strict partial order, computed from $S$ alone.

1. *Start and token set known.* The token $p$ comes before $q$ in every genuine history from $S$ with token set $A$ if and only if $q$ forces $p$.
2. So the recoverable partial order is exactly the forced order on $A$, and the total order is recoverable exactly when the forced order on $A$ is total, that is, when $A$ is nested in the sense of $Q_{13}$.
3. *Endpoints known.* Let $p,q\in D$ be distinct. The token $p$ comes before $q$ in every genuine history from $S$ to $R$ that uses both if and only if $q$ forces $p$. Such histories exist by L6 for $A=K\cup\{p,q\}$.

*Proof.* The coordinates are D4 together with $p\notin S$. Transitivity is transitivity of $\preceq$, and two pairs that force each other are equal by H5. Part 1: if $q$ forces $p$ and $q$ comes first, then $p$ is related at every later stage and its step is not genuine. For the converse, suppose $q$ does not force $p$. We find a genuine history with tokens $A$ and $q$ before $p$, by induction on $\lvert A\rvert$. Let $C=S\vee A$. If $p\in K(S,C)$, let $p$ be last, by L6. Otherwise, if $K(S,C)$ contains some $k\ne q$, let $k$ be last and apply the induction hypothesis to $A\setminus\{k\}$. The remaining case is $K(S,C)=\{q\}$. Then $C=T(S,q)$, which contains $p$, against the assumption. Part 2: the certain precedences are those of part 1. If every two members are comparable, only one sequence is possible. If two are not, both of their orders occur. Part 3: one direction is as in part 1. For the other, apply part 1 to $A=K\cup\{p,q\}$, which L6 allows. ∎

*The forced order is not the whole constraint.* It lists what is certain about pairs of tokens. An arrangement that respects it need not be genuine, because two tokens together may force a third that neither forces alone (PW5). Which sets $A$ admit all arrangements that respect the forced order is not settled here.

**L8, recovery from a known start.** For genuine histories from $S$ to $R$:

1. From $S$ and $R$, the following are equivalent: the length is recoverable; the token set is recoverable; $D=K$.
2. From $S$, $R$ and $n$, the token set is recoverable exactly when $n=\lvert K\rvert$ or $n=\lvert D\rvert$.
3. The total order is recoverable from $S$ and $R$ exactly when $\lvert D\rvert\le1$, and from $S$, $R$ and $n$ exactly when $n\le1$, or $n=\lvert D\rvert$ and $D$ is nested.

*Proof.* Parts 1 and 2 count the sets in L6, part 2: every size from $\lvert K\rvert$ to $\lvert D\rvert$ occurs, and size $n$ occurs once exactly at the two ends. Part 3: the total order fixes the token set, so L7 applies to the only possible set. Two members of $K$ never force each other, since a pair forced by another pair of $R$ is not covering in $R$. So $K$ is nested only if $\lvert K\rvert\le1$. For $n=\lvert K\rvert$ this gives $n\le1$, and for $n=\lvert D\rvert$ it gives the nested condition. Conversely, for $n\le1$ the token set is empty or, by J1, the single member of $K$. Without $n$, part 1 requires $D=K$, and then $\lvert D\rvert\le1$. ∎ Part 3 restates parts 1 and 2 of $Q_{13}$. L6 and L7 give a second and shorter route to J2 to J4. It was written by the same kind of drafting assistant and is not an independent review of them.

**L9, unknown start.** Suppose only $R$ is supplied, and that the history was genuine with at least one step. Then $m\ge1$.

1. The possible lengths are exactly $1,\ldots,m$. For each of them, every covering pair of $R$ is a possible last token.
2. The start, the length, the token set and the total order are each recoverable exactly when $m=1$.
3. If $n$ is also supplied, the start and the token set are each recoverable exactly when $n=m$; the start then has no relations. The total order is still recoverable only when $m=1$.
4. For distinct related pairs $p,q$ of $R$, some genuine history to $R$ has $q$ before $p$. So no precedence is ever certain.

If the empty history is also possible, the start $R$ and the length $0$ are always possible. For $m\ge1$ the start, length, token set and full sequence are all undetermined. If $R$ has no relations, only the empty history is possible.

*Proof.* Part 1: each step adds a pair, so $n\le m$. For $1\le n\le m$ and a covering pair $k$, remove $k$ and then remove covering pairs one at a time (H3) until $m-n$ pairs are left. Reversed, this is a genuine history of length $n$ with last token $k$. Part 2: for $m=1$ the only genuine history is the one step from no relations. For $m\ge2$ there are at least two covering pairs, so the total order is open. The lengths $1$ and $m$ both occur, and one-step histories already have two starts and two token sets (M3). Part 3: if $n=m$, every step adds one pair, the start has no relations and all $m$ pairs are tokens. The last token is still open if $m\ge2$. Let $n<m$. For any related pair $p$ of $R$, the order with only $p$ grows to $R$ by single-pair additions, as in J3, so some order with $m-n\ge1$ pairs contains $p$. If the start were unique it would contain every $p$, although it has fewer than $m$ pairs. Suppose the token set $A$ were unique. By part 1 it contains every covering pair of $R$. Take one, $k$, and a start with $m-n$ pairs that contains $k$. The $n$ remaining pairs are the tokens of a genuine history by L6, and $k$ is not among them, a contradiction. Part 4: start from no relations, where a pair forces only itself. L7, part 3, applies with $D$ equal to all of $R$. ∎

**L10, a declared deterministic selection.** A *selection* $f$ assigns to each order on $U$ either “stop” or one token that changes it. It is declared before any realization. A history follows $f$ when each token is the one $f$ assigns to the stage at which it is realized. A history following $f$ may end at any stage of the trajectory; reaching an instruction to stop is not assumed unless supplied separately.

1. If $f$, the start $S$ and the result $R$ are known, and the history is known to follow $f$, the history is recovered.
2. If $f$ and $R$ are known and the start is not, the history need not be recoverable, even when $f$ commutes with renaming and the length is supplied (PW11).
3. If $f$ commutes with renaming, whenever $f(S)$ is a token it is fixed by every symmetry of $S$. So on two or more elements $f$ must stop at the order with no relations.

*Proof.* Part 1: from $S$ there is one trajectory to follow. Given that the history follows $f$ and ends at $R$, that result selects a unique prefix, because by L4, part 3, no stage repeats. Part 3: a symmetry $\phi$ of $S$ gives $\phi f(S)=f(\phi S)=f(S)$. With no relations, exchanging $x$ and $y$ is a symmetry that moves $(x,y)$. ∎ A selection is not part of D4, and D6 already says that the structure does not select $r$. Part 3 adds that no internal selection could start from an order without relations. In part 1 the pair $(f,S)$ determines the trajectory, and $R$ fixes the realized prefix. Both the rule and the promise that it was followed supply additional information; the rule alone is not a trace in the result.

### What each access recovers

The history is genuine and the comparison is named. Each entry is the exact condition for recovery. “Set” is the token set. Here $m\ge1$ and there was at least one step.

| Supplied | Start | Length | Set | Total order | Certain precedences |
| --- | --- | --- | --- | --- | --- |
| $R$ | $m=1$ | $m=1$ | $m=1$ | $m=1$ | None (L9) |
| $R$, $n$ | $n=m$ | Supplied | $n=m$ | $m=1$ | No distinct pair co-occurs if $n=1$; none for $n=m$ by L9 and L7; not settled for $1<n<m$ |
| $S$, $R$ | Supplied | $D=K$ | $D=K$ | $\lvert D\rvert=1$ | The forced order, for tokens that both occur (L7) |
| $S$, $R$, $n$ | Supplied | Supplied | $n=\lvert K\rvert$ or $n=\lvert D\rvert$ | $n=1$, or $n=\lvert D\rvert$ and $D$ nested | At least the forced order; whether more is not settled |
| $S$ and the token set | Supplied | Always | Supplied | The set is nested | Exactly the forced order (L7) |
| Retained stages (B3) | Always, as the smallest stage | $D=K$ in every gap | $D=K$ in every gap | Every gap adds one pair | Tokens of an earlier gap come first; inside a gap, the forced order at its lower stage |
| $S$, $R$ and a selection $f$ that the history followed | Supplied | Always | Always | Always | All (L10); $f$ and $S$ fix the trajectory, $R$ fixes the prefix |
| Event log with positions (A6) | Not by itself (Z3) | Always | Always | Always | All; the answer is supplied |

A *gap* is the pair of consecutive retained stages, with $D$ and $K$ formed for that pair. The B3 row follows because gaps are independent when no count is given (J5). If the promise that the history was genuine is dropped, L5 replaces the table: with $S$, $R$ and even the multiset of tokens, no order between two different tokens is recoverable.

### Table 4: path witnesses

“No relations” means the order on the listed elements in which nothing is related. *Chain* has the meaning of the [Phase 0A examples](#examples). PW8 to PW10 use other rules and are controls, not realizations under D4.

| Witness | Case | What it shows | Classification |
| --- | --- | --- | --- |
| PW1, order lost (F1) | No relations on $\{a,b,c\}$ to $a\prec c$, $b\prec c$: “$(a,c),(b,c)$” and the reverse | Same start, result, length and token set, and both histories genuine. Up to exchanging $a$ and $b$ there is only one history (F6) | Counterexample to “equal start, result and tokens mean equal order” |
| PW2, length lost (F2) | $a\prec b$ to the chain: “$(b,c)$” or “$(a,c),(b,c)$” | Same endpoints, different lengths and token sets | Counterexample to “the endpoints fix the length” |
| PW3, token set lost, order forced | Chain $a\prec b\prec c$ with $d$ separate, to the chain $a\prec b\prec c\prec d$. New pairs: $(a,d),(b,d),(c,d)$. Two steps: “$(a,d),(c,d)$” or “$(b,d),(c,d)$” | Length two does not fix the set. The new pairs are nested, so once the set is known the order is too | Counterexample to “the length fixes the token set” |
| PW4, positive control | As PW3 with $n=3$: only “$(a,d),(b,d),(c,d)$” | Start, result and a count recover the whole sequence | Example, derived from local definitions |
| PW5, constraint beyond pairs | No relations to the chain with tokens $(a,b),(b,c),(a,c)$ | No token forces another, so no precedence is certain. Still only four of the six arrangements are genuine, because $(a,c)$ cannot be last | Counterexample to “every arrangement that respects the forced order is genuine” |
| PW6, partial and not total | $a\prec b$ with $c,d$ separate; tokens $(a,c),(b,c),(a,d)$ | $(a,c)$ certainly came before $(b,c)$, and $(a,d)$ may take any position. Three histories | Example, derived from local definitions |
| PW7, the promise does the work (H7) | $a\prec b$ with $c$ separate; tokens $(a,c),(b,c)$ | If every step changed the structure, the order is recovered. If identity steps are allowed, both orders are possible with the same result | Control for hidden side information |
| PW8, reset rule | Keep D3 and let the output be the order whose only related pair is the token. No relations; $(a,b)$ and $(b,c)$ in either order | The results differ, so start and token set recover the order. With a third token $(a,c)$ realized last, the order of the first two is lost | Noncommuting positive control; counterexample to “noncommuting rules keep the whole order” |
| PW9, exchange rule | The output is $S$ with the names $x$ and $y$ exchanged, for any $x\ne y$. Start: the chain | $(a,b),(b,c)$ gives $c\prec a\prec b$ and the reverse gives $b\prec c\prec a$, so the order is recovered if start and token set are known. But “$(b,c),(a,c)$” also gives $c\prec a\prec b$ | Counterexample to “the start and result fix the path when every step is reversible” |
| PW10, reversible loop | Exchange rule, $(a,b)$ twice | Back at the start, as if nothing had happened. The length is lost although each step can be undone once its token is known | Counterexample to “reversible steps leave a recoverable history” |
| PW11, determinism without the start | $f$ sends the shape “three-element chain and a separate element” to (top of the chain, separate element). It sends the shape $a\prec b$, $a\prec c\prec d$, $a\prec d$ to $(b,c)$. Elsewhere it stops | Both shapes have no symmetry except the identity, so $f$ commutes with renaming. From $a\prec b\prec c$ with $d$ separate, and from the second shape, one step gives the same chain $a\prec b\prec c\prec d$ | Counterexample to “determinism makes the history recoverable from the result” |
| PW12, positions supplied (N6) | The result with a list of tokens and positions | The order is read from the list and not from the structure | Control for hidden answer encoding |

**The rules compared.**

| Rule | Commuting | Idempotent | Undone if the token is known | What the result keeps about order |
| --- | --- | --- | --- | --- |
| $T$ (D4) | Yes, wherever defined (L3) | Yes | No (Z3) | Nothing. Only the promise of genuine steps restricts it |
| Reset (PW8) | No | Yes | No | The last token and nothing earlier |
| Exchange (PW9, PW10) | Not in general | No: applying a token twice restores the start | Yes | Sometimes the order of a known set of tokens; never the length on carriers with at least two elements |

So commuting steps, idempotent steps and irreversible steps are three different properties, and none of them alone decides whether a path is recoverable. For the exchange rule on a carrier with at least two elements the length is never recoverable from the endpoints, because a repeated pair of equal tokens can always be appended.

### What “order” means here

Four orders appear, and none is a time.

1. The relation $\prec$ on elements, supplied by D1.
2. Inclusion of stages. It arranges retained stages because genuine steps only add pairs (L4).
3. The forced order on tokens, computed from $S$ alone (L7).
4. The position in the composition, which is part of what a history is by D12.

**Circularity check.** The forced order mentions no position. Reading it as “came before” needs the promise that each step changed the structure *at its own stage*, and that promise already refers to the order of composition. So composition order is an input here. What L7 derives is which composition orders are compatible with the supplied data. It does not derive order from a premise without order, and it does not single out a direction of time. The one-way growth of stages is a consequence of choosing a rule that only adds pairs. The exchange rule has no such growth.

**No emergence of time.** Recovering a sequence from supplied data is not evidence that time emerges, passes or is fundamental. The dispositions of [RCDS-010](rcds-010-preliminary-definitions.md) and [RCDS-007](investigations/RCDS-007.md) are not touched and none of their premises is used.

### Coordination with earlier records and phases

- [RCDS-006](investigations/RCDS-006.md): two histories with one result are again two inputs with one output. Its linear maps and kernels are not used, and review #89 stays open.
- [RCDS-011](rcds-011-preliminary-definitions.md): its views and selection rules are not used. The selection $f$ in L10 is a local device. Revise/defer and review #276 are unchanged.
- [RCDS-012](rcds-012-preliminary-definitions.md): the promise of genuine steps, the count, the token set, the stages and $f$ are added data. Each is counted, and none is evidence for a further ingredient. C0 is unchanged.
- Phase 0E: a decoder that sees only a horizon has less than $R$. So whatever the table marks as not recoverable from $R$ stays so from $O_H(R)$ with the same side information. Sequences of horizon readings are not examined.

### Claims of Phase 0F and their classification

All are provisional.

| Claim | Class | Basis and limit |
| --- | --- | --- |
| L3 to L5 | Derived from local definitions | V1 and the generation of a finite order by its covering pairs. The insertion formula is Dean and Keller, Lemma 1.2 |
| L6 and L7 | Derived from local definitions | By L1, the orders between $S$ and $R$ form a convex geometry whose extreme points are $K$. L6 is likely to be a standard fact about such structures. No source was searched for it |
| L8 | Derived from local definitions | Counts from L6. Part 3 restates parts 1 and 2 of $Q_{13}$, which were not found in the passages checked in Phase 0B |
| L9 and L10 | Derived from local definitions | Finite carriers and named comparison |
| PW1 to PW3, PW5, PW8 to PW11 | Counterexample | Each is stated in full. PW8 to PW10 are outside D4 |

**Not claimed.** No source search was made for this section, so nothing is said about whether these statements are known, and no novelty is claimed. Unnamed histories are not settled beyond F6 and PW1. Infinite carriers, other rules beyond the two controls, probabilities on histories and sequences seen from a horizon are not covered. Nothing here is about physical time, causation, memory or agency.

**Drafting check, not evidence.** The drafting assistant ran a throwaway C# enumeration on one to five named elements. For every order $S$ and every set $A$ as in L6 (1,354,410 nonempty cases at five elements) it compared L6 and L7, parts 1 and 2, with direct computation. For every pair $S\subseteq R$ (301,831 at five elements) it compared the number of token sets, and for every result it compared L9, parts 1 and 3, for the lengths, last tokens, starts and token sets. It found no disagreement. The histories in PW1 to PW6 and the results in PW9 to PW11 were listed by a second throwaway program. L3 to L5, L7, part 3, L8, part 3, L9, part 4, L10 and the B3 row were not computed separately. The code is not in the repository, is not a research artifact and proves nothing for larger carriers. A recorded computation belongs to [#299](https://github.com/cdcavell/RCDS/issues/299).

### Answers to the tasks of #298

| Task | Answer |
| --- | --- |
| Typed composition and eligibility of each step; no physical or external clock | D12, L3 and L4 |
| Commuting and noncommuting operations, distinct paths with one endpoint, reversible and irreversible rules, idempotent operations | L3 to L5, PW1 to PW3, PW8 to PW10 and the rule comparison |
| Length, multiset, partial order and total order, each tested on the fixed domain | L5 to L9 and the access table |
| Event-history data, known start, determinism | The access table, L8 to L10, PW7, PW11 and PW12 |
| Collisions, positive controls and a non-circular reading of order | Table 4 and the circularity check |
| Reproduction | **None attempted.** No target is selected |

**State after Phase 0F.** RCDS-013 stays Planned and not independently reviewed. No target is selected, nothing is activated, and #299 and #300 are not authorized. #298 is answered on this planning basis only. All earlier dispositions, the seven mathematical and four methodology reviews, #207 and the deferred publication steps are unchanged.

## Phase 0G: bounded C# specimen and synthesis (issue #299)

**Date:** 2026-12-23. **Planning only; not independently reviewed.** The maintainer instructed work on [#299](https://github.com/cdcavell/RCDS/issues/299) on 2026-12-23, after [PR #308](https://github.com/cdcavell/RCDS/pull/308) merged.

**Dependency not met, and how it was handled.** #299 asks for the specimen “following activation” and says to mark the issue not applicable, rather than build a speculative interface, if Phase 0B stops. No target is selected and nothing is activated: [Revise/defer](#maintainer-decision-revisedefer-issue-294) stands. The maintainer was offered three ways forward: a C# specimen only, without activation; selecting $B_{13}$ and activating it first; or marking #299 not applicable. The maintainer chose **the C# specimen only, no activation** on 2026-12-23. So this section records a computation on the merged planning statements. It creates no proof obligation, selects neither $B_{13}$ nor $Q_{13}$, adds no Interactive Laboratory page and authorizes nothing in [#300](https://github.com/cdcavell/RCDS/issues/300).

**Result in brief.**

- The rules and access maps of Phases 0A to 0F are now implemented once, in C#, with exact finite data and no floating point or randomness.
- On every carrier of one to five elements for single steps, and one to four for histories, direct enumeration **agrees with every statement that was compared**. No counterexample was found.
- That is a computational finding on small carriers. **It proves none of the statements**, says nothing about larger carriers and is not independent review.
- Several statements were not compared, or cannot be. They are [listed](#what-was-not-computed).
- The specimen does not make the topic less elementary. The [concern that it is an exercise](#stop-gate-and-recommendation) is unchanged.

### The specimen

The code is in [`src/RCDS.Core/Rcds013`](../src/RCDS.Core/Rcds013/) and its tests are in [`tests/RCDS.Core.Tests/Rcds013`](../tests/RCDS.Core.Tests/Rcds013/). It has no package dependency.

| Type | Implements | Definitions |
| --- | --- | --- |
| `StrictOrder` | A strict order on a named carrier of at most eight elements, stored as an exact set of pairs; transitive closure, covering pairs, height, width, components, renaming and isomorphism by trying every bijection | D1, D5 |
| `Realization` | Admissibility and the insertion rule, applied literally | D3, D4 |
| `ControlRules` | Reversal, insertion without forced pairs, reset and exchange. Controls only, not realizations under D4 | W5, W9, PW8 to PW10 |
| `RealizationCensus` | Every strict order and every admissible step on one carrier, and the fibre over a result | D7, M1 |
| `HorizonReading` | The reading from a nonempty set of marked elements, named or up to renaming | D8, D11 |
| `RealizationHistory` | Composition with each token tested at its own stage, and the list of all genuine histories from a start | D9, D12 |

**Method.** Orders are found by visiting all $3^{n(n-1)/2}$ choices of at most one direction for each pair of elements and keeping the transitive ones. A recovery question is answered by grouping all enumerated cases by what the decoder is given and looking at what still varies in each group. The stated criterion is computed separately and compared. Two checks avoid the insertion formula altogether: V1 compares it with the intersection of all enumerated orders that contain the original and the token, and L3 compares composition with a transitive closure.

**Finite cutoffs and expected values.** The tests assert these numbers.

| Elements | Orders | Admissible steps | Steps that change the structure | Genuine histories | Pairs $S\subseteq R$ | Pairs of a start and a token set | Histories with a choice of retained stages |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | 1 | 0 | 0 | 1 | 1 | 1 | 1 |
| 2 | 3 | 4 | 2 | 5 | 5 | 5 | 5 |
| 3 | 19 | 78 | 42 | 133 | 79 | 97 | 253 |
| 4 | 219 | 1,836 | 1,044 | 37,383 | 3,221 | 6,449 | 421,215 |
| 5 | 4,231 | 60,140 | 35,660 | Not enumerated | Not enumerated | Not enumerated | Not enumerated |

Empty histories and empty token sets are included. The step totals over one to five elements are 62,058 and 36,748, the same as in the earlier drafting checks.

**How to run it**, from the repository root with the .NET SDK pinned in `global.json`:

```bash
dotnet restore --locked-mode
dotnet build --configuration Release --no-restore
dotnet test --project tests/RCDS.Core.Tests --configuration Release --no-build --filter-namespace RCDS.Core.Tests.Rcds013
```

**Recorded run, 2026-12-23** (SDK 10.0.404, Linux x64): 163 test cases in this namespace, 163 passed, 0 failed, 0 skipped.

**Pre-merge review run, 2026-12-23** (SDK 10.0.404, Windows x64, OpenAI Codex): the review corrected three implementation issues. Invalid element indices could wrap bit shifts and alias valid elements; unnamed horizon codes used the full carrier's indexing rather than the visible carrier; and returned symmetry arrays exposed the shared permutation cache to mutation. Three regression cases now check index bounds, isolation of the cached permutations, and equality of unnamed readings across different hidden carrier sizes. The original enumeration cutoffs and expected counts are unchanged. Locked restore, Release build with warnings treated as errors (0 warnings, 0 errors), all 1,602 .NET tests, and all 166 tests in the RCDS-013 namespace passed. This is test evidence for the corrected program and does not establish the mathematical arguments.

### Crosswalk: source, assumption, argument and computation

“Largest carrier” is the largest number of elements enumerated. Every smaller carrier is covered too, except where a cell says otherwise. All rows assume a finite carrier, the rule D4 and, unless noted, named comparison. “Local” means derived from local definitions, with no source located or claimed.

| Statement | Source | Argument | Test | Largest carrier | Outcome |
| --- | --- | --- | --- | --- | --- |
| D6, renaming | Local | [D6](#definitions) | `StructuralChangeTests` | 4 | Agrees |
| V1, insertion | Dean and Keller, Lemma 1.2; Bouc, Lemma 3.4(3) | [V1](#propositions) | `StructuralChangeTests` | 5 | Agrees |
| V2 (H1), change | Proved, source not located | [V2](#propositions) | `StructuralChangeTests` | 5, isomorphism included | Agrees |
| V3, parts 2 and 3; V4; V5 | V3, part 2: Bouc, Lemma 3.4(3); Dean and Keller, Lemma 1.4. Rest local | [V3 to V5](#propositions) | `StructuralChangeTests` | 5 | Agrees |
| M1 to M3 (H2 to H5) | Covering-pair removal: Bouc, Lemma 3.4(1). Rest local | [M1 to M3](#recovery-propositions) | `RecoveryTests` | 5 | Agrees |
| M4 and the A1 rows, unnamed | Local | [M4](#recovery-propositions) | `RecoveryTests` | 5 | Agrees |
| M5; M6 bounds | Local | [M5, M6](#recovery-propositions) | `RecoveryTests` | 5; one six-element example for width | Agrees |
| Table 1 | Local, by hand | [Table 1](#table-1-every-way-to-reach-the-three-element-chain) | `RecoveryTests` | 3 only | The same seven rows |
| Y1, parts 1 and 2; Y2, part 4 | Local | [Y1, Y2](#horizon-propositions) | `HorizonTests` | 4, every family (single marks for Y2, part 4) | Agrees |
| Y1, parts 3 and 4; Y2, parts 1 to 3 (H6); Y3; Y4; Y5 | Local | [Y1 to Y5](#horizon-propositions) | `HorizonTests` | 5, every family | Agrees |
| L1, convex geometry | Follows from Avann, Theorem 1 | [L1](#is-the-target-already-known) | `HistoryTests` | 4 | Agrees |
| L2, (b) and (c), and the count $\lvert D\rvert!$ | Local | [L2](#is-the-target-already-known) | `HistoryTests` | 4 | Agrees |
| L3 (H7) | Local, from V1 | [L3](#composition-propositions) | `HistoryTests` | 4, sequences of at most 3 tokens; 2 and 3, at most 5 tokens | Agrees |
| L4, L6 to L8, L9 for nonempty histories, and J3 | Local | [L4 to L9](#composition-propositions), [J3](#draft-arguments) | `HistoryTests` | 4 | Agrees |
| L5, parts 1 and 2 | Local | [L5](#composition-propositions) | `HistoryTests` | 3 only, sequences of at most 5 tokens | Agrees |
| L10 | Local | [L10](#composition-propositions) | `HistoryTests` | 4, for the one selection in PW11; part 3 for the order with no relations | Agrees |
| $Q_{13}$, parts 1 to 4 | Local proposal, not selected | [J1 to J6](#draft-arguments) | `HistoryTests` | 4 | Agrees |

**Negative examples and controls with their own test:** E1 to E8, F1 to F6 and N7; W3 to W6 and W9; the three V4 counterexamples; Z1 to Z9; X1 to X10; PW1 to PW12. W1 and W2 are E1 and E5, N1 is W6, N4 is W4, and N6 is PW12. The tests for W6, Z9, X8 and PW12 only show that a supplied mark, log or position carries the answer.

### What was not computed

- **Infinite carriers.** W7 and both local-finiteness statements cannot be represented.
- **Rules outside the model.** W8 and N3 add an element. N2 and N5 are constant or identity maps whose behavior is immediate. None is implemented.
- **Entries marked “not settled” in Phase 0F** stay unsettled. No computation was used to suggest an answer.
- **Parts of the access tables.** The start and the certain precedences in the B3 row were not compared.
- **L10 for other selections**, and unnamed histories beyond the token comparison in F6.
- **L5, part 3**, was not compared separately. It follows from L3 as stated.
- **Larger carriers.** The earlier throwaway checks of L6, L7 and L9 at five elements, and of M4 at up to eight, were not repeated here and remain unrecorded.
- **The arguments themselves.** A test compares conclusions. It cannot show that a proof is correct.

### Failures investigated

| Finding | What was done |
| --- | --- |
| No enumerated case contradicted a compared statement | Recorded as agreement on the stated carriers only |
| Four expected step counts, for four and five elements, were wrong in the first draft of the tests. The drafting assistant had guessed how the earlier totals split by size | The enumerated counts replaced them. Their sums over one to five elements match the totals recorded in Phase 0C, and V5 checks the number of changing steps of each order separately |
| Would the tests notice an error? Eight deliberate faults were introduced one at a time: a weaker D3, D4 without its later elements, a horizon without its own mark, covering pairs replaced by all pairs, symmetries reduced to the identity, and three false criteria (for $Q_{13}$, part 4, for L7 and for M5) | Each made at least two test cases fail. The faults were removed and are not in the repository |

### What Phases 0A to 0G support

The parent question asks when an internally realized outcome alters the structure, and which distinctions between realizations remain recoverable. Within the finite model and the one declared rule:

1. **Change.** Exactly when the outcome relates two incomparable elements (V2). An outcome can be realized and change nothing.
2. **Recovery from the result.** Never the original and never the fact of change. With change known, the event exactly when the result has one related pair (M3).
3. **Surviving traces.** Some earlier relations are certain even when the event is not (M5).
4. **Horizon.** With three or more elements no single mark recovers the event from the result (Y3). A kept earlier reading that differs does, as side information (Y5).
5. **Order.** Nothing from the result alone (L9). From a known start and token set, only what the promise of genuine steps forces (L7).

The answers are elementary, depend on the declared rule and are not independently reviewed. They support no statement about time, memory, observers, physical causation or spacetime, and no novelty is claimed.

### Preliminary decision packet

**No decision is recorded here beyond the choice stated at the top of this section.** The options for the maintainer are:

| Option | Consequence |
| --- | --- |
| Keep Revise/defer (**recommended by the drafting assistant**) | RCDS-013 stays Planned with a tested planning record. Nothing in the specimen removes the reason for caution: the results are elementary and no source-backed target has been selected |
| Select $B_{13}$ | A separate selection and activation, an authoritative record and proof obligations would be needed. The specimen already contains the covering-pair and closure operations for it, but does not test Theorem 4.1(2) as stated by Bouc |
| C0, no suitable bounded target | Closes the planning question. Phase 0B did not recommend it, because a checkable source on the exact class exists |
| Revise the question | Candidates on record: unnamed histories, an unknown start with a partial promise, and sequences of horizon readings |

[#300](https://github.com/cdcavell/RCDS/issues/300) would reconcile the site, preprint and laboratory with whichever disposition is chosen. It needs its own instruction.

**Bounded independent-review obligations, if review is wanted.** None is opened, assigned or announced.

| Obligation | Background | Question for the reviewer |
| --- | --- | --- |
| R1 | Order theory | Are V2, M2 and M4 (1 implies 3) proved as written? |
| R2 | Order theory or combinatorics | Are J3, J4, J6, L6 and L7 proved as written, and are L6, L7 and $Q_{13}$ known? |
| R3 | Order theory | Are Y3, Y5 and L9, part 3, proved as written, with the side information counted correctly? |
| R4 | Software | Do the types above implement D1 to D12, and does each test group cases by exactly what its access row supplies? |

### Answers to the tasks of #299

| Task | Answer |
| --- | --- |
| Pure C# domain logic with deterministic tests for admissibility, transformations, equivalence, collisions, horizon access and sequence order | The specimen. Done without activation, on the maintainer's choice |
| Cutoffs, enumeration method, expected values, commands, limitations, negative examples | The specimen, the crosswalk and [What was not computed](#what-was-not-computed) |
| Interactive Laboratory presentation | **Not added.** The maintainer chose the specimen without a laboratory page |
| Crosswalk, investigated failures, preliminary decision packet | Above |
| Maintainer adjudication; bounded review obligations | Options and R1 to R4 above. The disposition is the maintainer's |

**State after Phase 0G.** RCDS-013 stays Planned and not independently reviewed. No target is selected, nothing is activated, and #300 is not authorized. #299 is answered on this planning basis only. All earlier dispositions, the seven mathematical and four methodology reviews, #207 and the deferred publication steps are unchanged.

## Phase 0H: final rectification of the site, preprint and laboratory (issue #300)

**Date:** 2026-12-23. **Planning only; not independently reviewed.** The maintainer instructed work on [#300](https://github.com/cdcavell/RCDS/issues/300) on 2026-12-23, after [PR #309](https://github.com/cdcavell/RCDS/pull/309) merged.

**Disposition shown.** [Revise/defer](#maintainer-decision-revisedefer-issue-294), chosen by the maintainer under #294. No target is selected and nothing is activated. **Maintainer decision, 2026-12-23:** offered four options (keep Revise/defer with a read-only laboratory card, keep it and add a laboratory explorer, C0, or select $B_{13}$), the maintainer chose to **retain Revise/defer and add a bounded Interactive Laboratory explorer** using the existing C# specimen. The maintainer's conditions are that it stays planning-only and not independently reviewed, respects the validated cutoffs, preserves all limitations and adds no mathematical model or investigation scope. The drafting assistant had recommended the read-only card.

This section adds no definition, argument, recorded computation or source check. It records where the public pages state the outcome of Phases 0A to 0G, and with which limits. The evidence those pages summarize is this packet at commit [`11d2950`](https://github.com/cdcavell/RCDS/blob/11d29507de153d353753781d97884f6803e8be90/docs/rcds-013-preliminary-definitions.md), the merge of PR #309. Where a page and this packet differ, the packet governs.

### Consistency matrix

Each row is one public statement. “Classification” uses the [research methodology](research-methodology.md#claim-classification); all are provisional. Every page carries the same lifecycle, **Planned**, and the same review status, **not independently reviewed**.

| Statement | Classification | Argument in this record | Computation | [Site homepage](../site/index.html#rcds-013-planning) | [Preprint](paper/preprint.md#16-planning-summary-rcds-013) | Laboratory |
| --- | --- | --- | --- | --- | --- | --- |
| Disposition: Revise/defer, no target selected, not activated | Planning decision, not a claim | [Decision](#maintainer-decision-revisedefer-issue-294) | None | Status note, table and card | §16, first table | Card and explorer status |
| V2: a realized outcome changes the structure exactly when it relates two incomparable elements; the result is then not isomorphic to the original | Proved, source not located | [V2](#propositions) | `StructuralChangeTests`, 1 to 5 elements | Status note and card | §16, *Change* | Card; explorer A |
| M1 and M3: the result alone never recovers the original or the fact of change | Derived from local definitions | [M1, M3](#recovery-propositions) | `RecoveryTests`, 1 to 5 elements | Status note and card | §16, *Recovery from the result* | Card; explorer A |
| Table 1: seven ways to reach the three-element chain | Derived from local definitions | [Table 1](#table-1-every-way-to-reach-the-three-element-chain) | `RecoveryTests`, 3 elements | Link to the preprint | §16.1 | Recorded table; explorer A |
| Y3 and Y5: with three or more elements no single horizon recovers the outcome or the original from the result; a kept earlier reading that differs recovers the outcome | Derived from local definitions | [Y3, Y5](#horizon-propositions) | `HorizonTests`, 1 to 5 elements | Status note and card | §16, *Horizon* | Card; explorer A |
| L7 and L9: from the result alone no precedence is certain; with a known start, a known token set and only genuine steps, exactly the forced order is | Derived from local definitions | [L7, L9](#composition-propositions) | `HistoryTests`, 1 to 4 elements | Status note and card | §16, *Order* | Card; explorer B |
| Enumeration counts, no counterexample found | Computational finding, small carriers only | None: a count proves no statement | [Phase 0G](#the-specimen) | Status note and link to the preprint | §16.2 | Recorded table |
| $Q_{13}$ and $B_{13}$ are unselected | Local proposal; recorded candidate | [Decision](#maintainer-decision-revisedefer-issue-294) | $Q_{13}$ only, 1 to 4 elements | Status note | §16, *Sources and target* | Card |
| Not claimed: novelty, memory, emergence of time, physical causation, a physical horizon | Limit | [What Phases 0A to 0G support](#what-phases-0a-to-0g-support) | None | Status note and card | §16, *Limits* | Card, recorded tables and explorer |

Other pages that carry the same status: [RESEARCH_STATUS.md](../RESEARCH_STATUS.md), the [README](../README.md), the [investigations index](investigations/README.md) and the [software laboratory guide](software-laboratory.md#interactive-laboratory-issue-93). RCDS-013 has no authoritative investigation record, because it was never activated. References are unchanged: the five checked works were already in the [bibliography](../literature/bibliography.bib).

**How it is checked.** Site tests compare both preprint tables with this packet, and resolve the links and anchors. A web test compares every cell of both laboratory tables with this packet. An earlier site test compares the count table with the numbers asserted in the C# tests. These tests check that the pages agree, not that the mathematics is right.

### Interactive Laboratory

On the maintainer's choice the laboratory has a **planning-only explorer** that runs the existing C# specimen, at `/Laboratory/Rcds013`. Nothing in `RCDS.Core` was added or changed for it.

| Page | Input | Bound | Output |
| --- | --- | --- | --- |
| One outcome | An order, one admissible outcome and one marked element | 1 to 5 elements | Result, created pairs, shape, both readings, every step with the same result, and what five kinds of access leave open |
| Several outcomes | A start and a sequence of outcomes | 1 to 4 elements; at most 6 outcomes | Stages, what four kinds of access leave open, the genuine arrangements and the certain precedences |

- **Bounds.** They are the enumeration cutoffs of [Phase 0G](#the-specimen), although the core types accept eight elements. A sequence with a step that changes nothing is limited further, to 3 outcomes on four elements and 5 on fewer, as in the L3 test.
- **Method.** Each page lists the enumerated cases that agree with what is supplied and counts what still varies. It does not apply the criteria of this packet.
- **Side information** is named wherever it is used: knowledge that a change occurred, a kept earlier reading, and the promise of genuine steps.
- The history table distinguishes values supplied to the decoder from values uniquely determined by the supplied data. The web layer reuses one bounded Core history census per carrier size across requests.
- **Not offered.** The control rules, retained stages, selections, families of several marks and comparison up to renaming.

An example on a small order illustrates these statements and proves none of them. The landing page keeps its planning card and the two recorded tables. Tests reproduce Table 1, W1, X2, X5 and PW1 to PW7 through the pages.

### Not verified here

- **Deployment.** GitHub Pages deploys after a merge to `main`. The pages were built and checked locally, and the public site has not been inspected for this change.
- **The laboratory is local only.** It is not hosted publicly.
- **The mathematics.** The arguments remain unreviewed. R1 to R4 in Phase 0G stay unopened.

### Answers to the tasks of #300

| Task | Answer |
| --- | --- |
| Status, record, index, navigation, references, evidence links, classification, review status | Updated; see the matrix |
| Research site from canonical Markdown; mathematics, citations, navigation | The generated pages come from the Markdown sources, and the homepage from `site/index.html`. Checked by the site tests |
| Living preprint | Revision 26 adds [§16](paper/preprint.md#16-planning-summary-rcds-013) as a planning summary. No manuscript finding is added |
| Interactive Laboratory | Planning-only explorer on the existing specimen, planning card and two recorded tables |
| Changelog and release notes | An entry under Unreleased. No release is authorized or prepared |
| Consistency matrix, test results, unverified deployment | Above; build and test results are in the pull request |
| Parent issue | [#292](https://github.com/cdcavell/RCDS/issues/292) stays open until this change is merged and the maintainer closes it |

**State after Phase 0H.** RCDS-013 stays Planned, on hold under Revise/defer and not independently reviewed. No target is selected and nothing is activated. All earlier dispositions, the seven mathematical and four methodology reviews, #207 and the deferred publication steps are unchanged.

## Revision and attribution

- 2026-12-23: Packet version 1. The question, boundary and task list come from #292 and #293. The definitions, target, examples, controls, hand observations and recommendation were drafted with AI assistance (Anthropic Claude) at the maintainer's request.
- 2026-12-23: Pre-merge review (OpenAI Codex) clarified D5's token transport, the minimal-extension motivation, and H7's domain of histories including identity steps. The final qualification records why reversal alone cannot establish non-recoverability on histories restricted to genuine changes. The proposed target and decision gate are unchanged.
- 2026-12-23: Packet version 2, before merge. On the maintainer's instruction, $P_{13}$ was superseded by $Q_{13}$, a target about realization histories. The maintainer supplied the question and the three concerns to test. D9, D10, the ladder, the statement, F1 to F6, J1 to J6 and the drafting check were prepared with AI assistance (Anthropic Claude). D1 to D8, E1 to E8, N1 to N7 and H1 to H7 are unchanged.
- 2026-12-23: Pre-merge review of packet version 2 (OpenAI Codex) made explicit the empty-history convention, qualified the motivation for excluding identity steps, and expanded the induction in J3 and the necessity and sufficiency in J6. The proposed criteria and decision gate are unchanged.
- 2026-12-23: Second pre-merge review of packet version 2 (Anthropic Claude), at the maintainer's request. Defined *covering* and *chain* before their first use, stated which part of the frozen question $Q_{13}$ addresses, and clarified the B3 consequence. The proposed criteria and decision gate are unchanged.
- 2026-12-23: Recorded the maintainer's approval of $Q_{13}$ for the #294 audit (Anthropic Claude). The target is unchanged.
- 2026-12-23: Phase 0B supplement. Source search, reading, crosswalk, L1, L2 and the recommendation were prepared with AI assistance (Anthropic Claude) at the maintainer's request under #294. The Phase 0A sections are unchanged except the current-checkpoint paragraph and the review-status line.
- 2026-12-23: Phase 0B follow-up. On the maintainer's decision, §1 of Dean and Keller was read and recorded (Anthropic Claude). The recommendation is unchanged and Avann is added as an unread lead.
- 2026-12-23: Phase 0B second follow-up. The maintainer located and supplied Avann (1972); it was read in full and recorded (Anthropic Claude). L1 is now credited to it, and the reason for recommending $B_{13}$ is narrowed.
- 2026-12-23: Recorded the maintainer's Revise/defer decision (Anthropic Claude). The audit, the candidate and the recommendation are unchanged.

- 2026-12-23: Pre-merge review (OpenAI Codex) clarified the fixed-carrier transfer, the distinction between Bouc's hypothesis and its Boolean-interval conclusion, the concrete convex-geometry ground set, and the known-start restriction on possible last tokens. The checked-source limits and maintainer disposition are retained.
- 2026-12-23: Phase 0C, under #295 on the maintainer's instruction and without a selected target or activation. V1 to V5, W1 to W9 and the drafting check were prepared with AI assistance (Anthropic Claude). Earlier sections are unchanged except the current-checkpoint paragraph and the review-status line.

- 2026-12-23: Pre-merge review of Phase 0C (OpenAI Codex) clarified closure versus availability of further genuine changes, the scope of the boundary controls, and the hypotheses and finite-interval argument for one-step local finiteness. No target, activation or further phase is authorized by this review.

- 2026-12-23: Phase 0D, under #296 on the maintainer's instruction and without a selected target or activation. M1 to M6, Tables 1 and 2 (Z1 to Z9), the access inventory and the drafting check were prepared with AI assistance (Anthropic Claude). Earlier sections are unchanged except the current-checkpoint paragraph and the review-status line.

- 2026-12-23: Pre-merge review of Phase 0D by the maintainer asked for more justification in M4 (1 implies 3), in particular for the uniqueness of an element with a given predecessor count. The step was written out in full (Anthropic Claude): uniqueness is now derived from the constant counts and used only when the count is at least two. The statement of M4 is unchanged. The review reported no definite counterexample to M1 to M3, M5 or M6 and is not an independent review.

- 2026-12-23: Pre-merge review of Phase 0D (OpenAI Codex) clarified named and unnamed decoder access, the cover-chain convention in M2, the exact range and recovery criterion for the pair count in M6, the scope of its sharpness examples, and the distinction between supplied and recovered outcomes in the property/event table. No target or activation decision is made.

- 2026-12-23: Phase 0E, under #297 on the maintainer's instruction and without a selected target or activation. D11, Y1 to Y5, Table 3 (X1 to X10), the RCDS-006 mapping and the drafting check were prepared with AI assistance (Anthropic Claude). D8 is unchanged and D11 extends it to families. Earlier sections are unchanged except the current-checkpoint paragraph and the review-status line.

- 2026-12-23: Pre-merge review of Phase 0E (OpenAI Codex) clarified carrier side information, Y1's all-structures separation domain, Y2's observer sets, the count without change knowledge in Y3 and the final-reading comparison in Y5. The review also clarified the unnamed joint-reading witness X9. No target or activation decision is made.

- 2026-12-23: Phase 0F, under #298 on the maintainer's instruction and without a selected target or activation. D12, L3 to L10, the access table, Table 4 (PW1 to PW12), the rule comparison and the drafting check were prepared with AI assistance (Anthropic Claude). L3 to L10 continue the numbering of L1 and L2. Earlier sections are unchanged except the current-checkpoint paragraph and the review-status line.

- 2026-12-23: Pre-merge review of Phase 0F (OpenAI Codex) clarified the universal quantifier and conditional precedences in L7, the empty-history boundary, and L10's distinction between a deterministic trajectory and its realized prefix. The planning-only scope and target decision are unchanged.

- 2026-12-23: Phase 0G, under #299 on the maintainer's choice of a C# specimen without activation or a laboratory page. The code, tests, crosswalk, decision packet and review obligations were prepared with AI assistance (Anthropic Claude). Earlier sections are unchanged except the current-checkpoint paragraph and the review-status line.

- 2026-12-23: Pre-merge review of Phase 0G (OpenAI Codex) corrected index validation, unnamed horizon canonicalization over the visible carrier, and defensive copying of cached symmetry arrays; added three regression cases and recorded the separate review run. The original computation and its scope remain recorded.

- 2026-12-23: Phase 0H, under #300 on the maintainer's instruction. The consistency matrix, the matching site and preprint text and, on the maintainer's choice, the laboratory explorer were prepared with AI assistance (Anthropic Claude). No definition, argument, recorded computation or source check was added. Earlier sections are unchanged except the current-checkpoint paragraph.

- 2026-12-23: Phase 0H pre-merge review (OpenAI Codex) distinguished supplied and recovered values in the explorer, added an endpoint regression, and reused the bounded history census across requests. The specimen, evidence pin and research scope are retained.

**Review status:** not independently reviewed. H1 to H7, J1 to J6, L1 and L2 were checked by AI assistants. V1 to V5, W1 to W9 and the local finiteness arguments were checked by the drafting and reviewing AI assistants. M1 to M6 and Z1 to Z9 were checked by the drafting and reviewing AI assistants. Y1 to Y5 and X1 to X10 were checked by the drafting and reviewing AI assistants. L3 to L10 and PW1 to PW12 were checked by the drafting and reviewing AI assistants. The Phase 0B pre-merge review rechecked the arXiv passages relevant to its local arguments; it did not reopen the Dean and Keller or Avann page images. Phase 0C, 0D, 0E and 0F reviews were confined to the existing record and local arguments. The Phase 0G specimen was written and tested by the drafting AI assistant, and checked and corrected by the reviewing AI assistant; agreement on small carriers is not a review of any argument.
