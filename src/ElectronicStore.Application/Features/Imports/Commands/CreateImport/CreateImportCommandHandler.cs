using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Common;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Imports.Commands.CreateImport;

internal sealed class CreateImportCommandHandler(IAppDbContext db, ICurrentUser user, TimeProvider clock)
    : IRequestHandler<CreateImportCommand, Result>
{
    public async Task<Result> Handle(CreateImportCommand request, CancellationToken cancellationToken)
    {
        var accountId = user.GetRequiredAccountId();
        var employeeId = await db.Employees
            .Where(e => e.AccountId == accountId)
            .Select(e => (int?)e.EmployeeId)
            .FirstOrDefaultAsync(cancellationToken);

        if (employeeId is null)
            return ImportErrors.NotAnEmployee;

        if (!await db.Suppliers.AnyAsync(s => s.SupplierId == request.SupplierId, cancellationToken))
            return ImportErrors.SupplierNotFound;

        var lines = request.ImportDetails!;
        var productIds = lines.Select(l => l.ProductId).ToList();
        var products = await db.Products
            .Where(p => productIds.Contains(p.ProductId))
            .Select(p => new { p.ProductId, p.SupplierId, p.CostPrice })
            .ToDictionaryAsync(p => p.ProductId, cancellationToken);

        var now = clock.GetLocalNow().DateTime;
        var code = await DailyCodes.NextAsync(db.Imports.Select(i => i.ImportCode), now, cancellationToken);
        var import = Import.Create(code, request.SupplierId, employeeId.Value, now, request.Note);

        foreach (var line in lines)
        {
            if (!products.TryGetValue(line.ProductId, out var product))
                return ImportErrors.MissingProduct(line.ProductId);

            if (product.SupplierId != request.SupplierId)
                return ImportErrors.ProductFromAnotherSupplier(line.ProductId, request.SupplierId);

            import.AddLine(line.ProductId, line.Quantity, product.CostPrice);
        }

        db.Imports.Add(import);
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
