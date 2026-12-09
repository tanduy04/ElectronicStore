using ElectronicStore.Application.Abstractions.Authentication;
using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Email;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Auth.Commands.ForgotPassword;

internal sealed class ForgotPasswordCommandHandler(IAppDbContext db, ITokenProvider tokens, IEmailService emails)
    : IRequestHandler<ForgotPasswordCommand>
{
    public async Task Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var account = await db.Accounts.FirstOrDefaultAsync(a => a.Email == request.Email && a.IsActive, cancellationToken);
        if (account is null)
            return;

        // The password only changes once the link is used, so a stranger asking for a reset locks nobody out.
        var reset = tokens.CreatePasswordResetToken();
        account.RequestPasswordReset(reset.Hash, reset.ExpiresAt);
        await db.SaveChangesAsync(cancellationToken);

        await emails.SendPasswordResetAsync(account.Email, account.Username, reset.Token, reset.ExpiresAt, cancellationToken);
    }
}
