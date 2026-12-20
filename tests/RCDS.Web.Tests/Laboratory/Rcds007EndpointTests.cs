using System.Net;
using RCDS.Web.Tests.Extensions;
using RCDS.Web.Tests.Infrastructure;

namespace RCDS.Web.Tests.Laboratory;

/// <summary>Integration checks for the bounded RCDS-007 laboratory specimen.</summary>
public sealed class Rcds007EndpointTests(Rcds007EndpointTests.ShippedApplication application)
    : IClassFixture<Rcds007EndpointTests.ShippedApplication>
{
    [Fact]
    public async Task Page_IsAnonymousAndCarriesItsOwnReviewBoundary()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds007");

        Assert.Contains("Bounded relational-clock illustration; independent human review pending", body, StringComparison.Ordinal);
        Assert.Contains("https://github.com/cdcavell/RCDS/issues/204", body, StringComparison.Ordinal);
        Assert.Contains("does not derive a before/after relation or global time", body, StringComparison.Ordinal);
        Assert.DoesNotContain("<script", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task TargetAndRecurrence_AreCalculatedExactly()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds007?reading=1&zero=0&compare=5&clock=1");

        Assert.Contains("Conditioning probability D(tau)", body, StringComparison.Ordinal);
        Assert.Contains("1/2 (O1; nonzero)", body, StringComparison.Ordinal);
        Assert.Contains("E(J<sub>2</sub>x | tau) = 1/2", body, StringComparison.Ordinal);
        Assert.Contains("same projector", body, StringComparison.Ordinal);
        Assert.Contains("opposite vector (same projector)", body, StringComparison.Ordinal);
        Assert.Contains("Request: /Laboratory/Rcds007?reading=1&zero=0&compare=5&clock=1", body, StringComparison.Ordinal);
        Assert.Contains("not proof, physical validation or a derivation of temporal order", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("reading=17&zero=0&compare=5&clock=1", "outside the supported range -16 to 16")]
    [InlineData("reading=1&zero=0&compare=5&clock=3", "Clock particle must be one of: 1, 2")]
    [InlineData("reading=1&zero=0&clock=1", "Comparison reading index is missing")]
    public async Task InvalidInput_IsRejectedBeforeCalculation(string query, string expected)
    {
        string body = await GetBodyAsync("/Laboratory/Rcds007?" + query);

        Assert.Contains("role=\"alert\"", body, StringComparison.Ordinal);
        Assert.Contains(expected, body, StringComparison.Ordinal);
        Assert.DoesNotContain("id=\"result-title\"", body, StringComparison.Ordinal);
    }

    private async Task<string> GetBodyAsync(string path)
    {
        using HttpResponseMessage response = await application.Client.GetAsync(path, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    public sealed class ShippedApplication : IDisposable
    {
        private readonly ApplicationWebApplicationFactory _factory = new(new Dictionary<string, string?>());
        public ShippedApplication() => Client = _factory.CreateHttpsClient();
        public HttpClient Client { get; }
        public void Dispose()
        {
            Client.Dispose();
            _factory.Dispose();
        }
    }
}
