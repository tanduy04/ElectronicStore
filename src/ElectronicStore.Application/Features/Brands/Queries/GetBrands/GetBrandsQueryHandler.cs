using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Brands.Queries.GetBrands;

internal sealed class GetBrandsQueryHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<GetBrandsQuery, IReadOnlyList<BrandResponse>>
{
    public async Task<IReadOnlyList<BrandResponse>> Handle(GetBrandsQuery request, CancellationToken cancellationToken)
    {
        var brands = db.Brands.AsNoTracking();

        if (request.CategoryId is { } categoryId)
            brands = brands.Where(b => b.Products.Any(p => p.CategoryId == categoryId));

        var list = await brands.OrderBy(b => b.BrandId).ToListAsync(cancellationToken);
        return list.Select(b => b.ToResponse(images)).ToList();
    }
}
