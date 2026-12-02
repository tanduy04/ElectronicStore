namespace ElectronicStore.Domain.Entities;

/// <summary>Everything staff enter when creating or editing a product, images aside.</summary>
/// <param name="Description">Specifications as a JSON object of name/value pairs.</param>
/// <param name="Maintenance">Warranty in months.</param>
/// <param name="OriginalPrice">List price; zero means the product is sold at its list price.</param>
public sealed record ProductDetails(
    string Name,
    string Description,
    int Maintenance,
    decimal CostPrice,
    decimal OriginalPrice,
    decimal SellPrice,
    int StockQuantity,
    int CategoryId,
    int BrandId,
    int? SupplierId,
    int ManufactureYear,
    bool IsActive);
