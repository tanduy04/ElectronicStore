using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Banners;

public sealed record GetBannerByIdQuery(int BannerId) : IRequest<Result<BannerResponse>>;

internal sealed class GetBannerByIdQueryHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<GetBannerByIdQuery, Result<BannerResponse>>
{
    public async Task<Result<BannerResponse>> Handle(GetBannerByIdQuery request, CancellationToken cancellationToken)
    {
        var banner = await db.Banners.AsNoTracking()
            .FirstOrDefaultAsync(b => b.BannerId == request.BannerId, cancellationToken);

        return banner is null ? BannerErrors.NotFound : banner.ToResponse(images);
    }
}
