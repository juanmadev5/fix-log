using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FixLog.Tests;

public sealed class ApiDocumentationTests
{
    [Fact]
    public async Task Given_DevelopmentHost_When_OpeningSwagger_Then_PublishesVersionedOperations()
    {
        // Given
        using var api = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("RunMigrations", "false")
                .UseSetting("JwtSettings:Secret", "documentation-test-key-of-sufficient-length"));
        using var client = api.CreateClient();

        // When
        var ui = await client.GetStringAsync("/swagger/index.html");
        var document = await client.GetFromJsonAsync<JsonElement>("/openapi/v1.json");

        // Then
        Assert.Contains("Swagger UI", ui, StringComparison.OrdinalIgnoreCase);
        var paths = document.GetProperty("paths");
        Assert.Equal(8, paths.EnumerateObject().Count());
        Assert.True(paths.GetProperty("/api/v1/auth/register").TryGetProperty("post", out _));
        Assert.True(paths.GetProperty("/api/v1/auth/login").TryGetProperty("post", out _));
        foreach (var resource in new[] { "customer", "expense", "report" })
        {
            var collection = paths.GetProperty($"/api/v1/{resource}");
            Assert.True(collection.TryGetProperty("post", out _));
            var parameters = collection.GetProperty("get").GetProperty("parameters");
            Assert.Contains(parameters.EnumerateArray(), parameter => parameter.GetProperty("name").GetString() == "page_size");
            var detail = paths.GetProperty($"/api/v1/{resource}/{{id}}");
            Assert.All(new[] { "get", "put", "delete" }, method => Assert.True(detail.TryGetProperty(method, out _)));
        }
    }
}
