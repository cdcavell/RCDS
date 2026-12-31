"""Build the RCDS project site.

Copies the static files in site/ and renders the repository's documentation
into HTML pages that share the site's layout. Markdown pages may contain TeX
math ($...$ and $$...$$), converted to MathML at build time, and Pandoc-style
citations ([@key]) of entries in the bibliography; an unknown key or math that
cannot be converted fails the build. The Markdown and BibTeX files
stay where they are and remain the only source; this script never writes
inside the repository except to the output directory.

Usage:
    python eng/site/build_site.py --out _site

Requires the packages in eng/site/requirements.txt.
"""

from __future__ import annotations

import argparse
import html
import os
import posixpath
import re
import shutil
import unicodedata
import xml.etree.ElementTree as ET
from dataclasses import dataclass
from pathlib import Path
from urllib.parse import quote, unquote, urlsplit

import markdown
from latex2mathml.converter import convert as latex_to_mathml
from markdown.blockprocessors import HashHeaderProcessor
from markdown.extensions import Extension
from markdown.inlinepatterns import InlineProcessor
from markdown.preprocessors import Preprocessor
from markdown.treeprocessors import Treeprocessor

SITE_URL = "https://cdcavell.github.io/RCDS/"
REPO_URL = "https://github.com/cdcavell/RCDS"
LABORATORY_URL = "https://rcds-laboratory.azurewebsites.net/Laboratory"  # Links to it open in a new tab.
BIBLIOGRAPHY = "literature/bibliography.bib"
REFERENCES_PAGE = "references.html"

# Repository Markdown files published at the site root. Every Markdown file
# under docs/ is also published, as docs/<path>/<name>.html; a README.md
# becomes the index.html of its folder. Folders whose names start with "." or
# "_" are skipped.
ROOT_DOCUMENTS = {
    "RESEARCH_STATUS.md": "research-status.html",
    "CHANGELOG.md": "changelog.html",
    "CONTRIBUTING.md": "contributing.html",
}

# Page descriptions (meta description and Open Graph) for pages whose first
# paragraph is not a good summary, for example because it holds TeX or a
# table of contents. Other pages use their first paragraph. Keep each one
# accurate and bounded: no finding is independently validated.
PAGE_DESCRIPTIONS = {
    "RESEARCH_STATUS.md": (
        "Authoritative register of the RCDS (Recursive Causal Differentiable Structure) investigations: status, "
        "current priority and what is not claimed. No finding is independently validated."
    ),
    "docs/independent-review.md": (
        "Independent human review is invited for single bounded proof obligations in RCDS (Recursive Causal "
        "Differentiable Structure): functional analysis, category theory and coalgebra, finite-dimensional linear "
        "algebra, Lorentzian causality and relational quantum clocks. Six separate RCDS-008 to RCDS-013 literature "
        "and methodology reviews, reviewer-discovery priorities and public reporting instructions. No finding is independently validated."
    ),
    "docs/alpha-5-review-packet.md": (
        "Commit-pinned RCDS alpha-5 review packet: 21 bounded proof obligations, typed construction cards and "
        "reproduction commands. Provisional draft results; independent human review invited."
    ),
    "docs/rcds-001-review-packet.md": (
        "Commit-pinned RCDS-001 review packet: one guarded feedback loop on streams in sets (Basold and Ralaivaosaona "
        "2023), Q1–Q6, the Theorem 4 section obstruction and failure checks. Provisional; independent review invited (#122)."
    ),
    "docs/rcds-002-review-packet.md": (
        "Commit-pinned RCDS-002 review packet: Freyd's interval theorem in sets (Leinster 2011, Theorem 2.1), Lemma P, "
        "G1–G6 and two bounded comparisons. Provisional draft arguments; independent human review invited (#141)."
    ),
    "docs/rcds-003-review-packet.md": (
        "Commit-pinned RCDS-003 review packet: product endofunctor on sets, P1–P6, source locators, fixed "
        "points and universal properties. Provisional draft arguments; independent human review invited (#104)."
    ),
    "docs/rcds-004-review-packet.md": (
        "Commit-pinned RCDS-004 review packet: finite causal sets induced in a causal spacetime (Bombelli et al. 1987, "
        "condition (1)), E1–E6, controls and the bounded bridge to RCDS-005. Provisional; independent review invited (#187)."
    ),
    "docs/rcds-005-review-packet.md": (
        "Commit-pinned RCDS-005 review packet: even/odd splitting on real l2, D1–D8, P1–P7, the verified P2 source "
        "disposition, counterexamples and classifications. Independent review invited (#21)."
    ),
    "docs/rcds-006-review-packet.md": (
        "Commit-pinned RCDS-006 review packet: exact joint linear observation, P1–P3, common-kernel reduction, "
        "six validation groups, sources and limits. Provisional; independent review invited (#89)."
    ),
    "docs/rcds-007-review-packet.md": (
        "Commit-pinned RCDS-007 review packet: one finite Page-Wootters conditional-clock instance, O1–O5, "
        "the A1–A8 audit, source fidelity, controls and limits. Provisional; independent review invited (#204)."
    ),
    "docs/rcds-008-phase-0-review-packet.md": (
        "Commit-pinned RCDS-008 Phase 0 literature and methodology review invitation: source fidelity, "
        "planning definitions, 26 routes, eight gates and bounded C0; Planned, not independently reviewed (#232)."
    ),
    "docs/rcds-009-phase-0-review-packet.md": (
        "Commit-pinned RCDS-009 Phase 0 literature and methodology review invitation: intrinsic polarity, "
        "source fidelity, thirteen routes, eight gates and bounded C0; Planned, not independently reviewed (#250)."
    ),
    "docs/rcds-010-phase-0-review-packet.md": (
        "Commit-pinned RCDS-010 Phase 0 literature and methodology review invitation: declared time and opposition, "
        "source fidelity, seven routes, eight gates and bounded C0; Planned, not independently reviewed (#266)."
    ),
    "docs/rcds-011-planning-review-packet.md": (
        "Commit-pinned RCDS-011 Phases 0–5 literature and methodology review invitation: port-labeled graph views, "
        "source fidelity, Boolean controls, eight gates and Revise/defer; Planned, not independently reviewed (#276)."
    ),
    "docs/rcds-004-expansion-preliminary-definitions.md": (
        "RCDS-004 expansion: what finite and complete causal orders determine about geometry. "
        "Planning only. RB5 is selected but not activated and awaits independent review and literature verification."
    ),
    "docs/rcds-006-expansion-preliminary-definitions.md": (
        "RCDS-006 expansion: what one known update does to the distinctions a fixed observation makes. "
        "Planning only. C0, no suitable bounded target; one finite comparison is a partial analogy. Not independently reviewed."
    ),
    "docs/paper/preprint.md": (
        "Living preprint synthesizing the active RCDS (Recursive Causal Differentiable Structure) investigations. "
        "Provisional; not peer reviewed and not independently reviewed."
    ),
    "docs/investigations/RCDS-001.md": (
        "RCDS-001 record: one guarded feedback loop on streams in the category of sets, following Basold and "
        "Ralaivaosaona (2023). Provisional draft results; independent human review pending (issue #122)."
    ),
    "docs/investigations/RCDS-002.md": (
        "RCDS-002 record: Freyd's interval system in the category of sets and its universal solution (Leinster 2011, "
        "Theorem 2.1). Provisional draft arguments for G1–G6; independent mathematical review not yet completed (#141)."
    ),
    "docs/investigations/RCDS-003.md": (
        "RCDS-003 record: fixed points of the product endofunctor X ↦ X × X on sets, initial algebras and terminal "
        "coalgebras. Provisional draft results; independent human review pending (issue #104)."
    ),
    "docs/investigations/RCDS-004.md": (
        "RCDS-004 record: finite sets of events in a causal spacetime with the induced causal relation, as causal sets "
        "in the sense of Bombelli et al. (1987), embedding condition (1) only. Activated 2026-12-19; all obligations open (#184)."
    ),
    "docs/investigations/RCDS-005.md": (
        "RCDS-005 record: even/odd splitting of real square-summable sequences ℓ², norms, smoothness and orders. "
        "Accepted by the maintainer without independent review, which stays open (issue #21)."
    ),
    "docs/investigations/RCDS-006.md": (
        "RCDS-006 record: joint linear observation on a finite-dimensional real vector space and finite reduction "
        "preserving the common kernel. Provisional draft results; independent human review pending (issue #89)."
    ),
    "docs/investigations/RCDS-007.md": (
        "RCDS-007 record: one bounded Page-Wootters conditional-clock reproduction in the original finite spin model. "
        "Draft outcome mixed and provisional; independent human review pending (issue #204)."
    ),
}

