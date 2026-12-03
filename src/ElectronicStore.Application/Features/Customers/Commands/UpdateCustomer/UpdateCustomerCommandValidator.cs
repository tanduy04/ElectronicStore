using ElectronicStore.Application.Features.Accounts;
using FluentValidation;

namespace ElectronicStore.Application.Features.Customers.Commands.UpdateCustomer;

internal sealed class UpdateCustomerCommandValidator : AbstractValidator<UpdateCustomerCommand>
{
    public UpdateCustomerCommandValidator()
    {
        RuleFor(c => c.Email).AccountEmail();
        RuleFor(c => c.PhoneNumber).PhoneNumber();
        RuleFor(c => c.Address).Address();
        RuleFor(c => c.FullName).PersonName();
    }
}
