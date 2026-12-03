using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Images;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Products.Commands.UpdateProduct;

internal sealed class UpdateProductCommandHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<UpdateProductCommand, Result>
{
    public async Task<Result> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await db.Products
            .Include(p => p.ProductImages)
            .FirstOrDefaultAsync(p => p.ProductId == request.ProductId, cancellationToken);
        if (product is null)
            return ProductErrors.NotFound;

        if (await db.FindMissingReferenceAsync(request, cancellationToken) is { } error)
            return error;

        product.Update(request.ToDetails());

        await db.SaveChangesWithImagesAsync(images, ImageFolder.Products, async files =>
        {
            if (request.MainImage is { } mainImage)
                files.Replace(product.ChangeMainImage(await files.AddAsync(mainImage, cancellationToken)));

            if (request.SubImages.Count > 0)
                files.Replace(product.ReplaceSubImages(await files.AddAsync(request.SubImages, cancellationToken)));
        }, cancellationToken);

        return Result.Success();
    }
}