# Files in site/ that document the site itself rather than belong on it.
SITE_EXCLUDE = {"README.md"}


@dataclass(frozen=True)
class Page:
    source: str  # repository path, POSIX separators
    output: str  # site path, POSIX separators


def discover_pages(repo: Path) -> list[Page]:
    pages = [Page(src, out) for src, out in ROOT_DOCUMENTS.items() if (repo / src).is_file()]
    docs = repo / "docs"
    for path in sorted(docs.rglob("*.md")):
        relative = path.relative_to(docs)
        if any(part.startswith((".", "_")) for part in relative.parts[:-1]) or not path.is_file():
            continue
        name = "index" if relative.name == "README.md" else relative.stem
        output = posixpath.join("docs", *relative.parts[:-1], f"{name}.html")
        pages.append(Page(f"docs/{relative.as_posix()}", output))
    sources: dict[str, str] = {}
    for page in pages:
        if page.output in sources:
            raise SystemExit(f"{page.source} and {sources[page.output]} would both be published as {page.output}; rename one.")
        sources[page.output] = page.source
    return pages


def published_paths(pages: list[Page]) -> dict[str, str]:
    """Map repository paths to site paths, including folders with a README."""
    published = {page.source: page.output for page in pages}
    for page in pages:
        if posixpath.basename(page.source) == "README.md" and page.source.startswith("docs/"):
            published[posixpath.dirname(page.source)] = page.output
    return published


def relative_url(from_output: str, to_output: str) -> str:
    """URL of to_output relative to the page at from_output."""
    start = posixpath.dirname(from_output) or "."
    return posixpath.relpath(to_output, start)


def root_prefix(output: str) -> str:
    depth = output.count("/")
    return "../" * depth or "./"


def primary_header_template(homepage: str) -> str:
    """Reuse the homepage's canonical header, with project-relative links."""
    headers = re.findall(r'(?ms)^  <header class="site-header">.*?^  </header>', homepage)
    if len(headers) != 1:
        raise SystemExit("site/index.html must contain exactly one canonical site header.")

    def prefix_link(match: re.Match[str]) -> str:
        href = match.group(1)
        parts = urlsplit(href)
        if parts.scheme or parts.netloc:
            return match.group(0)
        if href.startswith("/") or href.startswith("../"):
            raise SystemExit(f"Site header link must be relative to the homepage: {href}")
        # A fragment belongs to the homepage, not the generated document.
        # Preserve external links, and avoid an extra './' on the brand link.
        return 'href="{root}' + (href[2:] if href.startswith("./") else href) + '"'

    return re.sub(r'href="([^"]*)"', prefix_link, headers[0])


