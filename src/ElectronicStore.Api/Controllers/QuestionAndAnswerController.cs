using ElectronicStore.Api.Dto;
using ElectronicStore.Application.Features.QuestionAndAnswers.Commands.CreateQuestionAndAnswer;
using ElectronicStore.Application.Features.QuestionAndAnswers.Commands.DeleteQuestionAndAnswer;
using ElectronicStore.Application.Features.QuestionAndAnswers.Commands.UpdateQuestionAndAnswer;
using ElectronicStore.Application.Features.QuestionAndAnswers.Queries.GetQuestionAndAnswerById;
using ElectronicStore.Application.Features.QuestionAndAnswers.Queries.GetQuestionAndAnswers;
using ElectronicStore.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

[Route("api/[controller]")]
public sealed class QuestionAndAnswerController(ISender sender) : ApiController(sender)
{
    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Success(await Sender.Send(new GetQuestionAndAnswersQuery(), cancellationToken));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new GetQuestionAndAnswerByIdQuery(id), cancellationToken));

    [HttpPost]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Create([FromBody] QuestionAndAnswerDto dto, CancellationToken cancellationToken) =>
        FromResult(
            await Sender.Send(new CreateQuestionAndAnswerCommand(dto.Question, dto.Answer), cancellationToken),
            "Question created successfully.");

    [HttpPut("{id}")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Update(int id, [FromBody] QuestionAndAnswerDto dto, CancellationToken cancellationToken) =>
        FromResult(
            await Sender.Send(new UpdateQuestionAndAnswerCommand(id, dto.Question, dto.Answer), cancellationToken),
            "Question updated successfully.");

    [HttpDelete("{id}")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new DeleteQuestionAndAnswerCommand(id), cancellationToken), "Question deleted successfully.");
}
