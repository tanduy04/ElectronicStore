using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Products;

/// <summary>The product fields shared by create and update.</summary>
public interface IProductInput
{
    string? ProductName { get; }

    /// <summary>"Name: Value" lines, one specification per line.</summary>
    string? Description { get; }

    /// <summary>Warranty in months.</summary>
    int Maintenance { get; }

    decimal CostPrice { get; }

    /// <summary>List price; zero or less means the selling price.</summary>
    decimal OriginalPrice { get; }

    decimal SellPrice { get; }

    int StockQuantity { get; }

    int CategoryId { get; }

    int BrandId { get; }

    int SupplierId { get; }

    int ManufactureYear { get; }

    bool IsActive { get; }
}

internal sealed class ProductInputValidator : AbstractValidator<IProductInput>
{
    public ProductInputValidator()
    {
        RuleFor(p => p.ProductName).NotEmpty().MaximumLength(300);
        RuleFor(p => p.Description)
            .Must(text => ProductDescription.FromText(text) is not null)
            .WithMessage("'Description' needs at least one line in the form 'Name: Value'.");
        RuleFor(p => p.Maintenance).GreaterThanOrEqualTo(0);
        RuleFor(p => p.CostPrice).GreaterThanOrEqualTo(0);
        RuleFor(p => p.SellPrice).GreaterThanOrEqualTo(0);
        RuleFor(p => p.StockQuantity).GreaterThanOrEqualTo(0);
        RuleFor(p => p.CategoryId).GreaterThan(0);
        RuleFor(p => p.BrandId).GreaterThan(0);
        RuleFor(p => p.SupplierId).GreaterThan(0);
    }
}

internal static class ProductInputExtensions
{
    public static ProductDetails ToDetails(this IProductInput input) => new(
        input.ProductName!,
        ProductDescription.FromText(input.Description)!,
        input.Maintenance,
        input.CostPrice,
        Math.Max(input.OriginalPrice, 0),
        input.SellPrice,
        input.StockQuantity,
        input.CategoryId,
        input.BrandId,
        input.SupplierId,
        input.ManufactureYear,
        input.IsActive);

    /// <summary>The error for the first category, brand or supplier that does not exist (or was deleted).</summary>
    public static async Task<Error?> FindMissingReferenceAsync(
        this IAppDbContext db, IProductInput input, CancellationToken cancellationToken)
    {
        if (!await db.Categories.AnyAsync(c => c.CategoryId == input.CategoryId, cancellationToken))
            return ProductErrors.CategoryNotFound;

        if (!await db.Brands.AnyAsync(b => b.BrandId == input.BrandId, cancellationToken))
            return ProductErrors.BrandNotFound;

        if (!await db.Suppliers.AnyAsync(s => s.SupplierId == input.SupplierId, cancellationToken))
            return ProductErrors.SupplierNotFound;

        return null;
    }
}