class LinkRewriter(Treeprocessor):
    """Point repository-relative links at published pages or at GitHub."""

    def __init__(self, md: markdown.Markdown, page: Page, published: dict[str, str], repo: Path) -> None:
        super().__init__(md)
        self.page = page
        self.published = published
        self.repo = repo

    def run(self, root: ET.Element) -> None:
        for element in root.iter():
            attribute = {"a": "href", "img": "src"}.get(element.tag)
            value = element.get(attribute) if attribute else None
            if value:
                element.set(attribute, self.rewrite(value, raw=element.tag == "img"))
                if element.tag == "a" and (value == LABORATORY_URL or value.startswith((LABORATORY_URL + "/", LABORATORY_URL + "#"))):
                    element.set("target", "_blank")
                    element.set("rel", "noopener")

    def rewrite(self, url: str, raw: bool = False) -> str:
        parts = urlsplit(url)
        # Absolute URLs, scheme-relative URLs, in-page anchors and
        # root-relative paths are left alone.
        if parts.scheme or parts.netloc or not parts.path or parts.path.startswith("/"):
            return url
        target = posixpath.normpath(posixpath.join(posixpath.dirname(self.page.source), unquote(parts.path)))
        if target == ".." or target.startswith("../"):
            return url  # Points outside the repository; nothing to map it to.
        fragment = f"#{parts.fragment}" if parts.fragment else ""
        if target in self.published and not raw:
            return relative_url(self.page.output, self.published[target]) + fragment
        query = f"?{parts.query}" if parts.query else ""
        # Files in site/ are copied to the site root, so a document can show a
        # local asset such as a diagram (../site/assets/...) on GitHub and on
        # the site alike.
        site_path = posixpath.relpath(target, "site") if target.startswith("site/") else None
        if site_path and site_path not in SITE_EXCLUDE and (self.repo / target).is_file():
            return relative_url(self.page.output, site_path) + query + fragment
        if target == ".":
            return REPO_URL + query + fragment
        kind = "raw" if raw else "tree" if (self.repo / target).is_dir() else "blob"
        return f"{REPO_URL}/{kind}/main/{quote(target)}{query}{fragment}"


class LinkRewriterExtension(Extension):
    def __init__(self, page: Page, published: dict[str, str], repo: Path) -> None:
        super().__init__()
        self.page = page
        self.published = published
        self.repo = repo

    def extendMarkdown(self, md: markdown.Markdown) -> None:  # noqa: N802 (Markdown API name)
        md.treeprocessors.register(LinkRewriter(md, self.page, self.published, self.repo), "rcds_links", 1)


# --- Math and citations ---------------------------------------------------
#
# The syntax follows Pandoc's, so the same sources can later be rendered by
# Pandoc or Quarto: $...$ is inline math (no space after the opening or before
# the closing dollar, and no digit after the closing one, so "$5 and $10" stays
# text; it may wrap onto the next line of a paragraph), $$...$$ is display
# math, and \$ is a literal dollar sign. Math in
# code spans and code blocks is left alone.


class BuildError(Exception):
    pass


_UNKNOWN_COMMAND = re.compile(r">(\\[A-Za-z]+)<")


def tex_to_mathml(tex: str, display: bool) -> str:
    """Convert TeX math to MathML that keeps the TeX source as an annotation."""
    source = tex.strip()
    if not source:
        raise BuildError("empty math")
    try:
        mathml = latex_to_mathml(source, display="block" if display else "inline")
    except Exception as error:  # latex2mathml raises many exception types
        raise BuildError(f"cannot convert math ${source}$: {type(error).__name__} {error}".rstrip()) from error
    unknown = _UNKNOWN_COMMAND.search(mathml)
    if unknown:
        raise BuildError(f"unsupported command {unknown.group(1)} in math ${source}$")
    head, _, rest = mathml.partition(">")
    body = rest.removesuffix("</math>")
    annotation = f'<annotation encoding="application/x-tex">{html.escape(source, quote=False)}</annotation>'
    return f"{head}><semantics><mrow>{body}</mrow>{annotation}</semantics></math>"


class MathProcessor(InlineProcessor):
    def __init__(self, pattern: str, md: markdown.Markdown, display: bool, errors: list[str]) -> None:
        super().__init__(pattern, md)
        self.display = display
        self.errors = errors

    def handleMatch(self, m: re.Match[str], data: str):  # noqa: N802 (Markdown API name)
        try:
            mathml = tex_to_mathml(m.group(1), self.display)
        except BuildError as error:
            self.errors.append(str(error))
            return m.group(0), m.start(0), m.end(0)
        return self.md.htmlStash.store(mathml), m.start(0), m.end(0)


DISPLAY_MATH = r"(?<!\\)\$\$(.+?)(?<!\\)\$\$"
INLINE_MATH = r"(?<![\\$])\$(?![\s$])((?:[^$\\]|\\.)+?)(?<!\s)\$(?!\d)"

# [@key], [@key, p. 3], [-@key] (year only) and [@a; @b], as in Pandoc; a
# citation may wrap onto the next line of a paragraph.
CITATION = r"\[(-?@[^\[\]]+)\]"
_CITATION_ITEM = re.compile(r"^\s*(-?)@([\w][\w:.#$%&+?<>~/-]*?)\s*(?:,\s*(\S.*?))?\s*$", re.DOTALL)


def family_names(raw: str) -> list[str]:
    families = []
    for name in split_names(raw):
        if name.lower() == "others":
            families.append("others")
            continue
        depth, cut = 0, -1
        for index, char in enumerate(name):
            depth += {"{": 1, "}": -1}.get(char, 0)
            if char == "," and depth == 0:
                cut = index
                break
        if cut >= 0:
            families.append(latex_to_text(name[:cut]))
        else:
            text = latex_to_text(name)
            if name.strip().startswith("{") and name.strip().endswith("}"):
                families.append(text)  # A braced corporate name stays whole.
                continue
            # "First von Last": as in BibTeX, the family name starts at the
            # first lowercase word before the last one, so "Ludwig van
            # Beethoven" and "van Beethoven, Ludwig" get the same label. With no
            # given name ("van Gogh"), the particle still belongs to the family.
            words = text.split()
            start = next((i for i, word in enumerate(words[:-1]) if word[:1].islower()), len(words) - 1)
            families.append(" ".join(words[start:]))
    return families


