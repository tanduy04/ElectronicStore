using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.FlashSales.Queries.GetFlashSalePrice;

internal sealed class GetFlashSalePriceQueryHandler(IAppDbContext db, TimeProvider clock)
    : IRequestHandler<GetFlashSalePriceQuery, Result<decimal>>
{
    public async Task<Result<decimal>> Handle(GetFlashSalePriceQuery request, CancellationToken cancellationToken)
    {
        var onSale = FlashSaleRules.OnSaleAt(clock.GetLocalNow().DateTime, request.Quantity);

        var price = await db.Products
            .Where(p => p.ProductId == request.ProductId)
            .Select(p => p.FlashSaleItems.AsQueryable().Where(onSale).Select(i => (decimal?)i.SellPrice)
                .FirstOrDefault() ?? p.SellPrice)
            .Cast<decimal?>()
            .FirstOrDefaultAsync(cancellationToken);

        return price is { } value ? value : FlashSaleErrors.ProductNotFound;
    }
}
