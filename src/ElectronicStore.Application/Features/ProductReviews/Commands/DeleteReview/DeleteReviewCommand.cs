using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.ProductReviews.Commands.DeleteReview;

/// <summary>Moves the review to the recycle bin; restoring it brings its replies back too.</summary>
public sealed record DeleteReviewCommand(int ReviewId) : IRequest<Result>;
