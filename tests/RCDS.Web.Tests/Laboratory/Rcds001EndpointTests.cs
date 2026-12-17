using System.Net;
using RCDS.Web.Tests.Extensions;
using RCDS.Web.Tests.Infrastructure;

namespace RCDS.Web.Tests.Laboratory;

/// <summary>
/// Integration checks for the issue #121 RCDS-001 laboratory routes under the shipped configuration: anonymous access,
/// the provisional-review status, record presets recalculated in C#, accessible rejection of invalid input and the
/// boundary between finite checks and statements about streams.
/// </summary>
/// <remarks>
/// The tests share one application instance through <see cref="ShippedApplication"/>: every route is a stateless GET,
/// and sharing avoids starting a host, with its file watchers, for each request.
/// </remarks>
public sealed class Rcds001EndpointTests(Rcds001EndpointTests.ShippedApplication application)
    : IClassFixture<Rcds001EndpointTests.ShippedApplication>
{
    [Theory]
    [InlineData("/Laboratory/Rcds001")]
    [InlineData("/Laboratory/Rcds001/Feedback")]
    [InlineData("/Laboratory/Rcds001/Chains")]
    public async Task Rcds001Pages_AreAnonymous_AndCarryTheirOwnStatusLabel(string path)
    {
        string body = await GetBodyAsync(path);

        Assert.Contains("Finite guarded-feedback demonstration; independent human review pending", body, StringComparison.Ordinal);
        Assert.Contains("https://github.com/cdcavell/RCDS/issues/122", body, StringComparison.Ordinal);
        Assert.Contains("https://github.com/cdcavell/RCDS/issues/121", body, StringComparison.Ordinal);
        Assert.Contains("docs/investigations/RCDS-001.md", body, StringComparison.Ordinal);
        Assert.DoesNotContain("https://github.com/cdcavell/RCDS/issues/21\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("https://github.com/cdcavell/RCDS/issues/104", body, StringComparison.Ordinal);
        Assert.DoesNotContain("<script", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task LandingPage_LinksTheRcds001SpecimenFirst()
    {
        string body = await GetBodyAsync("/Laboratory");

        int rcds001 = body.IndexOf("<h3><a href=\"/Laboratory/Rcds001\">", StringComparison.Ordinal);
        int rcds003 = body.IndexOf("<h3><a href=\"/Laboratory/Rcds003\">", StringComparison.Ordinal);
        Assert.True(rcds001 >= 0);
        Assert.True(rcds001 < rcds003);
        Assert.Contains("https://github.com/cdcavell/RCDS/issues/120", body, StringComparison.Ordinal);
        Assert.Contains("https://github.com/cdcavell/RCDS/issues/122", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Overview_StatesWhatFiniteChecksCannotEstablish()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds001");

        Assert.Contains("What finite checks cannot establish", body, StringComparison.Ordinal);
        Assert.Contains("#q4-exactly-one-guarded-solution", body, StringComparison.Ordinal);
        Assert.Contains("#q2-chain-maps-and-causal-stream-functions", body, StringComparison.Ordinal);
        Assert.Contains("#failure-checks-without-the-guard", body, StringComparison.Ordinal);
        Assert.Contains("href=\"/Laboratory/Rcds001/Feedback\"", body, StringComparison.Ordinal);
        Assert.Contains("href=\"/Laboratory/Rcds001/Chains\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Feedback_RunningSumsPreset_ReproducesQ6()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds001/Feedback?x=3,-1,4,1,-5,9,-2,6&r=0&h=sum&out=sum&y=0,3,2,6,7,2,11,9&alphabet=2&depth=2");

        Assert.Contains("The guarded solution satisfies Equation (1) at every stage 0 to 8.", body, StringComparison.Ordinal);
        Assert.Contains("stage 8: x|8 = (3, -1, 4, 1, -5, 9, -2, 6); s = (0, 3, 2, 6, 7, 2, 11, 9); Equation (1): yes; truncation: yes; Tr = (3, 2, 6, 7, 2, 11, 9, 15)", body, StringComparison.Ordinal);
        Assert.Contains("y satisfies Equation (1) at stage 8.", body, StringComparison.Ordinal);
        Assert.Contains("Guarded: 1 of 64 chain map(s) solve Equation (1).", body, StringComparison.Ordinal);
        Assert.Contains("traced prefix from RCDS.Core equals the last stage: yes", body, StringComparison.Ordinal);
        Assert.Contains("Request: /Laboratory/Rcds001/Feedback?", body, StringComparison.Ordinal);
        Assert.Contains("RCDS.Core version: ", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Feedback_InvalidCandidate_IsReportedAsFailing()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds001/Feedback?x=3,-1,4,1,-5,9,-2,6&r=0&h=sum&out=sum&y=3,2,6,7,2,11,9,15&alphabet=2&depth=2");

        Assert.Contains("y does not satisfy Equation (1) at stage 8.", body, StringComparison.Ordinal);
        Assert.Contains("differs from the guarded solution at position(s) 0, 1, 2, 3, 4, 5, 6, 7", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/Laboratory/Rcds001/Feedback?x=1,2,3&r=0&h=feedback&out=input&y=1,2,3&alphabet=2&depth=2", "Unguarded: 64 solve y = h(x, y), so uniqueness fails without the guard")]
    [InlineData("/Laboratory/Rcds001/Feedback?x=5,5,5,5&r=0&h=successor&out=feedback&y=0,1,2,3&alphabet=3&depth=1", "Unguarded: 0 solve y = h(x, y), so existence fails without the guard")]
    public async Task Feedback_FailureChecks_CountUnguardedSolutions(string path, string expected)
    {
        string body = await GetBodyAsync(path);

        Assert.Contains(expected, body, StringComparison.Ordinal);
        Assert.Contains("Exactly one, consistent with Q4 for this case.", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Chains_LetterSwapPreset_ShowsTheWitnessAndTheSectionObstruction()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds001/Chains?alphabet=2&depth=2&letter=0&f=00,10,01,11");

        Assert.Contains("64 chain map(s) and 64 prefix-causal function(s)", body, StringComparison.Ordinal);
        Assert.Contains("No section of the counit exists.", body, StringComparison.Ordinal);
        Assert.Contains("f is not prefix-causal.", body, StringComparison.Ordinal);
        Assert.Contains("The inputs 00 and 01 agree on their first 1 letter(s), but f gives 00 and 10", body, StringComparison.Ordinal);
        Assert.Contains("that last-stage equality is not a limit map of a chain morphism", body, StringComparison.Ordinal);
        Assert.Contains("families s_i : R^i -> R^N enumerated 16384; natural 4; pointwise splittings 16; sections 0", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Chains_OneLetter_HasASection()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds001/Chains?alphabet=1&depth=4&letter=0&f=0000");

        Assert.Contains("1 section(s) of the counit exist.", body, StringComparison.Ordinal);
        Assert.Contains("f is prefix-causal.", body, StringComparison.Ordinal);
        Assert.Contains("padding splitting e_i(u) = u . 0^(N-i) is natural: yes", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/Laboratory/Rcds001/Feedback?x=1,2&r=0&h=sum&out=sum&y=1&alphabet=2&depth=2", "Candidate y has length 1 but the input x has length 2")]
    [InlineData("/Laboratory/Rcds001/Feedback?x=1,2&r=1001&h=sum&out=sum&alphabet=2&depth=2", "outside the supported range -1000 to 1000")]
    [InlineData("/Laboratory/Rcds001/Feedback?x=1,2&r=0&h=product&out=sum&alphabet=2&depth=2", "Feedback h must be one of: sum, feedback, successor, input.")]
    [InlineData("/Laboratory/Rcds001/Feedback?x=1,2&r=0&h=sum&out=sum&alphabet=2&depth=3", "census depth is at most 2")]
    [InlineData("/Laboratory/Rcds001/Feedback?x=1,2&r=0&h=sum&out=sum&alphabet=0&depth=0", "inhabited alphabet")]
    [InlineData("/Laboratory/Rcds001/Feedback?x=1,2,3,4,5,6,7,8,9,10,11,12,13&r=0&h=sum&out=sum&alphabet=2&depth=2", "at most 12 are supported")]
    [InlineData("/Laboratory/Rcds001/Feedback?x=1,2&h=sum&out=sum&alphabet=2&depth=2", "Initial letter r is missing")]
    [InlineData("/Laboratory/Rcds001/Chains?alphabet=3&depth=2&letter=0", "census depth is at most 1")]
    [InlineData("/Laboratory/Rcds001/Chains?alphabet=2&depth=2&letter=2", "Padding letter must be a whole number from 0 to 1")]
    [InlineData("/Laboratory/Rcds001/Chains?alphabet=2&depth=2&letter=0&f=00,01,20,11", "contains '2', which is not a letter of R = {0, 1}")]
    [InlineData("/Laboratory/Rcds001/Chains?alphabet=2&depth=2&letter=0&f=00,01", "has 2 value(s) but R^2 has 4 word(s)")]
    [InlineData("/Laboratory/Rcds001/Chains?alphabet=2&depth=0&letter=0&f=0", "at depth N = 0 there is only one function")]
    [InlineData("/Laboratory/Rcds001/Chains?alphabet=5&depth=1&letter=0", "from 0 to 4; 5 was entered")]
    public async Task InvalidInput_IsRejectedAccessibly_WithoutCalculating(string path, string expectedMessage)
    {
        string body = await GetBodyAsync(path);

        Assert.Contains("role=\"alert\"", body, StringComparison.Ordinal);
        Assert.Contains(expectedMessage, body, StringComparison.Ordinal);
        Assert.Contains("aria-invalid=\"true\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("id=\"result-title\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("Reproducibility details", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task InvalidAlphabet_KeepsTheDependentFieldsForRedisplay()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds001/Feedback?x=1,2&r=0&h=successor&out=sum&y=7,8&alphabet=9&depth=5");

        Assert.Contains("value=\"7,8\"", body, StringComparison.Ordinal);
        Assert.Contains("value=\"5\"", body, StringComparison.Ordinal);
        Assert.Contains("<option value=\"successor\" selected=\"selected\">", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/Laboratory/Rcds001")]
    [InlineData("/Laboratory/Rcds001/Feedback")]
    [InlineData("/Laboratory/Rcds001/Chains")]
    public async Task Rcds001Pages_AreListedFirstInTheNavigation(string path)
    {
        string body = await GetBodyAsync(path);
        int start = body.IndexOf("<nav class=\"lab-nav\"", StringComparison.Ordinal);
        string navigation = body[start..body.IndexOf("</nav>", start, StringComparison.Ordinal)];

        Assert.Contains($"href=\"{path}\" aria-current=\"page\"", navigation, StringComparison.Ordinal);
        Assert.True(navigation.IndexOf(">RCDS-001 explorer</summary>", StringComparison.Ordinal)
            < navigation.IndexOf(">RCDS-003 explorer</summary>", StringComparison.Ordinal));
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
