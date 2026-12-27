using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Api.E2ETests.Features.Reports;

public sealed class ReportsTests(ApiFixture fixture) : ResourceTests(fixture)
{
    protected override string Path => "/api/v1/reports";

    protected override string LabelField => "details";

    protected override async Task<object> RequestAsync(HttpClient owner, string label)
    {
        var ct = TestContext.Current.CancellationToken;
        using var response = await owner.PostAsJsonAsync(
            "/api/v1/customers", new { name = "Ana", email = "ana@example.test", phoneNumber = "12345" }, ct);
        response.EnsureSuccessStatusCode();
        var customer = await response.Content.ReadFromJsonAsync<JsonElement>(ct);

        return new
        {
            customerId = customer.GetProperty("id").GetInt32(),
            date = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            details = label,
            isCompleted = false,
            isPaid = false,
            cost = 10
        };
    }

    [Theory]
    [InlineData("POST")]
    [InlineData("PUT")]
    public async Task Given_ForeignCustomer_When_SavingReport_Then_RejectsReference(string method)
    {
        // Given
        var ct = TestContext.Current.CancellationToken;
        using var owner = await Api.RegisterAsync();
        using var other = await Api.RegisterAsync();
        var location = await CreateAsync(owner);
        var target = method == "POST" ? new Uri(Path, UriKind.Relative) : location;
        using var request = new HttpRequestMessage(new HttpMethod(method), target);
        request.Content = JsonContent.Create(await RequestAsync(other, "Foreign"));

        // When
        using var response = await owner.SendAsync(request, ct);

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var saved = await owner.GetFromJsonAsync<JsonElement>(location, ct);
        Assert.Equal("Original", saved.GetProperty("details").GetString());
    }

    [Fact]
    public async Task Given_ReportsOfTwoCustomers_When_FilteringByCustomer_Then_ReturnsOnlyItsReports()
    {
        // Given
        var ct = TestContext.Current.CancellationToken;
        using var owner = await Api.RegisterAsync();
        await CreateAsync(owner);
        var location = await CreateAsync(owner);
        var expectedReport = await owner.GetFromJsonAsync<JsonElement>(location, ct);
        var customerId = expectedReport.GetProperty("customerId").GetInt32();

        // When
        var page = await owner.GetFromJsonAsync<JsonElement>($"{Path}?customerId={customerId}", ct);

        // Then
        Assert.Equal(1, page.GetProperty("totalCount").GetInt32());
        var report = Assert.Single(page.GetProperty("items").EnumerateArray());
        Assert.Equal(expectedReport.GetProperty("id").GetInt32(), report.GetProperty("id").GetInt32());
    }
}
