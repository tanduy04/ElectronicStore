using System.Text.Json;
using System.Text.Json.Serialization;

namespace ElectronicStore.Api.Data.Enums;

/// <summary>Stored and serialized in lowercase: "percent", "amount".</summary>
[JsonConverter(typeof(DiscountTypeJsonConverter))]
public enum DiscountType
{
    Percent,
    Amount
}

public sealed class DiscountTypeJsonConverter() : JsonStringEnumConverter<DiscountType>(JsonNamingPolicy.CamelCase);
