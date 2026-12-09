using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Products.Commands.CreateProduct;

public sealed record CreateProductCommand(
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
    IReadOnlyList<ImageUpload> SubImages) : IRequest<Result<int>>, IProductInput, ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> ICacheInvalidatingCommand.CacheTagsToInvalidate => [CacheTags.Products, CacheTags.Brands];
}
