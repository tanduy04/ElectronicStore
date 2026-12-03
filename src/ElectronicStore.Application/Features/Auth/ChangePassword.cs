using ElectronicStore.Application.Abstractions.Authentication;
using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Application.Features.Accounts;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Auth;

/// <summary>Changes the caller's password and ends every session, so each device logs in again.</summary>
public sealed record ChangePasswordCommand(string? OldPassword, string? NewPassword) : IRequest<Result>;

internal sealed class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        RuleFor(c => c.OldPassword).NotEmpty();
        RuleFor(c => c.NewPassword).StrongPassword();
    }
}

internal sealed class ChangePasswordCommandHandler(IAppDbContext db, ICurrentUser user, IPasswordHasher passwordHasher)
    : IRequestHandler<ChangePasswordCommand, Result>
{
    public async Task<Result> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var accountId = user.GetRequiredAccountId();
        var account = await db.Accounts.FirstOrDefaultAsync(a => a.AccountId == accountId, cancellationToken);
        if (account is null)
            return AccountErrors.NotFound;

        if (!passwordHasher.Verify(request.OldPassword!, account.PasswordHash))
            return AccountErrors.IncorrectOldPassword;

        account.ChangePassword(passwordHasher.Hash(request.NewPassword!));
        await db.RevokeSessionsAsync(accountId, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
