using ElectronicStore.Application.Features.ProductReviews.Commands.CreateReview;
using ElectronicStore.Application.Features.ProductReviews.Commands.ReplyToReview;

namespace ElectronicStore.Api.Dto;

/// <summary>Form a shopper sends to review a product; validated by the use case.</summary>
public sealed class NewProductReviewDto
{
    public int ProductId { get; set; }

    public string? FullName { get; set; }

    public string? Phone { get; set; }

    public int Rating { get; set; }

    public string? Content { get; set; }

    public CreateReviewCommand ToCommand() => new(ProductId, FullName, Phone, Rating, Content);
}

/// <summary>Form staff send to answer a review.</summary>
public sealed class ReplyReviewDto
{
    public int ParentID { get; set; }

    public string? Content { get; set; }

    public ReplyToReviewCommand ToCommand() => new(ParentID, Content);
}
