using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Images;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Brands.Commands.UpdateBrand;

internal sealed class UpdateBrandCommandHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<UpdateBrandCommand, Result>
{
    public async Task<Result> Handle(UpdateBrandCommand request, CancellationToken cancellationToken)
    {
        var brand = await db.Brands.FirstOrDefaultAsync(b => b.BrandId == request.BrandId, cancellationToken);
        if (brand is null)
            return BrandErrors.NotFound;

        brand.Update(request.BrandName!, request.IsActive);

        await db.SaveChangesWithImageAsync(
            images, ImageFolder.Brands, request.Image, brand.BrandImage, brand.ChangeImage, cancellationToken);

        return Result.Success();
    }
}
