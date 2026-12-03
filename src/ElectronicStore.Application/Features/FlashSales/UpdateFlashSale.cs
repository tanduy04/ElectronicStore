using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.FlashSales;

/// <summary>Changes the name, description and hours; the items stay as they are.</summary>
public sealed record UpdateFlashSaleCommand(
    int FlashSaleId,
    string? FlashSaleName,
    string? Description,
    DateOnly Date,
    TimeOnly StartTime,
    TimeOnly EndTime) : IRequest<Result>, IFlashSaleScheduleInput;

internal sealed class UpdateFlashSaleCommandValidator : AbstractValidator<UpdateFlashSaleCommand>
{
    public UpdateFlashSaleCommandValidator() => Include(new FlashSaleScheduleValidator());
}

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
