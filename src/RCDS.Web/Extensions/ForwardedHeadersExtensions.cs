using System.Globalization;
using System.Net;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.Extensions.Options;
using RCDS.Web.Diagnostics;
using RCDS.Web.Options;
using NetIPNetwork = System.Net.IPNetwork;

namespace RCDS.Web.Extensions;

/// <summary>
/// Provides service and middleware registration for configurable forwarded headers support.
/// </summary>
public static class ForwardedHeadersExtensions
{
    /// <summary>
    /// Registers forwarded headers configuration from appsettings.json.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">Application configuration.</param>
    /// <returns>The same service collection for chaining.</returns>
    public static IServiceCollection AddApplicationForwardedHeaders(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<ApplicationForwardedHeadersOptions>()
            .Bind(configuration.GetSection(ApplicationForwardedHeadersOptions.SectionName))
            .Validate(settings => !settings.RequireSingleProxy ||
                (settings.SingleProxyHost is { Length: > 0 } host &&
                 string.Equals(configuration["AllowedHosts"], host, StringComparison.OrdinalIgnoreCase) &&
                 configuration.GetValue<bool>($"{ApplicationRateLimitingOptions.SectionName}:Enabled") &&
                 configuration.GetValue<bool>($"{ApplicationRateLimitingOptions.SectionName}:UseGlobalLimiter")),
                "RequireSingleProxy requires one matching AllowedHosts and SingleProxyHost and active global rate limiting.")
            .Validate(settings => settings.SingleProxyHost is null ||
                (Uri.CheckHostName(settings.SingleProxyHost) == UriHostNameType.Dns &&
                 settings.Enabled && settings.RequireExplicitProxyTrust &&
                 settings.ClearKnownNetworksAndProxies && settings.KnownNetworks.Length == 0 &&
                 settings.KnownProxies.Length == 1 && settings.ForwardLimit == 1 &&
                 IsExplicitPeer(settings.KnownProxies[0]) &&
                 settings.RequireHeaderSymmetry &&
                 BuildForwardedHeaders(settings.Headers) ==
                    (ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto) &&
                 !configuration.GetValue<bool>("FORWARDEDHEADERS_ENABLED") &&
                 !configuration.GetValue<bool>("ASPNETCORE_FORWARDEDHEADERS_ENABLED")),
                "SingleProxyHost requires one canonical, unscoped, non-unspecified proxy IP, symmetric For and Proto only, strict trust, " +
                "cleared defaults, no networks, one hop and no automatic forwarding.")
            .Validate(
                options => options.ForwardLimit is null or > 0,
                "RCDS:ForwardedHeaders:ForwardLimit must be null or greater than zero.")
            .Validate(
                options => options.Headers.All(IsValidForwardedHeader),
                "RCDS:ForwardedHeaders:Headers contains an invalid forwarded header value.")
            .Validate(
                options => options.KnownProxies.All(proxy => IPAddress.TryParse(proxy, out _)),
                "RCDS:ForwardedHeaders:KnownProxies must contain valid IP addresses.")
            .Validate(
                options => options.KnownNetworks.All(IsValidKnownNetwork),
                "RCDS:ForwardedHeaders:KnownNetworks must contain valid CIDR ranges such as 10.0.0.0/24.")
            .Validate(
                options =>
                    !options.Headers.Any(IsForwardedHost) ||
                    options.AllowedHosts.Any(host => !string.IsNullOrWhiteSpace(host)),
                "RCDS:ForwardedHeaders:AllowedHosts must contain at least one host when XForwardedHost is enabled.")
            .ValidateOnStart();

        services.Configure<ForwardedHeadersOptions>(options =>
        {
            ApplicationForwardedHeadersOptions settings =
                configuration
                    .GetSection(ApplicationForwardedHeadersOptions.SectionName)
                    .Get<ApplicationForwardedHeadersOptions>()
                ?? new ApplicationForwardedHeadersOptions();

            options.ForwardedHeaders = settings.Enabled
                ? BuildForwardedHeaders(settings.Headers)
                : ForwardedHeaders.None;

            options.ForwardLimit = settings.ForwardLimit;
            options.RequireHeaderSymmetry = settings.RequireHeaderSymmetry;

            if (settings.ClearKnownNetworksAndProxies)
            {
                options.KnownProxies.Clear();
                options.KnownIPNetworks.Clear();
            }

            foreach (string proxy in settings.KnownProxies.Where(value => !string.IsNullOrWhiteSpace(value)))
            {
                options.KnownProxies.Add(IPAddress.Parse(proxy));
            }

            foreach (string network in settings.KnownNetworks.Where(value => !string.IsNullOrWhiteSpace(value)))
            {
                options.KnownIPNetworks.Add(ParseIPNetwork(network));
            }

            if (settings.AllowedHosts.Length > 0)
            {
                options.AllowedHosts.Clear();

                foreach (string host in settings.AllowedHosts.Where(value => !string.IsNullOrWhiteSpace(value)))
                {
                    options.AllowedHosts.Add(host);
                }
            }
        });

        services.AddOptions<HttpsRedirectionOptions>()
            .Configure<IOptions<ApplicationForwardedHeadersOptions>>((redirect, forwarding) =>
            {
                if (forwarding.Value.SingleProxyHost is not null)
                {
                    redirect.HttpsPort = 443;
                }
            });

        services.AddHostedService<ForwardedHeadersTrustDiagnosticsHostedService>();

        return services;
    }

