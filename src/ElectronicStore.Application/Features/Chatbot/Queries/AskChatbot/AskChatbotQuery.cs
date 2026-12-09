using MediatR;

namespace ElectronicStore.Application.Features.Chatbot.Queries.AskChatbot;

/// <summary>
/// Answers one question: product questions from the catalog, everything else from the knowledge base.
/// </summary>
public sealed record AskChatbotQuery(string Message) : IRequest<ChatbotAnswer>;