def citation_label(entry: BibEntry, year_only: bool = False) -> str:
    year = latex_to_text(entry.fields.get("year", "")).strip() or "n.d."
    if year_only:
        return year
    names = family_names(entry.fields.get("author") or entry.fields.get("editor") or "")
    if not names:
        who = latex_to_text(entry.fields.get("title", entry.key))
    elif len(names) == 1:
        who = names[0]
    elif len(names) == 2 and names[1] != "others":
        who = f"{names[0]} and {names[1]}"
    else:
        who = f"{names[0]} et al."
    return f"{who} {year}"


class CitationProcessor(InlineProcessor):
    def __init__(self, md: markdown.Markdown, page: Page, entries: dict[str, BibEntry], errors: list[str]) -> None:
        super().__init__(CITATION, md)
        self.page = page
        self.entries = entries
        self.errors = errors

    def handleMatch(self, m: re.Match[str], data: str):  # noqa: N802 (Markdown API name)
        items = [_CITATION_ITEM.match(item) for item in m.group(1).split(";")]
        if not all(items):
            return None, None, None  # Not a citation; leave it to the other patterns.
        bibliography = relative_url(self.page.source, BIBLIOGRAPHY)
        span = ET.Element("span", {"class": "citation"})
        span.text = "("
        last: ET.Element | None = None
        for index, item in enumerate(items):
            suppress, key, locator = item.group(1), item.group(2), item.group(3)
            entry = self.entries.get(key)
            if entry is None:
                self.errors.append(f"unknown citation key @{key}")
                return m.group(0), m.start(0), m.end(0)
            if index:
                last.tail = (last.tail or "") + "; "
            link = ET.SubElement(span, "a", {"href": f"{bibliography}#{key}"})
            link.text = citation_label(entry, year_only=bool(suppress))
            link.tail = f", {' '.join(locator.split())}" if locator else ""
            last = link
        last.tail = (last.tail or "") + ")"
        return span, m.start(0), m.end(0)


class DisplayMathPreprocessor(Preprocessor):
    """Convert display math that starts a line before block parsing.

    Without this, a line inside $$...$$ that looks like Markdown block syntax
    (a blank line, "- x", "1. x", "# x") would split the formula, leaving raw
    TeX that is never validated. Runs after fenced code blocks are stashed, so
    their contents are untouched, and skips lines inside a code span that
    spans several lines of a paragraph.
    """

    _OPEN = re.compile(r"^( {0,3})\$\$")

    def __init__(self, md: markdown.Markdown, errors: list[str]) -> None:
        super().__init__(md)
        self.errors = errors

    @staticmethod
    def _in_code_span(before: list[str], after: list[str]) -> bool:
        """True if a backtick run opened in `before` is closed in `after`.

        `before` holds the paragraph's lines up to the current one and
        `after` the paragraph's remaining lines, from the current one on.
        """
        width = 0
        for run in re.finditer(r"`+", "\n".join(before)):
            if not width:
                width = len(run.group(0))
            elif len(run.group(0)) == width:
                width = 0
        if not width:
            return False
        return any(len(run.group(0)) == width for run in re.finditer(r"`+", "\n".join(after)))

    def run(self, lines: list[str]) -> list[str]:
        out: list[str] = []
        paragraph_start = 0
        i = 0
        while i < len(lines):
            if not lines[i].strip():
                paragraph_start = i + 1
            opened = self._OPEN.match(lines[i])
            if opened:
                paragraph_end = next((j for j in range(i, len(lines)) if not lines[j].strip()), len(lines))
                if self._in_code_span(lines[paragraph_start:i], lines[i:paragraph_end]):
                    opened = None
            if not opened:
                out.append(lines[i])
                i += 1
                continue
            indent = opened.group(1)
            text = lines[i][opened.end() :]
            end = i
            while "$$" not in text and end + 1 < len(lines):
                end += 1
                text += "\n" + lines[end]
            tex, closed, rest = text.partition("$$")
            if not closed:
                self.errors.append("display math opened with $$ is never closed")
                out.extend(lines[i:])
                break
            try:
                placeholder = self.md.htmlStash.store(tex_to_mathml(tex, display=True))
            except BuildError as error:
                self.errors.append(str(error))
                placeholder = "$$" + tex + "$$"
            out.append(indent + placeholder + rest)
            i = end + 1
            paragraph_start = i
        return out


class MathCitationExtension(Extension):
    def __init__(self, page: Page, entries: dict[str, BibEntry], errors: list[str]) -> None:
        super().__init__()
        self.page = page
        self.entries = entries
        self.errors = errors

    def extendMarkdown(self, md: markdown.Markdown) -> None:  # noqa: N802 (Markdown API name)
        md.preprocessors.register(DisplayMathPreprocessor(md, self.errors), "rcds_display_math_block", 24)
        if "$" not in md.ESCAPED_CHARS:
            md.ESCAPED_CHARS.append("$")
        # Code spans (backtick, 190) still win; math comes before escapes (180),
        # emphasis and links, so TeX reaches the converter unchanged.
        md.inlinePatterns.register(MathProcessor(DISPLAY_MATH, md, True, self.errors), "rcds_display_math", 186)
        md.inlinePatterns.register(MathProcessor(INLINE_MATH, md, False, self.errors), "rcds_inline_math", 185)
        md.inlinePatterns.register(CitationProcessor(md, self.page, self.entries, self.errors), "rcds_citation", 175)


class SpacedHeadingProcessor(HashHeaderProcessor):
    """Require a space after the # marks of a heading, as GitHub does.

    Python-Markdown alone would turn a line or list item that starts with an
    issue reference, such as "#294 finds ...", into a heading.
    """

    RE = re.compile(HashHeaderProcessor.RE.pattern.replace("(?P<level>#{1,6})", r"(?P<level>#{1,6})(?=[ \t\n]|$)"))


class SpacedHeadingExtension(Extension):
    def extendMarkdown(self, md: markdown.Markdown) -> None:  # noqa: N802 (Markdown API name)
        # Same name and priority as the built-in processor, which this replaces.
        md.parser.blockprocessors.register(SpacedHeadingProcessor(md.parser), "hashheader", 70)


