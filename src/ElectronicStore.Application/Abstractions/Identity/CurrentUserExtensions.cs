using ElectronicStore.Domain.Constants;

namespace ElectronicStore.Application.Abstractions.Identity;

public static class CurrentUserExtensions
{
    /// <summary>Admins and employees, the roles behind <see cref="RoleNames.Staff"/>.</summary>
    public static bool IsStaff(this ICurrentUser user) =>
        user.IsInRole(RoleNames.Admin) || user.IsInRole(RoleNames.Employee);
}
