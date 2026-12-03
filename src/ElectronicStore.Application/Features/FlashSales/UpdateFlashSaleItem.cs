using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.FlashSales;

public sealed record UpdateFlashSaleItemCommand(int ItemId, decimal SellPrice, int Quantity) : IRequest<Result>;

internal sealed class UpdateFlashSaleItemCommandValidator : AbstractValidator<UpdateFlashSaleItemCommand>
{
    public UpdateFlashSaleItemCommandValidator()
    {
        RuleFor(c => c.SellPrice).SellPriceRules();
        RuleFor(c => c.Quantity).QuantityRules();
    }
}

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