def render_template(template: str, **values: str) -> str:
    return re.sub(r"\{(\w+)\}", lambda m: values[m.group(1)], template)


def plain_text(markdown_text: str) -> str:
    """Rough plain-text form of inline Markdown, for titles and descriptions."""
    text = re.sub(r"!?\[([^\]]*)\]\([^)]*\)", r"\1", markdown_text)
    text = re.sub(r"<[^>]+>", "", text)
    text = re.sub(r"[*_`]", "", text)
    return " ".join(text.split())


def first_heading(text: str, fallback: str) -> str:
    match = re.search(r"^#[ \t]+(.+?)[ \t#]*$", strip_fenced_code(text), re.MULTILINE)
    return plain_text(match.group(1)) if match else fallback


def strip_fenced_code(text: str) -> str:
    return re.sub(r"^(```|~~~).*?^\1[ \t]*$", "", text, flags=re.MULTILINE | re.DOTALL)


def first_paragraph(text: str) -> str:
    for block in re.split(r"\n\s*\n", strip_fenced_code(text)):
        block = block.strip()
        if block == "[TOC]":
            continue
        if block and not block.startswith(("#", ">", "|", "-", "*", "+", "<", "`", "~")) and not re.match(r"^\d+[.)]", block):
            plain = plain_text(block)
            return plain if len(plain) <= 200 else plain[:197].rsplit(" ", 1)[0] + "..."
    return "RCDS documentation."


def page_html(template: str, page: Page, title: str, description: str, body: str) -> str:
    # On a main-branch Actions build, cite the exact deployed manuscript,
    # not the moving main branch or the earlier evidence snapshot.
    source_ref = "main"
    sha = os.environ.get("GITHUB_SHA", "")
    if (page.source == "docs/paper/preprint.md"
            and os.environ.get("GITHUB_REF") == "refs/heads/main"
            and re.fullmatch(r"[0-9a-f]{40}", sha)):
        source_ref = sha
    return render_template(
        template,
        title=html.escape(title),
        description=html.escape(description, quote=True),
        canonical=SITE_URL + page.output,
        root=root_prefix(page.output),
        body=body,
        source_url=f"{REPO_URL}/blob/{source_ref}/{page.source}",
        source_path=html.escape(page.source),
    )


def render_markdown(text: str, page: Page, published: dict[str, str], repo: Path, entries: dict[str, BibEntry]) -> str:
    errors: list[str] = []
    md = markdown.Markdown(
        extensions=[
            "tables",
            "fenced_code",
            "toc",
            "sane_lists",
            SpacedHeadingExtension(),
            MathCitationExtension(page, entries, errors),
            LinkRewriterExtension(page, published, repo),
        ],
        extension_configs={"toc": {"permalink": False}},
        output_format="html",
    )
    body = md.convert(text)
    if errors:
        raise SystemExit(f"{page.source}: " + f"\n{page.source}: ".join(errors))
    return body


def build_markdown_page(
    repo: Path, out: Path, template: str, page: Page, published: dict[str, str], entries: dict[str, BibEntry]
) -> None:
    text = (repo / page.source).read_text(encoding="utf-8-sig")
    body = render_markdown(text, page, published, repo, entries)
    title = first_heading(text, Path(page.source).stem)
    target = out / page.output
    target.parent.mkdir(parents=True, exist_ok=True)
    description = PAGE_DESCRIPTIONS.get(page.source) or first_paragraph(text)
    target.write_text(page_html(template, page, title, description, body), encoding="utf-8")


# --- BibTeX ---------------------------------------------------------------
#
# A small reader for the subset of BibTeX a hand-kept bibliography uses:
# @type{key, field = {value} | "value" | number | macro, ...}, with "#"
# concatenation, @string macros, and @comment/@preamble skipped. Text fields
# are converted from LaTeX to plain Unicode; url and doi stay verbatim.

_ACCENTS = {
    "'": "\u0301", "`": "\u0300", "^": "\u0302", '"': "\u0308", "~": "\u0303",
    "=": "\u0304", ".": "\u0307", "u": "\u0306", "v": "\u030c", "H": "\u030b",
    "c": "\u0327", "k": "\u0328", "r": "\u030a",
}
_SYMBOLS = {
    "\\i": "ı", "\\j": "ȷ", "\\ss": "ß", "\\o": "ø", "\\O": "Ø", "\\ae": "æ", "\\AE": "Æ",
    "\\oe": "œ", "\\OE": "Œ", "\\aa": "å", "\\AA": "Å", "\\l": "ł", "\\L": "Ł",
    "\\&": "&", "\\%": "%", "\\_": "_", "\\#": "#", "\\$": "$", "\\{": "\x00", "\\}": "\x01",
    "\\textendash": "\u2013", "\\textemdash": "\u2014", "\\ldots": "\u2026", "\\dots": "\u2026",
}
# Formatting commands whose argument is kept as plain text.
_TEXT_COMMANDS = ("emph", "textit", "textbf", "textsc", "textrm", "textsf", "texttt", "textup", "mathrm", "mathit", "mathbf", "mbox", "url", "href")
_MONTHS = {m: m.capitalize() for m in ("jan", "feb", "mar", "apr", "may", "jun", "jul", "aug", "sep", "oct", "nov", "dec")}
_VERBATIM_FIELDS = {"url", "doi"}


