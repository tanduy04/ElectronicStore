using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Domain.Entities;

namespace ElectronicStore.Application.Features.Banners;

public sealed record BannerResponse(int BannerId, string? BannerName, string ImageUrl);

internal static class BannerMappings
{
    public static BannerResponse ToResponse(this Banner banner, IImageStorage images) =>
        new(banner.BannerId, banner.BannerName, images.GetUrl(ImageFolder.Banners, banner.ImageUrl));
}
