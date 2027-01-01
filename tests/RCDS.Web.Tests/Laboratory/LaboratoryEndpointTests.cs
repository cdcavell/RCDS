using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using RCDS.Web.Tests.Extensions;
using RCDS.Web.Tests.Infrastructure;

namespace RCDS.Web.Tests.Laboratory;

/// <summary>
/// Integration checks for the issue #93 laboratory routes under the shipped configuration, in which every other
/// route requires an authenticated user.
/// </summary>
public sealed class LaboratoryEndpointTests
{
    private const string _statusLabel =
        "Finite-dimensional computational demonstration; accepted by the maintainer, independent human review pending";

    [Theory]
    [InlineData("/Laboratory/Rcds005")]
    [InlineData("/Laboratory/Rcds005/Unfold")]
    [InlineData("/Laboratory/Rcds005/Norm")]
    [InlineData("/Laboratory/Rcds005/Linearity")]
    [InlineData("/Laboratory/Rcds005/Order")]
    [InlineData("/Laboratory/Rcds005/Observation")]
    public async Task LaboratoryPages_AreAnonymous_AndCarryTheStatusLabel(string path)
    {
        using var factory = CreateShippedConfigurationFactory();
        using HttpClient client = factory.CreateHttpsClient();

        using HttpResponseMessage response = await client.GetAsync(path, TestContext.Current.CancellationToken);
        string body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains(_statusLabel, body, StringComparison.Ordinal);
        Assert.Contains("/css/laboratory.css?v=", body, StringComparison.Ordinal);
        Assert.Contains("https://github.com/cdcavell/RCDS/issues/21", body, StringComparison.Ordinal);
        Assert.DoesNotContain("<script", body, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("/Laboratory/Rcds006")]
    [InlineData("/Laboratory/Rcds006/Pair")]
    [InlineData("/Laboratory/Rcds006/Family")]
    public async Task Rcds006Pages_AreAnonymous_AndCarryTheirOwnStatusLabel(string path)
    {
        string body = await GetBodyAsync(path);

        Assert.Contains("Finite-dimensional exact linear demonstration; independent human review pending", body, StringComparison.Ordinal);
        Assert.Contains("https://github.com/cdcavell/RCDS/issues/89", body, StringComparison.Ordinal);
        Assert.Contains("docs/investigations/RCDS-006.md", body, StringComparison.Ordinal);
        Assert.DoesNotContain("https://github.com/cdcavell/RCDS/issues/21", body, StringComparison.Ordinal);
        Assert.DoesNotContain("<script", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task LandingPage_IsAnonymous_AndNamesEveryReviewIssue()
    {
        string body = await GetBodyAsync("/Laboratory");

        Assert.Contains("Finite computational demonstration; independent human review pending", body, StringComparison.Ordinal);
        foreach (string issue in new[] { "122", "141", "104", "187", "21", "89", "204" })
        {
            Assert.Contains($"https://github.com/cdcavell/RCDS/issues/{issue}\"", body, StringComparison.Ordinal);
        }

        Assert.Contains("/css/laboratory.css?v=", body, StringComparison.Ordinal);
        Assert.DoesNotContain("<script", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task LandingPage_LinksAllSpecimensInNumericalOrder()
    {
        string body = await GetBodyAsync("/Laboratory");

        const string rcds001 = "<h3><a href=\"/Laboratory/Rcds001\">";
        const string rcds002 = "<h3><a href=\"/Laboratory/Rcds002\">";
        const string rcds003 = "<h3><a href=\"/Laboratory/Rcds003\">";
        const string rcds004 = "<h3><a href=\"/Laboratory/Rcds004\">";
        const string rcds005 = "<h3><a href=\"/Laboratory/Rcds005\">";
        const string rcds006 = "<h3><a href=\"/Laboratory/Rcds006\">";
        const string rcds007 = "<h3><a href=\"/Laboratory/Rcds007\">";
        Assert.Contains(rcds001, body, StringComparison.Ordinal);
        Assert.Contains(rcds002, body, StringComparison.Ordinal);
        Assert.Contains(rcds003, body, StringComparison.Ordinal);
        Assert.Contains(rcds004, body, StringComparison.Ordinal);
        Assert.Contains(rcds005, body, StringComparison.Ordinal);
        Assert.Contains(rcds006, body, StringComparison.Ordinal);
        Assert.Contains(rcds007, body, StringComparison.Ordinal);
        Assert.True(body.IndexOf(rcds001, StringComparison.Ordinal) < body.IndexOf(rcds002, StringComparison.Ordinal));
        Assert.True(body.IndexOf(rcds002, StringComparison.Ordinal) < body.IndexOf(rcds003, StringComparison.Ordinal));
        Assert.True(body.IndexOf(rcds003, StringComparison.Ordinal) < body.IndexOf(rcds004, StringComparison.Ordinal));
        Assert.True(body.IndexOf(rcds004, StringComparison.Ordinal) < body.IndexOf(rcds005, StringComparison.Ordinal));
        Assert.True(body.IndexOf(rcds005, StringComparison.Ordinal) < body.IndexOf(rcds006, StringComparison.Ordinal));
        Assert.True(body.IndexOf(rcds006, StringComparison.Ordinal) < body.IndexOf(rcds007, StringComparison.Ordinal));
        Assert.Contains("https://github.com/cdcavell/RCDS/issues/89", body, StringComparison.Ordinal);
        Assert.Contains("https://github.com/cdcavell/RCDS/issues/91", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task LandingPage_DistinguishesPlanningFromComputationalSpecimens()
    {
        string body = await GetBodyAsync("/Laboratory");

        Assert.Contains("Planning-only investigations", body, StringComparison.Ordinal);
        Assert.Contains("No target is selected or activated", body, StringComparison.Ordinal);
        Assert.Contains("Revise/defer is not C0", body, StringComparison.Ordinal);
        foreach ((string number, int issue) in new[] { ("008", 232), ("009", 250), ("010", 266), ("011", 276) })
        {
            Assert.Contains($"id=\"rcds-{number}-planning\"", body, StringComparison.Ordinal);
            Assert.Contains($"/Laboratory#rcds-{number}-planning", body, StringComparison.Ordinal);
            Assert.Contains($"https://github.com/cdcavell/RCDS/issues/{issue}", body, StringComparison.Ordinal);
            Assert.DoesNotContain($"/Laboratory/Rcds{number}", body, StringComparison.Ordinal);
        }

        Assert.Contains("acyclicity quotient candidate remains unselected and unactivated", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task LandingPage_ShowsRetiredProposalsAsReadOnlyCloseouts()
    {
        string body = await GetBodyAsync("/Laboratory");

        Assert.Contains("Retired unregistered proposals", body, StringComparison.Ordinal);
        Assert.Contains("least worst-case alphabet size is three", body, StringComparison.Ordinal);
        Assert.Contains("exact one-deletion promise", body, StringComparison.Ordinal);
        Assert.Contains("but only up to reversal", body, StringComparison.Ordinal);
        Assert.Contains("no choice of direction can respect every symmetry of the unmarked tree", body, StringComparison.Ordinal);
        Assert.Contains("If both are invariant, selecting one requires a further convention", body, StringComparison.Ordinal);
        Assert.Contains("every simple cycle has an even number of unequal constraints", body, StringComparison.Ordinal);
        Assert.Contains("there are exactly two kinds, of algebraic orders 3 and 4", body, StringComparison.Ordinal);
        Assert.Contains("the two cycle neighbors of each vertex have equal degree", body, StringComparison.Ordinal);
        Assert.Contains("The rule is literally unique exactly when one full pairing exists", body, StringComparison.Ordinal);
        Assert.Contains("Uniqueness up to symmetry is a separate question", body, StringComparison.Ordinal);
        Assert.Contains("The reference pairing is used for the test, not supplied as additional information", body, StringComparison.Ordinal);
        Assert.Contains("yet the set of vertices it could newly link to in one further move can change", body, StringComparison.Ordinal);
        Assert.Contains("only if it is linked to exactly one of the three", body, StringComparison.Ordinal);
        Assert.Contains("The links determine which moves are allowed, not which move happens", body, StringComparison.Ordinal);
        Assert.Contains("does not show that structures in general are constituted by observation", body, StringComparison.Ordinal);
        Assert.Contains("only in one of them can it gain a seventh neighbor", body, StringComparison.Ordinal);
        Assert.Contains("does not show that a structure determines its own rule or its own horizon", body, StringComparison.Ordinal);
        Assert.Contains("on the one torus examined, no move does", body, StringComparison.Ordinal);
        Assert.Contains("This does not show that the kind of surface is the cause", body, StringComparison.Ordinal);
        Assert.Contains("On this same torus, two points with the same view have different possible next views", body, StringComparison.Ordinal);
        Assert.Contains("not impossibility", body, StringComparison.OrdinalIgnoreCase);
        foreach ((string number, int issue, string commit) in new[]
        {
            ("014", 445, "e2eb013740033cf7cdfeb2db9c9b46d1035d915b"),
            ("015", 452, "eeed84a16ba9a00abf721df731cd176a79c5da86"),
            ("016", 460, "30b8cefea2da69187a7601e85d0195a1047e1322"),
            ("017", 468, "16ac4406cf292cac00985c902c0567c3bcb487ac"),
            ("018", 477, "6933da20c30121ec3d0a5371da6826f77bf74494"),
            ("019", 485, "82fba6f367851898c70703a89a875859e4db45b3"),
            ("020", 493, "3cf5c1317561cee5ae12b3ea0cb7402c225918f4"),
            ("021", 537, "0a2c632a9cba03542e12fb8de384839781900954"),
            ("022", 543, "7cdff729e558cb56c53cfedd2f54a92a1d3faebb"),
            ("023", 552, "c84feb41b6df9312f126dd46c9e05bf7771904be"),
            ("024", 557, "7822ba861597d75c68fada5a909e9c6d44479112")
        })
        {
            Assert.Contains($"id=\"rcds-{number}-closeout\"", body, StringComparison.Ordinal);
            Assert.Contains($"/Laboratory#rcds-{number}-closeout", body, StringComparison.Ordinal);
            Assert.Contains($"blob/{commit}/docs/rcds-{number}-overlap-check.md#closeout-c0-no-suitable-bounded-target-issue-{issue}", body, StringComparison.Ordinal);
            Assert.DoesNotContain($"/Laboratory/Rcds{number}", body, StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task LandingPage_ShowsFourRecordSynthesisAsReadOnlyCard()
    {
        string body = await GetBodyAsync("/Laboratory");

        Assert.Contains("id=\"four-record-synthesis\"", body, StringComparison.Ordinal);
        Assert.Contains("/Laboratory#four-record-synthesis", body, StringComparison.Ordinal);
        Assert.Contains("no supported formal bridge between the four records", body, StringComparison.Ordinal);
        Assert.Contains("every row is provisional and not independently reviewed", body, StringComparison.Ordinal);
        Assert.Contains("This card is read-only and has no calculator", body, StringComparison.Ordinal);
        Assert.Contains("blob/6dc63d954c56ca0b79e9fca76ae348e8bdacccd8/docs/rcds-observation-and-transformation-synthesis.md#phase-s4-supported-connections-gaps-and-decision-packet-issue-502", body, StringComparison.Ordinal);
        Assert.Contains("blob/main/docs/rcds-observation-and-transformation-synthesis.md#phase-s5-public-presentation-and-closeout-issue-503", body, StringComparison.Ordinal);
        Assert.DoesNotContain("/Laboratory/Synthesis", body, StringComparison.Ordinal);

        int cardStart = body.IndexOf("id=\"four-record-synthesis\"", StringComparison.Ordinal);
        int cardEnd = body.IndexOf("</article>", cardStart, StringComparison.Ordinal);
        Assert.True(cardEnd > cardStart);
        string card = body[cardStart..cardEnd];
        Assert.Contains("not independently reviewed", card, StringComparison.Ordinal);
        Assert.DoesNotContain("<form", card, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<input", card, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<button", card, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("/Laboratory/", card, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task LandingPage_ShowsRcds012PlanningAndRecordedControls()
    {
        string body = await GetBodyAsync("/Laboratory");
        Assert.Contains("id=\"rcds-012-planning\"", body, StringComparison.Ordinal);
        Assert.Contains("/Laboratory#rcds-012-planning", body, StringComparison.Ordinal);
        Assert.Contains("#maintainer-decision-c0-no-suitable-bounded-target-issue-286", body, StringComparison.Ordinal);
        Assert.Contains("/docs/rcds-012-phase-0-review-packet.html", body, StringComparison.Ordinal);
        Assert.Contains("https://github.com/cdcavell/RCDS/issues/312", body, StringComparison.Ordinal);
        Assert.DoesNotContain("/Laboratory/Rcds012", body, StringComparison.Ordinal);

        int start = body.IndexOf("id=\"rcds-012-controls\"", StringComparison.Ordinal);
        int end = body.IndexOf("</section>", start, StringComparison.Ordinal);
        string controls = body[start..end];
        Assert.Contains("C0 is not an impossibility result", controls, StringComparison.Ordinal);
        Assert.DoesNotContain("<form", controls, StringComparison.Ordinal);

        // Every cell of the matrix, header included, must match the planning record: a correct
        // determination answer is not enough if a reason or an eligibility verdict drifts.
        string record = await File.ReadAllTextAsync(
            Path.Combine(AppContext.BaseDirectory, "Laboratory", "rcds-012-preliminary-definitions.md"),
            TestContext.Current.CancellationToken);
        string[][] expected = RecordRows(record, "### Control matrix\n");
        string[][] actual = PageRows(controls);
        Assert.Equal(9, expected.Length);
        Assert.All(expected, row => Assert.Equal(6, row.Length));
        Assert.Equal(expected, actual);
        Assert.Contains("not laboratory results, findings or proof obligations", controls, StringComparison.Ordinal);
        Assert.Contains("No target selected or activated.", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task LandingPage_ShowsRcds013PlanningAndRecordedTables()
    {
        string body = await GetBodyAsync("/Laboratory");
        Assert.Contains("id=\"rcds-013-planning\"", body, StringComparison.Ordinal);
        Assert.Contains("/Laboratory#rcds-013-planning", body, StringComparison.Ordinal);
        Assert.Contains("#maintainer-decision-revisedefer-issue-294", body, StringComparison.Ordinal);
        Assert.Contains("href=\"/Laboratory/Rcds013\"", body, StringComparison.Ordinal);
        Assert.Contains("href=\"https://github.com/cdcavell/RCDS/issues/315\"", body, StringComparison.Ordinal);

        int start = body.IndexOf("id=\"rcds-013-records\"", StringComparison.Ordinal);
        int end = body.IndexOf("</section>", start, StringComparison.Ordinal);
        string records = body[start..end];
        Assert.DoesNotContain("<form", records, StringComparison.Ordinal);
        Assert.Contains("it proves none of the statements", records, StringComparison.Ordinal);

        string record = await File.ReadAllTextAsync(
            Path.Combine(AppContext.BaseDirectory, "Laboratory", "rcds-013-preliminary-definitions.md"),
            TestContext.Current.CancellationToken);
        string[] tables = records.Split("</table>", StringSplitOptions.None);
        Assert.Equal(3, tables.Length);
        string[][] chain = RecordRows(record, "### Table 1: every way to reach the three-element chain\n");
        Assert.Equal(8, chain.Length);
        Assert.Equal(chain, PageRows(tables[0]));
        string[][] counts = RecordRows(record, "**Finite cutoffs and expected values.** The tests assert these numbers.\n");
        Assert.Equal(6, counts.Length);
        Assert.Equal(counts, PageRows(tables[1]));
    }

    [Fact]
    public async Task Rcds004_SeparatesPlanningFromTheFiniteComparison()
    {
        string landing = await GetBodyAsync("/Laboratory");
        Assert.Contains("/Laboratory/Rcds004#order-and-geometry", landing, StringComparison.Ordinal);
        string page = await GetBodyAsync("/Laboratory/Rcds004");
        Assert.Contains("selected but not activated", page, StringComparison.Ordinal);
        Assert.Contains("Review #187 does not cover RB5", page, StringComparison.Ordinal);
        Assert.Contains("rcds-004-expansion-preliminary-definitions.md#maintainer-decision-on-354", page, StringComparison.Ordinal);
        Assert.Contains("RCDS-004.md#e5-controls", page, StringComparison.Ordinal);
        const string example = "/Laboratory/Rcds004/Isomorphism?first=0%2C0%3B1%2C0&second=0%2C0%3B2%2C0";
        Assert.Contains(example.Replace("&", "&amp;", StringComparison.Ordinal), page, StringComparison.Ordinal);
        string result = await GetBodyAsync(example);
        Assert.Contains("Order isomorphic:", result, StringComparison.Ordinal);
        Assert.Contains("The squared-interval multisets differ", result, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Rcds006_ShowsTheExpansionAsReadOnlyPlanning()
    {
        string landing = await GetBodyAsync("/Laboratory");
        Assert.Contains("/Laboratory/Rcds006#one-known-step", landing, StringComparison.Ordinal);
        string page = await GetBodyAsync("/Laboratory/Rcds006");
        int start = page.IndexOf("id=\"one-known-step\"", StringComparison.Ordinal);
        string section = page[start..page.IndexOf("</section>", start, StringComparison.Ordinal)];
        Assert.Contains("C0, no suitable bounded target", section, StringComparison.Ordinal);
        Assert.Contains("partial analogy", section, StringComparison.Ordinal);
        Assert.Contains("Review #89 does not cover the expansion", section, StringComparison.Ordinal);
        Assert.Contains("859d6b72919129de969ed8ec4a9c8dc0b9555012", section, StringComparison.Ordinal);
        Assert.DoesNotContain("<form", section, StringComparison.Ordinal);

        string record = await File.ReadAllTextAsync(
            Path.Combine(AppContext.BaseDirectory, "Laboratory", "rcds-006-expansion-preliminary-definitions.md"),
            TestContext.Current.CancellationToken);
        string[][] recorded = record.ReplaceLineEndings("\n").Split('\n')
            .Where(line => line.StartsWith("| $S_", StringComparison.Ordinal) && line.Contains('=', StringComparison.Ordinal))
            .Select(line => line.Trim('|').Split(" | ", StringSplitOptions.None).Select(PlainCell).ToArray())
            .ToArray();
        Assert.Equal(5, recorded.Length);
        Assert.Equal(recorded, PageRows(section).Skip(1).Select(row => row.Select(PlainCell).ToArray()).ToArray());
    }

    private static string PlainCell(string cell) => WithoutWhitespace(cell
        .Replace("$", string.Empty, StringComparison.Ordinal)
        .Replace("\\", string.Empty, StringComparison.Ordinal)
        .Replace("_", string.Empty, StringComparison.Ordinal)
        .Replace("<sub>", string.Empty, StringComparison.Ordinal)
        .Replace("</sub>", string.Empty, StringComparison.Ordinal));

    [Fact]
    public async Task LandingPage_ShowsRcds013ExpansionAsSeparateReadOnlyPlanning()
    {
        string body = await GetBodyAsync("/Laboratory");
        Assert.Contains("/Laboratory#rcds-013-expansion-planning", body, StringComparison.Ordinal);
        int cardStart = body.IndexOf("id=\"rcds-013-expansion-planning\"", StringComparison.Ordinal);
        string card = body[cardStart..body.IndexOf("</article>", cardStart, StringComparison.Ordinal)];
        Assert.Contains("C0, no suitable bounded target for the expansion", card, StringComparison.Ordinal);
        Assert.Contains("which stays under Revise/defer", card, StringComparison.Ordinal);
        Assert.Contains("not an impossibility result", card, StringComparison.Ordinal);
        Assert.Contains("b4be8e4246ebbb4642a7b00e890d39ec903bd50d", card, StringComparison.Ordinal);
        Assert.DoesNotContain("href=\"/Laboratory/", card, StringComparison.Ordinal);

        int start = body.IndexOf("id=\"rcds-013-expansion-records\"", StringComparison.Ordinal);
        string records = body[start..body.IndexOf("</section>", start, StringComparison.Ordinal)];
        Assert.DoesNotContain("<form", records, StringComparison.Ordinal);
        Assert.Contains("it proves none of the statements", records, StringComparison.Ordinal);
        string record = await File.ReadAllTextAsync(
            Path.Combine(AppContext.BaseDirectory, "Laboratory", "rcds-013-expansion-preliminary-definitions.md"),
            TestContext.Current.CancellationToken);
        string[][] counts = RecordRows(record, "The tests assert these numbers of single steps from every named order.\n");
        Assert.Equal(6, counts.Length);
        Assert.Equal(counts, PageRows(records));

        string explorer = await GetBodyAsync("/Laboratory/Rcds013");
        Assert.Contains("href=\"https://github.com/cdcavell/RCDS/issues/315\"", explorer, StringComparison.Ordinal);
        Assert.Contains("ended with C0 and has no explorer", explorer, StringComparison.Ordinal);
    }

    private static string[][] RecordRows(string record, string marker) => record.ReplaceLineEndings("\n")
        .Split(marker, StringSplitOptions.None)[1].Split("\n### ", StringSplitOptions.None)[0].Split('\n')
        .Where(line => line.StartsWith("| ", StringComparison.Ordinal) && !line.StartsWith("| ---", StringComparison.Ordinal))
        .Select(line => line.Trim('|').Split(" | ", StringSplitOptions.None).Select(NormalizeRecordCell).ToArray())
        .ToArray();

    private static string[][] PageRows(string html) => html.Split("<tr>", StringSplitOptions.None).Skip(1)
        .Select(row => row.Split("</tr>", StringSplitOptions.None)[0]
            .Split(["</td>", "</th>"], StringSplitOptions.None).SkipLast(1)
            .Select(cell => WithoutWhitespace(WebUtility.HtmlDecode(cell[(cell.IndexOf('>', StringComparison.Ordinal) + 1)..])))
            .ToArray())
        .ToArray();

    private static string NormalizeRecordCell(string cell) => WithoutWhitespace(cell
        .Replace("$", string.Empty, StringComparison.Ordinal)
        .Replace("M_0", "M<sub>0</sub>", StringComparison.Ordinal)
        .Replace("\\subseteq", "\u2286", StringComparison.Ordinal)
        .Replace("\\prec", "\u227a", StringComparison.Ordinal)
        .Replace("\\in", "\u2208", StringComparison.Ordinal)
        .Replace("\\rho", "\u03c1", StringComparison.Ordinal));

    private static string WithoutWhitespace(string text) => string.Concat(text.Where(c => !char.IsWhiteSpace(c)));

    [Fact]
    public async Task LandingPage_ShowsThreeRecordedBooleanTables()
    {
        string body = await GetBodyAsync("/Laboratory");
        int start = body.IndexOf("id=\"rcds-011-boolean-tables\"", StringComparison.Ordinal);
        int end = body.IndexOf("</section>", start, StringComparison.Ordinal);
        string tables = body[start..end];
        Assert.Equal(3, tables.Split("<table>", StringSplitOptions.None).Length - 1);
        Assert.Contains("Table 1. Individual and joint separation", tables, StringComparison.Ordinal);
        Assert.Contains("Table 2. Distinction of a fixed pair", tables, StringComparison.Ordinal);
        Assert.Contains("Table 3. Compatible configurations and identifiable properties", tables, StringComparison.Ordinal);
        // Separate the three tables, then check every recorded row in order, including the
        // excluded valuation. Checking a few cells anywhere could miss a swapped or duplicated table.
        string[] tableBodies = tables.Split("<tbody>", StringSplitOptions.None).Skip(1)
            .Select(t => t.Split("</tbody>", StringSplitOptions.None)[0]).ToArray();
        Assert.Equal(3, tableBodies.Length);
        string[][] expectedRows =
        [
            ["0|0|Realized", "0|1|Realized", "1|0|Excluded", "1|1|Realized"],
            ["0|0|0|1", "0|1|1|0", "1|0|1|0", "1|1|1|0"],
            ["0|0|0|0", "0|1|1|0", "1|0|1|1", "1|1|0|1"],
        ];
        for (int i = 0; i < tableBodies.Length; i++)
        {
            string[] rows = tableBodies[i].Split("<tr>", StringSplitOptions.RemoveEmptyEntries)
                .Where(r => r.Contains("<td>", StringComparison.Ordinal))
                .Select(r => string.Join("|", r.Split("<td>", StringSplitOptions.None).Skip(1)
                    .Take(i == 0 ? 3 : 4)
                    .Select(c => c.Split("</td>", StringSplitOptions.None)[0])))
                .ToArray();
            Assert.Equal(expectedRows[i], rows);
        }

        Assert.Contains("if and only if every compatible model", tables, StringComparison.Ordinal);
        Assert.Contains("if both values occur, the reading does not determine it", tables, StringComparison.Ordinal);
        Assert.DoesNotContain("<form", tables, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/Laboratory", "/Laboratory")]
    [InlineData("/Laboratory/Rcds005", "/Laboratory/Rcds005")]
    [InlineData("/Laboratory/Rcds005/Norm?x=3,4", "/Laboratory/Rcds005/Norm")]
    [InlineData("/Laboratory/Rcds006", "/Laboratory/Rcds006")]
    [InlineData("/Laboratory/Rcds006/Family", "/Laboratory/Rcds006/Family")]
    [InlineData("/Laboratory/Rcds003", "/Laboratory/Rcds003")]
    [InlineData("/Laboratory/Rcds003/Pairing?number=4&m=1&n=1&k=5", "/Laboratory/Rcds003/Pairing")]
    [InlineData("/Laboratory/Rcds001", "/Laboratory/Rcds001")]
    [InlineData("/Laboratory/Rcds001/Chains?alphabet=2&depth=1&letter=0", "/Laboratory/Rcds001/Chains")]
    [InlineData("/Laboratory/Rcds002", "/Laboratory/Rcds002")]
    [InlineData("/Laboratory/Rcds002/Sectors?complex=1%2F2+(id)&depth=2", "/Laboratory/Rcds002/Sectors")]
    [InlineData("/Laboratory/Rcds004", "/Laboratory/Rcds004")]
    [InlineData("/Laboratory/Rcds004/CausalSet?events=0%2C0%3B1%2C0", "/Laboratory/Rcds004/CausalSet")]
    [InlineData("/Laboratory/Rcds007?reading=1&zero=0&compare=5&clock=1", "/Laboratory/Rcds007")]
    public async Task LaboratoryNavigation_GroupsAllRoutesAndMarksTheCurrentPage(string path, string current)
    {
        string body = await GetBodyAsync(path);
        int start = body.IndexOf("<nav class=\"lab-nav\"", StringComparison.Ordinal);
        int end = body.IndexOf("</nav>", start, StringComparison.Ordinal);
        string navigation = body[start..end];

        Assert.Equal(8, navigation.Split("name=\"laboratory-explorers\"", StringSplitOptions.None).Length - 1);
        const string rcds001 = ">RCDS-001 explorer</summary>";
        const string rcds002 = ">RCDS-002 explorer</summary>";
        const string rcds003 = ">RCDS-003 explorer</summary>";
        const string rcds004 = ">RCDS-004 explorer</summary>";
        const string rcds005 = ">RCDS-005 explorer</summary>";
        const string rcds006 = ">RCDS-006 explorer</summary>";
        const string rcds007 = ">RCDS-007 explorer</summary>";
        Assert.Contains(rcds001, navigation, StringComparison.Ordinal);
        Assert.Contains(rcds002, navigation, StringComparison.Ordinal);
        Assert.Contains(rcds003, navigation, StringComparison.Ordinal);
        Assert.Contains(rcds004, navigation, StringComparison.Ordinal);
        Assert.Contains(rcds005, navigation, StringComparison.Ordinal);
        Assert.Contains(rcds006, navigation, StringComparison.Ordinal);
        Assert.Contains(rcds007, navigation, StringComparison.Ordinal);
        Assert.Contains(">Planning only</summary>", navigation, StringComparison.Ordinal);
        Assert.True(navigation.IndexOf(rcds001, StringComparison.Ordinal) < navigation.IndexOf(rcds002, StringComparison.Ordinal));
        Assert.True(navigation.IndexOf(rcds002, StringComparison.Ordinal) < navigation.IndexOf(rcds003, StringComparison.Ordinal));
        Assert.True(navigation.IndexOf(rcds003, StringComparison.Ordinal) < navigation.IndexOf(rcds004, StringComparison.Ordinal));
        Assert.True(navigation.IndexOf(rcds004, StringComparison.Ordinal) < navigation.IndexOf(rcds005, StringComparison.Ordinal));
        Assert.True(navigation.IndexOf(rcds005, StringComparison.Ordinal) < navigation.IndexOf(rcds006, StringComparison.Ordinal));
        Assert.True(navigation.IndexOf(rcds006, StringComparison.Ordinal) < navigation.IndexOf(rcds007, StringComparison.Ordinal));
        Assert.Contains($"href=\"{current}\" aria-current=\"page\"", navigation, StringComparison.Ordinal);
        Assert.Equal(1, navigation.Split("aria-current=\"page\"", StringSplitOptions.None).Length - 1);

        string[] routes = ["/Rcds005", "/Rcds005/Unfold", "/Rcds005/Norm", "/Rcds005/Linearity", "/Rcds005/Order",
            "/Rcds005/Observation", "/Rcds006", "/Rcds006/Pair", "/Rcds006/Family", "/Rcds003", "/Rcds003/Functor",
            "/Rcds003/Morphisms", "/Rcds003/FixedPoints", "/Rcds003/Pairing", "/Rcds001", "/Rcds001/Feedback", "/Rcds001/Chains",
            "/Rcds002", "/Rcds002/Gluing", "/Rcds002/Sectors", "/Rcds002/Digits", "/Rcds002/Coalgebras", "/Rcds002/Comparisons",
            "/Rcds004", "/Rcds004/CausalSet", "/Rcds004/Isomorphism", "/Rcds007", "/Rcds013", "/Rcds013/Realization", "/Rcds013/History"];
        foreach (string route in routes)
        {
            Assert.Contains($"href=\"/Laboratory{route}\"", navigation, StringComparison.Ordinal);
        }

        Assert.DoesNotContain("<script", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Rcds005Pages_KeepTheirOwnStatus()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds005/Norm?x=3,4,0,12");

        Assert.Contains("Finite-dimensional computational demonstration; accepted by the maintainer, independent human review pending (<a href=\"https://github.com/cdcavell/RCDS/issues/21\">#21</a>)", body, StringComparison.Ordinal);
        Assert.DoesNotContain("issues/89", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/Laboratory/Rcds006/Pair?x=3&y=5&a=1&b=0&c=0&d=1", "(3, 5)", "Jointly injective.")]
    [InlineData("/Laboratory/Rcds006/Pair?x=3&y=5&a=1&b=0&c=2&d=0", "(3, 6)", "Not jointly injective.")]
    [InlineData("/Laboratory/Rcds006/Pair?x=3&y=5&a=1&b=1&c=1&d=-1", "(8, -2)", "Jointly injective.")]
    public async Task Pair_Presets_AreRecalculated(string path, string jointOutput, string verdict)
    {
        string body = await GetBodyAsync(path);

        Assert.Contains("T_I(v) = " + jointOutput, body, StringComparison.Ordinal);
        Assert.Contains(verdict, body, StringComparison.Ordinal);
        Assert.Contains("Reproducibility details", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Pair_Redundant_ShowsTheComputedCollisionCertificate()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds006/Pair?x=3&y=5&a=1&b=0&c=2&d=0");

        Assert.Contains("Collision certificate", body, StringComparison.Ordinal);
        Assert.Contains("collision certificate: T_I(0) = (0, 0) = T_I((0, 1)) = (0, 0)", body, StringComparison.Ordinal);
        Assert.Contains("It is not injective", body, StringComparison.Ordinal);
        Assert.DoesNotContain("the selected subfamily is itself injective", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Family_RedundantComparison_ShowsCollisionAndReductionTrace()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds006/Family?n=2&family=1,0;-2,0;3,0;1,0&v=3,5&w=3,9");

        Assert.Contains("Reduction trace", body, StringComparison.Ordinal);
        Assert.Contains("Rank before", body, StringComparison.Ordinal);
        Assert.Contains("Step 1: add index 0 (T0); rank 0 -&gt; 1; dim K_J 2 -&gt; 1", body, StringComparison.Ordinal);
        Assert.Contains("T0 on previous basis (in order) = (1); (0)", body, StringComparison.Ordinal);
        Assert.Contains("selected J (original indices, selection order) = (0) = {T0}", body, StringComparison.Ordinal);
        Assert.Contains("T_I(v) = T_I(w): yes; v - w in K_I: yes", body, StringComparison.Ordinal);
        Assert.Contains("Collision:", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Family_ZeroDomainAndEmptyFamily_AreHandledExplicitly()
    {
        string zero = await GetBodyAsync("/Laboratory/Rcds006/Family?n=0&family=%5B%5D;%5B()%5D;%5B()%7C()%5D&v=");
        string empty = await GetBodyAsync("/Laboratory/Rcds006/Family?n=2&family=&v=3,5");

        Assert.Contains("Zero-dimensional domain", zero, StringComparison.Ordinal);
        Assert.Contains("T1 = [()] : R^0 -&gt; R^1", zero, StringComparison.Ordinal);
        Assert.Contains("Jointly injective.", zero, StringComparison.Ordinal);
        Assert.Contains("Empty family", empty, StringComparison.Ordinal);
        Assert.Contains("Not jointly injective.", empty, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Family_ZeroDomain_ExplicitEmptyComparisonIsNotSkipped()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds006/Family?n=0&family=%5B%5D&v=&w=()");

        Assert.Contains("Comparison of v with w", body, StringComparison.Ordinal);
        Assert.Contains("v - w = (); v = w: yes; T_J(w) = (); pair collision: no", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/Laboratory/Rcds006/Pair?x=3&y=5&a=101&b=0&c=0&d=1", "outside the supported range -100 to 100")]
    [InlineData("/Laboratory/Rcds006/Pair?x=3&a=1&b=0&c=0&d=1", "y is missing")]
    [InlineData("/Laboratory/Rcds006/Family?n=2&family=1,0,0&v=3,5", "has 3 entries but the domain dimension is n = 2")]
    [InlineData("/Laboratory/Rcds006/Family?n=2&family=1,0&v=3", "has 1 coordinate but the domain dimension is n = 2")]
    [InlineData("/Laboratory/Rcds006/Family?n=2&family=1,0&v=3,5&w=1", "w has 1 coordinate")]
    [InlineData("/Laboratory/Rcds006/Family?n=7&family=1,0&v=3,5", "between 0 and 6")]
    [InlineData("/Laboratory/Rcds006/Family?n=101&family=1,0&v=3,5", "between 0 and 6; 101 was entered")]
    [InlineData("/Laboratory/Rcds006/Family?n=-999999999999999999999&family=1,0&v=3,5", "between 0 and 6; -999999999999999999999 was entered")]
    [InlineData("/Laboratory/Rcds006/Family?n=2&family=1,0;;0,1&v=3,5", "is blank")]
    [InlineData("/Laboratory/Rcds006/Family?n=1&family=1;1;1;1;1;1;1;1;1&v=1", "at most 8")]
    [InlineData("/Laboratory/Rcds006/Family?n=2&v=3,5", "Family is missing")]
    public async Task Rcds006InvalidInput_IsRejectedAccessibly_WithoutCalculating(string path, string expectedMessage)
    {
        string body = await GetBodyAsync(path);

        Assert.Contains("role=\"alert\"", body, StringComparison.Ordinal);
        Assert.Contains(expectedMessage, body, StringComparison.Ordinal);
        Assert.Contains("aria-invalid=\"true\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("id=\"result-title\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("Reproducibility details", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Family_InvalidDimension_KeepsTheSubmittedFamily()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds006/Family?n=9&family=1,0%0A0,1&v=3,5");

        Assert.Contains(">1,0&#xA;0,1</textarea>", body, StringComparison.Ordinal);
        Assert.Contains("value=\"3,5\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Family_OverlongInput_IsRejectedBeforeParsing()
    {
        string overlong = string.Join(";", Enumerable.Repeat("1,0", 80));

        string body = await GetBodyAsync("/Laboratory/Rcds006/Family?n=2&v=3,5&family=" + overlong);

        Assert.Contains("longer than 300 characters", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Rcds006Presets_RespectApplicationPathBase()
    {
        using var original = CreateShippedConfigurationFactory();
        using var factory = original.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services => services.AddSingleton<IStartupFilter, PathBaseStartupFilter>()));
        using HttpClient client = factory.CreateHttpsClient();

        string body = await client.GetStringAsync("/rcds/Laboratory/Rcds006/Family", TestContext.Current.CancellationToken);

        Assert.Contains("href=\"/rcds/Laboratory/Rcds006/Family?n=2&amp;family=1,0;0,1&amp;v=3,5\"", body, StringComparison.Ordinal);
        Assert.Contains("action=\"/rcds/Laboratory/Rcds006/Family\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("href=\"/Laboratory", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AnonymousAccess_IsLimitedToTheLaboratory()
    {
        using var factory = CreateShippedConfigurationFactory();
        using HttpClient client = factory.CreateHttpsClient();

        using HttpResponseMessage response = await client.GetAsync("/", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/Login", response.Headers.Location?.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Unfold_UserInput_IsRecalculated()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds005/Unfold?x=5,-6,7,8");

        Assert.Contains("(5, 7)", body, StringComparison.Ordinal);
        Assert.Contains("(-6, 8)", body, StringComparison.Ordinal);
        Assert.Contains("holds exactly", body, StringComparison.Ordinal);
        Assert.Contains("Request: /Laboratory/Rcds005/Unfold?x=5,-6,7,8", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Norm_RecordExample_ShowsExactDecomposition()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds005/Norm?x=3,4,0,12");

        Assert.Contains("169 = 9 + 160", body, StringComparison.Ordinal);
        Assert.Contains("rounded display only", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Order_RecordedCounterexample_IsNeverShownAsAUniversalPass()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds005/Order?x=0,0,1,0&y=0,1,0,0");

        Assert.Contains("Counterexample for the lexicographic choice", body, StringComparison.Ordinal);
        Assert.Contains("u(y) &lt; u(x)", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Observation_PrefixCollision_IsShown()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds005/Observation?x=1,2,3,4&y=1,2,9,4&n=2");

        Assert.Contains("Collision.", body, StringComparison.Ordinal);
        Assert.Contains("unobserved index or indices (2)", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/Laboratory/Rcds005/Unfold?x=1,2,3", "odd length 3")]
    [InlineData("/Laboratory/Rcds005/Unfold?x=1,2.5", "not an integer")]
    [InlineData("/Laboratory/Rcds005/Unfold?x=1,2&x=3,4", "more than once")]
    [InlineData("/Laboratory/Rcds005/Norm?x=1,2000", "outside the supported range")]
    [InlineData("/Laboratory/Rcds005/Linearity?a=1&x=1,2&b=1&y=1,2,3,4", "x has length 2 but y has length 4")]
    [InlineData("/Laboratory/Rcds005/Linearity?a=101&x=1,2&b=1&y=1,2", "outside the supported range")]
    [InlineData("/Laboratory/Rcds005/Linearity?x=1,2&b=1&y=1,2", "a is missing")]
    [InlineData("/Laboratory/Rcds005/Order?x=1,2&y=1,2,3,4", "x has length 2 but y has length 4")]
    [InlineData("/Laboratory/Rcds005/Observation?x=1,2&y=1,2&n=3", "between 0 and the vector length 2")]
    public async Task InvalidInput_IsRejectedAccessibly_WithoutCalculating(string path, string expectedMessage)
    {
        string body = await GetBodyAsync(path);

        Assert.Contains("role=\"alert\"", body, StringComparison.Ordinal);
        Assert.Contains("The input was not accepted", body, StringComparison.Ordinal);
        Assert.Contains(expectedMessage, body, StringComparison.Ordinal);
        Assert.Contains("aria-invalid=\"true\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("id=\"result-title\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("Reproducibility details", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Observation_InvalidVector_KeepsTheSubmittedPrefixLength()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds005/Observation?x=1,2,3&y=1,2,9,4&n=2");

        Assert.Contains("odd length 3", body, StringComparison.Ordinal);
        Assert.Contains("id=\"n\" name=\"n\" type=\"text\" value=\"2\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("n must be between", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ReproducibilityText_HasAnAccessibleName()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds005/Norm?x=3,4,0,12");

        Assert.Contains("aria-labelledby=\"repro-title\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task OverlongInput_IsRejectedBeforeParsing()
    {
        string overlong = string.Join(",", Enumerable.Repeat("1", 60));

        string body = await GetBodyAsync("/Laboratory/Rcds005/Unfold?x=" + overlong);

        Assert.Contains("longer than 100 characters", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task SubmittedValues_AreHtmlEncodedOnRedisplay()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds005/Unfold?x=%3Cscript%3E");

        Assert.DoesNotContain("<script>", body, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("&lt;script&gt;", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_IsNotAccepted()
    {
        using var factory = CreateShippedConfigurationFactory();
        using HttpClient client = factory.CreateHttpsClient();
        using var content = new FormUrlEncodedContent([KeyValuePair.Create("x", "1,2")]);

        using HttpResponseMessage response = await client.PostAsync(
            "/Laboratory/Rcds005/Unfold",
            content,
            TestContext.Current.CancellationToken);

        Assert.NotEqual(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Calculation_IsStateless_AndKeepsSecurityHeaders()
    {
        using var factory = CreateShippedConfigurationFactory();
        using HttpClient client = factory.CreateHttpsClient();

        using HttpResponseMessage response = await client.GetAsync(
            "/Laboratory/Rcds005/Norm?x=3,4,0,12",
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(response.Headers.Contains("Set-Cookie"));
        Assert.True(response.Headers.Contains("Content-Security-Policy"));
        Assert.True(response.Headers.Contains("X-Content-Type-Options"));
    }

    [Fact]
    public async Task LaboratoryLinksAndReproduction_RespectApplicationPathBase()
    {
        using var original = CreateShippedConfigurationFactory();
        using var factory = original.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services => services.AddSingleton<IStartupFilter, PathBaseStartupFilter>()));
        using HttpClient client = factory.CreateHttpsClient();

        using HttpResponseMessage response = await client.GetAsync(
            "/rcds/Laboratory/Rcds005/Norm?x=3,4,0,12",
            TestContext.Current.CancellationToken);
        string body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("href=\"/rcds/Laboratory\"", body, StringComparison.Ordinal);
        Assert.Contains("href=\"/rcds/Laboratory/Rcds005/Norm\" aria-current=\"page\"", body, StringComparison.Ordinal);
        Assert.Contains("href=\"/rcds/Laboratory/Rcds006/Family\"", body, StringComparison.Ordinal);
        Assert.Contains("action=\"/rcds/Laboratory/Rcds005/Norm\"", body, StringComparison.Ordinal);
        Assert.Contains("href=\"/rcds/Laboratory/Rcds005/Norm?x=\"", body, StringComparison.Ordinal);
        Assert.Contains("Request: /rcds/Laboratory/Rcds005/Norm?x=3,4,0,12", body, StringComparison.Ordinal);
        Assert.DoesNotContain("href=\"/Laboratory", body, StringComparison.Ordinal);
        Assert.DoesNotContain("action=\"/Laboratory", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Calculation_DiscouragesSensitiveInputs_AndIsNotCached()
    {
        using var factory = CreateShippedConfigurationFactory();
        using HttpClient client = factory.CreateHttpsClient();

        using HttpResponseMessage response = await client.GetAsync(
            "/Laboratory/Rcds005/Norm?x=3,4,0,12",
            TestContext.Current.CancellationToken);
        string body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore);
        Assert.Contains("may appear in browser history or request logs", body, StringComparison.Ordinal);
        Assert.Contains("Do not enter sensitive data", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task SignInPage_LinksToTheAnonymousLaboratory()
    {
        string body = await GetBodyAsync("/Account/Login");
        Assert.Contains("href=\"/Laboratory\"", body, StringComparison.Ordinal);
        Assert.Contains("Open the RCDS Interactive Laboratory", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task LandingPage_LinksToTheLaboratory_WhenAccessible()
    {
        using var factory = ApplicationWebApplicationFactory.CreateAllowingAnonymousAccess();
        using HttpClient client = factory.CreateHttpsClient();
        using HttpResponseMessage response = await client.GetAsync("/", TestContext.Current.CancellationToken);
        string body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("href=\"/Laboratory\"", body, StringComparison.Ordinal);
        Assert.Contains("Open the RCDS Interactive Laboratory", body, StringComparison.Ordinal);
    }

    private sealed class PathBaseStartupFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
        {
            return application =>
            {
                application.UsePathBase("/rcds");
                next(application);
            };
        }
    }

    private static async Task<string> GetBodyAsync(string path)
    {
        using var factory = CreateShippedConfigurationFactory();
        using HttpClient client = factory.CreateHttpsClient();

        using HttpResponseMessage response = await client.GetAsync(path, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
    }

    // No configuration override: the application keeps its shipped authorization fallback policy.
    private static ApplicationWebApplicationFactory CreateShippedConfigurationFactory() =>
        new(new Dictionary<string, string?>());
}
