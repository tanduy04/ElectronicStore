using ElectronicStore.Application.Common.Results;

namespace ElectronicStore.Application.Features.Suppliers;

internal static class SupplierErrors
{
    public static readonly Error NotFound = Error.NotFound("Supplier.NotFound", "Supplier not found.");

    public static readonly Error HasProducts = Error.Failure(
        "Supplier.HasProducts", "Cannot delete supplier because there are products associated with it.");
}
