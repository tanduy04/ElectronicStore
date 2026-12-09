using System.Collections.Concurrent;
using ElectronicStore.Application.Abstractions.Chat;

namespace ElectronicStore.Api.IntegrationTests.Infrastructure;

/// <summary>Answers prompts with whatever the test set up, and remembers every prompt.</summary>
public sealed class FakeChatModel : IChatModel
{
    private readonly ConcurrentQueue<string> _prompts = new();

    /// <summary>Returns the reply for a prompt; null plays a model that cannot answer.</summary>
    public Func<string, string?> Reply { get; set; } = _ => null;

    public IReadOnlyCollection<string> Prompts => _prompts.ToArray();

    /// <summary>The intent prompt gets <paramref name="intentJson"/>, every other prompt <paramref name="answer"/>.</summary>
    public void Answer(string intentJson, string? answer = null) =>
        Reply = prompt => prompt.Contains("TRẢ VỀ CHỈ MỘT JSON") ? intentJson : answer;

    public void Reset()
    {
        Reply = _ => null;
        _prompts.Clear();
    }

    public Task<string?> GenerateAsync(string prompt, CancellationToken cancellationToken)
    {
        _prompts.Enqueue(prompt);
        return Task.FromResult(Reply(prompt));
    }
}
