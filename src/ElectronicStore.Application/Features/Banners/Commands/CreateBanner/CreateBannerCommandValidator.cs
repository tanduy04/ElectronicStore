using ElectronicStore.Application.Common.Images;
using FluentValidation;

namespace ElectronicStore.Application.Features.Banners.Commands.CreateBanner;

internal sealed class CreateBannerCommandValidator : AbstractValidator<CreateBannerCommand>
{
    public CreateBannerCommandValidator()
    {
        RuleFor(c => c.BannerName).NotEmpty().MaximumLength(200);
        RuleFor(c => c.Image).NotNull().WithMessage(ImageUploadRules.InvalidImageMessage).ValidImage();
    }
}
