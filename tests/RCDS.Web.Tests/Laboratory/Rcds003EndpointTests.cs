using System.Net;
using RCDS.Web.Tests.Extensions;
using RCDS.Web.Tests.Infrastructure;

namespace RCDS.Web.Tests.Laboratory;

/// <summary>
/// Integration checks for the issue #105 RCDS-003 laboratory routes under the shipped configuration: anonymous access,
/// the provisional-review status, record presets recalculated in C#, accessible rejection of invalid input and the
/// boundary between finite checks and universal properties.
/// </summary>
/// <remarks>
/// The tests share one application instance through <see cref="ShippedApplication"/>: every route is a stateless GET,
/// and sharing avoids starting a host, with its file watchers, for each request.
/// </remarks>
public sealed class Rcds003EndpointTests(Rcds003EndpointTests.ShippedApplication application)
    : IClassFixture<Rcds003EndpointTests.ShippedApplication>
{
    [Theory]
    [InlineData("/Laboratory/Rcds003")]
    [InlineData("/Laboratory/Rcds003/Functor")]
    [InlineData("/Laboratory/Rcds003/Morphisms")]
    [InlineData("/Laboratory/Rcds003/FixedPoints")]
    [InlineData("/Laboratory/Rcds003/Pairing")]
    public async Task Rcds003Pages_AreAnonymous_AndCarryTheirOwnStatusLabel(string path)
    {
        string body = await GetBodyAsync(path);

        Assert.Contains("Finite categorical demonstration; independent human review pending", body, StringComparison.Ordinal);
        Assert.Contains("https://github.com/cdcavell/RCDS/issues/104", body, StringComparison.Ordinal);
        Assert.Contains("docs/investigations/RCDS-003.md", body, StringComparison.Ordinal);
        Assert.DoesNotContain("https://github.com/cdcavell/RCDS/issues/21", body, StringComparison.Ordinal);
        Assert.DoesNotContain("https://github.com/cdcavell/RCDS/issues/89", body, StringComparison.Ordinal);
        Assert.DoesNotContain("<script", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task LandingPage_LinksTheRcds003Specimen()
    {
        string body = await GetBodyAsync("/Laboratory");

        Assert.Contains("href=\"/Laboratory/Rcds003\"", body, StringComparison.Ordinal);
        Assert.Contains("https://github.com/cdcavell/RCDS/issues/103", body, StringComparison.Ordinal);
        Assert.Contains("https://github.com/cdcavell/RCDS/issues/104", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Overview_StatesWhatFiniteChecksCannotEstablish()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds003");

        Assert.Contains("What finite checks cannot establish", body, StringComparison.Ordinal);
        Assert.Contains("#p6-no-canonical-fixed-point-under-definition-43", body, StringComparison.Ordinal);
        Assert.Contains("#p5-the-cantor-pairing-fixed-point-on-the-natural-numbers", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Functor_ShowsTheArrowAssignmentAndTheLaws()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds003/Functor?x=2&y=3&z=2&f=2,0&g=1,1,0");

        Assert.Contains("Every checked equation holds for these functions.", body, StringComparison.Ordinal);
        Assert.Contains("(0, 1): P(f) = (2, 0); P(g o f) = (0, 1); P(g) o P(f) = (0, 1)", body, StringComparison.Ordinal);
        Assert.Contains("g o f = [0, 1]", body, StringComparison.Ordinal);
        Assert.Contains("Non-injective g, bijective composite", body, StringComparison.Ordinal);
        Assert.Contains("P(g o f) = P(g) o P(f): yes", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Functor_EmptySource_IsHandledExplicitly()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds003/Functor?x=0&y=2&z=1&f=&g=0,0");

        Assert.Contains("P(X) is empty", body, StringComparison.Ordinal);
        Assert.Contains("f = [] : X -> Y", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Morphisms_EmptyAlgebraPreset_HasExactlyOneMorphism_AndIsNotCalledInitial()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds003/Morphisms?kind=algebra&s=0&sa=&t=2&ta=0,0,1,1&h=");

        Assert.Contains("functions enumerated: 1; morphisms: 1", body, StringComparison.Ordinal);
        Assert.Contains("Initiality of the source would require this for <em>every</em> algebra", body, StringComparison.Ordinal);
        Assert.Contains("candidate []: morphism: yes", body, StringComparison.Ordinal);
        Assert.DoesNotContain("lab-verdict lab-fail", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Morphisms_DiagonalCoalgebraPreset_HasOnlyTheConstantMorphism()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds003/Morphisms?kind=coalgebra&s=2&sa=(0,0),(1,1)&t=1&ta=(0,0)&h=0,0");

        Assert.Contains("source structure: 0 -> (0, 0); 1 -> (1, 1); invertible: no", body, StringComparison.Ordinal);
        Assert.Contains("functions enumerated: 1; morphisms: 1", body, StringComparison.Ordinal);
        Assert.Contains("candidate [0, 0]: morphism: yes", body, StringComparison.Ordinal);
        Assert.Contains("Terminality of the target would require this for <em>every</em> coalgebra", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/Laboratory/Rcds003/Morphisms?kind=algebra&s=1&sa=0&t=0&ta=", "not initial")]
    [InlineData("/Laboratory/Rcds003/Morphisms?kind=coalgebra&s=1&sa=(0,0)&t=0&ta=", "not terminal")]
    public async Task Morphisms_P6Presets_HaveNoMorphism_AndRefuteTheUniversalProperty(string path, string verdict)
    {
        string body = await GetBodyAsync(path);

        Assert.Contains("functions enumerated: 0; morphisms: 0", body, StringComparison.Ordinal);
        Assert.Contains(verdict, body, StringComparison.Ordinal);
        Assert.Contains("lab-verdict lab-fail", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Morphisms_SeveralMorphisms_RefuteUniqueness()
    {
        // Every map is a morphism of ({0, 1}, d) to itself, since b'(k(u)) = (k(u), k(u)) = P(k)(u, u).
        string body = await GetBodyAsync("/Laboratory/Rcds003/Morphisms?kind=coalgebra&s=2&sa=(0,0),(1,1)&t=2&ta=(0,0),(1,1)");

        Assert.Contains("functions enumerated: 4; morphisms: 4", body, StringComparison.Ordinal);
        Assert.Contains("not terminal", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Morphisms_FailingCandidate_ShowsWhereTheEquationFails()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds003/Morphisms?kind=algebra&s=2&sa=0,0,1,1&t=2&ta=0,1,0,1&h=0,1");

        Assert.Contains("candidate [0, 1]: morphism: no", body, StringComparison.Ordinal);
        Assert.Contains("at (0, 1): left 0; right 1; equal: no", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/Laboratory/Rcds003/FixedPoints?size=0&delta=", "functions X -> P(X) enumerated: 1; bijections: 1")]
    [InlineData("/Laboratory/Rcds003/FixedPoints?size=1&delta=(0,0)", "functions X -> P(X) enumerated: 1; bijections: 1")]
    [InlineData("/Laboratory/Rcds003/FixedPoints?size=2&delta=(0,1),(1,0)", "functions X -> P(X) enumerated: 16; bijections: 0")]
    [InlineData("/Laboratory/Rcds003/FixedPoints?size=4&delta=", "functions X -> P(X) enumerated: 65536; bijections: 0")]
    public async Task FixedPoints_Presets_AreRecalculated(string path, string census)
    {
        string body = await GetBodyAsync(path);

        Assert.Contains(census, body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task FixedPoints_TwoElementCandidate_ListsTheMissedPairs()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds003/FixedPoints?size=2&delta=(0,1),(1,0)");

        Assert.Contains("injective: yes; surjective: no; bijection: no", body, StringComparison.Ordinal);
        Assert.Contains("pairs missed: (0, 0), (1, 1)", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Pairing_RecordValues_AndWitnesses_AreRecalculated()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds003/Pairing?number=4&m=1&n=1&k=5");

        Assert.Contains("c(0..K) = (0, 0), (1, 0), (0, 1), (2, 0), (1, 1), (0, 2)", body, StringComparison.Ordinal);
        Assert.Contains("c o id = P(id) o c for N = 0..K: yes", body, StringComparison.Ordinal);
        Assert.Contains("c o z = P(z) o c (z = constant 0) for N = 0..K: yes", body, StringComparison.Ordinal);
        Assert.Contains("N <= K with q(N, N) = N: 0", body, StringComparison.Ordinal);
        Assert.Contains("not a proof for all of", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Pairing_LargestInputs_AreExact()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds003/Pairing?number=1000000000000&m=1000000&n=1000000&k=0");

        // s = 1414213 is the largest s with T(s) = s(s + 1)/2 <= 10^12; q(10^6, 10^6) = T(2 * 10^6) + 10^6.
        Assert.Contains("N = 1000000000000; s = 1414213; T(s) = 999999911791;", body, StringComparison.Ordinal);
        Assert.Contains("q(m, n) = 2000002000000", body, StringComparison.Ordinal);
        Assert.Contains("c(q(m, n)) = (1000000, 1000000); c(q(m, n)) = (m, n): yes", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/Laboratory/Rcds003/Functor?x=5&y=1&z=1&f=0&g=0", "|X| must be a whole number from 0 to 4; 5 was entered")]
    [InlineData("/Laboratory/Rcds003/Functor?x=2&y=1&z=1&f=0&g=0", "f needs exactly 2 comma-separated value(s)")]
    [InlineData("/Laboratory/Rcds003/Functor?x=1&y=0&z=1&f=0&g=", "the target is the empty set")]
    [InlineData("/Laboratory/Rcds003/Functor?x=1&y=2&z=1&f=2&g=0,0", "2 is not an element of the set")]
    [InlineData("/Laboratory/Rcds003/Functor?x=1&y=2&z=1&f=0.5&g=0,0", "not an integer")]
    [InlineData("/Laboratory/Rcds003/Morphisms?kind=monoid&s=0&sa=&t=0&ta=", "Kind must be one of: algebra, coalgebra.")]
    [InlineData("/Laboratory/Rcds003/Morphisms?kind=algebra&s=2&sa=0,1&t=0&ta=", "Source structure map needs exactly 4 comma-separated value(s)")]
    [InlineData("/Laboratory/Rcds003/Morphisms?kind=coalgebra&s=1&sa=0&t=0&ta=", "expected \"(\" at character 1")]
    [InlineData("/Laboratory/Rcds003/Morphisms?kind=coalgebra&s=1&sa=(0,0&t=0&ta=", "is not closed")]
    [InlineData("/Laboratory/Rcds003/Morphisms?kind=coalgebra&s=1&sa=(0,0,0)&t=0&ta=", "exactly two components")]
    [InlineData("/Laboratory/Rcds003/Morphisms?kind=algebra&s=1&sa=0&t=1&ta=0&h=0,0", "Candidate h needs exactly 1")]
    [InlineData("/Laboratory/Rcds003/FixedPoints?size=0&delta=,", "expected \"(\"")]
    [InlineData("/Laboratory/Rcds003/FixedPoints?size=2&delta=(0,1),,(1,0)", "expected \"(\"")]
    [InlineData("/Laboratory/Rcds003/FixedPoints?size=2&delta=(0,1)", "needs exactly 2 pair(s)")]
    [InlineData("/Laboratory/Rcds003/FixedPoints?size=2&delta=(0,1),(2,0)", "2 is not an element of the set")]
    [InlineData("/Laboratory/Rcds003/FixedPoints?size=-1", "must be a whole number from 0 to 4; -1 was entered")]
    [InlineData("/Laboratory/Rcds003/Pairing?number=1000000000001&m=0&n=0&k=0", "N must be a whole number from 0 to 1,000,000,000,000")]
    [InlineData("/Laboratory/Rcds003/Pairing?number=1&m=-1&n=0&k=0", "m must be a whole number from 0 to 1,000,000; -1 was entered")]
    [InlineData("/Laboratory/Rcds003/Pairing?number=1&m=0&n=0&k=31", "K must be a whole number from 0 to 30")]
    [InlineData("/Laboratory/Rcds003/Pairing?number=1&m=0&n=0", "K is missing")]
    [InlineData("/Laboratory/Rcds003/Pairing?number=99999999999999999999999&m=0&n=0&k=0", "99999999999999999999999 was entered")]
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
    public async Task InvalidSize_KeepsTheDependentFieldsForRedisplay()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds003/Morphisms?kind=algebra&s=7&sa=1,2,3&t=0&ta=&h=9");

        Assert.Contains("value=\"1,2,3\"", body, StringComparison.Ordinal);
        Assert.Contains("value=\"9\"", body, StringComparison.Ordinal);
        Assert.Contains("<option value=\"algebra\" selected=\"selected\">", body, StringComparison.Ordinal);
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
