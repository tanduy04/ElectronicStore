using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Entities;

/// <summary>A refresh token of one login session, stored as a hash.</summary>
[AuditIgnore]
public class AccountToken
{
    private AccountToken()
    {
    }

    public int TokenId { get; private set; }

    public int AccountId { get; private set; }

    /// <summary>Hash of the refresh token handed to the client.</summary>
    public string RefreshToken { get; private set; } = null!;

    public string? DeviceInfo { get; private set; }

    public DateTime CreatedAt { get; private set; }

    /// <summary>In UTC.</summary>
    public DateTime ExpiryDate { get; private set; }

    public virtual Account Account { get; private set; } = null!;

    internal static AccountToken Create(string tokenHash, DateTime expiresAt) => new()
    {
        RefreshToken = Guard.NotBlank(tokenHash, nameof(tokenHash)),
        ExpiryDate = expiresAt
    };

    public bool IsExpired(DateTime now) => ExpiryDate < now;

    /// <summary>Replaces the token so the one just used can never be used again.</summary>
    public void Rotate(string tokenHash, DateTime expiresAt)
    {
        RefreshToken = Guard.NotBlank(tokenHash, nameof(tokenHash));
        ExpiryDate = expiresAt;
    }
}
