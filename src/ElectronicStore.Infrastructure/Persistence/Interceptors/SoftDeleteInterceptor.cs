using ElectronicStore.Application.Abstractions.Auditing;
using ElectronicStore.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ElectronicStore.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Turns <c>Remove()</c> of an <see cref="ISoftDeletable"/> into an update that marks it deleted.
/// Load only the entity being removed: EF applies delete rules to tracked dependents at <c>Remove()</c> time.
/// </summary>
internal sealed class SoftDeleteInterceptor(IAuditContext auditContext, TimeProvider timeProvider)
    : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        MarkDeleted(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        MarkDeleted(eventData.Context);
        return ValueTask.FromResult(result);
    }

    private void MarkDeleted(DbContext? context)
    {
        if (context is null)
            return;

        context.ChangeTracker.DetectChanges();
        var deletedAt = timeProvider.GetUtcNow().UtcDateTime;

        foreach (var entry in context.ChangeTracker.Entries<ISoftDeletable>().Where(e => e.State == EntityState.Deleted))
        {
            entry.State = EntityState.Unchanged;
            entry.Entity.MarkDeleted(deletedAt, auditContext.UserId);
            entry.DetectChanges();
        }
    }
}
