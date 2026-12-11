using FixLog.Api.Persistence;
using FixLog.Api.Shared.Pagination;
using Microsoft.EntityFrameworkCore;

namespace FixLog.Api.Features.Reports.GetAll;

public sealed class ListReports(AppDbContext db)
{
    public async Task<PagedResult<ListReportsResponse>> ExecuteAsync(int userId, int page, int pageSize, CancellationToken ct)
    {
        (page, pageSize) = PaginationDefaults.Normalize(page, pageSize);
        var query = db.Reports.AsNoTracking().Where(report => report.UserId == userId);
        var totalCount = await query.CountAsync(ct);
        var offset = ((long)page - 1) * pageSize;
        if (offset >= totalCount)
            return new([], page, pageSize, totalCount);
        var items = await query
            .OrderBy(report => report.Id)
            .Skip((int)offset)
            .Take(pageSize)
            .ToListAsync(ct);
        return new(items.Select(ListReportsResponse.From).ToList(), page, pageSize, totalCount);
    }
}
