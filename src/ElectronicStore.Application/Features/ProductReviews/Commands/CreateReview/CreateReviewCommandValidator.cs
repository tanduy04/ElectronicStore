using ElectronicStore.Application.Features.Accounts;
using ElectronicStore.Domain.Entities;
using FluentValidation;

namespace ElectronicStore.Application.Features.ProductReviews.Commands.CreateReview;

internal sealed class CreateReviewCommandValidator : AbstractValidator<CreateReviewCommand>
{
    public CreateReviewCommandValidator()
    {
        RuleFor(c => c.ProductId).GreaterThan(0);
        RuleFor(c => c.FullName).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Phone).PhoneNumber();
        RuleFor(c => c.Rating).InclusiveBetween(ProductReview.MinRating, ProductReview.MaxRating);
        RuleFor(c => c.Content).NotEmpty();
    }
}
