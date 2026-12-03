using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.QuestionAndAnswers.Commands.CreateQuestionAndAnswer;

public sealed record CreateQuestionAndAnswerCommand(string? Question, string? Answer) : IRequest<Result>;
