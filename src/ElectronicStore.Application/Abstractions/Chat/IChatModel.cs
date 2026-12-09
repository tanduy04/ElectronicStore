namespace ElectronicStore.Application.Abstractions.Chat;

/// <summary>A large language model that answers a prompt in plain text.</summary>
public interface IChatModel
{
    /// <summary>The model's reply, or null when no model could answer.</summary>
    Task<string?> GenerateAsync(string prompt, CancellationToken cancellationToken);
}
