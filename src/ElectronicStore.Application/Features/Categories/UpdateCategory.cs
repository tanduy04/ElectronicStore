using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Images;
using ElectronicStore.Application.Common.Results;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Categories;

/// <summary>Updates name and status; the picture is replaced only when a new one is sent.</summary>
public sealed record UpdateCategoryCommand(int CategoryId, string? CategoryName, bool IsActive, ImageUpload? Image)
    : IRequest<Result>;

internal sealed class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(c => c.CategoryName).NotEmpty().MaximumLength(200);
        RuleFor(c => c.Image).ValidImage();
    }
}

internal sealed class UpdateCategoryCommandHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<UpdateCategoryCommand, Result>
{
    public async Task<Result> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await db.Categories
            .FirstOrDefaultAsync(c => c.CategoryId == request.CategoryId, cancellationToken);
        if (category is null)
            return CategoryErrors.NotFound;

        category.Update(request.CategoryName!, request.IsActive);

        await db.SaveChangesWithImageAsync(
            images, ImageFolder.Categories, request.Image, category.CategoryImage, category.ChangeImage,
            cancellationToken);

        return Result.Success();
    }
}
