using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Products.Commands.UpdateProduct;

/// <summary>
/// Updates the product. A new main image replaces the current one; new sub images replace all
/// current sub images. Images that are not sent stay as they are.
/// </summary>
public sealed record UpdateProductCommand(
    int ProductId,
    string? ProductName,
    string? Description,
    int Maintenance,
    decimal CostPrice,
    decimal OriginalPrice,
    decimal SellPrice,
    int StockQuantity,
    int CategoryId,
    int BrandId,
    int SupplierId,
    int ManufactureYear,
    bool IsActive,
    ImageUpload? MainImage,
    IReadOnlyList<ImageUpload> SubImages) : IRequest<Result>, IProductInput, ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> ICacheInvalidatingCommand.CacheTagsToInvalidate => [CacheTags.Products, CacheTags.Brands];
}
