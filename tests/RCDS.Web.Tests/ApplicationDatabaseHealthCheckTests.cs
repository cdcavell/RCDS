using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using RCDS.Infrastructure.Data;
using RCDS.Infrastructure.Data.Entities;
using RCDS.Web.Extensions;
using RCDS.Web.HealthChecks;

namespace RCDS.Web.Tests;

/// <summary>
/// Provides tests for the application database readiness check.
/// </summary>
/// <remarks>
/// These tests build the service collection directly instead of using the web application factory. The data access
/// connection string is resolved when services are registered, which is before the factory's test configuration is
/// applied, so a factory-based test cannot point the application at a specific database.
/// </remarks>
public sealed class ApplicationDatabaseHealthCheckTests
{
    /// <summary>
    /// Verifies that readiness is unhealthy when the SQLite database file does not exist.
    /// </summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Fact]
    public async Task Readiness_DatabaseUnavailable_ReportsUnhealthy()
    {
        string databasePath = Path.Combine(Path.GetTempPath(), $"ncat-readiness-missing-{Guid.NewGuid():N}.db");

        HealthReport report = await CheckReadinessAsync(CreateSqliteConfiguration(databasePath));

        Assert.Equal(HealthStatus.Unhealthy, report.Status);
        HealthReportEntry entry = Assert.Single(report.Entries).Value;
        Assert.Equal(ApplicationDatabaseHealthCheck.UnavailableDescription, entry.Description);
        Assert.False(File.Exists(databasePath));
    }

    /// <summary>
    /// Verifies that readiness is unhealthy for an empty SQLite file.
    /// </summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Fact]
    public async Task Readiness_EmptyFile_ReportsUnhealthy()
    {
        string databasePath = Path.Combine(Path.GetTempPath(), $"ncat-readiness-{Guid.NewGuid():N}.db");
        await File.WriteAllTextAsync(databasePath, string.Empty, TestContext.Current.CancellationToken);

        try
        {
            HealthReport report = await CheckReadinessAsync(CreateSqliteConfiguration(databasePath));

            Assert.Equal(HealthStatus.Unhealthy, report.Status);
            HealthReportEntry entry = Assert.Single(report.Entries).Value;
            Assert.Equal(ApplicationDatabaseHealthCheck.UnavailableDescription, entry.Description);
        }
        finally
        {
            File.Delete(databasePath);
        }
    }

    /// <summary>Checks migration, persistence across scopes and loss of required audit storage.</summary>
    [Fact]
    public async Task Readiness_RequiresMigratedWritableAccountAndAuditStorage()
    {
        DirectoryInfo directory = Directory.CreateTempSubdirectory("rcds-storage-");
        try
        {
            CancellationToken token = TestContext.Current.CancellationToken;
            string path = Path.Combine(directory.FullName, "app.db");
            IConfiguration configuration = CreateSqliteConfiguration(path);
            await using ServiceProvider provider = BuildProvider(configuration);
            await using (AsyncServiceScope scope = provider.CreateAsyncScope())
            {
                ApplicationDbContext db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                await db.Database.MigrateAsync("20260719110000_AddApplicationAuditCompletionOutbox", token);
                Assert.Equal(HealthStatus.Unhealthy, (await CheckReadinessAsync(configuration)).Status);
                db.ExternalLoginAccounts.Add(new ExternalLoginAccount
                {
                    LocalUserId = Guid.NewGuid(),
                    ProviderName = "test",
                    ProviderUserId = "fixture"
                });
                await db.SaveChangesAsync(token);
                await db.Database.MigrateAsync(token);
                await db.Database.MigrateAsync(token);
            }

            Assert.Equal(HealthStatus.Healthy, (await CheckReadinessAsync(configuration)).Status);
            Assert.Equal(HealthStatus.Unhealthy, (await CheckReadinessAsync(CreateSqliteConfiguration(path, readOnly: true))).Status);
            await using AsyncServiceScope restart = provider.CreateAsyncScope();
            ApplicationDbContext reopened = restart.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            Assert.Equal("fixture", (await reopened.ExternalLoginAccounts.SingleAsync(token)).ProviderUserId);
            Assert.True(await reopened.AuditRecords.AnyAsync(token));
            await reopened.Database.ExecuteSqlRawAsync("DROP TABLE AuditRecords", token);
            Assert.Equal(HealthStatus.Unhealthy, (await CheckReadinessAsync(configuration)).Status);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    /// <summary>
    /// Verifies that the check reports healthy without contacting the database when it is disabled.
    /// </summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Fact]
    public async Task Readiness_CheckDisabled_ReportsHealthyWithoutContactingDatabase()
    {
        string databasePath = Path.Combine(Path.GetTempPath(), $"ncat-readiness-disabled-{Guid.NewGuid():N}.db");

        HealthReport report = await CheckReadinessAsync(
            CreateSqliteConfiguration(databasePath, readinessCheckEnabled: false));

        Assert.Equal(HealthStatus.Healthy, report.Status);
        HealthReportEntry entry = Assert.Single(report.Entries).Value;
        Assert.Equal(ApplicationDatabaseHealthCheck.DisabledDescription, entry.Description);
    }

    /// <summary>
    /// Verifies that no database readiness check is registered when data access is disabled.
    /// </summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Fact]
    public async Task Readiness_DataAccessDisabled_RegistersNoDatabaseCheck()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["RCDS:DataAccess:Provider"] = "None"
            })
            .Build();