def latex_to_text(value: str) -> str:
    def accent_of(mark: str, letter: str) -> str:
        # An accent goes on the plain letter, so \"\i becomes ï, not ı̈.
        letter = {"\\i": "i", "\\j": "j"}.get(letter.strip(), letter)
        return unicodedata.normalize("NFC", letter + _ACCENTS[mark])

    # \href{url}{text} keeps only the text.
    value = re.sub(r"\\href\s*\{[^{}]*\}\s*", "", value)
    # \emph{x} and friends keep their argument.
    value = re.sub(r"\\(?:" + "|".join(_TEXT_COMMANDS) + r")(?![A-Za-z])\s*", "", value)
    # \'a, \'{a}, \v r, \v{r}. Whitespace after the accented letter is kept
    # (it separates words); only whitespace inside braces is dropped.
    letter = r"(\\[ij]|[A-Za-z])"
    pattern = (
        r"\\([" + re.escape("'`^\"~=.") + r"]|[uvHckr](?=[\s{]))\s*"
        # An unbraced \i or \j is a control word and swallows one following space.
        + r"(?:\{\s*" + letter + r"\s*\}|(\\[ij](?![A-Za-z])[ \t]?|[A-Za-z]))"
    )
    value = re.sub(pattern, lambda m: accent_of(m.group(1), m.group(2) or m.group(3)), value)
    for command, symbol in sorted(_SYMBOLS.items(), key=lambda item: -len(item[0])):
        # A control word (\ss) swallows the space that ends it; a control
        # symbol (\&) does not.
        ending = r"(?![A-Za-z])[ \t]?" if command[1:].isalpha() else ""
        value = re.sub(re.escape(command) + ending, lambda _m, symbol=symbol: symbol, value)
    # Inline math keeps its content without the dollar signs.
    value = re.sub(r"(?<!\\)\$([^$]*)\$", r"\1", value)
    value = value.replace("---", "\u2014").replace("--", "\u2013").replace("``", "\u201c").replace("''", "\u201d")
    value = re.sub(r"(?<!\\)~", "\u00a0", value)
    value = value.replace("{", "").replace("}", "").replace("\x00", "{").replace("\x01", "}")
    # Collapse ordinary whitespace only, so a no-break space from "~" survives.
    return re.sub(r"[ \t\r\n]+", " ", value).strip()


@dataclass
class BibEntry:
    kind: str
    key: str
    fields: dict[str, str]


class BibError(ValueError):
    pass


def _line_of(text: str, i: int) -> int:
    return text.count("\n", 0, i) + 1


def _read_braced(text: str, i: int) -> tuple[str, int]:
    depth, start = 0, i
    while i < len(text):
        if text[i] == "\\":
            i += 2
            continue
        if text[i] == "{":
            depth += 1
        elif text[i] == "}":
            depth -= 1
            if depth == 0:
                return text[start + 1 : i], i + 1
        i += 1
    raise BibError(f"Unclosed brace starting on line {_line_of(text, start)}")


def _skip_group(text: str, i: int, opener: str, closer: str) -> int:
    """Return the index just past the group that opens at text[i].

    A brace group counts braces. A parenthesis group counts parentheses only
    outside braced and quoted values, so a value such as {A (draft} cannot
    end or unbalance it.
    """
    start = i
    if opener == "{":
        return _read_braced(text, i)[1]
    depth, braces, quoted, i = 0, 0, False, i
    while i < len(text):
        char = text[i]
        if char == "\\":
            i += 2
            continue
        if char == "{":
            braces += 1
        elif char == "}":
            braces = max(braces - 1, 0)
        elif char == '"' and braces == 0:
            quoted = not quoted
        elif braces == 0 and not quoted:
            if char == opener:
                depth += 1
            elif char == closer:
                depth -= 1
                if depth == 0:
                    return i + 1
        i += 1
    raise BibError(f"Unclosed {opener!r} starting on line {_line_of(text, start)}")


def _read_quoted(text: str, i: int) -> tuple[str, int]:
    start, depth, i = i, 0, i + 1
    while i < len(text):
        char = text[i]
        if char == "\\":
            i += 2
            continue
        if char == "{":
            depth += 1
        elif char == "}":
            depth -= 1
        elif char == '"' and depth == 0:
            return text[start + 1 : i], i + 1
        i += 1
    raise BibError(f"Unclosed quote starting on line {_line_of(text, start)}")


def _read_value(text: str, i: int, macros: dict[str, str]) -> tuple[str, int]:
    """Read a possibly "#"-concatenated value starting at text[i]."""
    pieces = []
    while True:
        while i < len(text) and text[i].isspace():
            i += 1
        if i >= len(text):
            raise BibError("Unexpected end of file in a field value")
        if text[i] == "{":
            piece, i = _read_braced(text, i)
        elif text[i] == '"':
            piece, i = _read_quoted(text, i)
        else:
            match = re.compile(r"[^\s,}#)]+").match(text, i)
            if not match:
                raise BibError(f"Unreadable field value on line {_line_of(text, i)}")
            word, i = match.group(0), match.end()
            piece = word if word.isdigit() else macros.get(word.lower(), _MONTHS.get(word.lower(), word))
        pieces.append(piece)
        j = i
        while j < len(text) and text[j].isspace():
            j += 1
        if j < len(text) and text[j] == "#":
            i = j + 1
            continue
        return "".join(pieces), i


def parse_bibtex(text: str) -> tuple[list[str], list[BibEntry]]:
    """Return the leading % comment lines and the entries, in file order."""
    comments = []
    for line in text.splitlines():
        stripped = line.strip()
        if stripped.startswith("%"):
            comments.append(stripped.lstrip("%").strip())
        elif stripped:
            break
    entries: list[BibEntry] = []
    macros: dict[str, str] = {}
    seen: set[str] = set()
    field = re.compile(r"\s*([A-Za-z][\w\-:.]*)\s*=\s*")
    i = 0
    while (at := text.find("@", i)) != -1:
        # Only an "@" at the start of a line (after whitespace) opens an entry;
        # elsewhere it is free text, as BibTeX treats it.
        line_start = text.rfind("\n", 0, at) + 1
        header = re.compile(r"@\s*(\w+)\s*([{(])").match(text, at)
        if text[line_start:at].strip() or not header:
            i = at + 1
            continue
        kind, opener = header.group(1).lower(), header.group(2)
        closer = "}" if opener == "{" else ")"
        i = header.end()
        if kind in {"comment", "preamble"}:
            i = _skip_group(text, header.end() - 1, opener, closer)
            continue
        if kind != "string":
            key = re.compile(r"\s*([^,\s]+)\s*,").match(text, i)
            if not key:
                raise BibError(f"Missing citation key on line {_line_of(text, at)}")
            entry_key, i = key.group(1), key.end()
            if entry_key in seen:
                raise BibError(f"Duplicate citation key {entry_key!r} on line {_line_of(text, at)}")
            seen.add(entry_key)
        fields: dict[str, str] = {}
        while True:
            while i < len(text) and (text[i].isspace() or text[i] == ","):
                i += 1
            if i >= len(text):
                raise BibError(f"Unterminated entry starting on line {_line_of(text, at)}")
            if text[i] == closer:
                i += 1
                break
            name = field.match(text, i)
            if not name:
                raise BibError(f"Malformed field on line {_line_of(text, i)}")
            value, i = _read_value(text, name.end(), macros)
            fields[name.group(1).lower()] = value
        if kind == "string":
            macros.update(fields)
        else:
            entries.append(BibEntry(kind, entry_key, fields))
    return comments, entries


