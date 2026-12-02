
namespace ElectronicStore.Domain.Enums;

/// <summary>Stored and serialized by name, e.g. "Pending".</summary>
public enum OrderStatus
{
    Pending,
    Processing,
    Shipping,
    Delivered,
    Cancelled,

    /// <summary>A VNPay payment failed or was abandoned.</summary>
    UnPaid
}
