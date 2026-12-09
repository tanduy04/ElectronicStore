using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Brands.Commands.DeleteBrand;

/// <summary>Soft delete; the logo is kept so the brand can be restored.</summary>
public sealed record DeleteBrandCommand(int BrandId) : IRequest<Result>, ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> ICacheInvalidatingCommand.CacheTagsToInvalidate => [CacheTags.Brands, CacheTags.Products];
}
