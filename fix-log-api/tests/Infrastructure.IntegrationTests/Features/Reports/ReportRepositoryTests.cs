using FixLog.Api.Features.Customers.Domain;
using FixLog.Api.Features.Reports.Domain;
using FixLog.Api.Features.Reports.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.IntegrationTests.Features.Reports;

public sealed class ReportRepositoryTests(DatabaseFixture database) : IClassFixture<DatabaseFixture>
{
    [Fact]
    public async Task Given_CustomerDeletedMeanwhile_When_AddingReport_Then_RejectsItAsMissingCustomer()
    {
        // Given
        const int deletedCustomerId = 999_999;
        var ct = TestContext.Current.CancellationToken;
        var owner = await database.AddUserAsync();
        await using var operationContext = database.CreateDbContext();
        var repository = new ReportRepository(operationContext);

        // When
        var act = () => repository.AddAsync(ReportOf(owner.Id, deletedCustomerId), ct);

        // Then
        await Assert.ThrowsAsync<CustomerNotFoundException>(act);
        await using var assertionContext = database.CreateDbContext();
        Assert.False(await assertionContext.Reports.AnyAsync(report => report.UserId == owner.Id, ct));
    }

    [Fact]
    public async Task Given_CustomerWithReports_When_DeletingCustomer_Then_DeletesItsReports()
    {
        // Given
        var ct = TestContext.Current.CancellationToken;
        var owner = await database.AddUserAsync();
        var customer = new Customer { UserId = owner.Id, Name = "Ana", Email = "ana@example.test", PhoneNumber = "12345" };
        await using var operationContext = database.CreateDbContext();
        operationContext.Customers.Add(customer);
        await operationContext.SaveChangesAsync(ct);
        await new ReportRepository(operationContext).AddAsync(ReportOf(owner.Id, customer.Id), ct);

        // When
        await operationContext.Customers.Where(saved => saved.Id == customer.Id).ExecuteDeleteAsync(ct);

        // Then
        await using var assertionContext = database.CreateDbContext();
        Assert.False(await assertionContext.Reports.AnyAsync(report => report.UserId == owner.Id, ct));
    }

    private static Report ReportOf(int userId, int customerId) => new()
    {
        UserId = userId,
        CustomerId = customerId,
        Date = DateTime.UtcNow,
        Details = "Repair",
        IsCompleted = false,
        IsPaid = false,
        Cost = 10
    };
}
