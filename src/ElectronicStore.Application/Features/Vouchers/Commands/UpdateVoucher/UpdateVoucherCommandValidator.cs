using FluentValidation;

namespace ElectronicStore.Application.Features.Vouchers.Commands.UpdateVoucher;

internal sealed class UpdateVoucherCommandValidator : AbstractValidator<UpdateVoucherCommand>
{
    public UpdateVoucherCommandValidator() => Include(new VoucherInputValidator());
}
