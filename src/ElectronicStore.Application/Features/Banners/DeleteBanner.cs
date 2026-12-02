using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Banners;

/// <summary>Soft delete; the picture is kept so the banner can be restored.</summary>
public sealed record DeleteBannerCommand(int BannerId) : IRequest<Result>;

internal sealed class DeleteBannerCommandHandler(IAppDbContext db) : IRequestHandler<DeleteBannerCommand, Result>
{
    public async Task<Result> Handle(DeleteBannerCommand request, CancellationToken cancellationToken)
    {
        var banner = await db.Banners.FirstOrDefaultAsync(b => b.BannerId == request.BannerId, cancellationToken);
        if (banner is null)
            return BannerErrors.NotFound;

        db.Banners.Remove(banner);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
