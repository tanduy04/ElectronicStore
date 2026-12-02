using System.Text.Json;
using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Pagination;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.AuditLogs;

/// <summary>Change history, newest first. Every filter is optional.</summary>
public sealed record GetAuditLogsQuery(
    string? EntityName,
    string? EntityId,
    int? UserId,
    int Page,
    int PageSize) : IRequest<Result<PagedList<AuditLogResponse>>>, IPagedQuery;

internal sealed class GetAuditLogsQueryValidator : AbstractValidator<GetAuditLogsQuery>
{
    public GetAuditLogsQueryValidator()
    {
        Include(new PagedQueryValidator());
        RuleFor(q => q.EntityId).Empty()
            .When(q => string.IsNullOrWhiteSpace(q.EntityName))
            .WithMessage("'Entity Id' needs 'Entity Name'.");
    }
}

public sealed record AuditLogResponse(
    long Id,
    DateTime TimestampUtc,
    AuditAction Action,
    string EntityName,
    string EntityId,
    int? UserId,
    string? Username,
    JsonElement? OldValues,
    JsonElement? NewValues,
    JsonElement? ChangedColumns,
    string? IpAddress,
    string? TraceId);

internal sealed class GetAuditLogsQueryHandler(IAppDbContext db)
    : IRequestHandler<GetAuditLogsQuery, Result<PagedList<AuditLogResponse>>>
{
    public async Task<Result<PagedList<AuditLogResponse>>> Handle(
        GetAuditLogsQuery request, CancellationToken cancellationToken)
    {
        var rows =
            from log in Filter(db.AuditLogs.AsNoTracking(), request)
            join account in db.Accounts on log.UserId equals (int?)account.AccountId into accounts
            from account in accounts.DefaultIfEmpty()
            orderby log.TimestampUtc descending, log.AuditLogId descending
            select new AuditLogRow(
                log.AuditLogId,
                log.TimestampUtc,
                log.Action,
                log.EntityName,
                log.EntityId,
                log.UserId,
                account == null ? null : account.Username,
                log.OldValues,
                log.NewValues,
                log.ChangedColumns,
                log.IpAddress,
                log.TraceId);

        var page = await rows.ToPagedListAsync(request, cancellationToken);

        return page.Map(ToResponse);
    }

    private static IQueryable<AuditLog> Filter(IQueryable<AuditLog> logs, GetAuditLogsQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.EntityName))
            logs = logs.Where(log => log.EntityName == request.EntityName);

        if (!string.IsNullOrWhiteSpace(request.EntityId))
            logs = logs.Where(log => log.EntityId == request.EntityId);

        if (request.UserId is { } userId)
            logs = logs.Where(log => log.UserId == userId);

        return logs;
    }

    private static AuditLogResponse ToResponse(AuditLogRow row) => new(
        row.Id,
        row.TimestampUtc,
        row.Action,
        row.EntityName,
        row.EntityId,
        row.UserId,
        row.Username,
        ParseJson(row.OldValues),
        ParseJson(row.NewValues),
        ParseJson(row.ChangedColumns),
        row.IpAddress,
        row.TraceId);

    private static JsonElement? ParseJson(string? json) =>
        json is null ? null : JsonSerializer.Deserialize<JsonElement>(json);

    /// <summary>The stored shape: values are still JSON text until the page is in memory.</summary>
    private sealed record AuditLogRow(
        long Id,
        DateTime TimestampUtc,
        AuditAction Action,
        string EntityName,
        string EntityId,
        int? UserId,
        string? Username,
        string? OldValues,
        string? NewValues,
        string? ChangedColumns,
        string? IpAddress,
        string? TraceId);
}
