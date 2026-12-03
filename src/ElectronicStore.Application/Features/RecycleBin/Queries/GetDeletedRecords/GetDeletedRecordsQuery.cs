using ElectronicStore.Application.Common.Pagination;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.RecycleBin.Queries.GetDeletedRecords;

/// <summary>Deleted records of one bin, most recently deleted first.</summary>
public sealed record GetDeletedRecordsQuery(string Bin, int Page, int PageSize)
    : IRequest<Result<PagedList<DeletedRecordResponse>>>, IPagedQuery;
