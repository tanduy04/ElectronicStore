using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.ProductReviews.Commands.ReplyToReview;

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
