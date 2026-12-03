using ElectronicStore.Application.Common.Results;

namespace ElectronicStore.Application.Features.ProductReviews;

internal static class ProductReviewErrors
{
    public static readonly Error NotFound = Error.NotFound("ProductReview.NotFound", "Review not found.");

    public static readonly Error NoneFound = Error.NotFound("ProductReview.NoneFound", "No reviews found.");

    public static readonly Error ProductNotFound = Error.NotFound("ProductReview.ProductNotFound", "Product not found.");

    public static readonly Error ReplyToReply =
        Error.Validation("ProductReview.ReplyToReply", "A staff reply cannot be answered.");

    public static readonly Error NotYours =
        Error.Forbidden("ProductReview.Forbidden", "You can only edit reviews left with your phone number.");
}
