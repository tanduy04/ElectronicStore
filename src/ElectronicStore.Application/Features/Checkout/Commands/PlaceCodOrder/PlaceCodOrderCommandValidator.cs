using FluentValidation;

namespace ElectronicStore.Application.Features.Checkout.Commands.PlaceCodOrder;

internal sealed class PlaceCodOrderCommandValidator : AbstractValidator<PlaceCodOrderCommand>
{
    public PlaceCodOrderCommandValidator() => Include(new CheckoutInputValidator());
}
