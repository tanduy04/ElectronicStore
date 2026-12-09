using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Chatbot.Commands.SendChatMessage;

/// <summary>Continues the visitor's conversation; the question and the answer join the history.</summary>
public sealed record SendChatMessageCommand(string Message) : IRequest<Result<ChatReply>>;
