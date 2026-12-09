using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Categories.Commands.UpdateCategory;

/// <summary>Updates name and status; the picture is replaced only when a new one is sent.</summary>
public sealed record UpdateCategoryCommand(int CategoryId, string? CategoryName, bool IsActive, ImageUpload? Image)
    : IRequest<Result>, ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> ICacheInvalidatingCommand.CacheTagsToInvalidate => [CacheTags.Categories, CacheTags.Brands, CacheTags.Products];
}
