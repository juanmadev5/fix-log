using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.PostgreSql;

namespace Api.E2ETests;

public sealed class ApiFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _database = new PostgreSqlBuilder("postgres:16").Build();

    public async ValueTask InitializeAsync() => await _database.StartAsync(TestContext.Current.CancellationToken);

    public WebApplicationFactory<Program> CreateApi() =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder
            .UseSetting("ConnectionStrings:DefaultConnection", _database.GetConnectionString())
            .UseSetting("Database:RunMigrations", "true")
            .UseSetting("JwtSettings:Secret", "end-to-end-test-signing-key-of-sufficient-length")
            .UseSetting("BcryptSettings:WorkFactor", "4"));

    public ValueTask DisposeAsync() => _database.DisposeAsync();
}
