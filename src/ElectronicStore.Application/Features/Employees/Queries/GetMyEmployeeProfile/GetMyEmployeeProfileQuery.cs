using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Employees.Queries.GetMyEmployeeProfile;

public sealed record GetMyEmployeeProfileQuery : IRequest<Result<EmployeeProfileResponse>>;
