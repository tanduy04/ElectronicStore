using FluentValidation;

namespace ElectronicStore.Application.Common.Pagination;

/// <summary>Shared paging rules; include it from the validator of every paged query.</summary>
public sealed class PagedQueryValidator : AbstractValidator<IPagedQuery>
{
    public const int MaxPageSize = 100;

    public PagedQueryValidator()
    {
        RuleFor(q => q.Page).GreaterThanOrEqualTo(1);
        RuleFor(q => q.PageSize).InclusiveBetween(1, MaxPageSize);
    }
}
