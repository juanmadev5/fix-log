using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace FixLog.Tests.Features.Reports;

public sealed class ReportIntegrationTests(PostgresFixture database) : ResourceIntegrationTests(database)
{
    protected override string Path => "/api/v1/report";
    protected override string LabelField => "details";

    protected override async Task<object> RequestAsync(HttpClient owner, string label)
    {
        using var response = await owner.PostAsJsonAsync("/api/v1/customer",
            new { name = "Ana", email = "ana@example.test", phone_number = "12345" });
        response.EnsureSuccessStatusCode();
        var customer = await response.Content.ReadFromJsonAsync<JsonElement>();
        return new
        {
            customer_id = customer.GetProperty("id").GetInt32(),
            date = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            details = label,
            is_completed = false,
            is_paid = false,
            cost = 10
        };
    }

    [Theory]
    [InlineData("POST")]
    [InlineData("PUT")]
    public async Task Given_ForeignCustomer_When_SavingReport_Then_RejectsReference(string method)
    {
        // Given
        using var owner = await RegisterAsync();
        using var other = await RegisterAsync();
        using var original = await owner.PostAsJsonAsync(Path, await RequestAsync(owner, "Original"));
        original.EnsureSuccessStatusCode();
        using var request = new HttpRequestMessage(new HttpMethod(method),
            method == "POST" ? new Uri(Path, UriKind.Relative) : original.Headers.Location);
        request.Content = JsonContent.Create(await RequestAsync(other, "Foreign"));

        // When
        using var response = await owner.SendAsync(request);

        // Then
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var saved = await owner.GetFromJsonAsync<JsonElement>(original.Headers.Location);
        Assert.Equal("Original", saved.GetProperty("details").GetString());
    }
}
