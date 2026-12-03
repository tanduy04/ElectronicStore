using ElectronicStore.Application.Common.Images;
using FluentValidation;

namespace ElectronicStore.Application.Features.Products.Commands.CreateProduct;

internal sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        Include(new ProductInputValidator());
        RuleFor(c => c.MainImage).NotNull().WithMessage(ImageUploadRules.InvalidImageMessage).ValidImage();
        RuleForEach(c => c.SubImages).ValidImage();
    }
}
