# RCDS and computational mechanics: focused literature comparison

2026-12-30, for [#513](https://github.com/cdcavell/RCDS/issues/513). **Planning and literature comparison only; not independently reviewed.** This record compares three papers on computational mechanics with RCDS-006, RCDS-011, RCDS-012 and RCDS-013. It is not RCDS-021, an investigation record, a reproduction or a finding. It proves nothing new, computes nothing new, selects no target and changes no disposition or review.

**Question, from #513.** Can the internal relationships that constitute a structure determine its observational horizons, govern its transformations, and preserve recoverable evidence of its own history?

**Status.** Complete as a documentary comparison. The maintainer [chose option A](#maintainer-disposition-option-a) on 2026-12-30: close as a documented overlap with a mixed result. Every row stays provisional and not independently reviewed.

## Result in brief

- **The papers give a precise answer to a narrower question.** Given the probability law of a stationary process, they say which differences between pasts matter for predicting the future, and what is the least information that keeps them. They do not say where the law, the time order or the observations come from.
- **Horizons.** The first two papers use the whole past (and EMC uses the whole future for retrodiction). The third uses past and future lightcones, built from a supplied lattice, time index and propagation speed. None derives an observer's horizon.
- **Transformation.** A process moves between causal states. The set of states and the transition probabilities stay fixed. None of the three constructions changes its own rule or topology.
- **Recovery.** Causal states keep what matters for prediction and discard the rest of the past. The information measures count bits. They do not say that a particular past event can be recovered.
- **Match with RCDS.** The only exact match is the form of the test already recorded by the [synthesis](https://github.com/cdcavell/RCDS/blob/6b06a07c1ed615e3903ae697fffb1435168dc764/docs/rcds-observation-and-transformation-synthesis.md?plain=1#L1015-L1024): equal data must force equal values. The other connections are partial, incompatible or unresolved. No formal bridge was found.
- **One open item is affected.** RCDS-013 Phase E4 left open the least item that a history-dependent rule must store. SC answers a related stochastic prediction question and explicitly points to non-stochastic finite-automaton minimality and Nerode equivalence in Appendix G.4 (p. 23). Neither result is transferred to the Phase E4 rule; its existing C0 disposition is unchanged.
- **Recommendation of the drafting assistant:** close as a documented overlap with a mixed result (option A).

## Authority, timing and priority

The issue asked for a separate maintainer instruction before work began. The maintainer, Christopher D. Cavell, gave it on 2026-12-30 in the private project thread with the drafting assistant, asking for the issue to be worked and a pull request to be opened. That instruction selected no option; the choice was [made separately](#maintainer-disposition-option-a) after the packet was written.

Independent review keeps priority. This record adds no condition for reviewers and opens no gate. All thirteen gates coordinated by [#207](https://github.com/cdcavell/RCDS/issues/207) stay available, and [#512](https://github.com/cdcavell/RCDS/issues/512) is not affected.

## L0: pins, overlap and vocabulary

### Evidence pins

| Item | Pin or state on 2026-12-30 |
| --- | --- |
| `main` when this record was drafted | [`c93dbf8`](https://github.com/cdcavell/RCDS/tree/c93dbf86601dbd1533825b93e10c0560364c7e70) |
| Four records and their expansions | [`7a25655`](https://github.com/cdcavell/RCDS/tree/7a25655db3513ac49aabce4323bdefd9017d2b5e). A file comparison shows no change to them between this pin and `c93dbf8`, so the line links below use it |
| Synthesis of the four records | [`6b06a07`](https://github.com/cdcavell/RCDS/blob/6b06a07c1ed615e3903ae697fffb1435168dc764/docs/rcds-observation-and-transformation-synthesis.md), unchanged since |
| Dated corrections or qualifying reviews in between | None found that affect these records. The RCDS-005 decisions of 2026-12-30 concern a record not used here |

| Record | Status and claims used | Independent review, public state |
| --- | --- | --- |
| RCDS-006 | Active; authoritative record. [D1–D5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L18-L28) and [P1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L132-L152), provisional | [#89](https://github.com/cdcavell/RCDS/issues/89) open. Four comments by the maintainer's account on scope, packets and an invitation; no independent report found |
| RCDS-011 | Planned, Revise/defer. [Model](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L179-L189), [cycle pair](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L204-L211), [determination](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L240-L251), [finite depth](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L393-L400) | [#276](https://github.com/cdcavell/RCDS/issues/276) open, no comments |
| RCDS-012 | Planned, C0. [Pilot](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L49-L56), [K1–K9](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L75-L89), [criterion (L)](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L303-L307), [no reading](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L343-L351) | [#312](https://github.com/cdcavell/RCDS/issues/312) open, no comments |
| RCDS-013 | Planned, Revise/defer. [D1–D8](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L28-L53), [E1–E8](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L181-L190), [M1–M5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L642-L682), [D11](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L794-L803), [Y3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L843-L853), [Y5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L862-L871) | [#315](https://github.com/cdcavell/RCDS/issues/315) open, no comments. M1, M3, M5 and D11 are not named individually in its scopes |
| Expansions of 006, 011 and 013, and the retired RCDS-020 | C0. Overlap controls only, marked **X** | None opened |

Reports sent privately to the maintainer would not be visible to this check.

### Overlap screen

| Earlier work | What it already covers | What it leaves |
| --- | --- | --- |
| [RCDS-013 expansion, Phase E4 sources](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L926-L936) **X** | The definition of causal states in the first paper, checked for [SH1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L797-L813). It records that SH1 compares sets of possible futures without probabilities | Transitions, sufficiency, minimality, retrodiction, information measures and lightcones |
| [Synthesis](https://github.com/cdcavell/RCDS/blob/6b06a07c1ed615e3903ae697fffb1435168dc764/docs/rcds-observation-and-transformation-synthesis.md?plain=1#L943-L1155) | The shared test, thirteen traceability rows and ten gaps. It searched no literature | How the shared test relates to these papers |
| [RCDS-006 expansion](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-006-expansion-preliminary-definitions.md?plain=1#L32-L77) **X** | Recovery as factorization (UD8), four cases under one linear update | No probabilities |
| [RCDS-011 expansion](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-expansion-preliminary-definitions.md?plain=1#L376-L388) **X** | Two readings of one fixed structure | No process |
| [RCDS-020](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-020-overlap-check.md?plain=1#L80-L136) **X** | One edge move that a vertex cannot see but that changes its later options | No probabilities and no source search |

**Early stop considered.** Phase E4 already covers one definition. The other constructions had not been compared, so the work continued, limited to them. The Phase E4 passage was read again and its distinction holds.

### Comparison vocabulary

These words organize this comparison. They are not new definitions for any record.

| Word | In the papers | In the RCDS records |
| --- | --- | --- |
| Observed data | A sequence of symbols, or a field of symbols on a lattice over time | 006: joint output. 011: walk view. 012: none. 013: a declared access row |
| Equivalence class | Pasts with equal conditional distributions of futures (or the reverse, or with lightcones) | Inputs, graphs or order-token pairs with equal readings; in 012, models with equal baselines |
| Vantage | A split between past and future; a site and time in the third paper | 006: none. 011: a root. 012: a mark, not a reading. 013: marked elements |
| Horizon or accessible region | The whole past, or a past lightcone | Only 013 uses the word: a down-set in the order |
| State | An equivalence class of pasts | 006: a vector. 011: a pointed graph. 012: a vertex. 013: an order |
| Structure | The pattern shown by the states and transitions; in the third paper also a localized region | The supplied space, graph, transition system or order |
| Rule | The process law, or a cellular automaton rule | Only 012 (transitions) and 013 (admissibility and update) have one |
| Event | The next symbol | 013: a token. 012: a realized successor |
| Transition | From one causal state to another on a symbol | 012: a labeled transition. 013: an update of the order |
| Allowed possibility | A finite continuation with positive conditional probability in the stochastic models | An admissible successor or token, without probability |
| Realized outcome | The symbol that occurs; sampled, not explained | Supplied |
| Retained trace | What the state keeps of the past | 013: relations that survive, or a stored item in **X** |
| Exact reconstruction | Not the aim; see [recovery](#axis-3-recoverable-information) | Equal data force an equal target |
| Prediction, retrodiction | A conditional distribution of the future given the past, or the reverse | Not defined. 013 asks which originals are compatible |

**The RCDS models are not interchangeable.** The primary records of 006, 011 and 012 contain no changing structure. The 012 pilot has no reading. Dynamic statements rest on 013 and, where marked, on its separate expansion.

## L1: sources and assumptions

### Sources checked

All three were read by the drafting assistant on 2026-12-30 as arXiv PDFs. Page numbers are those of the preprints. The published versions were not opened, so their page and equation numbers may differ. Bibliographic data were compared with Crossref. The proofs were read where cited and not independently checked.

| Source | Version | Passages used |
| --- | --- | --- |
| **SC.** Shalizi and Crutchfield [@shalizi2001computational] | [arXiv:cond-mat/9907176v2](https://arxiv.org/abs/cond-mat/9907176v2) | §II.E, p. 5; §III.A–B, Defs. 1–2, pp. 6–7; Def. 4, p. 8; §IV.A, Def. 5, Lemmas 2–3, pp. 9–10; §IV.B, Def. 8, Lemmas 4–6, pp. 11–12; Def. 10, p. 12; Thm. 1, Cor. 1, p. 13; Lemma 7, p. 14; Thms. 2–3, p. 15; Def. 13, Thm. 5, p. 16; §VII.B, pp. 18–19; Eq. (A12), p. 20; Appendix G.4, p. 23 (added in PR review) |
| **EMC.** Ellison, Mahoney and Crutchfield [@ellison2009prediction] | [arXiv:0905.3587v1](https://arxiv.org/abs/0905.3587v1) | Eqs. (1)–(5), p. 2; retrodiction, Props. 1–2, p. 3; Thm. 1, Prop. 3, bidirectional machine, p. 4; Props. 6–7, p. 5; irreversibility and crypticity, Eqs. (15)–(18), Prop. 8, Thm. 2, p. 6; examples, pp. 10–14 |
| **RC.** Rupe and Crutchfield [@rupe2018local] | [arXiv:1801.00515v1](https://arxiv.org/abs/1801.00515v1) | §I, p. 2; §II.A–C, Eqs. (1)–(4), pp. 4–6; §III.A.3, Eqs. (10)–(11), pp. 10–11; §III.B, p. 11; §V, p. 22; §VI, pp. 22–23 |

**Optional companion not used.** *Time's Barbed Arrow* was allowed only to settle an ambiguity about crypticity or irreversibility. EMC defines both explicitly, and the one tension about crypticity is settled by its own Theorem 2. The companion's file was downloaded, but nothing beyond its title page and abstract was read and nothing here rests on it.

**Scope.** No general literature survey was made. Three named papers were read at the passages above; the PR review also checked SC Appendix G.4 in the author manuscript marked arXiv v2, hosted at [Caltech](https://www.its.caltech.edu/~theory/compmech.pdf). The additional references in that appendix were not audited. Nothing here says whether a question is open in the literature.

### What each construction establishes

Everything in this table is a statement of the source. The classification *established result* applies to the theorems under the source's own hypotheses. No reproduction is claimed.

| Construction | Statement and locator | Conditions |
| --- | --- | --- |
| Causal states | Two pasts are equivalent when they give the same conditional distribution of futures; the classes are the causal states (SC Def. 5, p. 9) | A stationary process with discrete time and a countable alphabet (SC §III.A, p. 6) |
| Transitions | The current state and the next symbol fix the next state (SC Lemma 5, p. 11). The next symbol itself has only a probability (SC Def. 8, p. 11) | As above |
| Sufficiency | Causal states predict as well as the whole past (SC Thm. 1 and Cor. 1, p. 13) | As above; the exact law is known |
| Minimality and uniqueness | Any equally predictive partition refines the causal states, except on a set of probability zero (SC Lemma 7, p. 14). Causal states have the least statistical complexity and are unique up to such sets (SC Thms. 2–3, p. 15) | Prediction of futures of all lengths; entropies must be finite where they are compared |
| Reconstruction | Any procedure that produces the states and transitions from the process law or an approximation of it (SC Def. 10, p. 12) | Reconstructs the predictive model, not the realized past |
| Non-stochastic correspondence (context, not an imported theorem) | SC Appendix G.4, p. 23, explicitly relates probability-stripped epsilon-machines to formal-language automata and notes established analogues of minimality and uniqueness for finite-state regular languages, including Nerode equivalence | The formal-language analogy alone supplies neither a particular RCDS language nor a verified correspondence preserving observations, allowed continuations and rule updates |
| Forward and reverse states | Retrodictive states group futures that give the same conditional distribution of pasts (EMC p. 3) | A stationary process |
| Excess entropy $\mathbf E$ | Mutual information between past and future (SC Def. 13, p. 16), equal to that between forward and reverse states (EMC Thm. 1, p. 4) | As above |
| Statistical complexity $C_\mu$ | Entropy of the causal states (SC Defs. 4 and 12, pp. 8 and 15). $\mathbf E\le C_\mu$ (SC Thm. 5, p. 16) | As above |
| Crypticity $\chi$ | $H[S^+\vert S^-]+H[S^-\vert S^+]$ (EMC Eq. (16), p. 6). The bidirectional complexity is $\mathbf E+\chi$ (EMC Thm. 2, p. 6) | As above |
| Causal irreversibility $\Xi$ | $C_\mu^+-C_\mu^-$ (EMC Eq. (15), p. 6). A nonzero value implies that the process is not microscopically reversible (Prop. 8). The converse fails: a period-three process has $\Xi=0$ and is not microscopically reversible (p. 6) | As above |
| Local causal states | Two past lightcones are equivalent when they give the same distribution over future lightcones (RC Eq. (3), p. 5) | A regular lattice, a time index and a finite propagation speed $c$ (RC pp. 4–5) |
| Domains and coherent structures | A domain is a region whose field of local states has time and space shift symmetries (RC pp. 10–11). A coherent structure is a localized, persistent region outside the domains (RC p. 11) | The examples are cellular automata with a fixed rule |

**The word “causal”.** SC says that causality enters “only in an extremely weak sense”, as a probabilistic form of regular succession (§II.E, p. 5). RC says that local causal states “do not detect direct causal relationships” (p. 5). Neither is the supplied order of RCDS-013 or a physical causal structure.

### Input and derived ledger

*Given* is put in from outside. *Inferred* is obtained from what is given. *Assumed* is a condition of the theory.

| Item | SC, causal states | EMC, forward and reverse | RC, local states |
| --- | --- | --- | --- |
| State space or field | Given: bi-infinite sequences over an alphabet | As SC | Given: symbols on a lattice over time |
| Time or index order | Given: the integers | Given. Both scan directions use the same index | Given: time and lattice coordinates |
| Probability law and conditionals | Given: the exact law. Estimation is left to later work (p. 18) | Given | Given in the theory; estimated from fields in practice (pp. 6, 10) |
| Initial state or distribution | Assumed: stationarity replaces it | As SC. The stationary state distribution is computed | Given for each automaton: initial configuration and boundary condition (p. 10) |
| Propagation rule or speed | Not applicable; no spatial extent (p. 18) | Not applicable | Given: $c$, for automata the rule radius (p. 6) |
| Access | Assumed: the entire past, nothing outside the process (pp. 18–19) | The entire past or the entire future | Past lightcone; finite depths in practice (p. 6) |
| Measurement alphabet | Given, countable | Given | Given, finite |
| Evolution rule | Not given as a mechanism. Transitions between states are inferred from the law | Inferred, in both directions | Given for the automata; not used directly by the method (p. 23) |
| Selected event | Given: the realized symbol | Given | Fixed by the rule and the initial configuration in deterministic automata (p. 10) |
| Labels | Symbols given; state names arbitrary | As SC | As SC |
| Retained record or memory | Inferred: the state is the least predictive summary | Inferred; one summary for each direction | Inferred: a label at each site and time |

**Four differences to keep apart.**

1. *Equal distributions and equal possibilities.* Causal states need equal probabilities. SH1 **X** needs equal sets of finite feasible continuations. Two pasts can have the same positive-probability finite continuations with different probabilities. Individual infinite sequences can have probability zero even when their finite prefixes have positive probability.
2. *Equal readings, equal states and isomorphic structures.* A causal state is a class of equal predictions. In 011, equal views do not make two graphs isomorphic.
3. *Moving between states and changing the rule.* A move between causal states leaves all states and probabilities as they were.
4. *A model of the data and the system behind it.* SC notes that internal states can be elaborated freely while the observed process stays the same (p. 15). The causal states are the least predictive choice, not a proof of what the mechanism is.

### Source tensions

These were noticed in the arXiv versions while reading. The published versions were not checked for them. None affects a conclusion here.

| Place | Tension | Reading used |
| --- | --- | --- |
| RC Eq. (1), p. 4 | The past lightcone is given by $t'\le t$ and a distance of at most $c(t'-t)$, which is negative before $t$ | $c(t-t')$, as in Fig. 1 and by symmetry with Eq. (2) |
| EMC p. 12, Golden Mean Process | The text gives $\chi=H(p)/(2-p)$, about $0.667$ bits at $p=1/2$, and later $\chi\approx1.3334$ | The second. By Theorem 2, $1.5850-0.2516=1.3334$. The formula gives $\chi^+$, half of it |
| EMC pp. 11–12, Golden Mean Process | The text says that state $A$ follows a $0$ and $B$ follows a $1$. The transition matrices and Fig. 4 give the reverse | The matrices and the figure, which also exclude two adjacent zeros |

## L2: three-axis comparison

### Matrix

| Row | Horizon: what is accessible | Transformation: what changes | Recovery: what is kept or inferable |
| --- | --- | --- | --- |
| **SC, causal states** | The whole past. No limited observer | The current state. Not the set of states or the law | The conditional distribution of the future. Pasts in one class are not told apart |
| **SC, transitions** | The current state and the next symbol | State to state. The symbol is drawn, not explained | The next state exactly. Earlier states not in general |
| **EMC, forward and reverse states** | The past, or the future, from one cut | As SC, in either scan direction | A distribution of pasts given the future. Not one past |
| **EMC, $\mathbf E$, $C_\mu$, $\chi$, $\Xi$** | Not a region. Quantities for a whole process | None | Amounts of information in bits. Not events |
| **RC, local causal states** | A past lightcone with supplied $c$ | The label from site to site. Not the rule | The distribution over the future lightcone |
| **RC, domains and structures** | The field of local states | Regions appear, move and interact under a fixed rule | Where a pattern deviates from its background. Not its origin |
| **006 [P1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L132-L152)** | The joint output of chosen linear maps. No place and no physical horizon ([limits](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L216-L222)) | None. Expansion **X**: one supplied linear map | The input, up to the common kernel |
| **011 [cycle pair](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L204-L211)** | The walk view from a root. Rings of four and five look alike | None ([no transition](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L541-L556)) | Some properties, not the size or the whole graph |
| **012 [K1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L75-L79)** | **Not applicable:** no reading is declared | None. A successor is selected in a fixed system | Not applicable to a past. The baseline does not fix the realized successor |
| **013 [E2, E3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L184-L185), [M3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L654-L656), [Y3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L843-L853)** | The down-set of the marks, which can grow after a step | The order itself. The rule stays fixed | From the result alone, never the original or whether it changed |
| **013 expansion [SH3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L822-L831)** **X** | The current order | The order. The rule also reads its last token | One order allows different next steps, because a token was stored |
| **RCDS-020 [witness](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-020-overlap-check.md?plain=1#L80-L96)** **X** | The direct links of one vertex | One edge moves | The unchanged reading hides a change in later options |

### Axis 1: observational horizons

- **What is accessible is supplied.** SC and EMC take the whole past or future. RC builds cones from coordinates and a speed that are put in before any state is found. Local causal states therefore use a causal region. They do not derive one.
- **Distinct structures can look alike.** Different internal state models can produce one observed process (SC p. 15). In 011 different graphs can produce one view. The two facts have the same form, but one concerns models of a probability law and the other finite graphs.
- **Objective does not mean observer-free.** RC calls local causal states objective because lightcones are preserved under Euclidean isometries (p. 23). That is independence of a coordinate frame.
- **Four things not to confuse.** The cones of RC, event or particle horizons, the graph views of 011 and the kernels of 006 are different objects. None of the papers discusses event or particle horizons at the passages used. Looking alike locally does not show that a world has no boundary.

### Axis 2: structural transformation

- **What evolves is the state.** In SC and EMC the process law is fixed and stationary. In RC the automaton rule is fixed. Coherent structures are regions of a field, not changes of its lattice or rule.
- **What is allowed next, and what happens.** The causal state fixes the probabilities of the next symbol. The symbol that occurs is supplied, as the successor is in 012 and the token in 013.
- **Reconstruction is not transformation.** Building the states from data yields a description. None of the papers claims that observing changes the process.
- **RCDS differs in one respect.** In 013 the structure is itself updated, and with it the set of admissible tokens. No counterpart was found at the passages used. Treating each whole order as a “state” would be a new encoding, and it would also need a probability law that 013 does not have.
- **The dynamics are partly visible to RC.** For automata the local rule is “directly embedded” in the local causal states (p. 22). This concerns a rule already in the data. The paper adds that the only known way to obtain the classes from the global rule is simulation and reconstruction (p. 22).

### Axis 3: recoverable information

| Target | In the papers | In the RCDS records |
| --- | --- | --- |
| The previous state | Not in general. In EMC's Golden Mean Process state $A$ can be reached from $A$ or from $B$ (matrices, p. 11) | 013: not from the result alone (M3) |
| The last event | It is part of the past, so it is known by assumption; a causal state need not keep it | 013: from the result, a set of possible tokens. With change known, exact in special cases (M3) |
| The order of events | Supplied by the index | 013: lost in general between the same endpoints ([E7](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L189)) |
| An equivalence class | **Yes.** This is what a causal state is | 006, 011 and 013: the class of inputs with equal readings |
| A distribution of histories | **Yes**, given the law (EMC p. 3) | Not defined, because there is no probability |
| An amount of information | **Yes** ($\mathbf E$, $C_\mu$, $\chi$) | Not defined |
| A statistic that is enough for prediction | **Yes**, and the least one (SC p. 15) | 012 has a least sufficient datum for one target ([criterion (L), 2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L303-L307)) |

**Crypticity is not lost history.** EMC describes $\chi$ as state information not present in the observed sequence (p. 6). It compares two sets of states. It is not a share of events that were forgotten.

- *Zero crypticity does not recover the past.* In EMC's Even Process $\chi=0$, and the forward and reverse states fix each other. One forward state contains every past that ends with an even number of ones (p. 11). Knowing the state does not say which past occurred.
- *What zero does mean.* A conditional entropy is zero exactly when one variable is a function of the other, up to probability zero (SC Eq. (A12), p. 20, with its note). So $\chi=0$ says that each kind of state is recoverable from the other. That is a statement about states.
- *Positive crypticity does not say which event is hidden.* In the Golden Mean and Random Insertion examples the reverse state leaves the forward state open (pp. 11–14). A number of bits names no event.
- *Irreversibility is not erasure.* $\Xi$ compares the memory needed in two scan directions. It does not say that a step destroyed something, as the collisions of 013 do.

### Connections and their category

Categories follow #513. *Exact* is limited to the stated scope. Every row stays provisional; existing review dependencies are indicated where applicable. Rows marked None are outside the named review scopes and are not independently validated. In every row, items of the papers are established results or definitions of their authors, the RCDS items keep the class given in their own records, and the correspondence is *interpretation*.

| Row | Proposed connection | Category | Why, and what is assumed | Evidence | Review |
| --- | --- | --- | --- | --- | --- |
| CM1 | Causal states use the test “equal data force equal values” | **Exact within declared scope: form only** | Data: a statistic of the past. Target: the distribution of futures. A statistic is sufficient when it refines that target, up to probability zero. This is the shared test again, so it is **not a bridge** | SC Def. 5 p. 9, Lemma 7 p. 14; [T1](https://github.com/cdcavell/RCDS/blob/6b06a07c1ed615e3903ae697fffb1435168dc764/docs/rcds-observation-and-transformation-synthesis.md?plain=1#L970-L989), [013 D7](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L51) | #89 A, #276 B, #312 B; D7 in #315 D only as implemented |
| CM2 | SH1 is the causal-state condition | **Partial** | SH1 asks whether the current order separates pasts with different sets of allowed continuations. SC uses distributions over futures and a stationary law. Equal distributions imply equal positive-probability finite-word supports under that law; the converse need not hold | SC Def. 5 p. 9; [SH1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L797-L807) **X** | None |
| CM3 | Causal states give the least item that a history-dependent rule must store | **Partial** | SC solves a problem of this kind: the coarsest summary that predicts everything. The rules of Phase E4 have no probabilities, are not stationary and stop after finitely many steps. SC Appendix G.4 expressly identifies the non-stochastic finite-automaton analogue. Applying it would still require a declared language, a continuation equivalence and a verified correspondence to the rule and allowed starts; no such correspondence is established here | SC Thm. 2 with Remark 3 p. 15; Appendix G.4 p. 23; [SH3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L822-L831), [open item](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L964) **X** | None |
| CM4 | The least sufficient datum of 012 is a minimal sufficient statistic | **Partial** | Both are fixed by every sufficient datum. 012 has a yes-or-no target, no probability and one supplied successor. Its datum is the answer itself, relative to the baseline | SC Lemma 7 and Thm. 2 pp. 14–15; [criterion (L), 2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L303-L307) | #312 C |
| CM5 | State and event fix the next state | **Partial** | True in SC for causal states and symbols, and in 013 for orders and tokens. The first is a lemma about a law, the second is how the update is defined. In 012 the label does not fix the successor | SC Lemma 5 p. 11; [013 D4](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L38-L42); [012 K1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L79) | #315 D as implemented; #312 B |
| CM6 | What may happen does not say what does | **Partial** | SC gives probabilities, 012 and 013 give sets. In each the actual outcome is supplied. 012 already notes that a probability law would not fix the outcome when both target values have positive probability | SC Def. 8 p. 11; [012 note](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-012-preliminary-definitions.md?plain=1#L89); [013 D6](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L49) | #312 B; #315 D as implemented |
| CM7 | Lightcones are the horizons of 013 | **Partial** | Both are regions attached to a point. A cone is fixed by coordinates and $c$. A down-set is read from the order and can change when the order does | RC Eqs. (1)–(2) pp. 4–5; [D11](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L794-L803), [Y2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L834-L841) | #315: D11 and Y2 not named |
| CM8 | Looking further refines what can be told apart | **Partial** | SC: longer futures refine the partition, and agreement up to one length is not enough. 011: greater depth refines the view, and no fixed depth settles acyclicity for all graphs. The objects and the proofs are unrelated | SC p. 9 and Thm. 2 Remark 2 p. 15; [011](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-011-preliminary-definitions.md?plain=1#L393-L400) | #276 B, C |
| CM9 | One present, several pasts | **Partial** | A causal state merges pasts because they predict alike. In 013 different starts and tokens give the same order. 013 lists what is compatible and gives no weights | SC Def. 5 p. 9, EMC p. 3; [E2, E3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L184-L185), [M1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L642-L644) | #315: E2, E3 and M1 not named |
| CM10 | Crypticity measures the recovery studied in 013 | **Incompatible** | Crypticity needs a stationary law and two families of states. 013 has neither. An amount in bits is not a recovered token | EMC Eq. (16) p. 6; [M3](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L654-L656), [Y5](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L862-L871) | #315 C for Y5; M3 not named |
| CM11 | The common kernel of 006 describes predictive equivalence | **Incompatible** as recorded | Pasts are not vectors and the map from pasts to distributions is not a linear map between the spaces of 006. EMC does apply matrices to distributions over states (pp. 7–8). Linking that to 006 would need a declared space and family, which no record gives | SC Def. 5 p. 9, EMC Eqs. (21)–(23) p. 7; [P1](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/investigations/RCDS-006.md?plain=1#L132-L152) | #89 A |
| CM12 | Moving between causal states is a change of structure | **Incompatible** | The states and the law stay fixed. In 013 the order changes | SC Defs. 8–9 p. 11; [V2](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L502-L513) | #315 B |
| CM13 | Coherent structures are transforming structures in the RCDS sense | **Incompatible** | They are regions of a field under a fixed rule, found by a filter. 013 updates the supplied relation | RC p. 11; [013 D4](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-preliminary-definitions.md?plain=1#L38-L42) | #315 D as implemented |
| CM14 | A local reading settles which local changes may come next | **Unresolved** | For distributions, RC answers it for a whole past lightcone, given its assumptions. For allowed steps seen from a mark, 013 and 020 differ in object and access. No mapping between them is supplied | RC Eq. (3) p. 5; [T13](https://github.com/cdcavell/RCDS/blob/6b06a07c1ed615e3903ae697fffb1435168dc764/docs/rcds-observation-and-transformation-synthesis.md?plain=1#L988); [020](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-020-overlap-check.md?plain=1#L80-L96) **X** | None for the combination |

**Why no row is a formal bridge.** A bridge would need a map between a process and an RCDS model that keeps the readings and carries a theorem across. Neither side supplies one. Most transfers would need at least a probability law on an RCDS model, and usually stationarity as well. Adding these would build a new model, which #513 excludes.

## L3: conclusion

### Answer to the question

**In precise terms.** Let a stationary process with a known law be given. Its causal states are then the coarsest partition of pasts, up to probability zero, that keeps the conditional distribution of all futures. They evolve by transitions in which the current state and the next symbol fix the next state. The mutual information between past and future is at most the entropy of these states. Under added lattice, time and finite-speed assumptions, the same construction works with lightcones. None of this derives the law, the index order, the observation or the realized symbol, and none guarantees exact recovery of individual histories in general.

| Part of the question | Unified by the papers | Conditional | Unsupported | Supplied, not derived |
| --- | --- | --- | --- | --- |
| Determine observational horizons | Prediction from local regions uses the same construction as prediction from the whole past (RC) | On lattice, time and $c$ | That internal relations fix who sees what | The cones, the cut between past and future, the alphabet |
| Govern transformations | States and transitions in one minimal model (SC) | On stationarity and the exact law | A change of the rule or the topology | The law, and the realized symbol |
| Preserve evidence of history | The least memory for prediction, in both directions, with its cost in bits (SC, EMC) | On stationarity and finite entropies | Recovery of the events, or of their order from unordered data | The order of the index |

**In plain words.** Imagine listening to a long tune that follows steady habits. These papers show how to keep the shortest possible notes that still let you guess what comes next as well as anyone could. That is a real and proved achievement. But the notes are not a recording: many different tunes lead to the same notes. The habits of the tune, the order of the notes and the fact that you can hear it were all given at the start. A second paper asks how well you could guess backwards, and finds that guessing backwards can need longer notes than guessing forwards. A third does the same for a moving picture, where each point looks only at the part of the picture that could have reached it in time.

So the papers join prediction, memory and change of state. They do not show that a structure makes its own window, rewrites its own rules or keeps its own diary.

### Synthesis questions and gaps

| Item of the [gap register](https://github.com/cdcavell/RCDS/blob/6b06a07c1ed615e3903ae697fffb1435168dc764/docs/rcds-observation-and-transformation-synthesis.md?plain=1#L1038-L1072) | Do these papers answer it? |
| --- | --- |
| Shared test, T1 | It is an instance of a known pattern. Sufficient statistics are the version for probabilities. SC cites textbooks for that notion; they were not opened |
| G3, a sequence of readings from one mark | No. SC assumes the whole past of the process, not repeated partial views of a changing order |
| G4 to G7 | No. They concern particular orders, rules, linear examples and a graph formula |
| G9, a reading for 012 | No. None is declared, and the papers do not supply one |
| G1, G8, G10 | Already closed by the synthesis; nothing changes |
| G2, T13 | Only as in CM14 |
| [Open item of Phase E4](https://github.com/cdcavell/RCDS/blob/7a25655db3513ac49aabce4323bdefd9017d2b5e/docs/rcds-013-expansion-preliminary-definitions.md?plain=1#L964) **X**, the least stored item | A close relative is answered for stationary processes (CM3). SC Appendix G.4, p. 23, also identifies the formal-language analogue (Nerode equivalence). Phase E4 already names the Myhill–Nerode theorem as an unopened lead; its original theorem references and applicability to the declared rule have not been audited |

**Does a distinct question survive?** None is proposed. The nearest is the least stored item of CM3. It belongs to an expansion closed at C0. SC explicitly identifies an existing non-stochastic analogue; the underlying automata literature and its applicability to Phase E4 remain unaudited. A difference in wording between RCDS and these papers is not evidence of novelty.

### Reviews that would change this comparison

| Review | If it finds an error in | Rows to recheck |
| --- | --- | --- |
| #89 | D1–D5 or P1 | CM1, CM11 |
| #276 | The model, the cycle pair or the finite-depth argument | CM1, CM8, axis 1 |
| #312 | The pilot, K1 or criterion (L) | CM1, CM4, CM5, CM6 |
| #315 | D3–D7, D11, V2, M1, M3, Y2 or Y5 | CM1, CM5 to CM7, CM9, CM10, CM12, CM13 |
| None exists | SH1, SH3 and the RCDS-020 witness | CM2, CM3, CM14 |

The [recheck rule of the synthesis](https://github.com/cdcavell/RCDS/blob/6b06a07c1ed615e3903ae697fffb1435168dc764/docs/rcds-observation-and-transformation-synthesis.md?plain=1#L1090-L1104) applies: correct the affected rows in a dated entry and keep the old text visible. A review that confirms one statement does not confirm a comparison built on it.

### Decision packet for the maintainer

The following is the decision packet as offered before the PR-review check of SC Appendix G.4. The additional source clarification above strengthens the overlap rationale; it does not change the selected disposition or authorize work on the unselected option.

| Option | What it would mean | For | Against |
| --- | --- | --- | --- |
| **A. Close as a documented overlap with a mixed result** (**recommended by the drafting assistant**) | This record stands. #513 closes. Its rows stay provisional | All three sources were accessible and checked, and no distinct question survived | The rows rest on open reviews. “Closed” must not be read as “validated” |
| **B. Defer** | #513 stays open until named reviews report | Most cautious. CM5 to CM7, CM9, CM10, CM12 and CM13 lean on #312 or #315 | No report is scheduled. The main limits come from the papers, so a review is unlikely to remove them |
| **C. Record an unselected future lead** | List the least stored item for rules without probabilities as a lead, not a target. *Prerequisites:* a separate instruction, a check of the Myhill–Nerode literature and a reason to look past C0. *Drop it if* that literature already gives the answer, or if the item is only the set of allowed continuations renamed | It is the one place where a source touches an item left open here | It is probably standard, and it lies inside a closed expansion |

None of the options selects a target, activates or reopens anything, authorizes a release or outreach, or counts as independent review.

### Maintainer disposition: option A

**Date:** 2026-12-30. After the packet above was drafted and PR #531 was opened, the maintainer, Christopher D. Cavell, was offered the three options, with option A recommended, and answered: “Option A — Close as documented overlap with a mixed result.” The answer was given in the private project thread with the drafting assistant, so there is no public comment to link. No reason was stated, and none is supplied here.

| Point | State |
| --- | --- |
| This comparison | Closed as a documented overlap with a mixed result |
| Its rows | Provisional and not independently reviewed. The [recheck rule](#reviews-that-would-change-this-comparison) applies |
| Options B and C | Offered, not selected. No future lead is recorded |
| #513 | Closes when PR #531 is merged |
| Investigations, dispositions, review gates and priority | Unchanged |

Closing records that the comparison was made. It does not validate any statement and does not count as independent review.

## Limits

- Three papers were read, at the listed passages, in their arXiv versions. The proofs were not reproduced.
- The categories in the connection table are judgments of an AI assistant about recorded text. No statement here is a theorem about RCDS.
- “Not found” refers to the passages used, not to the literature.
- Nothing here concerns physical time, physical horizons, consciousness or the origin of laws.
- Presentation in the README, research status, preprint, laboratory or project home page is not part of this change. The site builder renders every file in `docs/`, so this page will have a web address after a merge, with no link from those places. Links can come from the changelog.

## Acceptance items of #513

| Item | Answer |
| --- | --- |
| Three primary sources checked at exact passages; optional source justified if used | [Sources checked](#sources-checked). Optional source not used |
| Earlier SH1 comparison and other audits recognized | [Overlap screen](#overlap-screen), CM2, CM3 |
| Every substantive row traceable, with conditions, class, review and limits | [Connections](#connections-and-their-category), [ledger](#input-and-derived-ledger) |
| Three axes answered separately; no forbidden inference | [Axis 1](#axis-1-observational-horizons), [axis 2](#axis-2-structural-transformation), [axis 3](#axis-3-recoverable-information) |
| No change to records, dispositions, reviews, register, priority, site pages, preprint, laboratory or engine | Only this file, the bibliography and the changelog change |
| No new obligation, code, experiment, theorem or novelty claim | None made |
| Maintainer selects a disposition before closing | [Option A](#maintainer-disposition-option-a), 2026-12-30 |

## Revision and attribution

- 2026-12-30: First version, for #513, at the maintainer's instruction. Prepared with AI assistance (Anthropic Claude, Claude Code), including the reading of the sources. The text of #513 was drafted with OpenAI ChatGPT. This is not independent human review.

- 2026-12-30: Recorded the maintainer's choice of option A. Prepared with AI assistance (Anthropic Claude, Claude Code). The decision is the maintainer's; it is not independent review.

- 2026-12-30: PR #531 review clarification with OpenAI ChatGPT at the maintainer's request. Checked SC Appendix G.4 (preprint p. 23, author manuscript marked arXiv v2), which directly identifies the previously omitted non-stochastic automaton analogy. The previous draft stated that no checked source supplied a version for sets of possibilities; the revised text distinguishes this source-level analogy from an unestablished transfer to RCDS. Also clarified finite-word support, the scope of history recovery and review dependencies. Option A, all classifications, investigation dispositions and existing review gates remain unchanged. This is AI-assisted documentary checking, not independent human review or a new proof.
