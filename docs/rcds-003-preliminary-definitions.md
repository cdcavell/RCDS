# RCDS-003: Preliminary fixed-point definitions (planning only)

> **Deferred planning draft for [issue #58](https://github.com/cdcavell/RCDS/issues/58); not an active investigation record.** RCDS-003 remains **Planned** in [RESEARCH_STATUS.md](../RESEARCH_STATUS.md). The 2026-12-15 priority change authorizes bounded RCDS-006 preparation only. This draft does not open or expand RCDS-003 under the [scope rule in AGENTS.md](../AGENTS.md#scope), select an RCDS model, or authorize substantive research.

## Bounded question

What definitions are necessary to distinguish an arbitrary isomorphism $X\cong F(X)$ from an initial algebra, a final coalgebra or a canonical recursive solution?

The notation is schematic until a category, its morphisms and an endofunctor have been specified. No answer to an RCDS research question is asserted here. A later investigation may find that the proposed connection to RCDS-005 is unsuitable or unnecessary.

## Proposed categorical glossary and source status

The labels below describe planning status, not the claim classifications in the [research methodology](research-methodology.md#claim-classification).

- **Local candidate:** provisional typing or notation for future comparison with checked definitions; not an adopted RCDS model.
- **Source-dependent:** a definition, convention or result whose operative formulation must await checked literature and exact locators. Where a schematic formula is supplied, it is a reading aid, not an attribution to a source.
- **Deferred:** no operative definition or model is selected here.

The elementary categorical vocabulary is consistent with the planning vocabulary in [RCDS-001](rcds-001-preliminary-definitions.md#categorical-vocabulary). Neither draft is an authoritative source of categorical results. All letters below denote hypothetical objects or arrows in a category yet to be chosen. No source theorem is stated or applied.

| Term | Status | Candidate meaning or placeholder | Dependencies / limits |
| --- | --- | --- | --- |
| Category | Local candidate | A collection of objects and typed morphisms, with associative composition and identities satisfying the identity laws. | Specify objects, admissible arrows, equality, composition, identities and size conventions. |
| Object | Local candidate | An object $X$ of a declared category $\mathcal C$. | The underlying set or representation is not necessarily the entire object. |
| Morphism | Local candidate | An admissible arrow $f:X\to Y$ in $\mathcal C$. | Source, target and preservation requirements depend on the category. |
| Isomorphism | Local candidate | An arrow $i:X\to Y$ with an inverse arrow $j:Y\to X$ satisfying both inverse identities. | Both arrows must belong to the same category; in some categories a bijection of underlying sets alone is not sufficient. |
| Endofunctor | Source-dependent | Schematic type $F:\mathcal C\to\mathcal C$, acting on objects and arrows and respecting identities and composition. | Specify both actions, arrow admissibility and functor laws. A rule on objects alone is insufficient. |
| Fixed point up to isomorphism | Source-dependent | Candidate usage: an object $X$ equipped with, or admitting, an isomorphism between $X$ and $F(X)$ in the selected category. | Decide whether the term denotes existence alone or includes a specified isomorphism; distinguish literal equality, isomorphism and universal properties. |
| $F$-algebra | Source-dependent | Candidate type: $(A,a)$ with $a:F(A)\to A$. | A specified endofunctor and admissible arrow; no invertibility or initiality assumed. |
| $F$-coalgebra | Source-dependent | Candidate type: $(B,b)$ with $b:B\to F(B)$. | A specified endofunctor and admissible arrow; no invertibility or finality assumed. |
| Algebra morphism | Source-dependent | A candidate arrow between two algebras satisfying the algebra compatibility equation below. | Same functor, specified structure maps, admissible underlying arrow. |
| Coalgebra morphism | Source-dependent | A candidate arrow between two coalgebras satisfying the coalgebra compatibility equation below. | Same functor, specified structure maps, admissible underlying arrow. |
| Initial algebra | Source-dependent | Candidate universal property: exactly one algebra morphism from the designated algebra to each algebra for the same functor. | Specify the full algebra category and quantify over its objects and morphisms. |
| Final coalgebra | Source-dependent | Candidate universal property: exactly one coalgebra morphism from each coalgebra for the same functor to the designated coalgebra. | Specify the full coalgebra category and quantify over its objects and morphisms. |
| Lambek-style isomorphism | Source-dependent | Reserved as a literature-search label. No theorem, converse, hypotheses or application asserted. | Locate the exact result, direction, setting and hypotheses before use. |
| Canonical versus arbitrary isomorphism | Deferred | No criterion for canonicality is adopted. Record whether a map is chosen, uniquely characterized relative to a property, or natural in specified data. | Name the property or naturality requirement, relevant category and dependence on choices. |
| Product functor candidate | Deferred | A possible future object assignment $X\mapsto X\times X$ with a corresponding arrow action to be specified. | Establish categorical products or another explicitly named construction, make choices precise and check functoriality in the selected category. |

### Typed equations for later source comparison

These are schematic candidate definitions, not proofs, claims about the selected paper, or obligations opened by this issue.

For an endofunctor, the proposed typing is $F(X)\in\mathcal C$ (an object of the category) and $F(f):F(X)\to F(Y)$ for $f:X\to Y$. For composable arrows $f:X\to Y$ and $g:Y\to Z$, the candidate functor laws are

$$
F(\mathrm{id}_X)=\mathrm{id}_{F(X)},\qquad F(g\circ f)=F(g)\circ F(f).
$$

For algebras $(A,a)$ and $(B,b)$ of the same hypothetical endofunctor, with $a:F(A)\to A$ and $b:F(B)\to B$, the candidate compatibility for $h:A\to B$ is

$$
h\circ a=b\circ F(h).
$$

Both sides have source $F(A)$ and target $B$.

For coalgebras $(A,c)$ and $(B,d)$, with $c:A\to F(A)$ and $d:B\to F(B)$, the candidate compatibility for $k:A\to B$ is

$$
d\circ k=F(k)\circ c.
$$

Both sides have source $A$ and target $F(B)$.

The proposed initial-algebra reading, for $(I,i)$ with $i:F(I)\to I$, is that for every algebra $(A,a)$ there is exactly one admissible algebra morphism $h:I\to A$ satisfying

$$
h\circ i=a\circ F(h).
$$

The proposed final-coalgebra reading, for $(T,t)$ with $t:T\to F(T)$, is that for every coalgebra $(B,b)$ there is exactly one admissible coalgebra morphism $k:B\to T$ satisfying

$$
t\circ k=F(k)\circ b.
$$

The quantifiers range over the corresponding algebra or coalgebra category, not merely a finite selection of examples, invertible structure maps, or underlying objects. A restriction of the morphisms or objects would change the universal-property question. The uniqueness specified here concerns a compatible arrow, not the equality of all underlying objects or the uniqueness of arbitrary arrows in $\mathcal C$.

### Canonicality and uniqueness

Keep the following questions separate when the terminology is later adopted:

- Does a particular object or structure exist?
- Is an isomorphism specified, or is only its existence asserted?
- Is an object uniquely characterized up to unique isomorphism **in the appropriate structured category**, with compatibility included?
- Is a map natural in stated parameters, uniquely determined by a named property, or selected by an arbitrary convention?

No uniqueness theorem is asserted by these questions. Even the meaning of canonical must be stated rather than inferred from invertibility or a convenient formula. No recursive equation, iteration scheme, solution operator or temporal interpretation is defined here.

## Dependency map (text only)

1. Specify a candidate category: objects, arrows, equality, composition and identities, including the structures that arrows must preserve.
2. Specify the proposed endofunctor on objects and morphisms; establish its admissibility and laws in the future investigation before using it as a functor.
3. Specify an object and compare it with its image under that functor in the same category. An object-level comparison without the functor data is not yet a fixed-point interpretation.
4. If relevant, choose a structure map direction and specify the appropriate compatibility of morphisms. An algebra or coalgebra need not have an invertible structure map by the candidate definitions.
5. If an invertible structure map or fixed-point interpretation is proposed, identify both inverse arrows in the declared category and the precise fixed-point convention. Do not infer a universal property.
6. If initiality or finality is relevant, specify the corresponding category of structures and its universal property. Existence and uniqueness of compatible arrows must be addressed separately from invertibility.
7. If canonicality or a recursive-solution interpretation is intended, identify the additional criterion, semantics or literature result needed; leave it unresolved otherwise.

Steps 3 to 5 are related checks, not a logical implication chain: an algebra or coalgebra can be specified without any isomorphism, and the presence of an isomorphism does not supply the required universal property. This list is a dependency aid, not a diagram or a set of active proof obligations.

## Minimum evidence for four claim levels

These are future acceptance requirements only. No level is asserted for RCDS-003 or RCDS-005 by this draft.

| Claim level | Minimum evidence to request later | What must not be inferred from that evidence alone |
| --- | --- | --- |
| 1. Object isomorphism | Name the category and the two objects, give admissible arrows in both directions and justify both inverse identities. | That either object is the image of an endofunctor; that the arrows preserve undeclared structure. |
| 2. Algebra or coalgebra structure | Give a well-defined endofunctor on that category and an admissible structure map in the declared direction. If comparing structures, give the compatible morphism and its equation. | Invertibility, fixed-point status, initiality, finality or existence of a recursive solution. |
| 3. Fixed-point interpretation | Specify the endofunctor and its laws, the object, a category-level isomorphism with its functor image, the adopted meaning of fixed point and any distinguished map direction. | Canonicality, a universal property, nontrivial self-similarity or a model of causality. |
| 4. Universal property | Specify the algebra or coalgebra category and the candidate object; justify existence and uniqueness of the appropriately directed compatible arrow for every object in that category. | An unchecked theorem about the structure map, a physical interpretation, or universality in a different category. |

Levels 1 and 2 are different kinds of evidence, not strict prerequisites for one another. Level 3 requires an isomorphism with the image of a specified functor; level 4 requires the relevant structure and its universal property, not a prior proof of invertibility. Any connection between levels 3 and 4 via a source theorem is reserved for later literature review.

## Candidate category comparison (no selection)

The following are candidate settings to distinguish, not an exhaustive list or assertions about available products in any category. Each arrow class, including any restriction on it, needs explicit adoption and checking.

| Candidate setting | Candidate object / arrow types | Structure and product questions to settle |
| --- | --- | --- |
| Sets | Sets; functions. | Specify size conventions and Cartesian products. No topology, linearity, order or norm preservation is implicit. |
| Topological spaces | Spaces with topology; continuous maps. | Specify the topology on the proposed product, continuity of both inverse arrows for an isomorphism, and any separation restrictions. |
| Vector spaces | Vector spaces over a fixed field; linear maps. | Specify scalars, product or direct-sum convention and linearity of all selected maps. If topology or boundedness matters, it must be additional structure. |
| Ordered sets | Partially ordered sets; order-preserving maps as one candidate. | Specify the order, product order, admissible maps and whether an inverse must preserve order. Order is not automatically causal. |
| Hilbert spaces | Real or complex Hilbert spaces; bounded linear maps as one candidate. | Specify scalar field, completeness, product norm and inner product. Decide whether morphisms need only bounded linearity or stronger conditions; an isomorphism in one choice need not be an isomorphism in another. |
| Ordered Hilbert spaces | Hilbert spaces with a specified order; bounded linear order-preserving maps as a possible choice. | Specify both structures, their joint preservation, product order and norm; check both directions of any proposed isomorphism. No such category is adopted here. |

For Hilbert spaces, an inner-product-preserving or isometric arrow class is a separate option from bounded linear arrows. Do not assume it has the same categorical products, admissible projections or universal constructions. The same caution applies when requiring stricter order or smoothness conditions.

### Product candidate: object assignment is not enough

A possible future reading target is the binary product assignment $F(X)=X\times X$. No product construction or functor is selected under this issue. If a categorical product is eventually chosen, a candidate arrow rule to examine would be $F(f)=f\times f:F(X)\to F(Y)$ for $f:X\to Y$, using the selected product construction. The expression is a placeholder for a proposed rule, not a definition of the RCDS endofunctor or an assertion that the required products exist.

Later work would need to identify the product's universal property, the projection morphisms, how the arrow action is defined, and how identity and composition are respected. If an underlying Cartesian product, a direct sum, or a product with an additional norm or order is used instead, establish what categorical construction it represents rather than silently identifying them. No product functor is assumed to preserve any other property.

## Relationship to RCDS-005 (provisional only)

The [RCDS-005 record](investigations/RCDS-005.md) is still Active, and its independent review (issue #21) remains open. The [2026-12-15 maintainer decision](investigations/RCDS-005.md#maintainer-decision-after-issue-22-2026-12-15) accepts the bounded conclusion that, for RCDS-003, the even/odd unfolding would create a new obligation and offers motivation only until that obligation exists: the record gives a bijection $\ell^2\to\ell^2\times\ell^2$ but defines no category, functor or structure map. This is a possible provisional input, not an imported RCDS-003 result or classification.

If RCDS-003 is explicitly activated and uses RCDS-005, review the exact then-current definitions, conclusions and review status before deciding whether to import anything. Record the source revision and precise section for the spaces, maps, norm, order and any result used. Do not select a category or morphism class on behalf of RCDS-005.

| Dependency to resolve | Question for later review |
| --- | --- |
| Category | Which objects and morphisms are appropriate, if any? Is the chosen structural setting closed under the proposed construction? |
| Functoriality | What is the functor's action on objects and arrows, and why are its outputs admissible? |
| Map direction | Which map would be the algebra or coalgebra structure map, if either? Is an inverse admitted in the same category? |
| Preserved structure | Which linear, topological, norm, inner-product, smoothness or order properties are needed? Which are actually supported by the then-current RCDS-005 record? |
| Universal property | Is any universal property relevant? What are the quantified objects and compatible arrows? No initiality, finality or universality is imported. |
| Source and scope | Which exact RCDS-005 statements and assumptions are being reused, and which new assumptions or changes require separate examination? |

If the then-current RCDS-005 record offers no suitable input, revise or discard this candidate relationship. Do not describe the even/odd construction as an endofunctor fixed point, initial algebra, final coalgebra, canonical solution or proof of recursive self-similarity on the strength of this planning draft.

## Prohibited equivalences and inferences

| Do not equate or infer | Missing distinction |
| --- | --- |
| Object assignment = endofunctor | Arrow action, admissibility and functor laws are additional data. |
| Underlying set bijection = categorical isomorphism | Both directions must be morphisms in the selected category. |
| $X\cong F(X)$ = specified algebra or coalgebra | A structure requires an identified map and direction, not just an existence statement. |
| Algebra = coalgebra | Structure-map directions and compatibility conditions differ. |
| Invertible structure map = initial algebra or final coalgebra | A universal property concerns all relevant structured objects and their compatible arrows. |
| Existence = uniqueness up to unique isomorphism | The latter requires an appropriate characterization in a named category. |
| Arbitrary isomorphism = canonical recursive solution | A criterion for canonicality and a specified recursive semantics are missing. |
| Cartesian product of sets = product in every structured category | Products and their projection arrows depend on the category. |
| Structure preservation in one category = preservation in every category | Morphism requirements and inverse admissibility must be checked separately. |
| Categorical fixed point = dynamical, temporal or causal process | Such interpretations require different structures and are outside this issue. |

## Candidate literature preparation

The existing [bibliography](../literature/bibliography.bib) records the initial reading target under key `adamek2018fixedpoints`: Jiří Adámek, Stefan Milius and Lawrence S. Moss, *Fixed Points of Functors*, Journal of Logical and Algebraic Methods in Programming, volume 95 (2018), pages 41–81, DOI `10.1016/j.jlamp.2017.11.003` ([registered reading target](https://doi.org/10.1016/j.jlamp.2017.11.003)). This metadata is transcribed from the repository, not independently verified against the publication. No paper, theorem, definition, proof or subsequent literature was checked for this draft. The page range is bibliographic metadata, not a locator for any result.

Future reading checklist, subject to activation:

- Confirm the publication metadata, version and any corrections; record exact section, definition, theorem and page locators for material actually used.
- Locate the source's category and endofunctor assumptions, fixed-point terminology, algebra and coalgebra definitions, and compatibility conditions.
- Locate the initiality and finality formulations and any existence or uniqueness statements; distinguish their hypotheses and conclusions.
- Locate any Lambek-style result and its exact direction, hypotheses and limitations, without assuming a converse. If the relevant result is absent, identify a separate primary source rather than assigning a locator by analogy.
- Locate any distinction between arbitrary fixed points, universal solutions, canonical maps and recursive semantics; do not attribute a distinction to this paper unless checked.
- Identify any product-functor examples actually relevant to the chosen category, if present, and check all prerequisites rather than assuming transfer from sets to structured spaces.
- Record the scope and stopping point of subsequent literature and correction searches. No search outcome or novelty claim is implied by this list.

## Unresolved choices before activation

- Is RCDS-003 still relevant given the then-current RCDS-005 record, and what bounded question would it address?
- Which category, arrow class, size conventions and equality notions should be used?
- What definition of fixed point is appropriate, and does it require a distinguished isomorphism?
- Is a product construction appropriate, and what endofunctor and morphism action should be selected?
- Which structure-map direction, if any, is useful? Are algebraic and coalgebraic questions both needed?
- Is a universal-property question warranted, and in which category of structures would it be asked?
- Is a criterion of canonicality needed at all? If so, what makes it precise?
- Which precisely cited RCDS-005 statements, if any, are relevant, what is their review status and what assumptions would change?
- Which primary sources and exact locators support the adopted definitions? Which questions remain outside the checked literature?

## Proposed activation checklist

These are conditions for a separate maintainer decision, not steps completed under issue #58.

- [ ] Any proposed use of RCDS-005 cites the exact statement and revision in [its record](investigations/RCDS-005.md) and inherits its provisional review status while issue #21 remains open.
- [ ] The maintainer explicitly authorizes RCDS-003 activation and a bounded scope.
- [ ] The initial primary literature is checked with exact locators; source-dependent terminology is reconciled with this draft.
- [ ] A category and morphism class are selected, with preserved structures explicitly stated.
- [ ] An endofunctor is specified on objects and arrows, with its functoriality requirements stated.
- [ ] Any structure-map direction, fixed-point convention and relevant universal property are specified without presuming the outcome.
- [ ] Any dependency on RCDS-005 is traced to its then-current definitions, results and review status; unsupported dependencies are removed.
- [ ] An authoritative investigation record and bounded obligations are created only through a separate authorized change, following the research methodology.

Until then, RCDS-003 remains **Planned**. Completion of issue #58 means the planning package is prepared, not that an investigation has begun or any categorical result has been obtained. No code, simulations, diagrams, workflows, proof obligations, manuscript text or literature conclusions are introduced here.

## Attribution and review status

Drafted on 2026-12-14 by OpenAI ChatGPT at Christopher D. Cavell's request, following the scope of issue #58 (original issue drafted by Microsoft 365 Copilot), using the repository's research register, agent guidelines, methodology, attribution policy, bibliography and existing preliminary planning documents as scope and terminology references. The RCDS-005 record was consulted for its active status, the provisional draft conclusions concerning RCDS-003, and the open independent review (issue #21); no result is imported. The categorical formulas are proposed schematic definitions for future source comparison, not verified quotations or source-derived results; primary literature was not checked. The maintainer retains responsibility for review, acceptance, corrections and any later activation, in accordance with the [attribution policy](attribution-policy.md#ai-assisted-work-and-corrections).

Revised 2026-12-14 with AI assistance (**Anthropic Claude**) at the maintainer's request, after a review against issue #58: the relationship to RCDS-005 now cites the record's provisional draft conclusions for RCDS-003 and the open independent review (issue #21), and no longer says the register calls the construction a candidate specimen, which it does not; the RCDS-005 references in that section and in the activation checklist are worded as "settled", consistent with the RCDS-001 and RCDS-006 planning drafts; this attribution section now records the maintainer review that the changelog entry already states, replacing a sentence that said no maintainer review was claimed; and two wordings are tightened (*canonicality*, and when a bijection of underlying sets is not an isomorphism). No definition was strengthened, the source was not checked, and no finding was added.

**Review status:** reviewed by the maintainer (Christopher D. Cavell); not independently reviewed by an external source.

**Revision (2026-12-15):** updated with AI assistance (**OpenAI Codex**) at the maintainer's request after the programme gate changed. The accepted bounded comparison now treats RCDS-005 as motivation only until new categorical obligations exist. RCDS-003 remains deferred, and any later dependency must cite exact RCDS-005 statements and inherit their provisional review status. No source was checked and no finding or status changed.
