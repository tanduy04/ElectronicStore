using System.Text.Json;
using System.Text.Json.Serialization;
using ElectronicStore.Domain.Enums;

namespace ElectronicStore.Api.Common;

public static class EnumJsonConverters
{
    /// <summary>Serializes domain enums by name, matching the strings stored in the database.</summary>
    public static void AddDomainEnumConverters(this JsonSerializerOptions options)
    {
        options.Converters.Add(new JsonStringEnumConverter<OrderStatus>());
        options.Converters.Add(new JsonStringEnumConverter<PaymentStatus>());
        options.Converters.Add(new JsonStringEnumConverter<PaymentMethod>());
        options.Converters.Add(new JsonStringEnumConverter<ImportStatus>());
        options.Converters.Add(new JsonStringEnumConverter<AuditAction>());
        options.Converters.Add(new JsonStringEnumConverter<DiscountType>(JsonNamingPolicy.CamelCase));
    }
}
