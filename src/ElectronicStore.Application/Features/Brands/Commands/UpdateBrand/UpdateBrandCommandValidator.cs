using ElectronicStore.Application.Common.Images;
using FluentValidation;

namespace ElectronicStore.Application.Features.Brands.Commands.UpdateBrand;

internal sealed class UpdateBrandCommandValidator : AbstractValidator<UpdateBrandCommand>
{
    public UpdateBrandCommandValidator()
    {
        RuleFor(c => c.BrandName).NotEmpty().MaximumLength(200);
        RuleFor(c => c.Image).ValidImage();
    }
}
