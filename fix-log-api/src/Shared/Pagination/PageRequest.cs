using Microsoft.AspNetCore.Mvc;

namespace FixLog.Api.Shared.Pagination;

/// <summary>Page requested by the client, always within the allowed limits.</summary>
public sealed record PageRequest
{
    public const string PageQueryName = "page";
    public const string PageSizeQueryName = "pageSize";
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;

    private readonly int _page = DefaultPage;
    private readonly int _pageSize = DefaultPageSize;

    /// <summary>1-based page number. Defaults to 1.</summary>
    [FromQuery(Name = PageQueryName)]
    public int Page
    {
        get => _page;
        init => _page = Math.Max(DefaultPage, value);
    }

    /// <summary>Items per page, up to 100. Defaults to 20.</summary>
    [FromQuery(Name = PageSizeQueryName)]
    public int PageSize
    {
        get => _pageSize;
        init => _pageSize = Math.Clamp(value, 1, MaxPageSize);
    }
}
