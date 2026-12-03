using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Enums;
using MediatR;

namespace ElectronicStore.Application.Features.Vouchers.Commands.CreateVoucher;

public sealed record CreateVoucherCommand(
    string? VoucherCode,
    string? VoucherName,
    DiscountType? DiscountType,
    decimal DiscountValue,
    int? Quantity,
    DateTime? StartDate,
    DateTime? EndDate,
    bool IsActive) : IRequest<Result>, IVoucherInput;
