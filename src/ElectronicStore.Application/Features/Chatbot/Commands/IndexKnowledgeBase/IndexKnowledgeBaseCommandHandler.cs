using ElectronicStore.Application.Abstractions.Chat;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Chatbot.Commands.IndexKnowledgeBase;

internal sealed class IndexKnowledgeBaseCommandHandler(IKnowledgeSource source, IVectorStore knowledgeBase)
    : IRequestHandler<IndexKnowledgeBaseCommand, Result<KnowledgeIndexResult>>
{
    public async Task<Result<KnowledgeIndexResult>> Handle(IndexKnowledgeBaseCommand request, CancellationToken cancellationToken)
    {
        var entries = await source.LoadAsync(cancellationToken);
        if (entries is null)
            return ChatbotErrors.KnowledgeSourceNotFound;

        await knowledgeBase.EnsureCreatedAsync(cancellationToken);
        var indexed = await knowledgeBase.IndexAsync(entries, cancellationToken);

        return new KnowledgeIndexResult(entries.Count, indexed);
    }
}
