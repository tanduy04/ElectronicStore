using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json;
using ElectronicStore.Application.Abstractions.Events;
using ElectronicStore.Domain.Common;
using ElectronicStore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ElectronicStore.Infrastructure.Outbox;

/// <summary>Hands waiting outbox messages to their <see cref="IDomainEventHandler{TEvent}"/>s, oldest first.</summary>
public sealed class OutboxProcessor(
    IServiceScopeFactory scopes, IOptions<OutboxSettings> options, TimeProvider clock, ILogger<OutboxProcessor> logger)
{
    private static readonly Assembly EventAssembly = typeof(IDomainEvent).Assembly;

    private static readonly MethodInfo DispatchMethod =
        typeof(OutboxProcessor).GetMethod(nameof(DispatchAsync), BindingFlags.NonPublic | BindingFlags.Static)!;

    private static readonly ConcurrentDictionary<Type, MethodInfo> Dispatchers = new();

    private readonly OutboxSettings _settings = options.Value;

    /// <summary>Processes one batch and returns how many messages were handled successfully.</summary>
    public async Task<int> ProcessAsync(CancellationToken cancellationToken)
    {
        using var scope = scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Lock the batch until it is saved; another instance skips locked rows instead of sending them twice.
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var messages = await db.OutboxMessages
            .FromSql($"""
                SELECT TOP ({_settings.BatchSize}) * FROM [OutboxMessages] WITH (UPDLOCK, READPAST, ROWLOCK)
                WHERE [ProcessedOnUtc] IS NULL AND [Attempts] < {_settings.MaxAttempts}
                ORDER BY [OccurredOnUtc]
                """)
            .ToListAsync(cancellationToken);

        var handled = 0;
        foreach (var message in messages)
        {
            try
            {
                await HandleAsync(scope.ServiceProvider, message, cancellationToken);
                message.MarkProcessed(clock.GetUtcNow().UtcDateTime);
                handled++;
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogWarning(exception, "Outbox message {MessageId} ({Type}) failed", message.Id, message.Type);
                message.MarkFailed(exception.Message);
            }
        }

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return handled;
    }

    private static Task HandleAsync(IServiceProvider services, OutboxMessage message, CancellationToken cancellationToken)
    {
        var eventType = EventAssembly.GetType(message.Type)
            ?? throw new InvalidOperationException($"Unknown event type '{message.Type}'.");

        var domainEvent = (IDomainEvent)(JsonSerializer.Deserialize(message.Content, eventType)
            ?? throw new InvalidOperationException($"Outbox message {message.Id} has no content."));

        var dispatch = Dispatchers.GetOrAdd(eventType, type => DispatchMethod.MakeGenericMethod(type));
        return (Task)dispatch.Invoke(null, [services, domainEvent, cancellationToken])!;
    }

    private static async Task DispatchAsync<TEvent>(
        IServiceProvider services, IDomainEvent domainEvent, CancellationToken cancellationToken)
        where TEvent : IDomainEvent
    {
        foreach (var handler in services.GetServices<IDomainEventHandler<TEvent>>())
            await handler.HandleAsync((TEvent)domainEvent, cancellationToken);
    }
}
