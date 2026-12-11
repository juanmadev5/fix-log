using FixLog.Api.Persistence;
using FixLog.Api.Shared.Pagination;
using Microsoft.EntityFrameworkCore;

namespace FixLog.Api.Features.Customers.GetAll;

public sealed class ListCustomers(AppDbContext db)
{
    public async Task<PagedResult<ListCustomersResponse>> ExecuteAsync(int userId, int page, int pageSize, CancellationToken ct)
    {
        (page, pageSize) = PaginationDefaults.Normalize(page, pageSize);
        var query = db.Customers.AsNoTracking().Where(customer => customer.UserId == userId);
        var totalCount = await query.CountAsync(ct);
        var offset = ((long)page - 1) * pageSize;
        if (offset >= totalCount)
            return new([], page, pageSize, totalCount);
        var items = await query.Include(customer => customer.Reports)
            .OrderBy(customer => customer.Id)
            .Skip((int)offset)
            .Take(pageSize)
            .ToListAsync(ct);
        return new(items.Select(ListCustomersResponse.From).ToList(), page, pageSize, totalCount);
    }
}
