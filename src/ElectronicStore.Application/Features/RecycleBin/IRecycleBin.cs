using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Pagination;
using ElectronicStore.Application.Common.Results;

namespace ElectronicStore.Application.Features.RecycleBin;

/// <summary>The deleted records of one entity type.</summary>
internal interface IRecycleBin
{
    Task<PagedList<DeletedRecordResponse>> GetDeletedAsync(
        IAppDbContext db, IPagedQuery paging, CancellationToken cancellationToken);

    Task<Result> RestoreAsync(IAppDbContext db, int id, CancellationToken cancellationToken);
}
