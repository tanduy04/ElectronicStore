using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Images;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using MediatR;

namespace ElectronicStore.Application.Features.Products.Commands.CreateProduct;

internal sealed class CreateProductCommandHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<CreateProductCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        if (await db.FindMissingReferenceAsync(request, cancellationToken) is { } error)
            return error;

        var product = Product.Create(request.ToDetails());
        db.Products.Add(product);

        await db.SaveChangesWithImagesAsync(images, ImageFolder.Products, async files =>
        {
            product.ChangeMainImage(await files.AddAsync(request.MainImage!, cancellationToken));
            product.ReplaceSubImages(await files.AddAsync(request.SubImages, cancellationToken));
        }, cancellationToken);

        return product.ProductId;
    }
}
