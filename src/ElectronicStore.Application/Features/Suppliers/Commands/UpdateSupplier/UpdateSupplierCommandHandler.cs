using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Suppliers.Commands.UpdateSupplier;

internal sealed class UpdateSupplierCommandHandler(IAppDbContext db) : IRequestHandler<UpdateSupplierCommand, Result>
{
    public async Task<Result> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await db.Suppliers
            .FirstOrDefaultAsync(s => s.SupplierId == request.SupplierId, cancellationToken);
        if (supplier is null)
            return SupplierErrors.NotFound;

        supplier.Update(request.SupplierName!, request.SupplierPhone!, request.SupplierAddress!);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
