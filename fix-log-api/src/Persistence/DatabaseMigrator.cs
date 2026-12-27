using DbUp;
using FixLog.Api.Configuration;
using Microsoft.Extensions.Options;
using Npgsql;

namespace FixLog.Api.Persistence;

public sealed class DatabaseMigrator(
    IOptions<ConnectionStringsOptions> connectionStrings,
    ILoggerFactory loggerFactory)
{
    private const long AdvisoryLockKey = 851201;

    private readonly ILogger<DatabaseMigrator> _logger = loggerFactory.CreateLogger<DatabaseMigrator>();

    /// <summary>Applies the pending scripts while holding a lock, so only one replica migrates at a time.</summary>
    public void Migrate()
    {
        var connectionString = connectionStrings.Value.DefaultConnection;
        using var lockConnection = new NpgsqlConnection(connectionString);
        lockConnection.Open();
        ExecuteLockFunction(lockConnection, "pg_advisory_lock");

        try
        {
            ApplyPendingScripts(connectionString);
        }
        finally
        {
            ExecuteLockFunction(lockConnection, "pg_advisory_unlock");
        }
    }

    private void ApplyPendingScripts(string connectionString)
    {
        _logger.LogInformation("Applying pending database migrations");

        var upgradeResult = DeployChanges.To
            .PostgresqlDatabase(connectionString)
            .WithScriptsEmbeddedInAssembly(typeof(DatabaseMigrator).Assembly)
            .WithTransactionPerScript()
            .LogTo(loggerFactory)
            .Build()
            .PerformUpgrade();

        if (!upgradeResult.Successful)
        {
            throw new InvalidOperationException("The database migration failed.", upgradeResult.Error);
        }

        _logger.LogInformation("Database migrations applied");
    }

    private static void ExecuteLockFunction(NpgsqlConnection connection, string lockFunction)
    {
        using var command = new NpgsqlCommand($"SELECT {lockFunction}({AdvisoryLockKey})", connection);
        command.ExecuteNonQuery();
    }
}
