using FixLog.Api.Persistence;
using FixLog.Api.Shared.Errors;
using Microsoft.EntityFrameworkCore;

namespace FixLog.Api.Features.Customers.Delete;

public sealed class DeleteCustomer(AppDbContext db, ILogger<DeleteCustomer> logger)
{
    public async Task ExecuteAsync(int id, int userId, CancellationToken ct)
    {
        var deleted = await db.Customers.Where(customer => customer.Id == id && customer.UserId == userId).ExecuteDeleteAsync(ct);
        if (deleted == 0)
            throw new NotFoundAppException("CUSTOMER_NOT_FOUND", $"Customer {id} was not found.");
        logger.LogInformation("Customer {CustomerId} deleted for user {UserId}", id, userId);
    }
}
