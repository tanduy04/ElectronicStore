using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Chatbot.Commands.IndexKnowledgeBase;

/// <summary>Loads the Q&amp;A file into the knowledge base; entries already there are replaced.</summary>
public sealed record IndexKnowledgeBaseCommand : IRequest<Result<KnowledgeIndexResult>>;
