using ElectronicStore.Api.Common;
using ElectronicStore.Api.Dto;
using ElectronicStore.Application.Features.Brands.Commands.CreateBrand;
using ElectronicStore.Application.Features.Brands.Commands.DeleteBrand;
using ElectronicStore.Application.Features.Brands.Commands.UpdateBrand;
using ElectronicStore.Application.Features.Brands.Queries.GetBrandById;
using ElectronicStore.Application.Features.Brands.Queries.GetBrands;
using ElectronicStore.Application.Features.Brands.Queries.SearchBrands;
using ElectronicStore.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

[Route("api/[controller]")]
public sealed class BrandsController(ISender sender) : ApiController(sender)
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Success(await Sender.Send(new GetBrandsQuery(), cancellationToken));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new GetBrandByIdQuery(id), cancellationToken));

    /// <summary>Brands with products in the category; 0 returns every brand.</summary>
    [HttpGet("get-by-categoryId/{id}")]
    public async Task<IActionResult> GetByCategory(int id, CancellationToken cancellationToken) =>
        Success(await Sender.Send(new GetBrandsQuery(id == 0 ? null : id), cancellationToken));

    [HttpGet("search")]
    public async Task<IActionResult> Search(string? name, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new SearchBrandsQuery(name), cancellationToken));

    [HttpPost]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Create([FromForm] BrandDto dto, CancellationToken cancellationToken)
    {
        var command = new CreateBrandCommand(dto.BrandName, dto.IsActive, dto.BrandImage.ToImageUpload());
        return FromResult(await Sender.Send(command, cancellationToken), "Brand created successfully.");
    }

    [HttpPut("{id}")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Update(int id, [FromForm] BrandDto dto, CancellationToken cancellationToken)
    {
        var command = new UpdateBrandCommand(id, dto.BrandName, dto.IsActive, dto.BrandImage.ToImageUpload());
        return FromResult(await Sender.Send(command, cancellationToken), "Brand updated successfully.");
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new DeleteBrandCommand(id), cancellationToken), "Brand deleted successfully.");
}
