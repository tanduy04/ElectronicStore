using FluentValidation;

namespace ElectronicStore.Application.Features.Chatbot.Commands.SendChatMessage;

internal sealed class SendChatMessageCommandValidator : AbstractValidator<SendChatMessageCommand>
{
    public SendChatMessageCommandValidator()
    {
        RuleFor(c => c.Message).ValidChatMessage();
    }
}
