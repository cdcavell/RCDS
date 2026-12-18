using System.Net;
using RCDS.Web.Tests.Extensions;
using RCDS.Web.Tests.Infrastructure;

namespace RCDS.Web.Tests.Laboratory;

/// <summary>
/// Integration checks for the issue #140 RCDS-002 laboratory routes under the shipped configuration: anonymous access, the
/// provisional-review status, record presets recalculated in C#, the separation of excluded from malformed input, and the
/// boundary between finite illustration and the record's arguments.
/// </summary>
/// <remarks>
/// The tests share one application instance through <see cref="ShippedApplication"/>: every route is a stateless GET.
/// </remarks>
public sealed class Rcds002EndpointTests(Rcds002EndpointTests.ShippedApplication application)
    : IClassFixture<Rcds002EndpointTests.ShippedApplication>
{
    [Theory]
    [InlineData("/Laboratory/Rcds002")]
    [InlineData("/Laboratory/Rcds002/Gluing")]
    [InlineData("/Laboratory/Rcds002/Sectors")]
    [InlineData("/Laboratory/Rcds002/Digits")]
    [InlineData("/Laboratory/Rcds002/Coalgebras")]
    [InlineData("/Laboratory/Rcds002/Comparisons")]
    public async Task Rcds002Pages_AreAnonymous_AndCarryTheirOwnStatusLabel(string path)
    {
        string body = await GetBodyAsync(path);

        Assert.Contains("Finite set-level self-similarity demonstration; independent human review pending", body, StringComparison.Ordinal);
        Assert.Contains("https://github.com/cdcavell/RCDS/issues/141", body, StringComparison.Ordinal);
        Assert.Contains("https://github.com/cdcavell/RCDS/issues/140", body, StringComparison.Ordinal);
        Assert.Contains("docs/investigations/RCDS-002.md", body, StringComparison.Ordinal);
        Assert.DoesNotContain("https://github.com/cdcavell/RCDS/issues/104\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("<script", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Overview_LinksEveryObligationAndStatesWhatFiniteChecksCannotEstablish()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds002");

        Assert.Contains("What finite checks cannot establish", body, StringComparison.Ordinal);
        foreach (string anchor in new[]
        {
            "#lemma-p-the-pushout", "#g1-freyds-module-is-an-equational-system", "#g2-the-tensor-endofunctor-is-naturally-isomorphic-to-g",
            "#g3-the-interval-coalgebra-is-a-fixed-point", "#g4-terminality-theorem-21", "#g5-controls", "#g6-exact-validation-cases",
            "#bounded-comparison-with-rcds-005-issue-139-2026-12-18", "#bounded-comparison-with-rcds-003-issue-163-2026-12-18",
        })
        {
            Assert.Contains(anchor, body, StringComparison.Ordinal);
        }

        Assert.Contains("partial analogy (provisional)", body, StringComparison.Ordinal);
        Assert.Contains("no material connection (provisional)", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Gluing_Y0_HasThreePointsWithTheSharedPoint_AndAnIsomorphicCoend()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds002/Gluing?x0=1&x1=2&u=0&v=1");

        Assert.Contains("G(X)1 = {0_L; 1_L = 0_R; 1_R}", body, StringComparison.Ordinal);
        Assert.Contains("identifications: a = 0: 1_L = 0_R", body, StringComparison.Ordinal);
        Assert.Contains("|G(X)1| = 3; 2|X1| - |X0| = 3", body, StringComparison.Ordinal);
        Assert.Contains("eta well defined: yes; bijective: yes; commutes with endpoint maps: yes", body, StringComparison.Ordinal);
        Assert.Contains("eta natural at all of them: yes", body, StringComparison.Ordinal);
        Assert.Contains("X is an object of C", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Gluing_TwoEndpoints_FollowTheSizeLaw()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds002/Gluing?x0=2&x1=4&u=0,1&v=2,3");

        Assert.Contains("|G(X)1| = 6; 2|X1| - |X0| = 6", body, StringComparison.Ordinal);
        Assert.Contains("a = 0: 2_L = 0_R; a = 1: 3_L = 1_R", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Gluing_CollapseT_IsExcludedNotMalformed()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds002/Gluing?x0=1&x1=1&u=0&v=0");

        Assert.Contains("X is a well-formed diagram outside C", body, StringComparison.Ordinal);
        Assert.Contains("the images of u and v meet: u(0) = v(0) = 0", body, StringComparison.Ordinal);
        Assert.Contains("This is the collapse T of G5(iii)", body, StringComparison.Ordinal);
        Assert.Contains("G(X)1 = {0_L = 0_R}", body, StringComparison.Ordinal);
        Assert.DoesNotContain("role=\"alert\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Gluing_NonInjectiveU_NamesTheFailingPair()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds002/Gluing?x0=2&x1=3&u=0,0&v=1,2");

        Assert.Contains("u is not injective: u(0) = u(1) = 0", body, StringComparison.Ordinal);
        Assert.Contains("ND1: no", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Gluing_EmptyObject_IsAFixedPointOfG()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds002/Gluing?x0=0&x1=0&u=&v=");

        Assert.Contains("|G(X)1| = 0; 2|X1| - |X0| = 0", body, StringComparison.Ordinal);
        Assert.Contains("G(X)<sub>1</sub> is empty.", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Gluing_LargestDiagram_ReportsTheSkippedNaturalityCheck()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds002/Gluing?x0=3&x1=6&u=0,1,2&v=3,4,5");

        Assert.Contains("|G(X)1| = 9; 2|X1| - |X0| = 9", body, StringComparison.Ordinal);
        Assert.Contains("eta naturality: not run (1259712 candidate endomaps exceed the bound 50000)", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Sectors_SevenSixteenths_MatchesG6()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds002/Sectors?complex=%5B0%2C1%2F2%5D+%5B1%2F2%2C1%5D+%5B1%2F2%2C1%5D+1%2F2+(id)&depth=5");

        Assert.Contains("depth 1: m = [0,1/2]; enclosure [0, 1/2]", body, StringComparison.Ordinal);
        Assert.Contains("depth 2: m = [1/2,1]; enclosure [1/4, 1/2]", body, StringComparison.Ordinal);
        Assert.Contains("depth 3: m = [1/2,1]; enclosure [3/8, 1/2]", body, StringComparison.Ordinal);
        Assert.Contains("depth 4: m = 1/2; enclosure {7/16}", body, StringComparison.Ordinal);
        Assert.Contains("This describes the truncation, not the infinite complex.", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Sectors_TwoThirds_IsNeverASinglePoint()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds002/Sectors?complex=(%5B1%2F2%2C1%5D+%5B0%2C1%2F2%5D)&depth=4");

        Assert.Contains("depth 4: m = [0,1/2]; enclosure [5/8, 11/16]", body, StringComparison.Ordinal);
        Assert.Contains("of width 1/16", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("target=%5B1%2F2%2C1%5D+(%5B0%2C1%2F2%5D)&arrows=(sigma)", 4)]
    [InlineData("target=%5B0%2C1%2F2%5D+(%5B1%2F2%2C1%5D)&arrows=(tau)", 4)]
    [InlineData("target=%5B0%2C1%2F2%5D+%5B1%2F2%2C1%5D+%5B1%2F2%2C1%5D+1+(id)&arrows=tau+tau+tau+(id0)", 6)]
    [InlineData("target=%5B1%2F2%2C1%5D+%5B0%2C1%2F2%5D+0+(id)&arrows=sigma+sigma+(id0)", 5)]
    public async Task Sectors_ConnectingMapsFrom29_CommuteAtEveryCheckedSquare(string query, int depth)
    {
        string body = await GetBodyAsync($"/Laboratory/Rcds002/Sectors?complex=1%2F2+(id)&depth={depth}&{query}");

        Assert.Contains($"all {depth} checked squares commute: yes (finite check; no infinite map is inferred)", body, StringComparison.Ordinal);
        Assert.Contains("Finitely many commuting squares do not establish a map of infinite complexes", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Sectors_WrongArrows_ShowTheFailingSquare()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds002/Sectors?complex=1%2F2+(id)&depth=2&target=%5B1%2F2%2C1%5D+(%5B0%2C1%2F2%5D)&arrows=(tau)");

        Assert.Contains("k = 1: m' . f_k = [1/2,1] . tau = 1; f_(k-1) . m = id1 . 1/2 = 1/2; commutes: no", body, StringComparison.Ordinal);
        Assert.Contains("A checked square fails.", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Sectors_IllTypedArrows_StopTheSquares()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds002/Sectors?complex=1%2F2+(id)&depth=3&target=%5B1%2F2%2C1%5D+(%5B0%2C1%2F2%5D)&arrows=(id0)");

        Assert.Contains("k = 1: ill typed (f_(k-1) = id1, f_k = id0); later squares were not checked", body, StringComparison.Ordinal);
        Assert.Contains("inspected 1 of 3 requested squares; candidate is ill typed", body, StringComparison.Ordinal);
        Assert.DoesNotContain("k = 2:", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("complex=%5B0%2C1%2F2%5D+(id)", "first ill-typed index k = 2")]
    [InlineData("complex=(id)", "first ill-typed index k = 1")]
    [InlineData("complex=1%2F2+(%5B0%2C1%2F2%5D)", "first ill-typed index k = 2")]
    public async Task Sectors_IllTypedComplexes_AreReportedWithoutEnclosures(string query, string expected)
    {
        string body = await GetBodyAsync($"/Laboratory/Rcds002/Sectors?{query}&depth=3");

        Assert.Contains(expected, body, StringComparison.Ordinal);
        Assert.DoesNotContain("depth 1: m =", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Digits_OneHalf_HasTwoSequencesWithTheSameValue()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds002/Digits?t=1%2F2");

        Assert.Contains("left choice: 0.0(1); value 1/2", body, StringComparison.Ordinal);
        Assert.Contains("right choice: 0.1(0); value 1/2", body, StringComparison.Ordinal);
        Assert.Contains("choices differ: yes; both values equal t: yes", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Digits_OneThird_IsTheNonDyadicControl()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds002/Digits?t=1%2F3");

        Assert.Contains("left choice: 0.(01); value 1/3", body, StringComparison.Ordinal);
        Assert.Contains("choices differ: no; both values equal t: yes", body, StringComparison.Ordinal);
        Assert.Contains("t dyadic: no", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("7%2F16", "7/8", "7/32")]
    [InlineData("3%2F4", "3/2", "3/8")]
    public async Task Digits_DyadicPoint_StaysDyadicUnderDoublingAndHalving(string t, string doubled, string halved)
    {
        string body = await GetBodyAsync($"/Laboratory/Rcds002/Digits?t={t}");

        Assert.Contains($"t dyadic: yes; 2t = {doubled} dyadic: yes; t/2 = {halved} dyadic: yes", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Digits_LongCycle_IsAbbreviatedOnlyInTheTable()
    {
        const string cycle = "0000001010001000110111110000110010101100010110110011111101011101110010000011110011010100111010010011";
        string body = await GetBodyAsync("/Laboratory/Rcds002/Digits?t=1%2F101");

        Assert.Contains($"0.({cycle[..48]}… (100 digits))", body, StringComparison.Ordinal);
        Assert.Contains($"left choice: 0.({cycle}); value 1/101", body, StringComparison.Ordinal);
        Assert.Contains($"right choice: 0.({cycle}); value 1/101", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Coalgebras_OverlapExample_MatchesG6()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds002/Coalgebras?x0=1&x1=3&u=0&v=2&xi0=0&xi1=L0%2C+L2%2C+R2");

        Assert.Contains("x = 1: xi1(x) = 2_L = 0_R (i_L(2) = i_R(0)); left 0.0(1), right 0.1(0); f1(x) = 1/2", body, StringComparison.Ordinal);
        Assert.Contains("choice independent: yes; morphism into (I, iota): yes; xi invertible (fixed point): no", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Coalgebras_TwoCycle_HasValuesOneThirdAndTwoThirds()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds002/Coalgebras?x0=1&x1=4&u=0&v=3&xi0=0&xi1=L0%2C+L2%2C+R1%2C+R3");

        Assert.Contains("f1(x) = 1/3", body, StringComparison.Ordinal);
        Assert.Contains("f1(x) = 2/3", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Coalgebras_EmptyObject_IsAnInvertibleFixedPointNotCalledTerminal()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds002/Coalgebras?x0=0&x1=0&u=&v=&xi0=&xi1=");

        Assert.Contains("xi invertible (fixed point): yes", body, StringComparison.Ordinal);
        Assert.Contains("Being a fixed point does not make it terminal.", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Coalgebras_CollapseT_IsExcludedAndExplained()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds002/Coalgebras?x0=1&x1=1&u=0&v=0&xi0=0&xi1=L0");

        Assert.Contains("The carrier is outside C, so it is excluded from the coalgebra argument.", body, StringComparison.Ordinal);
        Assert.Contains("This is T of G5(iii).", body, StringComparison.Ordinal);
        Assert.Contains("value=\"L0\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Coalgebras_WrongEndpointValue_IsNotAMapInC()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds002/Coalgebras?x0=1&x1=3&u=0&v=2&xi0=0&xi1=R0%2C+L2%2C+R2");

        Assert.Contains("a = 0: xi1(u a) = 2_L = 0_R, i_L(u(xi0 a)) = 0_L", body, StringComparison.Ordinal);
        Assert.Contains("xi is a map in C: no", body, StringComparison.Ordinal);
        Assert.Contains("ξ is not a map in C", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Comparisons_JointCoveringWitness_IsInNeitherImage()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds002/Comparisons?x=1,1,0,0");

        Assert.Contains("x in image of a: no; x in image of b: no", body, StringComparison.Ordinal);
        Assert.Contains("sum = (1, 1, 0, 0); sum = x: yes", body, StringComparison.Ordinal);
        Assert.Contains("partial analogy (provisional)", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Comparisons_ShowTheRecordedCensusAndTheY0Witness_WithoutInput()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds002/Comparisons");

        Assert.Contains("|G(Y<sub>0</sub>)<sub>1</sub>| = 3, but |Y<sub>0,1</sub> × Y<sub>0,1</sub>| = 4.", body, StringComparison.Ordinal);
        Assert.Contains("49 (recorded: 49)", body, StringComparison.Ordinal);
        Assert.Contains("5,047 (recorded: 5,047)", body, StringComparison.Ordinal);
        Assert.Contains("(|X0|, |X1|) = (0, 0): only the empty object E", body, StringComparison.Ordinal);
        Assert.Contains("0 and 1: the finite fixed points of P have sizes 0 and 1", body, StringComparison.Ordinal);
        Assert.Contains("no material connection (provisional)", body, StringComparison.Ordinal);
        Assert.DoesNotContain("Reproducibility details", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/Laboratory/Rcds002/Gluing?x0=1&x1=2&u=0&v=2", "v, value at input 0:")]
    [InlineData("/Laboratory/Rcds002/Gluing?x0=4&x1=2&u=0&v=1", "|X0| must be a whole number from 0 to 3; 4 was entered")]
    [InlineData("/Laboratory/Rcds002/Gluing?x0=1&x1=7&u=0&v=1", "|X1| must be a whole number from 0 to 6; 7 was entered")]
    [InlineData("/Laboratory/Rcds002/Gluing?x0=1&x1=2&u=0,1&v=1", "u needs exactly 1 comma-separated value(s)")]
    [InlineData("/Laboratory/Rcds002/Sectors?complex=1%2F2+id&depth=3", "end the sequence with a nonempty repeating group")]
    [InlineData("/Laboratory/Rcds002/Sectors?complex=1%2F3+(id)&depth=3", "\"1/3\" is not one of the sector names")]
    [InlineData("/Laboratory/Rcds002/Sectors?complex=1%2F2+(id)&depth=0", "Depth n must be a whole number from 1 to 32; 0 was entered")]
    [InlineData("/Laboratory/Rcds002/Sectors?complex=1%2F2+(id)&depth=33", "Depth n must be a whole number from 1 to 32; 33 was entered")]
    [InlineData("/Laboratory/Rcds002/Sectors?complex=1%2F2+(id)&depth=3&target=1%2F2+(id)", "A candidate map needs both a target complex and its arrows f")]
    [InlineData("/Laboratory/Rcds002/Sectors?complex=1%2F2+(id)&depth=3&target=1%2F2+(id)&arrows=(rho)", "\"rho\" is not one of the arrow names")]
    [InlineData("/Laboratory/Rcds002/Digits?t=3%2F2", "t must lie in [0, 1]; 3/2 is greater than 1")]
    [InlineData("/Laboratory/Rcds002/Digits?t=1%2F1001", "denominator from 1 to 1,000")]
    [InlineData("/Laboratory/Rcds002/Digits?t=1%2F0", "denominator from 1 to 1,000")]
    [InlineData("/Laboratory/Rcds002/Coalgebras?x0=1&x1=3&u=0&v=2&xi0=0&xi1=L0%2C+Q2%2C+R2", "entry for x = 1: write L or R")]
    [InlineData("/Laboratory/Rcds002/Coalgebras?x0=1&x1=3&u=0&v=2&xi0=0&xi1=L0%2C+L3%2C+R2", "entry for x = 1: write L or R")]
    [InlineData("/Laboratory/Rcds002/Coalgebras?x0=1&x1=3&u=0&v=2&xi0=1&xi1=L0%2C+L2%2C+R2", "ξ0, value at input 0:")]
    [InlineData("/Laboratory/Rcds002/Coalgebras?x0=1&x1=1&u=0&v=0&xi0=0&xi0=0&xi1=L0", "ξ0 was supplied more than once")]
    [InlineData("/Laboratory/Rcds002/Coalgebras?x0=1&x1=1&u=0&v=0&xi0=0&xi1=L0&xi1=L0", "ξ1 was supplied more than once")]
    [InlineData("/Laboratory/Rcds002/Comparisons?x=1,1,0", "x")]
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
    public async Task ExcludedCarrier_OverlongStructureField_IsRejected()
    {
        string body = await GetBodyAsync($"/Laboratory/Rcds002/Coalgebras?x0=1&x1=1&u=0&v=0&xi0=0&xi1={new string('0', 101)}");

        Assert.Contains("role=\"alert\"", body, StringComparison.Ordinal);
        Assert.Contains("ξ1 is longer than 100 characters", body, StringComparison.Ordinal);
        Assert.Contains("aria-invalid=\"true\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("id=\"result-title\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("Reproducibility details", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task InvalidSize_KeepsTheDependentFieldsForRedisplay()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds002/Coalgebras?x0=9&x1=3&u=0&v=2&xi0=0&xi1=L0%2C+L2%2C+R2");

        Assert.Contains("value=\"0\"", body, StringComparison.Ordinal);
        Assert.Contains("value=\"L0, L2, R2\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Reproducibility_RecordsTheRequestAndCoreVersion()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds002/Digits?t=5%2F7");

        Assert.Contains("Request: /Laboratory/Rcds002/Digits?t=5%2F7", body, StringComparison.Ordinal);
        Assert.Contains("RCDS.Core version: ", body, StringComparison.Ordinal);
        Assert.Contains("Independent human review pending (issue #141). Not a proof", body, StringComparison.Ordinal);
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
