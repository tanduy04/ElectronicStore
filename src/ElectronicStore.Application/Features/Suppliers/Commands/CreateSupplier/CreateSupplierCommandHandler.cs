using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using MediatR;

namespace ElectronicStore.Application.Features.Suppliers.Commands.CreateSupplier;

internal sealed class CreateSupplierCommandHandler(IAppDbContext db) : IRequestHandler<CreateSupplierCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = Supplier.Create(request.SupplierName!, request.SupplierPhone!, request.SupplierAddress!);

        db.Suppliers.Add(supplier);
        await db.SaveChangesAsync(cancellationToken);

        return supplier.SupplierId;
    }
}
