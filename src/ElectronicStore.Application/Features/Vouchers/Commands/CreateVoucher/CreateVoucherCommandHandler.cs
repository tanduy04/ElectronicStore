using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using MediatR;

namespace ElectronicStore.Application.Features.Vouchers.Commands.CreateVoucher;

internal sealed class CreateVoucherCommandHandler(IAppDbContext db) : IRequestHandler<CreateVoucherCommand, Result>
{
    public async Task<Result> Handle(CreateVoucherCommand request, CancellationToken cancellationToken)
    {
        if (await db.IsVoucherCodeTakenAsync(request.VoucherCode!, null, cancellationToken))
            return VoucherErrors.CodeTaken;

        db.Vouchers.Add(Voucher.Create(request.ToDetails()));
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
