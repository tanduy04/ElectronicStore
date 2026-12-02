using ElectronicStore.Domain.Entities;

namespace ElectronicStore.Application.Features.Products;

internal static class ProductSorting
{
    /// <summary>
    /// Sorts by "name", "price" (list price), "stock" (lowest first) or "createdat"; newest first otherwise.
    /// Ties are broken by id so pages never overlap.
    /// </summary>
    public static IOrderedQueryable<Product> SortBy(this IQueryable<Product> products, string? sortBy, string? sortOrder)
    {
        var ascending = sortOrder == "asc";

        var sorted = sortBy?.ToLowerInvariant() switch
        {
            "name" => ascending ? products.OrderBy(p => p.ProductName) : products.OrderByDescending(p => p.ProductName),
            "price" => ascending ? products.OrderBy(p => p.OriginalPrice) : products.OrderByDescending(p => p.OriginalPrice),
            "stock" => products.OrderBy(p => p.StockQuantity),
            "createdat" when ascending => products.OrderBy(p => p.CreatedAt),
            _ => products.OrderByDescending(p => p.CreatedAt)
        };

        return sorted.ThenByDescending(p => p.ProductId);
    }
}
