using ElectronicStore.Application.Common;
using ElectronicStore.Application.Features.Imports.Commands.ChangeImportStatus;
using ElectronicStore.Application.Features.Imports.Commands.CreateImport;
using ElectronicStore.Application.Features.Imports.Commands.PayImport;
using ElectronicStore.Application.Features.Imports.Queries.GetImportByCode;
using ElectronicStore.Application.Features.Imports.Queries.GetImports;
using ElectronicStore.Domain.Constants;
using ElectronicStore.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

[Route("api/[controller]")]
[Authorize(Roles = RoleNames.Staff)]
public sealed class ImportController(ISender sender) : ApiController(sender)
{
    private const string StatusUpdated = "Import status updated successfully.";

    [HttpGet("getall")]
    public async Task<IActionResult> GetAllImports(CancellationToken cancellationToken) =>
        Success(await Sender.Send(new GetImportsQuery(), cancellationToken));

    [HttpGet("{importCode}")]
    public async Task<IActionResult> GetByImportCode(string importCode, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new GetImportByCodeQuery(importCode), cancellationToken));

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateImportCommand command, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(command, cancellationToken), "Import created successfully.");

    /// <summary>Only the exact names "Delivered" and "Cancelled" are accepted.</summary>
    [HttpPut("update-status")]
    public async Task<IActionResult> UpdateStatus(
        [FromForm] int importId, [FromForm] string? status, CancellationToken cancellationToken)
    {
        ImportStatus? newStatus = EnumName.TryParse<ImportStatus>(status, out var parsed) ? parsed : null;
        return FromResult(await Sender.Send(new ChangeImportStatusCommand(importId, newStatus), cancellationToken),
            StatusUpdated);
    }

    [HttpPut("update-payment")]
    public async Task<IActionResult> UpdatePayment(int importId, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new PayImportCommand(importId), cancellationToken), StatusUpdated);
}
