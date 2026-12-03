using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.FlashSales.Commands.AddFlashSaleItem;

internal sealed class AddFlashSaleItemCommandHandler(IAppDbContext db) : IRequestHandler<AddFlashSaleItemCommand, Result>
{
    public async Task<Result> Handle(AddFlashSaleItemCommand request, CancellationToken cancellationToken)
    {
        var flashSale = await db.FlashSales
            .Include(fs => fs.FlashSaleItems)
            .FirstOrDefaultAsync(fs => fs.FlashSaleId == request.FlashSaleId, cancellationToken);
        if (flashSale is null)
            return FlashSaleErrors.NotFound;

        if (!await db.Products.AnyAsync(p => p.ProductId == request.ProductId, cancellationToken))
            return FlashSaleErrors.MissingProduct(request.ProductId);

        if (flashSale.HasProduct(request.ProductId))
            return FlashSaleErrors.ProductAlreadyAdded;

        flashSale.AddItem(request.ProductId, request.SellPrice, request.Quantity);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
