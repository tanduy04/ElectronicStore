using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Employees.Queries.GetEmployeeById;

public sealed record GetEmployeeByIdQuery(int EmployeeId) : IRequest<Result<EmployeeResponse>>;
