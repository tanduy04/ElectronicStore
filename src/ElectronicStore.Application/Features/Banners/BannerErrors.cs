using ElectronicStore.Application.Common.Results;

namespace ElectronicStore.Application.Features.Banners;

internal static class BannerErrors
{
    public static readonly Error NotFound = Error.NotFound("Banner.NotFound", "Banner not found.");
}
