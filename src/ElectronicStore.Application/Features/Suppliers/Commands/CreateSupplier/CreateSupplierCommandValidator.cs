using FluentValidation;

namespace ElectronicStore.Application.Features.Suppliers.Commands.CreateSupplier;

internal sealed class CreateSupplierCommandValidator : AbstractValidator<CreateSupplierCommand>
{
    public CreateSupplierCommandValidator()
    {
        RuleFor(c => c.SupplierName).NameRules();
        RuleFor(c => c.SupplierPhone).PhoneRules();
        RuleFor(c => c.SupplierAddress).AddressRules();
    }
}
