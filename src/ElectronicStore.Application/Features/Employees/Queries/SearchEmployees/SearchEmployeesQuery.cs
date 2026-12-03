using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Employees.Queries.SearchEmployees;

/// <summary>Employees whose phone number contains <paramref name="Phone"/>.</summary>
public sealed record SearchEmployeesQuery(string? Phone) : IRequest<Result<IReadOnlyList<EmployeeResponse>>>;
