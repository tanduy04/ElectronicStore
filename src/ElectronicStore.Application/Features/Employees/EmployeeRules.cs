using ElectronicStore.Application.Features.Accounts;
using ElectronicStore.Domain.Entities;
using FluentValidation;

namespace ElectronicStore.Application.Features.Employees;

/// <summary>What an admin sets when hiring or editing an employee.</summary>
internal interface IEmployeeJobInput
{
    string? Email { get; }

    string? PhoneNumber { get; }

    string? Position { get; }

    decimal Salary { get; }

    DateOnly HireDate { get; }

    string? Address { get; }

    string? FullName { get; }
}

internal sealed class EmployeeJobInputValidator : AbstractValidator<IEmployeeJobInput>
{
    public EmployeeJobInputValidator()
    {
        RuleFor(e => e.Email).AccountEmail();
        RuleFor(e => e.PhoneNumber).PhoneNumber();
        RuleFor(e => e.Position).NotEmpty().MaximumLength(100);
        RuleFor(e => e.Salary).GreaterThanOrEqualTo(0);
        RuleFor(e => e.HireDate).NotEmpty();
        RuleFor(e => e.Address).Address();
        RuleFor(e => e.FullName).PersonName();
    }
}

internal static class EmployeeJobInputExtensions
{
    public static EmployeeJob ToJob(this IEmployeeJobInput input) =>
        new(input.Position!, input.Salary, input.HireDate, input.Address);
}
