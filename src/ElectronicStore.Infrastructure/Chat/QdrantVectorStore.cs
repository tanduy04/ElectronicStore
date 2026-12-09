using System.Security.Cryptography;
using System.Text;
using ElectronicStore.Application.Abstractions.Chat;
using ElectronicStore.Infrastructure.Options;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace ElectronicStore.Infrastructure.Chat;

/// <summary>Keeps the Q&amp;A pairs in a Qdrant collection, one point per question.</summary>
internal sealed class QdrantVectorStore(
    QdrantClient client, ITextEmbedder embedder, IOptions<QdrantSettings> options, ILogger<QdrantVectorStore> logger)
    : IVectorStore
{
    private const string QuestionField = "question";
    private const string AnswerField = "answer";

    private readonly QdrantSettings _settings = options.Value;

    public async Task EnsureCreatedAsync(CancellationToken cancellationToken)
    {
        if (await client.CollectionExistsAsync(_settings.Collection, cancellationToken))
            return;

        await client.CreateCollectionAsync(
            _settings.Collection,
            new VectorParams { Size = (ulong)_settings.VectorSize, Distance = Distance.Cosine },
            cancellationToken: cancellationToken);
    }

    public async Task<int> IndexAsync(IReadOnlyList<KnowledgeEntry> entries, CancellationToken cancellationToken)
    {
        if (entries.Count == 0)
            return 0;

        var vectors = await embedder.EmbedAsync(entries.Select(e => e.Question).ToList(), cancellationToken);
        if (vectors is null)
        {
            logger.LogWarning("Could not embed the knowledge base, nothing was indexed");
            return 0;
        }

        var points = entries
            .Zip(vectors, (entry, vector) => new PointStruct
            {
                Id = PointIdOf(entry.Question),
                Vectors = vector,
                Payload = { [QuestionField] = entry.Question, [AnswerField] = entry.Answer }
            })
            .ToList();

        await client.UpsertAsync(_settings.Collection, points, cancellationToken: cancellationToken);
        return points.Count;
    }

    public async Task ClearAsync(CancellationToken cancellationToken)
    {
        await client.DeleteCollectionAsync(_settings.Collection, cancellationToken: cancellationToken);
        await EnsureCreatedAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<KnowledgeMatch>> SearchAsync(string query, int limit, CancellationToken cancellationToken)
    {
        var vectors = await embedder.EmbedAsync([query], cancellationToken);
        if (vectors is null)
            return [];

        try
        {
            var points = await client.SearchAsync(
                _settings.Collection, vectors[0], limit: (ulong)limit, cancellationToken: cancellationToken);

            return points
                .Select(p => new KnowledgeMatch(p.Payload[QuestionField].StringValue, p.Payload[AnswerField].StringValue, p.Score))
                .ToList();
        }
        catch (RpcException exception)
        {
            logger.LogWarning(exception, "Qdrant search failed");
            return [];
        }
    }

    /// <summary>The same question always maps to the same point, so indexing again replaces instead of duplicating.</summary>
    private static PointId PointIdOf(string question) =>
        new() { Uuid = new Guid(SHA256.HashData(Encoding.UTF8.GetBytes(question)).AsSpan(0, 16)).ToString() };
}
