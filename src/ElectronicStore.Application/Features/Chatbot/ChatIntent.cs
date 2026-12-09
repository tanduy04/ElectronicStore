using System.Text.Json;

namespace ElectronicStore.Application.Features.Chatbot;

/// <summary>What the model understood from a question: a product search, or a direct answer.</summary>
internal sealed record ChatIntent(
    bool IsProductQuery,
    IReadOnlyList<string>? Keywords,
    decimal? MinPrice,
    decimal? MaxPrice,
    bool Cheapest,
    bool MostExpensive,
    IReadOnlyList<int>? CategoryIds,
    IReadOnlyList<int>? BrandIds,
    int? Limit,
    string? Message)
{
    private const int DefaultLimit = 3;
    private const int MaxLimit = 10;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    /// <summary>One product for "the cheapest"/"the most expensive", otherwise what was asked for, capped.</summary>
    public int ProductLimit => Cheapest || MostExpensive ? 1 : Math.Clamp(Limit ?? DefaultLimit, 1, MaxLimit);

    /// <summary>Reads the JSON object in the model's reply; null when there is none.</summary>
    public static ChatIntent? Parse(string? reply)
    {
        if (string.IsNullOrEmpty(reply))
            return null;

        var start = reply.IndexOf('{');
        var end = reply.LastIndexOf('}');
        if (start < 0 || end <= start)
            return null;

        try
        {
            return JsonSerializer.Deserialize<ChatIntent>(reply[start..(end + 1)], JsonOptions);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
