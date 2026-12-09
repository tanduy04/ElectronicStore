using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Banners.Commands.DeleteBanner;

/// <summary>Soft delete; the picture is kept so the banner can be restored.</summary>
public sealed record DeleteBannerCommand(int BannerId) : IRequest<Result>, ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> ICacheInvalidatingCommand.CacheTagsToInvalidate => [CacheTags.Banners];
}
