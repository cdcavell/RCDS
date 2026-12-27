using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Options;
using RCDS.Web.Tests.Infrastructure;

namespace RCDS.Web.Tests;

/// <summary>Exercises the opt-in one-hop boundary through the MVC pipeline.</summary>
public sealed class SingleProxyTests
{
    private const string _peer = "192.0.2.10";
    private const string _path = "/Laboratory/Rcds007?reading=1&zero=0&compare=5&clock=2";

    private static Dictionary<string, string?> Profile() => new()
    {
        ["RCDS:ForwardedHeaders:SingleProxyHost"] = "lab.example",
        ["RCDS:ForwardedHeaders:KnownProxies:0"] = _peer,
        ["RCDS:ForwardedHeaders:ClearKnownNetworksAndProxies"] = "true",
        ["RCDS:ForwardedHeaders:RequireHeaderSymmetry"] = "true"
    };

    private static HttpClient Client(ApplicationWebApplicationFactory factory,
        string peer = _peer, string address = "198.51.100.1", string scheme = "https")
    {
        var client = new HttpClient(factory.Server.CreateHandler(context =>
        {
            context.Connection.RemoteIpAddress = IPAddress.Parse(peer);
            context.Request.Headers["X-Forwarded-For"] = address;
            context.Request.Headers["X-Forwarded-Proto"] = scheme;
        }))
        {
            BaseAddress = new Uri("http://lab.example")
        };
        return client;
    }

    /// <summary>Exercise the shipped Production startup without the testing factory's default proxy.</summary>
    [Fact]
    public void ProductionStillRequiresExplicitTrust()
    {
        using var root = new WebApplicationFactory<Program>();
        using var factory = root.WithWebHostBuilder(builder => builder.UseEnvironment("Production"));
        var failure = Assert.Throws<InvalidOperationException>(() => factory.Server);
        Assert.Contains("no trusted proxy or network", failure.Message, StringComparison.Ordinal);
    }

    /// <summary>Prevent a second forwarding pass before the application's peer check.</summary>
    [Fact]
    public void RejectsAutomaticForwarding()
    {
        var settings = Profile();
        settings["FORWARDEDHEADERS_ENABLED"] = "true";
        using var factory = new ApplicationWebApplicationFactory(settings);
        Assert.Throws<OptionsValidationException>(() => factory.Server);
    }

    /// <summary>Unsafe overrides fail at startup, before the first request.</summary>
    [Theory]
    [InlineData("SingleProxyHost", "*")]
    [InlineData("KnownNetworks:0", "0.0.0.0/0")]
    [InlineData("ForwardLimit", "2")]
    [InlineData("RequireExplicitProxyTrust", "false")]
    [InlineData("RequireHeaderSymmetry", "false")]
    [InlineData("ClearKnownNetworksAndProxies", "false")]
    [InlineData("Headers:2", "XForwardedHost")]
    public void UnsafeProfileFailsStartup(string key, string value)
    {
        var settings = Profile();
        settings["RCDS:ForwardedHeaders:" + key] = value;
        using var factory = new ApplicationWebApplicationFactory(settings);
        Assert.Throws<OptionsValidationException>(() => factory.Server);
    }

