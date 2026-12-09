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

    /// <summary>Plays an SMTP server that is down: every send throws.</summary>
    public bool Failing { get; set; }

    public void Clear()
    {
        _sent.Clear();
        Failing = false;
    }

    public Task SendNewPasswordAsync(string email, string username, string newPassword, CancellationToken cancellationToken) =>
        Record(new SentEmail("NewPassword", email, newPassword));

    public Task SendPasswordResetAsync(
        string email, string username, string resetToken, DateTime expiresAt, CancellationToken cancellationToken) =>
        Record(new SentEmail("PasswordReset", email, resetToken));

    public Task SendOrderStatusAsync(string email, string orderCode, OrderStatus status, CancellationToken cancellationToken) =>
        Record(new SentEmail("OrderStatus", email, $"{orderCode}:{status}"));

    public Task SendOrderCreatedAsync(string email, string orderCode, CancellationToken cancellationToken) =>
        Record(new SentEmail("OrderCreated", email, orderCode));

    private Task Record(SentEmail email)
    {
        if (Failing)
            throw new InvalidOperationException("SMTP server unavailable.");

        _sent.Enqueue(email);
        return Task.CompletedTask;
    }
}
