using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Customers.Queries.SearchCustomers;

/// <summary>Customers whose phone number contains <paramref name="Phone"/>.</summary>
public sealed record SearchCustomersQuery(string? Phone) : IRequest<Result<IReadOnlyList<CustomerResponse>>>;
