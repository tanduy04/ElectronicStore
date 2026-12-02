namespace ElectronicStore.Domain.Common;

internal static class Guard
{
    /// <summary>Returns the trimmed text; blank text is a programming error, input is validated before.</summary>
    public static string NotBlank(string? value, string paramName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, paramName);
        return value.Trim();
    }
}
