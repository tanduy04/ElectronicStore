using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Images;
using ElectronicStore.Application.Common.Results;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Banners;

/// <summary>Renames the banner; the picture is replaced only when a new one is sent.</summary>
public sealed record UpdateBannerCommand(int BannerId, string? BannerName, ImageUpload? Image)
    : IRequest<Result<BannerResponse>>;

internal sealed class UpdateBannerCommandValidator : AbstractValidator<UpdateBannerCommand>
{
    public UpdateBannerCommandValidator()
    {
        RuleFor(c => c.BannerName).NotEmpty().MaximumLength(200);
        RuleFor(c => c.Image).ValidImage();
    }
}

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
