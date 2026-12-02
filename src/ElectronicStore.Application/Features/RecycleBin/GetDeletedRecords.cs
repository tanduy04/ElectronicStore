using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Pagination;
using ElectronicStore.Application.Common.Results;
using FluentValidation;
using MediatR;

namespace ElectronicStore.Application.Features.RecycleBin;

/// <summary>Deleted records of one bin, most recently deleted first.</summary>
public sealed record GetDeletedRecordsQuery(string Bin, int Page, int PageSize)
    : IRequest<Result<PagedList<DeletedRecordResponse>>>, IPagedQuery;

internal sealed class GetDeletedRecordsQueryValidator : AbstractValidator<GetDeletedRecordsQuery>
{
    public GetDeletedRecordsQueryValidator() => Include(new PagedQueryValidator());
}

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
