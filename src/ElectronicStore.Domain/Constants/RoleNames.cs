
namespace ElectronicStore.Domain.Constants;

/// <summary>
/// Values of Roles.RoleName and of the role claim. Constants rather than an enum because
/// [Authorize(Roles = ...)] needs compile-time strings.
/// </summary>
public static class RoleNames
{
    public const string Admin = "Admin";
    public const string Employee = "Employee";
    public const string Customer = "Customer";

    public const string Staff = Admin + "," + Employee;
}
