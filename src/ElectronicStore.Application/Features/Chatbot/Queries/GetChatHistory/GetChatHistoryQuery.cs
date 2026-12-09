using MediatR;

namespace ElectronicStore.Application.Features.Chatbot.Queries.GetChatHistory;

/// <summary>The visitor's conversation with the chatbot.</summary>
public sealed record GetChatHistoryQuery : IRequest<IReadOnlyList<ChatHistoryItem>>;
