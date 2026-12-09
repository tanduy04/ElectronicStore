using System.Text.Json;
using ElectronicStore.Application.Abstractions.Chat;

namespace ElectronicStore.Api.Chat;

/// <summary>Keeps the conversation in the visitor's session, so it needs no account.</summary>
internal sealed class SessionChatHistory(IHttpContextAccessor accessor) : IChatHistory
{
    private const string Key = "ChatHistory";

    private ISession Session => accessor.HttpContext?.Session
        ?? throw new InvalidOperationException("The chat history needs an HTTP request with a session.");

    public IReadOnlyList<ChatMessage> Load()
    {
        var json = Session.GetString(Key);
        if (json is null)
            return [];

        try
        {
            return JsonSerializer.Deserialize<List<ChatMessage>>(json) ?? [];
        }
        catch (JsonException)
        {
            // A history written by an older version: start a new conversation.
            return [];
        }
    }

    public void Save(IReadOnlyList<ChatMessage> messages) =>
        Session.SetString(Key, JsonSerializer.Serialize(messages));
}
