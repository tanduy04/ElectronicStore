using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Application.Features.Vouchers;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Checkout.Queries.CheckVoucher;

internal sealed class CheckVoucherQueryHandler(IAppDbContext db, ICurrentUser user, TimeProvider clock)
    : IRequestHandler<CheckVoucherQuery, Result<VoucherResponse>>
{
    public async Task<Result<VoucherResponse>> Handle(CheckVoucherQuery request, CancellationToken cancellationToken)
    {
        var accountId = user.GetRequiredAccountId();
        var customerId = await db.Customers
            .Where(c => c.AccountId == accountId)
            .Select(c => (int?)c.CustomerId)
            .FirstOrDefaultAsync(cancellationToken);

        var voucher = await db.FindUsableVoucherAsync(
            request.VoucherCode, customerId, clock.GetLocalNow().DateTime, cancellationToken);

        return voucher.IsSuccess ? VoucherMappings.Map(voucher.Value) : voucher.Error;
    }
}
