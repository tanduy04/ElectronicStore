using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Common.Pagination;

public static class PagedListExtensions
{
    /// <summary>Counts and fetches one page in two queries. The query must already be ordered.</summary>
    public static async Task<PagedList<T>> ToPagedListAsync<T>(
        this IQueryable<T> query, IPagedQuery paging, CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((paging.Page - 1) * paging.PageSize)
            .Take(paging.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedList<T>(items, paging.Page, paging.PageSize, totalCount);
    }
}
