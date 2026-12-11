"""Tests for build_site.py. Run with: python -m unittest discover -s eng/site"""

from __future__ import annotations

import shutil
import tempfile
import unittest
from pathlib import Path

import build_site as b


class LatexToTextTests(unittest.TestCase):
    def check(self, source: str, expected: str) -> None:
        self.assertEqual(b.latex_to_text(source), expected, source)

    def test_accents(self) -> None:
        self.check(r"Ad{\'a}mek, Ji{\v r}{\'i}", "Adámek, Jiří")
        self.check(r"Erd\H{o}s and Gr\"obner", "Erdős and Gröbner")
        self.check(r"Fran\c{c}ois", "François")
        self.check(r"\'{ e } t", "é t")

    def test_space_after_unbraced_accent_is_kept(self) -> None:
        self.check(r"Ren\'e Descartes", "René Descartes")
        self.check(r"f\"ur Informatik", "für Informatik")

    def test_control_words_and_symbols(self) -> None:
        self.check(r"na\"\i ve", "naïve")
        self.check(r"Gau\ss{} and \ss x", "Gauß and ßx")
        self.check(r"A \& B, 50\% and a\_b", "A & B, 50% and a_b")
        self.check(r"\{braces\}", "{braces}")

    def test_dashes_quotes_tilde_math_and_formatting(self) -> None:
        self.check("pages--and---more", "pages–and—more")
        self.check("``quoted''", "“quoted”")
        self.check("Fig.~1", "Fig. 1")
        self.check(r"The $\ell^2$ space", r"The \ell^2 space")
        self.check(r"An \emph{important} \textbf{result}", "An important result")


class ParseBibtexTests(unittest.TestCase):
    def test_values_concatenation_macros_and_months(self) -> None:
        text = (
            '% Reading list.\n'
            '@string{jlamp = "J. Log."}\n'
            '@comment{ignored @article{x, title={no}} }\n'
            '@article{a1,\n'
            '  title = "A {"}quoted{"} " # {title},\n'
            '  journal = jlamp,\n'
            '  month = jan,\n'
            '  year = 2020,\n'
            '}\n'
            'Free text with an email@example.org address.\n'
            '@book(b2, title = {Paren entry})\n'
        )
        comments, entries = b.parse_bibtex(text)
        self.assertEqual(comments, ["Reading list."])
        self.assertEqual([e.key for e in entries], ["a1", "b2"])
        self.assertEqual(entries[0].fields["title"], 'A {"}quoted{"} title')
        self.assertEqual(entries[0].fields["journal"], "J. Log.")
        self.assertEqual(entries[0].fields["month"], "Jan")
        self.assertEqual(entries[0].fields["year"], "2020")
        self.assertEqual(entries[1].fields["title"], "Paren entry")

    def test_errors_are_reported(self) -> None:
        for text in ("@article{a, title={open", '@article{a, title="open', "@article{a, title={x}", "@article{a,}\n@book{a,}", "@comment(open", "@preamble{open", "@comment(a (nested) b"):
            with self.assertRaises(b.BibError, msg=text):
                b.parse_bibtex(text)

    def test_every_entry_must_be_parsed(self) -> None:
        text = "@article{a, title={A}}\n@book{b, title={B}}\n@comment{x}\n@string{m = {M}}"
        _, entries = b.parse_bibtex(text)
        b.check_all_entries_parsed(text, entries)
        with self.assertRaises(SystemExit):
            b.check_all_entries_parsed(text, entries[:1])

    def test_completeness_scan_matches_parser_on_valid_layouts(self) -> None:
        text = (
            "@article{\n  multiline,\n  title = {A},\n}\n"
            "@comment{\n@article{inside_comment, title={no}}\n}\n"
            "@preamble(\"@book{inside_preamble, x={y}}\")\n"
            "@misc{v, note = {\n@article{inside_value, x={y}}\n}}\n"
            "@book(paren, title = {B})\n"
            "@book(p2, title = {Unbalanced ) paren}, note = \"and ( this\")\n"
            "@article{p3, title = {Closing ) and opening (}}\n"
        )
        _, entries = b.parse_bibtex(text)
        self.assertEqual(sorted(e.key for e in entries), ["multiline", "p2", "p3", "paren", "v"])
        self.assertEqual(sorted(b.scan_entry_keys(text)), ["multiline", "p2", "p3", "paren", "v"])
        b.check_all_entries_parsed(text, entries)

    def test_names(self) -> None:
        self.assertEqual(b.split_names("{Barnes and Noble} and Doe, J."), ["{Barnes and Noble}", "Doe, J."])
        self.assertEqual(b.format_authors("Doe, Jane and Roe, R. and others"), "Doe, Jane, Roe, R. et al.")
        self.assertEqual(b.format_authors("{Barnes, Ltd.}"), "Barnes, Ltd.")


