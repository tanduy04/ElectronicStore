using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Images;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using FluentValidation;
using MediatR;

namespace ElectronicStore.Application.Features.Products;

public sealed record CreateProductCommand(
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
    IReadOnlyList<ImageUpload> SubImages) : IRequest<Result<int>>, IProductInput;

internal sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        Include(new ProductInputValidator());
        RuleFor(c => c.MainImage).NotNull().WithMessage(ImageUploadRules.InvalidImageMessage).ValidImage();
        RuleForEach(c => c.SubImages).ValidImage();
    }
}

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
