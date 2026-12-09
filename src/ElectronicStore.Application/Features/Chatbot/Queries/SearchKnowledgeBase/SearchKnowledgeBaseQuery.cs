using ElectronicStore.Application.Abstractions.Chat;
using MediatR;

namespace ElectronicStore.Application.Features.Chatbot.Queries.SearchKnowledgeBase;

/// <summary>The knowledge base entries closest to a question, to check what the chatbot would use.</summary>
public sealed record SearchKnowledgeBaseQuery(string Message) : IRequest<IReadOnlyList<KnowledgeMatch>>;
