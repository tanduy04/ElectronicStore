using ElectronicStore.Application.Common.Pagination;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.AuditLogs.Queries.GetAuditLogs;

/// <summary>Change history, newest first. Every filter is optional.</summary>
public sealed record GetAuditLogsQuery(
    string? EntityName,
    string? EntityId,
    int? UserId,
    int Page,
    int PageSize) : IRequest<Result<PagedList<AuditLogResponse>>>, IPagedQuery;
