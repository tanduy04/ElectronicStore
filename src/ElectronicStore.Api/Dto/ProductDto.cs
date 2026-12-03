using ElectronicStore.Api.Common;
using ElectronicStore.Application.Features.Products.Commands.CreateProduct;
using ElectronicStore.Application.Features.Products.Commands.UpdateProduct;

namespace ElectronicStore.Api.Dto;

/// <summary>Multipart form for creating or updating a product; validated by the use case.</summary>
public sealed class ProductDto
{
    public string? ProductName { get; set; }

    /// <summary>One specification per line, as "Name: Value" (for example "Công suất: 1000W").</summary>
    public string? Description { get; set; }

    /// <summary>Warranty in months.</summary>
    public int Maintenance { get; set; }

    public decimal CostPrice { get; set; }

    /// <summary>List price; leave 0 to use the selling price.</summary>
    public decimal OriginalPrice { get; set; }

    public decimal SellPrice { get; set; }

    public int StockQuantity { get; set; }

    public int CategoryID { get; set; }

    public int SupplierID { get; set; }

    public int BrandID { get; set; }

    public int ManufactureYear { get; set; }

    public bool IsActive { get; set; }

    /// <summary>Required on create; on update it replaces the current main image.</summary>
    public IFormFile? MainImage { get; set; }

    /// <summary>On update, sending any replaces every current sub image.</summary>
    public List<IFormFile>? SubImages { get; set; }

    public CreateProductCommand ToCreateCommand() => new(
        ProductName, Description, Maintenance, CostPrice, OriginalPrice, SellPrice, StockQuantity,
        CategoryID, BrandID, SupplierID, ManufactureYear, IsActive,
        MainImage.ToImageUpload(), SubImages.ToImageUploads());

    public UpdateProductCommand ToUpdateCommand(int productId) => new(
        productId, ProductName, Description, Maintenance, CostPrice, OriginalPrice, SellPrice, StockQuantity,
        CategoryID, BrandID, SupplierID, ManufactureYear, IsActive,
        MainImage.ToImageUpload(), SubImages.ToImageUploads());
}
