using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.FlashSales.Commands.DeleteFlashSaleItem;

internal sealed class DeleteFlashSaleItemCommandHandler(IAppDbContext db)
    : IRequestHandler<DeleteFlashSaleItemCommand, Result>
{
    public async Task<Result> Handle(DeleteFlashSaleItemCommand request, CancellationToken cancellationToken)
    {
        var item = await db.FlashSaleItems.FirstOrDefaultAsync(i => i.ItemId == request.ItemId, cancellationToken);
        if (item is null)
            return FlashSaleErrors.ItemNotFound;

        db.FlashSaleItems.Remove(item);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
