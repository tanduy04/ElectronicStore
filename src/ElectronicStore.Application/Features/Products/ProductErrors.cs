using ElectronicStore.Application.Common.Results;

namespace ElectronicStore.Application.Features.Products;

internal static class ProductErrors
{
    public static readonly Error NotFound = Error.NotFound("Product.NotFound", "Product not found.");

    public static readonly Error Purchased = Error.Failure(
        "Product.Purchased", "This product has been purchased and cannot be deleted.");

    public static readonly Error CategoryNotFound = Error.Validation("Product.CategoryNotFound", "Category not found.");

    public static readonly Error BrandNotFound = Error.Validation("Product.BrandNotFound", "Brand not found.");

    public static readonly Error SupplierNotFound = Error.Validation("Product.SupplierNotFound", "Supplier not found.");
}
