using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Brands.Queries.SearchBrands;

internal sealed class SearchBrandsQueryHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<SearchBrandsQuery, Result<IReadOnlyList<BrandResponse>>>
{
    public async Task<Result<IReadOnlyList<BrandResponse>>> Handle(
        SearchBrandsQuery request, CancellationToken cancellationToken)
    {
        var brands = await db.Brands.AsNoTracking()
            .Where(b => b.BrandName.Contains(request.Name!))
            .OrderBy(b => b.BrandId)
            .ToListAsync(cancellationToken);

        if (brands.Count == 0)
            return BrandErrors.NoMatch;

        return brands.Select(b => b.ToResponse(images)).ToList();
    }
}
