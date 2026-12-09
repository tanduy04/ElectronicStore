using MediatR;

namespace ElectronicStore.Application.Features.Chatbot.Commands.ClearKnowledgeBase;

/// <summary>Empties the knowledge base.</summary>
public sealed record ClearKnowledgeBaseCommand : IRequest;
