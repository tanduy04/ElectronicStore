using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.QuestionAndAnswers.Commands.UpdateQuestionAndAnswer;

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
