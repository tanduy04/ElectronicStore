using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Imports.Commands.PayImport;

internal sealed class PayImportCommandHandler(IAppDbContext db) : IRequestHandler<PayImportCommand, Result>
{
    public async Task<Result> Handle(PayImportCommand request, CancellationToken cancellationToken)
    {
        var import = await db.Imports.FirstOrDefaultAsync(i => i.ImportId == request.ImportId, cancellationToken);

        if (import is null)
            return ImportErrors.NotFound;

        if (!import.CanBePaid)
            return ImportErrors.NotPayable;

        import.MarkPaid();
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
