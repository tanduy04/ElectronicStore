using ElectronicStore.Api.Common;
using ElectronicStore.Api.Dto;
using ElectronicStore.Application.Features.Categories.Commands.CreateCategory;
using ElectronicStore.Application.Features.Categories.Commands.DeleteCategory;
using ElectronicStore.Application.Features.Categories.Commands.UpdateCategory;
using ElectronicStore.Application.Features.Categories.Queries.GetCategories;
using ElectronicStore.Application.Features.Categories.Queries.GetCategoryById;
using ElectronicStore.Application.Features.Categories.Queries.SearchCategories;
using ElectronicStore.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

[Route("api/[controller]")]
public sealed class CategoriesController(ISender sender) : ApiController(sender)
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Success(await Sender.Send(new GetCategoriesQuery(), cancellationToken));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new GetCategoryByIdQuery(id), cancellationToken));

    [HttpGet("search")]
    public async Task<IActionResult> Search(string? name, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new SearchCategoriesQuery(name), cancellationToken));

    [HttpPost]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Create([FromForm] CategoryDto dto, CancellationToken cancellationToken)
    {
        var command = new CreateCategoryCommand(dto.CategoryName, dto.IsActive, dto.CategoryImage.ToImageUpload());
        return FromResult(await Sender.Send(command, cancellationToken), "Category created successfully.");
    }

    [HttpPut("{id}")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Update(int id, [FromForm] CategoryDto dto, CancellationToken cancellationToken)
    {
        var command = new UpdateCategoryCommand(id, dto.CategoryName, dto.IsActive, dto.CategoryImage.ToImageUpload());
        return FromResult(await Sender.Send(command, cancellationToken), "Category updated successfully.");
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        FromResult(
            await Sender.Send(new DeleteCategoryCommand(id), cancellationToken), "Category deleted successfully.");
}
