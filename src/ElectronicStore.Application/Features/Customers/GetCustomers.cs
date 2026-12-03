using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Pagination;
using FluentValidation;
using MediatR;

namespace ElectronicStore.Application.Features.Customers;

/// <summary>Members and guests, newest first.</summary>
public sealed record GetCustomersQuery(int Page, int PageSize) : IRequest<PageResponse<CustomerResponse>>, IPagedQuery;

internal sealed class GetCustomersQueryValidator : AbstractValidator<GetCustomersQuery>
{
    public GetCustomersQueryValidator() => Include(new PagedQueryValidator());
}

internal sealed class GetCustomersQueryHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<GetCustomersQuery, PageResponse<CustomerResponse>>
{
    public async Task<PageResponse<CustomerResponse>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        var page = await db.Customers
            .OrderByDescending(c => c.CustomerId)
            .ToRows()
            .ToPagedListAsync(request, cancellationToken);

        return PageResponse<CustomerResponse>.From(page.Map(row => row.ToResponse(images)));
    }
}
