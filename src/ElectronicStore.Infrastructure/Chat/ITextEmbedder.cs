namespace ElectronicStore.Infrastructure.Chat;

/// <summary>Turns texts into vectors that are close when the texts mean the same.</summary>
internal interface ITextEmbedder
{
    /// <summary>One vector per text, in order; null when the texts could not be embedded.</summary>
    Task<IReadOnlyList<float[]>?> EmbedAsync(IReadOnlyList<string> texts, CancellationToken cancellationToken);
}
