using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Events;

/// <summary>The online payment of an order went through.</summary>
public sealed record OrderPaid(string OrderCode) : IDomainEvent;
