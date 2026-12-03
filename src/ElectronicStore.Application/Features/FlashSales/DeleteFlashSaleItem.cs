using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.FlashSales;

/// <summary>Takes a product out of a sale; the audit log keeps its old price and quantity.</summary>
public sealed record DeleteFlashSaleItemCommand(int ItemId) : IRequest<Result>;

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
