using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Brands;

/// <summary>Soft delete; the logo is kept so the brand can be restored.</summary>
public sealed record DeleteBrandCommand(int BrandId) : IRequest<Result>;

internal sealed class DeleteBrandCommandHandler(IAppDbContext db) : IRequestHandler<DeleteBrandCommand, Result>
{
    public async Task<Result> Handle(DeleteBrandCommand request, CancellationToken cancellationToken)
    {
        var brand = await db.Brands.FirstOrDefaultAsync(b => b.BrandId == request.BrandId, cancellationToken);
        if (brand is null)
            return BrandErrors.NotFound;

        if (await db.Products.AnyAsync(p => p.BrandId == request.BrandId, cancellationToken))
            return BrandErrors.HasProducts;

        db.Brands.Remove(brand);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
