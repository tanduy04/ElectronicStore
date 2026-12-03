using ElectronicStore.Application.Features.Accounts;
using FluentValidation;

namespace ElectronicStore.Application.Features.Auth.Commands.ForgotPassword;

internal sealed class ForgotPasswordCommandValidator : AbstractValidator<ForgotPasswordCommand>
{
    public ForgotPasswordCommandValidator() => RuleFor(c => c.Email).AccountEmail();
}
