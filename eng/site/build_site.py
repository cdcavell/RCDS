"""Build the RCDS project site.

Copies the static files in site/ and renders the repository's documentation
into HTML pages that share the site's layout. The Markdown and BibTeX files
stay where they are and remain the only source; this script never writes
inside the repository except to the output directory.

Usage:
    python eng/site/build_site.py --out _site

Requires the packages in eng/site/requirements.txt.
"""

from __future__ import annotations

import argparse
import html
import posixpath
import re
import shutil
import unicodedata
import xml.etree.ElementTree as ET
from dataclasses import dataclass
from pathlib import Path
from urllib.parse import quote, urlsplit

import markdown
from markdown.extensions import Extension
from markdown.treeprocessors import Treeprocessor

SITE_URL = "https://cdcavell.github.io/RCDS/"
REPO_URL = "https://github.com/cdcavell/RCDS"
BIBLIOGRAPHY = "literature/bibliography.bib"
REFERENCES_PAGE = "references.html"

# Repository Markdown files published at the site root. Every docs/*.md file
# is also published, as docs/<name>.html.
ROOT_DOCUMENTS = {
    "RESEARCH_STATUS.md": "research-status.html",
    "CHANGELOG.md": "changelog.html",
    "CONTRIBUTING.md": "contributing.html",
}

# Files in site/ that document the site itself rather than belong on it.
SITE_EXCLUDE = {"README.md"}


@dataclass(frozen=True)
class Page:
    source: str  # repository path, POSIX separators
    output: str  # site path, POSIX separators


def discover_pages(repo: Path) -> list[Page]:
    pages = [Page(src, out) for src, out in ROOT_DOCUMENTS.items() if (repo / src).is_file()]
    for path in sorted((repo / "docs").glob("*.md")):
        pages.append(Page(f"docs/{path.name}", f"docs/{path.stem}.html"))
    return pages


def relative_url(from_output: str, to_output: str) -> str:
    """URL of to_output relative to the page at from_output."""
    start = posixpath.dirname(from_output) or "."
    return posixpath.relpath(to_output, start)


def root_prefix(output: str) -> str:
    depth = output.count("/")
    return "../" * depth or "./"


class LinkRewriter(Treeprocessor):
    """Point repository-relative links at published pages or at GitHub."""

    def __init__(self, md: markdown.Markdown, page: Page, published: dict[str, str], repo: Path) -> None:
        super().__init__(md)
        self.page = page
        self.published = published
        self.repo = repo

    def run(self, root: ET.Element) -> None:
        for element in root.iter("a"):
            href = element.get("href")
            if href:
                element.set("href", self.rewrite(href))

    def rewrite(self, href: str) -> str:
        parts = urlsplit(href)
        if parts.scheme or parts.netloc or href.startswith("#") or not parts.path:
            return href
        fragment = f"#{parts.fragment}" if parts.fragment else ""
        target = posixpath.normpath(posixpath.join(posixpath.dirname(self.page.source), parts.path))
        if target in self.published:
            return relative_url(self.page.output, self.published[target]) + fragment
        kind = "tree" if (self.repo / target).is_dir() else "blob"
        return f"{REPO_URL}/{kind}/main/{target}{fragment}"


class LinkRewriterExtension(Extension):
    def __init__(self, page: Page, published: dict[str, str], repo: Path) -> None:
        super().__init__()
        self.page = page
        self.published = published
        self.repo = repo

    def extendMarkdown(self, md: markdown.Markdown) -> None:  # noqa: N802 (Markdown API name)
        md.treeprocessors.register(LinkRewriter(md, self.page, self.published, self.repo), "rcds_links", 1)


def render_template(template: str, **values: str) -> str:
    return re.sub(r"\{(\w+)\}", lambda m: values[m.group(1)], template)


def first_heading(text: str, fallback: str) -> str:
    match = re.search(r"^#\s+(.+)$", text, re.MULTILINE)
    return match.group(1).strip() if match else fallback


def first_paragraph(text: str) -> str:
    for block in re.split(r"\n\s*\n", text):
        block = block.strip()
        if block and not block.startswith(("#", ">", "|", "-", "*", "`")) and not re.match(r"^\d+\.", block):
            plain = re.sub(r"\[([^\]]+)\]\([^)]+\)", r"\1", block)
            plain = re.sub(r"[*_`]", "", " ".join(plain.split()))
            return plain[:200]
    return "RCDS documentation."


