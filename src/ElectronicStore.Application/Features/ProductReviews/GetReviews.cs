using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.ProductReviews;

/// <summary>Customer reviews of every product by approval status, newest first, for moderation.</summary>
public sealed record GetReviewsQuery(bool IsActive) : IRequest<Result<IReadOnlyList<ProductReviewResponse>>>;

internal sealed class GetReviewsQueryHandler(IAppDbContext db)
    : IRequestHandler<GetReviewsQuery, Result<IReadOnlyList<ProductReviewResponse>>>
{
    public async Task<Result<IReadOnlyList<ProductReviewResponse>>> Handle(
        GetReviewsQuery request, CancellationToken cancellationToken)
    {
        var reviews = await db.ProductReviews
            .AsNoTracking()
            .Where(r => r.ParentId == null && r.IsActive == request.IsActive)
            .OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.ReviewId)
            .Select(ProductReviewMappings.ToResponse(db.ProductReviews))
            .ToListAsync(cancellationToken);

        return reviews.Count == 0 ? ProductReviewErrors.NoneFound : reviews;
    }
}
