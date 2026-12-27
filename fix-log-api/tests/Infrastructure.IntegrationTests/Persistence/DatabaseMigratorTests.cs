using Microsoft.EntityFrameworkCore;

namespace Infrastructure.IntegrationTests.Persistence;

public sealed class DatabaseMigratorTests(DatabaseFixture database) : IClassFixture<DatabaseFixture>
{
    [Fact]
    public async Task Given_MigratedDatabase_When_ReplicasMigrateAtOnce_Then_AppliesNothingTwice()
    {
        // Given
        var ct = TestContext.Current.CancellationToken;
        var replicas = Enumerable.Range(0, 3).Select(_ => database.CreateMigrator());

        // When
        await Task.WhenAll(replicas.Select(migrator => Task.Run(migrator.Migrate, ct)));

        // Then
        await using var dbContext = database.CreateDbContext();
        var appliedScripts = await dbContext.Database
            .SqlQuery<string>($"SELECT scriptname AS \"Value\" FROM schemaversions")
            .ToListAsync(ct);
        Assert.EndsWith("V001__schema.sql", Assert.Single(appliedScripts));
    }
}
