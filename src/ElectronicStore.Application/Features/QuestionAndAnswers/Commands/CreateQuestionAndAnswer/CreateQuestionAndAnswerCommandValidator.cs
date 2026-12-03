using FluentValidation;

namespace ElectronicStore.Application.Features.QuestionAndAnswers.Commands.CreateQuestionAndAnswer;

internal sealed class CreateQuestionAndAnswerCommandValidator : AbstractValidator<CreateQuestionAndAnswerCommand>
{
    public CreateQuestionAndAnswerCommandValidator()
    {
        RuleFor(c => c.Question).QuestionRules();
        RuleFor(c => c.Answer).AnswerRules();
    }
}
