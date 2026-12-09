using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ElectronicStore.Application.Abstractions.Authentication;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Infrastructure.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ElectronicStore.Infrastructure.Authentication;

internal sealed class JwtTokenProvider : ITokenProvider
{
    private const int RefreshTokenBytes = 64;

    /// <summary>Hex encoded, so the token can go into a link as is.</summary>
    private const int PasswordResetTokenBytes = 32;

    private static readonly JwtSecurityTokenHandler TokenHandler = new();

    private readonly JwtSettings _settings;
    private readonly SigningCredentials _signingCredentials;
    private readonly TimeProvider _timeProvider;

    public JwtTokenProvider(IOptions<JwtSettings> settings, TimeProvider timeProvider)
    {
        _settings = settings.Value;
        _timeProvider = timeProvider;
        _signingCredentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey)),
            SecurityAlgorithms.HmacSha256);
    }

    public string CreateAccessToken(int accountId, string email, string roleName)
    {
        Claim[] claims =
        [
            new(JwtRegisteredClaimNames.Sub, email),
            new(AppClaimTypes.AccountId, accountId.ToString(CultureInfo.InvariantCulture)),
            new(ClaimTypes.Role, roleName)
        ];

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: _timeProvider.GetUtcNow().UtcDateTime.AddMinutes(_settings.AccessTokenExpirationMinutes),
            signingCredentials: _signingCredentials);

        return TokenHandler.WriteToken(token);
    }

    public IssuedToken CreateRefreshToken()
    {
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(RefreshTokenBytes));
        // Expiry stays in server local time like the rest of the data until the move to UTC.
        var expiresAt = _timeProvider.GetLocalNow().DateTime.AddDays(_settings.RefreshTokenExpirationDays);

        return new IssuedToken(token, HashToken(token), expiresAt);
    }

    public IssuedToken CreatePasswordResetToken()
    {
        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(PasswordResetTokenBytes)).ToLowerInvariant();
        var expiresAt = _timeProvider.GetLocalNow().DateTime.AddMinutes(_settings.PasswordResetTokenMinutes);

        return new IssuedToken(token, HashToken(token), expiresAt);
    }

    /// <summary>
    /// Tokens are at least 256 random bits, so a fast unsalted hash is enough: a leaked table cannot be
    /// replayed, and lookups stay a simple equality on an indexed column.
    /// </summary>
    public string HashToken(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
