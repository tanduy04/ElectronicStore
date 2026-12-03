using FluentValidation;

namespace ElectronicStore.Application.Features.Suppliers.Commands.UpdateSupplier;

internal sealed class UpdateSupplierCommandValidator : AbstractValidator<UpdateSupplierCommand>
{
    public UpdateSupplierCommandValidator()
    {
        RuleFor(c => c.SupplierName).NameRules();
        RuleFor(c => c.SupplierPhone).PhoneRules();
        RuleFor(c => c.SupplierAddress).AddressRules();
    }
}
