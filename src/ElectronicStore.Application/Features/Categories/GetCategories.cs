using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Categories;

public sealed record GetCategoriesQuery : IRequest<IReadOnlyList<CategoryResponse>>;

internal sealed class GetCategoriesQueryHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<GetCategoriesQuery, IReadOnlyList<CategoryResponse>>
{
    public async Task<IReadOnlyList<CategoryResponse>> Handle(
        GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await db.Categories.AsNoTracking()
            .OrderBy(c => c.CategoryId)
            .ToListAsync(cancellationToken);

        return categories.Select(c => c.ToResponse(images)).ToList();
    }
}
