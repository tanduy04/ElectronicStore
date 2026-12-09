using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Categories.Commands.CreateCategory;

public sealed record CreateCategoryCommand(string? CategoryName, bool IsActive, ImageUpload? Image)
    : IRequest<Result<int>>, ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> ICacheInvalidatingCommand.CacheTagsToInvalidate => [CacheTags.Categories, CacheTags.Brands, CacheTags.Products];
}
