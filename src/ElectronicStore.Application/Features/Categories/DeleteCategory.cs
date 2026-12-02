using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Categories;

/// <summary>Soft delete; the picture is kept so the category can be restored.</summary>
public sealed record DeleteCategoryCommand(int CategoryId) : IRequest<Result>;

internal sealed class DeleteCategoryCommandHandler(IAppDbContext db) : IRequestHandler<DeleteCategoryCommand, Result>
{
    public async Task<Result> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await db.Categories
            .FirstOrDefaultAsync(c => c.CategoryId == request.CategoryId, cancellationToken);
        if (category is null)
            return CategoryErrors.NotFound;

        if (await db.Products.AnyAsync(p => p.CategoryId == request.CategoryId, cancellationToken))
            return CategoryErrors.HasProducts;

        db.Categories.Remove(category);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
