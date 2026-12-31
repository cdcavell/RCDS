using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using RCDS.Infrastructure.Data;
using RCDS.Web.Tests.Extensions;

namespace RCDS.Web.Tests.Laboratory;

public sealed class AnonymousWorkerTests
{
    // Supply host settings before Program registers storage and key services.
    private sealed class AnonymousWorker : WebApplicationFactory<Program>
    {
        protected override IHost CreateHost(IHostBuilder builder)
        {
            builder.ConfigureHostConfiguration(config => config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["RCDS:LaboratoryTrial"] = "true",
                ["RCDS:DataAccess:Provider"] = "None",
                ["RCDS:DataAccess:Auditing:Enabled"] = "false",
                ["RCDS:Authentication:Enabled"] = "false",
                ["RCDS:Authorization:RequireAuthenticatedUserByDefault"] = "false",
                ["RCDS:DataProtection:EphemeralTrial"] = "true",
                ["RCDS:DataProtection:KeyRingPath"] = "",
                ["RCDS:ForwardedHeaders:KnownProxies:0"] = "::1"
            }));
            return base.CreateHost(builder);
        }
    }

    [Fact]
    public async Task FreshWorkersRejectPreviousPayloadAndRecoverWithoutCookiesOrDatabase()
    {
        string? previous = null;
        string? ticket = null;
        var token = TestContext.Current.CancellationToken;
        for (int start = 0; start < 2; start++)
        {
            using var worker = new AnonymousWorker();
            using var client = worker.CreateHttpsClient();
            using var scope = worker.Services.CreateScope();
            Assert.Null(scope.ServiceProvider.GetService<ApplicationDbContext>());
            var provider = worker.Services.GetRequiredService<IDataProtectionProvider>();
            Assert.IsType<EphemeralDataProtectionProvider>(provider);
            var management = worker.Services.GetRequiredService<IOptions<KeyManagementOptions>>().Value;
            Assert.NotNull(management.XmlRepository);
            Assert.DoesNotContain(management.XmlRepository.GetAllElements(), item => item.Name == "previous-worker");
            management.XmlRepository.StoreElement(new System.Xml.Linq.XElement("previous-worker"), "probe");
            Assert.Contains(management.XmlRepository.GetAllElements(), item => item.Name == "previous-worker");
            var protector = provider.CreateProtector("trial-restart");
            var cookie = worker.Services.GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>()
                .Get(CookieAuthenticationDefaults.AuthenticationScheme);
            if (previous is not null)
            {
                Assert.Throws<CryptographicException>(() => protector.Unprotect(previous));
                Assert.Null(cookie.TicketDataFormat.Unprotect(ticket));
                client.DefaultRequestHeaders.Add("Cookie",
                    $"{cookie.Cookie.Name}={ticket}; .AspNetCore.Mvc.CookieTempDataProvider={previous}");
            }

            var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, "private-marker")], "test");
            ticket = cookie.TicketDataFormat.Protect(new AuthenticationTicket(
                new ClaimsPrincipal(identity), CookieAuthenticationDefaults.AuthenticationScheme));
            Assert.NotNull(cookie.TicketDataFormat.Unprotect(ticket));
            previous = protector.Protect("private-marker");
            Assert.Equal("private-marker", protector.Unprotect(previous));
            foreach (string path in new[] { "/Account/Login", "/health/ready", "/health/live", "/css/laboratory.css",
                         "/Laboratory/Rcds007?reading=17&zero=0&compare=5&clock=1", "/Laboratory/Rcds007" })
            {
                using var response = await client.GetAsync(path, token);
                Assert.Equal(path == "/Account/Login" ? HttpStatusCode.NotFound : HttpStatusCode.OK, response.StatusCode);
                Assert.False(response.Headers.Contains("Set-Cookie"));
                string body = await response.Content.ReadAsStringAsync(token);
                Assert.DoesNotContain("private-marker", body, StringComparison.Ordinal);
                Assert.DoesNotContain(ticket, body, StringComparison.Ordinal);
                Assert.DoesNotContain("__RequestVerificationToken", body, StringComparison.Ordinal);
                if (path.Contains('?'))
                {
                    Assert.Contains("outside the supported range", body, StringComparison.Ordinal);
                }
            }

            using var post = await client.PostAsync("/Laboratory/Rcds007", null, token);
            Assert.Equal(HttpStatusCode.NotFound, post.StatusCode);
            Assert.False(post.Headers.Contains("Set-Cookie"));
        }
    }
}
