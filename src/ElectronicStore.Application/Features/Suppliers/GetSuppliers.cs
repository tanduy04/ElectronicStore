using ElectronicStore.Application.Abstractions.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Suppliers;

public sealed record GetSuppliersQuery : IRequest<IReadOnlyList<SupplierResponse>>;

internal sealed class GetSuppliersQueryHandler(IAppDbContext db)
    : IRequestHandler<GetSuppliersQuery, IReadOnlyList<SupplierResponse>>
{
    public async Task<IReadOnlyList<SupplierResponse>> Handle(
        GetSuppliersQuery request, CancellationToken cancellationToken) =>
        await db.Suppliers.AsNoTracking()
            .OrderBy(s => s.SupplierId)
            .Select(s => new SupplierResponse(s.SupplierId, s.SupplierName, s.SupplierPhone, s.SupplierAddress))
            .ToListAsync(cancellationToken);
}
