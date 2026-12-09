using System.Text.Json;
using ElectronicStore.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ElectronicStore.Infrastructure.Outbox;

/// <summary>
/// Turns the events of the aggregates being saved into <see cref="OutboxMessage"/> rows, so they are stored
/// in the same transaction as the change: no event without its change, no change without its event.
/// </summary>
internal sealed class OutboxInterceptor(TimeProvider clock) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        AddOutboxMessages(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        AddOutboxMessages(eventData.Context);
        return ValueTask.FromResult(result);
    }

    private void AddOutboxMessages(DbContext? context)
    {
        if (context is null)
            return;

        var aggregates = context.ChangeTracker.Entries<IHasDomainEvents>()
            .Select(entry => entry.Entity)
            .Where(aggregate => aggregate.DomainEvents.Count != 0)
            .ToList();

        var now = clock.GetUtcNow().UtcDateTime;
        var messages = aggregates
            .SelectMany(aggregate => aggregate.DomainEvents)
            .Select(domainEvent => OutboxMessage.Create(
                domainEvent.GetType().FullName!,
                JsonSerializer.Serialize(domainEvent, domainEvent.GetType()),
                now))
            .ToList();

        aggregates.ForEach(aggregate => aggregate.ClearDomainEvents());
        context.Set<OutboxMessage>().AddRange(messages);
    }
}
