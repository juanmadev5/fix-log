using FixLog.Api.Shared.Pagination;
using Microsoft.EntityFrameworkCore;

namespace FixLog.Api.Persistence;

public static class PagedQueryExtensions
{
    public static async Task<IReadOnlyList<TEntity>> ToPageAsync<TEntity>(
        this IOrderedQueryable<TEntity> query, PageRequest pageRequest, CancellationToken ct)
    {
        var offset = ((long)pageRequest.Page - 1) * pageRequest.PageSize;
        if (offset > int.MaxValue) return [];

        return await query.Skip((int)offset).Take(pageRequest.PageSize).ToListAsync(ct);
    }
}
