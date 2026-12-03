using FluentValidation;

namespace ElectronicStore.Application.Features.QuestionAndAnswers.Commands.UpdateQuestionAndAnswer;

internal sealed class UpdateQuestionAndAnswerCommandValidator : AbstractValidator<UpdateQuestionAndAnswerCommand>
{
    public UpdateQuestionAndAnswerCommandValidator()
    {
        RuleFor(c => c.Question).QuestionRules();
        RuleFor(c => c.Answer).AnswerRules();
    }
}
