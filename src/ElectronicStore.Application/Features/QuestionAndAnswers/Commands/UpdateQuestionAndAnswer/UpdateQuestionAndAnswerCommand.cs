using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.QuestionAndAnswers.Commands.UpdateQuestionAndAnswer;

public sealed record UpdateQuestionAndAnswerCommand(int Id, string? Question, string? Answer) : IRequest<Result>;
