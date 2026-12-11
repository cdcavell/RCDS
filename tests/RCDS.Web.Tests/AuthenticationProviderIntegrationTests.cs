using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RCDS.Web.Authentication.Extensions;

namespace RCDS.Web.Tests;

/// <summary>
/// Provides integration tests for authentication provider registration through the application authentication module.
/// </summary>
public sealed class AuthenticationProviderIntegrationTests
{
    /// <summary>
    /// Verifies that disabled external providers do not register provider authentication schemes.
    /// </summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Fact]
    public async Task DisabledExternalProviders_DoNotRegisterProviderSchemes()
    {
        using ServiceProvider services = CreateServiceProvider(CreateDisabledExternalProvidersConfiguration());

        IAuthenticationSchemeProvider schemeProvider = services
            .GetRequiredService<IAuthenticationSchemeProvider>();

        string[] providerSchemes =
        [
            "OpenIdConnect",
            "Saml2",
            "Microsoft",
            "Google",
            "GitHub"
        ];

        foreach (string providerScheme in providerSchemes)
        {
            AuthenticationScheme? scheme = await schemeProvider.GetSchemeAsync(providerScheme);

            Assert.Null(scheme);
        }
    }

    /// <summary>
    /// Verifies that the OpenID Connect provider registers the configured scheme when enabled.
    /// </summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Fact]
    public async Task EnabledOpenIdConnectProvider_RegistersConfiguredScheme()
    {
        Dictionary<string, string?> configurationValues = CreateBaseAuthenticationConfiguration();

        configurationValues["RCDS:Authentication:Providers:OpenIdConnect:Enabled"] = "true";
        configurationValues["RCDS:Authentication:Providers:OpenIdConnect:Scheme"] = "OpenIdConnect";
        configurationValues["RCDS:Authentication:Providers:OpenIdConnect:DisplayName"] = "OpenID Connect";
        configurationValues["RCDS:Authentication:Providers:OpenIdConnect:Authority"] = "https://login.example.test";
        configurationValues["RCDS:Authentication:Providers:OpenIdConnect:ClientId"] = "test-oidc-client-id";
        configurationValues["RCDS:Authentication:Providers:OpenIdConnect:ClientSecret"] = "test-oidc-client-secret";
        configurationValues["RCDS:Authentication:Providers:OpenIdConnect:CallbackPath"] = "/signin-oidc";
        configurationValues["RCDS:Authentication:Providers:OpenIdConnect:ResponseType"] = "code";
        configurationValues["RCDS:Authentication:Providers:OpenIdConnect:Scopes:0"] = "openid";
        configurationValues["RCDS:Authentication:Providers:OpenIdConnect:Scopes:1"] = "profile";
        configurationValues["RCDS:Authentication:Providers:OpenIdConnect:Scopes:2"] = "email";

        using ServiceProvider services = CreateServiceProvider(configurationValues);

        IAuthenticationSchemeProvider schemeProvider = services
            .GetRequiredService<IAuthenticationSchemeProvider>();

        AuthenticationScheme? scheme = await schemeProvider.GetSchemeAsync("OpenIdConnect");

        Assert.NotNull(scheme);
        Assert.Equal("OpenIdConnect", scheme.Name);
        Assert.Equal("OpenID Connect", scheme.DisplayName);
    }

