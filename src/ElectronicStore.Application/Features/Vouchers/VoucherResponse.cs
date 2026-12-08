using System.Linq.Expressions;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;

namespace ElectronicStore.Application.Features.Vouchers;

public sealed record VoucherResponse(
    int VoucherId,
    string VoucherCode,
    string? VoucherName,
    DiscountType? DiscountType,
    decimal DiscountValue,
    int? Quantity,
    DateTime? StartDate,
    DateTime? EndDate,
    bool IsActive);

internal static class VoucherMappings
{
    public static readonly Expression<Func<Voucher, VoucherResponse>> ToResponse = v => new VoucherResponse(
        v.VoucherId, v.VoucherCode, v.VoucherName, v.DiscountType, v.DiscountValue, v.Quantity,
        v.StartDate, v.EndDate, v.IsActive);

    public static readonly Func<Voucher, VoucherResponse> Map = ToResponse.Compile();
}

internal static class VoucherErrors
{
    public static readonly Error NotFound = Error.NotFound("Voucher.NotFound", "Voucher not found.");

    public static readonly Error CodeTaken = Error.Validation("Voucher.CodeTaken", "Voucher code already exists.");

    public static readonly Error Used =
        Error.Failure("Voucher.Used", "Cannot delete voucher that has been used in orders.");
}
