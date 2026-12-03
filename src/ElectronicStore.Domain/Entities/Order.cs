using ElectronicStore.Domain.Common;
using ElectronicStore.Domain.Enums;

namespace ElectronicStore.Domain.Entities;

/// <summary>
/// A customer's order. Staff move it one step at a time along Pending → Processing → Shipping → Delivered;
/// only a pending order can be cancelled, and a cancelled order that was paid can be refunded.
/// </summary>
/// <remarks>
/// Checkout still builds orders with an object initializer and sets <see cref="Status"/> from the VNPay callback;
/// the setters turn private when Checkout becomes a use case.
/// </remarks>
public class Order : AuditableEntity
{
    /// <summary>Money paid for each loyalty point earned on delivery.</summary>
    public const decimal AmountPerEarnedPoint = 1_000_000;

    private static readonly OrderStatus[] Fulfilment =
        [OrderStatus.Pending, OrderStatus.Processing, OrderStatus.Shipping, OrderStatus.Delivered];

    public string OrderCode { get; set; } = null!;

    public int CustomerId { get; set; }

    public int? EmployeeId { get; set; }

    public string FullName { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public DateTime OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    public OrderStatus Status { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    public string ShippingAddress { get; set; } = null!;

    public decimal? DiscountPoint { get; set; }

    public bool? UsePoint { get; set; }

    /// <summary>Loyalty points spent on this order; they go back to the customer if it is cancelled.</summary>
    public int PointsUsed { get; set; }

    public string? Note { get; set; }

    public decimal? DiscountVoucher { get; set; }

    public string? VoucherCode { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual Employee? Employee { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public bool IsPending => Status == OrderStatus.Pending;

    public int PointsEarned => (int)(TotalAmount / AmountPerEarnedPoint);

    public bool CanBeRefunded => Status == OrderStatus.Cancelled && Payments.Any(p => p.Status == PaymentStatus.Paid);

    /// <summary>Whether <paramref name="next"/> is the step right after the current one.</summary>
    public bool CanMoveTo(OrderStatus next)
    {
        var current = Array.IndexOf(Fulfilment, Status);
        return current >= 0 && Array.IndexOf(Fulfilment, next) == current + 1;
    }

    /// <summary>
    /// Moves one step forward. Delivery settles cash on delivery and earns the customer points,
    /// whatever the payment method. Needs <see cref="Payments"/> and <see cref="Customer"/> loaded.
    /// </summary>
    public void MoveTo(OrderStatus next)
    {
        if (!CanMoveTo(next))
            throw new InvalidOperationException($"Cannot change status from {Status} to {next} directly.");

        Status = next;
        if (next != OrderStatus.Delivered)
            return;

        if (PaymentMethod == PaymentMethod.COD)
        {
            foreach (var payment in Payments)
                payment.MarkPaid();
        }

        Customer.AddPoints(PointsEarned);
    }

    /// <summary>
    /// Cancels a pending order: its goods go back to stock and its points back to the customer.
    /// Needs <see cref="Customer"/> and each line's product loaded.
    /// </summary>
    public void Cancel()
    {
        if (!IsPending)
            throw new InvalidOperationException("Only orders with 'Pending' status can be cancelled.");

        Status = OrderStatus.Cancelled;
        Customer.AddPoints(PointsUsed);

        foreach (var line in OrderDetails)
            line.Product.Restock(line.Quantity);
    }

    /// <summary>Gives the money of a cancelled, paid order back. Needs <see cref="Payments"/> loaded.</summary>
    public void Refund()
    {
        if (!CanBeRefunded)
            throw new InvalidOperationException("Only a cancelled, paid order can be refunded.");

        foreach (var payment in Payments.Where(p => p.Status == PaymentStatus.Paid))
            payment.Refund();
    }
}
