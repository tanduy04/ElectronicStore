using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.FlashSales.Commands.DeleteFlashSale;

internal sealed class DeleteFlashSaleCommandHandler(IAppDbContext db) : IRequestHandler<DeleteFlashSaleCommand, Result>
{
    public async Task<Result> Handle(DeleteFlashSaleCommand request, CancellationToken cancellationToken)
    {
        var flashSale = await db.FlashSales.FirstOrDefaultAsync(fs => fs.FlashSaleId == request.FlashSaleId, cancellationToken);
        if (flashSale is null)
            return FlashSaleErrors.NotFound;

        db.FlashSales.Remove(flashSale);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
