namespace ElectronicStore.Application.Abstractions.Chat;

/// <summary>Where the Q&amp;A pairs for the knowledge base are written down.</summary>
public interface IKnowledgeSource
{
    /// <summary>Every Q&amp;A pair, or null when the source does not exist.</summary>
    Task<IReadOnlyList<KnowledgeEntry>?> LoadAsync(CancellationToken cancellationToken);
}
