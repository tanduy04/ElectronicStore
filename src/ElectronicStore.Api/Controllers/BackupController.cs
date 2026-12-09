using ElectronicStore.Application.Features.Backups.Commands.BackupDatabase;
using ElectronicStore.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

[Route("api/[controller]")]
[Authorize(Roles = RoleNames.Admin)]
public sealed class BackupController(ISender sender) : ApiController(sender)
{
    /// <summary>Backs the database up now; the uploader then copies the file off the server.</summary>
    [HttpPost("start")]
    public async Task<IActionResult> StartBackup(CancellationToken cancellationToken) =>
        Success(await Sender.Send(new BackupDatabaseCommand(), cancellationToken), "Backup created successfully.");
}
