using FixLog.Api.Configuration;
using FixLog.Api.Features.Auth.Domain;
using FixLog.Api.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Testcontainers.PostgreSql;

namespace Infrastructure.IntegrationTests;

public sealed class DatabaseFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _database = new PostgreSqlBuilder("postgres:16").Build();

    public async ValueTask InitializeAsync()
    {
        await _database.StartAsync(TestContext.Current.CancellationToken);
        CreateMigrator().Migrate();
    }

    public DatabaseMigrator CreateMigrator() => new(
        Options.Create(new ConnectionStringsOptions { DefaultConnection = _database.GetConnectionString() }),
        NullLoggerFactory.Instance);

    public AppDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(_database.GetConnectionString()).Options,
        TimeProvider.System);

    public async Task<User> AddUserAsync()
    {
        await using var dbContext = CreateDbContext();
        var user = new User { Email = $"{Guid.NewGuid():N}@example.test", PasswordHash = "stored-hash" };
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        return user;
    }

    public ValueTask DisposeAsync() => _database.DisposeAsync();
}
