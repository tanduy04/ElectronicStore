using System.Net;
using System.Net.Http.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Security;

/// <summary>
/// Documents endpoints that currently accept anonymous callers although they change
/// back-office data. When one gets [Authorize], flip its test to expect 401.
/// See also OrderTests (refund) and ProductTests (cost price in public responses).
/// </summary>
public class UnprotectedEndpointTests(ApiFactory factory) : IntegrationTest(factory)
{
    [Fact]
    public async Task Anonymous_can_create_and_delete_suppliers()
    {
        var created = await Client.PostAsync("api/Supplier", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["supplierName"] = "Anonymous Supplier",
            ["supplierPhone"] = "0280000000",
            ["supplierAddress"] = "Nowhere"
        }));
        var supplierId = await WithDbAsync(db => db.Suppliers.Select(s => s.SupplierId).SingleAsync());
        var deleted = await Client.DeleteAsync($"api/Supplier/{supplierId}");

        Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(0, await WithDbAsync(db => db.Suppliers.CountAsync()));
        Assert.True(await WithDbAsync(db => db.Suppliers.IgnoreQueryFilters().AnyAsync(s => s.SupplierId == supplierId && s.IsDeleted)));
    }

    [Fact]
    public async Task Anonymous_can_delete_a_flash_sale()
    {
        var product = await Data.ProductAsync();
        var item = await Data.FlashSaleAsync(product.ProductId, salePrice: 500_000);
        var flashSaleId = await WithDbAsync(db => db.FlashSaleItems.Where(i => i.ItemId == item.ItemId).Select(i => i.FlashSaleId).SingleAsync());

        var response = await Client.DeleteAsync($"api/FlashSale?id={flashSaleId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(0, await WithDbAsync(db => db.FlashSales.CountAsync()));
        Assert.True(await WithDbAsync(db => db.FlashSales.IgnoreQueryFilters().AnyAsync(f => f.IsDeleted)));
    }

    [Theory]
    [InlineData("POST", "api/Employee")]
    [InlineData("DELETE", "api/FlashSale/delete-flashsale-item?id=1")]
    [InlineData("POST", "api/Admin/index")]
    [InlineData("DELETE", "api/Admin/clear")]
    public async Task Back_office_endpoint_does_not_require_login(string method, string url)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), url)
        {
            Content = method == "POST" ? JsonContent.Create(new { }) : null
        };

        var response = await Client.SendAsync(request);

        Assert.NotEqual(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.NotEqual(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
