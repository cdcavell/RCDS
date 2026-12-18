# RCDS-002: Self-similarity and reversible composition

| Field | Value |
| --- | --- |
| Status | Active: bounded reproduction ([Issue #138](https://github.com/cdcavell/RCDS/issues/138)) |
| Classification | None. All proof obligations are open; no result is established by activation. |
| Contributors | Christopher D. Cavell (maintainer and activation authority); Anthropic Claude (AI-assisted activation record and transcriptions, issue #137) |
| Review | The maintainer confirmed the transcriptions (lookup L1) and the issue #136 locators (lookup L2) on 2026-12-18 ([maintainer confirmation on PR #159](https://github.com/cdcavell/RCDS/pull/159#issuecomment-7846285237)); this covers transcription and placement, not mathematics. No independent human mathematical review has occurred. |

## Question

In the category of sets, is the unit interval with its two endpoints and the doubling map the **universal solution** of Freyd's interval system, in exactly the sense of Leinster's Definition 2.9: a terminal coalgebra for $M\otimes-$ on the category $\langle\mathbb A,\mathbf{Set}\rangle$ of nondegenerate functors? This is Theorem 2.1 of the source, attributed there to Freyd [@leinster2011selfsimilarity, Thm. 2.1, p. 12]. A negative or inconclusive answer is acceptable: a failure of any step below, a mismatch between the transcribed data and the source, or an argument that cannot be completed without assuming the theorem it is meant to reproduce, is a result to record, not a reason to change the target.

This is one bounded reproduction of a source construction, the candidate labelled **C1** in the [issue #136 primary-source audit](../rcds-002-preliminary-definitions.md#candidate-construction-identified-not-selected). It is not a general theory of self-similarity, a study of arbitrary categories or equational systems, a model of physical fractals, spacetime or the emergence of time, or a claim of originality. The result is expected to be standard: it is the source's own motivating example.

**Authorization.** On 2026-12-18 the maintainer selected candidate C1 (the Freyd interval system in Set) under [issue #137](https://github.com/cdcavell/RCDS/issues/137), from the options C1, C0 (the two-sector discrete Cantor system) and keeping RCDS-002 Planned. Activation takes effect in the register when the maintainer merges the activation pull request. [Issue #138](https://github.com/cdcavell/RCDS/issues/138) tracks the reproduction, [issue #139](https://github.com/cdcavell/RCDS/issues/139) any bounded comparison with other records, [issue #140](https://github.com/cdcavell/RCDS/issues/140) a conditional laboratory specimen, [issue #141](https://github.com/cdcavell/RCDS/issues/141) independent review and [issue #142](https://github.com/cdcavell/RCDS/issues/142) reconciliation of the living preprint with the outcome.

### What counts as self-similarity in this record

The source uses *self-similar* informally and globally: a space is homeomorphic to a gluing-together of copies of itself (Introduction, p. 3). Its formal counterpart, and the only meaning used here, is **being the universal solution** of an equational system (Definition 2.9, p. 18). The following are therefore **not sufficient to establish** self-similarity in this record. In particular a universal solution is a fixed point, but the converse is not valid:

- **An isomorphism alone.** A coalgebra whose structure map is an isomorphism is a *fixed point* (p. 7). The source stresses that a fixed point need not be the universal solution; the empty functor is always a fixed point (pp. 10, 56). Exhibiting $\iota:I\cong M\otimes I$ is obligation G3, not the answer.
- **An underlying-set bijection.** A bijection between $[0,1]$ and two copies of $[0,1]$ glued at a point, or between $[0,1]$ and $[0,2]$, exists on cardinality grounds alone and says nothing about the universal property.
- **Products.** Products of equational systems (Lemma 2.12, pp. 18–19) and of universal solutions (Proposition 10.8, p. 65) are a different construction from gluing and are excluded.
- **Finite truncations.** Agreement of finite-depth truncations is not membership in, or equality of, the limit object (Warning 6.2, pp. 35–36).

Of the planning document's candidate meanings of *reversible composition*, only R3 (the whole composite is isomorphic to the original, here $\iota$) is touched, and only as G3. R1 (invertible morphisms) is used as ordinary categorical vocabulary. R2 (recoverability of components) is not a target; the source's resolutions are not a recovery map (pp. 27–30, 38).

## Definitions and assumptions

**Source.** [@leinster2011selfsimilarity], read as arXiv:1010.4474v2 (9 November 2010, 81 A4 pages, SHA-256 `d2386c714e0d2a17cf1bcd7b5c0fc84363672b104d64be1655794c3807c08647`). Every locator below is a printed page of that edition, which equals its PDF page index. Page locators do not transfer to the published version; see the [issue #136 audit](../rcds-002-preliminary-definitions.md#publication-metadata-and-edition).

**Ambient setting.** Only $\mathbf{Set}$: sets, functions with stated domain and codomain, equality of functions by agreement on every element. The topological version (Theorem 2.2) is excluded except as a cited proof route (see G4).

**Transcribed source data.** Read by Anthropic Claude on 2026-12-18 from 130 dpi renderings of pp. 11, 12, 16, 37, 38 and 63 of the edition above, and paraphrased with the source's symbols. The maintainer confirmed them on 2026-12-18 (lookup L1).

- *The category (p. 16, Example 2.4).* $\mathbb A$ has two objects $0,1$ and, besides identities, two parallel arrows $\sigma,\tau:0\to1$. There are no other composites.
- *The module (p. 16, Example 2.4 and diagram (20)).* $M:\mathbb A^{\mathrm{op}}\times\mathbb A\to\mathbf{Set}$ with
  $M(0,0)=\{\mathrm{id}\}$, $M(0,1)=\{0,\tfrac12,1\}$, $M(1,0)=\varnothing$ and $M(1,1)=\{[0,\tfrac12],[\tfrac12,1]\}$. The elements are names only; they are not numbers or intervals. Diagram (20) gives the action on arrows:
  - covariant in the second variable, $\sigma\cdot-,\ \tau\cdot-:M(0,0)\to M(0,1)$, with $\sigma\cdot\mathrm{id}=0$ and $\tau\cdot\mathrm{id}=1$;
  - contravariant in the first variable, $-\cdot\sigma,\ -\cdot\tau:M(1,1)\to M(0,1)$, labelled *inf* and *sup*: $[0,\tfrac12]\cdot\sigma=0$, $[\tfrac12,1]\cdot\sigma=\tfrac12$, $[0,\tfrac12]\cdot\tau=\tfrac12$, $[\tfrac12,1]\cdot\tau=1$;
  - the remaining actions have empty domain.

  Elements $m\in M(b,a)$ are *sectors of type $b$ in $a$*, written $m:b\nrightarrow a$ (p. 16). The record uses the source's word *sector*; *component* is not used for them (see the audit's glossary table).
- *The category $\mathcal C=\langle\mathbb A,\mathbf{Set}\rangle$ (p. 11; Example 4.2, p. 21).* Objects are diagrams $X_0\rightrightarrows X_1$ of sets whose two maps $u,v$ are injections with disjoint images; maps are pairs of functions $X_0\to X_0'$, $X_1\to X_1'$ making both squares commute. Example 4.2, with Theorem 4.11 (p. 24), identifies these with the nondegenerate functors on $\mathbb A$.
- *The endofunctor $G$ (p. 11, picture (12); p. 12, diagram (13)).* $G(X)_0=X_0$, and $G(X)_1$ is the pushout of two copies of $X_1$ that glues the $v$-end of the first copy to the $u$-end of the second; the new maps $X_0\rightrightarrows G(X)_1$ are $u$ into the first copy and $v$ into the second.
- *The candidate (p. 12).* $I=(\{\star\}\rightrightarrows[0,1])$ with $u(\star)=0$ and $v(\star)=1$; $G(I)$ is written $(\{\star\}\rightrightarrows[0,2])$ with endpoints $0$ and $2$. The structure map $\iota:I\to G(I)$ is the identity on $\{\star\}$, picture (11), and multiplication by two $[0,1]\to[0,2]$, picture (10).
- *Theorem 2.1 (Freyd), p. 12.* $(I,\iota)$ is the terminal $G$-coalgebra. The page sketches a direct proof (binary digits from iterating $\xi$, with an arbitrary choice when an element lands in the overlap) and says the theorem follows from Example 10.5. It adds that without injectivity and disjointness the terminal coalgebra would be $(\{\star\}\rightrightarrows\{\star\})$.
- *The bridge from $G$ to $M\otimes-$ (p. 16).* For $X$ in $[\mathbb A,\mathbf{Set}]$, $(M\otimes X)_1=(M(0,1)\times X_0+M(1,1)\times X_1)/\sim$ for an equivalence relation $\sim$; the page says it *follows from later theory* that $M\otimes-$ restricts to an endofunctor of $\mathcal C$ and that the restriction is precisely $G$. This is not a numbered result (audit item (b)).
- *Definitions used (pp. 7, 17, 18; Appendix A, pp. 70–71).* Coalgebra, coalgebra morphism and fixed point (Definition 1.1, p. 7); finite module (Definition 2.6), nondegenerate module (Definition 2.7) and equational system (Definition 2.8), p. 17; $M$-coalgebra and universal solution (Definition 2.9, p. 18); $M\otimes X$ as a coend (Appendix A). These were read in the extracted text during the issue #136 audit; they are not re-transcribed here.
- *Example 6.4 (pp. 37–38).* Elements of $[0,1]$ as connected components of the category of complexes ending at $1$; the worked complex for $7/16$, the complex for $2/3$, the five families (29)–(33) of representations of $\tfrac12$, and a connecting diagram for (29)–(31) ("the others are left to the reader"). The example also states that condition **S** "is easily verified" for this system, without printing the verification (audit item (a)).
- *Example 10.5 (p. 63).* The source's proof of the topological Theorem 2.2 by the Crude Recognition Theorem (Corollary 9.7): both spaces are nonempty, compact and metrizable; $\gamma$ is invertible; each sector induces either a constant map or $t\mapsto t/2$ or $t\mapsto(t+1)/2$, all contractions.

**Local conventions (recorded choices, to be checked under G1–G3).**

- *C-1 (arrow names).* For $X\in\mathcal C$, $X\sigma=u$ and $X\tau=v$. The source draws $\sigma$ and $u$ (and the endpoint $0$) on the upper arrow and $\tau$, $v$ (endpoint $1$) on the lower arrow in pp. 11, 12 and 16, but does not say this in words.
- *C-2 (the glued interval).* $G(I)_1$ is identified with $[0,2]$ by sending the first copy of $[0,1]$ by $t\mapsto t$ and the second by $t\mapsto t+1$. Under C-1 the sector $[0,\tfrac12]$ indexes the first copy and $[\tfrac12,1]$ the second.
- *C-3 (comparison class).* *Terminal* means: for every $M$-coalgebra $(X,\xi)$ with $X\in\mathcal C$, exactly one coalgebra morphism $(X,\xi)\to(I,\iota)$, a pair of functions commuting with $u$, $v$ and the structure maps. Equality of coalgebra morphisms is componentwise equality of functions. Uniqueness of the universal solution is up to isomorphism of coalgebras (p. 18); nothing finer is claimed.

**Ambiguity A1 (open).** Whether the identification of $M\otimes-$ with $G$ in G2 should be proved as a natural isomorphism of endofunctors of $\mathcal C$, or only objectwise. G4 needs a natural isomorphism, because coalgebras and their morphisms for $G$ and for $M\otimes-$ must correspond. The record requires the natural-isomorphism reading. If only an objectwise identification can be obtained, record the gap in G2; a terminality argument for $G$ alone may be recorded as partial progress but cannot discharge G4 for $M\otimes-$ or change the approved target. Return to the maintainer before considering a narrower scope.

## Prior literature

- [@leinster2011selfsimilarity, Thm. 2.1, p. 12], arXiv v2: §2 pp. 11–12 (the interval system, $G$, Theorems 2.1 and 2.2); Definition 1.1 and Lemma 1.3 p. 7 (coalgebras, fixed points, Lambek's lemma); Definition 2.3 p. 15 and Example 4.2 p. 21 with Theorem 4.11 p. 24 (nondegeneracy); Example 2.4 and diagram (20) p. 16 (the module); Definitions 2.6–2.8 p. 17 and Definition 2.9 p. 18 (equational system, universal solution); Proposition 5.4 p. 30 and Proposition 5.9 p. 33 ($M\otimes-$ preserves nondegeneracy; Set from Top); §6 pp. 34–37 (condition S, the construction of $(I,\iota)$); Warning 6.2 pp. 35–36; Example 6.4 pp. 37–38; Theorem 7.12 p. 45; Corollary 9.7 p. 60; Example 10.5 p. 63; Theorem B.1 p. 72; Appendix A pp. 70–71. The full evidence table, with its hypotheses and ambiguities, is in the [issue #136 audit](../rcds-002-preliminary-definitions.md#evidence-table). Status of these locators: AI-checked in the extracted text and, for the transcribed pages, in renderings; verified by the maintainer against arXiv v2 on 2026-12-18 (L2, [maintainer confirmation on PR #159](https://github.com/cdcavell/RCDS/pull/159#issuecomment-7846285237)). This covers placement, not the paraphrases or the correctness of any statement.
- Freyd's own papers [Fre2, Fre3], to which the source attributes Theorems 2.1 and 2.2, and Lambek's lemma [Lam], were **not read**. They are not cited for any definition or step. If G4 needs one of them, that is a new lookup.

No literature conclusion is drawn: the statement is the source's, and the reproduction checks it in one instance.

## Proof obligations

At activation every obligation is **Open**.

| ID | Proposed statement to prove or refute | Status | Source anchor / required checks |
| --- | --- | --- | --- |
| G1 | With the data transcribed above, $M$ is a module $\mathbb A\nrightarrow\mathbb A$ (a functor $\mathbb A^{\mathrm{op}}\times\mathbb A\to\mathbf{Set}$), it is finite (Definition 2.6) and nondegenerate (Definition 2.7), so $(\mathbb A,M)$ is an equational system (Definition 2.8). | Open | Example 2.4 and diagram (20) p. 16; Definitions 2.6–2.8 p. 17; Example 4.2 p. 21. Check every functoriality equation, including the interchange of the two actions, and count the categories of elements of $M(-,0)$ and $M(-,1)$. For nondegeneracy, check that $M(0,-)$ and $M(1,-)$ are pairs of injections with disjoint images; record that this uses the Example 4.2 characterization (whose general proof, Theorem 4.11, was not read) or check ND1/ND2 (pp. 20–21) directly. |
| G2 | For every $X\in\mathcal C$ there is an isomorphism $M\otimes X\cong G(X)$, natural in $X$, under convention C-1; and $G(X)\in\mathcal C$. | Open | p. 16 (not a numbered result); Appendix A pp. 70–71 for the coend. Compute $(M\otimes X)_0$ and $(M\otimes X)_1$ directly from the coend: list the generating identifications for $\sigma$ and $\tau$ and show they glue exactly the $v$-end of the first copy to the $u$-end of the second. Show where injectivity and disjointness of $u,v$ are used to keep $G(X)$ in $\mathcal C$. Do not cite Propositions 5.4 or 5.8 in place of the computation. Ambiguity A1 applies. |
| G3 | $I=(\{\star\}\rightrightarrows[0,1])$ with $u(\star)=0$, $v(\star)=1$ is in $\mathcal C$, and $\iota$ (identity on $\{\star\}$, $t\mapsto 2t$ into $G(I)_1\cong[0,2]$ under C-2) is a map in $\mathcal C$ and an isomorphism. So $(I,\iota)$ is an $M$-coalgebra and a fixed point. | Open | p. 12, pictures (10) and (11); Definition 1.1 p. 7. Check both commuting squares at $u$ and $v$ and the bijectivity of the doubling map onto the pushout. A fixed point is **not** yet the universal solution. |
| G4 | $(I,\iota)$ is terminal among all $M$-coalgebras in $\mathcal C$ (convention C-3): existence and uniqueness of the coalgebra morphism from every $(X,\xi)$. This is Theorem 2.1. | Open | Theorem 2.1 and its sketch p. 12. State the route used. *Direct route (preferred):* existence from the binary digits of iterates of $\xi$, including well-definedness of the arbitrary left/right choice at the overlap, commutation at $u$ and $v$, and the coalgebra square; uniqueness by a separate argument. *Source route:* Example 10.5 p. 63 (Theorem 2.2 via Corollary 9.7, p. 60) and then Proposition 5.9 p. 33 or the underlying-coalgebra conclusion of Theorem B.1 p. 72 (not merely its existence equivalence). If this route is used, check the exact statements and every hypothesis of the recognition and transfer results, including the category and the candidate's structure map. Name and locate each theorem actually invoked, distinguish a checked statement from an unread proof, and record the draft reproduction as conditional on those results rather than as a self-contained proof. Neither route may assume condition S, Theorem 2.1 or terminality (audit items (a), (c), (d)). |
| G5 | Controls that separate the universal solution from weaker notions: (i) the empty object $(\varnothing\rightrightarrows\varnothing)$ is a fixed point and not terminal; (ii) the restriction of $(I,\iota)$ to the dyadic rationals of $[0,1]$ is a fixed point and not terminal; (iii) if injectivity and disjointness are dropped (all diagrams $X_0\rightrightarrows X_1$, same pushout $G$), the terminal coalgebra is $(\{\star\}\rightrightarrows\{\star\})$, as p. 12 states. | Open | pp. 10, 12, 56. (i) and (iii) restate source remarks; (ii) is a local control not attributed to the source. Each must be proved or refuted, not assumed. For (iii), check first that $G$ is still an endofunctor of the larger category. |
| G6 | Finite validation cases, in exact rational arithmetic: the module table and its axioms; nondegeneracy of $M(0,-)$ and $M(1,-)$; $G$ on a stated finite object of $\mathcal C$; the depth-$n$ truncations of the Example 6.4 complexes for $7/16$, $2/3$ and the five families (29)–(33) for $\tfrac12$, with exact dyadic enclosures (allowing a singleton when a truncation fixes a point); and the digit map of G4 on stated dyadic inputs. Before testing, record the ordered, typed sector sequences of each case against the rendered source, orientation of composition, truncation depth convention and expected rational outputs independently of the implementation. Check that each enclosure contains its stated value, without inferring equality of infinite complexes. | Open | Example 6.4 pp. 37–38. Computations illustrate G1–G4 and can refute a transcription; they never discharge G1–G5. No limit object is inferred from truncations (Warning 6.2). Any code is C# in `RCDS.Core`, under #138. |

**Negative outcomes.** If any of G1–G6 fails as stated, keep its wording and record the failing step, counterexample or source mismatch: for example a transcription error in diagram (20), an identification of $M\otimes-$ with $G$ that fails or holds only objectwise, or a step of Theorem 2.1 that cannot be completed without the unread Freyd sources. Do not change the category, the module, the comparison class or the candidate $(I,\iota)$ to force a positive result.

**Acceptance criterion.** The reproduction agrees with the source if G1–G4 are each supported by a written, checked argument and the reproduced statement is Theorem 2.1 as transcribed, with every hypothesis used listed and every relied-on source result named. G5 and G6 must be reconciled with the outcome, including any unrun cases and their recorded reasons if a stop condition intervenes. Classify individual results according to the existing [claim classification](../research-methodology.md#claim-classification): a successful source reproduction is provisional pending independent review (#141), with any dependence on named source results stated as a qualification, not a new claim class. Record local controls, computational findings, counterexamples and unresolved steps separately; no finding is inferred merely from activation.

**Stop rule.** Stop when G1–G6 are written up and checked, or when a blocking failure is recorded. Record every obligation's disposition, including blocked or unattempted obligations and validation cases, rather than silently marking them complete. Stop and return to the maintainer for a scope decision if lookup L1 finds the transcribed data wrong in a way that changes the system, if G2 fails, or if G4 cannot be completed by either route without assuming the conclusion. Anything beyond the exclusions below needs a new maintainer decision.

**Lookup L1 (closed 2026-12-18).** The transcriptions in [Definitions and assumptions](#definitions-and-assumptions) were made by Anthropic Claude from 130 dpi renderings of arXiv v2 pp. 11, 12, 16, 37, 38 and 63 (the PDF whose checksum is given above, downloaded from arxiv.org on 2026-12-18). On 2026-12-18 the maintainer checked these pages against the rendered arXiv v2 PDF and confirmed the transcriptions, including diagram (20) and the diagram reading behind convention C-1 ([maintainer confirmation on PR #159](https://github.com/cdcavell/RCDS/pull/159#issuecomment-7846285237)). This discharges the issue #136 outstanding item *rendered-page transcription*. It confirms transcriptions, not any mathematics. The [Edinburgh author preprint](https://www.pure.ed.ac.uk/ws/files/16950020/A_general_theory_of_self_similarity.pdf) was not used for L1; supplementary author-copy checks in the earlier source audit remain documented separately.

**Lookup L2 (closed 2026-12-18).** The maintainer verified the evidence-table locators of the issue #136 audit against the rendered arXiv v2 PDF ([maintainer confirmation on PR #159](https://github.com/cdcavell/RCDS/pull/159#issuecomment-7846285237)), discharging outstanding item 1 of that audit with arXiv v2 kept as the locator edition. The full published version was not read; the #136 audit records supplementary indexed journal-text checks. Page locators do not transfer to it. The maintainer explicitly approved arXiv v2 as the authoritative locator edition and [closed issue #136 as completed](https://github.com/cdcavell/RCDS/issues/136) on 2026-12-18.

## Computational artifacts

None yet. Finite C# checks for G6 may be added under #138 in `RCDS.Core`. A laboratory specimen is conditional and tracked under #140. A finite computation illustrates; it never discharges G1–G5.

## Results

None yet.

## Counterexamples and failed approaches

None yet.

## Limitations and open steps

- **Excluded:**
  - the topological Theorem 2.2, except as the cited route in G4;
  - general equational systems, condition S beyond what G4 needs for this system, and the general construction of §6 beyond inspecting Example 6.4;
  - the variants $M^{(k)}$ for $k\ge3$ (p. 63), the circle and other §10 examples, Julia sets (Conjecture 2.11), subdivisions and products of systems;
  - the discrete Cantor system (candidate C0), recorded in the audit as a fallback and not selected;
  - metric, iterated-function-system and embedding structure (p. 14);
  - recoverability of components (R2) and reversibility at every depth;
  - categories other than $\mathbf{Set}$, a general theory of self-similarity, physical fractals, spacetime, the emergence of time and any originality claim.
- **Open source questions carried from issue #136.** Audit items (a)–(e) of the [candidate construction](../rcds-002-preliminary-definitions.md#candidate-construction-identified-not-selected) are assigned to G2 (item b), G4 (items a, c, d) and G6 (item e).
- **No dependency on another record.** No statement, definition or computation from RCDS-001, RCDS-003, RCDS-005 or RCDS-006 is used, and none of their review statuses (#122, #104, #21, #89) is affected. RCDS-003 also studies a terminal coalgebra, of $X\mapsto X\times X$ on sets; that is a different functor and nothing is imported. Any comparison belongs to #139 and must cite exact statements with their provisional status.
- **No physical or temporal interpretation.** The interval here is a set with two marked points. No novelty is claimed.

## Review status

| Part | Reviewer | Date | Outcome |
| --- | --- | --- | --- |
| Primary-source audit (issue #136) | Anthropic Claude; OpenAI ChatGPT follow-up | 2026-12-18 | AI-checked locators in arXiv v2. Not a review of mathematics. |
| Source locators (L2) | Christopher D. Cavell (maintainer) | 2026-12-18 | Evidence-table locators verified against arXiv v2 ([maintainer confirmation on PR #159](https://github.com/cdcavell/RCDS/pull/159#issuecomment-7846285237)). Placement only; not a review of paraphrases or mathematics. |
| Construction selection and activation (issue #137) | Christopher D. Cavell (selection and authorization); Anthropic Claude (AI-assisted drafting) | 2026-12-18 | C1 selected; G1–G6 open; no proof reviewed. |
| Transcriptions (L1) | Christopher D. Cavell (maintainer) | 2026-12-18 | Transcriptions of pp. 11, 12, 16, 37, 38 and 63, including diagram (20), confirmed ([maintainer confirmation on PR #159](https://github.com/cdcavell/RCDS/pull/159#issuecomment-7846285237)). Not a review of G1–G6. |
| Independent mathematical review | Not assigned; tracked in #141 | Not started | Pending. |

## Manuscript sections

The [living preprint](../paper/preprint.md) lists RCDS-002 as active with its bounded target and no results (revision 2). No draft finding is summarized there; [issue #142](https://github.com/cdcavell/RCDS/issues/142) reconciles the preprint with the outcome.

## Revision history

| Date | Change |
| --- | --- |
| 2026-12-18 | Initial record (issue #137), written with AI assistance (Anthropic Claude) at the maintainer's request after the maintainer selected candidate C1. Transcribes the interval system from rendered pages of arXiv v2 (pp. 11, 12, 16, 37, 38, 63), including diagram (20); records conventions C-1 to C-3 and ambiguity A1; distinguishes universal solution from fixed point, underlying-set bijection, product and truncation; lists G1–G6 and lookups L1 (transcriptions) and L2 (locators). All obligations are open. Activation takes effect in the register when the maintainer merges the activation pull request. |
| 2026-12-18 | Maintainer confirmation recorded with AI assistance (Anthropic Claude) at the maintainer's request: L1 (transcriptions) and L2 (issue #136 locators) closed ([maintainer confirmation on PR #159](https://github.com/cdcavell/RCDS/pull/159#issuecomment-7846285237)); review-status rows added. No obligation, scope or definition changed; G1–G6 remain open. |
| 2026-12-18 | Follow-up activation review with AI assistance (OpenAI ChatGPT): clarifies the natural-isomorphism and terminality dependency, source-route prerequisites, exact finite-validation inputs and stop/classification rules; records the maintainer's #136 closure and edition approval. No proof, result, target, claim class or review outcome added; G1–G6 remain open. |