def page_html(template: str, page: Page, title: str, description: str, body: str) -> str:
    return render_template(
        template,
        title=html.escape(title),
        description=html.escape(description, quote=True),
        canonical=SITE_URL + page.output,
        root=root_prefix(page.output),
        body=body,
        source_url=f"{REPO_URL}/blob/main/{page.source}",
        source_path=html.escape(page.source),
    )


def build_markdown_page(repo: Path, out: Path, template: str, page: Page, published: dict[str, str]) -> None:
    text = (repo / page.source).read_text(encoding="utf-8")
    md = markdown.Markdown(
        extensions=["tables", "fenced_code", "toc", "sane_lists", LinkRewriterExtension(page, published, repo)],
        extension_configs={"toc": {"permalink": False}},
        output_format="html",
    )
    body = md.convert(text)
    title = first_heading(text, Path(page.source).stem)
    target = out / page.output
    target.parent.mkdir(parents=True, exist_ok=True)
    target.write_text(page_html(template, page, title, first_paragraph(text), body), encoding="utf-8")


# --- BibTeX ---------------------------------------------------------------

_ACCENTS = {
    "'": "́", "`": "̀", "^": "̂", '"': "̈", "~": "̃",
    "=": "̄", ".": "̇", "u": "̆", "v": "̌", "H": "̋",
    "c": "̧", "k": "̨", "r": "̊",
}
_SYMBOLS = {"\\i": "ı", "\\ss": "ß", "\\o": "ø", "\\O": "Ø", "\\ae": "æ", "\\AE": "Æ", "\\l": "ł", "\\L": "Ł", "\\&": "&", "\\%": "%", "\\_": "_"}


def latex_to_text(value: str) -> str:
    def accent_of(mark: str, letter: str) -> str:
        # An accent goes on the plain letter, so \"\i becomes ï, not ı̈.
        letter = {"\\i": "i", "\\j": "j"}.get(letter.strip(), letter)
        return unicodedata.normalize("NFC", letter + _ACCENTS[mark])

    # \'a, \'{a}, \v r, \v{r}. Whitespace after the accented letter is kept
    # (it separates words); only whitespace inside braces is dropped.
    letter = r"(\\[ij]|[A-Za-z])"
    pattern = (
        r"\\([" + re.escape("'`^\"~=.") + r"]|[uvHckr](?=[\s{]))\s*"
        # An unbraced \i or \j is a control word and swallows one following space.
        + r"(?:\{\s*" + letter + r"\s*\}|(\\[ij](?![A-Za-z])[ \t]?|[A-Za-z]))"
    )
    value = re.sub(pattern, lambda m: accent_of(m.group(1), m.group(2) or m.group(3)), value)
    for command, symbol in _SYMBOLS.items():
        # A control word (\ss) swallows the space that ends it; a control
        # symbol (\&) does not.
        ending = r"(?![A-Za-z])[ \t]?" if command[1:].isalpha() else ""
        value = re.sub(re.escape(command) + ending, symbol, value)
    value = value.replace("---", "—").replace("--", "–").replace("~", " ")
    value = value.replace("{", "").replace("}", "")
    return " ".join(value.split())


@dataclass
class BibEntry:
    kind: str
    key: str
    fields: dict[str, str]


def _read_value(text: str, i: int) -> tuple[str, int]:
    if text[i] == "{":
        depth, start = 0, i
        while True:
            if text[i] == "{":
                depth += 1
            elif text[i] == "}":
                depth -= 1
                if depth == 0:
                    return text[start + 1 : i], i + 1
            i += 1
    if text[i] == '"':
        end = i + 1
        while text[end] != '"' or text[end - 1] == "\\":
            end += 1
        return text[i + 1 : end], end + 1
    match = re.compile(r"[^,}\s]+").match(text, i)
    if not match:
        raise ValueError(f"Unreadable BibTeX value at offset {i}")
    return match.group(0), match.end()


