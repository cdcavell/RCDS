# RCDS-003: Preliminary fixed-point definitions (planning only)

> **Historical planning and preparation record for [issues #58](https://github.com/cdcavell/RCDS/issues/58) and [#101](https://github.com/cdcavell/RCDS/issues/101); not an active investigation record.** Preparation is complete. The maintainer activated RCDS-003 on 2026-12-16 for the single target proposed in the [issue #101 preparation record](#issue-101-preparation-record-2026-12-16); the separately authorized [RCDS-003 investigation record](investigations/RCDS-003.md) governs that bounded reproduction ([issue #103](https://github.com/cdcavell/RCDS/issues/103)). The earlier planning text and preparation assessment below are preserved as history, not expanded scope or findings. See the [research register](../RESEARCH_STATUS.md) and the [maintainer disposition](#maintainer-disposition-2026-12-16).
>
> *Superseded 2026-12-16, kept as written:* Deferred planning draft for issue #58; not an active investigation record. RCDS-003 remains **Planned** in RESEARCH_STATUS.md. The 2026-12-15 priority change authorizes bounded RCDS-006 preparation only. This draft does not open or expand RCDS-003 under the scope rule in AGENTS.md, select an RCDS model, or authorize substantive research. The issue #101 preparation record (2026-12-16) adds checked sources and one proposed reproduction target for a separate maintainer decision; it does not activate RCDS-003.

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

The existing [bibliography](../literature/bibliography.bib) records the initial reading target under key `adamek2018fixedpoints`: Jiří Adámek, Stefan Milius and Lawrence S. Moss, *Fixed Points of Functors*, Journal of Logical and Algebraic Methods in Programming, volume 95 (2018), pages 41–81, DOI `10.1016/j.jlamp.2017.11.003` ([registered reading target](https://doi.org/10.1016/j.jlamp.2017.11.003)). This metadata is transcribed from the repository, not independently verified against the publication. No paper, theorem, definition, proof or subsequent literature was checked for this draft. The page range is bibliographic metadata, not a locator for any result. **Superseded in part 2026-12-16:** the metadata, and the locators actually used, were checked under issue #101; see the [issue #101 preparation record](#issue-101-preparation-record-2026-12-16). The sentences above are kept as written on 2026-12-14.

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

## Issue #101 preparation record (2026-12-16)

**Historical status:** the preparation text below is retained as written before activation. The later [maintainer disposition](#maintainer-disposition-2026-12-16) supersedes its planned-status statements, conditional recommendation and open activation choices; the [authoritative investigation record](investigations/RCDS-003.md) governs the selected target after PR #109 merges.

This section records the preparation work under [issue #101](https://github.com/cdcavell/RCDS/issues/101). It is a **preparation record**: it checks sources, selects one candidate reproduction target and proposes a decision. It does not prove anything, assign a claim class, activate RCDS-003 or create an investigation record. RCDS-003 remains **Planned**. The glossary, tables and checklists above are left as written; where this section refines them, it says so.

### Sources checked

| Source | Locators checked | What it supplies | Version, method and limitations |
| --- | --- | --- | --- |
| [@adamek2018fixedpoints] | §2, pp. 3–4; Theorem 2.10, p. 8; Theorem 3.5 and Example 3.6 (opening line only), p. 10; Definition 4.3, p. 18; reference [43], p. 78 | §2: throughout, a category $\mathcal C$ and an endofunctor $F$ are fixed; a *fixed point* is an object $X$ together with an isomorphism between $FX$ and $X$, so it can be read as an algebra or a coalgebra. The initial algebra $\mu F$ has an invertible structure map, attributed to *Lambek's Lemma* [43]; dually the terminal coalgebra $\nu F$; both are unique up to isomorphism when they exist. Theorem 2.10 (credited to Trnková et al., Theorem II.4): a **set** functor has an initial algebra if and only if it has a fixed point; the sentence before it notes that an endofunctor with an initial algebra has a fixed point. Theorem 3.5 (credited to Adámek), for a category with colimits of chains: if the initial-algebra chain of $F$ (Definition 3.2) converges in $\lambda$ steps, its $\lambda$-th object carries the initial algebra. Example 3.6 opens with the set functor $FX=1+X\times X$. Definition 4.3: a *canonical fixed point* is an initial algebra whose inverse structure map is a terminal coalgebra. | Metadata (authors, title, journal, volume 95, February 2018, pages 41–81, DOI, Elsevier PII `S2352220816301201`) checked against the Crossref record on 2026-12-16; that record lists no correction or update notice, and records an Elsevier open-archive licence from 2022-02-01. The published version was **not** read: ScienceDirect answered with a bot challenge, which was not completed. Read instead in the [authors' copy](https://www8.cs.fau.de/ext/milius/publications/files/amm_fixedpoints_2018.pdf) linked from [Stefan Milius's publications page](https://www8.cs.fau.de/ext/milius/publications/papers.html) (`amm_fixedpoints_2018.pdf`, 80 pages, marked *Preprint submitted to Logical and Algebraic Methods in Programming*, dated 24 October 2017, with an acknowledgement of the referees). **Page numbers above are that copy's pages, not the journal's pages 41–81**; numbered items are expected to match, but this was not checked. The locators listed were read in the rendered pages. Other items (for example Example 2.11, §5 on complete metric spaces) were seen only in an automated text extraction and are not relied on. Paraphrased; nothing is copied. The maintainer (Christopher D. Cavell) recorded these sources as verified on 2026-12-16 ([maintainer's verification comment on PR #106](https://github.com/cdcavell/RCDS/pull/106#issuecomment-7775401356)). |
| [@lambek1968fixpoint] | §2, Lemma 2.2, p. 153, with its proof on p. 154; definition of the category $(1,T)$, p. 153 | For a functor $T:\mathscr A\to\mathscr A$ on an arbitrary category, $(1,T)$ has as objects the maps $a:A\to T(A)$ and as maps from $a$ to $a'$ the arrows $f:A\to A'$ with $T(f)\,a=a'f$, which are the coalgebras and coalgebra morphisms of the glossary above. Lemma 2.2: if $(1,T)$ has a terminal object $f:F\to T(F)$, then $f$ is an isomorphism, its inverse being the underlying arrow of the unique morphism in $(1,T)$ from $T(f)$ to $f$. p. 153 also names a dual category $(T,1)$. No hypothesis on $\mathscr A$ or $T$ beyond the existence of the terminal object is used, and no converse is stated. | *Mathematische Zeitschrift* 103 (1968), 151–161, DOI `10.1007/BF01110627` (metadata checked against Crossref and EuDML). Read in the page images of the [Göttingen Digitization Centre (GDZ) scan of volume 103](https://gdz.sub.uni-goettingen.de/id/PPN266833020_0103?tify=%7B%22pages%22%3A%5B159%5D%7D) (opened at the paper's first page; Lemma 2.2 is on scan page 161), linked from [EuDML](https://eudml.org/doc/170906); printed page numbers read from the page heads. This is the primary source that [@adamek2018fixedpoints] cites as [43]. The maintainer recorded this source as verified on 2026-12-16 ([maintainer's verification comment on PR #106](https://github.com/cdcavell/RCDS/pull/106#issuecomment-7775401356)). |

**What the sources settle for the glossary above.** The *Lambek-style isomorphism* row now has a located result: Lambek states it for the terminal object of $(1,T)$, the coalgebra form; the initial-algebra form is stated, without proof, in [@adamek2018fixedpoints, §2, p. 4], which cites Lambek. Neither cited formulation of Lambek's Lemma asserts that an arbitrary invertible structure map is initial or terminal. Theorem 2.10 instead gives an existence equivalence for set functors, not a universal property for each fixed point. Definition 4.3 of [@adamek2018fixedpoints] gives one precise meaning of *canonical fixed point*; if adopted, it replaces the deferred *canonical versus arbitrary isomorphism* row for that meaning only. *Canonical recursive solution* is not defined in the checked locators and stays deferred.

### Search record and stopping point

- Repository: the existing bibliography key `adamek2018fixedpoints` and this draft.
- Crossref: the DOI record of [@adamek2018fixedpoints]; a bibliographic query for Lambek's paper.
- arXiv search *Adamek Milius Moss fixed points*: one result, *An Initial Algebra Theorem Without Iteration* (CALCO 2021). Rejected as a later, different paper; not read.
- Internet Archive search: its arXiv mirror has other papers by these authors, but not this survey.
- Web searches for the title with the authors' names, and for Lambek's title: found the FAU research-information entry, the authors' copy, the EuDML and GDZ records, and the authors' book *Initial Algebras and Terminal Coalgebras: The Theory of Fixed Points of Functors* (Cambridge University Press). The book was not read and is not cited.
- Not used: ScienceDirect and dblp (bot challenges, not completed); the Elsevier full-text API.

Stopping point: the survey and the primary source of Lambek's Lemma were both located with exact locators. The search did not look for later corrections beyond the Crossref record, for other surveys, or for a source that treats the product functor $X\mapsto X\times X$ itself; none is needed for the target below, which is argued directly from the definitions. No novelty is claimed or inferred.

### Candidate category comparison (one selected)

| Setting | Product used by $F$ | Why selected or not |
| --- | --- | --- |
| Sets and functions | Cartesian product of sets with its projections | **Selected.** Products exist and are explicit; the arrow action $f\times f$ is pointwise; the initial and terminal objects are $\varnothing$ and a one-point set; every step can be checked by hand. The survey discusses set functors directly; Lambek's Lemma is stated for a general endofunctor and specializes to this setting. |
| Vector spaces over a fixed field, linear maps | Direct sum $X\oplus X$, a product with linear projections | Not selected. The zero space is both initial and terminal, so the comparison between initial and terminal fixed points is expected to degenerate; this is an unverified expectation, not a checked claim. |
| Hilbert spaces, bounded linear maps | The Hilbert direct sum $X\oplus X$, whose inner product is the sum of the two coordinate inner products (another presentation would need to satisfy the same universal property in the chosen arrow class) | Not selected. Requires choosing the arrow class and product norm and checking that the inverse arrows are admissible. Closest to RCDS-005, which is a reason to keep it out of a first target (see below). |
| Ordered sets, monotone maps | Product order | Not selected. Adds an order whose role in RCDS is undecided; order is not causal. |

### Proposed single reproduction target

**Category and functor.** $\mathbf{Set}$: objects are sets; arrows $f:X\to Y$ are functions with a stated domain and codomain; two arrows are equal when they have the same domain and codomain and agree at every element. Composition is composition of functions and identities are identity functions. Choose the Cartesian product $X\times X$ of ordered pairs, with projections $\pi_1,\pi_2$. Its product property is to be checked: for functions $u:Z\to X$ and $v:Z\to X$, the proposed unique mediating function is $z\mapsto(u(z),v(z))$. Define $P$ on objects by $P(X)=X\times X$ and on arrows by $P(f)=f\times f$, $(f\times f)(x,y)=(f(x),f(y))$. Write $1=\{\ast\}$ and $\mathbb N=\{0,1,2,\dots\}$. Algebras, coalgebras, their morphisms, initiality and terminality are as in the typed equations above, with $\mathcal C=\mathbf{Set}$ and $F=P$.

**Fixed-point convention, piece by piece.** A schematic $D\cong F(D)$ is meaningful only after a category, an endofunctor on that category, and an isomorphism in that category are specified. This preparation proposes one such instance for RCDS-003, with the following pieces; it does not define endofunctors for the other RCDS investigations. (1) Category: $\mathcal C=\mathbf{Set}$. (2) Objects: sets. (3) Arrows: functions with stated domain and codomain, equal as above. (4) $F$ on objects: $P(X)=X\times X$, the chosen Cartesian product. (5) $F$ on arrows: $P(f)=f\times f$. (6) Preservation of identities and composition: statement 1, to be proved, not assumed. (7) $D$ and the kind of isomorphism: a *fixed point* is a set $D$ together with a specified arrow $\delta:D\to P(D)$ that is an isomorphism **in $\mathbf{Set}$** (a bijection), following [@adamek2018fixedpoints, §2, pp. 3–4]; $(D,\delta)$ is then a coalgebra and $(D,\delta^{-1})$ an algebra. Which of these, if any, is initial or terminal is a separate question (statements 2, 3, 5 and 6). No other category, functor or notion of isomorphism is defined here, and none of these pieces is carried over to vector, Hilbert or ordered spaces or to RCDS-005.

**Statements to reproduce after activation.** These six statements form one worked target derived from the specified definitions; statements 1–5 and the application in statement 6 are not attributed as a worked product-functor result in either checked source. The specific source anchors are the structure and universal-property definitions, Lambek's Lemma and Definition 4.3; Theorems 2.10 and 3.5 provide context only.

1. *Functor.* $P$ is an endofunctor of $\mathbf{Set}$: $P(f)$ has source $P(X)$ and target $P(Y)$, and $P(\mathrm{id}_X)=\mathrm{id}_{P(X)}$ and $P(g\circ f)=P(g)\circ P(f)$.
2. *Initial algebra.* With $e:P(\varnothing)\to\varnothing$ the empty function ($P(\varnothing)=\varnothing$), the algebra $(\varnothing,e)$ is initial: for every algebra $(A,a)$ there is exactly one function $h:\varnothing\to A$ with $h\circ e=a\circ P(h)$. Its structure map is a bijection, as the initial-algebra form of Lambek's Lemma requires.
3. *Terminal coalgebra.* With $t:1\to P(1)$, $t(\ast)=(\ast,\ast)$, the coalgebra $(1,t)$ is terminal: for every coalgebra $(B,b)$ there is exactly one function $k:B\to 1$ with $t\circ k=P(k)\circ b$. Its structure map is a bijection, as an instance of [@lambek1968fixpoint, Lemma 2.2, p. 153].
4. *Finite fixed points.* A finite set $X$ admits a bijection $X\to P(X)$ if and only if $X$ has $0$ or $1$ elements.
5. *A fixed point that is neither.* With the Cantor pairing $\langle m,n\rangle=\tfrac{1}{2}(m+n)(m+n+1)+n$, the map $c:\mathbb N\to P(\mathbb N)$ inverse to $(m,n)\mapsto\langle m,n\rangle$ is a bijection, so $(\mathbb N,c)$ is a coalgebra and $(\mathbb N,c^{-1})$ an algebra, both with invertible structure maps. $(\mathbb N,c^{-1})$ is not an initial algebra and $(\mathbb N,c)$ is not a terminal coalgebra. So for this functor an invertible structure map does not imply initiality or terminality.
6. *No canonical fixed point.* $P$ has no canonical fixed point in the sense of [@adamek2018fixedpoints, Definition 4.3, p. 18]: any initial algebra has a carrier in bijection with $\varnothing$, any terminal coalgebra a carrier in bijection with $1$, and these carriers are not in bijection.

**Expected verification steps.** (1) Check the Cartesian product's proposed universal property (existence and uniqueness of the mediating function), domains and both functor laws pointwise. (2) and (3) Use that $\varnothing$ is initial and $1$ terminal in $\mathbf{Set}$, that $P(\varnothing)=\varnothing$ and that $P(1)$ has one element; both compatibility equations then compare two functions out of $\varnothing$, or into a one-element set. (4) Compare cardinalities: $n^2=n$ only for $n\in\{0,1\}$. (5) Prove that the Cantor pairing is a bijection, or cite a checked source for it; then use that initial algebras and terminal coalgebras are unique up to isomorphism (via the uniqueness of the compatible arrows) and that $\mathbb N$ is in bijection with neither $\varnothing$ nor $1$. (6) Follows from (2), (3) and the same uniqueness.

**Explicitly not part of the target.** A classification of infinite sets admitting a bijection with their square, or a general cardinal-arithmetic argument requiring a choice principle: neither is needed because the target names one explicit infinite witness, $\mathbb N$. A separate classification of algebras or coalgebras that are not fixed points, the initial-algebra and terminal-coalgebra chains, other categories, and any other functor are also excluded. The universal properties in statements 2 and 3 still quantify over **all** $P$-algebras and $P$-coalgebras respectively, including ones with non-invertible structure maps.

**Counterexample and negative-outcome criteria.** If any statement fails as formulated, the record says so and names the faulty convention or hypothesis (the product chosen, the empty-set conventions, the direction of a structure map, or the definition of canonical) rather than adjusting the statement until it fits. A failed check of a source locator is recorded as such.

**Stopping rule.** The activated work stops when statements 1 to 6 are written up and checked in the investigation record with the source mapping above, or when one fails and the failure is recorded. Any other category, functor or interpretation needs a new maintainer decision.

**What success would and would not show.** Success would give one checked example, in $\mathbf{Set}$, of the distinctions this draft asks for: the specific fixed point on $\mathbb N$ in statement 5 would exhibit an invertible structure map in both directions (levels 1 and 3 of the claim-level table) without the initial-algebra or terminal-coalgebra universal property (level 4). This would show that invertibility alone implies neither property, not that every invertible structure map lacks one. Statements 2 and 3 would provide the contrasting initial and terminal examples; statement 6 would show they do not coincide for this functor. It would show nothing about vector, Hilbert or ordered spaces, about RCDS-005, or about causality, time or physics. The result is expected to be standard and elementary; no novelty is claimed.

### Relationship to RCDS-005

Motivation only. The [RCDS-005 record](investigations/RCDS-005.md) at revision `fffe013` (its last change on `main` when this section was written) classifies its bearing on RCDS-003 as *would create a new obligation; offers motivation only until that obligation exists* (draft conclusions, bearing table, RCDS-003 row), and the [maintainer decision of 2026-12-15](investigations/RCDS-005.md#maintainer-decision-after-issue-22-2026-12-15) accepts that comparison provisionally while issue #21 is open. The target above imports no RCDS-005 statement: its infinite witness is $\mathbb N$ with the Cantor pairing, not $\ell^2$ with the even/odd splitting. An exact later comparison could ask whether the bijection $\ell^2\to\ell^2\times\ell^2$ is, as a function of sets, an invertible $P$-structure map that statement 5's argument shows is neither initial nor terminal in $\mathbf{Set}$. That would be a new obligation, would have to cite the exact RCDS-005 statements and revision, would inherit the #21 review limitations, and would say nothing about the Hilbert-space structure. It is not proposed here.

### Exclusions

No physical causality, emergent time, universal RCDS claim, novelty claim, implementation, code, simulation, workflow or manuscript integration. No investigation record or proof obligation is created.

### Maintainer decision (proposed)

**Recommendation: go, for this single target only, after the maintainer has checked the locators above.** (The maintainer recorded the sources as verified on 2026-12-16 ([maintainer's verification comment on PR #106](https://github.com/cdcavell/RCDS/pull/106#issuecomment-7775401356)).) Reasons: the survey and Lambek's primary source are located with exact locators; the target is fully typed, elementary, independent of RCDS-005 and has a stopping rule. If the maintainer prefers a published-version check first, the alternative is **revise**: keep the target and re-read the survey's locators in the journal version before activation. **Defer** remains a maintainer option, for example if the research priority changes or if the maintainer prefers to await the independent reviews in #21 and #89, although this target does not depend on them. This is a recommendation only; the decision rests with the maintainer.

- *Next execution units if activated.* (1) An activation change creating `docs/investigations/RCDS-003.md` with these definitions, the source mapping and proof obligations for statements 1 to 6. (2) The proofs, including the empty-set cases. (3) Classification of each statement under the [research methodology](research-methodology.md), and a request for independent review.
- *Open choices for the maintainer.* Whether to adopt Definition 4.3 of [@adamek2018fixedpoints] as the RCDS meaning of *canonical fixed point*; whether the Cantor pairing should be proved locally or taken from a checked source; whether a check by someone other than the maintainer is wanted before activation.

### Activation checklist assessment

Historical assessment as made during preparation; the [maintainer disposition](#maintainer-disposition-2026-12-16) below records the activation decision without rewriting it.

None of the items in the proposed activation checklist below is marked complete. An item is not satisfied because an AI checked or suggested a source.

| Item | Assessment |
| --- | --- |
| RCDS-005 use cites exact statement and revision | Proposed as met: no RCDS-005 statement is used; the motivation-only classification is cited with its revision. Needs maintainer confirmation. |
| Maintainer authorizes activation and scope | **Unmet.** Recommendation above. |
| Primary literature checked with exact locators | Checked by an AI agent as recorded above, with the limitation that the survey was read in the authors' copy. The maintainer then recorded the sources as verified on 2026-12-16 ([maintainer's verification comment on PR #106](https://github.com/cdcavell/RCDS/pull/106#issuecomment-7775401356)). **Open:** no independent human technical review; left unticked for the activation decision. |
| Category and morphism class selected | Proposed: $\mathbf{Set}$ and functions. Needs maintainer confirmation. |
| Endofunctor specified on objects and arrows | Proposed: $P(X)=X\times X$, $P(f)=f\times f$; functoriality is statement 1. |
| Structure-map direction, fixed-point convention, universal property | Proposed: both directions, kept separate; fixed point as in [@adamek2018fixedpoints, §2]; initiality and terminality as in the typed equations above. |
| Dependencies on RCDS-005 traced | Proposed as met (none). |
| Separate change creates the record | **Unmet** by design. |

## Proposed activation checklist

Historical checklist as written for issue #58. The subsequent dated [maintainer disposition](#maintainer-disposition-2026-12-16) records the activation conditions without rewriting the original items.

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

## Maintainer disposition (2026-12-16)

The maintainer (Christopher D. Cavell) recorded source-locator verification on [PR #106](https://github.com/cdcavell/RCDS/pull/106#issuecomment-7775401356), closed preparation issue #101 as completed, and on 2026-12-16 explicitly authorized activation of RCDS-003 for the single target in the [issue #101 preparation record](#issue-101-preparation-record-2026-12-16), as recorded on the [activation gate issue #102](https://github.com/cdcavell/RCDS/issues/102#issuecomment-7777527552). The separate activation change ([PR #109](https://github.com/cdcavell/RCDS/pull/109)) created the [authoritative investigation record](investigations/RCDS-003.md) and updated the register when it was merged into `main` on 2026-12-16 ([squash commit `ec9435e`](https://github.com/cdcavell/RCDS/commit/ec9435e8cd4a1d4c545106175817c35c5c0b2aca)). Activation is in effect.

Accepted decisions: the category of sets and functions; the endofunctor $P(X)=X\times X$, $P(f)=f\times f$; the six proposed statements as open proof obligations P1–P6; and Definition 4.3 of [@adamek2018fixedpoints] adopted as the local meaning of *canonical fixed point* for this RCDS-003 target only. Whether the Cantor pairing is proved locally or taken from a checked source is left to the reproduction ([issue #103](https://github.com/cdcavell/RCDS/issues/103)). No proof, result or claim classification is accepted by this decision.

Activation checklist disposition (supersedes the historical unchecked assessment without deleting it):

- [x] RCDS-005 use: none; the motivation-only classification is cited with its revision, and RCDS-005 remains provisional pending #21.
- [x] Explicit maintainer authorization of this single activation and bounded scope.
- [x] Primary literature checked with exact locators and recorded as verified by the maintainer on PR #106. The survey was read in the authors' preprint, not the journal version. Independent human technical review was not made a prerequisite for activation; it is tracked under [issue #104](https://github.com/cdcavell/RCDS/issues/104).
- [x] Category and morphism class: sets and functions, with the Cartesian product and its universal property as a verification target.
- [x] Endofunctor on objects and arrows, with functoriality as obligation P1.
- [x] Structure-map directions kept separate; fixed point as a set with a specified bijection to $P(D)$; initiality and terminality quantified over all algebras and coalgebras.
- [x] Dependencies on RCDS-005 traced: none.
- [x] Separate change creates the record (PR #109, merged into `main` on 2026-12-16 as `ec9435e`; activation is in effect).

No other investigation is expanded, and no code, laboratory page ([issue #105](https://github.com/cdcavell/RCDS/issues/105)), simulation or manuscript change is included.

## Attribution and review status

Drafted on 2026-12-14 by OpenAI ChatGPT at Christopher D. Cavell's request, following the scope of issue #58 (original issue drafted by Microsoft 365 Copilot), using the repository's research register, agent guidelines, methodology, attribution policy, bibliography and existing preliminary planning documents as scope and terminology references. The RCDS-005 record was consulted for its active status, the provisional draft conclusions concerning RCDS-003, and the open independent review (issue #21); no result is imported. The categorical formulas are proposed schematic definitions for future source comparison, not verified quotations or source-derived results; primary literature was not checked. The maintainer retains responsibility for review, acceptance, corrections and any later activation, in accordance with the [attribution policy](attribution-policy.md#ai-assisted-work-and-corrections).

Revised 2026-12-14 with AI assistance (**Anthropic Claude**) at the maintainer's request, after a review against issue #58: the relationship to RCDS-005 now cites the record's provisional draft conclusions for RCDS-003 and the open independent review (issue #21), and no longer says the register calls the construction a candidate specimen, which it does not; the RCDS-005 references in that section and in the activation checklist are worded as "settled", consistent with the RCDS-001 and RCDS-006 planning drafts; this attribution section now records the maintainer review that the changelog entry already states, replacing a sentence that said no maintainer review was claimed; and two wordings are tightened (*canonicality*, and when a bijection of underlying sets is not an isomorphism). No definition was strengthened, the source was not checked, and no finding was added.

**Review status:** reviewed by the maintainer (Christopher D. Cavell); not independently reviewed by an external source.

**Revision (2026-12-15):** updated with AI assistance (**OpenAI Codex**) at the maintainer's request after the programme gate changed. The accepted bounded comparison now treats RCDS-005 as motivation only until new categorical obligations exist. RCDS-003 remains deferred, and any later dependency must cite exact RCDS-005 statements and inherit their provisional review status. No source was checked and no finding or status changed.

Revised 2026-12-16 with AI assistance (**Anthropic Claude**) at the maintainer's request for issue #101: added the issue #101 preparation record (the survey's metadata checked against Crossref and its locators read in the authors' copy, Lambek's Lemma located in its primary source, the search record and stopping point, a category comparison selecting sets and functions, one proposed reproduction target for the product functor $X\mapsto X\times X$ with statements, verification steps, negative-outcome criteria and a stopping rule, the relationship to RCDS-005 as motivation only, a proposed go / revise / defer recommendation and an activation checklist assessment); pointed the opening note and the literature section to it; added `lambek1968fixpoint` to the bibliography. The locators were checked by an AI agent; the maintainer (Christopher D. Cavell) then recorded the sources as verified on 2026-12-16 ([maintainer's verification comment on PR #106](https://github.com/cdcavell/RCDS/pull/106#issuecomment-7775401356)); the rest of the section is not yet reviewed by the maintainer; not independently reviewed. No proof, finding, claim class or proof obligation was added, and RCDS-003 remains Planned.

**PR #106 AI-assisted review (2026-12-16, OpenAI ChatGPT):** cross-checked the authors' preprint (§2 pp. 3–4, Theorem 2.10 p. 8, Theorem 3.5 and Example 3.6 p. 10, Definition 4.3 p. 18, reference [43] p. 78) and Lambek's GDZ PDF text (§2, Lemma 2.2 p. 153 and proof p. 154) using retrieved text, not the journal version or a new page-image inspection. Clarified the difference between existence of an initial algebra and initiality of a particular fixed point, the product universal-property check, the scope of quantification over all algebras and coalgebras, the distinction between the chosen witness and other fixed points, and the source/decision boundaries. Added direct source links. The six proposed statements are unchanged; the maintainer's source verification is preserved. This is not independent human mathematical review or authorization to activate RCDS-003.

Revised 2026-12-16 with AI assistance (**Anthropic Claude**) at the maintainer's request, after the maintainer's review checklist on PR #106: added the *fixed-point convention, piece by piece* paragraph naming the category, objects, arrows, $P$ on objects and arrows, the functor laws (statement 1, to be proved) and the meaning of $D$ and its isomorphism for the single selected instance. The other checklist items concern the RCDS-006 exact-arithmetic code and do not apply to this document. Its opening sentences were then reworded after the maintainer's follow-up review so that they no longer suggest an endofunctor for every investigation. No statement, source, status or review outcome changed.

Revised 2026-12-16 with AI assistance (**Anthropic Claude**) at the maintainer's request, in a final review of PR #106: the GDZ link now opens the scan viewer at the paper's first page, which is the copy that was read and that the maintainer verified, instead of a whole-volume PDF; the Hilbert-space row of the category comparison names the direct-sum inner product instead of an unspecified product norm. No statement, source, status or review outcome changed.

Revised 2026-12-16 with AI assistance (**Anthropic Claude**) at the maintainer's request, to synchronize this document with the activation change (PR #109): the opening note now describes this document as the historical planning and preparation record and points to the RCDS-003 investigation record, with the earlier note kept below it as superseded; the activation checklist assessment and the proposed activation checklist are marked historical; and a dated *maintainer disposition* records the activation decision, the accepted choices and the checklist disposition. No glossary entry, source, proposed statement or earlier assessment was rewritten, and no proof, finding or claim class was added.

**Review status (2026-12-16):** the maintainer verified the source locators (PR #106) and authorized activation of this single target (issue #102). That is scope acceptance, not verification of any mathematical derivation. The synchronization revision above is not yet reviewed by the maintainer. Not independently reviewed by an external source.

**PR #109 follow-up (2026-12-16):** the historical-status note above was added with OpenAI ChatGPT assistance at the maintainer's request. Earlier preparation text is preserved; no claim, scope or review outcome changed.

Revised 2026-12-16 with AI assistance (**Anthropic Claude**) at the maintainer's request for issue #102: the last item of the activation checklist disposition now records that PR #109 was merged and activation is in effect. No other text changed.

**PR #110 follow-up (2026-12-16):** with OpenAI ChatGPT assistance at the maintainer's request, synchronized the opening paragraph of the maintainer disposition with the completed activation checklist and linked the merged activation PR and squash commit. The historical assessments, accepted scope, proof obligations and review outcomes are unchanged.
