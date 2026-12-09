using System.Linq.Expressions;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;

namespace ElectronicStore.Application.Features.Imports;

public sealed record ImportResponse(
    int ImportId,
    string ImportCode,
    string SupplierName,
    int EmployeeId,
    DateTime ImportDate,
    decimal TotalAmount,
    ImportStatus? Status,
    PaymentStatus? PaymentStatus,
    string? EmployeeName,
    string? Note,
    IReadOnlyList<ImportDetailResponse> ImportDetails);

public sealed record ImportDetailResponse(
    int ImportDetailId, int ProductId, int Quantity, decimal CostPrice, decimal? TotalPrice);

internal static class ImportMappings
{
    public static readonly Expression<Func<Import, ImportResponse>> ToResponse = i => new ImportResponse(
        i.ImportId,
        i.ImportCode,
        i.Supplier.SupplierName,
        i.EmployeeId,
        i.ImportDate,
        i.TotalAmount,
        i.Status,
        i.PaymentStatus,
        i.Employee.FullName,
        i.Note,
        i.ImportDetails
            .Select(d => new ImportDetailResponse(d.ImportDetailId, d.ProductId, d.Quantity, d.CostPrice, d.TotalPrice))
            .ToList());
}

internal static class ImportErrors
{
    public static readonly Error NotFound = Error.NotFound("Import.NotFound", "Import not found");

    public static readonly Error NotPending =
        Error.Conflict("Import.NotPending", "Only a pending import can be delivered or cancelled.");

    public static readonly Error NotPayable =
        Error.Conflict("Import.NotPayable", "Only a delivered, unpaid import can be paid.");

    public static readonly Error SupplierNotFound = Error.Validation("Import.SupplierNotFound", "SupplierID not exists");

    public static readonly Error NotAnEmployee =
        Error.Forbidden("Import.NotAnEmployee", "Only employees can record imports.");

    public static Error MissingProduct(int productId) =>
        Error.Validation("Import.MissingProduct", $"ProductID {productId} not found");

    public static Error ProductFromAnotherSupplier(int productId, int supplierId) =>
        Error.Validation("Import.ProductFromAnotherSupplier",
            $"ProductID {productId} does not belong to SupplierID {supplierId}");
}
