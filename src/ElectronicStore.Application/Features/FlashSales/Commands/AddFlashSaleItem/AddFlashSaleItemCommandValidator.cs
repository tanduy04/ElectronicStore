using FluentValidation;

namespace ElectronicStore.Application.Features.FlashSales.Commands.AddFlashSaleItem;

internal sealed class AddFlashSaleItemCommandValidator : AbstractValidator<AddFlashSaleItemCommand>
{
    public AddFlashSaleItemCommandValidator()
    {
        RuleFor(c => c.SellPrice).SellPriceRules();
        RuleFor(c => c.Quantity).QuantityRules();
    }
}
