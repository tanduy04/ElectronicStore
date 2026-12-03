using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Imports.Queries.GetImportByCode;

internal sealed class GetImportByCodeQueryHandler(IAppDbContext db)
    : IRequestHandler<GetImportByCodeQuery, Result<ImportResponse>>
{
    public async Task<Result<ImportResponse>> Handle(GetImportByCodeQuery request, CancellationToken cancellationToken)
    {
        var import = await db.Imports
            // History: show imports of suppliers deleted later.
            .IgnoreQueryFilters()
            .Where(i => i.ImportCode == request.ImportCode)
            .Select(ImportMappings.ToResponse)
            .FirstOrDefaultAsync(cancellationToken);

        return import is null ? ImportErrors.NotFound : import;
    }
}
