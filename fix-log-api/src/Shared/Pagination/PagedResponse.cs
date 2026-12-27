using FixLog.Api.Shared.Logging;

namespace FixLog.Api.Shared.Pagination;

public sealed record PagedResponse<TItem>(IReadOnlyList<TItem> Items, int Page, int PageSize, int TotalCount) : ILoggable
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);

    public IReadOnlyDictionary<string, object?> ToLogFields() => new Dictionary<string, object?>
    {
        [nameof(Page)] = Page,
        [nameof(PageSize)] = PageSize,
        [nameof(TotalCount)] = TotalCount
    };
}
