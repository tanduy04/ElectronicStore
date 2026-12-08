using FluentValidation;

namespace ElectronicStore.Application.Features.Checkout.Commands.CreateVnPayPayment;

internal sealed class CreateVnPayPaymentCommandValidator : AbstractValidator<CreateVnPayPaymentCommand>
{
    public CreateVnPayPaymentCommandValidator() => Include(new CheckoutInputValidator());
}
