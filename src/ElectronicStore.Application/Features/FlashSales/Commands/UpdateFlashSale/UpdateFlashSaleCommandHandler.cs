using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.FlashSales.Commands.UpdateFlashSale;

internal sealed class UpdateFlashSaleCommandHandler(IAppDbContext db) : IRequestHandler<UpdateFlashSaleCommand, Result>
{
    public async Task<Result> Handle(UpdateFlashSaleCommand request, CancellationToken cancellationToken)
    {
        var flashSale = await db.FlashSales.FirstOrDefaultAsync(fs => fs.FlashSaleId == request.FlashSaleId, cancellationToken);
        if (flashSale is null)
            return FlashSaleErrors.NotFound;

        var schedule = request.ToSchedule();
        if (await db.OverlapsAnotherSaleAsync(schedule, flashSale.FlashSaleId, cancellationToken))
            return FlashSaleErrors.Overlaps;

        flashSale.Reschedule(schedule);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
