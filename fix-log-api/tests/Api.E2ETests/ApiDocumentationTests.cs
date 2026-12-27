using System.Net.Http.Json;
using System.Text.Json;

namespace Api.E2ETests;

public sealed class ApiDocumentationTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    private static readonly string[] ExpectedOperations =
    [
        "get /api/v1/customers", "post /api/v1/customers",
        "get /api/v1/customers/{id}", "put /api/v1/customers/{id}", "delete /api/v1/customers/{id}",
        "get /api/v1/expenses", "post /api/v1/expenses",
        "get /api/v1/expenses/{id}", "put /api/v1/expenses/{id}", "delete /api/v1/expenses/{id}",
        "get /api/v1/reports", "post /api/v1/reports",
        "get /api/v1/reports/{id}", "put /api/v1/reports/{id}", "delete /api/v1/reports/{id}",
        "post /api/v1/users", "get /api/v1/users/{id}", "post /api/v1/access-tokens"
    ];

    [Fact]
    public async Task Given_DevelopmentHost_When_ReadingOpenApi_Then_DocumentsEveryOperation()
    {
        // Given
        using var api = fixture.CreateApi();
        using var client = api.CreateClient();

        // When
        var document = await client.GetFromJsonAsync<JsonElement>("/openapi/v1.json", TestContext.Current.CancellationToken);

        // Then
        var operations = document.GetProperty("paths").EnumerateObject()
            .SelectMany(path => path.Value.EnumerateObject(), (path, operation) => (path.Name, Operation: operation))
            .ToList();
        Assert.Equal(
            ExpectedOperations.Order(),
            operations.Select(documented => $"{documented.Operation.Name} {documented.Name}").Order());
        Assert.All(operations, documented =>
            Assert.False(string.IsNullOrEmpty(documented.Operation.Value.GetProperty("summary").GetString())));
    }

    [Theory]
    [InlineData("customers", "page,pageSize")]
    [InlineData("expenses", "page,pageSize")]
    [InlineData("reports", "customerId,page,pageSize")]
    public async Task Given_DevelopmentHost_When_ReadingOpenApi_Then_DocumentsQueryParametersInCamelCase(
        string resource, string expectedParameters)
    {
        // Given
        using var api = fixture.CreateApi();
        using var client = api.CreateClient();

        // When
        var document = await client.GetFromJsonAsync<JsonElement>("/openapi/v1.json", TestContext.Current.CancellationToken);

        // Then
        var parameters = document.GetProperty("paths").GetProperty($"/api/v1/{resource}").GetProperty("get").GetProperty("parameters");
        Assert.Equal(
            expectedParameters.Split(','),
            parameters.EnumerateArray().Select(parameter => parameter.GetProperty("name").GetString()).Order());
    }

    [Fact]
    public async Task Given_DevelopmentHost_When_OpeningSwagger_Then_ShowsTheUi()
    {
        // Given
        using var api = fixture.CreateApi();
        using var client = api.CreateClient();

        // When
        var page = await client.GetStringAsync("/swagger/index.html", TestContext.Current.CancellationToken);

        // Then
        Assert.Contains("Swagger UI", page, StringComparison.OrdinalIgnoreCase);
    }
}
