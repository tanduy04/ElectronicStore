using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Email;
using ElectronicStore.Application.Abstractions.Events;
using ElectronicStore.Domain.Events;

namespace ElectronicStore.Application.Features.Orders.EventHandlers;

/// <summary>Mails the member once the order is confirmed: when a COD order is placed or an online payment arrives.</summary>
internal sealed class OrderConfirmationEmailHandler(IAppDbContext db, IEmailService emails)
    : IDomainEventHandler<OrderPlaced>, IDomainEventHandler<OrderPaid>
{
    public Task HandleAsync(OrderPlaced domainEvent, CancellationToken cancellationToken) =>
        SendAsync(domainEvent.OrderCode, cancellationToken);

    public Task HandleAsync(OrderPaid domainEvent, CancellationToken cancellationToken) =>
        SendAsync(domainEvent.OrderCode, cancellationToken);

    private async Task SendAsync(string orderCode, CancellationToken cancellationToken)
    {
        if (await db.FindMemberEmailAsync(orderCode, cancellationToken) is { } email)
            await emails.SendOrderCreatedAsync(email, orderCode, cancellationToken);
    }
}
