# RCDS-001: Preliminary causality terminology (planning only)

> **Historical status (2026-12-17):** RCDS-001 was activated for one bounded reproduction under [issue #120](https://github.com/cdcavell/RCDS/issues/120), now closed as completed. RCDS-001 remains **Active** and open for [independent review (issue #122)](https://github.com/cdcavell/RCDS/issues/122); the [authoritative investigation record](investigations/RCDS-001.md) governs it. This document is retained as planning and source-audit provenance; its planned-status statements are superseded by the [maintainer disposition](#maintainer-disposition-2026-12-17).
>
> **Deferred planning draft for [issue #56](https://github.com/cdcavell/RCDS/issues/56); not an active investigation record.** RCDS-001 remains **Planned** in [RESEARCH_STATUS.md](../RESEARCH_STATUS.md). Issue #118 authorizes the bounded RCDS-001 source audit below; issue #119 is a separate scope-selection and activation gate. This draft does not open or expand RCDS-001 under the [scope rule in AGENTS.md](../AGENTS.md#scope), authorize a reproduction, or establish any finding.

## Bounded question

What vocabulary and type distinctions are required before asking whether a selected categorical notion of causality has any relationship to recursion, without confusing that notion with temporal order or spacetime causality?

The question does not assume that such a relationship exists, is unique, or is relevant to RCDS. A negative or inconclusive answer would be acceptable in a future investigation. No answer is attempted here.

## Proposed glossary

Status labels in this draft describe planning choices, not the claim classifications in the [research methodology](research-methodology.md#claim-classification):

- **local candidate**: a provisional convention or descriptive placeholder for this planning document. Familiar mathematical terminology is used without asserting a checked literature locator. It must be reconciled with the selected source before adoption.
- **source-dependent**: a definition must be taken from or explicitly compared with checked literature; no operative definition is selected here.
- **deferred**: no operative definition is proposed; the term is retained to identify a future decision or literature-search scope.

No category of examples, causal predicate, recursion operator, physical model, or correspondence between these types is selected. Symbols used below serve only to declare candidate types; they do not specify an RCDS structure.

### Categorical vocabulary

| Term | Status | Candidate meaning or definition placeholder | Required dependencies / limits |
| --- | --- | --- | --- |
| Category | local candidate | An abstract collection of objects and morphisms with specified sources, targets, identity morphisms and associative composition satisfying identity laws. | Choose the actual category, size conventions, equality and admissible morphisms later. No temporal or physical structure is implicit. |
| Object | local candidate | An element of the object collection of a declared category. | The category must be named. An object need not be a physical object, event, state or observer. |
| Morphism | local candidate | An arrow $f:A\to B$ in a declared category, with source $A$ and target $B$. | Specify the admissible arrows and their equality. The arrow direction is typing, not an assertion of causal influence. |
| Composition | local candidate | For $f:A\to B$ and $g:B\to C$, composition is the declared categorical operation giving $g\circ f:A\to C$, subject to associativity. | Matching types and the category's composition operation. Composition need not describe a process executed in physical time. |
| Identity | local candidate | For each object $A$, a designated arrow $\mathrm{id}_A:A\to A$ with the left and right identity laws for composable arrows. | The chosen category. Identity is not a claim about physical persistence or self-causation. |
| Causal morphism | source-dependent | Reserved for the exact definition used by the selected source, if present. | Locate the ambient category, hypotheses and what qualifies an arrow as causal. Do not assume every arrow qualifies. |
| Causal category | source-dependent | Reserved for a source-specific categorical structure, if the source uses this term or a justified equivalent. | Locate the additional data, axioms and admissible maps. Do not presume a universal definition. |
| Causal structure | source-dependent | Reserved for the source's exact structure and carrier type. It may not coincide with a category or a binary relation. | Determine the source's terminology before identifying it with any other structure. |

For later formalization, the candidate ordinary categorical laws would be written as typing and equality conventions, not as research claims:

$$
h\circ(g\circ f)=(h\circ g)\circ f
$$

for composable arrows $f:A\to B$, $g:B\to C$, $h:C\to D$, and

$$
f\circ\mathrm{id}_A=f,\qquad \mathrm{id}_B\circ f=f.
$$

These equations state the proposed meaning of ordinary categorical composition and identity. They do not introduce a clock, a duration, a causal order or a physical process.

### Recursion and computational vocabulary

| Term | Status | Candidate meaning or definition placeholder | Required dependencies / limits |
| --- | --- | --- | --- |
| Recursion | local candidate | A descriptive label for a specification in which a value, object or behavior is described using instances of the same specification. No formal recursion principle is chosen. | Select the carrier, recursive scheme, base or boundary conditions where applicable, and semantics. Existence, uniqueness and termination are not presumed. |
| Iteration | local candidate | Repeated application of a specified operation. A possible notation is $x_{n+1}=F(x_n)$ for an endofunction on a declared set and an initial element $x_0$. | Choose the operation, index set and initial data. An iteration index is not physical time; convergence is not assumed. |
| Feedback | local candidate | A descriptive label for a connection that returns an output or derived quantity to an input in a specified system or formalism. | Specify input/output types, connection rule and semantics. Do not assume trace, fixed point, delay, recursion, or a physical causal loop. |
| Acyclicity | deferred | Literature-search term only. | Locate which graph, relation or other structure is in scope and what cycle convention is used. |
| Guardedness | deferred | Literature-search term only. | Locate the exact recursive formalism, guard condition and its hypotheses. |
| Productivity | deferred | Literature-search term only. | Locate the computation or semantic model and the criterion used by the source. |
| Operational interpretation | deferred | No execution semantics is selected. | If later needed, specify configurations, transitions, evaluation rules, observable behavior and correspondence to the formal categorical objects. Physical realization would require additional modeling. |

Recursion, iteration and feedback are separate planning labels. No equivalence, implication or reduction among them is assumed. If a checked source connects them, record the exact scope and hypotheses before using that connection.

### Relations and orders

A binary relation on a declared set $S$ may be written $R\subseteq S\times S$ as a local notation choice. Calling a relation an order requires specifying its properties and convention, including whether the order is strict or non-strict, whether it is partial or total, and which elements it compares. No such relation is adopted for RCDS-001 in this draft.

| Term | Status | Candidate meaning or definition placeholder | Required dependencies / limits |
| --- | --- | --- | --- |
| Dependency order | local candidate | A proposed label for an order on declared items representing a specified dependency convention, if that convention warrants an order. | Define items, direction of dependency and whether a direct relation or closure is meant. Check order properties later; dependency may instead be modeled by a relation that is not an order. |
| Temporal order | local candidate | A proposed label for an ordering of declared occurrences or indices according to a stated earlier/later convention. | Specify occurrences, ordering convention and meaning of temporal comparison. Duration, clock structure and physical time are additional choices, not consequences of the label. |
| Causal order | source-dependent | Reserved for a relation with an explicitly sourced causal meaning and specified order properties, where the chosen setting permits such an order. | Choose carrier, causal criterion, direction and order convention. No dependency or temporal relation is automatically a causal order. |
| Spacetime causal relation | source-dependent | Reserved for a relation between events in a specified spacetime framework, with its exact causal criterion taken from checked literature. | Specify spacetime structure, orientation where required, admissible curves or alternative causal data, and whether the relation is strict, reflexive or otherwise. No particular physical model is selected. |

## Type-separation checklist and prohibited inferences

Use this checklist in any future scope review. A proposed connection must name its domain, codomain or carrier, the additional structure, and the rule relating them. A shared word or notation is not such a rule.

| Distinction | Prohibited inference | What a later investigation would need before comparing them |
| --- | --- | --- |
| Categorical composition / physical time | Composing arrows means physical time has passed. | A specified temporal or physical model and a justified mapping from composition to its dynamics. |
| Arrow direction / causal influence or time | An arrow from $A$ to $B$ means $A$ physically causes $B$, or that $A$ occurs before $B$. | A selected causal criterion or a specified temporal order, its hypotheses and an interpretation of the objects and arrows. |
| Dependency / causation | An input dependency or dependency relation establishes causation. | A separate causal model and justified relationship to the dependency convention. |
| Recursion / cyclic causation | A recursive specification or feedback connection demonstrates a physical causal loop. | A formal recursion or feedback semantics and independently specified physical causal structure; neither is supplied here. |
| Iteration index / temporal order | Successive indices measure time or establish temporal emergence. | A specified correspondence to temporal occurrences, with duration or clock data if required. |
| Categorical causality / spacetime causality | A source calls morphisms causal, so the category describes spacetime. | Checked definitions on both sides and an explicit structure-preserving correspondence with stated scope. |
| Formal categorical structure / operational interpretation | An evaluation or execution reading of arrows is part of the categorical structure, or the categorical laws establish how a computation runs. | A separately specified operational semantics (see *Operational interpretation* above) and a stated correspondence to the formal objects and arrows. |
| Formal semantics / physical interpretation | A mathematical or operational model is a validated physical description. | A separate empirical model, measurable predictions and comparison with existing explanations, as required by the methodology. |
| Source reproduction / RCDS extension | Reproducing a source construction establishes a new RCDS result or confirms the motivating philosophy. | A separate extension proposal identifying changed assumptions, attribution and evaluation criteria; no extension is part of issue #56. |

Before accepting future use of the word *causal*, identify which type is meant:

- Categorical: a property of specified arrows, objects or additional categorical data under a checked definition.
- Computational: a property of dependency, input/output behavior or execution in a declared formalism; exact definition pending.
- Relational: a property of a specified relation on a declared carrier, with any order conditions explicitly named.
- Physical: a property interpreted in a specified physical model; mathematical terminology alone does not supply empirical validation.

These are candidate levels of description, not assertions that the selected source uses all four. If a term crosses levels, keep the definitions separate and document the correspondence rather than treating them as synonyms.

## Candidate literature preparation

The initial source is named by the research register. The following metadata is transcribed from the existing `basold2023causal` entry in [bibliography.bib](../literature/bibliography.bib); it has not been independently verified against the publication for this issue:

Henning Basold and Tanjona Ralaivaosaona (2023), *Composition and Recursion for Causal Structures*, 10th Conference on Algebra and Coalgebra in Computer Science (CALCO 2023), Leibniz International Proceedings in Informatics, volume 270, pages 18:1–18:17, Schloss Dagstuhl – Leibniz-Zentrum für Informatik. DOI: [10.4230/LIPIcs.CALCO.2023.18](https://doi.org/10.4230/LIPIcs.CALCO.2023.18).

This is a reading target, not a citation in support of any proposed definition. The original issue #56 draft did not check the paper. In the original preliminary section, no theorem, construction, exact definition locator or literature conclusion was attributed to it. The existing bibliography entry is unchanged. The later [issue #118 primary-source audit](#issue-118-primary-source-audit-2026-12-17) records the edition, located definitions and candidate constructions; its twelve evidence-table locators were subsequently verified by the maintainer on 2026-12-17; see the attestation below.

### Items to locate later

- The source's ambient category or other formal setting, object and arrow types, equality, composition and identity conventions.
- The exact meaning of *causal structure* and *causal morphism*, if present, including any extra axioms or restrictions.
- The source's use of *composition* and *recursion*, including which constructions, operators or principles are actually defined.
- Whether *iteration*, *feedback*, *acyclicity*, *guardedness* or *productivity* appears, and the exact meaning and hypotheses if used. Absence is an acceptable outcome.
- The inputs, outputs, assumptions, required prior results and exact locator of a single candidate construction; distinguish definitions from results and examples.
- Any explicit scope limitations or operational interpretations stated by the authors, without importing physical meaning into the formalism.

Nearby future search scopes: introductory category theory definitions; categorical and coalgebraic notions of causality; recursion and iteration semantics; feedback and traced structures; guarded recursion and productivity; dependency relations; causal orders and spacetime causal relations. These are search topics, not checked references or claims of relevance. Broader searches remain deferred; issue #118 authorizes only the bounded source audit below.

## Proposed reproduction boundary

Reserve the label **R1 — one source-defined construction relating composition and recursion, if available** for a future selection. This is a descriptive planning label, not the name of a construction confirmed to occur in the paper, and not a proof obligation.

Selection rule: after activation is authorized and the source is checked, select exactly one explicitly identified construction with a complete, bounded specification of its inputs, output, ambient setting and assumptions. Prefer one directly relevant to composition and recursion under the source's own meaning of causality. If no suitable construction is located, report that limitation and seek maintainer approval for a revised scope; do not invent a replacement or force a fit.

Proposed acceptance checklist for the later reproduction (not executed here):

- Record the checked publication version, exact construction locator and any necessary supporting definition or result locators.
- State the source's hypotheses, types, equality and notation, with any deviations explicitly identified.
- Specify the bounded input/output description and what would count as a faithful reconstruction, including a negative or failed outcome.
- Check the reconstruction against the source, document unresolved steps and request independent review where feasible.
- Keep any RCDS-specific extension, computational artifact or physical interpretation outside the selected reproduction boundary unless separately authorized.

No construction is selected, reconstructed or tested here. The future investigation record will own any proof obligations, evidence and classifications.

## Unresolved choices before activation

1. Which exact source-defined notion of causality is relevant to the bounded question, if any?
2. What category, objects, morphisms, composition, identity and equality are actually needed? Are additional structures required?
3. Which definitions in this draft must be replaced or narrowed to match the checked source?
4. What meaning of recursion does the source use? Does the question require iteration or feedback at all?
5. Is a dependency or causal relation needed, and on which carrier? Which order conventions, if any, apply?
6. Is an operational interpretation necessary, or can the question remain entirely formal? What would justify any later comparison across levels?
7. Can one source construction be selected with explicit hypotheses and an independently checkable reproduction criterion? What is excluded from that selection?
8. Does the then-current RCDS-005 outcome affect the scope? No mathematical dependency on its definitions, results, order choices or computational observations is assumed in this draft.
9. Would a negative answer, failed reconstruction or lack of relevant source terminology require revising or abandoning the proposed scope?

## Issue #118 primary-source audit (2026-12-17)

This section records the primary-source audit under [issue #118](https://github.com/cdcavell/RCDS/issues/118). It is a **preparation record**: it locates the source's own definitions and candidate constructions and proposes a shortlist for the maintainer. It does not prove anything, assign a claim class, select a construction, activate RCDS-001 or create an investigation record. RCDS-001 remains **Planned**. The glossary, tables and checklists above are left as written; where this section refines them, it says so. Construction selection and activation belong to [issue #119](https://github.com/cdcavell/RCDS/issues/119).

### How the source was read, and what is unchecked

**When first written, every locator and paraphrase in this section was unchecked by a human** (for the later source-link confirmation, see *Maintainer source-link verification* below). The published PDF on DROPS could not be opened directly from the working environment (the host was refused by its network policy). It was read only through an automated web-fetch tool that converts the PDF to text and answers questions about it through a separate language model. That tool did not return verbatim text; it returned paraphrases and locators taken from the running heads of the extracted text, and it flagged some displayed formulas (the metric preceding Definition 7 and the second component of a $k$-feedback morphism in Definition 13) as garbled in extraction. At that stage the locators were **located, not verified**. At the time of the initial reading, each evidence-table entry was marked unchecked by a human. See the later, separately recorded maintainer locator attestation below. Nothing is quoted; all statements are paraphrased.

**PR #123 follow-up (2026-12-17, OpenAI ChatGPT).** A second AI-assisted check compared the audit with the [publisher's landing page](https://drops.dagstuhl.de/entities/document/10.4230/LIPIcs.CALCO.2023.18) and the [published 17-page PDF](https://drops.dagstuhl.de/storage/00lipics/lipics-vol270-calco2023/LIPIcs.CALCO.2023.18/LIPIcs.CALCO.2023.18.pdf), accessed through its extracted page text rather than an AI summary of the paper. This confirmed the publication metadata and allowed corrections to several locators and hypotheses below. It did not provide an inspectable rendered-page image; formula transcription, the authors' copy and independent human verification remain outstanding. The evidence-table labels therefore remain provisional; the follow-up is not a proof or maintainer sign-off.

**Maintainer source-link verification (2026-12-17).** The maintainer (Christopher D. Cavell) posted a list headed “Verified source links” on [PR #123](https://github.com/cdcavell/RCDS/pull/123#issuecomment-7811455562), identifying the published PDF as the edition used for every locator, its metadata page and DOI, the authors' copy, subsequent work and a rejected source. That comment verifies the source links; it does not explicitly attest that each numbered item and page in the evidence table was personally checked. At that point the locators, paraphrases and flagged formula transcriptions remained pending explicit human confirmation. No independent external review is implied.

**Maintainer locator verification (2026-12-17).** Christopher D. Cavell separately confirmed that he personally checked all 12 evidence-table page and item locators against the published PDF, and supplied screenshots of the rendered pages 18:3–18:15. The [attestation on PR #124](https://github.com/cdcavell/RCDS/pull/124#issuecomment-7812039916) records his explicit confirmation. The evidence-table status is now *locator verified by the maintainer*, limited to page and item placement. It does not attest the paraphrases, formula transcription, mathematical hypotheses, or proofs; no independent external mathematical review is claimed. All outstanding mathematical source-check questions remain open.

### Publication metadata and edition

| Item | Value | How obtained |
| --- | --- | --- |
| Authors | Henning Basold and Tanjona Ralaivaosaona (LIACS, Leiden University) | DROPS landing page and PDF front matter (automated) |
| Title | *Composition and Recursion for Causal Structures* | Same |
| Venue | 10th Conference on Algebra and Coalgebra in Computer Science (CALCO 2023), LIPIcs volume 270, Article 18, pages 18:1–18:17; volume editors Paolo Baldan and Valeria de Paiva | Same |
| Publication date | 2023-09-02 | DROPS landing page (automated) |
| DOI / URN | [10.4230/LIPIcs.CALCO.2023.18](https://doi.org/10.4230/LIPIcs.CALCO.2023.18) / `urn:nbn:de:0030-drops-188157` | Same |
| Licence | CC BY 4.0 | Same |
| Keywords listed | Causal morphisms; final coalgebras; final chains; metric maps; guarded recursion; traced symmetric monoidal category | Same |
| Related versions, errata | None listed on the landing page | Same |
| Repository bibliography | The existing `basold2023causal` entry agrees on authors, title, booktitle, series, volume, pages, year, publisher and DOI; it omits the editors. Left unchanged. | Compared by hand with the rows above |

**A second version exists and differs.** The first author's web page hosts an [authors' copy](https://liacs.leidenuniv.nl/~basoldh/research/causal-traced-monoidal-calco23.pdf) with pages 18:1–18:21 and an appendix *A Complete Proof of Theorem 16* (pp. 18:17–18:21), which the published 17-page version does not contain. The automated reading reported that numbered items up to Theorem 16 match, but that the later numbering differs (for example a Corollary 17 and Theorem 19 in the authors' copy where the published version has Remark 17, Corollary 18 and Theorem 20). This was not checked. **All locators below are for the published LIPIcs version**; the authors' copy is not cited for any locator.

### What the source works with

Paraphrased from the automated readings; the source links and twelve evidence-table page and item locators were verified by the maintainer on 2026-12-17. Paraphrases, hypotheses and formula transcription are not certified by that locator check.

- **Ambient setting (§2.2, p. 18:5).** A Cartesian closed category $\mathcal C$; a limit ordinal $\alpha$; $\mathcal C$ has the limits of $\alpha^{\mathrm{op}}$-chains (and certain further limits indexed below each stage); a strong endofunctor $F$ on $\mathcal C$ that preserves $\alpha^{\mathrm{op}}$-limits. The final coalgebra $\nu F$ is obtained from the limit of the final chain under these assumptions (end of §2.1, p. 18:4; §3, p. 18:5). No polynomial or analytic condition is assumed.
- **Chains (§2 and §2.1, pp. 18:3–18:4).** A chain is a functor $\sigma:\alpha^{\mathrm{op}}\to\mathcal C$; chains and natural transformations form a category written $\overleftarrow{\mathcal C}$. The later modality $\blacktriangleright$ takes at stage $i$ the limit of the stages below $i$, with a natural transformation $\mathrm{next}:\mathrm{Id}\to\blacktriangleright$. $L$ takes the limit of a chain and $K$ is the constant-chain functor, $K\dashv L$. The final chain $\Phi F$ is given by Lemma 2 (p. 18:4), and $\nu F=L(\Phi F)$, with limit projections $p_i:\nu F\to(\Phi F)_i$.
- **Objects, arrows, equality, identities, composition.** Those of $\mathcal C$ and of $\overleftarrow{\mathcal C}$; the source adds no separate equality. Causality is a **property of arrows** $\nu F\to\nu F$, not extra data on objects.
- **Causal morphism (Definition 3, p. 18:5).** An arrow $f:\nu F\to\nu F$ is causal when, for every object $X$, every pair of generalized elements $e_1,e_2:X\to\nu F$ and every $i<\alpha$, agreement $p_i\circ e_1=p_i\circ e_2$ implies $p_i\circ f\circ e_1=p_i\circ f\circ e_2$.
- **Three presentations of causality (§3).** (a) Definition 3; (b) chain maps $\Phi F\to\Phi F$: Theorem 4 (pp. 18:5–18:6) gives a map from chain maps to causal maps, $g\mapsto Lg$, which is an isomorphism when the counit at $\Phi F$ has a section; (c) metric maps: under the further hypotheses of §3.1 ($\mathcal C$ locally small with a generator, $F$ continuous for $\omega^{\mathrm{op}}$-chains), Theorem 8 (p. 18:7) states that causal maps are exactly the non-expansive maps (Definition 7) using the projection-based metric introduced before Definition 7 on the generator's hom-set. Definition 7 defines non-expansiveness, not that metric.
- **Composition (§4).** Section 4 fixes a chain $\sigma$ and builds the PROP $H_\sigma$ and the category $P_\sigma$ over the base $\overleftarrow{\mathcal C}$; Theorem 10 (p. 18:8) states that the general construction $P_v$ is an enriched, tensored symmetric monoidal category. Sequential composition is composition of the underlying chain arrows. In the specialization on p. 18:9, an object is $(\tau,n)$ and its underlying chain is $\tau\times\sigma^n$; the tensor combines parameter chains by product and adds the arities. This is not a claim that $P_\sigma$ itself has categorical products as its tensor.
- **Recursion (§4).** Recursion is a **trace operator built from feedback**, relative to a chosen *initial value* $i:\blacktriangleright\sigma\to\sigma$ (Definition 11, p. 18:9). A $k$-feedback morphism (Definition 13, p. 18:10) has an output component and a feedback component; its solution $s(h)$ is characterized by Equation (1) (p. 18:10), which places $\mathrm{next}$ and the initial value in front of the feedback. Theorem 16 (p. 18:11) defines $\mathrm{Tr}^k$ from that solution and states that it satisfies the trace axioms of Joyal, Street and Verity **except that dinaturality holds only for $i$-compatible morphisms**; Remark 17 (p. 18:12) notes the failure of the naturality condition without compatibility; Corollary 18 (p. 18:13) gives a trace operator on $H_\sigma$ when all relevant morphisms are $i$-compatible. Proposition 12 (p. 18:9) obtains an initial value from a pointed functor.
- **Guardedness.** The later modality and contractive morphisms of the form $g\circ(\mathrm{id}\times\mathrm{next})$, whose fixed points exist (pp. 18:3–18:4), are the guarding device. The reading reported that the uniqueness of $s(h)$ is asserted with Equation (1) by appeal to this fixed-point machinery, not proved in a separate lemma. Unchecked; this is a point the reproduction would have to settle.
- **Examples and applications.** Example 5 (p. 18:6): in sets and functions, streams over an arbitrary set $R$ via $S(X)=R\times X$ with $\alpha=\omega$; the final chain has stages $R^i$. Causality means that output index $k$ depends only on input indices through $k$. The prefix-extension construction of the inverse uses inhabited $R$; this is not a real-number assumption. Example 6 (p. 18:6): partial computations, $N(X)=X+1$. Example 9 (p. 18:8) returns to partial computations using the metric characterization. §5.1: Definition 19 and Theorem 20 (p. 18:14) concern stream operators over a commutative ring, not arbitrary sets. The section also describes a pointed stream functor and initial-value construction (pp. 18:14–18:15). §5.2 (p. 18:15): probabilistic computations, with a stated **negative observation**: the convex-sum map need not commute with the initial value supplied by the distribution monad.
- **Stated limits and future work (§6, p. 18:16).** Other Cartesian closed categories (for example $G$-sets, nominal sets, quasi-Borel spaces), monoidal closed rather than Cartesian closed settings and more general continuity properties. Causal algebras are mentioned separately as a possible extension, not the present definition.

**Meaning of *causal*.** The introduction (pp. 18:1–18:2) describes causality as the property that a system's output at a given time depends only on past and present inputs, and uses streams, linear circuits and registers as motivating examples. In the formal sections, the "time" is the stage index $i<\alpha$ of a chain. The source does not discuss physical, spacetime or relativistic causality. Under the type-separation checklist above, the source's notion is **categorical** (a property of arrows defined by projections onto a final chain) with a **computational** reading (stream index dependence); it is **not relational** in the sense of an order on a carrier, and **not physical**. The checklist's prohibitions apply unchanged: a stream index is not physical time, and a trace is not a physical causal loop.

### Terms in the glossary above

"Not observed" means the automated reading did not report the term; this is not a verified absence.

| Glossary term | Draft status | What the source uses | Locator (based on the published edition; see evidence-table status) |
| --- | --- | --- | --- |
| Causal morphism | source-dependent | Property of arrows $\nu F\to\nu F$ defined by limit projections | Definition 3, p. 18:5 |
| Causal category | source-dependent | Not observed as a defined term. The nearest structures are $H_\sigma$ and $P_\sigma$ with the relative trace. | §4; Theorem 10, p. 18:8 |
| Causal structure | source-dependent | Appears in the title; not observed as a defined term. Do not identify it with any single structure. | Title |
| Category, object, morphism, composition, identity | local candidate | Ordinary; no source-specific change | — |
| Recursion | local candidate | Trace operator from solutions of feedback equations, relative to an initial value | Definitions 11, 13; Equation (1); Theorem 16, pp. 18:9–18:11 |
| Iteration | local candidate | Not observed | — |
| Feedback | local candidate | $k$-feedback morphism | Definition 13, p. 18:10 |
| Acyclicity | deferred | Not observed | — |
| Guardedness | deferred | Later modality; contractive morphisms; keyword *guarded recursion* | §2, pp. 18:3–18:4 |
| Productivity | deferred | Not observed | — |
| Operational interpretation | deferred | Informal only: registers, linear circuits, stream circuits | Introduction; §5.1 |
| Causal order, spacetime causal relation | source-dependent | Not used | — |

### Evidence table

| Term or construction | Locator (published version) | Hypotheses | Source status | Relevance to RCDS-001 | Outstanding ambiguity |
| --- | --- | --- | --- | --- | --- |
| Assumptions | §2.2, p. 18:5 | CCC $\mathcal C$; limit ordinal $\alpha$; $\alpha^{\mathrm{op}}$-limits; strong $F$ preserving them | locator verified by the maintainer (2026-12-17) | Fixes the ambient setting for every candidate | Check limits over the stages strictly below each index, as well as the full chain limits |
| Final chain $\Phi F$, later modality | Lemma 2 and §2.1, pp. 18:3–18:4 | As above | locator verified by the maintainer (2026-12-17) | Needed by every candidate | — |
| Causal morphism | Definition 3, p. 18:5 | As above | locator verified by the maintainer (2026-12-17) | The source's definition of *causal* | — |
| Causal maps as chain maps | Theorem 4, pp. 18:5–18:6 | Isomorphism needs a section of the counit at $\Phi F$ | locator verified by the maintainer (2026-12-17) | Transfers composition of chain maps to the induced causal maps; the converse uses the theorem's section hypothesis | Check whether the section is required as a chain map or componentwise, and whether the inverse construction satisfies naturality; do not infer a natural section from split projections |
| Stream example | Example 5, p. 18:6 | $\mathbf{Set}$, $S(X)=R\times X$, $\alpha=\omega$; $R$ inhabited for the prefix-extension construction | locator verified by the maintainer (2026-12-17) | Concrete, hand-checkable instance | Choice of inhabited set for the bounded reproduction; no real-number structure required by Example 5 |
| Causal = non-expansive | Definition 7, Theorem 8, p. 18:7 | Locally small $\mathcal C$ with a generator; $F$ $\omega^{\mathrm{op}}$-continuous | locator verified by the maintainer (2026-12-17) | Third presentation of causality | Check the metric preceding Definition 7; the extracted supremum/infimum expressions appear inconsistent and must not be adopted without rendered-page verification |
| Enriched SMC $P_v$ | Theorem 10, pp. 18:8–18:9 | Closed symmetric monoidal base | locator verified by the maintainer (2026-12-17) | Setting for sequential and parallel composition | Verify types and distinction between underlying chain products and the tensor of the paired objects |
| Initial value; from pointed functor | Definition 11, Proposition 12, p. 18:9 | Pointed $F$ for Proposition 12 | locator verified by the maintainer (2026-12-17) | Required input to recursion | Choice of initial value is extra data |
| $k$-feedback morphism; solution $s(h)$ | Definition 13, Equation (1), p. 18:10 | Initial value fixed | locator verified by the maintainer (2026-12-17) | The source's feedback | Feedback component garbled in extraction; how uniqueness of $s(h)$ is justified |
| Relative trace | Theorem 16, p. 18:11; Remark 17, p. 18:12; Corollary 18, p. 18:13 | Initial value; dinaturality only for $i$-compatible morphisms | locator verified by the maintainer (2026-12-17) | The source's recursion; central to the bounded question | Proof in the published version is brief; the authors' copy has a full appendix (not used) |
| Linear stream operators are causal | Definition 19, Theorem 20, p. 18:14 | Commutative ring $R$; Definition 19 describes fixed rational-stream coefficients | locator verified by the maintainer (2026-12-17) | Simple causal examples | Check the precise linearity and coefficient assumptions; arbitrary inhabited sets do not suffice |
| Probabilistic incompatibility | §5.2, p. 18:15 | Distribution monad | locator verified by the maintainer (2026-12-17) | A source-stated limitation | Out of scope for a first target |

### Shortlist of candidate constructions (no selection)

K1–K3 could be restricted to $\mathbf{Set}$ with the stream functor of Example 5, $\alpha=\omega$, and a specified inhabited set $R$. K4 needs the additional commutative-ring structure of §5.1. The actual carrier, arities, initial value where applicable and reproduction boundary remain choices for issue #119.

- **K1. Causal maps on streams compose and are closed under parallel product.** Definition 3, Theorem 4, Example 5 and the product-chain setting of §4 (pp. 18:8–18:9), including the closure discussion on p. 18:13. Parallel product has product-typed inputs and outputs; it need not be an endomorphism of the original single-stream carrier. Smallest candidate; reproduces *composition* but not *recursion*.
- **K2. One feedback loop.** Definition 11 (initial value from Proposition 12 with a fixed element), Definition 13 with $k=1$, Equations (1)–(2) and Theorem 16, applied to a single feedback on streams. Distinguish the raw feedback component from the guarded operator obtained by composing with the initial value and later modality; check that the traced map is causal and that the guarded solution exists and is unique. A single feedback example would not establish the general trace axioms. **Most directly relevant** to the bounded question, since it is where the source relates composition and recursion; heavier, and must face the uniqueness and dinaturality points in the evidence table.
- **K3. Causal equals non-expansive on streams.** §3.1 (the metric preceding Definition 7 and Theorem 8), specialized to Example 5. Relates two presentations of causality; does not involve recursion.
- **K4. Linear stream operators are causal.** Definition 19 and Theorem 20. Easy, but it reproduces an application rather than the composition-and-recursion result.
- **K5. None fits.** Acceptable if the maintainer judges that every candidate either misses the bounded question or cannot be stated with checked locators.

A possible staging, for the maintainer to accept or reject, is K1 as a prerequisite of K2. No candidate is selected here.

### Search record and stopping point

- Repository: the existing `basold2023causal` bibliography entry and this draft.
- Web search for the title with the authors' names, and for *erratum OR correction* with the title: found the DROPS landing page and PDF, the authors' copy, and a workshop abstract. No erratum or correction found.
- DROPS landing page: no related versions, errata or corrections listed.
- Subsequent work by the same authors, found by web search and read only through the same automated tool: a workshop abstract by T. Ralaivaosaona with H. Basold, *Composition and Recursion for Causal and Uniformly Continuous Structures* ([abstract](https://progetto-itaca.github.io/ItaCa-23/assets/abstracts/ralaivaosaona.pdf) hosted on the ItaCa-23 workshop site; no date or venue printed on the page), which cites this paper as background and extends the scope to uniform and Lipschitz continuity; and talk slides by H. Basold, T. Ralaivaosaona and J. Rot, *Fan-Causality and Uniform Continuity on Final Coalgebras* ([RAMiCS 2026](https://ramics-conf.github.io/2026/talks/TuA/6_Basold_ramics26_fan-causality.pdf)), which cite this paper for the equivalence of causal, non-expansive and chain maps and generalize it. Neither states a correction. Neither is cited for any definition here.
- Rejected after a quick look: Stein and Széles, *Combs, Causality and Contractions in Atomic Markov Categories* (arXiv 2404.02017), which the automated reading did not connect to this paper.
- Not reached: arXiv, dblp and the DOI resolver were refused by the working environment's network policy; a citation index was not searched.

Stopping point: the source's definitions and candidate constructions were located with locators, the edition was identified, and a bounded search found no correction. The search did not attempt a full survey of later citing work, of categorical causality in general, or of traced monoidal categories; none is needed to choose among K1–K5. No novelty is claimed or inferred.

### Outstanding before issue #119

1. **Completed (2026-12-17):** the maintainer personally verified all 12 evidence-table page and item locators against the rendered published PDF ([PR #124 attestation](https://github.com/cdcavell/RCDS/pull/124#issuecomment-7812039916)). No locator discrepancy was reported. This does not complete items 2–4.
2. Verify the metric before Definition 7 (p. 18:7), including the apparently inconsistent equal/unequal-projection formulas in the extracted text. Verify the feedback component in Definition 13 (p. 18:10), particularly whether any notation is overloaded: Equation (1) applies the guard to the feedback input, so the raw feedback and the guarded operator must not be conflated. Do not silently repair a possible source or extraction error.
3. How the published text justifies uniqueness of $s(h)$ in Equation (1): §2.1 invokes guarded fixed-point existence, while the discussion of Equation (1) asserts uniqueness. Check the imported result and, if needed, the authors' copy separately. Also check the exact section hypothesis of Theorem 4: pointwise prefix extensions do not by themselves establish a natural section of the counit. These are source-check questions, not findings or claims that the paper is incorrect.
4. Maintainer selection among K1–K5 under issue #119, with the reproduction boundary stated there.

This audit introduces no proof obligation, theorem, reproduction, claim classification, computation, physical interpretation or novelty claim, and changes no other investigation's scope or status.

## Maintainer disposition (2026-12-17)

Under [issue #119](https://github.com/cdcavell/RCDS/issues/119), the maintainer (Christopher D. Cavell) accepted the recommended candidate **K2** (one feedback loop) from the [shortlist](#shortlist-of-candidate-constructions-no-selection) on 2026-12-17 and requested activation. The selected instance, proof obligations Q1–Q6, failure checks, ambiguity A1 and lookup L1 are set out in the [RCDS-001 investigation record](investigations/RCDS-001.md), which governs from the merge of the activation pull request. K1, K3, K4 and K5 were not selected. The open source-check questions listed above are carried into that record only so far as the selected instance needs them. The glossary, checklists and audit above are unchanged.

## Proposed activation checklist

This planning document is complete as a terminology and scope draft only; it does not authorize research. Before creating or activating an authoritative `docs/investigations/RCDS-001.md` record:

1. If RCDS-001 would use RCDS-005, identify the exact statement and revision in [its record](investigations/RCDS-005.md), carry forward its provisional review status while issue #21 is open, and revise or discard the dependency if necessary.
2. Obtain explicit maintainer authorization for RCDS-001 activation and the scope of the source review and reproduction preparation. No issue closure or merge of this draft substitutes for that authorization.
3. Check the primary source and relevant literature, record exact locators, and replace or confirm the source-dependent placeholders. Select a single construction under the R1 selection rule, or return to the maintainer if none is suitable.
4. Record the chosen setting, hypotheses and reproduction test, including failure criteria. Keep categorical, computational, relational and physical interpretations separate.
5. Through a separately authorized change, create the authoritative investigation record and update its status consistently with the register and [research methodology](research-methodology.md#traceability-chain). Any formal research work belongs there, not in this draft.

Until these conditions are satisfied, RCDS-001 stays **Planned**. This document introduces no proof obligations, theorem, reproduction, conjecture, computation, novelty claim, literature conclusion, physical or cosmological interpretation, or manuscript text. It does not change any other investigation's scope or status.

## Attribution and review

Drafted on 2026-12-14 by OpenAI ChatGPT at Christopher D. Cavell's request, following the scope of issue #56 (original issue drafted by Microsoft 365 Copilot). Repository policy and bibliographic metadata were consulted; primary literature was not checked. No independent external mathematical review is claimed. The maintainer retains responsibility for reviewing the draft, accepting its scope and separately authorizing any future activation, in accordance with the [attribution policy](attribution-policy.md#ai-assisted-work-and-corrections).

Revised 2026-12-14 with AI assistance (**Anthropic Claude**) at the maintainer's request, after a review against issue #56: the type-separation checklist now states the issue's prohibition that categorical direction is time, and separates operational interpretation from formal categorical structure, as the issue's glossary item 8 requires; the RCDS-005 references in the unresolved choices and activation criteria are worded as "settled" with its outcome recorded, and no longer name a specific RCDS-005 order. No definition was strengthened, the source was not checked, and no finding was added.

**Review status:** the earlier planning draft was reviewed by the maintainer (Christopher D. Cavell). The source-link list and all twelve evidence-table page and item locators were verified by the maintainer on 2026-12-17 ([attestation](https://github.com/cdcavell/RCDS/pull/124#issuecomment-7812039916)); the mathematical interpretations, formula checks and independent external review remain outstanding.

**Revision (2026-12-15):** updated with AI assistance (**OpenAI Codex**) at the maintainer's request after the programme gate changed. RCDS-001 remains deferred; RCDS-005 settlement is no longer an activation prerequisite, but any later dependency must cite the exact RCDS-005 statement and inherit its provisional review status. No source was checked and no finding or status changed.

**Revision (2026-12-17):** added the [issue #118 primary-source audit](#issue-118-primary-source-audit-2026-12-17) with AI assistance (**Anthropic Claude**) at the maintainer's request: edition and metadata, the source's ambient setting and definitions, a reconciliation of the glossary placeholders, an evidence table, a candidate shortlist K1–K5 with no selection, and a search record. The source was read only through an automated text-extraction tool, so every locator is marked unchecked pending human verification. RCDS-001 remains **Planned**; no definition above was replaced, and no finding, claim classification or status changed.

**Revision (2026-12-17, PR #123 review):** OpenAI ChatGPT compared available published-page text with the audit, corrected source locators and the stream-alphabet and product hypotheses, and recorded unresolved typing and metric questions. The rendered pages and all human checks remain outstanding. No candidate was selected, no source result reproduced and no investigation status changed.

**Revision (2026-12-17, maintainer source-link verification):** recorded the maintainer's verified source-link list, with AI assistance (**Anthropic Claude and OpenAI ChatGPT**) at the maintainer's request. The PR #124 review distinguished that list from an explicit page-and-item locator attestation; at that point human locator, formula, uniqueness and section-hypothesis questions remained open. No candidate was selected, no source result reproduced and no investigation status changed.

**Revision (2026-12-17, maintainer locator attestation):** recorded the maintainer's explicit confirmation of all 12 evidence-table page and item locators against the published edition, supported by rendered-page screenshots ([PR #124 confirmation](https://github.com/cdcavell/RCDS/pull/124#issuecomment-7812039916)), with AI assistance (**OpenAI ChatGPT**) at the maintainer's request. All twelve evidence-table statuses now reflect this limited verification. The metric, feedback formula, guarded-solution uniqueness and section-hypothesis questions remain open. No candidate was selected, no source result reproduced, and no investigation status changed.

**Revision (2026-12-17, issue #119):** added a historical-status note and the [maintainer disposition](#maintainer-disposition-2026-12-17) recording the selection of K2 and the activation of RCDS-001, with AI assistance (**Anthropic Claude**) at the maintainer's request. No audit content, locator or glossary entry changed.
