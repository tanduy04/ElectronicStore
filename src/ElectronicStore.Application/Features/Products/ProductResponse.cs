using System.Text.Json.Serialization;
using ElectronicStore.Application.Common.Pagination;
using ElectronicStore.Application.Features.ProductReviews;

namespace ElectronicStore.Application.Features.Products;

public sealed record ProductResponse
{
    public required int ProductId { get; init; }

    public required string ProductName { get; init; }

    /// <summary>Specification name/value pairs.</summary>
    public required IReadOnlyDictionary<string, string>? Description { get; init; }

    /// <summary>Only shown to staff.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public required decimal? CostPrice { get; init; }

    /// <summary>The flash sale price while one is running, otherwise the normal selling price.</summary>
    public required decimal SellPrice { get; init; }

    public required int Maintenance { get; init; }

    public required decimal OriginalPrice { get; init; }

    public required int StockQuantity { get; init; }

    public required bool IsActive { get; init; }

    public required int BrandId { get; init; }

    public required int? SupplierId { get; init; }

    public required string BrandName { get; init; }

    public required int CategoryId { get; init; }

    public required string CategoryName { get; init; }

    public required int ManufactureYear { get; init; }

    public required double AverageRating { get; init; }

    public required int AmountReview { get; init; }

    public required int SoldQuantity { get; init; }

    /// <summary>Visible reviews, newest first; null when there is none.</summary>
    public required IReadOnlyList<ProductReviewResponse>? ProductReview { get; init; }

    public required string? MainImage { get; init; }

    public required IReadOnlyList<string> SubImages { get; init; }

    public required DateTime CreatedAt { get; init; }

    public required DateTime? UpdatedAt { get; init; }
}

/// <summary>One page of products, in the shape the storefront already reads.</summary>
public sealed record ProductPage(
    int TotalItems, int PageNumber, int PageSize, int TotalPages, IReadOnlyList<ProductResponse> Data)
{
    public static ProductPage From(PagedList<ProductResponse> page) =>
        new(page.TotalCount, page.Page, page.PageSize, page.TotalPages, page.Items);
}

public sealed record ProductStockResponse(int StockQuantity);
