using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.FlashSales;

public sealed record FlashSaleResponse(
    int FlashSaleId,
    string? FlashSaleName,
    string? Description,
    DateOnly DateSale,
    TimeOnly StartTime,
    TimeOnly EndTime,
    IReadOnlyList<FlashSaleItemResponse> Items);

public sealed record FlashSaleItemResponse(int ItemId, FlashSaleProductResponse Product, decimal SellPrice, int Quantity);

public sealed record FlashSaleProductResponse(int ProductId, string ProductName, decimal OriginalPrice, string? ImageUrl);

/// <summary>Flash sales for today and tomorrow, as the storefront banner shows them.</summary>
public sealed record UpcomingFlashSalesResponse(IReadOnlyList<FlashSaleResponse> Today, IReadOnlyList<FlashSaleResponse> Tomorrow);

internal sealed record FlashSaleRow(
    int FlashSaleId,
    string? FlashSaleName,
    string? Description,
    DateOnly DateSale,
    TimeOnly StartTime,
    TimeOnly EndTime,
    List<FlashSaleItemRow> Items);

internal sealed record FlashSaleItemRow(
    int ItemId, int ProductId, string ProductName, decimal OriginalPrice, string? MainImage, decimal SellPrice, int Quantity);

internal static class FlashSaleMappings
{
    /// <summary>Sales with their items and each product's main image, in one split query.</summary>
    public static async Task<List<FlashSaleResponse>> ToResponsesAsync(
        this IQueryable<FlashSale> flashSales, IImageStorage images, CancellationToken cancellationToken)
    {
        var rows = await flashSales
            .AsNoTracking()
            .OrderBy(fs => fs.DateSale).ThenBy(fs => fs.StartTime).ThenBy(fs => fs.FlashSaleId)
            .Select(fs => new FlashSaleRow(
                fs.FlashSaleId,
                fs.FlashSaleName,
                fs.Description,
                fs.DateSale,
                fs.StartTime,
                fs.EndTime,
                fs.FlashSaleItems
                    .OrderBy(i => i.ItemId)
                    .Select(i => new FlashSaleItemRow(
                        i.ItemId,
                        i.ProductId,
                        i.Product.ProductName,
                        i.Product.OriginalPrice,
                        i.Product.ProductImages.Where(pi => pi.ImageMain).Select(pi => pi.UrlProductImage).FirstOrDefault(),
                        i.SellPrice,
                        i.Quantity))
                    .ToList()))
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        return rows.Select(row => row.ToResponse(images)).ToList();
    }

    private static FlashSaleResponse ToResponse(this FlashSaleRow row, IImageStorage images) => new(
        row.FlashSaleId,
        row.FlashSaleName,
        row.Description,
        row.DateSale,
        row.StartTime,
        row.EndTime,
        row.Items.Select(i => new FlashSaleItemResponse(
            i.ItemId,
            new FlashSaleProductResponse(
                i.ProductId,
                i.ProductName,
                i.OriginalPrice,
                i.MainImage is null ? null : images.GetUrl(ImageFolder.Products, i.MainImage)),
            i.SellPrice,
            i.Quantity)).ToList());
}

internal static class FlashSaleErrors
{
    public static readonly Error NotFound = Error.NotFound("FlashSale.NotFound", "Flash sale not found.");

    public static readonly Error ItemNotFound = Error.NotFound("FlashSale.ItemNotFound", "Flash sale item not found.");

    public static readonly Error NoneUpcoming =
        Error.NotFound("FlashSale.NoneUpcoming", "No flash sales found for today or tomorrow.");

    public static readonly Error Overlaps = Error.Validation(
        "FlashSale.Overlaps", "A flash sale already exists for the specified date and time range.");

    public static readonly Error ProductAlreadyAdded =
        Error.Validation("FlashSale.ProductAlreadyAdded", "This product is already added to the flash sale.");

    public static readonly Error ProductNotFound = Error.NotFound("FlashSale.ProductNotFound", "Product not found.");

    public static Error MissingProduct(int productId) =>
        Error.Validation("FlashSale.MissingProduct", $"Product with ID {productId} does not exist.");
}
