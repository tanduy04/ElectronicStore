using FluentValidation;

namespace ElectronicStore.Application.Features.Chatbot.Queries.AskChatbot;

internal sealed class AskChatbotQueryValidator : AbstractValidator<AskChatbotQuery>
{
    public AskChatbotQueryValidator()
    {
        RuleFor(q => q.Message).ValidChatMessage();
    }
}
