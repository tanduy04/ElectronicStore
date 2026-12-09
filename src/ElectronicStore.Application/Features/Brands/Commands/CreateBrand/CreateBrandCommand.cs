using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Brands.Commands.CreateBrand;

public sealed record CreateBrandCommand(string? BrandName, bool IsActive, ImageUpload? Image) : IRequest<Result<int>>, ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> ICacheInvalidatingCommand.CacheTagsToInvalidate => [CacheTags.Brands, CacheTags.Products];
}
