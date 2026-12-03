using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Vouchers;

public sealed record UpdateVoucherCommand(
    int VoucherId,
    string? VoucherCode,
    string? VoucherName,
    DiscountType? DiscountType,
    decimal DiscountValue,
    int? Quantity,
    DateTime? StartDate,
    DateTime? EndDate,
    bool IsActive) : IRequest<Result>, IVoucherInput;

internal sealed class UpdateVoucherCommandValidator : AbstractValidator<UpdateVoucherCommand>
{
    public UpdateVoucherCommandValidator() => Include(new VoucherInputValidator());
}

internal sealed class UpdateVoucherCommandHandler(IAppDbContext db) : IRequestHandler<UpdateVoucherCommand, Result>
{
    public async Task<Result> Handle(UpdateVoucherCommand request, CancellationToken cancellationToken)
    {
        var voucher = await db.Vouchers.FirstOrDefaultAsync(v => v.VoucherId == request.VoucherId, cancellationToken);
        if (voucher is null)
            return VoucherErrors.NotFound;

        if (await db.IsVoucherCodeTakenAsync(request.VoucherCode!, voucher.VoucherId, cancellationToken))
            return VoucherErrors.CodeTaken;

        voucher.Update(request.ToDetails());
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
