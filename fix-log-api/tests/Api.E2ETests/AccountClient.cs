using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Api.E2ETests;

public static class AccountClient
{
    public const string UsersPath = "/api/v1/users";
    public const string AccessTokensPath = "/api/v1/access-tokens";
    public const string Password = "Password123!";

    /// <summary>Registers a new user and returns a client logged in as that user.</summary>
    public static async Task<HttpClient> RegisterAsync(this WebApplicationFactory<Program> api)
    {
        var ct = TestContext.Current.CancellationToken;
        var client = api.CreateClient();
        var credentials = new { email = $"{Guid.NewGuid():N}@example.test", password = Password };
        using var registration = await client.PostAsJsonAsync(UsersPath, credentials, ct);
        registration.EnsureSuccessStatusCode();

        using var login = await client.PostAsJsonAsync(AccessTokensPath, credentials, ct);
        login.EnsureSuccessStatusCode();
        var accessToken = await login.Content.ReadFromJsonAsync<JsonElement>(ct);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", accessToken.GetProperty("token").GetString());

        return client;
    }
}
