using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Products.Commands.DeleteProduct;

/// <summary>
/// Soft delete, refused once the product is in a cart or an order. Images and their files are
/// kept for a restore, so they must not be loaded here: removing the product would delete them.
/// </summary>
public sealed record DeleteProductCommand(int ProductId) : IRequest<Result>, ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> ICacheInvalidatingCommand.CacheTagsToInvalidate => [CacheTags.Products, CacheTags.Brands];
}
