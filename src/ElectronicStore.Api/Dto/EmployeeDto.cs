using ElectronicStore.Api.Common;
using ElectronicStore.Application.Features.Employees.Commands.UpdateEmployee;
using ElectronicStore.Application.Features.Employees.Commands.UpdateMyEmployeeProfile;

namespace ElectronicStore.Api.Dto;

/// <summary>Form an admin uses to edit an employee; validated by the use case.</summary>
public sealed class EmployeeDto
{
    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Position { get; set; }

    public decimal Salary { get; set; }

    public DateOnly HireDate { get; set; }

    public bool IsActive { get; set; }

    public string? Address { get; set; }

    public string? FullName { get; set; }

    public UpdateEmployeeCommand ToCommand(int employeeId) =>
        new(employeeId, Email, PhoneNumber, Position, Salary, HireDate, IsActive, Address, FullName);
}

/// <summary>Form an employee uses to edit their own profile; the avatar is optional.</summary>
public sealed class EmployeeProfileDto
{
    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Address { get; set; }

    public string? FullName { get; set; }

    public IFormFile? Avatar { get; set; }

    public DateOnly? BirthDate { get; set; }

    public UpdateMyEmployeeProfileCommand ToCommand() =>
        new(Email, PhoneNumber, Address, FullName, BirthDate, Avatar.ToImageUpload());
}
