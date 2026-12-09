using ElectronicStore.Application.Features.Chatbot.Commands.SendChatMessage;
using ElectronicStore.Application.Features.Chatbot.Queries.GetChatHistory;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

/// <summary>Chatbot that remembers the conversation in the visitor's session.</summary>
[Route("api/[controller]")]
public sealed class ChatbotBaseController(ISender sender) : ApiController(sender)
{
    [HttpGet("historyy")]
    public async Task<IActionResult> GetChatHistory(CancellationToken cancellationToken) =>
        Ok(await Sender.Send(new GetChatHistoryQuery(), cancellationToken));

    [HttpPost("send")]
    public async Task<IActionResult> SendMessage([FromBody] SendChatMessageCommand command, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(command, cancellationToken));
}
