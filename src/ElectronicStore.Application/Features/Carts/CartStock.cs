using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Carts;

internal static class CartStock
{
    /// <summary>
    /// Why a cart may not hold <paramref name="quantity"/> units of the product in total, or null when it may.
    /// Hidden and deleted products cannot be bought.
    /// </summary>
    public static async Task<Error?> CheckAsync(
        this IAppDbContext db, int productId, int quantity, CancellationToken cancellationToken)
    {
        var product = await db.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductId == productId && p.IsActive, cancellationToken);

        if (product is null)
            return CartErrors.ProductUnavailable;

        return product.HasInStock(quantity) ? null : CartErrors.InsufficientStock;
    }
}
