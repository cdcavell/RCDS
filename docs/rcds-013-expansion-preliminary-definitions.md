# RCDS-013 expansion — Formal models, admissibility and falsification controls

**Phase E0 planning record — 2026-12-24.** Lifecycle of RCDS-013: **Planned**, under Revise/defer. Review: **not independently reviewed**. Parent [#318](https://github.com/cdcavell/RCDS/issues/318); this phase [#319](https://github.com/cdcavell/RCDS/issues/319). The maintainer instructed this phase on 2026-12-24. This is a planning record, not an authoritative investigation record or a mathematical finding.

**Outcome in brief.** Four finite order models are typed, with one further model kept as a control. A final state alone never shows that a step occurred unless the declared starting class excludes that state. A quantity preserved by every step never shows it at all. One model, deletion of a covering pair followed by closure, is [recommended for the source audit](#recommendation) in [#320](https://github.com/cdcavell/RCDS/issues/320), with a serious concern that the question is elementary or already known. No target is selected.

**Phase E1 update, 2026-12-24.** The [source audit](#phase-e1-source-audit-and-target-recommendation-issue-320) for #320 found that model already published, with its inverse, and only elementary questions left. It recommended C0, no suitable bounded target, for this expansion, and the maintainer [chose C0](#maintainer-decision-c0-for-the-expansion-issue-320).

**Phase E2 update, 2026-12-24.** The maintainer kept C0 and authorized [planning only for #321](#phase-e2-planning-only-hidden-names-and-partial-views-issue-321), on deletion with hidden names and partial views. The results are elementary and give no reason to revise C0.

**Phase E3 update, 2026-12-24.** At the maintainer's instruction, [planning only for #322](#phase-e3-planning-only-reorganization-and-competing-histories-issue-322) covers rewiring, competing histories and inferred precedence. C0 is unchanged.

**Phase E4 update, 2026-12-24.** At the maintainer's instruction, [planning only for #323](#phase-e4-planning-only-state-rules-and-stored-history-issue-323) compares rules that read only the current order with rules that store part of their history. C0 is unchanged.

**Phase E5 update, 2026-12-24.** At the maintainer's instruction, [planning only for #324](#phase-e5-planning-only-what-a-final-reading-can-recover-issue-324) compares what the final order, its type, a partial view and numerical summaries can recover. C0 is unchanged.

**Phase E6 update, 2026-12-24.** At the maintainer's instruction, a [bounded C# specimen for #325](#phase-e6-bounded-c-specimen-and-synthesis-issue-325) compares the statements of Phases E0 to E5 with complete enumeration on small orders. No counterexample was found, which proves none of them. C0 is unchanged.

**Phase E7 update, 2026-12-24.** At the maintainer's instruction, the [site, preprint and laboratory](#phase-e7-presentation-on-the-site-preprint-and-laboratory-issue-326) now summarize this expansion for [#326](https://github.com/cdcavell/RCDS/issues/326), separately from the original add-only planning. C0 is unchanged.

**Closing review, 2026-12-24.** The [closing review](#closing-review-of-parent-issue-318) checks parent #318 against its acceptance criteria. One is not met as worded, because the C# specimen was written without an approved target. The maintainer [accepted that exception](#maintainer-disposition-of-318) and approved closing #318. C0 is unchanged.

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

## Phase E1: source audit and target recommendation (issue #320)

**Date:** 2026-12-24. **Planning only; not independently reviewed.** The maintainer instructed this phase after [PR #327](https://github.com/cdcavell/RCDS/pull/327) merged. The Phase E0 text above is pinned at [5e6dcc8](https://github.com/cdcavell/RCDS/blob/5e6dcc8/docs/rcds-013-expansion-preliminary-definitions.md) and unchanged except for the outcome summary at the top. Statements in E0 that no source was searched describe E0 only.

**Result in brief.**

- **The recommended deletion rule is already published.** CD and RD match the deletion branches of the *link move* and *relation move*, respectively, in Henson, Rideout, Sorkin and Surya (§3, pp. 8–10). Both moves also allow insertion and unchanged outcomes. The recovery claims below concern deletion-only histories. For natural labels the source requires $x<y$. For unrestricted named orders we apply TS3(2) to each orientation separately and call each qualifying ordered pair suitable.
- The E0 audit question therefore asks which orders have no, or exactly one, suitable pair. No checked source states or answers it. What can be said beyond the definition is a short general fact about families closed under taking subsets ([AU2](#what-the-audit-adds-locally)), and not a fact about orders.
- Every candidate for a history-sensitive quantity turned out to be a count, a supplied item, a stipulation or that general fact.
- **Recommendation: C0, no suitable bounded target, for this expansion.** E2 to E6 should not start. The maintainer has since [chosen C0](#maintainer-decision-c0-for-the-expansion-issue-320).

### Source register for Phase E1

**S** marks what a source states and **L** marks local reasoning here. All were consulted on 2026-12-24.

| Source and version | Checked here | Limits |
| --- | --- | --- |
| Henson, Rideout, Sorkin and Surya [@henson2017onset], [arXiv:1504.05902v1](https://arxiv.org/abs/1504.05902v1) | §2.1, pp. 3–4 (natural labels, *link*); §3, pp. 7–10 (Markov chain, both moves, both pair definitions, detailed balance) | Not compared with the Experimental Mathematics printing. Numerical results not audited |
| Kozieł and Sulkowska [@koziel2020uniform], [arXiv:1810.05446v1](https://arxiv.org/abs/1810.05446v1) | §§3–4, pp. 3–7: Lemma 3.3, Definitions 4.1 and 4.3 | Not compared with the Information Sciences printing. Simulations not audited |
| Goranci, Karczmarz, Momeni and Parotsidis [@goranci2025fully], [arXiv:2504.18161v1](https://arxiv.org/abs/2504.18161v1) | Introduction, pp. 1–2; Theorem 2.1, p. 5 | Used first as a secondary source for the theorem of Aho, Garey and Ullman. Algorithms not audited |
| Aho, Garey and Ullman [@aho1972transitive], a scan of the journal article supplied by the maintainer | §§1–2, pp. 131–134: definitions, Theorem 1 and Lemmas 1 and 2 with proofs, p. 132, and the remark on redundant arcs, p. 133 | Added after the first version of this audit. The complexity results, pp. 135–137, were not audited. The scan is not copied here |
| Arrighi, Costes and Maignan [@arrighi2026causal], [arXiv:2609.25188v1](https://arxiv.org/abs/2609.25188v1) | Introduction, p. 3; Definitions 1 and 2, p. 12; the acyclicity remark, p. 24; the closing remark on reversibility | Preprint. Theorems not audited |
| Bouc [@bouc2013posetofposets], [arXiv:1311.2219v1](https://arxiv.org/abs/1311.2219v1) | Reread: Lemma 3.4, Proposition 3.8, Theorem 4.1, pp. 4–6. New: Lemma 5.1, Notation 5.3 and the statement of Theorem 5.4, pp. 6–7 | Homotopy statements not checked |
| Dean and Keller [@dean1968natural], publisher PDF | Reread as page images: Lemmas 1.1 to 1.4 and the construction after them, pp. 536–538 | The rest of §1 rests on the [earlier reading](rcds-013-preliminary-definitions.md#follow-up-on-dean-and-keller) |
| Avann [@avann1972lattice], the scan the maintainer supplied earlier | Reread as page images: pp. 95–98, including Theorem 1 | The rest rests on the [earlier reading](rcds-013-preliminary-definitions.md#follow-up-on-avann) |

**Not opened.** Nothing is attributed to these beyond what a checked source says about them.

| Lead | State |
| --- | --- |
| A. Björner and V. Welker, “Complexes of Directed Graphs”, SIAM Journal on Discrete Mathematics 12 (1999), 413–424, DOI 10.1137/S0895480198338724 | Still unread; no accessible copy was found. It might treat families of directed graphs closed under deletion, which is the setting of AU2 |
| G. Brinkmann and B. D. McKay, “Posets on up to 16 Points”, Order (2002), DOI 10.1023/A:1016543307592 | Found by search only; the author's copy was not reachable. An enumeration, not needed for the recommendation |
| Critical pairs in the dimension theory of ordered sets | Not searched. A likely place for TS5 |
| Recovering the history of growing networks | Search results only. They concern random growth, which no model here has |

**Search record.** Queries combined: maximal Hasse diagrams and transitively reduced graphs; orders compared by covering pairs; Markov chains on orders; maintaining a transitive reduction under insertion and deletion; complexes of directed graphs; states without a predecessor and graph rewriting; link moves for causal sets; exchange of covering pairs; and history recovery from a final network. Search summaries were used to find sources, not as evidence. No search was made for SD on its own, beyond the graph-rewriting query.

### What the sources say about each model

| Model | Source result (S) | Relation (L) | Not found |
| --- | --- | --- | --- |
| CD | Henson et al., p. 9: removing a link deletes all relations from the inclusive past of $x$ to the inclusive future of $y$ and restores those still implied. In the reverse direction a link is inserted for a suitable pair. They describe this as deleting or inserting an edge of the Hasse diagram | The same step as CD, by AU1. “Suitable pair”, p. 8, is the condition in TS3(2) for $x<y$. That the inverse move is the only way back, p. 10, is the core of TS3 | Orders with no or one suitable pair; histories; recovery |
| RD | Henson et al., pp. 8–9: the relation move removes one linked pair, or adds a *critical pair*. Bouc, Lemma 5.1, p. 6: minimal incomparable pairs in the product order defined there are the incomparable $(x,y)$ with $\{z\prec x\}\subseteq\{z\prec y\}$ and $\{z\succ y\}\subseteq\{z\succ x\}$. Dean and Keller, Lemmas 1.3 and 1.4: covers under inclusion differ by one pair | By TS3(1) the inclusions are exactly what keeps a single insertion between incomparable elements transitive. The reverse is RD | TS5, that every order that is not total has at least two possible last RD tokens |
| RW | No source checked treats the replacement of one covering pair as one step | A cover-preserving RW step is one link removal followed by one link insertion. A step that is not cover-preserving is not a pair of link moves | A treatment of RW itself |
| SD | None | TS9 stays a routine consequence of TS4 and connectivity | Any source for this rule |
| GD | Kozieł and Sulkowska, Definition 4.1, p. 5, after an earlier chain they cite: add or delete one arc of an acyclic graph. Lemma 3.3, p. 4: the number of graphs with the same closure is $2^{l-r}$, for $l$ arcs in the closure and $r$ in the reduction | GD is the deletion half. The lemma measures what a stored generating set adds to the order: $l-r$ independent yes-or-no choices | Anything on recovery |
| Generators (TD2) | Aho, Garey and Ullman, Theorem 1, p. 132: a finite acyclic directed graph has exactly one minimal graph with the same closure, the intersection of all graphs with that closure. By p. 133 it is found by deleting redundant arcs in any order. Goranci et al., Theorem 2.1, restate this | $S=\langle C(S)\rangle$ and the least generating set in TD2, for graphs without loops. The closure fact in TS4 follows in one line: an arc redundant in a subset of $C(S)$ would be redundant in $C(S)$ | Deletion of an arc that is not redundant, which is a CD step; predecessors; histories |

**Bouc, Dean and Keller, and Avann do not treat CD.** All three compare orders by inclusion of *related pairs*. CD compares them by inclusion of *covering pairs* (TS4), which is a different ordering of the same set. From $a\prec b\prec c$, deleting $(a,b)$ is one CD step, but the result has two related pairs fewer. Their support is therefore for RD and for the insertion formula (Dean and Keller, Lemma 1.2), and must not be cited for CD.

**Graph rewriting.** Arrighi, Costes and Maignan rewrite acyclic graphs by local rules, so their admissible steps depend on the current graph, as in SD. Their vertices are events that carry time tags (Definition 1, p. 12), and the graphs are not closed or reduced. Under TD4 such a tag is a declared memory variable. The model does not transfer, and none of its physical language is used here.

**A wording point in the source.** Henson et al. remark on p. 10 that a link inserted for a suitable pair creates no further links, and that this could serve as the definition. Read literally it is too weak: inserting any incomparable pair creates no covering pair other than itself (H2). With $a\prec b$ and $a\prec c$, inserting $(b,c)$ creates no further link, but it destroys $(a,c)$, and the pair is not suitable. The property that matches their definition on p. 8 is that no existing link is destroyed. Their algorithm uses the definition, so it is unaffected.

### What the audit adds locally

These are *derived from local definitions*, elementary and not independently reviewed. No novelty is claimed.

**AU1, the deletion branch of the link move is CD.** Here “unrelated” means incomparable in TD1, excluding equality. Outside the indicated rectangle no generating path can use $(x,y)$, so those relations survive. Let $(x,y)$ be a covering pair of $S$. A pair $(u,v)$ with $u\preceq x$ and $y\preceq v$ survives the CD step exactly when some $w$ with $u\prec w\prec v$ is unrelated to $x$ or to $y$, which is the source's rule for restoring it. *Argument.* If $(u,v)$ survives, follow a chain of covering pairs from $u$ to $v$ that avoids $(x,y)$, and let $w$ be the first element on it that is not $\preceq x$. If $y\preceq w$, its predecessor $p\preceq x$ gives $p\preceq x\prec y\preceq w$, so $(p,w)=(x,y)$, which was avoided. So $w$ is neither $\preceq x$ nor $\succeq y$. Being related to both would then need $x\prec w\prec y$, which is excluded. Conversely, let $w$ be such an element. If a chain from $u$ to $w$ or from $w$ to $v$ used $(x,y)$, then $w$ would be related to both $x$ and $y$. So both chains survive.

**AU2, one predecessor means one step.** Let $\mathcal F$ be any family of finite sets that contains every subset of its members, and let a step delete one element. If $R\in\mathcal F$ has exactly one predecessor $R\cup\{p\}$, then $R\cup\{p\}$ has none. *Argument.* If $R\cup\{p,q\}\in\mathcal F$ with $q\notin R\cup\{p\}$, then $R\cup\{q\}\in\mathcal F$ is a second predecessor of $R$.

By TS4 the sets $C(S)$ form such a family, and CD deletes one element. So for CD, with unrestricted starts, labeled access and the promise that a step occurred, the following are equivalent: the last event is recoverable, the whole history is recoverable, and the result has exactly one suitable pair, in either orientation. The history then has exactly one step. This generalizes the second case of TS6.

**What this means for the question.** CD's one positive answer covers only one-step histories. It uses nothing about orders except that deleting covers gives covers. It also needs the promise, as TS1 requires.

**AU3, natural labels are extra information.** The source works with orders on $\{0,\ldots,n-1\}$ in which $x\prec y$ implies $x<y$. Take two unrelated elements $0$ and $1$. With natural labels and a promised CD deletion, the only possible last token is $(0,1)$. With unrestricted labels it may also be $(1,0)$. So the number of suitable pairs under natural labels must not be used for named orders without that restriction. In the terms of TD7, natural labeling is a restricted origin class.

**Drafting check, not evidence.** A throwaway C# enumeration of all named orders on one to five elements compared the source's two link-move rules with CD (16,780 deletions on five elements), the suitable-pair condition with the actual CD predecessors, AU2 for CD, and the wording point. It found no counterexample, and gave the same none, one and several counts as E0. It is not in the repository and proves nothing for larger carriers.

### Are the alleged traces nontrivial?

| Candidate | Models | What it is | Verdict |
| --- | --- | --- | --- |
| Drop in the number of covering pairs | CD, SD | A step count, once the starting count is supplied (TS2) | Counting |
| Drop in the number of related pairs | RD | Rank in Avann's Theorem 1 | Counting |
| Set of deleted events, from both endpoints | CD, SD | A set difference (TS4) | Reads a supplied start |
| Last event, given that a step occurred | CD | Exactly one suitable pair, hence a one-step history (AU2) | Genuine but elementary, and not specific to orders |
| Last event, given that a step occurred | RD | Never recoverable (TS5) | Negative |
| “No predecessor, so no CD step was last” | CD | Absence of a suitable pair | The definition restated. An insertion ending at this state would defeat the inference that the history was empty. It cannot make a CD deletion a possible last step |
| Number of covering pairs | Cover-preserving RW | Preserved because the rule says so (TS8) | Stipulation; detects nothing (TS2) |
| Components of the cover graph | SD | Preserved because the rule says so (TS9) | Stipulation; detects nothing |
| Redundant generators | GD | Extra stored choices, counted by Lemma 3.3 of Kozieł and Sulkowska | Stored encoding |
| Isomorphism class after one step from a chain | RD against CD | Separates events only because the start is declared to be total | Side information |

**Removal compared with reorganization.**

| Point | Removal (CD, RD) | Reorganization (RW) |
| --- | --- | --- |
| Prior art | Both step rules and their inverses are published | Not found as one step. Cover-preserving RW decomposes into two published moves |
| Can a state repeat? | No. Each step loses a pair | Yes. Cover-preserving steps can be undone (TS8, TC9). A drop in cover count cannot be reversed by RW |
| Evidence in the final state | None without a promise or restricted start. With the promise, CD recovers one-step histories only | On three or more elements, distinct starts can agree (TC3). The natural invariant is stipulated |
| Suitable as a target? | No: the step is known, and what remains is elementary | No: there is no source to reproduce, and no evidence claim to test |

### Comparison with the add-only packet and review #315

| Add-only packet | This expansion |
| --- | --- |
| Rule: insert a pair, then close. A pair may destroy covers | CD inverts only the insertions that destroy no cover (TS3) |
| Possible last tokens are the covering pairs of the result (H3), so they are read directly from the result | Possible last CD tokens are the suitable pairs of the result, which are incomparable in it |
| $B_{13}$ covers inclusion of related pairs | Bears on RD, not on CD |
| $Q_{13}$: endpoints known; when does the order of insertions matter? | For CD it never shows (TS4), so there is no counterpart to pursue |

Review #315 is pinned to the add-only packet and its scopes A to D do not include this record. The rereading found nothing that changes the packet's attributions. RCDS-013 stays under Revise/defer, $B_{13}$ stays unselected and #315 stays open. Nothing here is a review of the packet.

### Recommendation of Phase E1

**C0: no suitable bounded target for this expansion.** This is a judgement about the models and sources considered, not a proof that no target exists.

| Stop criterion from E0 | Finding |
| --- | --- |
| Found in a checked source with nothing left to reproduce | **Largely met.** The model, its inverse and the deciding condition are published. The question about no or one suitable pair was not found, so there is no source result to reproduce for it |
| Kept only by restricting $O$, supplying a count or adding a stored variable *without declaring it* | Not met, because the inputs are declared. But every positive answer needs one |
| Counterexample to TS3 to TS6 | None found |
| Needs a physical or temporal premise | Not met |
| #320: only elementary results | **Met** |

**Strongest candidate, not recommended.** If the maintainer prefers a target, the only precise one that a checked source supports is the following.

- **Proposition, $K_{13}$.** For a finite order $S$ and a covering pair $p=(x,y)$, removing $p$ by the link move gives the order generated by $C(S)\setminus\{p\}$, and $(x,y)$ is a suitable pair of the result. For an order $R$ and a suitable pair, insertion gives an order with covering pairs $C(R)\cup\{(x,y)\}$. The two moves are mutually inverse, and link moves connect any two orders.
- **Assumptions.** Finite carrier with natural labels, as in the source; for named orders, transfer one step at a time along a linear extension of the larger order.
- **Attribution.** Henson, Rideout, Sorkin and Surya, §3, pp. 8–10. The source argues briefly rather than stating a numbered theorem.
- **Would refute it.** A removal that loses another covering pair or creates a new one; an insertion for a suitable pair that destroys a covering pair; or two orders not connected by link moves.
- **Finite tests.** Compare the literal move with the closure definition on every order with at most five elements; test AU3's two-element case and the $(b,c)$ insertion above as negative controls.
- **Why not.** It verifies a simulation step. It says nothing about evidence of past change, which is the question in #318.

| Alternative | Assessment |
| --- | --- |
| Revise/defer | Reasonable if the maintainer wants to keep the question open for a new model. No revision tested here suggests one |
| CD as a local proposition, without a source | Not recommended: AU2 already gives the informative part in two lines |
| RW or SD | Not recommended: no source, and their invariants are stipulated |

**What would justify reopening.** A checked source that characterizes orders by their suitable pairs in other terms; a rule in which evidence survives more than one step from an unrestricted start with only the promise; or a maintainer revision of the question. Unnamed comparison and horizon access were not audited for CD.

### Gate and decision requested

The maintainer was asked to choose C0, Revise/defer, or $K_{13}$ (answered [below](#maintainer-decision-c0-for-the-expansion-issue-320)). Choosing $K_{13}$ would select a target only. Activation would be a separate decision with its own record change.

| Requirement of #320 | Where |
| --- | --- |
| Bounded audit with editions, locators, checks and gaps | [Source register](#source-register-for-phase-e1) |
| Overlap with Bouc, Dean and Keller, and Avann | [Models and sources](#what-the-sources-say-about-each-model) |
| Removal against reorganization; triviality of each invariant | [Traces](#are-the-alleged-traces-nontrivial) |
| One candidate, or C0 | [Recommendation](#recommendation-of-phase-e1) |
| Comparison with the add-only packet and #315 | [Comparison](#comparison-with-the-add-only-packet-and-review-315) |

No target is selected, nothing is activated, and no proof obligation, recorded computation or code is created. #321 to #326 are not authorized. All earlier dispositions and review gates are unchanged.

## Maintainer decision: C0 for the expansion (issue #320)

**Date:** 2026-12-24. After the audit, the maintainer was offered C0, Revise/defer and $K_{13}$, and chose **C0: no suitable bounded target**. No reason was stated, and none is supplied here.

| Item | State |
| --- | --- |
| The expansion proposed in [#318](https://github.com/cdcavell/RCDS/issues/318) | Stops at Phase E1 under its own gate |
| CD, RD, RW, SD and GD | Kept as planning definitions. None is a target |
| $K_{13}$ | Offered without a recommendation, not selected |
| TS1 to TS9 and AU1 to AU3 | Local planning arguments; not independently reviewed and not accepted results |
| [#321](https://github.com/cdcavell/RCDS/issues/321) to [#326](https://github.com/cdcavell/RCDS/issues/326) | Not authorized and not started. Whether to keep these issues or #318 open is the maintainer's choice |
| RCDS-013 | Unchanged: Planned, under Revise/defer, not independently reviewed. Review [#315](https://github.com/cdcavell/RCDS/issues/315) stays open |

C0 applies to the models and sources considered here. It does not show that no target exists, and it does not answer the question in #318. Björner and Welker (1999) was unread when the decision was made. Reopening needs the maintainer's instruction; the [reopening conditions](#recommendation-of-phase-e1) above are suggestions of the drafting assistant.

## Phase E2, planning only: hidden names and partial views (issue #321)

**Date:** 2026-12-24. **Planning only; not independently reviewed.** Issue #321 is conditional on an approved target, and [C0](#maintainer-decision-c0-for-the-expansion-issue-320) left none. The maintainer was shown this conflict and authorized #321 as planning on the gaps that Phase E1 left open, “while preserving C0 and avoiding premature activation”. C0 is unchanged. The E0 and E1 text is pinned at [729ace8](https://github.com/cdcavell/RCDS/blob/729ace8/docs/rcds-013-expansion-preliminary-definitions.md) and unchanged except for the update note at the top.

**The gaps.** Phase E1 noted that unnamed comparison and horizon access were [not audited for CD](#recommendation-of-phase-e1). Both are treated here, with RD as the comparison that #321 requires.

**Result in brief.**

- **Hidden names.** The last deletion is recoverable up to renaming exactly when the possible last tokens form one orbit under the symmetries of the result ([UH1](#deletion-with-hidden-names)). This happens for more results than with names, because the question asked is weaker.
- **Only the last step.** From an unrestricted start, no final reading can show that more than one step occurred, in any of the models here (UH3).
- **Partial views.** A marked element that does not see the whole carrier cannot tell whether the last deletion was inside or outside its view (UH5). If it sees everything, the case reduces to hidden names (UH6).
- **Assessment.** These are short general arguments about symmetry and about the last step of a history. They give no reason to revise C0.

### Conventions for this phase

CD, RD, the readings and the predicates are those of [Phase E0](#common-definitions). *Suitable pair* is the condition of TS3(2), applied to ordered pairs. A *predecessor* of $R$ is a pair $(S,p)$ of a start and an admissible token with $T(S,p)=R$. Detection questions drop the promise and admit empty histories. For recovery, unless stated otherwise $O=\Sigma$, and the decoder is promised that at least one step occurred.

**Event type.** With names hidden, a token has no identity apart from its state. The *type* of an event is the isomorphism class of $(S,p)$, as TD6 requires. The mark belongs to the observation only. Event isomorphisms need not preserve it. Recovering a type is a weaker achievement than recovering a named token, and the two must not be quoted as the same result.

### Deletion with hidden names

These statements are *derived from local definitions*, elementary and not independently reviewed. No novelty is claimed.

**UH1, event types are orbits.** For CD, the possible types of the last event, given the isomorphism class of the result $R$, correspond one to one to the orbits of $\mathrm{Aut}(R)$ on the suitable pairs of $R$. For RD the same holds for the pairs that TS3(1) allows. *Argument.* Rename every compatible history so that its result is $R$. Its last step is then a predecessor of $R$, which TS3 identifies with one pair. An isomorphism between two predecessors $(S,p)$ and $(S',p')$ of $R$ carries result to result, so it is an automorphism of $R$ taking $p$ to $p'$. Conversely, an automorphism of $R$ taking $p$ to $p'$ carries the start $\langle R\cup\{p\}\rangle$ to $\langle R\cup\{p'\}\rangle$.

So the last event type is recoverable exactly when there is one orbit. A result with one suitable pair always qualifies. So do others:

- **CD, two unrelated elements.** $(a,b)$ and $(b,a)$ are exchanged by symmetry. The named event is lost (TS6), but its type is not: a two-element chain lost its only pair.
- **RD, $a\prec b$ and $a\prec c$.** The possible last tokens $(b,c)$ and $(c,b)$ are exchanged. TS5 says that RD never reveals its last *named* event. It does not extend to event types.

**UH2, one type does not mean one step.** AU2 fails for event types. Let $k\ge2$ and let $R$ have $a\prec b\prec c$ and $a\prec d_i$ for $i=1,\ldots,k$. The suitable pairs are exactly the $(d_i,c)$, and permuting the $d_i$ makes them one orbit. The last event type is therefore recoverable. The histories compatible with $R$ have every length from $1$ to $k$. *Argument.* Any other pair between incomparable elements ends at $b$ or at some $d_j$ and would destroy the cover from $a$ to that element, by TS3. Inserting $(d_1,c)$ leaves the same condition for the remaining $d_i$, and after all $k$ insertions no pair is suitable.

**UH3, nothing before the last step is shown.** Let $O$ be closed under steps, as $\Sigma$ is, and let access depend only on the final state. If a reading is compatible with a history of $m\ge1$ steps, it is compatible with a history of one step. *Argument.* Start at the state before the last step. It is in $O$, and the final state is the same. Hence:

1. no reading shows that two or more steps occurred;
2. if a whole history is recoverable, even up to renaming, it has exactly one step.

This uses nothing about orders and holds for CD, RD, RW, SD and GD under every final-state access in TD8. It can fail when a count is supplied or when $O$ is not closed. For example, if every start has $k$ covering pairs, the cover count gives the number of CD steps (TS2).

**UH4, both endpoint types do not fix the event type.** With names, the two endpoints of a CD history fix which events occurred (TS4). Without names they need not. Deleting $(a,b)$ or $(b,c)$ from $a\prec b\prec c$ gives the same start type and the same result type, a two-element chain with a separate element. The chain has no symmetry exchanging the two covers, so the event types differ. The number of steps is still fixed, because the cover count depends only on the type.

**Detection.** By TS1, change is detectable from the type of $R$ exactly when no member of $O$ is isomorphic to $R$. This is never easier than with names, and can be harder. Let $O$ contain only the chain $a\prec b\prec c$ and the order whose one relation is $b\prec c$. The result with one relation $a\prec b$ is outside $O$, so with names a deletion is certain. Its type occurs in $O$, so without names it is not.

### Deletion seen from a marked element

The mark $h$ is supplied and fixed, and $n=\lvert U\rvert$ is known because the decoder knows the model. By TS7, a deletion of $(x,y)$ changes the reading $O_h$ exactly when $y\preceq h$ in the start.

**UH5, a partial view never places the last event.** Suppose the reading $O_h(R)$ has fewer than $n$ elements. Then it is compatible with a last CD step that changed the reading and with one that did not. The named token and visibility are both ambiguous. *Argument.* Take the state in which the elements outside the reading are unrelated to everything, and let $w$ be one of them. No covering pair involves $w$, so $(w,h)$ and $(h,w)$ are both suitable by TS3. Deleting $(w,h)$ from the start it defines removes $w$ from the view. Deleting $(h,w)$ from the start it defines leaves the view unchanged. Both give the same final reading. Both rules admit $(w,h)$ and $(d,w)$ with $d$ minimal in the reading. Each insertion adds just one pair because $w$ is isolated and $h$ is maximal or $d$ minimal, respectively. Only the first deletion changes the view.

**Exception for unmarked event types.** On two elements a partial reading consists of $h$ alone. Both orientations yield the same event type under either rule, a chain losing its only pair. Exchanging the elements moves the mark, so this does not settle visibility.

For $n\ge3$ the type is ambiguous. If the view has at least two elements, $h$ was already nonminimal in the isolated extension. Adding $(w,h)$ preserves the number of minimal elements, whereas adding $(d,w)$ reduces it by one. The starts are nonisomorphic. For a singleton view choose distinct outsiders $w,z$. Compare deleting $(w,h)$ from the sole relation $w\prec h$ with deleting it from $w\prec h$, $w\prec z$, all remaining elements isolated. The starts have different relation counts and both results show only $h$.

**UH6, a full view is the unnamed case.** If the reading has $n$ elements, $h$ is the maximum of $R$, and the reading is the isomorphism class of $R$. Every isomorphism preserves a maximum, so the mark adds nothing. UH1 applies and the last step was certainly visible. For CD the smallest carrier with a full reading and a recoverable event type has four elements: $a\prec b\prec h$ and $c\prec h$. The only suitable pair is $(a,c)$, so the start had $a$ below $b$ and $c$, and both below $h$. *Argument for the smallest size.* On at most three elements, an order with maximum $h$ and an incomparable pair is $a\prec h$, $b\prec h$. Either orientation of $a,b$ destroys a cover to $h$. For RD both orientations are admissible inverse insertions and are exchanged by symmetry, so three elements suffice. Smaller full views are total orders and have no RD predecessor.

**Detection from a view.** Let $O$ be the orders with $h$ as maximum. Then a step is certain exactly when the reading has fewer than $n$ elements: a full reading is itself the reading of a start in $O$. The evidence is the shortfall against a supplied $n$ under a supplied origin class. If instead all finite carrier sizes and unrestricted starts are allowed, any reading admits a larger carrier with at least three elements. UH5 then rules out recovery of the token, its type and visibility. This argument drops the maximum-at-start restriction.

### Named, unnamed and pointed readings compared

All rows assume $O=\Sigma$. Rows 2 to 5 also assume the promise of at least one step.

| Question | CD, labeled | CD, type only | CD, view from $h$ | RD, labeled | RD, type only |
| --- | --- | --- | --- | --- | --- |
| 1. Is a step ever detectable without the promise? | No: TS1 | No: TS1 | No: TS1 | No: TS1 | No: TS1 |
| 2. Is the last event ever recoverable? | Yes: exactly one suitable pair | Type only: exactly one orbit (UH1) | Type only: one orbit in a full view, or a partial view on two elements (UH5, UH6) | No: TS5 | Type only: exactly one orbit (UH1) |
| 3. If so, was there only one step? | Yes: AU2 | Not always: UH2 | Not always: $a\prec b\prec h$, $d_1\prec h$, $d_2\prec h$ | Does not arise | Not always: three unrelated elements |
| 4. Are two or more steps ever shown? | No: UH3 | No: UH3 | No: UH3 | No: UH3 | No: UH3 |
| 5. Do both endpoint readings fix the events? | Yes: TS4 | No: UH4 | No: with $h$ isolated, either cover of a disjoint three-element chain can be deleted (UH4) | Yes: the set difference | No: see below |

*Row 3, view from $h$.* The suitable pairs of $a\prec b\prec h$, $d_1\prec h$, $d_2\prec h$ are $(a,d_1)$ and $(a,d_2)$, which form one orbit. After one is inserted the other is still suitable, so histories of one and two steps fit.

*Row 5, RD by type.* From $a\prec b\prec c$ to a single remaining pair takes two RD steps. The first may delete $(b,c)$, leaving $a\prec b$, $a\prec c$, or $(a,b)$, leaving $a\prec c$, $b\prec c$. These intermediate types differ, so the event types differ although both endpoint types agree.

### Preserved, changed and too weak

| Quantity under a CD or RD step | Behaviour | What it can show |
| --- | --- | --- |
| Carrier size | Preserved | Nothing (TS2, TC8) |
| Named order and isomorphism type | Always change | A step, only relative to a declared $O$ |
| Number of covering pairs, CD | Falls by one | The number of steps, if the starting value is supplied |
| Number of covering pairs, RD | May fall, stay or rise. Deleting $(a,b)$ from the three-element chain leaves it at two | Not a step count |
| Number of related pairs | Falls by one under RD and by at least one under CD | The number of steps under RD, if the starting value is supplied |
| Number of elements at or below $h$ | Never rises | A step, if the starting value is supplied and is larger |
| Orbits of suitable pairs | A property of the result alone | The last event type, given the promise. Never that a step occurred |

The last row is a property of the present structure. It is not an event trace: the same structure has it when no step occurred.

### Sources for Phase E2

The search was bounded and does not support a novelty claim. Four queries combined pseudosimilar vertices and edges; deletion of covering pairs up to isomorphism and reconstruction of orders; generation of structures up to isomorphism by orbits of extensions; and stems and partial information in unlabeled causal sets. Three sources were opened. **S** marks what a source states and **L** marks local reasoning.

| Source and version | Checked here | Relation |
| --- | --- | --- |
| Stolee [@stolee2011isomorph], [arXiv:1104.5261v1](https://arxiv.org/abs/1104.5261v1) | §2.2, p. 3; §2.3, p. 4; the remark on duplicate deletions, p. 12 | S: for extensions of a graph by a path between two vertices, extensions at pairs in one orbit of the automorphism group are isomorphic, and one pair per orbit suffices. S, p. 12: two edge deletions can be isomorphic although the edges are not in one orbit. L: UH1 is the same orbit argument for orders. The method is not presented there as new, and orders are not treated |
| Ivanov [@ivanov2026pseudosimilarity], [arXiv:2609.00394v1](https://arxiv.org/abs/2609.00394v1) | §1, p. 1: definitions of similar, removal-similar and pseudosimilar | S: two vertices are pseudosimilar when their deletions are isomorphic but no automorphism exchanges them; credited there to Harary and Palmer. L: UH4 is the analogous situation for covering pairs. The rest was not audited |
| Dowker, Imambaccus, Owens, Sorkin and Zalel [@dowker2020covariant], [arXiv:1910.07292v2](https://arxiv.org/abs/1910.07292v2) | §2.1, p. 5 (stem); §2.2, p. 7 (unlabeled causal sets, stems in them) | S: a stem is a finite part that contains everything below its members. L: the elements at or below $h$ form a stem, so a pointed reading is a marked stem type. Growth there adds elements and never deletes relations, so nothing transfers to CD |

**Not opened.** Nothing is attributed to these: B. D. McKay's work on isomorph-free generation, the likely primary source for the orbit argument; Harary and Palmer on similar points; the literature on reconstructing orders from element-deleted parts; and Björner and Welker (1999), still unread. No source was found for UH2, UH5 or UH6, and the search was too narrow to say that none exists.

### Drafting check for Phase E2, not evidence

The drafting assistant ran a throwaway C# enumeration of all orders up to isomorphism on one to six elements. It compared the literal CD and RD predecessors with UH1, checked AU2 again, and on at most five elements checked UH5, UH6 and TS7 at every mark, for CD only. It found no counterexample. The number of CD results by event type was:

| Elements | Isomorphism classes | No predecessor | One event type | Of these, one suitable pair | Several event types |
| --- | --- | --- | --- | --- | --- |
| 1 | 1 | 1 | 0 | 0 | 0 |
| 2 | 2 | 1 | 1 | 0 | 0 |
| 3 | 5 | 3 | 1 | 0 | 1 |
| 4 | 16 | 7 | 4 | 3 | 5 |
| 5 | 63 | 17 | 17 | 10 | 29 |
| 6 | 318 | 49 | 65 | 30 | 204 |

The reported check predates the UH5 correction and cannot validate the original blanket claim about event types. UH3, the RD part of UH5 and the detection statements were argued by hand and not enumerated. The code is not in the repository, is not a research artifact and proves nothing for larger carriers. A recorded computation belongs to [#325](https://github.com/cdcavell/RCDS/issues/325), which is not authorized.

### What would refute the statements

UH1: two predecessors of one result that are isomorphic without a matching automorphism. UH2: another suitable pair in the example. UH3: a class $O$ closed under steps with a final reading that fits a longer history and no one-step history. UH5: a partial reading fixing visibility, or fixing the unmarked type on at least three elements. UH6: a full view with a recoverable type below four elements for CD or below three for RD.

### Assessment and effect on C0

**C0 stands.** The gaps are narrower than they were, and nothing found in them is a suitable target.

- UH1 restates the question by symmetry. The argument uses equivariance under renaming and the unique predecessor state for each possible last token (TS3).
- UH3 is negative and general. UH5 rules out deciding visibility even in the two-element exception.
- UH2 needs a direct comparison with a reopening condition from Phase E1: “a rule in which evidence survives more than one step from an unrestricted start with only the promise”. In UH2 the type of the last event is recoverable even when several steps occurred. Read literally, that touches the condition. The drafting assistant does not consider it met: what is known concerns only the last step, the question was weakened from the event to its type, and UH3 rules out certifying that an earlier step occurred. The condition was a suggestion, and whether to reopen is the maintainer's decision.

**Still open.** Which orders have exactly one orbit of suitable pairs is not characterized. Unnamed and pointed access for RW and SD, several marks at once, and probabilistic readings were not treated. None is proposed as further work.

| Item of #321 | Where |
| --- | --- |
| Two deletion semantics, never conflated | [CD](#cd-deletion-of-a-covering-pair-with-closure) and [RD](#rd-deletion-of-one-related-pair-without-closure), including inadmissible pairs (TC10) and the reclosure variant |
| Does the labeled order or its type change? | [Falsification matrix](#falsification-matrix), rows 1 and 2 |
| Can a final order and an origin class detect deletion? | TS1; the worked origin in [examples](#examples-and-negative-controls); detection above for types and views |
| Invariants unchanged, modified or too weak | [Table above](#preserved-changed-and-too-weak) |
| Same final state, different originals | TC3 for names and types; UH2 and UH5 here |
| Invariant against event trace | [Four notions](#four-notions-kept-apart); last row of the table above |
| Proof or counterexample with hypotheses; prior art | UH1 to UH6; [sources](#sources-for-phase-e2) |

No target is selected, nothing is activated, and no proof obligation, recorded computation or code is created. #322 to #326 are not authorized. RCDS-013 stays Planned under Revise/defer, and review #315 stays open and pinned to the add-only packet.

## Phase E3, planning only: reorganization and competing histories (issue #322)

**Date:** 2026-12-24. **Planning only; not independently reviewed.** Issue #322 is conditional on an approved target, and [C0](#maintainer-decision-c0-for-the-expansion-issue-320) left none. The maintainer was told that #322 was not authorized under C0, was offered planning-only work of the kind done for #321, and then instructed work on #322. This section therefore covers planning only and leaves C0 unchanged. The E0 to E2 text is pinned at [00c0e35](https://github.com/cdcavell/RCDS/blob/00c0e35/docs/rcds-013-expansion-preliminary-definitions.md) and unchanged except for the update note at the top.

**The gaps.** Phase E0 defined rewiring (RW) and left one matrix entry open: whether RW endpoints can ever fix the order of events (row 7). It did not treat noncommuting steps, confluence or path independence, and it did not say which extra inputs make an order of steps inferable.

**Result in brief.**

- **Undoing is not recovering.** Every rewiring can be answered by the reverse exchange, but this restores the start only for cover-preserving steps. If cover loss is allowed, even the final state with the complete list of steps need not fix the start ([RH2](#the-operator-and-its-reversal)).
- **Order can matter.** Two rewirings can both be possible in either order and still end differently (RH3).
- **Histories meet.** On three or more elements, every order with at least two covering pairs can be rewired into every order with exactly two (RH4). Such a final state says almost nothing about where it came from.
- **Endpoints never fix a nonempty RW history** (RH5). This settles the open matrix entry.
- **Some precedence can be inferred from supplied data.** Given the start and the unordered set of steps, the rule can force one step before another. This is a constraint on admissible schedules, not a time order (RH6).
- **Assessment.** The results are elementary and mostly negative. They give no reason to revise C0.

### Conventions for this phase

RW, histories, readings and the promise are those of [Phase E0](#common-definitions). An order is written here by its covering pairs, so $\{ab,ac\}$ is the order with $a\prec b$ and $a\prec c$. The rewiring token $(p,q)$ is written $p\to q$. A pair is *suitable* for an order when it satisfies TS3(2), so that inserting it destroys no covering pair. Elements not mentioned are unrelated to everything. All statements are *derived from local definitions*, elementary and not independently reviewed. No novelty is claimed.

### The operator and its reversal

**RH1, the checks an RW step needs.** Let $p\in C(S)$, $q=(u,v)$ and $S_p=\langle C(S)\setminus\{p\}\rangle$.

| Check | Condition | If omitted |
| --- | --- | --- |
| Acyclic | $v\not\preceq u$ in $S_p$ | On $\{ab,bc\}$, the token $ab\to cb$ would create a cycle |
| Not already implied | $u\not\prec v$ in $S_p$ | On $\{ab,ac,bd\}$, the token $ac\to ad$ would be a plain deletion |
| Different pair | $q\ne p$ | The token would be a no-op |
| Transitive | Closure is part of the transition | On $\{ab,cd\}$, the token $cd\to bc$ would leave $a\prec b\prec c$ without $a\prec c$ |

The first two checks refer to $S_p$, not to $S$. On $\{ab,bc\}$ the token $ab\to ac$ is admissible, because $a\prec c$ is lost with $ab$. Testing $q$ against $S$ would reject it, and would define a smaller rule. The exchange $ab\to ba$ is always admissible, so every order with a covering pair has an RW step.

**RH2, a reverse exchange need not recover the past.** Let $R=T(S,p\to q)$.

1. The reverse token $q\to p$ is admissible at $R$. It returns $S$ exactly when the step was cover-preserving.
2. Among cover-preserving steps, $R$ and the token fix $S$. Among all RW steps uniqueness is not guaranteed.

*Argument.* $q$ is covering in $R$ (H2), and $p$ is incomparable in $S_p$, hence also in $R_q=\langle C(R)\setminus\{q\}\rangle\subseteq S_p$. If no cover was destroyed, $C(R)\setminus\{q\}=C(S_p)$ and the reverse step returns $S$, which is then $\langle (C(R)\setminus\{q\})\cup\{p\}\rangle$. If a cover $d$ of $S_p$ was destroyed, then $d\in C(S)$, but the reverse result is generated by $(C(R)\setminus\{q\})\cup\{p\}$, which does not contain $d$. A covering pair belongs to every generating set (TD2), so that result is not $S$. For the second part, the token $ab\to cd$ takes both $\{ab,ac\}$ and $\{ab,ac,ad\}$ to $\{ac,cd\}$. In the second case it destroys $ad$.

**A longer list can resolve the ambiguity.** On the same four elements, prepend $db\to ad$ to $ab\to cd$ and keep the final covers $\{ac,cd\}$. The intermediate state must contain $ad$ as a cover because the first step inserted it. Removing $ab$ at the second step leaves $ac$ and $ad$: $ac$ must survive into the result, and the only other relation in that result besides $ac,ad$ is the new $cd$. Thus the intermediate covers were exactly $\{ab,ac,ad\}$. This order has no non-covering relations, so the first insertion could not have made any cover redundant. Reversing it gives the unique start $\{ab,ac,db\}$. Here the last step destroys $ad$, yet the ordered list and result determine the start.

Three claims must therefore be kept apart:

| Claim | Status |
| --- | --- |
| Another exchange can restore the original state | Holds for cover-preserving steps only |
| The start can be computed from the final state and the full ordered token list | Holds if every step was cover-preserving; fails in general, although the list is an event log (TC12) |
| The start or the token can be computed from the final state alone | Fails on three or more elements in general (TC3), even when every step is cover-preserving |

### Do updates commute?

**RH3, commuting and competing steps.** Take two distinct tokens, each admissible at $S$.

1. *CD and RD.* Both orders are admissible and give the same result. For CD this is TS4. For RD, a covering pair stays covering when another pair is deleted.
2. *SD.* The two orders are both admissible or both inadmissible, and they agree when admissible. For $\{ac,ad,bc,bd\}$, whose cover graph is one cycle, any deletion excludes every other one.
3. *RW, cover-preserving.* If both orders are admissible and all four steps are cover-preserving, the results agree: the covering pairs are $(C(S)\setminus\{p_1,p_2\})\cup\{q_1,q_2\}$ either way.
4. *RW in general.* Both of these fail, already for the start $\{ab,ac,ad\}$ on four elements.

| Tokens | First token first | Second token first |
| --- | --- | --- |
| $ab\to bc$ and $ac\to bd$ | $\{ad,bc,bd\}$ | $\{bc,bd\}$ |
| $ab\to ba$ and $ac\to bd$ | Second token inadmissible: $b\prec a\prec d$ already holds | $\{ba,bd\}$ |

In the first row, inserting $bd$ destroys $ad$ only while $ab$ is still present. Both schedules are legitimate, and neither result is an error. The difference comes from a destroyed cover and not from any stored history. In the second row one step makes the other impossible.

### Do histories meet?

**RH4, rewiring forgets almost everything.** Let $\lvert U\rvert\ge3$.

1. From an order with at least two covering pairs, every state reached by RW has at least two, and every order with exactly two is reachable.
2. From an order with one covering pair, exactly the orders with one covering pair are reachable.
3. Hence any two states reached from a common start can be rewired to a common state. RW is *confluent*.

*Argument.* The number of covers never rises (TS8). *It does not fall below two.* Let $S$ have at least two covers and let $q=(x,y)$ be inserted into $S_p$, which has at least one. If nothing is destroyed, the count is unchanged. If a cover $(a,b)$ is destroyed, then $a\preceq x$, $y\preceq b$ and either $a\prec x$ or $y\prec b$. Say $a\prec x$. A cover $(a',b')$ on a chain from $a$ to $x$ has $b'\preceq x$, so it is not destroyed, since $y\preceq b'$ would give $y\preceq x$. It survives beside $q$. The other case is dual.

*It can be lowered to two.* Let $S$ have $k\ge3$ covers. Suppose first that some element $a$ has two upper covers $b$ and $x$. Delete a third covering pair and insert $(x,b)$, which is incomparable and destroys $(a,b)$. The count falls. Two lower covers are dual. Otherwise the covering pairs form disjoint chains. Take a covering pair $(x,y)$ with $y$ maximal, and another covering pair $(a,b)$. Here $a\ne x$, since $b$ would be a second upper cover of $x$. Replace $(x,y)$ by $(a,y)$. After the deletion $y$ is isolated, so nothing is destroyed, and $a$ now has two upper covers. Repeat until two covers are left.

*States with two covers are connected.* Such states are the sets of two distinct pairs that are not opposite, and a different pair may replace one of the two if it is neither equal nor opposite to the retained pair. Let the start be $\{e_1,e_2\}$ and the goal $\{f_1,f_2\}$. If $f_1$ is neither $e_2$ nor its opposite, replace $e_1$ by $f_1$ and then $e_2$ by $f_2$. Otherwise $f_2$ is neither $e_2$ nor its opposite; replace $e_1$ by $f_2$ and then $e_2$ by $f_1$. Omit a replacement that changes nothing. Distinct states with one cover are connected in one step. This gives parts 1 and 2. For part 3, both states can be taken to the same order with two covers, or with one; an order without covers has no step.

**What it means for evidence.** Let $O$ be the orders with at least two covering pairs. A final state with exactly two is compatible with every start in $O$. Confluence is therefore a reason why histories cannot be told apart, not a trace of them. CD and RD are confluent for a simpler reason: every order can be reduced to the one with no relations.

**Different paths, same end.** On three elements, $\{ab\}$ becomes $\{ac\}$ directly by $ab\to ac$, or through $\{bc\}$ by $ab\to bc$ and $bc\to ac$. The intermediate states differ and so do the lengths. TC2 gives examples of equal length.

**RH5, endpoints never fix a nonempty RW history.** If a nonempty RW history leads from $S$ to $R$, then a strictly longer one does too, so there are histories of unbounded length. Moreover, an RW step can end at $R$ exactly when $R$ admits a cover-preserving token. *Argument.* A cover-preserving token at $R$ can be undone, and undoing it is a step that ends at $R$. Conversely, let $p\to q$ be a step ending at $R$. If it is cover-preserving, so is its reverse, which starts at $R$. If it destroys a cover $d$, consider the order generated by $(C(R)\setminus\{q\})\cup\{d\}$. This set is contained in $C(S_p)$, so it is the set of covering pairs of that order (TS4). There $d\to q$ is admissible, gives $R$ and destroys nothing. Its reverse $q\to d$ is then a cover-preserving token at $R$. In both cases, going out from $R$ and back adds two steps.

This settles row 7 of the [falsification matrix](#falsification-matrix) for RW in this sense: no endpoint pair has exactly one compatible nonempty history. It does not exclude some weaker feature shared by all compatible histories. Two further consequences:

- *Some states end no RW step.* The diamond $\{ab,ad,bc,dc\}$ admits no cover-preserving token. Deleting $dc$ leaves an order whose only suitable pair is $(d,c)$ (TS6), and the other three deletions are the same case up to symmetry and reversal of the order. So only the empty RW history ends there. The conclusion depends on RW being the only rule: a single insertion can end at the diamond.
- *The last token.* If a step that is not cover-preserving can end at $R$, at least two last tokens are possible, $p\to q$ and $d\to q$. On two elements the last token is recoverable, given the promise. Whether it ever is on three or more elements was not proved. The drafting check found no case on three to six elements.

### When can precedence be inferred?

**RH6, precedence as a constraint on schedules.** Fix a start $S_0$ and a finite set $M$ of distinct tokens, each used once, and a reading of the final state. Let $L$ be the set of orderings of $M$ that are admissible from $S_0$ and compatible with the reading. Say that $t$ *must precede* $t'$ when it does so in every ordering in $L$. If $L$ is not empty, this is a strict partial order on $M$. It is computed from supplied data, not observed.

| Model | With $S_0$ and $M$ supplied | Example |
| --- | --- | --- |
| CD, SD | Nothing must precede anything (TS4, TS9) | Any order of the same deletions |
| RD | Sometimes | From the chain $\{ab,bc\}$, delete $bc$ and $ac$: $bc$ must go first |
| RW, by creation | Sometimes | From $\{ab\}$, the tokens $ab\to ac$ and $ac\to bc$: the second removes what the first inserted |
| RW, by result | Sometimes, if the final state is also supplied | First row of the table in RH3: both orders are admissible, and the final state tells which was used |

Precedence can be partial. On six elements, start from $\{ab,de\}$ with the tokens $ab\to ac$, $ac\to bc$ and $de\to df$. The first must precede the second, and the third is unordered with both.

**Precedence can lose information.** Under RD, delete all three pairs of the chain $a\prec b\prec c$. The pair $ac$ becomes admissible once $ab$ *or* $bc$ is gone. Four of the six orderings are admissible, and no token must precede another. Still, $ac$ cannot go first. The set $L$ carries this “one of the two first” condition, and the partial order does not.

**What must be supplied.**

| Supplied | What can be inferred about order |
| --- | --- |
| Final state only, unrestricted start | Nothing about two or more steps (UH3) |
| Both labeled endpoints | CD and SD: which events, never their order (TS4, TS9). RD: sometimes the order (row 7). RW: no unique nonempty history (RH5). The diamond back to itself forces the empty history |
| Both endpoints and the number of steps | RW: sometimes a unique history. On two elements, two steps from $\{ab\}$ back to $\{ab\}$ can only be $ab\to ba$, then $ba\to ab$ |
| Start and unordered token set, with or without the final state | The precedence above. Never for CD or SD |
| Ordered token list | The order, because it was supplied (TC12). Nothing is inferred |

Every row also assumes the rule itself: that one token acts at a time, that no other rule acted, and that inadmissible tokens never occur. Relaxing these assumptions requires checking the inference again. “Precede” means position in an admissible schedule. It is not a duration, a clock, physical causation or the relation $\prec$ on $U$, and no emergence of time is claimed.

### Path independence

**RH7, a path-independent total is a function of the endpoints.** Give every admissible step a number $f(S,t)$ in any of the models, and add these along a history from a fixed start $S_0$. The total depends only on the final state exactly when there is a function $\Phi$ on the states reachable from $S_0$ with $f(S,t)=\Phi(T(S,t))-\Phi(S)$ at every step between such states. *Argument.* If the total depends only on the final state, let $\Phi$ be that total and compare a history with its extension by one step. The converse is a telescoping sum.

So a path-independent total cannot distinguish two histories with the same labeled endpoints, and a path-dependent one cannot always be read from them. The fall in the number of covering pairs is path-independent by definition. The number of steps is path-independent for CD, RD and SD (row 8), and path-dependent for RW, as the two routes from $\{ab\}$ to $\{ac\}$ show.

### Preserved and lost under rewiring

| Quantity | Behaviour under RW | What it can show |
| --- | --- | --- |
| Number of covering pairs | Never rises (TS8). Stays at least two if it was (RH4) | A fall shows that some step was not cover-preserving, if the starting count is supplied |
| Having exactly one covering pair | Preserved in both directions (RH4) | Nothing: an invariant (TS2) |
| Number of related pairs | Can rise or fall: $\{ab,bc\}$ and $\{ab,ac\}$ become each other | Not a step count |
| Number of steps | Unbounded for endpoints admitting a nonempty history (RH5) | Exact length then requires extra information |
| Destroyed covers | Not always inferable (RH2) | Recording them per step suffices with the result and ordered tokens. Working backwards, remove $q$ from the current covers and restore $p$ and all covers destroyed at that step |

### Sources for Phase E3

The search was bounded and does not support a novelty claim. Four queries combined trace monoids and commuting actions; parallel independence in graph rewriting; event structures with alternative causes; and exchange of covering pairs in Hasse diagrams. Three new sources were opened. The last query returned Henson et al. [@henson2017onset], audited in [Phase E1](#source-register-for-phase-e1), and no result whose title indicated the replacement of one covering pair as a single step. **S** marks what a source states and **L** marks local reasoning.

| Source and version | Checked here | Relation |
| --- | --- | --- |
| Boy de la Tour [@boydelatour2021parallel], [arXiv:2102.02366v1](https://arxiv.org/abs/2102.02366v1) | §1, p. 62 | S: parallel independence characterizes when transformations can be applied in any order with the same result; for two transformations this is the diamond property, and pairs that are not independent are central in proving confluence. L: RH3 asks this question for orders. The source treats attributed graphs without closure, so its theorems are not transferred |
| Diekert, Kausch and Lohrey [@diekert2012logspace], [arXiv:1201.3174v1](https://arxiv.org/abs/1201.3174v1) | §4, p. 11 | S: with a fixed independence relation on letters, words that differ by exchanging independent neighbours form a trace, described by a dependence graph whose closure is a labeled partial order. L: the precedence in RH6 is a similar idea, but here independence depends on the current state, so this theory does not apply directly |
| de Visme and Winskel [@devisme2016strategies], [arXiv:1607.03747v1](https://arxiv.org/abs/1607.03747v1) | §1, pp. 1–2; §2.2, p. 2 | S: general event structures let an event be enabled in distinct but compatible ways, by one cause “or” another. L: the RD example in RH6 has this form. Nothing about games or probability is used |

**Not opened.** Nothing is attributed to these: the primary sources on trace monoids by Mazurkiewicz, on confluence by Newman and Huet, and on event structures by Winskel. No source was found for RH2, RH4 or RH5 as statements about orders, and the search was too narrow to say that none exists.

### Drafting check for Phase E3, not evidence

The drafting assistant ran a throwaway C# enumeration of RW on every named order with one to five elements. It compared RH2, the cover-preserving case and the two failures in RH3, the RD part of RH3, part 1 of RH4, and the criterion in RH5 for a step to end at $R$. It also ran the witnesses in RH2 and RH3, the two three-element RW examples and the RD chain example. It found no counterexample. The table counts unordered pairs of distinct tokens admissible at the same state.

| Elements | RW steps | Of these, not cover-preserving | Pairs, both orders, same result | Pairs, both orders, different results | Pairs, one order only | Pairs, neither order |
| --- | --- | --- | --- | --- | --- | --- |
| 2 | 2 | 0 | 0 | 0 | 0 | 0 |
| 3 | 102 | 0 | 60 | 0 | 0 | 180 |
| 4 | 3,876 | 552 | 12,180 | 984 | 2,256 | 17,808 |
| 5 | 179,380 | 50,880 | 1,534,740 | 251,160 | 464,640 | 1,548,780 |

A second enumeration on six elements (130,023 orders) counted possible last tokens. Every order that some RW step reaches had at least six. The SD statement, RH6 beyond the named examples, RH7 and the RH1 table were argued by hand and not enumerated. The code is not in the repository, is not a research artifact and proves nothing for larger carriers. A recorded computation belongs to [#325](https://github.com/cdcavell/RCDS/issues/325), which is not authorized.

### What would refute the Phase E3 statements

RH2: a step that destroys a cover and is undone by the reverse token, or two starts with the same result and token by cover-preserving steps. RH3: two CD or RD tokens admissible together whose order matters, or a cover-preserving case that does not commute. RH4: an order with at least two covers that cannot reach some order with exactly two, or reaches one with fewer. RH5: endpoints with exactly one nonempty RW history. RH6: two CD deletions of which one must go first. RH7: a total that depends only on the final state and is not a difference of a state function.

### Assessment of Phase E3 and effect on C0

**C0 stands.** The bounded proposition that #322 asks for is RH4 with RH5. Both are negative for the question in #318: rewiring makes histories meet, and endpoints do not tell them apart.

- None of the reopening conditions suggested in Phase E1 is met. No source characterizing orders by their suitable pairs was found. By UH3, evidence of more than one step does not survive from an unrestricted start with only the promise. The question was not revised.
- The RW examples of forced precedence in RH6 use a supplied token set or step count. For RD the labeled endpoints already determine the token set by difference. They reconstruct a schedule from most of its content.
- Neither bounded search found a source treating RW as one step.

**Still open.** Whether an RW result on three or more elements can ever have a single possible last token; which orders admit no cover-preserving token; and RW with hidden names or a partial view. None is proposed as further work.

| Item of #322 | Where |
| --- | --- |
| One small operator with acyclicity, transitivity and admissibility checks | [RW](#rw-rewiring-of-one-covering-pair), RH1 |
| Reverse exchange versus recovery of an unknown event or history | RH2 |
| Noncommuting updates, confluence, path independence | RH3, RH4, RH7 |
| Do distinct histories meet at the same structure? | RH4, RH5 |
| Different intermediate states, same endpoints | Example after RH4; TC2 |
| Ordering supplied by the event sequence, not inferred | Last row of [what must be supplied](#when-can-precedence-be-inferred); TC12 |
| Assumptions that allow partial precedence | RH6 |
| Bounded proposition, negative controls, link to the literature audit | RH4 and RH5; witnesses in RH2, RH3 and RH6; [sources](#sources-for-phase-e3) |

No target is selected, nothing is activated, and no proof obligation, recorded computation or code is created. #323 to #326 are not authorized. RCDS-013 stays Planned under Revise/defer, and review #315 stays open and pinned to the add-only packet.

## Phase E4, planning only: state rules and stored history (issue #323)

**Date:** 2026-12-24. **Planning only; not independently reviewed.** Issue #323 is conditional on an approved target, and [C0](#maintainer-decision-c0-for-the-expansion-issue-320) left none. The maintainer instructed work on #323 after the planning-only phases for #321 and #322. The project assistant read this as planning only with C0 unchanged, and told the maintainer so. That reading is the assistant's and not a quotation. The E0 to E3 text is pinned at [19f29ff](https://github.com/cdcavell/RCDS/blob/19f29ff/docs/rcds-013-expansion-preliminary-definitions.md) and unchanged except for the update note at the top.

**The gaps.** Phase E0 required hidden inputs to be written into the state (TD4) and gave one state-dependent rule, SD, with its reachable endpoints (TS9). It did not define a rule that uses the history, say how to recognize one, or say when distinct SD histories meet. TS9 shows that SD says nothing about the order of its steps. That is not true of every state rule: RD already forces some orders (RH6), and SH5 gives another case.

**Result in brief.**

- **A test for hidden memory.** For the augmented deletions below, the labeled order determines the allowed tokens from a declared class of starts exactly when watching later steps never narrows the possible pasts of a known current order ([SH1](#when-is-a-rule-memory-free)). The class of starts matters: the same counting rule passes from one class and fails from another (SH2).
- **Same order, different futures.** A rule that remembers only its last token can make one order a dead end after one history and not after another, from the same start and the same two deletions (SH3).
- **State rules can constrain endpoints.** SD reaches fewer orders than CD, and its histories can end apart (SH4). A second state rule, deletion from minimal elements only, also forces an order on some steps (SH5).
- **When distinct histories meet.** Exact conditions are given for SD and for the second rule (SH4, SH5).
- **Evidence is relative.** The same final order can identify the last event under one rule and be unreachable by any step under another. One restricted start makes a whole history readable up to renaming, but only one number comes from the final order (SH6).
- **Assessment.** The results are elementary. They give no reason to revise C0.

### Rules and conventions for Phase E4

CD, SD, readings, the promise and *suitable pair* are those of the earlier phases. An order is written by its covering pairs, as in Phase E3, and $\{\}$ is the order with no relations. Each deletion under SD, MD, BD, LD or WD acts as in CD, so covering pairs are only removed, never created (TS4). All statements are *derived from local definitions*, elementary and not independently reviewed. No novelty is claimed.

**Augmented rule.** The state is $(S,H)$, where $H$ is the history so far. The allowed tokens are a set $A(S,H)\subseteq C(S)$. A step deletes the token as in CD and appends it to $H$. Every history starts with an order in $O$ and an empty record.

| Rule | Allowed next | Data the rule reads |
| --- | --- | --- |
| **MD**, deletion at a minimal element | $(x,y)\in C(S)$ with $x$ minimal in $S$ | $S$ only |
| **BD**, budget $k\ge1$ | All of $C(S)$ while fewer than $k$ steps have occurred, then nothing | $S$ and the number of steps |
| **LD**, linked deletion | First step: all of $C(S)$. Later: pairs of $C(S)$ that share an element with the last deleted pair | $S$ and the last token |
| **WD**, deletion with waiting (control) | All of $C(S)$, and a token *wait* that changes nothing | $S$ only |

All four commute with renaming. MD, WD and SD are memory-free in the sense of TD4. BD and LD are in general not models on orders. Calling them state-dependent rules on orders would hide a counter or a stored token. Each becomes a model in the sense of TD3 once that item is part of the state; LD does not need the whole history.

### When is a rule memory-free?

**SH1, three equivalent tests.** Fix an augmented deletion rule as defined above and a class $O$. Use labeled orders and finite feasible continuations, with no promise about the length of the past. The observation includes neither a stopping signal nor probabilities. The following are equivalent.

1. Any two histories from $O$ with the same current order allow the same next tokens.
2. Any two histories from $O$ with the same current order allow the same sequences of later tokens.
3. If a decoder knows the labeled current order and then sees any later tokens, the set of compatible past histories does not shrink.

*Argument.* Given 1, the same next token leads both histories to the same order, so induction gives 2. Statement 3 says that every continuation possible after one of the pasts is possible after all of them, which is 2. If 1 fails, some token $t$ is allowed after $H$ and not after $H'$ at the same order, and seeing $t$ excludes $H'$, so 3 fails.

When the tests hold, the rule is *memory-free from $O$*: on the orders reachable from $O$ its allowed set is a function of the current order. If they fail, some extra item must be stored and declared.

**Scope of SH1.** This tests whether the labeled order suffices for predicting allowed tokens. TD4 also requires the prediction to commute with renaming. For a rule commuting with renaming and a class $O$ closed under renaming, relabeling a witnessing history gives a history from $O$ with the relabeled tokens, so SH1 gives that property too.

Without this closure, take BD with budget one and starts $\{ab,ac\}$ and $\{bc\}$ on three elements. After one deletion from the first start, $\{ab\}$ and $\{ac\}$ are exhausted. The isomorphic start $\{bc\}$ still allows its token. The only other reachable order is empty. SH1 passes because each labeled order has a fixed allowed set, yet no renaming-invariant rule on orders alone reproduces these choices. The distinction comes from the named starts.

**What this means for evidence.** Under a memory-free rule, waiting for more events adds nothing about the past once the labeled current order is known. This does not carry over to partial views. Let $h$ be marked on $\{h,b,c\}$ and let the view show $h$ alone. A later labeled deletion of $(b,c)$ shows that $b\prec c$ was present, and so excludes pasts that end at $\{\}$. It informs about the hidden part of the current order, not about a memory.

**SH2, the answer depends on the starts.** Let $k\ge1$.

- *From all orders.* BD is memory-free exactly when no order on $U$ has more than $k$ covering pairs. *Argument.* If $S$ has more than $k$, delete $k$ of them. The result still has a covering pair but allows nothing, while as a start it allows a deletion. If no order has more than $k$, the budget can only run out at $\{\}$, where nothing is allowed anyway.
- *From starts that all have $m$ covering pairs.* BD is memory-free. The number of steps is $m-\lvert C(S)\rvert$, so the budget is open exactly when $\lvert C(S)\rvert>m-k$.

In the second case the counter is redundant only because $m$ is supplied through $O$. Declaring a narrow class of starts can thus replace a stored counter, and must be listed for the same reason.

**SH3, same current order, different futures.** On at most three elements LD is memory-free from every class, because any two covering pairs share an element. From all orders on four or more elements it is not. Start from $a\prec b\prec c\prec d$, with any further elements unrelated.

| History | Current order | Allowed next under LD |
| --- | --- | --- |
| Delete $ab$, then $bc$ | $\{cd\}$ | $cd$ |
| Delete $bc$, then $ab$ | $\{cd\}$ | Nothing: a dead end |

The start, the deleted pairs, the number of steps and the current order agree. Only the stored token differs. If a deletion of $cd$ follows and the start is supplied, the first history is the only one possible. This is evidence about the past, and it exists because the rule carried the item forward. A decoder that sees only the order cannot say whether $\{cd\}$ is a dead end.

LD also changes what endpoints show. From the chain to $\{\}$ it has two histories, $ab,bc,cd$ and $cd,bc,ab$, where CD has six. So $bc$ was deleted second. This follows from the labeled endpoints and the rule, although the final order contains no relations.

### Do state rules change the reachable endpoints?

Under CD, every subset of $C(S)$ can be what remains (TS4). Restricting the admissible CD tokens without changing their effect can only remove possibilities.

**SH4, deletion that keeps components.** Let $\beta(S)=\lvert C(S)\rvert-\lvert U\rvert+c(S)$, where $c(S)$ is the number of components of the cover graph. This is the number of independent cycles of that graph.

1. Every SD history from $S$ that ends at a dead end has $\beta(S)$ steps. The dead ends reached are exactly the orders generated by a spanning tree of each component.
2. If $\beta(S)\ge1$, at least two dead ends are reachable, so SD is not confluent. CD, RD and RW are (RH4).
3. There exist two distinct SD histories from $S$ with the same endpoint exactly when $\beta(S)\ge2$.
4. If $S$ has a covering pair, CD reaches $\{\}$ and SD does not.

*Argument.* Each step removes one edge on a cycle, which lowers $\beta$ by one, and SD stops when no cycle is left. With TS9 this gives part 1. A graph with a cycle has more than one choice of spanning trees, and different sets of covering pairs are different orders. If $\beta(S)\ge2$, a dead end is reached by deleting at least two pairs, in any order (TS9). If $\beta(S)\le1$, a history has at most one step, and its endpoint shows which. Part 4 holds because SD keeps the components.

*Small carriers.* A cover graph has no triangle, since the third pair would be implied. So $\beta\ge1$ needs four elements, as in $\{ac,ad,bc,bd\}$, and $\beta\ge2$ needs five, as in the SD example of TC2. On at most three elements SD has no steps at all.

**SH5, deletion at a minimal element.** MD also reads only the current order, but it does constrain order.

1. *Reachable orders.* Let $D\subseteq C(S)$. MD can delete exactly the set $D$ when $D$ satisfies: if $(x,y)\in D$, then every $(w,x)\in C(S)$ is in $D$. The histories are exactly the orderings of $D$ in which each such $(w,x)$ comes before $(x,y)$.
2. *Precedence.* So the two labeled endpoints force $(w,x)$ before $(x,y)$ whenever both were deleted. Here the partial order of RH6 describes every admissible schedule, which it need not do for RD.
3. *Meeting histories.* There exist two distinct MD histories from $S$ with the same endpoint exactly when the elements that are related to something in $S$ do not form a chain.
4. *Last event.* An MD step can end at $R$ exactly by deleting a suitable pair $(x,y)$ of $R$ with $x$ minimal in $R$. If there is exactly one such pair, then, given the promise, the history had exactly one step.

*Argument.* Covering pairs are only removed, so $x$ is minimal in a later order exactly when all covering pairs $(w,x)$ of $S$ have been deleted. This gives parts 1 and 2. For part 3, if the related elements form a chain, only one token is ever allowed, so each endpoint has one history. Otherwise take $D=C(S)$. A schedule exists by repeatedly deleting any cover leaving a minimal element of a nontrivial component. Adjacent tokens without a direct precedence constraint can be swapped by part 1. If all orderings but one were excluded, consecutive tokens would have to be of the form $(w,x)$, $(x,y)$, and $C(S)$ would be the covering pairs of one chain. For part 4, use TS3. Inserting $(x,y)$ puts nothing below $x$, because that would need $y\preceq x$, so $x$ is minimal before the deletion exactly when it is minimal in $R$. Write $R^{+}$ for the immediate predecessor. If another step immediately preceded the last, its token $(x',y')$ is suitable for $R^{+}$ with $x'$ minimal there. Its insertion destroys no covering pair of $R^{+}$, so by TS4 $C(R)\cup\{(x',y')\}$ is the set of covering pairs of an order. Hence $(x',y')$ is also suitable for $R$, with $x'$ minimal in $R$. It differs from $(x,y)$, which contradicts uniqueness.

*Comparison with CD.* From a chain on $n$ elements, CD reaches $2^{n-1}$ orders and MD reaches $n$: the lowest $k$ elements are released one by one. Both rules have $\{\}$ as their only dead end. So a state rule can change the reachable orders without changing where maximal histories end.

**The rule is part of the evidence.** Assume unrestricted starts and the promise.

| Final order | Under CD | Under MD |
| --- | --- | --- |
| $\{ab,bc,ad\}$ | The last token was $(d,c)$ (TS6) | Impossible: $d$ is not minimal, so no MD step ends here |
| $\{ac,ad,bc\}$ | The last token was $(b,d)$ | The last token was $(b,d)$ |

A final order that the assumed rule cannot produce says that an assumption is wrong. It does not say which one.

### Evidence of change relative to a class of starts

**SH6, a whole history read up to renaming.** Let $O$ be the total orders on $n\ge2$ elements, with no promise. Under MD the isomorphism class of the final order fixes the entire history up to renaming. *Argument.* A total order has one minimal element, and after each step only the lowest pair of the remaining chain can be deleted. After $k$ steps there are $k$ unrelated elements and a chain of $n-k$. So all histories of length $k$ are isomorphic, and $k=n-1-\lvert C(R)\rvert$.

This does not contradict UH3, because $O$ is not closed under steps. Three limits apply.

- *What the final order contributes is one number*, $k$. The rest comes from $O$ and the rule. In the terms of the [E1 table](#are-the-alleged-traces-nontrivial) this is counting.
- *Names are lost.* From the type alone, all $n!$ labeled total orders remain possible starts, for every $k$. If the labeled final order is given instead, the remaining chain is fixed and only the order of the released elements is open: $k!$ starts for $k\le n-2$. For $k=n-1$ no relation is left and all $n!$ remain.
- *It depends on the rule and on $O$.* Under CD it fails for $n\ge3$: deleting either end pair of the chain leads to isomorphic results (UH4 for $n=3$). If $O$ also contains the orders reached by MD, the empty history fits every final order and nothing is detected (TS1).

**SH7, a step is not a change.** In WD a token may leave the order as it was. Then even a promise that a step occurred does not imply that the order changed, and neither the final order nor both labeled endpoints ever fix the number of steps, since a wait can be added anywhere. A final order outside $O$ still shows that a deletion occurred. WD is memory-free, so the loss is due to the no-change token and not to a memory.

*Evidence of change* in this record therefore means the following: under a stated rule and a stated class $O$, no compatible history leaves the order unchanged throughout. It is a property of the reading together with those assumptions. It is not a property of the final order alone. For rules with no-change tokens this is stricter than *change detectable* in Phase E0, where every step counts.

### Classification of steps

A step between full states is *reversible* when the same rule can return from the result to the start. Reversibility and unique recovery from a labeled result with a promised step are independent. The reversible RW steps in TC3 have different starts and the same result. Conversely, the unique CD predecessor in TS6 is recoverable although deletion cannot be undone.

| Rule | Reversible steps | No-change steps | Dead ends |
| --- | --- | --- | --- |
| CD, RD, MD | None: related pairs are lost and never return | None | $\{\}$ only |
| SD | None | None | Orders whose cover graph has no cycle |
| RW | Exactly the cover-preserving ones (TS8, RH2) | None in one step; a return needs at least two (TC9) | $\{\}$ only (RH1) |
| BD | None | None | $\{\}$, and any order once the budget is used. Not visible in the order alone |
| LD | None | None | $\{\}$, and, after a deletion, any order in which no covering pair meets the last token. Not visible in the order alone |
| WD | Only waiting | Waiting | None |
| GD | None on $E$ | None on $E$. Deleting a redundant arc leaves the order unchanged | $E=\varnothing$ only |
| RD with reclosure | Only the no-ops | Deleting a non-covering pair | $\{\}$ only |

A step that destroys a cover in RW cannot be reversed, because the number of covering pairs never rises. GD, from all generating sets and read through its order, fails the analogue of test 1 of SH1 when the carrier has at least three elements: $\{ab,bc\}$ and $\{ab,bc,ac\}$ give the same order and allow different steps. The redundant arc plays the part of a stored item.

### Data-access ledger

**What each rule reads.**

| Rule | Current order | Stored in addition | Memory-free on orders? |
| --- | --- | --- | --- |
| CD, RD, RW | Covering pairs, and implied relations where needed | Nothing | Yes |
| SD | Covering pairs and the cycles they form | Nothing | Yes |
| MD | Covering pairs and minimal elements | Nothing | Yes |
| WD | Covering pairs | Nothing | Yes |
| BD | Covering pairs | Number of steps | Depends on $O$ (SH2) |
| LD | Covering pairs | Last token | Yes on at most three elements. From all orders on four or more: no (SH3) |
| GD | The generating set $E$ | Redundant arcs | No on three or more elements, from all $E$ |

**What each conclusion needs.** Every row also assumes that the stated rule is the only one that acted.

| Conclusion | Final reading | Supplied in addition |
| --- | --- | --- |
| A deletion occurred under CD, RD, SD, MD, BD, LD or WD | Labeled order, or its type | $O$, with the reading not among the readings of $O$ (TS1) |
| Which pairs were deleted, for CD, SD, MD, BD, LD | Labeled order | The labeled start (TS4) |
| Order of some deletions, MD | Labeled order | The labeled start (SH5) |
| Position of $bc$ in the LD example | Labeled order | The labeled start (SH3) |
| Last token, CD or MD | Labeled order, for some results only | The promise (TS6, SH5) |
| Whole history up to renaming, MD | Type only | $O$ is the class of total orders (SH6) |
| Which of two LD pasts occurred | Labeled current order and a later token | The labeled start (SH3) |
| Order of deletions, CD or SD | Not available from both labeled endpoints when two or more pairs were deleted | The event list itself (TC12) |

### Sources for Phase E4

The search was bounded and does not support a novelty claim. Four queries combined causal states and equal futures; antimatroids and removal of extreme elements of an order; history-dependent and memoryless strategies; and deletion of cycle edges in cover graphs. Three sources were opened at the passages listed. The last query returned nothing whose title indicated SD or its dead ends. **S** marks what a source states and **L** marks local reasoning.

| Source and version | Checked here | Relation |
| --- | --- | --- |
| Vester [@vester2013alternating], [arXiv:1307.4476v1](https://arxiv.org/abs/1307.4476v1) | §3, p. 197 | S: a strategy maps histories to legal actions; it is memoryless when histories with the same last state get the same action; finite-memory strategies combine a stored memory state with the current state. L: test 1 of SH1 is this condition for sets of allowed tokens. The source treats games and model checking, which are not used |
| Shalizi and Crutchfield [@shalizi2001computational], [arXiv:cond-mat/9907176v2](https://arxiv.org/abs/cond-mat/9907176v2) | §IV.A with Definition 5, pp. 9–10 of the preprint | S: two histories are equivalent when they have the same conditional distribution of futures, and causal states are the classes. L: SH1 compares sets of possible futures, without probabilities, and asks whether the current order already separates them. “Causal state” there is a term about prediction and is not used here |
| Cardinal, Doignon and Merckx [@cardinal2017shelling], [arXiv:1512.06073v3](https://arxiv.org/abs/1512.06073v3) | §1, p. 2 | S: removing maximum elements of an order one after another gives a poset antimatroid, whose feasible sets are the filters and whose basic words are the linear extensions. L: SH5(1) is this structure, with the order reversed, on the covering pairs. It is therefore standard in kind |

**Not opened.** Nothing is attributed to these: the primary sources on antimatroids by Edelman and by Korte, Lovász and Schrader; the Myhill–Nerode theorem on equivalent words; and texts on spanning trees and matroids, where SH4 is likely to be routine.

### Drafting check for Phase E4, not evidence

The drafting assistant ran a throwaway C# enumeration of all named orders on one to five elements. It compared the step count in part 1 of SH4, parts 2 and 3 of SH4, that SD reaches fewer orders than CD whenever there is a covering pair, parts 1, 3 and 4 of SH5, the first claim of SH2 for every budget up to one more than the largest number of covering pairs, and SH6 for MD and its failure for CD. For LD it searched for two histories from one start with the same current order and different allowed tokens. It found no counterexample.

| Elements | Named orders | $\beta\ge1$ | $\beta\ge2$ | Starts from which MD histories never meet | Starts from which LD fails test 1 | Results with no, one, several possible last MD tokens |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | 1 | 0 | 0 | 1 | 0 | 1, 0, 0 |
| 2 | 3 | 0 | 0 | 3 | 0 | 2, 0, 1 |
| 3 | 19 | 0 | 0 | 13 | 0 | 12, 0, 7 |
| 4 | 219 | 18 | 0 | 61 | 114 | 98, 48, 73 |
| 5 | 4,231 | 1,150 | 100 | 321 | 3,550 | 1,440, 720, 2,071 |

SH1, the second claim of SH2, SH7, the classification table and the ledger were argued by hand and not enumerated. The code is not in the repository, is not a research artifact and proves nothing for larger carriers. A recorded computation belongs to [#325](https://github.com/cdcavell/RCDS/issues/325), which is not authorized.

### What would refute the Phase E4 statements

SH1: a rule that passes one test and fails another from the same class. SH2: a budget rule from all orders that is memory-free although some order has more than $k$ covering pairs. SH3: an LD history whose allowed tokens are not fixed by the current order and the last token. SH4: an SD dead end reached in a different number of steps, or two meeting histories with $\beta\le1$. SH5: an MD history that deletes $(x,y)$ before some $(w,x)$, or an order with one admissible last pair and a longer history. SH6: two MD histories from total orders with isomorphic results that are not isomorphic.

### Assessment of Phase E4 and effect on C0

**C0 stands.** The theorem and counterexample that #323 asks for are SH1 with SH3, and SH4 and SH5 for when histories meet.

- None of the reopening conditions suggested in Phase E1 is met. SH6 reads several steps from a final type, but only with a restricted start, and what it reads is a count. UH3 applies when starts are unrestricted in the full state space. For BD and LD, allowing every initial order while resetting memory does not give closure under steps. For order-only access here, any nonempty deletion history can still be shortened to its last step because both rules allow every cover as a first deletion.
- A stored history can leave evidence in later behaviour (SH3). It does so because the rule keeps a part of the record, which is what the question in #318 set out to avoid.
- State rules without memory can force an order of steps, given the start (SH5). The mechanism is a known one, the removal of extreme elements.

**Still open.** Which orders have exactly one possible last MD token; unnamed and pointed readings for SD and MD; and the least stored item that a given augmented rule needs. None is proposed as further work.

| Item of #323 | Where |
| --- | --- |
| Pure state rule compared with a history-augmented rule; all data stated | [Rules](#rules-and-conventions-for-phase-e4), SH1 to SH3, [ledger](#data-access-ledger) |
| A rule using only current structure; endpoints compared with unconstrained rules | SH4, SH5 |
| Reversible and irreversible steps, stuttering, dead ends, no-change transitions | [Classification](#classification-of-steps), SH7 |
| Indistinguishable current states with distinct histories, or impossibility | SH3; exact conditions in SH4(3) and SH5(3) |
| Meaning of “evidence of change” for restricted starts | [SH6 and SH7](#evidence-of-change-relative-to-a-class-of-starts) |
| Theorem or counterexample; data-access ledger; bounded sources | SH1 to SH7; [ledger](#data-access-ledger); [sources](#sources-for-phase-e4) |

No target is selected, nothing is activated, and no proof obligation, recorded computation or code is created. #324 to #326 are not authorized. RCDS-013 stays Planned under Revise/defer, and review #315 stays open and pinned to the add-only packet.

## Phase E5, planning only: what a final reading can recover (issue #324)

**Date:** 2026-12-24. **Planning only; not independently reviewed.** Issue #324 is conditional on a selected and approved model, and [C0](#maintainer-decision-c0-for-the-expansion-issue-320) left none. The maintainer instructed work on #324 after the planning-only phases for #321 to #323. The project assistant read this as planning only with C0 unchanged, and told the maintainer so. That reading is the assistant's and not a quotation. The E0 to E4 text is pinned at [4cbae98](https://github.com/cdcavell/RCDS/blob/4cbae98/docs/rcds-013-expansion-preliminary-definitions.md) and unchanged except for the update note at the top.

**The gaps.** Earlier phases answered parts of the detection question for single rules. They did not order the questions by strength, did not say when the start can be recovered without names, and did not test numerical summaries such as height or a spectrum as evidence.

**Result in brief.**

- **Five questions, not one ladder.** Knowing the last event does not always give the start, and knowing the start does not always give the history. For some rules and starts the questions do coincide ([IR1, IR2](#five-questions-and-how-they-are-related)).
- **Start up to renaming.** For RD with unrestricted starts and at least one promised step, the start is recoverable up to renaming exactly when the final order has one incomparable pair (IR3).
- **Summaries are weak evidence.** Ten common summaries taken together can miss which of two deletions was made from one known start (IR5).
- **Type and view can each win.** For one deletion from a total order, a marked maximum can locate the deleted pair where the isomorphism type cannot. After several deletions, the type gives their number where the view may not (IR6, IR7).
- **Rewiring.** With unrestricted starts and the promise of a step, no final state fixes the named start, and no function of the state is certain to have changed (IR8).
- **Assessment.** The results are elementary. They give no reason to revise C0.

### Conventions for Phase E5

Rules, readings, the promise and *suitable pair* are those of the earlier phases. An order is written by its covering pairs. *Type* is the isomorphism class, and *view* is the pointed reading $O_h$. All statements are *derived from local definitions*, elementary and not independently reviewed. No novelty is claimed.

A *summary* is a function $J$ of the isomorphism type. Reading only $J(S')$ is a function of the full type. Its relation to a pointed view depends on the summary and domain. The candidates are the numbers of related pairs, covering pairs, order ideals (sets containing everything below their members, the empty set included) and components of the cover graph; the height (elements in a longest chain); the width (elements in a largest antichain); the number of automorphisms; the *profile*, which lists for each element how many elements are below and above it, without names; and the adjacency spectra (with multiplicities) of the comparability graph and of the undirected cover graph. The *comparability graph* joins two elements when they are related.

### Five questions and how they are related

At an attainable reading $v$, with declared $O$ and any declared promise:

| Question | It is answered at $v$ when |
| --- | --- |
| Q1. Was any change necessary? | Every compatible history has at least one step. As in E0, a step counts even if it is undone later |
| Q2. Did a given summary $J$ change? | Every compatible history has $J(S_0)\ne J(S')$ |
| Q3. Which event? | Every compatible history has the same last token. The weaker form asks only that each contains a step of one declared class |
| Q4. What was the start? | Every compatible history has the same start |
| Q5. What was the history? | Exactly one history is compatible |

With names hidden, “the same” in Q3 to Q5 means up to renaming, as in Phase E2. For Q3 the named target is the token alone. The unnamed target is the type of the immediate predecessor together with its token (UH1). These targets need not determine each other. For Q5 a single renaming must carry the entire history. Q1 counts even a wait, unlike the order-change predicate in SH7.

**IR1, what follows from what.**

1. *Finer readings.* If a reading $\beta$ is a function of $\alpha$ and a question is answered at $\beta(S')$, then the same question is answered at $\alpha(S')$. The set of compatible histories can only shrink. Keep the target, domain and promises fixed. In particular, this does not turn an event type into a named token (UH1). Type and view are both functions of the labeled state. Neither determines the other in general. With $h$ fixed, $\{ah\}$ and $\{ha\}$ have the same type and different views, while $\{ab\}$ and $\{\}$ on $a,b,h$ have the same view and different types.
2. *Implications.* Q5 gives Q4 and settles whether a step occurred. If the unique history is nonempty, it also gives the last event. Q2 and either form of Q3 give Q1.
3. *No others in general.* For Q3 use the last token in the table. Q1 and Q2 are affirmative predicates, so knowing that no step occurred does not satisfy Q1.

| Claim that fails | Witness, labeled final state |
| --- | --- |
| Q1 gives Q2 | RW on three elements, $O$ containing only $\{ab\}$, final $\{ac\}$. A step is certain, and every summary is unchanged because the type is |
| Q2 gives Q3 | CD on two elements, unrestricted starts, promise, final $\{\}$. The number of related pairs fell, and the last token was $(a,b)$ or $(b,a)$ |
| Q3 gives Q4 | RD, $O$ consisting only of $\{ab,bc\}$ and $\{ab,ac\}$, final $\{ab\}$. The last token was $(a,c)$ from either start |
| Q4 gives Q5 | CD, $O$ containing only $\{ab,cd\}$, final $\{\}$. Two orders of deletion fit |
| Q4 gives Q1 | Any rule, $O$ containing only $S$, final $S$. The start is known and the empty history fits |

The two-element CD witness for Q2 also refutes Q1 or Q2 implying Q3, Q4 or Q5: either orientation is a possible start. The RD witness for Q3 also rules out Q5. The event type is still fixed there: from either start the immediate predecessor is $\{ab,ac\}$, because $(b,c)$ must be deleted from the chain before $(a,c)$. For CD and RD the labeled result and the last token always fix the immediate predecessor (TS3). For RW they need not: with exactly one step from $\{ab,ac\}$ or $\{ab,ac,ad\}$, the token $ab\to cd$ and the result $\{ac,cd\}$ leave two event types (RH2). Conversely, UH1 gives a type without a named token. For Q3 without Q2, take RW on two elements with the promise and result $\{ab\}$. The last token must be $ba\to ab$, yet a round trip from the result preserves every summary. Finally, CD from the sole start $\{\}$ has only the empty history. Thus even Q5 with Q4 need not give Q1, Q2 or a last token without the promise.

**IR2, when the questions coincide.** Use the labeled final state and the promise.

1. For CD and SD and every $O$, the last token is recoverable exactly when the whole history is. The history then has one step.
2. For CD, RD, SD and MD with unrestricted starts, the start is recoverable exactly when the whole history is, again with one step.

*Argument.* For part 1, all orderings of the deleted pairs are admissible (TS4, TS9), so each deleted pair can be the last. If the last token is always $p$, every compatible history deletes $p$ alone, and its start is generated by $C(R)\cup\{p\}$. For part 2, if a compatible history has two or more steps, the state before its last step is a second possible start, different because every step loses a related pair. So every compatible history has one step, and the start and result fix the token. The converses are immediate.

Part 1 extends AU2 to restricted starts and to SD. For RD the last token can be certain without the start, by the third witness above. For MD a certain last token does not mean one step: if $O$ contains only $\{ab,bc\}$ and the final order is $\{\}$, the history is $ab$, then $bc$. Part 2 needs unrestricted starts, by the fourth witness.

**IR3, starts up to renaming.** Use the type of the final order $R$, unrestricted starts and the promise.

1. For CD, RD, SD and MD, if the start is recoverable up to renaming, every compatible history has exactly one step.
2. For RD, the start is recoverable up to renaming exactly when $R$ has exactly one incomparable pair. The whole history is then recoverable up to renaming as well. There are $n-1$ such types on $n\ge2$ elements.

*Argument.* Part 1 is the argument of IR2: a longer history gives two starts with different numbers of related pairs. For part 2, every order that strictly contains $R$ is a possible RD start, by removing covering pairs outside $R$ one at a time (H3). If $R$ has two or more incomparable pairs, a total order containing $R$ and the state before the last step from it are starts with different numbers of related pairs. If $R$ has one incomparable pair $x,y$, every other element is below both or above both. So exchanging $x$ and $y$ is an automorphism, and the only two predecessors are total orders that it exchanges. The type is fixed by how many elements are below both, from $0$ to $n-2$. If $R$ is total it has no predecessor.

This is stronger than recovering the event type, which UH1 allows for more results. Under RD on three elements, $\{\}$ has one event type, but its start may have had one, two or three related pairs.

### Summaries as evidence

**IR4, reading one summary.** Let only $J(S')$ be read.

1. *Q1 and Q2 coincide.* Without the promise, a step is certain at the value $j$ exactly when $j\notin J(O)$, and then $J$ itself is certain to have changed. This is TS1. It holds for every rule.
2. *With $J(S_0)$ also supplied.* If $J$ strictly rises at every step, or strictly falls at every step, equal readings mean that no step occurred. Otherwise equal readings need not.

| Summary | CD | RD | RW |
| --- | --- | --- | --- |
| Related pairs | Falls by one or more | Falls by one | Any direction |
| Covering pairs | Falls by one | Any direction | Never rises |
| Order ideals | Rises | Rises | Any direction |
| Height | Never rises. At least half remains | Falls by at most one | Any direction |
| Width | Never falls. At most doubles | Rises by at most one | Any direction |
| Components | Rises by at most one | Rises by at most one | Any direction |
| Automorphisms | Any direction | Any direction | Any direction |
| Profile | Changes | Changes | Can stay or change |
| Spectrum, comparability graph | Changes | Changes | Can stay or change |
| Spectrum, cover graph | Changes | Can stay or change | Can stay or change |

*Argument for the bounds.* A longest chain consists of covering pairs. A CD step cuts it at most once, and the longer piece keeps at least half of its elements. An RD step on $(x,y)$ leaves the longest chain without $x$. If an antichain of the result is not one of the start, it contains, for RD, both $x$ and $y$, and dropping $x$ repairs it. For CD the lost pairs run from elements $\preceq x$ to elements $\succeq y$ (AU1), and dropping the smaller of these two parts repairs it. Losing relations keeps every order ideal, and two different orders on $U$ have different ideals. The sum of the squared eigenvalues of a graph is twice its number of edges, which gives the entries *Changes* in the two spectrum rows. The numbers below all elements add up to the number of related pairs, which gives the profile row.

*Witnesses.* On three elements, $\{ab,bc\}$ and $\{ab,ac\}$ become each other under RW, with 3 and 2 related pairs, height 3 and 2, width 1 and 2, 4 and 5 ideals, and 1 and 2 automorphisms. The same pair of orders, as an RD step from the chain, keeps the cover graph a path. Under RW on five elements, $\{ac,ad,bc,bd\}$ with $e$ unrelated becomes $\{ac,ad,bc,de\}$, which lowers the number of components, and the step can be undone. Under CD and RD, deleting $ac$ from $\{ab,ac\}$ lowers the number of automorphisms from 2 to 1 on three elements, and deleting $ab$ from $\{ab\}$ raises it from 1 to 6.

**A partial step count.** If the starting height is supplied, a longest chain cut by $k$ CD steps leaves a piece with at least $h(S_0)/(k+1)$ elements. So $k\ge h(S_0)/h(S')-1$. Under RD, $k$ is at least the fall in height and at least the rise in width. These are bounds from supplied values, not records of events.

**A spectrum that says nothing.** The matrix of the strict order itself, not made symmetric, has only the eigenvalue zero, because no chain of relations leads from an element back to itself. Only the spectrum is constant across orders on $U$. Reading that spectrum reveals only $\lvert U\rvert$.

**IR5, collisions.** A summary *distinguishes* two types when its values differ.

1. *Same comparability graph.* The numbers of related pairs, ideals and components, the height, the width and the spectrum of the comparability graph depend only on that graph. They cannot distinguish orders that share it.
2. *Reversal.* An order and its reverse agree on these, and also on covering pairs, automorphisms and the spectrum of the cover graph. So $\{ab,ac\}$ and $\{ac,bc\}$ agree on every candidate except the profile. These are the two RD results from the chain $a\prec b\prec c$. The type tells the two deletions apart, and none of these nine summaries does.
3. *All ten together.* Let $S=\{af,ag,bc,bf,ce,de,dg\}$ on seven elements. Deleting $dg$ and deleting $af$, under CD or RD, give results that agree on all ten candidates and are not isomorphic.

*Argument.* For part 1, chains and antichains are the complete and the empty subsets of the graph, and ideals correspond to antichains through their maximal elements. For part 3, the cover graph of $S$ is one cycle, $g,a,f,b,c,e,d$, and the only related pair that is not covering is $(b,e)$. Neither deletion affects $(b,e)$, so CD and RD agree. Both results have a path as cover graph:

| Deleted | Path, with the order along it | Elements beyond $b$ and beyond $e$ |
| --- | --- | --- |
| $dg$ | $g\succ a\prec f\succ b\prec c\prec e\succ d$ | 3 and 1 |
| $af$ | $f\succ b\prec c\prec e\succ d\prec g\succ a$ | 1 and 3 |

An isomorphism must preserve the only three-element chain and its direction, so it takes $b$ to $b$ and $e$ to $e$, and the last column shows that none exists. The comparability graph is in both cases a triangle $b,c,e$ with a path of three edges at one corner and one edge at another, so part 1 applies. Both have six covering pairs in a path, hence the same cover spectrum. Both have only the trivial automorphism. The profiles agree, written as below/above: $0/1$, $0/2$, $0/3$, $1/1$, $1/0$, $2/0$, $3/0$.

So “several invariants agree” does not mean “the same event”. Here the start is fully known, one step is promised, and all ten summaries together still leave two different events. The enumeration below found no collision of all ten on six or fewer elements.

### One deletion from a total order

**IR6, which readings locate the event.** Let $O$ be the total orders on $n\ge3$ elements, and let exactly one step occur, under CD or RD. The event type is the position $i$ of the deleted pair, from $1$ (lowest) to $n-1$. A reading recovers the event type on this domain exactly when the map from $i$ to the reading is injective.

| Reading | CD | RD |
| --- | --- | --- |
| Type | Only the unordered pair $i,\,n-i$ | $i$ |
| View from the maximum of the start | $i$: the view has $n-i$ elements | $i$ |
| View from the minimum of the start | Nothing | Nothing |
| Related pairs, height, ideals, comparability spectrum | The unordered pair $i,\,n-i$ | Nothing |
| Covering pairs | Nothing | Only whether the pair was at an end of the chain |
| Width, components | Nothing | Nothing |
| Automorphisms | Only whether $i=n-i$ | Nothing |
| Profile | The unordered pair $i,\,n-i$ | $i$ |

*Argument.* A CD step leaves chains of $i$ and $n-i$ elements. The number of related pairs, the height, the number of ideals $(i+1)(n-i+1)$ and the largest eigenvalue of the comparability graph each fix the longer length. There are always $n-2$ covering pairs, width 2 and two components. An RD step leaves one incomparable pair with $i-1$ elements below both and $n-i-1$ above both. Its comparability graph is a complete graph without one edge, for every $i$, so IR5(1) applies. There are always two automorphisms. The number of covering pairs is $n-2$, plus one if $i>1$, plus one if $i<n-1$. The view from the maximum is the whole result if $i<n-1$, and has $n-1$ elements if $i=n-1$. The minimum sees only itself.

The view from the maximum recovers the CD event where the type does not. This does not contradict UH5, which has unrestricted starts. The mark is itself supplied information: it says which end of the chain is the top. For the cover spectrum, reversal shows that at most the unordered pair is fixed. For CD it is fixed, because the largest eigenvalue of a path grows with its length. For RD this was only computed, for $n\le7$.

**IR7, several deletions from a total order.** Let $O$ be the total orders on $n\ge2$ elements under CD, with any number of steps and no promise. Number positions in the original chain from the bottom. Positions refer to that start throughout, even after cuts. They are not the event types of UH1.

1. *From the type.* The final order is a set of disjoint chains. The number of steps is the number of chains minus one. The set of deleted positions is recoverable exactly when all chains have the same length. The whole history is recoverable exactly when there was no step, or one step that left two equal chains.
2. *From the view of the maximum $h$ of the start.* Let the view have $s$ elements. If $s=n$, nothing happened. If $s<n$, the pair at position $n-s$ was certainly deleted. The number of steps can be anything from $1$ to $n-s$. The whole history is recoverable exactly when $s\ge n-1$.

*Argument.* Deleting positions cuts the chain into consecutive pieces, and any set of positions may be cut in any order. Part 1: the type gives the lengths of the pieces but not their arrangement, which is unique exactly when the lengths agree. Two or more cuts can be made in different orders, which are not isomorphic histories, because a total order has no nontrivial automorphism. Part 2: the view is the top piece. Its lower end is the cut at $n-s$, there is no cut above it, and the $n-s-1$ positions below it are free.

In part 2 the weaker form of Q3 is answered for every $s<n$. Each compatible history deletes the original pair at position $n-s$. At that step the upper endpoint has exactly $s$ elements at or above it, including itself, because no cut occurs higher up. This gives a class defined on the immediate predecessor and token. The exact event type can still vary. On $a\prec b\prec h$, deleting $bh$ directly or after $ab$ cuts the same original position and leaves the same singleton view, but the immediate predecessors have different cover counts. The number of steps, and so the whole history, stays open when $s\le n-2$. The type answers the number and may leave the positions open. For $n=3$, the type of $\{bc\}$ gives one step at an unknown end, and the view from $c$ gives that step exactly. The type of $\{\}$ gives two steps, while the view from $c$ allows one or two.

### Rewiring

**IR8, RW leaves the start and every summary open.** Use unrestricted starts and the promise. Let $R$ be the result of some RW step.

1. From the labeled final state, the start is never recoverable.
2. No function of the state is certain to have changed. This holds from the labeled state and so from every coarser reading.
3. Up to renaming, the start is recoverable if $R$ has exactly one covering pair, and not if it has exactly two and $n\ge3$.

*Argument.* By RH5 some cover-preserving token at $R$ leads to an order $R'\ne R$, and its reverse leads back. So $R'$ in one step and $R$ in two steps are both possible starts. In the second history nothing differs between start and end. For part 3, one covering pair can only come from one covering pair (RH4), and all such orders are isomorphic. For two covering pairs, every order with two or more is a start (RH4), and on three elements these already include $\{ab,bc\}$ and $\{ab,ac\}$.

For three or more covering pairs the question up to renaming was not settled in general. For results with at least three covers, the enumeration found no recoverable start type on at most five elements.

### Recovery matrix: final reading only

Unrestricted starts throughout. Q2 to Q5 assume the promise of at least one step. Labeled entries concern named events and starts; type and view entries are up to renaming. *Some* means for some attainable readings and not for others.

| Question | Reading | CD | RD | RW |
| --- | --- | --- | --- | --- |
| Q1, without the promise | Any | Never: TS1 | Never: TS1 | Never: TS1 |
| Q2, for the number of related pairs | Any | Always, by the promise alone | Always, by the promise alone | Never: IR8 |
| Q3, last event | Labeled | Some: one suitable pair (TS6) | Never: TS5 | On two elements. Otherwise open; none found (RH5) |
| Q3 | Type | Some: one orbit (UH1) | Some: one orbit (UH1) | On two elements. None found for three to five |
| Q3 | View | On two elements, or some full views (UH5, UH6) | The same | On two elements. None found for three to five |
| Q4, start | Labeled | Some: one suitable pair (IR2, AU2) | Never: TS5 | Never: IR8 |
| Q4 | Type | Some: only after one step (IR3) | Exactly one incomparable pair (IR3) | One covering pair: yes. Two, with $n\ge3$: no. More: none found (IR8) |
| Q4 | View | On two elements, or some full views | On two elements, or a full view with one incomparable pair | On two elements. None found for three to five |
| Q5, history | Labeled | As Q4 (IR2) | Never: TS5 | Never: RH5 |
| Q5 | Type | Some: one orbit, and one step certain | As Q4 (IR3) | Never: RH5 |
| Q5 | View | On two elements, or some full views | As Q4 | Never: RH5 |

*Notes.* A partial view on three or more elements never fixes the start for CD or RD, because the starts built in UH5 are not isomorphic. A full view is the type (UH6). For Q4 and Q5 under CD the smallest full view is the example in UH6, $\{ab,bh,ch\}$: after the only insertion, of $(a,c)$, no pair is suitable, so one step is certain. RW histories have unbounded length for every reading, by RH5, which gives *Never* in all Q5 entries for RW.

### Recovery matrix: readings before and after

Both readings are of the same kind and are declared inputs, with no promise and unrestricted starts. For Q4, the first labeled reading supplies the start and the first type supplies its type. A full initial view also supplies the type. Two partial views need not do so: on $a,b,h$, either $\{\}$ or $\{ab\}$ with no steps shows $h$ alone twice under all three rules.

For Q2, labeled or type readings give both values of every summary directly. With views alone even a change in the number of related pairs can be ambiguous. With $h$ isolated, deleting $ab$ from $\{ab\}$ under CD or RD is invisible, as is rewiring $bc\to ac$ from $\{ab,bc\}$ under RW. Each lowers the relation count and gives the same two views as doing nothing. For Q5, the named schedule together with the labeled start determines the history. Ambiguity even with labeled endpoints (TC2) persists up to renaming whenever the histories cannot be matched by a symmetry of the start, for example the two orders of CD cuts in IR7.

| Question | Readings | CD | RD | RW |
| --- | --- | --- | --- | --- |
| Did a step occur? | Labeled or type | Exactly when they differ | Exactly when they differ | Certain when they differ. Equal readings leave it open if a cover-preserving token is admissible, and otherwise show no step (RH5) |
| The same | View | Certain when they differ. Equal partial views settle nothing; equal full views show no step | The same | Certain when they differ. Equal views settle nothing in general |
| How many steps? | Labeled or type | Yes: fall in covering pairs | Yes: fall in related pairs | Not in general: RH5 |
| The same | View | Not in general | Not in general | Not in general |
| Which events? | Labeled | Yes: TS4 | Yes: set difference | Not in general: RH5 |
| The same | Type | Not in general: UH4 | Not in general: [row 5 of the E2 table](#named-unnamed-and-pointed-readings-compared) | Not in general |
| The same | View | Not in general | Not in general | Not in general |
| In which order, for two or more? | Labeled | Never: TS4 | Some: RH6 | No unique nonempty history: RH5 |

*Witnesses for the views.* For a partial view, let the elements outside it be unrelated to everything and let $w$ be one of them. Under CD or RD, $(d,w)$ with $d$ minimal in the view may have been deleted (UH5), and the view is the same as after no step. If the view shows the chain $a\prec b\prec h$ before and $h$ alone after, one CD step, $(b,h)$, or two, $(a,b)$ and then $(b,h)$, are possible. For RD on four elements, let the view change from $a\prec h$ to $h$ alone. The two unseen elements may or may not have lost a relation between them.

### Positive and negative witnesses

| Claim | Positive | Negative |
| --- | --- | --- |
| A final type can locate one deletion | RD from a total order (IR6) | CD from a total order: $i$ and $n-i$ agree |
| A view can do what the type cannot | CD from a total order, view from its maximum (IR6) | The same event, view from its minimum |
| A summary can locate one deletion | Profile, for RD from a total order | All ten together: $S$ minus $dg$ or $af$ (IR5) |
| A final type can give the number of steps | CD from total orders (IR7) | Unrestricted starts: UH2, UH3 |
| The start can be recovered | RD with one incomparable pair, up to renaming (IR3) | RW, by name (IR8); RD, by name (TS5) |
| A structure “remembers” | Only in the sense of these rows: a declared rule, starts, promise and reading | With $O=\Sigma$ and no promise the final order cannot establish that a step occurred (TS1) |

### Boundary to RCDS-006, review #315 and physical horizons

- **RCDS-006.** The readings here are functions on finite sets of orders and histories. The shared idea is only that recovery fails when two inputs give one output. The [RCDS-006 record](investigations/RCDS-006.md) concerns linear maps and their kernels, and nothing here is linear. No result is taken from it or added to it, and review #89 stays open.
- **Review #315.** It is pinned to the add-only packet, whose [Phase 0E](rcds-013-preliminary-definitions.md#horizon-propositions) treats views for insertion. IR1 to IR8 concern deletion and rewiring. They neither review nor change that packet.
- **Horizons.** A view is the part of a finite order at or below a supplied mark. It is not a physical, causal or event horizon, and a mark is not an observer with knowledge or memory.

### Sources for Phase E5

The search was bounded and does not support a novelty claim. Four queries combined invariants of the comparability graph; graphs with equal spectra; orders not distinguished by counting invariants; and recovery of a history from a final network. Three sources were opened. The last query returned work on network history that was not opened. **S** marks what a source states and **L** marks local reasoning.

| Source and version | Checked here | Relation |
| --- | --- | --- |
| Nguyen and Sack [@nguyen2023poset], [arXiv:2310.00157v1](https://arxiv.org/abs/2310.00157v1) | §1, p. 1 | S: a property of an order is comparability invariant if it depends only on the comparability graph; the order polynomial, the number of linear extensions and the dimension are known examples. L: IR5(1) puts six of the candidates in this class by direct argument |
| Liu and Weselcouch [@liu2019ppartition], [arXiv:1807.02865v2](https://arxiv.org/abs/1807.02865v2) | Abstract and §1, pp. 1–2 | S: the $P$-partition generating function does not always distinguish naturally labeled orders; the smallest case has seven elements; equal functions force equal numbers of antichains of each size. L: collisions of strong summaries are therefore known in kind. The pair in IR5(3) was not compared with theirs |
| Van de Berg and Van Werde [@vandeberg2026sparse], [arXiv:2602.22757v1](https://arxiv.org/abs/2602.22757v1) | §1, p. 1 | S: non-isomorphic graphs can have equal adjacency spectra, and Schwenk showed in 1973 that almost all trees have such a partner. L: a spectrum is not a complete summary of a graph, and still less of an order. Schwenk's paper was not opened |

**Not opened.** Nothing is attributed to these: the primary sources on comparability invariants, on height and width, and on graph spectra; and work that infers the history of growing networks. No source was found for IR3, IR6 or IR7, and the search was too narrow to say that none exists.

### Drafting check for Phase E5, not evidence

The drafting assistant ran a throwaway C# enumeration. It found no counterexample to the parts listed here.

| Part | Range |
| --- | --- |
| Directions in the IR4 table, for the listed summaries under CD, RD and RW, and the one-step bounds on height and width | Starts of every type on two to five elements |
| For CD and SD with unrestricted starts: the last token is certain exactly when the start is (IR2), and a start certain up to renaming means one step (IR3(1)) | Results of every type on two to five elements |
| IR3(2), and that every order strictly containing $R$ is an RD start | Two to six elements; the second part to five |
| Collisions of all ten summaries | Types on two to seven elements |
| IR6, except the views: the number of distinct values of each reading | $n\le7$ |
| IR7(1), positions only; IR7(2) | $n\le7$; $n\le6$ |
| IR8(1) and (3), and the RW entries marked *none found* | Three to five elements |

All ten summaries together first collide on seven elements, where 3 values are shared by more than one of the 2,045 types. The numbers of result types from which a question is answered up to renaming, with unrestricted starts and the promise, were:

| Elements | CD: results, event, start, history | RD: results, event, start, history |
| --- | --- | --- |
| 2 | 1, 1, 1, 1 | 1, 1, 1, 1 |
| 3 | 2, 1, 0, 0 | 4, 3, 2, 2 |
| 4 | 9, 4, 3, 3 | 15, 7, 3, 3 |
| 5 | 46, 17, 10, 10 | 62, 12, 4, 4 |
| 6 | 269, 65, 30, 30 | 317, 21, 5, 5 |

For CD the start and history counts agree at each size. Whether they always do is not proved: two deletions can give isomorphic starts without a symmetry of the result that matches them. IR1, IR2 for restricted starts and for RD and MD, the bounds for several steps, the views in IR6 and the matrix of readings before and after were argued by hand and not enumerated. The code is not in the repository, is not a research artifact and proves nothing for larger carriers. A recorded computation belongs to [#325](https://github.com/cdcavell/RCDS/issues/325), which is not authorized.

### What would refute the Phase E5 statements

IR1: a question answered at a coarse reading and not at a finer one, or a failed witness. IR2: a CD or SD reading with a certain last token and two histories. IR3: an RD result with two incomparable pairs and one start type. IR4: a step outside the stated directions or bounds. IR5: a candidate that separates the two results in part 3, or an isomorphism between them. IR6: two positions with equal readings where the table says $i$. IR7: a CD history from a total order whose type or view breaks the stated counts. IR8: an RW result with a single named start.

### Assessment of Phase E5 and effect on C0

**C0 stands.** The matrix and witnesses that #324 asks for can be given, and they are mostly negative for the question in #318.

- None of the reopening conditions suggested in Phase E1 is met. No source characterizing orders by their suitable pairs was found. IR7 reads several steps from a final type, but only from a restricted start, and what it reads is a count and a set of lengths. The question was not revised.
- Every positive entry uses a declared rule and at least one of a restricted start, a promise or a supplied earlier reading. “Structure remembers its past” is not supported without them.
- IR3 is an exact condition, but a narrow one: with unrestricted starts and the promise, RD reveals the start type exactly when the final order is one pair short of total.

**Still open.** Whether, for CD, a start recoverable up to renaming always gives the event type; whether an RW result on three or more elements can fix its last event or, with three or more covering pairs, its start up to renaming; and views under SD and MD. None is proposed as further work.

| Item of #324 | Where |
| --- | --- |
| Hierarchy of detection questions | [Five questions](#five-questions-and-how-they-are-related), IR1 to IR3 |
| Each asked from the labeled state, the type and the view | [First matrix](#recovery-matrix-final-reading-only) |
| Comparison with declared readings before and after | [Second matrix](#recovery-matrix-readings-before-and-after), IR4(2) |
| Candidate invariants: preserved, monotone, distinguishing; collisions | [Summaries](#summaries-as-evidence), IR4 to IR6 |
| Injectivity or noninjectivity on a stated domain | IR3, IR6, IR7 |
| Boundary to RCDS-006 and #315 | [Boundary](#boundary-to-rcds-006-review-315-and-physical-horizons) |
| Recovery matrix; positive and negative witnesses | Both matrices; [witnesses](#positive-and-negative-witnesses) |

No target is selected, nothing is activated, and no proof obligation, recorded computation or code is created. #325 and #326 are not authorized. RCDS-013 stays Planned under Revise/defer, and review #315 stays open and pinned to the add-only packet.

## Phase E6: bounded C# specimen and synthesis (issue #325)

**Date:** 2026-12-24. **Planning only; not independently reviewed.** Issue #325 asks for code “only after a selected target and separate activation/code authorization”. [C0](#maintainer-decision-c0-for-the-expansion-issue-320) left no target. The project assistant told the maintainer that #325 is code rather than planning and that C0 lists it as not authorized, and asked whether to start it anyway. The maintainer then instructed work on #325. The project assistant read this as authorization for the code only, with C0 unchanged and nothing selected or activated, and told the maintainer so. That reading is the assistant's and not a quotation. The E0 to E5 text is pinned at [7fd43d8](https://github.com/cdcavell/RCDS/blob/7fd43d8/docs/rcds-013-expansion-preliminary-definitions.md) and unchanged except for the update note at the top. Its remarks that no code or recorded computation exists, and that #325 is not authorized, describe the state at that time.

**Result in brief.**

- The rules of Phases E0 to E4 and the ten summaries of Phase E5 are now implemented once, in C#, with exact finite data and no floating point, randomness or sampling.
- Direct enumeration **agrees with every statement that was compared**, on the carriers listed below. No counterexample was found, and every count in the tables of Phases E2 to E5 was reproduced.
- That is a computational finding on small carriers. **It proves none of the statements**, says nothing about larger carriers and is not independent review.
- Several statements were compared only in part or not at all. They are [listed](#what-phase-e6-did-not-compute).
- The computation gives no reason to revise C0.

### The expansion specimen

The code is in [`src/RCDS.Core/Rcds013Expansion`](../src/RCDS.Core/Rcds013Expansion/) and its tests are in [`tests/RCDS.Core.Tests/Rcds013Expansion`](../tests/RCDS.Core.Tests/Rcds013Expansion/). It has no package dependency. It is separate from the [add-only specimen](rcds-013-preliminary-definitions.md#the-specimen) of #299, as #325 asks. It uses the finite orders, pairs and pointed readings of that specimen and changes none of its files.

| Type | Implements | Definitions |
| --- | --- | --- |
| `OrderRule` | CD, RD and its reclosure variant, SD, MD, RW and WD: admissible tokens and transition. An inadmissible token is an error, not a step without effect | TD3, TD4, [Models](#models), [Phase E4 rules](#rules-and-conventions-for-phase-e4) |
| `AugmentedRule` | BD and LD, whose allowed tokens depend on the tokens already used, and the list of all histories from a start | TD5, [Phase E4 rules](#rules-and-conventions-for-phase-e4) |
| `GeneratorDeletion` | GD on stored arcs. A control | [GD](#gd-deletion-from-a-stored-generating-set-control) |
| `CoverGraph` | Connection, components and independent cycles of the cover graph | SD, SH4 |
| `RuleCensus` | Every step from a declared list of starts, by start and by result, and what is reachable | TD7 |
| `OrderTypes` | One order of each isomorphism type up to seven elements, isomorphisms, and event types | TD6, Phase E2 |
| `OrderSummary` | The ten summaries. Spectra are compared through integer characteristic polynomials | [Phase E5](#conventions-for-phase-e5) |

**Method.** Named orders are the complete list of the #299 specimen. Types are found by adding a maximal element in every possible way and removing isomorphic repetitions. A recovery question is answered by listing the enumerated steps or histories that agree with a reading and looking at what still varies. The criterion stated in this record is coded separately, in the tests, and compared. For AU1 the source's removal rule is coded from its description and compared with CD.

**Cutoffs and expected values.** The tests assert these numbers of single steps from every named order.

| Elements | Orders | CD | RD | SD | MD | RW |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | 1 | 0 | 0 | 0 | 0 | 0 |
| 2 | 3 | 2 | 2 | 0 | 2 | 2 |
| 3 | 19 | 30 | 30 | 0 | 24 | 102 |
| 4 | 219 | 588 | 588 | 72 | 408 | 3,876 |
| 5 | 4,231 | 16,780 | 16,780 | 5,040 | 10,520 | 179,380 |

The CD total on five elements and all RW totals are those of the earlier drafting checks.

**How to run it**, from the repository root with the .NET SDK pinned in `global.json`:

```bash
dotnet restore --locked-mode
dotnet build --configuration Release --no-restore
dotnet test --project tests/RCDS.Core.Tests --configuration Release --no-build --filter-namespace RCDS.Core.Tests.Rcds013Expansion
```

**Recorded run, 2026-12-24** (SDK 10.0.404, Linux x64): 260 test cases in this namespace, 260 passed, 0 failed, 0 skipped.

### Claim ledger

Every statement below keeps its class, *derived from local definitions*, provisional and not independently reviewed. Exceptions are the parts that [Phase E1](#what-the-sources-say-about-each-model) traces to a source: the inverse of CD (TS3, part 2), single-pair insertion (TS3, part 1) and minimal generators (TS4). A test result is a *computational finding* and does not change the class of the statement. “To 5” means every carrier up to five elements, by complete enumeration unless the cell says otherwise.

| Statement | Compared | Range | Outcome |
| --- | --- | --- | --- |
| TD4 | Renaming symmetry of the seven order rules | 2 to 4 | Agrees |
| TS1 | CD and RD; four classes of starts; labeled, type and one view | 2 to 4 | Agrees |
| TS2 | The falls in cover count (CD) and pair count (RD) | To 5 | Agrees |
| TS3, TS5, TS6, TS8 | All parts, and the TS6 counts | To 5 | Agrees |
| TS4, TS9 | Reachable orders, and the number of histories to each | To 5 | Agrees |
| TS7 | All marks. For RW, the sufficient condition only | To 5 | Agrees |
| TC1 to TC7, TC9 to TC12 | The named witnesses | As stated there | Agrees |
| Falsification matrix; restricted origin | Row 1 for CD, RD and RW, the SD, RW, GD and RD witnesses of rows 4, 5 and 7, the RW witness of row 9, and the worked example | Row 1 to 5; otherwise as stated there | Agrees |
| AU1, AU2 | All CD steps; all results | To 5 | Agrees |
| AU3 | The named example and the wording point | 2 and 3 | Agrees |
| UH1 | CD and RD event types against orbits; the count table | Types to 6 | Agrees |
| UH2 | $k=2,3,4$ | 5 to 7 | Agrees |
| UH3 | CD, RD, SD and MD; labeled, type and one view | 2 to 4 | Agrees |
| UH4, unnamed detection, rows 3 and 5 of the E2 comparison | The named witnesses, except the row 5 view | As stated there | Agrees |
| UH5, UH6 | CD and RD at every mark, including the type ambiguity that the earlier check did not cover | 2 to 5 | Agrees |
| RH1 | The five named cases; the exchange $ab\to ba$ for every cover | Exchange: 2 to 5 | Agrees |
| RH2, RH3 | All parts, the named witnesses and the count table | 2 to 5 | Agrees |
| RH4, RH5 | The whole graph of RW steps | RH4: 3 to 5. RH5: 2 to 5, last tokens to 6 | Agrees |
| RH6 | The named examples | As stated there | Agrees |
| RH7 | Two totals along histories of at most three steps from one start | 4 only | Agrees |
| SH1 | Three separately coded tests; CD, SD, MD, LD and four budgets; several classes of starts | 2 to 4 | Agrees |
| SH2, SH4, SH5 | All parts and the count table | To 5 | Agrees |
| SH3 | The named example, and the number of starts from which LD fails | To 5 | Agrees |
| SH6 | One start of the type to 6; the counts of labeled starts to 5 | 2 to 6 | Agrees |
| SH7 | One start, at most four steps; WD is memory-free along at most three | 3 only | Agrees |
| Classification of steps | Order rules; dead ends of BD (budget two) and LD | Order rules: 2 to 4. BD and LD: 3 and 4 | Agrees |
| IR1 | The named witnesses | As stated there | Agrees |
| IR2 | Part 1 for CD and SD and *every* class of starts; part 2 for all four rules | 2 to 5 | Agrees |
| IR3 | Both parts and the count table | Types, 2 to 6 | Agrees |
| IR4, part 2 | Every entry of the table, the one-step bounds and the bounds for several steps | Starts of every type, 2 to 5 | Agrees |
| IR5 | Part 1 to 5, part 2 to 5, part 3, and collisions of all ten | Collisions: types to 7 | Agrees |
| IR6 | Every entry, the views included | 3 to 7 | Agrees |
| IR7 | Both parts, histories included | 2 to 6 | Agrees |
| IR8 | Parts 1 to 3, and the entries marked *none found* for types and views | 3 to 5 (parts 1 and 2 also on 2) | Agrees |
| Matrix for the final reading | RW from types and views (Q3, Q4); CD and RD from views (Q4); CD and RD from types (Q3 to Q5) | RW: 3 to 5. Views: 2 to 5. Types: 2 to 6 | Agrees |
| Matrix of readings before and after | The named witnesses | As stated there | Agrees |

**How IR2, part 1, covers every class of starts.** A class makes the last token certain exactly when each of its starts that reaches the result does so with that one token last. So it is enough to take, for each result and token, all such starts together and to check that they have a single history between them.

### What #325 asked to be checked

| Item | Finding within the cutoffs |
| --- | --- |
| Removal and reorganization semantics; valid intermediate states | Every result is a strict order. CD and RD have the same tokens and different results. For RW the intermediate $S_p$ is a valid order and not a stage |
| Invariants | A quantity that a rule preserves detects nothing. The falling counts give a number of steps only if the starting value is supplied |
| Detector soundness and completeness | The detector of TS1, “the reading does not occur among the starts”, is both, for the rules, classes and readings listed |
| False positives from assumptions about the start | “Not a total order, so a deletion occurred” holds for total starts and fails for a start with two unrelated elements (TC11). Hiding names can remove a certain deletion |
| Observational access | A partial view never places the last deletion (UH5). With a restricted start a view can recover what the type cannot, and the reverse (IR6, IR7) |
| History collisions | Reproduced for every rule: orderings of the same deletions, rewirings that meet, and one order with two futures under LD |

**Two exact values not recorded before.** They are findings on these carriers only.

- *Last tokens of rewiring.* The fewest possible last tokens of a result that some rewiring reaches are 1, 5, 11, 9 and 8 on two to six elements. Phase E3 stated “at least six” on six elements, which holds and is not the exact minimum. Whether one is ever possible on more elements stays open.
- *Full views.* On two to five elements, 0, 0, 1 and 5 full views fix the type of the last CD event, and 0, 1, 3 and 7 fix that of the last RD event.

### What Phase E6 did not compute

- **Larger carriers.** Nothing here was compared beyond the stated ranges.
- **UH3 for RW and GD**, and closed classes of starts other than bounded cover counts.
- **RH6 and RH7 in general.** Only the named examples and two totals were compared.
- **IR4, part 1**, which is TS1 for one summary, the Q5 entries from a view, and the partial-view example after SH1.
- **$K_{13}$ as a whole.** Its parts on removal and insertion are AU1 and TS3. That link moves connect any two orders was not coded.
- **SH7 in general**, and the GD row of the classification table. For the analogue of SH1 test 1, the GD comparison used reduced generators on two and three elements (agreement) and all acyclic generating sets on three (failure). TC1 and matrix row 5 have separate GD checks.
- **The row 5 view of the Phase E2 comparison**, RW views in the matrix of readings before and after beyond the named witness, and SD and MD with views.
- **Entries recorded as open** stay open. “None found” is not an answer.
- **The arguments and sources.** A test compares conclusions. It cannot show that a proof is correct or that a source was read correctly.

### Failures investigated in Phase E6

| Finding | What was done |
| --- | --- |
| No enumerated case contradicted a compared statement | Recorded as agreement on the stated carriers only |
| Several expected values in the first draft of the tests were wrong. For numbers that this record does not state (some step totals, the full-view counts, the fewest last tokens), the drafting assistant had guessed. One test also expected three types in TC6, where the second result is again a chain | The enumerated values replaced the guesses, so these numbers are regression values and not independent predictions. The TC6 test now asserts what TC6 says: the two results have different types |
| The first count for the last tokens of rewiring counted pairs of a start and a token | It now counts distinct tokens, and two ways of listing them agree on two to five elements |
| A Microsoft Copilot AI-assisted PR review found that `RuleCensus` followed several steps only through declared starts, so a census of one start missed later results. The tests used every order as a start, which hid this | Reachability now follows the rule through every order, and possible starts stay limited to the declared ones. A regression test with one start was added. No recorded count or comparison changed |
| PR review found that a changed input list could alter the first reverse lookup, and two simultaneous traversals of one isomorphism sequence shared a permutation | The census snapshots its starts. Each traversal now owns its permutation |
| Out-of-range indices could wrap in bit shifts, some invalid sizes bypassed validation or reached matrix allocation, and diagonal pairs other than the wait sentinel were reported as waits | Validate before shifting or allocating and recognize only the declared wait token. Four regression tests cover these and the preceding row |
| Would the tests notice an error? Twelve deliberate faults were introduced one at a time: ten in the rules and enumerations (SD without its cycle condition, RW tested against $S$, cover loss ignored, MD at the wrong end, LD and BD altered, event types without the token, repeated types, a wrong matrix, CD keeping implied pairs) and two in the criteria (a strict form of TS3(2), orbits under the identity only) | Eleven runs finished, each with at least five failing cases. The run with CD keeping implied pairs also failed and was stopped after two minutes. The faults are not in the repository |

### Synthesis and effect on C0

**C0 stands.** The question in #318 asks when a structure keeps evidence of its own transformation without a record of every event. Within these finite rules, the recorded answer is unchanged:

1. **From the final order alone, never**, if every order is a possible start (TS1).
2. **With the promise of a step, at most the last step**, for some results and rules. No final reading from an unrestricted start shows two (UH3).
3. **With a restricted start, more**, but what the final order adds is a count, a set of positions or a comparison with the declared starts (SH6, IR7).
4. **With a stored item, more**, because the rule kept part of the record (SH3).

The answers are elementary and depend on the declared rule, starts, promise and reading. They support no statement about time, memory, observers, physical causation or spacetime, and no novelty is claimed. None of the reopening conditions suggested in Phase E1 is met by a computation.

| Deliverable of #325 | Where |
| --- | --- |
| Smallest exact finite specimen in C#, isolated from the #299 specimen | [The expansion specimen](#the-expansion-specimen) |
| Deterministic enumeration, cutoffs, isomorphism, commands. Sampling was not needed | [The expansion specimen](#the-expansion-specimen) |
| Tests against controls established by hand | [Claim ledger](#claim-ledger); [items checked](#what-325-asked-to-be-checked) |
| Outputs, coverage, limitations, claim classification | [Claim ledger](#claim-ledger); [not computed](#what-phase-e6-did-not-compute) |
| Synthesis with the negative disposition | Above |

No target is selected, nothing is activated, and no proof obligation, laboratory page or finding about the general statements is created. #326 is not authorized. RCDS-013 stays Planned under Revise/defer, and review #315 stays open and pinned to the add-only packet.

## Phase E7: presentation on the site, preprint and laboratory (issue #326)

**Date:** 2026-12-24. **Planning only; not independently reviewed.** The maintainer instructed work on [#326](https://github.com/cdcavell/RCDS/issues/326) after [PR #334](https://github.com/cdcavell/RCDS/pull/334) merged. For an expansion that stays at C0, the issue asks to publish only the planning status and the negative decision. The project assistant read the instruction that way, with C0 unchanged, and told the maintainer so. That reading is the assistant's and not a quotation.

This section adds no definition, argument, recorded computation or source check. The evidence that the public pages summarize is this record at commit [`b4be8e4`](https://github.com/cdcavell/RCDS/blob/b4be8e4246ebbb4642a7b00e890d39ec903bd50d/docs/rcds-013-expansion-preliminary-definitions.md), the merge of PR #334. Its E0 to E6 text is unchanged except for the update note at the top. Remarks there that #326 is not authorized, or that the summaries are left to it, describe the state at that time. Where a page and this record differ, the record governs.

### Two programmes kept apart

| | Original RCDS-013 | RCDS-013 expansion |
| --- | --- | --- |
| Question | When does adding a relation change a finite order, and what does the result reveal? | Can an order keep evidence of its own change without a record of every event? |
| Rules | Relations are only added | Relations are deleted or rewired; some control rules store part of their history |
| Record | [Phases 0A to 0H](rcds-013-preliminary-definitions.md) | This record, Phases E0 to E7 |
| Parent issue | [#292](https://github.com/cdcavell/RCDS/issues/292), closed | [#318](https://github.com/cdcavell/RCDS/issues/318), [approved for closing](#maintainer-disposition-of-318) with one exception |
| Disposition | **Revise/defer** ([#294](rcds-013-preliminary-definitions.md#maintainer-decision-revisedefer-issue-294)) | **C0**, no suitable bounded target ([#320](#maintainer-decision-c0-for-the-expansion-issue-320)) |
| Evidence shown | [`11d2950`](https://github.com/cdcavell/RCDS/blob/11d29507de153d353753781d97884f6803e8be90/docs/rcds-013-preliminary-definitions.md) | [`b4be8e4`](https://github.com/cdcavell/RCDS/blob/b4be8e4246ebbb4642a7b00e890d39ec903bd50d/docs/rcds-013-expansion-preliminary-definitions.md) |
| C# specimen | `RCDS.Core.Rcds013` (#299) | `RCDS.Core.Rcds013Expansion` (#325) |
| Laboratory | Planning card, recorded tables and a planning-only explorer | Read-only card and one recorded table |
| Independent review | Open under [#315](https://github.com/cdcavell/RCDS/issues/315); no outcome | None. Not covered by #315 |

RCDS-013 has one lifecycle, **Planned**, and neither programme has a selected target, an activation or an accepted finding.

### Presentation crosswalk

Each row is one public statement. “Classification” uses the [research methodology](research-methodology.md#claim-classification); all are provisional. “Tests” names a class in `RCDS.Core.Tests/Rcds013Expansion` and its range of carrier sizes. The rules are named as in [Models](#models) and [Phase E4](#rules-and-conventions-for-phase-e4). In the last column, “All” means that the homepage card, [preprint §17](paper/preprint.md#17-planning-summary-rcds-013-expansion) and the laboratory card each state it in words. A link or a full table is named as such.

| Statement | Classification | Argument or source | Tests | Where shown |
| --- | --- | --- | --- | --- |
| C0 for the expansion; Revise/defer for RCDS-013 | Planning decision, not a claim | [Decision](#maintainer-decision-c0-for-the-expansion-issue-320) | None | All, with the status pages |
| The deletion rule CD, recommended for audit, is the deletion branch of a published move | Source statement, with a local comparison | Henson, Rideout, Sorkin and Surya [@henson2017onset], arXiv v1, §3, pp. 9–10; [AU1](#what-the-audit-adds-locally) | `ModelTests`, to 5 | All |
| If every order is a possible start, the final order alone never shows that a step occurred | Derived from local definitions | [TS1](#statements) | `ModelTests`, CD and RD only, 2 to 4 | All |
| With such starts and the promise of a step, the last deletion is recoverable by name for some results under CD and for none under RD | Derived from local definitions | [TS5, TS6](#statements), [AU2](#what-the-audit-adds-locally) | `ModelTests`, to 5 | Preprint only |
| If every order is a possible start, no final reading shows more than one step | Derived from local definitions | [UH3](#deletion-with-hidden-names) | `HiddenNameTests`, deletion rules only, 2 to 4 | All |
| The two endpoints never fix a nonempty rewiring history | Derived from local definitions | [RH5](#do-histories-meet) | `RewiringTests`, 2 to 5 | Preprint only |
| A rule that stores its last token can give one order two different futures | Derived from local definitions | [SH3](#when-is-a-rule-memory-free) | `StoredHistoryTests`, to 5 | Preprint only |
| With total orders as the only starts, the type of a CD result gives the number of steps | Derived from local definitions | [IR7](#one-deletion-from-a-total-order) | `FinalReadingTests`, 2 to 6 | Preprint only |
| Enumeration agrees with every statement compared; the single-step counts | Computational finding, small carriers only | None: a count proves no statement | [Claim ledger](#claim-ledger) | Agreement: all. Counts: full table in preprint §17.2 and on the laboratory page; link only on the homepage |

### What the public pages must not say

| Claim | Why it is unsupported |
| --- | --- |
| The expansion found a trace, or a structure that remembers | Every positive case needs a promise, a declared class of starts, a supplied reading or a stored item |
| No suitable target exists | C0 is a judgement about the models and sources considered |
| The C# tests prove or verify the statements | They compare conclusions on small carriers, and [some parts were not compared](#what-phase-e6-did-not-compute) |
| The results are new | The searches were bounded, several sources stay unread and the arguments are elementary |
| Review #315 covers the expansion, or its opening validates anything | It is pinned to the add-only packet, and no outcome is recorded |
| A conclusion about time, memory, observers, physical causation or spacetime | Every object here is a finite mathematical one |
| The expansion changes the original disposition | RCDS-013 stays under Revise/defer |

### Review route

Review #315 stays open, independent and unchanged. The expansion has no review issue, packet or submission route, and none is opened here. #326 allows recommending a scope once evidence exists, with routing authorized separately. If the maintainer wants one, the smallest useful scope would be Phase E1: source fidelity and the reasons for C0. This is a suggestion of the drafting assistant and authorizes nothing.

### Checks and limits of Phase E7

- Site tests compare the preprint table with this record and check the disposition, limits and links on each page. A web test compares every cell of the laboratory table with this record. They show that the pages agree, not that the mathematics is right.
- The laboratory has no explorer for the expansion, and `RCDS.Core` is unchanged. An explorer would be a separate maintainer decision.
- GitHub Pages deploys after a merge to `main`. The public site was not inspected for this change.

| Deliverable of #326 | Where |
| --- | --- |
| Status-consistent expansion packet | This record, with the [status register](../RESEARCH_STATUS.md), [README](../README.md) and [investigations index](investigations/README.md) |
| Presentation crosswalk; commit, locators, supported and unsupported claims | The three tables above |
| Original and expansion planning distinguished on the site, preprint and laboratory | [Homepage](../site/index.html#rcds-013-expansion-planning), [preprint §17](paper/preprint.md#17-planning-summary-rcds-013-expansion), laboratory landing page |
| Only planning status and the negative decision under C0 | Above; no manuscript finding or claim-evidence row |
| #315 kept separate; review scope | [Review route](#review-route) |
| AI disclosure | Below and on the preprint; in the changelog and pull request |

No target is selected, nothing is activated, and no proof obligation, recorded computation, finding, release or review issue is created. RCDS-013 stays Planned under Revise/defer. With this phase the planned phases of #318 are complete; closing #318 is the maintainer's choice.

## Closing review of parent issue #318

**Date:** 2026-12-24. **Planning only; not independently reviewed.** After [PR #335](https://github.com/cdcavell/RCDS/pull/335) merged, the maintainer asked for work on [#318](https://github.com/cdcavell/RCDS/issues/318). This section checks the parent issue against the merged work. It adds no definition, argument, recorded computation or source check.

**Phases.** [#319](https://github.com/cdcavell/RCDS/issues/319) to [#326](https://github.com/cdcavell/RCDS/issues/326) are closed as completed. PRs #327 to #335 are merged; #333 is a correction to Phase E5.

**The stop rule.** #318 says that if Phase E1 finds no suitable target, C0 is recorded and the expansion stops. C0 was [recorded](#maintainer-decision-c0-for-the-expansion-issue-320). Phases E2 to E7 followed because the maintainer instructed each one separately. They did not reverse C0.

| Acceptance criterion in #318 | Result | Evidence and limits |
| --- | --- | --- |
| Planning issues have typed models, limits on inputs and side information, positive and negative controls, prior-art locators and an honest disposition | Met, within bounded searches | [Models](#models) and [controls](#examples-and-negative-controls); the [ledger](#data-access-ledger) and [recovery matrices](#recovery-matrix-final-reading-only); [witnesses](#positive-and-negative-witnesses); source tables for [E1](#source-register-for-phase-e1), [E2](#sources-for-phase-e2), [E3](#sources-for-phase-e3), [E4](#sources-for-phase-e4) and [E5](#sources-for-phase-e5). E0, E6 and E7 opened no source. Several leads, including Björner and Welker (1999), stay unread |
| One narrowly bounded target is approved before formal reproduction or expansion of experimental code | **Not met as worded** | No target was approved, and no formal reproduction was done. The [C# specimen](#phase-e6-bounded-c-specimen-and-synthesis-issue-325) was still written without a target. The maintainer instructed it after being told that C0 listed it as not authorized |
| If research is activated, proof, finite verification, review status and public summaries stay separate | Not applicable | Nothing was activated. The [claim ledger](#claim-ledger) and [crosswalk](#presentation-crosswalk) keep them apart anyway |
| No physical or novelty claim without separate evidence | Met | None is made; see [what the public pages must not say](#what-the-public-pages-must-not-say) |
| AI contribution disclosed | Met | [Revision and attribution](#revision-and-attribution), and the descriptions and merge commits of PRs #327 to #335 |

**Answer to the question in #318.** The [Phase E6 synthesis](#synthesis-and-effect-on-c0) stands. Within these finite rules, the final order alone never shows that a step occurred if every order is a possible start. Every positive case needs a promise, a restricted class of starts, a supplied reading or a stored item. This is a provisional planning result. It does not settle the question for other structures.

**Public site.** Phase E7 left the deployed site unchecked. The [deployment](https://github.com/cdcavell/RCDS/actions/runs/51721378407) of `d1ad45f`, the merge of PR #335, succeeded. All 48 HTML pages reachable by links from the live homepage were then fetched. Their SHA-256 values, compared on the first 16 hexadecimal digits, equal those of a local build of that commit with the deployment's branch and commit settings, which the builder uses for one source link on the preprint page. This comparison supports agreement for those pages at that deployment. It did not compare the full hashes or assess the mathematics. The laboratory runs locally and is not part of the site.

**State at review.** Parent issue #318 remains open. The instruction to work on #325 did not approve a target or waive the second criterion. Any exception and closure require an explicit maintainer decision. That decision was made later the same day and is [quoted below](#maintainer-disposition-of-318). RCDS-013 stays Planned under Revise/defer, and the expansion stays at C0. No target is selected and nothing is activated. The original parent [#292](https://github.com/cdcavell/RCDS/issues/292) stays closed. Review [#315](https://github.com/cdcavell/RCDS/issues/315) stays open, covers the add-only packet only and has no recorded outcome. A future closure would establish no mathematical result, and further work on the expansion needs the maintainer's instruction.

### Maintainer disposition of #318

On 2026-12-24, after a Microsoft Copilot AI-assisted review of [PR #336](https://github.com/cdcavell/RCDS/pull/336) pointed out that a closing review is not a waiver, the maintainer was asked whether to accept the exception or leave #318 open. The maintainer's answer, in full:

> Maintainer disposition: Accept exception and close #318.
>
> I acknowledge that Phase E6's bounded C# specimen was developed without a previously approved research target, contrary to the original acceptance criterion.
>
> I explicitly authorized that work as a planning-only computational exercise. I accept this documented procedural exception without retroactively treating the criterion as satisfied.
>
> The RCDS-013 expansion remains at C0, with no selected target, activation, accepted mathematical finding, or independent validation. The original RCDS-013 remains under Revise/defer.
>
> All planned phases are complete. I approve closing #318 with the exception preserved in the authoritative record.

The second criterion therefore stays **not met as worded** in the table above. The exception concerns the Phase E6 specimen.

## Revision and attribution

- 2026-12-24: First version. The question, model families, required examples and acceptance criteria come from #318 and #319, which OpenAI ChatGPT drafted at the maintainer's request. The definitions, statements, controls, matrix, drafting check and recommendation were prepared with AI assistance (Anthropic Claude) at the maintainer's request.

- 2026-12-24 (OpenAI Codex, AI-assisted PR review): This revision supersedes the TC6 witness in [the initial draft](https://github.com/cdcavell/RCDS/blob/11c97b5ad44c7c317f4fb2dce93c1015613ac8ef/docs/rcds-013-expansion-preliminary-definitions.md). The two CD deletions gave equal counts, but each reduced the count from three to two (TS4). The replacement uses the invariant of restricted RW. Also clarified access, empty histories, TS6 and equal readings.

- 2026-12-24 (Phase E1, issue #320): Added the source audit, AU1 to AU3, the comparison tables and the C0 recommendation. No E0 definition, statement or control was changed. The scope of the audit comes from #320, which OpenAI ChatGPT drafted at the maintainer's request. Prepared with AI assistance (Anthropic Claude) at the maintainer's request.

- 2026-12-24 (Phase E1, later the same day): The maintainer supplied Aho, Garey and Ullman (1972), which was read and added. It gives the primary source for TD2 and shows that the closure fact in TS4 is standard. The recommendation is unchanged. Björner and Welker (1999) remains unread. Prepared with AI assistance (Anthropic Claude) at the maintainer's request.

- 2026-12-24 (maintainer decision): Recorded the maintainer's choice of C0 for the expansion. The recommendation is kept as it was made. Recorded with AI assistance (Anthropic Claude) at the maintainer's request.

- 2026-12-24 (OpenAI Codex, AI-assisted PR review): Supersedes the [initial E1 comparison](https://github.com/cdcavell/RCDS/blob/271a875d7fef2485429be97eacaa2aa291412438/docs/rcds-013-expansion-preliminary-definitions.md) where it equated the deletion rules with entire Markov moves. Restored the incomparability hypothesis in the Bouc comparison and clarified the label, history and reversibility assumptions. C0 is unchanged.

- 2026-12-24 (Phase E2, issue #321, planning only): Added UH1 to UH6, the comparison of readings, a bounded source check and the assessment. No earlier definition, statement, control or decision was changed. The scope comes from #321, which OpenAI ChatGPT drafted at the maintainer's request, and from the maintainer's instruction to keep C0. Prepared with AI assistance (Anthropic Claude) at the maintainer's request.

- 2026-12-24 (OpenAI Codex, AI-assisted PR review): Supersedes [the original UH5 type claim and UH6 size wording](https://github.com/cdcavell/RCDS/blob/a6ee20d90e2ef8d717d345b60cc77b5bd894e26a/docs/rcds-013-expansion-preliminary-definitions.md). Recorded the two-element counterexample, separated the CD and RD minima and clarified which promises and origin restrictions apply. C0 is unchanged.

- 2026-12-24 (Phase E3, issue #322, planning only): Added RH1 to RH7, the precedence and path-independence tables, a bounded source check and the assessment. RH5 answers the RW entry left open in row 7 of the falsification matrix, which is kept as written. No earlier definition, statement, control or decision was changed. The scope comes from #322, which OpenAI ChatGPT drafted at the maintainer's request. Prepared with AI assistance (Anthropic Claude) at the maintainer's request.

- 2026-12-24 (OpenAI Codex, AI-assisted PR review): Supersedes the [initial E3 summary and recovery table](https://github.com/cdcavell/RCDS/blob/5f0d41e61ead4bce6f1c8238117755802fe0fffe/docs/rcds-013-expansion-preliminary-definitions.md) on empty histories and cover loss. Added the RH2 two-token counterexample by hand after the drafting check. C0 is unchanged.

- 2026-12-24 (Phase E4, issue #323, planning only): Added SH1 to SH7, the rules MD, BD, LD and WD, the classification of steps, the data-access ledger, a bounded source check and the assessment. No earlier definition, statement, control or decision was changed. The scope comes from #323, which OpenAI ChatGPT drafted at the maintainer's request. Prepared with AI assistance (Anthropic Claude) at the maintainer's request.

- 2026-12-24 (Phase E4, after a Microsoft Copilot AI-assisted PR review): Supersedes the count of labeled starts in [the initial SH6](https://github.com/cdcavell/RCDS/blob/15ad2d3f5decac3adb670630602c0a399f011600/docs/rcds-013-expansion-preliminary-definitions.md), which did not say that it assumed a labeled final order. The type-only and labeled counts are now separate. Prepared with AI assistance (Anthropic Claude) at the maintainer's request.

- 2026-12-24 (OpenAI Codex, AI-assisted PR review): Supersedes the [initial E4 interpretation](https://github.com/cdcavell/RCDS/blob/5f1beca8448301de5ba47cc49fd898094c74bc5d/docs/rcds-013-expansion-preliminary-definitions.md) where it conflated labeled prediction with TD4 or treated reversibility as weaker than recovery. Added a budget-one counterexample by hand and qualified the use of UH3 with reset memory. C0 is unchanged.

- 2026-12-24 (Phase E5, issue #324, planning only): Added IR1 to IR8, the behaviour of ten summaries, two recovery matrices, the witness table, a bounded source check and the assessment. No earlier definition, statement, control or decision was changed. The scope comes from #324, which OpenAI ChatGPT drafted at the maintainer's request. Prepared with AI assistance (Anthropic Claude) at the maintainer's request.

- 2026-12-24 (OpenAI Codex, AI-assisted PR review): Supersedes the [initial E5 wording](https://github.com/cdcavell/RCDS/blob/349cecb0c17ec4d208679e124301f6e948d6402e/docs/rcds-013-expansion-preliminary-definitions.md) on summary access and original cut positions. Clarified the recovery targets, supplied missing implication witnesses and expanded the pre/post comparison by hand. C0 is unchanged.

- 2026-12-24 (Phase E5, after the Codex review): Supersedes [one sentence after the IR1 table](https://github.com/cdcavell/RCDS/blob/e9b0e6d37e4b31db96406d2ee69597abc6e609e6/docs/rcds-013-expansion-preliminary-definitions.md), which said that the RD witness for Q3 has immediate predecessors of different types. Both histories pass through the same predecessor. An RW example now shows that a named token need not fix the event type. C0 is unchanged. Prepared with AI assistance (Anthropic Claude) at the maintainer's request.

- 2026-12-24 (Phase E6, issue #325): Added the C# specimen, its tests, the claim ledger and the synthesis. No earlier definition, statement, control or decision was changed. The scope comes from #325, which OpenAI ChatGPT drafted at the maintainer's request. Code, tests and text prepared with AI assistance (Anthropic Claude) at the maintainer's request.

- 2026-12-24 (OpenAI Codex, AI-assisted PR review): Added four implementation regressions and recorded the fixes above. Corrected the scope of the GD comparison. The original Linux run and research cutoffs are unchanged.

- 2026-12-24 (Phase E7, issue #326): Added the comparison of the two programmes, the presentation crosswalk and the list of unsupported claims. No earlier definition, statement, control, count or decision was changed. The scope comes from #326, which OpenAI ChatGPT drafted at the maintainer's request. Prepared with AI assistance (Anthropic Claude) at the maintainer's request.

- 2026-12-24 (Phase E7, after a Microsoft Copilot AI-assisted PR review): The crosswalk now separates statements in words, links and full tables. Prepared with AI assistance (Anthropic Claude) at the maintainer's request.

- 2026-12-24 (Phase E7, OpenAI Codex review): Clarified the count columns and SD condition, linked the pinned evidence from the homepage, added card disclosures and reconciled revision 27 with the open RCDS-012 review. The earlier revision history and evidence pins are preserved.

- 2026-12-24 (closing review, issue #318): Added the check against the acceptance criteria of #318 and the check of the deployed site. In the Phase E7 comparison, the status of #318 now points to it. No definition, statement, control, count or decision was changed. The criteria come from #318, which OpenAI ChatGPT drafted at the maintainer's request. Prepared with AI assistance (Anthropic Claude) at the maintainer's request.

- 2026-12-24 (OpenAI Codex, AI-assisted PR review): Clarified that the parent remained open at review, distinguished the code instruction from a waiver and qualified the deployment comparison.

- 2026-12-24 (maintainer disposition of #318): Recorded the maintainer's acceptance of the exception and approval to close, quoted in full. The criterion is still marked not met. Recorded with AI assistance (Anthropic Claude) at the maintainer's request.

**Review status:** AI-assisted planning draft; not independently reviewed.
