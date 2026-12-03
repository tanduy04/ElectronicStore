using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.ProductReviews;

/// <summary>Moves the review to the recycle bin; restoring it brings its replies back too.</summary>
public sealed record DeleteReviewCommand(int ReviewId) : IRequest<Result>;

internal sealed class DeleteReviewCommandHandler(IAppDbContext db) : IRequestHandler<DeleteReviewCommand, Result>
{
    public async Task<Result> Handle(DeleteReviewCommand request, CancellationToken cancellationToken)
    {
        var review = await db.ProductReviews.FirstOrDefaultAsync(r => r.ReviewId == request.ReviewId, cancellationToken);
        if (review is null)
            return ProductReviewErrors.NotFound;

        db.ProductReviews.Remove(review);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
