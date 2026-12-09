using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Brands.Commands.UpdateBrand;

/// <summary>Updates name and status; the logo is replaced only when a new one is sent.</summary>
public sealed record UpdateBrandCommand(int BrandId, string? BrandName, bool IsActive, ImageUpload? Image)
    : IRequest<Result>, ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> ICacheInvalidatingCommand.CacheTagsToInvalidate => [CacheTags.Brands, CacheTags.Products];
}
