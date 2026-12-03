using FluentValidation;

namespace ElectronicStore.Application.Features.Orders.Commands.UpdateOrderStatus;

internal sealed class UpdateOrderStatusCommandValidator : AbstractValidator<UpdateOrderStatusCommand>
{
    public UpdateOrderStatusCommandValidator()
    {
        RuleFor(c => c.NewStatus).NotNull().WithMessage("Invalid status");
    }
}
