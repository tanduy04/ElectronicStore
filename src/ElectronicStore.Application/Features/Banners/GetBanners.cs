using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Banners;

public sealed record GetBannersQuery : IRequest<IReadOnlyList<BannerResponse>>;

internal sealed class GetBannersQueryHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<GetBannersQuery, IReadOnlyList<BannerResponse>>
{
    public async Task<IReadOnlyList<BannerResponse>> Handle(GetBannersQuery request, CancellationToken cancellationToken)
    {
        var banners = await db.Banners.AsNoTracking()
            .OrderBy(b => b.BannerId)
            .ToListAsync(cancellationToken);

        return banners.Select(b => b.ToResponse(images)).ToList();
    }
}
