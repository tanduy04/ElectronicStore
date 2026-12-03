using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Pagination;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.RecycleBin.Queries.GetDeletedRecords;

internal sealed class GetDeletedRecordsQueryHandler(IAppDbContext db)
    : IRequestHandler<GetDeletedRecordsQuery, Result<PagedList<DeletedRecordResponse>>>
{
    public async Task<Result<PagedList<DeletedRecordResponse>>> Handle(
        GetDeletedRecordsQuery request, CancellationToken cancellationToken)
    {
        if (!RecycleBinCatalog.TryGet(request.Bin, out var bin))
            return RecycleBinErrors.UnknownBin;

        return await bin.GetDeletedAsync(db, request, cancellationToken);
    }
}
