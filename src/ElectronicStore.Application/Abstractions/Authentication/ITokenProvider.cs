namespace ElectronicStore.Application.Abstractions.Authentication;

public interface ITokenProvider
{
    /// <summary>A signed JWT carrying the account id and role.</summary>
    string CreateAccessToken(int accountId, string email, string roleName);

    /// <summary>A new random refresh token, its hash for storage and its expiry.</summary>
    IssuedToken CreateRefreshToken();

    /// <summary>A new random, short-lived token for a password reset link.</summary>
    IssuedToken CreatePasswordResetToken();

    /// <summary>The hash a token is stored under, used to look it up.</summary>
    string HashToken(string token);
}

/// <summary>The token goes to the client; only the hash is stored.</summary>
public sealed record IssuedToken(string Token, string Hash, DateTime ExpiresAt);
