using ElectronicStore.Application.Common.Pagination;
using FluentValidation;

namespace ElectronicStore.Application.Features.Orders.Queries.GetOrders;

internal sealed class GetOrdersQueryValidator : AbstractValidator<GetOrdersQuery>
{
    public GetOrdersQueryValidator() => Include(new PagedQueryValidator());
}
