using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Suppliers;

/// <summary>Soft delete; import history may keep pointing at the supplier, live products may not.</summary>
public sealed record DeleteSupplierCommand(int SupplierId) : IRequest<Result>;

internal sealed class DeleteSupplierCommandHandler(IAppDbContext db) : IRequestHandler<DeleteSupplierCommand, Result>
{
    public async Task<Result> Handle(DeleteSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await db.Suppliers
            .FirstOrDefaultAsync(s => s.SupplierId == request.SupplierId, cancellationToken);
        if (supplier is null)
            return SupplierErrors.NotFound;

        if (await db.Products.AnyAsync(p => p.SupplierId == request.SupplierId, cancellationToken))
            return SupplierErrors.HasProducts;

        db.Suppliers.Remove(supplier);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
