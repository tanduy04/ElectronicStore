using System.Net;
using System.Net.Http.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using ElectronicStore.Domain.Entities;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace ElectronicStore.Api.IntegrationTests.Persistence;

/// <summary>Two buyers of the same stock: the one who saves second must not overwrite the first.</summary>
public class StockConcurrencyTests(ApiFactory factory) : IntegrationTest(factory)
{
    [Fact]
    public async Task A_checkout_based_on_stale_stock_returns_409_and_changes_nothing()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync(stock: 5);
        await Data.CartItemAsync(account.AccountId, product.ProductId, 1);

        await using var racing = Factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            services.AddScoped<ISaveChangesInterceptor>(_ => new OtherBuyer(Factory.ConnectionString, product.ProductId))));
        var client = racing.CreateClient();
        var token = (await ReadJsonAsync(await client.PostAsJsonAsync("api/Auth/login",
            new { username = account.Username, password = TestData.Password }))).GetProperty("accessToken").GetString();
        client.DefaultRequestHeaders.Authorization = new("Bearer", token);

        var response = await client.PostAsJsonAsync("api/Checkout/cod",
            new { fullName = "Nguyen Van A", phoneNumber = "0901234567", address = "HCMC" });

        await AssertProblemAsync(response, HttpStatusCode.Conflict, "Concurrency.Conflict");
        Assert.Equal(4, await WithDbAsync(db => db.Products.Where(p => p.ProductId == product.ProductId)
            .Select(p => p.StockQuantity).SingleAsync()));
        Assert.False(await WithDbAsync(db => db.Orders.AnyAsync()));
    }

    [Fact]
    public async Task Flash_sale_units_are_protected_the_same_way()
    {
        var product = await Data.ProductAsync();
        var item = await Data.FlashSaleAsync(product.ProductId, salePrice: 900_000, quantity: 3);

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => WithDbAsync(async db =>
        {
            var stale = await db.FlashSaleItems.FirstAsync(i => i.ItemId == item.ItemId);
            await WithDbAsync(async other =>
            {
                (await other.FlashSaleItems.FirstAsync(i => i.ItemId == item.ItemId)).Sell(1);
                await other.SaveChangesAsync();
            });

            stale.Sell(1);
            await db.SaveChangesAsync();
        }));
    }

    /// <summary>Sells one unit of the product from another connection just before the request saves its own sale.</summary>
    private sealed class OtherBuyer(string connectionString, int productId) : SaveChangesInterceptor
    {
        private bool _sold;

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            var sellsTheProduct = eventData.Context!.ChangeTracker.Entries<Product>()
                .Any(e => e.State == EntityState.Modified && e.Entity.ProductId == productId);

            if (sellsTheProduct && !_sold)
            {
                _sold = true;
                await using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync(cancellationToken);
                await using var command = new SqlCommand(
                    "UPDATE Products SET StockQuantity = StockQuantity - 1 WHERE ProductID = @id", connection);
                command.Parameters.AddWithValue("@id", productId);
                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            return result;
        }
    }
}
