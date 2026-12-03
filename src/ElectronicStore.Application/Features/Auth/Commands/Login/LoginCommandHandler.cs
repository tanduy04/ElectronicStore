using ElectronicStore.Application.Abstractions.Authentication;
using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Application.Features.Accounts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Auth.Commands.Login;

internal sealed class LoginCommandHandler(IAppDbContext db, IPasswordHasher passwordHasher, ITokenProvider tokenProvider)
    : IRequestHandler<LoginCommand, Result<TokenResponse>>
{
    public async Task<Result<TokenResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var account = await db.Accounts
            .Include(a => a.Role)
            .FirstOrDefaultAsync(a => a.Username == request.Username, cancellationToken);

        if (account is null || !passwordHasher.Verify(request.Password!, account.PasswordHash))
            return AccountErrors.InvalidCredentials;

        if (!account.IsActive)
            return AccountErrors.Deactivated;

        var refreshToken = tokenProvider.CreateRefreshToken();
        account.AddRefreshToken(refreshToken.Hash, refreshToken.ExpiresAt);
        await db.SaveChangesAsync(cancellationToken);

        var accessToken = tokenProvider.CreateAccessToken(account.AccountId, account.Email, account.Role.RoleName);
        return new TokenResponse(accessToken, refreshToken.Token);
    }
}
