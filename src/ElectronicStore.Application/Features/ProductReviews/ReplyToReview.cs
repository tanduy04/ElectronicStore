using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.ProductReviews;

/// <summary>Staff answer a review, which also approves it.</summary>
public sealed record ReplyToReviewCommand(int ParentId, string? Content) : IRequest<Result>;

internal sealed class ReplyToReviewCommandValidator : AbstractValidator<ReplyToReviewCommand>
{
    public ReplyToReviewCommandValidator()
    {
        RuleFor(c => c.ParentId).GreaterThan(0);
        RuleFor(c => c.Content).NotEmpty();
    }
}

internal sealed class ReplyToReviewCommandHandler(IAppDbContext db) : IRequestHandler<ReplyToReviewCommand, Result>
{
    public async Task<Result> Handle(ReplyToReviewCommand request, CancellationToken cancellationToken)
    {
        var review = await db.ProductReviews.FirstOrDefaultAsync(r => r.ReviewId == request.ParentId, cancellationToken);
        if (review is null)
            return ProductReviewErrors.NotFound;

        if (review.IsReply)
            return ProductReviewErrors.ReplyToReply;

        db.ProductReviews.Add(review.Reply(request.Content!));
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
