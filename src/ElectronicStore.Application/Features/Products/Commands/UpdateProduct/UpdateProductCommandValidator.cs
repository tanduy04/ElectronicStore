using ElectronicStore.Application.Common.Images;
using FluentValidation;

namespace ElectronicStore.Application.Features.Products.Commands.UpdateProduct;

internal sealed class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        Include(new ProductInputValidator());
        RuleFor(c => c.MainImage).ValidImage();
        RuleForEach(c => c.SubImages).ValidImage();
    }
}
