using ElectronicStore.Domain.Enums;
using FluentValidation;

namespace ElectronicStore.Application.Features.Imports.Commands.ChangeImportStatus;

internal sealed class ChangeImportStatusCommandValidator : AbstractValidator<ChangeImportStatusCommand>
{
    public ChangeImportStatusCommandValidator()
    {
        RuleFor(c => c.Status)
            .Must(s => s is ImportStatus.Delivered or ImportStatus.Cancelled)
            .WithMessage("Invalid status value");
    }
}
