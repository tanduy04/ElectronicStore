using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Banners.Commands.DeleteBanner;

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
