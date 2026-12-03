using FluentValidation;

namespace ElectronicStore.Application.Features.ProductReviews.Commands.ReplyToReview;

internal sealed class ReplyToReviewCommandValidator : AbstractValidator<ReplyToReviewCommand>
{
    public ReplyToReviewCommandValidator()
    {
        RuleFor(c => c.ParentId).GreaterThan(0);
        RuleFor(c => c.Content).NotEmpty();
    }
}
