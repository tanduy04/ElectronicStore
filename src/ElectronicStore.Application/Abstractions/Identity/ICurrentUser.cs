namespace ElectronicStore.Application.Abstractions.Identity;

/// <summary>The caller of the current request, read from the access token.</summary>
public interface ICurrentUser
{
    bool IsAuthenticated { get; }

    /// <summary>The "AccountID" claim; null for anonymous callers.</summary>
    int? AccountId { get; }

    bool IsInRole(string role);
}
