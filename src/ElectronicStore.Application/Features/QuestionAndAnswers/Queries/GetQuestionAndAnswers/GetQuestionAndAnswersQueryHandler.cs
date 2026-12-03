using ElectronicStore.Application.Abstractions.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.QuestionAndAnswers.Queries.GetQuestionAndAnswers;

internal sealed class GetQuestionAndAnswersQueryHandler(IAppDbContext db)
    : IRequestHandler<GetQuestionAndAnswersQuery, IReadOnlyList<QuestionAndAnswerResponse>>
{
    public async Task<IReadOnlyList<QuestionAndAnswerResponse>> Handle(
        GetQuestionAndAnswersQuery request, CancellationToken cancellationToken) =>
        await db.QuestionAndAnswers
            .AsNoTracking()
            .OrderByDescending(q => q.Id)
            .Select(QuestionAndAnswerMappings.ToResponse)
            .ToListAsync(cancellationToken);
}
