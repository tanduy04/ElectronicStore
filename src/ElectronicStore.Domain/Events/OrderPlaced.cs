using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Events;

/// <summary>A cash on delivery order was submitted.</summary>
public sealed record OrderPlaced(string OrderCode) : IDomainEvent;
