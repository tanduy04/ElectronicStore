using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Suppliers;

public sealed record UpdateSupplierCommand(
    int SupplierId, string? SupplierName, string? SupplierPhone, string? SupplierAddress) : IRequest<Result>;

internal sealed class UpdateSupplierCommandValidator : AbstractValidator<UpdateSupplierCommand>
{
    public UpdateSupplierCommandValidator()
    {
        RuleFor(c => c.SupplierName).NameRules();
        RuleFor(c => c.SupplierPhone).PhoneRules();
        RuleFor(c => c.SupplierAddress).AddressRules();
    }
}

internal sealed class UpdateSupplierCommandHandler(IAppDbContext db) : IRequestHandler<UpdateSupplierCommand, Result>
{
    public async Task<Result> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await db.Suppliers
            .FirstOrDefaultAsync(s => s.SupplierId == request.SupplierId, cancellationToken);
        if (supplier is null)
            return SupplierErrors.NotFound;

        supplier.Update(request.SupplierName!, request.SupplierPhone!, request.SupplierAddress!);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