        HealthReport report = await CheckReadinessAsync(configuration);

        Assert.Empty(report.Entries);
        Assert.Equal(HealthStatus.Healthy, report.Status);
    }

    [Theory]
    [InlineData("RCDS:LaboratoryTrial", "false")]
    [InlineData("RCDS:DataAccess:Provider", "Sqlite")]
    [InlineData("RCDS:DataAccess:Provider", null)]
    [InlineData("RCDS:DataAccess:Auditing:Enabled", "true")]
    [InlineData("RCDS:DataAccess:Auditing:Enabled", "invalid")]
    public async Task TrialReadiness_RejectsStorageDriftWithoutOpeningDatabase(string key, string? value)
    {
        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["RCDS:LaboratoryTrial"] = "true",
                ["RCDS:DataAccess:Provider"] = "None",
                ["RCDS:DataAccess:Auditing:Enabled"] = "false"
            }).Build();
        await using ServiceProvider provider = BuildProvider(configuration);
        HealthCheckService checks = provider.GetRequiredService<HealthCheckService>();
        Task<HealthReport> ProbeAsync() => checks.CheckHealthAsync(
            registration => registration.Tags.Contains(ApplicationHealthCheckTags.Ready),
            TestContext.Current.CancellationToken);

        HealthReport initial = await ProbeAsync();
        Assert.Equal(HealthStatus.Healthy, initial.Status);
        Assert.Equal("laboratory-storage", Assert.Single(initial.Entries).Key);
        configuration[key] = value;
        Assert.Equal(HealthStatus.Unhealthy, (await ProbeAsync()).Status);
        Assert.Null(provider.GetService<ApplicationDbContext>());
    }

    /// <summary>Checks that a live WAL backup recovers the account and audit boundary together.</summary>
    [Fact]
    public async Task Readiness_OnlineBackup_PreservesCommittedAccountAndAuditBoundary()
    {
        CancellationToken token = TestContext.Current.CancellationToken;
        DirectoryInfo root = Directory.CreateTempSubdirectory("rcds-backup-");
        try
        {
            string source = Path.Combine(root.FullName, "source.db");
            string backup = Path.Combine(root.FullName, "snapshot.db");
            string restored = Path.Combine(root.CreateSubdirectory("restore").FullName, "app.db");
            Guid user = Guid.NewGuid();
            Guid[] auditIds;
            await using (ServiceProvider provider = BuildProvider(CreateSqliteConfiguration(source)))
            await using (AsyncServiceScope scope = provider.CreateAsyncScope())
            {
                ApplicationDbContext db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                await db.Database.MigrateAsync(token);
                await db.Database.OpenConnectionAsync(token);
                SqliteConnection writer = (SqliteConnection)db.Database.GetDbConnection();
                await using SqliteCommand mode = writer.CreateCommand();
                mode.CommandText = "PRAGMA journal_mode";
                Assert.Equal("wal", await mode.ExecuteScalarAsync(token));
                // Keep the new account in the WAL so a main-file-only copy would lose it.
                mode.CommandText = "PRAGMA wal_autocheckpoint=0";
                await mode.ExecuteNonQueryAsync(token);
                db.ExternalLoginAccounts.Add(new ExternalLoginAccount
                {
                    LocalUserId = user,
                    ProviderName = "test",
                    ProviderUserId = "before"
                });
                await db.SaveChangesAsync(token);
                Assert.True(new FileInfo(source + "-wal").Length > 0);
                auditIds = await db.AuditRecords.OrderBy(a => a.Id).Select(a => a.Id).ToArrayAsync(token);
                Assert.NotEmpty(auditIds);
                string? backupConnection = CreateSqliteConfiguration(backup).GetConnectionString("ApplicationDatabase");
                await using (SqliteConnection destination = new(backupConnection))
                {
                    await destination.OpenAsync(token);
                    writer.BackupDatabase(destination);
                }

                db.ExternalLoginAccounts.Add(new ExternalLoginAccount
                {
                    LocalUserId = Guid.NewGuid(),
                    ProviderName = "test",
                    ProviderUserId = "after"
                });
                await db.SaveChangesAsync(token);
                Assert.True(await db.AuditRecords.CountAsync(token) > auditIds.Length);
            }

            File.Copy(backup, restored);
            IConfiguration configuration = CreateSqliteConfiguration(restored);
            Assert.Equal(HealthStatus.Healthy, (await CheckReadinessAsync(configuration)).Status);
            await using ServiceProvider restart = BuildProvider(configuration);
            await using AsyncServiceScope reopened = restart.CreateAsyncScope();
            ApplicationDbContext copy = reopened.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await copy.Database.OpenConnectionAsync(token);
            await using var check = copy.Database.GetDbConnection().CreateCommand();
            check.CommandText = "PRAGMA integrity_check";
            Assert.Equal("ok", await check.ExecuteScalarAsync(token));
            ExternalLoginAccount account = await copy.ExternalLoginAccounts.SingleAsync(token);
            Assert.Equal(user, account.LocalUserId);
            Assert.Equal("before", account.ProviderUserId);
            Assert.Equal(auditIds, await copy.AuditRecords.OrderBy(a => a.Id).Select(a => a.Id).ToArrayAsync(token));
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }

    private static ServiceProvider BuildProvider(IConfiguration configuration)
    {
        ServiceCollection services = new();
        _ = services.AddLogging();

        // Mirrors Program.cs: the health check service is always registered, and data access adds the database check
        // only when a provider is enabled.
        _ = services.AddApplicationHealthChecks();
        _ = services.AddApplicationDataAccess(configuration);

        return services.BuildServiceProvider();
    }

    private static async Task<HealthReport> CheckReadinessAsync(IConfiguration configuration)
    {
        await using ServiceProvider provider = BuildProvider(configuration);

        return await provider
            .GetRequiredService<HealthCheckService>()
            .CheckHealthAsync(
                registration => registration.Tags.Contains(ApplicationHealthCheckTags.Ready),
                TestContext.Current.CancellationToken);
    }

    private static IConfiguration CreateSqliteConfiguration(string databasePath, bool readinessCheckEnabled = true, bool readOnly = false)
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["RCDS:DataAccess:Provider"] = "Sqlite",
                ["RCDS:DataAccess:ConnectionStringName"] = "ApplicationDatabase",
                ["ConnectionStrings:ApplicationDatabase"] = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder
                {
                    DataSource = databasePath,
                    Pooling = false,
                    Mode = readOnly ? Microsoft.Data.Sqlite.SqliteOpenMode.ReadOnly : Microsoft.Data.Sqlite.SqliteOpenMode.ReadWriteCreate
                }.ToString(),
                ["RCDS:HealthChecks:DatabaseReadinessCheckEnabled"] =
                    readinessCheckEnabled ? "true" : "false"
            })
            .Build();
    }
}
