using ElectronicStore.Domain.Common;

namespace ElectronicStore.Application.Abstractions.Events;

/// <summary>
/// Reacts to a domain event after the change that raised it was saved. Runs from the outbox, so it may
/// run again after a failure: keep each handler to one side effect.
/// </summary>
public interface IDomainEventHandler<in TEvent> where TEvent : IDomainEvent
{
    Task HandleAsync(TEvent domainEvent, CancellationToken cancellationToken);
}