    /// <summary>
    /// Adds forwarded headers middleware only when enabled by configuration.
    /// </summary>
    /// <param name="app">The application builder.</param>
    /// <returns>The same application builder for chaining.</returns>
    public static IApplicationBuilder UseApplicationForwardedHeaders(this IApplicationBuilder app)
    {
        ApplicationForwardedHeadersOptions settings =
            app.ApplicationServices
                .GetRequiredService<IOptions<ApplicationForwardedHeadersOptions>>()
                .Value;

        if (settings.SingleProxyHost is not string host)
        {
            return settings.Enabled ? app.UseForwardedHeaders() : app;
        }

        IPAddress peer = IPAddress.Parse(settings.KnownProxies.Single());
        app.Use(async (context, next) =>
        {
            // Check the transport peer before middleware replaces RemoteIpAddress.
            if (!peer.Equals(context.Connection.RemoteIpAddress))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return;
            }

            IHeaderDictionary headers = context.Request.Headers;
            string scheme = headers["X-Forwarded-Proto"].ToString();
            string client = headers["X-Forwarded-For"].ToString();
            if (!string.Equals(context.Request.Host.Value, host, StringComparison.OrdinalIgnoreCase) ||
                headers.ContainsKey("Forwarded") ||
                headers.Keys.Any(static name =>
                    name.StartsWith("X-Original-", StringComparison.OrdinalIgnoreCase) ||
                    (name.StartsWith("X-Forwarded-", StringComparison.OrdinalIgnoreCase) &&
                     !name.Equals("X-Forwarded-For", StringComparison.OrdinalIgnoreCase) &&
                     !name.Equals("X-Forwarded-Proto", StringComparison.OrdinalIgnoreCase))) ||
                scheme is not ("http" or "https") || !IsSingleClient(client))
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                return;
            }

            await next(context);
        });

        return app.UseForwardedHeaders();
    }

    private static bool IsExplicitPeer(string value)
    {
        // Do not silently reinterpret shorthand or a machine-local interface scope.
        return IPAddress.TryParse(value, out IPAddress? peer) && !value.Contains('%') &&
               value.Equals(peer.ToString(), StringComparison.OrdinalIgnoreCase) && IsSpecified(peer);
    }

    private static bool IsSpecified(IPAddress value)
    {
        IPAddress address = value.IsIPv4MappedToIPv6 ? value.MapToIPv4() : value;
        return !address.Equals(IPAddress.Any) && !address.Equals(IPAddress.IPv6Any);
    }

    private static bool IsSingleClient(string value)
    {
        // TryParse alone accepts IPv4 shorthands and alternate numeric bases.
        // Require one canonical IP literal, optionally with a source port.
        return !value.Contains('%') && IPEndPoint.TryParse(value, out IPEndPoint? client) &&
               IsSpecified(client.Address) &&
               (value.Equals(client.Address.ToString(), StringComparison.OrdinalIgnoreCase) ||
                value.Equals(client.ToString(), StringComparison.OrdinalIgnoreCase));
    }

    private static ForwardedHeaders BuildForwardedHeaders(IEnumerable<string> headers)
    {
        ForwardedHeaders forwardedHeaders = ForwardedHeaders.None;

        foreach (string header in headers)
        {
            if (TryParseForwardedHeader(header, out ForwardedHeaders parsedHeader))
            {
                forwardedHeaders |= parsedHeader;
            }
        }

        return forwardedHeaders;
    }

    private static bool IsValidForwardedHeader(string value)
    {
        return TryParseForwardedHeader(value, out _);
    }

    private static bool TryParseForwardedHeader(string? value, out ForwardedHeaders forwardedHeader)
    {
        forwardedHeader = ForwardedHeaders.None;

        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        string normalizedValue = value
            .Trim()
            .Replace("-", string.Empty, StringComparison.Ordinal)
            .Replace("_", string.Empty, StringComparison.Ordinal);

        return Enum.TryParse(normalizedValue, ignoreCase: true, out forwardedHeader);
    }

    private static bool IsValidKnownNetwork(string value)
    {
        try
        {
            _ = ParseIPNetwork(value);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static NetIPNetwork ParseIPNetwork(string value)
    {
        string[] parts = value.Split('/', StringSplitOptions.TrimEntries);

        if (parts.Length != 2)
        {
            throw new FormatException($"Invalid CIDR notation: {value}");
        }

        var prefix = IPAddress.Parse(parts[0]);
        int prefixLength = int.Parse(parts[1], CultureInfo.InvariantCulture);

        return new NetIPNetwork(prefix, prefixLength);
    }

    private static bool IsForwardedHost(string value)
    {
        return TryParseForwardedHeader(value, out ForwardedHeaders forwardedHeader) &&
               forwardedHeader.HasFlag(ForwardedHeaders.XForwardedHost);
    }
}
