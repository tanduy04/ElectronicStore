using ElectronicStore.Api.Dto;
using ElectronicStore.Application.Features.FlashSales.Commands.AddFlashSaleItem;
using ElectronicStore.Application.Features.FlashSales.Commands.CreateFlashSale;
using ElectronicStore.Application.Features.FlashSales.Commands.DeleteFlashSale;
using ElectronicStore.Application.Features.FlashSales.Commands.DeleteFlashSaleItem;
using ElectronicStore.Application.Features.FlashSales.Queries.GetFlashSaleById;
using ElectronicStore.Application.Features.FlashSales.Queries.GetFlashSalePrice;
using ElectronicStore.Application.Features.FlashSales.Queries.GetFlashSales;
using ElectronicStore.Application.Features.FlashSales.Queries.GetUpcomingFlashSales;
using ElectronicStore.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

[Route("api/[controller]")]
public sealed class FlashSaleController(ISender sender) : ApiController(sender)
{
    private const string CreatedMessage = "Flash sale saved successfully.";
    private const string DeletedMessage = "Flash sale deleted successfully.";

    [HttpGet("get-all")]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Success(await Sender.Send(new GetFlashSalesQuery(), cancellationToken));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetFlashSaleById(int id, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new GetFlashSaleByIdQuery(id), cancellationToken));

    [HttpGet("get-flashsale-today-and-tomorrow")]
    public async Task<IActionResult> GetFlashSaleTodayAndTomorrow(CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new GetUpcomingFlashSalesQuery(), cancellationToken));

    [HttpGet("get-price-flashsale")]
    public async Task<IActionResult> GetPrice(int productId, int quantity, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new GetFlashSalePriceQuery(productId, quantity), cancellationToken));

    [HttpPost]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> CreateFlashSale(
        [FromBody] CreateFlashSaleCommand command, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(command, cancellationToken), CreatedMessage);

    [HttpPost("add-flashsaleItem")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> AddFlashSaleItem(
        [FromBody] AddFlashSaleItemCommand command, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(command, cancellationToken), CreatedMessage);

    [HttpPut]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Edit(int id, [FromBody] FlashSaleEditDto dto, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(dto.ToCommand(id), cancellationToken), "Flash sale updated successfully.");

    [HttpPut("edit-flashsale-item")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> EditFlashSaleItem(
        int id, [FromBody] FlashSaleItemDto dto, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(dto.ToCommand(id), cancellationToken), CreatedMessage);

    [HttpDelete]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new DeleteFlashSaleCommand(id), cancellationToken), DeletedMessage);

    [HttpDelete("delete-flashsale-item")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> DeleteFlashSaleItem(int id, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new DeleteFlashSaleItemCommand(id), cancellationToken), DeletedMessage);
}
