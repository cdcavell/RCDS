"""Tests for build_site.py. Run with: python -m unittest discover -s eng/site"""

from __future__ import annotations

import html
import os
import re
import shutil
import tempfile
import unittest
from pathlib import Path
from unittest.mock import patch
from urllib.parse import urlsplit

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

    def test_edition_is_rendered_and_escaped(self) -> None:
        _, entries = b.parse_bibtex("@book{x, title={Book}, edition={Revised <edition>}, publisher={Press}}")
        rendered = b.format_entry(entries[0])
        self.assertIn("Edition: Revised &lt;edition&gt;", rendered)
        self.assertNotIn("<edition>", rendered)
        self.assertIn("<em>Press</em>", rendered)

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

    def test_site_files_map_to_their_published_copy(self) -> None:
        """Issue #148: a document can show an image from site/ with one relative path on GitHub and the site."""
        (self.repo / "site" / "assets").mkdir(parents=True)
        (self.repo / "site" / "assets" / "d.svg").write_text("<svg/>", encoding="utf-8")
        (self.repo / "site" / "README.md").write_text("x", encoding="utf-8")
        r = self.rewriter.rewrite
        self.assertEqual(r("../site/assets/d.svg", raw=True), "../assets/d.svg")
        self.assertEqual(r("../site/assets/d.svg#x"), "../assets/d.svg#x")
        self.assertEqual(r("../site/assets/missing.svg", raw=True), f"{b.REPO_URL}/raw/main/site/assets/missing.svg")
        self.assertEqual(r("../site/README.md"), f"{b.REPO_URL}/blob/main/site/README.md")


class MarkdownTextTests(unittest.TestCase):
    def test_title_and_description(self) -> None:
        text = "```\n# not a title\n```\n\n# The `Real` [title](x.md) #\n\nSome **bold** [link](y.md) text.\n"
        self.assertEqual(b.first_heading(text, "fallback"), "The Real title")
        self.assertEqual(b.first_paragraph(text), "Some bold link text.")


class HeadingTests(unittest.TestCase):
    def render(self, text: str) -> str:
        return b.render_markdown(text, b.Page("docs/x.md", "docs/x.html"), {}, Path("."), {})

    def test_issue_reference_at_line_start_is_not_a_heading(self) -> None:
        for text in ("1. One.\n2. #294 finds nothing.", "- #294 finds nothing.", "#294 finds nothing.", "Text\n#294 finds nothing."):
            body = self.render(text)
            self.assertNotRegex(body, r"<h[1-6]", text)
            self.assertIn("#294 finds nothing.", body, text)

    def test_spaced_headings_still_work(self) -> None:
        body = self.render("# Title\n\n## Part (#294) ##\nText\n\n###### Six\n\n####### Seven")
        self.assertIn('<h1 id="title">Title</h1>', body)
        self.assertRegex(body, r'<h2 id="[^"]+">Part \(#294\)</h2>')
        self.assertIn('<h6 id="six">Six</h6>', body)
        self.assertIn("<p>####### Seven</p>", body)


class DiscoveryTests(unittest.TestCase):
    def test_nested_docs_and_readme_index(self) -> None:
        repo = Path(tempfile.mkdtemp())
        self.addCleanup(shutil.rmtree, repo)
        for path in ("docs/a.md", "docs/paper/README.md", "docs/paper/intro.md", "docs/investigations/RCDS-005.md", "docs/_drafts/x.md", "docs/.hidden/y.md", "RESEARCH_STATUS.md"):
            (repo / path).parent.mkdir(parents=True, exist_ok=True)
            (repo / path).write_text("# T\n")
        pages = b.discover_pages(repo)
        self.assertEqual(
            {p.source: p.output for p in pages},
            {
                "RESEARCH_STATUS.md": "research-status.html",
                "docs/a.md": "docs/a.html",
                "docs/investigations/RCDS-005.md": "docs/investigations/RCDS-005.html",
                "docs/paper/README.md": "docs/paper/index.html",
                "docs/paper/intro.md": "docs/paper/intro.html",
            },
        )
        (repo / "docs/paper/index.md").write_text("# Clash\n")
        with self.assertRaises(SystemExit) as raised:
            b.discover_pages(repo)
        self.assertIn("docs/paper/index.html", str(raised.exception))
        published = b.published_paths(pages)
        self.assertEqual(published["docs/paper"], "docs/paper/index.html")
        rewriter = b.LinkRewriter(None, b.Page("docs/paper/intro.md", "docs/paper/intro.html"), published, repo)  # type: ignore[arg-type]
        self.assertEqual(rewriter.rewrite("../investigations/RCDS-005.md"), "../investigations/RCDS-005.html")
        self.assertEqual(rewriter.rewrite("./"), "index.html")
        self.assertEqual(rewriter.rewrite("../../RESEARCH_STATUS.md"), "../../research-status.html")


class MathAndCitationTests(unittest.TestCase):
    BIB = (
        "@article{leinster2011, author={Leinster, Tom}, title={A}, year={2011}}\n"
        "@article{two, author={Ad{\\'a}mek, Ji{\\v r}{\\'i} and Lawrence Moss}, title={B}, year=2018}\n"
        "@article{many, author={A, B and C, D and E, F}, title={C}, year={1987}}\n"
        "@misc{anon, title={Untitled}}\n"
    )

    def setUp(self) -> None:
        self.repo = Path(tempfile.mkdtemp())
        self.addCleanup(shutil.rmtree, self.repo)
        _, entries = b.parse_bibtex(self.BIB)
        self.entries = {e.key: e for e in entries}
        self.page = b.Page("docs/paper/intro.md", "docs/paper/intro.html")
        self.published = {self.page.source: self.page.output, b.BIBLIOGRAPHY: b.REFERENCES_PAGE}

    def render(self, text: str) -> str:
        return b.render_markdown(text, self.page, self.published, self.repo, self.entries)

    def test_inline_and_display_math_become_mathml(self) -> None:
        html = self.render("Let $x_1 * y_2 * z$ hold.\n\n$$\nX \\cong F(X)\n$$\n")
        self.assertEqual(html.count("<math "), 2)
        self.assertIn('display="inline"', html)
        self.assertIn('display="block"', html)
        self.assertNotIn("<em>", html)
        self.assertIn('<annotation encoding="application/x-tex">x_1 * y_2 * z</annotation>', html)
        self.assertIn("&#x02245;", html)

    def test_display_math_is_not_split_by_block_syntax(self) -> None:
        html = self.render("Before.\n\n$$\na\n- b\n\n1. c\n$$\n\nAfter.")
        self.assertEqual(html.count("<math "), 1)
        self.assertNotIn("<li>", html)
        self.assertNotIn("$$", html)
        for text in ("$$\nx\n\n\\notacommand\n$$", "$$\nx\n"):
            with self.assertRaises(SystemExit, msg=text):
                self.render(text)

    def test_multiline_code_spans_keep_display_math_literal(self) -> None:
        for text in ("Use `\n$$x$$\n` here.", "Use ``a\n$$\nb`` here.", "Use `a\n$$\\notacommand$$\n` here."):
            html = self.render(text)
            self.assertNotIn("<math", html, text)
            self.assertIn("<code>", html, text)
        # An unmatched backtick does not open a code span.
        self.assertIn("<math", self.render("A ` tick.\n$$\nx\n$$"))

    def test_text_that_is_not_math_is_kept(self) -> None:
        html = self.render("Costs $5 and $10, a \\$ sign, `$code$` and $ spaced $.\n\n```\n$$block$$\n```\n")
        self.assertNotIn("<math", html)
        self.assertIn("$5 and $10", html)
        self.assertIn("a $ sign", html)
        self.assertNotIn("\\$", html)
        self.assertIn("<code>$code$</code>", html)
        self.assertIn("$$block$$", html)

    def test_inline_math_may_wrap_lines(self) -> None:
        html = self.render("Let $x +\ny$ hold.")
        self.assertIn('display="inline"', html)
        with self.assertRaises(SystemExit):
            self.render("Let $x +\n\\notacommand y$ hold.")

    def test_math_is_escaped_in_annotation(self) -> None:
        self.assertIn("a &lt; b", self.render("$a < b$"))

    def test_bad_math_fails_the_build(self) -> None:
        for text in ("$x^$", "$\\notacommand x$", "$$ $$"):
            with self.assertRaises(SystemExit, msg=text) as raised:
                self.render(text)
            self.assertIn("docs/paper/intro.md", str(raised.exception))

    def test_citations(self) -> None:
        html = self.render("See [@leinster2011, p. 3; @two] and [-@many] or [@anon].")
        self.assertIn('<span class="citation">(<a href="../../references.html#leinster2011">Leinster 2011</a>, p. 3; ', html)
        self.assertIn('<a href="../../references.html#two">Adámek and Moss 2018</a>)', html)
        self.assertIn('(<a href="../../references.html#many">1987</a>)', html)
        self.assertIn(">Untitled n.d.</a>", html)

    def test_citations_may_wrap_lines(self) -> None:
        html = self.render("See [@leinster2011, pp.\n3-4;\n@two].")
        self.assertIn("Leinster 2011</a>, pp. 3-4; ", html)
        self.assertIn(">Adámek and Moss 2018</a>)", html)
        with self.assertRaises(SystemExit) as raised:
            self.render("See [@leinster2011;\n@missing].")
        self.assertIn("@missing", str(raised.exception))

    def test_family_names_match_in_both_name_forms(self) -> None:
        self.assertEqual(b.family_names("Ludwig van Beethoven"), ["van Beethoven"])
        self.assertEqual(b.family_names("van Beethoven, Ludwig"), ["van Beethoven"])
        self.assertEqual(b.family_names("van Gogh and Plato"), ["van Gogh", "Plato"])
        self.assertEqual(b.family_names("Jean de la Fontaine and Tom Leinster"), ["de la Fontaine", "Leinster"])
        self.assertEqual(b.family_names("{Barnes and Noble} and Plato"), ["Barnes and Noble", "Plato"])

    def test_citation_label_et_al(self) -> None:
        self.assertEqual(b.citation_label(self.entries["many"]), "A et al. 1987")

    def test_unknown_citation_fails_the_build(self) -> None:
        with self.assertRaises(SystemExit) as raised:
            self.render("See [@missing].")
        self.assertIn("@missing", str(raised.exception))

    def test_brackets_that_are_not_citations_are_kept(self) -> None:
        html = self.render("Email [me@example.org] or [a link](x.md) and [@ space].")
        self.assertIn("[me@example.org]", html)
        self.assertIn("[@ space]", html)
        self.assertIn("<a href=", html)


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
        (self.repo / "site" / "index.html").write_text('  <header class="site-header">\n    <a href="./">Home</a>\n  </header>\n<p>home</p>')
        (self.repo / "eng" / "site" / "page.html").write_text("{site_header}{title}{description}{canonical}{root}{body}{source_url}{source_path}")
        bib = self.repo / "literature" / "bibliography.bib"
        bib.write_text("@article{a, title={unclosed")
        out = self.repo / "_site"
        with self.assertRaises(SystemExit):
            b.build(self.repo, out)
        self.assertTrue((out / b.BUILD_MARKER).is_file())
        bib.write_text("@article{a, title={Fixed}}")
        b.build(self.repo, out)
        self.assertIn("Fixed", (out / b.REFERENCES_PAGE).read_text())


class LivingPreprintTests(unittest.TestCase):
    """Checks on the real repository's living preprint (issues #130 to #132)."""

    PAGE = "docs/paper/preprint.html"

    @classmethod
    def setUpClass(cls) -> None:
        cls.out = Path(tempfile.mkdtemp()).resolve() / "_site"
        cls.addClassCleanup(shutil.rmtree, cls.out.parent)
        b.build(Path(__file__).resolve().parents[2], cls.out)
        cls.html = (cls.out / cls.PAGE).read_text(encoding="utf-8")

    def test_published_at_the_canonical_url(self) -> None:
        self.assertIn('<link rel="canonical" href="https://cdcavell.github.io/RCDS/docs/paper/preprint.html">', self.html)

    def test_source_permalink_uses_main_build_commit(self) -> None:
        page = b.Page("docs/paper/preprint.md", self.PAGE)
        sha = "a" * 40
        with patch.dict(os.environ, {"GITHUB_REF": "refs/heads/main", "GITHUB_SHA": sha}):
            self.assertEqual(b.page_html("{source_url}", page, "Title", "", ""),
                             f"{b.REPO_URL}/blob/{sha}/docs/paper/preprint.md")
        for env in ({}, {"GITHUB_REF": "refs/pull/135/merge", "GITHUB_SHA": sha},
                    {"GITHUB_REF": "refs/heads/main", "GITHUB_SHA": "invalid"}):
            with patch.dict(os.environ, env, clear=True):
                self.assertEqual(b.page_html("{source_url}", page, "Title", "", ""),
                                 f"{b.REPO_URL}/blob/main/docs/paper/preprint.md")

    def test_reachable_from_navigation(self) -> None:
        self.assertIn('href="docs/paper/preprint.html"', (self.out / "index.html").read_text(encoding="utf-8"))
        self.assertIn('href="../../docs/paper/preprint.html">Preprint</a>', (self.out / "docs/investigations/RCDS-005.html").read_text(encoding="utf-8"))

    def test_status_disclaimer_and_no_finalized_paper_link(self) -> None:
        self.assertIn("Living research preprint.", self.html)
        self.assertIn("have not undergone independent human mathematical review", self.html)
        self.assertIn('id="finalized-research-paper"', self.html)
        self.assertIn("No finalized research paper is available.", self.html)
        self.assertNotRegex(self.html.lower(), r'href="[^"]*\.pdf"')
        self.assertNotIn('href=""', self.html)

    def test_every_citation_is_rendered(self) -> None:
        # A bracket whose items are not all @keys is left as text, not rejected, so check for leftovers.
        self.assertNotIn("[@", self.html)
        self.assertNotIn("[-@", self.html)

    def test_internal_links_and_anchors_resolve(self) -> None:
        assert_internal_links_resolve(self, self.out, self.PAGE)

    def test_revision_metadata(self) -> None:
        self.assertIn("Revision 41, 2027-01-01", self.html)

    def test_retired_proposals_are_separate_historical_summaries(self) -> None:
        home = (self.out / "index.html").read_text(encoding="utf-8")
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        anchor = "20-retired-unregistered-proposals-rcds-014-and-015"
        section = self.html.split(f'id="{anchor}"', 1)[1].split('id="finalized-research-paper"', 1)[0]
        register = status.split('id="investigation-register"', 1)[1].split('id="investigation-planning"', 1)[0]
        self.assertIn("six remain Planned", home)
        for number, issue, commit in (("014", 445, "e2eb013740033cf7cdfeb2db9c9b46d1035d915b"),
                                      ("015", 452, "eeed84a16ba9a00abf721df731cd176a79c5da86")):
            closeout = f"closeout-c0-no-suitable-bounded-target-issue-{issue}"
            card = home.split(f'id="rcds-{number}-closeout"', 1)[1].split("</div>", 1)[0]
            self.assertIn("Retired unregistered", card)
            self.assertIn(f"docs/rcds-{number}-overlap-check.html#{closeout}", card)
            self.assertIn(f"docs/paper/preprint.html#{anchor}", card)
            self.assertIn(commit, section)
            self.assertNotIn(f"RCDS-{number}", register)
            self.assertFalse((self.out / f"docs/investigations/RCDS-{number}.html").exists())
        self.assertIn("not impossibility theorems", section)
        self.assertIn("not independently reviewed", home)
        self.assertIn("least worst-case alphabet size is three", section)
        self.assertIn("exact one-deletion promise", section)
        assert_internal_links_resolve(self, self.out, "index.html")
        assert_internal_links_resolve(self, self.out, "research-status.html")

    def test_rcds016_is_a_separate_retired_summary(self) -> None:
        home = (self.out / "index.html").read_text(encoding="utf-8")
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        anchor = "21-retired-unregistered-proposal-rcds-016"
        closeout = "closeout-c0-no-suitable-bounded-target-issue-460"
        section = self.html.split(f'id="{anchor}"', 1)[1].split('id="22-retired-unregistered-proposal-rcds-017"', 1)[0]
        register = status.split('id="investigation-register"', 1)[1].split('id="investigation-planning"', 1)[0]
        retired = status.split('id="retired-unregistered-proposals"', 1)[1].split('id="cross-record-synthesis"', 1)[0]
        card = home.split('id="rcds-016-closeout"', 1)[1].split("</div>", 1)[0]
        self.assertIn("Eleven further proposals were retired unregistered", home)
        self.assertIn("Retired unregistered", card)
        self.assertIn(f"docs/rcds-016-overlap-check.html#{closeout}", card)
        self.assertIn(f"docs/paper/preprint.html#{anchor}", card)
        for text in (card, section, retired):
            self.assertIn("only up to reversal", text)
            self.assertIn("No external source was searched or opened", text)
            self.assertIn("no choice of direction can respect every symmetry of the unmarked tree", text)
            self.assertIn("If both are invariant, selecting one requires a further convention", text)
        for text in (section, retired):
            self.assertIn("30b8cefea2da69187a7601e85d0195a1047e1322", text)
        self.assertIn("not an impossibility theorem", section)
        self.assertNotIn("RCDS-016", register)
        self.assertFalse((self.out / "docs/investigations/RCDS-016.html").exists())

    def test_rcds017_is_a_separate_retired_summary(self) -> None:
        home = (self.out / "index.html").read_text(encoding="utf-8")
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        anchor = "22-retired-unregistered-proposal-rcds-017"
        closeout = "closeout-c0-no-suitable-bounded-target-issue-468"
        section = self.html.split(f'id="{anchor}"', 1)[1].split('id="23-retired-unregistered-proposal-rcds-018"', 1)[0]
        register = status.split('id="investigation-register"', 1)[1].split('id="investigation-planning"', 1)[0]
        retired = status.split('id="retired-unregistered-proposals"', 1)[1].split('id="cross-record-synthesis"', 1)[0]
        card = home.split('id="rcds-017-closeout"', 1)[1].split("</div>", 1)[0]
        self.assertIn("Retired unregistered", card)
        self.assertIn(f"docs/rcds-017-overlap-check.html#{closeout}", card)
        self.assertIn(f"docs/paper/preprint.html#{anchor}", card)
        for text in (card, section, retired):
            self.assertIn("every simple cycle has an even number of unequal constraints", text)
            self.assertIn("does not show structure arising from nothing", text)
            self.assertIn("No external source was searched or opened", text)
        for text in (section, retired):
            self.assertIn("16ac4406cf292cac00985c902c0567c3bcb487ac", text)
        self.assertIn("not an impossibility theorem", section)
        self.assertNotIn("RCDS-017", register)
        self.assertFalse((self.out / "docs/investigations/RCDS-017.html").exists())

    def test_rcds018_is_a_separate_retired_summary(self) -> None:
        home = (self.out / "index.html").read_text(encoding="utf-8")
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        anchor = "23-retired-unregistered-proposal-rcds-018"
        closeout = "closeout-c0-no-suitable-bounded-target-issue-477"
        section = self.html.split(f'id="{anchor}"', 1)[1].split('id="24-retired-unregistered-proposal-rcds-019"', 1)[0]
        register = status.split('id="investigation-register"', 1)[1].split('id="investigation-planning"', 1)[0]
        retired = status.split('id="retired-unregistered-proposals"', 1)[1].split('id="cross-record-synthesis"', 1)[0]
        card = home.split('id="rcds-018-closeout"', 1)[1].split("</div>", 1)[0]
        self.assertIn("Retired unregistered", card)
        self.assertIn(f"docs/rcds-018-overlap-check.html#{closeout}", card)
        self.assertIn(f"docs/paper/preprint.html#{anchor}", card)
        for text in (card, section, retired):
            self.assertIn("there are exactly two kinds, of algebraic orders 3 and 4", text)
            self.assertIn("does not show whether structures in general determine their rules", text)
            self.assertIn("No external source was searched or opened", text)
        for text in (section, retired):
            self.assertIn("6933da20c30121ec3d0a5371da6826f77bf74494", text)
        self.assertIn("not an impossibility theorem", section)
        self.assertNotIn("RCDS-018", register)
        self.assertFalse((self.out / "docs/investigations/RCDS-018.html").exists())

    def test_rcds019_is_a_separate_retired_summary(self) -> None:
        home = (self.out / "index.html").read_text(encoding="utf-8")
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        anchor = "24-retired-unregistered-proposal-rcds-019"
        closeout = "closeout-c0-no-suitable-bounded-target-issue-485"
        section = self.html.split(f'id="{anchor}"', 1)[1].split('id="25-retired-unregistered-proposal-rcds-020"', 1)[0]
        register = status.split('id="investigation-register"', 1)[1].split('id="investigation-planning"', 1)[0]
        retired = status.split('id="retired-unregistered-proposals"', 1)[1].split('id="cross-record-synthesis"', 1)[0]
        card = home.split('id="rcds-019-closeout"', 1)[1].split("</div>", 1)[0]
        self.assertIn("Retired unregistered", card)
        self.assertIn(f"docs/rcds-019-overlap-check.html#{closeout}", card)
        self.assertIn(f"docs/paper/preprint.html#{anchor}", card)
        for text in (card, section, retired):
            self.assertIn("the two cycle neighbors of each vertex have equal degree", text)
            self.assertIn("The rule is literally unique exactly when one full pairing exists", text)
            self.assertIn("Uniqueness up to symmetry is a separate question", text)
            self.assertIn("The reference pairing is used for the test, not supplied as additional information", text)
            self.assertIn("does not show that structures in general determine their own rules or properties", text)
            self.assertIn("No external source was searched or opened", text)
        for text in (section, retired):
            self.assertIn("82fba6f367851898c70703a89a875859e4db45b3", text)
        self.assertIn("not an impossibility theorem", section)
        self.assertIn("no graph on which the reading varies across compatible rules was exhibited", section)
        self.assertNotIn("RCDS-019", register)
        self.assertFalse((self.out / "docs/investigations/RCDS-019.html").exists())

    def test_rcds020_is_a_separate_retired_summary(self) -> None:
        home = (self.out / "index.html").read_text(encoding="utf-8")
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        anchor = "25-retired-unregistered-proposal-rcds-020"
        closeout = "closeout-c0-no-suitable-bounded-target-issue-493"
        section = self.html.split(f'id="{anchor}"', 1)[1].split('id="26-four-record-synthesis-of-rcds-006-011-012-and-013"', 1)[0]
        register = status.split('id="investigation-register"', 1)[1].split('id="investigation-planning"', 1)[0]
        retired = status.split('id="retired-unregistered-proposals"', 1)[1].split('id="cross-record-synthesis"', 1)[0]
        card = home.split('id="rcds-020-closeout"', 1)[1].split("</div>", 1)[0]
        self.assertIn("Retired unregistered", card)
        self.assertIn(f"docs/rcds-020-overlap-check.html#{closeout}", card)
        self.assertIn(f"docs/paper/preprint.html#{anchor}", card)
        for text in (card, section, retired):
            self.assertIn("yet the set of vertices it could newly link to in one further move can change", text)
            self.assertIn("only if it is linked to exactly one of the three", text)
            self.assertIn("The links determine which moves are allowed, not which move happens", text)
            self.assertIn("does not show that structures in general are constituted by observation", text)
            self.assertIn("No external source was searched or opened", text)
        for text in (section, retired):
            self.assertIn("3cf5c1317561cee5ae12b3ea0cb7402c225918f4", text)
        self.assertIn("not an impossibility theorem", section)
        self.assertIn("no evidence that observation constitutes a structure", section)
        self.assertNotIn("RCDS-020", register)
        self.assertFalse((self.out / "docs/investigations/RCDS-020.html").exists())

    def test_rcds021_is_a_separate_retired_summary(self) -> None:
        home = (self.out / "index.html").read_text(encoding="utf-8")
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        laboratory = (Path(__file__).resolve().parents[2] / "src/RCDS.Web/Views/Laboratory/Index.cshtml").read_text(encoding="utf-8")
        anchor = "27-retired-unregistered-proposal-rcds-021"
        closeout = "closeout-c0-no-suitable-bounded-target-issue-537"
        section = self.html.split(f'id="{anchor}"', 1)[1].split('id="28-retired-unregistered-proposal-rcds-022"', 1)[0]
        register = status.split('id="investigation-register"', 1)[1].split('id="investigation-planning"', 1)[0]
        retired = status.split('id="retired-unregistered-proposals"', 1)[1].split('id="cross-record-synthesis"', 1)[0]
        card = home.split('id="rcds-021-closeout"', 1)[1].split("</div>", 1)[0]
        self.assertIn("Retired unregistered", card)
        self.assertIn(f"docs/rcds-021-overlap-check.html#{closeout}", card)
        self.assertIn(f"docs/paper/preprint.html#{anchor}", card)
        self.assertIn(f'id="{closeout}"', (self.out / "docs/rcds-021-overlap-check.html").read_text(encoding="utf-8"))
        start = section.index("A borderless surface, here a sphere")
        summary = section[start:section.index("</p>", start)]
        for phrase in (
            "With 6 or 7 points, the view settles which views are possible after one move",
            "only in one of them can it gain a seventh neighbor",
            "determine which moves are allowed, not which move happens",
            "does not show that a structure determines its own rule or its own horizon",
            "No external source was searched or opened",
        ):
            self.assertIn(phrase, summary)
        for text in (card, retired, laboratory):
            self.assertIn(summary, text)
        for text in (section, retired, laboratory):
            self.assertIn("0a2c632a9cba03542e12fb8de384839781900954", text)
        self.assertIn("not an impossibility theorem", section)
        self.assertIn("not a claim that a universe has no outside", section)
        self.assertNotIn("RCDS-021", register)
        self.assertFalse((self.out / "docs/investigations/RCDS-021.html").exists())

    def test_rcds022_is_a_separate_retired_summary(self) -> None:
        home = (self.out / "index.html").read_text(encoding="utf-8")
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        laboratory = (Path(__file__).resolve().parents[2] / "src/RCDS.Web/Views/Laboratory/Index.cshtml").read_text(encoding="utf-8")
        anchor = "28-retired-unregistered-proposal-rcds-022"
        closeout = "closeout-c0-no-suitable-bounded-target-issue-543"
        section = self.html.split(f'id="{anchor}"', 1)[1].split('id="29-retired-unregistered-proposal-rcds-023"', 1)[0]
        register = status.split('id="investigation-register"', 1)[1].split('id="investigation-planning"', 1)[0]
        retired = status.split('id="retired-unregistered-proposals"', 1)[1].split('id="cross-record-synthesis"', 1)[0]
        card = home.split('id="rcds-022-closeout"', 1)[1].split("</div>", 1)[0]
        self.assertIn("Retired unregistered", card)
        self.assertIn(f"docs/rcds-022-overlap-check.html#{closeout}", card)
        self.assertIn(f"docs/paper/preprint.html#{anchor}", card)
        self.assertIn(f'id="{closeout}"', (self.out / "docs/rcds-022-overlap-check.html").read_text(encoding="utf-8"))
        start = section.index("A sphere and a torus (the surface of a ring)")
        summary = section[start:section.index("</p>", start)]
        for phrase in (
            "a torus with 7 points has none and cannot move at all",
            "on the one torus examined, no move does",
            "This does not show that the kind of surface is the cause",
            "it is the actual arrangement of its edges that blocks them",
            "On this same torus, two points with the same view have different possible next views",
            "the source leads were not verified",
        ):
            self.assertIn(phrase, summary)
        for text in (card, retired, laboratory):
            self.assertIn(summary, text)
        for text in (section, retired, laboratory):
            self.assertIn("7cdff729e558cb56c53cfedd2f54a92a1d3faebb", text)
        self.assertIn("not an impossibility theorem", section)
        self.assertIn("does not say that topology has no effect on transformation", section)
        self.assertNotIn("RCDS-022", register)
        self.assertFalse((self.out / "docs/investigations/RCDS-022.html").exists())

    def test_rcds023_is_a_separate_retired_summary(self) -> None:
        home = (self.out / "index.html").read_text(encoding="utf-8")
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        laboratory = (Path(__file__).resolve().parents[2] / "src/RCDS.Web/Views/Laboratory/Index.cshtml").read_text(encoding="utf-8")
        anchor = "29-retired-unregistered-proposal-rcds-023"
        closeout = "closeout-c0-no-suitable-bounded-target-issue-552"
        section = self.html.split(f'id="{anchor}"', 1)[1].split('id="30-retired-unregistered-proposal-rcds-024"', 1)[0]
        register = status.split('id="investigation-register"', 1)[1].split('id="investigation-planning"', 1)[0]
        retired = status.split('id="retired-unregistered-proposals"', 1)[1].split('id="cross-record-synthesis"', 1)[0]
        card = home.split('id="rcds-023-closeout"', 1)[1].split("</div>", 1)[0]
        lab_card = laboratory.split('id="rcds-023-closeout"', 1)[1].split("</article>", 1)[0]
        status_row = retired.split("RCDS-023 —", 1)[1].split("</tr>", 1)[0]
        self.assertIn("Retired unregistered", card)
        self.assertIn(f"docs/rcds-023-overlap-check.html#{closeout}", card)
        self.assertIn(f"docs/paper/preprint.html#{anchor}", card)
        self.assertIn(f'id="{closeout}"', (self.out / "docs/rcds-023-overlap-check.html").read_text(encoding="utf-8"))
        start = section.index("A sphere is given only as a list of triangles on eight points")
        summary = section[start:section.index("</p>", start)]
        for phrase in (
            "a point sees its number of neighbors",
            "provided that edge is absent",
            "every symmetry of the result must still leave the point in place",
            "None passes twice in a row at the same point",
            "not that the move happens",
            "does not show that a structure produces its own rule or its own way of being observed",
            "No external source was searched or opened, and no human mathematician has checked the argument",
        ):
            self.assertIn(phrase, summary)
        for text in (card, status_row, lab_card):
            self.assertIn(summary, text)
        pin = f"blob/c84feb41b6df9312f126dd46c9e05bf7771904be/docs/rcds-023-overlap-check.md#{closeout}"
        for text in (section, status_row, lab_card):
            self.assertIn(pin, text)
        self.assertIn("not an impossibility theorem", section)
        self.assertIn("does not say that a structure cannot determine its own changes", section)
        self.assertNotIn("RCDS-023", register)
        self.assertFalse((self.out / "docs/investigations/RCDS-023.html").exists())

    def test_rcds024_is_a_separate_retired_summary(self) -> None:
        home = (self.out / "index.html").read_text(encoding="utf-8")
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        laboratory = (Path(__file__).resolve().parents[2] / "src/RCDS.Web/Views/Laboratory/Index.cshtml").read_text(encoding="utf-8")
        anchor = "30-retired-unregistered-proposal-rcds-024"
        closeout = "closeout-c0-no-suitable-bounded-target-issue-557"
        section = self.html.split(f'id="{anchor}"', 1)[1].split('id="finalized-research-paper"', 1)[0]
        register = status.split('id="investigation-register"', 1)[1].split('id="investigation-planning"', 1)[0]
        retired = status.split('id="retired-unregistered-proposals"', 1)[1].split('id="cross-record-synthesis"', 1)[0]
        card = home.split('id="rcds-024-closeout"', 1)[1].split("</div>", 1)[0]
        lab_card = laboratory.split('id="rcds-024-closeout"', 1)[1].split("</article>", 1)[0]
        status_row = retired.split("RCDS-024 —", 1)[1].split("</tr>", 1)[0]
        self.assertIn("Retired unregistered", card)
        self.assertIn(f"docs/rcds-024-overlap-check.html#{closeout}", card)
        self.assertIn(f"docs/paper/preprint.html#{anchor}", card)
        self.assertIn(f'id="{closeout}"', (self.out / "docs/rcds-024-overlap-check.html").read_text(encoding="utf-8"))
        start = section.index("Three small records each list two or three entries")
        summary = section[start:section.index("</p>", start)]
        for phrase in (
            "a missing link says nothing",
            "Relations have no direction, and nothing is related to itself",
            "No overall set of points and no overall graph is supplied",
            "No whole may contain a point that no record lists",
            "exactly when the links cause no conflict",
            "the three can still conflict",
            "up to isomorphism, exactly when every two of its points appear together in some record",
            "does not show structure arising from nothing",
            "not produced in time or by observing",
            "does not decide whether structure must come before observation",
            "No external source was searched or opened. The closeout records no independent human review of the argument",
        ):
            self.assertIn(phrase, summary)
        # Anchor both ends, so text added before or after a copy of the summary fails.
        self.assertIn(f"C0.</strong> {summary}</p>", card)
        self.assertIn(f"Closeout at accepted commit</a>. {summary} The closest overlaps are", status_row)
        self.assertIn(f"<p>{summary}</p>", lab_card)
        pin = f"blob/7822ba861597d75c68fada5a909e9c6d44479112/docs/rcds-024-overlap-check.md#{closeout}"
        for text in (section, status_row, lab_card):
            self.assertIn(pin, text)
        self.assertIn("not an impossibility theorem", section)
        self.assertIn("does not say that reconstruction from incomplete observations is impossible", section)
        self.assertNotIn("RCDS-024", register)
        self.assertFalse((self.out / "docs/investigations/RCDS-024.html").exists())

    def test_four_record_synthesis_summaries_match_and_stay_provisional(self) -> None:
        def paragraph(text: str) -> str:
            start = text.index("This planning comparison set RCDS-006")
            end = "every row is provisional and not independently reviewed."
            return text[start:text.index(end, start) + len(end)]

        home = (self.out / "index.html").read_text(encoding="utf-8")
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        note = (self.out / "docs/rcds-observation-and-transformation-synthesis.html").read_text(encoding="utf-8")
        repo = Path(__file__).resolve().parents[2]
        readme = (repo / "README.md").read_text(encoding="utf-8")
        laboratory = (repo / "src/RCDS.Web/Views/Laboratory/Index.cshtml").read_text(encoding="utf-8")
        anchor = "26-four-record-synthesis-of-rcds-006-011-012-and-013"
        pin = "6dc63d954c56ca0b79e9fca76ae348e8bdacccd8"
        section = self.html.split(f'id="{anchor}"', 1)[1].split('id="27-retired-unregistered-proposal-rcds-021"', 1)[0]
        register = status.split('id="investigation-register"', 1)[1].split('id="investigation-planning"', 1)[0]
        entry = status.split('id="cross-record-synthesis"', 1)[1].split('id="candidate-questions"', 1)[0]
        card = home.split('id="four-record-synthesis"', 1)[1].split("</div>", 1)[0]
        expected = paragraph(readme)
        for text in (card, section, entry, laboratory):
            self.assertEqual(expected, paragraph(text))
        self.assertIn("no supported formal bridge", expected)
        for text in (card, section, entry, laboratory):
            self.assertIn(pin, text)
        for target in ("phase-s4-supported-connections-gaps-and-decision-packet-issue-502", "maintainer-disposition-option-1", "in-plain-words", "phase-s5-public-presentation-and-closeout-issue-503"):
            self.assertIn(f'id="{target}"', note)
        self.assertIn(f"docs/paper/preprint.html#{anchor}", card)
        self.assertIn("no new result, equivalence or unification", section)
        self.assertNotIn("synthesis", register.lower())
        retired = status.split('id="retired-unregistered-proposals"', 1)[1].split('id="cross-record-synthesis"', 1)[0]
        self.assertNotIn("This planning comparison set RCDS-006", retired)
        self.assertIn("Within the comparisons undertaken", expected)
        self.assertIn("no new research computation", expected)

    def test_rcds004_expansion_is_separate_from_the_finite_reproduction(self) -> None:
        anchor = "18-planning-summary-rcds-004-expansion"
        self.assertIn('href="#rcds-004-expansion"', (self.out / "index.html").read_text(encoding="utf-8"))
        home = (self.out / "index.html").read_text(encoding="utf-8")
        self.assertIn(f'docs/paper/preprint.html#{anchor}', home)
        for target in ("final-property-map-finite-orders", "final-property-map-continuum", "maintainer-decision-on-354"):
            self.assertIn(f"docs/rcds-004-expansion-preliminary-definitions.html#{target}", home)
        planning = self.html.split(f'id="{anchor}"', 1)[1].split('id="19-planning-summary-rcds-006-expansion"', 1)[0]
        self.assertIn("f46aad3e8918f182247291464a9e46c30c03f704", planning)
        for phrase in ("RB5", "not activated", "Qualified independent human review", "further literature verification"):
            self.assertIn(phrase, home.split('id="rcds-004-expansion"', 1)[1].split("</div>", 1)[0])
            self.assertIn(phrase, planning)
        self.assertIn("provisional and unselected", planning)
        self.assertIn("E5(iii)", planning)
        self.assertIn('href="#93-negative-findings-and-controls"', planning)

    def test_rcds006_expansion_is_planning_only_on_the_public_pages(self) -> None:
        """Issue #372: C0 and the partial analogy appear as recorded, apart from the RCDS-006 reproduction."""
        repo = Path(__file__).resolve().parents[2]
        anchor = "19-planning-summary-rcds-006-expansion"
        record = "rcds-006-expansion-preliminary-definitions"
        home = (self.out / "index.html").read_text(encoding="utf-8")
        self.assertIn('href="#rcds-006-expansion"', home)
        card = home.split('id="rcds-006-expansion"', 1)[1].split("</div>", 1)[0]
        self.assertIn(f"docs/paper/preprint.html#{anchor}", card)
        for target in ("why-the-claims-are-direct-consequences", "closing-review-of-parent-issue-372",
                       "phase-d-one-rcds-013-example-under-the-fixed-reading-question-issue-376",
                       "maintainer-decision-c0-for-the-rcds-006-expansion-issue-374"):
            self.assertIn(f"docs/{record}.html#{target}", card)
        planning = self.html.split(f'id="{anchor}"', 1)[1].split('id="finalized-research-paper"', 1)[0]
        self.assertIn("859d6b72919129de969ed8ec4a9c8dc0b9555012", planning)
        self.assertIn("The record gives no linear example with distinct inputs", planning)
        readme = (repo / "README.md").read_text(encoding="utf-8")
        readme = readme.split("### RCDS-006: joint linear observation", 1)[1].split("\n### ", 1)[0]
        for text in (card, planning, readme):
            for phrase in ("C0", "no suitable bounded target", "partial analogy", "planning only", "not independently reviewed"):
                self.assertIn(phrase.casefold(), text.casefold())
        # The transcribed table must match the record. This compares text, not mathematics.
        pattern = r"^\| \$S_\d=.*\|$"
        source = (repo / "docs" / f"{record}.md").read_text(encoding="utf-8")
        preprint = (repo / "docs" / "paper" / "preprint.md").read_text(encoding="utf-8")
        rows = re.findall(pattern, source, re.M)
        self.assertEqual(5, len(rows))
        self.assertEqual(rows, re.findall(pattern, preprint, re.M))

    def test_completed_planning_is_separate_from_mathematical_findings(self) -> None:
        homepage = (self.out / "index.html").read_text(encoding="utf-8")
        self.assertIn('id="14-completed-planning-and-methodology-review-rcds-008011"', self.html)
        for number, issue, suffix in (("008", 232, "phase-0"), ("009", 250, "phase-0"),
                                      ("010", 266, "phase-0"), ("011", 276, "planning")):
            packet = f"rcds-{number}-{suffix}-review-packet.html"
            self.assertIn(f'href="../{packet}"', self.html)
            self.assertIn(f'href="docs/{packet}"', homepage)
            self.assertIn(f'https://github.com/cdcavell/RCDS/issues/{issue}', self.html)
            self.assertIn(f'https://github.com/cdcavell/RCDS/issues/{issue}', homepage)
            self.assertFalse((self.out / f"docs/investigations/RCDS-{number}.html").exists())
        self.assertIn("Revise/defer", self.html)
        self.assertIn("not impossibility theorems", self.html)
        self.assertIn("no mathematical claim-evidence row", self.html)
        self.assertIn("read-only planning summaries", homepage)
        for heading in ("Table 1. Individual and joint separation",
                        "Table 2. Distinction of a fixed pair",
                        "Table 3. Compatible configurations and identifiable properties"):
            self.assertIn(heading, self.html)
        self.assertIn("No cross-investigation truth table is justified", self.html)
        self.assertIn("historical hand-worked planning controls", self.html)

    def test_rcds011_boolean_tables_match_the_record(self) -> None:
        planning = (self.out / "docs/rcds-011-preliminary-definitions.html").read_text(encoding="utf-8")
        record_section = planning.split('id="boolean-analysis"', 1)[1].split(
            'id="tentative-vocabulary-and-proposed-phase-1-boundary"', 1)[0]
        anchor = "141-rcds-011-boolean-analysis-three-recorded-planning-tables"
        manuscript_section = self.html.split(f'id="{anchor}"', 1)[1].split(
            'id="15-completed-planning-rcds-012"', 1)[0]
        record_tables = re.findall(r"<table>.*?</table>", record_section, re.S)
        self.assertEqual(3, len(record_tables))
        self.assertEqual(record_tables, re.findall(r"<table>.*?</table>", manuscript_section, re.S))
        homepage = (self.out / "index.html").read_text(encoding="utf-8")
        self.assertIn(f'href="docs/paper/preprint.html#{anchor}"', homepage)

    def test_rcds012_planning_summary_matches_the_record(self) -> None:
        planning = (self.out / "docs/rcds-012-preliminary-definitions.html").read_text(encoding="utf-8")
        record_section = planning.split('id="control-matrix"', 1)[1].split('id="distinctions-kept-apart"', 1)[0]
        section = self.html.split('id="15-completed-planning-rcds-012"', 1)[1].split(
            'id="16-planning-summary-rcds-013"', 1)[0]
        anchor = "151-rcds-012-extra-information-controls-the-recorded-matrix"
        matrix = section.split(f'id="{anchor}"', 1)[1]
        record_tables = re.findall(r"<table>.*?</table>", record_section, re.S)
        self.assertEqual(1, len(record_tables))
        self.assertEqual(record_tables, re.findall(r"<table>.*?</table>", matrix, re.S))
        for phrase in ("C0, no suitable bounded target", "not independently reviewed", "not an impossibility result",
                       "not evidence for a further ingredient", "RCDS-012 is not retired", "was not run",
                       "K1 equal-baseline pair", "on this frozen pilot class only", "stays unread and is not relied on",
                       "covers one sentence and yes/no targets only", "expressly selected C0",
                       "ce44f16a32cc41ca000a6f9ede1bd3eb8aead309"):
            self.assertIn(phrase, section)
        homepage = (self.out / "index.html").read_text(encoding="utf-8")
        self.assertIn(f'href="docs/paper/preprint.html#{anchor}"', homepage)
        self.assertIn("RCDS-008 through RCDS-013 have read-only planning summaries", homepage)
        self.assertIn("C0: no suitable bounded target found in this audit. Not a finding or impossibility result, "
                      "not independently reviewed. No target selected or activated.", homepage)
        self.assertIn('href="docs/paper/preprint.html#152-decision-provenance"', homepage)

    def test_rcds013_planning_summary_matches_the_record(self) -> None:
        """Issue #300: preprint tables equal the record's, with the disposition and limits stated."""
        planning = (self.out / "docs/rcds-013-preliminary-definitions.html").read_text(encoding="utf-8")
        section = self.html.split('id="16-planning-summary-rcds-013"', 1)[1].split(
            'id="17-planning-summary-rcds-013-expansion"', 1)[0]
        homepage = (self.out / "index.html").read_text(encoding="utf-8")
        for record_anchor, anchor in (
                ("table-1-every-way-to-reach-the-three-element-chain", "161-rcds-013-every-way-to-reach-the-three-element-chain"),
                ("the-specimen", "162-rcds-013-enumeration-counts")):
            record_tables = re.findall(r"<table>.*?</table>", planning.split(f'id="{record_anchor}"', 1)[1].split("<h3", 1)[0], re.S)
            summary_tables = re.findall(r"<table>.*?</table>", section.split(f'id="{anchor}"', 1)[1].split("<h3", 1)[0], re.S)
            self.assertEqual(record_tables[-1:], summary_tables, anchor)
            self.assertEqual(1, len(summary_tables), anchor)
            self.assertIn(f'href="docs/paper/preprint.html#{anchor}"', homepage)
        for phrase in ("Revise/defer", "not independently reviewed", "claim no novelty", "side information",
                       "not a finding that no suitable target exists", "It proves none of the statements",
                       "11d29507de153d353753781d97884f6803e8be90"):
            self.assertIn(phrase, section)
        card = homepage.split('id="rcds-013-planning"', 1)[1].split("</div>", 1)[0]
        for phrase in ("Planned &mdash; Revise/defer.", "No target is selected and nothing is activated",
                       "not independently reviewed", "which is not a proof", "https://github.com/cdcavell/RCDS/issues/315"):
            self.assertIn(phrase, card)

    def test_rcds013_expansion_summary_matches_the_record(self) -> None:
        """Issue #326: the expansion is shown as C0 planning, apart from the original Revise/defer planning."""
        record = (self.out / "docs/rcds-013-expansion-preliminary-definitions.html").read_text(encoding="utf-8")
        section = self.html.split('id="17-planning-summary-rcds-013-expansion"', 1)[1].split('id="finalized-research-paper"', 1)[0]
        homepage = (self.out / "index.html").read_text(encoding="utf-8")
        anchor = "172-rcds-013-expansion-single-step-counts"
        specimen = record.split('id="the-expansion-specimen"', 1)[1].split("<h3", 1)[0]
        counts = section.split(f'id="{anchor}"', 1)[1].split("<h3", 1)[0]
        self.assertIn("Each rule column totals", counts)
        tables = re.findall(r"<table>.*?</table>", counts, re.S)
        self.assertEqual(1, len(tables))
        self.assertEqual(re.findall(r"<table>.*?</table>", specimen, re.S)[-1:], tables)
        self.assertIn(f'href="docs/paper/preprint.html#{anchor}"', homepage)
        for phrase in ("separate from the original RCDS-013 planning", "no suitable bounded target for the expansion",
                       "stays Planned under Revise/defer", "not independently reviewed", "claim no novelty",
                       "C0 is not an impossibility result", "It proves none of the statements",
                       "b4be8e4246ebbb4642a7b00e890d39ec903bd50d"):
            self.assertIn(phrase, section)
        card = homepage.split('id="rcds-013-expansion-planning"', 1)[1].split("</div>", 1)[0]
        for phrase in ("C0, no suitable bounded target for the expansion", "No target is selected and nothing is activated",
                       "which stays under Revise/defer", "not independently reviewed", "which is not a proof",
                       "not an impossibility result", "covers the original planning only",
                       "Prepared with AI assistance", "b4be8e4246ebbb4642a7b00e890d39ec903bd50d"):
            self.assertIn(phrase, card)

    def test_rcds012_packet_routes_open_review(self) -> None:
        packet_path = self.out / "docs/rcds-012-phase-0-review-packet.html"
        self.assertTrue(packet_path.is_file())
        packet = packet_path.read_text(encoding="utf-8")
        for phrase in ("Independent Phase 0 review open",
                       "C0, no suitable bounded target", "not independently reviewed",
                       "https://github.com/cdcavell/RCDS/issues/312",
                       "ce44f16a32cc41ca000a6f9ede1bd3eb8aead309",
                       "976d1c2e8cd49bbe8689072328cb19c2e779e307",
                       "Site, Preprint and Laboratory reconciliation"):
            self.assertIn(phrase, packet)
        assert_internal_links_resolve(self, self.out, "docs/rcds-012-phase-0-review-packet.html")

        homepage = (self.out / "index.html").read_text(encoding="utf-8")
        review = (self.out / "docs/independent-review.html").read_text(encoding="utf-8")
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        for surface in (homepage, review, status, self.html):
            self.assertIn("rcds-012-phase-0-review-packet.html", surface)
        self.assertIn("https://github.com/cdcavell/RCDS/issues/312", homepage)
        self.assertIn("https://github.com/cdcavell/RCDS/issues/312", review)
        self.assertIn("At revision 25 the review gate was unopened", self.html)
        planning = self.html.split('id="15-completed-planning-rcds-012"', 1)[1].split("<h3", 1)[0]
        self.assertIn('href="https://github.com/cdcavell/RCDS/issues/312"', planning)
        self.assertNotIn("no methodology-review issue", planning)
        self.assertNotIn("gate unopened", planning)
        for guide in ("docs/paper/index.html", "docs/roadmap.html", "docs/software-laboratory.html"):
            content = (self.out / guide).read_text(encoding="utf-8")
            self.assertIn('href="https://github.com/cdcavell/RCDS/issues/312"', content, guide)

    def test_rcds008_is_planning_only(self) -> None:
        self.assertIn('id="13-proposed-research-after-rcds-007-rcds-008"', self.html)
        self.assertIn("Planned: literature and definition audit only", self.html)
        self.assertIn("Alpha-8 does not support this hypothesis", self.html)
        self.assertIn("no claim-evidence row", self.html)
        self.assertIn("C0, no suitable target", self.html)
        pinned = "https://github.com/cdcavell/RCDS/blob/1eab2e0edfca1d6ae19f83ffe9ddc80ab7cc348b/docs/rcds-008-preliminary-definitions.md"
        self.assertEqual(4, self.html.count(pinned))
        self.assertNotIn("https://github.com/cdcavell/RCDS/blob/main/docs/rcds-008-preliminary-definitions.md", self.html)
        self.assertNotIn("github.com/cdcavell/RCDS/blob/a958067/", self.html)
        planning = (self.out / "docs/rcds-008-preliminary-definitions.html").read_text(encoding="utf-8")
        self.assertIn("Planning proposal only", planning)
        self.assertIn("No candidate is selected", planning)
        self.assertIn("Possible follow-on A", planning)
        self.assertIn("Structural-determination gate", planning)
        self.assertIn("not obtained only by choosing and numbering", planning)
        self.assertIn("standard Dedekind-infinite criterion", planning)
        self.assertIn("converse from infinite to Dedekind-infinite is not provable", planning)
        self.assertIn("countable choice suffices", planning)
        self.assertIn("RCDS-006 is the nearest existing RCDS investigation", planning)
        assert_internal_links_resolve(self, self.out, "docs/rcds-008-preliminary-definitions.html")

    def test_rcds008_phase0a_source_register(self) -> None:
        page = "docs/rcds-008-preliminary-definitions.html"
        planning = (self.out / page).read_text(encoding="utf-8")
        keys = (
            "viro2015sets", "hrbacekjech1999settheory", "moschovakis2006notes",
            "jech2006settheory", "zanardi2001virtual", "tropp2024probability",
            "burris2012universal", "dey2024probability", "vanneerven2008stochastic",
            "randrianantoanina2002martingale", "degroote2005observables",
        )
        tables = re.findall(r"<table\b[^>]*>.*?</table>", planning, re.S)
        registers = [
            table for table in tables
            if re.findall(r"<th\b[^>]*>(.*?)</th>", table, re.S) == [
                "ID and pinned bibliographic identity", "Exact source and scope checked",
                "Hypotheses and conclusion relevant here", "Status and dependencies not checked",
            ]
        ]
        self.assertEqual(1, len(registers))
        rows = re.findall(r"<tr\b[^>]*>\s*<td\b[^>]*>S(\d+):.*?</tr>", registers[0], re.S)
        self.assertEqual([str(i) for i in range(1, 12)], rows)
        references = (self.out / "references.html").read_text(encoding="utf-8")
        allowed = {
            2: "https://www.routledge.com/Introduction-to-Set-Theory/Jech-Hrbacek/p/book/9780824779153",
            3: "https://doi.org/10.1007/0-387-31609-4",
            4: "https://doi.org/10.1007/3-540-44761-X",
        }

        def external_links(fragment: str) -> list[str]:
            links = [html.unescape(href) for href in re.findall(r'href="([^"]+)"', fragment)]
            return [href for href in links if urlsplit(href).scheme or urlsplit(href).netloc]

        for i, key in enumerate(keys, 1):
            with self.subTest(source=i):
                row = re.search(rf"<tr\b[^>]*>\s*<td\b[^>]*>S{i}:.*?</tr>", registers[0], re.S)
                self.assertIsNotNone(row)
                self.assertIn(f'href="../references.html#{key}"', row.group())
                entries = re.findall(rf'<li id="{key}">.*?</li>', references, re.S)
                self.assertEqual(1, len(entries), key)
                if i in allowed:
                    self.assertNotRegex(row.group(), r"\bPDF pp?\.")
                    self.assertEqual([allowed[i]], external_links(row.group()))
                    self.assertEqual([allowed[i]], external_links(entries[0]))
        self.assertNotIn("[@", planning)
        # Require exactly one allowed external link in each S2–S4 source row
        # and reference entry, including multiplicity. Exclude the former scan
        # sites from both complete rendered pages, too.
        for location, rendered in ((page, planning), ("references.html", references)):
            for domain in ("nzdr.ru", "zaco.au", "pages.jh.edu/rrynasi1/"):
                with self.subTest(page=location, scan_domain=domain):
                    self.assertNotIn(domain, rendered)
        assert_internal_links_resolve(self, self.out, "references.html")
        assert_internal_links_resolve(self, self.out, page)
        # Check that the planning register retains this specific navigation link,
        # not just that whatever links happen to be present resolve.
        anchor = "phase-0a-foundations-hidden-order-and-nested-information-structures-issue-220"
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        self.assertIn(f'href="{page}#{anchor}"', status)
        self.assertIn(f'id="{anchor}"', planning)
        assert_internal_links_resolve(self, self.out, "research-status.html")

    def test_rcds008_phase0a_rendered_version_metadata(self) -> None:
        references = (self.out / "references.html").read_text(encoding="utf-8")
        expected = {
            "jech2006settheory": (
                "Third Millennium Edition, revised and expanded (2003)",
                "corrected fourth printing (2006)", "doi:10.1007/3-540-44761-X",
            ),
            "tropp2024probability": (
                "Probability Theory & Computational Mathematics", "2023-01", "Fall 2024 author PDF",
                "December 2023 citation", "10.7907/q75sz-e1e79", "Fall 2023 notes",
            ),
            "burris2012universal": (
                "Millennium Edition, 2012 update", "Author-hosted PDF", "1981 Springer-Verlag edition",
            ),
            "dey2024probability": ("Probability basics", "Spring 2024 course PDF", "January 18, 2023"),
            "vanneerven2008stochastic": ("ISEM Lecture Notes 2007/08", "end of the lecture-note period", "(2008)"),
        }
        for key, fragments in expected.items():
            with self.subTest(reference=key):
                entry = re.search(rf'<li id="{key}">.*?</li>', references, re.S)
                self.assertIsNotNone(entry)
                for fragment in fragments:
                    self.assertIn(fragment, html.unescape(entry.group()))
                if key == "tropp2024probability":
                    self.assertIn(
                        '<span class="ref-title">CMS/ACM 117: Probability Theory &amp; Computational Mathematics</span>',
                        entry.group(),
                    )
                    self.assertNotIn(r"\&", html.unescape(entry.group()))

    def test_rcds008_phase0a_gate_verdicts(self) -> None:
        page = "docs/rcds-008-preliminary-definitions.html"
        planning = (self.out / page).read_text(encoding="utf-8")
        tables = re.findall(r"<table\b[^>]*>.*?</table>", planning, re.S)
        matrix = [
            table for table in tables
            if re.findall(r"<th\b[^>]*>(.*?)</th>", table, re.S) == [
                "Route", "G1 base data", "G2 static definition", "G3 structural determination",
                "G4 order versus time", "G5 choice comparison", "G8 novelty",
            ]
        ]
        self.assertEqual(1, len(matrix))
        rows = re.findall(r"<tr\b[^>]*>(.*?)</tr>", matrix[0], re.S)
        data = [re.findall(r"<td\b[^>]*>(.*?)</td>", row, re.S) for row in rows]
        data = [cells for cells in data if cells]
        for cells in data:
            with self.subTest(route=cells[0]):
                self.assertEqual(7, len(cells))
                for cell in cells[1:6]:
                    self.assertRegex(cell, r"^(Pass|Fail|Open|N/A)(?:\b|:)")
                self.assertRegex(
                    cells[6],
                    r"^(Open|Known control \(standard literature\)|"
                    r"Known control \(audit control; supplied-order comparisons checked\))$",
                )
        standard = "Known control (standard literature)"
        audit = "Known control (audit control; supplied-order comparisons checked)"
        # Snapshot the merged planning dispositions, not a proof or independent review.
        expected_verdicts = {
            "C1": ("Fail", "N/A", "Fail", "Pass", "N/A", standard),
            "Choice-based infinity": ("Fail", "N/A", "Fail", "Pass", "N/A", standard),
            "Well-order / well-founded boundary": ("Fail", "N/A", "Fail", "Pass", "N/A", standard),
            "Zanardi": ("Open", "Open", "Fail", "Pass", "Open", "Open"),
            "Generated sigma-algebra": ("Open", "Open", "Open", "Pass", "Open", "Open"),
            "Nested sigma-algebras": ("Fail", "N/A", "Fail", "Pass", "N/A", audit),
            "Generated subalgebra (intersection)": ("Open", "Open", "Open", "Pass", "Open", "Open"),
            "Generated subalgebra (numbered stages)": ("Fail", "N/A", "Fail", "Pass", "N/A", standard),
            "Temporal filtration": ("Fail", "Fail", "Fail", "Pass", "N/A", standard),
            "Poset filtration": ("Fail", "N/A", "Fail", "Pass", "N/A", standard),
            "Static von Neumann inclusion": ("Open", "Open", "Open", "Pass", "Open", "Open"),
            "Von Neumann filtration": ("Fail", "N/A", "Fail", "Pass", "N/A", standard),
        }
        by_route = {cells[0]: cells for cells in data}
        self.assertEqual(set(expected_verdicts), set(by_route))
        self.assertEqual(list(expected_verdicts), [cells[0] for cells in data])
        for route, expected in expected_verdicts.items():
            with self.subTest(route=route):
                cells = by_route[route]
                self.assertEqual(expected, tuple(cell.split()[0].rstrip(":") for cell in cells[1:6]) + (cells[6],))
        self.assertEqual(
            "Known control (audit control; supplied-order comparisons checked)",
            by_route["Nested sigma-algebras"][6],
        )
        self.assertIn("not an ascending inclusion chain", by_route["C1"][4])
        self.assertTrue(by_route["Zanardi"][3].startswith("Fail: finite-dimensional"))
        for route, verdict in (
            ("Generated subalgebra (intersection)", "Open:"),
            ("Generated subalgebra (numbered stages)", "Fail:"),
        ):
            for gate in (1, 3):
                self.assertTrue(by_route[route][gate].startswith(verdict))
                self.assertNotRegex(by_route[route][gate][len(verdict):], r"\b(?:Open|Fail|Pass|N/A)\b")
        inventory = [
            table for table in tables
            if re.findall(r"<th\b[^>]*>(.*?)</th>", table, re.S) == [
                "Route", "Primitive data", "Index/order supplied", "Choice supplied", "Accessible object",
                "Inclusion relation", "Non-stabilization status", "Exact locator", "Gate disposition", "Limitations",
            ]
        ]
        self.assertEqual(1, len(inventory))
        inventory_routes = re.findall(r"<tr\b[^>]*>\s*<td\b[^>]*>(.*?)</td>", inventory[0], re.S)
        self.assertEqual([
            "C1 bare-set self-embedding", "Arbitrary infinity via choice", "Already well-ordered carrier",
            "Zanardi observable factors", "Generated sigma-algebra", "Nested sigma-algebras (static)",
            "Generated subalgebra (intersection)", "Generated subalgebra (numbered stages)",
            "Classical time filtration", "Poset filtration", "Static von Neumann inclusion / context category",
            "Von Neumann filtration",
        ], inventory_routes)
        inventory_rows = re.findall(r"<tr\b[^>]*>(.*?)</tr>", inventory[0], re.S)
        inventory_cells = [re.findall(r"<td\b[^>]*>(.*?)</td>", row, re.S) for row in inventory_rows]
        inventory_data = {cells[0]: cells for cells in inventory_cells if cells}
        for route, disposition in {
            "Zanardi observable factors": "candidate static vocabulary only; G3 fails, G5 open",
            "Generated subalgebra (intersection)": "candidate static vocabulary; G1/G3/G5 open",
            "Generated subalgebra (numbered stages)": "control; G1/G3 fail",
        }.items():
            self.assertEqual(disposition, inventory_data[route][8])
        for anchor in (
            "foundational-reconciliation-and-c1-control", "non-circularity-gates",
            "candidate-bounded-targets-not-selected",
        ):
            with self.subTest(anchor=anchor):
                self.assertIn(f'id="{anchor}"', planning)
                self.assertIn(f'href="#{anchor}"', planning)
        self.assertIn("Lifecycle: Planned: literature and definition audit only.", planning)
        self.assertIn("Review: not independently reviewed.", planning)
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        self.assertIn("Review: not independently reviewed.", status)
        self.assertIn("Planned: literature and definition audit only", status)
        self.assertIn('href="#foundational-reconciliation-and-c1-control">Phase 0A foundational correction</a>', planning)
        changelog = (self.out / "changelog.html").read_text(encoding="utf-8")
        summaries = [
            item for item in re.findall(r"<li>(.*?)</li>", changelog, re.S)
            if item.startswith("RCDS-008 Phase 0A traceability follow-up (issue #226):")
        ]
        self.assertEqual(1, len(summaries))
        self.assertIn("Planned (lifecycle), not independently reviewed (review status)", summaries[0])

    def test_rcds008_phase0b_clock_audit(self) -> None:
        page = "docs/rcds-008-preliminary-definitions.html"
        planning = (self.out / page).read_text(encoding="utf-8")
        anchor = "phase-0b-clock-choice-monotonicity-and-reference-changes-issue-221"
        self.assertIn(f'id="{anchor}"', planning)
        phase = planning.split(f'id="{anchor}"', 1)[1].split(
            'id="phase-0c-horizon-controls-and-rcds-006-comparison-issue-222"', 1
        )[0]
        tables = re.findall(r"<table\b[^>]*>.*?</table>", phase, re.S)

        def rows_for(headers: list[str]) -> list[list[str]]:
            matches = [
                table for table in tables
                if re.findall(r"<th\b[^>]*>(.*?)</th>", table, re.S) == headers
            ]
            self.assertEqual(1, len(matches), headers)
            rows = re.findall(r"<tr\b[^>]*>(.*?)</tr>", matches[0], re.S)
            cells = [re.findall(r"<td\b[^>]*>(.*?)</td>", row, re.S) for row in rows]
            return [row for row in cells if row]

        register = rows_for([
            "ID and bibliographic identity", "Exact checked locators",
            "Source statement or scope", "Limits and unread dependencies",
        ])
        self.assertEqual(["B1", "B2", "B3", "B4", "B5"], [row[0].split(":")[0] for row in register])
        references = (self.out / "references.html").read_text(encoding="utf-8")
        for row, key in zip(register[:4], (
            "albrecht2008clockambiguity", "unruh1989time", "hoehn2021trinity", "giacomini2019quantumframes",
        ), strict=True):
            self.assertIn(f'href="../references.html#{key}"', row[0])
            self.assertEqual(1, references.count(f'id="{key}"'), key)
        self.assertIn("2605–2606", register[1][1])
        for fragment in (
            "https://arxiv.org/html/1912.00033v3", "III.2.1–III.2.2", "IV/IV.1",
            "VII.1", "VII.2.1–VII.2.2", "VII.4", "VIII.2",
            "HTML footnote 31 (indexed PDF footnote 30)",
        ):
            self.assertIn(fragment, register[2][1])
        self.assertIn("tensor-product structure (clock/rest identification)", register[0][2])
        self.assertIn("local product-basis changes within a fixed factorization", register[0][2])
        for fragment in ("pitp.phas.ubc.ca", "confs/7pines2014/talks/", "12b_Unruh PhysRevD.40.2598.pdf"):
            self.assertIn(fragment, register[1][1])
        quantifiers = (
            "for each listed state, some higher-bin transition amplitude is nonzero at some positive parameter time, "
            "while every lower-bin amplitude vanishes for all positive parameter times"
        )
        self.assertIn(quantifiers, register[1][2])
        self.assertIn("nor a derivation of t", register[3][3])
        self.assertIn("239628b64a2d5ae35facb73cef458ab1f5ba2a3d", register[4][0])
        self.assertIn("provisional mixed disposition", register[4][2])
        self.assertIn("issue #204 remains open", register[4][3])
        matrix = rows_for([
            "Route", "Base and choice", "Reading and codomain", "Orientation and monotonicity",
            "Distinguishability and recurrence", "Reference change and invariant content",
            "Order provenance and permitted use",
        ])
        self.assertEqual([
            "B1: Clock ambiguity", "B2: Spectral perfect-clock obstruction",
            "B3a: Covariant clocks", "B3b: Temporal frame changes",
            "B4: Spatial quantum reference frames", "B5: Finite RCDS-007 control",
        ], [row[0] for row in matrix])
        self.assertIn("not deterministic forward-only transitions", matrix[2][3])
        self.assertIn("Global equivalence not asserted", matrix[3][3])
        self.assertIn("preserve Schmidt coefficients", matrix[0][5])
        self.assertIn("not an RCDS admissible-history realization", matrix[0][6])
        self.assertIn(quantifiers, matrix[1][3])
        self.assertIn("periodic discrete-state overlaps are spectrum-dependent", matrix[2][4])
        self.assertIn("Heisenberg-picture state maps are reading-independent", matrix[3][5])
        self.assertIn("observable transformations", matrix[3][5])
        self.assertIn("both the state and corresponding observable are transformed", matrix[4][5])
        for fragment in (
            "proposed audit clarifications for synthesis (#223), not adopted definitions",
            "Phase 0B does not define a category",
            "investigation-specific endofunctor",
            "or its object and arrow rules",
            "POVM or effect-density choice",
            "clock-state phase function",
            "spectrum type and parameter domain",
            "reduction picture and conditional inner product",
            "chosen readings at which state or observable transformations are evaluated",
            "derived from an independently defined chain, or merely stipulated",
            "no new local checksummed copy or page-image verification is claimed",
            quantifiers,
        ):
            self.assertIn(fragment, phase)
        source = (Path(__file__).resolve().parents[2] / "docs/rcds-008-preliminary-definitions.md").read_text(encoding="utf-8")
        self.assertIn(r"Phase 0B does not define a category $\mathcal C$, an investigation-specific endofunctor $F_{\mathcal C}$", source)
        self.assertIn("no internal time reading map", matrix[4][2])
        self.assertIn("provisional status retained", matrix[5][6])
        self.assertIn("Lifecycle:</strong> Planned: literature and definition audit only.", phase)
        self.assertIn("Review:</strong> not independently reviewed.", phase)
        self.assertNotIn("[@", phase)
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        self.assertIn(f'href="{page}#{anchor}"', status)
        for linked_page in (page, "references.html", "research-status.html"):
            assert_internal_links_resolve(self, self.out, linked_page)

    def test_rcds009_phase0a_polarity_audit(self) -> None:
        page = "docs/rcds-009-preliminary-definitions.html"
        planning = (self.out / page).read_text(encoding="utf-8")
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        references = (self.out / "references.html").read_text(encoding="utf-8")
        anchor = "phase-0a-bounded-intrinsic-polarity-source-audit-issue-236"
        self.assertEqual(1, planning.count(f'id="{anchor}"'))
        self.assertIn(f'href="{page}#{anchor}"', status)
        status_rows = re.findall(
            r"<tr\b[^>]*>\s*<td\b[^>]*>RCDS-009</td>.*?</tr>", status, re.S
        )
        self.assertEqual(2, len(status_rows))
        for row in status_rows:
            self.assertIn("Planned (lifecycle); not independently reviewed (review status)", row)
            self.assertIn("book access unresolved", row)
        self.assertFalse((self.out / "docs/investigations/RCDS-009.html").exists())
        self.assertIn("Lifecycle: Planned, literature and definition audit only. Review: not independently reviewed.", planning)
        self.assertIn("No category, investigation-specific endofunctor or recursive fixed point", planning)
        homepage = (self.out / "index.html").read_text(encoding="utf-8")
        for link in ("rcds-008-preliminary-definitions.html", "rcds-009-preliminary-definitions.html"):
            self.assertIn(f'href="docs/{link}"', homepage)
        self.assertIn("planning-only and not independently reviewed; none has a selected target.", homepage)
        self.assertIn("A2 as author exposition (not primary proof authority or a substitute book check)", status)
        self.assertIn("A3 as the complementary orthoset research-article route", status)
        approval = "https://github.com/cdcavell/RCDS/issues/235#issuecomment-7923120964"
        for document in (planning, status):
            self.assertIn(f'href="{approval}"', document)
        changelog = (self.out / "changelog.html").read_text(encoding="utf-8")
        self.assertIn(f'href="{approval}"', changelog)
        self.assertIn("not an exception to the infrastructure freeze", status)
        index = (self.out / "docs/investigations/index.html").read_text(encoding="utf-8")
        self.assertIn('href="../rcds-009-preliminary-definitions.html"', index)
        self.assertIn("none has an authoritative investigation record or selected target", index)
        phase = planning.split(f'id="{anchor}"', 1)[1].split(
            'id="phase-0b-exact-planning-vocabulary-and-primitive-ledger-issue-237"', 1
        )[0]

        def rows_for(headers: list[str]) -> list[list[str]]:
            matches = [
                table for table in re.findall(r"<table\b[^>]*>.*?</table>", phase, re.S)
                if re.findall(r"<th\b[^>]*>(.*?)</th>", table, re.S) == headers
            ]
            self.assertEqual(1, len(matches), headers)
            rows = [
                re.findall(r"<td\b[^>]*>(.*?)</td>", row, re.S)
                for row in re.findall(r"<tr\b[^>]*>(.*?)</tr>", matches[0], re.S)
            ]
            return [row for row in rows if row]

        register = rows_for(["Source", "Checked locators and access", "Hypotheses, statements and limits"])
        self.assertEqual(3, len(register))
        for row, source_id, keys in zip(register, ("A1", "A2", "A3"), (
            ("ganterwille1999fca", "ganterwille2024fca"),
            ("ganter2019explaining",),
            ("vetterlein2022orthosets",),
        ), strict=True):
            self.assertEqual(3, len(row))
            self.assertTrue(row[0].startswith(source_id + ":"))
            for key in keys:
                self.assertIn(f'href="../references.html#{key}"', row[0])
                self.assertEqual(1, references.count(f'id="{key}"'))
        self.assertIn("book text not obtained", register[0][1])
        self.assertIn("not checked theorem locators", register[0][2])
        self.assertIn("Theorem 4 pp. 14–15 and Lemma 6 p. 16", register[1][1])
        for locator in ("Chapter 0 (order-theoretic foundations), pp. 1–15",
                        "Chapter 0 (order-theoretic foundations), pp. 1–21"):
            self.assertIn(locator, register[0][1])
        for locator in ("§2 Definitions 1–2 p. 2", "§3.1 Definition 3 pp. 6–7",
                        "Definitions 19–20, Lemma 10 and Theorem 11 pp. 29–30"):
            self.assertIn(locator, register[1][1])
        self.assertIn("article p. 4, §2 subsection on atom spaces", register[2][1])
        self.assertIn("article pages 5–6", register[2][1])
        self.assertIn("point-closedness and Proposition 2", register[2][1])
        _, entries = b.parse_bibtex(
            (Path(__file__).resolve().parents[2] / "literature/bibliography.bib").read_text(encoding="utf-8")
        )
        bib = {entry.key: entry.fields for entry in entries}
        a2 = bib["ganter2019explaining"]
        self.assertEqual("10.1007/978-3-030-31423-1_5", a2["doi"])
        self.assertEqual("Krötzsch, Markus and Stepanova, Daria", a2["editor"])
        self.assertEqual("https://iccl.inf.tu-dresden.de/w/images/4/49/IntroFCA-RW2019.pdf", a2["url"])
        self.assertIn("not published chapter pagination", a2["note"])
        a3 = bib["vetterlein2022orthosets"]
        self.assertEqual("36", a3["eid"])
        self.assertNotIn("pages", a3)
        for key, edition, doi in (
            ("ganterwille1999fca", "1", "10.1007/978-3-642-59830-2"),
            ("ganterwille2024fca", "2", "10.1007/978-3-031-63422-2"),
        ):
            entry = re.search(rf'<li id="{key}">.*?</li>', references, re.S).group()
            self.assertIn(f"Edition: {edition}", entry)
            self.assertIn("<em>Springer</em>", entry)
            self.assertIn(f'href="https://doi.org/{doi}"', entry)
        entry2 = re.search(r'<li id="ganter2019explaining">.*?</li>', references, re.S).group()
        entry3 = re.search(r'<li id="vetterlein2022orthosets">.*?</li>', references, re.S).group()
        self.assertIn('href="https://doi.org/10.1007/978-3-030-31423-1_5"', entry2)
        self.assertIn("Edited by Krötzsch, Markus and Stepanova, Daria", entry2)
        self.assertIn("Lecture Notes in Computer Science, 11810, 153–195", entry2)
        # The renderer prioritizes DOI links; the manuscript URL remains in the
        # bibliography and is linked directly in the checked source register.
        self.assertIn(f'href="{a2["url"]}"', register[1][1])
        self.assertIn("subfields of ℝ", entry3)
        self.assertIn("<em>Geometriae Dedicata</em>, 216(3), Article 36", entry3)
        self.assertIn('href="https://doi.org/10.1007/s10711-022-00696-5"', entry3)
        gates = rows_for(["Route", "G1", "G2", "G3", "G4", "G8"])
        expected = {
            "A1 book": ("Open", "Open", "Open", "Open", "Open"),
            "A2 static context and concepts": ("Open", "Open", "Open", "Pass", "Known"),
            "A2 double-closure iteration": ("Fail", "Open", "Fail", "Pass", "Known"),
            "A2 context exchange": ("Open", "Open", "Open", "Pass", "Known"),
            "A2 supplied-order representation": ("Fail", "Open", "Open", "Pass", "Known"),
            "A3 orthoset closed subsets": ("Open", "Open", "Open", "Pass", "Known"),
            "A3 orthocomplementation on a bounded lattice": ("Fail", "Open", "Fail", "Pass", "Known"),
            "Simple involution, complement, copy/relabeling": ("Fail", "Open", "Fail", "Pass", "Audit"),
            "Externally coupled structures": ("Open", "Open", "Open", "Pass", "Audit"),
        }
        self.assertEqual(list(expected), [row[0] for row in gates])
        for row in gates:
            self.assertEqual(6, len(row))
            self.assertEqual(expected[row[0]], tuple(re.match(r"\w+", c).group() for c in row[1:]))
        for flag in (
            "idempotence stabilizes", "lattice order supplied", "fixed point or a pair",
            "no locally retained", "Phase 0B may begin only after this disposition is merged",
            "Phase 0B has not begun", "access-limited closure", "separate authorization or a separate issue",
            "Carry A1 into the Phase 0B primitive ledger as unresolved",
            "carriers to overlap or even coincide", "atomistic when each element is a join of atoms",
            "Point-closedness means every singleton is orthoclosed", "proposed strong criterion for canonical selection",
            "Uniqueness is not an adopted universal requirement", "structurally invariant family of admissible chains",
            "declared conventions and symmetry group must themselves pass G1 provenance review",
            "not as primary proof authority or as a substitute Ganter–Wille check",
            "A3 is the complementary orthoset research-article route",
            "Proposition 1 and §4.1, p. 30",
            "every complete lattice is isomorphic to a closure system",
            "maintainer-approved minimal bibliography-rendering exception",
            "Merely exhibiting extent inclusion or subset inclusion does not satisfy the investigation aim",
            "not yet an accessible-region assignment tied to admissible internal vantages",
        ):
            self.assertIn(flag.lower(), phase.lower())
        assert_internal_links_resolve(self, self.out, page)
        assert_internal_links_resolve(self, self.out, "research-status.html")

    def test_rcds009_phase0b_vocabulary_and_primitive_ledger(self) -> None:
        page = "docs/rcds-009-preliminary-definitions.html"
        planning = (self.out / page).read_text(encoding="utf-8")
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        changelog = (self.out / "changelog.html").read_text(encoding="utf-8")
        references = (self.out / "references.html").read_text(encoding="utf-8")
        anchor = "phase-0b-exact-planning-vocabulary-and-primitive-ledger-issue-237"
        self.assertEqual(1, planning.count(f'id="{anchor}"'))
        self.assertIn(f'href="{page}#{anchor}"', status)
        phase = planning.split(f'id="{anchor}"', 1)[1].split(
            'id="phase-0c-order-and-chain-audit-issue-238"', 1
        )[0]
        self.assertIn("Lifecycle: Planned, literature and definition audit only. Review: not independently reviewed.", phase)
        self.assertIn("a541213fe4bfbe1533f447b27a3ff4d579cc1f0b", phase)
        self.assertIn('href="#source-register"', phase)
        self.assertFalse((self.out / "docs/investigations/RCDS-009.html").exists())
        for key in ("ganterwille1999fca", "ganterwille2024fca", "ganter2019explaining", "vetterlein2022orthosets"):
            self.assertIn(f'href="../references.html#{key}"', phase)
            self.assertEqual(1, references.count(f'id="{key}"'))
        status_rows = re.findall(r"<tr\b[^>]*>\s*<td\b[^>]*>RCDS-009</td>.*?</tr>", status, re.S)
        self.assertEqual(2, len(status_rows))
        for row in status_rows:
            self.assertIn("Planned (lifecycle); not independently reviewed (review status)", row)
        self.assertIn("RCDS-009 Phase 0B (issue #237)", changelog)
        self.assertIn("prohibits counting region/chain encoding as an internal derivation", changelog)

        def rows_for(headers: list[str]) -> list[list[str]]:
            tables = [
                table for table in re.findall(r"<table\b[^>]*>.*?</table>", phase, re.S)
                if re.findall(r"<th\b[^>]*>(.*?)</th>", table, re.S) == headers
            ]
            self.assertEqual(1, len(tables), headers)
            data = [
                re.findall(r"<td\b[^>]*>(.*?)</td>", row, re.S)
                for row in re.findall(r"<tr\b[^>]*>(.*?)</tr>", tables[0], re.S)
            ]
            result = [row for row in data if row]
            for row in result:
                self.assertEqual(len(headers), len(row))
            return result

        meanings = rows_for(["Term", "Planning meaning and limit", "Classification"])
        self.assertEqual([
            "Underlying structure and carrier", "Aspect and representation", "Relation and constraint",
            "Intrinsic versus external", "Complementary", "Dual", "Reciprocal or mutually constraining",
            "Opposing or polarity", "Exchange-symmetric", "Independent degrees of freedom",
            "Internal vantage", "Accessible region and assignment", "Comparison map",
        ], [row[0] for row in meanings])
        for row in meanings:
            self.assertTrue(row[2].startswith("L"), row[0])
        operations = rows_for(["Operation", "Type and stated laws", "Provenance and distinction"])
        self.assertEqual([
            "All-incidence / common-constraint derivations", "Existential neighborhoods",
            "Double derivation and formal concept", "Complement or other self-map",
            "Cross-carrier maps and exchange", "Relational polarity and orthoclosure",
            "Orthocomplementation and atom-space comparison",
        ], [row[0] for row in operations])
        self.assertIn("not an existential neighborhood", operations[0][2])
        self.assertIn("not A2 derivations", operations[1][2])
        self.assertIn("need not be identity", operations[5][1])

        ledger = rows_for(["Route", "Underlying data, carriers and cardinality",
                           "Aspects, relation, polarity and signs",
                           "Operations, maps, order and labels",
                           "Determined given data; exchange", "Unresolved provenance"])
        expected = {
            "A1 book": ("Open", "Open", "Open", "Open"),
            "A2 static context and concepts": ("Open", "Open", "Open", "Pass"),
            "A2 double-closure iteration": ("Fail", "Open", "Fail", "Pass"),
            "A2 context exchange": ("Open", "Open", "Open", "Pass"),
            "A2 supplied-order representation": ("Fail", "Open", "Open", "Pass"),
            "A3 orthoset closed subsets": ("Open", "Open", "Open", "Pass"),
            "A3 orthocomplementation on a bounded lattice": ("Fail", "Open", "Fail", "Pass"),
            "A3 atomistic-lattice representation": ("Fail", "Open", "Open", "Pass"),
            "A3 point-closed orthoset representation": ("Open", "Open", "Open", "Pass"),
            "Simple involution": ("Fail", "Open", "Fail", "Pass"),
            "Relative set complement": ("Fail", "Open", "Fail", "Pass"),
            "Copy/relabeling": ("Fail", "Open", "Fail", "Pass"),
            "Externally coupled structures": ("Open", "Open", "Open", "Pass"),
        }
        self.assertEqual(list(expected), [row[0] for row in ledger])
        for flag in ("unread", "Primary book access"):
            self.assertIn(flag, " ".join(ledger[0]))
        self.assertIn("Common derivations and double closures determined given incidence", ledger[1][3])
        self.assertIn("are declared conventions", ledger[1][3])
        self.assertIn("progression is stipulated and an iteration index is supplied", ledger[2][3])
        self.assertIn("determined by transposition of the given incidence", ledger[3][3])
        self.assertIn("determined by supplied lattice order", ledger[4][3])
        self.assertIn("determined given orthogonality", ledger[5][3])
        self.assertIn("subset inclusion is the declared comparison convention", ledger[5][3])
        self.assertIn("determined given the complete atomistic ortholattice hypotheses", ledger[7][3])
        self.assertIn("determined given the point-closed orthoset hypotheses", ledger[8][3])
        self.assertIn("No intrinsic", ledger[2][5])
        self.assertIn("already supplied order", ledger[4][2])
        self.assertIn("no signs, point involution or binary partition", ledger[5][2])
        self.assertIn("no fixed points in a nontrivial ortholattice", ledger[6][4])
        self.assertIn("Fixed points remain possible for a general involution without orthocomplement laws", ledger[6][4])
        self.assertIn("complement determined once carrier fixed", ledger[10][3])
        gates = rows_for(["Ledger route", "G1 base data", "G2 static definition",
                         "G3 structural determination", "G4 order/interpretation"])
        self.assertEqual(list(expected), [row[0] for row in gates])
        for row in gates:
            self.assertEqual(expected[row[0]], tuple(re.match(r"\w+", cell).group() for cell in row[1:]))
        self.assertIn("progression premise and iteration index supplied; closure determined given incidence", gates[2][1])
        self.assertIn("carrier, subset/family and iteration supplied for progression; complement determined given carrier", gates[10][1])
        self.assertIn("At the Phase 0A disposition, Phase 0B", status)
        for flag in (
            "candidate data, not yet an established presentation",
            "its preservation conditions are themselves subject to the antecedent-provenance and anti-encoding audit",
            "Retrieving a supplied relation by projection",
            "unique existence under stated properties", "Invariance alone is not determination",
            "Directional non-determination, even in both directions, is not independence",
            "An arbitrary label set and arbitrary subset-valued function can encode any desired region family",
            "without taking the region, region family, chain, ordering or an equivalent encoding as primitives",
            "varying a state is not automatically varying only a description of unchanged",
            "A bijection of vantage sets or region families alone does not establish equivalence of assignments",
            "State compatibility with the presentation identification maps",
            "ordered-pair typing", "Chain claims must separately establish enough distinct regions",
            "neither provides checked definitions or theorem locators here",
            "not a substitute for A1", "No new literature route", "No new independent review",
            "A vantage is a vantage of that same structure", "no concrete RCDS assignment is selected",
            "No static membership or admissibility rule may depend on earlier/later",
            "countable choice", "DC (dependent choices in a serial relation on a nonempty set", "full AC",
            "not a proof that all literature theorems or representations are valid in ZF alone",
            "representative choices", "not an ascending", "Phase 0C has not begun",
            "No category, investigation-specific endofunctor or recursive fixed point",
        ):
            self.assertIn(flag.lower(), phase.lower())
        source = (Path(__file__).resolve().parents[2] / "docs/rcds-009-preliminary-definitions.md").read_text(encoding="utf-8")
        supplement = source.split("## Phase 0B —", 1)[1].split("## Phase 0C —", 1)[0]
        for formula in (
            r"\widehat D=(X,Y,R,\ldots)", r"R\subseteq X\times Y", r"P:U\to U", r"P\circ P=\mathrm{id}_U",
            r"i_X:X\to U", r"p_X:U\to X", r"C\subseteq S\times T",
            r"C=\pi_S(C)\times\pi_T(C)", r"S_D", r"\sigma_D:S_D\to V_D", r"B=U\setminus A",
            r"\alpha:V_D\to V'_D", r"\beta:\mathcal P(W_D)\to\mathcal P(W'_D)",
            r"\beta(A_D(v))=A'_D(\alpha(v))", r"a\wedge c(a)=0", r"a\vee c(a)=1",
            r"A_D:V_D\to\mathcal P(W_D)", r"A_D[V_D]",
            r"f_R:\mathcal P(X)\to\mathcal P(Y)", r"g_R:\mathcal P(Y)\to\mathcal P(X)",
            r"\forall x\in B", r"\exists x\in B", r"q\circ q",
            r"R_n\subsetneq R_{n+1}",
        ):
            self.assertIn(formula, supplement)
        assert_internal_links_resolve(self, self.out, page)
        assert_internal_links_resolve(self, self.out, "research-status.html")


    def test_rcds009_phase0c_order_and_chain_audit(self) -> None:
        page = "docs/rcds-009-preliminary-definitions.html"
        planning = (self.out / page).read_text(encoding="utf-8")
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        changelog = (self.out / "changelog.html").read_text(encoding="utf-8")
        anchor = "phase-0c-order-and-chain-audit-issue-238"
        self.assertEqual(1, planning.count(f'id="{anchor}"'))
        phase = planning.split(f'id="{anchor}"', 1)[1].split(
            'id="phase-0d-symmetry-choices-and-readings-issue-239"', 1
        )[0]
        self.assertIn("a2f017c0f64d56c9b5310aae676f6f1aac6fbd83", phase)
        self.assertIn('href="#source-register"', phase)
        self.assertIn('href="#primitive-data-ledger"', phase)
        self.assertIn("Lifecycle: Planned, literature and definition audit only. Review: not independently reviewed.", phase)
        self.assertFalse((self.out / "docs/investigations/RCDS-009.html").exists())
        references = (self.out / "references.html").read_text(encoding="utf-8")
        for key in ("ganterwille1999fca", "ganterwille2024fca", "ganter2019explaining", "vetterlein2022orthosets"):
            self.assertIn(f'href="../references.html#{key}"', phase)
            self.assertEqual(1, references.count(f'id="{key}"'))
        rows = re.findall(r"<tr\b[^>]*>\s*<td\b[^>]*>RCDS-009</td>.*?</tr>", status, re.S)
        self.assertEqual(2, len(rows))
        for row in rows:
            self.assertIn("Planned (lifecycle); not independently reviewed (review status)", row)
        self.assertIn("At the Phase 0B disposition, Phase 0C", status)
        self.assertIn("At the Phase 0C disposition, Phase 0D", status)
        changes = re.findall(r"<li>\s*(?:<p>)?(RCDS-009 Phase 0C \(issue #238\):.*?)</li>", changelog, re.S)
        self.assertEqual(1, len(changes))
        change = changes[0]
        self.assertIn("Lifecycle: Planned; review: not independently reviewed.", change)
        self.assertIn("Phase 0D not begun", change)

        def rows_for(headers: list[str]) -> list[list[str]]:
            tables = [
                table for table in re.findall(r"<table\b[^>]*>.*?</table>", phase, re.S)
                if re.findall(r"<th\b[^>]*>(.*?)</th>", table, re.S) == headers
            ]
            self.assertEqual(1, len(tables), headers)
            result = [
                cells for row in re.findall(r"<tr\b[^>]*>(.*?)</tr>", tables[0], re.S)
                if (cells := re.findall(r"<td\b[^>]*>(.*?)</td>", row, re.S))
            ]
            for row in result:
                self.assertEqual(len(headers), len(row))
            return result

        expected = {
            "A1 book": ("Open", "Open", "Open", "Open", "Open"),
            "A2 static context and concepts": ("Open", "Open", "Open", "Pass", "Known"),
            "A2 double-closure iteration": ("Fail", "Open", "Fail", "Pass", "Known"),
            "A2 context exchange": ("Open", "Open", "Open", "Pass", "Known"),
            "A2 supplied-order representation": ("Fail", "Open", "Open", "Pass", "Known"),
            "A3 orthoset closed subsets": ("Open", "Open", "Open", "Pass", "Known"),
            "A3 orthocomplementation on a bounded lattice": ("Fail", "Open", "Fail", "Pass", "Known"),
            "A3 atomistic-lattice representation": ("Fail", "Open", "Open", "Pass", "Known"),
            "A3 point-closed orthoset representation": ("Open", "Open", "Open", "Pass", "Known"),
            "Simple involution": ("Fail", "Open", "Fail", "Pass", "Known"),
            "Relative set complement": ("Fail", "Open", "Fail", "Pass", "Known"),
            "Copy/relabeling": ("Fail", "Open", "Fail", "Pass", "Known"),
            "Externally coupled structures": ("Open", "Open", "Open", "Pass", "Known"),
        }
        comparison = rows_for(["Route", "Evidence and locator", "Static objects and order",
                               "Chain and provenance disposition"])
        matrix = rows_for(["Route", "G1 base data", "G2 static definition", "G3 structural determination",
                           "G4 order/interpretation", "G8 prior art"])
        for table in (comparison, matrix):
            self.assertEqual(list(expected), [row[0] for row in table])
        for row in matrix:
            self.assertEqual(expected[row[0]], tuple(re.match(r"\w+", c).group() for c in row[1:]))
        self.assertEqual(
            ["A2 static context and concepts", "A3 orthoset closed subsets",
             "A3 point-closed orthoset representation"],
            [row[0] for row in matrix if "future construction open" in row[5]],
        )
        for r, col, flag in (
            (0, 1, "no checked theorem locator"),
            (1, 3, "L: if"), (1, 3, "extents and concept pairs"),
            (1, 3, "intents and concept pairs"), (1, 3, "Infinitude alone does not establish an omega-chain"),
            (2, 3, "stabilizes after one closure application"),
            (3, 3, "descending intents"), (4, 3, "order is imported"),
            (5, 3, "finite carrier means finite subset family"), (6, 3, "at most two distinct outputs"),
            (7, 3, "supplied lattice order"), (8, 2, "distinct singletons are incomparable"),
            (8, 3, "L: atomisticity and point-closedness alone do not establish an infinite strict chain"),
            (9, 3, "recurrence, not a strict infinite chain"), (10, 3, "at most two distinct subsets"),
            (11, 3, "transported order is not derived"), (12, 1, "no separate source route checked"),
        ):
            self.assertIn(flag.lower(), comparison[r][col].lower())
        for flag in (
            "remains unread/unresolved in both editions", "not primary proof authority or a substitute book check",
            "No new source route, proof audit", "A region sequence is not necessarily a vantage sequence",
            "Invariance alone is not determination", "enumeration describes the order rather than constructing it",
            "Reading it backwards cannot produce an ascending omega-chain",
            "Incidence could already encode a numerical order", "not an experienced progression",
            "No finite example is a witness of an infinite chain", "No row establishes G2 or G3",
            "Positive criterion for a future bounded proposal (not satisfied here)",
            "The subfamily need not be the entire accessible-region family",
            "Omission elsewhere means only that the named control is known; no future construction using it has been assessed",
            "externally selected or externally numbered path", "transported primitive order presented as derived",
            "Negative criterion", "Unresolved criterion", "no suitable target is a legitimate bounded disposition",
            "Phase 0D has not begun", "No common category, investigation-specific endofunctor or recursive fixed point",
        ):
            self.assertIn(flag.lower(), phase.lower())
        source = (Path(__file__).resolve().parents[2] / "docs/rcds-009-preliminary-definitions.md").read_text(encoding="utf-8")
        supplement = source.split("## Phase 0C —", 1)[1].split("## Phase 0D —", 1)[0]
        for formula in (r"K\subseteq A_D[V_D]", r"R_n\subsetneq R_{n+1}", r"R_n\in A_D[V_D]",
                        r"A_D(v_n)=R_n", r"R_0\supsetneq R_1", r"$m+1$",
                        r"2^{\lvert G\rvert}", r"2^{\lvert M\rvert}"):
            self.assertIn(formula, supplement)
        assert_internal_links_resolve(self, self.out, page)
        assert_internal_links_resolve(self, self.out, "research-status.html")


    def test_rcds009_phase0d_symmetry_choices_and_readings(self) -> None:
        page = "docs/rcds-009-preliminary-definitions.html"
        planning = (self.out / page).read_text(encoding="utf-8")
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        references = (self.out / "references.html").read_text(encoding="utf-8")
        changelog = (self.out / "changelog.html").read_text(encoding="utf-8")
        anchor = "phase-0d-symmetry-choices-and-readings-issue-239"
        self.assertEqual(1, planning.count(f'id="{anchor}"'))
        phase = planning.split(f'id="{anchor}"', 1)[1].split(
            'id="phase-0e-synthesis-and-bounded-decision-packet-issue-240"', 1
        )[0]
        self.assertIn("Lifecycle: Planned, literature and definition audit only. Review: not independently reviewed.", phase)
        for pin in ("824e0cfa95808313569be5db1c3841f1e13d9812", "9c3e46715f3a6906ffb93bf2146f57b862ff7c74"):
            self.assertIn(pin, phase)
        for target in ("#source-register", "#primitive-data-ledger", "#thirteen-route-order-comparison",
                       "https://github.com/cdcavell/RCDS/blob/9c3e46715f3a6906ffb93bf2146f57b862ff7c74/docs/investigations/RCDS-007.md#o3-a2-and-the-status-of-order",
                       "https://github.com/cdcavell/RCDS/blob/9c3e46715f3a6906ffb93bf2146f57b862ff7c74/docs/investigations/RCDS-007.md#o4-readings-resolution-and-recurrence",
                       "https://github.com/cdcavell/RCDS/blob/9c3e46715f3a6906ffb93bf2146f57b862ff7c74/docs/investigations/RCDS-007.md#o5-negative-controls-and-draft-outcome"):
            self.assertIn(f'href="{target}"', phase)
        for key in ("ganterwille1999fca", "ganterwille2024fca", "ganter2019explaining", "vetterlein2022orthosets"):
            self.assertIn(f'href="../references.html#{key}"', phase)
            self.assertEqual(1, references.count(f'id="{key}"'))
        self.assertFalse((self.out / "docs/investigations/RCDS-009.html").exists())
        rows = re.findall(r"<tr\b[^>]*>\s*<td\b[^>]*>RCDS-009</td>.*?</tr>", status, re.S)
        self.assertEqual(2, len(rows))
        for row in rows:
            self.assertIn("Planned (lifecycle); not independently reviewed (review status)", row)
        self.assertIn("At the Phase 0C disposition, Phase 0D", status)
        self.assertIn("At the Phase 0D disposition, Phase 0E", status)
        changes = re.findall(r"<li>\s*(?:<p>)?(RCDS-009 Phase 0D \(issue #239\):.*?)</li>", changelog, re.S)
        self.assertEqual(1, len(changes))
        for flag in ("Lifecycle: Planned; review: not independently reviewed.", "Phase 0E not begun",
                     "A1 Ganter–Wille book access remains unresolved"):
            self.assertIn(flag, changes[0])

        def rows_for(headers: list[str]) -> list[list[str]]:
            tables = [
                table for table in re.findall(r"<table\b[^>]*>.*?</table>", phase, re.S)
                if re.findall(r"<th\b[^>]*>(.*?)</th>", table, re.S) == headers
            ]
            self.assertEqual(1, len(tables), headers)
            result = [
                cells for row in re.findall(r"<tr\b[^>]*>(.*?)</tr>", tables[0], re.S)
                if (cells := re.findall(r"<td\b[^>]*>(.*?)</td>", row, re.S))
            ]
            for row in result:
                self.assertEqual(len(headers), len(row))
            return result

        comparison = rows_for(["Comparison case", "Required declared relation or map", "Planning reading"])
        self.assertEqual(["Same order", "Isomorphic orders", "Opposite orders", "Common invariant suborder",
                          "Conflict", "No comparable domain"], [row[0] for row in comparison])
        self.assertIn("compatible order isomorphisms on the subdomain (bijective, preserving and reflecting strict order)",
                      comparison[3][1])
        choices = rows_for(["Choice data", "Required provenance or comparison"])
        self.assertEqual(["Underlying data and admissible changes", "Aspect/decomposition and factorization",
                          "Relation and polarity", "Signs, labels and orientation", "Admissible vantages and region membership",
                          "Chain and representatives", "State and effects if used", "Reading and parameter"],
                         [row[0] for row in choices])
        expected = {
            "A1 book": ("Open", "Open", "Open", "Open", "Open"),
            "A2 static context and concepts": ("Open", "Open", "Pass", "Open", "Open"),
            "A2 double-closure iteration": ("Fail", "Fail", "Pass", "N/A", "N/A"),
            "A2 context exchange": ("Open", "Open", "Pass", "Open", "N/A"),
            "A2 supplied-order representation": ("Fail", "Open", "Pass", "Open", "N/A"),
            "A3 orthoset closed subsets": ("Open", "Open", "Pass", "Open", "Open"),
            "A3 orthocomplementation on a bounded lattice": ("Fail", "Fail", "Pass", "Open", "N/A"),
            "A3 atomistic-lattice representation": ("Fail", "Open", "Pass", "Open", "N/A"),
            "A3 point-closed orthoset representation": ("Open", "Open", "Pass", "Open", "Open"),
            "Simple involution": ("Fail", "Fail", "Pass", "Open", "N/A"),
            "Relative set complement": ("Fail", "Fail", "Pass", "Open", "N/A"),
            "Copy/relabeling": ("Fail", "Fail", "Pass", "Open", "N/A"),
            "Externally coupled structures": ("Open", "Open", "Pass", "Open", "N/A"),
        }
        routes = rows_for(["Route", "Action and comparison domain", "Order and orientation limit",
                           "Provenance disposition"])
        matrix = rows_for(["Route", "G1 base data", "G3 structural selection", "G4 order/interpretation",
                           "G5 choice comparison", "G6 reading"])
        for table in (routes, matrix):
            self.assertEqual(list(expected), [row[0] for row in table])
        for row in matrix:
            self.assertEqual(expected[row[0]], tuple(re.match(r"(?:N/A|\w+)", cell).group() for cell in row[1:]))
        for r, col, flag in (
            (0, 1, "unread"), (1, 1, "role bijections preserving and reflecting incidence"),
            (2, 2, "Idempotence stabilizes"), (3, 2, "not necessarily same-structure symmetry"),
            (4, 2, "transported by representation"), (5, 1, "a bijection preserving and reflecting orthogonality"),
            (6, 2, "No generic action on points or vantages"),
            (9, 2, "no point order implied"), (10, 2, "not necessarily a map of the accessible family"),
            (11, 2, "sign reversal by new labels is supplied"), (12, 2, "Changing coupling may change the structure"),
        ):
            self.assertIn(flag.lower(), routes[r][col].lower())
        for flag in (
            "remains unread/unresolved in both editions", "No new source route, book access attempt",
            "not automatically a same-structure automorphism", "None induces the others without a stated construction",
            "direct-image action on subsets preserves inclusion", "Invariance of a relation or unordered chain family",
            "incompatible with invariance of that very orientation under the same action",
            "supplies extra data unless that choice is independently determined", "No two admissible RCDS-009 vantages",
            "not automatically a pair of induced orders", "A weaker inclusion condition must be labeled as such",
            "whether it is injective and whether it is surjective onto its declared comparison codomain",
            "reflects proper inclusion (the converse implication)", "with reflection in the reversed direction separately assessed",
            "possible collapse of distinct regions to equal images", "Compatibility alone establishes none of these order properties",
            "Inclusion on regions is preserved by this identification", "distinctions inside an equivalence class are lost",
            "descends only if it respects this equivalence", "No actual clock, reading map, parameter",
            "Injectivity alone does not give strict preservation", "Local strict monotonicity on a chosen interval",
            "carried by another subsystem", "not attributable to clock selection alone",
            "generic nonorthogonality of the projectors", "G5 is Open for any proposed comparison of accessible-region assignments",
            "G6 is Fail only for the excluded claim", "not an independently verified result or disposition",
            "No route receives a G5 or G6 pass", "No common category, investigation-specific endofunctor or recursive fixed point",
            "Phase 0E has not begun", "no-fit disposition remains available",
        ):
            self.assertIn(flag.lower(), phase.lower())
        source = (Path(__file__).resolve().parents[2] / "docs/rcds-009-preliminary-definitions.md").read_text(encoding="utf-8")
        supplement = source.split("## Phase 0D —", 1)[1].split("## Phase 0E —", 1)[0]
        for formula in (r"P_U:U\to U", r"P_V:V_D\to V_D", r"P_W:\mathcal P(W_D)\to\mathcal P(W_D)",
                        r"P_W(A_D(v))=A_D(P_V(v))", r"h_*O=O", r"h_*O=O^{\mathrm{op}}",
                        r"O_{h\cdot a}=h_*O_a", r"\beta(A_a(v))=A_b(\alpha(v))",
                        r"R\subsetneq S\Rightarrow\beta(R)\subsetneq\beta(S)",
                        r"R\subsetneq S\Rightarrow\beta(S)\subsetneq\beta(R)",
                        r"V_D/\sim_A", r"r:K\to Q", r"R\subsetneq S\Rightarrow r(R)\prec_Q r(S)",
                        r"P_{\tau+2\pi/\omega}=P_\tau"):
            self.assertIn(formula, supplement)
        assert_internal_links_resolve(self, self.out, page)
        assert_internal_links_resolve(self, self.out, "research-status.html")


    def test_rcds009_phase0e_synthesis_and_decision_packet(self) -> None:
        page = "docs/rcds-009-preliminary-definitions.html"
        planning = (self.out / page).read_text(encoding="utf-8")
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        references = (self.out / "references.html").read_text(encoding="utf-8")
        changelog = (self.out / "changelog.html").read_text(encoding="utf-8")
        anchor = "phase-0e-synthesis-and-bounded-decision-packet-issue-240"
        self.assertEqual(1, planning.count(f'id="{anchor}"'))
        phase = planning.split(f'id="{anchor}"', 1)[1].split(
            'id="maintainer-decision-c0-no-suitable-bounded-target-issue-241"', 1
        )[0]
        self.assertIn("Lifecycle: Planned, literature and definition audit only. Review: not independently reviewed.", phase)
        for pin, suffix in (
            ("a541213fe4bfbe1533f447b27a3ff4d579cc1f0b", "phase-0a-bounded-intrinsic-polarity-source-audit-issue-236"),
            ("a2f017c0f64d56c9b5310aae676f6f1aac6fbd83", "phase-0b-exact-planning-vocabulary-and-primitive-ledger-issue-237"),
            ("824e0cfa95808313569be5db1c3841f1e13d9812", "phase-0c-order-and-chain-audit-issue-238"),
            ("295633cdda6450e2c33860291a189eaa529b8ecf", "phase-0d-symmetry-choices-and-readings-issue-239"),
        ):
            self.assertIn(f'href="https://github.com/cdcavell/RCDS/blob/{pin}/docs/rcds-009-preliminary-definitions.md#{suffix}"', phase)
        pin = "9c3e46715f3a6906ffb93bf2146f57b862ff7c74"
        for suffix in ("o3-a2-and-the-status-of-order", "o4-readings-resolution-and-recurrence",
                       "o5-negative-controls-and-draft-outcome"):
            self.assertIn(f'href="https://github.com/cdcavell/RCDS/blob/{pin}/docs/investigations/RCDS-007.md#{suffix}"', phase)
        self.assertIn(f'href="https://github.com/cdcavell/RCDS/blob/{pin}/docs/rcds-008-preliminary-definitions.md#maintainer-decision-c0-no-suitable-target-issue-224"', phase)
        for key in ("ganterwille1999fca", "ganterwille2024fca", "ganter2019explaining", "vetterlein2022orthosets"):
            self.assertIn(f'href="../references.html#{key}"', phase)
            self.assertEqual(1, references.count(f'id="{key}"'))
        self.assertFalse((self.out / "docs/investigations/RCDS-009.html").exists())
        rows = re.findall(r"<tr\b[^>]*>\s*<td\b[^>]*>RCDS-009</td>.*?</tr>", status, re.S)
        self.assertEqual(2, len(rows))
        for row in rows:
            self.assertIn("Planned (lifecycle); not independently reviewed (review status)", row)
            self.assertIn("Phase 0 complete (C0: no suitable bounded target), book access unresolved", row)
            self.assertIn(f'href="{page}#maintainer-decision-c0-no-suitable-bounded-target-issue-241"', row)
        self.assertIn("At the Phase 0D disposition, Phase 0E", status)
        self.assertIn("Phase 0 decision pending; #241 requires this merged bounded packet", status)
        change = re.findall(r"<li>\s*(?:<p>)?(RCDS-009 Phase 0E \(issue #240\):.*?)</li>", changelog, re.S)
        self.assertEqual(1, len(change))
        for flag in ("Lifecycle: Planned; review: not independently reviewed.", "Phase 0 decision pending",
                     "Ganter–Wille book access unresolved", "not yet approved"):
            self.assertIn(flag, change[0])

        def rows_for(headers: list[str]) -> list[list[str]]:
            tables = [
                table for table in re.findall(r"<table\b[^>]*>.*?</table>", phase, re.S)
                if re.findall(r"<th\b[^>]*>(.*?)</th>", table, re.S) == headers
            ]
            self.assertEqual(1, len(tables), headers)
            result = [
                cells for row in re.findall(r"<tr\b[^>]*>(.*?)</tr>", tables[0], re.S)
                if (cells := re.findall(r"<td\b[^>]*>(.*?)</td>", row, re.S))
            ]
            for row in result:
                self.assertEqual(len(headers), len(row))
            return result

        prep = rows_for(["Phase and issue", "Merged preparation record (commit pin)", "Scope retained"])
        self.assertEqual(4, len(prep))
        sources = rows_for(["Source and version", "Retained checked locators and provenance", "Access, uncertainty or limitation"])
        self.assertEqual(3, len(sources))
        self.assertIn("unread in both editions", sources[0][2])
        self.assertIn("chapter ranges are not checked theorem locators", sources[0][2])
        self.assertIn("not primary proof authority", sources[1][2])
        self.assertIn("Lemma 6 p. 16", sources[1][1])
        self.assertIn("article p. 4", sources[2][1])
        self.assertIn("Proposition 2 p. 6", sources[2][1])
        ledger = rows_for(["Element", "Supplied versus determined and remaining requirement"])
        self.assertEqual(["Whole and presentation", "Aspects and polarity", "Relations and operations",
                          "Supplied direction and recurrence", "Static domains and accessibility", "Order and selection",
                          "Choice and representatives", "Symmetry and comparisons", "Optional reading",
                          "Boundary and interpretation"], [row[0] for row in ledger])
        gates = ["G1", "G2", "G3", "G4", "G5", "G6", "G7", "G8"]
        expected = {
            "A1 book": ("Open", "Open", "Open", "Open", "Open", "Open", "Open", "Open"),
            "A2 static context and concepts": ("Open", "Open", "Open", "Pass", "Open", "Open", "N/A", "Open"),
            "A2 double-closure iteration": ("Fail", "Open", "Fail", "Pass", "N/A", "N/A", "N/A", "N/A"),
            "A2 context exchange": ("Open", "Open", "Open", "Pass", "Open", "N/A", "N/A", "N/A"),
            "A2 supplied-order representation": ("Fail", "Open", "Open", "Pass", "Open", "N/A", "N/A", "N/A"),
            "A3 orthoset closed subsets": ("Open", "Open", "Open", "Pass", "Open", "Open", "N/A", "Open"),
            "A3 orthocomplementation on a bounded lattice": ("Fail", "Open", "Fail", "Pass", "Open", "N/A", "N/A", "N/A"),
            "A3 atomistic-lattice representation": ("Fail", "Open", "Open", "Pass", "Open", "N/A", "N/A", "N/A"),
            "A3 point-closed orthoset representation": ("Open", "Open", "Open", "Pass", "Open", "Open", "N/A", "Open"),
            "Simple involution": ("Fail", "Open", "Fail", "Pass", "Open", "N/A", "N/A", "N/A"),
            "Relative set complement": ("Fail", "Open", "Fail", "Pass", "Open", "N/A", "N/A", "N/A"),
            "Copy/relabeling": ("Fail", "Open", "Fail", "Pass", "Open", "N/A", "N/A", "N/A"),
            "Externally coupled structures": ("Open", "Open", "Open", "Pass", "Open", "N/A", "N/A", "N/A"),
        }
        matrix = rows_for(["Route", *gates, "Disposition and additional polarity checks"])
        self.assertEqual(list(expected), [row[0] for row in matrix])
        for row in matrix:
            self.assertEqual(expected[row[0]], tuple(row[1:9]))
        for r, flag in (
            (0, "both editions unread"), (2, "idempotence stabilizes"),
            (3, "not necessarily same D symmetry"), (4, "no-fit for derivation of supplied lattice order"),
            (6, "no fixed points in nontrivial ortholattice"), (9, "fixed points or pairs"),
            (12, "no separate source route checked"),
        ):
            self.assertIn(flag.lower(), matrix[r][9].lower())
        controls = rows_for(["Contextual control", *gates, "Scope"])
        self.assertEqual(["RCDS-007 provisional finite reading comparison", "RCDS-008 C0 administrative comparison"],
                         [row[0] for row in controls])
        self.assertEqual(("Fail", "N/A", "Fail", "Pass", "Open", "Fail", "N/A", "N/A"), tuple(controls[0][1:9]))
        self.assertEqual(("N/A",) * 8, tuple(controls[1][1:9]))
        self.assertIn("conditional on provisional O4/O5", controls[0][9])
        decisions = rows_for(["Decision option (#241)", "Basis in the bounded packet"])
        self.assertEqual(["1. C0 — no suitable bounded target", "2. Revise/defer", "3. Retire",
                          "4. One later proposed target"], [row[0] for row in decisions])
        self.assertIn("Recommended; retain Planned", decisions[0][1])
        self.assertIn("No eligible concrete proposal identified", decisions[3][1])
        for flag in (
            "not the decision itself", "pin the actual merged #240 packet", "exact dated synthesis packet",
            "No new source search, source check", "not a comprehensive prior-art review",
            "p. 2890 source-wording tension", "neither a refutation of the identity",
            "RCDS-008 is not reopened or retired", "not a mechanism, target or result",
            "No common category", "Strict order preservation on a chain implies injectivity there",
            "The investigation-level G8 is Open", "no horizon/boundary is asserted",
            "G8 N/A denotes that no novelty claim is advanced for the route in its present control role",
            "or establish novelty for any future construction using that route",
            "admissible reversing symmetry", "conflates comparable regions",
            "no suitable bounded reproduction target was identified among the thirteen audited routes under the declared criteria and source-access limitations",
            "It does not establish that intrinsic duality or emergent relational order is mathematically impossible.",
            "Not yet approved.", "No two admissible vantages or selection rule has been justified",
            "no concrete later target is offered", "does not establish an impossibility theorem",
            "Criteria for reconsideration (not assigned proof obligations)",
            "separate independent human literature and methodology review is warranted",
            "not the creation of an external gate", "Phase 0 decision pending; no C0 decision recorded for RCDS-009 yet",
            "No source expansion, independent-review packet, external-review issue, actual outreach or release action authorized",
        ):
            self.assertIn(flag.lower(), phase.lower())
        source = (Path(__file__).resolve().parents[2] / "docs/rcds-009-preliminary-definitions.md").read_text(encoding="utf-8")
        supplement = source.split("## Phase 0E —", 1)[1].split("## Maintainer decision:", 1)[0]
        for formula in (r"\widehat D=(X,Y,R,\ldots)", r"K\subseteq A_D[V_D]", r"R_n\subsetneq R_{n+1}",
                        r"A_D(v_n)=R_n", r"\beta(A_a(v))=A_b(\alpha(v))"):
            self.assertIn(formula, supplement)
        assert_internal_links_resolve(self, self.out, page)
        assert_internal_links_resolve(self, self.out, "research-status.html")

    def test_rcds009_maintainer_c0_decision(self) -> None:
        page = "docs/rcds-009-preliminary-definitions.html"
        planning = (self.out / page).read_text(encoding="utf-8")
        anchor = "maintainer-decision-c0-no-suitable-bounded-target-issue-241"
        self.assertEqual(1, planning.count(f'id="{anchor}"'))
        self.assertIn(f'href="#{anchor}"', planning)
        decision = planning.split(f'id="{anchor}"', 1)[1]
        for flag in (
            "Decision date:</strong> 2026-12-21.",
            "Lifecycle:</strong> Planned.",
            "Review:</strong> not independently reviewed.",
            "Phase 0:</strong> complete (bounded, access-limited literature and definition audit only).",
            "Christopher D. Cavell expressly approved option 1",
            "C0, no suitable bounded target",
            "no suitable bounded reproduction target was identified among the thirteen audited routes under the declared criteria and source-access limitations",
            "does not establish that intrinsic duality or emergent relational order is mathematically impossible",
            "Ganter–Wille book access remains unresolved in both editions",
            "not primary proof authority or a substitute book check",
            "No non-cyclic order has been justified as an eligible RCDS-009 target",
            "G1–G8 dispositions of all thirteen routes and two separate contextual controls remain unchanged",
            "all eight gates are not applicable to C0 itself",
            "No target is selected and no activation is authorized",
            "No further Phase 0 search is authorized",
            "RCDS-009 is not retired",
            "at least two admissible internal vantages",
            "representative-choice provenance",
            "reopened for reconciliation",
            "remains subject to separate maintainer approval",
            "not independent expert review or mathematical validation",
        ):
            self.assertIn(flag, decision)
        self.assertIn('href="https://github.com/cdcavell/RCDS/issues/241#issuecomment-7925491772"', decision)
        self.assertIn('href="https://github.com/cdcavell/RCDS/blob/941395a21b0c347463a1d53d60fd4460f1f5958e/docs/rcds-009-preliminary-definitions.md#phase-0e-synthesis-and-bounded-decision-packet-issue-240"', decision)
        for issue in (235, 236, 237, 238, 239, 240, 241, 207):
            self.assertIn(f'href="https://github.com/cdcavell/RCDS/issues/{issue}"', decision)
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        rows = re.findall(r"<tr\b[^>]*>\s*<td\b[^>]*>RCDS-009</td>.*?</tr>", status, re.S)
        self.assertEqual(2, len(rows))
        for row in rows:
            self.assertIn("Planned (lifecycle); not independently reviewed (review status)", row)
            self.assertIn("Phase 0 complete (C0: no suitable bounded target), book access unresolved", row)
            self.assertIn(f'href="{page}#{anchor}"', row)
            self.assertNotIn("decision pending", row)
        self.assertIn("no target selected or activation authorized", rows[0])
        self.assertIn("Planning proposal; no authoritative record", rows[1])
        self.assertFalse((self.out / "docs/investigations/RCDS-009.html").exists())
        changelog = (self.out / "changelog.html").read_text(encoding="utf-8")
        entries = re.findall(r"<li>\s*(?:<p>)?(RCDS-009 Phase 0 maintainer decision \(issue #241\):.*?)</li>", changelog, re.S)
        self.assertEqual(1, len(entries))
        self.assertIn("approved option 1 (C0: no suitable bounded target within the thirteen audited routes)", entries[0])
        self.assertIn("Planned (lifecycle), not independently reviewed (review status)", entries[0])
        for linked_page in (page, "research-status.html", "changelog.html"):
            assert_internal_links_resolve(self, self.out, linked_page)

    def test_rcds008_phase0c_horizon_audit(self) -> None:
        page = "docs/rcds-008-preliminary-definitions.html"
        planning = (self.out / page).read_text(encoding="utf-8")
        anchor = "phase-0c-horizon-controls-and-rcds-006-comparison-issue-222"
        self.assertEqual(1, planning.count(f'id="{anchor}"'))
        phase = planning.split(f'id="{anchor}"', 1)[1].split(
            'id="phase-0-synthesis-planning-definitions-and-decision-packet-issue-223"', 1
        )[0]
        tables = re.findall(r"<table\b[^>]*>.*?</table>", phase, re.S)

        def rows_for(headers: list[str]) -> list[list[str]]:
            matches = [
                table for table in tables
                if re.findall(r"<th\b[^>]*>(.*?)</th>", table, re.S) == headers
            ]
            self.assertEqual(1, len(matches), headers)
            cells = [
                re.findall(r"<td\b[^>]*>(.*?)</td>", row, re.S)
                for row in re.findall(r"<tr\b[^>]*>(.*?)</tr>", matches[0], re.S)
            ]
            data = [row for row in cells if row]
            for row in data:
                self.assertEqual(len(headers), len(row))
            return data

        register = rows_for([
            "ID and source identity", "Checked locators", "Source scope and qualifications",
            "Unread dependencies / audit limit",
        ])
        self.assertEqual(["H1", "H2", "H3", "H4"], [row[0].split(":")[0] for row in register])
        # Printed p. 2338 ends section IV; Eq. (19) and its caveat are on p. 2339.
        self.assertIn(
            "§V p. 2339, Eq. (19) and statistical-fluctuation qualification (both on p. 2339)",
            register[0][1],
        )
        self.assertNotIn("§V pp. 2338–2339, Eq. (19) on p. 2338", register[0][1])
        copies = rows_for(["ID", "Retrieved copy / edition fingerprint", "SHA-256 of retrieved PDF"])
        self.assertEqual(["H1", "H2", "H3"], [row[0] for row in copies])
        references = (self.out / "references.html").read_text(encoding="utf-8")
        # Bibliographic audit notes are retained in BibTeX, not rendered by the site builder.
        bib = Path(__file__).resolve().parents[2] / "literature/bibliography.bib"
        _, entries = b.parse_bibtex(bib.read_text(encoding="utf-8"))
        bibliography = {entry.key: entry.fields for entry in entries}
        expected = [
            ("bekenstein1973entropy", "https://doi.org/10.1103/PhysRevD.7.2333",
             "7a75c6d4d9a5e6b23d35d6f6c0cb67117a2d1eab4c8892cdb0dfaf08a921b758"),
            ("gibbons1977cosmological", "https://doi.org/10.1103/PhysRevD.15.2738",
             "ada9fce7764baa21214955bef170f02419ca55fdaa061cfeb7c0aac72b34202c"),
            ("rideout2000sequential", "https://arxiv.org/abs/gr-qc/9904062v3",
             "6fca540e9b035f25e58b10217115c26cb9d0bb7211cf95618e61e8c6aad2322b"),
        ]
        for row, copy, (key, url, digest) in zip(register[:3], copies, expected, strict=True):
            with self.subTest(source=key):
                self.assertIn(f'href="../references.html#{key}"', row[0])
                self.assertEqual(1, references.count(f'id="{key}"'))
                self.assertEqual([url], re.findall(r'href="(https?://[^"]+)"', "".join(row)))
                self.assertIn(digest, copy[2])
                entry = re.search(rf'<li id="{key}">.*?</li>', references, re.S)
                self.assertIsNotNone(entry)
                self.assertIn(digest, bibliography[key]["note"])
                self.assertIn("Checked passages:", bibliography[key]["note"])
                if key == "bekenstein1973entropy":
                    self.assertIn(
                        "section V p. 2339, Eq. (19) and statistical-fluctuation qualification on that page",
                        bibliography[key]["note"],
                    )
                self.assertIn(f'href="{bibliography[key]["url"]}"', entry.group())
        for host in ("physicsgg.me", "teachmint.storage.googleapis.com", "electronicsandbooks.com"):
            self.assertNotRegex(phase, rf'href="https?://[^"]*{re.escape(host)}')
            self.assertNotRegex(references, rf'href="https?://[^"]*{re.escape(host)}')
        self.assertIn("PDF pp. 137–150", copies[1][1])
        self.assertIn("239628b64a2d5ae35facb73cef458ab1f5ba2a3d", register[3][0])
        self.assertIn("independent mathematical and source-mapping review remains open under #89", register[3][3])
        matrix = rows_for([
            "Name", "Ambient theory", "Primitive data", "Mathematical carrier", "Boundary definition",
            "Order/causality supplied", "Observer/vantage role", "Thermodynamic content",
            "Exact locator", "Permitted RCDS-008 use", "Prohibited inference",
        ])
        self.assertEqual([
            "RCDS-008 accessible region", "Bare-set relative complement (not a boundary)",
            "RCDS-006 observation equivalence/common kernel", "Black-hole event horizon",
            "Cosmological event horizon", "Causal-set sequential growth",
            "Causal boundary (excluded)", "Thermodynamic horizon (excluded)",
        ], [row[0] for row in matrix])
        self.assertIn("None adopted", matrix[0][4])
        self.assertIn("not a topological or causal boundary", matrix[1][4])
        self.assertIn("No boundary operator", matrix[2][4])
        self.assertIn("causal past of future null infinity", matrix[3][4])
        self.assertIn("chronological past of the observer world line", matrix[4][4])
        self.assertIn("Intrinsic order primitive", matrix[5][5])
        self.assertIn("Excluded terminology", matrix[6][4])
        self.assertIn("Excluded as an RCDS-008 boundary type", matrix[7][4])
        for fragment in (
            "Lifecycle:</strong> Planned: literature and definition audit only.",
            "Review:</strong> not independently reviewed.",
            "statistical-fluctuation caveat", "not an identification with measured black-hole temperature",
            "infinite future proper length", "strong energy condition", "supplied proper time",
            "No RCDS-006 result is imported", "no record is changed",
            "not an adopted definition or modification of the original gate",
            "No third-party passages or copies are redistributed", "HTTP 401", "HTTP 503",
        ):
            self.assertIn(fragment, phase)
        self.assertNotIn("[@", phase)
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        self.assertIn(f'href="{page}#{anchor}"', status)
        self.assertIn("Planned: literature and definition audit only", status)
        self.assertIn("Review: not independently reviewed.", status)
        changelog = (self.out / "changelog.html").read_text(encoding="utf-8")
        summaries = [
            item for item in re.findall(r"<li>(.*?)</li>", changelog, re.S)
            if item.startswith("RCDS-008 Phase 0C (issue #222):")
        ]
        self.assertEqual(1, len(summaries))
        self.assertIn("Planned (lifecycle), not independently reviewed (review status)", summaries[0])
        for linked_page in (page, "references.html", "research-status.html"):
            assert_internal_links_resolve(self, self.out, linked_page)

    def test_rcds008_phase0_synthesis_decision_packet(self) -> None:
        page = "docs/rcds-008-preliminary-definitions.html"
        planning = (self.out / page).read_text(encoding="utf-8")
        anchor = "phase-0-synthesis-planning-definitions-and-decision-packet-issue-223"
        self.assertEqual(1, planning.count(f'id="{anchor}"'))
        phase = planning.split(f'id="{anchor}"', 1)[1].split(
            'id="maintainer-decision-c0-no-suitable-target-issue-224"', 1
        )[0]
        tables = re.findall(r"<table\b[^>]*>.*?</table>", phase, re.S)

        def rows_for(headers: list[str]) -> list[list[str]]:
            matches = [
                table for table in tables
                if re.findall(r"<th\b[^>]*>(.*?)</th>", table, re.S) == headers
            ]
            self.assertEqual(1, len(matches), headers)
            rows = [
                re.findall(r"<td\b[^>]*>(.*?)</td>", row, re.S)
                for row in re.findall(r"<tr\b[^>]*>(.*?)</tr>", matches[0], re.S)
            ]
            data = [row for row in rows if row]
            for row in data:
                self.assertEqual(len(headers), len(row))
                self.assertTrue(all(cell.strip() for cell in row))
            return data

        vocabulary = rows_for([
            "Planning term", "Exact intended meaning", "Provenance and outstanding definition",
        ])
        self.assertEqual([
            "Whole structure", "Internal vantage", "Accessible region", "Accessible-region boundary",
            "Induced inclusion order", "Non-closing / non-stabilizing chain", "Internal reading",
        ], [row[0] for row in vocabulary])
        meanings = {row[0]: row[1] for row in vocabulary}
        chain = meanings["Non-closing / non-stabilizing chain"]
        for fragment in (
            "subfamily of A[V] of order type omega under proper inclusion",
            r"R_n\in A[V]", r"R_n\subsetneq R_{n+1}", r"n\in\omega",
            "a unique increasing enumeration, without representative choices",
            "Lifting it to admissible vantages", r"v_n\in V", "R_n=A(v_n)",
            "is additional data", r"A^{-1}(\{R_n\})",
            "Countable choice suffices for this lift (S3, Definition 8.12, p. 114); it is not assumed in ZF.",
            "No extra choice principle is needed if the construction supplies the lift",
            "each region in the chain has a unique preimage in V",
            r"R_0\supsetneq R_1\supsetneq\cdots",
            "is descending under inclusion and ascending only after replacing inclusion by reverse inclusion",
        ):
            self.assertIn(fragment, chain)
        self.assertNotIn(r"A(v_n)\subsetneq A(v_{n+1})", chain)
        reading = meanings["Internal reading"]
        self.assertIn("declare the order on the reading codomain", reading)
        self.assertIn("outcome space for an outcome-level assertion", reading)
        self.assertIn("ordered outcomes alone do not order probability distributions", reading)
        ledger = rows_for([
            "Route ID and comparison", "Carrier, operations, relations and symmetries",
            "Index, direction, choice and provenance", "State, dynamics, clock and boundary data",
        ])
        matrix = rows_for([
            "Route ID and comparison", "G1", "G2", "G3", "G4", "G5", "G6", "G7", "G8",
            "Evidence and qualification",
        ])
        # Verdicts are audit dispositions, not discharged proof obligations.
        labels = dict(P="passes", F="fails", U="unresolved", C="conditional", N="not applicable")
        expected = {
            "A1 C1": "FNFPNNNN",
            "A2 Choice-based infinity": "FNFPNNNN",
            "A3 Well-order / well-founded boundary": "FNFPNNNN",
            "A4 Zanardi": "UUFPUNNU",
            "A5 Generated sigma-algebra": "UUUPUNNU",
            "A6 Nested sigma-algebras": "FNFPNNNN",
            "A7 Generated subalgebra (intersection)": "UUUPUNNU",
            "A8 Generated subalgebra (numbered stages)": "FNFPNNNN",
            "A9 Temporal filtration": "FFFPNNNN",
            "A10 Poset filtration": "FNFPNNNN",
            "A11 Static von Neumann inclusion": "UUUPUNNU",
            "A12 Von Neumann filtration": "FNFPNNNN",
            "B1 Clock ambiguity": "FNFPNNNN",
            "B2 Spectral obstruction": "FNFPNFNN",
            "B3a Covariant clocks": "FNFPNCNN",
            "B3b Temporal frame changes": "FNFPCCNN",
            "B4 Spatial reference frames": "FNFPNNNN",
            "B5 RCDS-007 finite control": "FNFPNFNN",
            "H0 Accessible-region vocabulary": "UUUUUNUU",
            "Hc Relative complement": "NNNPNNNN",
            "H4 RCDS-006 observation": "UUFPUNNN",
            "H1 Black-hole event horizon": "FNFPNNNN",
            "H2 Cosmological event horizon": "FNFPNNNN",
            "H3 Causal-set sequential growth": "FFFPNNNN",
            "Hx Causal boundary (excluded)": "NNNNNNNN",
            "Ht Thermodynamic horizon (excluded)": "NNNNNNNN",
        }
        self.assertEqual(list(expected), [row[0] for row in ledger])
        by_route = {row[0]: row for row in ledger}
        b3a = by_route["B3a Covariant clocks"][3]
        self.assertIn("Supplied normalized clock state for evaluating POVM effects", b3a)
        self.assertIn("Hamiltonian-generated unitary flow representing the parameter group", b3a)
        self.assertIn("up to phase for periodic clocks", b3a)
        self.assertIn("Initial empty causet (root)", by_route["H3 Causal-set sequential growth"][2])
        self.assertIn("G5 requires provenance of observer, factorization, basis, state, POVM/effect density", phase)
        self.assertIn("G6 requires a typed reading and codomain (with declared order", phase)
        self.assertEqual(list(expected), [row[0] for row in matrix])
        for row in matrix:
            with self.subTest(route=row[0]):
                self.assertEqual([labels[x] for x in expected[row[0]]], row[1:9])
        decision = rows_for([
            "Disposition", "Domain and checked sources", "Base and exact target / failure criterion",
            "Eight-gate disposition and prior art", "Expected outcomes, exclusions and boundedness",
        ])
        self.assertEqual([
            "C1 — control only, not selected", "C2 — unresolved, no concrete form offered",
            "C0 — no suitable target, not selected",
        ], [row[0] for row in decision])
        self.assertIn("No internal vantage assignment", decision[0][2])
        self.assertIn("No complete order-free base", decision[1][2])
        self.assertIn(
            "structurally determined ascending subfamily of A[V] of order type omega under proper inclusion",
            decision[1][4],
        )
        self.assertIn("separately declared representative-choice provenance; no implicit countable choice", decision[1][4])
        stopping = phase.split('id="synthesis-stopping-point-and-attribution"', 1)[1]
        self.assertIn(
            "criterion for an ascending subfamily of A[V] of order type omega under proper inclusion",
            stopping,
        )
        self.assertIn("Any needed lift to a vantage sequence is separate data", stopping)
        self.assertIn("it does not follow in general from the region chain in ZF", stopping)
        self.assertIn("not a theorem", decision[2][4])
        for fragment in (
            "Lifecycle:</strong> Planned: literature and definition audit only.",
            "Review:</strong> not independently reviewed.",
            "Selection</strong>", "Construction</strong>", "Realization</strong>",
            "no concrete selectable form is offered", "No candidate is selected.",
            "No novelty claim.", "not an assertion that the maintainer has approved completion",
            "No status-row change", "No new checksum or page-image check here",
            "8ecbe54a4f88091d5c298d4ec24156bb354a64c4",
            "HTML §VIII.2 fn. 31, indexed PDF fn. 30",
            "printed p. 2339 Eq. (19)", "no new source search",
            "No category, investigation-specific endofunctor",
        ):
            self.assertIn(fragment, phase)
        self.assertNotIn("[@", phase)
        for key in ("viro2015sets", "hrbacekjech1999settheory", "moschovakis2006notes", "jech2006settheory"):
            self.assertIn(f'href="../references.html#{key}"', phase)
        for prior in (
            "checked-source-register", "clock-and-reference-source-register",
            "horizon-and-causal-growth-source-register",
        ):
            self.assertIn(f'href="#{prior}"', phase)
        self.assertIn('href="https://github.com/cdcavell/RCDS/issues/224"', phase)
        assert_internal_links_resolve(self, self.out, page)
        self.assertFalse((self.out / "docs/investigations/RCDS-008.html").exists())
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        self.assertIn("Planned: literature and definition audit only", status)
        self.assertIn("Review: not independently reviewed.", status)
        changelog = (self.out / "changelog.html").read_text(encoding="utf-8")
        entries = [
            item for item in re.findall(r"<li>(.*?)</li>", changelog, re.S)
            if item.startswith("RCDS-008 Phase 0 synthesis (issue #223):")
        ]
        self.assertEqual(1, len(entries))
        self.assertIn("Planned (lifecycle), not independently reviewed (review status)", entries[0])
        self.assertIn("without selecting a target", entries[0])
        self.assertIn("distinguished the region chain from a vantage-representative lift", entries[0])

    def test_rcds008_maintainer_c0_decision(self) -> None:
        page = "docs/rcds-008-preliminary-definitions.html"
        planning = (self.out / page).read_text(encoding="utf-8")
        anchor = "maintainer-decision-c0-no-suitable-target-issue-224"
        self.assertEqual(1, planning.count(f'id="{anchor}"'))
        self.assertIn(f'href="#{anchor}"', planning)
        decision = planning.split(f'id="{anchor}"', 1)[1]
        for fragment in (
            "Decision date:</strong> 2026-12-21.",
            "Lifecycle:</strong> Planned.",
            "Review:</strong> not independently reviewed.",
            "Phase 0:</strong> complete (bounded literature and definition audit only).",
            "Christopher D. Cavell expressly approved option 3",
            "C0, no suitable target",
            "ded9833721f45b9a01ebaa5439f1d4d020d39f3d",
            "None of the 26 audited routes",
            "C2 remains unresolved, with no concrete form offered",
            "The G1–G8 dispositions of every audited route remain unchanged",
            "All eight gates are not applicable to C0 itself",
            "not a mathematical impossibility theorem",
            "No target is selected and no activation is authorized.",
            "No authoritative investigation record, proof obligation, computation, finding, preprint revision or laboratory specimen is created.",
            "No further Phase 0 search is authorized.",
            "RCDS-008 is not retired.",
            "a separate maintainer decision would precede activation",
            "not independent expert review",
        ):
            self.assertIn(fragment, decision)
        for issue in (220, 221, 222, 223, 224, 226):
            self.assertIn(f'href="https://github.com/cdcavell/RCDS/issues/{issue}"', decision)
        for target in (
            "phase-0-synthesis-planning-definitions-and-decision-packet-issue-223",
            "checked-source-register", "clock-and-reference-source-register",
            "horizon-and-causal-growth-source-register", "eight-gate-synthesis-matrix",
        ):
            self.assertIn(f'href="#{target}"', decision)
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        rows = re.findall(r"<tr\b[^>]*>\s*<td\b[^>]*>RCDS-008</td>.*?</tr>", status, re.S)
        self.assertEqual(2, len(rows))
        for row in rows:
            self.assertIn("Planned (lifecycle); not independently reviewed (review status)", row)
            self.assertIn("Phase 0 complete (C0: no suitable target)", row)
            self.assertIn(f'href="{page}#{anchor}"', row)
        self.assertIn("no target selected or activation authorized", rows[0])
        self.assertIn("Planning proposal; no authoritative record", rows[1])
        self.assertIn("No further search is authorized", status)
        self.assertFalse((self.out / "docs/investigations/RCDS-008.html").exists())
        changelog = (self.out / "changelog.html").read_text(encoding="utf-8")
        entries = [
            item for item in re.findall(r"<li>(.*?)</li>", changelog, re.S)
            if item.startswith("RCDS-008 Phase 0 maintainer decision (issue #224):")
        ]
        self.assertEqual(1, len(entries))
        self.assertIn("approved option 3 (C0: no suitable target within the bounded audit)", entries[0])
        self.assertIn("Planned (lifecycle), not independently reviewed (review status)", entries[0])
        for linked_page in (page, "research-status.html", "changelog.html"):
            assert_internal_links_resolve(self, self.out, linked_page)

    def test_investigation_record_links_resolve(self) -> None:
        # A preprint section insertion can renumber anchors used by authoritative records.
        for number in range(1, 8):
            page = f"docs/investigations/RCDS-{number:03d}.html"
            with self.subTest(page=page):
                assert_internal_links_resolve(self, self.out, page)

    def test_rcds004_reconciliation_section_and_single_pin(self) -> None:
        # Issue #188: one RCDS-004 section, and every RCDS-004 evidence link pinned to one record commit.
        self.assertIn('id="9-causal-orders-and-spacetime-rcds-004"', self.html)
        self.assertIn('id="94-bounded-bridge-to-rcds-005"', self.html)
        self.assertIn("up to order isomorphism", self.html)
        self.assertIn("establishing none of E1–E5 or L1", self.html)
        pinned = "https://github.com/cdcavell/RCDS/blob/1c06ffc6763705364cea84e10997af5bde6dffd8/docs/investigations/RCDS-004.md"
        self.assertIn(pinned, self.html)
        rcds005 = "https://github.com/cdcavell/RCDS/blob/ef93c00543e9bc2dd3e1af4b7b4aa2652904180b/docs/investigations/RCDS-005.md#definitions-and-assumptions"
        self.assertIn(rcds005, self.html)
        record = (self.out / "docs/investigations/RCDS-004.html").read_text(encoding="utf-8")
        self.assertIn('href="../paper/preprint.html#9-causal-orders-and-spacetime-rcds-004"', record)

    def test_rcds007_reconciliation_and_issue204_review_route(self) -> None:
        # Revision 20 synthesizes the completed bounded draft while preserving the issue #204 review gate.
        self.assertIn("Page–Wootters conditional expectation", self.html)
        self.assertIn('id="10-relational-time-rcds-007"', self.html)
        self.assertIn("provisional draft outcome is <strong>mixed</strong>", self.html)
        self.assertIn("no temporal order is derived", self.html)
        self.assertIn("007-O5 controls and draft outcome", self.html)
        pinned = "https://github.com/cdcavell/RCDS/blob/25001ea6cae0ffb123343714fa2560dd93c57305/docs/investigations/RCDS-007.md"
        self.assertIn(pinned, self.html)
        record = (self.out / "docs/investigations/RCDS-007.html").read_text(encoding="utf-8")
        self.assertIn("draft outcome <em>mixed</em>", record)
        self.assertIn("open for independent human review", record)
        self.assertIn("issue #204", record)
        self.assertIn('href="../paper/preprint.html#10-relational-time-rcds-007"', record)
        self.assertIn('id="o2-exact-reproduction-of-eqs-25-29"', record)
        self.assertIn('href="#o2-exact-reproduction-of-eqs-25-29"', record)
        for obligation in (1, 2, 4, 5):
            self.assertRegex(
                record,
                rf"(?s)<tr>\s*<td>O{obligation}</td>(?:(?!</tr>).)*<td>Supported in draft.*?</td>(?:(?!</tr>).)*</tr>",
            )
        self.assertRegex(
            record,
            r"(?s)<tr>\s*<td>O3</td>(?:(?!</tr>).)*<td>Resolved in draft.*?</td>(?:(?!</tr>).)*</tr>",
        )
        self.assertIn("not independently reviewed", record.lower())
        self.assertNotIn("proved", record.lower())


class HomepageTests(unittest.TestCase):
    """Checks on the real repository's landing page and provenance guide (issue #147)."""

    @classmethod
    def setUpClass(cls) -> None:
        cls.out = Path(tempfile.mkdtemp()).resolve() / "_site"
        cls.addClassCleanup(shutil.rmtree, cls.out.parent)
        b.build(Path(__file__).resolve().parents[2], cls.out)
        cls.html = (cls.out / "index.html").read_text(encoding="utf-8")

    def test_primary_navigation_consistent_across_all_public_pages(self) -> None:
        from urllib.parse import urljoin, urlsplit

        expected = (
            ("Start here", "#start-here"),
            ("Review", "docs/independent-review.html"),
            ("Investigations", "#investigations"),
            ("Preprint", "docs/paper/preprint.html"),
            ("Laboratory", "#laboratory"),
            ("About", "#about"),
            ("Method", "#method"),
            ("Resources", "#resources"),
            ("GitHub", b.REPO_URL),
        )
        # Exercise an arbitrary project subpath, not just the live hostname.
        root = "https://example.test/project/"
        repo = Path(__file__).resolve().parents[2]
        pages = ["index.html", b.REFERENCES_PAGE] + [page.output for page in b.discover_pages(repo)]
        for page in pages:
            with self.subTest(page=page):
                rendered = (self.out / page).read_text(encoding="utf-8")
                headers = re.findall(r'<header class="site-header">.*?</header>', rendered, re.S)
                self.assertEqual(len(headers), 1)
                header = headers[0]
                brand = re.findall(r'<a class="brand" href="([^"]+)" aria-label="RCDS home">RCDS</a>', header)
                self.assertEqual(len(brand), 1)
                url = root if page == "index.html" else root + page
                self.assertEqual(urljoin(url, brand[0]), root)
                nav = re.findall(r'<nav aria-label="Primary">\s*<ul class="nav">(.*?)</ul>\s*</nav>', header, re.S)
                self.assertEqual(len(nav), 1)
                links = re.findall(r'<li><a href="([^"]+)">([^<]+)</a></li>', nav[0])
                self.assertEqual([(label, urljoin(url, href)) for href, label in links],
                                 [(label, urljoin(root, href)) for label, href in expected])
                for href, _ in links:
                    target_url = urlsplit(urljoin(url, href))
                    if target_url.netloc != "example.test":
                        continue
                    self.assertTrue(target_url.path.startswith("/project/"))
                    target = self.out / target_url.path.removeprefix("/project/")
                    if target.is_dir():
                        target = target / "index.html"
                    self.assertTrue(target.is_file(), href)
                    if target_url.fragment:
                        self.assertIn(f'id="{target_url.fragment}"', target.read_text(encoding="utf-8"), href)

    def test_live_laboratory_links_open_in_a_new_tab(self) -> None:
        live = b.LABORATORY_URL
        hero = self.html[:self.html.index('id="start-here"')]
        lab = self.html[self.html.index('id="laboratory"'):self.html.index('id="method"')]
        preprint = (self.out / "docs/paper/preprint.html").read_text(encoding="utf-8")
        self.assertIn(f'href="{live}"', hero)
        self.assertIn(f'href="{live}"', preprint)
        for number in range(1, 8):
            self.assertIn(f'href="{live}/Rcds00{number}"', lab)
        # The RCDS-013 planning explorer is not on the public site.
        self.assertNotIn(f"{live}/Rcds013", self.html + preprint)
        for path in self.out.rglob("*.html"):
            text = path.read_text(encoding="utf-8")
            for tag in re.findall(rf'<a [^>]*href="{re.escape(live)}[^>]*>', text):
                with self.subTest(page=path.name, tag=tag):
                    self.assertIn('target="_blank"', tag)
                    self.assertIn('rel="noopener"', tag)
        for text in (self.html, preprint):
            self.assertNotIn("no public calculator", text)
            self.assertNotIn("not publicly deployed", text)

    def test_primary_navigation_retains_resource_destinations(self) -> None:
        resources = self.html[self.html.index('id="resources"'):]
        for href in ("research-status.html", "references.html", "docs/research-methodology.html",
                     "docs/investigations/", "docs/paper/", "docs/independent-review.html",
                     "docs/paper/preprint.html"):
            self.assertIn(f'href="{href}"', resources)
        lab = self.html[self.html.index('id="laboratory"'):self.html.index('id="method"')]
        self.assertIn('href="docs/software-laboratory.html#interactive-laboratory-issue-93"', lab)
        self.assertIn("RCDS-007 &mdash; Relational-clock explorer", lab)
        self.assertIn('href="docs/investigations/RCDS-007.html"', lab)
        self.assertIn('href="https://github.com/cdcavell/RCDS/issues/204"', lab)
        self.assertIn("The supplied clock parameter and order are not derived", lab)

    def test_status_qualification_and_review_route_near_the_top(self) -> None:
        start = self.html.index('id="start-here"')
        for text in ("no independently validated findings", "the required independent human mathematical review remains outstanding",
                     'href="docs/alpha-5-review-packet.html"'):
            self.assertLess(self.html.index(text), start, text)

    def test_seven_parallel_construction_summaries(self) -> None:
        start = self.html.index('id="start-here"')
        end = self.html.index("</section>", start)
        section = self.html[start:end]
        readme = (Path(__file__).resolve().parents[2] / "README.md").read_text(encoding="utf-8")
        readme_section = readme[readme.index("## Start here"):readme.index("### Review route")]
        self.assertIn("do not share one functor", section)
        for record, review in (("RCDS-001", 122), ("RCDS-002", 141), ("RCDS-003", 104), ("RCDS-004", 187), ("RCDS-005", 21), ("RCDS-006", 89), ("RCDS-007", 204)):
            self.assertIn(f'href="docs/investigations/{record}.html"', section)
            self.assertIn(f'href="https://github.com/cdcavell/RCDS/issues/{review}"', section)
            self.assertIn(f"docs/investigations/{record}.md", readme_section)
            self.assertIn(f"https://github.com/cdcavell/RCDS/issues/{review}", readme_section)
        # RCDS-005 was accepted by the maintainer without independent review on 2026-12-30 (#23); review stays open (#21).
        self.assertEqual(section.count("<dt>Provisional draft outcome</dt>"), 6)
        self.assertEqual(readme_section.count("**Provisional draft outcome.**"), 6)
        self.assertIn("<dt>Outcome (accepted by the maintainer, not independently reviewed)</dt>", section)
        self.assertIn("**Outcome (accepted by the maintainer, not independently reviewed).**", readme_section)

    def test_fifteen_minute_review_routes(self) -> None:
        """Issue #146: four pinned routes near the top of the homepage and README, checked against the packet."""
        repo = Path(__file__).resolve().parents[2]
        packet = (repo / "docs" / "alpha-5-review-packet.md").read_text(encoding="utf-8")
        readme = (repo / "README.md").read_text(encoding="utf-8")
        pinned = "https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/"
        routes = (("RCDS-001", "q4-exactly-one-guarded-solution", 122), ("RCDS-003", "p2-the-empty-algebra-is-initial", 104),
                  ("RCDS-005", "p2-norm-preservation", 21), ("RCDS-006", "p2-finite-reduction-preserving-the-common-kernel", 89))
        prerequisites = (("RCDS-001", "q1-the-final-chain-of-the-stream-functor"),
                         ("RCDS-001", "q2-chain-maps-and-causal-stream-functions"),
                         ("RCDS-001", "q3-the-initial-value-from-a-fixed-letter"),
                         ("RCDS-003", "p1-the-product-functor-is-an-endofunctor"),
                         ("RCDS-005", "p1-square-summability"),
                         ("RCDS-006", "p1-product-linearity-and-joint-injectivity"))
        start = self.html.index('id="review-in-15-minutes"')
        self.assertLess(start, self.html.index('id="start-here"'))
        section = self.html[start:self.html.index("</section>", start)]
        readme_start = readme.index("## Review one obligation in 15 minutes")
        self.assertLess(readme_start, readme.index("## Start here"))
        readme_section = readme[readme_start:readme.index("## Start here")]
        for page, text in (("index.html", section), ("README.md", readme_section)):
            for record, anchor, issue in routes:
                with self.subTest(page=page, record=record):
                    obligation = f"{pinned}{record}.md#{anchor}"
                    review = f"https://github.com/cdcavell/RCDS/issues/{issue}"
                    self.assertIn(obligation, packet)
                    self.assertIn(review, packet)
                    self.assertIn(obligation, text)
                    self.assertIn(review, text)
            for phrase in ("orientation estimate", "partial coverage", "How to submit a review", "AI assistance"):
                self.assertIn(phrase, text, (page, phrase))
            for record, anchor in prerequisites:
                prerequisite = f"{pinned}{record}.md#{anchor}"
                self.assertIn(prerequisite, packet)
                self.assertIn(prerequisite, text)
        self.assertIn('href="docs/alpha-5-review-packet.html#how-to-submit-a-review"', section)
        self.assertIn("(docs/alpha-5-review-packet.md#how-to-submit-a-review)", readme_section)
        rcds007_o2 = "https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/investigations/RCDS-007.md#o2-exact-reproduction-of-eqs-25-29"
        for page, text in (("index.html", section), ("README.md", readme_section)):
            with self.subTest(page=page, record="RCDS-007"):
                self.assertIn(rcds007_o2, text)
                self.assertIn("https://github.com/cdcavell/RCDS/issues/204", text)

    def test_internal_links_and_anchors_resolve(self) -> None:
        for page in ("index.html", "docs/software-laboratory.html"):
            with self.subTest(page=page):
                assert_internal_links_resolve(self, self.out, page)


class ArchivedFiniteExamplesTests(unittest.TestCase):
    """Checks on the published archived finite examples page (issue #149)."""

    @classmethod
    def setUpClass(cls) -> None:
        cls.out = Path(tempfile.mkdtemp()).resolve() / "_site"
        cls.addClassCleanup(shutil.rmtree, cls.out.parent)
        b.build(Path(__file__).resolve().parents[2], cls.out)
        cls.html = (cls.out / "docs" / "archived-finite-examples.html").read_text(encoding="utf-8")

    def test_disclaimer_comes_before_the_first_example(self) -> None:
        first = self.html.index("RCDS interactive laboratory, ")
        for text in ("Archived examples, not a calculator.", "not a proof", 'href="alpha-5-review-packet.html"'):
            self.assertLess(self.html.index(text), first, text)

    def test_snapshot_and_two_examples_per_investigation(self) -> None:
        self.assertIn("22d081370aa14358bfd7f8542fbb06445638f960", self.html)
        self.assertIn("10.0.404", self.html)
        for investigation in ("Rcds001", "Rcds003", "Rcds005", "Rcds006"):
            with self.subTest(investigation=investigation):
                self.assertEqual(self.html.count(f"Request: /Laboratory/{investigation}/"), 2)

    def test_linked_from_homepage_and_laboratory_guide(self) -> None:
        self.assertIn('href="docs/archived-finite-examples.html"', (self.out / "index.html").read_text(encoding="utf-8"))
        guide = (self.out / "docs" / "software-laboratory.html").read_text(encoding="utf-8")
        self.assertIn('href="archived-finite-examples.html"', guide)

    def test_internal_links_and_anchors_resolve(self) -> None:
        assert_internal_links_resolve(self, self.out, "docs/archived-finite-examples.html")


class ConstructionDiagramTests(unittest.TestCase):
    """Checks on the construction diagrams in the alpha-5 review packet (issue #148)."""

    PAGE = "docs/alpha-5-review-packet.html"
    PINNED = "https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/"
    DIAGRAMS = (
        ("rcds-001-guarded-feedback.svg", "diagram-rcds-001-guarded-feedback-loop", "RCDS-001", 122),
        ("rcds-003-product-functor.svg", "diagram-rcds-003-arrow-action-and-morphism-conditions", "RCDS-003", 104),
        ("rcds-005-even-odd-splitting.svg", "diagram-rcds-005-splitting-and-interleaving", "RCDS-005", 21),
        ("rcds-006-joint-observation.svg", "diagram-rcds-006-common-kernel-and-finite-reduction", "RCDS-006", 89),
    )

    @classmethod
    def setUpClass(cls) -> None:
        cls.repo = Path(__file__).resolve().parents[2]
        cls.out = Path(tempfile.mkdtemp()).resolve() / "_site"
        cls.addClassCleanup(shutil.rmtree, cls.out.parent)
        b.build(cls.repo, cls.out)
        cls.html = (cls.out / cls.PAGE).read_text(encoding="utf-8")

    def test_assets_are_local_accessible_svg(self) -> None:
        import xml.etree.ElementTree as ElementTree

        ns = "{http://www.w3.org/2000/svg}"
        for name, _anchor, record, issue in self.DIAGRAMS:
            with self.subTest(name=name):
                source = (self.repo / "site" / "assets" / "diagrams" / name).read_text(encoding="utf-8")
                self.assertEqual(source, (self.out / "assets" / "diagrams" / name).read_text(encoding="utf-8"))
                root = ElementTree.fromstring(source)
                self.assertEqual(root.tag, f"{ns}svg")
                self.assertEqual(root.get("role"), "img")
                labelled = {e.get("id"): "".join(e.itertext()).strip() for e in root.iter() if e.get("id")}
                for ref in root.get("aria-labelledby", "").split():
                    self.assertTrue(labelled.get(ref), ref)
                self.assertTrue(root.find(f"{ns}title").text.startswith(record))
                self.assertIn(f"issue {issue}", root.find(f"{ns}desc").text)
                self.assertIn("@media (prefers-color-scheme: dark)", source)
                # Self-contained: no scripts, embedded documents or external references.
                for tag in ("script", "image", "foreignObject", "a", "use"):
                    self.assertIsNone(root.find(f".//{ns}{tag}"), tag)
                self.assertNotRegex(source, r"https?://(?!www\.w3\.org/2000/svg)")
                self.assertNotIn("@import", source)
                self.assertNotIn("commut", source.lower())

    def test_packet_shows_each_diagram_with_caption_and_text_equivalent(self) -> None:
        import re

        for name, anchor, record, issue in self.DIAGRAMS:
            with self.subTest(name=name):
                start = self.html.index(f'id="{anchor}"')
                end = self.html.index("<h", start + 1)
                section = self.html[start:end]
                image = re.search(r'<img alt="([^"]+)" src="([^"]+)"', section)
                self.assertIsNotNone(image)
                self.assertEqual(image.group(2), f"../assets/diagrams/{name}")
                self.assertGreater(len(image.group(1)), 40)
                self.assertIn(f'href="../assets/diagrams/{name}"', section)
                self.assertIn("<strong>Caption.</strong>", section)
                self.assertIn("<strong>Text equivalent.</strong>", section)
                self.assertIn(f'href="{self.PINNED}{record}.md#definitions-and-assumptions"', section)
                self.assertIn(f'href="https://github.com/cdcavell/RCDS/issues/{issue}"', section)
                self.assertIn("Provisional", section)
                if record == "RCDS-006":
                    source = (self.repo / "site" / "assets" / "diagrams" / name).read_text(encoding="utf-8")
                    self.assertIn("nonempty", source)
                    self.assertIn("no strict step occurs", source)
                    self.assertIn("no strict step occurs", section)

    def test_homepage_and_readme_link_each_diagram(self) -> None:
        home = (self.out / "index.html").read_text(encoding="utf-8")
        readme = (self.repo / "README.md").read_text(encoding="utf-8")
        for _name, anchor, _record, _issue in self.DIAGRAMS:
            with self.subTest(anchor=anchor):
                self.assertIn(f'href="docs/alpha-5-review-packet.html#{anchor}"', home)
                self.assertIn(f"(docs/alpha-5-review-packet.md#{anchor})", readme)

    def test_internal_links_and_anchors_resolve(self) -> None:
        assert_internal_links_resolve(self, self.out, self.PAGE)


class IndependentReviewTests(unittest.TestCase):
    """Issue #151: one durable review destination, discoverability metadata and unpublished outreach drafts."""

    PAGE = "docs/independent-review.html"
    PINNED = "https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/"

    @classmethod
    def setUpClass(cls) -> None:
        cls.repo = Path(__file__).resolve().parents[2]
        cls.out = Path(tempfile.mkdtemp()).resolve() / "_site"
        cls.addClassCleanup(shutil.rmtree, cls.out.parent)
        b.build(cls.repo, cls.out)
        cls.html = (cls.out / cls.PAGE).read_text(encoding="utf-8")

    def test_links_every_packet_obligation_and_review_issue(self) -> None:
        packet = (self.repo / "docs" / "alpha-5-review-packet.md").read_text(encoding="utf-8")
        table = packet[packet.index("## Choose one obligation"):packet.index("## How to submit a review")]
        obligations = set(re.findall(re.escape(self.PINNED) + r"RCDS-\d{3}\.md#[a-z0-9-]+", table))
        self.assertEqual(len(obligations), 21)
        linked = set(re.findall(re.escape(self.PINNED) + r"RCDS-\d{3}\.md#[a-z0-9-]+", self.html))
        self.assertEqual(obligations, linked)
        for obligation in obligations:
            self.assertIn(f'href="{obligation}"', self.html, obligation)
        for issue in (122, 141, 104, 187, 21, 89):
            self.assertIn(f'href="https://github.com/cdcavell/RCDS/issues/{issue}"', self.html)
        for href in ('href="alpha-5-review-packet.html"', 'href="alpha-5-review-packet.html#how-to-submit-a-review"',
                     'href="https://cdcavell.github.io/RCDS/#review-in-15-minutes"'):
            self.assertIn(href, self.html)
        self.assertIn('id="review-in-15-minutes"', (self.out / "index.html").read_text(encoding="utf-8"))
        for anchor in ("functional-analysis", "category-theory-and-coalgebra", "linear-algebra"):
            self.assertIn(f'id="{anchor}"', self.html)

    def test_post_alpha5_review_preparation(self) -> None:
        packet = (self.out / "docs/alpha-5-review-packet.html").read_text(encoding="utf-8")
        disposition = "https://github.com/cdcavell/RCDS/blob/64cf1a347702a2b2930ec61d076d1ad20b46c0d3/docs/investigations/RCDS-005.md#maintainer-locator-verification-and-p2-disposition-2026-12-18"
        self.assertIn(f'href="{disposition}"', packet)
        self.assertIn("reproduction (provisional)", packet)
        current_disposition = "https://github.com/cdcavell/RCDS/blob/6898e1a9fe427b349c65379e41293facbf99bb98/docs/investigations/RCDS-005.md#maintainer-locator-verification-and-p2-disposition-2026-12-18"
        self.assertIn(f'href="{current_disposition}"', self.html)
        self.assertIn("Provisional at the alpha-5 snapshot", packet)
        record_page = "docs/investigations/RCDS-006.html"
        record = (self.out / record_page).read_text(encoding="utf-8")
        self.assertIn('href="https://github.com/cdcavell/RCDS/actions/runs/49834395313"', record)
        self.assertIn('href="../independent-review.html#linear-algebra"', record)
        self.assertIn("6,624 rank certificates", record)
        assert_internal_links_resolve(self, self.out, record_page)

    def test_rcds001_packet(self) -> None:
        page = "docs/rcds-001-review-packet.html"
        html_text = (self.out / page).read_text(encoding="utf-8")
        pinned = "https://github.com/cdcavell/RCDS/blob/22d081370aa14358bfd7f8542fbb06445638f960/docs/investigations/RCDS-001.md"
        for anchor in ("definitions-and-assumptions", "proof-obligations",
                       "draft-derivations-for-q1-and-q2-issue-120-2026-12-17",
                       "q1-the-final-chain-of-the-stream-functor", "q2-chain-maps-and-causal-stream-functions",
                       "failed-approach-reading-p-186-as-supplying-theorem-4s-section",
                       "q3-the-initial-value-from-a-fixed-letter", "q4-exactly-one-guarded-solution",
                       "q5-the-traced-map-is-causal", "q6-running-sums", "failure-checks-without-the-guard",
                       "exact-validation-cases-for-q1-and-q2-issue-120", "draft-conclusion-for-q1q6",
                       "limitations-and-open-steps", "review-status"):
            self.assertIn(f'href="{pinned}#{anchor}"', html_text)
        for anchor in ("source-locator-map", "coverage-and-evidence-reconciliation"):
            self.assertIn(f'id="{anchor}"', html_text)
            self.assertIn(f'href="rcds-001-review-packet.html#{anchor}"', self.html)
        self.assertIn('id="suggested-dependency-focused-route"', html_text)
        self.assertIn('href="rcds-001-review-packet.html#suggested-dependency-focused-route"', self.html)
        for url in ("https://lmcs.episciences.org/3118/pdf", "https://lmcs.episciences.org/5680/pdf",
                    "https://github.com/cdcavell/RCDS/pull/124#issuecomment-7812039916",
                    "https://github.com/cdcavell/RCDS/pull/125#issuecomment-7813624057",
                    "https://github.com/cdcavell/RCDS/pull/126#issuecomment-7815017249",
                    "https://github.com/cdcavell/RCDS/pull/127#issuecomment-7815370924"):
            self.assertIn(f'href="{url}"', html_text)
        self.assertIn("all twelve parts remain pending", html_text)
        self.assertIn("d1503e9672c799106c5d98150c771448d4fcfa985d49a2145d50bf04575c21e5", html_text)
        self.assertIn('href="rcds-001-review-packet.html"', self.html)
        self.assertIn(f"<loc>{b.SITE_URL}{page}</loc>", (self.out / "sitemap.xml").read_text(encoding="utf-8"))
        self.assertIn("not a claim of peer review or validation", html_text)
        self.assertIn('href="docs/rcds-001-review-packet.html"', (self.out / "index.html").read_text(encoding="utf-8"))
        assert_internal_links_resolve(self, self.out, page)

    def test_rcds002_packet_and_quick_route(self) -> None:
        page = "docs/rcds-002-review-packet.html"
        html_text = (self.out / page).read_text(encoding="utf-8")
        pinned = "https://github.com/cdcavell/RCDS/blob/f4b8594c9d176745653d5eb707d5103fb7f588cd/docs/investigations/RCDS-002.md"
        for anchor in ("lemma-p-the-pushout", "g1-freyds-module-is-an-equational-system",
                       "g2-the-tensor-endofunctor-is-naturally-isomorphic-to-g",
                       "g3-the-interval-coalgebra-is-a-fixed-point", "g4-terminality-theorem-21",
                       "g5-controls", "g6-exact-validation-cases", "condition-by-condition-table",
                       "condition-by-condition-table-1", "supporting-derivations", "outcome", "outcome-1"):
            self.assertIn(f'href="{pinned}#{anchor}"', html_text)
        self.assertIn('href="https://arxiv.org/pdf/1010.4474v2"', html_text)
        self.assertIn('href="rcds-002-review-packet.html"', self.html)
        self.assertIn('id="suggested-dependency-focused-route"', html_text)
        self.assertIn('href="rcds-002-review-packet.html#suggested-dependency-focused-route"', self.html)
        self.assertIn(f"<loc>{b.SITE_URL}{page}</loc>", (self.out / "sitemap.xml").read_text(encoding="utf-8"))
        self.assertIn("not a claim of peer review or validation", html_text)
        home = (self.out / "index.html").read_text(encoding="utf-8")
        readme = (self.repo / "README.md").read_text(encoding="utf-8")
        home_start = home.index('id="review-in-15-minutes"')
        readme_start = readme.index("## Review one obligation in 15 minutes")
        for text in (home[home_start:home.index("</section>", home_start)],
                     readme[readme_start:readme.index("## Start here")]):
            self.assertIn(f"{pinned}#g3-the-interval-coalgebra-is-a-fixed-point", text)
            self.assertIn("https://github.com/cdcavell/RCDS/issues/141", text)
        assert_internal_links_resolve(self, self.out, page)

    def test_rcds004_packet(self) -> None:
        page = "docs/rcds-004-review-packet.html"
        html_text = (self.out / page).read_text(encoding="utf-8")
        pinned = "https://github.com/cdcavell/RCDS/blob/887d3e4a0b06b5c1dedd89297f54abad530c3e09/docs/investigations/RCDS-004.md"
        for anchor in ("definitions-and-assumptions", "term-clash-faithful", "proof-obligations", "bridge-premises",
                       "outcomes", "l1-the-coordinate-condition-in-minkowski-space", "e1-reflexivity",
                       "e2-transitivity", "e3-noncircularity", "e4-causal-set-and-condition-1", "e5-controls",
                       "e6-finite-cases", "exact-validation-cases-for-e6-issue-184", "draft-outcome-for-e1e6",
                       "limitations-and-open-steps", "pinned-sides", "declarations",
                       "bridge-premises-for-this-comparison", "bridge-claims", "cases", "comparison-table",
                       "outcome-provisional", "review-status"):
            self.assertIn(f'href="{pinned}#{anchor}"', html_text)
        self.assertIn('href="https://github.com/cdcavell/RCDS/issues/187"', html_text)
        self.assertIn('href="rcds-004-review-packet.html"', self.html)
        self.assertIn('id="suggested-terminology-and-interpretation-route"', html_text)
        self.assertIn('href="rcds-004-review-packet.html#suggested-terminology-and-interpretation-route"', self.html)
        self.assertIn('href="docs/rcds-004-review-packet.html"', (self.out / "index.html").read_text(encoding="utf-8"))
        self.assertIn(f"<loc>{b.SITE_URL}{page}</loc>", (self.out / "sitemap.xml").read_text(encoding="utf-8"))
        self.assertIn("not a claim of peer review or validation", html_text)
        assert_internal_links_resolve(self, self.out, page)

    def test_rcds003_packet(self) -> None:
        page = "docs/rcds-003-review-packet.html"
        html_text = (self.out / page).read_text(encoding="utf-8")
        pinned = self.PINNED + "RCDS-003.md"
        for anchor in ("definitions-and-assumptions", "prior-literature",
                       "draft-derivations-issue-103-2026-12-16", "p1-the-product-functor-is-an-endofunctor",
                       "p2-the-empty-algebra-is-initial", "p3-the-one-point-coalgebra-is-terminal",
                       "p4-finite-fixed-points", "p5-the-cantor-pairing-fixed-point-on-the-natural-numbers",
                       "p6-no-canonical-fixed-point-under-definition-43", "exact-validation-cases-issue-103",
                       "failed-approach-testing-terminality-against-the-one-point-coalgebra-alone",
                       "draft-conclusion-and-stopping-point", "limitations-and-open-steps", "review-status"):
            self.assertIn(f'href="{pinned}#{anchor}"', html_text)
        self.assertIn('href="https://github.com/cdcavell/RCDS/issues/104"', html_text)
        self.assertIn('href="rcds-003-review-packet.html"', self.html)
        self.assertIn('href="rcds-003-review-packet.html#how-to-submit-a-review"', self.html)
        self.assertIn('href="docs/rcds-003-review-packet.html"', (self.out / "index.html").read_text(encoding="utf-8"))
        self.assertIn(f"<loc>{b.SITE_URL}{page}</loc>", (self.out / "sitemap.xml").read_text(encoding="utf-8"))
        self.assertIn("not a claim of peer review or validation", html_text)
        assert_internal_links_resolve(self, self.out, page)

    def test_rcds005_packet(self) -> None:
        page = "docs/rcds-005-review-packet.html"
        html_text = (self.out / page).read_text(encoding="utf-8")
        pinned = "https://github.com/cdcavell/RCDS/blob/6898e1a9fe427b349c65379e41293facbf99bb98/docs/investigations/RCDS-005.md"
        for anchor in ("definitions-and-assumptions", "prior-literature",
                       "maintainer-locator-verification-and-p2-disposition-2026-12-18",
                       "p1-square-summability", "p2-norm-preservation", "p3-inverse-identities",
                       "p4-smoothness", "p5-order", "p6-observation-comparison",
                       "final-search-pass-2026-12-13", "draft-conclusions-issue-22-provisional",
                       "limitations-and-open-steps", "review-status"):
            self.assertIn(f'href="{pinned}#{anchor}"', html_text)
        self.assertIn('href="https://github.com/cdcavell/RCDS/issues/21"', html_text)
        self.assertIn('href="rcds-005-review-packet.html"', self.html)
        self.assertIn('href="rcds-005-review-packet.html#how-to-submit-a-review"', self.html)
        self.assertIn('href="docs/rcds-005-review-packet.html"', (self.out / "index.html").read_text(encoding="utf-8"))
        self.assertIn(f"<loc>{b.SITE_URL}{page}</loc>", (self.out / "sitemap.xml").read_text(encoding="utf-8"))
        self.assertIn("not a claim of peer review or validation", html_text)
        assert_internal_links_resolve(self, self.out, page)

    def test_rcds006_packet(self) -> None:
        page = "docs/rcds-006-review-packet.html"
        html_text = (self.out / page).read_text(encoding="utf-8")
        pinned = "https://github.com/cdcavell/RCDS/blob/c46a77a7cb664f6d3b7689704c5af1d448680dc0/docs/investigations/RCDS-006.md"
        for anchor in ("definitions-and-assumptions", "prior-literature",
                       "p1-product-linearity-and-joint-injectivity",
                       "p2-finite-reduction-preserving-the-common-kernel",
                       "p3-individually-non-injective-observations-may-jointly-separate",
                       "exact-validation-cases-issue-82", "draft-conclusion-and-stopping-point",
                       "limitations-and-open-steps", "review-status"):
            self.assertIn(f'href="{pinned}#{anchor}"', html_text)
        self.assertIn('href="https://github.com/cdcavell/RCDS/issues/89"', html_text)
        self.assertIn('href="rcds-006-review-packet.html"', self.html)
        self.assertIn('href="rcds-006-review-packet.html#how-to-submit-a-review"', self.html)
        self.assertIn('href="docs/rcds-006-review-packet.html"', (self.out / "index.html").read_text(encoding="utf-8"))
        self.assertIn(f"<loc>{b.SITE_URL}{page}</loc>", (self.out / "sitemap.xml").read_text(encoding="utf-8"))
        self.assertIn("not a claim of peer review or validation", html_text)
        assert_internal_links_resolve(self, self.out, page)

    def test_rcds007_packet(self) -> None:
        page = "docs/rcds-007-review-packet.html"
        html_text = (self.out / page).read_text(encoding="utf-8")
        pinned = "https://github.com/cdcavell/RCDS/blob/bac8439f53dc884d872e35a0141e6954aefebb09/docs/investigations/RCDS-007.md"
        for anchor in ("checked-source-and-locator-authority", "source-definitions-and-declared-inputs",
                       "local-conventions-fixed-before-execution", "declared-finite-instance-for-issue-203",
                       "target-relative-a1a8-map", "prior-literature",
                       "o1-instance-hypotheses-types-and-denominator", "o2-exact-reproduction-of-eqs-25-29",
                       "o3-a2-and-the-status-of-order", "o4-readings-resolution-and-recurrence",
                       "o5-negative-controls-and-draft-outcome", "claim-classification-and-stopping-point",
                       "counterexamples-and-failed-approaches", "limitations-and-open-steps", "review-status"):
            self.assertIn(f'href="{pinned}#{anchor}"', html_text)
        self.assertIn('href="https://github.com/cdcavell/RCDS/issues/204"', html_text)
        self.assertIn('href="rcds-007-review-packet.html"', self.html)
        self.assertIn('href="rcds-007-review-packet.html#how-to-submit-a-review"', self.html)
        self.assertIn('href="docs/rcds-007-review-packet.html"', (self.out / "index.html").read_text(encoding="utf-8"))
        self.assertIn(f"<loc>{b.SITE_URL}{page}</loc>", (self.out / "sitemap.xml").read_text(encoding="utf-8"))
        self.assertIn("not a claim of peer review or validation", html_text)
        self.assertIn("Only technically informed independent human coverage satisfies #204", html_text)
        assert_internal_links_resolve(self, self.out, page)

    def test_rcds008_phase0_review_packet(self) -> None:
        page = "docs/rcds-008-phase-0-review-packet.html"
        html_text = (self.out / page).read_text(encoding="utf-8")
        pin = "131e3d175e08502beea2452bdb2ab2673feeb322"
        pinned = f"https://github.com/cdcavell/RCDS/blob/{pin}/docs/rcds-008-preliminary-definitions.md"
        planning_page = "docs/rcds-008-preliminary-definitions.html"
        planning = (self.out / planning_page).read_text(encoding="utf-8")
        anchors = (
            "checked-source-register", "foundational-reconciliation-and-c1-control",
            "primitive-data-inventory-and-evidence-table", "clock-and-reference-source-register",
            "clock-and-reference-comparison-matrix", "horizon-and-causal-growth-source-register",
            "horizon-and-observation-comparison-matrix", "rcds-006-scope-comparison-and-source-distinctions",
            "source-reconciliation-and-search-record", "conflict-failure-and-access-log",
            "exact-planning-vocabulary-and-provenance", "reconciled-primitive-data-ledger",
            "non-circularity-gates", "eight-gate-synthesis-matrix",
            "reconciliation-and-prospective-gate-5-and-gate-6-wording",
            "prospective-gate-7-terminology-rule", "bounded-maintainer-decision-packet",
            "maintainer-decision-c0-no-suitable-target-issue-224",
        )
        for anchor in anchors:
            self.assertIn(f'href="{pinned}#{anchor}"', html_text)
            self.assertEqual(1, planning.count(f'id="{anchor}"'))
        for fragment in (
            "Planned (lifecycle), not independently reviewed (review status)",
            "There is no authoritative investigation record",
            "No mathematical target selected, proof obligation, computation or finding",
            "scope A–D",
            "Only technically informed independent human coverage satisfies #232",
            "dated planning-record supplement",
            "Issue #232 stays open until qualifying review and reconciliation",
            "C0 is not a mathematical impossibility theorem",
            "No new source check, independent-review outcome or mathematical finding is claimed.",
        ):
            self.assertIn(fragment, html_text)
        self.assertIn(f'href="https://github.com/cdcavell/RCDS/commit/{pin}"', html_text)
        self.assertIn('href="https://github.com/cdcavell/RCDS/issues/232"', html_text)
        self.assertIn('href="rcds-008-phase-0-review-packet.html"', self.html)
        self.assertIn('href="rcds-008-phase-0-review-packet.html#how-to-submit-a-review"', self.html)
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        self.assertIn(f'href="{page}"', status)
        self.assertIn('href="https://github.com/cdcavell/RCDS/issues/232"', status)
        self.assertIn('href="rcds-008-phase-0-review-packet.html"', planning)
        self.assertIn(f'href="{page}"', (self.out / "index.html").read_text(encoding="utf-8"))
        self.assertIn(f"<loc>{b.SITE_URL}{page}</loc>", (self.out / "sitemap.xml").read_text(encoding="utf-8"))
        self.assertFalse((self.out / "docs/investigations/RCDS-008.html").exists())
        for linked_page in (page, planning_page, "docs/independent-review.html", "research-status.html"):
            assert_internal_links_resolve(self, self.out, linked_page)

    def test_rcds010_phase0_review_packet(self) -> None:
        page = "docs/rcds-010-phase-0-review-packet.html"
        packet = (self.out / page).read_text(encoding="utf-8")
        pin = "f2785ae6e0f43d32c62c36768b16e2e54311cc5c"
        pinned = f"https://github.com/cdcavell/RCDS/blob/{pin}/docs/rcds-010-preliminary-definitions.md"
        planning_page = "docs/rcds-010-preliminary-definitions.html"
        planning = (self.out / planning_page).read_text(encoding="utf-8")
        for anchor in (
            "alternative-types-for-a-primitive-temporal-structure",
            "audited-claims",
            "compatibility-with-the-rcds-programme",
            "configuration-determination-and-degrees-of-freedom",
            "configurations-states-admissibility-and-vantages",
            "controls-and-unresolved-later-gate-questions",
            "eight-gate-synthesis",
            "eligibility-checklist-for-a-future-bounded-target",
            "evidence-and-convention-key",
            "evidence-used-in-phase-0c",
            "evidence-used-in-phase-0d",
            "failure-and-open-route-audit",
            "maintainer-decision-c0-no-suitable-bounded-target-issue-259",
            "named-target-for-each-route",
            "phase-0e-rcds-compatibility-literature-synthesis-and-bounded-decision-packet-issue-258",
            "pinned-records-and-access-limits",
            "polarity-and-opposition-types",
            "primitive-and-choice-ledger",
            "protocol-for-comparing-vantages-and-representations",
            "reading-ledger-by-route",
            "recommendation-and-decision-options-for-259",
            "reconciled-primitive-and-choice-ledger",
            "search-access-and-stop-record",
            "source-access-ledger",
            "source-register",
            "what-the-earlier-outcomes-do-and-do-not-imply",
            "when-does-opposition-carry-indispensable-information",
        ):
            # The heading has a spaced em dash: GitHub keeps two hyphens there, the site one.
            github_anchor = anchor.replace("phase-0e-rcds-", "phase-0e--rcds-")
            self.assertIn(f'href="{pinned}#{github_anchor}"', packet)
            self.assertEqual(1, planning.count(f'id="{anchor}"'), anchor)
        for fragment in (
            "Planned (lifecycle), not independently reviewed (review status)",
            "No authoritative investigation record exists", "no new source check, proof audit or mathematical validation",
            "It does not establish that the hypothesis is impossible, that time is fundamental or that time is emergent",
            "Pp. 523–524 and the cited reconstruction results are unread", "Ganter–Wille is not an RCDS-010 source",
            "Only technically informed independent human coverage satisfies #266",
            "dated planning-record supplement", "Issue #266 stays open until qualifying coverage and reconciliation",
            "Actual outreach requires separate maintainer authorization", "Anthropic Claude",
        ):
            self.assertIn(fragment, packet)
        # The crosswalk must repeat the recorded verdicts, not restate them from memory.
        def table(html: str, start: str) -> list[list[str]]:
            body = html.split(start, 1)[1].split("<tbody>", 1)[1].split("</tbody>", 1)[0]
            return [[re.sub(r"<[^>]+>", "", cell).strip() for cell in re.findall(r"<td\b[^>]*>(.*?)</td>", row, re.S)]
                    for row in re.findall(r"<tr\b[^>]*>(.*?)</tr>", body, re.S)]
        matrix = {row[0]: row[1:] for row in table(planning, 'id="eight-gate-synthesis"')}
        crosswalk = table(packet, 'id="route-coverage-crosswalk"')
        self.assertEqual(Rcds010Phase0BTests.ROUTES, [row[0] for row in crosswalk])
        for route, verdicts, _ in crosswalk:
            recorded = {}
            for part in verdicts.split("; "):
                gates, verdict = part.rsplit(" ", 1)
                for item in gates.split(", "):
                    first, *last = [int(number) for number in re.findall(r"\d", item)]
                    for number in range(first, (last or [first])[0] + 1):
                        recorded[number] = verdict
            self.assertEqual(matrix[route], [recorded[number] for number in range(1, 9)], route)
        self.assertIn(f'href="https://github.com/cdcavell/RCDS/commit/{pin}"', packet)
        for issue in (207, 266):
            self.assertIn(f'href="https://github.com/cdcavell/RCDS/issues/{issue}"', packet)
        self.assertIn('href="rcds-010-phase-0-review-packet.html#how-to-submit-a-review"', self.html)
        self.assertIn('href="rcds-010-phase-0-review-packet.html"', planning)
        for linked_page in ("research-status.html", "index.html"):
            self.assertIn(f'href="{page}"', (self.out / linked_page).read_text(encoding="utf-8"))
        self.assertIn(f"<loc>{b.SITE_URL}{page}</loc>", (self.out / "sitemap.xml").read_text(encoding="utf-8"))
        self.assertFalse((self.out / "docs/investigations/RCDS-010.html").exists())
        outreach = self.repo / "docs" / "_reviewer-outreach"
        plan = (outreach / "README.md").read_text(encoding="utf-8")
        row = next(line for line in plan.splitlines() if line.startswith("| RCDS-010 "))
        self.assertIn(pin, row)
        self.assertIn("issues/266", row)
        self.assertIn("none for RCDS-010 by #266", plan)
        self.assertIn("issues/266", (outreach / "engagement-log.md").read_text(encoding="utf-8"))
        for linked_page in (page, planning_page, self.PAGE, "research-status.html", "index.html"):
            assert_internal_links_resolve(self, self.out, linked_page)

    def test_rcds009_phase0_review_packet(self) -> None:
        page = "docs/rcds-009-phase-0-review-packet.html"
        packet = (self.out / page).read_text(encoding="utf-8")
        pin = "a43f5da13eaef81b7368ed216f32a48f77d3ba22"
        pinned = f"https://github.com/cdcavell/RCDS/blob/{pin}/docs/rcds-009-preliminary-definitions.md"
        planning_page = "docs/rcds-009-preliminary-definitions.html"
        planning = (self.out / planning_page).read_text(encoding="utf-8")
        anchors = (
            "phase-0e-synthesis-and-bounded-decision-packet-issue-240",
            "maintainer-decision-c0-no-suitable-bounded-target-issue-241",
            "source-register", "pinned-preparation-and-access-limits",
            "search-record-and-bounded-disposition", "operation-types-and-provenance",
            "exact-local-planning-meanings", "typed-operation-distinctions", "primitive-data-ledger",
            "exact-chain-and-selection-criteria-proposed-not-adopted", "thirteen-route-order-comparison",
            "typed-symmetry-and-provenance-tests-local-planning-criteria",
            "vantage-and-representation-comparison-protocol", "thirteen-route-symmetry-and-comparison-audit",
            "choice-and-internal-reading-ledger", "eight-gate-synthesis-and-disposition-matrix",
            "reconciled-planning-vocabulary-and-primitivechoice-ledger",
            "bounded-recommendation-and-separate-decision", "separate-provisional-and-administrative-comparisons",
        )
        for anchor in anchors:
            self.assertIn(f'href="{pinned}#{anchor}"', packet)
            self.assertEqual(1, planning.count(f'id="{anchor}"'))
        for fragment in (
            "Planned (lifecycle), not independently reviewed (review status)",
            "Book access unresolved in both editions", "Author exposition, not primary proof authority",
            "Complementary research article", "No authoritative investigation record exists",
            "No new source verification", "does not establish that intrinsic duality or emergent relational order is mathematically impossible",
            "Only technically informed independent human coverage satisfies #250",
            "dated planning-record supplement", "Issue #250 stays open until qualifying coverage and reconciliation",
            "Actual outreach requires separate maintainer authorization",
        ):
            self.assertIn(fragment, packet)
        crosswalk = packet.split('id="route-coverage-crosswalk"', 1)[1].split('id="how-to-submit-a-review"', 1)[0]
        routes = re.findall(r"<tr>\s*<td>(.*?)</td>", crosswalk, re.S)
        self.assertEqual(["A1 book", "A2 static context and concepts", "A2 double-closure iteration",
                          "A2 context exchange", "A2 supplied-order representation", "A3 orthoset closed subsets",
                          "A3 orthocomplementation on a bounded lattice", "A3 atomistic-lattice representation",
                          "A3 point-closed orthoset representation", "Simple involution", "Relative set complement",
                          "Copy/relabeling", "Externally coupled structures"], routes)
        self.assertIn(f'href="https://github.com/cdcavell/RCDS/commit/{pin}"', packet)
        for issue in (207, 250):
            self.assertIn(f'href="https://github.com/cdcavell/RCDS/issues/{issue}"', packet)
        self.assertIn('href="rcds-009-phase-0-review-packet.html#how-to-submit-a-review"', self.html)
        self.assertIn('href="rcds-009-phase-0-review-packet.html"', planning)
        for linked_page in ("research-status.html", "index.html"):
            self.assertIn(f'href="{page}"', (self.out / linked_page).read_text(encoding="utf-8"))
        self.assertIn(f"<loc>{b.SITE_URL}{page}</loc>", (self.out / "sitemap.xml").read_text(encoding="utf-8"))
        self.assertFalse((self.out / "docs/investigations/RCDS-009.html").exists())
        outreach = self.repo / "docs" / "_reviewer-outreach"
        plan = (outreach / "README.md").read_text(encoding="utf-8")
        row = next(line for line in plan.splitlines() if line.startswith("| RCDS-009 "))
        self.assertIn(pin, row)
        self.assertIn("issues/250", row)
        self.assertIn("no new RCDS-009 outreach draft or distribution is authorized", plan)
        log = (outreach / "engagement-log.md").read_text(encoding="utf-8")
        self.assertIn("issues/250", log)
        self.assertIn("Status: not started.", log)
        for linked_page in (page, planning_page, self.PAGE, "research-status.html", "index.html"):
            assert_internal_links_resolve(self, self.out, linked_page)

    def test_states_provisional_status_and_what_does_not_count(self) -> None:
        text = " ".join(self.html.split())
        for phrase in ("No RCDS finding has been independently validated", "AI assistance", "partial coverage",
                       "stars, forks and watchers are not evidence of correctness", "orientation estimate",
                       "AI-generated assessments alone and maintainer self-review do not count as independent review",
                       "distinguishing their own mathematical assessment from generated output"):
            self.assertIn(phrase, text)

    def test_reachable_from_homepage_readme_and_generated_pages(self) -> None:
        home = (self.out / "index.html").read_text(encoding="utf-8")
        self.assertIn('<li><a href="docs/independent-review.html">Review</a></li>', home)
        self.assertLess(home.index('class="button" href="docs/independent-review.html"'), home.index('id="review-in-15-minutes"'))
        readme = (self.repo / "README.md").read_text(encoding="utf-8")
        self.assertLess(readme.index("](docs/independent-review.md)"), readme.index("## Review one obligation in 15 minutes"))
        for page, href in (("docs/paper/preprint.html", "../independent-review.html"),
                           ("docs/investigations/index.html", "../independent-review.html"),
                           ("docs/investigations/RCDS-005.html", "../../docs/independent-review.html")):
            with self.subTest(page=page):
                self.assertTrue(f'href="{href}"' in (self.out / page).read_text(encoding="utf-8"), href)

    def test_metadata_names_project_topics_and_invitation(self) -> None:
        home = (self.out / "index.html").read_text(encoding="utf-8")
        description = re.search(r'<meta name="description" content="([^"]*)">', home).group(1)
        for phrase in ("Recursive Causal Differentiable Structure", "Provisional", "independent human review invited"):
            self.assertIn(phrase, description)
        for page in ("docs/independent-review.html", "docs/paper/preprint.html", "docs/investigations/RCDS-005.html", "research-status.html"):
            with self.subTest(page=page):
                html_text = (self.out / page).read_text(encoding="utf-8")
                description = re.search(r'<meta name="description" content="([^"]*)">', html_text).group(1)
                self.assertNotIn("[TOC]", description)
                self.assertNotIn("$", description)
                self.assertIn(f'<meta property="og:description" content="{description}">', html_text)
                self.assertIn(f'<meta property="og:url" content="{b.SITE_URL}{page}">', html_text)
                self.assertIn('<meta property="og:title" content="', html_text)
        for source in b.PAGE_DESCRIPTIONS:
            self.assertTrue((self.repo / source).is_file(), source)

    def test_current_outreach_routes_are_pinned_and_separate(self) -> None:
        outreach = self.repo / "docs" / "_reviewer-outreach"
        plan = (outreach / "README.md").read_text(encoding="utf-8")
        invites = (outreach / "invitations.md").read_text(encoding="utf-8")
        log = (outreach / "engagement-log.md").read_text(encoding="utf-8")
        expected = {
            "001": (122, "22d081370aa14358bfd7f8542fbb06445638f960", "category-theory-and-coalgebra"),
            "002": (141, "f4b8594c9d176745653d5eb707d5103fb7f588cd", "rcds-002-category-theory-and-coalgebra"),
            "003": (104, "22d081370aa14358bfd7f8542fbb06445638f960", "category-theory-and-coalgebra"),
            "004": (187, "887d3e4a0b06b5c1dedd89297f54abad530c3e09", "rcds-004-lorentzian-causal-structure"),
            "005": (21, "6898e1a9fe427b349c65379e41293facbf99bb98", "functional-analysis"),
            "006": (89, "c46a77a7cb664f6d3b7689704c5af1d448680dc0", "linear-algebra"),
            "007": (204, "bac8439f53dc884d872e35a0141e6954aefebb09", "rcds-007-quantum-foundations-and-relational-clocks"),
            "008": (232, "131e3d175e08502beea2452bdb2ab2673feeb322", "rcds-008-phase-0-literature-and-methodology"),
        }
        sections = re.split(r"^## ", invites, flags=re.M)
        # Split by actual heading text; the 001 and 003 invitation shares one section.
        sections_by_slug = {
            re.sub(r"[^a-z0-9 -]", "", part.splitlines()[0].lower()).replace(" ", "-"): part
            for part in sections
        }
        for number, (issue, pin, invitation) in expected.items():
            with self.subTest(investigation=number):
                packet = f"rcds-{number}-{'phase-0-' if number == '008' else ''}review-packet"
                row = next(line for line in plan.splitlines() if line.startswith(f"| RCDS-{number} "))
                self.assertIn(pin, row)
                self.assertIn(f"../{packet}.md", row)
                self.assertIn(f"https://github.com/cdcavell/RCDS/issues/{issue}", row)
                draft = sections_by_slug[invitation]
                self.assertIn(f"https://github.com/cdcavell/RCDS/issues/{issue}", draft)
                self.assertIn(f"/blob/{pin}/docs/", draft)
                self.assertNotIn("/blob/main/docs/", draft)
                self.assertIn(f"docs/{packet}.html#how-to-submit-a-review", draft)
                self.assertIn("AI assistance", draft)
                page = (self.out / f"docs/{packet}.html").read_text(encoding="utf-8")
                self.assertIn('id="how-to-submit-a-review"', page)
        self.assertIn("not independently reviewed", plan)
        self.assertIn("planning review only", plan)
        self.assertIn("not a proof obligation", sections_by_slug[expected["008"][2]])
        self.assertIn("supported with correction", sections_by_slug[expected["008"][2]])
        self.assertIn("disagrees", sections_by_slug[expected["008"][2]])
        self.assertIn("nothing sent", invites)
        self.assertIn("not started", log)
        self.assertIn("dated planning-record supplement", log)
        self.assertIn("| | | | | | | | |", log)
        self.assertIn("Each external update needs separate approval", plan)
        self.assertIn("issue #578", plan)

    def test_priority_invitations_use_gate_pins_and_reporting_routes(self) -> None:
        """Issue #512: four targeted drafts and one general draft, kept apart from the approved drafts."""
        invites = (self.repo / "docs" / "_reviewer-outreach" / "invitations.md").read_text(encoding="utf-8")
        priority, earlier = invites.split("## Earlier drafts and what was approved", 1)
        drafts = re.split(r"^### Invitation \d: ", priority, flags=re.M)[1:]
        self.assertEqual(5, len(drafts))
        expected = (
            ("RCDS-006", 89, "c46a77a7cb664f6d3b7689704c5af1d448680dc0", "**refuted**"),
            ("RCDS-013", 315, "11d29507de153d353753781d97884f6803e8be90", "**disagrees**"),
            ("RCDS-011", 276, "88bf7aab35df78aa94be72f29a6d1d95b478110e", "**disagrees**"),
            ("RCDS-012", 312, "ce44f16a32cc41ca000a6f9ede1bd3eb8aead309", "**disagrees**"),
        )
        for draft, (investigation, issue, pin, outcome) in zip(drafts, expected):
            with self.subTest(investigation=investigation):
                self.assertTrue(draft.startswith(investigation))
                self.assertIn(f"<https://github.com/cdcavell/RCDS/issues/{issue}>", draft)
                self.assertIn(f"/blob/{pin}/docs/", draft)
                self.assertIn(f"the commit (`{pin}`)", draft)
                self.assertIn(outcome, draft)
        self.assertIn("<https://github.com/cdcavell/RCDS/issues/207>", drafts[4])
        self.assertIn("does not authorize distribution or contact with any individual", priority)
        for draft in drafts:
            self.assertIn("> **Subject:** ", draft)
            self.assertNotIn("/blob/main/", draft)
            self.assertIn("issues/new?template=review-verdict.yml", draft)
            self.assertIn("docs/independent-review.html#submit-a-review-verdict", draft)
            self.assertIn("**No finding has been independently validated**", draft)
            self.assertIn("drafted with AI assistance", draft)
            self.assertIn("independent human reviewer", draft)
            self.assertIn("No private form is available.", draft)
            self.assertIn("the form creates a separate verdict issue", draft)
            self.assertIn("requires your permission", draft)
            self.assertNotRegex(draft, r"[\w.+-]+@[\w-]+\.\w+")
        self.assertIn('id="submit-a-review-verdict"', self.html)
        self.assertIn("## Linear algebra", earlier)
        self.assertIn("## General version", earlier)

    def test_outreach_plan_approval_is_not_distribution_authorization(self) -> None:
        outreach = self.repo / "docs" / "_reviewer-outreach"
        plan = (outreach / "README.md").read_text(encoding="utf-8")
        invites = (outreach / "invitations.md").read_text(encoding="utf-8")
        log = (outreach / "engagement-log.md").read_text(encoding="utf-8")
        for source in (plan, invites, log):
            self.assertIn("2026-12-21", source)
            self.assertIn("actual outreach requires separate maintainer authorization", source.lower())
            self.assertIn("https://github.com/cdcavell/RCDS/issues/151", source)
        self.assertIn("Status: plan and invitations approved, nothing sent.", plan)
        self.assertIn("Status: invitation drafts approved, nothing sent.", invites)
        self.assertIn("Status: not started.", log)
        self.assertIn("- [x] Outreach plan and invitation drafts approved", plan)
        self.assertIn("- [ ] Each post or message individually authorized", plan)
        self.assertIn("- [ ] Channels chosen", plan)
        self.assertIn("- [ ] Engagement log started", plan)
        self.assertIn("| | | | | | | | |", log)

    def test_review_discovery_priority_and_public_intake(self) -> None:
        """The #207 discovery order is visible without replacing any existing gate."""
        priority = (89, 315, 276, 312)
        all_gates = (21, 89, 104, 122, 141, 187, 204, 232, 250, 266, 276, 312, 315)
        prefix = "https://github.com/cdcavell/RCDS"
        verdict = f'{prefix}/issues/new?template=review-verdict.yml'
        home = (self.out / "index.html").read_text(encoding="utf-8")
        start = home.index('id="current-review-priorities"')
        home_priority = home[start:home.index('</ol>', start)]
        start = self.html.index('id="current-reviewer-discovery-priorities"')
        guide_priority = self.html[start:self.html.index('</table>', start)]
        for section in (home_priority, guide_priority):
            positions = [section.index(f'{prefix}/issues/{gate}"') for gate in priority]
            self.assertEqual(positions, sorted(positions))
            self.assertIn("P2", section)
            self.assertIn("Y3/Y5", section)
            self.assertIn("D1", section)
            self.assertIn("K1", section)
        for gate in all_gates:
            self.assertIn(f'href="{prefix}/issues/{gate}"', self.html)
        for text in (home, self.html):
            self.assertIn(f'href="{verdict}"', text)
            self.assertIn("dedicated private", text.lower())
            self.assertIn("parallel review", text)
            self.assertIn("GitHub account", text)
            self.assertIn("email addresses", text)
            self.assertNotIn("mailto:", text)
        for source in ("README.md", "RESEARCH_STATUS.md", "CONTRIBUTING.md"):
            text = (self.repo / source).read_text(encoding="utf-8")
            self.assertIn("docs/independent-review.md#current-reviewer-discovery-priorities", text)
            self.assertIn("docs/independent-review.md#submit-a-review-verdict", text)
        self.assertIn("review-gates-checked-again", self.html)
        # The standing constraints must not read as history under the new direction.
        status = (self.repo / "RESEARCH_STATUS.md").read_text(encoding="utf-8")
        current = status[status.index("## Current priority"):status.index("## Investigation register")]
        self.assertNotIn("### Historical", current)
        self.assertIn("still apply unless a later entry supersedes them", current)
        self.assertLess(current.index("### Standing constraints"), current.index("Infrastructure remains frozen"))
        self.assertIn("rcds-012-phase-0-review-packet.html#gate-opening-and-later-submission-requirements", self.html)
        self.assertIn("does not independently validate the comparison", self.html)
        self.assertIn('href="docs/independent-review.html#submit-a-review-verdict"', home)
        readme = (self.repo / "README.md").read_text(encoding="utf-8")
        for quick_start in (home, readme):
            self.assertIn("six methodology gates assess planning records, not activated proof obligations", quick_start)
            self.assertIn("Refuted for mathematical review, Disagrees for methodology review", quick_start)
            self.assertIn("full collective coverage and reconciliation requirements", quick_start)
            self.assertIn("sources and locators actually checked", quick_start)
        self.assertIn("Refuted for mathematical review, Disagrees for methodology review", self.html)

    def test_review_coordination_and_metadata_current(self) -> None:
        self.assertIn('href="https://github.com/cdcavell/RCDS/issues/207"', self.html)
        self.assertIn("separate RCDS-008", self.html)
        for page in ("index.html", self.PAGE):
            text = (self.out / page).read_text(encoding="utf-8")
            for attribute in ('name="description"', 'property="og:description"'):
                description = re.search(f'<meta {attribute} content="([^"]*)">', text).group(1)
                self.assertNotIn("five bounded investigations", description.lower())
                self.assertIn("methodology review", description)
                self.assertIn("independent human review", description.lower())

    def test_sitemap_lists_review_page_but_not_outreach_drafts(self) -> None:
        sitemap = (self.out / "sitemap.xml").read_text(encoding="utf-8")
        self.assertIn(f"<loc>{b.SITE_URL}{self.PAGE}</loc>", sitemap)
        self.assertTrue((self.repo / "docs" / "_reviewer-outreach" / "invitations.md").is_file())
        self.assertNotIn("outreach", sitemap)
        self.assertFalse((self.out / "docs" / "_reviewer-outreach").exists())

    def test_internal_links_and_anchors_resolve(self) -> None:
        assert_internal_links_resolve(self, self.out, self.PAGE)


class Rcds010Phase0ATests(unittest.TestCase):
    """Issues #253/#254: publish the bounded planning record without activation."""

    PAGE = "docs/rcds-010-preliminary-definitions.html"

    @classmethod
    def setUpClass(cls) -> None:
        cls.repo = Path(__file__).resolve().parents[2]
        cls.out = Path(tempfile.mkdtemp()).resolve() / "_site"
        cls.addClassCleanup(shutil.rmtree, cls.out.parent)
        b.build(cls.repo, cls.out)
        cls.html = (cls.out / cls.PAGE).read_text(encoding="utf-8")
        cls.source = (cls.repo / "docs" / "rcds-010-preliminary-definitions.md").read_text(encoding="utf-8")

    def test_planning_status_and_navigation(self) -> None:
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        home = (self.out / "index.html").read_text(encoding="utf-8")
        index = (self.out / "docs" / "investigations" / "index.html").read_text(encoding="utf-8")
        for text in (status, home, index):
            self.assertIn("rcds-010-preliminary-definitions.html", text)
        rows = re.findall(r"<tr\b[^>]*>\s*<td\b[^>]*>RCDS-010</td>.*?</tr>", status, re.S)
        self.assertEqual(2, len(rows))
        for row in rows:
            self.assertIn("Planned (lifecycle)", row)
            self.assertIn("not independently reviewed (review status)", row)
        self.assertIn("seven active investigations", home)
        self.assertNotIn("eight active investigations", home)
        self.assertNotIn("eight active investigations", status)
        self.assertNotIn("merge pending", status.lower())
        self.assertIn("RCDS-008, RCDS-009 and RCDS-010 are planning-only", status)
        self.assertFalse((self.out / "docs" / "investigations" / "RCDS-010.html").exists())

    def test_three_route_cap_and_source_boundaries(self) -> None:
        text = " ".join(self.html.split())
        for route in (
            "A1 — primitive temporal/causal order",
            "A2 — histories with supplied time parameter",
            "A3 — opposition/orthocomplement control",
        ):
            self.assertIn(route, text)
        self.assertEqual(
            ["A1", "A2", "A3"],
            re.findall(r"^\| \*\*(A[1-3]) —", self.source, re.M),
        )
        self.assertIn("The three-route cap is exhausted.", text)
        self.assertIn("No second edition or additional primary work was checked.", text)
        for url in (
            "https://mathweb.ucsd.edu/~dmeyer/research/publications/SpacetimeCausalSet/SpacetimeCausalSet.pdf",
            "https://arxiv.org/abs/gr-qc/9304006v3",
            "https://pmc.ncbi.nlm.nih.gov/articles/PMC9119953/",
        ):
            self.assertIn(url, self.source)
        self.assertIn("Source access ledger", self.source)
        self.assertIn("bare, nonempty orthoset", self.source)
        self.assertIn("real-parameter history formulation", self.source)
        self.assertIn("No route passes adapted G3 for the hypothesis as posed.", text)
        self.assertIn("not an impossibility result", text)
        self.assertIn("RCDS-009's inaccessible Ganter–Wille book route", text)

    def test_gates_and_stopping_point(self) -> None:
        text = " ".join(self.html.split())
        for gate in ("G1 — antecedent primitive provenance", "G2 — typed static configuration",
                     "G3 — additional determination or selection", "G4 — order, direction and interpretation",
                     "G5 — reference comparisons", "G6 — reading, order and recurrence",
                     "G7 — boundary terminology", "G8 — prior art and claim scope"):
            self.assertIn(gate, text)
        for limit in (
            "Phase 0B",
            "requires the merged Phase 0A record plus separate maintainer instruction",
            "merge alone does not begin Phase 0B",
            "No source establishes that fundamental time contains intrinsic opposing principles",
            "no C0/no-fit disposition",
            "no Phase 1 authorization",
        ):
            self.assertIn(limit, text)
        self.assertIn("**supplied** describes primitive data; it is not a pass", self.source)
        self.assertIn(
            "The eight earlier audit questions are retained in adapted form for RCDS-010",
            text,
        )
        self.assertIn("Documented control", text)
        self.assertNotIn("Pass as provenance control", text)
        self.assertIn("G5–G7 remain deferred", text)
        self.assertNotIn("merge pending", text.lower())
        self.assertIn("counting-as-volume interpretation are explicitly supplied", text)
        self.assertIn(
            "In §IV.C, the decoherence functional is constructed from an action and an initial density matrix",
            self.source,
        )
        self.assertIn(
            "orthocomplementation on orthoclosed subsets returns after two applications",
            text,
        )
        for control in (
            "Antichain causal-set control",
            "Constant-path control",
            "Empty-orthogonality control",
            "Inequality-orthogonality control",
            "RCDS-004 is not imported",
            "RCDS-007 is not imported",
        ):
            self.assertIn(control, text)
        crosswalk = self.source.split("### Initial G1–G4/G8 crosswalk", 1)[1].split(
            "No route passes adapted G3", 1
        )[0]
        expected = {
            "A1 causal set": ("Documented control", "Open", "Open", "Documented distinction", "Known primary control"),
            "A2 parameterized histories": (
                "Documented control", "Documented control", "Open", "Documented distinction", "Known primary control"
            ),
            "A3 bare orthoset": ("Documented control", "Open", "Open", "Documented distinction", "Known primary control"),
        }
        rows = {}
        for line in crosswalk.splitlines():
            if not line.startswith("| A"):
                continue
            cells = [cell.strip() for cell in line.strip("|").split("|")]
            rows[cells[0]] = tuple(re.search(
                r"\*\*(Documented control|Open|Documented distinction|Known primary control)", cell
            ).group(1) for cell in cells[1:])
        self.assertEqual(expected, rows)

    def test_citations_and_internal_links(self) -> None:
        references = (self.out / "references.html").read_text(encoding="utf-8")
        for key in ("bombelli1987causalset", "hartle1995spacetime", "vetterlein2022orthosets"):
            self.assertIn(f'id="{key}"', references)
        hartle = re.search(r'<li id="hartle1995spacetime">(.*?)</li>', references, re.S).group(1)
        self.assertIn("Spacetime Quantum Mechanics and the Quantum Mechanics of Spacetime", hartle)
        self.assertIn("https://arxiv.org/abs/gr-qc/9304006v3", hartle)
        self.assertIn("(1995)", hartle)
        assert_internal_links_resolve(self, self.out, self.PAGE)


class Rcds010Phase0BTests(unittest.TestCase):
    """Issue #255: provisional vocabulary and ledger, without a target or activation."""

    PAGE = "docs/rcds-010-preliminary-definitions.html"
    ANCHOR = "phase-0b-temporal-structure-and-polarity-vocabulary-and-primitive-ledger-issue-255"
    ROUTES = [
        "A1 causal set", "A1 faithful-embedding comparison", "A2 generalized-theory level",
        "A2 parameterized histories", "A3 bare orthoset", "A3 lattice-first orthocomplementation",
        "A3 conditional representation",
    ]
    CONTROLS = {
        "Conventional supplied-time control": ("Fail", "N/A", "Fail", "Fail", "N/A"),
        "Static ordered-history control (a)": ("Fail", "Fail", "Fail", "N/A", "N/A"),
        "Static ordered-history control (b)": ("Open", "Open", "Open", "Open", "N/A"),
        "Polarity-free control (a)": ("Pass", "N/A", "N/A", "N/A", "N/A"),
        "Polarity-free control (b)": ("Open", "N/A", "Open", "N/A", "N/A"),
        "Duality-without-time control": ("Fail", "N/A", "Fail", "Fail", "N/A"),
        "Label-swap/arbitrary-encoding control": ("Fail", "Fail", "Fail", "N/A", "N/A"),
        "Recurrence control": ("Fail", "N/A", "Fail", "Fail", "N/A"),
        "External-coupling control": ("Fail", "N/A", "Fail", "N/A", "N/A"),
        "Antichain causal-set control": ("N/A", "N/A", "Fail", "N/A", "N/A"),
        "Constant-path control": ("N/A", "N/A", "Fail", "Fail", "N/A"),
        "Empty-orthogonality control": ("N/A", "N/A", "Fail", "N/A", "N/A"),
        "Inequality-orthogonality control": ("N/A", "N/A", "Fail", "N/A", "N/A"),
    }

    @classmethod
    def setUpClass(cls) -> None:
        cls.repo = Path(__file__).resolve().parents[2]
        cls.out = Path(tempfile.mkdtemp()).resolve() / "_site"
        cls.addClassCleanup(shutil.rmtree, cls.out.parent)
        b.build(cls.repo, cls.out)
        cls.html = (cls.out / cls.PAGE).read_text(encoding="utf-8")
        source = (cls.repo / "docs" / "rcds-010-preliminary-definitions.md").read_text(encoding="utf-8")
        cls.history, supplement = source.split("## Phase 0B —", 1)
        cls.source = supplement.split("## Phase 0C —", 1)[0]
        phase = cls.html.split(f'id="{cls.ANCHOR}"', 1)[1].split('id="phase-0c-', 1)[0]
        cls.phase = " ".join(phase.split())

    def rows_for(self, first: str, last: str) -> list[list[str]]:
        """Return the body rows of the one supplement table with these outer headers."""
        matches = []
        for table in re.findall(r"<table\b[^>]*>.*?</table>", self.phase, re.S):
            headers = re.findall(r"<th\b[^>]*>(.*?)</th>", table, re.S)
            if (headers[0], headers[-1]) == (first, last):
                matches.append((headers, table))
        self.assertEqual(1, len(matches), (first, last))
        headers, table = matches[0]
        rows = [
            cells for row in re.findall(r"<tr\b[^>]*>(.*?)</tr>", table, re.S)
            if (cells := re.findall(r"<td\b[^>]*>(.*?)</td>", row, re.S))
        ]
        for row in rows:
            self.assertEqual(len(headers), len(row), row[0])
            for cell in row:
                self.assertTrue(cell.strip(), row[0])
        return rows

    def test_lifecycle_and_navigation(self) -> None:
        self.assertEqual(1, self.html.count(f'id="{self.ANCHOR}"'))
        self.assertIn(
            "Lifecycle: Planned, literature and definition audit only. Review: not independently reviewed.",
            self.phase,
        )
        self.assertIn("44ff382ac3744d3eadba74c57ad39c17c28a87e8", self.phase)
        self.assertFalse((self.out / "docs" / "investigations" / "RCDS-010.html").exists())
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        rows = re.findall(r"<tr\b[^>]*>\s*<td\b[^>]*>RCDS-010</td>.*?</tr>", status, re.S)
        self.assertEqual(2, len(rows))
        for row in rows:
            self.assertIn("Planned (lifecycle); not independently reviewed (review status)", row)
        self.assertIn(f'href="{self.PAGE}#{self.ANCHOR}"', status)
        self.assertIn("At the Phase 0A disposition, Phase 0B (", status)
        for name in ("research-status.html", "index.html", "docs/investigations/index.html"):
            text = (self.out / name).read_text(encoding="utf-8")
            self.assertIn("planning deliverables are complete through Phase 0E", text)
            self.assertIn("not mathematical validation", text)
            self.assertNotIn("Phase 0A only", text)
        changelog = (self.out / "changelog.html").read_text(encoding="utf-8")
        self.assertIn("RCDS-010 Phase 0B (issue #255)", changelog)

    def test_phase_0a_record_is_preserved(self) -> None:
        self.assertIn("has not begun. It requires the merged Phase 0A record", self.history)
        self.assertIn("**Documented control:**", self.history)
        self.assertNotIn("#256) as unresolved", self.history)

    def test_typed_alternatives(self) -> None:
        self.assertEqual(
            ["TS1 order", "TS2 causal relation", "TS3 additive ordered duration", "TS4 parameter",
             "TS5 history structure", "TS0 none"],
            [row[0] for row in self.rows_for("Kind", "Occurrence and classification")],
        )
        self.assertEqual(
            ["Supplied", "Constructed", "Uniquely characterized", "Invariant", "Choice-dependent", "Unresolved"],
            [row[0] for row in self.rows_for("Provenance status", "What it does not show")],
        )
        self.assertEqual(
            ["PO1 opposition relation", "PO2 point involution", "PO3 orthocomplementation",
             "PO4 relative complement", "PO5 two-sided decomposition", "PO6 order reversal"],
            [row[0] for row in self.rows_for("Type", "Notes and classification")],
        )
        self.assertEqual(
            ["Configuration space", "State space", "Admissibility predicate", "Vantage",
             "Accessible region or configuration assignment", "Membership rule"],
            [row[0] for row in self.rows_for("Term", "Classification")],
        )
        for flag in (
            "They are not presumed equivalent, and none is selected",
            "No clock or global time outside", "Being a component of a tuple is not evidence of being intrinsic",
            "passing it proves nothing", "It is not itself an identification",
            "is not isomorphic to its dual", "may be supplied or constructed",
            "Group actions must be declared", "Where these are missing", "Not a metric",
            "Listing the values that a stated rule produces is not a lookup",
            "does not fail merely because the output can be recovered from it",
            "would make E5 pass automatically", "this only restates admissibility",
            "is already the set of <em>admissible</em> vantages", "A failure is recorded against the declared",
            "is never evidence of derivation from",
            "it is choice-dependent, not determined", "A function constant by definition is degenerate",
            "Completion refers to these documents only and is not mathematical validation",
            "Four kinds of variation", "E1 lookup", "E2 quotation", "E3 readout",
            "E4 selector", "E5 non-equivariance", "Neither implies the other",
            "Non-determination, even in both directions, does not give independence",
            "every implication above holds vacuously", "an admissible choice is not agency or freedom",
        ):
            self.assertIn(flag, self.phase)
        for formula in (
            r"\Theta=(C;\text{data};\text{laws})", r"\mathcal H\subseteq Q^{I}", r"F=c(B,K)",
            r"P\circ P=\mathrm{id}_U", r"\alpha_B:\Gamma\to\{0,1\}", r"A:V\to\mathcal P(W)",
            r"p:I\to\Gamma$", r"$p(i)\in\Gamma_{\mathrm{adm}}$", r"((U,\le),\theta)",
            r"$\{1,2\}^\perp=\varnothing$", r"A(g\cdot v)=g\cdot A(v)",
        ):
            self.assertIn(formula, self.source)

    def test_ledger_is_complete_and_route_keyed(self) -> None:
        # Controls with two claims, (a) and (b), share one ledger row.
        controls = list(dict.fromkeys(re.sub(r" \([ab]\)$", "", name) for name in self.CONTROLS))
        names = self.ROUTES + controls
        # Every control named in Phase 0A must have a ledger row.
        phase_0a = re.findall(r"^- \*\*(.+? control):\*\*", self.history, re.M)
        self.assertEqual(phase_0a, controls)
        data = self.rows_for("Route or control", "Polarity and role conventions")
        provenance = self.rows_for("Route or control", "Evidence")
        self.assertEqual(names, [row[0] for row in data])
        self.assertEqual(names, [row[0] for row in provenance])
        for row in provenance[:len(self.ROUTES)]:
            self.assertTrue(row[-1].startswith("S: A"), row[0])
        unread = self.rows_for("Source item", "Consequence here")
        self.assertEqual(4, len(unread))
        self.assertIn("Ganter–Wille", unread[0][0])
        self.assertIn("not reopened", unread[0][1])
        self.assertIn("Unread data are not recorded as absent", self.phase)

    def test_gate_verdicts_are_consistent(self) -> None:
        def verdicts(cells: list[str]) -> tuple[str, ...]:
            return tuple(re.match(r"Pass|Fail|Open|N/A", cell).group() for cell in cells)

        gates = self.rows_for("Gate", "State after Phase 0B")
        self.assertEqual([f"G{n}" for n in range(1, 9)], [row[0] for row in gates])
        for row in gates[4:7]:
            self.assertTrue(row[2].startswith("Open"), row[0])
        routes = self.rows_for("Route", "Needed to pass G2 and G3")
        self.assertEqual(self.ROUTES, [row[0] for row in routes])
        for row in routes:
            self.assertEqual(("Open", "Open", "Open", "Pass", "Pass"), verdicts(row[1:6]), row[0])
        controls = self.rows_for("Control", "G8")
        self.assertEqual(self.CONTROLS, {row[0]: verdicts(row[2:]) for row in controls})
        for flag in (
            "A verdict belongs to the <em>stated claim</em>", "it is never a pass",
            "Primitive time is permitted", "are not transferred",
        ):
            self.assertIn(flag, self.phase.replace("<i>", "<em>").replace("</i>", "</em>"))

    def test_stopping_point_and_links(self) -> None:
        for flag in (
            "not an impossibility result", "Phase 0C has not begun", "merge alone does not begin it",
            "No candidate is determined or constructed", "No common category, investigation-specific endofunctor",
            "No new primary work, edition or route was opened", "was not reread",
            "This supplement is not independent mathematical or literature review", "Anthropic Claude",
        ):
            self.assertIn(flag, self.phase)
        assert_internal_links_resolve(self, self.out, self.PAGE)
        assert_internal_links_resolve(self, self.out, "research-status.html")


class Rcds010Phase0CTests(unittest.TestCase):
    """Issue #256: polarity and determination audit, without a target or activation."""

    PAGE = "docs/rcds-010-preliminary-definitions.html"
    ANCHOR = "phase-0c-polarity-configuration-determination-and-anti-encoding-audit-issue-256"
    # Named target: verdicts at G1, G2, G3, G4 and G8.
    TARGETS = {
        "A1 causal set": ("Pass", "Open", "Fail", "Pass", "Pass"),
        "A1 faithful-embedding comparison (a)": ("Open", "Open", "Open", "Pass", "Pass"),
        "A1 faithful-embedding comparison (b)": ("Open", "Open", "Open", "Pass", "Pass"),
        "A2 generalized-theory level": ("Pass", "Open", "Open", "Pass", "Pass"),
        "A2 parameterized histories (a)": ("Open", "Open", "Open", "Pass", "Pass"),
        "A2 parameterized histories (b)": ("Pass", "Fail", "Fail", "Pass", "Pass"),
        "A3 bare orthoset": ("Pass", "Open", "Open", "Pass", "Pass"),
        "A3 lattice-first orthocomplementation": ("Pass", "Open", "Fail", "Pass", "Pass"),
        "A3 conditional representation (a)": ("Pass", "Open", "Fail", "Pass", "Pass"),
        "A3 conditional representation (b)": ("Pass", "Open", "Fail", "Pass", "Pass"),
    }

    @classmethod
    def setUpClass(cls) -> None:
        cls.repo = Path(__file__).resolve().parents[2]
        cls.out = Path(tempfile.mkdtemp()).resolve() / "_site"
        cls.addClassCleanup(shutil.rmtree, cls.out.parent)
        b.build(cls.repo, cls.out)
        cls.html = (cls.out / cls.PAGE).read_text(encoding="utf-8")
        source = (cls.repo / "docs" / "rcds-010-preliminary-definitions.md").read_text(encoding="utf-8")
        cls.history, supplement = source.split("## Phase 0C —", 1)
        cls.source = supplement.split("## Phase 0D —", 1)[0]
        phase = cls.html.split(f'id="{cls.ANCHOR}"', 1)[1].split('id="phase-0d-', 1)[0]
        cls.phase = " ".join(phase.split())

    def rows_for(self, first: str, last: str) -> list[list[str]]:
        """Return the body rows of the one supplement table with these outer headers."""
        matches = []
        for table in re.findall(r"<table\b[^>]*>.*?</table>", self.phase, re.S):
            headers = re.findall(r"<th\b[^>]*>(.*?)</th>", table, re.S)
            if (headers[0], headers[-1]) == (first, last):
                matches.append((headers, table))
        self.assertEqual(1, len(matches), (first, last))
        headers, table = matches[0]
        rows = [
            cells for row in re.findall(r"<tr\b[^>]*>(.*?)</tr>", table, re.S)
            if (cells := re.findall(r"<td\b[^>]*>(.*?)</td>", row, re.S))
        ]
        for row in rows:
            self.assertEqual(len(headers), len(row), row[0])
            for cell in row:
                self.assertTrue(cell.strip(), row[0])
        return rows

    def test_lifecycle_and_navigation(self) -> None:
        self.assertEqual(1, self.html.count(f'id="{self.ANCHOR}"'))
        self.assertIn(
            "Lifecycle: Planned, literature and definition audit only. Review: not independently reviewed.",
            self.phase,
        )
        self.assertIn("b39ecee4192bad7b7c7dbeb30be3313b2944e223", self.phase)
        self.assertFalse((self.out / "docs" / "investigations" / "RCDS-010.html").exists())
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        rows = re.findall(r"<tr\b[^>]*>\s*<td\b[^>]*>RCDS-010</td>.*?</tr>", status, re.S)
        self.assertEqual(2, len(rows))
        for row in rows:
            self.assertIn("Planned (lifecycle); not independently reviewed (review status)", row)
        self.assertIn(f'href="{self.PAGE}#{self.ANCHOR}"', status)
        self.assertIn("At the Phase 0B disposition, Phase 0C (", status)
        changelog = (self.out / "changelog.html").read_text(encoding="utf-8")
        self.assertIn("RCDS-010 Phase 0C (issue #256)", changelog)

    def test_earlier_phases_are_preserved(self) -> None:
        self.assertIn("Phase 0C has not begun. It requires this supplement's pull request to merge", self.history)
        self.assertIn("| Route | G1 | G2 | G3 | G4 | G8 | Needed to pass G2 and G3 |", self.history)

    def test_every_route_has_a_named_target(self) -> None:
        targets = self.rows_for("Route and target", "Target compared with input")
        self.assertEqual(list(self.TARGETS), [row[0] for row in targets])
        self.assertEqual(
            Rcds010Phase0BTests.ROUTES,
            list(dict.fromkeys(re.sub(r" \([ab]\)$", "", name) for name in self.TARGETS)),
        )
        for row in targets:
            self.assertRegex(row[3], r"\b[SL]: ", row[0])
        findings = self.rows_for("Route and target", "Basis")
        self.assertEqual(list(self.TARGETS), [row[0] for row in findings])

    def test_gate_verdicts_are_consistent(self) -> None:
        rows = self.rows_for("Route and target", "G8 (0C)")
        verdicts = {
            row[0]: tuple(re.match(r"Pass|Fail|Open|N/A", cell).group() for cell in row[1:]) for row in rows
        }
        self.assertEqual(self.TARGETS, verdicts)
        # The prose counts must agree with the G3 column.
        g3 = [cells[2] for cells in self.TARGETS.values()]
        self.assertEqual((5, 5), (g3.count("Fail"), g3.count("Open")))
        for flag in (
            "Of the ten named targets, five fail G3 and five stay Open there",
            "All seven routes therefore stay Open at G1, G2 and G3",
            "a Pass for that narrow question, not for the RCDS-010 hypothesis",
            "The Phase 0B control verdicts are unchanged",
        ):
            self.assertIn(flag, self.phase)

    def test_audit_tables_and_distinctions(self) -> None:
        for first, last, names in (
            ("Notion", "What it does not give",
             ["Existence", "Uniqueness", "Uniqueness up to equivalence", "Explicit rule", "Invariance or equivariance", "Invariant family"]),
            ("Finding", "Consequence", ["Contained", "Not used", None, "Unresolved"]),
            ("Comparator", "A3 routes",
             ["Supplied time without opposition", "Same time, side labels exchanged or removed",
              "Separately coupled structures", "Complete history encoded as data", "Externally selected path"]),
            ("Mechanism", "Disposition",
             ["Arbitrary label or selector", "Supplied dynamics or path", "Orientation by relabeling",
              "External meta-time", "Circular definition", "Nonunique output", "Degeneracy",
              "Finite or stabilizing cases", "Unread source assumptions"]),
        ):
            rows = [row[0] for row in self.rows_for(first, last)]
            self.assertEqual(len(names), len(rows), first)
            for expected, actual in zip(names, rows):
                if expected is not None:  # The remaining cell contains rendered mathematics.
                    self.assertEqual(expected, actual)
        self.assertEqual(9, len(self.rows_for("Structure", "Status")))
        for flag in (
            "it is trivial when", "Recurrence does not exclude an independent chain",
            "is required of a target that is a configuration assignment or a relation among configurations",
            "A determined opposition must not be asked to pass the pair test",
            "Not having a construction does not make", "is not evidence of dependence on an opposition",
            "nothing here reconstructs a manifold from a locally finite causal set",
            "Bare existence is trivial for the A2 family", "Direction is not produced by exchange alone",
            "Each row states its own", "partial dependence", "It is not a pair with the same",
            "for example a coupling or a marked element of",
        ):
            self.assertIn(flag, self.phase)

    def test_source_limits_stopping_point_and_links(self) -> None:
        for flag in (
            "No new primary work, edition or route was opened for evidence", "displayed pp. 52–55",
            "outside the Phase 0A locators", "The maintainer confirmed this section and page locator",
            "That confirms the locator, not the source's arguments", "nothing here is credited to it",
            "The web text shows no printed page numbers",
            "not an impossibility result", "Phase 0D has not begun", "merge alone does not begin it",
            "These are planning criteria, not proof obligations", "Anthropic Claude",
            "This supplement is not independent mathematical or literature review",
        ):
            self.assertIn(flag, self.phase)
        for name in (self.PAGE, "research-status.html", "index.html"):
            assert_internal_links_resolve(self, self.out, name)


class Rcds010Phase0DTests(unittest.TestCase):
    """Issue #257: vantage, choice and reading audit, without a clock, path or activation."""

    PAGE = "docs/rcds-010-preliminary-definitions.html"
    ANCHOR = "phase-0d-relational-vantages-admissible-choices-and-temporal-readings-issue-257"
    # Route: verdicts at G5, G6 and G7.
    ROUTES = {
        "A1 causal set": ("Open", "Open", "Open"),
        "A1 faithful-embedding comparison": ("Open", "Open", "Open"),
        "A2 generalized-theory level": ("Open", "N/A", "Open"),
        "A2 parameterized histories": ("Open", "Open", "Open"),
        "A3 bare orthoset": ("Open", "N/A", "Open"),
        "A3 lattice-first orthocomplementation": ("Open", "N/A", "Open"),
        "A3 conditional representation": ("Open", "N/A", "Open"),
    }

    @classmethod
    def setUpClass(cls) -> None:
        cls.repo = Path(__file__).resolve().parents[2]
        cls.out = Path(tempfile.mkdtemp()).resolve() / "_site"
        cls.addClassCleanup(shutil.rmtree, cls.out.parent)
        b.build(cls.repo, cls.out)
        cls.html = (cls.out / cls.PAGE).read_text(encoding="utf-8")
        source = (cls.repo / "docs" / "rcds-010-preliminary-definitions.md").read_text(encoding="utf-8")
        cls.history, supplement = source.split("## Phase 0D —", 1)
        cls.source = supplement.split("## Phase 0E —", 1)[0]
        phase = cls.html.split(f'id="{cls.ANCHOR}"', 1)[1].split('id="phase-0e-', 1)[0]
        cls.phase = " ".join(phase.split())

    def rows_for(self, first: str, last: str) -> list[list[str]]:
        """Return the body rows of the one supplement table with these outer headers."""
        matches = []
        for table in re.findall(r"<table\b[^>]*>.*?</table>", self.phase, re.S):
            headers = re.findall(r"<th\b[^>]*>(.*?)</th>", table, re.S)
            if (headers[0], headers[-1]) == (first, last):
                matches.append((headers, table))
        self.assertEqual(1, len(matches), (first, last))
        headers, table = matches[0]
        rows = [
            cells for row in re.findall(r"<tr\b[^>]*>(.*?)</tr>", table, re.S)
            if (cells := re.findall(r"<td\b[^>]*>(.*?)</td>", row, re.S))
        ]
        for row in rows:
            self.assertEqual(len(headers), len(row), row[0])
            for cell in row:
                self.assertTrue(cell.strip(), row[0])
        return rows

    @staticmethod
    def verdict(cell: str) -> str:
        return re.match(r"Pass|Fail|Open|N/A", cell).group()

    def test_lifecycle_and_navigation(self) -> None:
        self.assertEqual(1, self.html.count(f'id="{self.ANCHOR}"'))
        self.assertIn(
            "Lifecycle: Planned, literature and definition audit only. Review: not independently reviewed.",
            self.phase,
        )
        self.assertIn("7e3dcb4f2ecb1a0cdd74b8125a43ed2c6165e8c4", self.phase)
        self.assertFalse((self.out / "docs" / "investigations" / "RCDS-010.html").exists())
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        rows = re.findall(r"<tr\b[^>]*>\s*<td\b[^>]*>RCDS-010</td>.*?</tr>", status, re.S)
        self.assertEqual(2, len(rows))
        for row in rows:
            self.assertIn("Planned (lifecycle); not independently reviewed (review status)", row)
        self.assertIn(f'href="{self.PAGE}#{self.ANCHOR}"', status)
        self.assertIn("At the Phase 0C disposition, Phase 0D (", status)
        changelog = (self.out / "changelog.html").read_text(encoding="utf-8")
        self.assertIn("RCDS-010 Phase 0D (issue #257)", changelog)

    def test_earlier_phases_are_preserved(self) -> None:
        self.assertIn("Phase 0D has not begun. It requires this supplement's pull request to merge", self.history)
        self.assertIn("| Route and target | G1 (0C) | G2 (0C) | G3 (0C) | G4 (0C) | G8 (0C) |", self.history)

    def test_every_route_is_covered_and_verdicts_agree(self) -> None:
        self.assertEqual(Rcds010Phase0BTests.ROUTES, list(self.ROUTES))
        rows = self.rows_for("Route", "Unresolved hypothesis")
        self.assertEqual(self.ROUTES, {row[0]: tuple(map(self.verdict, row[1:4])) for row in rows})
        for row in rows:
            self.assertTrue(row[4].startswith("S: "), row[0])
        ledger = self.rows_for("Route", "Path or direction chosen externally?")
        self.assertEqual(list(self.ROUTES), [row[0] for row in ledger])
        for first, last in (
            ("Route and comparison", "Assumptions"),
            ("Route and reading", "Re-expression or sourced addition?"),
        ):
            names = [re.sub(r"(?: \([abc]\))?(?:: .*)?$", "", row[0]) for row in self.rows_for(first, last)]
            self.assertEqual(list(self.ROUTES), list(dict.fromkeys(names)), first)
        # The prose summary must agree with the table.
        for flag in (
            "No route passes G5, G6 or G7", "G5 and G7 are Open for all seven",
            "G6 is Open for the two A1 routes and the A2 parameterized histories, and N/A for the A2 generalized-theory level "
            "and the three A3 routes",
            "None of G1–G4 or G8 changes",
        ):
            self.assertIn(flag, self.phase)

    def test_audited_claims_keep_their_verdicts(self) -> None:
        rows = self.rows_for("Claim", "Effect on G1–G4")
        self.assertEqual(
            [
                ("Fail", "N/A", "N/A"), ("Fail", "N/A", "N/A"), ("Fail", "Fail", "N/A"),
                ("N/A", "Pass", "N/A"), ("N/A", "Fail", "N/A"), ("N/A", "Fail", "N/A"),
                ("N/A", "Open", "N/A"), ("N/A", "Fail", "N/A"), ("N/A", "N/A", "Fail"),
                ("Open", "Open", "N/A"),
            ],
            [tuple(map(self.verdict, row[1:4])) for row in rows],
        )

    def test_protocol_tables_and_distinctions(self) -> None:
        for first, last, names in (
            ("Control", "Limit", ["RCDS-007", "RCDS-008", "RCDS-009"]),
            ("Object", "What it does not give",
             ["Fixed global history", "Family of admissible configurations", "Chosen member or path",
              "Static accessible region", "Sequence of vantage changes"]),
            ("Ingredient", "What it leaves open",
             ["Admissibility predicate", "Selector", "Measure or weights", "Initial or boundary condition",
              "Dynamics", "State"]),
            ("Reading type", "Limits", ["Deterministic", "Set-valued", "Probability-valued"]),
            ("Property", "Does not follow from it",
             ["Preservation (monotone)", "Strict preservation", "Reflection", "Strict reflection",
              "Injectivity", "Reversal", "Repetition", "Periodicity"]),
            ("Provenance of the winding number", "Consequence",
             ["External", "Another subsystem", "Derived", "Stipulated"]),
            ("Term", "Status here",
             ["Accessible subset", "Relative complement", "Inaccessible region", "Observational equivalence",
              "Kernel", "Causal boundary", "Physical horizon"]),
        ):
            self.assertEqual(names, [row[0] for row in self.rows_for(first, last)], first)
        for flag in (
            "None is an act, a free decision or a causal process", "Weighting alternatives does not choose one",
            "On a chain, strict preservation gives injectivity and reflection",
            "This does not extend to incomparable elements", "A monotone periodic reading is constant",
            "Compatibility alone gives none of the listed properties", "Preserved structure is not physical invariance",
            "it is not evidence for objectivity", "None is a justified vantage set",
            "it is neither always sufficient nor the only possibility",
            "An index is not temporal merely because it is ordered", "A path is not thereby",
            "compatibility is N/A there, not tested", "A comparison is not automatically a symmetry",
            "their gate verdicts answer a different question and are not transferred",
            "Neither implies that something is physically hidden, destroyed or beyond a horizon",
        ):
            self.assertIn(flag, self.phase)

    def test_source_limits_stopping_point_and_links(self) -> None:
        pinned = "https://github.com/cdcavell/RCDS/blob/e827029014fe5766025e5d17b4d353a279840339/docs/"
        for record in (
            "investigations/RCDS-007.md", "rcds-008-preliminary-definitions.md", "rcds-009-preliminary-definitions.md",
        ):
            self.assertIn(f"]({pinned}{record})", self.source)
        for flag in (
            "No new source, edition or route was opened for this phase", "None supports a verdict on a route",
            "Ganter–Wille book access remains unresolved", "It is not used as evidence",
            "not an impossibility result", "Phase 0E has not begun", "merge alone does not begin it",
            "Anthropic Claude", "This supplement is not independent mathematical or literature review",
        ):
            self.assertIn(flag, self.phase)
        for name in (self.PAGE, "research-status.html", "index.html"):
            assert_internal_links_resolve(self, self.out, name)


class Rcds010Phase0ETests(unittest.TestCase):
    """Issue #258: compatibility audit and decision packet, written while the decision was pending."""

    PAGE = "docs/rcds-010-preliminary-definitions.html"
    ANCHOR = "phase-0e-rcds-compatibility-literature-synthesis-and-bounded-decision-packet-issue-258"

    @classmethod
    def setUpClass(cls) -> None:
        cls.repo = Path(__file__).resolve().parents[2]
        cls.out = Path(tempfile.mkdtemp()).resolve() / "_site"
        cls.addClassCleanup(shutil.rmtree, cls.out.parent)
        b.build(cls.repo, cls.out)
        cls.html = (cls.out / cls.PAGE).read_text(encoding="utf-8")
        source = (cls.repo / "docs" / "rcds-010-preliminary-definitions.md").read_text(encoding="utf-8")
        cls.history, supplement = source.split("## Phase 0E —", 1)
        cls.source = supplement.split("## Maintainer decision:", 1)[0]
        phase = cls.html.split(f'id="{cls.ANCHOR}"', 1)[1].split('id="maintainer-decision-', 1)[0]
        cls.phase = " ".join(phase.split())

    # The table reader is the same for every phase; it reads self.phase.
    rows_for = Rcds010Phase0DTests.rows_for

    def test_lifecycle_and_navigation(self) -> None:
        self.assertEqual(1, self.html.count(f'id="{self.ANCHOR}"'))
        self.assertIn(
            "Lifecycle: Planned, literature and definition audit only. Review: not independently reviewed. "
            "Disposition: decision pending.",
            self.phase,
        )
        self.assertFalse((self.out / "docs" / "investigations" / "RCDS-010.html").exists())
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        rows = re.findall(r"<tr\b[^>]*>\s*<td\b[^>]*>RCDS-010</td>.*?</tr>", status, re.S)
        self.assertEqual(2, len(rows))
        for row in rows:
            self.assertIn("Planned (lifecycle); not independently reviewed (review status)", row)
        self.assertIn(f'href="{self.PAGE}#{self.ANCHOR}"', status)
        self.assertIn("At the Phase 0D disposition, Phase 0E (", status)
        self.assertIn("the recommendation was not approved, and no disposition was recorded", status)
        changelog = (self.out / "changelog.html").read_text(encoding="utf-8")
        self.assertIn("RCDS-010 Phase 0E (issue #258)", changelog)

    def test_earlier_phases_are_preserved_and_pinned(self) -> None:
        self.assertIn("Phase 0E has not begun. It requires this supplement's pull request to merge", self.history)
        for issue, pull, commit in (
            (254, 260, "44ff382ac3744d3eadba74c57ad39c17c28a87e8"),
            (255, 261, "b39ecee4192bad7b7c7dbeb30be3313b2944e223"),
            (256, 262, "7e3dcb4f2ecb1a0cdd74b8125a43ed2c6165e8c4"),
            (257, 263, "123baf97a91104cdfd74d9422e64f87231b46b90"),
        ):
            row = next(line for line in self.source.splitlines() if f"/pull/{pull}), [`{commit}`]" in line)
            self.assertIn(f"/issues/{issue})", row)
            self.assertIn(f"/blob/{commit}/docs/rcds-010-preliminary-definitions.md)", row)
        pinned = "https://github.com/cdcavell/RCDS/blob/e827029014fe5766025e5d17b4d353a279840339/docs/investigations/"
        for number in range(1, 8):
            self.assertIn(f"[RCDS-00{number}]({pinned}RCDS-00{number}.md)", self.source)
        self.assertIn("This packet cannot contain its own merge commit", self.phase)

    def test_synthesis_carries_every_verdict_forward(self) -> None:
        """The matrix must equal the Phase 0B (G1-G4, G8) and Phase 0D (G5-G7) tables."""
        def table(text: str, header: str) -> dict[str, list[str]]:
            lines = text.split(header, 1)[1].splitlines()[2:]
            rows = {}
            for line in lines:
                if not line.startswith("|"):
                    break
                name, *cells = [cell.strip() for cell in line.strip("|").split(" | ")]
                rows[name] = [match.group() if (match := re.match(r"Pass|Fail|Open|N/A", c)) else c for c in cells]
            return rows

        first = table(self.history, "| Route | G1 | G2 | G3 | G4 | G8 | Needed to pass G2 and G3 |")
        later = table(self.history, "| Route | G5 (0D) | G6 (0D) | G7 (0D) | Checked evidence | Unresolved hypothesis |")
        expected = {name: first[name][:4] + later[name][:3] + [first[name][4]] for name in Rcds010Phase0BTests.ROUTES}
        self.assertEqual(expected, {row[0]: row[1:] for row in self.rows_for("Route", "G8")})
        gates = self.rows_for("Gate", "Why the verdict stands")
        self.assertEqual([f"G{n}" for n in range(1, 9)], [row[0] for row in gates])
        for row, start in zip(gates, ("Open for all seven", "Open for all seven", "Open for all seven routes",
                                      "Pass for all seven", "Open for all seven", "Open for three routes",
                                      "Open for all seven", "Pass for all seven")):
            self.assertTrue(row[4].startswith(f"<strong>{start}"), row[0])
        self.assertEqual(Rcds010Phase0BTests.ROUTES, [row[0] for row in self.rows_for("Route", "Not supplied")])
        still_open = [name for name, verdict in Rcds010Phase0CTests.TARGETS.items() if verdict[2] == "Open"]
        self.assertEqual(still_open, [row[0] for row in self.rows_for("Open target", "Why it is not proposed")])

    def test_compatibility_and_earlier_outcomes(self) -> None:
        rows = {row[0]: row[4] for row in self.rows_for("Programme aim", "Assessment")}
        self.assertEqual(
            ["Working question", "Recursive causal structure", "Self-similarity", "Fixed points", "Causal order",
             "Differentiation", "Observation", "Relational time", "Categories and morphisms"],
            list(rows),
        )
        for name in ("Causal order", "Observation", "Relational time"):
            self.assertEqual("Conditional", rows[name])
        for name in ("Self-similarity", "Fixed points", "Differentiation"):
            self.assertTrue(rows[name].startswith("No material fit identified"), name)
        self.assertEqual(3, len(self.rows_for("Record", "Does not imply for RCDS-010")))
        for flag in (
            "no outcome is imported as established", "This is not a proof that none could be built",
            "compatibility is Open, with conditional contacts and no established fit",
            "None of these establishes that time is fundamental", "a C0 for RCDS-010 would not support the claim that time is emergent",
            "Assumed time still cannot pass a claim of derived time", "remains a label or a map and is not a mechanism",
        ):
            self.assertIn(flag, self.phase)

    def test_recommendation_is_not_a_decision(self) -> None:
        options = self.rows_for("Option in #259", "Assessment")
        self.assertEqual(["1", "2", "3", "4", "5"], [row[0][0] for row in options])
        self.assertEqual([True] + [False] * 4, ["<strong>Recommended</strong>" in row[3] for row in options])
        self.assertEqual(
            [f"R{n}" for n in range(1, 11)],
            [row[0].split()[0] for row in self.rows_for("Requirement", "State in the audited material")],
        )
        for flag in (
            "Recommendation: option 1, C0. Not yet approved; decision pending", "not an impossibility result",
            "No option is authorized by this packet", "Stop rule.", "Criteria for reconsideration.",
            "it selects nothing", "not a set of proof obligations", "Merge alone selects nothing",
            "does not replace the source", "would first need a separately authorized change of this requirement",
            "Whether the unread material bears on it is unresolved",
            "in order to rescue the same claim", "that state what is held fixed and what varies",
            "The A3 printed page numbers, carried from Phase 0A and not rechecked",
            "none is stated as such a joint output", "so it is an endofunctor of that poset",
            "no C0, deferral, retirement, target or separate-project disposition is recorded for RCDS-010 yet",
        ):
            self.assertIn(flag, self.phase)

    def test_source_limits_and_links(self) -> None:
        for flag in (
            "No source was opened, searched for or reread in this phase", "Ganter–Wille, both editions",
            "Still unresolved.", "no RCDS-010 verdict depends on it", "Anthropic Claude",
            "This supplement is not independent mathematical or literature review",
        ):
            self.assertIn(flag, self.phase)
        for name in (self.PAGE, "research-status.html", "index.html"):
            assert_internal_links_resolve(self, self.out, name)


class Rcds010DecisionTests(unittest.TestCase):
    """Issue #259: the maintainer's C0 disposition, pinned to the merged Phase 0E packet."""

    PAGE = "docs/rcds-010-preliminary-definitions.html"
    ANCHOR = "maintainer-decision-c0-no-suitable-bounded-target-issue-259"
    PACKET = "329e0dca1a4f6e2f619b7e2f92e765fb39543056"

    @classmethod
    def setUpClass(cls) -> None:
        cls.repo = Path(__file__).resolve().parents[2]
        cls.out = Path(tempfile.mkdtemp()).resolve() / "_site"
        cls.addClassCleanup(shutil.rmtree, cls.out.parent)
        b.build(cls.repo, cls.out)
        cls.html = (cls.out / cls.PAGE).read_text(encoding="utf-8")
        source = (cls.repo / "docs" / "rcds-010-preliminary-definitions.md").read_text(encoding="utf-8")
        cls.history, cls.source = source.split("## Maintainer decision:", 1)
        decision = cls.html.split(f'id="{cls.ANCHOR}"', 1)[1].split("</article>", 1)[0]
        cls.decision = " ".join(decision.split())

    def test_decision_status_and_navigation(self) -> None:
        self.assertEqual(1, self.html.count(f'id="{self.ANCHOR}"'))
        for flag in (
            "Lifecycle:</strong> Planned.", "Review:</strong> not independently reviewed.",
            "option 1 of", "C0, no suitable bounded target", "was not inferred from the packet's recommendation",
        ):
            self.assertIn(flag, self.decision)
        self.assertFalse((self.out / "docs" / "investigations" / "RCDS-010.html").exists())
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        rows = re.findall(r"<tr\b[^>]*>\s*<td\b[^>]*>RCDS-010</td>.*?</tr>", status, re.S)
        self.assertEqual(2, len(rows))
        for row in rows:
            self.assertIn("Planned (lifecycle); not independently reviewed (review status)", row)
            self.assertIn("Phase 0 complete (C0: no suitable bounded target)", row)
            self.assertNotIn("decision pending", row)
            self.assertIn(f'href="{self.PAGE}#{self.ANCHOR}"', row)
        for name in ("research-status.html", "index.html", "docs/investigations/index.html"):
            text = (self.out / name).read_text(encoding="utf-8")
            self.assertIn("the maintainer disposition is C0, no suitable bounded target", text)
            self.assertNotIn("the separate maintainer disposition is pending", text)
        changelog = (self.out / "changelog.html").read_text(encoding="utf-8")
        self.assertIn("RCDS-010 Phase 0 maintainer decision (issue #259)", changelog)

    def test_packet_is_pinned_and_history_is_preserved(self) -> None:
        self.assertIn(f"/blob/{self.PACKET}/docs/rcds-010-preliminary-definitions.md#phase-0e-", self.source)
        for issue, pull, commit in (
            (254, 260, "44ff382ac3744d3eadba74c57ad39c17c28a87e8"),
            (255, 261, "b39ecee4192bad7b7c7dbeb30be3313b2944e223"),
            (256, 262, "7e3dcb4f2ecb1a0cdd74b8125a43ed2c6165e8c4"),
            (257, 263, "123baf97a91104cdfd74d9422e64f87231b46b90"),
            (258, 264, self.PACKET),
        ):
            row = next(line for line in self.source.splitlines() if line.endswith(f"| `{commit}` |"))
            self.assertIn(f"/issues/{issue})", row)
            self.assertIn(f"/pull/{pull})", row)
        self.assertIn("**Recommendation: option 1, C0. Not yet approved; decision pending.**", self.history)

    def test_scope_limits_and_reconsideration(self) -> None:
        for flag in (
            "It is not a proof that the hypothesis is impossible, not evidence that time is emergent, "
            "and not evidence that time is fundamental",
            "no verdict is changed", "RCDS-010 is not retired", "Stop rule and reconsideration",
            "through a separate maintainer authorization and a new bounded proposal",
            "Whether unread material bears on the hypothesis is not known",
            "This is a proposal for separate maintainer authorization",
            "It is not validation, target selection or activation", "Anthropic Claude",
            "it is not independent expert review or mathematical validation",
        ):
            self.assertIn(flag, self.decision)
        for name in (self.PAGE, "research-status.html", "index.html"):
            assert_internal_links_resolve(self, self.out, name)


class BrowserLaboratoryAssessmentTests(unittest.TestCase):
    """Issue #150: publish the decision record without implying implementation."""

    PAGE = "docs/browser-laboratory-assessment.html"

    @classmethod
    def setUpClass(cls) -> None:
        cls.repo = Path(__file__).resolve().parents[2]
        cls.out = Path(tempfile.mkdtemp()).resolve() / "_site"
        cls.addClassCleanup(shutil.rmtree, cls.out.parent)
        b.build(cls.repo, cls.out)
        cls.html = (cls.out / cls.PAGE).read_text(encoding="utf-8")

    def test_published_and_linked(self) -> None:
        self.assertIn('href="browser-laboratory-assessment.html"',
                      (self.out / "docs" / "software-laboratory.html").read_text(encoding="utf-8"))
        self.assertIn(f"<loc>{b.SITE_URL}{self.PAGE}</loc>",
                      (self.out / "sitemap.xml").read_text(encoding="utf-8"))
        assert_internal_links_resolve(self, self.out, self.PAGE)

    def test_assessment_and_evidence_boundary(self) -> None:
        text = " ".join(self.html.split())
        self.assertIn("Assessment only.", text)
        self.assertIn("No change now (option C).", text)
        self.assertIn("not independently reproduced checks", text)
        self.assertIn("not evidence that installation is not a barrier", text)
        self.assertIn("No error/input-limit parity or all-four-explorer parity was demonstrated.", text)
        self.assertIn("https://github.com/cdcavell/RCDS/commit/c81fa38a9b0c4b4783b78b0068802336e9f0c308", text)


def assert_internal_links_resolve(test: unittest.TestCase, out: Path, page: str) -> None:
    """Assert that every relative link on a built page reaches a file and, if given, an anchor."""
    import html as html_module
    import posixpath
    import re
    from urllib.parse import unquote, urlsplit

    text = (out / page).read_text(encoding="utf-8")
    for href in re.findall(r'href="([^"]*)"', text):
        parts = urlsplit(html_module.unescape(href))
        if parts.scheme or parts.netloc:
            continue
        path = posixpath.normpath(posixpath.join(posixpath.dirname(page), unquote(parts.path))) if parts.path else page
        target = out / path
        if target.is_dir():
            target = target / "index.html"
        test.assertTrue(target.is_file(), href)
        if parts.fragment:
            test.assertIn(f'id="{parts.fragment}"', target.read_text(encoding="utf-8"), href)


class Rcds011Phase0Tests(unittest.TestCase):
    """Issue #269: bounded consolidation, not investigation activation."""

    PAGE = "docs/rcds-011-preliminary-definitions.html"
    PIN = "f02cd98b30812d1c8639ef395c3bd028bd2678f1"

    @classmethod
    def setUpClass(cls) -> None:
        cls.repo = Path(__file__).resolve().parents[2]
        cls.out = Path(tempfile.mkdtemp()).resolve() / "_site"
        cls.addClassCleanup(shutil.rmtree, cls.out.parent)
        b.build(cls.repo, cls.out)
        cls.html = (cls.out / cls.PAGE).read_text(encoding="utf-8")
        cls.source = (cls.repo / "docs/rcds-011-preliminary-definitions.md").read_text(encoding="utf-8")

    def test_status_navigation_and_gates(self) -> None:
        for path in ("research-status.html", "index.html", "docs/investigations/index.html"):
            text = (self.out / path).read_text(encoding="utf-8")
            self.assertIn("rcds-011-preliminary-definitions.html", text)
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        rows = re.findall(r"<tr\b[^>]*>\s*<td\b[^>]*>RCDS-011</td>.*?</tr>", status, re.S)
        self.assertEqual(2, len(rows))
        for row in rows:
            self.assertIn("Planned (lifecycle); not independently reviewed (review status)", row)
            self.assertIn("Revise/defer approved", row)
        self.assertFalse((self.out / "docs/investigations/RCDS-011.html").exists())
        self.assertIn("RCDS-011 Phase 0 (issue #269)", (self.out / "changelog.html").read_text(encoding="utf-8"))

    def test_register_cap_and_pinned_locators(self) -> None:
        rows = re.findall(r"^\| (\d{3})-[A-B] — .*?$", self.source, re.M)
        self.assertEqual(17, len(rows))
        self.assertEqual([f"{n:03}" for n in range(1, 11)], sorted(set(rows)))
        for n in set(rows):
            self.assertIn(rows.count(n), (1, 2))
        # GitHub honors line anchors in Markdown files only in the plain view.
        links = re.findall(
            rf"\[([^\]]+)\]\(https://github\.com/cdcavell/RCDS/blob/{self.PIN}/(docs/[^?#)]+)\?plain=1#L(\d+)-L(\d+)\)",
            self.source.split("## Consolidation and proposition register", 1)[1].split("\n## ", 1)[0],
        )
        self.assertEqual(17, len(links))
        # The line numbers belong to the pinned commit, so later edits to a record
        # must not fail here. Only the cited heading is checked in the current file.
        for label, path, start, end in links:
            self.assertLess(int(start), int(end), label)
            headings = re.findall(r"^#{2,3} (.+)$", (self.repo / path).read_text(encoding="utf-8"), re.M)
            self.assertTrue(any(h.startswith(label) for h in headings), f"{path}: {label}")

    def test_working_terms_and_comparison_matrix(self) -> None:
        terms = self.source.split("## Working terms", 1)[1].split("\n## ", 1)[0]
        self.assertIn("not source-checked in this phase", terms)
        matrix = self.source.split("## Comparison matrix", 1)[1].split("\n## ", 1)[0]
        self.assertEqual(
            ["005", "006", "007", "008", "009", "010"],
            re.findall(r"^\| (\d{3})\b", matrix, re.M),
        )
        for issue in ("#21", "#89", "#204", "#232", "#250", "#266"):
            self.assertIn(f"review {issue} |", matrix)

    def test_contextual_boundaries_and_precise_chain_scope(self) -> None:
        context = self.source.split("### Pinned contextual boundaries and retained source-access limits", 1)[1].split("\n## ", 1)[0]
        for path in (
            "investigations/RCDS-005", "investigations/RCDS-006",
            "rcds-008-preliminary-definitions", "rcds-009-preliminary-definitions",
            "rcds-010-preliminary-definitions",
        ):
            self.assertIn(f"/blob/{self.PIN}/docs/{path}.md?plain=1#L", context)
        self.assertIn("did not establish the required admissible internal vantage pair", context)
        for identifier in ("008-A", "009-A"):
            row = next(line for line in self.source.splitlines() if line.startswith(f"| {identifier} —"))
            self.assertIn(r"order type $\omega$", row)
            self.assertIn("at least two admissible", row)
            self.assertIn("representative-choice provenance", row)

    def test_boolean_controls_and_limits(self) -> None:
        self.assertEqual(3, len(re.findall(r"^### Table [123]\.", self.source, re.M)))
        self.assertIn("| 1 | 0 | Excluded |", self.source)
        for phrase in (
            "No cross-investigation truth table is justified",
            "not a claim that all rows occur",
            "no formal valuation issued",
            "no selected source, target, proof obligation or activation",
            "Merge does not authorize Phase 1",
        ):
            self.assertIn(phrase, self.source)
        self.assertIn("Table 3. Compatible configurations", self.html)
        assert_internal_links_resolve(self, self.out, self.PAGE)


    def test_phase1_source_budget_and_declared_signature(self) -> None:
        phase = self.source.split("## Phase 1: Internal vantage and admissible observation", 1)[1].split("\n## Phase 2:", 1)[0]
        self.assertEqual(["S-A", "S-B", "S-C"], re.findall(r"^\| (S-[ABC]) —", phase, re.M))
        for key in ("yamashitakameda1996anonymous", "malament1977observational", "breuer1995selfmeasurement"):
            self.assertIn("[@" + key + "]", phase)
            self.assertIn("{" + key + ",", (self.repo / "literature/bibliography.bib").read_text(encoding="utf-8"))
        for identifier in range(1, 6):
            self.assertIn(f"**D{identifier} —", phase)
        for phrase in (
            "pointed description", "not** in its visible signature",
            "not a non-backtracking universal covering tree",
            "three-route cap is exhausted", "Primitive/access/choice ledger",
            "Restricted primary reading", "Full-access control on the same class",
            "no target property or reproduction candidate", "Merge does not authorize Phase 2",
            "the complete tree is always infinite", "number of vertices is not identifiable",
            "does not determine endpoint equality for every pair of walks",
            "an immediate reversal is identifiable", "endpoint equality oracle",
            "The root is marked in the reading",
        ):
            self.assertIn(phrase, phase)
        self.assertEqual(8, len(re.findall(r"^\| G[1-8] ", phase, re.M)))
        self.assertIn("RCDS-011 Phase 1, 2026-12-22", (self.out / "research-status.html").read_text(encoding="utf-8"))
        self.assertIn("RCDS-011 Phase 1 (issue #269)", (self.out / "changelog.html").read_text(encoding="utf-8"))
        self.assertIn("Phase 1: Internal vantage", self.html)
        assert_internal_links_resolve(self, self.out, self.PAGE)


    def test_phase2_fixed_model_candidate_and_gates(self) -> None:
        phase = self.source.split("## Phase 2: Structural distinguishability", 1)[1].split("\n## Phase 3:", 1)[0]
        self.assertIn("6683de3eb260a5fec378b8b5ed57e549d4681517", phase)
        self.assertIn("Retain D1–D5 verbatim", phase)
        self.assertEqual(1, phase.count("### One proposed reproduction candidate"))
        for phrase in (
            "Structural equivalence, determination and reconstruction",
            "Set of distinct complete views", "Multiset of all complete views",
            "descendant subtree", "identical endpoint descriptors",
            "Theorem 6 with footnote 11", "same manuscript",
            "two equal-port loops", "no remaining loop", "invariant under D4 pointed graph isomorphisms",
            "A failed quotient formula alone does not logically refute identifiability",
            "Supplied premises the candidate needs", "two-way infinite path", "disjoint union with $C_4$",
            "Four-vertex path", "reaches the far endpoint",
            "Reproduction and proof remain open", "Merge does not authorize Phase 3 or activation",
        ):
            self.assertIn(phrase.lower(), phase.lower())
        self.assertEqual(8, len(re.findall(r"^\| G[1-8] ", phase, re.M)))
        self.assertIn("RCDS-011 Phase 2, 2026-12-22", (self.out / "research-status.html").read_text(encoding="utf-8"))
        self.assertIn("RCDS-011 Phase 2 (issue #269)", (self.out / "changelog.html").read_text(encoding="utf-8"))
        self.assertIn("Phase 2: Structural distinguishability", self.html)
        assert_internal_links_resolve(self, self.out, self.PAGE)


    def test_phase3_invariance_observation_limits_and_gates(self) -> None:
        phase = self.source.split("## Phase 3: Invariance and observational limits", 1)[1].split("\n## Phase 4:", 1)[0]
        self.assertIn("845c95d9bdfb7a5ba6ff9bac4dd525b2a49b30f7", phase)
        for phrase in (
            "All of D1–D5", "preserves", "reflects", "equivariance",
            "Change root within a single fixed", "Change the supplied port bijection",
            "Information retained by the quotient", "marked quotients",
            "equal-port self-loop", "not additional information",
            "Finite-depth failure specific to the candidate",
            "Full allowed family still loses some distinctions",
            "triangular prism", "multisets have six copies",
            "model-relative information loss", "not a causal barrier",
            "Comparison with RCDS-006 (provisional control only)",
            "No RCDS-006 dimension bound or theorem applies",
            "The finite-depth limit is one-sided",
            "never confirm a cycle",
            "of length $e$** ends",
            "ordinary walk of length at most $k$",
            "including immediate backtracking",
            "independently of the proposed formula",
            "proposed direct formula $\\chi$ remains conditional",
            "remains contingent on Phase 2 reproduction",
            "No second target", "Merge does not authorize Phase 4 or activation",
        ):
            self.assertIn(phrase, phase)
        self.assertEqual(8, len(re.findall(r"^\| G[1-8] ", phase, re.M)))
        self.assertIn("RCDS-011 Phase 3, 2026-12-22", (self.out / "research-status.html").read_text(encoding="utf-8"))
        self.assertIn("RCDS-011 Phase 3 (issue #269)", (self.out / "changelog.html").read_text(encoding="utf-8"))
        self.assertIn("Phase 3: Invariance and observational limits", self.html)
        assert_internal_links_resolve(self, self.out, self.PAGE)


    def test_phase4_internal_choice_comparisons_and_gates(self) -> None:
        phase = self.source.split("## Phase 4: Internal choice", 1)[1].split("\n## Phase 5:", 1)[0]
        self.assertIn("b70c0ecd22d3666b55d8c464928541ce20c4c1a9", phase)
        for phrase in (
            "D1–D5", "Selection types and provenance", "Compatible model representative",
            "No rule choosing a root or switching to one",
            "Selection authority and symmetry", "rotation preserves both port labels",
            "single-vertex, equivariant selector", "not a D5 operation",
            "Complete-view base distinctions are preserved by root selection",
            "Finite-depth base distinctions need not be ordered",
            "A particular property can gain or lose determination at a fixed depth",
            "the two sets are incomparable", "triangle, a stem vertex",
            "Selected descendant type versus actual vantage",
            "reverse word", "not a second observation",
            "Order of the port integers", "recorded here and not adopted",
            "sorted by length, then lexicographically",
            "additional conventions", "not an intrinsic selection authority",
            "external graph quantity",
            "The least sufficient depth is therefore $e(v)$",
            "a separately authorized synthesis should document no fit",
            "mark the temporal part of Phase 5 not applicable",
            "No stochastic law", "not a construction of time",
            "sole Phase 2 candidate", "Merge does not authorize Phase 5 or activation",
        ):
            self.assertIn(phrase.lower(), phase.lower())
        self.assertEqual(8, len(re.findall(r"^\| G[1-8] ", phase, re.M)))
        self.assertIn("RCDS-011 Phase 4, 2026-12-22", (self.out / "research-status.html").read_text(encoding="utf-8"))
        self.assertIn("RCDS-011 Phase 4 (issue #269)", (self.out / "changelog.html").read_text(encoding="utf-8"))
        self.assertIn("Phase 4: Internal choice", self.html)
        assert_internal_links_resolve(self, self.out, self.PAGE)


    def test_phase5_synthesis_disposition_and_gates(self) -> None:
        phase = self.source.split("## Phase 5: Temporal interpretation and synthesis", 1)[1].split("## Maintainer decision:", 1)[0]
        for pin in (
            "2795482103cfcdc7bcda4fac73e072eb44583b1b",
            "6683de3eb260a5fec378b8b5ed57e549d4681517",
            "845c95d9bdfb7a5ba6ff9bac4dd525b2a49b30f7",
            "b70c0ecd22d3666b55d8c464928541ce20c4c1a9",
            "d8177859492fffff9d85fd00eaffe06f019c1ccd",
            self.PIN,
        ):
            self.assertIn(pin, phase)
        for phrase in (
            "Temporal-fit assessment: not applicable within the fixed model",
            "no suitable precise temporal target is identified",
            "not a refutation of time as a primitive or an emergent property",
            "No new truth table", "not a fourth Boolean table",
            "separate unreviewed route", "known graph mathematics",
            "Revise/defer — recommended", "no C0, retirement, target selection or activation is declared",
            "three-route cap was exhausted", "all open",
            "Leave #269 open", "Merge does not authorize activation or further work",
            "The property $P$ varies across the declared class", "Programme fit, as #269 asks",
            "None of these options closes #269 by itself",
        ):
            self.assertIn(phrase.lower(), phase.lower())
        for issue in (21, 89, 104, 122, 141, 187, 204, 232, 250, 266, 207, 224, 241, 259):
            self.assertIn(f"https://github.com/cdcavell/RCDS/issues/{issue})", phase)
        self.assertEqual(8, len(re.findall(r"^\| G[1-8] ", phase, re.M)))
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        self.assertIn("RCDS-011 Phase 5, 2026-12-22", status)
        self.assertIn("final maintainer disposition pending", status.lower())
        self.assertIn("RCDS-011 Phase 5 (issue #269)", (self.out / "changelog.html").read_text(encoding="utf-8"))
        self.assertIn("Phase 5: Temporal interpretation and synthesis", self.html)
        assert_internal_links_resolve(self, self.out, self.PAGE)


    def test_maintainer_disposition_and_methodology_review(self) -> None:
        page = "docs/rcds-011-planning-review-packet.html"
        pin = "88bf7aab35df78aa94be72f29a6d1d95b478110e"
        decision = self.source.split("## Maintainer decision:", 1)[1]
        for phrase in ("Revise/defer", "Planned", "not independently reviewed",
                       "not C0, retirement", "upon merge", "No actual outreach"):
            self.assertIn(phrase, decision)
        self.assertIn(pin, decision)
        self.assertIn("issues/276", decision)
        packet = (self.out / page).read_text(encoding="utf-8")
        for phrase in (pin, "issues/276", "issues/207", "G1–G8", "17 scoped",
                       "not independently reviewed", "Definition 1 pp. 6–7", "at least two vertices",
                       "terminal child counts", "external comparisons, not additional D5 access",
                       "not reproduced or independently reviewed", "separate documentation revision",
                       "Do not post private contact details", "do not satisfy #276"):
            self.assertIn(phrase, packet)
        # Every pinned section link must name one heading of the planning record.
        planning = (self.out / self.PAGE).read_text(encoding="utf-8")
        pinned = f"https://github.com/cdcavell/RCDS/blob/{pin}/docs/rcds-011-preliminary-definitions.md"
        anchors = {part.split('"', 1)[0] for part in packet.split(f'href="{pinned}#')[1:]}
        self.assertGreaterEqual(len(anchors), 14)
        for anchor in anchors:
            self.assertEqual(1, planning.count(f'id="{anchor}"'), anchor)
        self.assertIn(html.escape(b.PAGE_DESCRIPTIONS["docs/rcds-011-planning-review-packet.md"]), packet)
        for path in ("index.html", "research-status.html", "docs/independent-review.html", self.PAGE):
            self.assertIn("rcds-011-planning-review-packet.html",
                          (self.out / path).read_text(encoding="utf-8"))
            assert_internal_links_resolve(self, self.out, path)
        self.assertIn(f"<loc>{b.SITE_URL}{page}</loc>",
                      (self.out / "sitemap.xml").read_text(encoding="utf-8"))
        assert_internal_links_resolve(self, self.out, page)
        outreach = (self.repo / "docs/_reviewer-outreach/README.md").read_text(encoding="utf-8")
        self.assertIn("thirteen open underlying review issues", outreach)
        self.assertIn("issues/276", outreach)
        for name in ("invitations.md", "engagement-log.md"):
            self.assertIn("#276", (self.repo / "docs/_reviewer-outreach" / name).read_text(encoding="utf-8"))

    def test_expansion_phase_x0(self) -> None:
        """Issue #338: typed maps in a separate record; type failures kept, no test of agreement or activation."""
        page = "docs/rcds-011-expansion-preliminary-definitions"
        source = (self.repo / f"{page}.md").read_text(encoding="utf-8")
        for phrase in ("**not independently reviewed**", "no novelty is claimed", "No computation was run",
                       "No target is selected, nothing is activated, and #339 to #342 are not authorized",
                       "Recorded as a type failure.", "## Concern passed on to #339 and #340",
                       "not yet reviewed by the maintainer"):
            self.assertIn(phrase, source)
        self.assertEqual([f"PD{n}" for n in range(1, 8)], re.findall(r"^\*\*(PD\d+),", source, re.M))
        self.assertEqual([f"PS{n}" for n in range(1, 5)], re.findall(r"^\*\*(PS\d+),", source, re.M))
        self.assertEqual([f"PC{n}" for n in range(1, 6)], re.findall(r"^\| (PC\d+), ", source, re.M))
        self.assertEqual([f"T{n}" for n in range(1, 7)], re.findall(r"^\| (T\d+), ", source, re.M))
        inventory = source.split("\n## Provenance and access inventory", 1)[1].split("\n## ", 1)[0]
        rows = [line for line in inventory.splitlines() if line.startswith("| ")]
        self.assertEqual(15, len(rows))
        self.assertTrue(all(row.count(" | ") == 4 for row in rows if not row.startswith("| ---")))
        pins = re.findall(r"RCDS/blob/([0-9a-f]+)/\S+?\.md(\?plain=1)?#L", source)
        self.assertTrue(pins)
        self.assertEqual({("e674aad9d41959b9e1d0feec60715491231fcd6f", "?plain=1")}, set(pins))
        assert_internal_links_resolve(self, self.out, f"{page}.html")
        for path in ("research-status.html", "changelog.html"):
            self.assertIn("rcds-011-expansion-preliminary-definitions.html", (self.out / path).read_text(encoding="utf-8"), path)

    def test_expansion_phase_x1(self) -> None:
        """Issue #339: hand controls with X0 frozen; failures kept, no disposition, code or activation."""
        page = "docs/rcds-011-expansion-preliminary-definitions"
        source = (self.repo / f"{page}.md").read_text(encoding="utf-8")
        section = source.split("\n## Phase X1: hand controls", 1)[1].split("\n## ", 1)[0]
        for phrase in ("**Planning only; not independently reviewed.**", "**constant-only**", "**assumption-driven**",
                       "No disposition is drawn here", "**Is the equality supplied by the promise?** Yes.",
                       "The failed first comparison is kept", "no code was written and nothing was run",
                       "issues #340 to #342 stay open and need separate instruction"):
            self.assertIn(phrase, section)
        self.assertEqual([f"HS{n}" for n in range(1, 4)], re.findall(r"^\*\*(HS\d+),", section, re.M))
        rows = [[cell.strip() for cell in line.strip("| ").split(" | ")]
                for line in section.splitlines() if re.match(r"\| HW\d+ \| ", line)]
        self.assertEqual([f"HW{n}" for n in range(1, 13)], [row[0] for row in rows])
        self.assertTrue(all(len(row) == 9 for row in rows))
        built = (self.out / f"{page}.html").read_text(encoding="utf-8")
        self.assertIn('id="phase-x1-hand-controls-on-small-trees-issue-339"', built)
        assert_internal_links_resolve(self, self.out, f"{page}.html")
        for path in ("research-status.html", "changelog.html"):
            self.assertIn("rcds-011-expansion-preliminary-definitions.html#phase-x1-hand-controls-on-small-trees-issue-339",
                          (self.out / path).read_text(encoding="utf-8"), path)

    def test_expansion_phase_x2(self) -> None:
        """Issue #340: a bounded audit with checked sources; recommendation kept apart from the maintainer's decision."""
        page = "docs/rcds-011-expansion-preliminary-definitions"
        source = (self.repo / f"{page}.md").read_text(encoding="utf-8")
        section = source.split("\n## Phase X2: source audit", 1)[1].split("\n## ", 1)[0]
        for phrase in ("**Planning only; not independently reviewed.**", "**The promise is the agreement.**",
                       "**C0: no suitable bounded target for this expansion.**", "**Strongest failed converse.**",
                       "No target is selected, nothing is activated", "#341 applies only after a selection"):
            self.assertIn(phrase, section)
        self.assertEqual([f"QA{n}" for n in range(1, 5)], re.findall(r"^\*\*(QA\d+),", section, re.M))
        register = section.split("\n### Source register for Phase X2", 1)[1].split("**Leads excluded from the audit.**", 1)[0]
        routes = re.findall(r"^\| ([123]), ", register, re.M)
        self.assertEqual(["1", "1", "2", "2", "3", "3"], routes)
        bibliography = (self.repo / "literature/bibliography.bib").read_text(encoding="utf-8")
        for key in ("dereniowski2015views", "hendrickx2014views", "propp2025orientations", "develin2016toric",
                    "aumann1976agreeing", "csirmaz2023gacskorner"):
            self.assertIn(f"[@{key}]", register)
            self.assertEqual(1, bibliography.count(f"{{{key},"), key)
        decision = source.split("\n## Maintainer decision: C0 for the RCDS-011 expansion", 1)[1].split("\n## ", 1)[0]
        self.assertIn("chose **C0: no suitable bounded target**", decision)
        self.assertIn("Unchanged: Planned, under Revise/defer, not independently reviewed", decision)
        self.assertNotIn("decision is pending", source)
        anchor = "phase-x2-source-audit-and-selection-gate-issue-340"
        self.assertIn(f'id="{anchor}"', (self.out / f"{page}.html").read_text(encoding="utf-8"))
        assert_internal_links_resolve(self, self.out, f"{page}.html")
        for path in ("research-status.html", "changelog.html"):
            self.assertIn(f"rcds-011-expansion-preliminary-definitions.html#{anchor}",
                          (self.out / path).read_text(encoding="utf-8"), path)

    def test_expansion_phase_x4(self) -> None:
        """Issues #341 and #342: closeout under C0; #341 inapplicable, proposal kept apart from the decision."""
        page = "docs/rcds-011-expansion-preliminary-definitions"
        source = (self.repo / f"{page}.md").read_text(encoding="utf-8")
        section = source.split("\n## Phase X4: closeout", 1)[1].split("\n## ", 1)[0]
        for phrase in ("**Planning only; not independently reviewed.**", "**#341 is inapplicable.**",
                       "**Strongest counterexample.**", "**Simplest reason the approach might fail.**",
                       "No shared physical mechanism is inferred", "**Proposed by the drafting assistant:**",
                       "**For the maintainer to decide:**"):
            self.assertIn(phrase, section)
        for commit in ("e674aad9d41959b9e1d0feec60715491231fcd6f", "bc8b2ca235510e20b70c98684192ae2efb29429b",
                       "eca350a74f8b640ff79049aeb0fbb2a61660b94e", "5fbf82e905ef551da883ca11ae1f3a1f22d325f0"):
            self.assertIn(commit, section)
        acceptance = section.split("\n### Acceptance items of #337", 1)[1].split("\n### ", 1)[0]
        items = re.findall(r"^\| (\d[a-e]?)\. .+ \| \*\*Met", acceptance, re.M)
        self.assertEqual(["1a", "1b", "1c", "2", "3a", "3b", "3c", "3d", "3e", "4", "5"], items)
        decision = source.split("\n## Maintainer decision: closeout of the RCDS-011 expansion", 1)[1].split("\n## ", 1)[0]
        self.assertIn("chose **“Accept, close #341, #342 and #337”**", decision)
        self.assertIn("It is not independent review", decision)
        self.assertNotIn("No answer is recorded yet", source)
        anchor = "phase-x4-closeout-of-the-expansion-issues-341-and-342"
        self.assertIn(f'id="{anchor}"', (self.out / f"{page}.html").read_text(encoding="utf-8"))
        assert_internal_links_resolve(self, self.out, f"{page}.html")
        for path in ("research-status.html", "changelog.html"):
            self.assertIn(f"rcds-011-expansion-preliminary-definitions.html#{anchor}",
                          (self.out / path).read_text(encoding="utf-8"), path)


class Rcds004ExpansionTests(unittest.TestCase):
    """Issues #349 to #354: planning on the limits of reconstruction, apart from the RCDS-004 record."""

    @classmethod
    def setUpClass(cls) -> None:
        cls.repo = Path(__file__).resolve().parents[2]
        cls.out = Path(tempfile.mkdtemp()).resolve() / "_site"
        cls.addClassCleanup(shutil.rmtree, cls.out.parent)
        b.build(cls.repo, cls.out)

    def test_phase_r0(self) -> None:
        """Issue #350: types and access ledger only; type failures kept, every verdict open, nothing activated."""
        page = "docs/rcds-004-expansion-preliminary-definitions"
        source = (self.repo / f"{page}.md").read_text(encoding="utf-8")
        record, later = source.split("\n## Phase R1: ", 1)
        source = record + later.split("\n## Revision and attribution", 1)[1]
        for phrase in ("**Not independently reviewed.**", "No novelty is claimed", "no computation was run",
                       "**Stop condition met and reported.**", "Every verdict is **open**",
                       "No target is selected, nothing is activated, and #351 to #354 are not authorized",
                       "not yet reviewed by the maintainer"):
            self.assertIn(phrase.lower(), source.lower())
        for label, count, pattern in (("RS", 5, r"^\*\*(RS\d+)\. "), ("RL", 6, r"^\| \*\*(RL\d+)\*\*, "),
                                      ("RH", 12, r"^\| (RH\d+) "), ("RT", 7, r"^\| (RT\d+) \|"), ("RQ", 10, r"^\| (RQ\d+) ")):
            first = 0 if label == "RL" else 1
            self.assertEqual([f"{label}{n}" for n in range(first, first + count)], re.findall(pattern, source, re.M))
        property_map = source.split("\n## Property map", 1)[1].split("\n## ", 1)[0]
        self.assertEqual(14, len(re.findall(r"^\| .+ \| .+ \| Open \| — \| — \| — \|$", property_map, re.M)))
        self.assertEqual({"c28da75dc055923b0b2da36c9bc600bb4aa7476b"},
                         set(re.findall(r"RCDS/(?:blob|tree)/([0-9a-f]+)", source)))
        self.assertIn("#minguzzi2008causalhierarchy", (self.out / f"{page}.html").read_text(encoding="utf-8"))
        assert_internal_links_resolve(self, self.out, f"{page}.html")
        for path in ("research-status.html", "changelog.html"):
            self.assertIn("rcds-004-expansion-preliminary-definitions.html", (self.out / path).read_text(encoding="utf-8"), path)

    def test_phase_r1(self) -> None:
        """Issue #351: checked sources, scoped verdicts, recorded gaps; nothing underdetermined without a displayed pair."""
        page = "docs/rcds-004-expansion-preliminary-definitions"
        source = (self.repo / f"{page}.md").read_text(encoding="utf-8")
        section = source.split("\n## Phase R1: source audit", 1)[1].split("\n## ", 1)[0]
        for phrase in ("**Planning only; not independently reviewed.**", "No novelty is claimed", "**Not read.**",
                       "Theorem 4.55(b)", "A8, Lemma 19", "four null congruences", "#352 to #354 are not authorized",
                       "No target is selected, nothing is activated"):
            self.assertIn(phrase, section)
        self.assertEqual([f"RA{n}" for n in range(1, 7)], re.findall(r"^\*\*(RA\d+)\. ", section, re.M))
        register = section.split("\n### Sources read", 1)[1].split("**Not read.**", 1)[0]
        self.assertEqual([f"A{n}" for n in range(1, 9)], re.findall(r"^\| (A\d) \|", register, re.M))
        bibliography = (self.repo / "literature/bibliography.bib").read_text(encoding="utf-8")
        for key in ("hawking1976topology", "malament1977topology", "parrikar2011causal", "braun2026reconstruction",
                    "surya2019causalset", "minguzzi2008causalhierarchy", "minguzzi2019causality",
                    "hawking2014singularities"):
            self.assertIn(f"[@{key}]", register)
            self.assertEqual(1, bibliography.count(f"{{{key},"), key)
        self.assertNotIn("Levichev, A", bibliography)
        verdicts = section.split("\n### Property map: continuum, order alone", 1)[1].split("\n### ", 1)[0]
        rows = [line for line in verdicts.splitlines() if line.startswith("| ") and not line.startswith("| ---")][1:]
        self.assertEqual(20, len(rows))
        for row in rows:
            cells = [cell.strip() for cell in row.strip("| ").split(" | ")]
            self.assertEqual(6, len(cells), row)
            self.assertRegex(cells[3], r"^\*\*(Recoverable|Given map refuted|Open)")
        anchor = "phase-r1-source-audit-of-the-order-theorems-issue-351"
        self.assertIn(f'id="{anchor}"', (self.out / f"{page}.html").read_text(encoding="utf-8"))
        assert_internal_links_resolve(self, self.out, f"{page}.html")
        for path in ("research-status.html", "changelog.html"):
            self.assertIn(f"rcds-004-expansion-preliminary-definitions.html#{anchor}",
                          (self.out / path).read_text(encoding="utf-8"), path)

    def test_phase_r2(self) -> None:
        """Issue #352: every underdetermined verdict cites a displayed pair; failures kept, nothing activated."""
        page = "docs/rcds-004-expansion-preliminary-definitions"
        source = (self.repo / f"{page}.md").read_text(encoding="utf-8")
        section = source.split("\n## Phase R2: counterexamples", 1)[1].split("\n## ", 1)[0]
        for phrase in ("**Planning only; not independently reviewed.**", "no novelty is claimed", "No computation was run",
                       "#353 and #354 are not authorized", "No target is selected, nothing is activated"):
            self.assertIn(phrase, section)
        statements = re.findall(r"^\*\*(RB\d+)\. ", section, re.M)
        self.assertEqual([f"RB{n}" for n in range(1, 9)], sorted(statements))

        def rows(heading: str) -> list[list[str]]:
            table = section.split(f"\n### {heading}\n", 1)[1].split("\n### ", 1)[0]
            lines = [line for line in table.splitlines() if line.startswith("| ") and not line.startswith("| ---")]
            return [[cell.strip() for cell in line.strip("| ").split(" | ")] for line in lines[1:]]

        witnesses = rows("Witness table")
        self.assertEqual(["RB2", "RB3", "RB4", "RB5", "RB6", "RB7"], [row[0] for row in witnesses])
        self.assertTrue(all(len(row) == 8 for row in witnesses))
        verdicts = rows("Property map after Phase R2")
        self.assertEqual(7, len(verdicts))
        self.assertIn("a procedure using only its stated input is impossible by RS3", section)
        self.assertIn("distinct comparable pair", section)
        self.assertIn("**exactly one representative**", section)
        self.assertIn("Agreement there does not imply that the complete orders of the hosts agree", section)
        self.assertIn("not globally hyperbolic", section.split("\n### ", 1)[0])
        self.assertNotIn("The *procedure* rows and the light-cone row", section)
        bibliography = (self.repo / "literature/bibliography.bib").read_text(encoding="utf-8")
        for key in ("kim2015causal", "kim2008noncompact", "kim2013classification", "bergman2026products",
                    "surya2008topology", "johnston2025simpler", "madsen2026uniqueness", "muller2025hauptvermutung",
                    "brightwell2016mathematics", "meyer2026boolean"):
            self.assertIn(f"[@{key}]", section)
            self.assertEqual(1, bibliography.count(f"{{{key},"), key)
        for row in verdicts:
            self.assertEqual("**Underdetermined**", row[3], row)
            self.assertTrue(set(row[4].split(", ")) <= {witness[0] for witness in witnesses}, row)
        self.assertEqual(6, len(rows("Candidates that failed or fell short")))
        anchor = "phase-r2-counterexamples-to-what-order-fixes-issue-352"
        self.assertIn(f'id="{anchor}"', (self.out / f"{page}.html").read_text(encoding="utf-8"))
        assert_internal_links_resolve(self, self.out, f"{page}.html")
        for path in ("research-status.html", "changelog.html"):
            self.assertIn(f"rcds-004-expansion-preliminary-definitions.html#{anchor}",
                          (self.out / path).read_text(encoding="utf-8"), path)

    def test_phase_r3(self) -> None:
        """Issue #353: completed ledger and finite table; supplied answers reported, nothing activated."""
        page = "docs/rcds-004-expansion-preliminary-definitions"
        source = (self.repo / f"{page}.md").read_text(encoding="utf-8")
        section = source.split("\n## Phase R3: what volume", 1)[1].split("\n## ", 1)[0]
        for phrase in ("**Planning only; not independently reviewed.**", "No computation was run", "**Stop condition met and reported.**",
                       "#354 is not authorized", "No target is selected, nothing is activated",
                       "K1 never establishes a faithful embedding", "Neither is attempted here"):
            self.assertIn(phrase, section)
        self.assertEqual([f"RC{n}" for n in range(1, 11)], re.findall(r"^\*\*(RC\d+)\. ", section, re.M))

        def rows(heading: str) -> list[list[str]]:
            table = section.split(f"\n### {heading}\n", 1)[1].split("\n### ", 1)[0]
            lines = [line for line in table.splitlines() if line.startswith("| ") and not line.startswith("| ---")]
            return [[cell.strip() for cell in line.strip("| ").split(" | ")] for line in lines[1:]]

        ledger = rows("Completed ledger")
        self.assertTrue(all(len(row) == 5 for row in ledger))
        for level in ("RL0", "RL1", "RL2", "RL3a", "RL3b", "RL4", "RL5a", "RL5b"):
            self.assertTrue(any(f"**{level}**" in row[0] for row in ledger), level)
        finite = rows("Property map: finite orders")
        self.assertEqual(["Causal precedence", "Light-cone structure", "Topology", "Dimension", "Duration", "Volume",
                          "Full metric geometry"], [row[0] for row in finite])
        self.assertEqual("**Recoverable, by definition**", finite[0][2])
        self.assertIn("**Conditional on RB6**", section)
        for row in ledger + rows("Finite versus continuum"):
            if "One-sided distinction" in " ".join(row[1:]):
                self.assertIn("provisional (RC4)", " ".join(row), row)
        self.assertEqual({"**Underdetermined**"}, {row[2] for row in finite[1:]})
        self.assertTrue(all(len(row) == 4 for row in rows("Finite versus continuum")))
        bibliography = (self.repo / "literature/bibliography.bib").read_text(encoding="utf-8")
        self.assertIn("[@bombelli2000statistical]", section)
        self.assertEqual(1, bibliography.count("{bombelli2000statistical,"))
        anchor = "phase-r3-what-volume-and-counting-add-issue-353"
        self.assertIn(f'id="{anchor}"', (self.out / f"{page}.html").read_text(encoding="utf-8"))
        assert_internal_links_resolve(self, self.out, f"{page}.html")
        for path in ("research-status.html", "changelog.html"):
            self.assertIn(f"rcds-004-expansion-preliminary-definitions.html#{anchor}",
                          (self.out / path).read_text(encoding="utf-8"), path)

    def test_phase_r4(self) -> None:
        """Issue #354: finished maps, lead tested, recommendation kept apart from the decision, nothing activated."""
        page = "docs/rcds-004-expansion-preliminary-definitions"
        source = (self.repo / f"{page}.md").read_text(encoding="utf-8")
        section = source.split("\n## Phase R4: synthesis", 1)[1].split("\n## ", 1)[0]
        for phrase in ("**Planning only; not independently reviewed.**", "not an original contribution",
                       "**The lead does not pass the target test.**", "not a decision", "#349 stays open until the maintainer closes it"):
            self.assertIn(phrase, section)

        def rows(heading: str) -> list[list[str]]:
            table = section.split(f"\n### {heading}\n", 1)[1].split("\n### ", 1)[0]
            lines = [line for line in table.splitlines() if line.startswith("| ") and not line.startswith("| ---")]
            return [[cell.strip() for cell in line.strip("| ").split(" | ")] for line in lines[1:]]

        continuum = rows("Final property map: continuum")
        for row in continuum:
            self.assertEqual(5, len(row), row)
            self.assertRegex(row[2], r"^\*\*(Recoverable|Underdetermined|Open)")
            self.assertEqual(row[2].startswith("**Open"), row[3] == "—", row)
            if row[4] in ("RB5", "RB6"):
                self.assertIn("provisional", row[2], row)
            if row[4] == "RB6":
                self.assertIn("conditional on the unresolved RB6 construction", row[2], row)
        finite = rows("Final property map: finite orders")
        self.assertEqual(["**Recoverable, by definition**", "**Underdetermined**", "**Underdetermined**"], [row[1] for row in finite])
        for name in ("precedence", "Light-cone", "opology", "imension", "Duration", "olume", "metric geometry"):
            self.assertTrue(any(name in row[0] for row in continuum), name)
            self.assertTrue(any(name in row[0] for row in finite), name)
        dropped = rows("What happens when a hypothesis is dropped")
        self.assertTrue(dropped)
        for row in dropped:
            self.assertEqual(3, len(row), row)
            self.assertTrue(row[2], row)
            if "No search was made" in row[2]:
                self.assertIn("Not found", row[2], row)
        self.assertLess(section.index("\n### Recommendation\n"), section.index("\n### Maintainer decision on #354\n"))
        decision = section.split("\n### Maintainer decision on #354\n", 1)[1]
        for phrase in ("**Selected as the sole bounded target. Not activated**", "Qualified independent human review of RB5. None has taken place",
                       "Further literature verification", "**provisional, unselected** counterexample", "None is claimed"):
            self.assertIn(phrase, decision)
        self.assertIn(["RB5", "**Selected as the sole bounded target. Not activated**"],
                      rows("Maintainer decision on #354"))
        self.assertIn("after both requirements are met", decision)
        self.assertIn("RB5 is not added to the scope of #187", decision)
        anchor = "phase-r4-synthesis-target-test-and-closeout-issue-354"
        html = (self.out / f"{page}.html").read_text(encoding="utf-8")
        self.assertIn(f'id="{anchor}"', html)
        self.assertIn('id="maintainer-decision-on-354"', html)
        assert_internal_links_resolve(self, self.out, f"{page}.html")
        for path in ("research-status.html", "changelog.html"):
            self.assertIn(f"rcds-004-expansion-preliminary-definitions.html#{anchor}",
                          (self.out / path).read_text(encoding="utf-8"), path)

    def test_closing_review(self) -> None:
        """Issue #349: every acceptance item has a result, unsearched rows are counted, RB5 stays unactivated."""
        page = "docs/rcds-004-expansion-preliminary-definitions"
        source = (self.repo / f"{page}.md").read_text(encoding="utf-8")
        review = source.split("\n## Closing review of parent issue #349\n", 1)[1].split("\n## ", 1)[0]
        table = review.split("\n### Acceptance items at closing\n", 1)[1].split("\n### ", 1)[0]
        rows = [line for line in table.splitlines() if line.startswith("| ") and not line.startswith("| ---")]
        self.assertEqual(["**Met**", "**Met**", "**Met, with limits**", "**Met**", "**Met, with limits**"],
                         [row.split(" | ")[1] for row in rows[1:]])
        dropped = source.split("\n### What happens when a hypothesis is dropped\n", 1)[1].split("\n### ", 1)[0]
        unsearched = [line for line in dropped.splitlines() if "No search was made" in line or "none was sought" in line]
        self.assertEqual(4, len(unsearched))
        failures = source.split("\n### Candidates that failed or fell short\n", 1)[1].split("\n### ", 1)[0]
        self.assertIn("different dimension", failures)
        self.assertIn("were not looked for", failures)
        self.assertIn("A fifth row, dimension among causal spacetimes", review)
        self.assertIn("](#candidates-that-failed-or-fell-short)", review)
        self.assertIn("[PR #348](https://github.com/cdcavell/RCDS/commit/913887d", review)
        self.assertIn("[PR #355](https://github.com/cdcavell/RCDS/commit/9f319c9", review)
        self.assertIn("#187 must record review coverage or the maintainer must record an explicit exception", review)
        for phrase in ("**Planning only; not independently reviewed.**", "Four rows of that table say so themselves",
                       "**not examined**", "None has taken place", "Not started", "A target is selected but not activated",
                       "discharges neither RB5 requirement", "activates nothing", "No novelty is claimed",
                       "RCDS-004 stays Active and open for independent review"):
            self.assertIn(phrase, review)
        anchor = "closing-review-of-parent-issue-349"
        self.assertIn(f'id="{anchor}"', (self.out / f"{page}.html").read_text(encoding="utf-8"))
        assert_internal_links_resolve(self, self.out, f"{page}.html")
        for path in ("research-status.html", "changelog.html"):
            self.assertIn(f"rcds-004-expansion-preliminary-definitions.html#{anchor}",
                          (self.out / path).read_text(encoding="utf-8"), path)


class Rcds006ExpansionTests(unittest.TestCase):
    """Issues #372 to #377: planning on one fixed observation and one update, apart from the RCDS-006 record."""

    @classmethod
    def setUpClass(cls) -> None:
        cls.repo = Path(__file__).resolve().parents[2]
        cls.out = Path(tempfile.mkdtemp()).resolve() / "_site"
        cls.addClassCleanup(shutil.rmtree, cls.out.parent)
        b.build(cls.repo, cls.out)

    def test_phase_a(self) -> None:
        """Issue #373: definitions and four cases only; no witness, overlaps named, nothing activated."""
        page = "docs/rcds-006-expansion-preliminary-definitions"
        source = (self.repo / f"{page}.md").read_text(encoding="utf-8")
        for phrase in ("**Not independently reviewed.**", "No novelty is claimed", "no computation was run",
                       "No witness for distinct inputs is given and no case with distinct inputs is claimed to occur",
                       "No target is selected, nothing is activated, and #374 to #377 are not authorized",
                       "review [#89](https://github.com/cdcavell/RCDS/issues/89) with its original scope",
                       "**Not retained**", "### RCDS-013 Phase E5, #324", "## Concerns passed on to #374"):
            self.assertIn(phrase, source)
        for label, count, pattern in (("UD", 8, r"^\| (UD\d+) \|"), ("UC", 4, r"^\| \*\*(UC\d+)\*\* \|"),
                                      ("US", 5, r"^\*\*(US\d+), "), ("UA", 2, r"^- \*\*(UA\d+), ")):
            self.assertEqual([f"{label}{n}" for n in range(1, count + 1)], re.findall(pattern, source, re.M))
        stops = source.split("\n## Stop conditions of #373", 1)[1].split("\n## ", 1)[0]
        self.assertEqual(3, stops.count("| **Not met.** "))
        self.assertEqual({"1e47dd2d37afa36eda94a83b841dc06c52a378e6"},
                         set(re.findall(r"RCDS/(?:blob|tree)/([0-9a-f]+)", source)))
        assert_internal_links_resolve(self, self.out, f"{page}.html")
        for path in ("research-status.html", "changelog.html"):
            self.assertIn("rcds-006-expansion-preliminary-definitions.html", (self.out / path).read_text(encoding="utf-8"), path)

    def test_phase_b(self) -> None:
        """Issue #374: audit and recommendation only; claims classified, sources registered, no derivation started."""
        page = "docs/rcds-006-expansion-preliminary-definitions"
        source = (self.repo / f"{page}.md").read_text(encoding="utf-8")
        phase = source.split("\n## Phase B: ", 1)[1].split("\n## Phase E: ", 1)[0]
        for phrase in ("**Planning only; not independently reviewed.**",
                       "**No unverified candidate remains among US1 to US5 as classified here.**",
                       "They discharge no obligation of #375, which has not been started, and they give no witness",
                       "This is no evidence of novelty", "This is a recommendation by the drafting assistant, not a decision",
                       "the maintainer chose **“C0: no suitable target”**", "| UT1 | Considered and not selected |",
                       "#374: Record C0, subject to verification of the source locators.",
                       "review #89 with its original scope are unchanged"):
            self.assertIn(phrase, phase)
        for label, count, pattern in (("UR", 7, r"^\| (UR\d+) \|.*\[@"), ("UL", 4, r"^\*\*(UL\d+), "),
                                      ("O", 5, r"^\| (O\d+)\. ")):
            self.assertEqual([f"{label}{n}" for n in range(1, count + 1)], re.findall(pattern, phase, re.M))
        bib = (self.repo / "literature" / "bibliography.bib").read_text(encoding="utf-8")
        keys = set(re.findall(r"\[@([a-z0-9]+)\]", phase))
        self.assertEqual(7, len(keys))
        entries = {}
        for key in keys:
            self.assertIn(f"{{{key},", bib)
            entries[key] = bib.split(f"{{{key},", 1)[1].split("\n}", 1)[0]
            # The checklist in the record is the only place that states the locator status.
            self.assertNotRegex(entries[key], r"[Ll]ocators?\b[^.;]*\bconfirmed")
        clue = entries["ovchinnikov2021clue"]
        self.assertIn("doi = {10.1093/bioinformatics/btab010}", clue)
        self.assertIn("pages = {1732--1738}", clue)
        self.assertNotIn("pages = {3385}", clue)
        for text in (phase, entries["sontag1998control"]):
            self.assertIn("https://sontaglab.org/FTPDIR/sontag_mathematical_control_theory_springer98.pdf", text)
            self.assertNotIn("temple.edu", text)
        assert_internal_links_resolve(self, self.out, f"{page}.html")
        for path in ("research-status.html", "changelog.html"):
            self.assertIn("rcds-006-expansion-preliminary-definitions.html#phase-b-",
                          (self.out / path).read_text(encoding="utf-8"), path)

    def test_phase_e(self) -> None:
        """Issue #377: every phase has a disposition; the accepted locator checks and final C0 are explicit."""
        page = "docs/rcds-006-expansion-preliminary-definitions"
        source = (self.repo / f"{page}.md").read_text(encoding="utf-8")
        phase = source.split("\n## Phase E: ", 1)[1].split("\n## Revision and attribution", 1)[0]
        self.assertEqual(["A", "B", "C", "D", "E"], re.findall(r"^\| ([A-E]), \[#37\d\]", phase, re.M))
        for phrase in ("**Planning only; not independently reviewed.**",
                       "**No example with distinct inputs was recorded**",
                       "No target selected, nothing activated, no accepted finding",
                       "Deferred and retained", "No decision on closing #372 has been given"):
            self.assertIn(phrase, phase)
        # Neither claim has a recorded witness, so neither may be asserted.
        for phrase in ("It need not be from the later one alone", "UL3 does not follow"):
            self.assertNotIn(phrase, source)
        locators = source.split("\n### Locators to verify", 1)[1].split("\n### ", 1)[0]
        for phrase in ("**If verification fails**", "**If verification succeeds,**"):
            self.assertIn(phrase, locators)
        rows = re.findall(r"^\| (UR\d) \|.*\| (Pending|Confirmed[^|]*) \| (Pending|Accepted[^|]*) \|$", locators, re.M)
        self.assertEqual([f"UR{n}" for n in range(1, 8)], [row[0] for row in rows])
        self.assertTrue(all(check.startswith("Confirmed ") and acceptance.startswith("Accepted ")
                            for _, check, acceptance in rows))
        self.assertIn("| RCDS-006 expansion | **C0.**", phase)
        self.assertIn("| Completed with C0 |", phase)
        self.assertNotIn("subject to locator verification", phase)
        summary = source.split("**Phase E update, 2026-12-26.**", 1)[1].split("\n\n", 1)[0]
        self.assertIn("The expansion ends at C0.", summary)
        status = (self.repo / "RESEARCH_STATUS.md").read_text(encoding="utf-8")
        status = status.split("**RCDS-006 expansion Phase E, 2026-12-26 (issue #377).**", 1)[1].split("\n\n", 1)[0]
        self.assertIn("C0 for the expansion.", status)
        changelog = (self.repo / "CHANGELOG.md").read_text(encoding="utf-8")
        changelog = changelog.split("- RCDS-006 expansion Phase E (issue #377", 1)[1].split("\n- ", 1)[0]
        self.assertIn("The expansion ends at C0,", changelog)
        assert_internal_links_resolve(self, self.out, f"{page}.html")
        for path in ("research-status.html", "changelog.html"):
            self.assertIn("rcds-006-expansion-preliminary-definitions.html#phase-e-",
                          (self.out / path).read_text(encoding="utf-8"), path)

    def test_phase_d_and_closing_review(self) -> None:
        """Issues #376 and #372: one finite example, a partial analogy, and a disposition for every phase."""
        page = "docs/rcds-006-expansion-preliminary-definitions"
        source = (self.repo / f"{page}.md").read_text(encoding="utf-8")
        phase, review = source.split("\n## Phase D: ", 1)[1].split("\n## Closing review of parent issue #372", 1)
        review = review.split("\n## Revision and attribution", 1)[0]
        for phrase in ("**Planning only; not independently reviewed.**", "**Recommended outcome: partial analogy.**",
                       "It was made with knowledge of its outcome", "C0 stands for both expansions",
                       "**Drafting check, not evidence.**", "No novelty is claimed"):
            self.assertIn(phrase, phase)
        self.assertEqual([f"UF{n}" for n in range(1, 5)], re.findall(r"^\*\*(UF\d+), ", phase, re.M))
        # The five admissible starts with their earlier and later readings. This compares text, not mathematics.
        self.assertIn("| Start $S$ | Earlier reading $J(S)$ | Result $F_p(S)$ | Later reading $J(F_p(S))$ |", phase)
        rows = re.findall(r"^\| \$S_\d=.*\|$", phase, re.M)
        self.assertEqual([r"| $S_1=\{ab\}$ | 1 | $\{\}$ | 0 |", r"| $S_2=\{ab,ac\}$ | 2 | $\{ac\}$ | 1 |",
                          r"| $S_3=\{ab,cb\}$ | 2 | $\{cb\}$ | 1 |", r"| $S_4=\{ab,bc,ac\}$ | 2 | $\{ac,bc\}$ | 2 |",
                          r"| $S_5=\{ca,ab,cb\}$ | 2 | $\{ca,cb\}$ | 2 |"], rows)
        self.assertEqual(["A, #373", "B, #374", "C, #375", "D, #376", "E, #377"],
                         re.findall(r"^\| Phase ([A-E], #37\d) \|", review, re.M))
        for phrase in ("**Planning only; not independently reviewed.**", "**Met, with a deviation**",
                       "Close #372 at C0", "| Phase C, #375 | Closed as inapplicable, never started |",
                       "| Phase D, #376 | Completed: partial analogy |", "takes effect only when the maintainer merges",
                       "C0 remains the target-selection disposition for both expansions"):
            self.assertIn(phrase, review)
        entries = (("RESEARCH_STATUS.md", "**RCDS-006 expansion Phase D and closing review, 2026-12-26", "\n\n",
                    "C0 stands for this expansion and for that of RCDS-013"),
                   ("CHANGELOG.md", "- RCDS-006 expansion Phase D and closing review", "\n- ", "C0 is unchanged"))
        for path, start, end, c0 in entries:
            entry = (self.repo / path).read_text(encoding="utf-8").split(start, 1)[1].split(end, 1)[0]
            for phrase in ("The outcome is a partial analogy", c0, "throwaway drafting check was run"):
                self.assertIn(phrase, entry, path)
        assert_internal_links_resolve(self, self.out, f"{page}.html")
        for path in ("research-status.html", "changelog.html"):
            text = (self.out / path).read_text(encoding="utf-8")
            for anchor in ("phase-d-one-rcds-013-example-under-the-fixed-reading-question-issue-376",
                           "closing-review-of-parent-issue-372"):
                self.assertIn(f"rcds-006-expansion-preliminary-definitions.html#{anchor}", text, path)


class Rcds012Phase0ATests(unittest.TestCase):
    """Issue #281: definitions and one provisional target, not activation."""

    PAGE = "docs/rcds-012-preliminary-definitions.html"

    @classmethod
    def setUpClass(cls) -> None:
        cls.repo = Path(__file__).resolve().parents[2]
        cls.out = Path(tempfile.mkdtemp()).resolve() / "_site"
        cls.addClassCleanup(shutil.rmtree, cls.out.parent)
        b.build(cls.repo, cls.out)
        cls.source = (cls.repo / "docs/rcds-012-preliminary-definitions.md").read_text(encoding="utf-8")

    def test_status_and_navigation(self) -> None:
        for path in ("research-status.html", "index.html", "docs/investigations/index.html"):
            self.assertIn("rcds-012-preliminary-definitions.html", (self.out / path).read_text(encoding="utf-8"))
            assert_internal_links_resolve(self, self.out, path)
        assert_internal_links_resolve(self, self.out, self.PAGE)
        self.assertIn("docs/rcds-012-preliminary-definitions.md", (self.repo / "README.md").read_text(encoding="utf-8"))
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        rows = re.findall(r"<tr\b[^>]*>\s*<td\b[^>]*>RCDS-012</td>.*?</tr>", status, re.S)
        self.assertEqual(2, len(rows))
        for row in rows:
            self.assertIn("Planned (lifecycle); not independently reviewed (review status)", row)
        self.assertFalse((self.out / "docs/investigations/RCDS-012.html").exists())
        self.assertIn("RCDS-012 Phase 0A (issue #281)", (self.out / "changelog.html").read_text(encoding="utf-8"))

    def test_packet_scope_and_limits(self) -> None:
        for phrase in ("148c8037be8b0f47291a132e87aee9affb12276c", "No literature was searched",
                       "unchecked lead", "Realized outcome", "## Disqualification check on the pilot",
                       "## Maintainer confirmation and freeze", "Send the pilot to #282", "No target is selected for reproduction",
                       "It is not a finding that the pilot is non-elementary or eligible", "trivial-choice boundary case"):
            self.assertIn(phrase, self.source)
        self.assertEqual([f"K{n}" for n in range(1, 10)], re.findall(r"^\| (K\d),", self.source, re.M))

    def test_phase_0b_audit_and_hard_gate(self) -> None:
        """Issue #282: bounded audit with a recommendation, not a disposition."""
        audit = self.source.split("## Phase 0B: source and sufficiency audit (issue #282)", 1)[1].split("\n## Phase 0C: ", 1)[0]
        for phrase in ("a91dccc740290c23a406bd28018d3d09aca7e543", "**Inaccessible.**", "no eligible target",
                       "Determination is not the same as implicit definability", "without #283",
                       "**not** made here", "No target is selected for reproduction"):
            self.assertIn(phrase, audit)
        self.assertEqual([f"G{n}" for n in range(1, 9)], re.findall(r"^\| (G\d) ", audit, re.M))
        page = (self.out / self.PAGE).read_text(encoding="utf-8")
        self.assertIn('id="phase-0b-source-and-sufficiency-audit-issue-282"', page)
        for key in ("gurevich1984tailored", "plotkin1981structural"):
            self.assertIn(f"#{key}", page)
        # An unread source is recorded in the audit, never in the bibliography.
        bib = (self.repo / "literature/bibliography.bib").read_text(encoding="utf-8")
        self.assertNotIn("S1385-7258(53)50042-3", bib)
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        self.assertIn("RCDS-012 Phase 0B, 2026-12-23 (issue #282)", status)
        self.assertNotIn("#282 not started", status)
        self.assertIn("### Decision packet for #286", audit)
        self.assertIn("does not express it", audit)
        # Each summary keeps the scope of the result.
        for path in ("README.md", "RESEARCH_STATUS.md", "docs/investigations/README.md", "site/index.html", "CHANGELOG.md"):
            text = (self.repo / path).read_text(encoding="utf-8")
            self.assertIn("on the frozen labeled class the baseline does not determine", text.replace("On the", "on the"), path)

    def test_phase_0c_controls_and_synthesis(self) -> None:
        """Issue #283: extra-datum controls, observation not applicable, no disposition made."""
        supplement = self.source.split("\n## Phase 0C: ", 1)[1].split("\n## ", 1)[0]
        for phrase in ("80dbda232381e03503c059db34dcfc81e85061c2", "The instruction did not name a question",
                       "$P$ is the least sufficient datum", "### Observation: not applicable", "It was not run",
                       "Why this gives no fourth ingredient", "| Bounded source-backed candidate | **None** |",
                       "not by this supplement", "No target is selected for reproduction",
                       "no reopening of the spent three-route cap", "$P$ is constant on every fiber of the pair $(B,E)$",
                       "No claim about $O$-determination is therefore made either way"):
            self.assertIn(phrase, supplement)
        self.assertEqual([f"X{n}" for n in range(1, 9)], re.findall(r"^\| (X\d),", supplement, re.M))
        anchor = "phase-0c-additional-information-controls-and-synthesis-issue-283"
        self.assertIn(f'id="{anchor}"', (self.out / self.PAGE).read_text(encoding="utf-8"))
        for path in ("research-status.html", "index.html", "docs/investigations/index.html", "changelog.html"):
            self.assertIn(f"rcds-012-preliminary-definitions.html#{anchor}", (self.out / path).read_text(encoding="utf-8"), path)

    def test_maintainer_decision_c0(self) -> None:
        """Issue #286: an express C0 disposition, not a finding or an activation."""
        decision = self.source.split("\n## Maintainer decision: C0", 1)[1].split("\n## ", 1)[0]
        for phrase in ("expressly selected **C0, no suitable bounded target**", "**Lifecycle:** Planned.",
                       "**Review:** not independently reviewed.", "It is not a proof that no such target exists",
                       "80dbda232381e03503c059db34dcfc81e85061c2", "RCDS-012 is not retired", "**not run**",
                       "No review issue or packet is created", "| Revise/defer | Offered, not selected |",
                       "| Retire | Offered, not selected |", "### Provenance of the recommendation and the decision"):
            self.assertIn(phrase, decision)
        for issue in range(280, 287):
            self.assertIn(f"/issues/{issue})", decision)
        anchor = "maintainer-decision-c0-no-suitable-bounded-target-issue-286"
        self.assertIn(f'id="{anchor}"', (self.out / self.PAGE).read_text(encoding="utf-8"))
        for path in ("research-status.html", "index.html", "docs/investigations/index.html", "changelog.html"):
            text = (self.out / path).read_text(encoding="utf-8")
            self.assertIn(f"rcds-012-preliminary-definitions.html#{anchor}", text, path)
            if path != "changelog.html":  # its Phase 0B entry keeps the wording of that date
                self.assertNotIn("the maintainer disposition in #286 is awaited", text, path)
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        rows = re.findall(r"<tr\b[^>]*>\s*<td\b[^>]*>RCDS-012</td>.*?</tr>", status, re.S)
        self.assertEqual(2, len(rows))
        for row in rows:
            self.assertIn("Phase 0 complete (C0: no suitable bounded target)", row)


class Rcds013Phase0ATests(unittest.TestCase):
    """Issue #293: definitions and one proposed target, not approval or activation."""

    PAGE = "docs/rcds-013-preliminary-definitions.html"

    @classmethod
    def setUpClass(cls) -> None:
        cls.repo = Path(__file__).resolve().parents[2]
        cls.out = Path(tempfile.mkdtemp()).resolve() / "_site"
        cls.addClassCleanup(shutil.rmtree, cls.out.parent)
        b.build(cls.repo, cls.out)
        cls.source = (cls.repo / "docs/rcds-013-preliminary-definitions.md").read_text(encoding="utf-8")

    def test_status_and_navigation(self) -> None:
        for path in ("research-status.html", "index.html", "docs/investigations/index.html", "changelog.html"):
            self.assertIn("rcds-013-preliminary-definitions.html", (self.out / path).read_text(encoding="utf-8"), path)
            assert_internal_links_resolve(self, self.out, path)
        assert_internal_links_resolve(self, self.out, self.PAGE)
        self.assertIn("docs/rcds-013-preliminary-definitions.md", (self.repo / "README.md").read_text(encoding="utf-8"))
        status = (self.out / "research-status.html").read_text(encoding="utf-8")
        rows = re.findall(r"<tr\b[^>]*>\s*<td\b[^>]*>RCDS-013</td>.*?</tr>", status, re.S)
        self.assertEqual(2, len(rows))
        for row in rows:
            self.assertIn("Planned (lifecycle); not independently reviewed (review status)", row)
        self.assertFalse((self.out / "docs/investigations/RCDS-013.html").exists())

    def test_packet_scope_and_limits(self) -> None:
        for phrase in ("No literature was searched", "no computation was recorded", "**Frozen question.**",
                       "## What the decoder is given", "## Stop criteria", "## Decision gate",
                       "**Open concern, reduced**", "**Drafting check, not evidence.**", "## Revised bounded target",
                       "*Superseded 2026-12-23 by $Q_{13}$", "### Test against the RCDS-012 concerns",
                       "**Approved for the #294 source audit**", "The approval allows a source audit only",
                       "No target is selected for reproduction"):
            self.assertIn(phrase, self.source)
        for prefix, count in (("E", 8), ("F", 6), ("N", 7)):
            self.assertEqual([f"{prefix}{n}" for n in range(1, count + 1)],
                             re.findall(rf"^\| ({prefix}\d),", self.source, re.M))
        self.assertEqual([f"D{n}" for n in range(1, 13)], re.findall(r"^\*\*(D\d+),", self.source, re.M))
        phase_0a = self.source.split("\n## Phase 0B: ", 1)[0]
        self.assertEqual("D10", re.findall(r"^\*\*(D\d+),", phase_0a, re.M)[-1])

    def test_phase_0b_source_audit(self) -> None:
        """Issue #294: sources checked and a target recommended, not selected or activated."""
        supplement = self.source.split("\n## Phase 0B: ", 1)[1].split("\n## ", 1)[0]
        for phrase in ("were **not found** in the passages checked", "**No novelty is claimed.**",
                       "Nothing is selected or activated here", "**Target $B_{13}$ (reproduction).**",
                       "Activation is a **separate** maintainer decision", "chose “Read Dean and Keller first”", "were not found there either.**",
                       "were not found in Avann either.**", "L1 should be credited to Avann's Theorem 1",
                       "It is spent.", "| C0, no suitable bounded target | Not recommended",
                       "**This record uses the letters the other way round:**"):
            self.assertIn(phrase, supplement)
        page = (self.out / self.PAGE).read_text(encoding="utf-8")
        anchor = "phase-0b-source-audit-and-target-recommendation-issue-294"
        self.assertIn(f'id="{anchor}"', page)
        for url in ("https://arxiv.org/abs/1311.2219v1", "https://arxiv.org/abs/gr-qc/9904062v3",
                    "https://arxiv.org/abs/0706.3750v4"):
            self.assertIn(url, page)
        for path in ("research-status.html", "index.html", "docs/investigations/index.html", "changelog.html"):
            self.assertIn(f"rcds-013-preliminary-definitions.html#{anchor}", (self.out / path).read_text(encoding="utf-8"), path)
        for path in ("research-status.html", "index.html", "docs/investigations/index.html"):
            self.assertNotIn("No source was searched", (self.out / path).read_text(encoding="utf-8"), path)

    def test_maintainer_decision_revise_defer(self) -> None:
        """Issue #294: Revise/defer keeps the candidate on record without selecting it."""
        decision = self.source.split("\n## Maintainer decision: Revise/defer", 1)[1].split("\n## ", 1)[0]
        for phrase in ("chose **Revise/defer**", "**not selected**", "Offered, not selected", "Not authorized",
                       "This is not a finding that no suitable target exists"):
            self.assertIn(phrase, decision)
        anchor = "maintainer-decision-revisedefer-issue-294"
        self.assertIn(f'id="{anchor}"', (self.out / self.PAGE).read_text(encoding="utf-8"))
        for path in ("research-status.html", "index.html", "docs/investigations/index.html"):
            text = (self.out / path).read_text(encoding="utf-8")
            self.assertIn(f"rcds-013-preliminary-definitions.html#{anchor}", text, path)
            self.assertNotIn("The maintainer's target decision is awaited", text, path)

    def test_phase_0c_structural_change(self) -> None:
        """Issue #295: planning-only propositions, without a target or an activation."""
        section = self.source.split("\n## Phase 0C: ", 1)[1].split("\n## ", 1)[0]
        for phrase in ("**Planning only; not independently reviewed.**", "**Dependency not met.**", "The maintainer chose **planning only**",
                       "**exactly when $x$ and $y$ are incomparable**", "| Reproduction | **None attempted.**",
                       "**Drafting check, not evidence.**", "No novelty is claimed.",
                       "nothing is activated, and #296 to #300 are not authorized"):
            self.assertIn(phrase, section)
        self.assertEqual([f"V{n}" for n in range(1, 6)], re.findall(r"^\*\*(V\d),", section, re.M))
        self.assertEqual([f"W{n}" for n in range(1, 10)], re.findall(r"^\| (W\d), [^|]*\|[^|]*\|[^|]*\|[^|]*\|[^|]*\|$", section, re.M))
        anchor = "phase-0c-outcome-induced-structural-change-issue-295"
        self.assertIn(f'id="{anchor}"', (self.out / self.PAGE).read_text(encoding="utf-8"))
        for path in ("research-status.html", "index.html", "docs/investigations/index.html", "changelog.html"):
            self.assertIn(f"rcds-013-preliminary-definitions.html#{anchor}", (self.out / path).read_text(encoding="utf-8"), path)

    def test_phase_0d_recovery(self) -> None:
        """Issue #296: planning-only recovery statements, with side information counted."""
        section = self.source.split("\n## Phase 0D: ", 1)[1].split("\n## ", 1)[0]
        for phrase in ("**Planning only; not independently reviewed.**", "**Dependency not met.**",
                       "**The result alone never identifies the original**", "### Information-access inventory",
                       "| A6, event log |", "**No memory claim.**", "| Reproduction | **None attempted.**",
                       "**Drafting check, not evidence.**", "No novelty is claimed.",
                       "nothing is activated, and #297 to #300 are not authorized"):
            self.assertIn(phrase, section)
        self.assertEqual([f"M{n}" for n in range(1, 7)], re.findall(r"^\*\*(M\d),", section, re.M))
        self.assertEqual([f"Z{n}" for n in range(1, 10)], re.findall(r"^\| (Z\d), [^|]*\|[^|]*\|[^|]*\|[^|]*\|$", section, re.M))
        status = (self.repo / "RESEARCH_STATUS.md").read_text(encoding="utf-8")
        for record, phases in (("RCDS-012", "0A–0C"), ("RCDS-013", "0A–0H")):
            self.assertRegex(status, rf"(?m)^\| {record} \|.*Phases {phases} packet only")
        fibre = section.split("### Table 1", 1)[1].split("### Table 2", 1)[0]
        self.assertEqual(3, len(re.findall(r"^\|.*\| No \|", fibre, re.M)))
        self.assertEqual(4, len(re.findall(r"^\|.*\| Yes \|", fibre, re.M)))
        anchor = "phase-0d-recovery-of-the-original-the-outcome-and-their-traces-issue-296"
        self.assertIn(f'id="{anchor}"', (self.out / self.PAGE).read_text(encoding="utf-8"))
        for path in ("research-status.html", "index.html", "docs/investigations/index.html", "changelog.html"):
            self.assertIn(f"rcds-013-preliminary-definitions.html#{anchor}", (self.out / path).read_text(encoding="utf-8"), path)

    def test_phase_0e_horizon_access(self) -> None:
        """Issue #297: planning-only horizon access, with the kept reading counted as side information."""
        section = self.source.split("\n## Phase 0E: ", 1)[1].split("\n## ", 1)[0]
        for phrase in ("**Planning only; not independently reviewed.**", "**Dependency not met.**",
                       "**D11, observer family and reading.**", "### Table 3: separation, non-separation and update witnesses",
                       "### Overlap audit", "**Not a physical horizon.**", "Nothing here shows that a structure or an observer has memory.",
                       "| Reproduction | **None attempted.**", "**Drafting check, not evidence.**", "no novelty is claimed",
                       "nothing is activated, and #298 to #300 are not authorized"):
            self.assertIn(phrase, section)
        self.assertEqual([f"Y{n}" for n in range(1, 6)], re.findall(r"^\*\*(Y\d),", section, re.M))
        self.assertEqual([f"X{n}" for n in range(1, 11)], re.findall(r"^\| (X\d+), [^|]*\|[^|]*\|[^|]*\|[^|]*\|$", section, re.M))
        anchor = "phase-0e-access-to-surviving-traces-from-an-observational-horizon-issue-297"
        self.assertIn(f'id="{anchor}"', (self.out / self.PAGE).read_text(encoding="utf-8"))
        for path in ("research-status.html", "index.html", "docs/investigations/index.html", "changelog.html"):
            self.assertIn(f"rcds-013-preliminary-definitions.html#{anchor}", (self.out / path).read_text(encoding="utf-8"), path)

    def test_phase_0f_event_order(self) -> None:
        """Issue #298: planning-only order and path recovery, without a claim about time."""
        section = self.source.split("\n## Phase 0F: ", 1)[1].split("\n## ", 1)[0]
        for phrase in ("**Planning only; not independently reviewed.**", "**Dependency not met.**",
                       "**D12, step map and composition.**", "### What each access recovers", "### Table 4: path witnesses",
                       "**Circularity check.**", "**No emergence of time.**", "| Reproduction | **None attempted.**",
                       "**Drafting check, not evidence.**", "no novelty is claimed",
                       "nothing is activated, and #299 and #300 are not authorized"):
            self.assertIn(phrase, section)
        self.assertEqual([f"L{n}" for n in range(3, 11)], re.findall(r"^\*\*(L\d+),", section, re.M))
        self.assertEqual([f"PW{n}" for n in range(1, 13)], re.findall(r"^\| (PW\d+), [^|]*\|[^|]*\|[^|]*\|[^|]*\|$", section, re.M))
        anchor = "phase-0f-reconstructing-event-order-and-path-issue-298"
        self.assertIn(f'id="{anchor}"', (self.out / self.PAGE).read_text(encoding="utf-8"))
        for path in ("research-status.html", "index.html", "docs/investigations/index.html", "changelog.html"):
            self.assertIn(f"rcds-013-preliminary-definitions.html#{anchor}", (self.out / path).read_text(encoding="utf-8"), path)

    def test_phase_0g_specimen(self) -> None:
        """Issue #299: a C# specimen without activation, whose stated counts match the C# tests."""
        section = self.source.split("\n## Phase 0G: ", 1)[1].split("\n## ", 1)[0]
        for phrase in ("**Planning only; not independently reviewed.**", "**Dependency not met, and how it was handled.**",
                       "**the C# specimen only, no activation**", "**It proves none of the statements**",
                       "### What was not computed", "### Failures investigated", "### Preliminary decision packet",
                       "| Interactive Laboratory presentation | **Not added.**", "no novelty is claimed",
                       "nothing is activated, and #300 is not authorized"):
            self.assertIn(phrase, section)
        self.assertEqual([f"R{n}" for n in range(1, 5)], re.findall(r"^\| (R\d) \|", section, re.M))
        tests = self.repo / "tests/RCDS.Core.Tests/Rcds013"
        for name in ("StructuralChangeTests", "RecoveryTests", "HorizonTests", "HistoryTests"):
            self.assertIn(f"`{name}`", section)
            self.assertTrue((tests / f"{name}.cs").is_file(), name)
        for name in re.findall(r"^\| `(\w+)` \|", section, re.M):
            sources = (self.repo / "src/RCDS.Core/Rcds013").glob("*.cs")
            self.assertTrue(any(re.search(rf"\b(class|record|struct) {name}\b", path.read_text(encoding="utf-8"))
                                for path in sources), name)
        rows = {int(n): [cell.strip().replace(",", "") for cell in rest.split("|")]
                for n, rest in re.findall(r"^\| (\d) \| (.*) \|$", section, re.M)}
        steps = (tests / "StructuralChangeTests.cs").read_text(encoding="utf-8")
        histories = (tests / "HistoryTests.cs").read_text(encoding="utf-8")
        for n in range(1, 6):
            self.assertIn(f"[InlineData({', '.join([str(n), *rows[n][:3]])})]", steps)
        for n in range(1, 5):
            self.assertIn(f"[InlineData({', '.join([str(n), *rows[n][3:]])})]", histories)
        anchor = "phase-0g-bounded-c-specimen-and-synthesis-issue-299"
        self.assertIn(f'id="{anchor}"', (self.out / self.PAGE).read_text(encoding="utf-8"))
        for path in ("research-status.html", "index.html", "docs/investigations/index.html", "changelog.html"):
            self.assertIn(f"rcds-013-preliminary-definitions.html#{anchor}", (self.out / path).read_text(encoding="utf-8"), path)

    def test_phase_0h_rectification(self) -> None:
        """Issue #300: the public pages state the standing disposition; the laboratory explorer stays planning-only."""
        section = self.source.split("\n## Phase 0H: ", 1)[1].split("\n## ", 1)[0]
        for phrase in ("**Planning only; not independently reviewed.**", "### Consistency matrix", "### Not verified here",
                       "No target is selected and nothing is activated", "**retain Revise/defer and add a bounded Interactive Laboratory explorer**", "**planning-only explorer**", "No release is authorized"):
            self.assertIn(phrase, section)
        matrix = section.split("### Consistency matrix", 1)[1].split("\n### ", 1)[0]
        rows = [line for line in matrix.splitlines() if line.startswith("| ")]
        self.assertEqual(11, len(rows))
        self.assertTrue(all(row.count(" | ") == 6 for row in rows[2:]))
        anchor = "phase-0h-final-rectification-of-the-site-preprint-and-laboratory-issue-300"
        self.assertIn(f'id="{anchor}"', (self.out / self.PAGE).read_text(encoding="utf-8"))
        for path in ("research-status.html", "index.html", "docs/investigations/index.html", "changelog.html"):
            text = (self.out / path).read_text(encoding="utf-8")
            self.assertIn(f"rcds-013-preliminary-definitions.html#{anchor}", text, path)
            self.assertNotIn("there is no laboratory page", text, path)
            self.assertNotIn("still missing. #300 is not authorized", text, path)

    def test_expansion_phase_e0(self) -> None:
        """Issue #319: typed models and controls in a separate record; no target, code or activation."""
        source = (self.repo / "docs/rcds-013-expansion-preliminary-definitions.md").read_text(encoding="utf-8")
        for phrase in ("**not independently reviewed**", "No novelty is claimed", "**High for every model.**",
                       "No target is selected for reproduction, nothing is activated", "## Recommendation"):
            self.assertIn(phrase, source)
        self.assertEqual([f"TS{n}" for n in range(1, 10)], re.findall(r"^\*\*(TS\d+),", source, re.M))
        self.assertEqual([f"TC{n}" for n in range(1, 13)], re.findall(r"^\| (TC\d+), ", source, re.M))
        matrix = source.split("\n## Falsification matrix", 1)[1].split("\n## ", 1)[0]
        rows = [line for line in matrix.splitlines() if re.match(r"\| \d\. ", line)]
        self.assertEqual(9, len(rows))
        self.assertTrue(all(row.count(" | ") == 5 for row in rows))
        page = "docs/rcds-013-expansion-preliminary-definitions.html"
        assert_internal_links_resolve(self, self.out, page)
        for path in ("research-status.html", "changelog.html"):
            self.assertIn("rcds-013-expansion-preliminary-definitions.html", (self.out / path).read_text(encoding="utf-8"), path)

    def test_expansion_phase_e1(self) -> None:
        """Issue #320: the audit cites checked sources and records the C0 decision without selecting or activating a target."""
        source = (self.repo / "docs/rcds-013-expansion-preliminary-definitions.md").read_text(encoding="utf-8")
        audit = source.split("\n## Phase E1: source audit", 1)[1].split("\n## ", 1)[0]
        for phrase in ("**Planning only; not independently reviewed.**", "**C0: no suitable bounded target for this expansion.**",
                       "No target is selected, nothing is activated", "#321 to #326 are not authorized",
                       "Strongest candidate, not recommended"):
            self.assertIn(phrase, audit)
        self.assertEqual(["AU1", "AU2", "AU3"], re.findall(r"^\*\*(AU\d+),", audit, re.M))
        bibliography = (self.repo / "literature/bibliography.bib").read_text(encoding="utf-8")
        for key in ("henson2017onset", "koziel2020uniform", "goranci2025fully", "arrighi2026causal", "aho1972transitive",
                    "bouc2013posetofposets", "dean1968natural", "avann1972lattice"):
            self.assertIn(f"[@{key}]", audit)
            self.assertEqual(1, bibliography.count(f"{{{key},"), key)
        decision = source.split("\n## Maintainer decision: C0 for the expansion", 1)[1].split("\n## ", 1)[0]
        self.assertIn("chose **C0: no suitable bounded target**", decision)
        self.assertIn("Unchanged: Planned, under Revise/defer, not independently reviewed", decision)
        self.assertNotIn("decision is pending", source)
        anchor = 'id="phase-e1-source-audit-and-target-recommendation-issue-320"'
        self.assertIn(anchor, (self.out / "docs/rcds-013-expansion-preliminary-definitions.html").read_text(encoding="utf-8"))

    def test_expansion_phase_e2_planning_only(self) -> None:
        """Issue #321: planning on hidden names and partial views keeps C0 and selects or activates nothing."""
        source = (self.repo / "docs/rcds-013-expansion-preliminary-definitions.md").read_text(encoding="utf-8")
        phase = source.split("\n## Phase E2, planning only", 1)[1].split("\n## ", 1)[0]
        for phrase in ("**Planning only; not independently reviewed.**", "**C0 stands.**",
                       "No target is selected, nothing is activated", "#322 to #326 are not authorized",
                       "does not support a novelty claim"):
            self.assertIn(phrase, phase)
        self.assertEqual([f"UH{n}" for n in range(1, 7)], re.findall(r"^\*\*(UH\d+),", phase, re.M))
        bibliography = (self.repo / "literature/bibliography.bib").read_text(encoding="utf-8")
        for key in ("stolee2011isomorph", "ivanov2026pseudosimilarity", "dowker2020covariant"):
            self.assertIn(f"[@{key}]", phase)
            self.assertEqual(1, bibliography.count(f"{{{key},"), key)
        anchor = "phase-e2-planning-only-hidden-names-and-partial-views-issue-321"
        self.assertIn(f'id="{anchor}"', (self.out / "docs/rcds-013-expansion-preliminary-definitions.html").read_text(encoding="utf-8"))
        for path in ("research-status.html", "changelog.html"):
            self.assertIn(anchor, (self.out / path).read_text(encoding="utf-8"), path)

    def test_expansion_phase_e3_planning_only(self) -> None:
        """Issue #322: planning on reorganization and competing histories keeps C0 and selects or activates nothing."""
        source = (self.repo / "docs/rcds-013-expansion-preliminary-definitions.md").read_text(encoding="utf-8")
        phase = source.split("\n## Phase E3, planning only", 1)[1].split("\n## ", 1)[0]
        for phrase in ("**Planning only; not independently reviewed.**", "**C0 stands.**",
                       "No target is selected, nothing is activated", "#323 to #326 are not authorized",
                       "does not support a novelty claim", "no emergence of time is claimed"):
            self.assertIn(phrase, phase)
        self.assertEqual([f"RH{n}" for n in range(1, 8)], re.findall(r"^\*\*(RH\d+),", phase, re.M))
        bibliography = (self.repo / "literature/bibliography.bib").read_text(encoding="utf-8")
        for key in ("boydelatour2021parallel", "diekert2012logspace", "devisme2016strategies"):
            self.assertIn(f"[@{key}]", phase)
            self.assertEqual(1, bibliography.count(f"{{{key},"), key)
        anchor = "phase-e3-planning-only-reorganization-and-competing-histories-issue-322"
        self.assertIn(f'id="{anchor}"', (self.out / "docs/rcds-013-expansion-preliminary-definitions.html").read_text(encoding="utf-8"))
        for path in ("research-status.html", "changelog.html"):
            self.assertIn(anchor, (self.out / path).read_text(encoding="utf-8"), path)

    def test_expansion_phase_e4_planning_only(self) -> None:
        """Issue #323: planning on state rules and stored history keeps C0 and selects or activates nothing."""
        source = (self.repo / "docs/rcds-013-expansion-preliminary-definitions.md").read_text(encoding="utf-8")
        phase = source.split("\n## Phase E4, planning only", 1)[1].split("\n## ", 1)[0]
        for phrase in ("**Planning only; not independently reviewed.**", "**C0 stands.**",
                       "No target is selected, nothing is activated", "#324 to #326 are not authorized",
                       "does not support a novelty claim", "### Data-access ledger"):
            self.assertIn(phrase, phase)
        self.assertEqual([f"SH{n}" for n in range(1, 8)], re.findall(r"^\*\*(SH\d+),", phase, re.M))
        bibliography = (self.repo / "literature/bibliography.bib").read_text(encoding="utf-8")
        for key in ("vester2013alternating", "shalizi2001computational", "cardinal2017shelling"):
            self.assertIn(f"[@{key}]", phase)
            self.assertEqual(1, bibliography.count(f"{{{key},"), key)
        anchor = "phase-e4-planning-only-state-rules-and-stored-history-issue-323"
        self.assertIn(f'id="{anchor}"', (self.out / "docs/rcds-013-expansion-preliminary-definitions.html").read_text(encoding="utf-8"))
        for path in ("research-status.html", "changelog.html"):
            self.assertIn(anchor, (self.out / path).read_text(encoding="utf-8"), path)


    def test_expansion_phase_e5_planning_only(self) -> None:
        """Issue #324: planning on what a final reading can recover keeps C0 and selects or activates nothing."""
        source = (self.repo / "docs/rcds-013-expansion-preliminary-definitions.md").read_text(encoding="utf-8")
        phase = source.split("\n## Phase E5, planning only", 1)[1].split("\n## ", 1)[0]
        for phrase in ("**Planning only; not independently reviewed.**", "**C0 stands.**",
                       "No target is selected, nothing is activated", "#325 and #326 are not authorized",
                       "does not support a novelty claim", "It is not a physical, causal or event horizon",
                       "### Recovery matrix: final reading only", "### Positive and negative witnesses"):
            self.assertIn(phrase, phase)
        self.assertEqual([f"IR{n}" for n in range(1, 9)], re.findall(r"^\*\*(IR\d+),", phase, re.M))
        bibliography = (self.repo / "literature/bibliography.bib").read_text(encoding="utf-8")
        for key in ("nguyen2023poset", "liu2019ppartition", "vandeberg2026sparse"):
            self.assertIn(f"[@{key}]", phase)
            self.assertEqual(1, bibliography.count(f"{{{key},"), key)
        anchor = "phase-e5-planning-only-what-a-final-reading-can-recover-issue-324"
        self.assertIn(f'id="{anchor}"', (self.out / "docs/rcds-013-expansion-preliminary-definitions.html").read_text(encoding="utf-8"))
        for path in ("research-status.html", "changelog.html"):
            self.assertIn(anchor, (self.out / path).read_text(encoding="utf-8"), path)


    def test_expansion_phase_e6_specimen(self) -> None:
        """Issue #325: a C# specimen under C0, whose stated counts and types match the C# sources."""
        source = (self.repo / "docs/rcds-013-expansion-preliminary-definitions.md").read_text(encoding="utf-8")
        phase = source.split("\n## Phase E6: ", 1)[1].split("\n## ", 1)[0]
        for phrase in ("**Planning only; not independently reviewed.**", "**It proves none of the statements**", "**C0 stands.**",
                       "No target is selected, nothing is activated", "#326 is not authorized", "no novelty is claimed",
                       "### Claim ledger", "### What Phase E6 did not compute", "### Failures investigated in Phase E6"):
            self.assertIn(phrase, phase)
        sources = [path.read_text(encoding="utf-8") for path in (self.repo / "src/RCDS.Core/Rcds013Expansion").glob("*.cs")]
        for name in re.findall(r"^\| `(\w+)` \|", phase, re.M):
            self.assertTrue(any(re.search(rf"\bclass {name}\b|\brecord {name}\b", text) for text in sources), name)
        tests = (self.repo / "tests/RCDS.Core.Tests/Rcds013Expansion/ModelTests.cs").read_text(encoding="utf-8")
        rows = re.findall(r"^\| (\d) \| (.*) \|$", phase, re.M)
        self.assertEqual(["1", "2", "3", "4", "5"], [n for n, _ in rows])
        for n, rest in rows:
            values = [cell.strip().replace(",", "") for cell in rest.split("|")]
            self.assertIn(f"[InlineData({', '.join([n, *values])})]", tests)
        anchor = "phase-e6-bounded-c-specimen-and-synthesis-issue-325"
        self.assertIn(f'id="{anchor}"', (self.out / "docs/rcds-013-expansion-preliminary-definitions.html").read_text(encoding="utf-8"))
        for path in ("research-status.html", "changelog.html"):
            self.assertIn(anchor, (self.out / path).read_text(encoding="utf-8"), path)

    def test_expansion_phase_e7_presentation(self) -> None:
        """Issue #326: the crosswalk names real tests, keeps C0 and Revise/defer apart and opens no review."""
        source = (self.repo / "docs/rcds-013-expansion-preliminary-definitions.md").read_text(encoding="utf-8")
        phase = source.split("\n## Phase E7: ", 1)[1].split("\n## ", 1)[0]
        for phrase in ("**Planning only; not independently reviewed.**", "### Two programmes kept apart",
                       "### Presentation crosswalk", "### What the public pages must not say", "### Review route",
                       "No target is selected, nothing is activated", "none is opened here", "Not covered by #315",
                       "RCDS-013 stays Planned under Revise/defer", "b4be8e4246ebbb4642a7b00e890d39ec903bd50d"):
            self.assertIn(phrase, phase)
        crosswalk = phase.split("### Presentation crosswalk", 1)[1].split("\n### ", 1)[0]
        rows = [line for line in crosswalk.splitlines() if line.startswith("| ")]
        self.assertEqual(11, len(rows))
        self.assertTrue(all(row.count(" | ") == 4 for row in rows[2:]))
        names = set(re.findall(r"`(\w+Tests)`", crosswalk))
        self.assertEqual({"ModelTests", "HiddenNameTests", "RewiringTests", "StoredHistoryTests", "FinalReadingTests"}, names)
        for name in names:
            self.assertTrue((self.repo / f"tests/RCDS.Core.Tests/Rcds013Expansion/{name}.cs").is_file(), name)
        anchor = "phase-e7-presentation-on-the-site-preprint-and-laboratory-issue-326"
        self.assertIn(f'id="{anchor}"', (self.out / "docs/rcds-013-expansion-preliminary-definitions.html").read_text(encoding="utf-8"))
        for path in ("research-status.html", "index.html", "docs/investigations/index.html", "changelog.html"):
            text = (self.out / path).read_text(encoding="utf-8")
            self.assertIn(f"rcds-013-expansion-preliminary-definitions.html#{anchor}", text, path)
            self.assertIn("#maintainer-decision-c0-for-the-expansion-issue-320", text, path)

    def test_expansion_closing_review(self) -> None:
        """Issue #318: every acceptance criterion has a result, the unmet one is stated and C0 is unchanged."""
        source = (self.repo / "docs/rcds-013-expansion-preliminary-definitions.md").read_text(encoding="utf-8")
        review = source.split("\n## Closing review of parent issue #318", 1)[1].split("\n## ", 1)[0]
        rows = [line for line in review.splitlines() if line.startswith("| ")]
        self.assertEqual(["Met, within bounded searches", "**Not met as worded**", "Not applicable", "Met", "Met"],
                         [row.split(" | ")[1] for row in rows[2:]])
        for phrase in ("**Planning only; not independently reviewed.**", "They did not reverse C0",
                       "No target was approved", "Parent issue #318 remains open",
                       "Any exception and closure require an explicit maintainer decision",
                       "### Maintainer disposition of #318",
                       "without retroactively treating the criterion as satisfied",
                       "RCDS-013 stays Planned under Revise/defer",
                       "nothing is activated", "stays open, covers the add-only packet only"):
            self.assertIn(phrase, review)
        page = "docs/rcds-013-expansion-preliminary-definitions.html"
        anchor = "closing-review-of-parent-issue-318"
        self.assertIn(f'id="{anchor}"', (self.out / page).read_text(encoding="utf-8"))
        assert_internal_links_resolve(self, self.out, page)
        for path in ("research-status.html", "changelog.html"):
            self.assertIn(f"{page}#{anchor}", (self.out / path).read_text(encoding="utf-8"), path)


if __name__ == "__main__":
    unittest.main()
