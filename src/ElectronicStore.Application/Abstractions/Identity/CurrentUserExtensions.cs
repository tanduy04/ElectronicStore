using ElectronicStore.Domain.Constants;

namespace ElectronicStore.Application.Abstractions.Identity;

public static class CurrentUserExtensions
{
    /// <summary>Admins and employees, the roles behind <see cref="RoleNames.Staff"/>.</summary>
    public static bool IsStaff(this ICurrentUser user) =>
        user.IsInRole(RoleNames.Admin) || user.IsInRole(RoleNames.Employee);

    /// <summary>The caller's account, for use cases behind endpoints that require login.</summary>
    public static int GetRequiredAccountId(this ICurrentUser user) =>
        user.AccountId ?? throw new InvalidOperationException("This use case needs an authenticated caller.");
}
