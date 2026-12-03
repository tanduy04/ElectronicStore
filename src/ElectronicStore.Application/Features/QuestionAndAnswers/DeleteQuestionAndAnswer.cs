using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.QuestionAndAnswers;

public sealed record DeleteQuestionAndAnswerCommand(int Id) : IRequest<Result>;

internal sealed class DeleteQuestionAndAnswerCommandHandler(IAppDbContext db)
    : IRequestHandler<DeleteQuestionAndAnswerCommand, Result>
{
    public async Task<Result> Handle(DeleteQuestionAndAnswerCommand request, CancellationToken cancellationToken)
    {
        var qna = await db.QuestionAndAnswers.FirstOrDefaultAsync(q => q.Id == request.Id, cancellationToken);
        if (qna is null)
            return QuestionAndAnswerErrors.NotFound;

        db.QuestionAndAnswers.Remove(qna);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
