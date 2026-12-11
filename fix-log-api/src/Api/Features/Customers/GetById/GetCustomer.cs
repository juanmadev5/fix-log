using FixLog.Api.Persistence;
using FixLog.Api.Shared.Errors;
using Microsoft.EntityFrameworkCore;

namespace FixLog.Api.Features.Customers.GetById;

public sealed class GetCustomer(AppDbContext db)
{
    public async Task<GetCustomerResponse> ExecuteAsync(int id, int userId, CancellationToken ct)
    {
        var customer = await db.Customers.AsNoTracking().Include(customer => customer.Reports)
            .FirstOrDefaultAsync(customer => customer.Id == id && customer.UserId == userId, ct)
            ?? throw new NotFoundAppException("CUSTOMER_NOT_FOUND", $"Customer {id} was not found.");
        return GetCustomerResponse.From(customer);
    }
}
