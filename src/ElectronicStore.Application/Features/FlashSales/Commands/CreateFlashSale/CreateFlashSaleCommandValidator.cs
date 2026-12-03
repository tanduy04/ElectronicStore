using FluentValidation;

namespace ElectronicStore.Application.Features.FlashSales.Commands.CreateFlashSale;

internal sealed class CreateFlashSaleCommandValidator : AbstractValidator<CreateFlashSaleCommand>
{
    public CreateFlashSaleCommandValidator()
    {
        Include(new FlashSaleScheduleValidator());
        RuleFor(c => c.Items).NotEmpty().WithMessage("Flash sale must have at least one item.");
        RuleFor(c => c.Items)
            .Must(items => items!.Select(i => i.ProductId).Distinct().Count() == items!.Count)
            .When(c => c.Items is { Count: > 0 })
            .WithMessage("Each product can appear only once in a flash sale.");
        RuleForEach(c => c.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.SellPrice).SellPriceRules();
            item.RuleFor(i => i.Quantity).QuantityRules();
        });
    }
}
