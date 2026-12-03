using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Customers;

/// <summary>Customers whose phone number contains <paramref name="Phone"/>.</summary>
public sealed record SearchCustomersQuery(string? Phone) : IRequest<Result<IReadOnlyList<CustomerResponse>>>;

internal sealed class SearchCustomersQueryValidator : AbstractValidator<SearchCustomersQuery>
{
    public SearchCustomersQueryValidator() =>
        RuleFor(q => q.Phone).NotEmpty().WithMessage("Phone number is required.");
}

internal sealed class SearchCustomersQueryHandler(IAppDbContext db, IImageStorage images)
    : IRequestHandler<SearchCustomersQuery, Result<IReadOnlyList<CustomerResponse>>>
{
    public async Task<Result<IReadOnlyList<CustomerResponse>>> Handle(
        SearchCustomersQuery request, CancellationToken cancellationToken)
    {
        var rows = await db.Customers
            .Where(c => c.Phone.Contains(request.Phone!))
            .OrderByDescending(c => c.CustomerId)
            .ToRows()
            .ToListAsync(cancellationToken);

        if (rows.Count == 0)
            return CustomerErrors.NoMatch;

        return rows.Select(row => row.ToResponse(images)).ToList();
    }
}
