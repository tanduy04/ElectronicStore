using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using MediatR;

namespace ElectronicStore.Application.Features.QuestionAndAnswers.Commands.CreateQuestionAndAnswer;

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
