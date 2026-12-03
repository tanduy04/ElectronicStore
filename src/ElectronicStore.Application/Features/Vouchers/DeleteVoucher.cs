using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Vouchers;

/// <summary>Moves an unused voucher to the recycle bin; vouchers already on orders stay.</summary>
public sealed record DeleteVoucherCommand(int VoucherId) : IRequest<Result>;

internal sealed class DeleteVoucherCommandHandler(IAppDbContext db) : IRequestHandler<DeleteVoucherCommand, Result>
{
    public async Task<Result> Handle(DeleteVoucherCommand request, CancellationToken cancellationToken)
    {
        var voucher = await db.Vouchers.FirstOrDefaultAsync(v => v.VoucherId == request.VoucherId, cancellationToken);
        if (voucher is null)
            return VoucherErrors.NotFound;

        if (await db.Orders.AnyAsync(o => o.VoucherCode == voucher.VoucherCode, cancellationToken))
            return VoucherErrors.Used;

        db.Vouchers.Remove(voucher);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
