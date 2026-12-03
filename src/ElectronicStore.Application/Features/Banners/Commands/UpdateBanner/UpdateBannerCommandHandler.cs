using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Images;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Banners.Commands.UpdateBanner;

internal sealed class UpdateBannerCommandHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<UpdateBannerCommand, Result<BannerResponse>>
{
    public async Task<Result<BannerResponse>> Handle(UpdateBannerCommand request, CancellationToken cancellationToken)
    {
        var banner = await db.Banners.FirstOrDefaultAsync(b => b.BannerId == request.BannerId, cancellationToken);
        if (banner is null)
            return BannerErrors.NotFound;

        banner.Rename(request.BannerName!);

        await db.SaveChangesWithImageAsync(
            images, ImageFolder.Banners, request.Image, banner.ImageUrl, banner.ChangeImage, cancellationToken);

        return banner.ToResponse(images);
    }
}
