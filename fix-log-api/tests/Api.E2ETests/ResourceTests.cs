using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Api.E2ETests;

public abstract class ResourceTests(ApiFixture fixture) : IClassFixture<ApiFixture>, IDisposable
{
    protected readonly WebApplicationFactory<Program> Api = fixture.CreateApi();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    protected abstract string Path { get; }

    protected abstract string LabelField { get; }

    protected abstract Task<object> RequestAsync(HttpClient owner, string label);

    protected async Task<Uri> CreateAsync(HttpClient owner)
    {
        using var response = await owner.PostAsJsonAsync(Path, await RequestAsync(owner, "Original"), Ct);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Assert.IsType<Uri>(response.Headers.Location);
    }

    [Fact]
    public async Task Given_ValidRequest_When_Creating_Then_LocationReturnsPersistedFields()
    {
        // Given
        using var owner = await Api.RegisterAsync();
        var request = await RequestAsync(owner, "Original");

        // When
        using var response = await owner.PostAsJsonAsync(Path, request, Ct);

        // Then
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var saved = await owner.GetFromJsonAsync<JsonElement>(Assert.IsType<Uri>(response.Headers.Location), Ct);
        Assert.Equal("Original", saved.GetProperty(LabelField).GetString());
        foreach (var property in JsonSerializer.SerializeToElement(request).EnumerateObject())
            Assert.True(JsonElement.DeepEquals(property.Value, saved.GetProperty(property.Name)), property.Name);
    }

    [Fact]
    public async Task Given_OwnedResource_When_Updating_Then_ChangesArePersisted()
    {
        // Given
        using var owner = await Api.RegisterAsync();
        var location = await CreateAsync(owner);
        var request = await RequestAsync(owner, "Updated");

        // When
        using var response = await owner.PutAsJsonAsync(location, request, Ct);

        // Then
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var saved = await owner.GetFromJsonAsync<JsonElement>(location, Ct);
        Assert.Equal("Updated", saved.GetProperty(LabelField).GetString());
    }

    [Fact]
    public async Task Given_OwnedResource_When_Deleting_Then_ResourceIsGone()
    {
        // Given
        using var owner = await Api.RegisterAsync();
        var location = await CreateAsync(owner);

        // When
        using var response = await owner.DeleteAsync(location, Ct);

        // Then
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var missing = await owner.GetAsync(location, Ct);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Theory]
    [InlineData("GET")]
    [InlineData("PUT")]
    [InlineData("DELETE")]
    public async Task Given_ResourceOwnedByAnotherUser_When_AccessingById_Then_ResourceIsHidden(string method)
    {
        // Given
        using var owner = await Api.RegisterAsync();
        using var other = await Api.RegisterAsync();
        var location = await CreateAsync(owner);
        using var request = new HttpRequestMessage(new HttpMethod(method), location);
        if (method == "PUT")
            request.Content = JsonContent.Create(await RequestAsync(other, "Changed"));

        // When
        using var response = await other.SendAsync(request, Ct);

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var saved = await owner.GetFromJsonAsync<JsonElement>(location, Ct);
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
        using var owner = await Api.RegisterAsync();
        using var other = await Api.RegisterAsync();
        await CreateAsync(owner);
        await CreateAsync(other);

        // When
        var listing = await owner.GetFromJsonAsync<JsonElement>($"{Path}?page={page}&pageSize={size}", Ct);

        // Then
        Assert.Equal(expectedPage, listing.GetProperty("page").GetInt32());
        Assert.Equal(expectedSize, listing.GetProperty("pageSize").GetInt32());
        Assert.Equal(1, listing.GetProperty("totalCount").GetInt32());
        Assert.Equal(expectedItems, listing.GetProperty("items").GetArrayLength());
    }

    public void Dispose() => Api.Dispose();
}
