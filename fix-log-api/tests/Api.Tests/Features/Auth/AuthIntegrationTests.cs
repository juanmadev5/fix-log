using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace FixLog.Tests.Features.Auth;

public sealed class AuthIntegrationTests(PostgresFixture database) : IClassFixture<PostgresFixture>
{
    [Theory]
    [InlineData("login", "Password123!", HttpStatusCode.OK)]
    [InlineData("login", "Incorrect", HttpStatusCode.Unauthorized)]
    [InlineData("register", "Password123!", HttpStatusCode.Conflict)]
    public async Task Given_RegisteredAccount_When_SubmittingCredentials_Then_ReturnsExpectedStatus(
        string action, string password, HttpStatusCode expected)
    {
        // Given
        using var api = database.CreateApi();
        using var client = api.CreateClient();
        var email = $"{Guid.NewGuid():N}@example.test";
        using var registration = await client.PostAsJsonAsync("/api/v1/auth/register", new { email, password = "Password123!" });
        registration.EnsureSuccessStatusCode();

        // When
        using var response = await client.PostAsJsonAsync($"/api/v1/auth/{action}", new { email, password });

        // Then
        Assert.Equal(expected, response.StatusCode);
        if (expected == HttpStatusCode.OK)
        {
            var account = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.False(string.IsNullOrEmpty(account.GetProperty("token").GetString()));
        }
    }

    [Fact]
    public async Task Given_UnknownAccount_When_LoggingIn_Then_ReturnsUnauthorized()
    {
        // Given
        using var api = database.CreateApi();
        using var client = api.CreateClient();

        // When
        using var response = await client.PostAsJsonAsync("/api/v1/auth/login",
            new { email = "missing@example.test", password = "Password123!" });

        // Then
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
