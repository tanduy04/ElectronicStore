using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.ProductReviews.Queries.GetProductReviews;

internal sealed class GetProductReviewsQueryHandler(IAppDbContext db, ICurrentUser user)
    : IRequestHandler<GetProductReviewsQuery, Result<IReadOnlyList<ProductReviewResponse>>>
{
    public async Task<Result<IReadOnlyList<ProductReviewResponse>>> Handle(
        GetProductReviewsQuery request, CancellationToken cancellationToken)
    {
        var reviews = await db.ProductReviews
            .AsNoTracking()
            .Where(r => r.ProductId == request.ProductId && r.ParentId == null && r.IsActive)
            .OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.ReviewId)
            .Select(ProductReviewMappings.ToResponse(db.ProductReviews))
            .ToListAsync(cancellationToken);

        if (reviews.Count == 0)
            return ProductReviewErrors.NoneFound;

        var isStaff = user.IsStaff();
        return reviews.Select(r => r.ForViewer(isStaff)).ToList();
    }
}
