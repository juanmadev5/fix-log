using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Api.E2ETests.Features.Customers;

public sealed class CustomersTests(ApiFixture fixture) : ResourceTests(fixture)
{
    protected override string Path => "/api/v1/customers";

    protected override string LabelField => "name";

    protected override Task<object> RequestAsync(HttpClient owner, string label) =>
        Task.FromResult<object>(new { name = label, email = "ana@example.test", phoneNumber = "12345" });

    [Fact]
    public async Task Given_InvalidPhone_When_CreatingCustomer_Then_ReturnsFieldCodeAndCorrelationId()
    {
        // Given
        var ct = TestContext.Current.CancellationToken;
        using var owner = await Api.RegisterAsync();
        var correlationId = Guid.NewGuid().ToString();
        owner.DefaultRequestHeaders.Add("X-Correlation-Id", correlationId);

        // When
        using var response = await owner.PostAsJsonAsync(
            Path, new { name = "Ana", email = "ana@example.test", phoneNumber = "" }, ct);

        // Then
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(correlationId, Assert.Single(response.Headers.GetValues("X-Correlation-Id")));
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
        Assert.Equal("VALIDATION_FAILED", problem.GetProperty("code").GetString());
        var fieldErrorCode = Assert.Single(problem.GetProperty("fieldErrorCodes").EnumerateObject());
        Assert.Equal(("phoneNumber", "REQUIRED"), (fieldErrorCode.Name, fieldErrorCode.Value.GetString()));
        Assert.Equal("phoneNumber", Assert.Single(problem.GetProperty("fieldErrors").EnumerateObject()).Name);
    }
}
