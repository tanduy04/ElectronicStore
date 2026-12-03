using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Vouchers;

/// <summary>What staff send when creating or editing a voucher.</summary>
internal interface IVoucherInput
{
    string? VoucherCode { get; }

    string? VoucherName { get; }

    DiscountType? DiscountType { get; }

    decimal DiscountValue { get; }

    int? Quantity { get; }

    DateTime? StartDate { get; }

    DateTime? EndDate { get; }

    bool IsActive { get; }
}

internal sealed class VoucherInputValidator : AbstractValidator<IVoucherInput>
{
    public VoucherInputValidator()
    {
        RuleFor(v => v.VoucherCode).NotEmpty().MaximumLength(50);
        RuleFor(v => v.VoucherName).NotEmpty().MaximumLength(200);
        RuleFor(v => v.DiscountType).NotNull().IsInEnum();
        RuleFor(v => v.DiscountValue).GreaterThan(0);
        RuleFor(v => v.DiscountValue).LessThanOrEqualTo(100)
            .When(v => v.DiscountType == DiscountType.Percent)
            .WithMessage("A percent discount cannot be over 100.");
        RuleFor(v => v.Quantity).NotNull().GreaterThanOrEqualTo(0);
        RuleFor(v => v.StartDate).NotNull();
        RuleFor(v => v.EndDate).NotNull().GreaterThan(v => v.StartDate)
            .WithMessage("End date must be after start date.");
    }
}

internal static class VoucherInputExtensions
{
    public static VoucherDetails ToDetails(this IVoucherInput input) => new(
        input.VoucherCode!,
        input.VoucherName!,
        input.DiscountType!.Value,
        input.DiscountValue,
        input.Quantity!.Value,
        input.StartDate!.Value,
        input.EndDate!.Value,
        input.IsActive);

    /// <summary>
    /// Deleted vouchers count too: their code stays in the unique index, and a restore would bring
    /// back a duplicate.
    /// </summary>
    public static Task<bool> IsVoucherCodeTakenAsync(
        this IAppDbContext db, string code, int? voucherId, CancellationToken cancellationToken)
    {
        var trimmed = code.Trim();
        return db.Vouchers.IgnoreQueryFilters()
            .AnyAsync(v => v.VoucherCode == trimmed && v.VoucherId != voucherId, cancellationToken);
    }
}
