using System.Text.Json;

namespace ElectronicStore.Application.Features.Products;

/// <summary>Specifications: typed by staff as "Name: Value" lines, stored as a JSON object.</summary>
internal static class ProductDescription
{
    private const string PlainTextKey = "Description";

    /// <summary>The "Name: Value" lines as JSON, or null when the text has none.</summary>
    public static string? FromText(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return null;

        var specifications = new Dictionary<string, string>();
        foreach (var line in text.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = line.Split(':', 2);
            if (parts.Length != 2)
                continue;

            var (name, value) = (parts[0].Trim(), parts[1].Trim());
            if (name.Length > 0 && value.Length > 0)
                specifications[name] = value;
        }

        return specifications.Count == 0 ? null : JsonSerializer.Serialize(specifications);
    }

    /// <summary>The stored specifications; old rows holding plain text come back under one key.</summary>
    public static IReadOnlyDictionary<string, string>? Parse(string? json)
    {
        if (string.IsNullOrEmpty(json))
            return null;

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, string>>(json);
        }
        catch (JsonException)
        {
            return new Dictionary<string, string> { [PlainTextKey] = json };
        }
    }
}
