
namespace ElectronicStore.Domain.Enums;

/// <summary>Delivery state of a supplier import. Stored and serialized by name.</summary>
public enum ImportStatus
{
    Pending,
    Delivered,
    Cancelled
}
