using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.QuestionAndAnswers;

public sealed record UpdateQuestionAndAnswerCommand(int Id, string? Question, string? Answer) : IRequest<Result>;

internal sealed class UpdateQuestionAndAnswerCommandValidator : AbstractValidator<UpdateQuestionAndAnswerCommand>
{
    public UpdateQuestionAndAnswerCommandValidator()
    {
        RuleFor(c => c.Question).QuestionRules();
        RuleFor(c => c.Answer).AnswerRules();
    }
}

internal sealed class UpdateQuestionAndAnswerCommandHandler(IAppDbContext db)
    : IRequestHandler<UpdateQuestionAndAnswerCommand, Result>
{
    public async Task<Result> Handle(UpdateQuestionAndAnswerCommand request, CancellationToken cancellationToken)
    {
        var qna = await db.QuestionAndAnswers.FirstOrDefaultAsync(q => q.Id == request.Id, cancellationToken);
        if (qna is null)
            return QuestionAndAnswerErrors.NotFound;

        qna.Update(request.Question!, request.Answer!);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
