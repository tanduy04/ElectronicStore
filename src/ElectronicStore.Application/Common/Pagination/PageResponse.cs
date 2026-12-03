namespace ElectronicStore.Application.Common.Pagination;

/// <summary>One page of results, in the shape the clients already read.</summary>
public sealed record PageResponse<T>(int TotalItems, int PageNumber, int PageSize, int TotalPages, IReadOnlyList<T> Data)
{
    public static PageResponse<T> From(PagedList<T> page) =>
        new(page.TotalCount, page.Page, page.PageSize, page.TotalPages, page.Items);
}
