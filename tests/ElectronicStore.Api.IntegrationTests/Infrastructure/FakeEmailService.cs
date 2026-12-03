using System.Collections.Concurrent;
using ElectronicStore.Application.Abstractions.Email;
using ElectronicStore.Domain.Enums;

namespace ElectronicStore.Api.IntegrationTests.Infrastructure;

public sealed record SentEmail(string Kind, string To, string Detail);

/// <summary>Records emails instead of sending them over SMTP.</summary>
public sealed class FakeEmailService : IEmailService
{
    private readonly ConcurrentQueue<SentEmail> _sent = new();

    public IReadOnlyCollection<SentEmail> Sent => _sent.ToArray();

    public void Clear() => _sent.Clear();

    public Task SendNewPasswordAsync(string email, string username, string newPassword, CancellationToken cancellationToken) =>
        Record(new SentEmail("NewPassword", email, newPassword));

    public Task SendOrderStatusAsync(string email, string orderCode, OrderStatus status, CancellationToken cancellationToken) =>
        Record(new SentEmail("OrderStatus", email, $"{orderCode}:{status}"));

    public Task SendOrderCreatedAsync(string email, string orderCode, CancellationToken cancellationToken) =>
        Record(new SentEmail("OrderCreated", email, orderCode));

    private Task Record(SentEmail email)
    {
        _sent.Enqueue(email);
        return Task.CompletedTask;
    }
}