    /// <summary>
    /// Verifies that the SAML2 provider registers the configured scheme when enabled.
    /// </summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Fact]
    public async Task EnabledSaml2Provider_RegistersConfiguredScheme()
    {
        Dictionary<string, string?> configurationValues = CreateBaseAuthenticationConfiguration();

        configurationValues["RCDS:Authentication:Providers:Saml2:Enabled"] = "true";
        configurationValues["RCDS:Authentication:Providers:Saml2:Scheme"] = "Saml2";
        configurationValues["RCDS:Authentication:Providers:Saml2:DisplayName"] = "SAML2";
        configurationValues["RCDS:Authentication:Providers:Saml2:EntityId"] = "https://RCDS.example.test/saml2";
        configurationValues["RCDS:Authentication:Providers:Saml2:MetadataUrl"] = "https://idp.example.test/metadata";
        configurationValues["RCDS:Authentication:Providers:Saml2:ModulePath"] = "/Saml2/Acs";
        configurationValues["RCDS:Authentication:Providers:Saml2:LoadMetadata"] = "false";

        using ServiceProvider services = CreateServiceProvider(configurationValues);

        IAuthenticationSchemeProvider schemeProvider = services
            .GetRequiredService<IAuthenticationSchemeProvider>();

        AuthenticationScheme? scheme = await schemeProvider.GetSchemeAsync("Saml2");

        Assert.NotNull(scheme);
        Assert.Equal("Saml2", scheme.Name);
        Assert.Equal("SAML2", scheme.DisplayName);
    }

    /// <summary>
    /// Verifies that the Microsoft provider registers the configured scheme when enabled.
    /// </summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Fact]
    public async Task EnabledMicrosoftProvider_RegistersConfiguredScheme()
    {
        Dictionary<string, string?> configurationValues = CreateBaseAuthenticationConfiguration();

        configurationValues["RCDS:Authentication:Providers:Microsoft:Enabled"] = "true";
        configurationValues["RCDS:Authentication:Providers:Microsoft:Scheme"] = "Microsoft";
        configurationValues["RCDS:Authentication:Providers:Microsoft:DisplayName"] = "Microsoft";
        configurationValues["RCDS:Authentication:Providers:Microsoft:ClientId"] = "test-microsoft-client-id";
        configurationValues["RCDS:Authentication:Providers:Microsoft:ClientSecret"] = "test-microsoft-client-secret";
        configurationValues["RCDS:Authentication:Providers:Microsoft:CallbackPath"] = "/signin-microsoft";

        using ServiceProvider services = CreateServiceProvider(configurationValues);

        IAuthenticationSchemeProvider schemeProvider = services
            .GetRequiredService<IAuthenticationSchemeProvider>();

        AuthenticationScheme? scheme = await schemeProvider.GetSchemeAsync("Microsoft");

        Assert.NotNull(scheme);
        Assert.Equal("Microsoft", scheme.Name);
        Assert.Equal("Microsoft", scheme.DisplayName);
    }

    /// <summary>
    /// Verifies that the Google provider registers the configured scheme when enabled.
    /// </summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Fact]
    public async Task EnabledGoogleProvider_RegistersConfiguredScheme()
    {
        Dictionary<string, string?> configurationValues = CreateBaseAuthenticationConfiguration();

        configurationValues["RCDS:Authentication:Providers:Google:Enabled"] = "true";
        configurationValues["RCDS:Authentication:Providers:Google:Scheme"] = "Google";
        configurationValues["RCDS:Authentication:Providers:Google:DisplayName"] = "Google";
        configurationValues["RCDS:Authentication:Providers:Google:ClientId"] = "test-google-client-id";
        configurationValues["RCDS:Authentication:Providers:Google:ClientSecret"] = "test-google-client-secret";
        configurationValues["RCDS:Authentication:Providers:Google:CallbackPath"] = "/signin-google";
        configurationValues["RCDS:Authentication:Providers:Google:Scopes:0"] = "profile";
        configurationValues["RCDS:Authentication:Providers:Google:Scopes:1"] = "email";

        using ServiceProvider services = CreateServiceProvider(configurationValues);

        IAuthenticationSchemeProvider schemeProvider = services
            .GetRequiredService<IAuthenticationSchemeProvider>();

        AuthenticationScheme? scheme = await schemeProvider.GetSchemeAsync("Google");

        Assert.NotNull(scheme);
        Assert.Equal("Google", scheme.Name);
        Assert.Equal("Google", scheme.DisplayName);
    }

