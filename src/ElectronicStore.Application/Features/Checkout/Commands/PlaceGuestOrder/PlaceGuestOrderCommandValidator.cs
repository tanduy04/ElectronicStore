using FluentValidation;

namespace ElectronicStore.Application.Features.Checkout.Commands.PlaceGuestOrder;

internal sealed class PlaceGuestOrderCommandValidator : AbstractValidator<PlaceGuestOrderCommand>
{
    public PlaceGuestOrderCommandValidator()
    {
        Include(new CheckoutInputValidator());
        RuleFor(c => c.Method)
            .Must(m => m is PlaceGuestOrderCommand.CashOnDelivery or PlaceGuestOrderCommand.VnPay)
            .WithMessage("Payment method must be 'VNPAY' or 'COD'");
        RuleFor(c => c.Products)
            .NotEmpty().WithMessage("Empty cart")
            .Must(lines => lines!.Select(l => l.ProductId).Distinct().Count() == lines!.Count)
            .WithMessage("Each product can appear only once.")
            .When(c => c.Products is { Count: > 0 }, ApplyConditionTo.CurrentValidator);
        RuleForEach(c => c.Products).ChildRules(line =>
        {
            line.RuleFor(l => l.ProductId).GreaterThan(0);
            line.RuleFor(l => l.Quantity).GreaterThan(0);
        });
    }
}
