using System.Net.Http.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using ElectronicStore.Domain.Events;
using ElectronicStore.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ElectronicStore.Api.IntegrationTests.Outbox;

/// <summary>Order mails go through the outbox: saved with the order, sent afterwards, retried on failure.</summary>
public class OutboxTests(ApiFactory factory) : IntegrationTest(factory)
{
    private Task<List<OutboxMessage>> MessagesAsync() =>
        WithDbAsync(db => db.OutboxMessages.AsNoTracking().OrderBy(m => m.OccurredOnUtc).ToListAsync());

    private async Task<string> PlaceCodOrderAsync()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync();
        await Data.CartItemAsync(account.AccountId, product.ProductId, 1);
        var client = await LoginAsync(account);

        var response = await client.PostAsJsonAsync("api/Checkout/cod",
            new { fullName = "Nguyễn Văn A", phoneNumber = "0911111111", address = "HCMC" });
        return (await ReadJsonAsync(response)).GetProperty("orderCode").GetString()!;
    }

    [Fact]
    public async Task Placing_an_order_saves_its_event_and_mails_only_once_the_outbox_runs()
    {
        var orderCode = await PlaceCodOrderAsync();

        var waiting = Assert.Single(await MessagesAsync());
        Assert.Equal(typeof(OrderPlaced).FullName, waiting.Type);
        Assert.Contains(orderCode, waiting.Content);
        Assert.Null(waiting.ProcessedOnUtc);
        Assert.Empty(Factory.Emails.Sent);

        await Factory.ProcessOutboxAsync();

        Assert.Single(Factory.Emails.Sent, e => e.Kind == "OrderCreated" && e.Detail == orderCode);
        Assert.NotNull(Assert.Single(await MessagesAsync()).ProcessedOnUtc);
    }

    [Fact]
    public async Task A_mail_that_fails_is_retried_on_the_next_run()
    {
        var orderCode = await PlaceCodOrderAsync();
        Factory.Emails.Failing = true;

        await Factory.ProcessOutboxAsync();
        var failed = Assert.Single(await MessagesAsync());

        Factory.Emails.Failing = false;
        await Factory.ProcessOutboxAsync();
        var retried = Assert.Single(await MessagesAsync());

        Assert.Equal(1, failed.Attempts);
        Assert.Contains("SMTP", failed.Error);
        Assert.Null(failed.ProcessedOnUtc);
        Assert.NotNull(retried.ProcessedOnUtc);
        Assert.Null(retried.Error);
        Assert.Single(Factory.Emails.Sent, e => e.Detail == orderCode);
    }

    [Fact]
    public async Task A_message_is_given_up_after_the_last_attempt()
    {
        await PlaceCodOrderAsync();
        Factory.Emails.Failing = true;

        for (var run = 0; run < 7; run++)
            await Factory.ProcessOutboxAsync();

        Assert.Equal(5, Assert.Single(await MessagesAsync()).Attempts);
    }

    [Fact]
    public async Task Two_processors_running_at_once_send_each_mail_only_once()
    {
        var orderCode = await PlaceCodOrderAsync();
        var processor = Factory.Services.GetRequiredService<OutboxProcessor>();

        await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => processor.ProcessAsync(CancellationToken.None)));

        Assert.Single(Factory.Emails.Sent, e => e.Detail == orderCode);
        Assert.NotNull(Assert.Single(await MessagesAsync()).ProcessedOnUtc);
    }

    [Fact]
    public async Task The_background_service_sends_without_being_asked()
    {
        await using var polling = Factory.WithWebHostBuilder(builder => builder
            .UseSetting("Outbox:Enabled", "true")
            .UseSetting("Outbox:IntervalSeconds", "1"));
        var emails = polling.Services.GetRequiredService<FakeEmailService>();
        _ = polling.CreateClient();

        var orderCode = await PlaceCodOrderAsync();

        var deadline = DateTime.UtcNow.AddSeconds(15);
        while (emails.Sent.All(e => e.Detail != orderCode) && DateTime.UtcNow < deadline)
            await Task.Delay(200);

        Assert.Contains(emails.Sent, e => e.Kind == "OrderCreated" && e.Detail == orderCode);
    }
}
