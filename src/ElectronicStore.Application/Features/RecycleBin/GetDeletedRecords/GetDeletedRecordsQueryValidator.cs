using ElectronicStore.Application.Common.Pagination;
using FluentValidation;

namespace ElectronicStore.Application.Features.RecycleBin.GetDeletedRecords;

internal sealed class GetDeletedRecordsQueryValidator : AbstractValidator<GetDeletedRecordsQuery>
{
    public GetDeletedRecordsQueryValidator() => Include(new PagedQueryValidator());
}
