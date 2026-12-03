using FluentValidation;

namespace ElectronicStore.Application.Features.FlashSales.Commands.UpdateFlashSale;

internal sealed class UpdateFlashSaleCommandValidator : AbstractValidator<UpdateFlashSaleCommand>
{
    public UpdateFlashSaleCommandValidator() => Include(new FlashSaleScheduleValidator());
}
