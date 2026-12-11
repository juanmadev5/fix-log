using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.PostgreSql;

namespace FixLog.Tests;

public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _database = new PostgreSqlBuilder("postgres:16").Build();

    public Task InitializeAsync() => _database.StartAsync();

    public WebApplicationFactory<Program> CreateApi() =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:DefaultConnection", _database.GetConnectionString());
            builder.UseSetting("RunMigrations", "true");
            builder.UseSetting("JwtSettings:Secret", "integration-test-signing-key-of-sufficient-length");
            builder.UseSetting("JwtSettings:Issuer", "integration-tests");
            builder.UseSetting("JwtSettings:Audience", "integration-client");
            builder.UseSetting("BcryptSettings:WorkFactor", "4");
        });

    public Task DisposeAsync() => _database.DisposeAsync().AsTask();
}
