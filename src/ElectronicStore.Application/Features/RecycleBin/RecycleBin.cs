using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Common.Pagination;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.RecycleBin;

/// <summary>Check run before a record comes back. Returns the reason it cannot, or null.</summary>
internal delegate Task<Error?> RestoreGuard<in TEntity>(
    IAppDbContext db, TEntity entity, CancellationToken cancellationToken);

/// <param name="keyProperty">Primary key property; legacy tables name it per entity (BrandId, ProductId…).</param>
/// <param name="nameProperty">Property shown to the admin to recognise the record.</param>
/// <param name="restoreGuard">Optional check before restoring.</param>
internal sealed class RecycleBin<TEntity>(
    string keyProperty,
    string nameProperty,
    RestoreGuard<TEntity>? restoreGuard = null) : IRecycleBin
    where TEntity : class, ISoftDeletable
{
    public Task<PagedList<DeletedRecordResponse>> GetDeletedAsync(
        IAppDbContext db, IPagedQuery paging, CancellationToken cancellationToken)
    {
        var records =
            from entity in Deleted(db).AsNoTracking()
            join account in db.Accounts on entity.DeletedBy equals (int?)account.AccountId into deleters
            from deleter in deleters.DefaultIfEmpty()
            orderby entity.DeletedAt descending
            select new DeletedRecordResponse(
                EF.Property<int>(entity, keyProperty),
                EF.Property<string?>(entity, nameProperty),
                entity.DeletedAt,
                entity.DeletedBy,
                deleter == null ? null : deleter.Username);

        return records.ToPagedListAsync(paging, cancellationToken);
    }

    public async Task<Result> RestoreAsync(IAppDbContext db, int id, CancellationToken cancellationToken)
    {
        var entity = await Deleted(db)
            .FirstOrDefaultAsync(e => EF.Property<int>(e, keyProperty) == id, cancellationToken);

        if (entity is null)
            return RecycleBinErrors.RecordNotFound(id);

        if (restoreGuard is not null && await restoreGuard(db, entity, cancellationToken) is { } error)
            return error;

        entity.Restore();
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private static IQueryable<TEntity> Deleted(IAppDbContext db) =>
        db.Set<TEntity>().IgnoreQueryFilters().Where(e => e.IsDeleted);
}
