using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.ProductReviews.Commands.UpdateReview;

/// <summary>Staff edit any review; a customer only those left with the phone number on their profile.</summary>
public sealed record UpdateReviewCommand(int ReviewId, string? Content) : IRequest<Result>;
