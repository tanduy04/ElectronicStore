using ElectronicStore.Application.Common.Pagination;
using MediatR;

namespace ElectronicStore.Application.Features.Customers.Queries.GetCustomers;

/// <summary>Members and guests, newest first.</summary>
public sealed record GetCustomersQuery(int Page, int PageSize) : IRequest<PageResponse<CustomerResponse>>, IPagedQuery;