def split_names(raw: str) -> list[str]:
    """Split an author or editor list on "and" at brace depth zero."""
    names, depth, start, i = [], 0, 0, 0
    while i < len(raw):
        char = raw[i]
        if char == "{":
            depth += 1
        elif char == "}":
            depth -= 1
        elif depth == 0 and re.compile(r"\s+and\s+", re.IGNORECASE).match(raw, i):
            match = re.compile(r"\s+and\s+", re.IGNORECASE).match(raw, i)
            names.append(raw[start:i])
            start = i = match.end()
            continue
        i += 1
    names.append(raw[start:])
    return [name.strip() for name in names if name.strip()]


def format_authors(raw: str) -> str:
    names = split_names(raw)
    others = bool(names) and names[-1].lower() == "others"
    if others:
        names = names[:-1]
    formatted = []
    for name in names:
        # Split on a top-level comma only, so "{Barnes, Ltd.}" stays whole.
        depth, cut = 0, -1
        for index, char in enumerate(name):
            depth += {"{": 1, "}": -1}.get(char, 0)
            if char == "," and depth == 0:
                cut = index
                break
        if cut >= 0:
            family, given = latex_to_text(name[:cut]), latex_to_text(name[cut + 1 :])
            formatted.append(f"{family}, {given}" if given else family)
        else:
            formatted.append(latex_to_text(name))
    if others:
        return ", ".join(formatted) + " et al."
    if len(formatted) <= 2:
        return " and ".join(formatted)
    return ", ".join(formatted[:-1]) + " and " + formatted[-1]


def _doi(value: str) -> str:
    return re.sub(r"^(?:https?://(?:dx\.)?doi\.org/|doi:\s*)", "", value.strip(), flags=re.IGNORECASE)


def format_entry(entry: BibEntry) -> str:
    # URL and DOI fields are identifiers, not prose: keep them verbatim so that
    # characters such as "~" and "--" survive.
    f = {k: v.strip() if k in _VERBATIM_FIELDS else latex_to_text(v) for k, v in entry.fields.items()}
    e = html.escape
    parts = []
    names = entry.fields.get("author") or entry.fields.get("editor")
    if names:
        suffix = " (Ed.)" if "author" not in entry.fields else ""
        parts.append(f'<span class="ref-authors">{e(format_authors(names))}{suffix}</span>')
    if f.get("year"):
        parts.append(f"({e(f['year'])}).")
    if f.get("title"):
        parts.append(f'<span class="ref-title">{e(f["title"].rstrip("."))}</span>.')
    venue = f.get("journal") or f.get("booktitle") or f.get("publisher") or f.get("howpublished") or f.get("school") or f.get("institution")
    details = []
    if venue:
        details.append(f"<em>{e(venue)}</em>")
    if entry.fields.get("author") and entry.fields.get("editor"):
        details.append(f'Edited by {e(format_authors(entry.fields["editor"]))}')
    if f.get("edition"):
        details.append(f'Edition: {e(f["edition"])}')
    if f.get("series") and entry.kind != "article":
        details.append(e(f["series"]))
    if f.get("volume"):
        details.append(e(f["volume"]) + (f"({e(f['number'])})" if f.get("number") else ""))
    if f.get("pages"):
        details.append(e(f["pages"]))
    if f.get("eid"):
        details.append(f'Article {e(f["eid"])}')
    if f.get("publisher") and f["publisher"] != venue:
        details.append(e(f["publisher"]))
    if details:
        parts.append(", ".join(details) + ".")
    if f.get("doi"):
        doi = _doi(f["doi"])
        # Percent-encode characters such as "#" and "?" that DOIs may contain.
        parts.append(f'<a href="https://doi.org/{e(quote(doi, safe="/:;()._-~"), quote=True)}">doi:{e(doi)}</a>')
    elif f.get("url"):
        url = f["url"]
        if urlsplit(url).scheme in {"http", "https"}:
            parts.append(f'<a href="{e(url, quote=True)}">{e(url)}</a>')
        else:
            parts.append(e(url))
    return f'<li id="{e(entry.key, quote=True)}">' + " ".join(parts) + f' <code class="ref-key">{e(entry.key)}</code></li>'


def _sort_key(entry: BibEntry) -> tuple[str, str, str]:
    names = split_names(entry.fields.get("author") or entry.fields.get("editor") or "")
    first = latex_to_text(names[0]) if names else latex_to_text(entry.fields.get("title", entry.key))
    folded = unicodedata.normalize("NFKD", first).encode("ascii", "ignore").decode().lower()
    return folded, entry.fields.get("year", ""), entry.key


