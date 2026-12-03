using ElectronicStore.Application.Abstractions.Authentication;
using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Application.Features.Accounts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Auth.Commands.RefreshToken;

internal sealed class RefreshTokenCommandHandler(IAppDbContext db, ITokenProvider tokenProvider, TimeProvider clock)
    : IRequestHandler<RefreshTokenCommand, Result<TokenResponse>>
{
    public async Task<Result<TokenResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = tokenProvider.HashRefreshToken(request.RefreshToken!);
        var session = await db.AccountTokens
            .Include(t => t.Account).ThenInclude(a => a.Role)
            .FirstOrDefaultAsync(t => t.RefreshToken == tokenHash, cancellationToken);

        if (session is null || session.IsExpired(clock.GetLocalNow().DateTime))
            return AccountErrors.InvalidRefreshToken;

        var account = session.Account;
        if (!account.IsActive)
            return AccountErrors.Deactivated;

        var refreshToken = tokenProvider.CreateRefreshToken();
        session.Rotate(refreshToken.Hash, refreshToken.ExpiresAt);
        await db.SaveChangesAsync(cancellationToken);

        var accessToken = tokenProvider.CreateAccessToken(account.AccountId, account.Email, account.Role.RoleName);
        return new TokenResponse(accessToken, refreshToken.Token);
    }
}
