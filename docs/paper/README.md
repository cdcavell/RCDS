# RCDS working paper

This folder holds the RCDS working paper: a manuscript written alongside the research and revised as investigations produce results, counterexamples or dead ends. It contains no manuscript text yet. Sections are added only when the investigations they draw on have something to report.

The paper is a synthesis, not the research record. Derivations, failed attempts, counterexamples and open steps belong in the [investigation records](../investigations/README.md); the paper presents what those records support and links back to them.

## Rules for manuscript text

- **Every claim names its source.** Each claim cites its primary literature or the investigation record that supports it, and carries the classification from the [research methodology](../research-methodology.md#claim-classification): established result, reproduction, conjecture, computational finding and so on.
- **Status matches the register.** A claim's status in the paper never runs ahead of its investigation's status in [RESEARCH_STATUS.md](../../RESEARCH_STATUS.md).
- **Computation is not proof.** A computational finding is reported with its inputs, procedure, software version and limitations, and is never presented as a general proof.
- **Negative results stay in.** Failed reproductions, counterexamples and abandoned approaches are reported where they bear on a section.
- **Interpretation is kept apart.** Philosophical or physical interpretation goes in clearly marked discussion, separate from mathematical findings. The Eden Hypothesis motivates topics, not conclusions.
- **Attribution follows the [attribution policy](../attribution-policy.md).**

## Writing format

Sections are Markdown files in this folder, written in the subset of Pandoc Markdown that the site builder renders, so that the same sources can later be typeset by Pandoc or Quarto without rewriting:

- Inline math as `$...$` and display math as `$$...$$`, in TeX notation. Use `\$` for a literal dollar sign.
- Citations as `[@key]`, `[@key, p. 12]`, `[@a; @b]`, or `[-@key]` for the year only, where each key is an entry in [`literature/bibliography.bib`](../../literature/bibliography.bib).

The project site renders math as MathML and links citations to the [references](../../literature/bibliography.bib) page. A build fails on math that cannot be converted or on a citation key that is not in the bibliography, so pull requests that break either are caught before merge.

## Licence

The manuscript text is documentation, licensed under [CC BY 4.0](../../LICENSE-CC-BY-4.0.txt); code in the repository is under the [MIT License](../../LICENSE.txt). See the [License section of the README](../../README.md#license).

## Not yet decided

- **PDF output.** A typeset PDF, and the toolchain that produces it, will be chosen when the paper has mathematical content to typeset. Any toolchain will be pinned and verified like the rest of the build.
- **Archival.** The repository is archived on Zenodo as software. Whether the paper receives its own archival record and DOI will be decided when it reaches a citable state.
