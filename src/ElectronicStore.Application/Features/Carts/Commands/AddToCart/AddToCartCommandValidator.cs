using FluentValidation;

namespace ElectronicStore.Application.Features.Carts.Commands.AddToCart;

internal sealed class AddToCartCommandValidator : AbstractValidator<AddToCartCommand>
{
    public AddToCartCommandValidator()
    {
        RuleFor(c => c.ProductId).GreaterThan(0);
        RuleFor(c => c.Quantity).GreaterThan(0);
    }
}
