# RCDS-002: Preliminary self-similarity and reversible composition terminology (planning only)

> **Historical status (2026-12-18):** RCDS-002 is now **Active** for one bounded reproduction under [issue #138](https://github.com/cdcavell/RCDS/issues/138); the [authoritative investigation record](investigations/RCDS-002.md) governs it. This document is retained as planning and source-audit provenance; its planned-status statements are superseded by the [maintainer disposition](#maintainer-disposition-2026-12-18).
>
> **Deferred planning draft for [issue #59](https://github.com/cdcavell/RCDS/issues/59); not an active investigation record.** RCDS-002 remains **Planned** in [RESEARCH_STATUS.md](../RESEARCH_STATUS.md). The 2026-12-15 priority change authorizes bounded RCDS-006 preparation only. This draft does not open or expand RCDS-002 under the [scope rule in AGENTS.md](../AGENTS.md#scope), reproduce any gluing construction or universal solution, call any RCDS object self-similar, or authorize substantive research.

## Bounded question

What precise meanings of self-similarity, composition and reversibility are needed to determine later whether an RCDS construction is an instance of, a limited analogy to, or unrelated to an established gluing or universal-solution construction?

The question does not assume that any RCDS object is self-similar, that the named source applies to RCDS, or that a comparison will be useful. Any of the four outcomes in the [comparison rubric](#comparison-rubric-for-rcds-005-or-later-examples), or an unresolved comparison, would be acceptable in a future investigation. No answer is attempted here.

## Proposed glossary and source status

The labels below describe planning status, not the claim classifications in the [research methodology](research-methodology.md#claim-classification).

- **Local candidate:** a provisional convention using familiar categorical or set-theoretic terminology, without a checked literature locator. It must be reconciled with the selected source before adoption.
- **Source-dependent:** a definition whose operative formulation must be taken from, or explicitly compared with, checked literature with exact locators. Where a schematic formula is supplied, it is a reading aid, not an attribution to a source.
- **Deferred:** no operative definition is proposed; the term is kept to identify a future decision or literature-search scope.

The elementary categorical vocabulary (category, object, morphism, composition, identity) is the one in the [RCDS-001 planning draft](rcds-001-preliminary-definitions.md#categorical-vocabulary), and *isomorphism* is used as in the [RCDS-003 planning draft](rcds-003-preliminary-definitions.md#proposed-categorical-glossary-and-source-status). Neither draft is an authoritative source. All letters below denote hypothetical objects and arrows of a category $\mathcal C$ yet to be chosen; no RCDS category, object or construction is selected.

### Self-similarity

| Term | Status | Candidate meaning or placeholder | Dependencies / limits |
| --- | --- | --- | --- |
| Self-similar object | Source-dependent | Placeholder only: an object $X$ of $\mathcal C$ together with an isomorphism in $\mathcal C$ between $X$ and a composite formed from copies of $X$ (or of related objects) by a declared construction. | Name the category, the construction, the structure the isomorphism must preserve and whether the term means existence of an isomorphism or a specified one. Whether degenerate objects (for example a terminal or zero object, where the relevant products exist) satisfy the placeholder, and whether they should be excluded, is an open choice. The operative definition must come from the checked source. |
| Nontrivial self-similarity | Deferred | No criterion is adopted. | The [methodology](research-methodology.md#initial-mathematical-distinctions) already separates a fixed-point isomorphism from a proof of nontrivial self-similarity. A criterion must be stated before the word *nontrivial* is used. |
| Formal self-similarity | Local candidate | Self-similarity in the categorical sense above, relative to a named category and construction. | Says nothing about shape, scale, metric dimension or physical systems. |
| Geometric, fractal or physical self-similarity | Deferred | Out of scope for this draft. | Needs a metric or geometric model, or a physical model, with its own sources. It is not implied by, and does not imply, formal self-similarity. |

### Parts and decompositions

Categorical structure is stated with arrows, not with membership or subsets. Where set-theoretic language would be ambiguous, it is avoided.

| Term | Status | Candidate meaning or placeholder | Dependencies / limits |
| --- | --- | --- | --- |
| Component | Local candidate | For a composite formed by a declared construction, one of the objects it was formed from, together with the arrow that the construction supplies between that object and the composite (for example a projection out of a product, or an injection into a coproduct). | Record the component index or role, object and associated arrows; the object or arrow alone need not distinguish repeated occurrences. This is not a subset of an underlying set. Projections and injections point in opposite directions and must not be interchanged. |
| Copy | Local candidate | An object together with a specified isomorphism to a given object. | A copy need not be equal to the original, but equality is not excluded (the identity isomorphism is allowed unless a later convention excludes it). Two objects may be isomorphic in more than one way, so the isomorphism is part of the data. |
| Part | Deferred | No categorical meaning is adopted. In set-theoretic usage the word suggests a subset; its categorical analogues (for example subobjects) are source-dependent. | Do not use *part* where *component* or *subobject* is meant. A component of a product need not be a subobject of it in the chosen category; check rather than assume. |
| Subobject | Source-dependent | Reserved for the source's definition, if used. | Locate the relevant monomorphism and equivalence-of-arrows conventions if the source uses them; no categorical part relation is adopted here. |
| Decomposition | Local candidate | A specified isomorphism from an object to a composite of named components under a declared construction, with the construction's arrows named. | An object may have many decompositions, and the existence of one says nothing about uniqueness. A bijection of underlying sets onto a set of tuples is not yet a decomposition in a structured category. |

### Composition

The word *composition* is used for at least four different things. Each use must say which.

| Term | Status | Candidate meaning or placeholder | Dependencies / limits |
| --- | --- | --- | --- |
| Categorical composition | Local candidate | For $f:A\to B$ and $g:B\to C$, the arrow $g\circ f:A\to C$ given by the category, as in the RCDS-001 planning draft. | Composes arrows, not objects. Forming a composite object is a different operation. |
| Product formation | Source-dependent | A binary product of $X$ and $Y$ in $\mathcal C$: an object with two projection arrows satisfying the product's universal property, if such an object exists. | Existence and form depend on the category. An underlying Cartesian product with a chosen extra structure (norm, order, topology) is a product in a structured category only if checked. See the [product candidate](rcds-003-preliminary-definitions.md#product-candidate-object-assignment-is-not-enough) in the RCDS-003 planning draft. |
| Coproduct formation | Source-dependent | Reserved for the dual categorical construction, with injection arrows, if used. | Whether a product and a coproduct coincide in the chosen category is a question to check, not an assumption. |
| Direct-sum formation | Source-dependent | Reserved for the relevant algebraic or analytic construction, with its chosen structure and maps. | Do not identify a direct sum with a categorical coproduct, product or biproduct without checking the category, morphism class and relevant universal properties. |
| Gluing | Source-dependent | See [gluing and universality](#gluing-and-universality). | Not the same as product formation. |
| Recursive substitution | Deferred | No definition is adopted. Planning label for replacing one or more components of a composite by composites of the same shape. | Specify what is substituted, where, at which depth, and whether the result is again an object of $\mathcal C$. Substitution is a syntactic or constructive step, not by itself an isomorphism. |

### Reversibility

| Term | Status | Candidate meaning or placeholder | Dependencies / limits |
| --- | --- | --- | --- |
| Reversible composition | Deferred | No single meaning is adopted. Three candidate meanings are kept apart below. | A later investigation must name which candidate it uses. They are not interchangeable: R3 is an R1 isomorphism with specified whole and composite endpoints; R2 requires a separately declared recovery interface. |
| Candidate R1: invertible morphism | Local candidate | A specified arrow $f:A\to B$ of $\mathcal C$ has an inverse arrow $g:B\to A$ in $\mathcal C$ with $g\circ f=\mathrm{id}_A$ and $f\circ g=\mathrm{id}_B$. | Both arrows must be morphisms of the declared category. Invertibility of underlying functions does not establish R1 in a structured category. |
| Candidate R2: recoverability of components | Local candidate | A declared extraction map and a reconstruction map recover the specified component data and the original composite under a stated recovery convention. A candidate exact set-level interface is given below. | State the data carrier, admissible inputs, recovery maps and identity or equivalence criteria. A projection is not by itself an inverse, and a coproduct injection is not an extraction map. |
| Candidate R3: whole-composite isomorphism | Local candidate | A specified isomorphism in $\mathcal C$ between an object (the whole) and a composite of its components. | This specializes R1 to a decomposition in the sense above; the composite construction and its component roles are additional data. It does not say the components are copies of the whole; that is the separate self-similarity question. |
| Reversibility at every depth | Deferred | No definition is adopted. | Reversibility of one step (in any of R1 to R3) does not establish reversibility of every iterate, of a limit, or of an infinite recursion. The range of depths must be justified, possibly by one argument covering all finite depths; any limiting or bidirectional claim needs its own justification. |

For R2 only, a candidate **exact set-level recovery interface** uses a set $W$ of composite data and a set $D$ of declared admissible component data (not necessarily the full Cartesian product). Let $e:W\to D$ be extraction and $r:D\to W$ be reconstruction. The two directions must be distinguished: $r\circ e=\mathrm{id}_W$ is exact reconstruction of composite data; $e\circ r=\mathrm{id}_D$ is exact recovery of admissible component data. A later definition must say whether one or both are required. If both are required, this is R1 at the level of sets, not automatically in a structured category. This is a local candidate, not a selected categorical recovery construction. A structured or approximate variant would require its own typed maps, admissibility and equality or error criteria. RCDS-006's observation-map factorization is a separate candidate notion; no equivalence with it is asserted.

### Isomorphism, equivalence and equality

| Term | Status | Candidate meaning or placeholder | Dependencies / limits |
| --- | --- | --- | --- |
| Equality | Local candidate | Literal identity of objects or of arrows, under the category's declared equality. | Two isomorphic objects need not be equal. |
| Bijection | Local candidate | A function between underlying sets with a two-sided inverse function. | Not automatically a structure-preserving isomorphism: the inverse may fail to preserve norm, order, topology or other declared structure. |
| Isomorphism | Local candidate | An arrow of $\mathcal C$ with an inverse arrow of $\mathcal C$ (candidate R1). | Relative to the declared category; the same bijection may be an isomorphism in one category and not in another. |
| Equivalence | Deferred | The bare word is not used. Qualify it: equivalence of categories (source-dependent), an equivalence relation on a named set, or [observational equivalence](rcds-006-preliminary-definitions.md) in the RCDS-006 planning sense. | The precise comparison of equivalence and isomorphism of categories remains source-dependent; distinguish those notions from isomorphisms between objects and from equivalence relations on a carrier. |

### Gluing and universality

| Term | Status | Candidate meaning or placeholder | Dependencies / limits |
| --- | --- | --- | --- |
| Gluing datum | Source-dependent | Reserved for the source's definition. Not stated here. | Locate which objects are glued, along which arrows, and in which category. |
| Compatibility condition | Source-dependent | Reserved for the conditions a gluing datum must satisfy in the source. Not stated here. | A compatibility condition is a hypothesis to check for each datum, not a property every datum has. |
| Universal property | Source-dependent | Operative definition deferred until the named source is checked. | Locate the exact comparison class, quantified data, direction, existence and uniqueness conditions (including any qualifications) in the source. Candidate readings for initial algebras and final coalgebras are in the [RCDS-003 planning draft](rcds-003-preliminary-definitions.md#typed-equations-for-later-source-comparison); they are not assumed to be the property the RCDS-002 source uses. |
| Universal solution | Source-dependent | Left undefined until the named source is checked. | The [register](../RESEARCH_STATUS.md#investigation-register) names the topic ("gluing constructions and universal solutions"); it does not define the term. Do not reconstruct it from memory or from a related source. |

### Iteration

| Term | Status | Candidate meaning or placeholder | Dependencies / limits |
| --- | --- | --- | --- |
| Iteration of a decomposition | Local candidate | Applying a declared decomposition again to one or more components, a finite number $n$ of times, giving one composite for each depth $0,1,\dots,n$ together with the arrows relating consecutive depths. | Finite depth only. Name the arrows between depths and their direction. |
| Limit or colimit of the iterates | Source-dependent | Reserved for the categorical limit or colimit of a specified diagram, if it exists. | Existence depends on the category and the diagram. The [methodology](research-methodology.md#initial-mathematical-distinctions) notes that a forward unfolding chain does not by itself establish a limit, colimit or unbounded bidirectional family. |
| Bidirectional family | Deferred | No definition is adopted. | A family extending in both directions needs its own construction and argument; it is not obtained by inverting one step. |

## Structure-preservation checklist

Any later claim that an object is self-similar, or that a composition is reversible, must answer each item. A missing answer is recorded as missing, and the claim is not made.

| Step | What to state and check | What the step does not supply |
| --- | --- | --- |
| S1. Category | Objects, morphisms, equality, composition, identities and size conventions. | Any self-similarity: a category is a setting, not a claim. |
| S2. Declared structure | Every structure carried by the objects (for example underlying set, linear structure, norm, inner product, topology, order, smoothness) and which of these morphisms must preserve. | Preservation of any structure not listed. |
| S3. Construction | The construction forming the composite (product, coproduct, gluing or other), a proof or checked source that it exists in the chosen category, and its arrows. | That the construction is the source's construction, or that it is functorial. |
| S4. Comparison map | For R1/R3 or a self-similarity isomorphism, name both morphisms and check both inverse identities. For R2 alone, name extraction and reconstruction data and check the declared recovery identities; do not require a categorical inverse unless the claim includes one. | Canonicality or uniqueness of the map. |
| S5. Preservation in both directions | For each required structure in S2, check preservation by the applicable maps in S4. Record failures and distinguish a justified counterexample from a missing argument or unchecked condition. | Preservation for structures outside S2, or for other choices of the same kind of structure (for example another norm). |
| S6. Form of the claim | Name R1, R2 or R3 as applicable; for self-similarity specify the required relationship between components and whole, whether an isomorphism is specified or only required to exist, and any nontriviality criterion. | A universal property. |
| S7. Depth | The depths for which the claim is checked. A claim for depth one is not extended to other depths, to a limit or to a bidirectional family. | Any infinite or limiting statement. |
| S8. Exclusions | What is not claimed: geometric, fractal or physical self-similarity; universal solutions; evidence for the wider programme. | Nothing; this step only bounds the claim. |

## Required distinctions and prohibited inferences

Each row names a distinction from issue #59, the inference it blocks, and what a later investigation would need before crossing it.

| Distinction | Prohibited inference | What would be needed |
| --- | --- | --- |
| Bijection / structure-preserving isomorphism | A bijection between underlying sets is an isomorphism of the structured objects. | Steps S1, S2, S4 and S5 for every declared structure, in both directions. |
| Isomorphism to a product / universal solution | An object isomorphic to a product (or to a composite of its own copies) is a universal solution. | The source's definition of universal solution, with locators, and a proof that its universal property holds in the stated category. |
| One reversible step / reversible recursion | Reversibility of one map establishes reversible recursion at every depth. | A separate argument for each depth claimed (S7), and a separate construction and argument for any limit. |
| Repeated finite decomposition / limit or colimit | Iterating a decomposition finitely often establishes a limit, colimit or bidirectional family. | A specified diagram, a proof or checked source for its limit or colimit in the chosen category, and a separate construction for any bidirectional family. |
| Formal self-similarity / fractal, geometric or physical self-similarity | A categorical isomorphism describes a shape, a scaling law or a physical system. | A geometric or physical model with its own sources and, for physical claims, the empirical requirements of the research methodology. |
| Example / evidence for the programme | An example that fits a definition supports RCDS as a whole, or supports the source's framework. | Nothing in this draft can supply this. An example is recorded as an example. |
| Product formation / gluing | Forming a product is a gluing, or a gluing is a product. | The source's definitions of both, and a proof relating them in the chosen category, if they are related at all. |
| Component / copy | A component of a composite is a copy of the whole. | A specified isomorphism between that component and the whole, as a morphism of the chosen category. |
| Isomorphism / equality | Isomorphic objects are the same object, or the isomorphism is unique. | Literal equality must be justified under the category's declared equality; specifying an isomorphism does not supply it. State which isomorphism is used and, if uniqueness is claimed, give a separate uniqueness argument. |

## Comparison rubric for RCDS-005 or later examples

A later comparison between an RCDS example and a construction from the checked source records one of the four outcomes named in issue #59 **per specified comparison target**, or records the comparison as unresolved. A target is a particular source definition, construction or claim with an exact locator and a declared correspondence of objects, arrows and assumptions. Different targets can have different outcomes; an instance of a definition is not a counterexample to that definition. The rubric is a future acceptance tool; it is not applied here.

| Outcome | Minimum evidence | What it does not establish |
| --- | --- | --- |
| Instance | The source's definition, accurately paraphrased with exact locators (brief quotations only when necessary), and a check that the example meets every condition and hypothesis of it, with S1 to S7 answered in the source's category. | That the source's further results apply without checking their own hypotheses; anything about RCDS beyond the example. |
| Partial analogy | A demonstrated shared structural feature, a declared correspondence and a list of conditions met, failed or unchecked, with evidence for each status. | That the example is an instance, or that the unchecked conditions hold. A partial analogy is not evidence that the source applies to RCDS. |
| Counterexample | A stated claim (from the source or from an RCDS document), a check that the example satisfies its hypotheses, and a check that it fails the conclusion. | Anything beyond the refuted claim. As the [methodology](research-methodology.md#claim-classification) requires, a failure is not a counterexample unless the hypotheses hold. |
| No material connection | A bounded comparison showing no material structural correspondence for the selected target, with reasons. Failure of one hypothesis alone does not establish this outcome if a partial structural analogy remains. | That no connection exists under other definitions or another source. |
| Unresolved | The relevant checklist items or source conditions that could not be settled, and why. Missing evidence is not evidence of no connection. | Any of the four outcomes. Do not pick the nearest outcome when the evidence does not support one. |

For later use, record the settled example revision and locator, source target and locator, correspondence, each condition with status (met, failed, unchecked or not applicable with justification), supporting evidence, and the bounded outcome. For a definition or construction, use *instance* only when the required conditions hold; for a claim, use *counterexample* only when all hypotheses hold and the conclusion fails. Do not substitute an analogy for a failed or unresolved test.

## Relationship to other RCDS items (provisional only)

| Item | What this draft takes from it | What is not imported |
| --- | --- | --- |
| [RCDS-005 record](investigations/RCDS-005.md) | The record is Active and its conclusions are provisional. D3 (chosen direct-sum structure), D4 (candidate splitting and interleaving maps) and D5 (chosen orders) identify possible future comparison inputs. Their definitions, typings, then-current results and review status must be checked before any comparison. | No provisional claims are imported or classified against RCDS-002. No categorical product, structure-preserving isomorphism, self-similarity, universal solution, recursion chain or bidirectional unfolding is asserted. All applicable S1 to S8 checks remain for the future comparison. |
| [RCDS-003 planning draft](rcds-003-preliminary-definitions.md) | The isomorphism vocabulary, the four claim levels for fixed points, and the caution that an object assignment $X\mapsto X\times X$ is not yet an endofunctor. | No fixed point, algebra or coalgebra structure is attributed to RCDS-002, and self-similarity is not identified with a fixed point of an endofunctor. |
| [RCDS-001 planning draft](rcds-001-preliminary-definitions.md) | The elementary categorical vocabulary. | Arrow direction is not read as causal or temporal. |
| [RCDS-006 planning draft](rcds-006-preliminary-definitions.md) | Its set-theoretic recoverability and observational equivalence, kept as separate notions. | Recoverability of components (R2) is not identified with RCDS-006 recoverability. |
| [Research methodology](research-methodology.md#initial-mathematical-distinctions) | The distinctions that an invertible coalgebra structure map is not a proof of nontrivial self-similarity, and that a forward unfolding chain does not establish a limit, colimit or bidirectional family. | This draft applies those distinctions; it does not extend them. |

If RCDS-002 is explicitly activated and uses RCDS-005, a future comparison would record: which exact RCDS-005 statement is the input (with source revision, section and provisional review status); which checklist steps it answers and which remain open; and which rubric outcome, if any, the evidence supports. If no RCDS input is suitable, RCDS-002 can still be pursued as a bounded reproduction of a source construction, or revised or discarded; no connection is forced.

## Candidate literature preparation

The [register](../RESEARCH_STATUS.md#investigation-register) names Leinster (2011), and the existing [bibliography](../literature/bibliography.bib) records it under key `leinster2011selfsimilarity`: Tom Leinster, *A General Theory of Self-Similarity*, Advances in Mathematics, volume 226, number 4 (2011), pages 2935–3017, DOI `10.1016/j.aim.2010.10.009` ([registered reading target](https://doi.org/10.1016/j.aim.2010.10.009)). This metadata is transcribed from the repository, not independently verified against the publication. No paper, definition, claim or subsequent literature was checked for this draft. The page range is bibliographic metadata, not a locator for any result.

Issue #59 allows identifying one candidate construction for eventual reproduction. None is identified here: without checking the source, any choice would rest on memory of the paper rather than on a checked locator. Selecting it is the first step of the future plan below.

Future reading checklist, subject to separate maintainer authorization; source checking and target selection are prerequisites for the activation decision:

- Confirm the publication metadata, version and any corrections; record exact section, definition, theorem and page locators for material actually used.
- Locate the source's ambient categories and its definitions of self-similarity, of the systems or data it starts from, of gluing (if it uses the term) and of compatibility conditions.
- Locate the source's definition of a universal solution and the universal property involved, and record its exact hypotheses and conclusion without upgrading its status.
- Locate any statement relating self-similar objects to fixed points, algebras or coalgebras, and check it against the RCDS-003 planning vocabulary without assuming the two drafts use the same terms.
- Locate any statement about iteration, limits or colimits of decompositions, and record its hypotheses.
- Record which prerequisites (category theory, topology, order theory) need separate primary sources, and identify them rather than assigning locators by analogy.

Bounded future reproduction plan, not carried out here:

1. After checking the source, select at most one construction with identifiable hypotheses, input, output and a reproducible mathematical acceptance criterion.
2. Before attempting it, record the source version and exact locator, the data and hypotheses, the expected output and what would count as a faithful, failed, partial or inapplicable reproduction. Keep source reconstruction separate from any later RCDS extension.
3. Only after explicit activation and creation of the authoritative investigation record, reproduce it in the source's own category, answering the applicable checklist steps S1 to S8. Record deviations and unresolved conditions; do not silently change the source construction.
4. Only then, and only if a precisely cited RCDS-005 candidate is suitable, apply the comparison rubric and carry forward its review status.
5. If no suitable target can be located, record that limitation rather than substitute an unchecked result or an RCDS extension. Definitions alone are preparation, not a completed reproduction.

Candidate literature-search scopes (no searches performed, no conclusions drawn):

- Primary definitions of self-similarity and universal solutions in the named source.
- Categorical background on products, coproducts, subobjects, limits, colimits and universal properties, from a checked category-theory source.
- Whether the Hilbert direct sum used in RCDS-005 D3 is a categorical product, coproduct or both in candidate categories of Hilbert spaces, and under which morphism class.
- Later literature and corrections relevant to any construction selected for reproduction.

Nothing in this section claims that the source applies to RCDS, that RCDS contributes to it, or that any construction is new.

## Unresolved choices before activation

- Is RCDS-002 still relevant given the then-current RCDS-005 record, and what bounded question would it address?
- Which category, morphism class and declared structures should be used?
- Which construction forms composites: product, coproduct, gluing as the source defines it, or another?
- Which candidate meaning of reversible composition (R1, R2 or R3) is needed, if any?
- Does self-similarity mean existence of an isomorphism or a specified one, and which nontriviality criterion, if any, excludes degenerate objects?
- Is iteration needed beyond finite depth? If so, which diagram, and does its limit or colimit exist in the chosen category?
- Which single construction from the checked source could be reproduced, with what acceptance criterion?
- Which precisely cited RCDS-005 statements, if any, are inputs, what is their review status, and which checklist steps would each leave open?
- What would count as a negative, unresolved or failed outcome, and how would it be recorded?

## Issue #136 primary-source audit (2026-12-18)

This section records the primary-source audit under [issue #136](https://github.com/cdcavell/RCDS/issues/136). It is a **preparation record**: it identifies the edition read, locates the source's own definitions and constructions, reconciles the glossary above with the source's terminology and identifies one candidate construction for the maintainer. It does not prove anything, assign a claim class, select a construction, activate RCDS-002 or create an investigation record. RCDS-002 remains **Planned**. The glossary, tables and checklists above are left as written, including the statement in *Candidate literature preparation* that no paper had been checked when they were drafted; where this section refines them, it says so. Construction selection and activation belong to [issue #137](https://github.com/cdcavell/RCDS/issues/137).

### How the source was read, and what is unchecked

- **Text read.** Both arXiv versions of the paper ([arXiv:1010.4474](https://arxiv.org/abs/1010.4474); [v1 PDF](https://arxiv.org/pdf/1010.4474v1), [v2 PDF](https://arxiv.org/pdf/1010.4474v2)) were downloaded from arxiv.org on 2026-12-18: v1 (890,659 bytes, SHA-256 `e0331f93e07014d594cbc562a052268d7b4483c31ad2cd0c069f951c9bcf3b0f`) and v2 (890,586 bytes, SHA-256 `d2386c714e0d2a17cf1bcd7b5c0fc84363672b104d64be1655794c3807c08647`), each 81 A4 pages. Their text was extracted with `pdftotext` (Poppler) and read by Anthropic Claude directly from the extracted text, section by section: the introduction, §1–§3, the parts of §4–§6 used below, the statements of the main results of §7–§9, the examples of §10 cited below and Appendices A–B. It was not read through an AI summary. §7–§8 proofs, most of §4 and Appendix C were not read beyond the statements located.
- **Page numbers.** The printed page number of arXiv v2 equals its PDF page index (checked on pages 2, 7, 8, 12 and 18). All page locators below are printed pages of arXiv v2.
- **Extraction limits.** Commutative diagrams, the crossed arrows used for module elements and some displayed formulas are scrambled in extracted text. They were read in context, but no diagram or formula transcribed here has been compared with the rendered page. Displayed formulas below are reading aids, not quotations. Nothing is quoted; all statements are paraphrased.
- **Published version not read.** The DOI resolves to the ScienceDirect article page (PII `S0001870810003713`). Opened in a browser on 2026-12-18, that page returned an automated-access challenge (a CAPTCHA, HTTP 403). The challenge was not attempted, and the published PDF was not read.
- **Status of every locator below:** *AI-checked in the extracted text of arXiv v2; maintainer verification pending.* Neither this reading nor a later maintainer locator check is independent mathematical review.

### Publication metadata and edition

| Item | Value | How obtained |
| --- | --- | --- |
| Author | Tom Leinster (School of Mathematics and Statistics, University of Glasgow, in the arXiv v2 footnote) | arXiv v2 p. 1; Crossref |
| Title | *A general theory of self-similarity* (sentence case in Crossref and on arXiv) | Crossref; arXiv abstract page |
| Journal | Advances in Mathematics, volume 226, issue 4, pages 2935–3017; print issue dated March 2011 | [Crossref record](https://api.crossref.org/works/10.1016/j.aim.2010.10.009), read 2026-12-18 |
| DOI / PII | [10.1016/j.aim.2010.10.009](https://doi.org/10.1016/j.aim.2010.10.009) / `S0001870810003713` | Crossref; DOI redirect |
| Licence | Crossref lists Elsevier's text-and-data-mining licence from 2011-03-01 and Elsevier's open-access user licence for the version of record from 2015-03-01 (open archive). Not confirmed on the publisher page, which could not be opened. | Crossref |
| Corrections | None registered: a Crossref query for works that update this DOI returned no results on 2026-12-18 | Crossref `filter=updates:` query |
| arXiv versions | 1010.4474 [math.CT]; v1 2010-10-21, v2 2010-11-09. Comment line: 81 pages; supersedes arXiv:math/0411344 and arXiv:math/0411345; to appear in Advances in Mathematics | arXiv abstract page |
| Repository bibliography | The `leinster2011selfsimilarity` entry agrees on author, title (apart from capitalization), journal, volume, number, pages, year and DOI. Its `note` now records this check and the edition used for locators. | Compared by hand with the rows above |

**Edition used for every locator: arXiv v2** (2010-11-09). It is the latest authors' copy, posted on the day the Crossref record was created and marked as to appear in the journal; it is the designated locator edition; both arXiv versions were consulted as described above. A word-level comparison of the extracted text of v1 and v2 shows changes only on the title page (arXiv stamp), p. 40 (letter case in the proof of Proposition 7.3), p. 53 (layout), p. 63 (the proof of Proposition 10.3 now invokes condition (c) rather than (b) of Theorem 9.4), p. 70 (a cross-reference to where categories of elements are defined) and p. 79 (line breaking in the references). The p. 63 change corrects a reference to a specific recognition criterion, not merely layout. **Not established:** that v2 agrees with the published version in text or in the numbering of sections, definitions and theorems. The published page range covers 83 pages against 81 A4 pages, so page locators do not transfer; numbered-item locators may, but this is unchecked.

### What the source works with

Paraphrased from arXiv v2; status as stated above.

- **Meaning of *self-similarity* (Introduction, p. 3).** The source uses the word in a *global* sense: an object (or each member of a family of objects) is homeomorphic to a gluing-together of copies of itself (or of members of the family). It contrasts this with *local* statements about small patterns recurring at all scales, which it does not treat. It also describes the subject as a theory of recursive decomposition. The term *self-similar* is motivation, not a numbered definition; the formal notions are equational system and universal solution below.
- **Gluing (p. 4; §2, p. 11).** The source takes the general notion of gluing to be the categorical notion of colimit. Discrete systems use only coproducts (disjoint unions); general systems use colimits.
- **Ambient categories.** Sets and topological spaces only (p. 3). Variables are functors $X:\mathcal A\to\mathbf{Set}$ or $\mathbf{Top}$ on a small category $\mathcal A$, restricted to *nondegenerate* (componentwise flat) functors: Definition 2.3 (p. 15), written $\langle\mathcal A,\mathbf{Set}\rangle$ and $\langle\mathcal A,\mathbf{Top}\rangle$; in the topological case each $Xf$ must also be a closed map. Theorem 4.11 (p. 24) makes nondegeneracy equivalent to the explicit conditions ND1 and ND2 (pp. 20–21); for the two-arrow category of the interval example these say exactly that the two maps are injections with disjoint images (Example 4.2, p. 21). On a discrete $\mathcal A$ every functor is nondegenerate (Example 4.5, p. 22).
- **Modules and $M\otimes X$.** A module $M:\mathcal B\nrightarrow\mathcal A$ is a functor $\mathcal B^{\mathrm{op}}\times\mathcal A\to\mathbf{Set}$ (p. 5); its elements $m\in M(b,a)$ are *sectors of type $b$ in $a$*, informally the copies of the $b$-th space used in the gluing formula for the $a$-th space (pp. 9, 16). $M\otimes X$ is the coend, equivalently a colimit over the category of elements of $M(-,a)$ (Appendix A, pp. 70–71); maps out of it are families $\psi_m$ indexed by sectors subject to a naturality condition (p. 71).
- **Equational system (Definitions 2.6–2.8, p. 17).** A small category $\mathcal A$ with a module $M:\mathcal A\nrightarrow\mathcal A$ that is *finite* (each presheaf $M(-,a)$ has a finite category of elements) and *nondegenerate* (each $M(b,-)$ is nondegenerate). Discrete equational systems (Definition 1.4, p. 8) are the case of discrete $\mathcal A$; there $M$ is a family of finite sets and $(M\otimes X)_a$ is a finite coproduct of copies of the $X_b$ (equation (7), p. 8).
- **Coalgebra, fixed point, universal solution.** For an endofunctor $G$, a $G$-coalgebra is an object with a map $\xi:X\to G(X)$; a coalgebra morphism $f:(X,\xi)\to(Y,\eta)$ satisfies $G(f)\circ\xi=\eta\circ f$ (Definition 1.1, p. 7); a *fixed point* is a coalgebra whose structure map is an isomorphism (p. 7). An $M$-coalgebra is a coalgebra for $M\otimes-$ on $\langle\mathcal A,\mathbf{Set}\rangle$ or $\langle\mathcal A,\mathbf{Top}\rangle$, and a **universal solution** is a terminal $M$-coalgebra (Definition 2.9, p. 18; discrete case Definition 1.7, p. 9). That $M\otimes-$ preserves nondegeneracy is Proposition 5.4 (p. 30, Set) and Proposition 5.8 (p. 32, Top).
- **Existence, uniqueness, solution.** Universal solutions are unique up to isomorphism when they exist (pp. 10, 18). By Lambek's lemma (Lemma 1.3, p. 7) the structure map of a universal solution is an isomorphism, so it is a fixed point; the source stresses that the converse fails, since the empty family is always a fixed point and usually not the universal solution (p. 10; again p. 56). Theorem B.1 (p. 72): a universal solution exists in Set if and only if one exists in Top, if and only if the explicit solvability condition S (§6, p. 34) holds; the Set solution is then the underlying coalgebra of the Top one (also Proposition 5.9, p. 33).
- **Construction (§6, pp. 35–37).** Complexes are infinite chains of sectors ending at $a$ (§5, p. 28). $I(a)$ is the set of connected components of the category of complexes ending at $a$, with structure map $\iota$ peeling off the first sector (pp. 36–37) and a topology generated by declaring certain sets closed (p. 37). Theorem 7.12 (p. 45) and Theorem 8.11 (p. 54) state that $(I,\iota)$ is the universal solution in Set and in Top under condition S; Corollary 7.10 (p. 44) that $\iota$ is an isomorphism.
- **Recognition (§9).** Theorem 9.4 (Precise Recognition Theorem, p. 57) gives equivalent criteria for universality of a fixed point in Top: occupancy (p. 56: $J(a)$ nonempty whenever $I(a)$ is nonempty), compactness and either uniform vanishing diameters of depth-$n$ images under suitable metrics or at most one point in the intersection of images along each infinite complex. Corollary 9.7 (Crude Recognition Theorem, p. 60) gives sufficient conditions for finite $\mathcal A$, nonempty compact metrizable values and contraction maps for all sectors.
- **Iteration and finite truncations (Warning 6.2, pp. 35–36).** The set $I(a)$ is in general **not** the limit of the sets of components of its finite truncations: the comparison map need not be injective, and a sequential limit of connected categories need not be connected. The source names discrete $\mathcal A$ as an exception. Proposition 7.3 (p. 40) gives the corrective condition in terms of a uniform bound on distances.
- **Examples used below.** The one-variable discrete system with two sectors, whose universal solution is the Cantor set (Examples 1.5 and 1.8, pp. 9–10; Example 10.1, p. 61); and the Freyd interval system (§2, pp. 11–12; Example 2.4, p. 16; Example 6.4, pp. 37–38; Example 10.5, p. 63), with Theorems 2.1 (Set) and 2.2 (Top) on p. 12, attributed to Freyd.
- **Stated limits.** Only sets and topological spaces are treated (p. 3); the Julia-set example is conjectural (Conjecture 2.11, p. 18); finitely realizable spaces are left open (p. 20); in the Julia-set example only intrinsic topology is considered, not embedding, metric or conformal structure (p. 14).

### Terms in the glossary above

"Not used" means the term was not found in the parts of the source read; it is not a verified absence from the whole paper.

| Glossary term | Draft status | What the source uses | Locator (arXiv v2) |
| --- | --- | --- | --- |
| Self-similar object | source-dependent | Informal, global sense only: homeomorphic to a gluing-together of copies of itself or of family members. The formal counterpart is a universal solution of an equational system; a space occurring as some $I(a)$ is *realizable* (Definition 2.10). No definition of *self-similar object* as such. | p. 3; Definition 2.9, p. 18; Definition 2.10, p. 18 |
| Nontrivial self-similarity | deferred | No nontriviality criterion for self-similarity. The nearest source notions: *occupied* (excludes empty values where the universal solution is nonempty), the statement that fixed points need not be universal, and the remark that without injectivity and disjointness in the interval example the terminal coalgebra degenerates to a point. | pp. 10, 12, 56 |
| Formal / geometric, fractal or physical self-similarity | local candidate / deferred | Topological, not metric: the source considers intrinsic topology only and treats iterated function systems as related but different because they live in a fixed ambient space. No physical content. | pp. 4, 14 |
| Component | local candidate | **Terminology clash.** In the source *component* means a connected component (of a category or functor; $\Pi_0$) or the component $\iota_a$ of a natural transformation. The pieces in a gluing formula are **sectors** $m:b\nrightarrow a$; the induced maps into the glued object are the $\psi_m$ (or coprojections). Use *sector* when reading the source. | pp. 9, 16, 35, 55 |
| Copy | local candidate | Informal: a sector is a copy of the $b$-th space in the formula for the $a$-th. Copies are indexed by sectors, so repeated occurrences are distinguished, as the draft requires. | p. 16 |
| Part, subobject | deferred / source-dependent | Not used as defined terms. Subspaces appear informally (closed sets, images of injections). | — |
| Decomposition | local candidate | *Recursive decomposition* is informal motivation; the formal object is the isomorphism $\iota:I\to M\otimes I$ of a fixed point. | p. 3; Corollary 7.10, p. 44 |
| Categorical composition | local candidate | Ordinary composition of arrows; separately, the motivating *composition of paths* in the interval example, which is not composition of arrows in the source's category. | p. 2 |
| Product, coproduct, direct sum | source-dependent | Coproduct (written as sum) is the gluing of discrete systems. Products of equational systems are described in §2 (Lemma 2.12, pp. 18–19), and products of universal solutions in §10 (Proposition 10.8, p. 65); these are distinct from the gluing construction. Direct sums are not used. | pp. 4, 8, 18–19, 65 |
| Gluing | source-dependent | Colimit; in $M\otimes X$, the coend over sectors. | p. 4; Appendix A, pp. 70–71 |
| Recursive substitution | deferred | Not used. The source iterates the structure map (resolutions, complexes), not substitution. | §5, pp. 27–28 |
| R1 invertible morphism | local candidate | Isomorphisms in $\langle\mathcal A,\mathbf{Set}\rangle$ or $\langle\mathcal A,\mathbf{Top}\rangle$; in Top, homeomorphisms. | throughout |
| R2 recoverability of components | local candidate | No recovery map in the source. The nearest notion is a *resolution* of an element, successive choices of sectors and elements of their source sets, compatible with the coalgebra map. In the discrete case resolutions are unique (Example 5.10); in general they are unique only up to connectedness (Proposition 5.2), and an element of $[0,1]$ can have infinitely many representations as a complex (p. 38). This bears on any later R2 reading but is not an R2 result. | pp. 27–30, 33, 38 |
| R3 whole-composite isomorphism | local candidate | The fixed-point isomorphism $\iota:I\cong M\otimes I$. The source states that being a fixed point does not make a coalgebra the universal solution. | p. 7; p. 10; Corollary 7.10, p. 44 |
| Reversibility at every depth | deferred | Not used. See Warning 6.2 on finite truncations. | pp. 35–36 |
| Equality, isomorphism | local candidate | The equations of a system are isomorphisms, not equalities (p. 6); universal solutions are unique up to (canonical) isomorphism (pp. 10, 18). | pp. 6, 10, 18 |
| Equivalence | deferred | Not used for objects; equivalence relations appear in coends. | p. 70 |
| Gluing datum | source-dependent | The finite nondegenerate module $M$ of an equational system; informally, the right-hand sides of the equations. | Definitions 2.6–2.8, p. 17 |
| Compatibility condition | source-dependent | No single term. Candidates in the source: the module axioms (p. 5), the naturality condition on $\psi_m$ (pp. 55, 71), nondegeneracy (Definitions 2.3, 2.7) and finiteness (Definition 2.6), and the solvability condition S (p. 34). Each is a hypothesis to check, as the draft says. | as given |
| Universal property, universal solution | source-dependent | Terminal object in the category of $M$-coalgebras: for every coalgebra a unique coalgebra map into it (a natural transformation commuting with the structure maps). The comparison class is all $M$-coalgebras in $\langle\mathcal A,\mathbf{Set}\rangle$ (or Top). | Definition 2.9, p. 18 |
| Iteration, limit or colimit of iterates, bidirectional family | local candidate / source-dependent / deferred | Complexes are infinite chains; the truncations $I_n(a)$ do not in general determine $I(a)$ as a limit of sets. No bidirectional family. | p. 28; Warning 6.2, pp. 35–36 |

### Evidence table

All locators are arXiv v2 printed pages, with direct PDF page links for maintainer navigation. Status for every row: originally AI-checked in extracted text; maintainer verification pending. The direct links target the designated edition; page fragments depend on the PDF viewer. If a fragment is ignored, open the PDF and enter the printed page number in the viewer. Supplementary source checks below are not a replacement for confirming this edition.

| Source item | Locator | Hypotheses | Relevance to RCDS-002 | Outstanding ambiguity |
| --- | --- | --- | --- | --- |
| Global self-similarity; gluing as colimit | Introduction, pp. 3–4 — [p. 3](https://arxiv.org/pdf/1010.4474v2#page=3), [p. 4](https://arxiv.org/pdf/1010.4474v2#page=4) | — | Fixes what the source means by self-similarity | Informal; not a numbered definition |
| Coalgebra, fixed point, Lambek's lemma | Definition 1.1, Lemma 1.3, p. 7 — [p. 7](https://arxiv.org/pdf/1010.4474v2#page=7) | Any category and endofunctor | R3 reading; fixed point versus universal solution | Lambek's lemma is stated without proof and cited to [Lam]; primary not checked |
| Discrete equational system; $M\otimes X$ | Definition 1.4 and equation (7), p. 8 — [p. 8](https://arxiv.org/pdf/1010.4474v2#page=8) | $\sum_b M_{b,a}$ finite; target with finite sums | Simplest setting | — |
| Universal solution (discrete) | Definition 1.7, p. 9 — [p. 9](https://arxiv.org/pdf/1010.4474v2#page=9) | As above | Definition used for the fallback candidate | — |
| Explicit discrete solution | pp. 10 and 37 (Example 6.3) — [p. 10](https://arxiv.org/pdf/1010.4474v2#page=10), [p. 37](https://arxiv.org/pdf/1010.4474v2#page=37) | Discrete $\mathcal A$ | Sequences of sectors; profinite topology | Universality is deferred there to Theorems 7.12 and 8.11 |
| Freyd interval system | §2, pp. 11–12; Example 2.4, p. 16 — [p. 11](https://arxiv.org/pdf/1010.4474v2#page=11), [p. 12](https://arxiv.org/pdf/1010.4474v2#page=12), [p. 16](https://arxiv.org/pdf/1010.4474v2#page=16) | Injections with disjoint images (closed in Top) | Candidate below | The module action on arrows is given in a diagram (20), p. 16, scrambled in extraction |
| Theorems 2.1 and 2.2 (Freyd) | p. 12 — [p. 12](https://arxiv.org/pdf/1010.4474v2#page=12) | As above | Candidate's expected result | Attributed to Freyd [Fre2, Fre3], not checked; for the proof route see the candidate below |
| Nondegenerate functor | Definition 2.3, p. 15; ND1, ND2, pp. 20–21; Theorem 4.11, p. 24 — [p. 15](https://arxiv.org/pdf/1010.4474v2#page=15), [p. 20](https://arxiv.org/pdf/1010.4474v2#page=20), [p. 21](https://arxiv.org/pdf/1010.4474v2#page=21), [p. 24](https://arxiv.org/pdf/1010.4474v2#page=24) | Small $\mathcal A$ | Defines the ambient categories | Theorem 4.11 proof (§4) not read |
| Nondegeneracy on the interval category | Example 4.2, p. 21 — [p. 21](https://arxiv.org/pdf/1010.4474v2#page=21) | Two-arrow category; ND1 and ND2 (proved equivalent to nondegeneracy in Theorem 4.11) | Identifies $\langle\mathcal A,\mathbf{Set}\rangle$ with injections with disjoint images | — |
| Equational system and module action | p. 5; Definitions 2.6–2.8, p. 17; Appendix A, pp. 70–71 — [p. 5](https://arxiv.org/pdf/1010.4474v2#page=5), [p. 17](https://arxiv.org/pdf/1010.4474v2#page=17), [p. 70](https://arxiv.org/pdf/1010.4474v2#page=70), [p. 71](https://arxiv.org/pdf/1010.4474v2#page=71) | Finite, nondegenerate module on a small category | Gluing datum, coend and its compatibility condition | Diagram (20) still needs verification in designated edition |
| $M$-coalgebra; universal solution | Definition 1.1, p. 7; Definition 2.9, p. 18 — [p. 7](https://arxiv.org/pdf/1010.4474v2#page=7), [p. 18](https://arxiv.org/pdf/1010.4474v2#page=18) | Equational system and nondegenerate functor category | Terminality among all such coalgebras and coalgebra morphisms | — |
| Endofunctor restricts | Proposition 5.4, p. 30; Proposition 5.8, p. 32 — [p. 30](https://arxiv.org/pdf/1010.4474v2#page=30), [p. 32](https://arxiv.org/pdf/1010.4474v2#page=32) | Nondegenerate $M$ (5.4); equational system (5.8) | Makes Definition 2.9 well typed | Proofs not read |
| Top versus Set | Proposition 5.9, p. 33 — [p. 33](https://arxiv.org/pdf/1010.4474v2#page=33) | Equational system | Set solution from Top solution | — |
| Condition S; construction of $(I,\iota)$ | §6, pp. 34–37 — [p. 34](https://arxiv.org/pdf/1010.4474v2#page=34), [p. 35](https://arxiv.org/pdf/1010.4474v2#page=35), [p. 36](https://arxiv.org/pdf/1010.4474v2#page=36), [p. 37](https://arxiv.org/pdf/1010.4474v2#page=37) | Equational system; S1/S2 quantify over infinite diagrams | General construction | Finite-depth testing alone cannot establish S |
| Truncations do not give a limit | Warning 6.2, pp. 35–36; Proposition 7.3, p. 40 — [p. 35](https://arxiv.org/pdf/1010.4474v2#page=35), [p. 36](https://arxiv.org/pdf/1010.4474v2#page=36), [p. 40](https://arxiv.org/pdf/1010.4474v2#page=40) | General $\mathcal A$; discrete is an exception | Matches the methodology's finite-iteration versus limit distinction | Proposition 7.3 proof not read |
| Interval complexes; representations of 1/2 | Example 6.4, pp. 37–38 — [p. 37](https://arxiv.org/pdf/1010.4474v2#page=37), [p. 38](https://arxiv.org/pdf/1010.4474v2#page=38) | Freyd system | Finite, checkable data for the candidate | Some connectedness claims are left to the reader (p. 38) |
| Fixed point; universal solution in Set and Top | Corollary 7.10, p. 44; Theorem 7.12, p. 45; Theorem 8.11, p. 54 — [p. 44](https://arxiv.org/pdf/1010.4474v2#page=44), [p. 45](https://arxiv.org/pdf/1010.4474v2#page=45), [p. 54](https://arxiv.org/pdf/1010.4474v2#page=54) | Condition S | Main results | Proofs (§7–§8) not read |
| Occupied; Precise and Crude Recognition | p. 56; Theorem 9.4, p. 57; Corollary 9.7, p. 60 — [p. 56](https://arxiv.org/pdf/1010.4474v2#page=56), [p. 57](https://arxiv.org/pdf/1010.4474v2#page=57), [p. 60](https://arxiv.org/pdf/1010.4474v2#page=60) | Fixed point in Top; occupancy/compactness and shrinking diameters or at-most-singleton intersection criterion; Crude theorem adds finite category, nonempty compact metrizable values and contractions | How the source proves its examples | Proofs only partly read |
| Cantor set examples | Example 10.1, p. 61; Proposition 10.3, p. 62 — [p. 61](https://arxiv.org/pdf/1010.4474v2#page=61), [p. 62](https://arxiv.org/pdf/1010.4474v2#page=62) | Example 10.1: one-variable finite sector set, at least two sectors for the Cantor homeomorphism; Proposition 10.3: discrete system with no singleton solution value $I(a)$ | Fallback candidate | — |
| Interval proof | Example 10.5, p. 63 — [p. 63](https://arxiv.org/pdf/1010.4474v2#page=63) | Crude Recognition Theorem | Proof of Theorem 2.2 | — |
| Products of systems | Lemma 2.12, pp. 18–19; Proposition 10.8, p. 65 — [p. 18](https://arxiv.org/pdf/1010.4474v2#page=18), [p. 19](https://arxiv.org/pdf/1010.4474v2#page=19), [p. 65](https://arxiv.org/pdf/1010.4474v2#page=65) | Universal solutions in Top | Where *product* appears | Not a candidate |
| Existence criterion | Theorem B.1, p. 72 — [p. 72](https://arxiv.org/pdf/1010.4474v2#page=72) | Equational system | Existence if and only if S | Appendix B proof not read beyond Lemma B.2 |

### Candidate construction (identified, not selected)

**Identified candidate C1: the Freyd interval system in Set.** Source: §2 (pp. 11–12), Example 2.4 (p. 16), Example 4.2 (p. 21), Example 6.4 (pp. 37–38), Theorem 2.1 (p. 12).

- **Data.** $\mathcal A$ has objects $0,1$ and two parallel arrows $\sigma,\tau:0\to1$. The module $M$ has $M(0,0)$ one element, $M(0,1)$ three elements (named $0,\tfrac12,1$), $M(1,0)$ empty and $M(1,1)$ two elements (named $[0,\tfrac12]$ and $[\tfrac12,1]$), with the action on arrows given in diagram (20), p. 16.
- **Ambient category.** $\langle\mathcal A,\mathbf{Set}\rangle$: pairs of injections $X_0\rightrightarrows X_1$ with disjoint images, and pairs of functions commuting with both (p. 11; Example 4.2).
- **Claimed result.** The coalgebra with $I_0$ a point, $I_1=[0,1]$ with endpoints $0$ and $1$, and structure map given by doubling into the gluing of two copies end to end, is the terminal coalgebra (Theorem 2.1).
- **Why it is suitable.** It is the source's own motivating example and a small motivating case with genuine gluing (the pushout joins two copies of $X_1$ along $X_0$; $X_0$ is a point in the proposed solution), so it exercises gluing, sectors, the coalgebra structure, fixed point versus universal solution and the role of the disjointness hypothesis (without it the terminal coalgebra degenerates, p. 12). $\mathcal A$ and $M$ are finite, permitting finite checks of the module axioms, finiteness and nondegeneracy via ND1/ND2. Condition S1/S2, however, quantify over infinite diagrams (§6, pp. 34–35); finiteness of the module alone does not justify a finite-depth check of S. Example 6.4 supplies explicit complexes and representations to inspect.
- **What a reproduction would have to face, recorded now rather than discovered later.** (a) Condition S for this system is asserted in Example 6.4 (p. 37) without an accompanying verification; if using the §6 construction, either establish S1/S2 for infinite diagrams or supply a justified finite reduction. Alternatively a reproduction via the recognition theorem and Proposition 5.9 can obtain existence and hence S via Theorem B.1; avoid circularly assuming S or terminality. (b) That $M\otimes-$ restricted to $\langle\mathcal A,\mathbf{Set}\rangle$ is the pushout functor $G$ of equation (13) is said to follow from later theory (p. 16); it is not a numbered result. (c) The printed proof of Theorem 2.1 is a sketch (p. 12); the full proof route is through Example 10.5 (the topological Theorem 2.2, via the Crude Recognition Theorem) and Proposition 5.9 or the last sentence of Theorem B.1, an inference that should be checked and not assumed. (d) Universality quantifies over all coalgebras, so finite computation can check data, hypotheses and explicit instances but cannot by itself establish terminality. (e) The real interval is not a finite object; any computational check would be restricted to finite data such as dyadic complexes and truncations, and Warning 6.2 forbids reading truncations as a limit.

**Fallback C0: the one-variable discrete system with two sectors (Cantor set).** Source: Examples 1.5 and 1.8 (pp. 9–10), the explicit construction (p. 10), Example 6.3 (p. 37), Example 10.1 (p. 61). In Set the universal solution is the set of infinite sequences over the two sectors, with structure map splitting off the first entry. It is smaller and its truncations do form a limit (the discrete exception in Warning 6.2), but it involves no gluing, so it would reproduce the coproduct case only. The source calls discrete systems severely limited for specifying spaces (p. 10).

**Considered and not proposed for a first target:** the Julia-set example (conjectural, Conjecture 2.11), barycentric and edgewise subdivision of simplices (Examples 10.12 and 10.13; large module), products of systems (Proposition 10.8), realizability (Appendix C) and the general theorems 7.12, 8.11 and B.1 (too broad for a bounded reproduction).

A **no-fit outcome** remains acceptable under issue #137. Nothing here relates C1 or C0 to RCDS-005, RCDS-003 or any RCDS object; in particular the coproduct $X+X$ of C0 is not the product assignment $X\mapsto X\times X$ of the RCDS-003 target, and no comparison is attempted.

### Search record and stopping point

- Repository: the `leinster2011selfsimilarity` bibliography entry and this draft.
- arXiv abstract page and both versions' PDFs; the comment line names the superseded preprints arXiv:math/0411344 and arXiv:math/0411345 (not read; superseded by the author's statement, so not used for any locator).
- Crossref work record and a Crossref query for registered updates (none). The DOI resolver redirected to ScienceDirect, where an automated-access challenge prevented reading the published version.
- Works the source names but which were not read: Freyd [Fre2, Fre3], Lambek [Lam], the author's short survey [Lei3] and the later work of Karazeris, Matzaris and Velebil [KMV] (p. 4). They are not cited for any definition here.
- Not attempted: a citation-index search for later corrections or critiques, and the author's web page (its host was refused by the working environment's network policy).

Stopping point: the edition, the source's definitions of equational system and universal solution, the terms needed by the glossary and one candidate construction were located with locators. The search did not survey later literature on terminal coalgebras or self-similarity; none is needed to decide issue #137. No novelty is claimed or inferred.

### Supplementary source checks (AI follow-up, 2026-12-18)

OpenAI ChatGPT consulted the [journal article record](https://www.sciencedirect.com/science/article/pii/S0001870810003713) and retrieved selected text from the [journal PDF via a web index](https://www.sciencedirect.com/science/article/pii/S0001870810003713/pdf). The journal metadata and selected numbered statements were corroborated; direct rendering of the journal PDF failed. A legitimate [Edinburgh Research Explorer author preprint](https://www.pure.ed.ac.uk/ws/files/16950020/A_general_theory_of_self_similarity.pdf) was accessible, including rendered printed [p. 16 (PDF p. 17)](https://www.pure.ed.ac.uk/ws/files/16950020/A_general_theory_of_self_similarity.pdf#page=17) and [p. 38 (PDF p. 39)](https://www.pure.ed.ac.uk/ws/files/16950020/A_general_theory_of_self_similarity.pdf#page=39). The cover page shifts its PDF page index by one; it is not identified here as byte-identical to arXiv v2. Selected text checks included Definition 2.3, Proposition 5.2, Proposition 5.9, §6 S1/S2, Warning 6.2, Example 6.4, Theorems 7.12, 8.11, 9.4, Corollary 9.7, Proposition 10.3 and Theorem B.1. In particular, S is an infinite-diagram condition and Proposition 10.3 requires exclusion of singleton solution values, not a cardinality condition on one sector set. The corrected table and candidate discussion retain these limits. The exact arXiv v2 PDF could not be retrieved by the follow-up web tool; no edition switch, checksum verification, proof verification, or maintainer locator verification is claimed.

### Outstanding before issue #137

1. **Maintainer locator check:** confirm the evidence-table locators against the rendered arXiv v2 PDF, and say whether the published version may be used instead (it is listed as open archive by Crossref but could not be opened here). If the published version is chosen, every locator must be re-taken from it.
2. **Rendered-page transcription:** [diagram (20), p. 16](https://arxiv.org/pdf/1010.4474v2#page=16) (the module's action on arrows) and [complexes (29)–(33), p. 38](https://arxiv.org/pdf/1010.4474v2#page=38), in the designated edition before any reproduction relies on them. The supplementary Edinburgh renderings support navigation but do not discharge this requirement.
3. **Selection** under issue #137: C1, C0 or no fit, with the reproduction boundary, acceptance criterion and the items (a)–(e) above stated there.

This audit introduces no proof obligation, theorem, reproduction, claim classification, computation, physical interpretation or novelty claim, and changes no investigation's scope or status.

## Maintainer disposition (2026-12-18)

Under [issue #137](https://github.com/cdcavell/RCDS/issues/137), the maintainer (Christopher D. Cavell) selected the recommended candidate **C1** (the Freyd interval system in Set) on 2026-12-18 and requested activation; C0 and keeping RCDS-002 Planned were the other options offered. The selected target, conventions C-1 to C-3, ambiguity A1, proof obligations G1–G6 and lookups L1 (rendered-page transcriptions of diagram (20) and the other pages used) and L2 (maintainer verification of the evidence-table locators above) are set out in the [RCDS-002 investigation record](investigations/RCDS-002.md), which governs from the merge of the activation pull request. Items (a)–(e) of the candidate construction are carried into that record. Outstanding items 1 and 2 above were carried there as L2 and L1; the maintainer confirmed both on 2026-12-18 against the rendered arXiv v2 PDF ([PR #159 confirmation](https://github.com/cdcavell/RCDS/pull/159#issuecomment-7846285237)), keeping arXiv v2 as the locator edition. This verifies placement and transcription, not the paraphrases' mathematics. The evidence-table status lines above are left as written. The glossary, checklists and audit above are unchanged.

## Proposed activation checklist

These are conditions for a separate maintainer decision, not steps completed under issue #59.

- [ ] Any proposed use of RCDS-005 cites the exact statement and revision in [its record](investigations/RCDS-005.md) and inherits its provisional review status while issue #21 remains open.
- [ ] The maintainer explicitly authorizes RCDS-002 activation and a bounded scope; **this issue and draft do not authorize it**.
- [ ] The primary source is checked with exact locators, and the source-dependent terminology above is reconciled with it.
- [ ] One construction is selected for reproduction, with its hypotheses, inputs, outputs and acceptance criterion stated.
- [ ] Terminology is reconciled with the then-current RCDS-005 conclusions; unsupported dependencies are removed.
- [ ] Any claim of self-similarity or reversibility answers the [structure-preservation checklist](#structure-preservation-checklist), with failures recorded as negative results.
- [ ] An authoritative investigation record and bounded obligations are created only through a separate authorized change, following the [research methodology](research-methodology.md#traceability-chain).

Until then, RCDS-002 remains **Planned**. Completion of issue #59 means the planning package is prepared, not that an investigation has begun. This document introduces no proof, reproduction, theorem, universal-solution claim, RCDS-005 extension, code, novelty claim, proof obligation, literature conclusion, working-paper text or investigation record. It does not change any investigation's scope or status.

## Attribution and review status

Drafted on 2026-12-14 with AI assistance (**Anthropic Claude**) at Christopher D. Cavell's request, following the scope of issue #59 (original issue drafted by Microsoft 365 Copilot). The `issue_59_work` branch held no draft for this issue when the work began. The research register, agent guidelines, methodology, attribution policy, bibliography and the RCDS-001, RCDS-003, RCDS-004 and RCDS-006 planning drafts were used as scope and terminology references. The RCDS-005 record was consulted for its active status, its D3 and D4 definitions, its provisional draft conclusions and the open independent review (issue #21); no result is imported. The categorical definitions are proposed local candidates, not verified quotations; primary literature was not checked. The maintainer retains responsibility for review, acceptance, corrections and any later activation, in accordance with the [attribution policy](attribution-policy.md#ai-assisted-work-and-corrections).

**Initial draft review status:** reviewed by the maintainer (Christopher D. Cavell); not independently reviewed by an external source.

**Revision (2026-12-14):** OpenAI ChatGPT refined component and copy terminology, separated coproduct and direct-sum formation, clarified the recovery interface and the R1/R3 relationship, deferred the operative universal-property definition, made the comparison rubric target-specific, and removed the summary of unsettled RCDS-005 claims. The original draft and its recorded review remain attributed above. This revision was reviewed by the maintainer (Christopher D. Cavell); not independently reviewed by an external source. The initial draft's review does not automatically extend to this revision. No primary literature was checked and no research result or status is changed.

**Revision (2026-12-15):** updated with AI assistance (**OpenAI Codex**) at the maintainer's request after the programme gate changed. RCDS-002 remains deferred; RCDS-005 settlement is no longer an activation prerequisite, but any later comparison must cite exact statements and carry their review status. No source was checked and no finding or status changed.

**Revision (2026-12-18):** added the [issue #136 primary-source audit](#issue-136-primary-source-audit-2026-12-18) with AI assistance (**Anthropic Claude**) at the maintainer's request. Locators were taken from the extracted text of arXiv v2 and are pending maintainer verification; the published version could not be opened. One candidate construction (C1, the Freyd interval system in Set) is identified with a fallback (C0); none is selected. RCDS-002 remains Planned, and no finding, claim class or status changed. Not independently reviewed.

**Revision (2026-12-18, follow-up):** OpenAI ChatGPT (AI) added direct arXiv v2 page links, recorded supplementary published-text and author-preprint checks and corrected the hypotheses, finite-check boundary and comparison-class wording. No source edition change, target selection, reproduction or independent review; maintainer locator verification pending.

**Revision (2026-12-18, issue #137):** added a historical-status note and the [maintainer disposition](#maintainer-disposition-2026-12-18) recording the selection of C1 and the activation of RCDS-002, with AI assistance (**Anthropic Claude**) at the maintainer's request. No audit content, locator or glossary entry changed.
