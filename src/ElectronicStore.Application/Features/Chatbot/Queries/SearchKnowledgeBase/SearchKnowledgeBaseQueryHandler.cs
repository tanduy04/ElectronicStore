using ElectronicStore.Application.Abstractions.Chat;
using MediatR;

namespace ElectronicStore.Application.Features.Chatbot.Queries.SearchKnowledgeBase;

internal sealed class SearchKnowledgeBaseQueryHandler(IVectorStore knowledgeBase)
    : IRequestHandler<SearchKnowledgeBaseQuery, IReadOnlyList<KnowledgeMatch>>
{
    private const int MatchCount = 5;

    public Task<IReadOnlyList<KnowledgeMatch>> Handle(SearchKnowledgeBaseQuery request, CancellationToken cancellationToken) =>
        knowledgeBase.SearchAsync(request.Message, MatchCount, cancellationToken);
}
