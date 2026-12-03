using ElectronicStore.Application.Abstractions.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Imports.Queries.GetImports;

internal sealed class GetImportsQueryHandler(IAppDbContext db)
    : IRequestHandler<GetImportsQuery, IReadOnlyList<ImportResponse>>
{
    public async Task<IReadOnlyList<ImportResponse>> Handle(GetImportsQuery request, CancellationToken cancellationToken) =>
        await db.Imports
            // History: show imports of suppliers deleted later.
            .IgnoreQueryFilters()
            .OrderByDescending(i => i.ImportDate)
            .Select(ImportMappings.ToResponse)
            .ToListAsync(cancellationToken);
}
