using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.FlashSales.Commands.UpdateFlashSaleItem;

internal sealed class UpdateFlashSaleItemCommandHandler(IAppDbContext db)
    : IRequestHandler<UpdateFlashSaleItemCommand, Result>
{
    public async Task<Result> Handle(UpdateFlashSaleItemCommand request, CancellationToken cancellationToken)
    {
        var item = await db.FlashSaleItems.FirstOrDefaultAsync(i => i.ItemId == request.ItemId, cancellationToken);
        if (item is null)
            return FlashSaleErrors.ItemNotFound;

        item.Update(request.SellPrice, request.Quantity);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
