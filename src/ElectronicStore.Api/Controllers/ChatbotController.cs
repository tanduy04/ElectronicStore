using ElectronicStore.Application.Features.Chatbot.Queries.AskChatbot;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

/// <summary>Chatbot that answers from the catalog and the knowledge base, without memory.</summary>
[Route("api/[controller]")]
public sealed class ChatbotController(ISender sender) : ApiController(sender)
{
    [HttpPost("send")]
    public async Task<IActionResult> AskQuestion([FromBody] AskChatbotQuery query, CancellationToken cancellationToken) =>
        Ok(await Sender.Send(query, cancellationToken));
}
