using FluentValidation;

namespace ElectronicStore.Application.Features.Imports.Commands.CreateImport;

internal sealed class CreateImportCommandValidator : AbstractValidator<CreateImportCommand>
{
    public CreateImportCommandValidator()
    {
        RuleFor(c => c.SupplierId).GreaterThan(0);
        RuleFor(c => c.Note).MaximumLength(1000);
        RuleFor(c => c.ImportDetails)
            .NotEmpty().WithMessage("ImportDetails cannot be empty")
            .Must(lines => lines!.Select(l => l.ProductId).Distinct().Count() == lines!.Count)
            .WithMessage("Each product can appear only once.")
            .When(c => c.ImportDetails is { Count: > 0 }, ApplyConditionTo.CurrentValidator);
        RuleForEach(c => c.ImportDetails).ChildRules(line =>
        {
            line.RuleFor(l => l.ProductId).GreaterThan(0);
            line.RuleFor(l => l.Quantity).GreaterThan(0);
        });
    }
}
