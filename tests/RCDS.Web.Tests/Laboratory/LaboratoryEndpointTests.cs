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
        "Finite-dimensional computational demonstration; independent human review pending";

    [Theory]
    [InlineData("/Laboratory")]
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
