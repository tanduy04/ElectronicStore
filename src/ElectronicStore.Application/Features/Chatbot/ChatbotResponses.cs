using System.Text.Json.Serialization;
using ElectronicStore.Application.Abstractions.Chat;

namespace ElectronicStore.Application.Features.Chatbot;

/// <summary>Answer of the knowledge base chatbot.</summary>
/// <param name="RetrievedContexts">The Q&amp;A pairs the answer was based on.</param>
public sealed record ChatbotAnswer(
    string Message,
    IReadOnlyList<KnowledgeMatch> RetrievedContexts,
    IReadOnlyList<ChatProduct>? Products,
    bool IsProductQuery,
    long ProcessingTimeMs);

/// <summary>Answer of the conversational chatbot; <see cref="Products"/> only for product questions.</summary>
public sealed record ChatReply(
    string Message,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<ChatProduct>? Products);

/// <summary>One message of the conversation as shown to the visitor.</summary>
public sealed record ChatHistoryItem(
    string Role,
    string Message,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<ChatProduct>? Products,
    DateTime Timestamp);

public sealed record KnowledgeIndexResult(int TotalDocuments, int IndexedDocuments);
