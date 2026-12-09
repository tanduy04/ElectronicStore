using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Entities;

public class Account : AuditableEntity
{
    /// <summary>Shared picture of accounts that never uploaded one; it is never deleted.</summary>
    public const string DefaultAvatar = "default-avatar.jpg";

    private const string LocalLoginType = "Local";

    private Account()
    {
    }

    public int AccountId { get; private set; }

    public string Username { get; private set; } = null!;

    public string Email { get; private set; } = null!;

    [AuditIgnore]
    public string PasswordHash { get; private set; } = null!;

    public string LoginType { get; private set; } = null!;

    public int RoleId { get; private set; }

    /// <summary>File name in the avatar folder.</summary>
    public string? Avatar { get; private set; }

    public bool IsActive { get; private set; }

    /// <summary>Hash of the token in the password reset link last sent, until it is used or expires.</summary>
    [AuditIgnore]
    public string? PasswordResetTokenHash { get; private set; }

    /// <summary>In UTC.</summary>
    public DateTime? PasswordResetExpiresAt { get; private set; }

    public virtual ICollection<AccountLoginProvider> AccountLoginProviders { get; private set; } = new List<AccountLoginProvider>();

    public virtual ICollection<AccountToken> AccountTokens { get; private set; } = new List<AccountToken>();

    public virtual ICollection<Cart> Carts { get; private set; } = new List<Cart>();

    public virtual ICollection<Customer> Customers { get; private set; } = new List<Customer>();

    public virtual Employee? Employee { get; private set; }

    public virtual ICollection<FavoriteProduct> FavoriteProducts { get; private set; } = new List<FavoriteProduct>();

    public virtual Role Role { get; private set; } = null!;

    /// <summary>A username/password account, active and with the default avatar.</summary>
    public static Account Create(string username, string email, string passwordHash, int roleId) => new()
    {
        Username = Guard.NotBlank(username, nameof(username)),
        Email = Guard.NotBlank(email, nameof(email)),
        PasswordHash = Guard.NotBlank(passwordHash, nameof(passwordHash)),
        LoginType = LocalLoginType,
        RoleId = roleId,
        Avatar = DefaultAvatar,
        IsActive = true
    };

    /// <summary>Sets a new password; a reset link still pending stops working.</summary>
    public void ChangePassword(string passwordHash)
    {
        PasswordHash = Guard.NotBlank(passwordHash, nameof(passwordHash));
        PasswordResetTokenHash = null;
        PasswordResetExpiresAt = null;
    }

    /// <summary>Remembers the token of a new reset link; an older link stops working.</summary>
    public void RequestPasswordReset(string tokenHash, DateTime expiresAt)
    {
        PasswordResetTokenHash = Guard.NotBlank(tokenHash, nameof(tokenHash));
        PasswordResetExpiresAt = expiresAt;
    }

    public bool CanResetPassword(DateTime now) => PasswordResetTokenHash is not null && PasswordResetExpiresAt > now;

    public void ChangeEmail(string email) => Email = Guard.NotBlank(email, nameof(email));

    public void SetActive(bool isActive) => IsActive = isActive;

    /// <summary>Sets a new avatar and returns the replaced file, unless it was the shared default.</summary>
    public string? ChangeAvatar(string fileName)
    {
        var replaced = Avatar;
        Avatar = Guard.NotBlank(fileName, nameof(fileName));
        return replaced == DefaultAvatar ? null : replaced;
    }

    /// <summary>Stores a refresh token by its hash; the token itself only goes to the client.</summary>
    public void AddRefreshToken(string tokenHash, DateTime expiresAt) =>
        AccountTokens.Add(AccountToken.Create(tokenHash, expiresAt));
}
