using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RCDS.Web.Tests.Infrastructure;

namespace RCDS.Web.Tests;

/// <summary>Exercises the opt-in one-hop boundary through the MVC pipeline.</summary>
public sealed class SingleProxyTests
{
    private const string _peer = "192.0.2.10";
    private const string _path = "/Laboratory/Rcds007?reading=1&zero=0&compare=5&clock=2";

    private static HttpClient LoopbackClient(IServiceProvider services)
    {
        var addresses = services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>();
        var address = new Uri(Assert.Single(addresses!.Addresses));
        Assert.Equal(IPAddress.Loopback.ToString(), address.Host);
        return new HttpClient(new HttpClientHandler { AllowAutoRedirect = false, UseProxy = false, UseCookies = false })
        {
            BaseAddress = address
        };
    }

    /// <summary>Use real loopback sockets and keep the two HTTP hops independent of machine proxy settings.</summary>
    [Fact]
    public async Task LoopbackProxy_ReplacesCallerHeaders_ButCannotProtectAnExposedWorker()
    {
        var token = TestContext.Current.CancellationToken;
        var settings = Profile();
        settings["RCDS:ForwardedHeaders:KnownProxies:0"] = IPAddress.Loopback.ToString();
        settings["RCDS:RateLimiting:GlobalFixedWindow:PermitLimit"] = "1";
        await using var worker = new ApplicationWebApplicationFactory(settings);
        worker.UseKestrel(options => options.Listen(IPAddress.Loopback, 0));
        worker.StartServer();
        using var upstream = LoopbackClient(worker.Services);
        upstream.DefaultRequestHeaders.Host = "lab.example";

        var builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 0));
        await using WebApplication edge = builder.Build();
        // Fixed test routes simulate the external scheme. Never copy caller headers or choose a target from input.
        edge.MapGet("/plain", context => ForwardAsync(context, "http"));
        edge.MapGet("/secure", context => ForwardAsync(context, "https"));
        async Task ForwardAsync(HttpContext context, string scheme)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, _path);
            request.Headers.Add("X-Forwarded-For", "198.51.100.1");
            request.Headers.Add("X-Forwarded-Proto", scheme);
            using var response = await upstream.SendAsync(request, context.RequestAborted);
            context.Response.StatusCode = (int)response.StatusCode;
            if (response.Headers.Location is Uri location)
            {
                context.Response.Headers.Location = location.AbsoluteUri;
            }
        }

        await edge.StartAsync(token);
        using var browser = LoopbackClient(edge.Services);
        browser.DefaultRequestHeaders.Add("X-Forwarded-Proto", "https");
        browser.DefaultRequestHeaders.Add("X-Forwarded-Host", "other.example");
        browser.DefaultRequestHeaders.Add("Forwarded", "for=198.51.100.3;proto=http");
        browser.DefaultRequestHeaders.Add("X-Original-Proto", "http");
        browser.DefaultRequestHeaders.Add("X-Forwarded-For", "198.51.100.2");
        using var redirect = await browser.GetAsync("/plain", token);
        Assert.Equal(HttpStatusCode.TemporaryRedirect, redirect.StatusCode);
        Assert.Equal(new Uri("https://lab.example" + _path), redirect.Headers.Location);
        using var secure = await browser.GetAsync("/secure", token);
        Assert.Equal(HttpStatusCode.OK, secure.StatusCode);
        Assert.Null(secure.Headers.Location);
        browser.DefaultRequestHeaders.Remove("X-Forwarded-For");
        browser.DefaultRequestHeaders.Add("X-Forwarded-For", "198.51.100.3");
        using var limited = await browser.GetAsync("/secure", token);
        Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);

        // Confirm which client actually consumed the permit, independent of both spoofed values.
        using var original = new HttpRequestMessage(HttpMethod.Get, _path);
        original.Headers.Add("X-Forwarded-For", "198.51.100.1");
        original.Headers.Add("X-Forwarded-Proto", "https");
        using var sameClient = await upstream.SendAsync(original, token);
        Assert.Equal(HttpStatusCode.TooManyRequests, sameClient.StatusCode);

        // Negative control: another caller sharing the exact trusted socket identity can claim a fresh client.
        using var bypass = new HttpRequestMessage(HttpMethod.Get, _path);
        bypass.Headers.Add("X-Forwarded-For", "198.51.100.2");
        bypass.Headers.Add("X-Forwarded-Proto", "https");
        using var accepted = await upstream.SendAsync(bypass, token);
        Assert.Equal(HttpStatusCode.OK, accepted.StatusCode);
    }

    /// <summary>Terminate real TLS locally and replay the same checks with a fresh restricted worker.</summary>
    [Fact]
    public async Task RestrictedEdge_VerifiesTlsRedirectAndClientSeparationAcrossWorkerStarts()
    {
        var token = TestContext.Current.CancellationToken;
        using var key = RSA.Create(2048);
        var request = new CertificateRequest("CN=lab.example", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        var names = new SubjectAlternativeNameBuilder();
        names.AddDnsName("lab.example");
        request.CertificateExtensions.Add(names.Build());
        var now = DateTimeOffset.UtcNow;
        using var generated = request.CreateSelfSigned(now.AddMinutes(-5), now.AddHours(1));
        // Schannel needs a certificate with a usable key container. No machine trust is installed.
        using var certificate = X509CertificateLoader.LoadPkcs12(generated.Export(X509ContentType.Pfx), null);
        var trust = new X509ChainPolicy
        {
            TrustMode = X509ChainTrustMode.CustomRootTrust,
            CustomTrustStore = { certificate },
            DisableCertificateDownloads = true,
            RevocationMode = X509RevocationMode.NoCheck
        };

        for (int start = 0; start < 2; start++)
        {
            var settings = Profile();
            settings["RCDS:ForwardedHeaders:KnownProxies:0"] = IPAddress.Loopback.ToString();
            settings["RCDS:LaboratoryTrial"] = "true";
            settings["RCDS:DataAccess:Provider"] = "None";
            settings["RCDS:DataAccess:Auditing:Enabled"] = "false";
            settings["RCDS:RateLimiting:GlobalFixedWindow:PermitLimit"] = "1";
            await using var worker = new ApplicationWebApplicationFactory(settings);
            worker.UseKestrel(options => options.Listen(IPAddress.Loopback, 0));
            worker.StartServer();
            using var upstream = LoopbackClient(worker.Services);
            upstream.DefaultRequestHeaders.Host = "lab.example";

            var builder = WebApplication.CreateSlimBuilder();
            builder.WebHost.ConfigureKestrel(options =>
            {
                options.Listen(IPAddress.Loopback, 0);
                options.Listen(IPAddress.Loopback, 0, listener => listener.UseHttps(certificate));
            });
            await using var edge = builder.Build();
            // Synthetic clients are assigned by the fixture, never by an inbound header.
            string client = "198.51.100.1";
            edge.MapGet("/Laboratory/Rcds007", async context =>
            {
                using var message = new HttpRequestMessage(HttpMethod.Get, _path);
                message.Headers.Add("X-Forwarded-For", client);
                message.Headers.Add("X-Forwarded-Proto", context.Request.Scheme);
                using var result = await upstream.SendAsync(message, context.RequestAborted);
                context.Response.StatusCode = (int)result.StatusCode;
                if (result.Headers.Location is Uri location)
                {
                    context.Response.Headers.Location = location.AbsoluteUri;
                }
            });
            await edge.StartAsync(token);
            var ports = edge.Urls.Select(url => new Uri(url)).ToDictionary(uri => uri.Scheme, uri => uri.Port);
            using var handler = new SocketsHttpHandler
            {
                UseProxy = false,
                AllowAutoRedirect = false,
                UseCookies = false,
                SslOptions = { CertificateChainPolicy = trust },
                // Preserve the URI authority and TLS name while forcing both connections to loopback.
                ConnectCallback = async (connection, cancellation) =>
                {
                    var uri = connection.InitialRequestMessage.RequestUri!;
                    Assert.Equal("lab.example", uri.Host);
                    var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    try
                    {
                        await socket.ConnectAsync(IPAddress.Loopback, ports[uri.Scheme], cancellation);
                        return new NetworkStream(socket, ownsSocket: true);
                    }
                    catch
                    {
                        socket.Dispose();
                        throw;
                    }
                }
            };
            using var browser = new HttpClient(handler);
            browser.DefaultRequestHeaders.Add("X-Forwarded-Proto", "https");
            browser.DefaultRequestHeaders.Add("X-Forwarded-For", "198.51.100.2");
            using var redirect = await browser.GetAsync(new Uri("http://lab.example" + _path), token);
            Assert.Equal(HttpStatusCode.TemporaryRedirect, redirect.StatusCode);
            var target = Assert.IsType<Uri>(redirect.Headers.Location);
            Assert.Equal(new Uri("https://lab.example" + _path), target);
            using var secure = await browser.GetAsync(target, token);
            Assert.Equal(HttpStatusCode.OK, secure.StatusCode);
            Assert.Null(secure.Headers.Location);
            browser.DefaultRequestHeaders.Remove("X-Forwarded-For");
            using var limited = await browser.GetAsync(target, token);
            Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
            client = "198.51.100.2";
            using var other = await browser.GetAsync(target, token);
            Assert.Equal(HttpStatusCode.OK, other.StatusCode);
        }
    }


    /// <summary>Omitted fields and repeated identical fields must fail before any redirect.</summary>
    [Theory]
    [InlineData("X-Forwarded-For", false)]
    [InlineData("X-Forwarded-Proto", false)]
    [InlineData("X-Forwarded-For", true)]
    [InlineData("X-Forwarded-Proto", true)]
    public async Task RequiresExactlyOneOfEachField(string name, bool repeat)
    {
        using var factory = new ApplicationWebApplicationFactory(Profile());
        using var client = new HttpClient(factory.Server.CreateHandler(context =>
        {
            context.Connection.RemoteIpAddress = IPAddress.Parse(_peer);
            var headers = context.Request.Headers;
            headers["X-Forwarded-For"] = "198.51.100.1";
            headers["X-Forwarded-Proto"] = "http";
            if (repeat)
            {
                headers.Append(name, headers[name]);
            }
            else
            {
                headers.Remove(name);
            }
        }));
        using var response = await client.GetAsync(new Uri("http://lab.example" + _path), TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Null(response.Headers.Location);
    }

    // Negative controls for #597. Keep the host and limiter, but drop all edge attribution.
    private static Dictionary<string, string?> WithoutForwarding() => new()
    {
        ["AllowedHosts"] = "lab.example",
        ["HTTPS_PORT"] = "443",
        ["RCDS:ForwardedHeaders:Enabled"] = "false",
        ["RCDS:RateLimiting:Enabled"] = "true",
        ["RCDS:RateLimiting:UseGlobalLimiter"] = "true",
        ["RCDS:RateLimiting:GlobalFixedWindow:PermitLimit"] = "1"
    };

    /// <summary>Replay one browser upgrade through a TLS terminator that always connects over HTTP.</summary>
    [Fact]
    public async Task IgnoringForwarding_RedirectsAnAlreadySecureBrowserBackToItself()
    {
        using var factory = new ApplicationWebApplicationFactory(WithoutForwarding());
        using var plain = Client(factory, scheme: "http");
        using var secure = Client(factory, scheme: "https");
        var token = TestContext.Current.CancellationToken;
        using var first = await plain.GetAsync(_path, token);
        Assert.Equal(HttpStatusCode.TemporaryRedirect, first.StatusCode);
        Assert.Equal(new Uri("https://lab.example" + _path), first.Headers.Location);

        using var second = await secure.GetAsync(first.Headers.Location!.PathAndQuery, token);
        Assert.Equal(HttpStatusCode.TemporaryRedirect, second.StatusCode);
        Assert.Equal(first.Headers.Location, second.Headers.Location);
    }

    /// <summary>Even with TLS to the worker, distinct clients would share the proxy's permit.</summary>
    [Fact]
    public async Task IgnoringForwarding_BackendTlsStillCombinesClientsAtOnePeer()
    {
        using var factory = new ApplicationWebApplicationFactory(WithoutForwarding());
        using var first = Client(factory);
        using var second = Client(factory, address: "198.51.100.2");
        using var otherPeer = Client(factory, peer: "192.0.2.11");
        var uri = new Uri("https://lab.example" + _path);
        var token = TestContext.Current.CancellationToken;
        using var allowed = await first.GetAsync(uri, token);
        using var shared = await second.GetAsync(uri, token);
        using var independent = await otherPeer.GetAsync(uri, token);
        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, shared.StatusCode);
        Assert.Equal(HttpStatusCode.OK, independent.StatusCode);
    }

    private static Dictionary<string, string?> Profile() => new()
    {
        ["RCDS:ForwardedHeaders:RequireSingleProxy"] = "true",
        ["AllowedHosts"] = "lab.example",
        ["RCDS:RateLimiting:Enabled"] = "true",
        ["RCDS:RateLimiting:UseGlobalLimiter"] = "true",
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

    /// <summary>Keep the configured address family when matching the transport peer.</summary>
    [Theory]
    [InlineData("192.0.2.10")]
    [InlineData("2001:db8::10")]
    [InlineData("::ffff:192.0.2.10")]
    public async Task ExplicitTransportPeerAcceptsMatchingSocket(string peer)
    {
        var settings = Profile();
        settings["RCDS:ForwardedHeaders:KnownProxies:0"] = peer;
        using var factory = new ApplicationWebApplicationFactory(settings);
        using var client = Client(factory, peer);
        using var response = await client.GetAsync("/health/live", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    /// <summary>Incomplete restricted settings must never fall back to ordinary forwarding.</summary>
    [Theory]
    [InlineData("RCDS:ForwardedHeaders:SingleProxyHost", null)]
    [InlineData("AllowedHosts", null)]
    [InlineData("AllowedHosts", "*")]
    [InlineData("AllowedHosts", "other.example")]
    [InlineData("AllowedHosts", "lab.example;other.example")]
    [InlineData("RCDS:RateLimiting:Enabled", "false")]
    [InlineData("RCDS:RateLimiting:UseGlobalLimiter", "false")]
    public void RestrictedSettingsFailClosed(string key, string? value)
    {
        var settings = Profile();
        settings[key] = value;
        using var factory = new ApplicationWebApplicationFactory(settings);
        var failure = Assert.Throws<OptionsValidationException>(() => factory.Server);
        Assert.Contains("RequireSingleProxy", failure.Message, StringComparison.Ordinal);
    }

    /// <summary>Unsafe overrides fail at startup, before the first request.</summary>
    [Theory]
    [InlineData("SingleProxyHost", "*")]
    [InlineData("KnownProxies:0", "127.1")]
    [InlineData("KnownProxies:0", "0xc000020a")]
    [InlineData("KnownProxies:0", "0.0.0.0")]
    [InlineData("KnownProxies:0", "::")]
    [InlineData("KnownProxies:0", "::ffff:0.0.0.0")]
    [InlineData("KnownProxies:0", "fe80::1%3")]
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

    /// <summary>Reject competing metadata before redirect or rate limiting on the restricted trial route.</summary>
    [Theory]
    [InlineData("Forwarded", "for=198.51.100.3;proto=https")]
    [InlineData("x-Forwarded-Port", "443")]
    [InlineData("X-Forwarded-Ssl", "on")]
    [InlineData("X-Original-For", "198.51.100.3")]
    [InlineData("x-original-proto", "https")]
    [InlineData("X-Original-Host", "other.example")]
    [InlineData("X-Original-Prefix", "/other")]
    public async Task TrialRejectsCompetingHeadersBeforeChargingClient(string header, string value)
    {
        var settings = Profile();
        settings["RCDS:LaboratoryTrial"] = "true";
        settings["RCDS:DataAccess:Provider"] = "None";
        settings["RCDS:DataAccess:Auditing:Enabled"] = "false";
        settings["RCDS:RateLimiting:GlobalFixedWindow:PermitLimit"] = "1";
        using var factory = new ApplicationWebApplicationFactory(settings);
        using var client = Client(factory);
        var token = TestContext.Current.CancellationToken;
        using var request = new HttpRequestMessage(HttpMethod.Get, _path);
        request.Headers.Add(header, value);
        using var denied = await client.SendAsync(request, token);
        Assert.Equal(HttpStatusCode.BadRequest, denied.StatusCode);
        Assert.Null(denied.Headers.Location);
        Assert.Empty(await denied.Content.ReadAsStringAsync(token));
        using var accepted = await client.GetAsync(_path, token);
        Assert.Equal(HttpStatusCode.OK, accepted.StatusCode);
        Assert.False(accepted.Headers.Contains("Set-Cookie"));
        using var limited = await client.GetAsync(_path, token);
        Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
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

    /// <summary>A replacement worker cannot learn a new peer from its first request.</summary>
    [Theory]
    [InlineData("192.0.2.11")]
    [InlineData("::ffff:192.0.2.10")]
    public async Task TrialRestart_RejectsPeerDriftBeforeChargingClient(string changedPeer)
    {
        Dictionary<string, string?> settings = Profile();
        settings["RCDS:LaboratoryTrial"] = "true";
        settings["RCDS:DataAccess:Provider"] = "None";
        settings["RCDS:DataAccess:Auditing:Enabled"] = "false";
        settings["RCDS:RateLimiting:GlobalFixedWindow:PermitLimit"] = "1";
        CancellationToken token = TestContext.Current.CancellationToken;

        using (ApplicationWebApplicationFactory original = new(settings))
        using (HttpClient first = Client(original))
        using (HttpResponseMessage baseline = await first.GetAsync(_path, token))
        {
            Assert.Equal(HttpStatusCode.OK, baseline.StatusCode);
        }

        using ApplicationWebApplicationFactory replacement = new(settings);
        using HttpClient changed = Client(replacement, peer: changedPeer);
        using HttpClient trusted = Client(replacement);
        using HttpResponseMessage denied = await changed.GetAsync(_path, token);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Null(denied.Headers.Location);
        Assert.False(denied.Headers.Contains("Set-Cookie"));
        Assert.Empty(await denied.Content.ReadAsStringAsync(token));
        using HttpResponseMessage allowed = await trusted.GetAsync(_path, token);
        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
        using HttpResponseMessage limited = await trusted.GetAsync(_path, token);
        Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
    }

    /// <summary>Reject ambiguous input before redirecting or spending a client permit.</summary>
    [Theory]
    [InlineData("", "https")]
    [InlineData("invalid", "https")]
    [InlineData("0.0.0.0", "https")]
    [InlineData("::", "https")]
    [InlineData("[::ffff:0.0.0.0]:1234", "https")]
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
