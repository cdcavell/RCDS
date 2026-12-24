using System.Net;
using RCDS.Core.Rcds013;
using RCDS.Web.Laboratory;
using RCDS.Web.Tests.Extensions;
using RCDS.Web.Tests.Infrastructure;

namespace RCDS.Web.Tests.Laboratory;

/// <summary>
/// Integration checks for the issue #300 planning explorer of RCDS-013: anonymous access, the planning-only status, witnesses of
/// the planning packet recalculated in C#, the tested cutoffs and strict rejection. Expected values come from the packet's hand
/// tables. RCDS-013 has no proof obligations, so tests are named by the packet's witnesses.
/// </summary>
public sealed class Rcds013EndpointTests(Rcds013EndpointTests.ShippedApplication application)
    : IClassFixture<Rcds013EndpointTests.ShippedApplication>
{
    private const string _step = "/Laboratory/Rcds013/Realization?";
    private const string _history = "/Laboratory/Rcds013/History?";

    [Theory]
    [InlineData("/Laboratory/Rcds013")]
    [InlineData("/Laboratory/Rcds013/Realization")]
    [InlineData("/Laboratory/Rcds013/History")]
    public async Task Pages_AreAnonymous_AndStatePlanningOnly(string path)
    {
        string body = await GetBodyAsync(path);

        Assert.Contains("Planning-only finite illustration; not activated and not independently reviewed", body, StringComparison.Ordinal);
        Assert.Contains("No target is selected", body, StringComparison.Ordinal);
        Assert.Contains("#maintainer-decision-revisedefer-issue-294", body, StringComparison.Ordinal);
        Assert.Contains("docs/rcds-013-preliminary-definitions.md", body, StringComparison.Ordinal);
        Assert.DoesNotContain("investigations/RCDS-013.md", body, StringComparison.Ordinal);
        Assert.DoesNotContain("<script", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("id=\"result-title\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task EveryPacketAnchorLinkedFromTheExplorer_Exists()
    {
        string packet = await File.ReadAllTextAsync(
            Path.Combine(AppContext.BaseDirectory, "Laboratory", "rcds-013-preliminary-definitions.md"),
            TestContext.Current.CancellationToken);
        HashSet<string> anchors =
        [
            .. packet.ReplaceLineEndings("\n").Split('\n').Where(line => line.StartsWith('#'))
                .Select(line => string.Concat(line.TrimStart('#').Trim().ToLowerInvariant()
                    .Where(c => char.IsLetterOrDigit(c) || c is ' ' or '-')).Replace(' ', '-')),
        ];
        const string prefix = LaboratoryLinks.Rcds013Packet + "#";
        foreach (string path in new[] { "/Laboratory/Rcds013", "/Laboratory/Rcds013/Realization", "/Laboratory/Rcds013/History" })
        {
            string[] links = [.. (await GetBodyAsync(path)).Split(prefix).Skip(1).Select(rest => rest.Split('"')[0])];
            Assert.NotEmpty(links);
            Assert.All(links, link => Assert.Contains(link, anchors));
        }
    }

    [Fact]
    public async Task Table1_ChainHasSevenStepsFourOriginalsAndThreeOutcomes()
    {
        string body = await GetBodyAsync(_step + "size=3&original=ab&outcome=bc&mark=c");

        Assert.Contains("The outcome changed the structure.", body, StringComparison.Ordinal);
        Assert.Contains("result: a ≺ b, a ≺ c, b ≺ c", body, StringComparison.Ordinal);
        Assert.Contains("created pairs: (a,c), (b,c)", body, StringComparison.Ordinal);
        Assert.Contains("The full result: 7 agreeing steps, 5 originals, 3 outcomes; change open: yes", body, StringComparison.Ordinal);
        Assert.Contains("The full result, and that the structure changed: 4 agreeing steps, 4 originals, 2 outcomes; change open: no", body, StringComparison.Ordinal);

        // X5: the kept earlier reading recovers what the full result alone leaves open.
        Assert.Contains("reading from c before: elements c; relations: none", body, StringComparison.Ordinal);
        Assert.Contains("The readings from c before and after: 1 agreeing steps, 1 originals, 1 outcomes; change open: no", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task X2_RecoverableFromTheResultButNotFromEitherHorizon()
    {
        string fromB = await GetBodyAsync(_step + "size=3&original=&outcome=ab&mark=b");
        string fromC = await GetBodyAsync(_step + "size=3&original=&outcome=ab&mark=c");

        Assert.Contains("The full result, and that the structure changed: 1 agreeing steps, 1 originals, 1 outcomes", fromB, StringComparison.Ordinal);
        Assert.Contains("<td>3: (a,b), (a,c), (b,c)</td>", fromB, StringComparison.Ordinal);
        Assert.Contains("<td>4: (a,b), (b,a), (c,a), (c,b)</td>", fromC, StringComparison.Ordinal);
    }

    [Fact]
    public async Task W1_AnIdentityStepIsRealizedAndChangesNothing()
    {
        string body = await GetBodyAsync(_step + "size=2&original=ab&outcome=ab&mark=b");

        Assert.Contains("The outcome changed nothing.", body, StringComparison.Ordinal);
        Assert.Contains("The full result: 2 agreeing steps, 2 originals, 1 outcomes; change open: yes", body, StringComparison.Ordinal);
        Assert.Contains("Not applicable: this step changed nothing", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Step_ReportsPairsAddedByTransitivity_AndRunsAtTheCutoff()
    {
        string body = await GetBodyAsync(_step + "size=5&original=ab+bc+cd&outcome=de&mark=e");

        Assert.Contains("<dd>(a,c), (a,d), (b,d)</dd>", body, StringComparison.Ordinal);
        Assert.Contains("created pairs: (a,e), (b,e), (c,e), (d,e)", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("start=&outcomes=ac+bc&size=3", "The start and the set of outcomes: 2 agreeing histories, 1 starts, lengths 2, 1 sets of outcomes, 2 sequences", "outcomes known: none")]
    [InlineData("start=ab&outcomes=bc&size=3", "The start and the result: 2 agreeing histories, 1 starts, lengths 1, 2, 2 sets of outcomes, 2 sequences", "outcomes known: none")]
    [InlineData("start=ab+bc&outcomes=ad+cd&size=4", "The start, the result and the number of steps: 2 agreeing histories, 1 starts, lengths 2, 2 sets of outcomes, 2 sequences", "(a,d) before (c,d)")]
    [InlineData("start=ab+bc&outcomes=ad+bd+cd&size=4", "The start, the result and the number of steps: 1 agreeing histories, 1 starts, lengths 3, 1 sets of outcomes, 1 sequences", "(a,d) before (b,d); (a,d) before (c,d); (b,d) before (c,d)")]
    [InlineData("start=&outcomes=ab+ac+bc&size=3", "The start and the set of outcomes: 4 agreeing histories, 1 starts, lengths 3, 1 sets of outcomes, 4 sequences", "outcomes known: none")]
    [InlineData("start=ab&outcomes=ac+bc+ad&size=4", "The start and the set of outcomes: 3 agreeing histories, 1 starts, lengths 3, 1 sets of outcomes, 3 sequences", "outcomes known: (a,c) before (b,c)")]
    public async Task PathWitnesses_MatchThePacket(string query, string access, string precedences)
    {
        string body = await GetBodyAsync(_history + query);

        Assert.Contains("Every step changed the structure.", body, StringComparison.Ordinal);
        Assert.Contains(access, body, StringComparison.Ordinal);
        Assert.Contains(precedences, body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("start=ab&outcomes=bc+ac&size=3", "At least one step changed nothing.")]
    [InlineData("start=ab&outcomes=&size=3", "No outcome was realized.")]
    public async Task HistoriesOutsideThePromise_AreNotCompared(string query, string expected)
    {
        string body = await GetBodyAsync(_history + query);

        Assert.Contains(expected, body, StringComparison.Ordinal);
        Assert.Contains("access comparison: not applicable", body, StringComparison.Ordinal);
        Assert.DoesNotContain("id=\"access-caption\"", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(_step + "size=6&original=&outcome=ab&mark=a")]
    [InlineData(_step + "size=3&original=ab+ba&outcome=ac&mark=a", "Original: the pairs contain a directed cycle")]
    [InlineData(_step + "size=3&original=ad&outcome=ab&mark=a", "\"ad\" is not a pair of two different elements")]
    [InlineData(_step + "size=3&original=ab&outcome=ba&mark=a", "(b,a) is not admissible (D3), because a already precedes b in the original.")]
    [InlineData(_step + "size=3&original=ab&outcome=ac+bc&mark=a", "Outcome must be exactly one pair")]
    [InlineData(_step + "size=3&original=ab&outcome=bc&mark=d", "Marked element must be one element")]
    [InlineData(_history + "size=5&start=&outcomes=ab")]
    [InlineData(_history + "size=3&start=&outcomes=ab+bc+ca", "Step 3: (c,a) is not admissible (D3), because a already precedes c at that stage.")]
    [InlineData(_history + "size=4&start=&outcomes=ab+ab+ab+ab", "tested up to 3 outcomes only")]
    [InlineData(_history + "size=3&start=&outcomes=ab+ab+ab+ab+ab+ab", "tested up to 5 outcomes only")]
    [InlineData(_history + "size=4&start=&outcomes=ab+ab+ab+ab+ab+ab+ab", "at most 6 are accepted")]
    public async Task InputOutsideTheModelOrTheCutoffs_IsRejectedBeforeAnyResult(string path, string expected = "Number of elements")
    {
        string body = await GetBodyAsync(path);

        Assert.Contains("role=\"alert\"", body, StringComparison.Ordinal);
        Assert.Contains(expected, body, StringComparison.Ordinal);
        Assert.DoesNotContain("id=\"result-title\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("Reproducibility details", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task LongestGenuineHistoryOnFourElements_IsAccepted()
    {
        string body = await GetBodyAsync(_history + "size=4&start=&outcomes=ad+ac+bd+ab+bc+cd");

        Assert.Contains("Every step changed the structure.", body, StringComparison.Ordinal);
        Assert.Contains("lengths 1, 2, 3, 4, 5, 6", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task SequenceAccess_DistinguishesSuppliedAndRecoveredValues()
    {
        string body = await GetBodyAsync(_history + "size=2&start=&outcomes=ab");

        Assert.Contains("<th scope=\"row\">The result</th>", body, StringComparison.Ordinal);
        Assert.Contains("<td>1</td><td>1 (recovered)</td><td>1 (recovered)</td><td>1 (recovered)</td><td>1 (recovered)</td>", body, StringComparison.Ordinal);
        Assert.Contains("<td>1</td><td>1 (supplied)</td><td>1 (supplied)</td><td>1 (recovered)</td><td>1 (recovered)</td>", body, StringComparison.Ordinal);
        Assert.Contains("<td>1</td><td>1 (supplied)</td><td>1 (recovered)</td><td>1 (supplied)</td><td>1 (recovered)</td>", body, StringComparison.Ordinal);
    }

    [Fact]
    public void Bounds_AreTheRecordedCutoffs()
    {
        Assert.Equal(5, Rcds013Limits.MaxStepSize);
        Assert.Equal(4, Rcds013Limits.MaxHistorySize);
        Rcds013Order six = new(StrictOrder.WithoutRelations(6), []);
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => Rcds013Laboratory.Step(six, new ElementPair(0, 1), 0));
        _ = Assert.Throws<ArgumentOutOfRangeException>(
            () => Rcds013Laboratory.History(six, RealizationHistory.Compose(six.Order, new ElementPair(0, 1))!));
    }

    private async Task<string> GetBodyAsync(string path)
    {
        using HttpResponseMessage response = await application.Client.GetAsync(path, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        // Razor encodes dynamic text (for example "->" and non-ASCII symbols), so assertions compare decoded text.
        return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    /// <summary>One application under the shipped configuration (no overrides), shared by the tests in this class.</summary>
    public sealed class ShippedApplication : IDisposable
    {
        private readonly ApplicationWebApplicationFactory _factory = new(new Dictionary<string, string?>());

        /// <summary>Initializes a new instance of the <see cref="ShippedApplication"/> class.</summary>
        public ShippedApplication() => Client = _factory.CreateHttpsClient();

        /// <summary>Gets the HTTPS client for the shared application.</summary>
        public HttpClient Client { get; }

        /// <inheritdoc/>
        public void Dispose()
        {
            Client.Dispose();
            _factory.Dispose();
        }
    }
}
