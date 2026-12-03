using ElectronicStore.Application.Abstractions.Authentication;
using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Email;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Application.Features.Accounts;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Auth;

/// <summary>Emails a new random password and ends every session of the account.</summary>
public sealed record ForgotPasswordCommand(string? Email) : IRequest<Result>;

internal sealed class ForgotPasswordCommandValidator : AbstractValidator<ForgotPasswordCommand>
{
    public ForgotPasswordCommandValidator() => RuleFor(c => c.Email).AccountEmail();
}

internal sealed class ForgotPasswordCommandHandler(IAppDbContext db, IPasswordHasher passwordHasher, IEmailService emails)
    : IRequestHandler<ForgotPasswordCommand, Result>
{
    public async Task<Result> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var account = await db.Accounts.FirstOrDefaultAsync(a => a.Email == request.Email, cancellationToken);
        if (account is null)
            return AccountErrors.EmailNotFound;

        var newPassword = PasswordGenerator.Generate();

        // Mail first: when it cannot be sent, the old password keeps working instead of locking the user out.
        await emails.SendNewPasswordAsync(account.Email, account.Username, newPassword, cancellationToken);

        account.ChangePassword(passwordHasher.Hash(newPassword));
        await db.RevokeSessionsAsync(account.AccountId, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
