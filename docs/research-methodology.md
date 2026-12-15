# Research methodology

RCDS follows the mathematics wherever it leads. The Eden Hypothesis motivates topic selection, not acceptance criteria. The repository name is a working designation, not a claim of a new established theory.

## Investigation lifecycle

1. **Scope:** identify a question, primary references, source version and exact theorem or section. Check subsequent literature, corrections and known solutions.
2. **Formalize:** state the category, objects, morphisms, domains, assumptions and notation. Identify which definitions come from sources and which are local conventions.
3. **Reproduce:** reconstruct the published argument or construction before extending it. Record deviations and unresolved steps.
4. **Challenge:** seek counterexamples, degenerate cases and alternative assumptions. Separate necessary from sufficient conditions.
5. **Experiment:** when useful, implement a finite or numerical specimen with explicit approximation bounds, parameters, dependencies, seeds and reproducible commands.
6. **Evaluate:** distinguish logical proof, computational evidence, failed reproduction and conjecture. Report negative and inconclusive findings.
7. **Review and publish:** record sources, validation, limitations and revision history. Request independent scrutiny where feasible.

## Traceability chain

Every active investigation records an explicit chain from its question to any manuscript text that relies on it:

**Question → Definitions → Prior literature → Proof obligations → Computational artifact → Result → Limitations → Review status → Manuscript section**

| Link | What the investigation record holds |
| --- | --- |
| Question | The precise question, its scope and what would count as an answer, including a negative one. |
| Definitions | The objects, spaces, orders, maps and assumptions, marking which come from sources and which are local conventions. |
| Prior literature | Primary references with exact locators, later literature and corrections, and what is already established. A contribution is claimed only after this link is complete. |
| Proof obligations | Each statement that must be proved or refuted, listed separately, with its status: open, proved, refuted or shown to be known. |
| Computational artifact | Code, notebooks or data that illustrate or check a finite case, with environment, exact commands, inputs, tolerances and outputs. An artifact supports a proof obligation; it never discharges an infinite-dimensional one. "None" is a valid entry. |
| Result | What was established, with its claim classification, including counterexamples and failed approaches. |
| Limitations | What the result does not show, and the assumptions it depends on. |
| Review status | Who checked which part, and when. Unreviewed work stays labelled as such. |
| Manuscript section | The working-paper section that cites the result, if any. Manuscript text never runs ahead of the earlier links. |

A link that has not been reached yet is recorded as such rather than left out, so a reader can see how far an investigation has progressed and where it stopped. GitHub issues may track the execution of individual links, but the investigation record remains the authoritative research record.

## Claim classification

| Classification | Required evidence |
| --- | --- |
| Established result | Primary reference and precise hypotheses |
| Reproduction | Source locator and independently checked derivation or implementation |
| Alternative proof | Complete argument and attribution of the original theorem |
| Conjecture | Explicit statement, assumptions and current literature status |
| Counterexample | Concrete construction satisfying the relevant hypotheses |
| Computational finding | Reproducible inputs, procedure, output and limitations |
| Candidate original result | Complete argument, prior-art review and explicit novelty caveat |
| Interpretation | Clearly separated philosophical or physical discussion |
| Derived from local definitions | Complete derivation from identified local conventions or definitions, with no external attribution or originality claim |
| Unclassified: source pending | Complete argument, the open literature lookup that will settle the class, and an explicit statement that no originality is claimed |
| Proved, source not located | Complete argument, the completed literature lookup with its scope and stopping point, and an explicit statement that no originality is inferred |

*Unclassified: source pending* is temporary. It is for a claim that has a complete argument and is expected to be a standard result, but whose source has not been located yet. It is allowed only while a lookup for that claim is open, and the record names the lookup (for example an issue). When the lookup ends, the class is replaced. If a source is found, the claim becomes a *reproduction*, which still requires the independent check of the derivation. If the lookup ends without a source, the claim becomes *proved, source not located*: the record states that no source was located in the checked sources and that no originality is inferred from that absence, and no novelty review follows. That label records the bounded search outcome; it does not suggest that an elementary or standard result is absent from the literature. It never becomes a *reproduction* without a checked source and exact locator. A *candidate original result* needs its own explicit novelty claim and prior-art review; a failed lookup is not one.

*Derived from local definitions* is for a result obtained only by unfolding conventions or definitions chosen within the investigation, using explicit witnesses, substitution, equality and elementary logic recorded in the derivation. Before assigning it, the record identifies every local premise and states why no external theorem, standard lemma or source-derived premise is being applied. The class does not require a literature lookup because it asserts only an internal consequence of those premises; it makes no literature-status or originality claim.

Use a source-bearing or source-pending class instead when the argument materially applies an external result or standard named property, or when a literature lookup has already been opened for the statement. A short proof is not by itself a reason to use *derived from local definitions*, and this class cannot replace the outcome of a completed lookup. Adding or materially changing a claim class is a methodology decision: record the maintainer decision in the affected investigation's revision history and in the changelog.

A proof must justify each inference under its stated assumptions. Numerical agreement is not a general proof; a failed test is not a counterexample unless the tested instance satisfies the hypotheses. Formal verification claims must identify the proof system and trusted assumptions.

## Initial mathematical distinctions

- A smooth ordered manifold is not automatically a Lorentzian spacetime; distinguish order preservation from physical causality.
- An invertible coalgebra structure map is a fixed-point isomorphism, not automatically a final coalgebra or a proof of nontrivial self-similarity.
- A forward unfolding chain does not by itself establish a limit, colimit or an unbounded bidirectional family.
- Distinguish a causal-past boundary, a cosmological particle horizon and an observational equivalence relation.
- An observation map with a nontrivial kernel models information loss under that map; it does not establish necessary limits for every internal observer.
- Restricting an existing causal order does not derive emergent time.

## Research record template

Investigation records follow the [traceability chain](#traceability-chain) and the [record template](investigations/README.md#record-template). Each record also gives the identifier, contributors and highest claim classification reached, keeps counterexamples and failed approaches, and has a revision history. For experiments include environment, exact commands, input provenance, tolerances and output artifacts. Link the relevant entry in [research status](../RESEARCH_STATUS.md).

Physical claims require a specified empirical model, measurable predictions and comparison with existing explanations. Mathematical consistency alone is not empirical confirmation.
