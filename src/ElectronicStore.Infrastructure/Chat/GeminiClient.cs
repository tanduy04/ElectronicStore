using System.Net.Http.Json;
using System.Text.Json;
using ElectronicStore.Application.Abstractions.Chat;
using ElectronicStore.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ElectronicStore.Infrastructure.Chat;

/// <summary>
/// Google Gemini over its REST API. The key travels in a header, so it never shows up in logged URLs.
/// </summary>
internal sealed class GeminiClient(HttpClient http, IOptions<GeminiSettings> options, ILogger<GeminiClient> logger)
    : IChatModel, ITextEmbedder
{
    public const string ApiKeyHeader = "x-goog-api-key";

    /// <summary>Gemini accepts at most this many texts per batch request.</summary>
    private const int EmbeddingBatchSize = 100;

    private readonly GeminiSettings _settings = options.Value;

    public async Task<string?> GenerateAsync(string prompt, CancellationToken cancellationToken)
    {
        var body = new
        {
            contents = new[] { new { parts = new[] { new { text = prompt } } } },
            generationConfig = new { temperature = 0.7, topP = 0.95, maxOutputTokens = 2048 }
        };

        foreach (var model in _settings.ChatModels)
        {
            using var reply = await PostAsync($"models/{model}:generateContent", body, cancellationToken);
            if (reply is not null && TryReadText(reply.RootElement, out var text))
                return text;

            logger.LogWarning("Gemini model {Model} gave no answer", model);
        }

        return null;
    }

    public async Task<IReadOnlyList<float[]>?> EmbedAsync(IReadOnlyList<string> texts, CancellationToken cancellationToken)
    {
        var vectors = new List<float[]>(texts.Count);
        var model = $"models/{_settings.EmbeddingModel}";

        foreach (var batch in texts.Chunk(EmbeddingBatchSize))
        {
            var body = new
            {
                requests = batch.Select(text => new { model, content = new { parts = new[] { new { text } } } })
            };

            using var reply = await PostAsync($"{model}:batchEmbedContents", body, cancellationToken);
            if (reply is null || !reply.RootElement.TryGetProperty("embeddings", out var embeddings))
                return null;

            vectors.AddRange(embeddings.EnumerateArray().Select(e => e
                .GetProperty("values")
                .EnumerateArray()
                .Select(v => v.GetSingle())
                .ToArray()));
        }

        return vectors.Count == texts.Count ? vectors : null;
    }

    /// <summary>The parsed reply, or null when Gemini could not be reached or refused the request.</summary>
    private async Task<JsonDocument?> PostAsync(string path, object body, CancellationToken cancellationToken)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(body) };
            request.Headers.Add(ApiKeyHeader, _settings.ApiKey);

            using var response = await http.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Gemini {Path} returned {Status}", path, (int)response.StatusCode);
                return null;
            }

            return await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException
                                              || (exception is TaskCanceledException && !cancellationToken.IsCancellationRequested))
        {
            logger.LogWarning(exception, "Gemini {Path} failed", path);
            return null;
        }
    }

    private static bool TryReadText(JsonElement root, out string text)
    {
        text = string.Empty;
        if (!root.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
            return false;

        if (!candidates[0].TryGetProperty("content", out var content)
            || !content.TryGetProperty("parts", out var parts)
            || parts.GetArrayLength() == 0
            || !parts[0].TryGetProperty("text", out var value))
            return false;

        text = value.GetString() ?? string.Empty;
        return text.Length > 0;
    }
}
