using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Api.E2ETests;

public sealed class ErrorContractTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    private const int LoginAttemptLimit = 5;

    [Theory]
    [InlineData("GET", "/api/v1/customers", null, HttpStatusCode.Unauthorized, "AUTHENTICATION_REQUIRED")]
    [InlineData("GET", "/api/v1/unknown", null, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND")]
    [InlineData("DELETE", "/api/v1/users", null, HttpStatusCode.MethodNotAllowed, "METHOD_NOT_ALLOWED")]
    [InlineData("POST", "/api/v1/users", "application/json", HttpStatusCode.BadRequest, "MALFORMED_REQUEST")]
    [InlineData("POST", "/api/v1/users", "text/plain", HttpStatusCode.UnsupportedMediaType, "UNSUPPORTED_MEDIA_TYPE")]
    public async Task Given_RequestTheFrameworkRejects_When_Sending_Then_AnswersWithStableCode(
        string method, string path, string? contentType, HttpStatusCode expectedStatus, string expectedCode)
    {
        // Given
        using var api = fixture.CreateApi();
        using var client = api.CreateClient();
        using var request = new HttpRequestMessage(new HttpMethod(method), path);
        if (contentType is not null) request.Content = new StringContent("{ not json", Encoding.UTF8, contentType);

        // When
        using var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        // Then
        Assert.Equal(expectedStatus, response.StatusCode);
        await AssertProblemAsync(response, expectedCode);
    }

    [Fact]
    public async Task Given_UnreadablePageNumber_When_Listing_Then_AnswersMalformedRequest()
    {
        // Given
        using var api = fixture.CreateApi();
        using var client = await api.RegisterAsync();

        // When
        using var response = await client.GetAsync("/api/v1/customers?page=first", TestContext.Current.CancellationToken);

        // Then
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertProblemAsync(response, "MALFORMED_REQUEST");
    }

    [Fact]
    public async Task Given_ExhaustedLoginAttempts_When_LoggingInAgain_Then_AnswersTooManyRequests()
    {
        // Given
        using var api = fixture.CreateApi();
        using var client = api.CreateClient();
        for (var i = 0; i < LoginAttemptLimit; i++) (await LogInAsync(client)).Dispose();

        // When
        using var response = await LogInAsync(client);

        // Then
        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
        await AssertProblemAsync(response, "TOO_MANY_REQUESTS");
    }

    private static Task<HttpResponseMessage> LogInAsync(HttpClient client) => client.PostAsJsonAsync(
        AccountClient.AccessTokensPath,
        new { email = "missing@example.test", password = AccountClient.Password },
        TestContext.Current.CancellationToken);

    private static async Task AssertProblemAsync(HttpResponseMessage response, string expectedCode)
    {
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);
        Assert.Equal((int)response.StatusCode, problem.GetProperty("status").GetInt32());
        Assert.Equal(expectedCode, problem.GetProperty("code").GetString());
        Assert.False(string.IsNullOrEmpty(problem.GetProperty("detail").GetString()));
    }
}
