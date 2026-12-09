using ElectronicStore.Domain.Common;
using ElectronicStore.Domain.Enums;

namespace ElectronicStore.Domain.Events;

/// <summary>Staff moved an order along, or the customer cancelled it.</summary>
public sealed record OrderStatusChanged(string OrderCode, OrderStatus Status) : IDomainEvent;
