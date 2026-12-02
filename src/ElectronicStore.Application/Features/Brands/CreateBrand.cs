using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Images;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using FluentValidation;
using MediatR;

namespace ElectronicStore.Application.Features.Brands;

public sealed record CreateBrandCommand(string? BrandName, bool IsActive, ImageUpload? Image) : IRequest<Result<int>>;

internal sealed class CreateBrandCommandValidator : AbstractValidator<CreateBrandCommand>
{
    public CreateBrandCommandValidator()
    {
        RuleFor(c => c.BrandName).NotEmpty().MaximumLength(200);
        RuleFor(c => c.Image).NotNull().WithMessage(ImageUploadRules.InvalidImageMessage).ValidImage();
    }
}

internal sealed class CreateBrandCommandHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<CreateBrandCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateBrandCommand request, CancellationToken cancellationToken)
    {
        var brand = Brand.Create(request.BrandName!, request.IsActive);
        db.Brands.Add(brand);

        await db.SaveChangesWithImageAsync(
            images, ImageFolder.Brands, request.Image, currentImage: null, brand.ChangeImage, cancellationToken);

        return brand.BrandId;
    }
}
