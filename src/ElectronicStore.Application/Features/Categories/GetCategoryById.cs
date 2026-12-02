using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Categories;

public sealed record GetCategoryByIdQuery(int CategoryId) : IRequest<Result<CategoryResponse>>;

internal sealed class GetCategoryByIdQueryHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<GetCategoryByIdQuery, Result<CategoryResponse>>
{
    public async Task<Result<CategoryResponse>> Handle(
        GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var category = await db.Categories.AsNoTracking()
            .FirstOrDefaultAsync(c => c.CategoryId == request.CategoryId, cancellationToken);

        return category is null ? CategoryErrors.NotFound : category.ToResponse(images);
    }
}
