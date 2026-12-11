namespace FixLog.Tests.Features.Expenses;

public sealed class ExpenseIntegrationTests(PostgresFixture database) : ResourceIntegrationTests(database)
{
    protected override string Path => "/api/v1/expense";
    protected override string LabelField => "title";

    protected override Task<object> RequestAsync(HttpClient owner, string label) =>
        Task.FromResult<object>(new { title = label, details = "Travel", price = 12.5, quantity = 2 });
}
