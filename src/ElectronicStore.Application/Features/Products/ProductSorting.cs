using ElectronicStore.Domain.Entities;

namespace ElectronicStore.Application.Features.Products;

internal static class ProductSorting
{
    private const string NameAscending = "name-asc";
    private const string NameDescending = "name-desc";
    private const string PriceAscending = "price-asc";
    private const string PriceDescending = "price-desc";
    private const string Stock = "stock";
    private const string OldestFirst = "createdat-asc";
    private const string NewestFirst = "newest";

    /// <summary>
    /// The sort that <see cref="SortBy"/> applies. Every unknown value maps to newest first, so requests that
    /// sort the same way share one cache entry whatever they sent.
    /// </summary>
    public static string Normalize(string? sortBy, string? sortOrder)
    {
        var ascending = sortOrder == "asc";

        return sortBy?.ToLowerInvariant() switch
        {
            "name" => ascending ? NameAscending : NameDescending,
            "price" => ascending ? PriceAscending : PriceDescending,
            "stock" => Stock,
            "createdat" when ascending => OldestFirst,
            _ => NewestFirst
        };
    }

    /// <summary>
    /// Sorts by "name", "price" (list price), "stock" (lowest first) or "createdat"; newest first otherwise.
    /// Ties are broken by id so pages never overlap.
    /// </summary>
    public static IOrderedQueryable<Product> SortBy(this IQueryable<Product> products, string? sortBy, string? sortOrder)
    {
        var sorted = Normalize(sortBy, sortOrder) switch
        {
            NameAscending => products.OrderBy(p => p.ProductName),
            NameDescending => products.OrderByDescending(p => p.ProductName),
            PriceAscending => products.OrderBy(p => p.OriginalPrice),
            PriceDescending => products.OrderByDescending(p => p.OriginalPrice),
            Stock => products.OrderBy(p => p.StockQuantity),
            OldestFirst => products.OrderBy(p => p.CreatedAt),
            _ => products.OrderByDescending(p => p.CreatedAt)
        };

        return sorted.ThenByDescending(p => p.ProductId);
    }
}
