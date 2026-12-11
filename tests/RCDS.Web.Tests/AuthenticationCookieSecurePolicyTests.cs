using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using RCDS.Web.Authentication.Extensions;
using RCDS.Web.Authentication.Options;

namespace RCDS.Web.Tests;

public sealed class AuthenticationCookieSecurePolicyTests
{
    [Fact]
    public void CookieSecurePolicy_DefaultsToAlways()
    {
        using ServiceProvider serviceProvider = CreateServiceProvider(
            Environments.Production,
            new Dictionary<string, string?>());

        CookieAuthenticationOptions options = serviceProvider
            .GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>()
            .Get(CookieAuthenticationDefaults.AuthenticationScheme);

        Assert.Equal(CookieSecurePolicy.Always, options.Cookie.SecurePolicy);
    }

    [Fact]
    public void CookieSecurePolicy_DevelopmentOverride_UsesSameAsRequest()
    {
        using ServiceProvider serviceProvider = CreateServiceProvider(
            Environments.Development,
            new Dictionary<string, string?>
            {
                ["RCDS:Authentication:Cookie:AllowInsecureHttp"] = "true"
            });

        CookieAuthenticationOptions options = serviceProvider
            .GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>()
            .Get(CookieAuthenticationDefaults.AuthenticationScheme);

        Assert.Equal(CookieSecurePolicy.SameAsRequest, options.Cookie.SecurePolicy);
    }

    [Fact]
    public void CookieName_AlwaysSecure_UsesHostPrefixAndRootPath()
    {
        using ServiceProvider serviceProvider = CreateServiceProvider(
            Environments.Production,
            new Dictionary<string, string?>());

        CookieAuthenticationOptions options = serviceProvider
            .GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>()
            .Get(CookieAuthenticationDefaults.AuthenticationScheme);

        Assert.Equal(AuthenticationServiceExtensions.HostPrefixedAuthenticationCookieName, options.Cookie.Name);
        Assert.StartsWith("__Host-", options.Cookie.Name, StringComparison.Ordinal);
        Assert.Equal("/", options.Cookie.Path);
        Assert.Null(options.Cookie.Domain);
    }

    [Fact]
    public void CookieName_DevelopmentInsecureOverride_OmitsHostPrefix()
    {
        using ServiceProvider serviceProvider = CreateServiceProvider(
            Environments.Development,
            new Dictionary<string, string?>
            {
                ["RCDS:Authentication:Cookie:AllowInsecureHttp"] = "true"
            });

        CookieAuthenticationOptions options = serviceProvider
            .GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>()
            .Get(CookieAuthenticationDefaults.AuthenticationScheme);

        Assert.Equal(AuthenticationServiceExtensions.AuthenticationCookieName, options.Cookie.Name);
        Assert.DoesNotContain("__Host-", options.Cookie.Name, StringComparison.Ordinal);
    }

    [Fact]
    public void CookieSecurePolicy_InsecureOverrideOutsideDevelopment_FailsValidation()
    {
        using ServiceProvider serviceProvider = CreateServiceProvider(
            Environments.Production,
            new Dictionary<string, string?>
            {
                ["RCDS:Authentication:Cookie:AllowInsecureHttp"] = "true"
            });

        OptionsValidationException exception = Assert.Throws<OptionsValidationException>(() =>
            serviceProvider
                .GetRequiredService<IOptions<ApplicationAuthenticationOptions>>()
                .Value);

        Assert.Contains(
            "RCDS:Authentication:Cookie:AllowInsecureHttp may only be enabled in the Development environment",
            exception.Message,
            StringComparison.Ordinal);
    }

    private static ServiceProvider CreateServiceProvider(
        string environmentName,
        IReadOnlyDictionary<string, string?> configurationValues)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configurationValues)
            .Build();
        TestHostEnvironment environment = new(environmentName);
        ServiceCollection services = new();
        services.AddLogging();
        services.AddApplicationAuthentication(configuration, environment);

        return services.BuildServiceProvider(validateScopes: true);
    }

    private sealed class TestHostEnvironment(string environmentName) : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = environmentName;

        public string ApplicationName { get; set; } = "RCDS.Web.Tests";

        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;

        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
