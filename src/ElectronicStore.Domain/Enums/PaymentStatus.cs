
namespace ElectronicStore.Domain.Enums;

/// <summary>Payment state of an order payment or a supplier import. Stored and serialized by name.</summary>
public enum PaymentStatus
{
    UnPaid,
    Paid,
    Refunded
}
