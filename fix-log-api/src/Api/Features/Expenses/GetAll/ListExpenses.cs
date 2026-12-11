using FixLog.Api.Persistence;
using FixLog.Api.Shared.Pagination;
using Microsoft.EntityFrameworkCore;

namespace FixLog.Api.Features.Expenses.GetAll;

public sealed class ListExpenses(AppDbContext db)
{
    public async Task<PagedResult<ListExpensesResponse>> ExecuteAsync(int userId, int page, int pageSize, CancellationToken ct)
    {
        (page, pageSize) = PaginationDefaults.Normalize(page, pageSize);
        var query = db.Expenses.AsNoTracking().Where(expense => expense.UserId == userId);
        var totalCount = await query.CountAsync(ct);
        var offset = ((long)page - 1) * pageSize;
        if (offset >= totalCount)
            return new([], page, pageSize, totalCount);
        var items = await query
            .OrderBy(expense => expense.Id)
            .Skip((int)offset)
            .Take(pageSize)
            .ToListAsync(ct);
        return new(items.Select(ListExpensesResponse.From).ToList(), page, pageSize, totalCount);
    }
}
