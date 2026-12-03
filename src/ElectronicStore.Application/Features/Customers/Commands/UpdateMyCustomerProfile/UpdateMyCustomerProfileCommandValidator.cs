using ElectronicStore.Application.Common.Images;
using ElectronicStore.Application.Features.Accounts;
using FluentValidation;

namespace ElectronicStore.Application.Features.Customers.Commands.UpdateMyCustomerProfile;

internal sealed class UpdateMyCustomerProfileCommandValidator : AbstractValidator<UpdateMyCustomerProfileCommand>
{
    public UpdateMyCustomerProfileCommandValidator()
    {
        RuleFor(c => c.Email).AccountEmail();
        RuleFor(c => c.PhoneNumber).PhoneNumber();
        RuleFor(c => c.Address).NotEmpty().Address();
        RuleFor(c => c.FullName).NotEmpty().PersonName();
        RuleFor(c => c.BirthDate).NotNull();
        RuleFor(c => c.Gender).NotNull();
        RuleFor(c => c.Avatar).ValidImage();
    }
}