def scan_entry_keys(text: str) -> list[str]:
    """List the citation keys of top-level entries without parsing fields.

    A structural scan: it finds each entry header at the start of a line and
    skips the entry, @comment and @preamble bodies by balanced delimiters, so
    it is independent of the field parser that could drop an entry.
    """
    keys, i = [], 0
    header = re.compile(r"@\s*(\w+)\s*([{(])")
    key = re.compile(r"\s*([^,\s]+)\s*,")
    while (at := text.find("@", i)) != -1:
        match = header.match(text, at)
        if text[text.rfind("\n", 0, at) + 1 : at].strip() or not match:
            i = at + 1
            continue
        kind, opener = match.group(1).lower(), match.group(2)
        closer = "}" if opener == "{" else ")"
        if kind not in {"comment", "preamble", "string"}:
            found = key.match(text, match.end())
            if found:
                keys.append(found.group(1))
        i = _skip_group(text, match.end() - 1, opener, closer)
    return keys


def check_all_entries_parsed(text: str, entries: list[BibEntry]) -> None:
    """Fail the build if any entry in the file is missing from the parse.

    The citation keys found by scan_entry_keys must match the parsed entries
    exactly, so no reference can be dropped silently.
    """
    expected = sorted(scan_entry_keys(text))
    parsed = sorted(entry.key for entry in entries)
    if expected != parsed:
        missing = sorted(set(expected) - set(parsed))
        extra = sorted(set(parsed) - set(expected))
        raise SystemExit(
            f"{BIBLIOGRAPHY}: found {len(expected)} entries but parsed {len(parsed)}"
            f" (missing: {', '.join(missing) or 'none'}; unexpected: {', '.join(extra) or 'none'})"
        )


def load_bibliography(repo: Path) -> tuple[list[str], list[BibEntry]]:
    try:
        text = (repo / BIBLIOGRAPHY).read_text(encoding="utf-8-sig")
        comments, entries = parse_bibtex(text)
    except BibError as error:
        raise SystemExit(f"{BIBLIOGRAPHY}: {error}") from error
    check_all_entries_parsed(text, entries)
    return comments, entries


def build_references(repo: Path, out: Path, template: str, comments: list[str], entries: list[BibEntry]) -> None:
    source = repo / BIBLIOGRAPHY
    entries = sorted(entries, key=_sort_key)
    intro = " ".join(html.escape(c) for c in comments)
    body = "\n".join(
        [
            "<h1>References</h1>",
            f"<p>{intro}</p>" if intro else "",
            '<p>Rendered from <a href="literature/bibliography.bib">bibliography.bib</a>. '
            "Each entry shows its citation key for use in research records.</p>",
            '<ol class="references">',
            *(format_entry(entry) for entry in entries),
            "</ol>",
        ]
    )
    page = Page(BIBLIOGRAPHY, REFERENCES_PAGE)
    description = "Primary literature behind the RCDS investigations."
    (out / REFERENCES_PAGE).write_text(page_html(template, page, "References", description, body), encoding="utf-8")
    (out / "literature").mkdir(exist_ok=True)
    shutil.copy2(source, out / BIBLIOGRAPHY)


# --- Site -----------------------------------------------------------------


def write_sitemap(out: Path) -> None:
    urls = sorted(
        "" if p.name == "index.html" and p.parent == out else p.relative_to(out).as_posix()
        for p in out.rglob("*.html")
        if p.name != "404.html"
    )
    lines = ['<?xml version="1.0" encoding="UTF-8"?>', '<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">']
    lines += [f"  <url><loc>{html.escape(SITE_URL + url)}</loc></url>" for url in urls]
    lines.append("</urlset>")
    (out / "sitemap.xml").write_text("\n".join(lines) + "\n", encoding="utf-8")


# Written into every build so that a later build only ever replaces a
# directory this script created.
BUILD_MARKER = ".rcds-site-build"

# Repository paths the output must never overlap.
SOURCE_DIRS = ("site", "docs", "literature", "eng")


def prepare_output(repo: Path, out: Path) -> None:
    """Create an empty output directory, refusing paths that could destroy data."""
    if out == repo or out in repo.parents:
        raise SystemExit(f"Refusing to build into {out}: it is the repository or one of its parents.")
    for name in SOURCE_DIRS:
        source = repo / name
        if out == source or source in out.parents:
            raise SystemExit(f"Refusing to build into {out}: it is inside the source folder {source}.")
    if out.exists():
        if not out.is_dir():
            raise SystemExit(f"Refusing to build into {out}: it is not a directory.")
        if any(out.iterdir()) and not (out / BUILD_MARKER).is_file():
            raise SystemExit(f"Refusing to replace {out}: it is not empty and was not created by this script.")
        shutil.rmtree(out)


def build(repo: Path, out: Path) -> None:
    prepare_output(repo, out)
    shutil.copytree(repo / "site", out, ignore=lambda _dir, names: [n for n in names if n in SITE_EXCLUDE])
    # Mark the directory as ours straight away, so a build that fails part-way
    # can still be replaced by the next one.
    (out / BUILD_MARKER).write_text("Generated by eng/site/build_site.py. Safe to replace.\n", encoding="utf-8")
    template = (repo / "eng/site/page.html").read_text(encoding="utf-8")
    if template.count("{site_header}") != 1:
        raise SystemExit("eng/site/page.html must contain exactly one site header placeholder.")
    template = template.replace("{site_header}", primary_header_template((out / "index.html").read_text(encoding="utf-8")))
    comments, entries = load_bibliography(repo)
    by_key = {entry.key: entry for entry in entries}
    pages = discover_pages(repo)
    published = published_paths(pages)
    published[BIBLIOGRAPHY] = REFERENCES_PAGE
    for page in pages:
        build_markdown_page(repo, out, template, page, published, by_key)
    build_references(repo, out, template, comments, entries)
    write_sitemap(out)
    print(f"Built {len(pages) + 1} pages into {out}")


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument("--out", required=True, type=Path, help="output directory (replaced)")
    parser.add_argument("--repo", type=Path, default=Path(__file__).resolve().parents[2], help="repository root")
    args = parser.parse_args()
    build(args.repo.resolve(), args.out.resolve())


if __name__ == "__main__":
    main()
