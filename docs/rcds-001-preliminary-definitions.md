# RCDS-001: Preliminary causality terminology (planning only)

> **Deferred planning draft for [issue #56](https://github.com/cdcavell/RCDS/issues/56); not an active investigation record.** RCDS-001 remains **Planned** in [RESEARCH_STATUS.md](../RESEARCH_STATUS.md). The 2026-12-15 priority change authorizes bounded RCDS-006 preparation only. This draft does not open or expand RCDS-001 under the [scope rule in AGENTS.md](../AGENTS.md#scope), authorize a reproduction, or establish any finding.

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

This is a reading target, not a citation in support of any proposed definition. The paper has not been checked as part of this planning work. No theorem, construction, exact definition locator or literature conclusion is attributed to it here. The existing bibliography entry is unchanged.

### Items to locate later

- The source's ambient category or other formal setting, object and arrow types, equality, composition and identity conventions.
- The exact meaning of *causal structure* and *causal morphism*, if present, including any extra axioms or restrictions.
- The source's use of *composition* and *recursion*, including which constructions, operators or principles are actually defined.
- Whether *iteration*, *feedback*, *acyclicity*, *guardedness* or *productivity* appears, and the exact meaning and hypotheses if used. Absence is an acceptable outcome.
- The inputs, outputs, assumptions, required prior results and exact locator of a single candidate construction; distinguish definitions from results and examples.
- Any explicit scope limitations or operational interpretations stated by the authors, without importing physical meaning into the formalism.

Nearby future search scopes: introductory category theory definitions; categorical and coalgebraic notions of causality; recursion and iteration semantics; feedback and traced structures; guarded recursion and productivity; dependency relations; causal orders and spacetime causal relations. These are search topics, not checked references or claims of relevance. Searches, source verification, corrections and subsequent-literature review are deferred until authorization.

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

**Review status:** reviewed by the maintainer (Christopher D. Cavell); not independently reviewed by an external source.

**Revision (2026-12-15):** updated with AI assistance (**OpenAI Codex**) at the maintainer's request after the programme gate changed. RCDS-001 remains deferred; RCDS-005 settlement is no longer an activation prerequisite, but any later dependency must cite the exact RCDS-005 statement and inherit its provisional review status. No source was checked and no finding or status changed.
