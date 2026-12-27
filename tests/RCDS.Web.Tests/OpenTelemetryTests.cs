using System.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using RCDS.Web.Extensions;
using RCDS.Web.Options;
using RCDS.Web.Tests.Extensions;
using RCDS.Web.Tests.Infrastructure;

namespace RCDS.Web.Tests;

/// <summary>
/// Provides integration and configuration tests for the application OpenTelemetry foundation.
/// </summary>
public sealed class OpenTelemetryTests
{
    private const string _releaseVersion = "0.4.0";

    [Fact]
    public void Trial_OmitsTelemetryProvidersEvenWhenExportIsRequested()
    {
        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["RCDS:LaboratoryTrial"] = "true",
            ["RCDS:OpenTelemetry:Enabled"] = "true",
            ["RCDS:OpenTelemetry:EnableTracing"] = "true",
            ["RCDS:OpenTelemetry:EnableMetrics"] = "true",
            ["RCDS:OpenTelemetry:Otlp:Enabled"] = "true",
            ["RCDS:OpenTelemetry:Otlp:Endpoint"] = "https://example.invalid"
        }).Build();
        ServiceCollection services = new();
        services.AddApplicationOpenTelemetry(configuration, new TestHostEnvironment());
        Assert.DoesNotContain(services, service => service.ServiceType == typeof(OpenTelemetry.Trace.TracerProvider));
        Assert.DoesNotContain(services, service => service.ServiceType == typeof(OpenTelemetry.Metrics.MeterProvider));
    }

    /// <summary>
    /// Verifies that application OpenTelemetry options are bound from configuration.
    /// </summary>
    [Fact]
    public void OpenTelemetryOptions_Bind_DefaultConfiguration()
    {
        using ApplicationWebApplicationFactory factory = CreateFactory(new Dictionary<string, string?>
        {
            ["RCDS:OpenTelemetry:Enabled"] = "true",
            ["RCDS:OpenTelemetry:ServiceName"] = "RCDS.Web",
            ["RCDS:OpenTelemetry:ServiceVersion"] = _releaseVersion,
            ["RCDS:OpenTelemetry:EnableTracing"] = "true",
            ["RCDS:OpenTelemetry:EnableMetrics"] = "true",
            ["RCDS:OpenTelemetry:EnableAspNetCoreInstrumentation"] = "true",
            ["RCDS:OpenTelemetry:EnableHttpClientInstrumentation"] = "true",
            ["RCDS:OpenTelemetry:Otlp:Enabled"] = "false",
            ["RCDS:OpenTelemetry:Otlp:Endpoint"] = "",
            ["RCDS:OpenTelemetry:Otlp:Protocol"] = "Grpc"
        });

        ApplicationOpenTelemetryOptions options = factory.Services
            .GetRequiredService<IOptions<ApplicationOpenTelemetryOptions>>()
            .Value;

        Assert.True(options.Enabled);
        Assert.Equal("RCDS.Web", options.ServiceName);
        Assert.Equal(_releaseVersion, options.ServiceVersion);
        Assert.True(options.EnableTracing);
        Assert.True(options.EnableMetrics);
        Assert.True(options.EnableAspNetCoreInstrumentation);
        Assert.True(options.EnableHttpClientInstrumentation);

        Assert.False(options.Otlp.Enabled);
        Assert.Equal(string.Empty, options.Otlp.Endpoint);
        Assert.Equal("Grpc", options.Otlp.Protocol);
    }

    /// <summary>
    /// Verifies that OpenTelemetry options validation fails when OTLP export is enabled with an invalid endpoint.
    /// </summary>
    [Fact]
    public void OpenTelemetryOptions_InvalidOtlpEndpoint_FailsValidationWhenExporterEnabled()
    {
        OptionsValidationException exception =
            AssertOpenTelemetryOptionsValidationFails(
                new Dictionary<string, string?>
                {
                    ["RCDS:OpenTelemetry:Enabled"] = "true",
                    ["RCDS:OpenTelemetry:ServiceName"] = "RCDS.Web",
                    ["RCDS:OpenTelemetry:ServiceVersion"] = _releaseVersion,
                    ["RCDS:OpenTelemetry:EnableTracing"] = "true",
                    ["RCDS:OpenTelemetry:EnableMetrics"] = "true",
                    ["RCDS:OpenTelemetry:EnableAspNetCoreInstrumentation"] = "true",
                    ["RCDS:OpenTelemetry:EnableHttpClientInstrumentation"] = "true",
                    ["RCDS:OpenTelemetry:Otlp:Enabled"] = "true",
                    ["RCDS:OpenTelemetry:Otlp:Endpoint"] = "not-a-valid-uri",
                    ["RCDS:OpenTelemetry:Otlp:Protocol"] = "Grpc"
                });

        Assert.Contains(
            "RCDS:OpenTelemetry:Otlp:Endpoint must be a valid absolute URI when OTLP export is enabled",
            exception.Message,
            StringComparison.Ordinal);
    }

    /// <summary>
    /// Verifies that the application starts when OpenTelemetry is enabled and OTLP export is disabled.
    /// </summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Fact]
    public async Task Application_Starts_WhenOpenTelemetryEnabledWithoutOtlpExporter()
    {
        using ApplicationWebApplicationFactory factory = CreateFactory(new Dictionary<string, string?>
        {
            ["RCDS:OpenTelemetry:Enabled"] = "true",
            ["RCDS:OpenTelemetry:ServiceName"] = "RCDS.Web",
            ["RCDS:OpenTelemetry:ServiceVersion"] = _releaseVersion,
            ["RCDS:OpenTelemetry:EnableTracing"] = "true",
            ["RCDS:OpenTelemetry:EnableMetrics"] = "true",
            ["RCDS:OpenTelemetry:EnableAspNetCoreInstrumentation"] = "true",
            ["RCDS:OpenTelemetry:EnableHttpClientInstrumentation"] = "true",
            ["RCDS:OpenTelemetry:Otlp:Enabled"] = "false",
            ["RCDS:OpenTelemetry:Otlp:Endpoint"] = "",
            ["RCDS:OpenTelemetry:Otlp:Protocol"] = "Grpc"
        });

        using HttpClient client = factory.CreateHttpsClient();

        using HttpResponseMessage response = await client.GetAsync("/", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    /// <summary>
    /// Verifies that the application starts when OpenTelemetry is disabled.
    /// </summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Fact]
    public async Task Application_Starts_WhenOpenTelemetryDisabled()
    {
        using ApplicationWebApplicationFactory factory = CreateFactory(new Dictionary<string, string?>
        {
            ["RCDS:OpenTelemetry:Enabled"] = "false",
            ["RCDS:OpenTelemetry:ServiceName"] = "RCDS.Web",
            ["RCDS:OpenTelemetry:ServiceVersion"] = _releaseVersion,
            ["RCDS:OpenTelemetry:EnableTracing"] = "true",
            ["RCDS:OpenTelemetry:EnableMetrics"] = "true",
            ["RCDS:OpenTelemetry:EnableAspNetCoreInstrumentation"] = "true",
            ["RCDS:OpenTelemetry:EnableHttpClientInstrumentation"] = "true",
            ["RCDS:OpenTelemetry:Otlp:Enabled"] = "false",
            ["RCDS:OpenTelemetry:Otlp:Endpoint"] = "",
            ["RCDS:OpenTelemetry:Otlp:Protocol"] = "Grpc"
        });

        using HttpClient client = factory.CreateHttpsClient();

        using HttpResponseMessage response = await client.GetAsync("/", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

    }
    /// <summary>
    /// Creates a test application factory with the supplied in-memory configuration overrides.
    /// </summary>
    /// <param name="configurationValues">The configuration key/value pairs used to override application settings for a test.</param>
    /// <returns>A configured <see cref="ApplicationWebApplicationFactory"/> instance.</returns>
    private static ApplicationWebApplicationFactory CreateFactory(IReadOnlyDictionary<string, string?> configurationValues)
    {
        return ApplicationWebApplicationFactory.CreateAllowingAnonymousAccess(configurationValues);
    }

    private static OptionsValidationException AssertOpenTelemetryOptionsValidationFails(
        IReadOnlyDictionary<string, string?> configurationValues)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configurationValues)
            .Build();

        IServiceCollection services = new ServiceCollection();

        _ = services.AddApplicationOpenTelemetry(
            configuration,
            new TestHostEnvironment());

        using ServiceProvider provider = services.BuildServiceProvider(validateScopes: true);

        return Assert.Throws<OptionsValidationException>(() =>
            provider
                .GetRequiredService<IOptions<ApplicationOpenTelemetryOptions>>()
                .Value);
    }

    private sealed class TestHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = "Testing";

        public string ApplicationName { get; set; } = "RCDS.Web.Tests";

        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;

        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
