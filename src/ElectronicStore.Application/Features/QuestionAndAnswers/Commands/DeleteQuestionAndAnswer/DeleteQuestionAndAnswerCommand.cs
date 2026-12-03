using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.QuestionAndAnswers.Commands.DeleteQuestionAndAnswer;

public sealed record DeleteQuestionAndAnswerCommand(int Id) : IRequest<Result>;
