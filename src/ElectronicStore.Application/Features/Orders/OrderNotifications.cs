using ElectronicStore.Application.Abstractions.Email;
using ElectronicStore.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace ElectronicStore.Application.Features.Orders;

/// <summary>
/// Mails to members about their orders. The order is already saved when they go out, so a mail failure
/// is logged rather than reported. They need the order's customer and account loaded; guests get none.
/// </summary>
internal static class OrderNotifications
{
    public static Task NotifyCreatedAsync(
        this IEmailService emails, Order order, ILogger logger, CancellationToken cancellationToken) =>
        TrySendAsync(order, logger, email => emails.SendOrderCreatedAsync(email, order.OrderCode, cancellationToken));

    public static Task NotifyStatusAsync(
        this IEmailService emails, Order order, ILogger logger, CancellationToken cancellationToken) =>
        TrySendAsync(order, logger,
            email => emails.SendOrderStatusAsync(email, order.OrderCode, order.Status, cancellationToken));

    private static async Task TrySendAsync(Order order, ILogger logger, Func<string, Task> send)
    {
        if (order.Customer.Account is not { } account)
            return;

        try
        {
            await send(account.Email);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogWarning(exception, "Could not email the customer of order {OrderCode}", order.OrderCode);
        }
    }
}
