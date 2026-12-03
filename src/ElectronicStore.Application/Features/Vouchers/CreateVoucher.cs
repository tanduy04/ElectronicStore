using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;
using FluentValidation;
using MediatR;

namespace ElectronicStore.Application.Features.Vouchers;

public sealed record CreateVoucherCommand(
    string? VoucherCode,
    string? VoucherName,
    DiscountType? DiscountType,
    decimal DiscountValue,
    int? Quantity,
    DateTime? StartDate,
    DateTime? EndDate,
    bool IsActive) : IRequest<Result>, IVoucherInput;

internal sealed class CreateVoucherCommandValidator : AbstractValidator<CreateVoucherCommand>
{
    public CreateVoucherCommandValidator() => Include(new VoucherInputValidator());
}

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