    /// <summary>
    /// Verifies that the GitHub provider registers the configured scheme when enabled.
    /// </summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Fact]
    public async Task EnabledGitHubProvider_RegistersConfiguredScheme()
    {
        Dictionary<string, string?> configurationValues = CreateBaseAuthenticationConfiguration();

        configurationValues["RCDS:Authentication:Providers:GitHub:Enabled"] = "true";
        configurationValues["RCDS:Authentication:Providers:GitHub:Scheme"] = "GitHub";
        configurationValues["RCDS:Authentication:Providers:GitHub:DisplayName"] = "GitHub";
        configurationValues["RCDS:Authentication:Providers:GitHub:ClientId"] = "test-github-client-id";
        configurationValues["RCDS:Authentication:Providers:GitHub:ClientSecret"] = "test-github-client-secret";
        configurationValues["RCDS:Authentication:Providers:GitHub:CallbackPath"] = "/signin-github";
        configurationValues["RCDS:Authentication:Providers:GitHub:Scopes:0"] = "user:email";

        using ServiceProvider services = CreateServiceProvider(configurationValues);

        IAuthenticationSchemeProvider schemeProvider = services
            .GetRequiredService<IAuthenticationSchemeProvider>();

        AuthenticationScheme? scheme = await schemeProvider.GetSchemeAsync("GitHub");

        Assert.NotNull(scheme);
        Assert.Equal("GitHub", scheme.Name);
        Assert.Equal("GitHub", scheme.DisplayName);
    }

    private static Dictionary<string, string?> CreateDisabledExternalProvidersConfiguration()
    {
        Dictionary<string, string?> configurationValues = CreateBaseAuthenticationConfiguration();

        configurationValues["RCDS:Authentication:Providers:OpenIdConnect:Enabled"] = "false";
        configurationValues["RCDS:Authentication:Providers:OpenIdConnect:Scheme"] = "OpenIdConnect";

        configurationValues["RCDS:Authentication:Providers:Saml2:Enabled"] = "false";
        configurationValues["RCDS:Authentication:Providers:Saml2:Scheme"] = "Saml2";

        configurationValues["RCDS:Authentication:Providers:Microsoft:Enabled"] = "false";
        configurationValues["RCDS:Authentication:Providers:Microsoft:Scheme"] = "Microsoft";

        configurationValues["RCDS:Authentication:Providers:Google:Enabled"] = "false";
        configurationValues["RCDS:Authentication:Providers:Google:Scheme"] = "Google";

        configurationValues["RCDS:Authentication:Providers:GitHub:Enabled"] = "false";
        configurationValues["RCDS:Authentication:Providers:GitHub:Scheme"] = "GitHub";

        return configurationValues;
    }

    private static Dictionary<string, string?> CreateBaseAuthenticationConfiguration()
    {
        return new Dictionary<string, string?>
        {
            ["RCDS:Authentication:Enabled"] = "true",
            ["RCDS:Authentication:DefaultScheme"] = "Cookies",
            ["RCDS:Authentication:DefaultChallengeScheme"] = "Cookies",
            ["RCDS:Authentication:DefaultSignInScheme"] = "Cookies",
            ["RCDS:Authentication:Cookie:Enabled"] = "true",
            ["RCDS:Authentication:Cookie:Scheme"] = "Cookies",
            ["RCDS:Authentication:Cookie:LoginPath"] = "/Account/Login",
            ["RCDS:Authentication:Cookie:LogoutPath"] = "/Account/Logout",
            ["RCDS:Authentication:Cookie:AccessDeniedPath"] = "/Account/AccessDenied",
            ["RCDS:Authentication:Cookie:ExpireMinutes"] = "60",
            ["RCDS:Authentication:Cookie:SlidingExpiration"] = "true"
        };
    }

    private static ServiceProvider CreateServiceProvider(IReadOnlyDictionary<string, string?> configurationValues)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configurationValues)
            .Build();

        ServiceCollection services = [];
        services.AddLogging();
        services.AddApplicationAuthentication(configuration);

        return services.BuildServiceProvider(validateScopes: true);
    }
}
