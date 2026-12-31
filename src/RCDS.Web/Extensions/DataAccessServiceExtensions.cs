using Microsoft.Extensions.Diagnostics.HealthChecks;
using RCDS.Infrastructure.Data;
using RCDS.Infrastructure.Data.Auditing;
using RCDS.Infrastructure.Data.Extensions;
using RCDS.Infrastructure.Data.Options;
using RCDS.Infrastructure.Data.Services;
using RCDS.Web.Accessors;
using RCDS.Web.HealthChecks;
using RCDS.Web.Options;

namespace RCDS.Web.Extensions;

/// <summary>
/// Provides service registration methods for application data access.
/// </summary>
public static class DataAccessServiceExtensions
{
    /// <summary>
    /// Registers EF Core data access services for the web application.
    /// </summary>
    public static IServiceCollection AddApplicationDataAccess(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        bool trial = configuration.GetValue<bool>("RCDS:LaboratoryTrial");
        if (trial && !HasDatabaseFreeTrialSettings(configuration))
        {
            throw new InvalidOperationException(
                "The Laboratory trial requires RCDS:DataAccess:Provider=None and RCDS:DataAccess:Auditing:Enabled=false.");
        }

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentActorAccessor, HttpContextCurrentActorAccessor>();
        services.AddScoped<IApplicationAuditContextAccessor, HttpContextApplicationAuditContextAccessor>();

        services.AddApplicationInfrastructureDataAccess(configuration);
        AddApplicationDatabaseReadinessCheck(services, configuration);
        if (trial)
        {
            // With EF absent the database probe is absent too. Detect configuration drift on reload.
            services.AddHealthChecks().AddCheck(
                "laboratory-storage",
                () => HasDatabaseFreeTrialSettings(configuration)
                    ? HealthCheckResult.Healthy()
                    : HealthCheckResult.Unhealthy("Laboratory storage settings changed. Restart with the reviewed profile."),
                tags: [ApplicationHealthCheckTags.Ready]);
        }

        services.AddHostedService<DataAccessStartupLogger>();

        return services;
    }

    internal static bool HasDatabaseFreeTrialSettings(IConfiguration configuration) =>
        bool.TryParse(configuration["RCDS:LaboratoryTrial"], out bool trial) && trial &&
        DataAccessOptions.IsDisabledProvider(configuration["RCDS:DataAccess:Provider"]) &&
        bool.TryParse(configuration["RCDS:DataAccess:Auditing:Enabled"], out bool enabled) && !enabled;

    private static void AddApplicationDatabaseReadinessCheck(
        IServiceCollection services,
        IConfiguration configuration)
    {
        // Bound lazily and read by the check on every run, so the setting follows the final configuration, including
        // sources added after service registration such as test or orchestrator overrides.
        services
            .AddOptions<ApplicationHealthCheckOptions>()
            .Bind(configuration.GetSection(ApplicationHealthCheckOptions.SectionName));

        // Infrastructure registers ApplicationDbContext only when a data access provider is enabled.
        bool dataAccessEnabled = services.Any(descriptor => descriptor.ServiceType == typeof(ApplicationDbContext));

        if (!dataAccessEnabled)
        {
            return;
        }

        services.AddHealthChecks()
            .AddCheck<ApplicationDatabaseHealthCheck>(
                "application-database",
                tags: [ApplicationHealthCheckTags.Ready, ApplicationHealthCheckTags.Database]);
    }
}
