using ElectronicStore.Application.Common.Pagination;
using MediatR;

namespace ElectronicStore.Application.Features.Employees.Queries.GetEmployees;

/// <summary>Employees and admins, newest first.</summary>
public sealed record GetEmployeesQuery(int Page, int PageSize) : IRequest<PageResponse<EmployeeResponse>>, IPagedQuery;
