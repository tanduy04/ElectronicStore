using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.FlashSales;

/// <summary>The unit price right now: the flash sale price while enough units are left at it, else the normal price.</summary>
public sealed record GetFlashSalePriceQuery(int ProductId, int Quantity) : IRequest<Result<decimal>>;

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
