using System.Text.Json;
using ElectronicStore.Domain.Enums;

namespace ElectronicStore.Application.Features.AuditLogs.Queries.GetAuditLogs;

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
