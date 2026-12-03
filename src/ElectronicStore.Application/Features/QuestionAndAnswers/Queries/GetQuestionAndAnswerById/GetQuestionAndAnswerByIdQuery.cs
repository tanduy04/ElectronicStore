using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.QuestionAndAnswers.Queries.GetQuestionAndAnswerById;

public sealed record GetQuestionAndAnswerByIdQuery(int Id) : IRequest<Result<QuestionAndAnswerResponse>>;
