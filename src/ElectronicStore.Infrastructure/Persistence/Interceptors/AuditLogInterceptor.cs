using ElectronicStore.Application.Abstractions.Auditing;
using ElectronicStore.Domain.Entities;
using ElectronicStore.Infrastructure.Persistence.Auditing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;

namespace ElectronicStore.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Writes an <see cref="AuditLog"/> row for every audited change. The rows are saved right after
/// the change, inside the caller's transaction or one opened here, so a change is never stored
/// without its log entry. Registered last so it sees soft deletes and audit stamps.
/// </summary>
internal sealed class AuditLogInterceptor(IAuditContext auditContext, TimeProvider timeProvider)
    : SaveChangesInterceptor
{
    private readonly List<PendingAuditEntry> _pending = [];
    private IDbContextTransaction? _ownTransaction;

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        if (Capture(eventData.Context) is { } context)
            _ownTransaction = context.Database.BeginTransaction();

        return result;
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (Capture(eventData.Context) is { } context)
            _ownTransaction = await context.Database.BeginTransactionAsync(cancellationToken);

        return result;
    }

    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        if (eventData.Context is { } context && _pending.Count != 0)
        {
            context.Set<AuditLog>().AddRange(CompletePending());
            context.SaveChanges();
            _ownTransaction?.Commit();
            ReleaseTransaction();
        }

        return result;
    }

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is { } context && _pending.Count != 0)
        {
            context.Set<AuditLog>().AddRange(CompletePending());
            await context.SaveChangesAsync(cancellationToken);
            if (_ownTransaction is not null)
                await _ownTransaction.CommitAsync(cancellationToken);
            await ReleaseTransactionAsync();
        }

        return result;
    }

    public override void SaveChangesFailed(DbContextErrorEventData eventData) => Abandon();

    public override Task SaveChangesFailedAsync(DbContextErrorEventData eventData, CancellationToken cancellationToken = default) =>
        AbandonAsync();

    public override void SaveChangesCanceled(DbContextEventData eventData) => Abandon();

    public override Task SaveChangesCanceledAsync(DbContextEventData eventData, CancellationToken cancellationToken = default) =>
        AbandonAsync();

    /// <summary>
    /// Records the pending changes. Returns the context when a transaction must be opened here
    /// because there is something to log and the caller has not opened one.
    /// </summary>
    private DbContext? Capture(DbContext? context)
    {
        if (context is null)
            return null;

        context.ChangeTracker.DetectChanges();
        var header = new AuditHeader(
            auditContext.UserId, timeProvider.GetUtcNow().UtcDateTime, auditContext.IpAddress, auditContext.TraceId);

        _pending.AddRange(context.ChangeTracker.Entries()
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .Select(e => PendingAuditEntry.Capture(e, header))
            .OfType<PendingAuditEntry>());

        return _pending.Count != 0 && context.Database.CurrentTransaction is null ? context : null;
    }

    /// <summary>Hands over the completed log rows; the save that stores them finds nothing new to log.</summary>
    private List<AuditLog> CompletePending()
    {
        var logs = _pending.Select(p => p.Complete()).ToList();
        _pending.Clear();
        return logs;
    }

    private void Abandon()
    {
        _pending.Clear();
        _ownTransaction?.Rollback();
        ReleaseTransaction();
    }

    private async Task AbandonAsync()
    {
        _pending.Clear();
        if (_ownTransaction is not null)
            await _ownTransaction.RollbackAsync();
        await ReleaseTransactionAsync();
    }

    private void ReleaseTransaction()
    {
        _ownTransaction?.Dispose();
        _ownTransaction = null;
    }

    private async Task ReleaseTransactionAsync()
    {
        if (_ownTransaction is not null)
            await _ownTransaction.DisposeAsync();
        _ownTransaction = null;
    }
}
