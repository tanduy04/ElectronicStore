using FluentValidation;

namespace ElectronicStore.Application.Features.Chatbot.Queries.SearchKnowledgeBase;

internal sealed class SearchKnowledgeBaseQueryValidator : AbstractValidator<SearchKnowledgeBaseQuery>
{
    public SearchKnowledgeBaseQueryValidator()
    {
        RuleFor(q => q.Message).ValidChatMessage();
    }
}
