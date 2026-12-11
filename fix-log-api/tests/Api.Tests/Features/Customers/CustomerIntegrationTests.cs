using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
namespace FixLog.Tests.Features.Customers;

public sealed class CustomerIntegrationTests(PostgresFixture database) : ResourceIntegrationTests(database)
{
    protected override string Path => "/api/v1/customer";
    protected override string LabelField => "name";

    protected override Task<object> RequestAsync(HttpClient owner, string label) =>
        Task.FromResult<object>(new { name = label, email = "ana@example.test", phone_number = "12345" });

    [Fact]
    public async Task Given_InvalidPhone_When_CreatingCustomer_Then_ReturnsWireFieldAndCorrelationId()
    {
        // Given
        using var owner = await RegisterAsync();
        var correlationId = Guid.NewGuid().ToString();
        owner.DefaultRequestHeaders.Add("X-Correlation-Id", correlationId);

        // When
        using var response = await owner.PostAsJsonAsync(Path,
            new { name = "Ana", email = "ana@example.test", phone_number = "" });

        // Then
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(correlationId, Assert.Single(response.Headers.GetValues("X-Correlation-Id")));
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        var error = Assert.Single(problem.GetProperty("errors").EnumerateArray());
        Assert.Equal("phone_number", error.GetProperty("field").GetString());
    }
}
