using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.ProductReviews.Commands.UpdateReview;

/// <summary>Staff edit any review; a customer only those left with the phone number on their profile.</summary>
public sealed record UpdateReviewCommand(int ReviewId, string? Content) : IRequest<Result>, ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> ICacheInvalidatingCommand.CacheTagsToInvalidate => [CacheTags.Products];
}
