using ElectronicStore.Application.Abstractions.Authentication;
using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Application.Features.Accounts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Auth.Commands.ResetPassword;

internal sealed class ResetPasswordCommandHandler(
    IAppDbContext db, ITokenProvider tokens, IPasswordHasher passwordHasher, TimeProvider clock)
    : IRequestHandler<ResetPasswordCommand, Result>
{
    public async Task<Result> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = tokens.HashToken(request.Token!);
        var account = await db.Accounts.FirstOrDefaultAsync(a => a.PasswordResetTokenHash == tokenHash, cancellationToken);

        if (account is null || !account.IsActive || !account.CanResetPassword(clock.GetUtcNow().UtcDateTime))
            return AccountErrors.InvalidResetToken;

        account.ChangePassword(passwordHasher.Hash(request.NewPassword!));
        await db.RevokeSessionsAsync(account.AccountId, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
