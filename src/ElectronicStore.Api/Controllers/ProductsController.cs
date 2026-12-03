using ElectronicStore.Api.Dto;
using ElectronicStore.Application.Features.Products.Commands.DeleteProduct;
using ElectronicStore.Application.Features.Products.Queries.GetProductById;
using ElectronicStore.Application.Features.Products.Queries.GetProducts;
using ElectronicStore.Application.Features.Products.Queries.GetProductStock;
using ElectronicStore.Application.Features.Products.Queries.SearchProducts;
using ElectronicStore.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

[Route("api/[controller]")]
public sealed class ProductsController(ISender sender) : ApiController(sender)
{
    private const int ProductPageSize = 12;

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll(
        int? categoryId,
        int? brandId,
        string? sortBy,
        string? sortOrder,
        int pageNumber = 1,
        int pageSize = ProductPageSize,
        CancellationToken cancellationToken = default) =>
        Ok(await Sender.Send(
            new GetProductsQuery(categoryId, brandId, null, sortBy, sortOrder, pageNumber, pageSize), cancellationToken));

    [HttpGet("Search")]
    public async Task<IActionResult> Search(
        string? search,
        string? sortBy,
        string? sortOrder,
        int pageNumber = 1,
        int pageSize = ProductPageSize,
        CancellationToken cancellationToken = default) =>
        Ok(await Sender.Send(
            new SearchProductsQuery(search, sortBy, sortOrder, pageNumber, pageSize), cancellationToken));

    [HttpGet("FilterBySupllierID{id}")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> GetBySupplier(
        int id,
        string? sortBy,
        string? sortOrder,
        int pageNumber = 1,
        int pageSize = ProductPageSize,
        CancellationToken cancellationToken = default) =>
        Ok(await Sender.Send(
            new GetProductsQuery(null, null, id, sortBy, sortOrder, pageNumber, pageSize), cancellationToken));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new GetProductByIdQuery(id), cancellationToken));

    [HttpGet("getStockQuantity/{id}")]
    public async Task<IActionResult> GetStockQuantity(int id, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new GetProductStockQuery(id), cancellationToken));

    [HttpPost]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Create([FromForm] ProductDto dto, CancellationToken cancellationToken) =>
        FromResult(
            await Sender.Send(dto.ToCreateCommand(), cancellationToken),
            productId => new { productId, message = "Product created successfully" });

    [HttpPut("{id}")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Update(int id, [FromForm] ProductDto dto, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(dto.ToUpdateCommand(id), cancellationToken), "Product updated successfully.");

    [HttpDelete("{id}")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new DeleteProductCommand(id), cancellationToken), "Product deleted successfully.");
}
