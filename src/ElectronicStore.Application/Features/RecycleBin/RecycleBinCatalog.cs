using System.Diagnostics.CodeAnalysis;
using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.RecycleBin;

/// <summary>Every soft-deletable entity, by the name used in the recycle bin routes.</summary>
internal static class RecycleBinCatalog
{
    private static readonly Dictionary<string, IRecycleBin> Bins = new(StringComparer.OrdinalIgnoreCase)
    {
        ["banners"] = new RecycleBin<Banner>(nameof(Banner.BannerId), nameof(Banner.BannerName)),
        ["brands"] = new RecycleBin<Brand>(nameof(Brand.BrandId), nameof(Brand.BrandName)),
        ["categories"] = new RecycleBin<Category>(nameof(Category.CategoryId), nameof(Category.CategoryName)),
        ["flash-sales"] = new RecycleBin<FlashSale>(nameof(FlashSale.FlashSaleId), nameof(FlashSale.FlashSaleName)),
        ["products"] = new RecycleBin<Product>(
            nameof(Product.ProductId), nameof(Product.ProductName), ProductParentsExistAsync),
        ["product-reviews"] = new RecycleBin<ProductReview>(nameof(ProductReview.ReviewId), nameof(ProductReview.FullName)),
        ["question-and-answers"] = new RecycleBin<QuestionAndAnswer>(
            nameof(QuestionAndAnswer.Id), nameof(QuestionAndAnswer.Question)),
        ["suppliers"] = new RecycleBin<Supplier>(nameof(Supplier.SupplierId), nameof(Supplier.SupplierName)),
        ["vouchers"] = new RecycleBin<Voucher>(nameof(Voucher.VoucherId), nameof(Voucher.VoucherCode)),
    };

    public static IReadOnlyCollection<string> Names => Bins.Keys;

    public static bool TryGet(string name, [NotNullWhen(true)] out IRecycleBin? bin) =>
        Bins.TryGetValue(name, out bin);

    /// <summary>A product is only listed with its category and brand, so those must come back first.</summary>
    private static async Task<Error?> ProductParentsExistAsync(
        IAppDbContext db, Product product, CancellationToken cancellationToken)
    {
        var parentsExist =
            await db.Categories.AnyAsync(c => c.CategoryId == product.CategoryId, cancellationToken)
            && await db.Brands.AnyAsync(b => b.BrandId == product.BrandId, cancellationToken)
            && (product.SupplierId is null
                || await db.Suppliers.AnyAsync(s => s.SupplierId == product.SupplierId, cancellationToken));

        return parentsExist ? null : RecycleBinErrors.ParentDeleted;
    }
}
