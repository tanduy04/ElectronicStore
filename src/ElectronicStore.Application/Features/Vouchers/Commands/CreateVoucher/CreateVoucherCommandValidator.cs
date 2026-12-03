using FluentValidation;

namespace ElectronicStore.Application.Features.Vouchers.Commands.CreateVoucher;

internal sealed class CreateVoucherCommandValidator : AbstractValidator<CreateVoucherCommand>
{
    public CreateVoucherCommandValidator() => Include(new VoucherInputValidator());
}
