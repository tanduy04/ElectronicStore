using FluentValidation;

namespace ElectronicStore.Application.Features.Chatbot;

internal static class ChatMessageRules
{
    /// <summary>Long enough for any real question, short enough to keep model calls cheap.</summary>
    public const int MaxLength = 1000;

    public static IRuleBuilderOptions<T, string> ValidChatMessage<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().MaximumLength(MaxLength);
}
