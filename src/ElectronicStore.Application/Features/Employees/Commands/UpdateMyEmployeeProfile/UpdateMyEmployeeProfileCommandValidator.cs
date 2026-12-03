using ElectronicStore.Application.Common.Images;
using ElectronicStore.Application.Features.Accounts;
using FluentValidation;

namespace ElectronicStore.Application.Features.Employees.Commands.UpdateMyEmployeeProfile;

internal sealed class UpdateMyEmployeeProfileCommandValidator : AbstractValidator<UpdateMyEmployeeProfileCommand>
{
    public UpdateMyEmployeeProfileCommandValidator()
    {
        RuleFor(c => c.Email).AccountEmail();
        RuleFor(c => c.PhoneNumber).PhoneNumber();
        RuleFor(c => c.Address).Address();
        RuleFor(c => c.FullName).PersonName();
        RuleFor(c => c.Avatar).ValidImage();
    }
}
