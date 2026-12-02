using System.Net;
using System.Text.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;

namespace ElectronicStore.Api.IntegrationTests.Products;

public class ProductTests(ApiFactory factory) : IntegrationTest(factory)
{
    private static List<int> Ids(JsonElement page) =>
        page.GetProperty("data").EnumerateArray().Select(p => p.GetProperty("productId").GetInt32()).ToList();

    [Fact]
    public async Task GetAll_pages_twelve_by_default_newest_first()
    {
        var supplier = await Data.SupplierAsync();
        var ids = new List<int>();
        for (var i = 0; i < 15; i++)
            ids.Add((await Data.ProductAsync(supplierId: supplier.SupplierId)).ProductId);

        var first = await ReadJsonAsync(await Client.GetAsync("api/Products/GetAll"));
        var second = await ReadJsonAsync(await Client.GetAsync("api/Products/GetAll?pageNumber=2"));

        Assert.Equal(15, first.GetProperty("totalItems").GetInt32());
        Assert.Equal(2, first.GetProperty("totalPages").GetInt32());
        Assert.Equal(12, Ids(first).Count);
        Assert.Equal(3, Ids(second).Count);
        Assert.Equal(ids.AsEnumerable().Reverse().Take(12), Ids(first));
    }

    [Fact]
    public async Task GetAll_filters_by_category_and_brand_and_includes_inactive_products()
    {
        var supplier = await Data.SupplierAsync();
        var tv = await Data.CategoryAsync("TV");
        var sony = await Data.BrandAsync("Sony");
        var match = await Data.ProductAsync(categoryId: tv.CategoryId, brandId: sony.BrandId, supplierId: supplier.SupplierId);
        var hidden = await Data.ProductAsync(categoryId: tv.CategoryId, brandId: sony.BrandId, supplierId: supplier.SupplierId, isActive: false);
        await Data.ProductAsync(categoryId: tv.CategoryId, supplierId: supplier.SupplierId);
        await Data.ProductAsync(brandId: sony.BrandId, supplierId: supplier.SupplierId);

        var page = await ReadJsonAsync(await Client.GetAsync($"api/Products/GetAll?categoryId={tv.CategoryId}&BrandId={sony.BrandId}"));

        Assert.Equal(new[] { hidden.ProductId, match.ProductId }.Order(), Ids(page).Order());
    }

    [Fact]
    public async Task GetAll_sorts_by_original_price()
    {
        var supplier = await Data.SupplierAsync();
        var mid = await Data.ProductAsync(sellPrice: 2_000_000, supplierId: supplier.SupplierId);
        var cheap = await Data.ProductAsync(sellPrice: 1_000_000, supplierId: supplier.SupplierId);
        var pricey = await Data.ProductAsync(sellPrice: 3_000_000, supplierId: supplier.SupplierId);

        var page = await ReadJsonAsync(await Client.GetAsync("api/Products/GetAll?sortBy=price&sortOrder=asc"));

        Assert.Equal([cheap.ProductId, mid.ProductId, pricey.ProductId], Ids(page));
    }

    [Fact]
    public async Task GetAll_fails_when_a_product_has_no_supplier()
    {
        // Current behaviour (bug): the listing dereferences p.Supplier without a null check.
        await Data.ProductAsync(supplierId: null);

        var response = await Client.GetAsync("api/Products/GetAll");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
    }

    [Fact]
    public async Task Search_matches_part_of_the_name()
    {
        var supplier = await Data.SupplierAsync();
        var fridge = await Data.ProductAsync(name: "Tủ lạnh Samsung Inverter", supplierId: supplier.SupplierId);
        await Data.ProductAsync(name: "Máy giặt LG", supplierId: supplier.SupplierId);

        var page = await ReadJsonAsync(await Client.GetAsync("api/Products/Search?search=Samsung"));

        Assert.Equal([fridge.ProductId], Ids(page));
    }

    [Fact]
    public async Task List_and_detail_show_flash_sale_price()
    {
        var supplier = await Data.SupplierAsync();
        var product = await Data.ProductAsync(sellPrice: 1_000_000, supplierId: supplier.SupplierId);
        await Data.FlashSaleAsync(product.ProductId, salePrice: 750_000);

        var list = await ReadJsonAsync(await Client.GetAsync("api/Products/GetAll"));
        var detail = await ReadJsonAsync(await Client.GetAsync($"api/Products/{product.ProductId}"));

        Assert.Equal(750_000, list.GetProperty("data")[0].GetProperty("sellPrice").GetDecimal());
        Assert.Equal(750_000, detail.GetProperty("sellPrice").GetDecimal());
        Assert.Equal(1_000_000, detail.GetProperty("originalPrice").GetDecimal());
    }

    [Fact]
    public async Task Detail_parses_description_counts_sales_and_exposes_cost_price()
    {
        // Current behaviour (data leak): cost price is returned to anonymous callers.
        var (_, customer) = await Data.CustomerAsync();
        var product = await Data.ProductAsync(costPrice: 650_000);
        await Data.OrderAsync(customer.CustomerId, product, quantity: 2);
        await Data.OrderAsync(customer.CustomerId, product, quantity: 3);

        var detail = await ReadJsonAsync(await Client.GetAsync($"api/Products/{product.ProductId}"));

        Assert.Equal(650_000, detail.GetProperty("costPrice").GetDecimal());
        Assert.Equal(5, detail.GetProperty("soldQuantity").GetInt32());
        Assert.Equal("1000W", detail.GetProperty("description").GetProperty("Công suất").GetString());
        Assert.StartsWith("http://test/Image/Product/", detail.GetProperty("mainImage").GetString());
    }

    [Fact]
    public async Task Detail_of_unknown_product_returns_404()
    {
        var response = await Client.GetAsync("api/Products/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