def parse_bibtex(text: str) -> tuple[list[str], list[BibEntry]]:
    comments = [line.lstrip("% ").strip() for line in text.splitlines() if line.startswith("%")]
    entries: list[BibEntry] = []
    for match in re.finditer(r"@(\w+)\s*\{\s*([^,\s]+)\s*,", text):
        kind, key = match.group(1).lower(), match.group(2)
        if kind in {"comment", "preamble", "string"}:
            continue
        fields: dict[str, str] = {}
        i = match.end()
        field = re.compile(r"\s*(\w+)\s*=\s*")
        while True:
            while i < len(text) and text[i] in " \t\r\n,":
                i += 1
            if i >= len(text) or text[i] == "}":
                break
            name = field.match(text, i)
            if not name:
                raise ValueError(f"Malformed field in BibTeX entry {key}")
            value, i = _read_value(text, name.end())
            fields[name.group(1).lower()] = value
        entries.append(BibEntry(kind, key, fields))
    return comments, entries


def format_authors(raw: str) -> str:
    names = [latex_to_text(name) for name in re.split(r"\s+and\s+", raw)]
    formatted = []
    for name in names:
        if "," in name:
            family, given = (part.strip() for part in name.split(",", 1))
            formatted.append(f"{family}, {given}")
        else:
            formatted.append(name)
    if len(formatted) <= 2:
        return " and ".join(formatted)
    return ", ".join(formatted[:-1]) + " and " + formatted[-1]


def format_entry(entry: BibEntry) -> str:
    # URL and DOI fields are identifiers, not prose: keep them verbatim so that
    # characters such as "~" and "--" survive.
    verbatim = {"url", "doi"}
    f = {k: v.strip() if k in verbatim else latex_to_text(v) for k, v in entry.fields.items()}
    e = html.escape
    parts = []
    if "author" in entry.fields:
        parts.append(f'<span class="ref-authors">{e(format_authors(entry.fields["author"]))}</span>')
    if "year" in f:
        parts.append(f"({e(f['year'])}).")
    if "title" in f:
        parts.append(f'<span class="ref-title">{e(f["title"])}</span>.')
    venue = f.get("journal") or f.get("booktitle") or f.get("publisher") or f.get("howpublished")
    details = []
    if venue:
        details.append(f"<em>{e(venue)}</em>")
    if "series" in f and entry.kind != "article":
        details.append(e(f["series"]))
    if "volume" in f:
        volume = e(f["volume"]) + (f"({e(f['number'])})" if "number" in f else "")
        details.append(volume)
    if "pages" in f:
        details.append(e(f["pages"]))
    if details:
        parts.append(", ".join(details) + ".")
    if "doi" in f:
        doi = f["doi"]
        # Percent-encode characters such as "#" and "?" that DOIs may contain.
        parts.append(f'<a href="https://doi.org/{e(quote(doi, safe="/:;()._-~"), quote=True)}">doi:{e(doi)}</a>')
    elif "url" in f:
        parts.append(f'<a href="{e(f["url"], quote=True)}">{e(f["url"])}</a>')
    return (
        f'<li id="{e(entry.key, quote=True)}">'
        + " ".join(parts)
        + f' <code class="ref-key">{e(entry.key)}</code></li>'
    )


def build_references(repo: Path, out: Path, template: str) -> None:
    comments, entries = parse_bibtex((repo / BIBLIOGRAPHY).read_text(encoding="utf-8"))
    entries.sort(key=lambda entry: (latex_to_text(entry.fields.get("author", entry.key)).lower(), entry.fields.get("year", "")))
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
    shutil.copy2(repo / BIBLIOGRAPHY, out / BIBLIOGRAPHY)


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
    template = (repo / "eng/site/page.html").read_text(encoding="utf-8")
    pages = discover_pages(repo)
    published = {page.source: page.output for page in pages}
    published[BIBLIOGRAPHY] = REFERENCES_PAGE
    for page in pages:
        build_markdown_page(repo, out, template, page, published)
    build_references(repo, out, template)
    write_sitemap(out)
    (out / BUILD_MARKER).write_text("Generated by eng/site/build_site.py. Safe to replace.\n", encoding="utf-8")
    print(f"Built {len(pages) + 1} pages into {out}")


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument("--out", required=True, type=Path, help="output directory (replaced)")
    parser.add_argument("--repo", type=Path, default=Path(__file__).resolve().parents[2], help="repository root")
    args = parser.parse_args()
    build(args.repo.resolve(), args.out.resolve())


if __name__ == "__main__":
    main()
