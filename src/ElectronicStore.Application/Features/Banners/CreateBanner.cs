using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Images;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using FluentValidation;
using MediatR;

namespace ElectronicStore.Application.Features.Banners;

public sealed record CreateBannerCommand(string? BannerName, ImageUpload? Image) : IRequest<Result<BannerResponse>>;

internal sealed class CreateBannerCommandValidator : AbstractValidator<CreateBannerCommand>
{
    public CreateBannerCommandValidator()
    {
        RuleFor(c => c.BannerName).NotEmpty().MaximumLength(200);
        RuleFor(c => c.Image).NotNull().WithMessage(ImageUploadRules.InvalidImageMessage).ValidImage();
    }
}

internal sealed class CreateBannerCommandHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<CreateBannerCommand, Result<BannerResponse>>
{
    public async Task<Result<BannerResponse>> Handle(CreateBannerCommand request, CancellationToken cancellationToken)
    {
        var banner = Banner.Create(request.BannerName!);
        db.Banners.Add(banner);

        await db.SaveChangesWithImageAsync(
            images, ImageFolder.Banners, request.Image, currentImage: null, banner.ChangeImage, cancellationToken);

        return banner.ToResponse(images);
    }
}
