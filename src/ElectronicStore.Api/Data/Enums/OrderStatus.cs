using System.Text.Json.Serialization;

namespace ElectronicStore.Api.Data.Enums;

/// <summary>Stored and serialized by name, e.g. "Pending".</summary>
[JsonConverter(typeof(JsonStringEnumConverter<OrderStatus>))]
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
