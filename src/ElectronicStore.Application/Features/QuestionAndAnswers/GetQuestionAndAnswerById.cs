using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.QuestionAndAnswers;

public sealed record GetQuestionAndAnswerByIdQuery(int Id) : IRequest<Result<QuestionAndAnswerResponse>>;

internal sealed class GetQuestionAndAnswerByIdQueryHandler(IAppDbContext db)
    : IRequestHandler<GetQuestionAndAnswerByIdQuery, Result<QuestionAndAnswerResponse>>
{
    public async Task<Result<QuestionAndAnswerResponse>> Handle(
        GetQuestionAndAnswerByIdQuery request, CancellationToken cancellationToken)
    {
        var qna = await db.QuestionAndAnswers
            .AsNoTracking()
            .Where(q => q.Id == request.Id)
            .Select(QuestionAndAnswerMappings.ToResponse)
            .FirstOrDefaultAsync(cancellationToken);

        return qna is null ? QuestionAndAnswerErrors.NotFound : qna;
    }
}
