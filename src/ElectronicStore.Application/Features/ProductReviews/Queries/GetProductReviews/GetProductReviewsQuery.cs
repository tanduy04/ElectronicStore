using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.ProductReviews.Queries.GetProductReviews;

/// <summary>Approved reviews of one product, newest first, as the storefront shows them.</summary>
public sealed record GetProductReviewsQuery(int ProductId) : IRequest<Result<IReadOnlyList<ProductReviewResponse>>>;
