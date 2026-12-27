using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using RCDS.Infrastructure.Data;
using RCDS.Web.Options;

namespace RCDS.Web.HealthChecks;

/// <summary>
/// Reports whether the application database accepts connections.
/// </summary>
/// <remarks>
/// Registered with the <see cref="ApplicationHealthCheckTags.Ready"/> tag so an instance that cannot reach its database
/// is removed from load balancing. The result description never includes connection strings or provider exception
/// text. For SQLite, a missing, read-only or incompletely migrated database is reported as unavailable. When
/// <see cref="ApplicationHealthCheckOptions.DatabaseReadinessCheckEnabled"/> is <see langword="false"/>, the check
/// reports healthy without contacting the database.
/// </remarks>
public sealed class ApplicationDatabaseHealthCheck(
    IServiceScopeFactory scopeFactory,
    IOptionsMonitor<ApplicationHealthCheckOptions> options)
    : IHealthCheck
{
    internal const string AvailableDescription = "The application database is reachable.";

    internal const string UnavailableDescription = "The application database is not reachable.";

    internal const string DisabledDescription = "The application database readiness check is disabled.";

    private readonly IServiceScopeFactory _scopeFactory =
        scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
    private readonly IOptionsMonitor<ApplicationHealthCheckOptions> _options =
        options ?? throw new ArgumentNullException(nameof(options));

    /// <summary>
    /// Checks whether the application database accepts connections.
    /// </summary>
    /// <param name="context">The health check context.</param>
    /// <param name="cancellationToken">A token that cancels the check.</param>
    /// <returns>The database health result.</returns>
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);
        cancellationToken.ThrowIfCancellationRequested();

        if (!_options.CurrentValue.DatabaseReadinessCheckEnabled)
        {
            return HealthCheckResult.Healthy(DisabledDescription);
        }

        using IServiceScope scope = _scopeFactory.CreateScope();
        ApplicationDbContext dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        bool ready;
        if (dbContext.Database.IsSqlite() &&
            new SqliteConnectionStringBuilder(dbContext.Database.GetConnectionString()) is { Mode: not SqliteOpenMode.Memory } settings &&
            !string.Equals(settings.DataSource, ":memory:", StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                ready = IsFileReady(dbContext, settings, cancellationToken);
            }
            catch (SqliteException)
            {
                ready = false;
            }
        }
        else
        {
            ready = await dbContext.Database.CanConnectAsync(cancellationToken).ConfigureAwait(false);
        }

        return ready
            ? HealthCheckResult.Healthy(AvailableDescription)
            : new HealthCheckResult(context.Registration.FailureStatus, UnavailableDescription);
    }

    private static bool IsFileReady(ApplicationDbContext context, SqliteConnectionStringBuilder settings, CancellationToken token)
    {
        if (settings.Mode == SqliteOpenMode.ReadOnly || !File.Exists(settings.DataSource))
        {
            return false;
        }

        // A pooled handle can survive file replacement. Never create or migrate a database during a probe.
        settings.Mode = SqliteOpenMode.ReadWrite;
        settings.Pooling = false;
        settings.DefaultTimeout = 1;
        using SqliteConnection probe = new(settings.ToString());
        probe.Open();
        if (SQLitePCL.raw.sqlite3_db_readonly(probe.Handle, "main") != 0)
        {
            return false;
        }

        using SqliteCommand command = probe.CreateCommand();
        command.CommandText = """
            SELECT MigrationId FROM __EFMigrationsHistory ORDER BY MigrationId;
            SELECT name FROM sqlite_schema WHERE type = 'table';
            """;
        using SqliteDataReader reader = command.ExecuteReader();
        foreach (string migration in context.Database.GetMigrations())
        {
            token.ThrowIfCancellationRequested();
            if (!reader.Read() || reader.GetString(0) != migration)
            {
                return false;
            }
        }

        if (reader.Read() || !reader.NextResult())
        {
            return false;
        }

        HashSet<string> tables = new(StringComparer.Ordinal);
        while (reader.Read())
        {
            tables.Add(reader.GetString(0));
        }

        return context.Model.GetRelationalModel().Tables.All(table => tables.Contains(table.Name));
    }
}
