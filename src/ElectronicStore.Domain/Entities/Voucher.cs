using ElectronicStore.Domain.Common;
using ElectronicStore.Domain.Enums;

namespace ElectronicStore.Domain.Entities;

/// <summary>What staff decide about a voucher when creating or editing it.</summary>
public sealed record VoucherDetails(
    string Code,
    string Name,
    DiscountType DiscountType,
    decimal DiscountValue,
    int Quantity,
    DateTime StartDate,
    DateTime EndDate,
    bool IsActive);

public class Voucher : SoftDeletableEntity
{
    private Voucher()
    {
    }

    public int VoucherId { get; private set; }

    public string VoucherCode { get; private set; } = null!;

    public string? VoucherName { get; private set; }

    public DiscountType? DiscountType { get; private set; }

    public decimal DiscountValue { get; private set; }

    /// <summary>How many orders may still use it.</summary>
    public int? Quantity { get; private set; }

    public DateTime? StartDate { get; private set; }

    public DateTime? EndDate { get; private set; }

    public bool IsActive { get; private set; }

    public static Voucher Create(VoucherDetails details)
    {
        var voucher = new Voucher();
        voucher.Update(details);
        return voucher;
    }

    public void Update(VoucherDetails details)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(details.DiscountValue, nameof(details.DiscountValue));
        ArgumentOutOfRangeException.ThrowIfNegative(details.Quantity, nameof(details.Quantity));
        if (details.DiscountType == Enums.DiscountType.Percent)
            ArgumentOutOfRangeException.ThrowIfGreaterThan(details.DiscountValue, 100, nameof(details.DiscountValue));
        if (details.EndDate <= details.StartDate)
            throw new ArgumentException("A voucher must end after it starts.", nameof(details));

        VoucherCode = Guard.NotBlank(details.Code, nameof(details.Code));
        VoucherName = Guard.NotBlank(details.Name, nameof(details.Name));
        DiscountType = details.DiscountType;
        DiscountValue = details.DiscountValue;
        Quantity = details.Quantity;
        StartDate = details.StartDate;
        EndDate = details.EndDate;
        IsActive = details.IsActive;
    }

    /// <summary>Active, inside its validity period and not used up.</summary>
    public bool IsUsableAt(DateTime now) =>
        IsActive && StartDate <= now && now <= EndDate && Quantity > 0;

    /// <summary>The amount taken off <paramref name="orderTotal"/>; never more than the total itself.</summary>
    public decimal DiscountFor(decimal orderTotal)
    {
        var discount = DiscountType == Enums.DiscountType.Percent
            ? orderTotal * DiscountValue / 100
            : DiscountValue;

        return Math.Min(discount, orderTotal);
    }

    /// <summary>One voucher is used by an order.</summary>
    public void Redeem()
    {
        if (Quantity is not > 0)
            throw new InvalidOperationException($"Voucher {VoucherCode} is used up.");

        Quantity--;
    }

    /// <summary>The voucher of a cancelled or unpaid order can be used again.</summary>
    public void Release() => Quantity = (Quantity ?? 0) + 1;
}
