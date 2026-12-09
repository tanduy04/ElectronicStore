using System.ComponentModel.DataAnnotations;

namespace ElectronicStore.Infrastructure.Options;

public sealed class QdrantSettings
{
    public const string SectionName = "Qdrant";

    [Required]
    public string Host { get; init; } = string.Empty;

    [Range(1, 65535)]
    public int Port { get; init; }

    [Required]
    public string Collection { get; init; } = "qa_collection";

    /// <summary>Must match the embedding model: gemini-embedding-001 returns 3072 values.</summary>
    [Range(1, 65536)]
    public int VectorSize { get; init; } = 3072;
}
