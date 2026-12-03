using ElectronicStore.Application.Common.Pagination;
using FluentValidation;

namespace ElectronicStore.Application.Features.AuditLogs.Queries.GetAuditLogs;

internal sealed class GetAuditLogsQueryValidator : AbstractValidator<GetAuditLogsQuery>
{
    public GetAuditLogsQueryValidator()
    {
        Include(new PagedQueryValidator());
        RuleFor(q => q.EntityId).Empty()
            .When(q => string.IsNullOrWhiteSpace(q.EntityName))
            .WithMessage("'Entity Id' needs 'Entity Name'.");
    }
}
