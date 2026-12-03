using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Application.Features.Accounts;
using ElectronicStore.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.ProductReviews;

/// <summary>Anyone may review a product; the review stays hidden until staff approve it.</summary>
public sealed record CreateReviewCommand(int ProductId, string? FullName, string? Phone, int Rating, string? Content)
    : IRequest<Result>;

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

internal sealed class CreateReviewCommandHandler(IAppDbContext db) : IRequestHandler<CreateReviewCommand, Result>
{
    public async Task<Result> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
    {
        if (!await db.Products.AnyAsync(p => p.ProductId == request.ProductId, cancellationToken))
            return ProductReviewErrors.ProductNotFound;

        db.ProductReviews.Add(ProductReview.Submit(
            request.ProductId, request.FullName!, request.Phone!, request.Rating, request.Content!));
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
