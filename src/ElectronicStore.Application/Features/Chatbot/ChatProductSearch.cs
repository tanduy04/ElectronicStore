using ElectronicStore.Application.Abstractions.Chat;
using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Chatbot;

internal static class ChatProductSearch
{
    /// <summary>Active products matching the intent, in one query with their main image.</summary>
    public static async Task<IReadOnlyList<ChatProduct>> FindProductsAsync(
        this IAppDbContext db, IImageStorage images, ChatIntent intent, CancellationToken cancellationToken)
    {
        var products = db.Products.AsNoTracking().Where(p => p.IsActive);

        if (intent.MinPrice is { } minPrice)
            products = products.Where(p => p.SellPrice >= minPrice);

        if (intent.MaxPrice is { } maxPrice)
            products = products.Where(p => p.SellPrice <= maxPrice);

        if (intent.CategoryIds is { Count: > 0 } categoryIds)
            products = products.Where(p => categoryIds.Contains(p.CategoryId));

        if (intent.BrandIds is { Count: > 0 } brandIds)
            products = products.Where(p => brandIds.Contains(p.BrandId));

        // Contains escapes LIKE wildcards typed by the visitor.
        foreach (var keyword in (intent.Keywords ?? []).Where(k => !string.IsNullOrWhiteSpace(k)).Select(k => k.Trim()))
            products = products.Where(p => p.ProductName.Contains(keyword));

        var ordered = intent.Cheapest ? products.OrderBy(p => p.SellPrice)
            : intent.MostExpensive ? products.OrderByDescending(p => p.SellPrice)
            : products.OrderByDescending(p => p.ProductId);

        var rows = await ordered
            .Take(intent.ProductLimit)
            .Select(p => new
            {
                p.ProductId,
                p.ProductName,
                p.SellPrice,
                MainImage = p.ProductImages.Where(i => i.ImageMain).Select(i => i.UrlProductImage).FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        return rows
            .Select(r => new ChatProduct(
                r.ProductId,
                r.ProductName,
                r.SellPrice,
                r.MainImage is null ? null : images.GetUrl(ImageFolder.Products, r.MainImage)))
            .ToList();
    }
}
