using ElectronicStore.Application.Features.Chatbot.Commands.ClearKnowledgeBase;
using ElectronicStore.Application.Features.Chatbot.Commands.IndexKnowledgeBase;
using ElectronicStore.Application.Features.Chatbot.Queries.SearchKnowledgeBase;
using ElectronicStore.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

/// <summary>Maintains the chatbot's knowledge base.</summary>
[Route("api/[controller]")]
[Authorize(Roles = RoleNames.Admin)]
public sealed class AdminController(ISender sender) : ApiController(sender)
{
    [HttpPost("index")]
    public async Task<IActionResult> IndexData(CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new IndexKnowledgeBaseCommand(), cancellationToken), result => new
        {
            Success = true,
            result.TotalDocuments,
            result.IndexedDocuments,
            Message = "Indexing completed successfully"
        });

    [HttpDelete("clear")]
    public async Task<IActionResult> ClearData(CancellationToken cancellationToken)
    {
        await Sender.Send(new ClearKnowledgeBaseCommand(), cancellationToken);
        return Ok(new { Success = true, Message = "Collection cleared successfully" });
    }

    [HttpPost("search")]
    public async Task<IActionResult> TestSearch([FromBody] SearchKnowledgeBaseQuery query, CancellationToken cancellationToken)
    {
        var contexts = await Sender.Send(query, cancellationToken);
        return Ok(new { Query = query.Message, FoundContexts = contexts.Count, Contexts = contexts });
    }
}
