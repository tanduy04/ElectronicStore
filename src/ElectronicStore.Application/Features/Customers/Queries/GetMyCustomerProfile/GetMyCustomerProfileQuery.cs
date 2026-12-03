using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Customers.Queries.GetMyCustomerProfile;

public sealed record GetMyCustomerProfileQuery : IRequest<Result<CustomerProfileResponse>>;
