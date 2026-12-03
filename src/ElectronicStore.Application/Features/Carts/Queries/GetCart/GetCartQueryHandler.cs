using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Features.FlashSales;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Carts.Queries.GetCart;

internal sealed class GetCartQueryHandler(IAppDbContext db, ICurrentUser user, IImageStorage images, TimeProvider clock)
    : IRequestHandler<GetCartQuery, IReadOnlyList<CartItemResponse>>
{
    public async Task<IReadOnlyList<CartItemResponse>> Handle(GetCartQuery request, CancellationToken cancellationToken)
    {
        var accountId = user.GetRequiredAccountId();
        var onSale = FlashSaleRules.OnSaleAt(clock.GetLocalNow().DateTime);

        // One query: the sale price only applies while the sale has enough units left for the whole line.
        var rows = await db.Carts
            .AsNoTracking()
            .Where(c => c.CartId == accountId)
            .OrderBy(c => c.ProductId)
            .Select(c => new
            {
                c.CartId,
                c.ProductId,
                c.Product.ProductName,
                SellPrice = c.Product.FlashSaleItems.AsQueryable()
                    .Where(onSale)
                    .Where(i => i.Quantity >= c.Quantity)
                    .Select(i => (decimal?)i.SellPrice)
                    .FirstOrDefault() ?? c.Product.SellPrice,
                MainImage = c.Product.ProductImages
                    .Where(pi => pi.ImageMain)
                    .Select(pi => pi.UrlProductImage)
                    .FirstOrDefault(),
                c.Quantity
            })
            .ToListAsync(cancellationToken);

        return rows
            .Select(r => new CartItemResponse(
                r.CartId,
                r.ProductId,
                r.ProductName,
                r.SellPrice,
                r.MainImage is null ? null : images.GetUrl(ImageFolder.Products, r.MainImage),
                r.Quantity))
            .ToList();
    }
}
