using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Email;
using ElectronicStore.Application.Abstractions.Events;
using ElectronicStore.Domain.Events;

namespace ElectronicStore.Application.Features.Orders.EventHandlers;

/// <summary>Mails the member the status the order moved to.</summary>
internal sealed class OrderStatusEmailHandler(IAppDbContext db, IEmailService emails)
    : IDomainEventHandler<OrderStatusChanged>
{
    public async Task HandleAsync(OrderStatusChanged domainEvent, CancellationToken cancellationToken)
    {
        if (await db.FindMemberEmailAsync(domainEvent.OrderCode, cancellationToken) is { } email)
            await emails.SendOrderStatusAsync(email, domainEvent.OrderCode, domainEvent.Status, cancellationToken);
    }
}
