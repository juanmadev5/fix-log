namespace Api.E2ETests.Features.Expenses;

public sealed class ExpensesTests(ApiFixture fixture) : ResourceTests(fixture)
{
    protected override string Path => "/api/v1/expenses";

    protected override string LabelField => "title";

    protected override Task<object> RequestAsync(HttpClient owner, string label) =>
        Task.FromResult<object>(new { title = label, details = "Travel", price = 12.5, quantity = 2 });
}
