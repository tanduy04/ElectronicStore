using ElectronicStore.Application.Features.AuditLogs.Queries.GetAuditLogs;
using ElectronicStore.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

[Route("api/audit-logs")]
[Authorize(Roles = RoleNames.Admin)]
public sealed class AuditLogsController(ISender sender) : ApiController(sender)
{
    /// <summary>Change history, newest first. Filter by record (entityName + entityId) or by user.</summary>
    [HttpGet]
    public async Task<IActionResult> Get(
        string? entityName,
        string? entityId,
        int? userId,
        int page = 1,
        int pageSize = DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAuditLogsQuery(entityName, entityId, userId, page, pageSize);
        return FromResult(await Sender.Send(query, cancellationToken));
    }
}
