using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Caching;
using MediatR;

namespace ElectronicStore.Application.Features.QuestionAndAnswers.Queries.GetQuestionAndAnswers;

/// <summary>Every question, newest first.</summary>
public sealed record GetQuestionAndAnswersQuery : IRequest<IReadOnlyList<QuestionAndAnswerResponse>>, ICacheableQuery
{
    string ICacheableQuery.CacheKey => "question-and-answers:list";

    IReadOnlyCollection<string> ICacheableQuery.CacheTags => [CacheTags.QuestionAndAnswers];

    TimeSpan ICacheableQuery.CacheDuration => CacheDurations.Catalog;
}
