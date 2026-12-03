using System.Net;
using System.Net.Http.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Promotions;

public class FlashSaleTests(ApiFactory factory) : IntegrationTest(factory)
{
    private static readonly string Tomorrow = DateOnly.FromDateTime(DateTime.Now.AddDays(1)).ToString("yyyy-MM-dd");

    private async Task<HttpClient> StaffAsync() => await LoginAsync((await Data.EmployeeAsync()).Account);

    private static object Sale(string start, string end, params object[] items) => new
    {
        flashSaleName = "Giờ vàng",
        description = "Giảm sâu",
        date = Tomorrow,
        startTime = start,
        endTime = end,
        items
    };

    [Theory]
    [InlineData("DELETE", "api/FlashSale?id=1")]
    [InlineData("DELETE", "api/FlashSale/delete-flashsale-item?id=1")]
    public async Task Deleting_requires_staff(string method, string url)
    {
        var response = await Client.SendAsync(new HttpRequestMessage(new HttpMethod(method), url));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Staff_create_a_sale_with_items_that_shows_up_for_tomorrow()
    {
        var product = await Data.ProductAsync();
        var client = await StaffAsync();

        var response = await client.PostAsJsonAsync("api/FlashSale",
            Sale("10:00:00", "12:00:00", new { productId = product.ProductId, sellPrice = 900_000, quantity = 3 }));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Create Success", await response.Content.ReadAsStringAsync());
        var upcoming = await ReadJsonAsync(await Client.GetAsync("api/FlashSale/get-flashsale-today-and-tomorrow"));
        var item = upcoming.GetProperty("tomorrow")[0].GetProperty("items")[0];
        Assert.Equal(product.ProductId, item.GetProperty("product").GetProperty("productId").GetInt32());
        Assert.Equal(900_000, item.GetProperty("sellPrice").GetDecimal());
        Assert.Equal(0, upcoming.GetProperty("today").GetArrayLength());
    }

    [Fact]
    public async Task A_sale_that_overlaps_another_is_rejected()
    {
        var product = await Data.ProductAsync();
        var client = await StaffAsync();
        var item = new { productId = product.ProductId, sellPrice = 900_000, quantity = 3 };
        await client.PostAsJsonAsync("api/FlashSale", Sale("10:00:00", "12:00:00", item));

        // Starts before the existing sale but runs into it, which the old check missed.
        var response = await client.PostAsJsonAsync("api/FlashSale", Sale("09:00:00", "10:30:00", item));

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "FlashSale.Overlaps");
    }

    [Fact]
    public async Task Missing_product_saves_nothing()
    {
        var product = await Data.ProductAsync();
        var client = await StaffAsync();

        var response = await client.PostAsJsonAsync("api/FlashSale", Sale("10:00:00", "12:00:00",
            new { productId = product.ProductId, sellPrice = 900_000, quantity = 3 },
            new { productId = 999, sellPrice = 900_000, quantity = 3 }));

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "FlashSale.MissingProduct");
        Assert.False(await WithDbAsync(db => db.FlashSales.AnyAsync()));
    }

    [Fact]
    public async Task Invalid_sale_is_rejected()
    {
        var client = await StaffAsync();

        var response = await client.PostAsJsonAsync("api/FlashSale", Sale("12:00:00", "10:00:00"));

        await AssertValidationErrorAsync(response, "EndTime", "Items");
    }

    [Fact]
    public async Task Adding_the_same_product_twice_returns_400()
    {
        var product = await Data.ProductAsync();
        var item = await Data.FlashSaleAsync(product.ProductId, salePrice: 500_000);
        var flashSaleId = await WithDbAsync(db => db.FlashSaleItems.Select(i => i.FlashSaleId).SingleAsync());
        var client = await StaffAsync();

        var response = await client.PostAsJsonAsync("api/FlashSale/add-flashsaleItem",
            new { flashSaleId, productId = product.ProductId, sellPrice = 400_000, quantity = 1 });

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "FlashSale.ProductAlreadyAdded");
        Assert.Equal(item.ItemId, await WithDbAsync(db => db.FlashSaleItems.Select(i => i.ItemId).SingleAsync()));
    }

    [Fact]
    public async Task Editing_an_item_changes_its_price()
    {
        var product = await Data.ProductAsync();
        var item = await Data.FlashSaleAsync(product.ProductId, salePrice: 500_000);
        var client = await StaffAsync();

        var response = await client.PutAsJsonAsync($"api/FlashSale/edit-flashsale-item?id={item.ItemId}",
            new { sellPrice = 450_000, quantity = 2 });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var price = await Client.GetAsync($"api/FlashSale/get-price-flashsale?productId={product.ProductId}&quantity=1");
        Assert.Equal(450_000m, decimal.Parse(await price.Content.ReadAsStringAsync()));
    }

    [Fact]
    public async Task Price_falls_back_to_normal_price_when_not_enough_sale_units_are_left()
    {
        var product = await Data.ProductAsync();
        await Data.FlashSaleAsync(product.ProductId, salePrice: 500_000, quantity: 1);

        var price = await Client.GetAsync($"api/FlashSale/get-price-flashsale?productId={product.ProductId}&quantity=2");
        var missing = await Client.GetAsync("api/FlashSale/get-price-flashsale?productId=999&quantity=1");

        Assert.Equal(product.SellPrice, decimal.Parse(await price.Content.ReadAsStringAsync()));
        await AssertProblemAsync(missing, HttpStatusCode.NotFound, "FlashSale.ProductNotFound");
    }
}
