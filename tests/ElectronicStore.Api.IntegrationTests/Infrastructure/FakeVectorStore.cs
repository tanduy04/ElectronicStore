using System.Collections.Concurrent;
using ElectronicStore.Application.Abstractions.Chat;

namespace ElectronicStore.Api.IntegrationTests.Infrastructure;

/// <summary>An in-memory knowledge base: every entry matches, in the order it was indexed.</summary>
public sealed class FakeVectorStore : IVectorStore
{
    private readonly ConcurrentDictionary<string, KnowledgeEntry> _entries = new();

    public IReadOnlyCollection<KnowledgeEntry> Entries => _entries.Values.ToArray();

    public void Add(params KnowledgeEntry[] entries)
    {
        foreach (var entry in entries)
            _entries[entry.Question] = entry;
    }

    public Task EnsureCreatedAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public Task<int> IndexAsync(IReadOnlyList<KnowledgeEntry> entries, CancellationToken cancellationToken)
    {
        Add([.. entries]);
        return Task.FromResult(entries.Count);
    }

    public Task ClearAsync(CancellationToken cancellationToken)
    {
        _entries.Clear();
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<KnowledgeMatch>> SearchAsync(string query, int limit, CancellationToken cancellationToken)
    {
        IReadOnlyList<KnowledgeMatch> matches = _entries.Values
            .Take(limit)
            .Select(e => new KnowledgeMatch(e.Question, e.Answer, 0.9))
            .ToList();
        return Task.FromResult(matches);
    }
}
