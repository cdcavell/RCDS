# RCDS-013 expansion — Formal models, admissibility and falsification controls

**Phase E0 planning record — 2026-12-24.** Lifecycle of RCDS-013: **Planned**, under Revise/defer. Review: **not independently reviewed**. Parent [#318](https://github.com/cdcavell/RCDS/issues/318); this phase [#319](https://github.com/cdcavell/RCDS/issues/319). The maintainer instructed this phase on 2026-12-24. This is a planning record, not an authoritative investigation record or a mathematical finding.

**Outcome in brief.** Four finite order models are typed, with one further model kept as a control. A final state alone never shows that a step occurred unless the declared starting class excludes that state. A quantity preserved by every step never shows it at all. One model, deletion of a covering pair followed by closure, is [recommended for the source audit](#recommendation) in [#320](https://github.com/cdcavell/RCDS/issues/320), with a serious concern that the question is elementary or already known. No target is selected.

**Relation to the existing packet.** This is a separate document. The [RCDS-013 packet](rcds-013-preliminary-definitions.md) covers a rule that only adds relations, and it is unchanged here because independent review [#315](https://github.com/cdcavell/RCDS/issues/315) is pinned to it. Statements quoted from it (H2, H3 and H6) are themselves local and not independently reviewed.

## Question and limits

**Question, from #318.** Under what conditions can a structure preserve evidence of its own transformation without retaining an explicit record of every event?

**Not assumed.** The issue asks for counterexamples first, so nothing below presumes that such evidence exists. A state update is a mathematical map. It is not a physical process, a choice, a memory or a passage of time, and the order relation is not claimed to be physical causality. *Evidence*, *detector* and *trace* name the typed objects below.

**Evidence boundary.** The baseline is commit [fc5d2a6](https://github.com/cdcavell/RCDS/tree/fc5d2a6). No source was searched or opened, and no bibliography entry was added. The arguments are local and elementary. No novelty is claimed. No code is added; one throwaway [drafting check](#drafting-check-not-evidence) is disclosed.

**Labels.** Phases E0 to E7 are the issues #319 to #326 and are unrelated to examples E1 to E8 of the existing packet. New labels here are TD (definitions), TS (statements) and TC (controls).

## Common definitions

Each definition is a choice made for this record.

**TD1, order.** $U$ is a finite nonempty set. An order $S$ on $U$ is an irreflexive and transitive relation $\prec$, written as its set of related pairs. Write $u\preceq v$ for “$u\prec v$ or $u=v$”. Two distinct elements are *incomparable* when neither precedes the other. The carrier never changes.

**TD2, covers and generators.** A related pair $x\prec y$ is *covering* when no $z$ satisfies $x\prec z\prec y$. $C(S)$ is the set of covering pairs. For an acyclic set $E$ of pairs, $\langle E\rangle$ is its transitive closure. Every finite order satisfies $S=\langle C(S)\rangle$, and $C(S)$ is the least set of generators. The set of related pairs, the set of covering pairs and an arbitrary generating set are three different objects.

**TD3, model.** A model consists of a state space $\Sigma$, a set $A(S)$ of tokens for each state, and a transition map defined exactly on the admissible pairs:

$$T:\{(S,a):S\in\Sigma,\ a\in A(S)\}\to\Sigma.$$

$T$ is partial as a map on all state-token pairs. An inadmissible token is not a silent no-op. A state with $A(S)=\varnothing$ is a *dead end*.

**TD4, memory-free.** $A(S)$ and $T(S,a)$ are computed from $S$ and $a$ alone and commute with renaming of $U$. Anything else a rule consults (a counter, a log, a previous state, a redundant generator) must be written into the state. The model then has a larger state space and is a different model.

**TD5, history.** A history from $S_0$ is a finite sequence of tokens, each admissible when applied, with its resulting states. The empty history is allowed. A step is a *no-op* when it returns the same state. Two histories are the same only when their starts and token sequences agree. *Same endpoints* and *equal up to reordering* are coarser equivalences and are named when used.

**TD6, comparison.** *Named* comparison is equality on the fixed carrier. *Unnamed* comparison is order isomorphism; for a state with a token, the isomorphism must also carry the token. A result can differ from the start and still be isomorphic to it.

**TD7, origin class.** Every inference is relative to a declared set $O\subseteq\Sigma$ of possible starts. “No restriction” means $O=\Sigma$. Declaring a smaller $O$ is an assumption about the past and is listed as an input.

**TD8, access.** A decoder knows the model, $O$ and one reading $\alpha(S')$ of the final state $S'$. Nothing else is supplied.

| Access | Reading | Not supplied |
| --- | --- | --- |
| Labeled final state | $S'$ | Start, tokens, number of steps, whether any step occurred |
| Isomorphism class | $[S']$ | The same, and element names |
| Pointed observation | $O_h(S')$: the elements $u\preceq h$, their inherited order and the mark $h$, as in D8 of the existing packet | The same, and everything not at or below $h$ |
| Augmented | One of the above with a listed extra item | Everything not listed |

For GD, named and unnamed state comparisons use the directed generator graph, including redundant arcs. Order-only readings first take its closure. Pointed readings here use isomorphisms preserving the mark. A history augmented with extra information yields a joint reading of the final observation and the supplied information.

The extra items used below are: a promise that at least one step occurred; the number of steps $n$; a reading $\alpha(S_0)$ of the start; and, as a control only, the event list. The mark $h$ is supplied from outside.

## Models

### CD: deletion of a covering pair, with closure

- **State:** an order $S$ on $U$.
- **Token:** $A(S)=C(S)$.
- **Transition:** $T(S,p)=\langle C(S)\setminus\{p\}\rangle$.

The covering pairs are the generators, and only relations still generated by the rest survive. Deleting $(a,b)$ from the chain $a\prec b\prec c$ leaves only $b\prec c$: the pair $a\prec c$ is lost as well.

### RD: deletion of one related pair, without closure

- **State:** an order $S$ on $U$.
- **Token:** a related pair $p$ for which $S\setminus\{p\}$ is still transitive.
- **Transition:** $T(S,p)=S\setminus\{p\}$.

A related pair is admissible exactly when it is covering, because only an element strictly between its ends could force it back (compare H3). So CD and RD have the same tokens and different results: deleting $(a,b)$ from the chain leaves both $a\prec c$ and $b\prec c$.

**Reclosure variant.** If any related pair may be deleted and the result is then closed, a covering pair behaves as in RD and a non-covering pair returns immediately. The variant turns inadmissible tokens into no-ops, so it must be declared.

### RW: rewiring of one covering pair

- **State:** an order $S$ on $U$.
- **Token:** $(p,q)$ with $p\in C(S)$, $q=(u,v)\ne p$, and $u,v$ incomparable in $S_p=\langle C(S)\setminus\{p\}\rangle$.
- **Transition:** $T(S,(p,q))=\langle S_p\cup\{q\}\rangle$.

Incomparability keeps the result acyclic and excludes a $q$ that is already implied, which would be a plain deletion. The intermediate $S_p$ is a valid order but is not a stage of the history. The step is *cover-preserving* when $q$ destroys no covering pair of $S_p$.

### SD: state-dependent deletion

- **State:** an order $S$ on $U$. No counter, log or history is stored.
- **Token:** $p\in C(S)$ whose deletion does not separate a connected component of the undirected graph with edges $C(S)$. Equivalently, $p$ lies on a cycle of that graph.
- **Transition:** as in CD.

What is allowed next depends on the structure of the current state. The partition of $U$ into components is preserved by stipulation, and the dead ends are exactly the states whose cover graph has no cycle.

### GD: deletion from a stored generating set (control)

- **State:** an acyclic set $E$ of pairs on $U$, possibly redundant.
- **Token:** any $e\in E$.
- **Transition:** $E\mapsto E\setminus\{e\}$. The associated order is $\langle E\rangle$.

This is not a model on orders. $\{(a,b),(b,c)\}$ and $\{(a,b),(b,c),(a,c)\}$ generate the same order but allow different steps, so $E$ carries information that the order does not. A decoder that is given $E$ must say so.

### Where hidden information could enter

| Source | Status here |
| --- | --- |
| Element names recording age or an event number | Excluded. Names only fix the carrier |
| Redundant generators | Present only in GD, and declared there |
| A counter, log or last token in the state | Excluded by TD4 for CD, RD, RW and SD |
| The origin class $O$ | Declared input (TD7) |
| The promise that a step occurred, or the count $n$ | Declared input (TD8) |
| A reading of the start | Declared input; see [pre and post readings](#pre-and-post-readings) |

## Four notions kept apart

- **Invariant.** $I(T(S,a))=I(S)$ for every admissible step.
- **Monotone quantity.** $m(T(S,a))\ge m(S)$ for every admissible step, or $\le$ for every step. It may stay constant.
- **Detector.** For an origin class $O$ and access $\alpha$, a map $d$ from readings to $\{0,1\}$. It is *sound* when $d(\alpha(S'))=1$ implies that every history from $O$ whose final state has that reading contains at least one step. It is *complete* when it returns 1 at every reading where that holds.
- **Decoder.** A map from readings to starts, tokens or histories. It is correct on a stated domain when it returns the true value for every history in that domain.

Restrict detector and decoder domains to attainable readings. For augmented access, compatibility requires agreement with every supplied item, including any promise. A step counts even when it is a no-op.

The five predicates that #318 separates have these typed forms. A history is *compatible* with a reading $v$ when it starts in $O$ and its full reading is $v$.

| Predicate at a reading $v$ | Meaning |
| --- | --- |
| Change detectable | Every compatible history has at least one step |
| Change attributable | Every compatible history contains a step of one declared event class |
| Event recoverable | Every compatible history has the same last token. This fails if the empty history is compatible |
| History recoverable | Exactly one history is compatible |
| Trace retained | A declared quantity of histories is constant on the compatible ones and not constant over all histories from $O$ |

## Statements

These are short arguments, *derived from local definitions*, provisional and not independently reviewed. They are not accepted results.

**TS1, detection depends on the origin class.** For access $\alpha$ depending only on the final state and a reachable reading $v$, change is detectable exactly when $v\notin\alpha(O)$. If $v=\alpha(S_0)$ with $S_0\in O$, the empty history from $S_0$ is compatible. If not, no empty history is compatible. The only sound and complete detector is therefore “$v\notin\alpha(O)$”. With $O=\Sigma$ nothing is ever detectable, in any model under this access. For augmented access, exclude instead the joint readings of empty histories from $O$. For example, a positive supplied count rules out every empty history even for unrestricted starts. Under labeled access, detectable change is also net change, $S'\ne S_0$ for every compatible history; it need not be change of isomorphism type (TC4).

**TS2, preserved quantities detect nothing.** If $I$ is an invariant and the decoder reads only $I(S')$, then $I(S')=I(S_0)\in I(O)$, and TS1 applies. This holds for every $O$. A monotone quantity can detect change: if $m$ falls by exactly one at each step and $m=k$ on all of $O$, then $k-m(S')$ is the number of steps. The evidence then comes from knowing $k$.

**TS3, both deletions reverse an insertion.** For incomparable $x,y$ in $R$, let $R^{+}=\langle R\cup\{(x,y)\}\rangle$.

1. $R$ results from an RD step deleting $(x,y)$ exactly when $R\cup\{(x,y)\}$ is already transitive.
2. $R$ results from a CD step deleting $(x,y)$ exactly when no covering pair $(a,b)$ of $R$ has $a\preceq x$ and $y\preceq b$ in $R$.

In each case the start is $R^{+}$. Part 1 is the definition read backwards. For part 2, $(x,y)$ is a covering pair of $R^{+}$ (H2). A covering pair $(a,b)$ of $R$ stops being covering in $R^{+}$ exactly when $a\preceq x$ and $y\preceq b$. If that condition holds, $x$ or $y$ lies strictly between $a$ and $b$, since $(a,b)\ne(x,y)$. Conversely, an element that newly lies between $a$ and $b$ needs a new pair on one side of it, and a new pair has first entry $\preceq x$ and second entry $\succeq y$; following the relations to $a$ and $b$ gives the condition. So when no such pair exists, $C(R^{+})=C(R)\cup\{(x,y)\}$, and deleting $(x,y)$ returns $R$. If one exists, deleting $(x,y)$ from $R^{+}$ loses that generator and does not return $R$. No other start is possible, because a start has $C(R)\cup\{(x,y)\}$ as its covering pairs.

**TS4, histories of CD.** Let $E\subseteq C(S)$. Then $C(\langle E\rangle)=E$: an element strictly between the ends of a pair of $E$ would also be between them in $S$, and the covers of $\langle E\rangle$ are among its generators. So $R$ is reachable from $S$ exactly when $C(R)\subseteq C(S)$, and the histories are all orderings of $C(S)\setminus C(R)$. Labeled endpoints therefore fix which events occurred and how many, and never fix the order of two or more.

**TS5, RD never reveals its last event.** Let access be the labeled result, with $O=\Sigma$ and a promise that at least one step occurred. If $R$ is a total order, no step leads to it. Otherwise at least two starts and two tokens are possible. *Argument.* Take incomparable $x,y$ and put $R_1=\langle R\cup\{(x,y)\}\rangle$ and $R_2=\langle R\cup\{(y,x)\}\rangle$. From $R_1$, covering pairs outside $R$ can be removed one at a time (H3), staying an order that contains $R$, until one pair outside $R$ is left. That pair is a possible last token. The same holds for $R_2$. The two pairs differ, because a pair $(u,v)$ in both $R_1$ and $R_2$ but not in $R$ would have $u\preceq x$ and $x\preceq v$, hence $u\prec v$ in $R$ already.

**TS6, CD results differ in what they reveal.** First classify labeled results with unrestricted starts before imposing the promise in TS5. Three cases occur:

- *No possible last step.* $a\prec b$, $a\prec c$ on three elements. Relating $b$ and $c$ either way destroys a covering pair, so by TS3 no CD step ends here. Only the empty CD history fits, so the promise would be inconsistent.
- *Exactly one.* $a\prec b\prec c$ and $a\prec d$ on four elements. By TS3 the pairs $(b,d)$ and $(c,d)$ destroy the cover $(a,d)$, and $(d,b)$ destroys $(a,b)$. Only $(d,c)$ remains. So the start had $a$ below $b$ and $d$, and both below $c$, and the last token was $(d,c)$.
- *Several.* Two unrelated elements: the token was $(a,b)$ or $(b,a)$.

The second case recovers the last event and its immediate predecessor given the promise. Here that predecessor is also the initial state. Its only incomparable pair is $b,d$, and either orientation destroys a cover from $a$ by TS3. Without the promise, TS1 applies and nothing is detected.

**TS7, visibility from a marked element.** For a CD, RD or SD step deleting $(x,y)$, $O_h$ changes exactly when $y\preceq h$ in the start. If $y\preceq h$, the pair $(x,y)$ was in the reading and is not afterwards. If not, no relation at or below $h$ uses $(x,y)$ in its generation, so all of them remain. For RW, it is sufficient for no change that neither $y\preceq h$ in $S$ nor $v\preceq h$ in $S_p$. A necessary condition was not worked out.

**TS8, rewiring.** $C(T(S,(p,q)))\subseteq C(S_p)\cup\{q\}$, so the number of covering pairs never rises. It can fall: with $a$ below each of $b,c,d$, replacing $(a,d)$ by $(b,c)$ also destroys $(a,c)$ and leaves two covering pairs from three. A cover-preserving step is undone by the token $(q,p)$, which is again admissible and cover-preserving. So under cover-preserving rewiring the number of covering pairs is an invariant by stipulation, the length of a history is not fixed by its endpoints, and a returned state looks like an untouched one.

**TS9, state dependence.** Under SD, $R$ is reachable from $S$ exactly when $C(R)\subseteq C(S)$ and the two cover graphs have the same components. Every ordering of the deleted pairs is then admissible, because each intermediate cover graph contains that of $R$ and so has the same components. The state-dependent condition restricts the reachable endpoints and gives no evidence about order.

## Examples and negative controls

Only listed relations and their consequences hold.

| Control | Witness | What it blocks |
| --- | --- | --- |
| TC1, unchanged state | The empty history, in every model. In GD, deleting $(a,c)$ from $\{(a,b),(b,c),(a,c)\}$ leaves the order unchanged. In the reclosure variant of RD, deleting $(a,c)$ from the chain is a no-op | “An event occurred, so the order changed” |
| TC2, two histories, same endpoint | CD or RD: $a\prec b$, $c\prec d$; delete the two pairs in either order. SD: $a,b$ both below $c,d,e$; delete $(a,c)$ and $(b,d)$ in either order. RW: $a\prec b$, $c\prec d$; replace $(a,b)$ by $(a,d)$ and $(c,d)$ by $(c,b)$ in either order | “The endpoint records the order of events” |
| TC3, distinct starts, same endpoint | CD: the chain $a\prec b\prec c$ without $(a,b)$, and $a\prec c$, $b\prec c$ without $(a,c)$, both give $b\prec c$. The starts are not isomorphic. RW on $\{a,b,c\}$: $a\prec b$ and $b\prec c$ can both become $a\prec c$ | “The endpoint records the start” |
| TC4, changed but isomorphic | RW on $\{a,b,c\}$: $a\prec b$ becomes $a\prec c$ | “A change of state is a change of type” |
| TC5, change invisible at a horizon | Delete $(b,c)$ from $a\prec b\prec c$. $O_b$ is unchanged in CD and RD. $O_c$ becomes $c$ alone in CD and $a\prec c$ in RD | “Every element sees every change” |
| TC6, non-isomorphic changes, same invariant value | In cover-preserving RW (TS8), start at $a\prec b\prec c$. Replace $(b,c)$ by $(a,c)$ or by $(c,a)$. Both moves preserve $(a,b)$ and the invariant cover count of two. The first result has two maximal elements and the second has one | “Equal cover counts mean equal changes” |
| TC7, type changes, quantity does not | RW: $a\prec b\prec c$ becomes $a\prec b$, $a\prec c$ when $(b,c)$ is replaced by $(a,c)$. Both have two covering pairs | “A constant quantity means no change” |
| TC8, constant on all states | $\lvert U\rvert$, in every model | “An invariant is a trace” |
| TC9, step without net change | RW: replace $(a,b)$ by $(a,c)$, then $(a,c)$ by $(a,b)$ | “Same state, so nothing happened”, and recovery of the number of steps |
| TC10, inadmissible token | RD: $(a,c)$ in the chain. It is undefined, not a no-op | Reading partiality as an event |
| TC11, wrong origin class | “The state is not a total order, so a deletion occurred” is sound when every start is total, and false when a start may have two unrelated elements | Detectors quoted without their origin class |
| TC12, event log | The state stored together with its token list | Recovery that only reads a supplied answer |

**A restricted origin, worked.** Let $O$ be the total orders on $\{a,b,c\}$ and let exactly one step occur. In both CD and RD the change is detected, because the result is not total. Under RD the two possible events leave non-isomorphic results: one has a pair of unrelated elements at the bottom, the other at the top. So the isomorphism class tells which covering pair of the chain was deleted. Under CD both events leave a two-element chain and a separate element, which are isomorphic, so it does not. The two deletion semantics therefore answer the same question differently and must not be interchanged. Named recovery fails for both: with $a\prec c$ and $b\prec c$ left by RD, the start may have had $a\prec b$ or $b\prec a$, and with $b\prec c$ left by CD, the element $a$ may have been at either end.

## Pre and post readings

Suppose the decoder has $\alpha(S')$ and is also given $\alpha(S_0)$.

- The reading $\alpha(S_0)$ need not be determined by the final state (TC3). It is always a declared input, equivalent to replacing $O$ by the starts in $O$ that have this reading.
- It is *informative side information* at a final reading $v$ exactly when $\alpha(S_0)$ takes more than one value over the histories compatible with $v$. If it takes one value, for example because $O$ has a single member, the decoder could already compute it.
- If $\alpha(S_0)\ne\alpha(S')$, a step certainly occurred. This is a comparison of two supplied readings, not evidence kept by the final state.
- Equal readings alone cannot certify a step. For labeled CD, RD or SD they force an empty history because every step strictly decreases the relation count. The history may be empty, invisible at that access (TC5) or self-cancelling (TC9).

## Falsification matrix

Each row is a claim someone might make. *Refuted* names a counterexample, and *holds* names the argument. In rows 3 to 8 the decoder reads labeled states. Rows 3 to 5 use $O=\Sigma$. GD is read through its order $\langle E\rangle$ in rows 1 and 2, through $E$ in rows 3 to 8 and through the pointed observation of its order in row 9.

| Claim | CD | RD | RW | SD | GD (control) |
| --- | --- | --- | --- | --- | --- |
| 1. Every step changes the order | Holds: $p$ is lost | Holds: $p$ is lost | Holds: $p$ is no longer covering | Holds, as CD | Refuted: TC1 |
| 2. Every step changes the isomorphism type | Holds: fewer related pairs | Holds: fewer related pairs | Refuted: TC4 | Holds, as CD | Refuted: TC1 |
| 3. The final state alone shows that a step occurred | Refuted: TS1 | Refuted: TS1 | Refuted: TS1 | Refuted: TS1 | Refuted: TS1 |
| 4. Given that a step occurred, every result identifies the last event | Refuted: TS6 | Refuted: TS5 | Refuted: TC3 | Refuted: the result in TC2 may have lost $(a,c)$ or $(b,d)$ last | Refuted: from no pairs on two elements |
| 5. Given that a step occurred, no result identifies the last event | Refuted: TS6 | **Holds: TS5** | Refuted on two elements: $b\prec a$ can only come from $a\prec b$ | Refuted: the TS6 example, whose start has a cycle | Refuted: $\{(a,b),(b,c)\}$ can only have lost $(a,c)$ |
| 6. Endpoints always fix the order of events | Refuted: TC2 | Refuted: TC2 | Refuted: TC2 | Refuted: TC2 | Refuted: as CD in TC2 |
| 7. Endpoints never fix the order of two or more events | Holds: TS4 | Refuted: from the chain to $a\prec b$, $(b,c)$ must go before $(a,c)$ | Not settled in general. Holds for cover-preserving steps, by detours (TS8) | Holds: TS9 | Holds: arcs can go in any order |
| 8. Endpoints fix the number of steps | Holds: cover count | Holds: pair count | Refuted: TC9 | Holds: cover count | Holds: arc count |
| 9. Every step is visible from every element | Refuted: TC5 | Refuted: TC5 | Refuted: TC4 with a further unrelated element as $h$ | Refuted: TS7 with $h$ minimal | Refuted: as TC5 |

**What would refute the statements.** TS3: an incomparable pair that meets the condition and whose deletion does not return $R$, or the reverse. TS4 or TS9: an ordering of the deleted pairs that is inadmissible. TS5: an order that is not total and has a single RD predecessor. TS6: a second CD predecessor of the four-element example. TS7: an RD or CD step that is visible without $y\preceq h$, or invisible with it. TS8: a rewiring that raises the cover count.

## Drafting check, not evidence

The drafting assistant ran a throwaway C# enumeration to look for errors. It covered every named order on one to five elements (4,231 at five), and every CD, RD, SD and RW step on them. It compared TS3, the closure fact in TS4, TS5, the deletion part of TS7, the cover count and reversal in TS8, and the dead-end description of SD. It found no counterexample. It did not check the unnamed statements, the pre and post readings or the reachability part of TS9. The number of named orders with no, one, or several possible last CD steps was 74, 72 and 73 on four elements, and 780, 840 and 2,611 on five. The code is not in the repository, is not a research artifact and proves nothing for larger carriers. A recorded computation belongs to [#325](https://github.com/cdcavell/RCDS/issues/325), after a separate authorization.

## Novelty risk

**High for every model.** No literature was searched, so nothing here may be called new.

| Item | Risk |
| --- | --- |
| RD | Very high. It is the existing insertion rule read backwards, restricted to steps that add one pair. The packet credits [single-pair covers](rcds-013-preliminary-definitions.md#follow-up-on-dean-and-keller) to Dean and Keller (1968) and the related lattice structure to Avann (1972) and Bouc (2013). TS5 may be a short consequence |
| CD | High. TS4 is a routine fact about minimal generators. By TS3, the orders with no predecessor are those to which no covering pair can be added without destroying another. That may be a known maximality condition on Hasse diagrams |
| RW | High. Exchange moves on graphs are a familiar idea, and the cover-preserving invariant is built into the rule |
| SD | High. TS9 follows directly from TS4 and appears to be a routine fact about connectivity |
| TS1 and TS2 | Close to tautologies. They are kept as controls, not as results |

**Unchecked leads for #320.** These come from general knowledge. No source was opened and no statement is attributed to them: transitive reduction of acyclic directed graphs; maximal or saturated Hasse diagrams and cover graphs; states without a predecessor in discrete dynamical systems; reversible and confluent graph rewriting.

## Recommendation

**Send one model, CD, to the source audit in #320.** RD goes with it as the required comparison, and SD as a restricted variant. This is a recommendation about where to look, not a target.

The question for the audit: *which finite orders have no predecessor under CD, and which have exactly one?* By TS3 this asks for which orders $R$ there is no, or exactly one, incomparable pair $(x,y)$ such that no covering pair $(a,b)$ of $R$ has $a\preceq x$ and $y\preceq b$.

| Model | Recommendation | Reason |
| --- | --- | --- |
| CD | **Audit** | Unlike under RD, the final state with the promise of a step reveals the event for some results and not for others, with no restriction on the start. Its admissibility rule is simpler than that of SD |
| RD | Comparison only | Settled in the negative by TS5, and close to the existing packet |
| RW | Compare in #320, as that issue requires; not recommended as target | Reversible steps erase evidence, and its natural invariant holds by stipulation |
| SD | Variant of CD only | State dependence limits endpoints but adds no evidence of order |
| GD | Do not audit | A control: its evidence sits in declared redundant data |

**Limits of the recommendation.**

1. CD does not give a positive answer to the question in #318. With an unrestricted start nothing shows that a step occurred (TS1). What the final state can show is that no CD step was the last one, or, given that one was, which.
2. The audit question may be an exercise or already known. If #320 finds that, the expansion should stop with C0 or Revise/defer.
3. The answer depends on CD being the only rule. Allowing insertions as well removes the conclusion that a state without a predecessor was never changed.

**Stop criteria carried to #320.** Stop if the question is found in a checked source with nothing left to reproduce; if it can be kept only by restricting $O$, supplying a count or adding a stored variable without declaring it; if a counterexample to TS3 to TS6 is found, which is then recorded; or if the argument needs a physical or temporal premise.

## State after Phase E0

| Deliverable of #319 | Where |
| --- | --- |
| Carriers, comparison, generators and closure, states, tokens, partial transition map, admissibility | [Common definitions](#common-definitions), [Models](#models) |
| Deletion semantics, rewiring, no-op, equivalences, histories, memory variables | [Models](#models), TD4 to TD6, [hidden information](#where-hidden-information-could-enter) |
| Invariant, monotone quantity, detector, decoder | [Four notions kept apart](#four-notions-kept-apart) |
| Six required examples | TC1 to TC3 and TC5 to TC8 |
| When a pre and post observation is side information | [Pre and post readings](#pre-and-post-readings) |
| Falsification matrix | [Falsification matrix](#falsification-matrix) |
| Novelty risk and recommendation | [Novelty risk](#novelty-risk), [Recommendation](#recommendation) |

No target is selected for reproduction, nothing is activated, and no proof obligation or code is created. #320 to #326 are not authorized by this record and each needs the maintainer's instruction. RCDS-013 stays Planned under Revise/defer, #315 stays open, and all other dispositions and review gates are unchanged. The site, preprint and laboratory summaries are left to #326.

## Revision and attribution

- 2026-12-24: First version. The question, model families, required examples and acceptance criteria come from #318 and #319, which OpenAI ChatGPT drafted at the maintainer's request. The definitions, statements, controls, matrix, drafting check and recommendation were prepared with AI assistance (Anthropic Claude) at the maintainer's request.

- 2026-12-24 (OpenAI Codex, AI-assisted PR review): This revision supersedes the TC6 witness in [the initial draft](https://github.com/cdcavell/RCDS/blob/11c97b5ad44c7c317f4fb2dce93c1015613ac8ef/docs/rcds-013-expansion-preliminary-definitions.md). The two CD deletions gave equal counts, but each reduced the count from three to two (TS4). The replacement uses the invariant of restricted RW. Also clarified access, empty histories, TS6 and equal readings.

**Review status:** AI-assisted planning draft; not independently reviewed.
