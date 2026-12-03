using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Customers.Queries.GetCustomerById;

/// <summary>Staff see any customer; a customer sees only their own record.</summary>
public sealed record GetCustomerByIdQuery(int CustomerId) : IRequest<Result<CustomerDetailResponse>>;
