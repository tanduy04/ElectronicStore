using System.Text.Json.Serialization;

namespace ElectronicStore.Api.Data.Enums;

/// <summary>Delivery state of a supplier import. Stored and serialized by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ImportStatus>))]
public enum ImportStatus
{
    Pending,
    Delivered,
    Cancelled
}
