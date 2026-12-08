using ElectronicStore.Domain.Entities;
using FluentValidation;

namespace ElectronicStore.Application.Features.Checkout;

/// <summary>A product and how many units of it to buy.</summary>
public sealed record CheckoutLine(int ProductId, int Quantity);

/// <summary>Who receives the order, and the voucher to use, as every checkout sends them.</summary>
internal interface ICheckoutInput
{
    string? FullName { get; }

    string? PhoneNumber { get; }

    string? Address { get; }

    string? VoucherCode { get; }
}

internal sealed class CheckoutInputValidator : AbstractValidator<ICheckoutInput>
{
    public CheckoutInputValidator()
    {
        RuleFor(c => c.FullName).NotEmpty().WithMessage("FullName is required").MaximumLength(255);
        RuleFor(c => c.PhoneNumber)
            .NotEmpty().WithMessage("PhoneNumber is required")
            .Matches(@"^0\d{9}$").WithMessage("Phone number must be 10 digits starting with 0");
        RuleFor(c => c.Address).NotEmpty().WithMessage("Address is required").MaximumLength(500);
    }
}

internal static class CheckoutInputExtensions
{
    public static OrderRecipient ToRecipient(this ICheckoutInput input) =>
        new(input.FullName!, input.PhoneNumber!, input.Address!);
}
