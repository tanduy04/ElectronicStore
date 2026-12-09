using System.Net;
using System.Net.Http.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Carts;

public class CartTests(ApiFactory factory) : IntegrationTest(factory)
{
    private Task<int?> CartQuantityAsync(int accountId, int productId) => WithDbAsync(db => db.Carts
        .Where(c => c.CartId == accountId && c.ProductId == productId)
        .Select(c => (int?)c.Quantity)
        .SingleOrDefaultAsync());

    [Fact]
    public async Task Add_creates_cart_line_then_accumulates_quantity()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync(stock: 10);
        var client = await LoginAsync(account);

        var first = await client.PostAsJsonAsync("api/Cart/add", new { productId = product.ProductId, quantity = 2 });
        var second = await client.PostAsJsonAsync("api/Cart/add", new { productId = product.ProductId, quantity = 3 });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(5, await CartQuantityAsync(account.AccountId, product.ProductId));
    }

    [Fact]
    public async Task Add_more_than_stock_returns_400()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync(stock: 3);
        await Data.CartItemAsync(account.AccountId, product.ProductId, 2);
        var client = await LoginAsync(account);

        var response = await client.PostAsJsonAsync("api/Cart/add", new { productId = product.ProductId, quantity = 2 });

        await AssertErrorAsync(response, HttpStatusCode.BadRequest, "Cart.InsufficientStock");
        Assert.Equal(2, await CartQuantityAsync(account.AccountId, product.ProductId));
    }

    [Fact]
    public async Task Add_unknown_product_returns_400()
    {
        var (account, _) = await Data.CustomerAsync();
        var client = await LoginAsync(account);

        var response = await client.PostAsJsonAsync("api/Cart/add", new { productId = 999, quantity = 1 });

        await AssertErrorAsync(response, HttpStatusCode.BadRequest, "Cart.ProductUnavailable");
    }

    [Fact]
    public async Task Add_hidden_product_returns_400()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync(isActive: false);
        var client = await LoginAsync(account);

        var response = await client.PostAsJsonAsync("api/Cart/add", new { productId = product.ProductId, quantity = 1 });

        await AssertErrorAsync(response, HttpStatusCode.BadRequest, "Cart.ProductUnavailable");
        Assert.Null(await CartQuantityAsync(account.AccountId, product.ProductId));
    }

    [Fact]
    public async Task Zero_quantity_is_rejected()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync();
        await Data.CartItemAsync(account.AccountId, product.ProductId, 1);
        var client = await LoginAsync(account);

        var add = await client.PostAsJsonAsync("api/Cart/add", new { productId = product.ProductId, quantity = 0 });
        var update = await client.PutAsJsonAsync("api/Cart/update", new { productId = product.ProductId, quantity = 0 });

        await AssertValidationErrorAsync(add, "Quantity");
        await AssertValidationErrorAsync(update, "Quantity");
        Assert.Equal(1, await CartQuantityAsync(account.AccountId, product.ProductId));
    }

    [Fact]
    public async Task Update_sets_quantity_but_rejects_more_than_stock()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync(stock: 5);
        await Data.CartItemAsync(account.AccountId, product.ProductId, 1);
        var client = await LoginAsync(account);

        var ok = await client.PutAsJsonAsync("api/Cart/update", new { productId = product.ProductId, quantity = 4 });
        var tooMany = await client.PutAsJsonAsync("api/Cart/update", new { productId = product.ProductId, quantity = 6 });

        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        await AssertErrorAsync(tooMany, HttpStatusCode.BadRequest, "Cart.InsufficientStock");
        Assert.Equal(4, await CartQuantityAsync(account.AccountId, product.ProductId));
    }

    [Fact]
    public async Task Remove_deletes_line_and_missing_line_returns_404()
    {
        var (account, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync();
        await Data.CartItemAsync(account.AccountId, product.ProductId, 1);
        var client = await LoginAsync(account);

        var removed = await client.DeleteAsync($"api/Cart/remove/{product.ProductId}");
        var again = await client.DeleteAsync($"api/Cart/remove/{product.ProductId}");

        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        await AssertErrorAsync(again, HttpStatusCode.NotFound, "Cart.ItemNotFound");
    }

    [Fact]
    public async Task Clear_removes_only_the_callers_cart()
    {
        var (me, _) = await Data.CustomerAsync();
        var (other, _) = await Data.CustomerAsync();
        var product = await Data.ProductAsync();
        await Data.CartItemAsync(me.AccountId, product.ProductId, 1);
        await Data.CartItemAsync(other.AccountId, product.ProductId, 1);
        var client = await LoginAsync(me);

        var response = await client.DeleteAsync("api/Cart/clear");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Null(await CartQuantityAsync(me.AccountId, product.ProductId));
        Assert.Equal(1, await CartQuantityAsync(other.AccountId, product.ProductId));
    }

    [Fact]
    public async Task Get_shows_flash_sale_price_when_sale_covers_quantity()
    {
        var (account, _) = await Data.CustomerAsync();
        var onSale = await Data.ProductAsync(sellPrice: 1_000_000);
        var regular = await Data.ProductAsync(sellPrice: 500_000);
        await Data.FlashSaleAsync(onSale.ProductId, salePrice: 800_000, quantity: 5);
        await Data.CartItemAsync(account.AccountId, onSale.ProductId, 2);
        await Data.CartItemAsync(account.AccountId, regular.ProductId, 1);
        var client = await LoginAsync(account);

        var lines = (await ReadJsonAsync(await client.GetAsync("api/Cart"))).EnumerateArray()
            .ToDictionary(l => l.GetProperty("productId").GetInt32(), l => l.GetProperty("sellPrice").GetDecimal());

        Assert.Equal(800_000, lines[onSale.ProductId]);
        Assert.Equal(500_000, lines[regular.ProductId]);
    }

    [Fact]
    public async Task Empty_cart_is_an_empty_list_with_a_message()
    {
        var (account, _) = await Data.CustomerAsync();
        var client = await LoginAsync(account);

        var body = await ReadBodyAsync(await client.GetAsync("api/Cart"));

        Assert.Equal(0, body.GetProperty("data").GetArrayLength());
        Assert.Equal("Your cart is empty.", body.GetProperty("message").GetString());
    }
}
