using ElectronicStore.Application.Common.Images;
using FluentValidation;

namespace ElectronicStore.Application.Features.Brands.Commands.CreateBrand;

internal sealed class CreateBrandCommandValidator : AbstractValidator<CreateBrandCommand>
{
    public CreateBrandCommandValidator()
    {
        RuleFor(c => c.BrandName).NotEmpty().MaximumLength(200);
        RuleFor(c => c.Image).NotNull().WithMessage(ImageUploadRules.InvalidImageMessage).ValidImage();
    }
}
