using RCDS.Infrastructure.Data.Auditing;
using RCDS.Infrastructure.Data.Extensions;
using RCDS.Web.HealthChecks;
using RCDS.Web.Services;

namespace RCDS.Web.Extensions;

public static class ApplicationAuditReconciliationServiceExtensions
{
    public static IServiceCollection AddApplicationAuditReconciliation(
        this IServiceCollection services,
        Action<ApplicationAuditReconciliationOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddApplicationAuditReconciliationCore(configure);
        services.AddHostedService<ApplicationAuditReconciliationHostedService>();
        services.AddHealthChecks()
            .AddCheck<ApplicationAuditIntegrityHealthCheck>(
                "application-audit-integrity",
                tags: [ApplicationHealthCheckTags.Audit, ApplicationHealthCheckTags.Integrity]);
        return services;
    }
}
