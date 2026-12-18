using System.Net;
using System.Text.RegularExpressions;

namespace RCDS.Web.Tests.Laboratory;

/// <summary>
/// Consistency checks for the issue #149 page <c>docs/archived-finite-examples.md</c>: every archived example block must
/// equal, line for line, the reproducibility text that the laboratory prints today for the same request, so the page
/// cannot drift from the C# engine. Only the engine version line, which names the build's own commit, is not compared.
/// </summary>
/// <remarks>
/// The page is copied into the test output by the project file. The tests share one application instance through
/// <see cref="Rcds003EndpointTests.ShippedApplication"/>, as the other laboratory endpoint tests do.
/// </remarks>
public sealed partial class ArchivedFiniteExamplesTests(Rcds003EndpointTests.ShippedApplication application)
    : IClassFixture<Rcds003EndpointTests.ShippedApplication>
{
    private const string _blockStart = "RCDS interactive laboratory, ";
    private const string _requestPrefix = "Request: ";
    private const string _versionPrefix = "RCDS.Core version: ";
    private const string _archivedVersion = "RCDS.Core version: 0.0.0-alpha-5+22d081370aa14358bfd7f8542fbb06445638f960";

    /// <summary>Gets the archived blocks of the page, keyed by their request path.</summary>
    public static TheoryData<string> RequestPaths()
    {
        TheoryData<string> data = [];
        foreach (string[] block in ReadBlocks())
        {
            data.Add(RequestOf(block));
        }

        return data;
    }

    [Fact]
    public void Page_ArchivesTwoExamplesForEachOfTheFourInvestigations()
    {
        List<string[]> blocks = ReadBlocks();

        Assert.Equal(8, blocks.Count);
        foreach (string investigation in new[] { "Rcds001", "Rcds003", "Rcds005", "Rcds006" })
        {
            Assert.Equal(2, blocks.Count(block => RequestOf(block).StartsWith("/Laboratory/" + investigation + "/", StringComparison.Ordinal)));
        }

        Assert.Equal(blocks.Count, blocks.Select(RequestOf).Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void Page_RecordsTheSnapshotInEveryBlock_AndStatesItsLimits()
    {
        string page = ReadPage();

        Assert.All(ReadBlocks(), block => Assert.Equal(_archivedVersion, block[^1]));
        Assert.Contains("Archived examples, not a calculator.", page, StringComparison.Ordinal);
        Assert.Contains("not a proof", page, StringComparison.Ordinal);
        Assert.Contains("22d081370aa14358bfd7f8542fbb06445638f960", page, StringComparison.Ordinal);
        Assert.Contains("10.0.404", page, StringComparison.Ordinal);
        Assert.Contains("alpha-5-review-packet.md", page, StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(RequestPaths))]
    public async Task ArchivedBlock_EqualsTheLaboratoryOutput(string requestPath)
    {
        string[] archived = ReadBlocks().Single(block => RequestOf(block) == requestPath);

        using HttpResponseMessage response = await application.Client.GetAsync(requestPath, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        string body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Match reproducibility = ReproducibilityText().Match(body);
        Assert.True(reproducibility.Success, "The laboratory page has no reproducibility text.");
        string[] current = SplitLines(WebUtility.HtmlDecode(reproducibility.Groups["text"].Value));

        Assert.StartsWith(_versionPrefix, current[^1], StringComparison.Ordinal);
        Assert.Equal(WithoutVersion(archived), WithoutVersion(current));
    }

    private static string ReadPage() =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Laboratory", "archived-finite-examples.md"));

    /// <summary>Reads every fenced <c>text</c> block that holds laboratory reproducibility output.</summary>
    private static List<string[]> ReadBlocks()
    {
        List<string[]> blocks = [];
        foreach (Match match in FencedTextBlock().Matches(ReadPage().ReplaceLineEndings("\n")))
        {
            string[] lines = SplitLines(match.Groups["text"].Value);
            if (lines.Length > 0 && lines[0].StartsWith(_blockStart, StringComparison.Ordinal))
            {
                blocks.Add(lines);
            }
        }

        return blocks;
    }

    private static string RequestOf(string[] block) =>
        block.Single(line => line.StartsWith(_requestPrefix, StringComparison.Ordinal))[_requestPrefix.Length..];

    private static string[] WithoutVersion(string[] lines) =>
        [.. lines.Where(line => !line.StartsWith(_versionPrefix, StringComparison.Ordinal))];

    private static string[] SplitLines(string text) => text.ReplaceLineEndings("\n").TrimEnd('\n').Split('\n');

    [GeneratedRegex(@"^```text\n(?<text>.*?)\n```$", RegexOptions.Singleline | RegexOptions.Multiline)]
    private static partial Regex FencedTextBlock();

    [GeneratedRegex(@"<textarea id=""repro""[^>]*>(?<text>.*?)</textarea>", RegexOptions.Singleline)]
    private static partial Regex ReproducibilityText();
}
