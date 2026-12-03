using ElectronicStore.Application.Common.Images;
using FluentValidation;

namespace ElectronicStore.Application.Features.Banners.Commands.UpdateBanner;

internal sealed class UpdateBannerCommandValidator : AbstractValidator<UpdateBannerCommand>
{
    public UpdateBannerCommandValidator()
    {
        RuleFor(c => c.BannerName).NotEmpty().MaximumLength(200);
        RuleFor(c => c.Image).ValidImage();
    }
}
