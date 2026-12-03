using ElectronicStore.Api.Dto;
using ElectronicStore.Application.Features.Vouchers.Commands.DeleteVoucher;
using ElectronicStore.Application.Features.Vouchers.Queries.GetVoucherById;
using ElectronicStore.Application.Features.Vouchers.Queries.GetVouchers;
using ElectronicStore.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

[Route("api/[controller]")]
[Authorize(Roles = RoleNames.Staff)]
public sealed class VoucherController(ISender sender) : ApiController(sender)
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Ok(await Sender.Send(new GetVouchersQuery(), cancellationToken));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new GetVoucherByIdQuery(id), cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] VoucherDto dto, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(dto.ToCreateCommand(), cancellationToken), "Created successfully");

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] VoucherDto dto, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(dto.ToUpdateCommand(id), cancellationToken));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new DeleteVoucherCommand(id), cancellationToken), "Delete susscess");
}
