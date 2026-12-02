using System.Text.Json.Serialization;

namespace ElectronicStore.Api.Data.Enums;

/// <summary>Stored and serialized by name, e.g. "COD".</summary>
[JsonConverter(typeof(JsonStringEnumConverter<PaymentMethod>))]
public enum PaymentMethod
{
    COD,
    VNPay
}
