using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.ProductReviews.Queries.GetReviews;

/// <summary>Customer reviews of every product by approval status, newest first, for moderation.</summary>
public sealed record GetReviewsQuery(bool IsActive) : IRequest<Result<IReadOnlyList<ProductReviewResponse>>>;
