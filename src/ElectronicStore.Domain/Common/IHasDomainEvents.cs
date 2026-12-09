namespace ElectronicStore.Domain.Common;

/// <summary>An aggregate that records events while it changes; saving hands them to the outbox.</summary>
public interface IHasDomainEvents
{
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }

    void ClearDomainEvents();
}
