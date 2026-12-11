using FixLog.Api.Persistence;
using FixLog.Api.Shared.Errors;
using Microsoft.EntityFrameworkCore;

namespace FixLog.Api.Features.Customers;

internal static class CustomerOwnership
{
    public static async Task EnsureCustomerOwnedAsync(this AppDbContext db, int customerId, int userId, CancellationToken ct)
    {
        if (!await db.Customers.AnyAsync(customer => customer.Id == customerId && customer.UserId == userId, ct))
            throw new NotFoundAppException("CUSTOMER_NOT_FOUND", $"Customer {customerId} was not found.");
    }
}
