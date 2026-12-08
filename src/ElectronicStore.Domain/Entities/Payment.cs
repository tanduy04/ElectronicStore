using ElectronicStore.Domain.Common;
using ElectronicStore.Domain.Enums;

namespace ElectronicStore.Domain.Entities;

/// <summary>Money for an order: owed on delivery, or already paid online.</summary>
public class Payment : AuditableEntity
{
    private Payment()
    {
    }

    public int PaymentId { get; private set; }

    public string? OrderCode { get; private set; }

    public int CustomerId { get; private set; }

    public decimal Amount { get; private set; }

    public PaymentStatus Status { get; private set; }

    public PaymentMethod Method { get; private set; }

    public string? TransactionCode { get; private set; }

    public DateTime? PaymentDate { get; private set; }

    public virtual Customer Customer { get; private set; } = null!;

    public virtual Order? OrderCodeNavigation { get; private set; }

    /// <summary>Cash the courier collects when the order is delivered.</summary>
    internal static Payment CashOnDelivery(Order order) => new()
    {
        Customer = order.Customer,
        Amount = order.TotalAmount,
        Method = PaymentMethod.COD,
        Status = PaymentStatus.UnPaid
    };

    /// <summary>A payment the gateway confirmed.</summary>
    internal static Payment Online(Order order, string? transactionCode, DateTime paidAt) => new()
    {
        Customer = order.Customer,
        Amount = order.TotalAmount,
        Method = order.PaymentMethod,
        Status = PaymentStatus.Paid,
        TransactionCode = transactionCode,
        PaymentDate = paidAt
    };

    public void MarkPaid() => Status = PaymentStatus.Paid;

    public void Refund()
    {
        if (Status != PaymentStatus.Paid)
            throw new InvalidOperationException("Only a paid payment can be refunded.");

        Status = PaymentStatus.Refunded;
    }
}
