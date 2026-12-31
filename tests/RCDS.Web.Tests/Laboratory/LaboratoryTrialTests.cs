using System.Net;
using RCDS.Web.Tests.Extensions;
using RCDS.Web.Tests.Infrastructure;

namespace RCDS.Web.Tests.Laboratory;

/// <summary>Exercises the optional trial restriction with the MVC test host.</summary>
public sealed class LaboratoryTrialTests
{
    [Fact]
    public async Task Trial_ExposesOnlyBoundedAnonymousReads()
    {
        using ApplicationWebApplicationFactory factory = new(new Dictionary<string, string?>
        {
            ["RCDS:LaboratoryTrial"] = "true",
            ["RCDS:DataAccess:Provider"] = "None",
            ["RCDS:DataAccess:Auditing:Enabled"] = "false"
        });
        using HttpClient client = factory.CreateHttpsClient();
        CancellationToken token = TestContext.Current.CancellationToken;
        foreach (string path in new[] { "/Laboratory/Rcds007", "/css/laboratory.css", "/health/live", "/health/ready" })
        {
            using HttpResponseMessage response = await client.GetAsync(path, token);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.False(response.Headers.Contains("Set-Cookie"));
            Assert.True(response.Headers.Contains("X-Content-Type-Options"));
            if (path.StartsWith("/health", StringComparison.Ordinal))
            {
                Assert.Equal("Healthy", await response.Content.ReadAsStringAsync(token));
            }
        }

        foreach (string path in new[]
        {
            "/", "/Laboratory", "/Laboratory/Rcds005", "/Laboratory/Rcds007/", "/Account/Login", "/Account/Logout",
            "/External/Challenge", "/signin-google", "/admin", "/api/application-information", "/api/v1/application-information",
            "/Home/Error/500", "/health", "/health/audit-integrity", "/css/landing.css", "/secret-marker",
            "/api/deployments", "/api/zipdeploy", "/DebugConsole", "/LogFiles/", "/keys/test.xml", "/trial.pfx"
        })
        {
            using HttpResponseMessage response = await client.GetAsync(path, token);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Empty(await response.Content.ReadAsStringAsync(token));
            Assert.False(response.Headers.Contains("Set-Cookie"));
        }

        using HttpRequestMessage request = new(HttpMethod.Get, "/Laboratory/Rcds007")
        {
            Content = new StringContent("unexpected body")
        };
        using HttpResponseMessage withBody = await client.SendAsync(request, token);
        Assert.Equal(HttpStatusCode.BadRequest, withBody.StatusCode);
        using HttpResponseMessage post = await client.PostAsync("/Laboratory/Rcds007", null, token);
        Assert.Equal(HttpStatusCode.NotFound, post.StatusCode);
        using HttpResponseMessage oversized = await client.GetAsync("/Laboratory/Rcds007?" + new string('x', 256), token);
        Assert.Equal(HttpStatusCode.RequestUriTooLong, oversized.StatusCode);
        using HttpResponseMessage invalid = await client.GetAsync("/Laboratory/Rcds007?reading=17&zero=0&compare=5&clock=1", token);
        Assert.Contains("outside the supported range", await invalid.Content.ReadAsStringAsync(token), StringComparison.Ordinal);
        Assert.True(invalid.Headers.Contains("Content-Security-Policy"));
    }
}
