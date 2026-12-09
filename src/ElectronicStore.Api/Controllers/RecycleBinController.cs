using ElectronicStore.Application.Features.RecycleBin.Commands.RestoreDeletedRecord;
using ElectronicStore.Application.Features.RecycleBin.Queries.GetDeletedRecords;
using ElectronicStore.Application.Features.RecycleBin.Queries.GetRecycleBins;
using ElectronicStore.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

[Route("api/recycle-bin")]
[Authorize(Roles = RoleNames.Admin)]
public sealed class RecycleBinController(ISender sender) : ApiController(sender)
{
    /// <summary>The bin names, one per kind of record that can be deleted.</summary>
    [HttpGet]
    public async Task<IActionResult> GetBins(CancellationToken cancellationToken) =>
        Success(await Sender.Send(new GetRecycleBinsQuery(), cancellationToken));

    [HttpGet("{bin}")]
    public async Task<IActionResult> GetDeleted(
        string bin, int page = 1, int pageSize = DefaultPageSize, CancellationToken cancellationToken = default) =>
        FromResult(await Sender.Send(new GetDeletedRecordsQuery(bin, page, pageSize), cancellationToken));

    [HttpPost("{bin}/{id:int}/restore")]
    public async Task<IActionResult> Restore(string bin, int id, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new RestoreDeletedRecordCommand(bin, id), cancellationToken), "Record restored successfully.");
}
