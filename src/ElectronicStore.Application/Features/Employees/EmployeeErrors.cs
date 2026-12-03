using ElectronicStore.Application.Common.Results;

namespace ElectronicStore.Application.Features.Employees;

internal static class EmployeeErrors
{
    public static readonly Error NotFound = Error.NotFound("Employee.NotFound", "Employee not found.");

    public static readonly Error NoMatch =
        Error.NotFound("Employee.NoMatch", "No employees found with this phone number.");
}
