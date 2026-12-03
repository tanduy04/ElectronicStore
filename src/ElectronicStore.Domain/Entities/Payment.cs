using ElectronicStore.Domain.Common;
using ElectronicStore.Domain.Enums;

namespace ElectronicStore.Domain.Entities;

public class Payment : AuditableEntity
{
    public int PaymentId { get; set; }

    public string? OrderCode { get; set; }

    public int CustomerId { get; set; }

    public decimal Amount { get; set; }

    // Checkout still sets this directly; it turns private when Checkout becomes a use case.
    public PaymentStatus Status { get; set; }

    public PaymentMethod Method { get; set; }

    public string? TransactionCode { get; set; }

    public DateTime? PaymentDate { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual Order? OrderCodeNavigation { get; set; }

    public void MarkPaid() => Status = PaymentStatus.Paid;

    public void Refund()
    {
        if (Status != PaymentStatus.Paid)
            throw new InvalidOperationException("Only a paid payment can be refunded.");

        Status = PaymentStatus.Refunded;
    }
}
