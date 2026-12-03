using ElectronicStore.Application.Abstractions.Email;
using ElectronicStore.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace ElectronicStore.Application.Features.Orders;

internal static class OrderNotifications
{
    /// <summary>
    /// Tells a member about the new status of their order. The change is already saved, so a mail
    /// failure is logged rather than reported. Needs the order's customer and account loaded.
    /// </summary>
    public static async Task NotifyStatusAsync(
        this IEmailService emails, Order order, ILogger logger, CancellationToken cancellationToken)
    {
        if (order.Customer.Account is not { } account)
            return;

        try
        {
            await emails.SendOrderStatusAsync(account.Email, order.OrderCode, order.Status, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogWarning(exception, "Could not email the new status of order {OrderCode}", order.OrderCode);
        }
    }
}
