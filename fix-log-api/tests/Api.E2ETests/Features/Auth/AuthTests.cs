using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Api.E2ETests.Features.Auth;

public sealed class AuthTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    [Theory]
    [InlineData(AccountClient.AccessTokensPath, AccountClient.Password, HttpStatusCode.OK, null)]
    [InlineData(AccountClient.AccessTokensPath, "Incorrect", HttpStatusCode.Unauthorized, "INVALID_CREDENTIALS")]
    [InlineData(AccountClient.UsersPath, AccountClient.Password, HttpStatusCode.Conflict, "EMAIL_ALREADY_REGISTERED")]
    public async Task Given_RegisteredAccount_When_SubmittingCredentials_Then_ReturnsExpectedOutcome(
        string path, string password, HttpStatusCode expectedStatus, string? expectedCode)
    {
        // Given
        var ct = TestContext.Current.CancellationToken;
        using var api = fixture.CreateApi();
        using var client = api.CreateClient();
        var email = $"{Guid.NewGuid():N}@example.test";
        using var registration = await client.PostAsJsonAsync(
            AccountClient.UsersPath, new { email, password = AccountClient.Password }, ct);
        registration.EnsureSuccessStatusCode();

        // When
        using var response = await client.PostAsJsonAsync(path, new { email, password }, ct);

        // Then
        Assert.Equal(expectedStatus, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
        Assert.Equal(expectedCode, body.TryGetProperty("code", out var code) ? code.GetString() : null);
        Assert.Equal(expectedCode is null, body.TryGetProperty("token", out _));
    }

    [Fact]
    public async Task Given_UnknownAccount_When_LoggingIn_Then_ReturnsUnauthorized()
    {
        // Given
        using var api = fixture.CreateApi();
        using var client = api.CreateClient();

        // When
        using var response = await client.PostAsJsonAsync(
            AccountClient.AccessTokensPath,
            new { email = "missing@example.test", password = AccountClient.Password },
            TestContext.Current.CancellationToken);

        // Then
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Given_NewUser_When_FollowingItsLocation_Then_OnlyThatUserCanReadIt()
    {
        // Given
        var ct = TestContext.Current.CancellationToken;
        using var api = fixture.CreateApi();
        using var visitor = api.CreateClient();
        using var other = await api.RegisterAsync();
        using var registration = await visitor.PostAsJsonAsync(
            AccountClient.UsersPath,
            new { email = $"{Guid.NewGuid():N}@example.test", password = AccountClient.Password },
            ct);
        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

        // When
        using var response = await other.GetAsync(registration.Headers.Location, ct);

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Given_ShortPasswordAndMissingEmail_When_Registering_Then_ReturnsCodeOfEachField()
    {
        // Given
        var ct = TestContext.Current.CancellationToken;
        using var api = fixture.CreateApi();
        using var client = api.CreateClient();

        // When
        using var response = await client.PostAsJsonAsync(AccountClient.UsersPath, new { password = "abc" }, ct);

        // Then
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
        var fieldErrorCodes = problem.GetProperty("fieldErrorCodes");
        Assert.Equal("REQUIRED", fieldErrorCodes.GetProperty("email").GetString());
        Assert.Equal("TOO_SHORT", fieldErrorCodes.GetProperty("password").GetString());
    }
}
