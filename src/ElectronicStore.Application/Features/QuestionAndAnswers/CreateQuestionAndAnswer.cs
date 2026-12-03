using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using FluentValidation;
using MediatR;

namespace ElectronicStore.Application.Features.QuestionAndAnswers;

public sealed record CreateQuestionAndAnswerCommand(string? Question, string? Answer) : IRequest<Result>;

internal sealed class CreateQuestionAndAnswerCommandValidator : AbstractValidator<CreateQuestionAndAnswerCommand>
{
    public CreateQuestionAndAnswerCommandValidator()
    {
        RuleFor(c => c.Question).QuestionRules();
        RuleFor(c => c.Answer).AnswerRules();
    }
}

internal sealed class CreateQuestionAndAnswerCommandHandler(IAppDbContext db)
    : IRequestHandler<CreateQuestionAndAnswerCommand, Result>
{
    public async Task<Result> Handle(CreateQuestionAndAnswerCommand request, CancellationToken cancellationToken)
    {
        db.QuestionAndAnswers.Add(QuestionAndAnswer.Create(request.Question!, request.Answer!));
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
