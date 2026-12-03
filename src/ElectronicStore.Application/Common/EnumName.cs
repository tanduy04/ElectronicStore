
namespace ElectronicStore.Application.Common;

public static class EnumName
{
    /// <summary>
    /// Parses a member name such as "Delivered". Numbers like "3" are rejected, so request
    /// values behave like the string comparisons they replace.
    /// </summary>
    public static bool TryParse<TEnum>(string? value, out TEnum result, bool ignoreCase = false) where TEnum : struct, Enum
    {
        result = default;
        var comparer = ignoreCase ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
        return value is not null
            && Enum.GetNames<TEnum>().Contains(value, comparer)
            && Enum.TryParse(value, ignoreCase, out result);
    }
}
