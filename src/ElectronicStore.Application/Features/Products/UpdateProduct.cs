using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Images;
using ElectronicStore.Application.Common.Results;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Products;

/// <summary>
/// Updates the product. A new main image replaces the current one; new sub images replace all
/// current sub images. Images that are not sent stay as they are.
/// </summary>
public sealed record UpdateProductCommand(
    int ProductId,
    string? ProductName,
    string? Description,
    int Maintenance,
    decimal CostPrice,
    decimal OriginalPrice,
    decimal SellPrice,
    int StockQuantity,
    int CategoryId,
    int BrandId,
    int SupplierId,
    int ManufactureYear,
    bool IsActive,
    ImageUpload? MainImage,
    IReadOnlyList<ImageUpload> SubImages) : IRequest<Result>, IProductInput;

internal sealed class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        Include(new ProductInputValidator());
        RuleFor(c => c.MainImage).ValidImage();
        RuleForEach(c => c.SubImages).ValidImage();
    }
}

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
