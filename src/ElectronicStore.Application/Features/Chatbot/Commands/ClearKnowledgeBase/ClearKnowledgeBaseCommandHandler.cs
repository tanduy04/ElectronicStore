using ElectronicStore.Application.Abstractions.Chat;
using MediatR;

namespace ElectronicStore.Application.Features.Chatbot.Commands.ClearKnowledgeBase;

internal sealed class ClearKnowledgeBaseCommandHandler(IVectorStore knowledgeBase) : IRequestHandler<ClearKnowledgeBaseCommand>
{
    public Task Handle(ClearKnowledgeBaseCommand request, CancellationToken cancellationToken) =>
        knowledgeBase.ClearAsync(cancellationToken);
}
