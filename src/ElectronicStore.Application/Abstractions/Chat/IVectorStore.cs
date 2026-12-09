namespace ElectronicStore.Application.Abstractions.Chat;

/// <summary>The store's knowledge base (Q&amp;A pairs), searched by meaning rather than by words.</summary>
public interface IVectorStore
{
    /// <summary>Creates the collection when it does not exist yet.</summary>
    Task EnsureCreatedAsync(CancellationToken cancellationToken);

    /// <summary>Adds or replaces the entries and returns how many were indexed.</summary>
    Task<int> IndexAsync(IReadOnlyList<KnowledgeEntry> entries, CancellationToken cancellationToken);

    /// <summary>Removes every entry.</summary>
    Task ClearAsync(CancellationToken cancellationToken);

    /// <summary>The entries closest to <paramref name="query"/>; empty when the store cannot be reached.</summary>
    Task<IReadOnlyList<KnowledgeMatch>> SearchAsync(string query, int limit, CancellationToken cancellationToken);
}

public sealed record KnowledgeEntry(string Question, string Answer);

public sealed record KnowledgeMatch(string Question, string Answer, double Score);
