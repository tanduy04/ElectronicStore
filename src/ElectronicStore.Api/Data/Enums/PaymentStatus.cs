using System.Text.Json.Serialization;

namespace ElectronicStore.Api.Data.Enums;

/// <summary>Payment state of an order payment or a supplier import. Stored and serialized by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<PaymentStatus>))]
public enum PaymentStatus
{
    UnPaid,
    Paid,
    Refunded
}
