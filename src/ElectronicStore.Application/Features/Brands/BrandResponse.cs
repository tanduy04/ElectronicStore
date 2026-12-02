using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Domain.Entities;

namespace ElectronicStore.Application.Features.Brands;

public sealed record BrandResponse(int BrandId, string BrandName, string ImageUrl, bool IsActive);

internal static class BrandMappings
{
    public static BrandResponse ToResponse(this Brand brand, IImageStorage images) =>
        new(brand.BrandId, brand.BrandName, images.GetUrl(ImageFolder.Brands, brand.BrandImage), brand.IsActive);
}
