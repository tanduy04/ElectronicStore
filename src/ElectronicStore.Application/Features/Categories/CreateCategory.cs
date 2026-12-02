using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Images;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using FluentValidation;
using MediatR;

namespace ElectronicStore.Application.Features.Categories;

public sealed record CreateCategoryCommand(string? CategoryName, bool IsActive, ImageUpload? Image)
    : IRequest<Result<int>>;

internal sealed class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(c => c.CategoryName).NotEmpty().MaximumLength(200);
        RuleFor(c => c.Image).NotNull().WithMessage(ImageUploadRules.InvalidImageMessage).ValidImage();
    }
}

internal sealed class CreateCategoryCommandHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<CreateCategoryCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = Category.Create(request.CategoryName!, request.IsActive);
        db.Categories.Add(category);

        await db.SaveChangesWithImageAsync(
            images, ImageFolder.Categories, request.Image, currentImage: null, category.ChangeImage, cancellationToken);

        return category.CategoryId;
    }
}
