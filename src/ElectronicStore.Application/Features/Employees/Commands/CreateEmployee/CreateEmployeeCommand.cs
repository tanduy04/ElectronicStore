using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Employees.Commands.CreateEmployee;

/// <summary>Hires an employee with a new account; the random first password is emailed to them.</summary>
public sealed record CreateEmployeeCommand(
    string? FullName,
    DateOnly BirthDate,
    string? Address,
    string? Position,
    decimal Salary,
    DateOnly HireDate,
    bool IsActive,
    string? Username,
    string? Email,
    string? PhoneNumber) : IRequest<Result<int>>, IEmployeeJobInput;
