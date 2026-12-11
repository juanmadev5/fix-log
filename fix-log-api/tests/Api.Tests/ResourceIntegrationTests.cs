using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FixLog.Tests;

public abstract class ResourceIntegrationTests(PostgresFixture database) : IClassFixture<PostgresFixture>, IDisposable
{
    protected readonly WebApplicationFactory<Program> Api = database.CreateApi();
    protected abstract string Path { get; }
    protected abstract Task<object> RequestAsync(HttpClient owner, string label);
    protected abstract string LabelField { get; }

    protected async Task<HttpClient> RegisterAsync()
    {
        var client = Api.CreateClient();
        using var registration = await client.PostAsJsonAsync("/api/v1/auth/register",
            new { email = $"{Guid.NewGuid():N}@example.test", password = "Password123!" });
        registration.EnsureSuccessStatusCode();
        var account = await registration.Content.ReadFromJsonAsync<JsonElement>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", account.GetProperty("token").GetString());
        return client;
    }

    private async Task<Uri> CreateAsync(HttpClient owner)
    {
        using var response = await owner.PostAsJsonAsync(Path, await RequestAsync(owner, "Original"));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Assert.IsType<Uri>(response.Headers.Location);
    }

    [Fact]
    public async Task Given_ValidRequest_When_Creating_Then_LocationReturnsPersistedFields()
    {
        // Given
        using var owner = await RegisterAsync();
        var request = await RequestAsync(owner, "Original");

        // When
        using var response = await owner.PostAsJsonAsync(Path, request);

        // Then
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var saved = await owner.GetFromJsonAsync<JsonElement>(Assert.IsType<Uri>(response.Headers.Location));
        Assert.Equal("Original", saved.GetProperty(LabelField).GetString());
        foreach (var property in JsonSerializer.SerializeToElement(request).EnumerateObject())
            Assert.True(JsonElement.DeepEquals(property.Value, saved.GetProperty(property.Name)), property.Name);
    }

    [Fact]
    public async Task Given_OwnedResource_When_Updating_Then_ChangesArePersisted()
    {
        // Given
        using var owner = await RegisterAsync();
        var location = await CreateAsync(owner);
        var request = await RequestAsync(owner, "Updated");

        // When
        using var response = await owner.PutAsJsonAsync(location, request);

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var saved = await owner.GetFromJsonAsync<JsonElement>(location);
        Assert.Equal("Updated", saved.GetProperty(LabelField).GetString());
    }

    [Fact]
    public async Task Given_OwnedResource_When_Deleting_Then_ResourceIsGone()
    {
        // Given
        using var owner = await RegisterAsync();
        var location = await CreateAsync(owner);

        // When
        using var response = await owner.DeleteAsync(location);

        // Then
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var missing = await owner.GetAsync(location);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Theory]
    [InlineData("GET")]
    [InlineData("PUT")]
    [InlineData("DELETE")]
    public async Task Given_ResourceOwnedByAnotherUser_When_AccessingById_Then_ResourceIsHidden(string method)
    {
        // Given
        using var owner = await RegisterAsync();
        using var other = await RegisterAsync();
        var location = await CreateAsync(owner);
        using var request = new HttpRequestMessage(new HttpMethod(method), location);
        if (method == "PUT")
            request.Content = JsonContent.Create(await RequestAsync(other, "Changed"));

        // When
        using var response = await other.SendAsync(request);

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var saved = await owner.GetFromJsonAsync<JsonElement>(location);
        Assert.Equal("Original", saved.GetProperty(LabelField).GetString());
    }

    [Theory]
    [InlineData(0, 200, 1, 100, 1)]
    [InlineData(2, 1, 2, 1, 0)]
    [InlineData(int.MaxValue, 100, int.MaxValue, 100, 0)]
    public async Task Given_TwoOwners_When_Listing_Then_PaginatesOnlyOwnedResources(
        int page, int size, int expectedPage, int expectedSize, int expectedItems)
    {
        // Given
        using var owner = await RegisterAsync();
        using var other = await RegisterAsync();
        await CreateAsync(owner);
        await CreateAsync(other);

        // When
        var result = await owner.GetFromJsonAsync<JsonElement>($"{Path}?page={page}&page_size={size}");

        // Then
        Assert.Equal(expectedPage, result.GetProperty("page").GetInt32());
        Assert.Equal(expectedSize, result.GetProperty("page_size").GetInt32());
        Assert.Equal(1, result.GetProperty("total_count").GetInt32());
        Assert.Equal(expectedItems, result.GetProperty("items").GetArrayLength());
    }

    public void Dispose() => Api.Dispose();
}
