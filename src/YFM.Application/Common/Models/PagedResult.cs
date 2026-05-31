namespace YFM.Application.Common.Models;

/// <summary>分页结果</summary>
public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = [];
    public int Total { get; init; }
    public int PageIndex { get; init; }
    public int PageSize { get; init; }
    public int TotalPages => (int)Math.Ceiling(Total / (double)PageSize);

    public static PagedResult<T> Create(IReadOnlyList<T> items, int total, int pageIndex, int pageSize) =>
        new() { Items = items, Total = total, PageIndex = pageIndex, PageSize = pageSize };
}

/// <summary>分页查询参数</summary>
public class PageQuery
{
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 50;
    public string? Keyword { get; set; }
}
