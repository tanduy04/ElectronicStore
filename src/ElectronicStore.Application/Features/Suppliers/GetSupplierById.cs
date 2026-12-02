using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Suppliers;

public sealed record GetSupplierByIdQuery(int SupplierId) : IRequest<Result<SupplierResponse>>;

internal sealed class GetSupplierByIdQueryHandler(IAppDbContext db)
    : IRequestHandler<GetSupplierByIdQuery, Result<SupplierResponse>>
{
    public async Task<Result<SupplierResponse>> Handle(
        GetSupplierByIdQuery request, CancellationToken cancellationToken)
    {
        var supplier = await db.Suppliers.AsNoTracking()
            .FirstOrDefaultAsync(s => s.SupplierId == request.SupplierId, cancellationToken);

        return supplier is null ? SupplierErrors.NotFound : supplier.ToResponse();
    }
}
