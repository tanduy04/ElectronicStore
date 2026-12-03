using FluentValidation;

namespace ElectronicStore.Application.Features.FlashSales.Commands.UpdateFlashSaleItem;

internal sealed class UpdateFlashSaleItemCommandValidator : AbstractValidator<UpdateFlashSaleItemCommand>
{
    public UpdateFlashSaleItemCommandValidator()
    {
        RuleFor(c => c.SellPrice).SellPriceRules();
        RuleFor(c => c.Quantity).QuantityRules();
    }
}
