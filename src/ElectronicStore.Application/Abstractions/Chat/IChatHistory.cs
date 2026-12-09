namespace ElectronicStore.Application.Abstractions.Chat;

/// <summary>The conversation of the current visitor.</summary>
public interface IChatHistory
{
    IReadOnlyList<ChatMessage> Load();

    void Save(IReadOnlyList<ChatMessage> messages);
}

/// <param name="Role"><see cref="ChatRoles.User"/> or <see cref="ChatRoles.Model"/>.</param>
/// <param name="Products">The products the model suggested, if any.</param>
public sealed record ChatMessage(string Role, string Content, IReadOnlyList<ChatProduct>? Products, DateTime Timestamp);

public sealed record ChatProduct(int Id, string Name, decimal Price, string? ImageUrl);

public static class ChatRoles
{
    public const string User = "user";
    public const string Model = "model";
}