class FormatEntryTests(unittest.TestCase):
    def test_identifiers_are_verbatim_and_safe(self) -> None:
        _, entries = b.parse_bibtex("@misc{k, title={A--B}, doi={https://doi.org/10.1000/a--b~c#x?y}}")
        html = b.format_entry(entries[0])
        self.assertIn('href="https://doi.org/10.1000/a--b~c%23x%3Fy"', html)
        self.assertIn("doi:10.1000/a--b~c#x?y", html)
        self.assertIn("A–B", html)

    def test_url_tilde_kept_and_unsafe_scheme_not_linked(self) -> None:
        _, entries = b.parse_bibtex(
            "@misc{u, url={https://example.org/~research/two--parts}}\n@misc{j, url={javascript:alert(1)}}"
        )
        self.assertIn('href="https://example.org/~research/two--parts"', b.format_entry(entries[0]))
        self.assertNotIn("href", b.format_entry(entries[1]).split("<code")[0])

    def test_text_is_escaped(self) -> None:
        _, entries = b.parse_bibtex("@misc{x, title={<script>}}")
        self.assertIn("&lt;script&gt;", b.format_entry(entries[0]))


class LinkRewriteTests(unittest.TestCase):
    def setUp(self) -> None:
        self.repo = Path(tempfile.mkdtemp())
        self.addCleanup(shutil.rmtree, self.repo)
        (self.repo / "eng").mkdir()
        published = {"RESEARCH_STATUS.md": "research-status.html", "docs/a b.md": "docs/a b.html"}
        page = b.Page("docs/roadmap.md", "docs/roadmap.html")
        self.rewriter = b.LinkRewriter(None, page, published, self.repo)  # type: ignore[arg-type]

    def test_rewrites(self) -> None:
        r = self.rewriter.rewrite
        self.assertEqual(r("../RESEARCH_STATUS.md#findings"), "../research-status.html#findings")
        self.assertEqual(r("a%20b.md"), "a b.html")
        self.assertEqual(r("#local"), "#local")
        self.assertEqual(r("https://example.org/x.md"), "https://example.org/x.md")
        self.assertEqual(r("/absolute"), "/absolute")
        self.assertEqual(r("../../outside.md"), "../../outside.md")
        self.assertEqual(r("../"), b.REPO_URL)
        self.assertEqual(r("../eng"), f"{b.REPO_URL}/tree/main/eng")
        self.assertEqual(r("../LICENSE.txt?plain=1#L2"), f"{b.REPO_URL}/blob/main/LICENSE.txt?plain=1#L2")
        self.assertEqual(r("img.png", raw=True), f"{b.REPO_URL}/raw/main/docs/img.png")


class MarkdownTextTests(unittest.TestCase):
    def test_title_and_description(self) -> None:
        text = "```\n# not a title\n```\n\n# The `Real` [title](x.md) #\n\nSome **bold** [link](y.md) text.\n"
        self.assertEqual(b.first_heading(text, "fallback"), "The Real title")
        self.assertEqual(b.first_paragraph(text), "Some bold link text.")


class OutputSafetyTests(unittest.TestCase):
    def setUp(self) -> None:
        self.repo = Path(tempfile.mkdtemp()).resolve()
        self.addCleanup(shutil.rmtree, self.repo)
        for name in b.SOURCE_DIRS:
            (self.repo / name).mkdir()

    def test_refuses_dangerous_outputs(self) -> None:
        foreign = self.repo / "foreign"
        foreign.mkdir()
        (foreign / "keep").write_text("x")
        for out in (self.repo, self.repo.parent, self.repo / "site", self.repo / "docs" / "x", foreign):
            with self.assertRaises(SystemExit, msg=str(out)):
                b.prepare_output(self.repo, out)
        self.assertTrue((foreign / "keep").exists())

    def test_replaces_its_own_output(self) -> None:
        out = self.repo / "_site"
        out.mkdir()
        (out / b.BUILD_MARKER).write_text("")
        (out / "old.html").write_text("")
        b.prepare_output(self.repo, out)
        self.assertFalse(out.exists())

    def test_failed_build_can_be_retried(self) -> None:
        for name in ("site", "docs", "literature", "eng/site"):
            (self.repo / name).mkdir(parents=True, exist_ok=True)
        (self.repo / "site" / "index.html").write_text("<p>home</p>")
        (self.repo / "eng" / "site" / "page.html").write_text("{title}{description}{canonical}{root}{body}{source_url}{source_path}")
        bib = self.repo / "literature" / "bibliography.bib"
        bib.write_text("@article{a, title={unclosed")
        out = self.repo / "_site"
        with self.assertRaises(SystemExit):
            b.build(self.repo, out)
        self.assertTrue((out / b.BUILD_MARKER).is_file())
        bib.write_text("@article{a, title={Fixed}}")
        b.build(self.repo, out)
        self.assertIn("Fixed", (out / b.REFERENCES_PAGE).read_text())


if __name__ == "__main__":
    unittest.main()