    /// <summary>Only the configured transport peer can assert a client identity.</summary>
    [Fact]
    public async Task UnknownPeerCannotAssertHttps()
    {
        using var factory = new ApplicationWebApplicationFactory(Profile());
        using var client = Client(factory, peer: "192.0.2.11");
        using var response = await client.GetAsync(_path, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Null(response.Headers.Location);
    }

    /// <summary>Reject ambiguous input before redirecting or spending a client permit.</summary>
    [Theory]
    [InlineData("", "https")]
    [InlineData("invalid", "https")]
    [InlineData("127.1", "https")]
    [InlineData("198.51.100.1:99999", "https")]
    [InlineData("fe80::1%3", "https")]
    [InlineData("198.51.100.1", "")]
    [InlineData("198.51.100.1", "ftp")]
    [InlineData("198.51.100.1, 192.0.2.1", "https")]
    [InlineData("198.51.100.1", "https,http")]
    [InlineData("198.51.100.1, 192.0.2.1", "https,https")]
    public async Task RejectsMalformedOrMultipleHops(string address, string scheme)
    {
        using var factory = new ApplicationWebApplicationFactory(Profile());
        using var client = Client(factory, address: address, scheme: scheme);
        using var response = await client.GetAsync(_path, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Null(response.Headers.Location);
    }

    /// <summary>A single IPv6 client may have a source port.</summary>
    [Theory]
    [InlineData("2001:db8::1")]
    [InlineData("[2001:db8::1]:12345")]
    public async Task AllowsIpv6Client(string address)
    {
        using var factory = new ApplicationWebApplicationFactory(Profile());
        using var client = Client(factory, address: address);
        using var response = await client.GetAsync(_path, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    /// <summary>Reject foreign authorities even on the HTTP redirect path.</summary>
    [Theory]
    [InlineData("Host", "other.example")]
    [InlineData("Host", "lab.example:8080")]
    [InlineData("X-Forwarded-Host", "other.example")]
    [InlineData("X-Forwarded-Prefix", "/other")]
    public async Task RejectsAuthorityOverrides(string header, string value)
    {
        using var factory = new ApplicationWebApplicationFactory(Profile());
        using var client = Client(factory, scheme: "http");
        client.DefaultRequestHeaders.Add(header, value);
        using var response = await client.GetAsync(_path, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Null(response.Headers.Location);
    }

    /// <summary>Simulate both proxy requests around the external HTTPS redirect.</summary>
    [Fact]
    public async Task RedirectPreservesQueryAndTerminatesAtSecureMvcPage()
    {
        using var factory = new ApplicationWebApplicationFactory(Profile());
        using var http = Client(factory, scheme: "http");
        using var redirect = await http.GetAsync(_path, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.TemporaryRedirect, redirect.StatusCode);
        Assert.Equal(new Uri("https://lab.example" + _path), redirect.Headers.Location);

        using var https = Client(factory);
        using var page = await https.GetAsync(redirect.Headers.Location!.PathAndQuery, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.True(page.Headers.Contains("Strict-Transport-Security"));
        string markup = await page.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Contains("href=\"/Laboratory/Rcds007\"", markup, StringComparison.Ordinal);
        Assert.Contains("Request: " + _path, WebUtility.HtmlDecode(markup), StringComparison.Ordinal);
    }

    /// <summary>Check the actual sign-in cookie over the forwarded HTTPS connection.</summary>
    [Fact]
    public async Task ForwardedHttpsIssuesSecureCookie()
    {
        using var factory = new ApplicationWebApplicationFactory(Profile());
        using var client = Client(factory);
        var token = TestContext.Current.CancellationToken;
        using var response = await client.GetAsync("/test/authentication/antiforgery-token", token);
        response.EnsureSuccessStatusCode();
        client.DefaultRequestHeaders.Add("Cookie", response.Headers.GetValues("Set-Cookie").First().Split(';')[0]);
        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = await response.Content.ReadAsStringAsync(token)
        });
        using var login = await client.PostAsync("/test/authentication/cookie-sign-in", form, token);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        string cookie = Assert.Single(login.Headers.GetValues("Set-Cookie"),
            value => value.StartsWith("__Host-RCDS.Web.Authentication=", StringComparison.Ordinal));
        Assert.Contains("; secure", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("; httponly", cookie, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Changing a source port cannot renew a permit. A second IP gets its own bucket.</summary>
    [Fact]
    public async Task RateLimitUsesForwardedClientAddress()
    {
        var settings = Profile();
        settings["RCDS:RateLimiting:GlobalFixedWindow:PermitLimit"] = "1";
        using var factory = new ApplicationWebApplicationFactory(settings);
        using var first = Client(factory);
        using var again = Client(factory, address: "198.51.100.1:12345");
        using var other = Client(factory, address: "198.51.100.2");
        var token = TestContext.Current.CancellationToken;
        using var allowed = await first.GetAsync(_path, token);
        using var rejected = await again.GetAsync(_path, token);
        using var independent = await other.GetAsync(_path, token);
        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, rejected.StatusCode);
        Assert.NotNull(rejected.Headers.RetryAfter);
        Assert.Equal(HttpStatusCode.OK, independent.StatusCode);
    }
}
