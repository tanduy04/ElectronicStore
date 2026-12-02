using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using FluentValidation;
using MediatR;

namespace ElectronicStore.Application.Features.Suppliers;

public sealed record CreateSupplierCommand(string? SupplierName, string? SupplierPhone, string? SupplierAddress)
    : IRequest<Result<int>>;

internal sealed class CreateSupplierCommandValidator : AbstractValidator<CreateSupplierCommand>
{
    public CreateSupplierCommandValidator()
    {
        RuleFor(c => c.SupplierName).NameRules();
        RuleFor(c => c.SupplierPhone).PhoneRules();
        RuleFor(c => c.SupplierAddress).AddressRules();
    }
}

internal sealed class CreateSupplierCommandHandler(IAppDbContext db) : IRequestHandler<CreateSupplierCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = Supplier.Create(request.SupplierName!, request.SupplierPhone!, request.SupplierAddress!);

        db.Suppliers.Add(supplier);
        await db.SaveChangesAsync(cancellationToken);

        return supplier.SupplierId;
    }
}
