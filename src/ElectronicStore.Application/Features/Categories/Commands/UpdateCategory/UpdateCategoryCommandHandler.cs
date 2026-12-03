using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Images;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Categories.Commands.UpdateCategory;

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
