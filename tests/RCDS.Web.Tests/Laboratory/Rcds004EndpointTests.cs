using System.Net;
using RCDS.Web.Tests.Extensions;
using RCDS.Web.Tests.Infrastructure;

namespace RCDS.Web.Tests.Laboratory;

/// <summary>
/// Integration checks for the issue #186 RCDS-004 laboratory routes under the shipped configuration: anonymous access, the
/// provisional-review status, record presets recalculated in C#, strict rejection of malformed input, and the boundary between
/// finite illustration and the record's arguments. Expected values were written by hand from the coordinates.
/// </summary>
/// <remarks>
/// The tests share one application instance through <see cref="ShippedApplication"/>: every route is a stateless GET.
/// </remarks>
public sealed class Rcds004EndpointTests(Rcds004EndpointTests.ShippedApplication application)
    : IClassFixture<Rcds004EndpointTests.ShippedApplication>
{
    private const string _diamond = "0%2C0%3B1%2C-1%2F2%3B1%2C1%2F2%3B2%2C0";

    [Theory]
    [InlineData("/Laboratory/Rcds004")]
    [InlineData("/Laboratory/Rcds004/CausalSet")]
    [InlineData("/Laboratory/Rcds004/Isomorphism")]
    public async Task Rcds004Pages_AreAnonymous_AndCarryTheirOwnStatusLabel(string path)
    {
        string body = await GetBodyAsync(path);

        Assert.Contains("Finite causal-order demonstration; independent human review pending", body, StringComparison.Ordinal);
        Assert.Contains("https://github.com/cdcavell/RCDS/issues/187", body, StringComparison.Ordinal);
        Assert.Contains("https://github.com/cdcavell/RCDS/issues/186", body, StringComparison.Ordinal);
        Assert.Contains("docs/investigations/RCDS-004.md", body, StringComparison.Ordinal);
        Assert.DoesNotContain("https://github.com/cdcavell/RCDS/issues/141\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("<script", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("id=\"result-title\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Overview_LinksEveryObligationAndStatesWhatFiniteChecksCannotEstablish()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds004");

        Assert.Contains("What finite checks cannot establish", body, StringComparison.Ordinal);
        foreach (string anchor in new[]
        {
            "#definitions-and-assumptions", "#e1-reflexivity", "#e2-transitivity", "#e3-noncircularity", "#e4-causal-set-and-condition-1",
            "#e5-controls", "#exact-validation-cases-for-e6-issue-184", "#bounded-bridge-to-rcds-005-issue-185",
        })
        {
            Assert.Contains(anchor, body, StringComparison.Ordinal);
        }

        Assert.Contains("instance (provisional), order structure only", body, StringComparison.Ordinal);
        Assert.Contains("contains y itself (convention C-2)", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CausalSet_DiamondWithItsOrder_IsACausalSetSatisfyingConditionOne()
    {
        string body = await GetBodyAsync($"/Laboratory/Rcds004/CausalSet?events={_diamond}&order=1111+0101+0011+0001");

        Assert.Contains("The induced relation is a partial order on this F.", body, StringComparison.Ordinal);
        Assert.Contains("induced relation (row i, column j = 1 when i <= j): 1111 0101 0011 0001", body, StringComparison.Ordinal);
        Assert.Contains("reflexive: yes; transitive: yes; noncircular: yes; partial order: yes", body, StringComparison.Ordinal);
        Assert.Contains("A(0, 3) = {0, 1, 2, 3}; A(1, 3) = {1, 3}", body, StringComparison.Ordinal);
        Assert.Contains("condition (1) holds for every pair", body, StringComparison.Ordinal);
        Assert.Contains("psi images: 0: (0, 0, 0, 0, …); 1: (3/2, 1/2, 0, 0, …); 2: (1/2, 3/2, 0, 0, …); 3: (2, 2, 0, 0, …)", body, StringComparison.Ordinal);
        Assert.Contains("coordinatewise relation of images: 1111 0101 0011 0001; equals induced relation: yes", body, StringComparison.Ordinal);
        Assert.Contains("pair (1, 2): dt = 0, dx = 1, spacelike; 1 <= 2: no; 2 <= 1: no; squared interval 1; l2 squared distance of images 2", body, StringComparison.Ordinal);
        Assert.Contains("Reproducibility details", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CausalSet_ClaimedExtraRelation_FailsConditionOne()
    {
        string body = await GetBodyAsync($"/Laboratory/Rcds004/CausalSet?events={_diamond}&order=1111+0111+0011+0001");

        Assert.Contains("Condition (1) fails at (1, 2).", body, StringComparison.Ordinal);
        Assert.Contains("claimed order: 1111 0111 0011 0001; partial order: yes", body, StringComparison.Ordinal);
        Assert.Contains("condition (1) fails at (1, 2): claimed yes, causal no", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CausalSet_WithoutAClaimedOrder_SkipsConditionOne()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds004/CausalSet?events=0%2C0%3B1%2C0&order=");

        Assert.Contains("claimed order: none entered; condition (1) not checked", body, StringComparison.Ordinal);
        Assert.Contains("holds by construction (E4)", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CausalSet_NullBoundary_IsRelatedOnTheLineAndUnrelatedJustOutside()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds004/CausalSet?events=0%2C0%3B1%2C1%3B1%2C1001%2F1000");

        Assert.Contains("induced relation (row i, column j = 1 when i <= j): 110 010 001", body, StringComparison.Ordinal);
        Assert.Contains("pair (0, 1): dt = 1, dx = 1, null; 0 <= 1: yes; 1 <= 0: no; squared interval 0; l2 squared distance of images 4", body, StringComparison.Ordinal);
        Assert.Contains("pair (0, 2): dt = 1, dx = 1001/1000, spacelike; 0 <= 2: no", body, StringComparison.Ordinal);
        Assert.Contains("2: (-1/1000, 2001/1000, 0, 0, …)", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CausalSet_Bc4_EqualSquaredIntervals_DifferentImageDistances()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds004/CausalSet?events=0%2C0%3B1%2C0%3B5%2F4%2C3%2F4");

        Assert.Contains("pair (0, 1): dt = 1, dx = 0, timelike; 0 <= 1: yes; 1 <= 0: no; squared interval -1; l2 squared distance of images 2", body, StringComparison.Ordinal);
        Assert.Contains("pair (0, 2): dt = 5/4, dx = 3/4, timelike; 0 <= 2: yes; 2 <= 0: no; squared interval -1; l2 squared distance of images 17/4", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CausalSet_Bc5_ShowsTheLexicographicMismatch()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds004/CausalSet?events=0%2C0%3B0%2C1");

        Assert.Contains("lexicographic mismatches: (1, 0): causal no, lexicographic yes", body, StringComparison.Ordinal);
        Assert.Contains("preserves but does not reflect the causal relation (BC-5)", body, StringComparison.Ordinal);
        Assert.Contains("Alexandroff sets A(x, y), x <= y, x != y: none", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("events=0%2C0%3B1%2C0%3B2%2F2%2C0", "events 1 and 2 are both (1, 0)")]
    [InlineData("events=", "must contain at least one event")]
    [InlineData("events=0%2C0%3B1%2C0&order=11", "Claimed order must be 2 rows of 2 digits 0 or 1")]
    [InlineData("events=0%2C0%3B1%2C0&order=12+01", "row 0 is \"12\"")]
    [InlineData("events=0.5%2C0", "event 0, t must be an integer p or a fraction p/q")]
    [InlineData("events=0%2C0&events=1%2C0", "Events F was supplied more than once")]
    public async Task CausalSet_RejectsMalformedInputBeforeAnyCalculation(string query, string expected)
    {
        string body = await GetBodyAsync("/Laboratory/Rcds004/CausalSet?" + query);

        Assert.Contains("role=\"alert\"", body, StringComparison.Ordinal);
        Assert.Contains(expected, body, StringComparison.Ordinal);
        Assert.Contains("aria-invalid=\"true\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("id=\"result-title\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("Reproducibility details", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CausalSet_RejectsAnOverlongEventField_AndKeepsTheOrderForRedisplay()
    {
        string events = string.Join("%3B", Enumerable.Repeat("1000%2F999%2C-1000%2F999", 14));
        string body = await GetBodyAsync($"/Laboratory/Rcds004/CausalSet?events={events}&order=11+01");

        Assert.Contains("Events F is longer than 240 characters", body, StringComparison.Ordinal);
        Assert.Contains("value=\"11 01\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("id=\"result-title\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Isomorphism_E5iii_ChainsAreIsomorphicButNotByAnIntervalPreservingMap()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds004/Isomorphism?first=0%2C0%3B1%2C0&second=0%2C0%3B2%2C0");

        Assert.Contains("Order isomorphic: 0 ↦ 0, 1 ↦ 1.", body, StringComparison.Ordinal);
        Assert.Contains("The squared-interval multisets differ", body, StringComparison.Ordinal);
        Assert.Contains("order isomorphism F -> F': 0 -> 0, 1 -> 1", body, StringComparison.Ordinal);
        Assert.Contains("sorted squared intervals of F: (-1)", body, StringComparison.Ordinal);
        Assert.Contains("sorted squared intervals of F': (-4)", body, StringComparison.Ordinal);
        Assert.Contains("equal squared-interval multisets: no", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("first=0%2C0%3B1%2C0%3B2%2C1%2F2&second=0%2C0%3B0%2C1%3B1%2F2%2C3", "order isomorphism F -> F': none")]
    [InlineData("first=0%2C0%3B1%2C0&second=0%2C0%3B1%2C0%3B2%2C0", "order isomorphism F -> F': none (different sizes)")]
    public async Task Isomorphism_ReportsWhenNoneExists(string query, string expected)
    {
        string body = await GetBodyAsync("/Laboratory/Rcds004/Isomorphism?" + query);

        Assert.Contains(expected, body, StringComparison.Ordinal);
        Assert.Contains("Not order isomorphic", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Isomorphism_ValidatesBothSetsAndNamesEachField()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds004/Isomorphism?first=0%2C0%3B0%2C0&second=1%2F0%2C0");

        Assert.Contains("Set F: events 0 and 1 are both (0, 0)", body, StringComparison.Ordinal);
        Assert.Contains("Set F′: event 0, t must be an integer p or a fraction p/q", body, StringComparison.Ordinal);
        Assert.DoesNotContain("id=\"result-title\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Reproducibility_RecordsTheConventionsRequestAndCoreVersion()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds004/CausalSet?events=0%2C0%3B1%2C0");

        Assert.Contains("Request: /Laboratory/Rcds004/CausalSet?events=0,0;1,0", body, StringComparison.Ordinal);
        Assert.Contains("RCDS.Core version: ", body, StringComparison.Ordinal);
        Assert.Contains("convention C-2: J-(q) contains q", body, StringComparison.Ordinal);
        Assert.Contains("Independent human review pending (issue #187). Finite illustration, not proof", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CausalSetPresets_AllResolveToResults()
    {
        string page = await GetBodyAsync("/Laboratory/Rcds004/CausalSet");
        string[] presets = [.. page.Split("href=\"").Skip(1).Select(part => part[..part.IndexOf('"', StringComparison.Ordinal)])
            .Where(link => link.StartsWith("/Laboratory/Rcds004/CausalSet?", StringComparison.Ordinal))];

        Assert.Equal(8, presets.Length);
        foreach (string preset in presets)
        {
            string body = await GetBodyAsync(preset);
            bool rejectedPreset = preset.Contains("2%2F2", StringComparison.Ordinal);
            Assert.Equal(!rejectedPreset, body.Contains("id=\"result-title\"", StringComparison.Ordinal));
        }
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
