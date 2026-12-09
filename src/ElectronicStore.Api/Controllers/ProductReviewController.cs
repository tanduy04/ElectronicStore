using ElectronicStore.Api.Dto;
using ElectronicStore.Application.Features.ProductReviews.Commands.DeleteReview;
using ElectronicStore.Application.Features.ProductReviews.Commands.UpdateReview;
using ElectronicStore.Application.Features.ProductReviews.Queries.GetProductReviews;
using ElectronicStore.Application.Features.ProductReviews.Queries.GetReviews;
using ElectronicStore.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicStore.Api.Controllers;

[Route("api/[controller]")]
public sealed class ProductReviewController(ISender sender) : ApiController(sender)
{
    private const string CreatedMessage = "Review created successfully.";

    /// <summary>Reviews waiting for approval (<c>isactive=false</c>) or already shown.</summary>
    [HttpGet]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> GetAllReviews(bool isactive = false, CancellationToken cancellationToken = default) =>
        FromResult(await Sender.Send(new GetReviewsQuery(isactive), cancellationToken));

    [HttpDelete]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> DeleteReview(int reviewId, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new DeleteReviewCommand(reviewId), cancellationToken), "Review deleted successfully.");

    [HttpPost("replyReview")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> ReplyReview([FromForm] ReplyReviewDto dto, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(dto.ToCommand(), cancellationToken), CreatedMessage);

    [HttpGet("ByProduct/{productId}")]
    public async Task<IActionResult> GetReviewsByProductId(int productId, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new GetProductReviewsQuery(productId), cancellationToken));

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromForm] NewProductReviewDto dto, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(dto.ToCommand(), cancellationToken), CreatedMessage);

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, [FromForm] string? content, CancellationToken cancellationToken) =>
        FromResult(await Sender.Send(new UpdateReviewCommand(id, content), cancellationToken), "Review updated successfully.");
}
