using ElectronicStore.Domain.Entities;

namespace ElectronicStore.Application.Features.Suppliers;

public sealed record SupplierResponse(int SupplierId, string SupplierName, string? SupplierPhone, string? SupplierAddress);

internal static class SupplierMappings
{
    public static SupplierResponse ToResponse(this Supplier supplier) =>
        new(supplier.SupplierId, supplier.SupplierName, supplier.SupplierPhone, supplier.SupplierAddress);
}
