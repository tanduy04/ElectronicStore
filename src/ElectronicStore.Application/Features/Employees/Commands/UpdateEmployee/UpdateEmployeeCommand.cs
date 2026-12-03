using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Employees.Commands.UpdateEmployee;

/// <summary>An admin edits the job, contact details and whether the employee may log in.</summary>
public sealed record UpdateEmployeeCommand(
    int EmployeeId,
    string? Email,
    string? PhoneNumber,
    string? Position,
    decimal Salary,
    DateOnly HireDate,
    bool IsActive,
    string? Address,
    string? FullName) : IRequest<Result>, IEmployeeJobInput;
