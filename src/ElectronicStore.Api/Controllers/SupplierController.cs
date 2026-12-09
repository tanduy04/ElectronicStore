using ElectronicStore.Api.Dto;
using ElectronicStore.Application.Features.Suppliers.Commands.CreateSupplier;
using ElectronicStore.Application.Features.Suppliers.Commands.DeleteSupplier;
using ElectronicStore.Application.Features.Suppliers.Commands.UpdateSupplier;
using ElectronicStore.Application.Features.Suppliers.Queries.GetSupplierById;
using ElectronicStore.Application.Features.Suppliers.Queries.GetSuppliers;
using ElectronicStore.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

[Route("api/[controller]")]
public sealed class SupplierController(ISender sender) : ApiController(sender)
{
    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Success(await Sender.Send(new GetSuppliersQuery(), cancellationToken));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new GetSupplierByIdQuery(id), cancellationToken));

    [HttpPost]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Create([FromForm] SupplierDto dto, CancellationToken cancellationToken)
    {
        var command = new CreateSupplierCommand(dto.SupplierName, dto.SupplierPhone, dto.SupplierAddress);
        return FromResult(await Sender.Send(command, cancellationToken), "Supplier created successfully.");
    }

    [HttpPut("{id}")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Update(int id, [FromForm] SupplierDto dto, CancellationToken cancellationToken)
    {
        var command = new UpdateSupplierCommand(id, dto.SupplierName, dto.SupplierPhone, dto.SupplierAddress);
        return FromResult(await Sender.Send(command, cancellationToken), "Supplier updated successfully.");
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new DeleteSupplierCommand(id), cancellationToken), "Supplier deleted successfully.");
}
