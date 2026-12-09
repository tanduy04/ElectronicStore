using ElectronicStore.Application.Abstractions.Caching;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Caching;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Banners.Commands.UpdateBanner;

/// <summary>Renames the banner; the picture is replaced only when a new one is sent.</summary>
public sealed record UpdateBannerCommand(int BannerId, string? BannerName, ImageUpload? Image)
    : IRequest<Result<BannerResponse>>, ICacheInvalidatingCommand
{
    IReadOnlyCollection<string> ICacheInvalidatingCommand.CacheTagsToInvalidate => [CacheTags.Banners];
}
