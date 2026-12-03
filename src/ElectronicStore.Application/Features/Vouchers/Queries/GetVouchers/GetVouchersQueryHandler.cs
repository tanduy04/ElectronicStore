using ElectronicStore.Application.Abstractions.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Vouchers.Queries.GetVouchers;

internal sealed class GetVouchersQueryHandler(IAppDbContext db)
    : IRequestHandler<GetVouchersQuery, IReadOnlyList<VoucherResponse>>
{
    public async Task<IReadOnlyList<VoucherResponse>> Handle(GetVouchersQuery request, CancellationToken cancellationToken) =>
        await db.Vouchers
            .AsNoTracking()
            .OrderBy(v => v.VoucherId)
            .Select(VoucherMappings.ToResponse)
            .ToListAsync(cancellationToken);
}
