using FixLog.Api.Features.Customers.Domain;
using FixLog.Api.Persistence;
using FixLog.Api.Shared.Pagination;
using Microsoft.EntityFrameworkCore;

namespace FixLog.Api.Features.Customers.Repositories;

public sealed class CustomerRepository(AppDbContext dbContext) : ICustomerRepository
{
    public Task<int> CountAsync(int userId, CancellationToken ct) =>
        dbContext.Customers.CountAsync(customer => customer.UserId == userId, ct);

    public Task<IReadOnlyList<Customer>> ListAsync(int userId, PageRequest pageRequest, CancellationToken ct) =>
        dbContext.Customers.AsNoTracking().Where(customer => customer.UserId == userId)
            .OrderBy(customer => customer.Id)
            .ToPageAsync(pageRequest, ct);

    public Task<Customer?> FindAsync(int customerId, int userId, CancellationToken ct) =>
        dbContext.Customers.FirstOrDefaultAsync(customer => customer.Id == customerId && customer.UserId == userId, ct);

    public Task AddAsync(Customer customer, CancellationToken ct)
    {
        dbContext.Customers.Add(customer);
        return dbContext.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(Customer customer, CancellationToken ct) => dbContext.SaveChangesAsync(ct);

    public async Task<bool> DeleteAsync(int customerId, int userId, CancellationToken ct)
    {
        var deletedCount = await dbContext.Customers
            .Where(customer => customer.Id == customerId && customer.UserId == userId)
            .ExecuteDeleteAsync(ct);

        return deletedCount > 0;
    }
}
