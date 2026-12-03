using FluentValidation;

namespace ElectronicStore.Application.Features.ProductReviews.Commands.UpdateReview;

internal sealed class UpdateReviewCommandValidator : AbstractValidator<UpdateReviewCommand>
{
    public UpdateReviewCommandValidator() => RuleFor(c => c.Content).NotEmpty();
}
