using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.ProductReviews.Commands.CreateReview;

/// <summary>Anyone may review a product; the review stays hidden until staff approve it.</summary>
public sealed record CreateReviewCommand(int ProductId, string? FullName, string? Phone, int Rating, string? Content)
    : IRequest<Result>, ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> ICacheInvalidatingCommand.CacheTagsToInvalidate => [CacheTags.Products];
}
