namespace ElectronicStore.Application.Common.Pagination;

public interface IPagedQuery
{
    /// <summary>1-based page number.</summary>
    int Page { get; }

    int PageSize { get; }
}
