using System.Collections.Concurrent;
using ElectronicStore.Api.Data.Enums;
using Microsoft.Extensions.Configuration;

namespace ElectronicStore.Api.IntegrationTests.Infrastructure;

public sealed record SentEmail(string Kind, string To, string Detail);

/// <summary>Records emails instead of sending them over SMTP.</summary>
public sealed class FakeEmailService(IConfiguration config) : EmailService(config)
{
    private readonly ConcurrentQueue<SentEmail> _sent = new();

    public IReadOnlyCollection<SentEmail> Sent => _sent.ToArray();

    public void Clear() => _sent.Clear();

    public override Task SendForgotPasswordEmail(string email, string username, string newPassword)
    {
        _sent.Enqueue(new SentEmail("ForgotPassword", email, newPassword));
        return Task.CompletedTask;
    }

    public override Task UpdateOrderStatus(string email, string orderCode, OrderStatus newStatus)
    {
        _sent.Enqueue(new SentEmail("OrderStatus", email, $"{orderCode}:{newStatus}"));
        return Task.CompletedTask;
    }

    public override Task CreateOrderSuccess(string email, string orderCode)
    {
        _sent.Enqueue(new SentEmail("OrderCreated", email, orderCode));
        return Task.CompletedTask;
    }
}
