namespace ElectronicStore.Application.Abstractions.Authentication;

public interface ITokenProvider
{
    /// <summary>A signed JWT carrying the account id and role.</summary>
    string CreateAccessToken(int accountId, string email, string roleName);

    /// <summary>A new random refresh token, its hash for storage and its expiry.</summary>
    IssuedRefreshToken CreateRefreshToken();

    /// <summary>The hash a refresh token is stored under, used to look it up.</summary>
    string HashRefreshToken(string refreshToken);
}

/// <summary>The token goes to the client; only the hash is stored.</summary>
public sealed record IssuedRefreshToken(string Token, string Hash, DateTime ExpiresAt);
