using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Vouchers;

public sealed record GetVoucherByIdQuery(int VoucherId) : IRequest<Result<VoucherResponse>>;

internal sealed class GetVoucherByIdQueryHandler(IAppDbContext db)
    : IRequestHandler<GetVoucherByIdQuery, Result<VoucherResponse>>
{
    public async Task<Result<VoucherResponse>> Handle(GetVoucherByIdQuery request, CancellationToken cancellationToken)
    {
        var voucher = await db.Vouchers
            .AsNoTracking()
            .Where(v => v.VoucherId == request.VoucherId)
            .Select(VoucherMappings.ToResponse)
            .FirstOrDefaultAsync(cancellationToken);

        return voucher is null ? VoucherErrors.NotFound : voucher;
    }
}
