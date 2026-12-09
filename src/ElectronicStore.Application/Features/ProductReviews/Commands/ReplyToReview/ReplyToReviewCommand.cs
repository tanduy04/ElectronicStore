using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.ProductReviews.Commands.ReplyToReview;

/// <summary>Staff answer a review, which also approves it.</summary>
public sealed record ReplyToReviewCommand(int ParentId, string? Content) : IRequest<Result>, ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> ICacheInvalidatingCommand.CacheTagsToInvalidate => [CacheTags.Products];
}
