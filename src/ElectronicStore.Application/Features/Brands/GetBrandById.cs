using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Brands;

public sealed record GetBrandByIdQuery(int BrandId) : IRequest<Result<BrandResponse>>;

internal sealed class GetBrandByIdQueryHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<GetBrandByIdQuery, Result<BrandResponse>>
{
    public async Task<Result<BrandResponse>> Handle(GetBrandByIdQuery request, CancellationToken cancellationToken)
    {
        var brand = await db.Brands.AsNoTracking()
            .FirstOrDefaultAsync(b => b.BrandId == request.BrandId, cancellationToken);

        return brand is null ? BrandErrors.NotFound : brand.ToResponse(images);
    }
}
