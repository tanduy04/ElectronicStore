using FluentValidation;

namespace ElectronicStore.Application.Features.Carts.Commands.UpdateCartItem;

internal sealed class UpdateCartItemCommandValidator : AbstractValidator<UpdateCartItemCommand>
{
    public UpdateCartItemCommandValidator()
    {
        RuleFor(c => c.ProductId).GreaterThan(0);
        RuleFor(c => c.Quantity).GreaterThan(0);
    }
}
