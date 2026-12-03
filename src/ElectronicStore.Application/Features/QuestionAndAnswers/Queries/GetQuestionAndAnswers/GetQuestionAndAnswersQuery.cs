using MediatR;

namespace ElectronicStore.Application.Features.QuestionAndAnswers.Queries.GetQuestionAndAnswers;

/// <summary>Every question, newest first.</summary>
public sealed record GetQuestionAndAnswersQuery : IRequest<IReadOnlyList<QuestionAndAnswerResponse>>;
