using ElectronicStore.Application.Features.Vouchers.Commands.CreateVoucher;
using ElectronicStore.Application.Features.Vouchers.Commands.UpdateVoucher;
using ElectronicStore.Domain.Enums;

namespace ElectronicStore.Api.Dto;

/// <summary>JSON body for creating or updating a voucher; validated by the use case.</summary>
public sealed class VoucherDto
{
    public string? VoucherCode { get; set; }

    public string? VoucherName { get; set; }

    public DiscountType? DiscountType { get; set; }

    public decimal DiscountValue { get; set; }

    public int? Quantity { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public bool IsActive { get; set; }

    public CreateVoucherCommand ToCreateCommand() =>
        new(VoucherCode, VoucherName, DiscountType, DiscountValue, Quantity, StartDate, EndDate, IsActive);

    public UpdateVoucherCommand ToUpdateCommand(int voucherId) =>
        new(voucherId, VoucherCode, VoucherName, DiscountType, DiscountValue, Quantity, StartDate, EndDate, IsActive);
}
